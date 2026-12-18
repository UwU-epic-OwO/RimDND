using System;
using System.Collections.Generic;
using System.Linq;
using static RimDND.PathClass;

namespace RimDND
{
    // Numeric ids are persisted. Append future classes in stable order.
    public enum PathClass { Fighter, Wizard, Barbarian, Bard, Cleric, Druid, Monk, Paladin, Ranger, Rogue, Sorcerer, Warlock }

    public sealed class Progression
    {
        readonly List<PathClass> levels=new();
        readonly List<string> picks=new();
        public string Pick(int level)=>picks[level-1];
        readonly int[] ranks=new int[12],spent=new int[6];
        readonly string[] trainingByClass=Enumerable.Repeat("",12).ToArray(), specialties=Enumerable.Repeat("",12).ToArray();
        readonly Dictionary<string,double> factors=new();
        public int Level=>levels.Count;
        public int Rank(PathClass path)=>ranks[(int)path];
        public int Fighter=>Rank(PathClass.Fighter);
        public int Wizard=>Rank(PathClass.Wizard);
        public PathClass ClassAt(int level)=>levels[level-1];
        public IEnumerable<PathClass> Classes=>levels.Distinct();
        public string Style {get;private set;}="";
        public string Training(PathClass path)=>trainingByClass[(int)path];
        public string Subclass(PathClass path)=>specialties[(int)path];
        public string FighterTraining=>Training(PathClass.Fighter);
        public string WizardTraining=>Training(PathClass.Wizard);
        public int XP {get;set;}
        public int Cost=>Level==0?0:600+90*(Level-1);
        public int Points {get;private set;}
        public int Spent(int i)=>spent[i];
        public static readonly string[] Styles={"Archery","Dueling","Defense"};
        static readonly string[] martial={"Athletics","Field Engineering","Scouting","Animal Handling"};
        static readonly string[] scholarly={"Scholarship","Arcana","Medicine","Investigation"};
        static readonly string[] social={"Diplomacy","Performance","Medicine","Investigation"};
        static readonly string[] nature={"Animal Handling","Survival","Medicine","Scouting"};
        static readonly string[] agile={"Scouting","Investigation","Athletics","Field Engineering"};
        public static string[] Trainings(PathClass path)=>path switch{
            PathClass.Fighter or Barbarian=>martial, Monk or Rogue=>agile,
            Ranger or Druid=>nature, Bard or Paladin or Cleric=>social, _=>scholarly
        };
        public bool CanTake(PathClass path)=>Level<20 && (uint)path<12;
        public bool NeedsTraining(PathClass path)=>CanTake(path) && (Level==0 || Rank(path)==2 && Training(path)=="");
        public static bool ASI(PathClass path,int n)=>n is 4 or 8 or 12 or 16 ||
            path==PathClass.Fighter && n is 6 or 14 || path==Rogue && n==10;
        public bool Take(PathClass path,string training,string style,string subclass="",string choice=null)
        {
            if(!CanTake(path) || XP<Cost) return false;
            int n=Rank(path)+1;
            if(NeedsTraining(path)?!Trainings(path).Contains(training):training!="")return false;
            if(path==PathClass.Fighter && n==1?!Styles.Contains(style):style!="")return false;
            if(n==3?!ClassCatalog.Options(path).Contains(subclass):subclass!="")return false;
            var decision=ClassCatalog.PickAt(path,n,n==3?subclass:Subclass(path));
            choice??=decision?.Options[0]??"";
            if(decision==null?choice!="":!decision.Options.Contains(choice))return false;
            picks.Add(choice);
            XP-=Cost;
            levels.Add(path);ranks[(int)path]++;
            if(training!="")trainingByClass[(int)path]=training;
            if(style!="")Style=style;
            if(n==3)specialties[(int)path]=subclass;
            if(ASI(path,n))Points+=2;
            Refresh();
            return true;
        }
        public bool Spend(int[] current,int[] changes)
        {
            if(current==null || changes==null || current.Length!=6 || changes.Length!=6)return false;
            int total=0;
            for(int i=0;i<6;i++){
                int n=changes[i];
                if(n<0 || n>Points || n>0 && current[i]>20-n)return false;
                total+=n;
            }
            if(total==0 || total>Points)return false;
            for(int i=0;i<6;i++)spent[i]+=changes[i];
            Points-=total;
            return true;
        }
        public string Pack()=>string.Join("|","2",XP,string.Join(",",levels.Select(v=>(int)v)),Style,
            string.Join(",",trainingByClass),string.Join(",",specialties),string.Join(",",picks),string.Join(",",spent));

