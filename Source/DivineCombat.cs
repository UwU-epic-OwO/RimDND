using System;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    internal int guidanceUntil;
    int silenceEnd, guideEnd, imagesEnd, images;
    int spiritsLeft, bladesLeft, weaponLeft;
    internal bool Silenced => silenceEnd > PowerTick;

    void ExposePrayers()
    {
        Scribe_Values.Look(ref guidanceUntil,"rdGuidance");
        Scribe_Values.Look(ref silenceEnd,"rdSilenceEnd");
        Scribe_Values.Look(ref guideEnd,"rdGuideEnd");
        Scribe_Values.Look(ref imagesEnd,"rdImagesEnd");
        Scribe_Values.Look(ref images,"rdImages");
        Scribe_Values.Look(ref spiritsLeft,"rdSpiritsLeft");
        Scribe_Values.Look(ref bladesLeft,"rdBladesLeft");
        Scribe_Values.Look(ref weaponLeft,"rdWeaponLeft");
    }

    string CombatPrayerDescription(string id) => id switch {
        "guidance" => "Increase global work speed by 25% for one colony hour. Touch.",
        "food" => "Place three simple meals near the caster.",
        "guiding" => "Deal 18 radiant beam damage. The next direct hit within 10s deals 50% extra damage. Range 24 cells.",
        "inflict" => "Deal 28 armor-bypassing necrotic damage. Touch.",
        "silence" => "Interrupt RimRealms spells and prevent casting for 12s on enemies within 4 cells of the target. Range 18 cells.",
        "spirits" => "Guardians follow you, striking enemies with radiant light within 4 cells for 5 damage each second for 10s.",
        "strike" => "Deal 36 burn damage to enemies within 4 cells of the target. Range 24 cells.",
        "blade" => "A moving blade barrier cuts enemies within 3 cells of you for 12 damage each second for 10s.",
        "sun" => "Deal 54 radiant beam damage and stun enemies for 3s within 8 cells of the target. Range 24 cells.",
        "lifePrayer" => $"Heal up to {MendAmount("lifePrayer")} injury damage each on a patient and up to five nearby allies within 6 cells. Range 18 cells.",
        "flare" => "Deal 22 radiant beam damage to enemies within 3 cells of the target. Range 18 cells.",
        "mirror" => "Create three images of yourself for 20s. Each absorbs one direct hit.",
        "weapon" => "Summon a weapon that strikes the nearest enemy within 8 cells of you for 7 blunt damage each second for 10s.",
        _ => null
    };

    bool CombatPrayerTarget(string id,Pawn p) => PrayerCandidate(id,p) && InCastPosition(id,p);
    bool PrayerCandidate(string id,Pawn p) => id switch {
        "guidance" => Friendly(p) && p.RaceProps.Humanlike &&
            p.GetComp<OriginComp>() is OriginComp worker && worker.guidanceUntil<=PowerTick,
        "food" => p==Caster,
        "spirits" => p==Caster && spiritsLeft==0,
        "blade" => p==Caster && bladesLeft==0,
        "weapon" => p==Caster && weaponLeft==0,
        "mirror" => p==Caster && (images==0 || imagesEnd<=PowerTick),
        "lifePrayer" => Patient(p) && WorstWound(p)!=null,
        "inflict" => OffensiveCandidate(p),
        "silence" or "flare" => OffensiveCandidate(p),
        "guiding" or "strike" or "sun" => OffensiveCandidate(p),
        _ => false
    };

    void PrayerDamage(ref DamageInfo hit,ref bool absorbed)
    {
        if(absorbed || (imagesEnd|guideEnd)==0 || !DirectImpact(hit))return;
        if(imagesEnd>PowerTick && images>0){
            if(--images==0)imagesEnd=0;
            hit.SetAmount(0);
            absorbed=true;
            Cue(BattleCue.Block);
        }else if(guideEnd>PowerTick){
            guideEnd=0;
            hit.SetAmount(hit.Amount*1.5f);
        }
    }

    Pawn[] PrayerEnemies(Pawn center,int radius) => Caster.Map.mapPawns.AllPawnsSpawned
        .Where(p=>p!=Caster && !p.Dead && !p.Downed && !p.Position.Fogged(p.Map) &&
            (p.HostileTo(Caster) || p==center) && InSight(center,p,radius))
        .OrderBy(p=>p.Position.DistanceToSquared(center.Position)).ToArray();

    void PrayerHit(Pawn p,DamageDef type,int damage,float penetration=.3f)
    {
        if(!p.Spawned || p.Dead || p.Downed)return;
        CombatFeedback.Play(BattleCue.Impact,p.DrawPos,p.Map,false);
        p.TakeDamage(new DamageInfo(type,damage,penetration,-1,Caster));
    }

    void TickPrayers(int delta)
    {
        if(guidanceUntil!=0 && guidanceUntil<=PowerTick){guidanceUntil=0;Invalidate();}
        if((spiritsLeft|bladesLeft|weaponLeft)==0 || delta<=0)return;
        if(!Caster.Spawned || Caster.Downed || Caster.Dead || Caster.WorkTagIsDisabled(WorkTags.Violent)){
            spiritsLeft=bladesLeft=weaponLeft=0;
            return;
        }
        void Pulse(ref int remaining,int range,DamageDef type,int amount,bool single=false)
        {
            int before=remaining;
            remaining=Math.Max(0,remaining-delta);
            if((before+59)/60==(remaining+59)/60)return;
            foreach(var p in PrayerEnemies(Caster,range)){
                PrayerHit(p,type,amount);
                if(single)break;
            }
        }
        Pulse(ref spiritsLeft,4,RadiantDamage,5);
        Pulse(ref bladesLeft,3,DamageDefOf.Cut,12);
        Pulse(ref weaponLeft,8,DamageDefOf.Blunt,7,true);
    }

    bool ResolveCombatPrayer(string id,Pawn p)
    {
        if(!CombatPrayerTarget(id,p))return false;
        CombatFeedback.Play(BattleCue.Grace,p.DrawPos,p.Map,true);
        switch(id){
            case "guidance":
                var worker=p.GetComp<OriginComp>();
                worker.guidanceUntil=PowerTick+2500;
                worker.Invalidate();
                MoteMaker.ThrowText(p.DrawPos,p.Map,"Guidance +25%");
                return true;
            case "food":
                var meals=ThingMaker.MakeThing(ThingDefOf.MealSimple);
                meals.stackCount=3;
                return GenPlace.TryPlaceThing(meals,Caster.Position,Caster.Map,ThingPlaceMode.Near);
            case "mirror": images=3; imagesEnd=PowerTick+1200; return true;
            case "spirits": spiritsLeft=600; return true;
            case "blade": bladesLeft=600; return true;
            case "weapon": weaponLeft=600; return true;
            case "lifePrayer":
                foreach(var ally in Caster.Map.mapPawns.AllPawnsSpawned
                    .Where(a=>(a==p || Friendly(a)) && InSight(p,a,6) && WorstWound(a)!=null)
                    .OrderByDescending(a=>a==p).ThenByDescending(MendPriority).Take(6).ToArray())
                    if(HealWounds(ally,MendAmount("lifePrayer")))CombatFeedback.Play(BattleCue.Heal,ally.DrawPos,ally.Map,false);
                return true;
            case "inflict": PrayerHit(p,NecroticDamage,28,0f); return true;
            case "guiding":
                PrayerHit(p,RadiantDamage,18);
                if(!p.Dead && p.GetComp<OriginComp>() is OriginComp marked)marked.guideEnd=PowerTick+600;
                return true;
        }
        foreach(var enemy in PrayerEnemies(p,id=="sun"?8:id=="flare"?3:4)){
            if(id=="silence"){
                var c=enemy.GetComp<OriginComp>();
                if(c==null)continue;
                c.silenceEnd=PowerTick+720;
                c.CancelCast();
                MoteMaker.ThrowText(enemy.DrawPos,enemy.Map,"Silenced");
            }else{
                if(id=="sun")enemy.stances.stunner.StunFor(180,Caster);
                PrayerHit(enemy,id=="strike"?DamageDefOf.Burn:RadiantDamage,id=="sun"?54:id=="strike"?36:22);
            }
        }
        return true;
    }
}
