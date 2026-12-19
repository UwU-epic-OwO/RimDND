using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class GameProbe
{
    public void CheckHeroes(Pawn pawn,Action<bool,string> check) => pawn.GetComp<OriginComp>().ProbeHeroes(check);
}

public sealed partial class OriginComp
{
    internal void ProbeHeroes(Action<bool,string> check)
    {
        var timers=(defenseReady,stepReady,shiftReady,indomitableUntil,reactionUntil,retreat);
        var riders=(sneakReady,openerReady,sneakAttack,assassinate);
        var nature=(spells,natureReady,beguileUntil);
        var hunt=(markedPrey,markUntil,markReady,markHitReady,stunningUntil,stunningReady,held,focusField);
        Pawn prey=null;
        var original = build;
        var charges = usedCharges;
        var ready = heroReady;
        var until = heroUntil;
        try
        {
            defenseReady=stepReady=shiftReady=indomitableUntil=reactionUntil=0;
            usedCharges=null;
            heroReady = heroUntil = null;
            foreach (var c in new[]{PathClass.Fighter,PathClass.Paladin,PathClass.Cleric,PathClass.Rogue})
            {
                build = new Progression { XP = 50000 };
                for (int i=1;i<=HeroUnlock(c);i++)
                    check(build.Take(c,i==1 ? Progression.Trainings(c)[0] : "",
                        i==1 && c==PathClass.Fighter ? Progression.Styles[0] : ""), $"Train {c} {i}");
                Invalidate();
                if (c == PathClass.Rogue)
                {
                    check(TryHero(c) && HeroFactor("MoveSpeed") > 1 && !TryHero(c),"Cunning Action and cooldown");
                    heroUntil[c] = PowerTick;
                    TickHeroes();
                    check(HeroFactor("MoveSpeed")==1,"Cunning Action expiry");
                    heroReady.Remove(c);
                    check(TryHero(c,evasive:true) && HeroFactor("MoveSpeed")==1.25 && !TryHero(c),"Retreat shares Cunning Action");
                    heroUntil.Clear();
                    continue;
                }
                var bruise = HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Bruise"),Caster,Caster.RaceProps.body.corePart);
                bruise.Severity = 2;
                Caster.health.AddHediff(bruise);
                try
                {
                    float before = bruise.Severity;
                    bool used = TryHero(c,Caster,c==PathClass.Paladin?1:5);
                    if(c==PathClass.Paladin)check(Charges("hands",5)==4,"Lay on Hands exact point cost");
                    check(used && (!Caster.health.hediffSet.hediffs.Contains(bruise) || bruise.Severity < before), $"{HeroName(c)} heals injury");
                    check(!TryHero(c,Caster) && heroReady[c] > PowerTick,$"{HeroName(c)} cooldown");
                }
                finally
                {
                    if (Caster.health.hediffSet.hediffs.Contains(bruise)) Caster.health.RemoveHediff(bruise);
                }
            }
            usedCharges=null;
            void Train(PathClass path,int rank,string sub="Champion"){
                build=new Progression{XP=355000};
                for(int n=1;n<=rank;n++)
                    check(build.Take(path,n==1?Progression.Trainings(path)[0]:"",
                        path==PathClass.Fighter && n==1?"Defense":"",n==3?sub:""),"Technique training "+path+n);
            }
            Train(PathClass.Monk,2);
            check(StartTechnique(Defense) && !StartTechnique(Defense) && TechniqueProtection()<1,"Patient Defense and cooldown");
            check(StartTechnique(Step) && !TryHero(PathClass.Monk) && Charges("focus",2)==0,"Step shares Focus with Flurry");
            defenseReady=stepReady=0;
            Train(PathClass.Fighter,9);
            check(StartTechnique(Shift) && Charges("wind",HeroCapacity(PathClass.Fighter))==2,"Tactical Shift uses Second Wind");
            indomitableUntil=PowerTick+180;
            check(TryIndomitable(2) && reactionUntil>PowerTick && !TryIndomitable(1),"Indomitable spends reaction");
            shiftReady=0;
            Train(PathClass.Barbarian,2);

            Train(PathClass.Druid,6,"Land");
            spells=new SpellState();
            natureReady=null;
            PaySlot(1);
            NatureUse("restoreNature");
            check(ShapeLeft==2 && SlotsLeft(1)==Capacity(1),"Wild Resurgence spends one shape");
            PaySlot(3);
            NatureUse("naturalRecovery");
            check(SlotsLeft(3)==Capacity(3) && Charges("naturalRecovery",1)==0,"Land recovers the highest eligible slot");
            Train(PathClass.Bard,3,"Glamour");
            beguileUntil=0;
            NatureRelease("hold",2);
            check(beguileUntil>PowerTick,"Hold Person enables Beguiling Magic");

            Train(PathClass.Ranger,20,"Hunter");
            check(FavoredMax==6 && MarkBonus==6 && MarkInterval==30,"Foe Slayer and Precise Hunter scale the mark");
            if(Caster.WorkTagIsDisabled(WorkTags.Violent))return;
            var cell=GenAdj.CellsAdjacent8Way(Caster).FirstOrDefault(c=>SafeCell(c) &&
                GenSight.LineOfSight(Caster.Position,c,Caster.Map,true));
            if(!cell.AdjacentTo8WayOrInside(Caster.Position)){check(false,"No test square for Hunter’s Mark");return;}
            prey=PawnGenerator.GeneratePawn(PawnKindDefOf.Pirate,Faction.OfPirates,Caster.Map.Tile);
            GenSpawn.Spawn(prey,cell,Caster.Map);
            usedCharges=null;
            markedPrey=held=null;
            focusField=null;
            markReady=markUntil=markHitReady=stunningUntil=stunningReady=0;
            check(!MarkPrey(Caster) && MarkPrey(prey) && FavoredLeft==5,"Mark pays only for a legal target");
            int expiry=markUntil;
            CheckMarkDamage(100);
            var hit=new DamageInfo(DamageDefOf.Blunt,10f,instigator:Caster);
            var target=prey.GetComp<OriginComp>();
            target.ApplyOpeningStrike(ref hit);
            float markedDamage=hit.Amount;
            target.ApplyOpeningStrike(ref hit);
            check(markedDamage>=16 && hit.Amount==markedDamage,"Relentless Hunter and mark damage interval");
            prey.DeSpawn();
            TickHunt();
            check(MarkActive && markedPrey==null,"Lost target permits a transfer");
            GenSpawn.Spawn(prey,cell,Caster.Map);
            markReady=0;
            check(MarkPrey(prey) && markUntil==expiry && FavoredLeft==5,"Transfer retains expiry and costs nothing");
            markUntil=PowerTick;
            TickHunt();
            check(markedPrey==null && !MarkActive,"Mark expiry clears target");
            SpendCharge("huntersMark",6,5);
            int slots=SlotsLeft(1);
            markReady=0;
            check(MarkPrey(prey) && SlotsLeft(1)==slots-1,"Mark falls back to a rank 1 slot");
            EndMark();

            Train(PathClass.Rogue,3,"Assassin");
            sneakReady=openerReady=0;
            sneakAttack=assassinate=true;
            var rifle=DefDatabase<ThingDef>.GetNamed("Gun_AssaultRifle");
            var bullet=new DamageInfo(DamageDefOf.Bullet,10,0,-1,Caster,null,rifle);
            target.ApplyOpeningStrike(ref bullet);
            check(Math.Abs(bullet.Amount-26.6f)<.01f,"Ranged Sneak Attack and Assassinate");
            target.ApplyOpeningStrike(ref bullet);
            check(Math.Abs(bullet.Amount-26.6f)<.01f,"No repeated ranged bonuses during cooldown");
            sneakAttack=assassinate=false;
            sneakReady=openerReady=0;
            target.ApplyOpeningStrike(ref bullet);
            check(sneakReady==0 && openerReady==0,"Disabled riders do not consume cooldowns");

            Train(PathClass.Monk,5,"Warrior of Mercy");
            HuntActions().Single(a=>a.Id=="stunningStrike").Use();
            check(stunningUntil>PowerTick && Charges("focus",5)==5,"Stunning Strike arms for free");
            WithDie(1,()=>target.ApplyOpeningStrike(ref hit));
            check(Charges("focus",5)==4 && stunningUntil==0 && stunningReady>PowerTick,"Stunning Strike pays on the first hit");
        }
        finally
        {
            if(prey?.Spawned==true)prey.DeSpawn();
            (markedPrey,markUntil,markReady,markHitReady,stunningUntil,stunningReady,held,focusField)=hunt;
            (sneakReady,openerReady,sneakAttack,assassinate)=riders;
            (spells,natureReady,beguileUntil)=nature;
            (defenseReady,stepReady,shiftReady,indomitableUntil,reactionUntil,retreat)=timers;
            usedCharges=charges;
            build = original;
            heroReady = ready;
            heroUntil = until;
            Invalidate();
        }
    }
}
