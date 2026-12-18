using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    Progression build;
    public Progression Build => build ??= new Progression();
    public int Fighter => build?.Fighter ?? 0;
    public int Wizard => build?.Wizard ?? 0;
    public bool Active => build?.Level > 0 && RimDndMod.Included(Caster);
    public bool CanAdvance => Caster.Spawned && Caster.IsFreeNonSlaveColonist &&
        Caster.RaceProps.Humanlike && !Caster.Dead && RimDndMod.Included(Caster);
    internal bool Capped => Fighter==3 && Wizard==3;
    internal bool Earned => !Capped && Build.XP>=Build.Cost;
    internal string ClassLabel => Fighter>0 && Wizard>0 ? $"Fighter {Fighter} / Wizard {Wizard}" :
        Fighter>0 ? $"Fighter {Fighter}" : Wizard>0 ? $"Wizard {Wizard}" : "Unclassed";

    int xpDay=-1, xpToday, recentCombat=-1000, elapsed;
    internal int Today => GenTicks.TicksGame/60000==xpDay ? xpToday : 0;
    void ExposeClass()
    {
        string saved = Scribe.mode==LoadSaveMode.Saving && build?.Level>0 ? build.Pack() : null;
        Scribe_Values.Look(ref saved,"rimDndClass");
        if(Scribe.mode==LoadSaveMode.LoadingVars) build=saved==null ? null : Progression.Unpack(saved);
        if(build?.Level>0)
        {
            Scribe_Values.Look(ref xpDay,"rimDndDay",-1);
            Scribe_Values.Look(ref xpToday,"rimDndToday");
            Scribe_Values.Look(ref recentCombat,"rimDndCombat",-1000);
            ExposePowers();
        }
    }
    internal void Invalidate()
    {
        foreach(var stat in Registry.Affected) stat.Worker.ClearCacheForThing(parent);
    }
    internal bool Advance(PathClass path,string training,string style)
    {
        if(!CanAdvance || !Build.Take(path,training,style)) return false;
        Invalidate();
        return true;
    }
    internal void MarkCombat() => recentCombat=GenTicks.TicksGame;
    public override void PostPreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
    {
        absorbed=false;
        if(!Active) return;
        if(dinfo.Instigator is Pawn attacker && attacker.HostileTo(Caster)) MarkCombat();
        Absorb(ref dinfo,out absorbed);
    }
    public override void CompTickInterval(int delta)
    {
        if(build==null || build.Level==0) return;
        elapsed+=delta;
        if(elapsed<250) return;
        elapsed%=250;
        if(!Active) return;
        CheckRest();
        if(!CanAdvance || Capped || Caster.Downed || Caster.InMentalState || !Caster.Awake()) return;
        int tick=GenTicks.TicksGame;
        bool fighting=tick-recentCombat<=250 || (Caster.LastAttackTargetTick>0 &&
            tick-Caster.LastAttackTargetTick<250 && Caster.LastAttackedTarget.Thing is Pawn enemy && enemy.HostileTo(Caster));
        var job=Caster.CurJob;
        bool working=job?.workGiverDef?.workType!=null || job?.def==JobDefOf.Rescue ||
            job?.def==JobDefOf.TendPatient || job?.def==JobDefOf.HaulToCell || job?.def==JobDefOf.HaulToContainer;
        if(working || fighting) Award(tick,fighting?5:2);
        if(fighting) recentCombat=-1000;
    }
    internal void Award(int tick,int amount)
    {
        if(xpDay!=tick/60000){xpDay=tick/60000;xpToday=0;}
        int delta=Math.Min(amount,240-xpToday);
        if(delta<=0 || Capped) return;
        bool wasReady=Earned;
        xpToday+=delta;
        Build.XP+=delta;
        if(!wasReady && Earned)
            Messages.Message(Caster.LabelShortCap+" can gain a class level.",Caster,MessageTypeDefOf.PositiveEvent,false);
    }
    internal void OpenPlanner() => Find.WindowStack.Add(new ClassWindow(this));
    public override IEnumerable<Gizmo> CompGetGizmosExtra()
    {
        if(!CanAdvance) yield break;
        if(!Active || Earned)
            yield return new Command_Action {
                defaultLabel=Active ? "Level up" : "Choose class",
                defaultDesc=Active ? "Choose the next level for this colonist." :
                    "First level is free. Keep existing attributes, skills and passions.",
                icon=FeatureArt.Atlas,iconTexCoords=FeatureArt.UV(FeatureArt.Level),groupable=false,action=OpenPlanner
            };
        if(Active) foreach(var power in PowerGizmos()) yield return power;
    }
}

// Separate stat part also works in Neutral mode and respects disabled races.
public sealed class ClassPart : StatPart
{
    double Factor(StatRequest req)
    {
        if(req.Thing is not Pawn pawn || pawn.GetComp<OriginComp>() is not OriginComp c || !c.Active) return 1;
        return c.Build.Factor(parentStat.defName)*c.PowerFactor(parentStat.defName);
    }
    public override void TransformValue(StatRequest req,ref float val) => val*=(float)Factor(req);
    public override string ExplanationPart(StatRequest req)
    {
        double change=Factor(req)-1;
        return Math.Abs(change)<1e-6 ? null : "RimDND · Class   "+(change*100).ToString("+0.##;-0.##;0")+"%";
    }
}
