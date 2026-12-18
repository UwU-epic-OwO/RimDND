using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace RimDND;

public sealed partial class OriginComp
{
    int surgeUntil, surgeReady, spellReady, armorUntil, spent, refillAt, sleepTicks;
    bool recovered;
    float barrier;
    Pawn Caster => (Pawn)parent;
    static int PowerTick => Find.TickManager?.TicksGame ?? 0;
    public int MaxSlots => Wizard > 0 ? Wizard + 1 : 0;
    public int Slots => Math.Max(0, MaxSlots - spent);
    bool Armored => barrier > 0 && armorUntil > PowerTick;
    bool HasShield
    {
        get
        {
            if(Caster.apparel!=null)
                foreach(var item in Caster.apparel.WornApparel)
                    if(item.GetComp<CompShield>()!=null) return true;
            return false;
        }
    }
    bool Ready => CanAdvance && Active && Caster.Spawned && !Caster.Dead && !Caster.Downed &&
        !Caster.InMentalState && Caster.Awake() && !Caster.IsPrisoner;
    static string Remaining(int tick) => ((tick - PowerTick + 59) / 60) + "s";
    public string PowerSummary
    {
        get
        {
            var parts = new List<string>();
            if (Fighter >= 2)
                parts.Add(surgeUntil > PowerTick ? "Surge active " + Remaining(surgeUntil) :
                    surgeReady > PowerTick ? "Surge in " + Remaining(surgeReady) : "Surge ready");
            if (Wizard > 0)
            {
                parts.Add($"Slots {Slots}/{MaxSlots}");
                if (Armored) parts.Add(HasShield ? "Armor suspended" : $"Armor {barrier:0.#}");
                if (Wizard >= 2) parts.Add(recovered ? "Recovery used" : "Recovery ready");
            }
            if (inspiredUntil > PowerTick) parts.Add($"Inspired +{inspiration}% for {Remaining(inspiredUntil)}");
            if (heroUntil?.Count > 0)
                foreach (var c in HeroClasses)
                    if (Running(c)) parts.Add($"{HeroName(c)} {Remaining(heroUntil[c])}");
            return string.Join(" · ", parts);
        }
    }

    public void ExposePowers()
    {
        Scribe_Values.Look(ref surgeUntil, "rimDndSurgeUntil");
        Scribe_Values.Look(ref surgeReady, "rimDndSurgeReady");
        Scribe_Values.Look(ref spellReady, "rimDndSpellReady");
        Scribe_Values.Look(ref armorUntil, "rimDndArmorUntil");
        Scribe_Values.Look(ref barrier, "rimDndBarrier");
        Scribe_Values.Look(ref spent, "rimDndSpent");
        Scribe_Values.Look(ref refillAt, "rimDndRefillAt");
        Scribe_Values.Look(ref sleepTicks, "rimDndSleepTicks");
        Scribe_Values.Look(ref recovered, "rimDndRecovered");
    }

    void Spend(int count)
    {
        if (refillAt == 0) refillAt = PowerTick + 60000;
        spent += count;
    }

    // Called every 250 ticks. Sleep can be split across several naps.
    public void CheckRest()
    {
        if (surgeUntil > 0 && surgeUntil <= PowerTick) { surgeUntil = 0; Invalidate(); }
        if (refillAt == 0) return;
        if (Caster.jobs?.curDriver?.asleep == true) sleepTicks += 250;
        if (sleepTicks < 10000 && PowerTick < refillAt) return;
        spent = sleepTicks = refillAt = 0;
        recovered = false;
    }

    internal bool Surging => surgeUntil > PowerTick && Fighter >= 2 && Active;

    public float PowerFactor(string stat)
    {
        if (!Surging) return 1f;
        return stat switch
        {
            "AimingDelayFactor" or "RangedCooldownFactor" or "MeleeCooldownFactor" => 0.65f,
            "WorkSpeedGlobal" => 1.5f,
            _ => 1f
        };
    }

    public void Absorb(ref DamageInfo dinfo, out bool absorbed)
    {
        absorbed = false;
        if (!Armored || Wizard < 1 || !Active || !dinfo.Def.isRanged || dinfo.Amount <= 0 || HasShield) return;
        float block = Math.Min(barrier, dinfo.Amount);
        barrier -= block;
        absorbed = block >= dinfo.Amount;
        dinfo.SetAmount(dinfo.Amount - block);
        if (Caster.Spawned) MoteMaker.ThrowText(Caster.DrawPos, Caster.Map, $"Blocked {block:0.#}");
    }

    internal bool TrySurge()
    {
        if (!Ready || Fighter < 2 || surgeReady > PowerTick) return false;
        surgeUntil = PowerTick + 600;
        surgeReady = PowerTick + 15000;
        Invalidate();
        MoteMaker.ThrowText(Caster.DrawPos, Caster.Map, "Action Surge");
        return true;
    }

    internal bool TryArmor()
    {
        if (!Ready || Wizard < 1 || Slots < 1 || Armored || HasShield) return false;
        Spend(1);
        barrier = 30;
        armorUntil = PowerTick + 15000;
        MoteMaker.ThrowText(Caster.DrawPos, Caster.Map, "Mage Armor +30");
        return true;
    }

    void Recover()
    {
        if (!Ready || Wizard < 2 || spent <= 0 || recovered) return;
        spent--;
        recovered = true;
        MoteMaker.ThrowText(Caster.DrawPos, Caster.Map, "+1 slot");
    }

    bool Evoker => Wizard >= 3 && Build.Subclass(PathClass.Wizard) == "Evocation";

