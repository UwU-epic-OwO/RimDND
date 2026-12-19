using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class SummonedPawn
{
    int powerReady;
    bool powerOff;
    internal string Aspect=>IsFey?"fey":IsEarth?"earth":SpiritId;
    internal static (string name,string detail,int icon) Gift(string id)=>id switch{
        "beast"=>("Pack tactics","When you wound a foe in melee beside another ally, stun it for 1.5 seconds. Recharges in 6 seconds.",65),
        "construct"=>("Interpose","Block up to 24 damage from a hit of 10 or more against an adjacent ally. Recharges in 6 seconds.",66),
        "celestial"=>("Healing light","Every 12 seconds, mend up to 10 points of fresh wounds on a visible ally within 6 cells. Downed allies take priority.",67),
        "fiend"=>("Hellfire claws","A melee hit deals 14 extra fire damage without setting the ground ablaze. Recharges in 6 seconds.",68),
        "aberration"=>("Mind lash","On hitting a foe, deal 12 psychic damage. A failed DC 15 Wisdom save also stuns it for 2 seconds. Recharges in 6 seconds.",69),
        "earth"=>("Stone fist","A melee hit stuns a foe for 2 seconds. Recharges in 6 seconds.",53),
        "fey"=>("Briar sting","On hitting a foe, deal 10 extra piercing damage. Recharges in 6 seconds.",49),
        _=>default
    };
    string SpiritPowerText=>Gift(Aspect).name+(powerOff?" · off":powerReady>GenTicks.TicksGame?$" · {(powerReady-GenTicks.TicksGame)/60f:0.#}s":" · ready");
    Command_Toggle SpiritToggle(){
        var gift=Gift(Aspect);
        return new Command_Toggle{
            defaultLabel=gift.name,defaultDesc=gift.detail,icon=DivineArt.Icon(gift.icon),
            isActive=()=>!powerOff,toggleAction=()=>powerOff=!powerOff
        };
    }
    bool CanUseGift=>!powerOff && GenTicks.TicksGame>=powerReady && Spawned && !Downed && !Dead && this.Awake() && !InMentalState && stances?.stunner.Stunned!=true;
    void SpendGift(int ticks,BattleCue cue){
        powerReady=GenTicks.TicksGame+ticks;
        CombatFeedback.Play(cue,DrawPos,Map,false);
    }
    int nextScan;
    void TickSpiritPower(int delta){
        if(Aspect!="celestial" || !CanUseGift || (nextScan-=delta)>0)return;
        nextScan=60;
        if(OriginComp.HealNearby(this))
            SpendGift(720,BattleCue.Heal);
    }
    internal static void Interpose(Pawn ally,ref DamageInfo hit){
        if(!ally.Spawned || ally.Faction!=Faction.OfPlayer || hit.Amount<10 || !hit.Def.harmsHealth ||
            hit.Instigator is not Pawn foe || !foe.HostileTo(ally))return;
        foreach(var offset in GenAdj.AdjacentCells){
            var cell=ally.Position+offset;
            if(!cell.InBounds(ally.Map) || cell.GetFirstPawn(ally.Map) is not SummonedPawn guard ||
                guard.Aspect!="construct" || guard.Faction!=ally.Faction || !guard.CanUseGift ||
                !GenSight.LineOfSight(guard.Position,ally.Position,ally.Map,true))continue;
            guard.SpendGift(360,BattleCue.Block);
            hit.SetAmount(System.Math.Max(0,hit.Amount-24));
            MoteMaker.ThrowText(ally.DrawPos,ally.Map,"Interpose");
            return;
        }
    }
    internal void SpiritHit(Pawn target,DamageInfo hit){
        if(!CanUseGift || !target.Spawned || target.Map!=Map || target.Downed || target.Dead ||
            !target.HostileTo(this) || hit.Def.isExplosive || hit.Def.armorCategory?.defName is not ("Sharp" or "Blunt") ||
            TypedResistance.IsSpellImpact(target,hit))return;
        if(Aspect is not ("aberration" or "fey") && (hit.Def.isRanged || !Position.AdjacentTo8WayOrInside(target.Position)))return;
        switch(Aspect){
            case "beast":
                foreach(var offset in GenAdj.AdjacentCells){
                    var cell=target.Position+offset;
                    if(!cell.InBounds(Map) || cell.GetFirstPawn(Map) is not Pawn mate || mate==this ||
                       mate.Downed || mate.Faction!=Faction || !GenSight.LineOfSight(cell,target.Position,Map,true))continue;
                    SpendGift(360,BattleCue.Strike);
                    target.stances?.stunner.StunFor(90,this);
                    return;
                }
                return;
            case "earth":
                SpendGift(360,BattleCue.Impact);
                target.stances?.stunner.StunFor(120,this);
                return;
            case "fiend":
                SpendGift(360,BattleCue.Kindle);
                target.TakeDamage(new DamageInfo(DamageDefOf.Burn,14,.35f,-1,this));
                return;
            case "fey":
                SpendGift(360,BattleCue.Strike);
                target.TakeDamage(new DamageInfo(DamageDefOf.Stab,10,.3f,-1,this));
                return;
            case "aberration":
                SpendGift(360,BattleCue.Focus);
                target.GetComp<OriginComp>()?.MindLash(this);
                return;
        }
    }
}

public sealed partial class OriginComp
{
    internal static bool HealNearby(SummonedPawn source){
        Pawn chosen=null;
        float priority=0;
        foreach(var ally in source.Map.mapPawns.SpawnedPawnsInFaction(source.Faction)){
            if(ally==source || ally.Dead || ally.HostileTo(source) || !ally.Position.InHorDistOf(source.Position,6) ||
                WorstWound(ally) is not Hediff_Injury wound || !GenSight.LineOfSight(source.Position,ally.Position,source.Map,true))continue;
            float score=wound.Severity+(ally.Downed?1000:0);
            if(score>priority){chosen=ally;priority=score;}
        }
        return chosen!=null && HealWounds(chosen,10);
    }
    internal void MindLash(SummonedPawn source){
        if(!RollSave(source.thingIDNumber,source.LabelShort,Ability.WIS,15,"Mind lash"))
            Caster.stances?.stunner.StunFor(120,source);
        using(TypedResistance.Spell(Caster,source,DamageDefOf.Blunt,"mindLash"))
            Caster.TakeDamage(new DamageInfo(DamageDefOf.Blunt,12,2f,-1,source));
    }
}
