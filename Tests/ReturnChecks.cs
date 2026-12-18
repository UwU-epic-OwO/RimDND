using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeReturns(Action<bool,string> check)
    {
        check(WithinReturnWindow("revivify",3600,RotStage.Fresh) && !WithinReturnWindow("revivify",3601,RotStage.Fresh)
            && !WithinReturnWindow("raise",600001,RotStage.Fresh) && !WithinReturnWindow("raise",200,RotStage.Rotting)
            && !WithinReturnWindow("resurrect",3600001,RotStage.Fresh) && !WithinReturnWindow("resurrect",4000,RotStage.Dessicated)
            && WithinReturnWindow("trueReturn",int.MaxValue,RotStage.Dessicated),"Resurrection tier boundaries");
        var old=spells;
        var map=Caster.Map;
        var cell=GenAdj.CellsAdjacent8Way(Caster).First(c=>c.Standable(map) && c.GetFirstPawn(map)==null &&
            !c.Fogged(map) && GenSight.LineOfSight(Caster.Position,c,map,true));
        foreach(string id in new[]{"revivify","raise","resurrect","trueReturn"}){
            spells=new SpellState();
            int rank=Pages[DivineIndex(id)].rank;
            var p=PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist,Faction.OfPlayer,map.Tile);
            p.health.Reset();
            GenSpawn.Spawn(p,cell,map);
            var set=p.health.hediffSet;
            var arms=p.RaceProps.body.AllParts.Where(x=>x.def==BodyPartDefOf.Arm).ToArray();
            var hand=arms[0].parts.First(x=>x.def.defName=="Hand");
            var implant=p.health.AddHediff(DefDatabase<HediffDef>.GetNamed("BionicArm"),arms[0]);
            var heart=p.health.AddHediff(DefDatabase<HediffDef>.GetNamed("BionicHeart"),p.RaceProps.body.AllParts.First(x=>x.def.defName=="Heart"));
            p.health.AddHediff(HediffDefOf.MissingBodyPart,arms[1]);
            if(rank==7){
                var brain=p.health.hediffSet.GetBrain();
                p.health.AddHediff(HediffDefOf.MissingBodyPart,brain);
            }
            if(!p.Dead)p.Kill(null);
            var body=p.Corpse;
            if(rank==7){
                check(p.health.hediffSet.GetBrain()==null && !ReturnPlan(p,false,out _),"Lesser returns reject a missing brain");
                body.TryGetComp<CompRottable>().RotProgress=body.TryGetComp<CompRottable>().PropsRot.daysToRotStart*60000+60;
                check(body.GetRotStage()==RotStage.Rotting && !ReturnTarget("raise",body),"Rotting corpse requires Resurrection");
            }
            if(rank==9){
                var rot=body.TryGetComp<CompRottable>();
                rot.RotProgress=rot.PropsRot.daysToDessicated*60000+60;
                check(body.GetRotStage()==RotStage.Dessicated && !ReturnTarget("resurrect",body),"Skeleton requires True Resurrection");
            }
            int left=SlotsLeft(rank);
            check(ReturnTarget(id,body) && BeginReturn(id,rank,body),"Begin "+id);
            if(rank==9)GameDataSaveLoader.SaveGame("ReturnCheck");
            CancelCast();
            check(p.Dead && SlotsLeft(rank)==left,"Cancel "+id);
            if(id=="revivify"){
                check(BeginReturn(id,rank,body),"Reserve expiring body");
                body.timeOfDeath=PowerTick-3601;
                check(!ReleaseSpell() && SlotsLeft(rank)==left && p.Dead,"Expired corpse refund");
                body.timeOfDeath=PowerTick;
            }
            check(BeginReturn(id,rank,body) && ReleaseSpell() && !p.Dead && p.Spawned && SlotsLeft(rank)==left-1,"Revived "+id);
            check(set.PartIsMissing(hand) && set.hediffs.Contains(implant) && set.hediffs.Contains(heart) && set.PartIsMissing(arms[1])==(rank<7)
                && RegrowthPart(p)==(rank<7?arms[1]:null),"Preserve bionic heart and arm "+id);
            p.DeSpawn();
        }
        spells=old;divineReady=null;
    }
    internal void ProbeReloadReturn(Action<bool,string> check)
    {
        var pawn=spells?.body?.InnerPawn;
        check(CastingSpell && spells.cast=="trueReturn" && pawn?.Dead==true && SlotsLeft(9)==0,
            "Saved body and rank nine reservation");
        check(ReleaseSpell() && !pawn.Dead && pawn.Spawned && SlotsLeft(9)==0 && spells.used[9]==1,
            "Reloaded True Resurrection pays once");
    }
}
