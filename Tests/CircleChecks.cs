using System;
using System.Linq;
using System.Reflection;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RimDND;

internal sealed partial class CharacterSheet
{
    internal static void ShowCircle(Pawn p)=>BookFor(p).ShowSchool("Conjuration","circle");
}

public sealed partial class OriginComp
{
    TransitCircle demo;
    void ProbeCircle(Action<bool,string> check){
        var map=Caster.Map;
        var town=Find.WorldObjects.Settlements.First(s=>WorldDestinations.Problem(map.Tile,s.Tile,true)==null);
        var wild=WorldDestinations.Nearby(map.Tile);
        var cell=GenRadial.RadialCellsAround(Caster.Position,6,false).Last(c=>TransitCircle.CanPlace(Caster,c));
        int left=SlotsLeft(5);
        check(!StartJourney(true,wild,cell) && SlotsLeft(5)==left,"No circle to wilderness");
        check(StartJourney(true,town.Tile,cell) && ReleaseSpell(),"Cast circle to settlement "+CastProblem("circle",5));
        demo=map.listerThings.ThingsOfDef(ThingDef.Named("RimRealms_Circle")).OfType<TransitCircle>().Single();
        check(demo.charged && !demo.bound && SlotsLeft(5)==left-1 && demo.Problem()!=null && demo.GetGizmos().Any(),"Circle needs a load");
        var cargo=ThingMaker.MakeThing(ThingDefOf.Steel);
        cargo.stackCount=25;
        check(demo.Hold.innerContainer.TryAdd(cargo,false),"Load supplies");
        demo.Unload();
        check(cargo.Spawned && cargo.stackCount==25,"Cancel returns cargo");
        cargo.Destroy();
        check(WorldObjectDefOf.Caravan.comps.Any(c=>c.compClass==typeof(CaravanMagic)),"Caravan spell controls registered");
        var second=GenRadial.RadialCellsAround(Caster.Position,6,false).First(c=>TransitCircle.CanPlace(Caster,c));
        var traveler=PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist,Faction.OfPlayer,map.Tile);
        var caster=traveler.GetComp<OriginComp>();
        caster.build=build;
        caster.spells=new SpellState();
        GenSpawn.Spawn(traveler,second,map);
        var point=TransitCircle.Place(traveler,second,wild,true);
        TransporterUtility.InitiateLoading(new[]{point.Hold});
        traveler.DeSpawn();
        check(point.Hold.innerContainer.TryAdd(traveler,false),"Board world caster");
        var baggage=ThingMaker.MakeThing(ThingDefOf.Steel);
        baggage.stackCount=500;
        check(point.Hold.innerContainer.TryAdd(baggage,false) && point.Problem()!=null &&
            !point.Depart() && caster.SlotsLeft(7)==1,"Overload protects slot");
        baggage.stackCount=2;
        check(point.Problem()==null,"Ready for world journey "+point.Problem());
        check(point.Depart() && caster.SlotsLeft(7)==0,"World Teleport departure");
        var party=traveler.GetCaravan();
        check(party?.Spawned==true && party.Tile.Layer==map.Tile.Layer && traveler.inventory.innerContainer.Contains(baggage),"Caravan holds cargo");
        check(party.GetGizmos().OfType<Command_Action>().Any(a=>a.defaultLabel?.StartsWith("Teleport")==true),"World Teleport gizmo");
        caster.spells=new SpellState();
        caster.divineReady=null;
        var magic=party.GetComponent<CaravanMagic>();
        check(magic.Start(traveler,map.Tile),"Caravan starts return cast");
        typeof(CaravanMagic).GetField("due",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).SetValue(magic,GenTicks.TicksGame);
        magic.CompTick();
        check(traveler.Map==map && caster.SlotsLeft(7)==0 && !baggage.Destroyed,"Caravan teleports home with supplies");
        traveler.Destroy();
        Find.Selector.ClearSelection();
        Find.Selector.Select(Caster);
    }
    void ProbeDestinationUI(Action<bool,string> check){
        var home=Caster.Map.Tile;
        var tile=WorldDestinations.Nearby(home);
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var t=Find.WorldTargeter;
        var info=new GlobalTargetInfo(tile);
        WorldDestinations.Choose(home,false,_=>{});
        var text=(Func<GlobalTargetInfo,TaggedString>)typeof(WorldTargeter).GetField("extraLabelGetter",flags).GetValue(t);
        check(text(info).ToString().Contains(WorldDestinations.Odds(tile)+"%"),"Preview includes actual odds");
        var action=(Func<GlobalTargetInfo,bool>)typeof(WorldTargeter).GetField("action",flags).GetValue(t);
        check(action(info),"Confirm target");
        var box=Find.WindowStack.WindowOfType<PassageWindow>();
        check(box!=null && box.Accuracy.Contains(WorldDestinations.Odds(tile)+"%"),"Confirmation includes actual odds");
        t.StopTargeting();
    }
    internal void PreviewCircle(){
        Find.Selector.ClearSelection();
        Find.Selector.Select(demo);
        Find.CameraDriver.SetRootPosAndSize(demo.DrawPos,11f);
    }
    internal void PreviewLoad()=>demo.LoadParty();
    internal void CheckLoading(Action<bool,string> check){
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var dialog=Find.WindowStack.WindowOfType<Dialog_LoadTransporters>();
        var type=typeof(Dialog_LoadTransporters);
        var entries=(List<TransferableOneWay>)type.GetField("transferables",flags).GetValue(dialog);
        var pawn=entries.First(e=>e.AnyThing==Caster);
        pawn.AdjustTo(1);
        type.GetMethod("CountToTransferChanged",flags).Invoke(dialog,null);
        check((bool)type.GetMethod("TryAccept",flags).Invoke(dialog,null) &&
            demo.Hold.LoadingInProgressOrReadyToLaunch && demo.Hold.AnythingLeftToLoad,"Vanilla loading orders");
        demo.Unload();
        check(!demo.Hold.LoadingInProgressOrReadyToLaunch,"Stop circle loading");
    }
    internal void ClearPreview(){
        Find.WindowStack.WindowOfType<Dialog_LoadTransporters>()?.Close();
        Find.Selector.ClearSelection();
        demo.Destroy();
        demo=null;
    }
}
