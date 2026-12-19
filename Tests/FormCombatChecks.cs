using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeFormCombat(Action<bool,string> check){
        var p=Caster;
        var original=p.equipment.Primary;
        var weapon=original??(ThingWithComps)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("Gun_AssaultRifle"));
        if(original==null)p.equipment.AddEquipment(weapon);
        var saved=p.verbTracker.AllVerbs.Select(v=>(v,v.tool,v.verbProps,v.maneuver)).ToArray();
        try{
            check(AssumeInnateForm("Bear_Grizzly",1800),"Enter innate bear form");
            check(p.equipment.Primary==null && p.inventory.Contains(weapon),"Bear stows held weapon");
            var verbs=p.meleeVerbs.GetUpdatedAvailableVerbsList(false);
            check(verbs.Any(e=>e.verb.tool?.power==17 && e.verb.maneuver.defName=="Scratch") &&
                verbs.Any(e=>e.verb.tool?.power==23.6f && e.verb.maneuver.defName=="Bite"),"Native bear claws and bite available");
            check(p.TryGetAttackVerb(null)?.IsMeleeAttack==true,"Bear cannot select rifle");
            EndForm();
            check(p.equipment.Primary==weapon && !p.inventory.Contains(weapon),"Weapon restored by identity");
            check(saved.All(x=>x.v.tool==x.tool && x.v.verbProps==x.verbProps && x.v.maneuver==x.maneuver),"Recover natural verbs");
            check(StartForm("mistForm","Mist",p,1800),"Enter mist");
            check(p.equipment.Primary==null && p.WorkTagIsDisabled(WorkTags.Violent) &&
                p.verbTracker.AllVerbs.Where(v=>v is Verb_MeleeAttackDamage).All(v=>v.tool?.power==0),"Mist cannot fight");
            EndForm();
            check(p.equipment.Primary==weapon,"Mist returns original weapon");
        }finally{
            ClearForms();
            if(original==null){
                if(p.equipment.Primary==weapon)p.equipment.Remove(weapon);
                if(p.inventory.Contains(weapon))p.inventory.innerContainer.Remove(weapon);
                weapon.Destroy();
            }
        }
    }
}
