using System;
using System.Linq;
using RimWorld;
using Verse;
using C=RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeArcaneReview(Action<bool,string> check){
        var state=(build,usedCharges,pausedAutomation,lastSongContact,valorDie,inspiredUntil,reactionUntil,bendLuck);
        void Train(C c,string sub,int levels){
            build=new Progression{XP=355000};
            usedCharges=null;
            reactionUntil=0;
            for(int n=1;n<=levels;n++)
                if(!build.Take(c,build.NeedsTraining(c)?build.AvailableTrainings(c).First():"","",n==3?sub:""))
                    throw new Exception("Arcane review "+sub+" "+n);
            Invalidate();
        }
        try{
            pausedAutomation=false;
            Train(C.Bard,"Valor",18);
            lastSongContact=PowerTick-3601;
            int cap=HeroCapacity(C.Bard);
            SpendCharge("inspire",cap,cap);
            ArcaneContact();
            check(SongLeft==Math.Min(cap,2),"Superior Inspiration restores up to two uses");
            SpendSong();
            ArcaneContact();
            check(SongLeft==Math.Min(cap,2)-1,"Repeated combat does not refresh Inspiration");
            valorDie=BardDie;
            inspiredUntil=PowerTick+180;
            var hit=new DamageInfo(DamageDefOf.Cut,10,weapon:ThingDef.Named("MeleeWeapon_LongSword"));
            ValorStrike(ref hit);
            float amount=hit.Amount;
            ValorStrike(ref hit);
            check(BardDie==12 && amount>10 && amount<=22 && hit.Amount==amount && valorDie==0,"One Combat Inspiration die");
            var failed=new SaveRoll{die=3,dc=12,ability=Ability.WIS};
            check(TrySaveAid(failed,true,12) && failed.die>=3 && reactionUntil==PowerTick+360,"Countercharm reroll and reaction");
            Train(C.Sorcerer,"Clockwork",6);
            failed=new SaveRoll{die=4,dc=10};
            pausedAutomation=true;
            check(!TrySaveAid(failed,false,10),"Paused Restore Balance");
            pausedAutomation=false;
            check(!TrySaveAid(failed,false,11) && TrySaveAid(failed,false,10) && failed.Passed &&
                Charges("restoreBalance",Proficiency)==Proficiency-1,"Restore Balance spends only on a rescue");
            Train(C.Sorcerer,"Wild Magic",6);
            failed=new SaveRoll{die=5,dc=9};
            bendLuck=false;
            check(!TrySaveAid(failed,false,9),"Bend Luck requires opting in");
            ArcaneReviewActions().Single(a=>a.Id=="bendLuck").Use();
            check(TrySaveAid(failed,false,9) && failed.modifier is >=1 and <=4 && Charges("sorcery",6)==5,"Bend Luck costs one point");
            check(TrySaveAid(new SaveRoll{die=1,dc=10},true,10) && Charges("tides",1)==0,"Tides has its own return");
            Train(C.Warlock,"Archfey",10);
            check(ArcaneReviewActions().Any(a=>a.Id=="beguilingDefense"),"Archfey reaction unlock");
            Train(C.Bard,"Glamour",14);
            check(ArcaneReviewActions().Any(a=>a.Id=="majestic"),"Glamour reaction unlock");
        }finally{
            (build,usedCharges,pausedAutomation,lastSongContact,valorDie,inspiredUntil,reactionUntil,bendLuck)=state;
            Invalidate();
        }
    }
}
