using System;
using System.Linq;
using System.Collections.Generic;
using RimWorld;
using Verse;
using C = RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    // Store absolute deadlines by class. No running state is allocated on ordinary pawns.
    static readonly C[] HeroClasses = {
        C.Fighter, C.Barbarian, C.Monk, C.Rogue, C.Ranger, C.Paladin,
        C.Bard, C.Cleric, C.Druid, C.Sorcerer, C.Warlock
    };
    Dictionary<C,int> heroReady, heroUntil;

    int inspiredUntil, inspiration;

    internal static int HeroUnlock(C c) => c == C.Ranger ? 10 : c is C.Sorcerer or C.Warlock ? 3 : c is C.Monk or C.Rogue or C.Cleric or C.Druid ? 2 : 1;
    internal static bool HeroAvailable(C c,string subclass) => c switch
    {
        C.Sorcerer => subclass == "Draconic",
        C.Warlock => subclass == "Celestial",
        _ => HeroName(c).Length > 0
    };
    internal static string HeroName(C c) => c switch
    {
        C.Fighter => "Second Wind", C.Barbarian => "Rage", C.Monk => "Flurry of Blows",
        C.Rogue => "Cunning Action", C.Ranger => "Tireless", C.Paladin => "Lay on Hands",
        C.Bard => "Bardic Inspiration", C.Cleric => "Channel Divinity", C.Druid => "Wild Shape",
        C.Sorcerer => "Draconic Resilience", C.Warlock => "Healing Light", _ => ""
    };
    static int HeroHours(C c) => c switch
    {
        C.Fighter or C.Paladin or C.Cleric or C.Warlock => 12,
        C.Monk or C.Rogue => 2,
        C.Bard => 4, C.Ranger => 12,
        _ => 6
    };
    static int Duration(C c,int rank) => c switch
    {
        C.Barbarian => 30, C.Monk => 5 + rank/3, C.Rogue => 5 + rank/2,
        C.Bard => 30 + 2*rank, C.Druid => 30 + rank,
        C.Sorcerer => 12 + rank, _ => 0
    };
    internal static string HeroDescription(C c,int rank)
    {
        int r = Math.Max(rank, HeroUnlock(c));
        string detail = c switch
        {
            C.Fighter => $"You draw on a reserve of stamina to heal up to {5+r} points of injury damage.",
            C.Barbarian => "While raging, you deal 30% more melee damage and take 25% less damage from attacks.",
            C.Monk => "Reduce melee cooldown by 45% and increase melee hit chance by 15%.",
            C.Rogue => "Move 50% faster and take 25% less damage from ranged attacks.",
            C.Ranger => $"You catch your breath and recover {20+r}% Rest.",
            C.Paladin => $"Your touch heals up to {8+2*r} points of injury damage on yourself or an ally.",
            C.Bard => $"Inspire another classed colonist in sight within 12 cells. Improve work speed and melee and shooting accuracy by {10+r}%.",
            C.Cleric => $"You and each ally you can see within 5 cells heal up to {3+r/2} points of injury damage.",
            C.Druid => "Assume a bear's aspect. Gain 40% melee damage and 20% movement speed. Take 15% less attack damage. Appearance and equipment stay unchanged.",
            C.Sorcerer => "Draconic scales reduce damage from attacks by 25%.",
            C.Warlock => $"You heal up to {4+r} points of injury damage on yourself or an ally you can see within 12 cells.",
            _ => ""
        };
        if (detail.Length == 0) return "";
        int seconds = Duration(c,r);
        return detail + "\n" + (seconds > 0 ? $"Duration   ·   {seconds} seconds   ·   " : "") + HeroRest(c).Trim();
    }

    internal static string HeroVariant(C c,string subclass) => (c,subclass) switch
    {
        (C.Fighter,"Champion") => "Second Wind heals 5 more damage.",
        (C.Barbarian,"Berserker") => "Rage also cuts melee cooldown by 15%.",
        (C.Monk,"Warrior of Mercy") => "Flurry also heals up to 3 damage on yourself.",
        (C.Rogue,"Thief") => "Cunning Action also speeds work by 30%.",
        (C.Ranger,"Hunter") => "Tireless restores an additional 10% rest.",
        (C.Paladin,"Oath of Devotion") => "Lay on Hands heals 5 more damage.",
        (C.Bard,"Valor") => "Inspiration lasts 15 seconds longer.",
        (C.Cleric,"Life") => "Channel Divinity heals 3 more damage per pawn.",
        (C.Druid,"Moon") => "Wild Shape lasts 20 seconds longer.",
        _ => ""
    };

    public void ExposeHeroes()
    {
        ExposeReactions();
        Scribe_Collections.Look(ref heroReady,"rimDndHeroReady",LookMode.Value,LookMode.Value);
        Scribe_Collections.Look(ref heroUntil,"rimDndHeroUntil",LookMode.Value,LookMode.Value);

        Scribe_Values.Look(ref inspiredUntil,"rimDndInspiredUntil");
        Scribe_Values.Look(ref inspiration,"rimDndInspiration");
    }
    bool Running(C c) => heroUntil != null && heroUntil.TryGetValue(c,out int end) && end > PowerTick;

    public void TickHeroes()
    {
        bool changed = false;
        if (heroUntil?.Count > 0)
            foreach (var c in HeroClasses)
                if (heroUntil.TryGetValue(c,out int end) && end <= PowerTick)
                {
                    heroUntil.Remove(c);
                    changed = true;
                }
        if (inspiredUntil > 0 && inspiredUntil <= PowerTick)
        {
            inspiration = inspiredUntil = 0;
            changed = true;
        }
        if (changed) Invalidate();
    }

    public double HeroFactor(string stat)
    {
        double f = 1;
        if (inspiredUntil > PowerTick && stat is "WorkSpeedGlobal" or "MeleeHitChance" or "ShootingAccuracyPawn")
            f *= 1 + inspiration/100d;
        if (heroUntil == null || heroUntil.Count == 0) return f;
        switch (stat)
        {
            case "WorkSpeedGlobal":
                if (Running(C.Rogue) && Build.Subclass(C.Rogue) == "Thief") f *= 1.30;
                break;
            case "MeleeDamageFactor":
                if (Running(C.Barbarian)) f *= 1.30;
                if (Running(C.Druid)) f *= 1.40;
                break;
            case "MoveSpeed":
                if (Running(C.Rogue)) f *= 1.50;
                if (Running(C.Druid)) f *= 1.20;
                break;
            case "MeleeHitChance":
                if (Running(C.Monk)) f *= 1.15;
                break;
            case "MeleeCooldownFactor":
                if (Running(C.Barbarian) && Build.Subclass(C.Barbarian) == "Berserker") f *= .85;
                if (Running(C.Monk)) f *= .55;
                break;
        }
        return f;
    }

    public void HeroDamage(ref DamageInfo dinfo, ref bool absorbed)
    {
        if (absorbed || !Caster.Spawned || !RimDndMod.Included(Caster) ||
            dinfo.Amount <= 0 || !dinfo.Def.ExternalViolenceFor(Caster)) return;
        ReactToHit(ref dinfo,ref absorbed);
        if (absorbed || heroUntil == null || heroUntil.Count == 0 || !Active) return;
        float f = 1;
        if (Running(C.Barbarian)) f *= .75f;
        if (Running(C.Druid)) f *= .85f;
        if (Running(C.Sorcerer)) f *= .75f;
        if (Running(C.Rogue) && dinfo.Def.isRanged) f *= .75f;
        if (f != 1) dinfo.SetAmount(dinfo.Amount * f);
    }

    // Use the game's own healing eligibility, preserving scars, disease and missing parts.
    static Hediff_Injury WorstWound(Pawn p)
    {
        if(p.GetComp<OriginComp>()?.HealingBlocked==true)return null;
        Hediff_Injury worst = null;
        foreach (var h in p.health.hediffSet.hediffs)
            if (h is Hediff_Injury wound && wound.Severity > (worst?.Severity ?? 0) && SafeInjury(wound))
                worst = wound;
        return worst;
    }
    static bool HealWounds(Pawn p,int amount)
    {
        float left = amount;
        while (left > .001f && WorstWound(p) is Hediff_Injury wound)
        {
            float points = Math.Min(left,wound.Severity);
            wound.Heal(points);
            left -= points;
        }
        if (left >= amount) return false;
        FleckMaker.Static(p.DrawPos,p.Map,FleckDefOf.HealingCross,.85f);
        MoteMaker.ThrowText(p.DrawPos,p.Map,$"+{amount-left:0.#} healed");
        return true;
    }

    bool HeroTarget(C c,Pawn p)
    {
        if (p == null || p.Dead || !p.Spawned || !Caster.Spawned || p.Map != Caster.Map) return false;

        if (p.Faction != Caster.Faction || p.HostileTo(Caster)) return false;
        if (p != Caster && (!Caster.Position.InHorDistOf(p.Position,c is C.Bard or C.Warlock ? 12 : c == C.Cleric ? 5 : 1.5f)
            || !GenSight.LineOfSight(Caster.Position,p.Position,Caster.Map,true))) return false;
        if (c == C.Bard) return p != Caster && p.GetComp<OriginComp>() is OriginComp ally &&
            ally.Active && ally.CanAdvance && ally.inspiredUntil <= PowerTick;
        return WorstWound(p) != null;
    }

    string HeroProblem(C c)
    {
        if (!Ready || Build.Rank(c) < HeroUnlock(c) || !HeroAvailable(c,Build.Subclass(c))) return "Power unavailable.";
        if(Caster.stances?.stunner?.Stunned==true)return "Stunned.";
        if(c==C.Barbarian && Raging)return null;
        if(CastingSpell)return "Casting a spell.";
        if(Running(c))return "Already active.";
        if(HeroPool(c) is string pool && Charges(pool,HeroCapacity(c))==0)return "No uses remaining.";
        if (heroReady != null && heroReady.TryGetValue(c,out int next) && next > PowerTick)
            return (Running(c) ? $"Active for {Remaining(heroUntil[c])}. " : "") + $"Ready in {Remaining(next)}.";
        if (c is C.Monk or C.Barbarian && Caster.WorkTagIsDisabled(WorkTags.Violent))
            return "Incapable of violence.";
        if (c == C.Ranger && (Caster.needs?.rest == null || Caster.needs.rest.CurLevel >= 1f)) return "No rest needed.";
        if (c == C.Fighter && WorstWound(Caster) == null) return "No recoverable injuries.";
        return null;
    }

    internal bool TryHero(C c,Pawn target = null)
    {
        if (HeroName(c) == "" || HeroProblem(c) != null) return false;
        if(c==C.Barbarian && Raging){EndRage();return true;}
        int r = Build.Rank(c);
        string sub = Build.Subclass(c);
        int end = PowerTick + 60 * (Duration(c,r) + (sub == "Valor" ? 15 : sub == "Moon" ? 20 : 0));
        switch (c)
        {
            case C.Barbarian:
                EndConcentration();rageLimit=PowerTick+3600;
                break;
            case C.Fighter:
                if (!HealWounds(Caster,5+r+(sub == "Champion" ? 5 : 0))) return false;
                break;
            case C.Monk:
                if (sub == "Warrior of Mercy") HealWounds(Caster,3);
                break;
            case C.Paladin:
                if (!HeroTarget(c,target) || !HealWounds(target,8+2*r+(sub == "Oath of Devotion" ? 5 : 0))) return false;
                break;
            case C.Cleric:
                bool healed = false;
                foreach (var pawn in Caster.Map.mapPawns.AllPawnsSpawned.ToArray())
                    if (HeroTarget(c,pawn)) healed |= HealWounds(pawn,3+r/2+(sub == "Life" ? 3 : 0));
                if (!healed)
                {
                    MoteMaker.ThrowText(Caster.DrawPos,Caster.Map,"No injuries nearby");
                    return false;
                }
                break;
            case C.Bard:
                if (!HeroTarget(c,target)) return false;
                var ally = target.GetComp<OriginComp>();
                ally.inspiredUntil = end;
                ally.inspiration = 10+r;
                ally.Invalidate();
                MoteMaker.ThrowText(target.DrawPos,target.Map,"Inspired");
                break;
            case C.Ranger:
                Caster.needs.rest.CurLevel = Math.Min(1f,Caster.needs.rest.CurLevel + (20+r+(sub == "Hunter" ? 10 : 0))/100f);
                break;
            case C.Warlock:
                if (!HeroTarget(c,target) || !HealWounds(target,4+r)) return false;
                break;
        }
        if (end > PowerTick) (heroUntil ??= new())[c] = end;
        var key=HeroPool(c);
        if(key!=null)SpendCharge(key,HeroCapacity(c));
        (heroReady ??= new())[c] = PowerTick + (key==null?2500*HeroHours(c):360);
        Invalidate();
        Cue(c switch {
            C.Barbarian or C.Druid=>BattleCue.Fury,
            C.Cleric or C.Paladin or C.Fighter or C.Warlock=>BattleCue.Heal,
            C.Bard=>BattleCue.Grace,C.Rogue or C.Monk=>BattleCue.Dash,_=>BattleCue.Haste
        });
        MoteMaker.ThrowText(Caster.DrawPos,Caster.Map,HeroName(c));
        return true;
    }

    void ActivateHero(C c)
    {
        if (HeroProblem(c) != null) return;
        if (c is C.Paladin or C.Bard or C.Warlock)
            Find.Targeter.BeginTargeting(new TargetingParameters {
                canTargetPawns = true, canTargetBuildings = false, canTargetSelf = c is C.Paladin or C.Warlock,
                validator = t => HeroTarget(c,t.Thing as Pawn)
            },t => TryHero(c,t.Thing as Pawn));
        else TryHero(c);
    }

}
