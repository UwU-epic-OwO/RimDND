using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace RimDND;

public sealed partial class OriginComp
{
    int blessEnd, holyEnd, deathEnd, nextTriage;
    Dictionary<string,int> divineReady;
    int BlessBonus=>blessEnd>PowerTick?3:0;
    static int DivineIndex(string id)
    {
        for(int i=ArcanePages;i<Pages.Length;i++)if(Pages[i].id==id)return i;
        return -1;
    }
    void ExposeDivine()
    {
        ExposeMending();
        ExposeFields();
        Scribe_Values.Look(ref poisonWardEnd,"rdPoisonWard");
        ExposePrayers();
        Scribe_Values.Look(ref blessEnd,"rdBless");
        Scribe_Values.Look(ref holyEnd,"rdHoly");
        Scribe_Values.Look(ref deathEnd,"rdDeathWard");
        if(Scribe.mode!=LoadSaveMode.Saving || divineReady!=null)
            Scribe_Collections.Look(ref divineReady,"rdDivineReady",LookMode.Value,LookMode.Value);
    }
    void TickDivine(int delta)
    {
        TickMending(delta);
        TickFields();
        if(poisonWardEnd!=0 && poisonWardEnd<=PowerTick){
            poisonWardEnd=0;
            StatDefOf.ToxicResistance.Worker.ClearCacheForThing(Caster);
        }
        TickPrayers(delta);
        if((blessEnd|holyEnd|deathEnd)==0)return;
        if(blessEnd!=0 && blessEnd<=PowerTick){blessEnd=0;Invalidate();}
        if(holyEnd<=PowerTick)holyEnd=0;
        if(deathEnd<=PowerTick)deathEnd=0;
        if(Caster.Spawned && !Caster.Dead && (PowerTick+Caster.thingIDNumber)%120==0)
            CombatFeedback.Play(BattleCue.Grace,Caster.DrawPos,Caster.Map,false);
    }
    void DivineGuard(ref DamageInfo hit,ref bool absorbed)
    {
        if(hit.Amount<=0 || (deathEnd|holyEnd)==0 || !hit.Def.ExternalViolenceFor(Caster))return;
        if(deathEnd>PowerTick && hit.Amount>=20){
            deathEnd=0;absorbed=true;hit.SetAmount(0);Cue(BattleCue.Block);
        }else if(holyEnd>PowerTick)hit.SetAmount(hit.Amount*.5f);
    }
    int SacredPower=>Math.Max(1,12*(Build.Level>=17?4:Build.Level>=11?3:Build.Level>=5?2:1)
        +Effects.Mod(Read()?.Scores[4]??10));
    static int Radius(string id)=>id switch{"bless"=>5,"massWord" or "massCure"=>6,"holyAura"=>9,"massHeal"=>16,_=>0};
    static int Limit(string id)=>id switch{"bless"=>3,"massWord" or "massCure"=>6,_=>int.MaxValue};
    static DamageDef RadiantDamage=>DefDatabase<DamageDef>.GetNamed("Beam");
    static float Reach(string id)=>id switch{"cure" or "regenerate" or "deathWard" or "antidote" or "restore" or "greater"=>1.5f,"spare"=>6,"sacred"=>24,_=>18};
    static bool AutomaticPrayer(string id)=>id is "word" or "cure" or "spare" or "heal" or "sacred";
    internal string DivineDescription(string id)
    {
        if(GroundSpell(id))return GroundDescription(id);
        if(id=="familiar")return "Ritual · A spirit cat follows you and grants +10% Sight within five cells. No spell slot.";
        if(id=="unseen")return "Ritual · A helper fights fires, handles basic tasks, hauls and cleans. No spell slot. Dismiss from the servant’s controls.";
        if(ReturnSpell(id))return ReturnDescription(id);
        if(GraveSpell(id))return GraveDescription(id);
        if(CombatPrayerDescription(id) is string prayer)return prayer+" 6s cooldown.";
        string effect=id switch{
            "sacred"=>$"Strike a hostile or ordered wild animal for {SacredPower} radiant beam damage.",
            "bless"=>"+3 melee and shooting ratings for 30s on up to three allies.",
            "restore"=>"Cure one common infection, disease, poisoning, blindness or hearing loss.",
            "greater"=>"Remove one natural scar, chronic ailment, hypothermia or heatstroke.",
            "antidote"=>"Clear food poisoning and toxic buildup. Halve further toxin exposure for 1 colony hour.",
            "deathWard"=>"Negate the next external hit of 20 or more damage within 6 colony hours.",
            "holyAura"=>"Allies take half damage from external attacks for 30s.",
            _=>MendDescription(id)
        };
        if(Radius(id)>0)effect+=id is "massCure" or "massWord"?" Target and up to five allies.":"";
        return effect+(Reach(id)<2?" Touch.":$" Range {Reach(id)} cells.")+
            (Radius(id)>0?$" Radius {Radius(id)} cells.":"")+" 6s cooldown.";
    }

