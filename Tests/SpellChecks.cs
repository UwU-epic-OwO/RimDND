using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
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
