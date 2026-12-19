using System;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeDeveloper(Action<bool,string> check)
    {
        var sample=new Progression();
        check(CreditDevXP(sample,100)==0,"Developer XP skips unclassed pawns");
        check(sample.Take(PathClass.Wizard,Progression.Trainings(PathClass.Wizard)[0],""),"Create developer XP test wizard");
        check(CreditDevXP(sample,125)==125 && sample.XP==125,"Custom XP grant");
        check(CreditDevXP(sample,sample.Cost-sample.XP)==175 && sample.XP==300,"Next level grants only missing XP");
        check(CreditDevXP(sample,sample.Cost-sample.XP)==0 && CreditDevXP(sample,-1)==0 && sample.XP==300,"Ready level and invalid grants leave XP alone");
        check(sample.Take(PathClass.Wizard,"","") && sample.XP==0,"Spend developer XP through normal advancement");
        check(CreditDevXP(sample,int.MaxValue)==Experience.Total(20)-Experience.Total(2) && sample.Level==2,"Maximum grant respects spent levels and leaves choices open");
        check(CreditDevXP(sample,1000)==0,"Maximum grant cannot be stacked");
        if(!Prefs.DevMode)check(DeveloperXP()==null && GrantDevXP(1000)==0,"Developer XP unavailable outside developer mode");
    }
}
