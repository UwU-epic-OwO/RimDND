using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeRestoration(Action<bool,string> check)
    {
        var old=spells;
        var ready=divineReady;
        var p=PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist,Faction.OfPlayer,Caster.Map.Tile);
        try{
            p.health.Reset();
            GenSpawn.Spawn(p,Caster.Position,Caster.Map);
            spells=new SpellState();divineReady=null;
            var set=p.health.hediffSet;
            Hediff Add(string id,BodyPartRecord part=null)=>p.health.AddHediff(DefDatabase<HediffDef>.GetNamed(id),part);
            var arm=p.RaceProps.body.AllParts.First(x=>x.def==BodyPartDefOf.Arm);
            var bionic=Add("BionicArm",arm);
            var blood=Add("BloodLoss");
            blood.Severity=.32f;
            var flu=Add("Flu");
            var toxic=Add("ToxicBuildup");toxic.Severity=.28f;
            var cold=Add("Hypothermia");cold.Severity=.29f;
            var back=Add("BadBack",p.RaceProps.body.AllParts.First(x=>x.def.defName=="Spine"));
            var age=p.ageTracker.AgeBiologicalTicks;
            check(!CanMend("word",p) && !CanMend("cure",p) && !CanMend("spare",p),"Normal healing ignores non-wound conditions");
            check(BeginSpell("restore",2,p,remedy:flu.loadID) && ReleaseSpell() && !set.hediffs.Contains(flu) &&
                set.hediffs.Contains(toxic) && set.hediffs.Contains(blood),"Only selected disease is cured");
            var before=p.GetStatValue(StatDefOf.ToxicResistance);
            check(BeginSpell("antidote",2,p) && ReleaseSpell() && !set.hediffs.Contains(toxic) &&
                Math.Abs(p.GetStatValue(StatDefOf.ToxicResistance)-(.5f+.5f*before))<.01f,"Ward halves remaining toxin exposure");
            int Funds()=>Caster.Map.listerThings.ThingsOfDef(ThingDefOf.Silver).Sum(t=>t.stackCount)+
                10*Caster.Map.listerThings.ThingsOfDef(ThingDefOf.Gold).Sum(t=>t.stackCount);
            int initial=Funds();
            check(BeginSpell("greater",5,p,remedy:back.loadID) && ReleaseSpell() && !set.hediffs.Contains(back) &&
                set.hediffs.Contains(cold) && age==p.ageTracker.AgeBiologicalTicks,"Bad back cured without rejuvenation");
            divineReady=null;
            check(Funds()==initial-100,"Greater Restoration spends exactly once");
            int left=SlotsLeft(5);
            check(BeginSpell("greater",5,p,remedy:cold.loadID),"Target hypothermia");
            p.health.RemoveHediff(cold);
            var scar=(Hediff_Injury)Add("Cut",p.RaceProps.body.corePart);
            scar.Severity=3;
            scar.TryGetComp<HediffComp_GetsPermanent>().IsPermanent=true;
            check(!ReleaseSpell() && left==SlotsLeft(5) && set.hediffs.Contains(scar),"Resolved condition refunds without redirect");
            check(Funds()==initial-100,"Failed restoration consumes nothing");
            check(BeginSpell("heal",6,p) && ReleaseSpell() && !set.hediffs.Contains(blood) &&
                set.hediffs.Contains(scar) && set.hediffs.Contains(bionic),"Heal clears blood loss and preserves scar and hardware");
            check(BeginSpell("greater",5,p) && ReleaseSpell() && !set.hediffs.Contains(scar) &&
                set.hediffs.Contains(bionic),"Greater Restoration removes one natural scar");
            divineReady=null;spells=new SpellState();
            cold=Add("Hypothermia");cold.Severity=.25f;
            check(BeginSpell("greater",5,p) && ReleaseSpell() && !set.hediffs.Contains(cold),"Treat exposure without changing weather");
            var fever=Add("Malaria");
            toxic=Add("ToxicBuildup");toxic.Severity=.14f;
            check(BeginSpell("massHeal",9,p) && ReleaseSpell() && !set.hediffs.Contains(fever) &&
                !set.hediffs.Contains(toxic) && set.hediffs.Contains(bionic),"Mass Heal treats disease and poison");
        }finally{
            if(p.Spawned)p.DeSpawn();
            spells=old;divineReady=ready;
        }
    }
}
