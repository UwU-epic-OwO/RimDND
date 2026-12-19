using System;
using System.Linq;
using RimWorld;
using Verse;
using C=RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeWords(Action<bool,string> check){
        var restore=PreviewSorcerer();
        var old=divineReady;
        Pawn foe=null;
        try{
            divineReady=null;
            Caster.stances.SetStance(new Stance_Mobile());
            var map=Caster.Map;
            var cell=GenAdj.CellsAdjacent8Way(Caster).First(c=>c.Standable(map) && c.GetFirstPawn(map)==null &&
                !c.Fogged(map) && GenSight.LineOfSight(Caster.Position,c,map,true));
            foe=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,map.Tile);
            GenSpawn.Spawn(foe,cell,map);
            var c=foe.GetComp<OriginComp>();
            foe.health.Reset();
            c.BondClass(C.Wizard,20);
            check(!c.AvailablePage(DivineIndex("pwk")) && !c.InBook(DivineIndex("pwk")) &&
                c.CastProblem("pwk",9)=="Manual player casting only","No enemy Wizard killing word");
            c.build=null;
            c.Invalidate();
            check(BeginSpell("pws",8,foe) && ReleaseSpell() && c.wordEnd==PowerTick+1440 &&
                foe.stances.stunner.Stunned && spells.Used(8)==1,"Power Word Stun triggers without initial save");
            c.wordNext=PowerTick;
            c.wordDC=1000;
            c.TickWord();
            check(c.wordNext==PowerTick+c.RetryTicks,"Power Word Stun retries based on defender scores");
            c.wordNext=PowerTick;
            c.wordDC=-1000;
            c.TickWord();
            check(c.wordEnd==0,"Power Word Stun save ends pulses");
            build=new Progression{XP=355000};
            for(int n=1;n<=17;n++){
                if(!build.Take(C.Cleric,n==1?Progression.Trainings(C.Cleric)[0]:"","",n==3?"Life":""))
                    throw new Exception("Word cleric "+n);
            }
            Invalidate();
            check(!WordCandidate("pwh",foe),"No Power Word Heal on healthy foe");
            c.wordEnd=PowerTick+360;
            var injury=HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Bruise"),foe,foe.RaceProps.body.corePart);
            injury.Severity=3;
            foe.health.AddHediff(injury);
            foe.health.AddHediff(HediffDefOf.BloodLoss).Severity=.3f;
            var illness=foe.health.AddHediff(DefDatabase<HediffDef>.GetNamed("Flu"));
            check(BeginSpell("pwh",9,foe) && ReleaseSpell() && spells.Used(9)==1 && c.wordEnd==0 &&
                (injury.Severity<=0 || !foe.health.hediffSet.hediffs.Contains(injury)) && !foe.health.hediffSet.HasHediff(HediffDefOf.BloodLoss) &&
                foe.health.hediffSet.hediffs.Contains(illness),"Power Word Heal closes wounds and keeps unrelated illness");
        }finally{
            CancelCast();
            if(foe?.Spawned==true)foe.DeSpawn();
            divineReady=old;
            restore();
        }
    }
}
