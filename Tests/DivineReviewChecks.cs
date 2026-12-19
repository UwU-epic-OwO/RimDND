using System;
using System.Linq;
using RimWorld;
using Verse;
using C=RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeDivineReview(Action<bool,string> check){
        using(TypedResistance.Spell(Caster,Caster,RadiantDamage,"blessedStrike"))
            check(TypedResistance.Classify(Caster,new DamageInfo(RadiantDamage,8,instigator:Caster))==DamageFamily.Radiant,"Blessed Strikes use radiant class damage");
        var old=(build,usedCharges,devotionLock,cloakEnd,circleEnd,circlePulse,pledgeEnd,vowedFoe,blessedOn);
        void Train(C c,string sub,int rank){
            build=new Progression{XP=355000};
            for(int i=1;i<=rank;i++)
                if(!build.Take(c,build.NeedsTraining(c)?build.AvailableTrainings(c).First():"","",i==3?sub:""))
                    throw new Exception("Divine review training "+c+i);
            usedCharges=null;
            devotionLock=cloakEnd=circleEnd=circlePulse=pledgeEnd=0;
            Invalidate();
        }
        try{
            Caster.stances.SetStance(new Stance_Mobile());
            Train(C.Cleric,"Light",18);
            check(ReviewKnown("divineSpark") && ReviewKnown("turnDead") && ReviewKnown("dawnBurst") &&
                ReviewPool("dawnBurst")==("channel",4),"Channel Divinity shared pool");
            check(!ReviewUse("divineSpark") && Charges("channel",4)==4,"Invalid Spark preserves Channel Divinity");
            blessedOn=true;
            DivineReviewActions().Single(a=>a.Id=="blessedStrike").Use();
            check(!blessedOn,"Blessed Strikes switch");
            Train(C.Druid,"Sea",14);
            check(ReviewUse("seaWrath") && circleEnd==PowerTick+1800 && ShapeLeft==2 && !ReviewUse("seaWrath"),"Sea spends one Wild Shape");
            Train(C.Druid,"Stars",14);
            check(ReviewUse("starsArcher") && !ReviewKnown("seaWrath") && ShapeLeft==2,"Stars spends one Wild Shape");
            Train(C.Ranger,"Hunter",14);
            check(ReviewUse("natureVeil") && DivineReviewFactor("HuntingStealth")==1.6 && !ReviewUse("natureVeil"),"Nature's Veil cooldown");
            Train(C.Paladin,GloryOath,11);
            check(ReviewUse("peerless") && DivineReviewFactor("CarryingCapacity")==2 &&
                Charges("paladinChannel",3)==2 && Charges("channel",2)==2 && ChargeDelay("paladinChannel")==SlotDay/4,"Paladin channel independent of Cleric");
            pledgeEnd=PowerTick;
            TickDivineReview();
            check(DivineReviewFactor("MoveSpeed")==1,"Oath power expires");
        }finally{
            (build,usedCharges,devotionLock,cloakEnd,circleEnd,circlePulse,pledgeEnd,vowedFoe,blessedOn)=old;
            Invalidate();
        }
    }
}
