using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbePrayers(Action<bool,string> check)
    {
        var map=Caster.Map;
        var cell=GenAdj.CellsAdjacent8Way(Caster).First(c=>c.Standable(map) && c.GetFirstPawn(map)==null &&
            !c.Fogged(map) && GenSight.LineOfSight(Caster.Position,c,map,true));
        var victim=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,map.Tile);
        try {
            GenSpawn.Spawn(victim,cell,map);
            var foe=victim.GetComp<OriginComp>();
            foe.spells=new SpellState{cast="ray",target=Caster};
            check(ResolveCombatPrayer("silence",victim) && foe.Silenced && !foe.CastingSpell && !Silenced,
                "Silence interrupts enemy casting only");
            foreach(var id in new[]{"guiding","inflict","strike","sun","flare"})
                check(CombatPrayerTarget(id,victim) && !CombatPrayerTarget(id,Caster),"Hostile targeting "+id);
            foe.guideEnd=PowerTick+600;
            bool absorbed=false;
            var hit=new DamageInfo(DamageDefOf.Bullet,10);
            foe.PrayerDamage(ref hit,ref absorbed);
            foe.PrayerDamage(ref hit,ref absorbed);
            check(!absorbed && hit.Amount==15,"Guidance consumed once");
            check(foe.ResolveCombatPrayer("mirror",victim),"Mirror Image cast");
            for(int i=0;i<4;i++){
                absorbed=false;
                hit=new DamageInfo(DamageDefOf.Bullet,10);
                foe.PrayerDamage(ref hit,ref absorbed);
                check(absorbed==(i<3),"Mirror Image hit "+(i+1));
            }
            check(ResolveCombatPrayer("inflict",victim),"Touch attack");
        }finally{
            if(victim.Spawned)victim.DeSpawn();
            if(victim.Corpse?.Spawned==true)victim.Corpse.DeSpawn();
        }
        var ally=PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist,Faction.OfPlayer,map.Tile);
        try {
            GenSpawn.Spawn(ally,cell,map);
            var c=ally.GetComp<OriginComp>();
            var wound=HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Bruise"),ally,ally.RaceProps.body.corePart);
            wound.Severity=3;
            ally.health.AddHediff(wound);
            check(ResolveCombatPrayer("lifePrayer",ally) && WorstWound(ally)==null,"Prayer heals ally");
            foreach(var id in new[]{"weapon","blade","spirits"}){
                check(c.ResolveCombatPrayer(id,ally) && !c.CombatPrayerTarget(id,ally),"Active "+id);
                for(int tick=0;tick<600;tick++)c.TickPrayers(1);
                check(c.CombatPrayerTarget(id,ally),"Expired "+id);
            }
        }finally{
            if(ally.Spawned)ally.DeSpawn();
        }
    }
}
