using System;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace RimDND;

internal sealed class SpellField : IExposable
{
    internal string id;
    internal IntVec3 center, drift;
    internal int end,nextHit,nextMove,nextVisual;
    public void ExposeData(){
        Scribe_Values.Look(ref id,"spell");
        Scribe_Values.Look(ref center,"center");
        Scribe_Values.Look(ref drift,"drift");
        Scribe_Values.Look(ref end,"end");
        Scribe_Values.Look(ref nextHit,"nextHit");
        Scribe_Values.Look(ref nextMove,"nextMove");
    }
}

public sealed partial class OriginComp
{
    SpellField greaseField,focusField;
    void ExposeFields(){
        if(Scribe.mode==LoadSaveMode.Saving && greaseField==null && focusField==null)return;
        Scribe_Deep.Look(ref greaseField,"rrGrease");
        Scribe_Deep.Look(ref focusField,"rrConcentration");
    }
    static bool GroundSpell(string id)=>id is "grease" or "web" or "daggers" or "misty" or "door" or "tentacles" or "cloudkill";
    static bool Blink(string id)=>id is "misty" or "door";
    static float FieldRadius(string id)=>id switch{
        "grease"=>2.5f,"web" or "tentacles"=>3.5f,"daggers"=>1.5f,"cloudkill"=>4.5f,_=>0
    };
    static int GroundRange(string id)=>id switch{"door"=>36,"misty"=>12,_=>24};
    static string GroundDescription(string id){
        string effect=id switch{
            "grease"=>"Stagger movement for 15s. Replaces your last slick.",
            "web"=>"Slow movement by 90% for 15s.",
            "daggers"=>"Deal 14 cutting damage each second for 8s.",
            "tentacles"=>"Slow movement by 80% and deal 12 blunt damage each second for 10s.",
            "cloudkill"=>"Add 12% toxic buildup per second for 12s. Drifts a cell every 2s.",
            _=>"Teleport to an unoccupied cell."
        };
        return effect+" Range "+GroundRange(id)+" cells."+(Blink(id)?"":$" Radius {FieldRadius(id)}."+
            (id=="grease"?"":" Concentration replaces Haste or another focused field."))+" 6s cooldown.";
    }
    bool GroundTarget(string id,IntVec3 cell){
        if(!Caster.Spawned)return false;
        var map=Caster.Map;
        return cell.InBounds(map) && !cell.Fogged(map) && Caster.Position.InHorDistOf(cell,GroundRange(id)) &&
            (id=="door" || cell==Caster.Position || GenSight.LineOfSight(Caster.Position,cell,map,true)) &&
            (Blink(id)?cell.Standable(map) && cell.GetFirstPawn(map)==null:cell.Walkable(map));
    }
    void AimGround(string id,int rank){
        Find.Targeter.BeginTargeting(new TargetingParameters{
            canTargetLocations=true,canTargetBuildings=false,canTargetPawns=false,
            validator=t=>t.Map==Caster.Map && GroundTarget(id,t.Cell)
        },t=>BeginGround(id,rank,t.Cell),t=>{
            if(!Caster.Spawned || Find.CurrentMap!=Caster.Map)return;
            GenDraw.DrawRadiusRing(Caster.Position,GroundRange(id));
            if(!Blink(id) && t.IsValid && GroundTarget(id,t.Cell))
                GenDraw.DrawRadiusRing(t.Cell,FieldRadius(id),Color.yellow,c=>FieldReaches(t.Cell,c,Caster.Map));
        });
    }
    bool BeginGround(string id,int rank,IntVec3 cell){
        if(!GroundSpell(id) || CastProblem(id,rank)!=null || !GroundTarget(id,cell))return false;
        var s=Ledger;
        s.cast=id;s.rank=rank;s.destination=cell;s.origin=Caster.Position;
        int ticks=Warmup(id,rank);
        s.release=PowerTick+ticks;
        Caster.stances.SetStance(new SpellWarmup(ticks,Caster){focusTarg=cell});
        Cue(BattleCue.Focus);
        return true;
    }
    bool ReleaseGround(string id,int rank){
        var cell=spells.destination;
        bool valid=CastProblem(id,rank,true)==null && GroundTarget(id,cell);
        CancelCast(valid);
        if(!valid)return false;
        PaySlot(rank);
        (divineReady??=new())[id]=PowerTick+360;
        if(Blink(id)){
            Cue(BattleCue.Haste);
            Caster.Position=cell;
            Caster.Notify_Teleported();
            Cue(BattleCue.Dash);
            return true;
        }
        int seconds=id switch{"daggers"=>8,"tentacles"=>10,"cloudkill"=>12,_=>15};
        var dir=cell-Caster.Position;
        var field=new SpellField{id=id,center=cell,end=PowerTick+60*seconds,nextMove=PowerTick+120,
            drift=Math.Abs(dir.x)>Math.Abs(dir.z)?new IntVec3(Math.Sign(dir.x),0,0):new IntVec3(0,0,Math.Sign(dir.z))};
        if(id=="grease")greaseField=field;
        else{EndConcentration();focusField=field;}
        CombatFeedback.Play(id=="daggers"?BattleCue.Parry:BattleCue.Raise,cell.ToVector3Shifted(),Caster.Map);
        Pulse(field);
        return true;
    }
    static bool FieldReaches(IntVec3 center,IntVec3 c,Map map)=>c.InBounds(map) && c.Walkable(map) &&
        (c==center || GenSight.LineOfSight(center,c,map,true));
    void TickFields(){
        if(focusField!=null){
            if(!Ready || !Active || PowerTick>=focusField.end)focusField=null;
            else Pulse(focusField);
        }
        if(greaseField!=null){
            if(!Caster.Spawned || PowerTick>=greaseField.end)greaseField=null;
            else Pulse(greaseField);
        }
    }
    void Pulse(SpellField f){
        var map=Caster.Map;
        if(f.id=="cloudkill" && PowerTick>=f.nextMove){
            f.nextMove=PowerTick+120;
            if(FieldReaches(f.center,f.center+f.drift,map))f.center+=f.drift;
        }
        float radius=FieldRadius(f.id);
        if(PowerTick>=f.nextVisual){
            f.nextVisual=PowerTick+12;
            if(map==Find.CurrentMap && Find.CameraDriver.CurrentViewRect.ExpandedBy(5).Contains(f.center))
                DrawField(f,radius,map);
        }
        if(PowerTick<f.nextHit)return;
        f.nextHit=PowerTick+(f.id is "grease" or "web"?15:60);
        foreach(var p in map.mapPawns.AllPawnsSpawned.Where(p=>p.Position.InHorDistOf(f.center,radius) &&
            FieldReaches(f.center,p.Position,map)).ToArray()){
            if(!p.Spawned || p.Dead)continue;
            switch(f.id){
                case "grease":p.stances?.stagger.StaggerFor(35,.5f);break;
                case "web":p.stances?.stagger.StaggerFor(22,.1f);break;
                case "tentacles":
                    p.stances?.stagger.StaggerFor(62,.2f);
                    p.TakeDamage(new DamageInfo(DamageDefOf.Blunt,12,.3f,-1,Caster));break;
                case "daggers":p.TakeDamage(new DamageInfo(DamageDefOf.Cut,14,.4f,-1,Caster));break;
                case "cloudkill":
                    if(p.RaceProps.IsFlesh){
                        float exposure=.12f*Mathf.Clamp01(1-p.GetStatValue(StatDefOf.ToxicResistance));
                        if(exposure>0)HealthUtility.AdjustSeverity(p,HediffDefOf.ToxicBuildup,exposure);
                    }
                    break;
            }
        }
    }
    static void DrawField(SpellField f,float radius,Map map){
        Color tint=f.id switch{
            "grease"=>new(.97f,.64f,.19f,.65f),"web"=>new(.7f,.93f,1f,.85f),
            "daggers"=>new(1f,.64f,.55f,.95f),"tentacles"=>new(.68f,.27f,1f,.87f),_=>new(.51f,.91f,.17f,.8f)
        };
        var origin=f.center.ToVector3Shifted();
        for(int i=0;i<24;i++){
            float angle=i*15+(f.id=="web"?0:PowerTick*(f.id=="daggers"?1.2f:.12f));
            float r=i%3==0?radius*(.5f+.32f*Mathf.Sin(i+PowerTick*.04f)):radius*.92f;
            var pos=origin+Vector3Utility.FromAngleFlat(angle)*r;
            if(!FieldReaches(f.center,pos.ToIntVec3(),map) || pos.ToIntVec3().Fogged(map))continue;
            bool spoke=f.id=="web" && i%3==0;
            var data=FleckMaker.GetDataStatic(spoke?(origin+pos)*.5f:pos,map,FleckDefOf.LightningGlow,1f);
            data.instanceColor=tint;
            data.exactScale=f.id=="cloudkill"?new Vector3(2.7f,1f,3f):
                new Vector3(f.id=="tentacles"?.5f:.19f,1f,spoke?r*2:1.8f);
            data.rotation=angle+(spoke?0:f.id=="tentacles"?30:90);
            map.flecks.CreateFleck(data);
        }
    }
}
