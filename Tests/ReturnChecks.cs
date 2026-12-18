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
            var coat=(Apparel)ThingMaker.MakeThing(ThingDefOf.Apparel_Parka,ThingDefOf.Cloth);
            p.apparel.Wear(coat);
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
            check(coat.WornByCorpse,"Death taints the worn coat before "+id);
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
            if(rank==5){
                var clock=body.GetComp<ReposeComp>();
                var rot=body.GetComp<CompRottable>();
                check(clock!=null && BeginReturn("repose",2,body) && ReleaseSpell() && p.Dead && SlotsLeft(2)==2,
                    "Gentle Repose preserves instead of reviving");
                float before=rot.RotProgress;
                foreach(var comp in body.AllComps)comp.CompTickRare();
                check(rot.RotProgress==before && !rot.disabled && clock.ActiveAt(PowerTick),"Corpse rot paused only for its rot tick");
                rot.disabled=true;
                foreach(var comp in body.AllComps)comp.CompTickRare();
                check(rot.disabled,"Existing rot lock preserved");
                rot.disabled=false;
                int now=PowerTick;
                check(clock.Elapsed(now+600001)==600000 && !clock.ActiveAt(now+600000),"Repose expires after ten days");
                // Five days of preservation should leave the original few seconds
                // available to Revivify, without rewriting the vanilla death date.
                body.timeOfDeath=now-300030;
                var simulated=new ReposeComp();
                simulated.Preserve(now-300000);
                check(WithinReturnWindow("revivify",now-body.timeOfDeath-simulated.Elapsed(now),body.GetRotStage()),
                    "A preserved body retains the remaining Revivify window");
                body.timeOfDeath=now;
                clock=new ReposeComp();clock.Preserve(now);
                clock.Preserve(now+300000);
                check(clock.Elapsed(now+900001)==900000,"Recasting counts overlap only once");
                clock.Preserve(now+960000);
                check(clock.Elapsed(now+970000)==910000,"Gap between preservation spells ages normally");
            }
            int left=SlotsLeft(rank);
            check(ReturnTarget(id,body) && BeginReturn(id,rank,body),"Begin "+id);
            if(rank==9){
                body.GetComp<ReposeComp>().Preserve(PowerTick);
                GameDataSaveLoader.SaveGame("ReturnCheck");
            }
            CancelCast();
            check(p.Dead && SlotsLeft(rank)==left,"Cancel "+id);
            check(coat.WornByCorpse,"Cancellation preserves taint for "+id);
            if(id=="revivify"){
                check(BeginReturn(id,rank,body),"Reserve expiring body");
                body.timeOfDeath=PowerTick-3601;
                check(!ReleaseSpell() && SlotsLeft(rank)==left && p.Dead,"Expired corpse refund");
                check(coat.WornByCorpse,"Expired revival leaves apparel tainted");
                body.timeOfDeath=PowerTick;
            }
            check(BeginReturn(id,rank,body) && ReleaseSpell() && !p.Dead && p.Spawned && SlotsLeft(rank)==left-1,"Revived "+id);
            check(p.apparel.WornApparel.Contains(coat) && p.apparel.WornApparel.All(item=>!item.WornByCorpse),
                "Revival cleans worn apparel for "+id);
            check(!set.hediffs.Any(h=>h is ReposeWard),"No ward after "+id);
            check(set.PartIsMissing(hand) && set.hediffs.Contains(implant) && set.hediffs.Contains(heart) && set.PartIsMissing(arms[1])==(rank<7)
                && RegrowthPart(p)==(rank<7?arms[1]:null),"Preserve bionic heart and arm "+id);
            p.DeSpawn();
        }
        spells=old;divineReady=null;
    }
    internal void ProbeReloadReturn(Action<bool,string> check)
    {
        var pawn=spells?.body?.InnerPawn;
        check(spells.body.GetComp<ReposeComp>().ActiveAt(PowerTick),"Preservation saved on corpse");
        if(ModsConfig.AnomalyActive)check(pawn.health.hediffSet.hediffs.Any(h=>h is ReposeWard),"Reloaded ward");
        check(CastingSpell && spells.cast=="trueReturn" && pawn?.Dead==true && SlotsLeft(9)==0,
            "Saved body and rank nine reservation");
        check(ReleaseSpell() && !pawn.Dead && pawn.Spawned && SlotsLeft(9)==0 && spells.used[9]==1,
            "Reloaded True Resurrection pays once");
        check(!pawn.health.hediffSet.hediffs.Any(h=>h is ReposeWard),"No ward after reloaded return");
    }
}
