using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    static DamageDef NecroticDamage => DefDatabase<DamageDef>.GetNamed("RimRealms_Necrotic");
    int chillEnd, enfeebleEnd, falseLifeEnd;
    float falseLifePool;
    internal bool HealingBlocked => chillEnd>PowerTick;
    bool FalseLifeActive => falseLifeEnd>PowerTick && falseLifePool>0;

    void ExposeGrave()
    {
        Scribe_Values.Look(ref chillEnd,"rdChillEnd");
        Scribe_Values.Look(ref enfeebleEnd,"rdEnfeebleEnd");
        Scribe_Values.Look(ref falseLifeEnd,"rdFalseLifeEnd");
        Scribe_Values.Look(ref falseLifePool,"rdFalseLifePool");
    }

    string GraveSummary
    {
        get {
            if(!HealingBlocked && enfeebleEnd<=PowerTick && !FalseLifeActive)return "";
            var parts=new List<string>();
            if(HealingBlocked)parts.Add("Chill Touch "+Remaining(chillEnd));
            if(enfeebleEnd>PowerTick)parts.Add("Enfeebled "+Remaining(enfeebleEnd));
            if(FalseLifeActive)parts.Add($"False Life {falseLifePool:0.#} "+Remaining(falseLifeEnd));
            return string.Join(" · ",parts);
        }
    }

    string GraveDescription(string id) => id switch {
        "chill" => "Deal 8 necrotic damage and block RimRealms wound healing for 6s. Touch.",
        "falseLife" => "Absorb up to 16 damage over 30s. Self only. Does not stack.",
        "enfeeble" => "Halve one enemy’s direct physical melee damage for 12s. Range 18 cells.",
        "drain" => "Deal 24 necrotic damage to a flesh target and heal your wounds for half the damage dealt. Touch.",
        "blight" => "Deal 44 necrotic damage to one flesh target. Range 18 cells.",
        _ => null
    };

    bool GraveTarget(string id,Pawn target)
    {
        if(id=="falseLife")return target==Caster && !FalseLifeActive;
        if(!AutoTarget(target))return false;
        return id switch {
            "chill" => InSight(Caster,target,1.5f) && target.GetComp<OriginComp>()!=null,
            "enfeeble" => InSight(Caster,target,18) && target.GetComp<OriginComp>() is OriginComp foe &&
                foe.enfeebleEnd<=PowerTick,
            "drain" => target.RaceProps.IsFlesh && InSight(Caster,target,1.5f),
            "blight" => target.RaceProps.IsFlesh && InSight(Caster,target,18),
            _ => false
        };
    }

    bool ResolveGrave(string id,Pawn target)
    {
        if(!GraveTarget(id,target))return false;
        switch(id){
            case "falseLife":
                falseLifePool=16;
                falseLifeEnd=PowerTick+1800;
                break;
            case "enfeeble":
                target.GetComp<OriginComp>().enfeebleEnd=PowerTick+720;
                break;
            case "chill":
                target.GetComp<OriginComp>().chillEnd=PowerTick+360;
                PrayerHit(target,NecroticDamage,8);
                break;
            case "drain":
                CombatFeedback.Play(BattleCue.Impact,target.DrawPos,target.Map,false);
                var result=target.TakeDamage(new DamageInfo(NecroticDamage,24,0f,-1,Caster));
                int amount=(int)(result.totalDamageDealt/2);
                if(amount>0 && Caster.Spawned && !Caster.Dead)HealWounds(Caster,amount);
                break;
            case "blight":
                PrayerHit(target,NecroticDamage,44);
                break;
            default:return false;
        }
        return true;
    }

    void GraveDamage(ref DamageInfo hit,ref bool absorbed)
    {
        if(absorbed || hit.Amount<=0 || !hit.Def.harmsHealth)return;
        if(!hit.Def.isRanged && !hit.Def.isExplosive && hit.Instigator is Pawn source && source!=Caster &&
            source.Spawned && source.Map==Caster.Map && source.Position.AdjacentTo8WayOrInside(Caster.Position) &&
            hit.Weapon?.IsRangedWeapon!=true && hit.Def.armorCategory?.defName is "Sharp" or "Blunt" &&
            hit.Def.ExternalViolenceFor(Caster) && source.GetComp<OriginComp>() is OriginComp attacker &&
            attacker.enfeebleEnd>PowerTick)
            hit.SetAmount(hit.Amount*.5f);
        if(FalseLifeActive)BlockImpact(ref hit,ref absorbed,ref falseLifePool);
    }
}
