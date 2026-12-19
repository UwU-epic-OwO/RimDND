using System;
using System.Linq;
using RimWorld;
using Verse;
using C=RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ReviewSave(bool reload,Action<bool,string> check){
        if(!reload){
            build=new Progression{XP=355000};
            Read();
            for(int n=1;n<=20;n++){
                string feat=n switch{4=>"Durable",8=>"Healer",19=>"Boon of Recovery",_=>""};
                if(!Advance(C.Monk,n==1?Progression.Trainings(C.Monk)[0]:"","",n==3?"Warrior of Mercy":"",null,feat))
                    throw new Exception("Mercy "+n);
            }
            fieldReady=PowerTick+360;
            SpendCharge(DicePool,20);
            standEnabled=critOn=blessedOn=valorDamage=false;
        }
        var b=Read();
        int Natural(int i)=>b.Base[i]+Math.Min(3,b.Child[i]+b.Adult[i]);
        check(build.Rank(C.Monk)==20 && b.Scores[1]==Natural(1)+4 && b.Scores[4]==Natural(4)+4,"Body and Mind applies once");
        check(!standEnabled && !critOn && !blessedOn && !valorDamage,"Review toggles preserved");
        check(fieldReady>PowerTick && Charges(DicePool,20)==19 && RecoveryFeatActions().Count()==4,"Hit Die timer and recovery actions preserved");
        if(!reload)GameDataSaveLoader.SaveGame("ReviewCheck");
    }
    internal void ProbeRecoveryFeats(Action<bool,string> check){
        var state=(build,usedCharges,fieldReady,boonReady,nextFieldDie,standPending,standEnabled,pausedAutomation);
        var cut=(Hediff_Injury)HediffMaker.MakeHediff(HediffDef.Named("Cut"),Caster,Caster.RaceProps.body.corePart);
        try{
            pausedAutomation=false;
            usedCharges=null;fieldReady=boonReady=nextFieldDie=0;
            build=new Progression{XP=355000};
            for(int n=1;n<=19;n++){
                string feat=n switch{4=>"Durable",8=>"Healer",19=>"Boon of Recovery",_=>""};
                if(!build.Take(C.Barbarian,n==1?Progression.Trainings(C.Barbarian)[0]:"","",n==3?"Berserker":"",null,feat))
                    throw new Exception("Recovery feats "+n);
            }
            Caster.stances.SetStance(new Stance_Mobile());
            check(RecoveryFeatActions().Count()==4 && FieldSize==12,"Recovery feat commands and d12 Hit Dice");
            check(!Treat("durable",null) && Charges(DicePool,19)==19,"No charge on invalid patient");
            cut.Severity=10;
            Caster.health.AddHediff(cut);
            check(Treat("durable",Caster) && cut.Severity<10 && !Treat("firstAid",Caster) &&
                usedCharges.Single().due==PowerTick+SlotDay,"One Hit Die spent, shared cooldown, rolling recovery");
            fieldReady=0;
            cut.Severity=10;
            if(!Caster.health.hediffSet.hediffs.Contains(cut))Caster.health.AddHediff(cut);
            check(Treat("firstAid",Caster) && cut.Severity<=3 && Charges(DicePool,19)==17,"Battle Medic uses class Hit Dice and proficiency");
            cut.Severity=10;
            if(!Caster.health.hediffSet.hediffs.Contains(cut))Caster.health.AddHediff(cut);
            check(Treat("recoverVitality",Caster) && Charges(RecoveryPool,10)==9 && boonReady==PowerTick+360,"Recover Vitality uses separate dice");
            standEnabled=true;standPending=true;
            TickRecoveryFeats();
            check(!standPending && Charges("lastStand",1)==1,"Standing pawn preserves Last Stand");
        }finally{
            if(Caster.health.hediffSet.hediffs.Contains(cut))Caster.health.RemoveHediff(cut);
            (build,usedCharges,fieldReady,boonReady,nextFieldDie,standPending,standEnabled,pausedAutomation)=state;
            Invalidate();
        }
    }
}
