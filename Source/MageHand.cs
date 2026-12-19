using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    int HandLimit=>PathIs(PathClass.Fighter,18,"Psi Warrior")?25:Trickster(3)?10:5;
    int HandCount(Thing item){
        if(!Caster.Spawned || item?.Spawned!=true || item.Map!=Caster.Map ||
           item.def.category!=ThingCategory.Item || !item.def.EverHaulable || item is Corpse ||
           item.IsForbidden(Faction.OfPlayer) || item.IsForbidden(Caster) || item.Map.reservationManager.IsReserved(item) ||
           item.Position==Caster.Position || item.Position.Fogged(item.Map) ||
           !Caster.Position.InHorDistOf(item.Position,12f) || item.IsBurning() ||
           !GenSight.LineOfSight(Caster.Position,item.Position,item.Map,true))return 0;
        float mass=item.GetStatValue(StatDefOf.Mass);
        float limit=HandLimit;
        if(!(mass>=0 && mass<=limit))return 0;
        return mass*item.stackCount<=limit ? item.stackCount : (int)(limit/mass);
    }

    IntVec3 HandLanding(Thing item){
        var map=Caster.Map;
        foreach(var cell in GenRadial.RadialCellsAround(Caster.Position,1.5f,true)){
            if(cell!=item.Position && cell.InBounds(map) && cell.Standable(map) &&
               !cell.Fogged(map) && !cell.ContainsStaticFire(map) && cell.GetEdifice(map)==null &&
               (cell==Caster.Position || GenSight.LineOfSight(Caster.Position,cell,map,true)) &&
               !cell.GetThingList(map).Any(t=>t.def.category==ThingCategory.Item))return cell;
        }
        return IntVec3.Invalid;
    }

    void AimHand()=>Find.Targeter.BeginTargeting(new TargetingParameters{
        canTargetPawns=false,canTargetBuildings=false,canTargetItems=true,
        validator=t=>HandCount(t.Thing)>0 && HandLanding(t.Thing).IsValid
    },t=>BeginHand(t.Thing));

    bool BeginHand(Thing item){
        if(CastProblem("hand",0)!=null || HandCount(item)==0 || !HandLanding(item).IsValid)return false;
        var s=Ledger;
        s.cast="hand";s.rank=0;s.handItem=item;s.destination=item.Position;s.origin=Caster.Position;
        PlanMeta("hand",0);
        int ticks=Warmup("hand",0);
        s.release=PowerTick+ticks;
        Caster.stances.SetStance(new SpellWarmup(ticks,Caster){focusTarg=item});
        Cue(BattleCue.Focus);
        return true;
    }

    bool ReleaseHand(){
        var item=spells.handItem;
        int count=HandCount(item);
        if(count==0 || item.Position!=spells.destination || CastProblem("hand",0,true)!=null){
            CancelCast();
            return false;
        }
        var landing=HandLanding(item);
        var source=item.Position;
        CancelCast(landing.IsValid);
        if(!landing.IsValid)return false;
        var parcel=item.SplitOff(count);
        if(parcel.Spawned)parcel.DeSpawn();
        if(!GenPlace.TryPlaceThing(parcel,landing,Caster.Map,ThingPlaceMode.Direct)){
            if(parcel==item || !item.TryAbsorbStack(parcel,true))
                GenSpawn.Spawn(parcel,source,Caster.Map);
            return false;
        }
        if(Trickster(13))handDistractionEnd=PowerTick+600;
        (divineReady??=new())["hand"]=PowerTick+120;
        CombatFeedback.Play(BattleCue.Dash,landing.ToVector3Shifted(),Caster.Map);
        return true;
    }
}
