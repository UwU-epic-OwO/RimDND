using System;
using System.Collections.Generic;
using System.Globalization;

namespace RimDND
{
    public enum PathClass { Fighter, Wizard }

    public sealed class Progression
    {
        private readonly List<PathClass> levels = new List<PathClass>();
        public int Level => levels.Count;
        public int Fighter { get; private set; }
        public int Wizard => Level - Fighter;
        public PathClass ClassAt(int level) => levels[level - 1];
        public string Style { get; private set; } = "";
        public string FighterTraining { get; private set; } = "";
        public string WizardTraining { get; private set; } = "";
        public int XP { get; set; }
        public int Cost => 600 * Level;

        public static readonly string[] Styles = { "Archery", "Dueling", "Defense" };
        private static readonly string[] martial = { "Athletics", "Field Engineering", "Scouting", "Animal Handling" };
        private static readonly string[] scholarly = { "Scholarship", "Arcana", "Medicine", "Investigation" };
        public static string[] Trainings(PathClass path) => path == PathClass.Fighter ? martial : scholarly;

        public bool CanTake(PathClass path) => Level < 20 &&
            ((path == PathClass.Fighter && Fighter < 3) || (path == PathClass.Wizard && Wizard < 3));

        public bool NeedsTraining(PathClass path) => CanTake(path) &&
            (Level == 0 || (path == PathClass.Fighter ? Fighter == 2 && FighterTraining == ""
                                                      : Wizard == 2 && WizardTraining == ""));

        public bool Take(PathClass path, string training, string style)
        {
            if (!CanTake(path) || XP < Cost) return false;
            bool train = NeedsTraining(path);
            bool chooseStyle = path == PathClass.Fighter && Fighter == 0;
            if (train ? Array.IndexOf(Trainings(path), training) < 0 : !string.IsNullOrEmpty(training)) return false;
            if (chooseStyle ? Array.IndexOf(Styles, style) < 0 : !string.IsNullOrEmpty(style)) return false;

            XP -= Cost;
            levels.Add(path);
            if (path == PathClass.Fighter) Fighter++;
            if (chooseStyle) Style = style;
            if (train)
            {
                if (path == PathClass.Fighter) FighterTraining = training;
                else WizardTraining = training;
            }
            return true;
        }

        public string Pack()
        {
            string order = "";
            foreach (var path in levels) order += path == PathClass.Fighter ? "F" : "W";
            return string.Join("|", "1", XP.ToString(CultureInfo.InvariantCulture), order, Style, FighterTraining, WizardTraining);
        }

        public static Progression Unpack(string packed)
        {
            var result = new Progression();
            if (string.IsNullOrEmpty(packed)) return result;
            var fields = packed.Split('|');
            int bank;
            if (fields.Length != 6 || fields[0] != "1" ||
                !int.TryParse(fields[1], NumberStyles.None, CultureInfo.InvariantCulture, out bank)) return result;

            // Replay commitments using the same validation as the planner, then restore unspent XP.
            foreach (char c in fields[2])
            {
                if (c != 'F' && c != 'W') return new Progression();
                var path = c == 'F' ? PathClass.Fighter : PathClass.Wizard;
                string training = result.NeedsTraining(path) ? fields[c == 'F' ? 4 : 5] : "";
                string style = c == 'F' && result.Fighter == 0 ? fields[3] : "";
                result.XP = result.Cost;
                if (!result.Take(path, training, style)) return new Progression();
            }
            result.XP = bank;
            return result;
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
            { "Champion", new Dictionary<string, int> { { "MeleeDamageFactor", 10 } } }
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

        private static int Tier(int level) => level == 0 ? 0 : 1 + (level - 1) / 4;

        public double Factor(string stat)
        {
            int training = Tier(Fighter) * Bonus(FighterTraining, stat) + Tier(Wizard) * Bonus(WizardTraining, stat);
            double style = 1 + Bonus(Style, stat) / 100.0;
            double champion = Fighter >= 3 ? 1 + Bonus("Champion", stat) / 100.0 : 1;
            return (1 + training / 100.0) * style * champion;
        }
    }
}
