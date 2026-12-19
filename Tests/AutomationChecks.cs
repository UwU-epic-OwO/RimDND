using System;
using System.Linq;
namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeAutomation(Action<bool,string> check){
        var state=(policies,reserves,pausedAutomation,tranceEnd,Caster.Drafted);
        var restore=PreviewSorcerer();
        try{
            policies=null;
            reserves=null;
            pausedAutomation=false;
            tranceEnd=0;
            Caster.drafter.Drafted=true;
            foreach(string id in new[]{"innate","bastion","trance","cavalcade","font"}){
                var action=TalentActions().Single(a=>a.Id==id);
                check(action.CanAuto && action.CanReserve && action.Policy!=null && Mode(id)==AutoMode.Off,id+" opts in");
            }
            int bonus=SaveBonus(Ability.WIS);
            AutoBeforeSave(bonus+9,Ability.WIS);
            check(tranceEnd==0,"No unsolicited Trance");
            SetMode("trance",AutoMode.Cautious);
            AutoBeforeSave(bonus+11,Ability.WIS);
            AutoBeforeSave(bonus+7,Ability.WIS);
            check(tranceEnd==0,"Skip impossible and low-risk Trance");
            SetReserve("trance",true);
            AutoBeforeSave(bonus+10,Ability.WIS);
            check(tranceEnd==0,"Reserve the final Trance");
            SetReserve("trance",false);
            pausedAutomation=true;
            AutoBeforeSave(bonus+10,Ability.WIS);
            check(tranceEnd==0,"Pause automatic Trance");
            pausedAutomation=false;
            AutoBeforeSave(bonus+10,Ability.WIS);
            check(tranceEnd>PowerTick && Charges("trance",1)==0,"Trance activates before rolling");
        }finally{
            (policies,reserves,pausedAutomation,tranceEnd,Caster.drafter.Drafted)=state;
            restore();
        }
    }
}
