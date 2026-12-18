using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeGround(Action<bool,string> check){
        var old=spells;
        spells=new SpellState();
        var from=Caster.Position;
        var cell=GenRadial.RadialCellsAround(from,10,false).First(c=>GroundTarget("misty",c));
        check(!BeginGround("misty",2,from) && BeginGround("misty",2,cell),"Empty landing");
        spells.destination=from;
        check(!ReleaseSpell() && SlotsLeft(2)==Capacity(2),"Blocked landing refunds slot");
        check(BeginGround("misty",2,cell) && ReleaseSpell() && Caster.Position==cell,"Misty Step");
        check(BeginGround("door",4,from) && ReleaseSpell() && Caster.Position==from,"Door return");
        check(BeginGround("grease",1,cell) && ReleaseSpell() && greaseField!=null,"Grease");
        spells.hasteUntil=PowerTick+600;
        check(BeginGround("web",2,from) && ReleaseSpell() && !Hasted && Caster.stances.stagger.Staggered,"Web catches caster");
        check(focusField?.id=="web" && greaseField!=null,"Slick independent of concentration");
        EndConcentration();
        check(focusField==null && greaseField!=null,"Drop concentration");
        greaseField=null;
        var map=Caster.Map;
        var far=GenRadial.RadialCellsAround(from,17,false).First(c=>!from.InHorDistOf(c,9) &&
            GroundTarget("daggers",c) && !map.mapPawns.AllPawnsSpawned.Any(p=>p.Position.InHorDistOf(c,5)));
        for(int n=8;n<=9;n++)
            check(Advance(PathClass.Wizard,"","", "",null),"Conjuration Wizard "+n);
        check(ChangePage(DivineIndex("cloudkill")),"Learn Cloudkill");
        foreach(var id in new[]{"cloudkill","daggers","tentacles"}){
            var pawn=PawnGenerator.GeneratePawn(DefDatabase<PawnKindDef>.GetNamed("Muffalo"),null,map.Tile);
            GenSpawn.Spawn(pawn,far,map);
            int rank=Pages[DivineIndex(id)].rank;
            check(BeginGround(id,rank,far) && ReleaseSpell() && focusField.id==id,"Create "+id);
            check(id=="cloudkill"?pawn.health.hediffSet.HasHediff(HediffDefOf.ToxicBuildup):
                pawn.Dead || pawn.health.hediffSet.hediffs.Any(h=>h is Hediff_Injury),"Field effect "+id);
            if(!pawn.Destroyed && !pawn.Dead)pawn.Destroy();
            if(pawn.Corpse!=null)pawn.Corpse.Destroy();
        }
        focusField.end=PowerTick;
        TickFields();
        check(focusField==null,"Field expiry");
        spells=old;
        divineReady=null;
    }
}

internal sealed partial class Spellbook
{
    internal void ProbeFilters(Action<bool,string> check){
        Filter(0,"Conjuration");
        Filter(1,"Rank 2");
        Filter(2,"Wizard");
        Filter(3,"Regular");
        check(indices.Length==3 && indices.Contains(selected),"Intersect all four filters");
        ShowSchool("Necromancy","repose");
        Filter(3,"Ritual");
        foreach(string source in new[]{"Cleric","Wizard"}){
            Filter(2,source);
            check(indices.Length==1 && OriginComp.Pages[selected].id=="repose","Shared ritual "+source);
        }
        Filter(3,"Regular");
        check(OriginComp.Pages[selected].id=="repose","Optional ritual stays selected");
        ShowSchool("Abjuration","shield");
        Filter(3,"Reaction");
        check(indices.Length==1 && OriginComp.Pages[selected].id=="shield","Reaction filter");
    }
}
