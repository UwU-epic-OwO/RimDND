using System;
using System.Linq;
using System.Reflection;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeEarth(Action<bool,string> check){
        int left=SlotsLeft(4);
        check(!HasEarth && BeginSpell("earth",4,Caster) && ReleaseSpell() && HasEarth,"Summon Elemental");
        var spirit=earth;
        check(spirit.Spawned && spirit.Map==Caster.Map && !spirit.IsColonist && spirit.needs.mood==null,"Earth outside colony census");
        foreach(var name in new[]{"Mining","Construction","Firefighter","BasicWorker","Hauling","Cleaning"}){
            var work=DefDatabase<WorkTypeDef>.GetNamed(name);
            check(!spirit.WorkTypeIsDisabled(work) && spirit.workSettings.WorkIsActive(work),"Earth enables "+name);
        }
        check(spirit.skills.GetSkill(SkillDefOf.Construction).Level==12 && !spirit.WorkTagIsDisabled(WorkTags.Violent),"Earth skills and combat");
        check(spirit.skills.GetSkill(SkillDefOf.Mining).Level==14 && spirit.skills.GetSkill(SkillDefOf.Melee).Level==12,"Elemental mining and melee");
        check(spirit.GetStatValue(StatDefOf.ArmorRating_Sharp)>=0.6f && spirit.GetStatValue(StatDefOf.ArmorRating_Blunt)>=0.4f,"Stone armor");
        var draft=spirit.GetGizmos().OfType<Command_Toggle>().First();
        draft.toggleAction();
        check(spirit.Drafted,"Draft earth");
        draft.toggleAction();
        check(!BeginSpell("earth",4,Caster) && !SummonEarth() && earth==spirit && SlotsLeft(4)==left-1,"One earth per Wizard");
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var expiry=typeof(SummonedPawn).GetField("expires",flags);
        check((int)expiry.GetValue(spirit)==GenTicks.TicksGame+15000,"Earth lasts six hours");
        var gun=(ThingWithComps)ThingMaker.MakeThing(ThingDef.Named("Gun_Autopistol"));
        spirit.equipment.AddEquipment(gun);
        expiry.SetValue(spirit,GenTicks.TicksGame);
        typeof(SummonedPawn).GetMethod("TickInterval",flags).Invoke(spirit,new object[]{1});
        check(spirit.Destroyed && spirit.Corpse==null && earth==null,"Earth expires without corpse");
        check(gun.Spawned && gun.Map==Caster.Map,"Elemental drops its weapon");
        gun.Destroy();
        check(SummonEarth(),"Replace expired earth elemental");
        earth.GetGizmos().OfType<Command_Action>().Single(g=>g.defaultLabel=="Dismiss").action();
        check(!HasEarth,"Dismiss earth");
    }
}
