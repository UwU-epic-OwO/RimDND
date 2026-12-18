using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    static bool ReturnSpell(string id)=>id is "animate" or "repose" or "revivify" or "raise" or "resurrect" or "trueReturn";
    static string ReturnDescription(string id)=> (id switch {
        "animate"=>"Raise a servant for one colony day. It hauls and cleans. Draft it to fight or order it to equip gear. Touch.",
        "repose"=>"Prevent animation and deadlife dust conversion. Keep a fresh or rotting body from decaying for 10 colony days. Touch.",
        "revivify"=>"Fresh body within 60s. Requires viable organs. Range 6 cells.",
        "raise"=>"Fresh body up to 10 days old. Requires viable organs. Touch.",
        "resurrect"=>"Fresh or rotting body up to 60 days old. Restore missing natural parts. Touch.",
        _=>"Any age, including skeletons. Restore missing natural parts. Touch."
    })+(id is "animate" or "repose"?" Target an exposed body.":" Target an unburied ally. Time limits apply at release.");
    static bool WithinReturnWindow(string id,int age,RotStage stage)=>age>=0 && id switch{
        "revivify"=>age<=3600 && stage==RotStage.Fresh,
        "raise"=>age<=600000 && stage==RotStage.Fresh,
        "resurrect"=>age<=3600000 && stage!=RotStage.Dessicated,
        "trueReturn"=>true,
        _=>false
    };
    bool ReturnTarget(string id,Corpse body)
    {
        if(body==null || body is UnnaturalCorpse || !body.Spawned || body.Map!=Caster.Map ||
            body.Position.Fogged(body.Map) || body.InnerPawn is not Pawn p || p.Discarded || !p.Dead ||
            p.Corpse!=body || !p.RaceProps.IsFlesh || !RimDndMod.Included(p) ||
            id is not ("animate" or "repose") && (p.Faction!=Caster.Faction || p.HostileTo(Caster)))return false;
        var repose=body.GetComp<ReposeComp>();
        if(id=="animate"){
            if(!p.RaceProps.Humanlike || p.IsMutant || repose==null || repose.ActiveAt(PowerTick) || repose.Bound)return false;
        }else if(id=="repose"){
            if(repose==null || !repose.Bound && body.GetRotStage()==RotStage.Dessicated)return false;
        }else if(!WithinReturnWindow(id,PowerTick-body.timeOfDeath-(repose?.Elapsed(PowerTick)??0),body.GetRotStage()))return false;
        return body.Position==Caster.Position ||
            Caster.Position.InHorDistOf(body.Position,id=="revivify"?6f:1.5f) &&
            GenSight.LineOfSight(Caster.Position,body.Position,Caster.Map,true);
    }

    // Core's broad restoration can strip unrelated conditions. Plan only natural
    // missing markers, leaving hidden losses on either side of a replacement intact.
    static bool ReturnPlan(Pawn p,bool rebuild,out List<Hediff> restore)
    {
        restore=new();
        var set=p.health.hediffSet;
        var projected=new HediffSet(p);
        foreach(var h in set.hediffs){
            if(rebuild && h is Hediff_MissingPart && h.Part!=null &&
                !ProtectedBranch(set,h.Part)){
                restore.Add(h);
                continue;
            }
            // Reject hardware that Core itself would forcibly remove on revival.
            bool removed=h.def.forceRemoveOnResurrection || h.def.everCurableByItem &&
                (h.TryGetComp<HediffComp_Immunizable>()!=null || h.IsLethal || h.IsAnyStageLifeThreatening() ||
                 h is Hediff_Injury && !h.IsPermanent());
            if(removed){
                if(Hardware(h))return false;
                continue;
            }
            if(h.CauseDeathNow())return false;
            projected.hediffs.Add(h);
        }
        // Don't ask vanilla to revive a body that would immediately die again.
        // Its last-resort cleanup can otherwise discard implants and mod statuses.
        if(projected.GetBrain()==null)return false;
        if(PawnCapacityUtility.CalculatePartEfficiency(projected,p.RaceProps.body.corePart)<=0)return false;
        foreach(var cap in DefDatabase<PawnCapacityDef>.AllDefsListForReading)
            if(cap.lethalFlesh && PawnCapacityUtility.CalculateCapacityLevel(projected,cap)<=cap.minForCapable)return false;
        return true;
    }
    void AimReturn(string id,int rank)
    {
        Find.Targeter.BeginTargeting(new TargetingParameters{
            canTargetPawns=false,canTargetBuildings=false,canTargetItems=true,
            canTargetCorpses=true,onlyTargetCorpses=true,
            validator=t=>ReturnTarget(id,t.Thing as Corpse)
        },t=>BeginReturn(id,rank,t.Thing as Corpse));
    }
    bool BeginReturn(string id,int rank,Corpse body)
    {
        if(!ReturnSpell(id) || CastProblem(id,rank)!=null || !ReturnTarget(id,body))return false;
        if(id is not ("repose" or "animate") && !ReturnPlan(body.InnerPawn,rank>=7,out _)){
            MoteMaker.ThrowText(body.DrawPos,body.Map,"Cannot safely revive this body");
            return false;
        }
        var s=Ledger;
        s.cast=id;s.rank=rank;s.body=body;s.target=null;
        s.release=PowerTick+Warmup(id);s.origin=Caster.Position;
        s.automatic=s.hostile=s.weaving=false;
        Caster.stances.SetStance(new SpellWarmup(Warmup(id),Caster));
        Cue(BattleCue.Grace);
        return true;
    }
    bool ReleaseReturn(string id,int rank)
    {
        var body=spells.body;
        if(CastProblem(id,rank,true)!=null || !ReturnTarget(id,body)){
            CancelCast();return false;
        }
        if(id is "repose" or "animate"){
            CancelCast(true);
            var magic=body.GetComp<ReposeComp>();
            if(id=="animate"){if(!magic.Bind(Caster))return false;}
            else magic.Preserve(PowerTick);
            PaySlot(rank);
            (divineReady??=new())[id]=PowerTick+360;
            CombatFeedback.Play(BattleCue.Grace,body.DrawPos,body.Map,true);
            MoteMaker.ThrowText(body.DrawPos,body.Map,id=="animate"?"Animate Dead · 1 day":"Gentle Repose · 10 days");
            return true;
        }
        if(!ReturnPlan(body.InnerPawn,rank>=7,out var restore)){
            CancelCast();return false;
        }
        Pawn p=body.InnerPawn;
        CancelCast(true);
        var set=p.health.hediffSet;
        var prior=restore.Count>0?set.hediffs.ToArray():null;
        if(prior!=null){
            set.hediffs.RemoveAll(restore.Contains);
            set.DirtyCache();
        }
        bool revived=false;
        try{
            revived=ResurrectionUtility.TryResurrect(p,new ResurrectionParams{
                restoreMissingParts=false,gettingScarsChance=0f
            });
        }finally{
            if(!revived && p.Dead && prior!=null){
                set.hediffs.Clear();set.hediffs.AddRange(prior);set.DirtyCache();
            }
        }
        if(!revived)return false;
        ApparelCare.ClearTaint(p);
        PaySlot(rank);
        (divineReady??=new())[id]=PowerTick+360;
        if(p.Spawned){
            CombatFeedback.Play(BattleCue.Grace,p.DrawPos,p.Map,true);
            MoteMaker.ThrowText(p.DrawPos,p.Map,Pages[DivineIndex(id)].name);
        }
        return true;
    }
}