    int SpellDamage(bool ray) => (ray ? 9 : Math.Max(1, 10 + (int)Math.Floor(((Read()?.Scores[3] ?? 10) - 10) / 2d)))
        + (Evoker ? 2 : 0);

    string AttackProblem(bool ray)
    {
        if (!Ready || Wizard < (ray ? 3 : 1)) return "Caster unavailable";
        if (Caster.WorkTagIsDisabled(WorkTags.Violent)) return "Incapable of violence";
        if (spellReady > PowerTick) return "Ready in " + Remaining(spellReady);
        return ray && Slots < 2 ? "Requires 2 slots" : null;
    }

    bool ValidTarget(Pawn target) => Caster.Spawned && target != null && target != Caster &&
        target.Spawned && target.Map == Caster.Map && !target.Dead && target.Position != Caster.Position &&
        !target.Position.Fogged(Caster.Map) && Caster.Position.InHorDistOf(target.Position, 24f) &&
        GenSight.LineOfSight(Caster.Position, target.Position, Caster.Map, true);

    void Aim(bool ray)
    {
        if (AttackProblem(ray) != null) return;
        var targets = new TargetingParameters
        {
            canTargetPawns = true, canTargetBuildings = false,
            validator = t => ValidTarget(t.Thing as Pawn)
        };
        Find.Targeter.BeginTargeting(targets, t => TryCast(ray, t.Thing as Pawn));
    }

    internal bool TryCast(bool ray, Pawn target)
    {
        if (AttackProblem(ray) != null || !ValidTarget(target)) return false;
        var def = DefDatabase<ThingDef>.GetNamed("RimDND_FireBolt");
        int damage = SpellDamage(ray);
        var origin = Caster.DrawPos;
        var direction = (target.DrawPos - origin).normalized;
        var spread = new UnityEngine.Vector3(-direction.z, 0f, direction.x) * 0.27f;
        for (int i = 0; i < (ray ? 3 : 1); i++)
        {
            var bolt = (ArcaneBolt)GenSpawn.Spawn(def, Caster.Position, Caster.Map);
            bolt.CastDamage = damage;
            var start = ray ? origin + spread * (i - 1) : origin;
            bolt.Launch(Caster, start, target, target, ProjectileHitFlags.All, false, null, null);
        }
        if (ray) Spend(2);
        spellReady = PowerTick + 300;
        if(target.HostileTo(Caster)) MarkCombat();
        MoteMaker.ThrowText(Caster.DrawPos, Caster.Map, ray ? "Scorching Ray" : "Fire Bolt");
        return true;
    }

    Command_Action Power(string label, string description, int icon, Action action, string disabled)
    {
        var command = new Command_Action
        {
            defaultLabel = label, defaultDesc = description, icon = FeatureArt.Atlas, iconTexCoords = FeatureArt.UV(icon),
            action = action, groupable = false
        };
        if (!Ready) command.Disable("Requires an awake, conscious colonist under your control.");
        else if (disabled != null) command.Disable(disabled);
        return command;
    }

    public IEnumerable<Gizmo> PowerGizmos()
    {
        if (!CanAdvance || !Active || !Caster.Spawned) yield break;
        if (Fighter >= 2)
            yield return Power("Action Surge", "For 10 seconds, reduce aiming time and attack cooldowns by 35% and increase work speed by 50%. Recharges in 6 hours.",
                FeatureArt.Surge, () => TrySurge(), surgeReady > PowerTick ? PowerSummary : null);
        if (Wizard < 1) yield break;
        string rest = $"\n\n{Slots}/{MaxSlots} slots. Refill after 4 hours of sleep or 24 hours from first use.";
        if (refillAt > PowerTick) rest += $"\nSlept {sleepTicks / 2500f:0.0} h. Automatic refill in {Math.Max(0, refillAt - PowerTick) / 2500f:0.0} h.";
        string attack = " Aim at a pawn in sight within 24 cells. Shots can strike allies along the path and start fires. Offensive spells share a 5-second cooldown.";
        if (Evoker) attack += " Includes +2 damage per hit from Evocation.";
        yield return Power("Fire Bolt", $"Free cantrip. Deal {SpellDamage(false)} flame damage." + attack,
            FeatureArt.Bolt, () => Aim(false), AttackProblem(false));
        yield return Power("Mage Armor", "Spend 1 slot to block up to 30 ranged damage for 6 hours. Works over clothing and armor. Wearing a shield belt suspends the barrier." + rest,
            FeatureArt.Armor, () => TryArmor(), HasShield ? "Remove the shield belt first." : Armored ? $"{barrier:0.#} barrier remaining for {Remaining(armorUntil)}" : Slots < 1 ? "Requires 1 slot" : null);
        if (Wizard >= 2)
            yield return Power("Arcane Recovery", "Recover 1 slot once per rest." + rest, FeatureArt.Recovery, Recover,
                recovered ? "Already used this rest cycle" : spent == 0 ? "Slots full" : null);
        if (Wizard >= 3)
            yield return Power("Scorching Ray", $"Spend 2 slots for three shots of {SpellDamage(true)} flame damage each." + attack + rest,
                FeatureArt.Ray, () => Aim(true), AttackProblem(true));
    }
}

// Snapshot damage at launch. Let Bullet handle interception, impact, ignition and combat logs.
public sealed class ArcaneBolt : Bullet
{
    internal int CastDamage;
    public override int DamageAmount => CastDamage > 0 ? CastDamage : base.DamageAmount;

    public override void ExposeData()
    {
        base.ExposeData();
        Scribe_Values.Look(ref CastDamage, "rimDndCastDamage");
    }
}
