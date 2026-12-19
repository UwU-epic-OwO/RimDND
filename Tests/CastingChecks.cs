using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeCasting(Action<bool,string> check){
        var old=spells;
        spells=new SpellState();
        var map=Caster.Map;
        var cell=GenAdj.CellsAdjacent8Way(Caster).First(c=>c.Standable(map) && c.GetFirstPawn(map)==null &&
            !c.Fogged(map) && GenSight.LineOfSight(Caster.Position,c,map,true));
        var patient=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,map.Tile);
        try{
            GenSpawn.Spawn(patient,cell,map);
            patient.health.Reset();
            var testCaster=patient.GetComp<OriginComp>();
            foreach(var arm in patient.RaceProps.body.AllParts.Where(part=>part.def==BodyPartDefOf.Arm))
                patient.health.AddHediff(HediffDefOf.MissingBodyPart,arm);
            check(testCaster.ComponentProblem("word")==null && testCaster.ComponentProblem("cure")!=null,"Speaking without arms");
            patient.health.Reset();
            check(testCaster.AssumeInnateForm("Hare",2500),"Injury test hare");
            patient.TakeDamage(new DamageInfo(DamageDefOf.Blunt,6));
            check(!testCaster.HasForm && !patient.Downed && !patient.health.hediffSet.hediffs.OfType<Hediff_Injury>().Any(),"Form depletion prevents a native wound");
            check(testCaster.AssumeInnateForm("Bear_Grizzly",2500),"Non-injury downing test bear");
            patient.health.AddHediff(HediffDefOf.Anesthetic);
            check(!testCaster.HasForm && patient.health.hediffSet.HasHediff(HediffDefOf.Anesthetic),"Real downing reverts without removing anesthetic");
            check(patient.Downed,"Downed hostile patient");
            var bruise=HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Bruise"),patient,patient.RaceProps.body.corePart);
            bruise.Severity=4;
            patient.health.AddHediff(bruise);
            check(ManualTarget("word",patient) && !DivineTarget("word",patient,true) && !ManualTarget("bless",patient),"Manual enemy care only");
            check(CastingSpeed("word",.7f,0)==.7f && CastingSpeed("cure",.7f,0)==0 && CastingSpeed("bolt",1,.5f)==.5f,"Voice and gesture limits");
            check(BeginSpell("word",1,patient),"Begin hostile treatment");
            silenceEnd=PowerTick+100;
            check(!ReleaseSpell() && SlotsLeft(1)==4 && !BeginSpell("word",1,patient),"Silence disrupts speech before and during cast");
            silenceEnd=0;
            Caster.stances.SetStance(new Stance_Mobile());
            check(CastProblem("massWord",3)==null,"Group heal ready "+CastProblem("massWord",3)+" "+Caster.stances.curStance);
            check(DivineTarget("massWord",patient,false),$"Group heal valid patient={Patient(patient)} eligible={Eligible("massWord",patient)} position={InCastPosition("massWord",patient)}");
            check(BeginSpell("massWord",3,patient),"Begin group heal");
            check(ReleaseSpell(),"Release group heal");
            check(WorstWound(patient)==null,"Explicit enemy receives group heal "+WorstWound(patient)?.Severity);
            patient.Kill(null);
            var body=patient.Corpse;
            while(spells.Used(2)<Capacity(2))PaySlot(2);
            check(!BeginReturn("repose",2,body) && BeginReturn("repose",0,body) &&
                spells.release-PowerTick==Warmup("repose",0) && ReleaseSpell() && body.GetComp<ReposeComp>().ActiveAt(PowerTick),"Ritual without slots");
        }finally{
            if(patient.Spawned)patient.DeSpawn();
            if(patient.Corpse?.Spawned==true)patient.Corpse.DeSpawn();
            spells=old;divineReady=null;silenceEnd=0;
        }
    }
}
