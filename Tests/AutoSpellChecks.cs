using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeAutoSpells(Action<bool,string> check)
    {
        var map=Caster.Map;
        var cell=GenAdj.CellsAdjacent8Way(Caster).First(c=>c.Standable(map) && c.GetFirstPawn(map)==null &&
            !c.Fogged(map) && GenSight.LineOfSight(Caster.Position,c,map,true));
        var enemy=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,map.Tile);
        var saved=policies;
        int previousMark=markUntil;
        try{
            policies=new();
            GenSpawn.Spawn(enemy,cell,map);
            foreach(string id in OffensiveOrder){
                check(DivineIndex(id)>=0 && AutomaticPrayer(id),"Auto spell entry "+id);
                check(!DivineTarget(id,enemy,true),"No default auto "+id);
                SetMode(id,AutoMode.Eager);
                check(!DivineTarget(id,Caster,true),"Reject self "+id);
            }
            check(!AutomaticPrayer("food") && !AutomaticPrayer("cloudkill") && !AutomaticPrayer("strike"),
                "Utility and hazardous areas stay manual");
            check(DivineTarget("hold",enemy,true),"Hold Person targets hostile humanoid");
            markUntil=PowerTick+600;
            check(!DivineTarget("hold",enemy,true) && DivineTarget("hold",enemy,false),"Auto preserves concentration");
            check(!DivineTarget("silence",enemy,true),"Skip idle enemy");
            var foe=enemy.GetComp<OriginComp>();
            foe.spells=new SpellState{cast="ray",target=Caster};
            check(DivineTarget("silence",enemy,true),"Silence verbal casting");
            foe.guideEnd=PowerTick+600;
            check(!DivineTarget("guiding",enemy,true),"Preserve unconsumed guiding mark");
        }finally{
            policies=saved;
            markUntil=previousMark;
            if(enemy.Spawned)enemy.DeSpawn();
        }
    }
}