    string DivineProblem(string id,int rank,bool releasing,bool automatic)
    {
        int i=DivineIndex(id);
        if(!AvailablePage(i) || (Pages[i].rank!=rank && !(rank==0 && OptionalRitual(id))) || !Prepared(id))return "Prepare this spell first";
        if(!releasing && CastingSpell)return "Already casting";
        if(!releasing && Caster.stances.FullBodyBusy && !(automatic && WeaponRecovery))return "Busy with another action";
        if(divineReady!=null && divineReady.TryGetValue(id,out int end) && end>PowerTick)return "Ready in "+Remaining(end);
        if(id=="familiar" && HasFamiliar)return "Already bonded";
        if(id=="unseen" && HasServant)return "Already serving this Wizard";
        if(MaterialProblem(id) is string shortfall)return shortfall;
        if(rank>0 && !Ritual(id,rank) && Capacity(rank)<=(spells?.used[rank]??0))return $"Requires a rank {rank} slot";
        return (id is "daggers" or "tentacles" or "cloudkill" or "sacred" or "guiding" or "inflict" or "strike" or "sun" or "flare" or "blade" or "weapon" or "spirits" || GraveSpell(id) && id!="falseLife") && Caster.WorkTagIsDisabled(WorkTags.Violent)?"Incapable of violence":null;
    }
    bool Friendly(Pawn p)=>p!=null && p.Spawned && !p.Dead && p.Map==Caster.Map && p.Faction==Caster.Faction &&
        !p.HostileTo(Caster) && p.RaceProps.IsFlesh && RimDndMod.Included(p) && !p.Position.Fogged(p.Map);
    static bool InSight(Pawn from,Pawn to,float range)=>from.Position==to.Position ||
        from.Position.InHorDistOf(to.Position,range) && GenSight.LineOfSight(from.Position,to.Position,from.Map,true);
    bool Eligible(string id,Pawn p)
    {
        var c=p.GetComp<OriginComp>();
        return id switch{
            "restore" or "greater"=>p.health.hediffSet.hediffs.Any(h=>Remedy(id,h)),
            "antidote"=>c!=null && (!c.PoisonWard || p.health.hediffSet.hediffs.Any(h=>Remedy(id,h))),
            "bless"=>c!=null && c.blessEnd<=PowerTick && !p.Downed,
            "deathWard"=>c!=null && c.deathEnd<=PowerTick,
            "holyAura"=>c!=null && c.holyEnd<=PowerTick,
            _=>CanMend(id,p)
        };
    }
    bool DivineTarget(string id,Pawn p,bool automatic)=>DivineCandidate(id,p,automatic) && InCastPosition(id,p);
    void AimPrayer(string id,int rank){
        if(GroundSpell(id)){AimGround(id,rank);return;}
        if(ReturnSpell(id)){AimReturn(id,rank);return;}
        if(id is "restore" or "greater"){AimRemedy(id,rank);return;}
        Find.Targeter.BeginTargeting(new TargetingParameters{
            canTargetSelf=true,canTargetPawns=true,canTargetBuildings=false,validator=t=>ManualTarget(id,t.Thing)
        },t=>OrderCast(id,rank,t.Thing));
    }
    IEnumerable<CombatAction> DivineActions()
    {
        for(int i=ArcanePages;i<Pages.Length;i++){
            if(!AvailablePage(i))continue;
            var page=Pages[i];
            string id=page.id;
            int rank=page.rank;
            if(id=="unseen" && HasServant || id=="familiar" && HasFamiliar){
                Thing helper=id=="unseen"?unseenServant:familiar;
                yield return new CombatAction{
                    Id=id,Name=page.name,Rank=rank,Kind=TrayKind.Spells,Icon=page.icon,CanAuto=false,
                    Count="Active · Locate",Description="Select your companion to inspect or dismiss it.",
                    Disabled=helper.Spawned?null:"Away from the map",
                    Use=()=>{if(helper.Spawned)CameraJumper.TryJumpAndSelect(helper);}
                };
                continue;
            }
            bool self=id is "familiar" or "unseen" or "falseLife" or "food" or "mirror" or "spirits" or "blade" or "weapon";
            yield return new CombatAction{
                Id=id,Name=page.name,Rank=rank,Kind=TrayKind.Spells,Icon=page.icon,
                Count=(Ritual(id,rank)?"Ritual":rank==0?"Free":$"R{rank}  {SlotsLeft(rank)}/{Capacity(rank)}")+$" · {Warmup(id,rank)/60f:0.##}s · "+Components(id),
                Description=DivineDescription(id),Disabled=CastProblem(id,rank)??(self && !DivineTarget(id,Caster,false)?"Already active":null),
                CanAuto=AutomaticPrayer(id),CanReserve=rank>0 && AutomaticPrayer(id),
                Policy=id=="sacred"?SpellPolicy:"Downed or critical / also bleeding or below 70% / any eligible injury. Drafted allies and civilians are eligible.",
                RitualCast=OptionalRitual(id)?()=>{
                    var problem=CastProblem(id,0);
                    if(problem==null)AimPrayer(id,0);
                    else Messages.Message(problem,Caster,MessageTypeDefOf.RejectInput,false);
                }:null,
                Use=()=>{if(self)BeginSpell(id,rank,Caster);else AimPrayer(id,rank);}
            };
        }
    }
    static readonly string[] Triage={"spare","cure","word","heal"};
    bool AutoDivine()
    {
        if(AutoPaused || !Caster.Drafted)return false;
        if(PowerTick>=nextTriage){
            nextTriage=PowerTick+30;
            Pawn patient=null;
            string choice=null;
            int priority=0;
            foreach(string id in Triage){
                if(Mode(id)==AutoMode.Off)continue;
                int rank=Pages[DivineIndex(id)].rank;
                if(!Auto(id,1,rank>0 && SlotsLeft(rank)<=1) || CastProblem(id,rank,automatic:true)!=null)continue;
                foreach(var p in Caster.Map.mapPawns.SpawnedPawnsInFaction(Caster.Faction)){
                    if(!DivineTarget(id,p,true))continue;
                    int weight=MendPriority(p);
                    if(weight<=priority)continue;
                    priority=weight;patient=p;choice=id;
                }
                if(priority==3)break;
            }
            if(patient!=null && BeginSpell(choice,Pages[DivineIndex(choice)].rank,patient,true))return true;
        }
        return Auto("sacred") && BeginSpell("sacred",0,EngagedTarget(),true);
    }
    bool ReleaseDivine(string id,int rank,Pawn target)
    {
        if(ReturnSpell(id))return ReleaseReturn(id,rank);
        bool valid=CastProblem(id,rank,true)==null && DivineTarget(id,target,spells.automatic) &&
            (!spells.automatic || Auto(id,1,rank>0 && SlotsLeft(rank)==0));
        Hediff treatment=null;
        if(valid && id is ("restore" or "greater")){
            treatment=target.health.hediffSet.hediffs.FirstOrDefault(h=>h.loadID==spells.remedy && Remedy(id,h));
            valid=treatment!=null;
        }
        CancelCast(valid);
        if(!valid)return false;
        if(id=="unseen")return SummonServant();
        if(id=="familiar"){
            if(!SummonFamiliar())return false;
            PayMaterial(id);
            return true;
        }
        bool combat=CombatPrayerDescription(id)!=null;
        if(GraveSpell(id) && !ResolveGrave(id,target))return false;
        if(combat && !ResolveCombatPrayer(id,target))return false;
        PayMaterial(id);
        PaySlot(rank);
        (divineReady??=new())[id]=PowerTick+360;
        if(combat || GraveSpell(id))return true;
        if(id=="sacred"){
            CombatFeedback.Play(BattleCue.Grace,target.DrawPos,target.Map,true);
            target.TakeDamage(new DamageInfo(RadiantDamage,SacredPower,.3f,-1,Caster));
            return true;
        }
        var recipients=Radius(id)==0?new[]{target}:Caster.Map.mapPawns.AllPawnsSpawned
            .Where(p=>(p==target || Friendly(p)) && InSight(target,p,Radius(id)) && InSight(Caster,p,Reach(id)+Radius(id)) && Eligible(id,p))
            .OrderByDescending(p=>p==target).ThenByDescending(p=>id=="bless"?0:MendPriority(p))
            .ThenBy(p=>p.Position.DistanceToSquared(target.Position)).Take(Limit(id)).ToArray();
        foreach(var p in recipients){
            var c=p.GetComp<OriginComp>();
            switch(id){
                case "bless":c.blessEnd=PowerTick+1800;c.Invalidate();break;
                case "holyAura":c.holyEnd=PowerTick+1800;break;
                case "deathWard":c.deathEnd=PowerTick+15000;break;
                case "antidote":
                    ClearRemedies(id,p);
                    c.poisonWardEnd=PowerTick+2500;
                    StatDefOf.ToxicResistance.Worker.ClearCacheForThing(p);
                    break;
                case "greater":
                case "restore":
                    string label=treatment.Label;
                    p.health.RemoveHediff(treatment);
                    MoteMaker.ThrowText(p.DrawPos,p.Map,"Treated "+label);
                    break;
                default:Mend(id,p);break;
            }
            CombatFeedback.Play(id is "holyAura" or "bless" or "deathWard"?BattleCue.Grace:BattleCue.Heal,p.DrawPos,p.Map,p==target);
            if(id is "holyAura" or "bless" or "deathWard" or "spare" or "antidote")
                MoteMaker.ThrowText(p.DrawPos,p.Map,Pages[DivineIndex(id)].name);
        }
        return true;
    }
}
