using System;
using System.Linq;
using C=RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbePassives(Action<bool,string> check)
    {
        var previous=(build,reckless,sneakAttack,assassinate,frenzy,radiantStrikes,pausedAutomation);
        var timers=(defenseReady,shiftReady);
        void Train(C path,int rank,string sub){
            build=new Progression{XP=355000};
            for(int n=1;n<=rank;n++)
                check(build.Take(path,n==1?Progression.Trainings(path)[0]:"","",n==3?sub:""),"Passive training "+path+n);
            Invalidate();
        }
        CombatAction ActionFor(string id)=>PassiveActions().Single(a=>a.Id==id);
        try{
            pausedAutomation=true;
            defenseReady=shiftReady=0;
            reckless=false;
            sneakAttack=assassinate=frenzy=radiantStrikes=true;
            Train(C.Barbarian,3,"Berserker");
            check(ActionFor("reckless").Count=="Off" && ActionFor("frenzy").Count=="On","Barbarian passive defaults");
            ActionFor("reckless").Use();
            check(TechniqueProtection()>1 && TechniqueFactor("MeleeDamageFactor")==1.35,"Reckless Attack tradeoff during pause");
            ActionFor("reckless").Use();
            check(TechniqueProtection()==1 && TechniqueFactor("MeleeDamageFactor")==1,"Reckless Attack turns off immediately");
            Train(C.Rogue,3,"Assassin");
            check(PassiveActions().All(a=>a.Toggle && !a.CanAuto && a.Count=="On"),"Rogue passives independent of automation");
            ActionFor("sneakAttack").Use();
            check(ActionFor("sneakAttack").Count=="Off" && ActionFor("assassinate").Count=="On","Independent Rogue toggles");
            Train(C.Paladin,11,"Oath of Devotion");
            check(RadiantStrikeEnabled && TechniqueFactor("MeleeDamageFactor")==1,"Free Radiant Strikes while paused");
            ActionFor("radiantStrikes").Use();
            check(!RadiantStrikeEnabled && TechniqueFactor("MeleeDamageFactor")==1,"Disable Radiant Strikes");
            var smite=MartialMagicActions().Single(a=>a.Id=="paladinSmite");
            check(smite.CanAuto && smite.CanReserve && !smite.Toggle && !Auto(smite.Id),"Paid Smite respects automation pause");
        }finally{
            (build,reckless,sneakAttack,assassinate,frenzy,radiantStrikes,pausedAutomation)=previous;
            (defenseReady,shiftReady)=timers;
            Invalidate();
        }
    }
}
