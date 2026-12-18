using static RimDND.PathClass;

namespace RimDND;

public static partial class ClassCatalog
{
    static void Decisions()
    {
        // Legacy builds take the first option. Keep the former passive first when replacing one.
        Option("Quick Toss", "Recover from swings and acquire targets faster.", "MeleeCooldownFactor", -10, "AimingDelayFactor", -8);
        Option("Parry", "Absorb hits and regain your footing sooner.", "IncomingDamageFactor", -8, "StaggerDurationFactor", -15);
        Option("Precision Attack", "Take aim and recover between bursts faster.", "AimingDelayFactor", -12, "RangedCooldownFactor", -7);
        Option("Lunging Attack", "Close the gap and hit harder.", "MoveSpeed", 7, "MeleeDamageFactor", 12);
        Decision(Fighter, 3, "Battle Master", "Combat Superiority", "Maneuver", "Quick Toss", "Parry", "Precision Attack", "Lunging Attack");

        Option("Bear", "Take less damage from incoming attacks.", "IncomingDamageFactor", -10);
        Option("Eagle", "Cross ground quickly and shake off stagger.", "MoveSpeed", 13, "StaggerDurationFactor", -20);
        Option("Wolf", "Strike harder and follow up sooner.", "MeleeDamageFactor", 12, "MeleeCooldownFactor", -8);
        Decision(Barbarian, 3, "Wild Heart", "Rage of the Wilds", "Rage of the Wilds", "Bear", "Eagle", "Wolf");

        Option("Panther", "Move faster and forage more on the road.", "MoveSpeed", 12, "ForagedNutritionPerDay", 35);
        Option("Salmon", "Recover rest faster and tire more slowly.", "RestRateMultiplier", 25, "RestFallRateFactor", -15);
        Option("Owl", "Spot traps and line up shots sooner.", "PawnTrapSpringChance", -30, "AimingDelayFactor", -12);
        Decision(Barbarian, 6, "Wild Heart", "Aspect of the Wilds", "Aspect of the Wilds", "Panther", "Salmon", "Owl");

        Option("Lion", "Drive harder blows and take less damage.", "MeleeDamageFactor", 25, "IncomingDamageFactor", -12);
        Option("Falcon", "Move quickly and shorten both attack cooldowns.", "MoveSpeed", 18, "MeleeCooldownFactor", -12, "RangedCooldownFactor", -12);
        Option("Ram", "Carry heavy loads and keep fighting through pain and stagger.", "CarryingCapacity", 40, "PainShockThreshold", 20, "StaggerDurationFactor", -35);
        Decision(Barbarian, 14, "Wild Heart", "Power of the Wilds", "Power of the Wilds", "Lion", "Falcon", "Ram");

        Option("Archery", "Aim ranged weapons faster.", "AimingDelayFactor", -10);
        Option("Two-Weapon Fighting", "Follow up melee strikes faster with any weapon.", "MeleeCooldownFactor", -10);
        Option("Defense", "Take less damage in any outfit.", "IncomingDamageFactor", -5);
        Decision(Ranger, 2, "", "", "Fighting Style", "Archery", "Two-Weapon Fighting", "Defense");

        Option("Colossus Slayer", "Hit harder and shorten the pause between bursts.", "MeleeDamageFactor", 10, "RangedCooldownFactor", -6);
        Option("Horde Breaker", "Recover faster between swings and aim sooner.", "MeleeCooldownFactor", -10, "AimingDelayFactor", -10);
        Decision(Ranger, 3, "Hunter", "Hunter's Prey", "Hunter's Prey", "Colossus Slayer", "Horde Breaker");

        Option("Multiattack Defense", "Reduce incoming damage.", "IncomingDamageFactor", -10);
        Option("Escape the Horde", "Move faster and cut stagger time.", "MoveSpeed", 12, "StaggerDurationFactor", -25);
        Decision(Ranger, 7, "Hunter", "Defensive Tactics", "Defensive Tactics", "Multiattack Defense", "Escape the Horde");

        Option("Beast Lore", "Approach prey quietly and tame animals more easily.", "HuntingStealth", 30, "TameAnimalChance", 20);
        Option("Trailcraft", "Forage more and avoid more traps.", "ForagedNutritionPerDay", 40, "PawnTrapSpringChance", -25);
        Option("Woodcraft", "Harvest plants and build shelters faster.", "PlantWorkSpeed", 25, "ConstructionSpeed", 20);
        Decision(Ranger, 9, "", "Expertise", "Expertise", "Beast Lore", "Trailcraft", "Woodcraft");

        Option("Dueling", "Hit harder with any melee weapon.", "MeleeDamageFactor", 10);
        Option("Interception", "Resist stagger and tolerate more pain.", "StaggerDurationFactor", -20, "PainShockThreshold", 8);
        Decision(Paladin, 2, "", "", "Fighting Style", "Defense", "Dueling", "Interception");

        Option("Thaumaturge", "Improve treatment quality and social influence.", "MedicalTendQuality", 12, "SocialImpact", 10);
        Option("Protector", "Resist damage and deliver heavier melee blows.", "IncomingDamageFactor", -6, "MeleeDamageFactor", 10);
        Decision(Cleric, 1, "", "Divine Order", "Divine Order", "Thaumaturge", "Protector");

        Option("Magician", "Work plants faster and train animals more effectively.", "PlantWorkSpeed", 15, "TrainAnimalChance", 15);
        Option("Warden", "Carry heavier loads and resist incoming damage.", "CarryingCapacity", 15, "IncomingDamageFactor", -6);
        Decision(Druid, 1, "", "Primal Order", "Primal Order", "Magician", "Warden");

        Option("Oratory", "Negotiate more effectively and carry more weight in conversation.", "NegotiationAbility", 12, "SocialImpact", 12);
        Option("History", "Read and research faster.", "ReadingSpeed", 20, "ResearchSpeed", 12);
        Option("Animal Calls", "Tame and train animals more reliably.", "TameAnimalChance", 15, "TrainAnimalChance", 15);
        Decision(Bard, 2, "", "Expertise", "Expertise", "Oratory", "History", "Animal Calls");

        Option("Diplomatic Service", "Improve negotiation and arrest success.", "NegotiationAbility", 15, "ArrestSuccessChance", 20);
        Option("Field Medicine", "Improve tend quality and shorten operations.", "MedicalTendQuality", 15, "MedicalOperationSpeed", 25);
        Option("Apprenticeship", "Learn faster and finish general labor sooner.", "GlobalLearningFactor", 15, "GeneralLaborSpeed", 15);
        Decision(Bard, 9, "", "Expertise", "Expertise", "Diplomatic Service", "Field Medicine", "Apprenticeship");

        Option("Tinkering", "Complete general labor and hack systems faster.", "GeneralLaborSpeed", 12, "HackingSpeed", 20);
        Option("Stealth", "Stalk prey quietly and leave less dirt.", "HuntingStealth", 25, "FilthRate", -25);
        Option("Deception", "Negotiate more effectively and influence others.", "NegotiationAbility", 12, "SocialImpact", 12);
        Decision(Rogue, 1, "", "Expertise", "Expertise", "Tinkering", "Stealth", "Deception");

        Option("Infiltration", "Approach prey quietly and avoid more traps.", "HuntingStealth", 25, "PawnTrapSpringChance", -15);
        Option("Precise Hands", "Finish surgery and synthesize drugs faster.", "MedicalOperationSpeed", 25, "DrugSynthesisSpeed", 25);
        Option("Interrogation", "Improve arrest success and social impact.", "ArrestSuccessChance", 25, "SocialImpact", 15);
        Decision(Rogue, 6, "", "Expanded Expertise", "Expanded Expertise", "Infiltration", "Precise Hands", "Interrogation");

        Option("Pact of the Tome", "Read faster and exert more social influence.", "ReadingSpeed", 15, "SocialImpact", 10);
        Option("Pact of the Blade", "Deliver heavier melee hits and recover sooner.", "MeleeDamageFactor", 10, "MeleeCooldownFactor", -5);
        Option("Pact of the Chain", "Improve animal training and bonding.", "TrainAnimalChance", 15, "BondAnimalChanceFactor", 25);
        Decision(Warlock, 1, "", "Eldritch Invocations", "Pact Boon", "Pact of the Tome", "Pact of the Blade", "Pact of the Chain");

        Option("Devil's Sight", "Avoid traps and approach prey quietly.", "HuntingStealth", 15, "PawnTrapSpringChance", -10);
        Option("Eldritch Mind", "Lower the mental break threshold and learn faster.", "MentalBreakThreshold", -10, "GlobalLearningFactor", 8);
        Option("Fiendish Vigor", "Tolerate more pain and heal wounds faster.", "PainShockThreshold", 8, "InjuryHealingFactor", 15);
        Decision(Warlock, 2, "", "Field Invocations", "Field Invocations", "Devil's Sight", "Eldritch Mind", "Fiendish Vigor");

        Option("Eldritch Might", "Carry heavier loads and strike harder.", "CarryingCapacity", 15, "MeleeDamageFactor", 12);
        Option("Otherworldly Leap", "Move faster and shake off stagger.", "MoveSpeed", 10, "StaggerDurationFactor", -20);
        Option("Gaze of Two Minds", "Aim sooner and recover faster between bursts.", "AimingDelayFactor", -10, "RangedCooldownFactor", -8);
        Decision(Warlock, 5, "", "Further Invocations", "Further Invocations", "Eldritch Might", "Otherworldly Leap", "Gaze of Two Minds");

        Option("Lessons of the First Ones", "Learn skills faster.", "GlobalLearningFactor", 12);
        Option("Anatomical Insight", "Improve the quality of care and surgery success.", "MedicalTendQuality", 12, "MedicalSurgerySuccessChance", 6);
        Decision(Warlock, 7, "", "Eldritch Insight", "Eldritch Insight", "Lessons of the First Ones", "Anatomical Insight");

        Option("Patron's Counsel", "Research faster and negotiate more effectively.", "ResearchSpeed", 18, "NegotiationAbility", 15);
        Option("Witch Sight", "Avoid traps and acquire targets sooner.", "PawnTrapSpringChance", -30, "AimingDelayFactor", -15);
        Option("Ancient Secrets", "Hack machines and synthesize drugs faster.", "HackingSpeed", 30, "DrugSynthesisSpeed", 25);
        Decision(Warlock, 9, "", "Invocations of Insight", "Invocations of Insight", "Patron's Counsel", "Witch Sight", "Ancient Secrets");

        Option("Unceasing Assault", "Shorten melee and ranged cooldowns.", "MeleeCooldownFactor", -10, "RangedCooldownFactor", -10);
        Option("Lifedrinker", "Strike harder and recover from injuries sooner.", "MeleeDamageFactor", 18, "InjuryHealingFactor", 25);
        Decision(Warlock, 12, "", "Deepened Invocations", "Deepened Invocations", "Unceasing Assault", "Lifedrinker");

        Option("Eldritch Armor", "Take less damage and tire more slowly.", "IncomingDamageFactor", -10, "RestFallRateFactor", -12);
        Option("Deathless Flesh", "Gain immunity and heal wounds faster.", "ImmunityGainSpeed", 30, "InjuryHealingFactor", 35);
        Decision(Warlock, 15, "", "Protective Invocations", "Protective Invocations", "Eldritch Armor", "Deathless Flesh");

        Option("Unyielding Will", "Tolerate more pain and recover quickly from stagger.", "PainShockThreshold", 18, "StaggerDurationFactor", -30);
        Option("Devouring Blade", "Increase melee damage and shorten melee cooldown.", "MeleeDamageFactor", 22, "MeleeCooldownFactor", -14);
        Option("Eternal Vigil", "Recover rest faster and lower the mental break threshold.", "RestRateMultiplier", 35, "MentalBreakThreshold", -18);
        Decision(Warlock, 18, "", "Final Invocation", "Final Invocation", "Unyielding Will", "Devouring Blade", "Eternal Vigil");
    }
}
