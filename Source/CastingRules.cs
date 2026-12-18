using System;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    // All spells currently in the book have a verbal component.
    const float ComponentMinimum=.25f;
    static bool NeedsHands(string id)=>id is not ("word" or "massWord" or "lifePrayer" or "misty" or "door");
    internal static bool OptionalRitual(string id)=>id is "repose" or "silence";
    internal static bool Ritual(string id,int rank)=>id is "unseen" or "familiar" || rank==0 && OptionalRitual(id);
    internal static string Components(string id){
        string result=NeedsHands(id)?"V · S":"V";
        int cost=SilverCost(id);
        if(cost>0)result+=" · M  "+cost+" silver"+(id is "holyAura" or "bless"?" focus":"");
        return result;
    }
    static float CastingSpeed(string id,float talking,float hands)=>
        Math.Min(1.5f,NeedsHands(id)?Math.Min(talking,hands):talking);
    float CapacityForSpell(string id)=>CastingSpeed(id,
        Caster.health.capacities.GetLevel(PawnCapacityDefOf.Talking),
        Caster.health.capacities.GetLevel(PawnCapacityDefOf.Manipulation));
    string ComponentProblem(string id){
        if(Silenced)return "Silenced · "+Remaining(silenceEnd);
        if(Caster.health.capacities.GetLevel(PawnCapacityDefOf.Talking)<ComponentMinimum)
            return "Verbal · requires 25% Talking";
        if(NeedsHands(id) && Caster.health.capacities.GetLevel(PawnCapacityDefOf.Manipulation)<ComponentMinimum)
            return "Somatic · requires 25% Manipulation";
        return null;
    }
    internal string CastingNotes(string id){
        string notes=NeedsHands(id)?"V · S   Requires 25% Talking and Manipulation. The lower capacity sets casting speed.":"V   Requires 25% Talking. Speech sets casting speed.";
        if(SilverCost(id)>0)notes+="\n"+(id is "bless" or "holyAura"?"Reusable focus · Keep ":"Consumed on success · Pay ")+SilverCost(id)+" silver in colony storage. One gold covers 10 silver.";
        if(OptionalRitual(id))notes+=$"\nRight-click in Spells for a {Warmup(id,0)/60f:0.##}s ritual without a slot.";
        if(Medical(id))notes+="\nManual care accepts any faction. Automatic care and secondary targets stay in your faction.";
        return notes;
    }
    int Warmup(string id,int rank=-1){
        int ticks=Ritual(id,rank)?600:BaseWarmup(id);
        return (int)Math.Ceiling(ticks/Math.Max(ComponentMinimum,CapacityForSpell(id)));
    }

    static float ManualRange(string id)=>id switch{
        "bolt" or "ray" or "guiding" or "strike" or "sun"=>24,
        "revivify"=>6,
        "inflict" or "chill" or "drain" or "guidance"=>1.5f,
        _=>ReturnSpell(id)?1.5f:Reach(id)
    };
    bool InCastPosition(string id,Thing target)=>target!=null && target.Spawned && target.Map==Caster.Map &&
        (target.Position==Caster.Position || Caster.Position.InHorDistOf(target.Position,ManualRange(id)) &&
        GenSight.LineOfSight(Caster.Position,target.Position,Caster.Map,true));
    bool VisiblePawn(Pawn p)=>p!=null && p.Spawned && !p.Dead && Caster.Spawned &&
        p.Map==Caster.Map && !p.Position.Fogged(p.Map);
    bool ManualTarget(string id,Thing target){
        if(ReturnSpell(id))return ReturnCandidate(id,target as Corpse);
        if(target is not Pawn p || !VisiblePawn(p))return false;
        if(id is "bolt" or "ray")return p!=Caster && p.Position!=Caster.Position;
        return DivineCandidate(id,p,false);
    }

    static bool Medical(string id)=>id is "word" or "cure" or "spare" or "massWord" or "massCure" or
        "heal" or "massHeal" or "lifePrayer" or "regenerate" or "antidote" or "restore" or "greater";
    bool Patient(Pawn p)=>VisiblePawn(p) && p.RaceProps.IsFlesh && RimDndMod.Included(p);
    bool OffensiveCandidate(Pawn p)=>VisiblePawn(p) && p!=Caster && !p.Downed &&
        (p.HostileTo(Caster) || p==OrderedTarget() && p.Faction==null && p.RaceProps.Animal);
    bool DivineCandidate(string id,Pawn p,bool automatic){
        if(!VisiblePawn(p))return false;
        if(id=="familiar")return !automatic && p==Caster && !HasFamiliar;
        if(id=="unseen")return !automatic && p==Caster && !HasServant;
        if(GraveSpell(id))return !automatic && id!="animate" && GraveCandidate(id,p);
        if(CombatPrayerDescription(id)!=null)return !automatic && PrayerCandidate(id,p);
        if(id=="sacred")return OffensiveCandidate(p) && (!automatic || p.Position.InHorDistOf(Caster.Position,8*(int)Mode(id)));
        return (!automatic && Medical(id)?Patient(p):Friendly(p)) && Eligible(id,p) &&
            (!automatic || MendPriority(p)>=4-(int)Mode(id));
    }
}
