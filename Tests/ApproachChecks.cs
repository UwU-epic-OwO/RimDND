using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal bool WebActive=>focusField?.id=="web";
    internal void ProbeApproach(Action<bool,string> check)
    {
        var map=Caster.Map;
        var origin=Caster.Position;
        float range=ManualRange("bolt");
        var far=GenRadial.RadialCellsAround(origin,range+5,false)
            .First(c=>!origin.InHorDistOf(c,range) && SafeCell(c) && GenSight.LineOfSight(origin,c,map,true));
        var near=GenRadial.RadialCellsAround(origin,5,false)
            .First(c=>SafeCell(c) && GenSight.LineOfSight(origin,c,map,true));
        var beast=PawnGenerator.GeneratePawn(DefDatabase<PawnKindDef>.GetNamed("Muffalo"),null,map.Tile);
        var previous=spells;
        bool wasDrafted=Caster.Drafted;
        try{
            Caster.stances.SetStance(new Stance_Mobile());
            spells=new SpellState();
            GenSpawn.Spawn(beast,far,map);
            check(OrderCast("bolt",0,beast) && Approaching && !CastingSpell &&
                Caster.CurJob.targetA.Cell.InHorDistOf(far,range),"Walk to bolt range before warmup");
            Caster.jobs.StopAll();
            check(!Approaching && !CastingSpell && spells.boltReady==0,"Override clears pending approach");
            Caster.drafter.Drafted=false;
            check(SummonFamiliar(),"Familiar before journey");
            var webCenter=GenRadial.RadialCellsAround(origin,14,false).First(c=>!origin.InHorDistOf(c,8) && GroundTarget("web",c));
            check(BeginGround("web",2,webCenter) && ReleaseSpell(),"Web before journey");
            check(OrderCast("bolt",0,beast) && Approaching,"Undrafted approach");
            check(SummonServant(),"Summon before journey save");
            beast.stances.stunner.StunFor(900,Caster);
            GameDataSaveLoader.SaveGame("JourneyCheck");
            unseenServant.Dissolve();
            familiar.Destroy();
            EndConcentration();
            divineReady=null;
            beast.Position=near;
            beast.Notify_Teleported();
            for(int i=0;i<4 && Approaching && !CastingSpell;i++)Caster.jobs.curDriver.DriverTick();
            check(CastingSpell && spells.target==beast && spells.origin==origin,"Begin warmup when target enters range");
            Caster.jobs.StopAll();
            check(!CastingSpell && spells.boltReady==0,"Interrupt before release without cooldown");
        }
        finally{
            if(Approaching)Caster.jobs.StopAll();
            CancelCast();
            Caster.drafter.Drafted=wasDrafted;
            spells=previous;
            if(beast.Spawned)beast.Destroy();
        }
    }
}
