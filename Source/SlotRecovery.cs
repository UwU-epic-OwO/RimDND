using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    const int SlotDay=60000;

    static string RecoveryRequirement(bool awake,float consciousness,RestCategory? rest){
        if(!awake || consciousness<.5f)return "Waiting for the caster to be awake with at least 50% Consciousness.";
        if(rest.HasValue && rest!=RestCategory.Rested)return "Waiting for Rest to rise above the tired threshold.";
        return null;
    }
    string RecoveryBlock=>RecoveryRequirement(!Caster.Dead && !Caster.Downed && Caster.Awake(),
        Caster.health.capacities.GetLevel(PawnCapacityDefOf.Consciousness),Caster.needs?.rest?.CurCategory);

    bool HasDueSlot(int now){
        if(recovered && spells.arcaneDue<=now)return true;
        for(int rank=1;rank<=9;rank++)
            if(spells.Used(rank)>0 && spells.returns[rank][0]<=now)return true;
        return false;
    }

    void ReturnSlots(int now,bool eligible){
        if(!eligible)return;
        if(spells.arcaneDue<=now)spells.arcaneDue=0;
        for(int rank=1;rank<=9;rank++){
            var timers=spells.returns[rank];
            while(timers?.Count>0 && timers[0]<=now)timers.RemoveAt(0);
        }
    }

    static string SlotTime(int ticks){
        if(ticks<=0)return "due";
        int minutes=(int)Math.Ceiling(ticks*60d/2500);
        return minutes<60?minutes+"m":minutes/60+"h "+(minutes%60).ToString("00")+"m";
    }
    string ArcaneWait=>spells.arcaneDue>PowerTick?"Ready in "+SlotTime(spells.arcaneDue-PowerTick):
        RecoveryBlock??"Ready shortly";
    internal string SlotForecast{
        get{
            var lines=new List<string>{SlotSummary,"Each spent slot returns after 24 colony hours."};
            if(spells!=null){
                for(int i=1;i<=9;i++)
                    if(spells.Used(i)>0)lines.Add("Rank "+i+"   ·   "+string.Join(", ",spells.returns[i].Select(t=>SlotTime(t-PowerTick))));
                if(recovered)lines.Add("Arcane Recovery   ·   "+SlotTime(spells.arcaneDue-PowerTick));
                if(HasDueSlot(PowerTick) && RecoveryBlock is string wait)lines.Add(wait);
            }
            lines.Add("Be awake, at least 50% conscious and rested. Pawns without a Rest need skip the rest check.");
            return string.Join("\n",lines);
        }
    }
}
