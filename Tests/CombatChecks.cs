using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

// Run last, only in the disposable smoke colony. Real injury and death notifications are intentional.
public sealed partial class OriginComp
{
    internal void ProbeCombat(Action<bool,string> check)
    {
        var map = Caster.Map;
        Pawn Spawn(bool hostile)
        {
            var pawn = PawnGenerator.GeneratePawn(hostile ? PawnKindDefOf.Pirate : PawnKindDefOf.Colonist,
                hostile ? Faction.OfPirates : Faction.OfPlayer, map.Tile);
            GenSpawn.Spawn(pawn,CellFinder.RandomClosewalkCellNear(Caster.Position,map,6,null),map);
            pawn.health.forceDowned = true;
            pawn.health.overrideDeathOnDownedChance = 0f;
            return pawn;
        }
        var helper = map.mapPawns.FreeColonistsSpawned.FirstOrDefault(p => p != Caster && !p.Downed &&
            p.GetComp<OriginComp>()?.CanAdvance == true) ?? Spawn(false);
        var ally = helper.GetComp<OriginComp>();
        var original = build;
        var originalAlly = ally.build;
        var state = (xpDay,xpToday,combatToday,recentCombat,lastReward);
        var partnerState = (ally.xpDay,ally.xpToday,ally.combatToday,ally.recentCombat,ally.lastReward);
        void Prepare(OriginComp comp)
        {
            comp.build = new Progression();
            check(comp.build.Take(PathClass.Fighter,"Athletics","Defense"),"Combat test fighter setup");
            comp.Invalidate();
        }
        void Hit(Pawn victim,Pawn source)
        {
            victim.TakeDamage(new DamageInfo(DamageDefOf.Blunt,4f,5f,instigator:source,
                hitPart:victim.RaceProps.body.corePart,intendedTarget:victim));
        }
        void Defeat(Pawn victim)
        {
            // Real attacks record contributors. Force nonlethal downing to exercise both callbacks in order.
            if (!victim.Dead && !victim.Downed) HealthUtility.DamageUntilDowned(victim,false);
            check(victim.Downed && !victim.Dead,"Combat victim downed alive");
        }
        void Finish(Pawn victim)
        {
            if (!victim.Dead) victim.Kill(new DamageInfo(DamageDefOf.Blunt,100f,5f,instigator:Caster));
            check(victim.Dead,"Combat victim killed");
        }

        try
        {
            Prepare(this);
            Prepare(ally);
            Award(GenTicks.TicksGame,2000);
            int before = Build.XP;
            check(Today == 2000,"Work allowance exhausted before combat");
            var enemy = Spawn(true);
            check(enemy.HostileTo(Caster),"Pirate is hostile");
            Hit(enemy,Caster);
            check(Build.XP == before,"Hit alone gives no defeat XP");
            Defeat(enemy);
            int after = Build.XP;
            check(after > before && after-before == Experience.Defeat(enemy.kindDef.combatPower) && Today == 2000,$"Defeat grants {after-before} XP past work cap");
            Finish(enemy);
            check(Build.XP == after,"No second XP award on death");

            var elite=Spawn(true);
            var eliteComp=elite.GetComp<OriginComp>();
            Prepare(eliteComp);
            before=Build.XP;
            elite.TakeDamage(new DamageInfo(DamageDefOf.Blunt,9999f,5f,instigator:Caster,
                hitPart:elite.RaceProps.body.corePart,intendedTarget:elite));
            check(elite.Dead && Build.XP-before==Experience.Defeat(elite.kindDef.combatPower,1),
                $"Classed pirate killed outright grants {Build.XP-before} XP");

            var shared = Spawn(true);
            before = Build.XP;
            int partnerBefore = ally.Build.XP;
            Hit(shared,helper);
            Hit(shared,Caster);
            Defeat(shared);
            int first = Build.XP-before, second = ally.Build.XP-partnerBefore;
            check(first > 0 && second > 0 && Math.Abs(first-second) <= 1 && first+second == Experience.Defeat(shared.kindDef.combatPower),$"Shared defeat XP {first} and {second}");
            Finish(shared);
            check(Build.XP == before+first && ally.Build.XP == partnerBefore+second,"Shared defeat paid once");

            var friendly = Spawn(false);
            before = Build.XP;
            Hit(friendly,Caster);
            Defeat(friendly);
            Finish(friendly);
            check(Build.XP == before,"Friendly down and death grant no XP");
        }
        finally
        {
            build = original;
            ally.build = originalAlly;
            (xpDay,xpToday,combatToday,recentCombat,lastReward) = state;
            (ally.xpDay,ally.xpToday,ally.combatToday,ally.recentCombat,ally.lastReward) = partnerState;
            Invalidate();
            ally.Invalidate();
        }
    }
}
