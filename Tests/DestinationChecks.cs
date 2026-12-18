using System;
using System.Linq;
using RimWorld.Planet;
using Verse;

namespace RimDND;

internal static class DestinationChecks
{
    internal static void Run(Action<bool,string> check,Map map){
        var home=map.Tile;
        check(WorldDestinations.Problem(home,PlanetTile.Invalid,false)!=null &&
            WorldDestinations.Problem(home,home,true)!=null,"Reject invalid and current destinations");
        check(WorldDestinations.Odds(home)==100 && WorldDestinations.Resolve(home)==home,"Guaranteed return home");
        var town=Find.WorldObjects.Settlements.FirstOrDefault(s=>s.Tile!=home && s.Tile.Layer==home.Layer &&
            s.Faction!=null && !s.Faction.IsPlayer && Find.WorldPathGrid.Passable(s.Tile));
        check(town!=null && WorldDestinations.Problem(home,town.Tile,true)==null &&
            WorldDestinations.Accuracy(town.Tile,true)==100 && WorldDestinations.Odds(town.Tile)>=95,
            "Circle accepts a foreign settlement");
        PlanetTile wild;
        Rand.PushState(1248);
        try { wild=WorldDestinations.Nearby(home); }
        finally { Rand.PopState(); }
        check(wild!=home && wild.Layer==home.Layer && !Find.WorldObjects.AnyWorldObjectAt(wild) &&
            WorldDestinations.Problem(home,wild,false)==null && WorldDestinations.Problem(home,wild,true)!=null,
            "Misjump lands on open caravan terrain outside circle network");
        check(WorldDestinations.Odds(wild)==80,"Unvisited wilderness accuracy");
        foreach(var site in Find.WorldObjects.Sites)
            check(WorldDestinations.Problem(home,site.Tile,true)!=null,"Circle excludes temporary sites");
    }
}
