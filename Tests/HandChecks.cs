using System;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeHand(Action<bool,string> check){
        var map=Caster.Map;
        var cell=GenRadial.RadialCellsAround(Caster.Position,12,false).First(c=>
            c.InBounds(map) && !c.InHorDistOf(Caster.Position,2) && c.Standable(map) &&
            !c.Fogged(map) && c.GetEdifice(map)==null && !c.ContainsStaticFire(map) &&
            !c.GetThingList(map).Any(t=>t.def.category==ThingCategory.Item) &&
            GenSight.LineOfSight(Caster.Position,c,map,true));
        var steel=ThingMaker.MakeThing(ThingDefOf.Steel);
        steel.stackCount=50;
        GenSpawn.Spawn(steel,cell,map);
        steel.SetForbidden(true);
        check(!BeginHand(steel),"Mage Hand respects forbidden stacks");
        steel.SetForbidden(false);
        var job=JobMaker.MakeJob(JobDefOf.Goto,cell);
        check(BeginHand(steel) && map.reservationManager.Reserve(Caster,job,steel) &&
              !ReleaseSpell() && steel.Position==cell && steel.stackCount==50,"Mage Hand rechecks reservations");
        map.reservationManager.Release(steel,Caster,job);
        var landing=HandLanding(steel);
        int slots=SlotsLeft(1);
        check(BeginHand(steel) && Caster.stances.curStance is SpellWarmup && ReleaseSpell(),"Mage Hand retrieves steel");
        var parcel=landing.GetThingList(map).Single(t=>t.def==ThingDefOf.Steel);
        float mass=steel.GetStatValue(StatDefOf.Mass);
        check(parcel.stackCount*mass<=5 && (parcel.stackCount+1)*mass>5 &&
              steel.Position==cell && steel.stackCount+parcel.stackCount==50 &&
              landing.InHorDistOf(Caster.Position,1.5f) && SlotsLeft(1)==slots,"Mage Hand conserves steel and slots");
        parcel.Destroy();
        divineReady.Remove("hand");
        steel.stackCount=1;
        check(BeginHand(steel) && ReleaseSpell() && steel.Spawned && steel.Position==landing,
              "Mage Hand moves an entire stack");
        steel.Destroy();
        divineReady.Remove("hand");
    }
}
