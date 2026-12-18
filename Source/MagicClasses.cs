using static RimDND.PathClass;

namespace RimDND;

public static partial class ClassCatalog
{
    static void MagicClasses()
    {
        Subclasses(Wizard, "Abjuration", "Divination", "Evocation", "Illusion");
        Add(Wizard, 1, "Ritual Adept", "Unseen Servant hauls and cleans indefinitely. Cast rituals without a spell slot.");
        features[Wizard][^1].Reserved=false;
        Add(Wizard, 2, "Scholar", "Extract more research from each session.", "ResearchSpeed", 15);
        Hold(Wizard, 5, "Memorize Spell", "Change a prepared spell after study.");
        Hold(Wizard, 18, "Spell Mastery", "Cast selected low-level spells without spending slots.");
        Hold(Wizard, 20, "Signature Spells", "Keep two chosen spells ready for free casts.");

        HoldSub(Wizard, "Abjuration", 3, "Abjuration Savant", "Add spells of this school to the spellbook.");
        Sub(Wizard, "Abjuration", 3, "Arcane Ward", "Reduce incoming damage.", "IncomingDamageFactor", -10);
        Sub(Wizard, "Abjuration", 6, "Projected Ward", "Steady the hands during treatment and surgery.", "MedicalTendQuality", 15, "MedicalSurgerySuccessChance", 8);
        HoldSub(Wizard, "Abjuration", 10, "Spell Breaker", "Enhance countering and dispelling magic.");
        Sub(Wizard, "Abjuration", 14, "Spell Resistance", "Further reduce damage and improve immunity gain.", "IncomingDamageFactor", -15, "ImmunityGainSpeed", 25);

        HoldSub(Wizard, "Divination", 3, "Divination Savant", "Add spells of this school to the spellbook.");
        Sub(Wizard, "Divination", 3, "Portent", "Anticipate traps and line up shots faster.", "PawnTrapSpringChance", -25, "AimingDelayFactor", -10);
        HoldSub(Wizard, "Divination", 6, "Expert Divination", "Recover spell slots through divination.");
        Sub(Wizard, "Divination", 10, "Third Eye", "Spot safe paths and stalk prey more quietly.", "PawnTrapSpringChance", -30, "HuntingStealth", 25);
        Sub(Wizard, "Divination", 14, "Greater Portent", "Anticipate blows and recover faster between shots.", "IncomingDamageFactor", -12, "RangedCooldownFactor", -15);

        HoldSub(Wizard, "Evocation", 3, "Evocation Savant", "Add spells of this school to the spellbook.");
        HoldSub(Wizard, "Evocation", 3, "Potent Cantrip", "Deal partial damage with unsuccessful cantrips.");
        HoldSub(Wizard, "Evocation", 6, "Sculpt Spells", "Shield allies caught inside evocations.");
        HoldSub(Wizard, "Evocation", 10, "Empowered Evocation", "Increase damage from evocation spells.");
        HoldSub(Wizard, "Evocation", 14, "Overchannel", "Maximize spell damage at personal risk.");

        HoldSub(Wizard, "Illusion", 3, "Illusion Savant", "Add spells of this school to the spellbook.");
        HoldSub(Wizard, "Illusion", 3, "Improved Illusions", "Extend illusion casting range.");
        HoldSub(Wizard, "Illusion", 6, "Phantasmal Creatures", "Summon creatures made of illusion.");
        Sub(Wizard, "Illusion", 10, "Illusory Double", "Reduce incoming damage and stagger duration.", "IncomingDamageFactor", -12, "StaggerDurationFactor", -20);
        HoldSub(Wizard, "Illusion", 14, "Illusory Reality", "Give objects in illusions temporary substance.");

        Subclasses(Warlock, "Archfey", "Celestial", "Fiend", "Great Old One");
        Add(Warlock, 1, "Eldritch Invocations", "Read faster and exert more social influence.", "ReadingSpeed", 15, "SocialImpact", 10);
        Add(Warlock, 2, "Field Invocations", "Stalk prey more quietly and spring fewer traps.", "HuntingStealth", 15, "PawnTrapSpringChance", -10);
        Hold(Warlock, 2, "Magical Cunning", "Recover spent Pact Magic slots through a short ritual.");
        Add(Warlock, 5, "Further Invocations", "Carry heavier loads and strike harder.", "CarryingCapacity", 15, "MeleeDamageFactor", 12);
        Add(Warlock, 7, "Eldritch Insight", "Learn faster from experience.", "GlobalLearningFactor", 12);
        Add(Warlock, 9, "Invocations of Insight", "Gain insight at the bench and bargaining table.", "ResearchSpeed", 18, "NegotiationAbility", 15);
        Hold(Warlock, 9, "Contact Patron", "Use divination magic to consult the patron directly.");
        Hold(Warlock, 11, "Mystic Arcanum VI", "Gain a sixth-circle spell.");
        Add(Warlock, 12, "Deepened Invocations", "Recover faster between attacks.", "MeleeCooldownFactor", -10, "RangedCooldownFactor", -10);
        Hold(Warlock, 13, "Mystic Arcanum VII", "Gain a seventh-circle spell.");
        Hold(Warlock, 15, "Mystic Arcanum VIII", "Gain an eighth-circle spell.");
        Add(Warlock, 15, "Protective Invocations", "Resist physical harm and fatigue.", "IncomingDamageFactor", -10, "RestFallRateFactor", -12);
        Hold(Warlock, 17, "Mystic Arcanum IX", "Gain a ninth-circle spell.");
        Add(Warlock, 18, "Final Invocation", "Shrug off pain and recover quickly from stagger.", "PainShockThreshold", 18, "StaggerDurationFactor", -30);
        Hold(Warlock, 20, "Eldritch Master", "Restore more pact slots with Magical Cunning.");

        HoldSub(Warlock, "Archfey", 3, "Archfey Spells", "Unlock the Archfey spell list.");
        HoldSub(Warlock, "Archfey", 3, "Steps of the Fey", "Add effects to short-range teleportation magic.");
        HoldSub(Warlock, "Archfey", 6, "Misty Escape", "Use teleportation magic in response to damage.");
        Sub(Warlock, "Archfey", 10, "Beguiling Defenses", "Lower the break threshold and improve negotiation.", "MentalBreakThreshold", -15, "NegotiationAbility", 20);
        HoldSub(Warlock, "Archfey", 14, "Bewitching Magic", "Follow enchantment or illusion magic with a teleport.");

        HoldSub(Warlock, "Celestial", 3, "Celestial Spells", "Unlock the Celestial spell list.");
        Sub(Warlock, "Celestial", 6, "Radiant Soul", "Build immunity faster and hit harder in melee.", "ImmunityGainSpeed", 18, "MeleeDamageFactor", 12);
        Sub(Warlock, "Celestial", 10, "Celestial Resilience", "Heal injuries faster and withstand more pain.", "InjuryHealingFactor", 30, "PainShockThreshold", 12);
        Sub(Warlock, "Celestial", 14, "Searing Vengeance", "Reduce incoming damage and shorten melee cooldown.", "IncomingDamageFactor", -12, "MeleeCooldownFactor", -15);

        HoldSub(Warlock, "Fiend", 3, "Fiend Spells", "Unlock the Fiend spell list.");
        Sub(Warlock, "Fiend", 3, "Dark One's Blessing", "Raise the pain shock threshold and accelerate healing.", "PainShockThreshold", 10, "InjuryHealingFactor", 15);
        Sub(Warlock, "Fiend", 6, "Dark One's Own Luck", "Spring fewer traps and resist stagger.", "PawnTrapSpringChance", -30, "StaggerDurationFactor", -20);
        Sub(Warlock, "Fiend", 10, "Fiendish Resilience", "Reduce incoming damage.", "IncomingDamageFactor", -14);
        Sub(Warlock, "Fiend", 14, "Hurl Through Hell", "Increase melee damage and shorten aim time.", "MeleeDamageFactor", 30, "AimingDelayFactor", -18);

        HoldSub(Warlock, "Great Old One", 3, "Great Old One Spells", "Unlock the Great Old One spell list.");
        Sub(Warlock, "Great Old One", 3, "Awakened Mind", "Strengthen social impact and learning.", "SocialImpact", 15, "GlobalLearningFactor", 10);
        HoldSub(Warlock, "Great Old One", 3, "Psychic Spells", "Alter the damage and components of pact spells.");
        Sub(Warlock, "Great Old One", 6, "Clairvoyant Combatant", "Aim faster and take less damage.", "AimingDelayFactor", -15, "IncomingDamageFactor", -6);
        Sub(Warlock, "Great Old One", 10, "Thought Shield", "Lower the break threshold and tolerate more pain.", "MentalBreakThreshold", -22, "PainShockThreshold", 10);
        HoldSub(Warlock, "Great Old One", 10, "Eldritch Hex", "Weaken a hexed target's resistance to magic.");
        HoldSub(Warlock, "Great Old One", 14, "Create Thrall", "Strengthen a summoned aberration against a hexed foe.");

        Subclasses(Sorcerer, "Aberrant", "Clockwork", "Draconic", "Wild Magic");
        Hold(Sorcerer, 1, "Innate Sorcery", "Improve sorcerer spell attacks and make spells harder to resist.");
        Hold(Sorcerer, 2, "Font of Magic", "Exchange sorcery points and spell slots.");
        Hold(Sorcerer, 2, "Metamagic", "Modify spells with sorcery points.");
        Hold(Sorcerer, 5, "Sorcerous Restoration", "Regain sorcery points on a short rest.");
        Hold(Sorcerer, 7, "Sorcery Incarnate", "Combine multiple Metamagic options.");
        Hold(Sorcerer, 10, "Additional Metamagic", "Learn two more ways to modify spells.");
        Hold(Sorcerer, 17, "Additional Metamagic", "Expand the available Metamagic options.");
        Hold(Sorcerer, 20, "Arcane Apotheosis", "Waive a Metamagic cost during Innate Sorcery.");

        HoldSub(Sorcerer, "Aberrant", 3, "Aberrant Spells", "Unlock the Aberrant spell list.");
        Sub(Sorcerer, "Aberrant", 3, "Telepathic Speech", "Strengthen negotiation and social impact.", "NegotiationAbility", 15, "SocialImpact", 12);
        HoldSub(Sorcerer, "Aberrant", 6, "Psionic Sorcery", "Use sorcery points to cast psionic spells directly.");
        Sub(Sorcerer, "Aberrant", 6, "Psychic Defenses", "Lower the break threshold and raise pain tolerance.", "MentalBreakThreshold", -18, "PainShockThreshold", 10);
        Sub(Sorcerer, "Aberrant", 14, "Revelation in Flesh", "Move faster and heal injuries more quickly.", "MoveSpeed", 15, "InjuryHealingFactor", 30);
        Sub(Sorcerer, "Aberrant", 18, "Warping Implosion", "Reduce damage and stagger duration.", "IncomingDamageFactor", -16, "StaggerDurationFactor", -35);

        HoldSub(Sorcerer, "Clockwork", 3, "Clockwork Spells", "Unlock the Clockwork spell list.");
        Sub(Sorcerer, "Clockwork", 3, "Restore Balance", "Reduce food poisoning from cooking and improve surgical success.", "FoodPoisonChance", -20, "MedicalSurgerySuccessChance", 8);
        Sub(Sorcerer, "Clockwork", 6, "Bastion of Law", "Reduce incoming damage.", "IncomingDamageFactor", -10);
        Sub(Sorcerer, "Clockwork", 14, "Trance of Order", "Accelerate general labor and construction.", "GeneralLaborSpeed", 25, "ConstructionSpeed", 30);
        Sub(Sorcerer, "Clockwork", 18, "Clockwork Cavalcade", "Increase global work speed and shorten ranged cooldown.", "WorkSpeedGlobal", 18, "RangedCooldownFactor", -15);

        HoldSub(Sorcerer, "Draconic", 3, "Draconic Spells", "Unlock the Draconic spell list.");
        Sub(Sorcerer, "Draconic", 6, "Elemental Affinity", "Increase melee damage and mining speed.", "MeleeDamageFactor", 18, "MiningSpeed", 20);
        Sub(Sorcerer, "Draconic", 14, "Dragon Wings", "Move faster and avoid traps more often.", "MoveSpeed", 18, "PawnTrapSpringChance", -25);
        HoldSub(Sorcerer, "Draconic", 18, "Dragon Companion", "Enhance a summoned dragon.");

        Sub(Sorcerer, "Wild Magic", 3, "Tides of Chaos", "Aim faster and recover from stumbles sooner.", "AimingDelayFactor", -12, "StaggerDurationFactor", -12);
        HoldSub(Sorcerer, "Wild Magic", 3, "Wild Magic Surge", "Trigger unpredictable magic after spellcasting.");
        Sub(Sorcerer, "Wild Magic", 6, "Bend Luck", "Spring fewer traps and improve surgery success.", "PawnTrapSpringChance", -25, "MedicalSurgerySuccessChance", 10);
        HoldSub(Sorcerer, "Wild Magic", 14, "Controlled Chaos", "Choose between two surge outcomes.");
        HoldSub(Sorcerer, "Wild Magic", 18, "Tamed Surge", "Select a surge outcome directly.");

        Subclasses(Bard, "Dance", "Glamour", "Lore", "Valor");
        Add(Bard, 2, "Expertise", "Increase negotiation and social impact.", "NegotiationAbility", 12, "SocialImpact", 12);
        Add(Bard, 2, "Jack of All Trades", "Work faster across tasks.", "WorkSpeedGlobal", 5);
        Add(Bard, 5, "Font of Inspiration", "Regain rest faster.", "RestRateMultiplier", 20);
        Add(Bard, 7, "Countercharm", "Lower the mental break threshold.", "MentalBreakThreshold", -15);
        Add(Bard, 9, "Expertise", "Improve negotiation and arrest success.", "NegotiationAbility", 15, "ArrestSuccessChance", 20);
        Hold(Bard, 10, "Magical Secrets", "Learn magic from other classes.");
        Add(Bard, 18, "Superior Inspiration", "Learn faster and recover rest faster.", "GlobalLearningFactor", 20, "RestRateMultiplier", 20);
        Hold(Bard, 20, "Words of Creation", "Extend the reach of life and death magic.");

        Sub(Bard, "Dance", 3, "Dazzling Footwork", "Move faster and shorten melee cooldown.", "MoveSpeed", 10, "MeleeCooldownFactor", -8);
        Sub(Bard, "Dance", 6, "Inspiring Movement", "Shorten stagger and spring fewer traps.", "StaggerDurationFactor", -25, "PawnTrapSpringChance", -20);
        Sub(Bard, "Dance", 6, "Tandem Footwork", "Set the tempo by taking aim sooner.", "AimingDelayFactor", -12);
        Sub(Bard, "Dance", 14, "Leading Evasion", "Move faster and take less damage.", "MoveSpeed", 12, "IncomingDamageFactor", -15);

        HoldSub(Bard, "Glamour", 3, "Beguiling Magic", "Follow illusion or enchantment magic with a charm or scare.");
        Sub(Bard, "Glamour", 3, "Mantle of Inspiration", "Move faster and withstand more pain.", "MoveSpeed", 8, "PainShockThreshold", 10);
        HoldSub(Bard, "Glamour", 6, "Mantle of Majesty", "Issue repeated magical commands.");
        Sub(Bard, "Glamour", 14, "Unbreakable Majesty", "Reduce damage and lower the break threshold.", "IncomingDamageFactor", -15, "MentalBreakThreshold", -20);

        Sub(Bard, "Lore", 3, "Cutting Words", "Improve negotiation and reduce incoming damage.", "NegotiationAbility", 12, "IncomingDamageFactor", -6);
        Sub(Bard, "Lore", 3, "Bonus Proficiencies", "Learn new skills and read books faster.", "GlobalLearningFactor", 12, "ReadingSpeed", 15);
        HoldSub(Bard, "Lore", 6, "Magical Discoveries", "Choose spells from other traditions.");
        Sub(Bard, "Lore", 14, "Peerless Skill", "Work and learn faster.", "WorkSpeedGlobal", 15, "GlobalLearningFactor", 25);

        Sub(Bard, "Valor", 3, "Martial Training", "Increase melee damage and shorten aim time.", "MeleeDamageFactor", 12, "AimingDelayFactor", -10);
        HoldSub(Bard, "Valor", 14, "Battle Magic", "Follow spellcasting with a weapon attack.");

        Subclasses(Cleric, "Life", "Light", "Trickery", "War");
        Add(Cleric, 1, "Divine Order", "Improve tend quality and social impact.", "MedicalTendQuality", 12, "SocialImpact", 10);
        Add(Cleric, 5, "Sear Undead", "Strike harder in melee.", "MeleeDamageFactor", 15);
        Add(Cleric, 7, "Blessed Strikes", "Shorten melee cooldown and aim time.", "MeleeCooldownFactor", -10, "AimingDelayFactor", -8);
        Hold(Cleric, 10, "Divine Intervention", "Invoke a cleric spell through divine aid.");
        Add(Cleric, 14, "Improved Blessed Strikes", "Increase melee damage and shorten ranged cooldown.", "MeleeDamageFactor", 18, "RangedCooldownFactor", -12);
        Hold(Cleric, 20, "Greater Divine Intervention", "Extend divine aid to wish magic.");

        Sub(Cleric, "Life", 3, "Prayer of Healing", "A group prayer for wounded allies. Learn in Spellbook.");
        features[Cleric][^1].Reserved=false;
        Sub(Cleric, "Life", 3, "Disciple of Life", "Improve tend quality and surgery success.", "MedicalTendQuality", 15, "MedicalSurgerySuccessChance", 8);
        Sub(Cleric, "Life", 6, "Blessed Healer", "Heal injuries and regain rest faster.", "InjuryHealingFactor", 25, "RestRateMultiplier", 15);
        Sub(Cleric, "Life", 17, "Supreme Healing", "Operate faster and further improve tending and surgery success.", "MedicalOperationSpeed", 40, "MedicalTendQuality", 25, "MedicalSurgerySuccessChance", 15);

        Sub(Cleric, "Light", 3, "Scorching Light", "Sear a tightly packed group of attackers. Learn in Spellbook.");
        features[Cleric][^1].Reserved=false;
        Sub(Cleric, "Light", 3, "Warding Flare", "Reduce incoming damage.", "IncomingDamageFactor", -9);
        Sub(Cleric, "Light", 3, "Radiance of the Dawn", "Line up shots more quickly.", "AimingDelayFactor", -10);
        Sub(Cleric, "Light", 6, "Improved Warding Flare", "Shorten aim time and stagger.", "AimingDelayFactor", -15, "StaggerDurationFactor", -20);
        Sub(Cleric, "Light", 17, "Corona of Light", "Further reduce damage and shorten ranged cooldown.", "IncomingDamageFactor", -14, "RangedCooldownFactor", -20);

        Sub(Cleric, "Trickery", 3, "Mirror Image", "Three illusory doubles intercept incoming attacks. Learn in Spellbook.");
        features[Cleric][^1].Reserved=false;
        Sub(Cleric, "Trickery", 3, "Blessing of the Trickster", "Stalk prey quietly and spring fewer traps.", "HuntingStealth", 20, "PawnTrapSpringChance", -20);
        Sub(Cleric, "Trickery", 3, "Invoke Duplicity", "Mislead attackers to reduce incoming damage.", "IncomingDamageFactor", -8);
        Sub(Cleric, "Trickery", 6, "Trickster's Transposition", "Move faster and leave less dirt.", "MoveSpeed", 12, "FilthRate", -25);
        Sub(Cleric, "Trickery", 17, "Perfected Duplicity", "Take less damage and negotiate better.", "IncomingDamageFactor", -16, "NegotiationAbility", 30);

        Sub(Cleric, "War", 3, "Spiritual Weapon", "A spectral weapon fights alongside you. Learn in Spellbook.");
        features[Cleric][^1].Reserved=false;
        Sub(Cleric, "War", 3, "War Priest", "Make an extra melee strike in reach. Wisdom modifier uses per short rest, minimum one.");
        features[Cleric][^1].Reserved=false;
        Sub(Cleric, "War", 3, "Guided Strike", "Spend Channel Divinity for a 10-second aura. Allies in sight within 9 cells gain +4 melee and shooting ratings.");
        features[Cleric][^1].Reserved=false;
        HoldSub(Cleric, "War", 6, "War God's Blessing", "Use Channel Divinity to cast a protective or offensive spell.");
        Sub(Cleric, "War", 17, "Avatar of Battle", "Reduce damage and raise pain tolerance.", "IncomingDamageFactor", -20, "PainShockThreshold", 15);

        Subclasses(Druid, "Land", "Moon", "Sea", "Stars");
        Add(Druid, 1, "Druidic", "Improve taming and the chance of bonding with animals.", "TameAnimalChance", 12, "BondAnimalChanceFactor", 20);
        Add(Druid, 1, "Primal Order", "Work plants and train animals more effectively.", "PlantWorkSpeed", 15, "TrainAnimalChance", 15);
        Hold(Druid, 2, "Wild Companion", "Summon a familiar using druid magic.");
        Hold(Druid, 5, "Wild Resurgence", "Exchange spell slots and Wild Shape uses.");
        Add(Druid, 7, "Elemental Fury", "Strike harder and shorten aim time.", "MeleeDamageFactor", 14, "AimingDelayFactor", -8);
        Add(Druid, 15, "Improved Elemental Fury", "Shorten both attack cooldowns.", "MeleeCooldownFactor", -14, "RangedCooldownFactor", -14);
        Hold(Druid, 18, "Beast Spells", "Cast magic while transformed.");
        Add(Druid, 20, "Archdruid", "Reduce damage and fatigue while accelerating work.", "IncomingDamageFactor", -15, "RestFallRateFactor", -20, "WorkSpeedGlobal", 15);

        HoldSub(Druid, "Land", 3, "Land Spells", "Unlock the Land spell list.");
        Sub(Druid, "Land", 3, "Land's Aid", "Accelerate plant work and mining.", "PlantWorkSpeed", 18, "MiningSpeed", 15);
        HoldSub(Druid, "Land", 6, "Natural Recovery", "Regain spell slots and cast a circle spell without expending a slot.");
        Sub(Druid, "Land", 10, "Nature's Ward", "Improve immunity gain and reduce damage.", "ImmunityGainSpeed", 25, "IncomingDamageFactor", -8);
        Sub(Druid, "Land", 14, "Nature's Sanctuary", "Accelerate construction and further reduce damage.", "ConstructionSpeed", 30, "IncomingDamageFactor", -12);

        HoldSub(Druid, "Moon", 3, "Moon Spells", "Unlock the Moon spell list.");
        Sub(Druid, "Moon", 3, "Lunar Hide", "Reduce damage and raise pain tolerance.", "IncomingDamageFactor", -8, "PainShockThreshold", 8);
        Sub(Druid, "Moon", 6, "Improved Lunar Hide", "Heal injuries faster and hit harder in melee.", "InjuryHealingFactor", 20, "MeleeDamageFactor", 15);
        Sub(Druid, "Moon", 10, "Moonlight Step", "Move faster and spring fewer traps.", "MoveSpeed", 14, "PawnTrapSpringChance", -20);
        Sub(Druid, "Moon", 14, "Lunar Form", "Increase melee damage and shorten melee cooldown.", "MeleeDamageFactor", 22, "MeleeCooldownFactor", -16);

        HoldSub(Druid, "Sea", 3, "Sea Spells", "Unlock the Sea spell list.");
        Sub(Druid, "Sea", 3, "Wrath of the Sea", "Increase melee damage and shorten stagger.", "MeleeDamageFactor", 12, "StaggerDurationFactor", -20);
        Sub(Druid, "Sea", 6, "Aquatic Affinity", "Move faster and tire more slowly.", "MoveSpeed", 10, "RestFallRateFactor", -10);
        Sub(Druid, "Sea", 10, "Stormborn", "Aim faster and take less damage.", "AimingDelayFactor", -15, "IncomingDamageFactor", -10);
        Sub(Druid, "Sea", 14, "Oceanic Gift", "Carry more and shorten both attack cooldowns.", "CarryingCapacity", 25, "MeleeCooldownFactor", -14, "RangedCooldownFactor", -14);

        HoldSub(Druid, "Stars", 3, "Star Map", "Cast magic from a celestial chart.");
        Sub(Druid, "Stars", 3, "Starry Form", "Read and research faster.", "ReadingSpeed", 20, "ResearchSpeed", 15);
        Sub(Druid, "Stars", 6, "Cosmic Omen", "Improve surgery success and avoid more traps.", "MedicalSurgerySuccessChance", 10, "PawnTrapSpringChance", -20);
        Sub(Druid, "Stars", 10, "Twinkling Constellations", "Aim faster and improve tending.", "AimingDelayFactor", -18, "MedicalTendQuality", 18);
        Sub(Druid, "Stars", 14, "Full of Stars", "Reduce damage and lower the break threshold.", "IncomingDamageFactor", -15, "MentalBreakThreshold", -15);
    }
}
