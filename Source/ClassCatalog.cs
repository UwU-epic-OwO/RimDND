using System;
using System.Collections.Generic;
using System.Linq;
using static RimDND.PathClass;

namespace RimDND;

public static partial class ClassCatalog
{
    public sealed class Feature
    {
        public int Rank;
        public string Name, Description, Subclass;
        public bool Reserved;
        public readonly Dictionary<string,int> Changes=new();
    }
    static readonly Dictionary<PathClass,string[]> options=new();
    static readonly Dictionary<PathClass,List<Feature>> features=new();
    static ClassCatalog()
    {
        Martial(); MagicClasses(); Decisions(); RegisterFeats();
    }
    public const string Improvement="Ability improvement";
    public static readonly List<string> Feats=new(), Boons=new();
    public static int PointsFor(string name)=>name switch {
        Improvement=>2, "" or "Tough" or "Lucky" or "Skilled" or "Healer"=>0, _=>1
    };
    static void RegisterFeats()
    {
        void Grant(string name,string text,params object[] changes)
        {
            (name.StartsWith("Boon of ")?Boons:Feats).Add(name);
            Option(name,text+(PointsFor(name)==1?"\n+1 ability point":""),changes);
        }
        Grant(Improvement,"Spend two points on your attributes, up to 20 in each score.");
        Grant("Alert","Ready your weapon in a heartbeat.","AimingDelayFactor",-35);
        Grant("Athlete","Carry heavier loads and recover your footing.","CarryingCapacity",45,"StaggerDurationFactor",-40);
        Grant("Crafter","Work faster at the bench and on the building site.","GeneralLaborSpeed",25,"ConstructionSpeed",30);
        Grant("Dungeon Delver","Spot traps before you spring them.","PawnTrapSpringChance",-75,"MiningSpeed",30);
        Grant("Durable","Speedy Recovery lets you spend a Hit Die to heal yourself every 6 seconds. You share one die per level with Battle Medic. Each returns after 24 hours.","InjuryHealingFactor",60,"ImmunityGainSpeed",25);
        Grant("Great Weapon Master","Once every 6s an equipped melee weapon adds 4–12 damage with level. Down or kill a foe in melee to refresh the strike.");
        Grant("Healer","Battle Medic heals you or an adjacent ally for one of your Hit Dice plus proficiency. Reroll a 1 once. Shares dice and a 6-second cooldown with Durable.","MedicalTendQuality",35,"MedicalOperationSpeed",60,"MedicalSurgerySuccessChance",20);
        Grant("Keen Mind","Absorb new knowledge at an extraordinary pace.","ResearchSpeed",35,"GlobalLearningFactor",25);
        Grant("Lucky","Reroll a failed save automatically. Three uses, each returning after 24 hours.");
        Grant("Observant","Anticipate incoming blows and avoid hidden traps.","MeleeDodgeChance",30,"PawnTrapSpringChance",-50);
        Grant("Resilient","Gain +2 on all six saving throws.");
        Grant("Sharpshooter","Every 6s, a ranged weapon hit from at least 12 cells away deals 35% more damage and bypasses armor.");
        Grant("Skilled","Perform every kind of work more quickly.","WorkSpeedGlobal",20);
        Grant("Speedy","Move 25% faster. After landing a melee hit, move another 50% faster for 3s. Recharges in 6s.","MoveSpeed",25);
        Grant("Tough","Gain damage resistance for each character level, including those already earned.");
        Grant("War Caster","Roll twice on saves to maintain concentration and keep the higher result.");
        Grant("Boon of Fortitude","Gain the damage resistance of five extra Barbarian ranks and endure greater pain.","PainShockThreshold",35);
        Grant("Boon of Speed","Move twice as fast.","MoveSpeed",100);
        Grant("Boon of Recovery","Recover Vitality grants ten d10s for self-healing. Last Stand mends fresh wounds when downed, up to half your class hit points. Each die and Last Stand recover in 24 hours.","InjuryHealingFactor",300,"ImmunityGainSpeed",75);
        Grant("Boon of Fate","Gain +5 on every saving throw.");
        Grant("Boon of Combat Prowess","Strike with preternatural precision.","MeleeHitChance",60,"ShootingAccuracyPawn",60);
        Grant("Boon of the Night Spirit","Evade melee blows and slip past traps.","MeleeDodgeChance",80,"PawnTrapSpringChance",-95);
    }
    public sealed class DecisionDef
    {
        public string Title,Subclass;
        public string[] Options;
        public bool Expertise;
    }
    static readonly Dictionary<(PathClass,int),DecisionDef> decisions=new();
    static readonly Dictionary<string,Feature> choices=new();
    static void Expertise(PathClass c,int rank,string title="Expertise")
    {
        Decision(c,rank,"",title,title);
        decisions[(c,rank)].Expertise=true;
    }
    static void Decision(PathClass c,int rank,string sub,string replaces,string title,params string[] names)
    {
        if(replaces!="")features[c].RemoveAll(f=>f.Rank==rank && f.Subclass==sub && f.Name==replaces);
        decisions.Add((c,rank),new DecisionDef{Title=title,Subclass=sub,Options=names});
    }
    static void Option(string name,string text,params object[] changes)
    {
        var f=new Feature{Name=name,Description=text};
        for(int i=0;i<changes.Length;i+=2)f.Changes.Add((string)changes[i],(int)changes[i+1]);
        choices.Add(name,f);
    }
    public static DecisionDef PickAt(PathClass c,int rank,string sub)=>
        decisions.TryGetValue((c,rank),out var d)&&(d.Subclass==""||d.Subclass==sub)?d:null;
    public static Feature Choice(string name)=>choices[name];
    static void Subclasses(PathClass c,params string[] names)
    {
        options.Add(c,names);
        features.Add(c,new List<Feature>());
    }
    static void Add(PathClass c,int rank,string name,string text,params object[] changes)
        =>Sub(c,"",rank,name,text,changes);
    static void Sub(PathClass c,string sub,int rank,string name,string text,params object[] changes)
    {
        var f=new Feature{Rank=rank,Subclass=sub,Name=name,Description=text,Reserved=changes.Length==0};
        for(int i=0;i<changes.Length;i+=2)f.Changes.Add((string)changes[i],(int)changes[i+1]);
        features[c].Add(f);
    }
    static void TypedSub(PathClass c,string sub,int rank,string name,string text)
    {
        Sub(c,sub,rank,name,text);
        features[c].Last().Reserved=false;
    }
    static void Hold(PathClass c,int rank,string name,string text)=>Add(c,rank,name,text);
    static void HoldSub(PathClass c,string sub,int rank,string name,string text)=>Sub(c,sub,rank,name,text);
    public static string[] Options(PathClass c)=>options[c];
    public static IEnumerable<Feature> For(PathClass c,string sub)=>features[c].Where(f=>f.Subclass==""||f.Subclass==sub);
    public static int ExtraAt(PathClass c,string sub)=>c switch{
        Fighter or Monk or Barbarian or Paladin or Ranger=>5,
        Bard when sub=="Valor"=>6,
        _=>99
    };
}
