using System;
using System.Linq;
using Verse;
using RimWorld;
namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeMeta(Action<bool,string> check){
        var restore=PreviewSorcerer();
        var save=(nextMeta,alwaysMeta,divineReady,innateEnd,pausedAutomation);
        Pawn a=null,b=null;
        try{
            nextMeta=alwaysMeta=null;divineReady=null;innateEnd=0;pausedAutomation=false;
            var map=Caster.Map;
            Pawn Spawn(){
                var cell=GenAdj.CellsAdjacent8Way(Caster).First(c=>c.Standable(map) && c.GetFirstPawn(map)==null &&
                    !c.Fogged(map) && GenSight.LineOfSight(Caster.Position,c,map,true));
                var p=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,map.Tile);
                GenSpawn.Spawn(p,cell,map);
                return p;
            }
            a=Spawn();b=Spawn();
            SetMeta("hold",Meta.Twinned,2);
            SetMeta("hold",Meta.Heightened,1);
            SetMeta("hold",Meta.Quickened,1);
            check(Requested("hold",false)==Meta.Twinned && Requested("hold",true)==Meta.Quickened,"Changing one-shot effect preserves standing order");
            SetMeta("hold",Meta.Heightened,1);
            PlanMeta("hold",2,a,true);
            check(spells.meta==(int)Meta.Twinned && spells.twin==b,"Auto cannot take the manual modifier");
            check(BeginSpell("hold",2,a) && spells.meta==6 && spells.twin==b,"Two distinct targets at warmup");
            CancelCast();
            check(SorceryLeft==18 && Requested("hold",true)==Meta.Heightened,"Interrupted Metamagic costs nothing");
            int dc=SpellDC("hold");
            check(BeginSpell("hold",2,a),"Retarget Hold");
            // Test deterministic independent saves without depending on a random pawn's attributes.
            var history=SaveHistory.Current.Rows;
            int n=history.Count;
            check(ReleaseSpell() && SorceryLeft==14 && spells.Used(2)==1,"One slot and four points on twin release");
            check(history.Count>=2 && history.Last().targetId!=history[^2].targetId &&
                history.Last().dc==dc+4 && history[^2].dc==dc+4,"Twin saving throws and heightened DC");
            check(Requested("hold",true)==0 && Requested("hold",false)==Meta.Twinned && SpellDC("hold")==dc,"Per-spell policy retained");
            EndConcentration();
            divineReady=null;
            SetMeta("hold",Meta.Quickened,1);
            check(BeginSpell("hold",2,a) && spells.release-PowerTick<=80,"Quickened cast");
            b.DeSpawn();
            check(ReleaseSpell() && SorceryLeft==12,"Missing second foe costs no Twin points");
            EndConcentration();
            SpendCharge("sorcery",18,12);
            SetMeta("bolt",Meta.Quickened,2);
            PlanMeta("bolt",0,a);
            check(spells.meta==0 && Requested("bolt",false)==Meta.Quickened,"Insufficient points keep standing order");
        }finally{
            CancelCast();EndConcentration();
            if(a?.Spawned==true)a.DeSpawn();
            if(b?.Spawned==true)b.DeSpawn();
            (nextMeta,alwaysMeta,divineReady,innateEnd,pausedAutomation)=save;
            restore();
        }
    }
}