        public static Progression Unpack(string packed)
        {
            var b=new Progression();
            if(string.IsNullOrEmpty(packed))return b;
            var f=packed.Split('|');
            bool legacy=f[0]=="1";
            if((legacy?f.Length!=6:f[0]!="2"||f.Length!=8)||!int.TryParse(f[1],out var bank)||bank<0)return b;
            var order=legacy?f[2].Select(ch=>ch=='F'?"0":ch=='W'?"1":"?").ToArray():f[2]==""?Array.Empty<string>():f[2].Split(',');
            var trainings=legacy?new[]{f[4],f[5]}:f[4].Split(',');
            var subs=legacy?new[]{"Champion","Evocation"}:f[5].Split(',');
            var picked=legacy?null:f[6].Split(',');
            if(!legacy && picked.Length!=Math.Max(1,order.Length))return b;
            if(order.Length>20||(!legacy&&(trainings.Length!=12||subs.Length!=12)))return b;
            foreach(string key in order){
                if(!int.TryParse(key,out var id)||(uint)id>=trainings.Length)return new Progression();
                var c=(PathClass)id;
                b.XP=b.Cost;
                if(!b.Take(c,b.NeedsTraining(c)?trainings[id]:"",id==0&&b.Fighter==0?f[3]:"",
                    b.Rank(c)==2?subs[id]:"",legacy?"":picked[b.Level]))return new Progression();
            }
            if(!legacy){
                var values=f[7].Split(',');
                if(values.Length!=6)return new Progression();
                for(int i=0;i<6;i++){
                    if(!int.TryParse(values[i],out int v)||v<0||v>b.Points)return new Progression();
                    b.spent[i]=v;b.Points-=v;
                }
            }
            b.XP=bank;
            return b;
        }
        private static readonly Dictionary<string, Dictionary<string, int>> bonuses =
            new Dictionary<string, Dictionary<string, int>>
        {
            { "Athletics", new Dictionary<string, int> { { "CarryingCapacity", 5 }, { "MiningSpeed", 3 }, { "DeepDrillingSpeed", 3 } } },
            { "Field Engineering", new Dictionary<string, int> { { "ConstructionSpeed", 4 }, { "SmoothingSpeed", 4 } } },
            { "Scouting", new Dictionary<string, int> { { "HuntingStealth", 5 }, { "PawnTrapSpringChance", -5 } } },
            { "Animal Handling", new Dictionary<string, int> { { "TameAnimalChance", 3 }, { "TrainAnimalChance", 3 } } },
            { "Scholarship", new Dictionary<string, int> { { "ResearchSpeed", 4 }, { "ReadingSpeed", 4 } } },
            { "Arcana", new Dictionary<string, int> { { "HackingSpeed", 4 }, { "DrugSynthesisSpeed", 4 } } },
            { "Medicine", new Dictionary<string, int> { { "MedicalTendQuality", 3 }, { "MedicalOperationSpeed", 3 } } },
            { "Investigation", new Dictionary<string, int> { { "HuntingStealth", 4 }, { "PawnTrapSpringChance", -4 } } },
            { "Archery", new Dictionary<string, int> { { "AimingDelayFactor", -10 } } },
            { "Dueling", new Dictionary<string, int> { { "MeleeDamageFactor", 10 } } },
            { "Defense", new Dictionary<string, int> { { "IncomingDamageFactor", -5 } } },
            { "Survival", new() { {"ForagedNutritionPerDay", 5}, {"PlantWorkSpeed", 4} } },
            { "Diplomacy", new() { {"NegotiationAbility", 6}, {"TradePriceImprovement", 3} } },
            { "Performance", new() { {"SocialImpact", 6}, {"GlobalLearningFactor", 3} } }
        };

        public static string Describe(string choice)
        {
            Dictionary<string, int> entries;
            if (string.IsNullOrEmpty(choice) || !bonuses.TryGetValue(choice, out entries)) return "";
            var parts = new List<string>();
            foreach (var entry in entries)
                parts.Add(entry.Key + " " + entry.Value.ToString("+0;-0;0") + "%");
            return string.Join(", ", parts);
        }

        private static int Bonus(string choice, string stat)
        {
            int amount;
            return choice != "" && bonuses[choice].TryGetValue(stat, out amount) ? amount : 0;
        }


        public int Attacks=>Fighter>=20?4:Fighter>=11?3:Classes.Any(c=>ClassCatalog.ExtraAt(c,Subclass(c))<=Rank(c))?2:1;
        void Refresh()
        {
            factors.Clear();
            void Apply(string stat,int pct)=>factors[stat]=Factor(stat)*(1+pct/100d);
            var training=new Dictionary<string,int>();
            foreach(var c in Classes){
                int n=Rank(c);
                if(Training(c)!="")foreach(var bonus in bonuses[Training(c)])
                    training[bonus.Key]=training.GetValueOrDefault(bonus.Key)+bonus.Value*(1+(n-1)/4);
                foreach(var f in ClassCatalog.For(c,Subclass(c)))if(f.Rank<=n)
                    foreach(var bonus in f.Changes) Apply(bonus.Key,bonus.Value);
            }
            foreach(var pair in training)Apply(pair.Key,pair.Value);
            foreach(var pick in picks)if(pick!="")foreach(var pair in ClassCatalog.Choice(pick).Changes)Apply(pair.Key,pair.Value);
            if(Style!="")foreach(var pair in bonuses[Style])Apply(pair.Key,pair.Value);
            foreach(string key in new[]{"MeleeCooldownFactor","RangedCooldownFactor"}) factors[key]=Factor(key)/Attacks;
        }
        public double Factor(string stat)=>factors.TryGetValue(stat,out double value)?value:1;
    }
}
