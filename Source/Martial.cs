using static RimDND.PathClass;

namespace RimDND;

public static partial class ClassCatalog
{
    static void MartialFeature(PathClass c,int rank,string name,string description,string sub="")=>
        features[c].Add(new Feature{Rank=rank,Name=name,Description=description,Subclass=sub});
    static void Martial()
    {
        Subclasses(Fighter, "Champion", "Battle Master", "Eldritch Knight", "Psi Warrior");
        MartialFeature(Fighter, 1, "Weapon Mastery", "Choose Slow, Topple, Push or Vex in the Martial tray. Any weapon can trigger your chosen effect once every 6 seconds. All classes share this mastery.");
        Add(Fighter, 2, "Tactical Mind", "Learn drills faster and put them to work on the production line.", "GlobalLearningFactor", 10, "GeneralLaborSpeed", 10);
        MartialFeature(Fighter, 5, "Tactical Shift", "Spend 1 Second Wind to move 50% faster and take 15% less attack damage for 3 seconds.");
        MartialFeature(Fighter, 9, "Indomitable", "Arm a retry of a failed save in Reactions. Gain a second use at rank 13 and a third at rank 17.");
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

        TypedSub(Fighter, "Eldritch Knight", 3, "Spellcasting", "Use Intelligence to cast Wizard spells up to rank 4.");
        Sub(Fighter, "Eldritch Knight", 3, "War Bond", "Hit harder and absorb lessons faster.", "MeleeDamageFactor", 10, "GlobalLearningFactor", 12);
        TypedSub(Fighter, "Eldritch Knight", 7, "War Magic", "Cast Fire Bolt manually during weapon recovery. Fire Bolt takes half the usual time when woven into recovery.");
        TypedSub(Fighter, "Eldritch Knight", 10, "Eldritch Strike", "Damage a foe with a weapon to raise the DC of your next spell save against it by 3 for 10 seconds. Only the latest foe is marked.");
        Sub(Fighter, "Eldritch Knight", 15, "Arcane Charge", "Cross ground faster with less time lost to stagger.", "MoveSpeed", 17, "StaggerDurationFactor", -20);
        TypedSub(Fighter, "Eldritch Knight", 18, "Improved War Magic", "Extend War Magic to Scorching Ray, including higher ranks.");

        Sub(Fighter, "Psi Warrior", 3, "Psionic Power", "Soften blows and haul heavier stacks.", "IncomingDamageFactor", -7, "CarryingCapacity", 15);
        Sub(Fighter, "Psi Warrior", 7, "Telekinetic Adept", "Move faster and add force to melee attacks.", "MoveSpeed", 12, "MeleeDamageFactor", 10);
        Sub(Fighter, "Psi Warrior", 10, "Guarded Mind", "Tolerate more pain and regain rest faster.", "PainShockThreshold", 15, "RestRateMultiplier", 20);
        Sub(Fighter, "Psi Warrior", 15, "Bulwark of Force", "Reduce damage reaching the body.", "IncomingDamageFactor", -14);
        TypedSub(Fighter, "Psi Warrior", 18, "Telekinetic Master", "Gain Mage Hand and lift up to 25 kg per cast.");


        Subclasses(Barbarian, "Berserker", "Wild Heart", "World Tree", "Zealot");
        MartialFeature(Barbarian, 1, "Unarmored Defense", "Without torso armor, resist 10% of attack damage plus 2.5 percentage points per combined Dexterity and Constitution modifier, up to 45%. Clothing, helmets and shield belts are allowed.");
        MartialFeature(Barbarian, 1, "Weapon Mastery", "Choose Slow, Topple, Push or Vex in the Martial tray. Any weapon can trigger your chosen effect once every 6 seconds. All classes share this mastery.");
        Add(Barbarian, 2, "Danger Sense", "While conscious and able to act, roll twice on Dexterity saves and keep the higher roll.", "PawnTrapSpringChance", -20, "StaggerDurationFactor", -10);
        MartialFeature(Barbarian, 2, "Reckless Attack", "While enabled, deal 35% more melee damage and take 20% more attack damage.");
        Add(Barbarian, 3, "Primal Knowledge", "Mine faster and forage more food on the road.", "MiningSpeed", 20, "ForagedNutritionPerDay", 25);
        Add(Barbarian, 5, "Fast Movement", "Cross open ground faster.", "MoveSpeed", 12);
        Add(Barbarian, 7, "Feral Instinct", "Shake off impacts sooner.", "StaggerDurationFactor", -20);
        MartialFeature(Barbarian, 7, "Instinctive Pounce", "When you enter Rage, move 75% faster for the first 3 seconds.");
        MartialFeature(Barbarian, 9, "Brutal Strike", "With Reckless Attack enabled, trade 20% accuracy for 12 extra melee damage and a choice of Hamstring or Forceful Blow every 6 seconds.");
        MartialFeature(Barbarian, 11, "Relentless Rage", "When downed during Rage, make a DC 10 Constitution save to heal fresh injuries equal to twice your Barbarian level. Each attempt raises the DC by 5 until rested after 6 hours.");
        MartialFeature(Barbarian, 13, "Improved Brutal Strike", "Choose Stagger to hinder the next save or Sunder to empower another attacker’s next hit.");
        MartialFeature(Barbarian, 15, "Persistent Rage", "Rage lasts 60 seconds without attacking. Enter combat after 15 seconds away with no Rage charges to recover all uses once every 24 colony hours.");
        MartialFeature(Barbarian, 17, "Crushing Strike", "Brutal Strike now adds 24 damage and can apply two different effects at once.");
        Add(Barbarian, 18, "Indomitable Might", "Your Strength save total cannot fall below your Strength score.", "CarryingCapacity", 50, "MiningSpeed", 45);
        MartialFeature(Barbarian, 20, "Primal Champion", "Increase Strength and Constitution by 4 each, to a maximum of 25.");

        MartialFeature(Barbarian, 3, "Frenzy", "While raging, add 3 plus one per three Barbarian ranks to a melee hit every 6 seconds.", "Berserker");
        MartialFeature(Barbarian, 6, "Mindless Rage", "While raging, gain +5 to Wisdom saves and reduce stagger duration by 80%.", "Berserker");
        MartialFeature(Barbarian, 10, "Retaliation", "When an adjacent foe wounds you, counter for 18 blunt damage. Once every 6 seconds.", "Berserker");
        MartialFeature(Barbarian, 14, "Intimidating Presence", "When you enter Rage, visible foes within 6 cells must make a Wisdom save or be stunned for 3 seconds.", "Berserker");

        Sub(Barbarian, "Wild Heart", 3, "Animal Speaker", "Your bond with animals improves taming and training.", "TameAnimalChance", 20, "TrainAnimalChance", 20);
        TypedSub(Barbarian, "Wild Heart", 3, "Rage of the Wilds", "Choose a spirit before entering Rage.");
        TypedSub(Barbarian, "Wild Heart", 6, "Aspect of the Wilds", "Choose a lasting gift of the wild.");
        MartialFeature(Barbarian, 10, "Nature Speaker", "When you enter Rage, each allied animal within 12 cells recovers up to 15 points of injury damage.", "Wild Heart");
        TypedSub(Barbarian, "Wild Heart", 14, "Power of the Wilds", "Choose a second spirit to empower your Rage.");

        MartialFeature(Barbarian, 3, "Vitality of the Tree", "Entering Rage creates a ward shared with adjacent allies. It absorbs 12 + twice your Barbarian level in damage until Rage ends.", "World Tree");
        MartialFeature(Barbarian, 6, "Branches of the Tree", "While raging, pull a visible foe within 10 cells to your side and stun it for 1.5 seconds. Strength negates. Recharges in 6 seconds.", "World Tree");
        MartialFeature(Barbarian, 10, "Battering Roots", "While raging, your melee hit can stun a foe for 2 seconds. Strength negates. Recharges in 6 seconds.", "World Tree");
        MartialFeature(Barbarian, 14, "Travel Along the Tree", "While raging, teleport to an open space you can see within 12 cells. Recharges in 6 seconds.", "World Tree");

        MartialFeature(Barbarian, 3, "Divine Fury", "While raging, deal 8 + half your Barbarian level in extra radiant damage on a melee hit every 6 seconds.", "Zealot");
        MartialFeature(Barbarian, 3, "Warrior of the Gods", "Heal up to 12 points of fresh injuries. You have four uses, five at Barbarian 6, six at 12 and seven at 17. Each returns after 24 hours.", "Zealot");
        MartialFeature(Barbarian, 6, "Fanatical Focus", "Once per Rage, automatically reroll a failed saving throw.", "Zealot");
        MartialFeature(Barbarian, 10, "Zealous Presence", "Inspire yourself and classed colonists within 8 cells for 12 seconds, improving accuracy and global work speed by 30%. Recharges in 24 hours.", "Zealot");
        MartialFeature(Barbarian, 14, "Rage of the Gods", "While raging, negate a hit of at least 20 damage. Recharges in 24 hours.", "Zealot");


        Subclasses(Monk, "Warrior of Mercy", "Warrior of Shadow", "Warrior of the Elements", "Warrior of the Open Hand");
        Add(Monk, 1, "Martial Arts", "Strike faster and harder with any melee weapon.", "MeleeCooldownFactor", -8, "MeleeDamageFactor", 6);
        Add(Monk, 1, "Unarmored Defense", "Reduce damage in any outfit.", "IncomingDamageFactor", -5);
        MartialFeature(Monk, 2, "Patient Defense", "Spend 1 Focus to take 35% less attack damage for 3 seconds.");
        MartialFeature(Monk, 2, "Step of the Wind", "Spend 1 Focus to move 75% faster for 3 seconds.");
        Add(Monk, 2, "Unarmored Movement", "Move faster in any outfit.", "MoveSpeed", 10);
        Add(Monk, 2, "Uncanny Metabolism", "Recover rest and heal wounds faster.", "RestRateMultiplier", 15, "InjuryHealingFactor", 15);
        Add(Monk, 4, "Slow Fall", "Find footing sooner after a staggering hit.", "StaggerDurationFactor", -25);
        TypedSub(Monk, "", 5, "Stunning Strike", "Arm a 6-second window. Spend 1 Focus on the next eligible melee hit to attempt a 2-second stun. A Constitution save negates it.");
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
        MartialFeature(Rogue, 1, "Weapon Mastery", "Choose Slow, Topple, Push or Vex in the Martial tray. Any weapon can trigger your chosen effect once every 6 seconds. All classes share this mastery.");
        MartialFeature(Rogue, 1, "Sneak Attack", "Every 6 seconds, add 3 plus half your Rogue rank rounded up to a melee or ranged weapon hit against a foe who has not attacked in 5 seconds or last attacked an ally.");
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

        MartialFeature(Rogue, 3, "Assassinate", "Sneak Attack deals 4 additional damage against a foe with no recent target.", "Assassin");
        Sub(Rogue, "Assassin", 9, "Infiltration Expertise", "Move faster and approach prey quietly.", "HuntingStealth", 35, "MoveSpeed", 10);
        Sub(Rogue, "Assassin", 13, "Envenom Weapons", "Increase melee damage through precise cuts.", "MeleeDamageFactor", 20);
        Sub(Rogue, "Assassin", 17, "Death Strike", "Strike much harder and acquire targets sooner.", "MeleeDamageFactor", 35, "AimingDelayFactor", -18);

        TypedSub(Rogue, "Arcane Trickster", 3, "Spellcasting", "Use Intelligence to cast Wizard spells up to rank 4, including Mage Hand.");
        TypedSub(Rogue, "Arcane Trickster", 3, "Mage Hand Legerdemain", "Mage Hand can carry up to 10 kg.");
        TypedSub(Rogue, "Arcane Trickster", 9, "Magical Ambush", "Your initial spell save DC increases by 2 against foes that have not attacked in the last 5 seconds.");
        TypedSub(Rogue, "Arcane Trickster", 13, "Versatile Trickster", "After retrieving an item with Mage Hand, gain +2 DC on your next initial spell save within 10 seconds.");
        TypedSub(Rogue, "Arcane Trickster", 17, "Spell Thief", "Once per day, automatically intercept a hostile rank 1–4 spell aimed at you. Spend your reaction and regain one spent slot of its rank if available.");

        Sub(Rogue, "Soulknife", 3, "Psionic Power", "Learn faster and make a stronger social impression.", "GlobalLearningFactor", 15, "SocialImpact", 15);
        Sub(Rogue, "Soulknife", 3, "Psychic Blades", "Add force to melee strikes.", "MeleeDamageFactor", 12);
        Sub(Rogue, "Soulknife", 9, "Soul Blades", "Move faster and follow up swings sooner.", "MoveSpeed", 12, "MeleeCooldownFactor", -8);
        Sub(Rogue, "Soulknife", 13, "Psychic Veil", "Hunt quietly and take less damage.", "HuntingStealth", 35, "IncomingDamageFactor", -10);
        Sub(Rogue, "Soulknife", 17, "Rend Mind", "Hit harder and recover sooner from stagger.", "MeleeDamageFactor", 35, "StaggerDurationFactor", -25);


        Subclasses(Ranger, "Beast Master", "Fey Wanderer", "Gloom Stalker", "Hunter");
        TypedSub(Ranger, "", 1, "Favored Enemy", "Hunter’s Mark deals 4 extra damage once per second for 60 seconds. Transfer it when prey falls. Gain 2 free uses every 24 hours, plus one at ranks 5, 9, 13 and 17. Further casts use a rank 1 slot.");
        MartialFeature(Ranger, 1, "Weapon Mastery", "Choose Slow, Topple, Push or Vex in the Martial tray. Any weapon can trigger your chosen effect once every 6 seconds. All classes share this mastery.");
        Add(Ranger, 2, "Deft Explorer", "Forage more on the road and spring fewer traps.", "ForagedNutritionPerDay", 25, "PawnTrapSpringChance", -12);
        Add(Ranger, 6, "Roving", "Cover more ground on foot.", "MoveSpeed", 15);
        Add(Ranger, 9, "Expertise", "Approach prey quietly and tame animals more readily.", "HuntingStealth", 30, "TameAnimalChance", 20);
        Add(Ranger, 10, "Tireless", "Regain rest faster and shorten staggers.", "RestRateMultiplier", 25, "StaggerDurationFactor", -20);
        TypedSub(Ranger, "", 13, "Relentless Hunter", "Damage can no longer break concentration on Hunter’s Mark.");
        Add(Ranger, 14, "Nature's Veil", "Hunt more quietly and take less damage.", "HuntingStealth", 35, "IncomingDamageFactor", -10);
        TypedSub(Ranger, "", 17, "Precise Hunter", "Hunter’s Mark now adds damage every half-second instead of every second.");
        Add(Ranger, 18, "Feral Senses", "Spring fewer traps and move faster.", "PawnTrapSpringChance", -30, "MoveSpeed", 12);
        TypedSub(Ranger, "", 20, "Foe Slayer", "Hunter’s Mark adds 6 damage per eligible hit instead of 4.");

        Sub(Ranger, "Beast Master", 3, "Primal Companion", "Improve the odds of taming and training animals.", "TameAnimalChance", 25, "TrainAnimalChance", 25);
        Sub(Ranger, "Beast Master", 7, "Exceptional Training", "Train animals more reliably and move faster.", "TrainAnimalChance", 30, "MoveSpeed", 10);
        Sub(Ranger, "Beast Master", 11, "Bestial Fury", "Hit harder and recover faster between bursts.", "MeleeDamageFactor", 20, "RangedCooldownFactor", -8);
        TypedSub(Ranger, "Beast Master", 15, "Share Spells", "Casting Cure Wounds on yourself also heals one wounded bonded animal within 12 cells.");

        TypedSub(Ranger, "Fey Wanderer", 3, "Fey Wanderer Spells", "Learn Misty Step at level 5, Summon Fey at 9 and Dimension Door at 13.");
        Sub(Ranger, "Fey Wanderer", 3, "Dreadful Strikes", "Land heavier melee hits.", "MeleeDamageFactor", 12);
        Sub(Ranger, "Fey Wanderer", 3, "Otherworldly Glamour", "Make a stronger social impression.", "SocialImpact", 20);
        Sub(Ranger, "Fey Wanderer", 7, "Beguiling Twist", "Shorten staggers and soften incoming hits.", "StaggerDurationFactor", -20, "IncomingDamageFactor", -7);
        TypedSub(Ranger, "Fey Wanderer", 11, "Fey Reinforcements", "Cast a prepared Summon Fey once every 24 colony hours without spending a slot.");
        TypedSub(Ranger, "Fey Wanderer", 15, "Misty Wanderer", "Misty Step can bring one adjacent ally, including a downed ally.");

        TypedSub(Ranger, "Gloom Stalker", 3, "Gloom Stalker Spells", "Learn Mirror Image at level 5 and Haste at 9.");
        Sub(Ranger, "Gloom Stalker", 3, "Dread Ambusher", "Move faster and line up shots sooner.", "AimingDelayFactor", -12, "MoveSpeed", 6);
        Sub(Ranger, "Gloom Stalker", 3, "Umbral Sight", "Approach prey more quietly.", "HuntingStealth", 20);
        Sub(Ranger, "Gloom Stalker", 7, "Iron Mind", "Tolerate more pain and recover balance sooner.", "PainShockThreshold", 15, "StaggerDurationFactor", -20);
        Sub(Ranger, "Gloom Stalker", 11, "Stalker's Flurry", "Recover sooner between bursts and swings.", "RangedCooldownFactor", -15, "MeleeCooldownFactor", -10);
        Sub(Ranger, "Gloom Stalker", 15, "Shadowy Dodge", "Take less damage and move faster.", "IncomingDamageFactor", -15, "MoveSpeed", 10);

        TypedSub(Ranger, "Hunter", 3, "Hunter's Lore", "Inspect the health and known resistances of visible marked prey in the Hunter’s Mark tooltip.");
        TypedSub(Ranger, "Hunter", 3, "Hunter's Prey", "Hunter’s Mark adds another 3 damage against wounded prey.");
        Sub(Ranger, "Hunter", 7, "Defensive Tactics", "Soften incoming hits.", "IncomingDamageFactor", -10);
        TypedSub(Ranger, "Hunter", 11, "Superior Hunter's Prey", "Increase the extra Hunter’s Prey damage against wounded prey from 3 to 6.");
        Sub(Ranger, "Hunter", 15, "Superior Hunter's Defense", "Take less damage and shorten staggers.", "IncomingDamageFactor", -14, "StaggerDurationFactor", -25);


        Subclasses(Paladin, "Oath of Devotion", "Oath of Glory", "Oath of the Ancients", "Oath of Vengeance");
        foreach (string oath in new[] { "Oath of Devotion", "Oath of Glory", "Oath of the Ancients", "Oath of Vengeance" })
            TypedSub(Paladin, oath, 3, "Oath Spells", "Your oath adds spells to the spellbook as your Paladin level rises.");
        MartialFeature(Paladin, 1, "Weapon Mastery", "Choose Slow, Topple, Push or Vex in the Martial tray. Any weapon can trigger your chosen effect once every 6 seconds. All classes share this mastery.");
        TypedSub(Paladin, "", 2, "Paladin's Smite", "Arm Smite for 30 seconds. Your next damaging melee weapon hit on a foe spends one rank 1 slot to deal 18 extra radiant damage.");
        Add(Paladin, 3, "Channel Divinity", "Build immunity faster and make a stronger impression.", "ImmunityGainSpeed", 15, "SocialImpact", 15);
        TypedSub(Paladin, "", 5, "Faithful Steed", "Call a spirit mount for 24 colony hours. Gain 35% movement speed and 50% carrying capacity. The mount travels as an effect on its rider.");
        TypedSub(Paladin, "", 6, "Aura of Protection", "While awake and ready, you and allies within 6 cells gain your Charisma modifier on saves (at least +1) and take 10% less attack damage. Only the strongest copy applies.");
        Add(Paladin, 9, "Abjure Foes", "Regain balance sooner and hit harder.", "StaggerDurationFactor", -20, "MeleeDamageFactor", 10);
        TypedSub(Paladin, "", 10, "Aura of Courage", "You and allies in your aura gain 15% pain shock tolerance.");
        MartialFeature(Paladin, 11, "Radiant Strikes", "While enabled, deal 8 extra radiant damage on damaging melee weapon hits without spending a spell slot.");
        Add(Paladin, 14, "Restoring Touch", "Improve tend quality and perform operations faster.", "MedicalTendQuality", 18, "MedicalOperationSpeed", 25);
        TypedSub(Paladin, "", 18, "Aura Expansion", "Extend the reach of your passive auras from 6 to 12 cells.");

        Sub(Paladin, "Oath of Devotion", 3, "Sacred Weapon", "Strike harder in melee.", "MeleeDamageFactor", 15);
        TypedSub(Paladin, "Oath of Devotion", 7, "Aura of Devotion", "You and allies in your aura recover from staggers 20% sooner and have a 20% lower mental break threshold.");
        TypedSub(Paladin, "Oath of Devotion", 15, "Smite of Protection", "Smite grants you and allies within 4 cells half damage from external attacks for 6 seconds.");
        TypedSub(Paladin, "Oath of Devotion", 20, "Holy Nimbus", "Once per day, deal 8 radiant damage each second to visible foes within 6 cells for 60 seconds.");

        Sub(Paladin, "Oath of Glory", 3, "Peerless Athlete", "Move faster and carry more.", "MoveSpeed", 10, "CarryingCapacity", 25);
        TypedSub(Paladin, "Oath of Glory", 7, "Aura of Alacrity", "You and allies in your aura move 12% faster.");
        Sub(Paladin, "Oath of Glory", 15, "Glorious Defense", "Take less damage and recover faster after swings.", "IncomingDamageFactor", -12, "MeleeCooldownFactor", -8);
        TypedSub(Paladin, "Oath of Glory", 20, "Living Legend", "Once per day for 60 seconds, gain +5 on saves, deal 60% more melee damage and reduce attack recovery time by 40%.");

        Sub(Paladin, "Oath of the Ancients", 3, "Nature's Wrath", "Hit harder and forage more on caravan routes.", "MeleeDamageFactor", 10, "ForagedNutritionPerDay", 25);
        TypedSub(Paladin, "Oath of the Ancients", 7, "Aura of Warding", "You and allies in your aura take half necrotic, psychic and radiant damage.");
        Sub(Paladin, "Oath of the Ancients", 15, "Undying Sentinel", "Mend injuries faster and withstand greater pain.", "InjuryHealingFactor", 50, "PainShockThreshold", 15);
        TypedSub(Paladin, "Oath of the Ancients", 20, "Elder Champion", "Once per day for 60 seconds, heal 4 injury points each second and reduce melee recovery time by 40%.");

        Sub(Paladin, "Oath of Vengeance", 3, "Vow of Enmity", "Deliver stronger blows in quicker succession.", "MeleeCooldownFactor", -10, "MeleeDamageFactor", 8);
        Sub(Paladin, "Oath of Vengeance", 7, "Relentless Avenger", "Close the distance faster.", "MoveSpeed", 14);
        Sub(Paladin, "Oath of Vengeance", 15, "Soul of Vengeance", "Increase the force of melee attacks.", "MeleeDamageFactor", 25);
        TypedSub(Paladin, "Oath of Vengeance", 20, "Avenging Angel", "Once per day for 60 seconds, move 80% faster, deal 50% more melee damage and take 35% less damage.");
    }
}
