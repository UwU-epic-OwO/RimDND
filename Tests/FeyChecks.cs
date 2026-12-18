using System;
using System.Linq;
using System.Reflection;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeFey(Action<bool,string> check){
        int left=SlotsLeft(3);
        check(!HasFey && BeginSpell("fey",3,Caster) && ReleaseSpell() && HasFey,"Summon Fey");
        var spirit=fey;
        check(spirit.Spawned && spirit.Map==Caster.Map && !spirit.IsColonist && spirit.needs.mood==null,"Fey outside colony census");
        foreach(var name in new[]{"Growing","PlantCutting","Firefighter","BasicWorker","Hauling","Cleaning"}){
            var work=DefDatabase<WorkTypeDef>.GetNamed(name);
            check(!spirit.WorkTypeIsDisabled(work) && spirit.workSettings.WorkIsActive(work),"Fey enables "+name);
        }
        check(spirit.skills.GetSkill(SkillDefOf.Plants).Level==12 && !spirit.WorkTagIsDisabled(WorkTags.Violent),"Fey skills and combat");
        var draft=spirit.GetGizmos().OfType<Command_Toggle>().First();
        draft.toggleAction();
        check(spirit.Drafted,"Draft fey");
        draft.toggleAction();
        check(!BeginSpell("fey",3,Caster) && !SummonFey() && fey==spirit && SlotsLeft(3)==left-1,"One fey per Wizard");
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
        var expiry=typeof(SummonedPawn).GetField("expires",flags);
        check((int)expiry.GetValue(spirit)==GenTicks.TicksGame+15000,"Fey lasts six hours");
        expiry.SetValue(spirit,GenTicks.TicksGame);
        typeof(SummonedPawn).GetMethod("TickInterval",flags).Invoke(spirit,new object[]{1});
        check(spirit.Destroyed && spirit.Corpse==null && fey==null,"Fey expires without corpse");
        check(SummonFey(),"Replace expired fey");
        fey.GetGizmos().OfType<Command_Action>().Single(g=>g.defaultLabel=="Dismiss").action();
        check(!HasFey,"Dismiss fey");
    }
}
