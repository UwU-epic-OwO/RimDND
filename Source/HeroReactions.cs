using System.Collections.Generic;
using RimWorld;
using Verse;
using C = RimDND.PathClass;

namespace RimDND;

// Keep only potential aura sources. The map owns the cache, so references never cross saves.
public sealed class PaladinAuras : MapComponent
{
    readonly List<OriginComp> sources = new();
    int refreshAt;
    public PaladinAuras(Map map) : base(map) { }
    internal List<OriginComp> Sources()
    {
        if (GenTicks.TicksGame >= refreshAt)
        {
            refreshAt = GenTicks.TicksGame + 250;
            sources.Clear();
            foreach (var pawn in map.mapPawns.FreeColonistsSpawned)
                if (pawn.GetComp<OriginComp>() is OriginComp comp && comp.Active && comp.Build.Rank(C.Paladin) >= 6)
                    sources.Add(comp);
        }
        return sources;
    }
}

public sealed partial class OriginComp
{
    int deflectReady, zealReady, openerReady;

    public static string ReactionText(C c,string subclass,int rank) => (c,subclass,rank) switch
    {
        (C.Monk,_,3) => "Deflect Attacks blocks up to 8 damage from a physical hit every 6 seconds.",
        (C.Barbarian,"Zealot",14) => "While raging, negate one hit of 20 or more damage before reductions. Recharges in 24 hours.",
        (C.Rogue,"Assassin",3) => "Your first physical hit on a hostile pawn deals 40% more damage. Rearms after 15 seconds without landing another hostile physical hit.",
        (C.Ranger,"Beast Master",3) => "Bonded colony animals within 12 cells take 20% less attack damage. Multiple bonds do not stack.",
        (C.Paladin,_,6) => "Other colony pawns within 6 cells take 10% less attack damage. Multiple paladin auras do not stack.",
        (C.Paladin,_,18) => "Aura of Protection reaches other colony pawns within 12 cells.",
        _ => ""
    };

    void ExposeReactions()
    {
        Scribe_Values.Look(ref deflectReady,"rimDndDeflectReady");
        Scribe_Values.Look(ref zealReady,"rimDndZealReady");
        Scribe_Values.Look(ref openerReady,"rimDndOpenerReady");
    }

    // Evaluated only on incoming hits. No aura stat queries, periodic map scans or nested damage events.
    float AllyProtection()
    {
        if (Caster.Faction != Faction.OfPlayer) return 1;
        float f = 1;
        if (Caster.RaceProps.Animal && Caster.relations != null)
            foreach (var relation in Caster.relations.DirectRelations)
            {
                Pawn master = relation.otherPawn;
                if (relation.def != PawnRelationDefOf.Bond || master == null || !master.Spawned || master.Map != Caster.Map ||
                    !master.Position.InHorDistOf(Caster.Position,12f)) continue;
                var ranger = master.GetComp<OriginComp>();
                if (ranger?.build?.Subclass(C.Ranger) != "Beast Master" || !ranger.Ready) continue;
                f = .8f;
                break;
            }
        var auras = Caster.Map.GetComponent<PaladinAuras>();
        if (auras == null) return f;
        foreach (var paladin in auras.Sources())
        {
            var pawn = paladin.Caster;
            if (pawn == Caster || !pawn.Spawned || pawn.Map != Caster.Map) continue;
            int level = paladin.build?.Rank(C.Paladin) ?? 0;
            if (level >= 6 && pawn.Position.InHorDistOf(Caster.Position,level >= 18 ? 12f : 6f) && paladin.Ready)
                return f * .9f;
        }
        return f;
    }

    void ReactToHit(ref DamageInfo hit,ref bool absorbed)
    {
        bool physical = hit.Def.armorCategory == DamageArmorCategoryDefOf.Sharp ||
                        hit.Def.armorCategory?.defName == "Blunt";
        float amount = hit.Amount;
        if (physical && hit.Instigator is Pawn source && source != Caster &&
            source.GetComp<OriginComp>() is OriginComp attacker &&
            attacker.build?.Subclass(C.Rogue) == "Assassin" && attacker.Ready && source.HostileTo(Caster))
        {
            if (attacker.openerReady <= PowerTick)
            {
                amount *= 1.4f;
                MoteMaker.ThrowText(source.DrawPos,source.Map,"Assassinate");
            }
            attacker.openerReady = PowerTick + 900;
        }
        if (Active && Ready)
        {
            if (amount >= 20 && zealReady <= PowerTick && Running(C.Barbarian) &&
                build.Rank(C.Barbarian) >= 14 && build.Subclass(C.Barbarian) == "Zealot")
            {
                zealReady = PowerTick + 60000;
                amount = 0;
                MoteMaker.ThrowText(Caster.DrawPos,Caster.Map,"Rage of the Gods");
            }
            else if (physical && deflectReady <= PowerTick && build.Rank(C.Monk) >= 3)
            {
                deflectReady = PowerTick + 360;
                amount = System.Math.Max(0,amount-8);
                MoteMaker.ThrowText(Caster.DrawPos,Caster.Map,"Deflect");
            }
        }
        absorbed = amount <= 0;
        if (!absorbed) amount *= AllyProtection();
        if (amount != hit.Amount) hit.SetAmount(amount);
    }
}
