using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    const string DicePool="fieldDice",RecoveryPool="recoveryDice";
    int fieldReady,boonReady;
    bool standEnabled=true,standPending;
    void ExposeRecoveryFeats(){
        Scribe_Values.Look(ref nextFieldDie,"rrFieldDie");
        Scribe_Values.Look(ref fieldReady,"rrFieldReady");
        Scribe_Values.Look(ref boonReady,"rrBoonReady");
        Scribe_Values.Look(ref standEnabled,"rrLastStand",true);
        Scribe_Values.Look(ref standPending,"rrStandPending");
    }

    // One die per class level, spent in level order. The rolling timer queue returns
    // the oldest use first, so the next die rotates without changing earned levels.
    int nextFieldDie;
    int FieldSize=>Progression.Die(Build.ClassAt(1+nextFieldDie%Build.Level));
    bool CanTreat(Pawn p)=>p is {Spawned:true,Dead:false} && Caster.Spawned && p.Map==Caster.Map &&
        p.Faction==Caster.Faction && !p.HostileTo(Caster) && p.RaceProps.IsFlesh &&
        (p==Caster || InSight(Caster,p,1.5f)) && WorstWound(p)!=null;
    string FieldLock(string id){
        if(!Ready || CastingSpell || Caster.stances?.stunner.Stunned==true)return "Unavailable";
        if(id=="firstAid" && (Caster.WorkTagIsDisabled(WorkTags.Caring) ||
            !Caster.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)))return "Cannot provide medical care";
        bool boon=id=="recoverVitality";
        int due=boon?boonReady:fieldReady;
        if(due>PowerTick)return "Ready in "+Remaining(due);
        if(Charges(boon?RecoveryPool:DicePool,boon?10:Build.Level)==0)return "No dice remaining";
        if(id!="firstAid" && !CanTreat(Caster))return "No fresh injuries";
        return null;
    }
    bool Treat(string id,Pawn patient){
        string feat=id switch{"firstAid"=>"Healer","recoverVitality"=>"Boon of Recovery","durable"=>"Durable",_=>null};
        if(feat==null || !Active || !Build.HasFeat(feat) || FieldLock(id)!=null ||
            (id!="firstAid" && patient!=Caster) || !CanTreat(patient))return false;
        bool boon=id=="recoverVitality";
        int die=boon?10:FieldSize;
        int amount=Rand.RangeInclusive(1,die);
        if(id=="firstAid"){
            if(amount==1)amount=Rand.RangeInclusive(1,die);
            amount+=Proficiency;
        }
        if(!HealWounds(patient,amount))return false;
        if(boon){
            SpendCharge(RecoveryPool,10);
            boonReady=PowerTick+360;
        }else{
            SpendCharge(DicePool,Build.Level);
            nextFieldDie=(nextFieldDie+1)%Build.Level;
            fieldReady=PowerTick+360;
        }
        CombatFeedback.Play(BattleCue.Heal,patient.DrawPos,patient.Map);
        return true;
    }
    CombatAction FieldAction(string id,string title,string detail){
        bool boon=id=="recoverVitality";
        string pool=boon?RecoveryPool:DicePool;
        int cap=boon?10:Build.Level;
        return new CombatAction{
            Id=id,Name=title,Kind=TrayKind.Martial,Icon=boon?59:id=="firstAid"?46:44,
            Count=$"{Charges(pool,cap)}/{cap} · d{(boon?10:FieldSize)}",
            Description=detail+"\n"+(boon?"":"Healer and Durable share your Hit Dice and cooldown. ")+
                "Only fresh injuries can heal. Recharges in 6 seconds.\n"+ChargeForecast(pool),
            Disabled=FieldLock(id),CanReserve=true,
            Policy="Treat a downed patient or a wound of at least 10 / 6 / 3 damage.",
            Use=()=>{
                if(id!="firstAid"){Treat(id,Caster);return;}
                Find.Targeter.BeginTargeting(new TargetingParameters{
                    canTargetPawns=true,canTargetBuildings=false,canTargetSelf=true,
                    validator=t=>CanTreat(t.Thing as Pawn)
                },t=>Treat(id,t.Thing as Pawn));
            }
        };
    }
    IEnumerable<CombatAction> RecoveryFeatActions(){
        if(Build.HasFeat("Healer"))yield return FieldAction("firstAid","Battle Medic",
            $"Mend yourself or an adjacent ally for 1d{FieldSize} + {Proficiency}. Reroll a 1 once.");
        if(Build.HasFeat("Durable"))yield return FieldAction("durable","Speedy Recovery",
            $"Spend one Hit Die to mend 1d{FieldSize} points of your own injuries.");
        if(!Build.HasFeat("Boon of Recovery"))yield break;
        yield return FieldAction("recoverVitality","Recover Vitality","Spend one recovery die to mend 1d10 points of your own injuries.");
        yield return new CombatAction{
            Id="lastStand",Name="Last Stand",Kind=TrayKind.Reactions,Icon=59,Toggle=true,CanAuto=false,
            Count=!standEnabled?"Off":Charges("lastStand",1)>0?"Ready":"Spent",
            Description="If downed, heal fresh injuries up to half your class hit points. Cannot undo death or regrow limbs.\n"+ChargeForecast("lastStand"),
            Use=()=>standEnabled=!standEnabled
        };
    }
    bool AutoRecoveryFeats(){
        if(!CanAutomate || CastingSpell)return false;
        bool Try(string id,string feat){
            if(!Auto(id) || !Build.HasFeat(feat) || FieldLock(id)!=null)return false;
            int left=id=="recoverVitality"?Charges(RecoveryPool,10):Charges(DicePool,Build.Level);
            if(left==1 && Reserve(id))return false;
            float limit=Mode(id) switch {AutoMode.Cautious=>10,AutoMode.Balanced=>6,_=>3};
            Pawn best=null;
            void Consider(Pawn p){
                if(!CanTreat(p))return;
                float weight=WorstWound(p).Severity+(p.Downed?1000:0);
                if(weight>=limit){best=p;limit=weight;}
            }
            Consider(Caster);
            if(id=="firstAid")
                foreach(var offset in GenAdj.AdjacentCells){
                    var cell=Caster.Position+offset;
                    if(cell.InBounds(Caster.Map))Consider(cell.GetFirstPawn(Caster.Map));
                }
            return best!=null && Treat(id,best);
        }
        return Try("firstAid","Healer") || Try("durable","Durable") || Try("recoverVitality","Boon of Recovery");
    }
    // Resolve after Barbarian recovery and outside the health tracker's downing callback.
    void TickRecoveryFeats(){
        if(!standPending)return;
        standPending=false;
        if(!Caster.Spawned || !Caster.Downed || Caster.Dead || !standEnabled || AutoPaused || LostTraining ||
            !Build.HasFeat("Boon of Recovery") || Charges("lastStand",1)==0)return;
        if(HealWounds(Caster,(Build.HitPoints+1)/2)){
            SpendCharge("lastStand",1);
            Cue(BattleCue.Heal);
        }
    }
}
