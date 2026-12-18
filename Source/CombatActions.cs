using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimDND;

internal enum TrayKind { Martial, Spells, Reactions }
internal enum AutoMode { Off, Cautious, Balanced, Eager }

// Build these on demand. Only stable string IDs and pawn balances go into saves.
internal sealed class CombatAction
{
    public string Id, Name, Description, Count, Disabled, Policy;
    public bool CanReserve, CanAuto=true;
    public TrayKind Kind;
    public int Icon, Rank=-1;
    public string Source;
    public Action Use,CycleSource,RitualCast,ChooseRank;
}

public sealed partial class OriginComp
{
    Dictionary<string,AutoMode> policies;
    Dictionary<string,bool> reserves;
    Dictionary<string,int> usedCharges;
    bool pausedAutomation;
    int reactionUntil,shortProgress,shortReadyAt,longProgress,longDue,longReadyAt;
    int lastExchange=-10000, nextHeroCheck;
    internal bool AutoPaused
    {
        get=>pausedAutomation;
        set{
            pausedAutomation=value;
            if(value){CancelAutoSpell();CancelAutoMartial();}
        }
    }
    internal AutoMode Mode(string id)=>policies!=null && policies.TryGetValue(id,out var m)?m:AutoMode.Off;
    internal void SetMode(string id,AutoMode value)
    {
        if(value==AutoMode.Off){
            policies?.Remove(id);
            CancelAutoSpell(id);
            CancelAutoMartial(id);
        }else (policies??=new())[id]=value;
    }
    internal bool Reserve(string id)=>reserves!=null && reserves.TryGetValue(id,out bool r)?r:id is "shield" or "armor";
    internal void SetReserve(string id,bool value)=>(reserves??=new())[id]=value;
    internal bool Auto(string id,int minimum=1,bool last=false)=>
        !pausedAutomation && Mode(id)!=AutoMode.Off && (int)Mode(id)>=minimum && (!last || !Reserve(id))
        && Caster.Drafted && Ready && Caster.stances?.stunner?.Stunned!=true;

    internal IEnumerable<CombatAction> Actions()
    {
        if(!CanAdvance || !Active)yield break;
        foreach(var a in HeroActions())yield return a;
        foreach(var a in MartialActions())yield return a;
        foreach(var a in SpellActions())if(Prepared(a.Id))yield return a;
        if(Build.Rank(PathClass.Monk)>=3)yield return DeflectAction();
    }
    internal int ChannelMax=>Build.Rank(PathClass.Cleric) switch {>=18=>4,>=6=>3,>=2=>2,_=>0};
    internal int Charges(string id,int max)=>Math.Max(0,max-(usedCharges?.GetValueOrDefault(id)??0));
    internal bool SpendCharge(string id,int max)
    {
        if(Charges(id,max)<=0)return false;
        (usedCharges??=new())[id]=max-Charges(id,max)+1;
        if(longDue==0)longDue=PowerTick+60000;
        return true;
    }
    internal void RestoreCharge(string id,int count=int.MaxValue)
    {
        if(usedCharges==null || !usedCharges.TryGetValue(id,out int amount))return;
        if(amount<=count)usedCharges.Remove(id);
        else usedCharges[id]=amount-count;
    }
    void ExposeCombat()
    {
        Scribe_Collections.Look(ref policies,"rdAutoModes",LookMode.Value,LookMode.Value);
        Scribe_Collections.Look(ref reserves,"rdReserves",LookMode.Value,LookMode.Value);
        Scribe_Collections.Look(ref usedCharges,"rdCharges",LookMode.Value,LookMode.Value);
        Scribe_Values.Look(ref pausedAutomation,"rdAutoPaused");
        Scribe_Values.Look(ref reactionUntil,"rdReactionUntil");
        Scribe_Values.Look(ref lastExchange,"rdLastExchange",-10000);
        Scribe_Values.Look(ref shortProgress,"rdShortProgress");
        Scribe_Values.Look(ref shortReadyAt,"rdShortReady");
        Scribe_Values.Look(ref longProgress,"rdLongProgress");
        Scribe_Values.Look(ref longReadyAt,"rdLongReady");
        Scribe_Values.Look(ref longDue,"rdLongDue");
        Scribe_Values.Look(ref rageLimit,"rdRageLimit");
        Scribe_Values.Look(ref deflectUntil,"rdDeflectUntil");
        ExposeMartial();
    }
    void RestCharges(int delta)
    {
        if(usedCharges==null || usedCharges.Count==0){shortProgress=longProgress=longDue=0;return;}
        var job=Caster.CurJob?.def;
        bool sleeping=Caster.jobs?.curDriver?.asleep==true;
        bool resting=sleeping || job==JobDefOf.LayDown || job==JobDefOf.LayDownResting ||
            job==JobDefOf.LayDownAwake || job?.joyKind!=null;
        if(sleeping && !Caster.Downed)longProgress+=delta;
        if(PowerTick>=longReadyAt && (longProgress>=10000 || PowerTick>=longDue)){
            usedCharges.Clear();
            longReadyAt=PowerTick+60000;
            shortReadyAt=PowerTick+15000;
            shortProgress=longProgress=longDue=0;
            return;
        }
        if(!resting || Caster.Drafted || Caster.Downed || PowerTick-lastExchange<250 || PowerTick<shortReadyAt){
            shortProgress=0;return;
        }
        shortProgress+=delta;
        if(shortProgress<2500)return;
        shortProgress=0;shortReadyAt=PowerTick+15000;
        RestoreCharge("surge");RestoreCharge("warpriest");RestoreCharge("dice");
        RestoreCharge("channel",1);RestoreCharge("rage",1);RestoreCharge("wind",1);
        RestoreCharge("shape",1);RestoreCharge("focus");
        if(Build.Rank(PathClass.Bard)>=5)RestoreCharge("inspire");
    }
    internal string RestSummary=>usedCharges?.Count>0?
        $"Short rest   {(shortReadyAt>PowerTick?"available in "+Remaining(shortReadyAt):shortProgress+"/2500 ticks")}   ·   Sleep {longProgress/2500f:0.#}/4 h":"";
    void TickCombat(int delta)
    {
        if(!Active || !Caster.Spawned)return;
        if((PowerTick+Caster.thingIDNumber)%24==0)StatusParticles();
        TickSpells(delta);
        TickMartial(delta);
        if(Raging && (!Ready || Caster.Downed))EndRage();
        if(PowerTick>=nextHeroCheck && policies?.Count>0 && !AutoPaused && Caster.Drafted){
            nextHeroCheck=PowerTick+30;
            AutoHero();
        }
    }
}
