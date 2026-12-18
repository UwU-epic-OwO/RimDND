using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;
public sealed partial class OriginComp
{
    internal void ProbeNecro(Action<bool,string> check){
        build=new Progression{XP=355000};
        spells=new SpellState();
        Caster.stances.SetStance(new Stance_Mobile());
        toLearn=unprepared=null;
        divineReady=null;
        for(int n=1;n<=7;n++){
            var path=PathClass.Wizard;
            check(Advance(path,build.NeedsTraining(path)?build.AvailableTrainings(path)[0]:"","",n==3?"Evocation":"",null),"Wizard "+n);
        }
        check(NewPages==7 && !AvailablePage(DivineIndex("cure")),"Wizard unlocks");
        for(int i=0;i<Pages.Length;i++)if(AvailablePage(i) && !Learned(i))check(ChangePage(i),"Learn "+Pages[i].name);
        check(BeginSpell("falseLife",1,Caster) && ReleaseSpell() && FalseLifeActive && !BeginSpell("falseLife",1,Caster),"Manual False Life");
        falseLifeEnd=PowerTick;
        ProbeGrave(check);
        var map=Caster.Map;
        var cell=GenAdj.CellsAdjacent8Way(Caster).First(c=>c.Standable(map) && c.GetFirstPawn(map)==null &&
            !c.Fogged(map) && GenSight.LineOfSight(Caster.Position,c,map,true));
        var p=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,map.Tile);
        GenSpawn.Spawn(p,cell,map);
        p.Kill(null);
        var body=p.Corpse;
        var ward=body.GetComp<ReposeComp>();
        int left=SlotsLeft(3);
        if(ModsConfig.AnomalyActive)check(MutantUtility.CanResurrectAsShambler(body,true),"Initially eligible for deadlife");
        check(BeginReturn("animate",3,body),"Start animation");
        ward.Preserve(PowerTick);
        check(!ReleaseSpell() && SlotsLeft(3)==left && !BeginReturn("animate",3,body),"Repose interrupts animation without cost");
        if(ModsConfig.AnomalyActive){
            check(!MutantUtility.CanResurrectAsShambler(body,true),"Deadlife blocked");
            body.DeSpawn();
            check(!p.health.hediffSet.hediffs.Any(h=>h is ReposeWard),"Packed corpse releases map ward");
            GenSpawn.Spawn(body,cell,map);
            check(!MutantUtility.CanResurrectAsShambler(body,true),"Ward restored on drop");
            GasUtility.AddGas(cell,map,GasType.DeadlifeDust,255);
            GasUtility.CorpseGasEffectsTickRare(body);
            check(p.Dead && p.Corpse==body && !p.IsMutant,"Body remains intact in dust");
        }
        ward.Preserve(PowerTick-ReposeComp.Duration);
        if(ModsConfig.AnomalyActive)check(MutantUtility.CanResurrectAsShambler(body,true),"Deadlife after expiry");
        check(BeginReturn("animate",3,body) && ReleaseSpell() && ward.Bound && SlotsLeft(3)==left-1,"Raise sentry");
        var foe=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,map.Tile);
        foe.health.Reset();
        foe.apparel.DestroyAll();
        GenSpawn.Spawn(foe,cell,map);
        check(foe.HostileTo(Caster) && !foe.Downed && foe.Position==body.Position,"Hostile in reach");
        ward.CompTickRare();
        check(foe.Dead || foe.health.hediffSet.hediffs.Any(h=>h is Hediff_Injury or Hediff_MissingPart),"Sentry attack");
        check(BeginReturn("repose",2,body) && ReleaseSpell() && !ward.Bound && p.Dead,"Wizard dispels sentry");
        if(foe.Spawned)foe.DeSpawn();
        if(foe.Corpse?.Spawned==true)foe.Corpse.DeSpawn();
        body.DeSpawn();
    }
}
