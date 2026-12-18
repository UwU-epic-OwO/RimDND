using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    int regenerationTicks;

    internal void ExposeMending() => Scribe_Values.Look(ref regenerationTicks, "regenerationTicks");

    internal void TickMending(int delta)
    {
        if (regenerationTicks <= 0 || delta <= 0) return;
        if (Caster.Dead) { regenerationTicks = 0; return; }
        int remaining = Math.Max(0, regenerationTicks - delta);
        int pulses = (regenerationTicks + 59) / 60 - (remaining + 59) / 60;
        regenerationTicks = remaining;
        if (pulses > 0 && Caster.Spawned && RimDndMod.Included(Caster)) HealWounds(Caster, pulses);
    }

    static bool CanStabilize(Hediff h) => h is Hediff_Injury wound &&
        wound.BleedRate > 0 && wound.CanHealNaturally() && wound.TendableNow();

    internal bool CanMend(string id, Pawn target)
    {
        if (target == null || target.Dead || !target.Spawned) return false;
        if (id == "spare") return target.health.hediffSet.hediffs.Any(CanStabilize);
        if (id == "regenerate" && target.GetComp<OriginComp>()?.regenerationTicks != 0) return false;
        return (id is "word" or "cure" or "massWord" or "massCure" or "heal" or "regenerate" or "massHeal")
            && WorstWound(target) != null;
    }

    internal int MendPriority(Pawn target)
    {
        if (target == null || target.Dead || !target.Spawned || WorstWound(target) == null) return 0;
        float health = target.health.summaryHealth.SummaryHealthPercent;
        if (target.Downed || health < .35f) return 3;
        if (health < .7f || target.health.hediffSet.hediffs.Any(CanStabilize)) return 2;
        return 1;
    }

    int MendAmount(string id)
    {
        int amount = id switch
        {
            "word" => 5, "cure" => 9, "massWord" => 7, "massCure" => 16,
            "heal" => 40, "regenerate" => 18, "massHeal" => 55, _ => 0
        };
        if (amount == 0) return 0;
        int wisdom = Effects.Mod(Read()?.Scores[(int)Ability.WIS] ?? 10);
        bool life = Build.Rank(PathClass.Cleric) >= 3 && Build.Subclass(PathClass.Cleric) == "Life";
        return Math.Max(1, amount + wisdom + (life ? 3 : 0));
    }

    internal string MendDescription(string id)
    {
        if (id == "spare") return "Tend all eligible bleeding wounds without removing the injuries.";
        string effect = $"Heal up to {MendAmount(id)} injury damage";
        return effect + (id == "regenerate" ? " now and 1 per second for 30 seconds." :
            id is "massWord" or "massCure" or "massHeal" ? " per target." : ".");
    }

    internal void Mend(string id, Pawn target)
    {
        if (!CanMend(id, target)) return;
        if (id == "spare")
        {
            foreach (var wound in target.health.hediffSet.hediffs.Where(CanStabilize).ToArray())
                wound.Tended(1f, 1f);
            return;
        }
        if (HealWounds(target, MendAmount(id)) && id == "regenerate")
            target.GetComp<OriginComp>().regenerationTicks = 30 * 60;
    }
}
