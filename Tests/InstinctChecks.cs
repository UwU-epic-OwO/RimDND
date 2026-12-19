using System;
using System.Linq;
using C=RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeInstincts(Action<bool,string> check){
        var old=(build,heroUntil,rageSpirit,deepSpirit,retaliate);
        void Train(string path){
            build=new Progression{XP=355000};
            for(int i=1;i<=14;i++)
                if(!build.Take(C.Barbarian,i==1?Progression.Trainings(C.Barbarian)[0]:"","",i==3?path:""))
                    throw new Exception("Barbarian training "+i);
        }
        try{
            heroUntil=new();
            rageSpirit=deepSpirit=null;
            Train("Wild Heart");
            check(WildAspect(3)=="Bear" && WildAspect(14)=="Lion","Use initial Wild Heart picks");
            SetSpirit(3,"Eagle");
            SetSpirit(14,"Falcon");
            check(InstinctFactor("MoveSpeed")==1,"Aspects inactive outside rage");
            heroUntil[C.Barbarian]=PowerTick+360;
            SetSpirit(3,"Wolf");
            check(WildAspect(3)=="Eagle" && InstinctFactor("MoveSpeed")>2 &&
                InstinctFactor("RangedCooldownFactor")==.75 && InstinctFactor("StaggerDurationFactor")==.2,
                "Wild Heart spirit combinations lock during Rage");
            heroUntil.Clear();
            SetSpirit(3,"Wolf");
            SetSpirit(14,"Ram");
            check(WildAspect(3)=="Wolf" && WildAspect(14)=="Ram" && Build.Pick(3)=="Bear","Spirit changes preserve level history");
            Train("Berserker");
            retaliate=true;
            InstinctActions().Single(a=>a.Id=="retaliation").Use();
            check(!retaliate && InstinctSave(Ability.WIS)==0,"Berserker retaliation toggle");
            heroUntil[C.Barbarian]=PowerTick+360;
            check(InstinctSave(Ability.WIS)==5 && InstinctSave(Ability.STR)==0 &&
                InstinctFactor("StaggerDurationFactor")==.2,"Mindless Rage protects Wisdom and stagger");
        }finally{
            (build,heroUntil,rageSpirit,deepSpirit,retaliate)=old;
            Invalidate();
        }
    }
}
