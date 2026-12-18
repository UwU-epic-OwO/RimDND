using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace RimDND;

internal static class ArrivalChecks
{
    internal static void Run(Action<bool,string> check,Map map){
        var neighbors=new List<PlanetTile>();
        Find.WorldGrid.GetTileNeighbors(map.Tile,neighbors);
        var dest=neighbors.First(t=>Find.WorldPathGrid.Passable(t) && !Find.WorldObjects.AnyWorldObjectAt(t));
        var pawn=PawnGenerator.GeneratePawn(PawnKindDefOf.Colonist,Faction.OfPlayer,map.Tile);
        var caravan=CaravanMaker.MakeCaravan(new[]{pawn},Faction.OfPlayer,map.Tile,true);
        TravelArrival.Move(caravan,dest);
        check(caravan.Spawned && caravan.Tile==dest && !caravan.pather.Moving &&
            caravan.PawnsListForReading.Contains(pawn),"Caravan arrives stationary with traveler");
        TravelArrival.Move(caravan,map.Tile);
        check(!caravan.Spawned && pawn.Spawned && pawn.Map==map,"Caravan enters home map");
        pawn.Destroy();
    }
}
