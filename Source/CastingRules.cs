using System;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    static bool NeedsVoice(string id)=>id!="steel";
    const float ComponentMinimum=.25f;
    static bool NeedsHands(string id)=>id is not ("pwk" or "pws" or "pwh" or "word" or "massWord" or "lifePrayer" or "misty" or "door" or "teleport" or "circle");
    internal static bool OptionalRitual(string id)=>id is "repose" or "silence";
    internal static bool Ritual(string id,int rank)=>id is "unseen" or "familiar" || rank==0 && OptionalRitual(id);
    static bool ReusableFocus(string id)=>IsSpirit(id) || id is "holyAura" or "bless" or "earth";
    internal static string Components(string id){
        string result=!NeedsVoice(id)?"S":NeedsHands(id)?"V · S":"V";
        int cost=SilverCost(id);
        if(cost>0)result+=" · M  "+cost+" silver"+(ReusableFocus(id)?" focus":"");
        return result;
    }
    static float CastingSpeed(string id,float talking,float hands)=>
        Math.Min(1.5f,!NeedsVoice(id)?hands:NeedsHands(id)?Math.Min(talking,hands):talking);
    bool BorrowedHands=>FormSuppliesCasting;
    float CapacityForSpell(string id)=>MentalCast(id) || BorrowedHands?1f:CastingSpeed(id,
        Caster.health.capacities.GetLevel(PawnCapacityDefOf.Talking),
        Caster.health.capacities.GetLevel(PawnCapacityDefOf.Manipulation));
    string ComponentProblem(string id){
        if(FormBlocksCasting)return "This form cannot cast spells.";
        if(MentalCast(id))return null;
        if(NeedsVoice(id) && Silenced && !(id=="shield" && PathIs(PathClass.Wizard,10,"Abjuration")))return "Silenced · "+Remaining(silenceEnd);
        if(BorrowedHands)return null;
        if(NeedsVoice(id) && Caster.health.capacities.GetLevel(PawnCapacityDefOf.Talking)<ComponentMinimum)
            return "Verbal · requires 25% Talking";
        if(NeedsHands(id) && Caster.health.capacities.GetLevel(PawnCapacityDefOf.Manipulation)<ComponentMinimum)
            return "Somatic · requires 25% Manipulation";
        return null;
    }
    int Warmup(string id,int rank=-1){
        int ticks=Ritual(id,rank)?600:BaseWarmup(id);
        ticks=TalentWarmup(id,ticks);
        return (int)Math.Ceiling(ticks/Math.Max(ComponentMinimum,CapacityForSpell(id)));
    }

    static float ManualRange(string id)=>id switch{
        "bolt" or "ray" or "guiding" or "strike" or "sun"=>24,
        "revivify"=>6,
        "mistForm" or "inflict" or "chill" or "drain" or "guidance"=>1.5f,
        _=>ReturnSpell(id)?1.5f:Reach(id)
    };
    bool InCastPosition(string id,Thing target)=>target!=null && target.Spawned && target.Map==Caster.Map &&
        (target.Position==Caster.Position || Caster.Position.InHorDistOf(target.Position,ManualRange(id)) &&
        GenSight.LineOfSight(Caster.Position,target.Position,Caster.Map,true));
    bool VisiblePawn(Pawn p)=>p!=null && p.Spawned && !p.Dead && Caster.Spawned &&
        p.Map==Caster.Map && !p.Position.Fogged(p.Map);
    bool ManualTarget(string id,Thing target){
        if(ReturnSpell(id))return ReturnCandidate(id,target as Corpse);
        if(target is not Pawn p || !VisiblePawn(p))return false;
        if(id is "bolt" or "ray")return p!=Caster && p.Position!=Caster.Position;
        return DivineCandidate(id,p,false);
    }

    static bool Medical(string id)=>id is "word" or "cure" or "spare" or "massWord" or "massCure" or
        "heal" or "massHeal" or "lifePrayer" or "regenerate" or "antidote" or "restore" or "greater";
    bool Patient(Pawn p)=>VisiblePawn(p) && p.RaceProps.IsFlesh && RimDndMod.Included(p);
    bool OffensiveCandidate(Pawn p)=>VisiblePawn(p) && p!=Caster && !p.Downed &&
        (p.HostileTo(Caster) || p==OrderedTarget() && p.Faction==null && p.RaceProps.Animal);
    bool DivineCandidate(string id,Pawn p,bool automatic){
        if(!VisiblePawn(p))return false;
        if(id is "pwh" or "pws")return !automatic && WordCandidate(id,p);
        if(FormSpell(id) || id=="pwk")return !automatic && FormCandidate(id,p);
        if(IsSpirit(id))return !automatic && p==Caster && Spirit(id)==null;
        if(id=="earth")return !automatic && p==Caster && !HasEarth;
        if(id=="fey")return !automatic && p==Caster && !HasFey;
        if(id=="familiar")return !automatic && p==Caster && !HasFamiliar;
        if(id=="unseen")return !automatic && p==Caster && !HasServant;
        if(automatic && AutoDefense(id))return AutoDefenseCandidate(id,p);
        if(automatic && AutoOffense(id))return AutoOffenseCandidate(id,p);
        if(GraveSpell(id))return !automatic && id!="animate" && GraveCandidate(id,p);
        if(CombatPrayer(id))return !automatic && PrayerCandidate(id,p);
        if(id=="sacred")return OffensiveCandidate(p) && (!automatic || p.Position.InHorDistOf(Caster.Position,8*(int)Mode(id)));
        return (!automatic && Medical(id)?Patient(p):Friendly(p)) && Eligible(id,p) &&
            (!automatic || MendPriority(p)>=4-(int)Mode(id));
    }
}
