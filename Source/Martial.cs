using static RimDND.PathClass;

namespace RimDND;

public static partial class ClassCatalog
{
    static void Martial()
    {
        Subclasses(Fighter, "Champion", "Battle Master", "Eldritch Knight", "Psi Warrior");
        Add(Fighter, 1, "Weapon Mastery", "Strike harder and sight a target sooner.", "MeleeDamageFactor", 5, "AimingDelayFactor", -5);
        Add(Fighter, 2, "Tactical Mind", "Learn drills faster and put them to work on the production line.", "GlobalLearningFactor", 10, "GeneralLaborSpeed", 10);
        Add(Fighter, 5, "Tactical Shift", "Move faster and recover sooner from staggering blows.", "MoveSpeed", 8, "StaggerDurationFactor", -10);
        Add(Fighter, 9, "Indomitable", "Take less damage and stay upright through greater pain.", "IncomingDamageFactor", -8, "PainShockThreshold", 10);
        Add(Fighter, 9, "Tactical Master", "Recover sooner between swings and bursts.", "MeleeCooldownFactor", -8, "RangedCooldownFactor", -8);
        Add(Fighter, 13, "Studied Attacks", "Read openings for stronger blows and shorter aim times.", "MeleeDamageFactor", 18, "AimingDelayFactor", -15);
        Add(Fighter, 17, "Unbroken Guard", "Absorb punishment with less damage and shorter staggers.", "IncomingDamageFactor", -10, "StaggerDurationFactor", -20);

        Sub(Fighter, "Champion", 3, "Improved Critical", "Heavy blows raise average melee damage.", "MeleeDamageFactor", 10);
        Sub(Fighter, "Champion", 3, "Remarkable Athlete", "Cover ground faster with a heavier load.", "MoveSpeed", 6, "CarryingCapacity", 15);
        Sub(Fighter, "Champion", 7, "Additional Fighting Style", "Shorten the pause after a swing or burst.", "MeleeCooldownFactor", -8, "RangedCooldownFactor", -8);
        Sub(Fighter, "Champion", 10, "Heroic Warrior", "Stand through pain and shake off impacts sooner.", "PainShockThreshold", 15, "StaggerDurationFactor", -15);
        Sub(Fighter, "Champion", 15, "Superior Critical", "Strike harder up close and aim sooner at range.", "MeleeDamageFactor", 25, "AimingDelayFactor", -15);
        Sub(Fighter, "Champion", 18, "Survivor", "Heal injuries faster and take less damage.", "InjuryHealingFactor", 65, "IncomingDamageFactor", -12);

        Sub(Fighter, "Battle Master", 3, "Combat Superiority", "Chain melee attacks and acquire targets sooner.", "MeleeCooldownFactor", -10, "AimingDelayFactor", -8);
        Sub(Fighter, "Battle Master", 3, "Student of War", "Build defenses and finish general labor faster.", "ConstructionSpeed", 15, "GeneralLaborSpeed", 10);
        Sub(Fighter, "Battle Master", 7, "Know Your Enemy", "Find weak points in melee and recover sooner between bursts.", "MeleeDamageFactor", 12, "RangedCooldownFactor", -8);
        Sub(Fighter, "Battle Master", 10, "Improved Superiority", "Soften incoming hits and return blows sooner.", "IncomingDamageFactor", -10, "MeleeCooldownFactor", -8);
        Sub(Fighter, "Battle Master", 15, "Relentless", "Shorten staggers and bring sights on target faster.", "StaggerDurationFactor", -30, "AimingDelayFactor", -15);
        Sub(Fighter, "Battle Master", 18, "Master of Maneuvers", "Land heavier blows and shorten the pause between bursts.", "MeleeDamageFactor", 22, "RangedCooldownFactor", -15);

        HoldSub(Fighter, "Eldritch Knight", 3, "Spellcasting", "Study arcane spells alongside weapon drills.");
        Sub(Fighter, "Eldritch Knight", 3, "War Bond", "Hit harder and absorb lessons faster.", "MeleeDamageFactor", 10, "GlobalLearningFactor", 12);
        HoldSub(Fighter, "Eldritch Knight", 7, "War Magic", "Weave a cantrip into a weapon attack.");
        HoldSub(Fighter, "Eldritch Knight", 10, "Eldritch Strike", "Weaken resistance to follow-up spells.");
        Sub(Fighter, "Eldritch Knight", 15, "Arcane Charge", "Cross ground faster with less time lost to stagger.", "MoveSpeed", 17, "StaggerDurationFactor", -20);
        HoldSub(Fighter, "Eldritch Knight", 18, "Improved War Magic", "Weave a leveled spell into an attack.");

        Sub(Fighter, "Psi Warrior", 3, "Psionic Power", "Soften blows and haul heavier stacks.", "IncomingDamageFactor", -7, "CarryingCapacity", 15);
        Sub(Fighter, "Psi Warrior", 7, "Telekinetic Adept", "Move faster and add force to melee attacks.", "MoveSpeed", 12, "MeleeDamageFactor", 10);
        Sub(Fighter, "Psi Warrior", 10, "Guarded Mind", "Tolerate more pain and regain rest faster.", "PainShockThreshold", 15, "RestRateMultiplier", 20);
        Sub(Fighter, "Psi Warrior", 15, "Bulwark of Force", "Reduce damage reaching the body.", "IncomingDamageFactor", -14);
        HoldSub(Fighter, "Psi Warrior", 18, "Telekinetic Master", "Use telekinesis while fighting.");


        Subclasses(Barbarian, "Berserker", "Wild Heart", "World Tree", "Zealot");
        Add(Barbarian, 1, "Unarmored Defense", "Soften incoming hits in any outfit.", "IncomingDamageFactor", -6);
        Add(Barbarian, 1, "Weapon Mastery", "Put more weight behind each melee hit.", "MeleeDamageFactor", 8);
        Add(Barbarian, 2, "Danger Sense", "Spring fewer traps and recover sooner from stagger.", "PawnTrapSpringChance", -20, "StaggerDurationFactor", -10);
        Add(Barbarian, 2, "Reckless Attack", "Trade greater exposure to damage for heavier strikes.", "MeleeDamageFactor", 18, "IncomingDamageFactor", 5);
        Add(Barbarian, 3, "Primal Knowledge", "Mine faster and forage more food on the road.", "MiningSpeed", 20, "ForagedNutritionPerDay", 25);
        Add(Barbarian, 5, "Fast Movement", "Cross open ground faster.", "MoveSpeed", 12);
        Add(Barbarian, 7, "Feral Instinct", "Shake off impacts sooner.", "StaggerDurationFactor", -20);
        Add(Barbarian, 7, "Instinctive Pounce", "Close gaps and follow up swings sooner.", "MoveSpeed", 8, "MeleeCooldownFactor", -6);
        Add(Barbarian, 9, "Brutal Strike", "Deliver heavier melee blows.", "MeleeDamageFactor", 20);
        Add(Barbarian, 11, "Relentless Rage", "Tolerate more pain and mend wounds faster.", "PainShockThreshold", 20, "InjuryHealingFactor", 25);
        Add(Barbarian, 13, "Improved Brutal Strike", "Recover sooner between heavy swings.", "MeleeCooldownFactor", -12);
        Add(Barbarian, 15, "Persistent Rage", "Regain rest faster and take less damage.", "RestRateMultiplier", 25, "IncomingDamageFactor", -10);
        Add(Barbarian, 17, "Crushing Strike", "Drive greater force through melee attacks.", "MeleeDamageFactor", 25);
        Add(Barbarian, 18, "Indomitable Might", "Carry heavier loads and cut through rock faster.", "CarryingCapacity", 50, "MiningSpeed", 45);
        Add(Barbarian, 20, "Primal Champion", "Hit harder, take less damage and heal faster.", "MeleeDamageFactor", 40, "IncomingDamageFactor", -18, "InjuryHealingFactor", 50);

        Sub(Barbarian, "Berserker", 3, "Frenzy", "Shorten the interval between swings.", "MeleeCooldownFactor", -12);
        Sub(Barbarian, "Berserker", 6, "Mindless Rage", "Stay upright through pain and shorten staggers.", "PainShockThreshold", 15, "StaggerDurationFactor", -20);
        Sub(Barbarian, "Berserker", 10, "Retaliation", "Hit harder and return to guard sooner.", "MeleeDamageFactor", 18, "MeleeCooldownFactor", -6);
        Sub(Barbarian, "Berserker", 14, "Intimidating Presence", "Make a stronger social impression and strike harder.", "SocialImpact", 35, "MeleeDamageFactor", 25);

        HoldSub(Barbarian, "Wild Heart", 3, "Animal Speaker", "Speak with beasts and sense their presence.");
        Sub(Barbarian, "Wild Heart", 3, "Rage of the Wilds", "Weather hits with less damage.", "IncomingDamageFactor", -10);
        Sub(Barbarian, "Wild Heart", 6, "Aspect of the Wilds", "Move faster and forage more on caravan routes.", "MoveSpeed", 12, "ForagedNutritionPerDay", 35);
        HoldSub(Barbarian, "Wild Heart", 10, "Nature Speaker", "Consult the surrounding wilderness.");
        Sub(Barbarian, "Wild Heart", 14, "Power of the Wilds", "Strike harder while taking less damage.", "MeleeDamageFactor", 25, "IncomingDamageFactor", -12);

        Sub(Barbarian, "World Tree", 3, "Vitality of the Tree", "Mend wounds faster and soften incoming hits.", "InjuryHealingFactor", 25, "IncomingDamageFactor", -5);
        Sub(Barbarian, "World Tree", 6, "Branches of the Tree", "Carry more and lose less time to stagger.", "CarryingCapacity", 30, "StaggerDurationFactor", -25);
        Sub(Barbarian, "World Tree", 10, "Battering Roots", "Drive greater force into melee strikes.", "MeleeDamageFactor", 22);
        Sub(Barbarian, "World Tree", 14, "Travel Along the Tree", "Travel faster and spring fewer traps.", "MoveSpeed", 25, "PawnTrapSpringChance", -25);

        Sub(Barbarian, "Zealot", 3, "Divine Fury", "Add force to every melee hit.", "MeleeDamageFactor", 15);
        Sub(Barbarian, "Zealot", 3, "Warrior of the Gods", "Recover from injuries faster.", "InjuryHealingFactor", 15);
        Sub(Barbarian, "Zealot", 6, "Fanatical Focus", "Recover rest faster and withstand more pain.", "RestRateMultiplier", 20, "PainShockThreshold", 12);
        Sub(Barbarian, "Zealot", 10, "Zealous Presence", "Make a stronger impression and follow up strikes sooner.", "SocialImpact", 35, "MeleeCooldownFactor", -12);
        Sub(Barbarian, "Zealot", 14, "Rage of the Gods", "Take less damage and land heavier blows.", "IncomingDamageFactor", -15, "MeleeDamageFactor", 22);


        Subclasses(Monk, "Warrior of Mercy", "Warrior of Shadow", "Warrior of the Elements", "Warrior of the Open Hand");
        Add(Monk, 1, "Martial Arts", "Strike faster and harder with any melee weapon.", "MeleeCooldownFactor", -8, "MeleeDamageFactor", 6);
        Add(Monk, 1, "Unarmored Defense", "Reduce damage in any outfit.", "IncomingDamageFactor", -5);
        Add(Monk, 2, "Unarmored Movement", "Move faster in any outfit.", "MoveSpeed", 10);
        Add(Monk, 2, "Uncanny Metabolism", "Recover rest and heal wounds faster.", "RestRateMultiplier", 15, "InjuryHealingFactor", 15);
        Add(Monk, 4, "Slow Fall", "Find footing sooner after a staggering hit.", "StaggerDurationFactor", -25);
        Add(Monk, 5, "Stunning Strike", "Drive harder blows into vulnerable spots.", "MeleeDamageFactor", 15);
        Add(Monk, 6, "Empowered Strikes", "Add force to each melee strike.", "MeleeDamageFactor", 12);
        Add(Monk, 7, "Evasion", "Spring fewer traps and take less damage.", "PawnTrapSpringChance", -25, "IncomingDamageFactor", -5);
        Add(Monk, 9, "Acrobatic Movement", "Cover difficult journeys faster.", "MoveSpeed", 12);
        Add(Monk, 10, "Heightened Focus", "Shorten the pause between melee attacks.", "MeleeCooldownFactor", -10);
        Add(Monk, 10, "Self-Restoration", "Heal wounds and gain immunity faster.", "InjuryHealingFactor", 30, "ImmunityGainSpeed", 25);
        Add(Monk, 13, "Deflect Energy", "Reduce damage from incoming hits.", "IncomingDamageFactor", -10);
        Add(Monk, 14, "Disciplined Survivor", "You gain proficiency in all saving throws, withstand pain and recover from staggers faster.", "PainShockThreshold", 15, "StaggerDurationFactor", -20);
        Add(Monk, 15, "Perfect Focus", "Follow up swings and acquire ranged targets faster.", "MeleeCooldownFactor", -10, "AimingDelayFactor", -12);
        Add(Monk, 18, "Superior Defense", "Turn aside a larger share of incoming damage.", "IncomingDamageFactor", -15);
        Add(Monk, 20, "Body and Mind", "Hit harder, move faster and learn faster.", "MeleeDamageFactor", 35, "MoveSpeed", 20, "GlobalLearningFactor", 50);

        Sub(Monk, "Warrior of Mercy", 3, "Hand of Healing", "Improve tend quality and operate faster.", "MedicalTendQuality", 12, "MedicalOperationSpeed", 20);
        Sub(Monk, "Warrior of Mercy", 3, "Hand of Harm", "Strike with greater force in melee.", "MeleeDamageFactor", 10);
        Sub(Monk, "Warrior of Mercy", 6, "Physician's Touch", "Improve surgical success and gain immunity faster.", "MedicalSurgerySuccessChance", 12, "ImmunityGainSpeed", 20);
        Sub(Monk, "Warrior of Mercy", 11, "Flurry of Healing and Harm", "Recover between strikes and perform operations faster.", "MeleeCooldownFactor", -12, "MedicalOperationSpeed", 30);
        Sub(Monk, "Warrior of Mercy", 17, "Hand of Ultimate Mercy", "Improve tending and surgery while healing personal injuries faster.", "MedicalTendQuality", 25, "MedicalSurgerySuccessChance", 20, "InjuryHealingFactor", 40);

        Sub(Monk, "Warrior of Shadow", 3, "Shadow Arts", "Stalk prey quietly and spring fewer traps.", "HuntingStealth", 25, "PawnTrapSpringChance", -15);
        Sub(Monk, "Warrior of Shadow", 6, "Shadow Step", "Move faster across the map.", "MoveSpeed", 14);
        Sub(Monk, "Warrior of Shadow", 11, "Improved Shadow Step", "Close distances and follow up blows faster.", "MoveSpeed", 10, "MeleeCooldownFactor", -10);
        Sub(Monk, "Warrior of Shadow", 17, "Cloak of Shadows", "Take less damage and hunt more quietly.", "IncomingDamageFactor", -16, "HuntingStealth", 45);

        Sub(Monk, "Warrior of the Elements", 3, "Elemental Attunement", "Channel more force through melee attacks.", "MeleeDamageFactor", 12);
        Sub(Monk, "Warrior of the Elements", 6, "Elemental Burst", "Shorten recovery between swings.", "MeleeCooldownFactor", -10);
        Sub(Monk, "Warrior of the Elements", 11, "Stride of the Elements", "Move faster and spring fewer traps.", "MoveSpeed", 20, "PawnTrapSpringChance", -20);
        Sub(Monk, "Warrior of the Elements", 17, "Elemental Epitome", "Hit harder and withstand incoming damage.", "MeleeDamageFactor", 30, "IncomingDamageFactor", -10);

        Sub(Monk, "Warrior of the Open Hand", 3, "Open Hand Technique", "Hit harder and recover balance sooner.", "MeleeDamageFactor", 10, "StaggerDurationFactor", -15);
        Sub(Monk, "Warrior of the Open Hand", 6, "Wholeness of Body", "Heal injuries and regain rest faster.", "InjuryHealingFactor", 35, "RestRateMultiplier", 15);
        Sub(Monk, "Warrior of the Open Hand", 11, "Fleet Step", "Move faster and recover sooner between attacks.", "MoveSpeed", 14, "MeleeCooldownFactor", -8);
        Sub(Monk, "Warrior of the Open Hand", 17, "Quivering Palm", "Deliver exceptionally heavy melee strikes.", "MeleeDamageFactor", 42);


        Subclasses(Rogue, "Thief", "Assassin", "Arcane Trickster", "Soulknife");
        Add(Rogue, 1, "Expertise", "Work faster at benches and hack systems sooner.", "GeneralLaborSpeed", 12, "HackingSpeed", 20);
        Add(Rogue, 1, "Thieves' Cant", "Make a stronger impression in conversation.", "SocialImpact", 12);
        Add(Rogue, 1, "Weapon Mastery", "Ready the next swing or aimed shot sooner.", "MeleeCooldownFactor", -5, "AimingDelayFactor", -5);
        Add(Rogue, 1, "Sneak Attack", "Exploit openings for greater average melee damage.", "MeleeDamageFactor", 10);
        Add(Rogue, 3, "Steady Aim", "Spend less time lining up shots.", "AimingDelayFactor", -12);
        Add(Rogue, 5, "Cunning Strike", "Strike harder in close combat.", "MeleeDamageFactor", 15);
        Add(Rogue, 5, "Uncanny Dodge", "Take less damage from incoming hits.", "IncomingDamageFactor", -10);
        Add(Rogue, 6, "Expanded Expertise", "Stalk prey quietly and spring fewer traps.", "HuntingStealth", 25, "PawnTrapSpringChance", -15);
        Add(Rogue, 7, "Evasion", "Reduce incoming damage and spring fewer traps.", "IncomingDamageFactor", -7, "PawnTrapSpringChance", -20);
        Add(Rogue, 7, "Reliable Talent", "Learn faster and finish general labor sooner.", "GeneralLaborSpeed", 20, "GlobalLearningFactor", 20);
        Add(Rogue, 11, "Improved Cunning Strike", "Hit harder and shorten the pause between bursts.", "MeleeDamageFactor", 18, "RangedCooldownFactor", -10);
        Add(Rogue, 14, "Devious Strikes", "Recover from swings and aim shots faster.", "MeleeCooldownFactor", -12, "AimingDelayFactor", -12);
        Add(Rogue, 15, "Slippery Mind", "You gain proficiency in Wisdom and Charisma saves, recover from staggers faster and withstand greater pain.", "StaggerDurationFactor", -25, "PainShockThreshold", 15);
        Add(Rogue, 18, "Elusive", "Move faster and take less damage.", "MoveSpeed", 15, "IncomingDamageFactor", -15);
        Add(Rogue, 20, "Stroke of Luck", "Strike harder and fire successive bursts sooner.", "MeleeDamageFactor", 35, "RangedCooldownFactor", -18);

        Sub(Rogue, "Thief", 3, "Fast Hands", "Finish bench work and hacking faster.", "GeneralLaborSpeed", 20, "HackingSpeed", 15);
        Sub(Rogue, "Thief", 3, "Second-Story Work", "Move faster across the map.", "MoveSpeed", 8);
        Sub(Rogue, "Thief", 9, "Supreme Sneak", "Hunt quietly and spring fewer traps.", "HuntingStealth", 35, "PawnTrapSpringChance", -25);
        Sub(Rogue, "Thief", 13, "Use Magic Device", "Hack systems and acquire skills faster.", "HackingSpeed", 40, "GlobalLearningFactor", 25);
        Sub(Rogue, "Thief", 17, "Thief's Reflexes", "Shorten recovery after melee attacks and bursts.", "MeleeCooldownFactor", -18, "RangedCooldownFactor", -18);

        Sub(Rogue, "Assassin", 3, "Assassinate", "Aim sooner and land heavier melee hits.", "AimingDelayFactor", -10, "MeleeDamageFactor", 12);
        Sub(Rogue, "Assassin", 9, "Infiltration Expertise", "Move faster and approach prey quietly.", "HuntingStealth", 35, "MoveSpeed", 10);
        Sub(Rogue, "Assassin", 13, "Envenom Weapons", "Increase melee damage through precise cuts.", "MeleeDamageFactor", 20);
        Sub(Rogue, "Assassin", 17, "Death Strike", "Strike much harder and acquire targets sooner.", "MeleeDamageFactor", 35, "AimingDelayFactor", -18);

        HoldSub(Rogue, "Arcane Trickster", 3, "Spellcasting", "Study arcane spells for stealth and deception.");
        HoldSub(Rogue, "Arcane Trickster", 3, "Mage Hand Legerdemain", "Manipulate objects with a magical hand.");
        HoldSub(Rogue, "Arcane Trickster", 9, "Magical Ambush", "Cast from hiding to hinder resistance.");
        HoldSub(Rogue, "Arcane Trickster", 13, "Versatile Trickster", "Distract an opponent with a magical hand.");
        HoldSub(Rogue, "Arcane Trickster", 17, "Spell Thief", "Intercept another caster's spell.");

        Sub(Rogue, "Soulknife", 3, "Psionic Power", "Learn faster and make a stronger social impression.", "GlobalLearningFactor", 15, "SocialImpact", 15);
        Sub(Rogue, "Soulknife", 3, "Psychic Blades", "Add force to melee strikes.", "MeleeDamageFactor", 12);
        Sub(Rogue, "Soulknife", 9, "Soul Blades", "Move faster and follow up swings sooner.", "MoveSpeed", 12, "MeleeCooldownFactor", -8);
        Sub(Rogue, "Soulknife", 13, "Psychic Veil", "Hunt quietly and take less damage.", "HuntingStealth", 35, "IncomingDamageFactor", -10);
        Sub(Rogue, "Soulknife", 17, "Rend Mind", "Hit harder and recover sooner from stagger.", "MeleeDamageFactor", 35, "StaggerDurationFactor", -25);


        Subclasses(Ranger, "Beast Master", "Fey Wanderer", "Gloom Stalker", "Hunter");
        Add(Ranger, 1, "Weapon Mastery", "Aim sooner and shorten melee recovery.", "AimingDelayFactor", -6, "MeleeCooldownFactor", -5);
        Add(Ranger, 2, "Deft Explorer", "Forage more on the road and spring fewer traps.", "ForagedNutritionPerDay", 25, "PawnTrapSpringChance", -12);
        Add(Ranger, 6, "Roving", "Cover more ground on foot.", "MoveSpeed", 15);
        Add(Ranger, 9, "Expertise", "Approach prey quietly and tame animals more readily.", "HuntingStealth", 30, "TameAnimalChance", 20);
        Add(Ranger, 10, "Tireless", "Regain rest faster and shorten staggers.", "RestRateMultiplier", 25, "StaggerDurationFactor", -20);
        Add(Ranger, 13, "Relentless Hunter", "Recover sooner after bursts and hit harder in melee.", "RangedCooldownFactor", -12, "MeleeDamageFactor", 15);
        Add(Ranger, 14, "Nature's Veil", "Hunt more quietly and take less damage.", "HuntingStealth", 35, "IncomingDamageFactor", -10);
        Add(Ranger, 17, "Precise Hunter", "Aim sooner and recover faster between swings.", "AimingDelayFactor", -18, "MeleeCooldownFactor", -12);
        Add(Ranger, 18, "Feral Senses", "Spring fewer traps and move faster.", "PawnTrapSpringChance", -30, "MoveSpeed", 12);
        Add(Ranger, 20, "Foe Slayer", "Strike harder and shorten recovery between bursts.", "MeleeDamageFactor", 38, "RangedCooldownFactor", -20);

        Sub(Ranger, "Beast Master", 3, "Primal Companion", "Improve the odds of taming and training animals.", "TameAnimalChance", 25, "TrainAnimalChance", 25);
        Sub(Ranger, "Beast Master", 7, "Exceptional Training", "Train animals more reliably and move faster.", "TrainAnimalChance", 30, "MoveSpeed", 10);
        Sub(Ranger, "Beast Master", 11, "Bestial Fury", "Hit harder and recover faster between bursts.", "MeleeDamageFactor", 20, "RangedCooldownFactor", -8);
        HoldSub(Ranger, "Beast Master", 15, "Share Spells", "Extend personal spells to a beast companion.");

        HoldSub(Ranger, "Fey Wanderer", 3, "Fey Wanderer Spells", "Learn magic of charm and travel.");
        Sub(Ranger, "Fey Wanderer", 3, "Dreadful Strikes", "Land heavier melee hits.", "MeleeDamageFactor", 12);
        Sub(Ranger, "Fey Wanderer", 3, "Otherworldly Glamour", "Make a stronger social impression.", "SocialImpact", 20);
        Sub(Ranger, "Fey Wanderer", 7, "Beguiling Twist", "Shorten staggers and soften incoming hits.", "StaggerDurationFactor", -20, "IncomingDamageFactor", -7);
        HoldSub(Ranger, "Fey Wanderer", 11, "Fey Reinforcements", "Summon a fey ally.");
        HoldSub(Ranger, "Fey Wanderer", 15, "Misty Wanderer", "Bring an ally along on a magical step.");

        HoldSub(Ranger, "Gloom Stalker", 3, "Gloom Stalker Spells", "Learn spells of concealment and fear.");
        Sub(Ranger, "Gloom Stalker", 3, "Dread Ambusher", "Move faster and line up shots sooner.", "AimingDelayFactor", -12, "MoveSpeed", 6);
        Sub(Ranger, "Gloom Stalker", 3, "Umbral Sight", "Approach prey more quietly.", "HuntingStealth", 20);
        Sub(Ranger, "Gloom Stalker", 7, "Iron Mind", "Tolerate more pain and recover balance sooner.", "PainShockThreshold", 15, "StaggerDurationFactor", -20);
        Sub(Ranger, "Gloom Stalker", 11, "Stalker's Flurry", "Recover sooner between bursts and swings.", "RangedCooldownFactor", -15, "MeleeCooldownFactor", -10);
        Sub(Ranger, "Gloom Stalker", 15, "Shadowy Dodge", "Take less damage and move faster.", "IncomingDamageFactor", -15, "MoveSpeed", 10);

        Sub(Ranger, "Hunter", 3, "Hunter's Lore", "Stalk prey more quietly.", "HuntingStealth", 20);
        Sub(Ranger, "Hunter", 3, "Hunter's Prey", "Strike harder and recover faster between bursts.", "MeleeDamageFactor", 10, "RangedCooldownFactor", -6);
        Sub(Ranger, "Hunter", 7, "Defensive Tactics", "Soften incoming hits.", "IncomingDamageFactor", -10);
        Sub(Ranger, "Hunter", 11, "Superior Hunter's Prey", "Increase melee damage and shorten burst recovery.", "MeleeDamageFactor", 18, "RangedCooldownFactor", -12);
        Sub(Ranger, "Hunter", 15, "Superior Hunter's Defense", "Take less damage and shorten staggers.", "IncomingDamageFactor", -14, "StaggerDurationFactor", -25);


        Subclasses(Paladin, "Oath of Devotion", "Oath of Glory", "Oath of the Ancients", "Oath of Vengeance");
        foreach (string oath in new[] { "Oath of Devotion", "Oath of Glory", "Oath of the Ancients", "Oath of Vengeance" })
            HoldSub(Paladin, oath, 3, "Oath Spells", "Prepare the spells of the chosen oath.");
        Add(Paladin, 1, "Weapon Mastery", "Put more weight behind each melee attack.", "MeleeDamageFactor", 8);
        Hold(Paladin, 2, "Paladin's Smite", "Channel divine magic through a melee hit.");
        Add(Paladin, 3, "Channel Divinity", "Build immunity faster and make a stronger impression.", "ImmunityGainSpeed", 15, "SocialImpact", 15);
        Hold(Paladin, 5, "Faithful Steed", "Summon a mount.");
        Add(Paladin, 6, "Aura of Protection", "Reduce the paladin's own incoming damage.", "IncomingDamageFactor", -10);
        Add(Paladin, 9, "Abjure Foes", "Regain balance sooner and hit harder.", "StaggerDurationFactor", -20, "MeleeDamageFactor", 10);
        Add(Paladin, 10, "Aura of Courage", "Raise the paladin's own pain tolerance.", "PainShockThreshold", 15);
        Add(Paladin, 11, "Radiant Strikes", "Add force to every melee strike.", "MeleeDamageFactor", 22);
        Add(Paladin, 14, "Restoring Touch", "Improve tend quality and perform operations faster.", "MedicalTendQuality", 18, "MedicalOperationSpeed", 25);
        Add(Paladin, 18, "Aura Expansion", "Further reduce personal damage taken and gain immunity faster.", "IncomingDamageFactor", -12, "ImmunityGainSpeed", 30);

        Sub(Paladin, "Oath of Devotion", 3, "Sacred Weapon", "Strike harder in melee.", "MeleeDamageFactor", 15);
        Sub(Paladin, "Oath of Devotion", 7, "Aura of Devotion", "Withstand more pain and recover balance faster.", "PainShockThreshold", 12, "StaggerDurationFactor", -15);
        HoldSub(Paladin, "Oath of Devotion", 15, "Smite of Protection", "Grant cover through a divine smite.");
        Sub(Paladin, "Oath of Devotion", 20, "Holy Nimbus", "Strike harder and heal injuries faster.", "MeleeDamageFactor", 35, "InjuryHealingFactor", 50);

        Sub(Paladin, "Oath of Glory", 3, "Peerless Athlete", "Move faster and carry more.", "MoveSpeed", 10, "CarryingCapacity", 25);
        Sub(Paladin, "Oath of Glory", 7, "Aura of Alacrity", "Increase the paladin's own movement speed.", "MoveSpeed", 12);
        Sub(Paladin, "Oath of Glory", 15, "Glorious Defense", "Take less damage and recover faster after swings.", "IncomingDamageFactor", -12, "MeleeCooldownFactor", -8);
        Sub(Paladin, "Oath of Glory", 20, "Living Legend", "Make a commanding impression and land heavier blows.", "SocialImpact", 60, "MeleeDamageFactor", 35);

        Sub(Paladin, "Oath of the Ancients", 3, "Nature's Wrath", "Hit harder and forage more on caravan routes.", "MeleeDamageFactor", 10, "ForagedNutritionPerDay", 25);
        Sub(Paladin, "Oath of the Ancients", 7, "Aura of Warding", "Reduce the paladin's own incoming damage.", "IncomingDamageFactor", -10);
        Sub(Paladin, "Oath of the Ancients", 15, "Undying Sentinel", "Mend injuries faster and withstand greater pain.", "InjuryHealingFactor", 50, "PainShockThreshold", 15);
        Sub(Paladin, "Oath of the Ancients", 20, "Elder Champion", "Swing sooner, gain immunity faster and hit harder.", "MeleeCooldownFactor", -18, "ImmunityGainSpeed", 40, "MeleeDamageFactor", 20);

        Sub(Paladin, "Oath of Vengeance", 3, "Vow of Enmity", "Deliver stronger blows in quicker succession.", "MeleeCooldownFactor", -10, "MeleeDamageFactor", 8);
        Sub(Paladin, "Oath of Vengeance", 7, "Relentless Avenger", "Close the distance faster.", "MoveSpeed", 14);
        Sub(Paladin, "Oath of Vengeance", 15, "Soul of Vengeance", "Increase the force of melee attacks.", "MeleeDamageFactor", 25);
        Sub(Paladin, "Oath of Vengeance", 20, "Avenging Angel", "Move faster, hit harder and take less damage.", "MoveSpeed", 20, "MeleeDamageFactor", 30, "IncomingDamageFactor", -10);
    }
}
