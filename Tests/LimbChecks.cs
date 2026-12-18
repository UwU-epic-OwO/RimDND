using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeLimbs(Action<bool,string> check)
    {
        var p = PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist, Faction.OfPlayer, Caster.Map.Tile);
        try
        {
            p.health.Reset();
            GenSpawn.Spawn(p,CellFinder.RandomClosewalkCellNear(Caster.Position,Caster.Map,6,null),Caster.Map);
            var set = p.health.hediffSet;
            var arms = p.RaceProps.body.AllParts.Where(x => x.def == BodyPartDefOf.Arm).ToArray();
            var bionic = p.health.AddHediff(DefDatabase<HediffDef>.GetNamed("BionicArm"), arms[0]);
            // Model the missing descendants that a replacement hides from the health card.
            var hand=arms[0].parts.First(x=>x.def.defName=="Hand");
            check(set.PartIsMissing(hand) && !SafeInjury(Cut(hand)),"Hidden bionic hand is not a wound");
            var status = p.health.AddHediff(DefDatabase<HediffDef>.GetNamed("FoodPoisoning"));
            Hediff_Injury Cut(BodyPartRecord part)
            {
                var cut = (Hediff_Injury)HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Cut"),p,part);
                cut.Severity = 3;
                return cut;
            }
            check(!SafeInjury(Cut(arms[0])) && RegrowthPart(p) == null && !CanMend("regenerate",p),
                "Bionic arm and its missing descendants excluded");
            p.health.AddHediff(HediffDefOf.MissingBodyPart,arms[1]);
            check(!SafeInjury(Cut(arms[1])) && RegrowthPart(p) == arms[1] &&
                !CanMend("spare",p) && !CanMend("heal",p) && CanMend("regenerate",p),
                "Only regeneration accepts a missing natural arm");
            var cut = Cut(p.RaceProps.body.corePart);
            p.health.AddHediff(cut);
            Mend("heal",p);
            check(WorstWound(p) == null && set.PartIsMissing(arms[1]) && set.hediffs.Contains(status) &&
                set.hediffs.Contains(bionic),"Healing preserves missing parts, implants and status");
            Mend("regenerate",p);
            check(!set.PartIsMissing(arms[1]) && RegrowthPart(p) == null && set.hediffs.Contains(bionic) &&
                set.PartIsMissing(hand) && set.hediffs.Contains(status),"Regeneration returns natural arm without removing unrelated conditions");
        }
        finally { if (p.Spawned) p.DeSpawn(); }
    }
}
