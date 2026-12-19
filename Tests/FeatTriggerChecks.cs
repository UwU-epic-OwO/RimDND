using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeFeatTriggers(Action<bool,string> check){
        var state=(build,hewReady,deadeyeReady,skirmishReady,skirmishUntil,hewTick,hewVictim);
        var flags=(hewEnabled,deadeyeEnabled,skirmishEnabled);
        try{
            build=new Progression{XP=355000};
            const PathClass path=PathClass.Wizard;
            for(int n=1;n<=12;n++){
                string feat=n switch{4=>"Great Weapon Master",8=>"Sharpshooter",12=>"Speedy",_=>""};
                if(!build.Take(path,n==1?Progression.Trainings(path)[0]:"","",n==3?"Evocation":"",null,feat))
                    throw new Exception("Feat trigger training level "+n);
            }
            hewReady=deadeyeReady=skirmishReady=skirmishUntil=0;
            hewEnabled=deadeyeEnabled=skirmishEnabled=true;
            check(FeatActions().Count()==3 && FeatActions().All(x=>x.Toggle && !x.CanAuto),"All classes get toggled feat triggers");
            DamageInfo Sword()=>new(DamageDefOf.Cut,10,weapon:ThingDef.Named("MeleeWeapon_LongSword"));
            var slash=Sword();
            int target=Caster.thingIDNumber;
            ResolveFeatStrike(target,ref slash,true,1);
            check(slash.Amount==18 && FeatFactor("MoveSpeed")==1.5,"Hew scales by character level and Speedy grants a burst");
            slash=Sword();
            ResolveFeatStrike(target,ref slash,true,1);
            check(slash.Amount==10 && hewReady==PowerTick+360,"Hew recovery");
            FeatDefeat(Caster);
            check(hewReady==0 && skirmishReady>PowerTick,"Hew refreshes separately on defeat");
            FeatActions().Single(x=>x.Id=="featHew").Use();
            ResolveFeatStrike(target,ref slash,true,1);
            check(slash.Amount==10,"Hew toggle");
            skirmishUntil=PowerTick;
            TickFeatTriggers();
            check(FeatFactor("MoveSpeed")==1 && skirmishReady>PowerTick,"Speedy burst expires before recovery");
            DamageInfo Shot()=>new(DamageDefOf.Bullet,20,weapon:ThingDef.Named("Gun_AssaultRifle"));
            var shot=Shot();
            ResolveFeatStrike(target,ref shot,false,121);
            check(shot.Amount==20 && !shot.IgnoreArmor,"Close shot preserves Sharpshooter");
            ResolveFeatStrike(target,ref shot,false,144);
            check(shot.Amount==27 && shot.IgnoreArmor,"Sharpshooter at exactly twelve cells");
            shot=Shot();
            ResolveFeatStrike(target,ref shot,false,400);
            check(shot.Amount==20 && !shot.IgnoreArmor,"One empowered round per burst");
        }finally{
            (build,hewReady,deadeyeReady,skirmishReady,skirmishUntil,hewTick,hewVictim)=state;
            (hewEnabled,deadeyeEnabled,skirmishEnabled)=flags;
            Invalidate();
        }
    }
}
