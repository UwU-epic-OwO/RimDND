using System;
using Verse;

namespace RimDND;

public sealed partial class GameProbe
{
    public void CheckHeroes(Pawn pawn,Action<bool,string> check) => pawn.GetComp<OriginComp>().ProbeHeroes(check);
}

public sealed partial class OriginComp
{
    internal void ProbeHeroes(Action<bool,string> check)
    {
        var original = build;
        var charges = usedCharges;
        var oldDue=longDue;
        var ready = heroReady;
        var until = heroUntil;
        try
        {
            usedCharges=null;
            heroReady = heroUntil = null;
            foreach (var c in new[]{PathClass.Fighter,PathClass.Paladin,PathClass.Cleric,PathClass.Rogue})
            {
                build = new Progression { XP = 50000 };
                for (int i=1;i<=HeroUnlock(c);i++)
                    check(build.Take(c,i==1 ? Progression.Trainings(c)[0] : "",
                        i==1 && c==PathClass.Fighter ? Progression.Styles[0] : ""), $"Train {c} {i}");
                Invalidate();
                if (c == PathClass.Rogue)
                {
                    check(TryHero(c) && HeroFactor("MoveSpeed") > 1 && !TryHero(c),"Cunning Action and cooldown");
                    heroUntil[c] = PowerTick;
                    TickHeroes();
                    check(HeroFactor("MoveSpeed")==1,"Cunning Action expiry");
                    continue;
                }
                var bruise = HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Bruise"),Caster,Caster.RaceProps.body.corePart);
                bruise.Severity = 2;
                Caster.health.AddHediff(bruise);
                try
                {
                    float before = bruise.Severity;
                    bool used = TryHero(c,Caster);
                    check(used && (!Caster.health.hediffSet.hediffs.Contains(bruise) || bruise.Severity < before), $"{HeroName(c)} heals injury");
                    check(!TryHero(c,Caster) && heroReady[c] > PowerTick,$"{HeroName(c)} cooldown");
                }
                finally
                {
                    if (Caster.health.hediffSet.hediffs.Contains(bruise)) Caster.health.RemoveHediff(bruise);
                }
            }
        }
        finally
        {
            usedCharges=charges;
            longDue=oldDue;
            build = original;
            heroReady = ready;
            heroUntil = until;
            Invalidate();
        }
    }
}
