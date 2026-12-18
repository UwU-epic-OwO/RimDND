using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal void ProbeDivine(Action<bool,string> check)
    {
        build=new Progression{XP=355000};
        spells=new SpellState();
        Caster.stances.SetStance(new Stance_Mobile());
        toLearn=unprepared=null;
        for(int n=1;n<=17;n++){
            var path=PathClass.Cleric;
            check(Advance(path,build.NeedsTraining(path)?build.AvailableTrainings(path)[0]:"","",n==3?"Life":"",null),"Life cleric "+n);
        }
        check(NewPages==22 && DivineRank==9 && Actions().Count(a=>a.Kind==TrayKind.Spells)==8 &&
            !TryArmor() && !AvailablePage(0),"Cleric access and preparation");
        for(int i=5;i<Pages.Length;i++)if(AvailablePage(i) && !Learned(i))check(ChangePage(i),"Learn "+Pages[i].name);
        check(Actions().Count(a=>a.Kind==TrayKind.Spells)==30,"All cleric spells prepared");
        var wound=HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Cut"),Caster,Caster.RaceProps.body.corePart);
        wound.Severity=4;
        Caster.health.AddHediff(wound);
        check(BeginSpell("spare",0,Caster) && ReleaseSpell() && wound.Severity==4 && !CanMend("spare",Caster),"Stabilize without erasing cut");
        check(BeginSpell("word",1,Caster) && SlotsLeft(1)==3,"Reserve healing slot");
        CancelCast();
        check(SlotsLeft(1)==4 && BeginSpell("word",1,Caster),"Interrupted heal refund");
        Caster.health.RemoveHediff(wound);
        check(!ReleaseSpell() && SlotsLeft(1)==4,"Refund after simultaneous healing");
        var bruise=HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Bruise"),Caster,Caster.RaceProps.body.corePart);
        bruise.Severity=4;
        Caster.health.AddHediff(bruise);
        SetMode("word",AutoMode.Eager);
        check(AutoPaused && !AutoDivine(),"Pause prevents healing");
        AutoPaused=false;nextTriage=0;
        check(AutoDivine() && spells.cast=="word" && ReleaseSpell() && SlotsLeft(1)==3 && WorstWound(Caster)==null,"Automatic healing spends one slot");
        SetMode("word",AutoMode.Off);
        foreach(string id in new[]{"cure","massWord","massCure","heal","regenerate","massHeal"}){
            var cut=HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("Bruise"),Caster,Caster.RaceProps.body.corePart);
            cut.Severity=3;
            Caster.health.AddHediff(cut);
            int rank=Pages[DivineIndex(id)].rank;
            int left=SlotsLeft(rank);
            check(BeginSpell(id,rank,Caster) && ReleaseSpell() && WorstWound(Caster)==null &&
                SlotsLeft(rank)==left-1,"Release "+id);
        }
        check(regenerationTicks==1800,"Regeneration applied");
        TickMending(1800);
        check(regenerationTicks==0,"Regeneration expires");
        var food=HediffMaker.MakeHediff(DefDatabase<HediffDef>.GetNamed("FoodPoisoning"),Caster);
        Caster.health.AddHediff(food);
        check(BeginSpell("restore",2,Caster) && ReleaseSpell() && !Caster.health.hediffSet.hediffs.Contains(food),"Remove food poisoning");
        check(BeginSpell("holyAura",8,Caster) && ReleaseSpell(),"Cast holy aura");
        var bullet=new DamageInfo(DamageDefOf.Bullet,12);
        bool protectedHit=false;
        DivineGuard(ref bullet,ref protectedHit);
        check(!protectedHit && bullet.Amount==6,"Holy Aura halves damage");
        holyEnd=0;
        check(BeginSpell("deathWard",4,Caster) && ReleaseSpell(),"Cast death ward");
        var hit=new DamageInfo(DamageDefOf.Bullet,25);
        bool stopped=false;
        DivineGuard(ref hit,ref stopped);
        check(stopped && deathEnd==0,"Consume heavy hit ward");
        check(BeginSpell("bless",1,Caster) && ReleaseSpell() && BlessBonus==3 && !Eligible("bless",Caster),"Bless does not stack");
        blessEnd=0;divineReady=null;
        float work=Caster.GetStatValue(StatDefOf.WorkSpeedGlobal);
        check(BeginSpell("guidance",0,Caster) && ReleaseSpell() &&
            Math.Abs(Caster.GetStatValue(StatDefOf.WorkSpeedGlobal)-work*1.25f)<.01f,"Guidance changes vanilla work speed");
        guidanceUntil=0;
        int Meals()=>Caster.Map.listerThings.ThingsOfDef(ThingDefOf.MealSimple).Sum(t=>t.stackCount);
        int meals=Meals();
        check(BeginSpell("food",3,Caster) && ReleaseSpell() && Meals()==meals+3,"Create three simple meals");
        Invalidate();
    }

    // Fast-forward a completed warmup only in the isolated probe.
    internal bool ProbeArmor() => TryArmor() && ReleaseSpell();

    internal void ProbeSpells(Action<bool,string> check)
    {
        var old = (build,spells,origin,recovered,barrier,armorUntil,spellReady,spent,refillAt,sleepTicks,reactionUntil);
        var automation = (policies,reserves,pausedAutomation);
        var stance = Caster.stances.curStance;
        bool drafted = Caster.Drafted;
        try
        {
            build = new Progression { XP=355000 };
            spells = new SpellState();
            policies = null;
            reserves = null;
            Caster.drafter.Drafted = true;
            Caster.stances.SetStance(new Stance_Mobile());
            pausedAutomation = recovered = false;
            barrier = armorUntil = reactionUntil = refillAt = sleepTicks = 0;
            for (int i=1;i<=3;i++)
                if (!build.Take(PathClass.Wizard,i==1?"Scholarship":"","",i==3?"Evocation":""))
                    throw new Exception("Spell probe wizard allocation");
            check(SpellDamage(true)==20 && SpellDamage(false)>=13,"Evocation ray damage and Fire Bolt scaling");
            check(MaxSlots==6 && SlotsLeft(1)==4 && SlotsLeft(2)==2,"Wizard shared ranks 1 and 2");
            spent=5;
            spellReady=PowerTick+60;
            MigrateCharges();
            MigrateCharges();
            check(SlotsLeft(1)==0 && SlotsLeft(2)==1 && spells.rayReady==PowerTick+60,"Legacy debt and cooldown applied once");
            spells=new SpellState();
            build.Take(PathClass.Cleric,"","");
            build.Take(PathClass.Cleric,"","");
            check(SlotsLeft(3)==2 && !SpellActions().Any(a=>a.Id=="haste") &&
                SpellActions().Any(a=>a.Id=="ray3"),"Shared capacity permits upcasts but not premature Haste");
            build.Take(PathClass.Wizard,"","");
            build.Take(PathClass.Wizard,"","");
            check(BeginSpell("haste",3) && SlotsLeft(3)==2 && !TryArmor(),"One pending spell reservation");
            CancelCast();
            check(!CastingSpell && SlotsLeft(3)==3 && BeginSpell("haste",3) && ReleaseSpell() &&
                Hasted && PowerFactor("MoveSpeed")==2 && PowerFactor("MeleeCooldownFactor")==.5f,"Haste release and speed");
            EndConcentration();
            check(!Hasted && SlotsLeft(3)==2 && !BeginSpell("haste",3),"Concentration end retains cost and cooldown");
            check(ShieldMinimum(24)==1 && ShieldMinimum(16)==2 && ShieldMinimum(12)==3 &&
                ShieldMinimum(11)==4 && Reserve("shield") && Mode("shield")==AutoMode.Off,"Shield sensitivity and defaults");
            SetMode("shield",AutoMode.Balanced);
            var incoming = new DamageInfo(DamageDefOf.Bullet,22);
            barrier=WardCapacity;
            armorUntil=PowerTick+100;
            var melee=new DamageInfo(DamageDefOf.Blunt,23);
            Absorb(ref melee,out bool meleeStopped);
            check(!meleeStopped && barrier==72 && melee.Amount==23,"Ranged ward ignores melee");
            for(int i=0;i<6;i++){
                var round=new DamageInfo(DamageDefOf.Bullet,12);
                Absorb(ref round,out bool covered);
                check(covered && barrier==72-12*(i+1),"Mage Armor absorbs heavy SMG round "+(i+1));
            }
            barrier=7;
            armorUntil=PowerTick+100;
            Absorb(ref incoming,out bool stopped);
            ShieldHit(ref incoming,ref stopped,true);
            check(!stopped && incoming.Amount==15 && SlotsLeft(1)==4,"Shield uses post-ward damage");
            incoming = new DamageInfo(DamageDefOf.Bullet,16);
            ShieldHit(ref incoming,ref stopped,true);
            check(stopped && spells.shield==32 && SlotsLeft(1)==3,"Auto Shield absorbs triggering hit");
            spells.shield=0;
            spells.shieldReady=reactionUntil=0;
            spells.used[1]=3;
            incoming = new DamageInfo(DamageDefOf.Bullet,30);
            stopped=false;
            ShieldHit(ref incoming,ref stopped,true);
            check(!stopped && incoming.Amount==30 && SlotsLeft(1)==1,"Reserve last prevents automatic Shield");
            check(RaiseShield() && SlotsLeft(1)==0 && reactionUntil==PowerTick+360 &&
                spells.shieldReady==PowerTick+720 && !RaiseShield(),"Manual Shield spends final slot once");
            var shot = new DamageInfo(DamageDefOf.Bullet,54);
            Absorb(ref shot,out bool blocked);
            check(!blocked && shot.Amount==6 && !Shielded,"Shield exhausts exactly 48 damage");
            Recover();
            Recover();
            check(recovered && spells.used[3]==0 && SlotsLeft(1)==0,"Arcane Recovery restores highest eligible rank once");
        }
        finally
        {
            (build,spells,origin,recovered,barrier,armorUntil,spellReady,spent,refillAt,sleepTicks,reactionUntil)=old;
            (policies,reserves,pausedAutomation)=automation;
            Caster.drafter.Drafted=drafted;
            if(Caster.stances.curStance!=stance)Caster.stances.SetStance(stance);
            Invalidate();
        }
    }
}
