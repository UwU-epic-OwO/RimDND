using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimDND;

// Run after the final save on a disposable map. Uses a real hostile pawn and real melee verbs.
public sealed partial class OriginComp
{
    internal void ProbeMartial(Action<bool,string> check)
    {
        if (!Ready || Caster.WorkTagIsDisabled(WorkTags.Violent) || Caster.pather.Moving || CastingSpell ||
            Caster.stances.curStance is Stance_Busy and not Stance_Cooldown)
        {
            var other=Caster.Map.mapPawns.FreeColonistsSpawned.FirstOrDefault(p=>p!=Caster &&
                !p.WorkTagIsDisabled(WorkTags.Violent) && !p.pather.Moving &&
                p.stances.curStance is not Stance_Busy && p.GetComp<OriginComp>()?.CanAdvance==true &&
                !p.Downed && p.Awake() && !p.InMentalState);
            if (other==null) { check(false,"Martial probe needs a stationary combatant"); return; }
            var comp=other.GetComp<OriginComp>();
            var previous=comp.build;
            try { comp.build=new Progression(); comp.build.Take(PathClass.Fighter,"Athletics","Defense"); comp.ProbeMartial(check); }
            finally { comp.build=previous; comp.Invalidate(); }
            return;
        }
        var state=(build,usedCharges,extraTechniques,policies,reserves,pausedAutomation);
        var clocks=(reactionUntil,parryUntil,preciseUntil,preciseReady,priestReady,guidedUntil,surgeReady,longDue,preciseVolley);
        var oldStance=Caster.stances.curStance;
        bool drafted=Caster.Drafted;
        Pawn victim=null;
        try
        {
            build=new Progression{XP=50000};
            usedCharges=null;
            extraTechniques=new List<string>{"precision","lunge"};
            policies=null; reserves=null; pausedAutomation=false;
            reactionUntil=parryUntil=preciseUntil=preciseReady=priestReady=guidedUntil=surgeReady=0;
            for(int n=1;n<=3;n++)
                check(Build.Take(PathClass.Fighter,n==1?"Athletics":"",n==1?"Defense":"",
                    n==3?"Battle Master":"",n==3?"Parry":null),"Martial probe Fighter "+n);
            for(int n=1;n<=3;n++)
                check(Build.Take(PathClass.Cleric,n==3?"Medicine":"","",n==3?"War":""),"Martial probe War Cleric "+n);
            Invalidate();
            Caster.drafter.Drafted=true;
            var cell=GenAdj.CellsAdjacent8Way(Caster).FirstOrDefault(c=>SafeCell(c) &&
                GenSight.LineOfSight(Caster.Position,c,Caster.Map,true));
            if (!cell.AdjacentTo8WayOrInside(Caster.Position)) { check(false,"No test melee square"); return; }
            victim=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,Caster.Map.Tile);
            GenSpawn.Spawn(victim,cell,Caster.Map);
            var hit=new DamageInfo(DamageDefOf.Blunt,13f,instigator:victim);
            check(!TryParry(ref hit) && DiceLeft==4,"Off does not parry");
            check(Immediate("parry") && DiceLeft==4,"Parry arms for free");
            parryUntil=PowerTick;
            check(!TryParry(ref hit) && DiceLeft==4,"Expired guard spends nothing");
            check(Immediate("parry") && TryParry(ref hit) && hit.Amount==5f && DiceLeft==3 &&
                reactionUntil==PowerTick+360,"Parry consumes one d8 on impact");
            check(!TryParry(ref hit) && DiceLeft==3,"Reaction lock prevents double spend");
            reactionUntil=0;
            SetMode("parry",AutoMode.Balanced);
            check(!TryParry(ref hit),"Balanced Parry ignores 5 damage");
            SetMode("parry",AutoMode.Eager);
            check(TryParry(ref hit) && hit.Amount==0 && DiceLeft==2,"Eager Parry blocks 5 damage");
            SetMode("parry",AutoMode.Off);
            check(Immediate("guidedStrike") && MartialOffset("MeleeHitChance")==4 &&
                MartialOffset("ShootingAccuracyPawn")==4 && Balance("guidedStrike")==ChannelMax-1,
                "Guided Strike ratings and shared Channel use");
            guidedUntil=0; RefreshGuide();
            check(MartialOffset("MeleeHitChance")==0,"Guidance expires");
            check(Immediate("precision") && ArmedPrecision && MartialOffset("MeleeHitChance")==8,
                "Precision arms without a spend");
            var verb=LegalSwing(victim);
            if(verb==null) { check(false,"No legal melee verb"); return; }
            var recovery=new Stance_Cooldown(120,victim,verb);
            Caster.stances.SetStance(recovery);
            var job=Caster.CurJob;
            int left=recovery.ticksLeft;
            bool strike=ExtraSwing("warpriest",victim);
            check(strike && Balance("warpriest")==PriestMax-1 && priestReady==PowerTick+360 &&
                !ExtraSwing("warpriest",victim),"War Priest commits once");
            check(Caster.stances.curStance==recovery && recovery.ticksLeft==left &&
                Caster.CurJob==job && !verb.Bursting,"Original job and recovery preserved");
            check(!ArmedPrecision && DiceLeft==1,"Precision commits once on melee release");
            if(!victim.Dead && !victim.Downed)
                check(ExtraSwing("surge",victim) && Balance("surge")==0 &&
                    Caster.stances.curStance==recovery && recovery.ticksLeft==left,
                    "Independent Action Surge preserves recovery");

            Build.XP=400000;
            for(int n=1;n<=14;n++)
                Build.Take(PathClass.Wizard,n==3?"Scholarship":"","",n==3?"Evocation":"");
            if(victim.Spawned)victim.DeSpawn();
            victim=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,Caster.Map.Tile);
            GenSpawn.Spawn(victim,cell,Caster.Map);
            SetMode("lunge",AutoMode.Balanced);
            Caster.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOf.AttackMelee,victim),requestQueueing:false);
            var defender=victim.GetComp<OriginComp>();
            defender.Contact(Caster);
            defender.PayDefeat(Caster.Map);
            check(Capped && pursueUntil>PowerTick,"Level 20 melee defeat schedules automatic lunge without XP");
            AutoPaused=true;
            check(pursueUntil==0 && Mode("lunge")==AutoMode.Balanced,"Pause cancels pursuit and retains lunge preference");
        }
        finally
        {
            if(victim?.Spawned==true) victim.DeSpawn();
            guidedUntil=0; RefreshGuide();
            (build,usedCharges,extraTechniques,policies,reserves,pausedAutomation)=state;
            (reactionUntil,parryUntil,preciseUntil,preciseReady,priestReady,guidedUntil,surgeReady,longDue,preciseVolley)=clocks;
            Caster.drafter.Drafted=drafted;
            Caster.stances.curStance=oldStance;
            Invalidate();
        }
    }
}
