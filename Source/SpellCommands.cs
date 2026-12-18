using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    // Recheck the actual lane and the impact area at release. Never auto-target a neutral or downed pawn.
    bool SafeShot(Pawn target,bool ray)
    {
        if (!ValidSpellTarget(target) || target.Downed || !target.HostileTo(Caster) ||
            target.Position.InHorDistOf(Caster.Position,3)) return false;
        var map = Caster.Map;
        foreach (var cell in GenSight.PointsOnLineOfSight(Caster.Position,target.Position))
        {
            foreach (var thing in cell.GetThingList(map))
            {
                if (thing==Caster || thing==target) continue;
                if (thing is Pawn || thing is Building || thing.FlammableNow) return false;
            }
        }
        int cells = GenRadial.NumCellsInRadius(ray?3f:2f);
        for (int i=0;i<cells;i++)
        {
            var cell = target.Position+GenRadial.RadialPattern[i];
            if (!cell.InBounds(map) || cell.Fogged(map)) return false;
            foreach (var thing in cell.GetThingList(map))
            {
                if (thing == target) continue;
                if (thing is Pawn pawn && pawn.HostileTo(Caster)) continue;
                if (thing is Pawn || thing is Building || thing.FlammableNow) return false;
            }
            if (cell.GetTerrain(map).GetStatValueAbstract(StatDefOf.Flammability)>0f) return false;
        }
        return true;
    }

    void TickSpells(int delta)
    {
        if (spells?.hasteUntil > 0 && (!Hasted || !Ready)) EndConcentration();
        if (CastingSpell)
        {
            if (!SpellReady || Caster.Position != spells.origin || Caster.stances.curStance is not SpellWarmup ||
                spells.automatic && !Auto(CastId(spells.cast,spells.rank))) CancelCast();
            else if (PowerTick >= spells.release) ReleaseSpell();
            return;
        }
        if (PowerTick < nextSpellCheck || policies?.Count is not >0 || AutoPaused || !Caster.Drafted) return;
        nextSpellCheck = PowerTick + 30;
        if (!SpellReady || ArcaneRank==0 || Caster.stances.FullBodyBusy || Caster.pather.Moving) return;
        if (Recoverable>0 && Auto("recovery",Slots==0?1:Slots*2<=MaxSlots?2:3,true)) { Recover(); return; }

        var enemy = Caster.LastAttackedTarget.Thing as Pawn;
        if (Caster.LastAttackTargetTick <= 0 || PowerTick-Caster.LastAttackTargetTick > 300) enemy = null;
        if (enemy == null || !enemy.HostileTo(Caster)) enemy = Caster.mindState?.enemyTarget as Pawn;
        if (enemy == null || enemy.Downed || !enemy.HostileTo(Caster) || !ValidSpellTarget(enemy)) return;

        int danger = enemy.Position.InHorDistOf(Caster.Position,8f) ? 1 :
            enemy.Position.InHorDistOf(Caster.Position,16f) ? 2 : 3;
        if (Auto("armor",danger,SlotsLeft(1)<=1) && BeginSpell("armor",1,null,true)) return;
        if (ArcaneRank>=3 && Auto("haste",danger,SlotsLeft(3)<=1) && BeginSpell("haste",3,null,true)) return;
        if (Caster.WorkTagIsDisabled(WorkTags.Violent)) return;
        if (ArcaneRank>=2)
            for (int rank=2;rank<=SlotRows[CasterLevel].Length;rank++)
            {
                if (!Auto(CastId("ray",rank),danger,SlotsLeft(rank)<=1) || CastProblem("ray",rank)!=null) continue;
                if (SafeShot(enemy,true) && BeginSpell("ray",rank,enemy,true)) return;
            }
        if (Auto("bolt",danger) && CastProblem("bolt",0)==null && SafeShot(enemy,false))
            BeginSpell("bolt",0,enemy,true);
    }

    const string SpellPolicy = "Engaged hostile in sight within 8 / 16 / 24 cells. Wait while moving or busy.";
    CombatAction SpellCommand(string id,string name,int icon,int rank,string detail)
    {
        bool targeted = id is "bolt" or "ray";
        string cost = rank==0 ? "Free" : $"R{rank}  {SlotsLeft(rank)}/{Capacity(rank)}";
        return new CombatAction {
            Id=CastId(id,rank), Name=name, Kind=TrayKind.Spells, Icon=icon, CanReserve=rank>0,
            Count=cost+" · "+(Warmup(id)/60f).ToString("0.##")+"s cast",
            Disabled=CastProblem(id,rank),
            Description=detail+" 6s cooldown."+ (targeted?" Aim within 24 cells. Allies and terrain can burn.":""),
            Policy=SpellPolicy+(targeted?" Only clear lanes and safe impact areas.":""),
            Use=()=>{ if (targeted) AimSpell(id,rank); else BeginSpell(id,rank); }
        };
    }

    internal IEnumerable<CombatAction> SpellActions()
    {
        if (ArcaneRank < 1 || !Active) yield break;
        if (CastingSpell)
            yield return new CombatAction {
                Id="cancelCast", Name="Cancel cast", Kind=TrayKind.Spells, Icon=FeatureArt.Book, CanAuto=false,
                Count=spells.cast+" · "+Remaining(spells.release), Description="Stop casting and release the reserved slot.", Use=()=>CancelCast()
            };
        if (Hasted)
            yield return new CombatAction {
                Id="endHaste", Name="End Haste", Kind=TrayKind.Spells, Icon=FeatureArt.Haste, CanAuto=false,
                Count=Remaining(spells.hasteUntil), Description="End concentration now. The spent slot stays spent.", Use=EndConcentration
            };
        var bolt = SpellCommand("bolt","Fire Bolt",FeatureArt.Bolt,0,
            $"Deal {SpellDamage(false)} flame damage ({(UseCharisma?"CHA":"INT")}).");
        bolt.Source = UseCharisma ? "Sorcerer · CHA" : Wizard>0 ? "Wizard · INT" :
            ArcaneFighter>0 ? "Eldritch Knight · INT" : "Arcane Trickster · INT";
        if (HasIntCasting && Sorcerer>0 && !CastingSpell)
            bolt.CycleSource = ()=>{ if(!CastingSpell) Ledger.charisma = !UseCharisma; };
        yield return bolt;
        yield return SpellCommand("armor","Mage Armor",FeatureArt.Armor,1,
            $"Block {WardCapacity} ranged damage over 6 colony hours. A shield belt suspends this ward.");
        if (ArcaneRank>=3)
            yield return SpellCommand("haste","Haste",FeatureArt.Haste,3,
                "Concentrate up to 20s. Double own movement and work speed. Halve aim time and both attack cooldowns. Injury risks a CON check.");
        if (ArcaneRank>=2)
            for (int rank=2;rank<=SlotRows[CasterLevel].Length;rank++)
                yield return SpellCommand("ray",rank==2?"Scorching Ray":"Scorching Ray R"+rank,FeatureArt.Ray,rank,
                    $"{rank+1} shots for {SpellDamage(true)} flame damage each. Spend one rank {rank} slot. All ranks share the same");
        if (Wizard>=2)
            yield return new CombatAction {
                Id="recovery", Name="Arcane Recovery", Kind=TrayKind.Spells, Icon=FeatureArt.Recovery,
                Count=recovered?"0/1":"1/1", Disabled=!SpellReady?"Caster unavailable":recovered?"Already used":Recoverable==0?"No eligible spent slot":null,
                Description=$"Restore one spent slot, highest eligible first, up to rank {Math.Min(5,(Wizard+1)/2)}. Once per long rest.",
                Policy="Recover at zero / half / any missing slots. Reserve last keeps this manual.",
                CanReserve=true, Use=Recover
            };
        yield return new CombatAction {
            Id="shield", Name="Shield", Kind=TrayKind.Reactions, Icon=FeatureArt.Armor, CanReserve=true,
            Count=$"R1  {SlotsLeft(1)}/{Capacity(1)}", Disabled=ShieldProblem(),
            Description=$"Instant. Absorb up to {ShieldCapacity} direct damage over 6s. 12s cooldown and 6s reaction lock. Manual use can spend the last slot.",
            Policy="Confirmed impact after wards: at least 24 / 16 / 12 damage. Blocks the triggering hit. Ignores damage over time.",
            Use=()=>RaiseShield()
        };
    }
}
