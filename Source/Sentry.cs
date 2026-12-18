using System.Collections.Generic;
using RimWorld;
using Verse;

namespace RimDND;

// CanResurrectAsShambler honors a pending death refusal. This marker only
// participates in that eligibility check. Never start a resurrection or offer one.
public sealed class ReposeWard : Hediff_DeathRefusal
{
    public override void PostAdd(DamageInfo? dinfo){AIEnabled=false; usesLeft=1;}
    public override bool Visible=>false;
    public override IEnumerable<Gizmo> GetGizmos(){yield break;}
    public override void Notify_PawnDied(DamageInfo? dinfo,Hediff culprit){}
    public override void TickInterval(int delta){}
}

public sealed partial class ReposeComp
{
    Pawn master;
    int until,nextStrike;
    internal bool Bound=>master!=null && !master.Destroyed && !master.Dead && master.Faction==Faction.OfPlayer && until>GenTicks.TicksGame;
    internal void Bind(Pawn caster){
        master=caster;
        until=GenTicks.TicksGame+60000;
        nextStrike=GenTicks.TicksGame;
        SyncWard();
    }
    public override void PostSpawnSetup(bool respawningAfterLoad){
        if(end!=0 || until!=0)SyncWard();
    }
    public override void PostDeSpawn(Map map,DestroyMode mode){
        // No dust off-map. A Death Refusal effecter would require a live map.
        if(end!=0 || until!=0)SyncWard(true);
    }
    void SyncWard(bool removing=false){
        if(parent is not Corpse body || body.InnerPawn is not Pawn p || !p.Dead)return;
        var current=p.health.hediffSet.GetFirstHediff<Hediff_DeathRefusal>();
        if(!removing && body.Spawned && ModsConfig.AnomalyActive && (ActiveAt(GenTicks.TicksGame) || Bound)){
            if(current==null)p.health.AddHediff(DefDatabase<HediffDef>.GetNamed("RimRealms_ReposeWard"));
        }else if(current is ReposeWard)p.health.RemoveHediff(current);
    }
    public override void PostDraw(){
        if(Bound && parent.Spawned && !parent.Position.Fogged(parent.Map))OriginComp.DrawSentry(parent.DrawPos);
    }
    public override void PostDrawExtraSelectionOverlays(){
        if(Bound && parent.Spawned)GenDraw.DrawRadiusRing(parent.Position,6);
    }
    void TickSentry(){
        if(!Bound){master=null;return;}
        if(!parent.Spawned || !master.Spawned || master.Map!=parent.Map || GenTicks.TicksGame<nextStrike)return;
        nextStrike=GenTicks.TicksGame+240;
        Pawn victim=null;
        int nearest=37;
        foreach(var p in parent.Map.mapPawns.AllPawnsSpawned){
            int distance=p.Position.DistanceToSquared(parent.Position);
            if(distance>=nearest || p.Downed || p.Dead || !p.HostileTo(master) || p.Position.Fogged(parent.Map) ||
               !GenSight.LineOfSight(parent.Position,p.Position,parent.Map,true))continue;
            nearest=distance;
            victim=p;
        }
        if(victim==null)return;
        CombatFeedback.Play(BattleCue.Impact,victim.DrawPos,parent.Map,false);
        victim.TakeDamage(new DamageInfo(DamageDefOf.Cut,18,.25f,-1,master));
    }
}
