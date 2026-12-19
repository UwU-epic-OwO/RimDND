using System;
using System.Linq;
using RimWorld;
using Verse;
using C=RimDND.PathClass;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeSpirits(Action<bool,string> check){
        var state=(build,spells,toLearn,unprepared,divineReady,sustainedSpells,spiritsBound);
        spiritsBound=null;
        try{
            foreach(var (id,type,rank,work) in new[]{
                ("beast",C.Druid,2,"Hauling"),("celestial",C.Cleric,5,"Doctor"),
                ("construct",C.Wizard,4,"Smithing"),("aberration",C.Wizard,4,"Research"),
                ("fiend",C.Warlock,6,"Art")}){
                BondClass(type,17);
                Caster.stances.SetStance(new Stance_Mobile());
                if(id!="beast")ToggleBond(id);
                check(BeginSpell(id,rank,Caster) && ReleaseSpell(),"Cast "+id);
                var p=Spirit(id);
                check(p!=null && p.Spawned && !p.IsColonist && p.needs.mood==null && p.drafter!=null &&
                    p.workSettings.WorkIsActive(DefDatabase<WorkTypeDef>.GetNamed(work)),"Draftable "+id+" with "+work);
                check(!CallSpirit(id) && p.Sustained==(id!="beast"),"Single "+id+" with chosen duration");
                if(id=="fiend")check(PactLeft(6)==0 && PactLeft(5)==PactCapacity && spells.arcanumDue[6]==0,"Held Arcanum excludes Pact slots");
                else check(SlotsLeft(rank)==Capacity(rank)-1,"Spent or held "+id);
                if(id=="construct")p.Kill(null);else p.Dissolve();
                check(p.Destroyed && Spirit(id)==null && (id=="fiend"?spells.arcanumDue[6]==PowerTick+SlotDay:
                    spells.returns[rank].Single()==PowerTick+SlotDay),"Release "+id);
            }
        }finally{
            if(spiritsBound!=null)foreach(var p in spiritsBound.ToArray())p.Dissolve();
            (build,spells,toLearn,unprepared,divineReady,sustainedSpells,spiritsBound)=state;
            Invalidate();
        }
    }

    internal void SetupHero(C type,int level,Action<bool,string> check){
        BondClass(type,level);
        build.XP=0;
        if(type==C.Wizard && level==17){
            FundTestMagic();
            ToggleBond("construct");
            check(BeginSpell("construct",4,Caster) && ReleaseSpell(),"Bind guardian");
        }
    }
    internal void PreviewSpirit(string id,Action<bool,string> check){
        int rank=Pages[DivineIndex(id)].rank;
        check(BeginSpell(id,rank,Caster) && ReleaseSpell() && Spirit(id)!=null,"Playground can cast "+id);
    }
    internal bool PlaygroundBond()=>Spirit("construct") is {Spawned:true,Sustained:true} && HeldSlots(4)==1 && Sustain("construct");
}

public sealed partial class GameProbe
{
    void Playground(bool reload,Action<bool,string> check,Action<string> report){
        Find.TickManager.Pause();
        var map=Find.CurrentMap;
        var group=map.mapPawns.FreeColonists.ToList();
        if(!reload){
            var leader=group.First(p=>p.Awake() && !p.Downed && !p.WorkTagIsDisabled(WorkTags.Violent));
            group.Remove(leader);
            group.Insert(0,leader);
            while(group.Count<5){
                var p=PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.Colonist,Faction.OfPlayer,
                    tile:map.Tile,forceGenerateNewPawn:true,mustBeCapableOfViolence:true,canGeneratePawnRelations:false));
                GenSpawn.Spawn(p,CellFinder.RandomClosewalkCellNear(leader.Position,map,4),map);
                group.Add(p);
            }
            int n=0;
            foreach(var (type,level) in new[]{(C.Wizard,17),(C.Cleric,17),(C.Druid,17),(C.Warlock,11),(C.Wizard,1)})
                group[n++].GetComp<OriginComp>().SetupHero(type,level,check);
            var parts=Current.Game.components;
            int index=parts.IndexOf(this);
            parts.RemoveAt(index);
            try{GameDataSaveLoader.SaveGame("RimRealms Playground");}
            finally{parts.Insert(index,this);}
        }
        foreach(var p in group)report(p.LabelShort+" "+p.GetComp<OriginComp>().ClassLabel);
        var wizard=group.Single(p=>p.GetComp<OriginComp>().Wizard==17);
        CameraJumper.TryJumpAndSelect(wizard);
        check(wizard.GetComp<OriginComp>().PlaygroundBond() && group.Any(p=>p.GetComp<OriginComp>().Wizard==1),
            "Playground has a held guardian and a level 1 Wizard");
        if(!reload)return;
        var learner=group.Single(p=>p.GetComp<OriginComp>().Wizard==1);
        Find.Selector.ClearSelection();
        Find.Selector.Select(learner);
        var novice=learner.GetComp<OriginComp>();
        if(Prefs.DevMode)check(novice.DeveloperXP()!=null && novice.GrantDevXP(300)==300 && novice.Earned,"Live XP command and advancement");
        foreach(var (type,id) in new[]{(C.Wizard,"aberration"),(C.Druid,"beast"),(C.Cleric,"celestial"),(C.Warlock,"fiend")})
            group.First(p=>p.GetComp<OriginComp>().Build.Rank(type)>1).GetComp<OriginComp>().PreviewSpirit(id,check);
        Find.CameraDriver.JumpToCurrentMapLoc(wizard.Position);
        if(Prefs.DevMode)((Command_Action)novice.DeveloperXP()).action();
    }
}
