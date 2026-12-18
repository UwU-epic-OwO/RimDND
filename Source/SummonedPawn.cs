using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimDND;

// Temporary actors share the native player-controlled subhuman path. The
// original corpse, its implants and its inventory never become the servant.
public sealed class SummonedPawn : Pawn
{
    Corpse anchor;
    int expires;
    bool dissolving;
    const string Kind="RimRealms_BoundDead";

    internal static SummonedPawn Raise(Pawn caster,Corpse body,int expiry)
    {
        var request=new PawnGenerationRequest(PawnKindDef.Named(Kind),caster.Faction,
            tile:body.Map.Tile,forceGenerateNewPawn:true,canGeneratePawnRelations:false,
            mustBeCapableOfViolence:true,allowPregnant:false,allowFood:false,allowAddictions:false,
            fixedBiologicalAge:30,fixedGender:body.InnerPawn.gender,forceNoBackstory:true,
            forbidAnyTitle:true,forceNoGear:true);
        var pawn=(SummonedPawn)PawnGenerator.GeneratePawn(request);
        pawn.anchor=body;
        pawn.expires=expiry;
        pawn.Name=new NameSingle("Thrall "+(pawn.thingIDNumber%1000));
        MutantUtility.SetPawnAsMutantInstantly(pawn,DefDatabase<MutantDef>.GetNamed(Kind),RotStage.Fresh);
        // Core only filters subhumans out of its census with Anomaly active.
        // An ancient spirit is on loan, so use guest status on Core maps.
        if(!ModsConfig.AnomalyActive)pawn.guest.SetGuestStatus(Faction.OfAncients);
        pawn.skills.GetSkill(SkillDefOf.Melee).Level=8;
        pawn.skills.GetSkill(SkillDefOf.Shooting).Level=6;
        GenSpawn.Spawn(pawn,body.Position,body.Map);
        return pawn;
    }

    public override void SpawnSetup(Map map,bool respawningAfterLoad)
    {
        base.SpawnSetup(map,respawningAfterLoad);
        drafter??=new Pawn_DraftController(this);
        workSettings??=new Pawn_WorkSettings(this);
        workSettings.EnableAndInitializeIfNotAlreadyInitialized();
        foreach(var work in DefDatabase<WorkTypeDef>.AllDefsListForReading){
            int priority=work==WorkTypeDefOf.Hauling?1:work==WorkTypeDefOf.Cleaning?2:0;
            if(!WorkTypeIsDisabled(work))workSettings.SetPriority(work,priority);
        }
    }

    public override void ExposeData(){
        base.ExposeData();
        Scribe_References.Look(ref anchor,"rrAnchor");
        Scribe_Values.Look(ref expires,"rrExpires");
    }
    public override string GetInspectString()=>base.GetInspectString()+$"\nAnimate Dead · {Math.Max(0,expires-GenTicks.TicksGame)/2500f:0.#} h left";
    protected override void TickInterval(int delta){
        if(anchor==null || anchor.Destroyed || anchor.GetComp<ReposeComp>() is not {Bound:true} binding ||
           binding.Servant!=this || GenTicks.TicksGame>=expires || Downed || Faction!=Faction.OfPlayer){
            Dissolve();
            return;
        }
        base.TickInterval(delta);
    }
    public override void Kill(DamageInfo? dinfo,Hediff exactCulprit=null)=>Dissolve();

    internal void Dissolve(){
        if(dissolving || Destroyed)return;
        dissolving=true;
        if(anchor!=null && !anchor.Destroyed && anchor.GetComp<ReposeComp>() is ReposeComp binding && binding.Servant==this)
            binding.Unbind();
        if(MapHeld!=null){
            var cell=PositionHeld;
            if(Spawned)jobs?.StopAll();
            if(carryTracker?.CarriedThing!=null)carryTracker.TryDropCarriedThing(cell,ThingPlaceMode.Near,out _);
            equipment?.DropAllEquipment(cell,false);
            apparel?.DropAll(cell,false);
            inventory?.DropAllNearPawn(cell,false);
            if(Spawned)CombatFeedback.Play(BattleCue.Release,DrawPos,Map,false);
        }
        // Vanishing skips Pawn.Kill, corpse creation and death memories. Clean
        // apparel stays clean and already tainted gear retains its own history.
        Destroy(DestroyMode.Vanish);
    }

    internal bool CanEquip(Thing item)=>item!=null && item.Spawned && item.Map==Map && !item.Position.Fogged(Map) &&
        (item is Apparel ? ApparelUtility.HasPartsToWear(this,item.def) : item.def.IsWeapon && item.def.equipmentType==EquipmentType.Primary) &&
        this.CanReserveAndReach(item,PathEndMode.Touch,Danger.Deadly);
    internal bool OrderGear(Thing item)=>CanEquip(item) && jobs.TryTakeOrderedJob(
        JobMaker.MakeJob(item is Apparel?JobDefOf.Wear:JobDefOf.Equip,item),JobTag.Misc);
    public override IEnumerable<Gizmo> GetGizmos(){
        if(!Spawned || Faction!=Faction.OfPlayer || Downed)yield break;
        // Pawn.GetGizmos also requests a DLC-specific entity codex entry.
        yield return new Command_Toggle{
            defaultLabel=Drafted?"Undraft":"Draft",defaultDesc="Take direct control or resume hauling and cleaning.",
            icon=FeatureArt.Atlas,iconTexCoords=FeatureArt.UV(FeatureArt.Attack),
            hotKey=KeyBindingDefOf.Command_ColonistDraft,isActive=()=>Drafted,
            toggleAction=()=>drafter.Drafted=!Drafted
        };
        foreach(var g in PawnAttackGizmoUtility.GetAttackGizmos(this))yield return g;
        foreach(var g in equipment.GetGizmos())yield return g;
        yield return new Command_Action{
            defaultLabel="Equip gear",defaultDesc="Choose clothing, armor or a weapon on the ground.",
            icon=FeatureArt.Atlas,iconTexCoords=FeatureArt.UV(FeatureArt.Armor),
            action=()=>Find.Targeter.BeginTargeting(new TargetingParameters{canTargetItems=true,
                canTargetPawns=false,canTargetBuildings=false,validator=t=>CanEquip(t.Thing)},t=>OrderGear(t.Thing))
        };
        yield return new Command_Action{
            defaultLabel="Dismiss",defaultDesc="End the binding and drop all equipment here.",
            icon=FeatureArt.Atlas,iconTexCoords=FeatureArt.UV(FeatureArt.Recovery),action=Dissolve
        };
    }
}
