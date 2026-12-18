using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    void CheckGateOrders(Action<bool,string> check,Pawn passenger){
        var a=focusField.entrance;
        var b=focusField.exit;
        check(a!=null && b!=null && Linked(a) && Linked(b) && a.Source==this && b.Source==this &&
            a.Position==focusField.gateOrigin && b.Position==focusField.center,"Both gate endpoints linked");
        if(passenger==Caster)return; // Reload probe is mid-cast.
        check(a.GetFloatMenuOptions(Caster).Any(o=>!o.Disabled) &&
            b.GetFloatMenuOptions(Caster).Any() && !a.GetFloatMenuOptions(passenger).Any(),
            "Gate orders for mobile allies only");
        var original=passenger.Position;
        var cargo=ThingMaker.MakeThing(ThingDefOf.Steel);
        GenSpawn.Spawn(cargo,original,Caster.Map);
        try{
            RoundTrip(cargo);
        }finally{
            if(!cargo.Destroyed)cargo.Destroy();
        }
        RoundTrip(passenger);
        void RoundTrip(Thing load){
            var carry=Caster.carryTracker;
            load.DeSpawn();
            check(carry.TryStartCarry(load),"Collect gate passenger or cargo");
            check(EnterPortal(a,Caster) && Caster.Position==b.Position && carry.CarriedThing==load &&
                EnterPortal(b,Caster) && Caster.Position==a.Position && carry.CarriedThing==load,
                "Gate preserves carried "+load.def.defName);
            check(carry.TryDropCarriedThing(original,ThingPlaceMode.Direct,out _),"Unload after gate");
        }
    }
}
