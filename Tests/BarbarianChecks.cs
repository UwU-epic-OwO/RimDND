using System;
using System.Linq;
using RimWorld;
using Verse;
using C=RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void BarbarianSave(bool reload,Action<bool,string> check){
        check(BlocksDefense(ThingDef.Named("Apparel_PlateArmor")) && BlocksDefense(ThingDef.Named("Apparel_FlakVest")) &&
            BlocksDefense(ThingDef.Named("Apparel_PowerArmor")) && !BlocksDefense(ThingDef.Named("Apparel_PowerArmorHelmet")) &&
            !BlocksDefense(ThingDef.Named("Apparel_ShieldBelt")) && !BlocksDefense(ThingDef.Named("Apparel_BasicShirt")),
            "Torso armor blocks defense, helmet, shield and shirt allowed");
        if(!reload){
            build=new Progression{XP=355000};
            for(int n=1;n<=20;n++)
                if(!Advance(C.Barbarian,n==1?Progression.Trainings(C.Barbarian)[0]:"","",n==3?"Wild Heart":"",null))
                    throw new Exception("Wild Heart "+n);
            SetSpirit(3,"Eagle");
            SetSpirit(14,"Falcon");
            mastery="Topple";rider="Sunder";secondRider="Forceful";reckless=true;
            masteryReady=PowerTick+360;
            relentlessOn=false;
        }
        var b=Read();
        int Natural(int i)=>b.Base[i]+Math.Min(3,b.Child[i]+b.Adult[i]);
        check(BarbarianRank==20 && b.Scores[0]==Natural(0)+4 && b.Scores[2]==Natural(2)+4,"Champion scores and class rank");
        check(WildAspect(3)=="Eagle" && WildAspect(14)=="Falcon" && mastery=="Topple" && rider=="Sunder" &&
            secondRider=="Forceful" && reckless && !relentlessOn && masteryReady>PowerTick,"Mastery, spirits, two blows and cooldown");
        if(!reload)GameDataSaveLoader.SaveGame("BarbarianTest");
    }

    internal void ProbeBarbarian(Action<bool,string> check){
        var state=(build,heroUntil,heroReady,usedCharges,reckless,rider,secondRider,mastery,masteryReady,brutalReady,pounceUntil,rageLimit,lastRageContact);
        Pawn foe=null;
        try{
            build=new Progression{XP=355000};
            for(int n=1;n<=20;n++)
                if(!build.Take(C.Barbarian,n==1?Progression.Trainings(C.Barbarian)[0]:"","",n==3?"Berserker":""))
                    throw new Exception("Barbarian "+n);
            var b=new Block();
            ApplySpent(b);ApplySpent(b);
            check(b.Scores[0]==14 && b.Scores[2]==14 && b.Scores[1]==10 && Build.AllocationCap(0)==24,"Primal Champion applied once");
            Caster.stances.SetStance(new Stance_Mobile());
            heroReady=heroUntil=null;usedCharges=null;
            check(TryHero(C.Barbarian) && BarbarianFactor("MoveSpeed")==1.75 && heroUntil[C.Barbarian]==PowerTick+3600,"Pounce and extended Rage");
            check(SpendCharge("rage",6,5),"Exhaust Rage");
            lastRageContact=PowerTick-901;
            MarkCombat();
            check(Charges("rage",6)==6 && Charges("persistentRage",1)==0,"Persistent Rage refresh");
            var cell=GenAdj.CellsAdjacent8Way(Caster).First(c=>c.Standable(Caster.Map) && c.GetFirstPawn(Caster.Map)==null);
            foe=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,Caster.Map.Tile);
            GenSpawn.Spawn(foe,cell,Caster.Map);
            var other=foe.GetComp<OriginComp>();
            reckless=true;rider="Stagger";secondRider="Sunder";mastery="Off";
            brutalReady=masteryReady=0;
            var hit=new DamageInfo(DamageDefOf.Cut,10,.1f,-1,Caster,null,ThingDef.Named("MeleeWeapon_LongSword"));
            check(BarbarianFactor("MeleeHitChance")==.8,"Brutal Strike trades accuracy");
            StrikeEffects(foe,ref hit,true);
            check(hit.Amount==34 && other.staggerSaveUntil>PowerTick && other.sunderUntil>PowerTick &&
                BarbarianFactor("MeleeHitChance")==1,"Crushing Strike applies two effects");
            other.RollSave(Caster.thingIDNumber,"Barbarian",Ability.WIS,12,"Stagger");
            check(other.staggerSaveUntil==0,"Only one staggered save");
            mastery="Slow";
            StrikeEffects(foe,ref hit,true);
            check(hit.Amount==34 && masteryReady==PowerTick+360,"Independent mastery cooldown");
            masteryReady=0;
            var shot=new DamageInfo(DamageDefOf.Bullet,10,.1f,-1,Caster,null,ThingDef.Named("Gun_Autopistol"));
            StrikeEffects(foe,ref shot,false);
            check(masteryReady==PowerTick+360,"Same mastery on ranged weapons");
        }finally{
            if(foe?.Spawned==true)foe.Destroy();
            (build,heroUntil,heroReady,usedCharges,reckless,rider,secondRider,mastery,masteryReady,brutalReady,pounceUntil,rageLimit,lastRageContact)=state;
            Invalidate();
        }
    }
}
