# RimRealms – Dungeons & Drop Pods class guide

[Barbarian](#barbarian) · [Bard](#bard) · [Cleric](#cleric) · [Druid](#druid) · [Fighter](#fighter) · [Monk](#monk) · [Paladin](#paladin) · [Ranger](#ranger) · [Rogue](#rogue) · [Sorcerer](#sorcerer) · [Warlock](#warlock) · [Wizard](#wizard)

## Reading the tables

Choose a class for a colonist to start at level 1 for free. The character cap is 20 across all classes. Each level spends the XP shown under Cost. Any extra XP stays in the bank.

A **rank** counts levels in one class. Fighter 5 / Wizard 3 is character level 8. Read both class tables to those ranks and add the chosen subclass rows. Choose a subclass at rank 3. For each **choose one** entry, only the selected option applies.

- **Active** powers use colony commands. Ranges show values at unlock and at class rank 20. Reactions trigger automatically.
- **Reserved** entries have no effect. The shared slot pool works now. Only the spells listed under [Spellcasting](#spellcasting) are available. Epic feats and additional spell lists are previews.
- Class bonuses multiply the named RimWorld stats. A −10% cooldown shortens the delay. Two separate +10% bonuses give ×1.21. Normal stat limits still apply.
- Extra Attack divides both melee and ranged cooldowns. Only the highest divisor applies. Ability points can raise a score to 20 outside Neutral mode.

## Combat commands

Select a colonist. Use **Martial** for class actions, **Spells** for ordinary casts and **Reactions** for defenses. Left-click to act or target. Right-click an action to choose Off, Cautious, Balanced or Eager. Automation starts Off and requires a drafted pawn. Auto pauses or resumes the selection. Reserve last protects the final use from automation only.

Most charge-based actions have separate six-second cooldowns. Reactions share a six-second lock. A short rest requires one continuous colony hour of sleep, rest or recreation while undrafted and out of combat. Short rests have a six-hour cooldown. A long rest restores charges after four hours of sleep or a day from spending a charge, at most once a day.

| Resource | Capacity by class rank | Short rest |
|---|---|---|
| Second Wind | 2, then 3 at Fighter 4 and 4 at 10 | +1 |
| Action Surge | 1, then 2 at Fighter 17 | All |
| Superiority Dice | 4, then 5 at Fighter 7 and 6 at 15 | All |
| Rage | 2, then 3 / 4 / 5 / 6 at Barbarian 3 / 6 / 12 / 17 | +1 |
| Focus | Monk rank | All |
| Bardic Inspiration | CHA modifier, minimum 1 | All from Bard 5 |
| Wild Shape | 2, then 3 at Druid 6 and 4 at 17 | +1 |
| Channel Divinity | 2, then 3 at Cleric 6 and 4 at 18. Shared with Guided Strike. | +1 |
| War Priest | WIS modifier, minimum 1 | All |

## Spellcasting

Wizard 1 can call one persistent **Unseen Servant** to fight fires, handle basic tasks, haul and clean. Right-click Gentle Repose or Silence to cast as a ritual. See [casting and rituals](README.md#casting-and-rituals) for component costs, target restrictions and walking into range.

Clerics start with three cantrips and five rank 1 spells. Learn higher prayers every odd Cleric level through 17, including a domain prayer, Gentle Repose and poison protection at 3, Greater Restoration at 9 and four tiers of resurrection starting at 5. See [Cleric magic](README.md#cleric-magic) for the full progression, ranges and healing rules.

Wizard and Sorcerer unlock the first group at rank 1, Scorching Ray at 3 and Haste at 5. Eldritch Knight and Arcane Trickster unlock them at 3, 7 and 13. Other classes can contribute slots without granting spells. Select a source for Fire Bolt when both INT and CHA are available. Open Spellbook from Attributes or Spells to learn newly unlocked Scorching Ray and Haste. Existing casters keep their previously unlocked spells.

| Action | Cost | Cast time | Effect |
|---|---|---|---|
| Fire Bolt | Free | 0.5 s | 16 + INT modifier (Sorcerer uses CHA), minimum 1 flame damage. Add 8 at each character level milestone of 5, 11 and 17. |
| Mage Armor | Rank 1 | 0.75 s | Absorb 72 ranged damage over six colony hours. Shield belts suspend the ward. |
| Shield | Rank 1 | Instant reaction | Block 48 direct damage over six seconds. Cooldown 12 s. Auto protects the triggering hit after wards at 24 / 16 / 12 damage. |
| Scorching Ray | Rank 2 or higher | 1 s | Three shots at 18 flame damage each. Each higher slot rank adds one shot. All ranks share one cooldown. |
| Haste | Rank 3 | 1 s | Concentrate for up to 20 s. Double your movement and work speed. Halve aim time and attack cooldowns. Injury risks a CON check against 10 or half damage rounded up, whichever is higher. |

Ordinary spells have independent six-second cooldowns. Canceling a warmup releases the reserved slot. Fire Bolt and Scorching Ray require sight within 24 cells. Shots can hit allies or ignite terrain. Automated attacks need a visible engaged hostile or explicitly targeted wild animal within 8 / 16 / 24 cells and a clear lane for shots. Shield and Mage Armor reserve the final rank 1 slot by default.

Each shared slot returns 24 colony hours after use. Due slots wait until the caster is awake, standing, at least 50% conscious and rested. Pawns without a Rest need skip the rest check. Add all Wizard, Sorcerer, Bard, Cleric and Druid ranks. Add half of each Ranger and Paladin rank total rounded up. For Eldritch Knight and Arcane Trickster add one third of each rank total rounded down, or rounded up when it is the only casting class. Warlock pact slots remain reserved.

| Caster level | 1 | 2 | 3 | 4 | 5 | 6 | 7 | 8 | 9 |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 1 | 2 | – | – | – | – | – | – | – | – |
| 2 | 3 | – | – | – | – | – | – | – | – |
| 3 | 4 | 2 | – | – | – | – | – | – | – |
| 4 | 4 | 3 | – | – | – | – | – | – | – |
| 5 | 4 | 3 | 2 | – | – | – | – | – | – |
| 6 | 4 | 3 | 3 | – | – | – | – | – | – |
| 7 | 4 | 3 | 3 | 1 | – | – | – | – | – |
| 8 | 4 | 3 | 3 | 2 | – | – | – | – | – |
| 9 | 4 | 3 | 3 | 3 | 1 | – | – | – | – |
| 10 | 4 | 3 | 3 | 3 | 2 | – | – | – | – |
| 11 | 4 | 3 | 3 | 3 | 2 | 1 | – | – | – |
| 12 | 4 | 3 | 3 | 3 | 2 | 1 | – | – | – |
| 13 | 4 | 3 | 3 | 3 | 2 | 1 | 1 | – | – |
| 14 | 4 | 3 | 3 | 3 | 2 | 1 | 1 | – | – |
| 15 | 4 | 3 | 3 | 3 | 2 | 1 | 1 | 1 | – |
| 16 | 4 | 3 | 3 | 3 | 2 | 1 | 1 | 1 | – |
| 17 | 4 | 3 | 3 | 3 | 2 | 1 | 1 | 1 | 1 |
| 18 | 4 | 3 | 3 | 3 | 3 | 1 | 1 | 1 | 1 |
| 19 | 4 | 3 | 3 | 3 | 3 | 2 | 1 | 1 | 1 |
| 20 | 4 | 3 | 3 | 3 | 3 | 2 | 2 | 1 | 1 |

## Experience

Qualifying work earns 20 XP per check up to 2000 XP a day. Recent combat earns 50 XP per check without a daily cap. Defeating an enemy also awards shared XP based on the enemy’s combat power and class level.

When an enemy goes down or dies, classed colonists below the level cap who exchanged blows with that enemy on the same map in the past in-game hour split the reward. An enemy pays out only once. Prisoners and player pawns give no defeat XP.

For example, an unclassed enemy with 40 combat power is worth 200 XP. Two eligible colonists each earn 100 XP. At class level 2 the same enemy is worth 450 XP in total.

The totals follow the [2024 character advancement table](https://www.dndbeyond.com/sources/dnd/br-2024/creating-a-character). Older saves keep their earned levels and progress toward the next level.

| Level | Cost | Total XP | Level | Cost | Total XP |
|---:|---:|---:|---:|---:|---:|
| 1 | 0 | 0 | 11 | 21,000 | 85,000 |
| 2 | 300 | 300 | 12 | 15,000 | 100,000 |
| 3 | 600 | 900 | 13 | 20,000 | 120,000 |
| 4 | 1,800 | 2,700 | 14 | 20,000 | 140,000 |
| 5 | 3,800 | 6,500 | 15 | 25,000 | 165,000 |
| 6 | 7,500 | 14,000 | 16 | 30,000 | 195,000 |
| 7 | 9,000 | 23,000 | 17 | 30,000 | 225,000 |
| 8 | 11,000 | 34,000 | 18 | 40,000 | 265,000 |
| 9 | 14,000 | 48,000 | 19 | 40,000 | 305,000 |
| 10 | 16,000 | 64,000 | 20 | 50,000 | 355,000 |

## Base damage resistance

The overview combines Constitution and the protection from all class levels into a single base resistance. Both reduce the damage that passes through the other. For example, 20% resistance from Constitution and 25% from levels leave 80% × 75% = 60% incoming damage, or 40% base resistance.

Barbarian levels give the most protection, followed by Fighter, Paladin and Ranger. Sorcerer and Wizard give the least. All other classes fall between those groups. Your first character level gives a larger increase. The planner previews the change before you commit.

Armor, fighting styles, other class features and temporary powers apply separately. Injuries still use RimWorld body parts.

## Proficiency and expertise

Choose one proficiency at rank 1 of your first class and rank 3 of each later class. If you already know every proficiency offered, skip the choice. All proficiencies use **total character level**, including those you just learned. Training bonuses to the same stat add together before applying the multiplier.

| Character level | Proficient | Expert |
|---|---:|---:|
| 1–4 | ×1 | ×2 |
| 5–8 | ×2 | ×4 |
| 9–12 | ×3 | ×6 |
| 13–16 | ×4 | ×8 |
| 17–20 | ×5 | ×10 |

**Expertise** doubles one known proficiency, including one just learned. You can take expertise in each proficiency once. If no eligible option remains, that choice is skipped. For example, Fighter 4 grants +5% carrying capacity from Athletics. Taking Rogue 1 brings the character to level 5, raising Athletics to +10%. Choosing Athletics expertise doubles that to +20%.

When loading an older save, duplicate training changes to an available proficiency and old expertise choices move to eligible proficiencies.

| Proficiency | Bonus per tier |
|---|---|
| Animal Handling | Tame Animal Chance +3%, Train Animal Chance +3% |
| Arcana | Hacking Speed +4%, Drug Synthesis Speed +4% |
| Athletics | Carrying Capacity +5%, Mining Speed +3%, Deep Drilling Speed +3% |
| Diplomacy | Negotiation Ability +6%, Trade Price Improvement +3% |
| Field Engineering | Construction Speed +4%, Smoothing Speed +4% |
| Investigation | Hunting Stealth +4%, Pawn Trap Spring Chance -4% |
| Medicine | Medical Tend Quality +3%, Medical Operation Speed +3% |
| Performance | Social Impact +6%, Global Learning Factor +3% |
| Scholarship | Research Speed +4%, Reading Speed +4% |
| Scouting | Hunting Stealth +5%, Pawn Trap Spring Chance -5% |
| Survival | Foraged Nutrition Per Day +5%, Plant Work Speed +4% |

## Barbarian

**Proficiencies** · Athletics · Field Engineering · Scouting · Animal Handling

| Rank | Features and effects |
|---:|---|
| 1 | **Rage** (active). While raging, you deal 30% more melee damage and take 25% less damage from attacks.<br>Duration   ·   30 seconds   ·   Ends concentration and blocks spells. Activate again to end early. Fighting can extend Rage up to 60s. Regain one use on a short rest.<br>**Unarmored Defense** · Soften incoming hits in any outfit. Incoming Damage Factor -6%<br>**Weapon Mastery** · Put more weight behind each melee hit. Melee Damage Factor +8% |
| 2 | **Danger Sense** · Spring fewer traps and recover sooner from stagger. Pawn Trap Spring Chance -20%, Stagger Duration Factor -10%<br>**Reckless Attack** · Trade greater exposure to damage for heavier strikes. Melee Damage Factor +18%, Incoming Damage Factor +5% |
| 3 | **Choose a subclass** · Berserker, Wild Heart, World Tree, Zealot<br>**Primal Knowledge** · Mine faster and forage more food on the road. Mining Speed +20%, Foraged Nutrition Per Day +25% |
| 4 | **Ability improvement** · +2 points |
| 5 | **Extra Attack** · cooldowns ÷2<br>**Fast Movement** · Cross open ground faster. Move Speed +12% |
| 6 | No new base feature. Check your subclass below. |
| 7 | **Feral Instinct** · Shake off impacts sooner. Stagger Duration Factor -20%<br>**Instinctive Pounce** · Close gaps and follow up swings sooner. Move Speed +8%, Melee Cooldown Factor -6% |
| 8 | **Ability improvement** · +2 points |
| 9 | **Brutal Strike** · Deliver heavier melee blows. Melee Damage Factor +20% |
| 10 | No new base feature. Check your subclass below. |
| 11 | **Relentless Rage** · Tolerate more pain and mend wounds faster. Pain Shock Threshold +20%, Injury Healing Factor +25% |
| 12 | **Ability improvement** · +2 points |
| 13 | **Improved Brutal Strike** · Recover sooner between heavy swings. Melee Cooldown Factor -12% |
| 14 | No new base feature. Check your subclass below. |
| 15 | **Persistent Rage** · Regain rest faster and take less damage. Rest Rate Multiplier +25%, Incoming Damage Factor -10% |
| 16 | **Ability improvement** · +2 points |
| 17 | **Crushing Strike** · Drive greater force through melee attacks. Melee Damage Factor +25% |
| 18 | **Indomitable Might** · Carry heavier loads and cut through rock faster. Carrying Capacity +50%, Mining Speed +45% |
| 19 | Reserved · Epic feat |
| 20 | **Primal Champion** · Hit harder, take less damage and heal faster. Melee Damage Factor +40%, Incoming Damage Factor -18%, Injury Healing Factor +50% |

### Berserker

| Rank | Features and effects |
|---:|---|
| 3 | Rage also cuts melee cooldown by 15%.<br>**Frenzy** · Shorten the interval between swings. Melee Cooldown Factor -12% |
| 6 | **Mindless Rage** · Stay upright through pain and shorten staggers. Pain Shock Threshold +15%, Stagger Duration Factor -20% |
| 10 | **Retaliation** · Hit harder and return to guard sooner. Melee Damage Factor +18%, Melee Cooldown Factor -6% |
| 14 | **Intimidating Presence** · Make a stronger social impression and strike harder. Social Impact +35%, Melee Damage Factor +25% |

### Wild Heart

| Rank | Features and effects |
|---:|---|
| 3 | **Rage of the Wilds** · choose one<br>• Bear · Incoming Damage Factor -10%<br>• Eagle · Move Speed +13%, Stagger Duration Factor -20%<br>• Wolf · Melee Damage Factor +12%, Melee Cooldown Factor -8%<br>Reserved · **Animal Speaker** · Speak with beasts and sense their presence. |
| 6 | **Aspect of the Wilds** · choose one<br>• Panther · Move Speed +12%, Foraged Nutrition Per Day +35%<br>• Salmon · Rest Rate Multiplier +25%, Rest Fall Rate Factor -15%<br>• Owl · Pawn Trap Spring Chance -30%, Aiming Delay Factor -12% |
| 10 | Reserved · **Nature Speaker** · Consult the surrounding wilderness. |
| 14 | **Power of the Wilds** · choose one<br>• Lion · Melee Damage Factor +25%, Incoming Damage Factor -12%<br>• Falcon · Move Speed +18%, Melee Cooldown Factor -12%, Ranged Cooldown Factor -12%<br>• Ram · Carrying Capacity +40%, Pain Shock Threshold +20%, Stagger Duration Factor -35% |

### World Tree

| Rank | Features and effects |
|---:|---|
| 3 | **Vitality of the Tree** · Mend wounds faster and soften incoming hits. Injury Healing Factor +25%, Incoming Damage Factor -5% |
| 6 | **Branches of the Tree** · Carry more and lose less time to stagger. Carrying Capacity +30%, Stagger Duration Factor -25% |
| 10 | **Battering Roots** · Drive greater force into melee strikes. Melee Damage Factor +22% |
| 14 | **Travel Along the Tree** · Travel faster and spring fewer traps. Move Speed +25%, Pawn Trap Spring Chance -25% |

### Zealot

| Rank | Features and effects |
|---:|---|
| 3 | **Divine Fury** · Add force to every melee hit. Melee Damage Factor +15%<br>**Warrior of the Gods** · Recover from injuries faster. Injury Healing Factor +15% |
| 6 | **Fanatical Focus** · Recover rest faster and withstand more pain. Rest Rate Multiplier +20%, Pain Shock Threshold +12% |
| 10 | **Zealous Presence** · Make a stronger impression and follow up strikes sooner. Social Impact +35%, Melee Cooldown Factor -12% |
| 14 | **Automatic** · While raging, negate one hit of 20 or more damage before reductions. Recharges in 24 hours.<br>**Rage of the Gods** · Take less damage and land heavier blows. Incoming Damage Factor -15%, Melee Damage Factor +22% |

## Bard

**Proficiencies** · Diplomacy · Performance · Medicine · Investigation

| Rank | Features and effects |
|---:|---|
| 1 | **Bardic Inspiration** (active). Inspire another classed colonist in sight within 12 cells. Improve work speed and melee and shooting accuracy by 11–30%.<br>Duration   ·   32–70 seconds   ·   You regain all uses after a long rest. At Bard level 5, a short rest also restores them. |
| 2 | **Expertise** · Double one known proficiency that lacks expertise, if available.<br>**Jack of All Trades** · Work faster across tasks. Work Speed Global +5% |
| 3 | **Choose a subclass** · Dance, Glamour, Lore, Valor |
| 4 | **Ability improvement** · +2 points |
| 5 | **Font of Inspiration** · Regain rest faster. Rest Rate Multiplier +20% |
| 6 | No new base feature. Check your subclass below. |
| 7 | **Countercharm** · Lower the mental break threshold. Mental Break Threshold -15% |
| 8 | **Ability improvement** · +2 points |
| 9 | **Expertise** · Double one known proficiency that lacks expertise, if available. |
| 10 | Reserved · **Magical Secrets** · Learn magic from other classes. |
| 11 | No new base feature. Check your subclass below. |
| 12 | **Ability improvement** · +2 points |
| 13 | No new base feature. Check your subclass below. |
| 14 | No new base feature. Check your subclass below. |
| 15 | No new base feature. Check your subclass below. |
| 16 | **Ability improvement** · +2 points |
| 17 | No new base feature. Check your subclass below. |
| 18 | **Superior Inspiration** · Learn faster and recover rest faster. Global Learning Factor +20%, Rest Rate Multiplier +20% |
| 19 | Reserved · Epic feat |
| 20 | Reserved · **Words of Creation** · Extend the reach of life and death magic. |

### Dance

| Rank | Features and effects |
|---:|---|
| 3 | **Dazzling Footwork** · Move faster and shorten melee cooldown. Move Speed +10%, Melee Cooldown Factor -8% |
| 6 | **Inspiring Movement** · Shorten stagger and spring fewer traps. Stagger Duration Factor -25%, Pawn Trap Spring Chance -20%<br>**Tandem Footwork** · Set the tempo by taking aim sooner. Aiming Delay Factor -12% |
| 14 | **Leading Evasion** · Move faster and take less damage. Move Speed +12%, Incoming Damage Factor -15% |

### Glamour

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Beguiling Magic** · Follow illusion or enchantment magic with a charm or scare.<br>**Mantle of Inspiration** · Move faster and withstand more pain. Move Speed +8%, Pain Shock Threshold +10% |
| 6 | Reserved · **Mantle of Majesty** · Issue repeated magical commands. |
| 14 | **Unbreakable Majesty** · Reduce damage and lower the break threshold. Incoming Damage Factor -15%, Mental Break Threshold -20% |

### Lore

| Rank | Features and effects |
|---:|---|
| 3 | **Cutting Words** · Improve negotiation and reduce incoming damage. Negotiation Ability +12%, Incoming Damage Factor -6%<br>**Bonus Proficiencies** · Learn new skills and read books faster. Global Learning Factor +12%, Reading Speed +15% |
| 6 | Reserved · **Magical Discoveries** · Choose spells from other traditions. |
| 14 | **Peerless Skill** · Work and learn faster. Work Speed Global +15%, Global Learning Factor +25% |

### Valor

| Rank | Features and effects |
|---:|---|
| 3 | Inspiration lasts 15 seconds longer.<br>**Martial Training** · Increase melee damage and shorten aim time. Melee Damage Factor +12%, Aiming Delay Factor -10% |
| 6 | **Extra Attack** · cooldowns ÷2 |
| 14 | Reserved · **Battle Magic** · Follow spellcasting with a weapon attack. |

## Cleric

**Proficiencies** · Diplomacy · Performance · Medicine · Investigation

| Rank | Features and effects |
|---:|---|
| 1 | **Divine Order** · choose one<br>• Thaumaturge · Medical Tend Quality +12%, Social Impact +10%<br>• Protector · Incoming Damage Factor -6%, Melee Damage Factor +10% |
| 2 | **Channel Divinity** (active). You and each ally you can see within 5 cells heal up to 4–13 points of injury damage.<br>Shares Channel Divinity with Guided Strike. Regain one use on a short rest. |
| 3 | **Choose a subclass** · Life, Light, Trickery, War<br>[Hold Person](README.md#saving-throws) |
| 4 | **Ability improvement** · +2 points |
| 5 | **Sear Undead** · Strike harder in melee. Melee Damage Factor +15% |
| 6 | No new base feature. Check your subclass below. |
| 7 | **Blessed Strikes** · Shorten melee cooldown and aim time. Melee Cooldown Factor -10%, Aiming Delay Factor -8% |
| 8 | **Ability improvement** · +2 points |
| 9 | No new base feature. Check your subclass below. |
| 10 | Reserved · **Divine Intervention** · Invoke a cleric spell through divine aid. |
| 11 | No new base feature. Check your subclass below. |
| 12 | **Ability improvement** · +2 points |
| 13 | No new base feature. Check your subclass below. |
| 14 | **Improved Blessed Strikes** · Increase melee damage and shorten ranged cooldown. Melee Damage Factor +18%, Ranged Cooldown Factor -12% |
| 15 | No new base feature. Check your subclass below. |
| 16 | **Ability improvement** · +2 points |
| 17 | No new base feature. Check your subclass below. |
| 18 | No new base feature. Check your subclass below. |
| 19 | Reserved · Epic feat |
| 20 | Reserved · **Greater Divine Intervention** · Extend divine aid to wish magic. |

### Life

| Rank | Features and effects |
|---:|---|
| 3 | Channel Divinity heals 3 more damage per pawn.<br>**Prayer of Healing** (active). A group prayer for wounded allies. Learn in Spellbook.<br>**Disciple of Life** · Improve tend quality and surgery success. Medical Tend Quality +15%, Medical Surgery Success Chance +8% |
| 6 | **Blessed Healer** · Heal injuries and regain rest faster. Injury Healing Factor +25%, Rest Rate Multiplier +15% |
| 17 | **Supreme Healing** · Operate faster and further improve tending and surgery success. Medical Operation Speed +40%, Medical Tend Quality +25%, Medical Surgery Success Chance +15% |

### Light

| Rank | Features and effects |
|---:|---|
| 3 | **Scorching Light** (active). Sear a tightly packed group of attackers. Learn in Spellbook.<br>**Warding Flare** · Reduce incoming damage. Incoming Damage Factor -9%<br>**Radiance of the Dawn** · Line up shots more quickly. Aiming Delay Factor -10% |
| 6 | **Improved Warding Flare** · Shorten aim time and stagger. Aiming Delay Factor -15%, Stagger Duration Factor -20% |
| 17 | **Corona of Light** · Further reduce damage and shorten ranged cooldown. Incoming Damage Factor -14%, Ranged Cooldown Factor -20% |

### Trickery

| Rank | Features and effects |
|---:|---|
| 3 | **Mirror Image** (active). Three illusory doubles intercept incoming attacks. Learn in Spellbook.<br>**Blessing of the Trickster** · Stalk prey quietly and spring fewer traps. Hunting Stealth +20%, Pawn Trap Spring Chance -20%<br>**Invoke Duplicity** · Mislead attackers to reduce incoming damage. Incoming Damage Factor -8% |
| 6 | **Trickster's Transposition** · Move faster and leave less dirt. Move Speed +12%, Filth Rate -25% |
| 17 | **Perfected Duplicity** · Take less damage and negotiate better. Incoming Damage Factor -16%, Negotiation Ability +30% |

### War

| Rank | Features and effects |
|---:|---|
| 3 | **Spiritual Weapon** (active). A spectral weapon fights alongside you. Learn in Spellbook.<br>**War Priest** (active). Make an extra melee strike in reach. Wisdom modifier uses per short rest, minimum one.<br>**Guided Strike** (active). Spend Channel Divinity for a 10-second aura. Allies in sight within 9 cells gain +4 melee and shooting ratings. |
| 6 | Reserved · **War God's Blessing** · Use Channel Divinity to cast a protective or offensive spell. |
| 17 | **Avatar of Battle** · Reduce damage and raise pain tolerance. Incoming Damage Factor -20%, Pain Shock Threshold +15% |

## Druid

**Proficiencies** · Animal Handling · Survival · Medicine · Scouting

| Rank | Features and effects |
|---:|---|
| 1 | **Primal Order** · choose one<br>• Magician · Plant Work Speed +15%, Train Animal Chance +15%<br>• Warden · Carrying Capacity +15%, Incoming Damage Factor -6%<br>**Druidic** · Improve taming and the chance of bonding with animals. Tame Animal Chance +12%, Bond Animal Chance Factor +20% |
| 2 | **Wild Shape** (active). Assume a bear's aspect. Gain 40% melee damage and 20% movement speed. Take 15% less attack damage. Appearance and equipment stay unchanged.<br>Duration   ·   32–50 seconds   ·   Regain one use on a short rest.<br>Reserved · **Wild Companion** · Summon a familiar using druid magic. |
| 3 | **Choose a subclass** · Land, Moon, Sea, Stars |
| 4 | **Ability improvement** · +2 points |
| 5 | Reserved · **Wild Resurgence** · Exchange spell slots and Wild Shape uses. |
| 6 | No new base feature. Check your subclass below. |
| 7 | **Elemental Fury** · Strike harder and shorten aim time. Melee Damage Factor +14%, Aiming Delay Factor -8% |
| 8 | **Ability improvement** · +2 points |
| 9 | No new base feature. Check your subclass below. |
| 10 | No new base feature. Check your subclass below. |
| 11 | No new base feature. Check your subclass below. |
| 12 | **Ability improvement** · +2 points |
| 13 | No new base feature. Check your subclass below. |
| 14 | No new base feature. Check your subclass below. |
| 15 | **Improved Elemental Fury** · Shorten both attack cooldowns. Melee Cooldown Factor -14%, Ranged Cooldown Factor -14% |
| 16 | **Ability improvement** · +2 points |
| 17 | No new base feature. Check your subclass below. |
| 18 | Reserved · **Beast Spells** · Cast magic while transformed. |
| 19 | Reserved · Epic feat |
| 20 | **Archdruid** · Reduce damage and fatigue while accelerating work. Incoming Damage Factor -15%, Rest Fall Rate Factor -20%, Work Speed Global +15% |

### Land

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Land Spells** · Unlock the Land spell list.<br>**Land's Aid** · Accelerate plant work and mining. Plant Work Speed +18%, Mining Speed +15% |
| 6 | Reserved · **Natural Recovery** · Regain spell slots and cast a circle spell without expending a slot. |
| 10 | **Nature's Ward** · Improve immunity gain and reduce damage. Immunity Gain Speed +25%, Incoming Damage Factor -8% |
| 14 | **Nature's Sanctuary** · Accelerate construction and further reduce damage. Construction Speed +30%, Incoming Damage Factor -12% |

### Moon

| Rank | Features and effects |
|---:|---|
| 3 | Wild Shape lasts 20 seconds longer.<br>Reserved · **Moon Spells** · Unlock the Moon spell list.<br>**Lunar Hide** · Reduce damage and raise pain tolerance. Incoming Damage Factor -8%, Pain Shock Threshold +8% |
| 6 | **Improved Lunar Hide** · Heal injuries faster and hit harder in melee. Injury Healing Factor +20%, Melee Damage Factor +15% |
| 10 | **Moonlight Step** · Move faster and spring fewer traps. Move Speed +14%, Pawn Trap Spring Chance -20% |
| 14 | **Lunar Form** · Increase melee damage and shorten melee cooldown. Melee Damage Factor +22%, Melee Cooldown Factor -16% |

### Sea

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Sea Spells** · Unlock the Sea spell list.<br>**Wrath of the Sea** · Increase melee damage and shorten stagger. Melee Damage Factor +12%, Stagger Duration Factor -20% |
| 6 | **Aquatic Affinity** · Move faster and tire more slowly. Move Speed +10%, Rest Fall Rate Factor -10% |
| 10 | **Stormborn** · Aim faster and take less damage. Aiming Delay Factor -15%, Incoming Damage Factor -10% |
| 14 | **Oceanic Gift** · Carry more and shorten both attack cooldowns. Carrying Capacity +25%, Melee Cooldown Factor -14%, Ranged Cooldown Factor -14% |

### Stars

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Star Map** · Cast magic from a celestial chart.<br>**Starry Form** · Read and research faster. Reading Speed +20%, Research Speed +15% |
| 6 | **Cosmic Omen** · Improve surgery success and avoid more traps. Medical Surgery Success Chance +10%, Pawn Trap Spring Chance -20% |
| 10 | **Twinkling Constellations** · Aim faster and improve tending. Aiming Delay Factor -18%, Medical Tend Quality +18% |
| 14 | **Full of Stars** · Reduce damage and lower the break threshold. Incoming Damage Factor -15%, Mental Break Threshold -15% |

## Fighter

**Proficiencies** · Athletics · Field Engineering · Scouting · Animal Handling

| Rank | Features and effects |
|---:|---|
| 1 | **Fighting Style** · choose one<br>Archery · Aiming Delay Factor -10%<br>Dueling · Melee Damage Factor +10%<br>Defense · Incoming Damage Factor -5%<br>**Second Wind** (active). You draw on a reserve of stamina to heal up to 6–25 points of injury damage.<br>Regain one use on a short rest.<br>**Weapon Mastery** · Strike harder and sight a target sooner. Melee Damage Factor +5%, Aiming Delay Factor -5% |
| 2 | **Action Surge** (active). Spend one use on an extra melee swing in reach without resetting recovery. Cooldown 6 s.<br>**Tactical Mind** · Learn drills faster and put them to work on the production line. Global Learning Factor +10%, General Labor Speed +10% |
| 3 | **Choose a subclass** · Champion, Battle Master, Eldritch Knight, Psi Warrior |
| 4 | **Ability improvement** · +2 points |
| 5 | **Extra Attack** · cooldowns ÷2<br>**Tactical Shift** · Move faster and recover sooner from staggering blows. Move Speed +8%, Stagger Duration Factor -10% |
| 6 | **Ability improvement** · +2 points |
| 7 | No new base feature. Check your subclass below. |
| 8 | **Ability improvement** · +2 points |
| 9 | **Indomitable** · Take less damage and stay upright through greater pain. Incoming Damage Factor -8%, Pain Shock Threshold +10%<br>**Tactical Master** · Recover sooner between swings and bursts. Melee Cooldown Factor -8%, Ranged Cooldown Factor -8% |
| 10 | No new base feature. Check your subclass below. |
| 11 | **Extra Attack** · cooldowns ÷3 |
| 12 | **Ability improvement** · +2 points |
| 13 | **Studied Attacks** · Read openings for stronger blows and shorter aim times. Melee Damage Factor +18%, Aiming Delay Factor -15% |
| 14 | **Ability improvement** · +2 points |
| 15 | No new base feature. Check your subclass below. |
| 16 | **Ability improvement** · +2 points |
| 17 | **Unbroken Guard** · Absorb punishment with less damage and shorter staggers. Incoming Damage Factor -10%, Stagger Duration Factor -20% |
| 18 | No new base feature. Check your subclass below. |
| 19 | Reserved · Epic feat |
| 20 | **Extra Attack** · cooldowns ÷4 |

### Champion

| Rank | Features and effects |
|---:|---|
| 3 | Second Wind heals 5 more damage.<br>**Improved Critical** · Heavy blows raise average melee damage. Melee Damage Factor +10%<br>**Remarkable Athlete** · Cover ground faster with a heavier load. Move Speed +6%, Carrying Capacity +15% |
| 7 | **Additional Fighting Style** · Shorten the pause after a swing or burst. Melee Cooldown Factor -8%, Ranged Cooldown Factor -8% |
| 10 | **Heroic Warrior** · Stand through pain and shake off impacts sooner. Pain Shock Threshold +15%, Stagger Duration Factor -15% |
| 15 | **Superior Critical** · Strike harder up close and aim sooner at range. Melee Damage Factor +25%, Aiming Delay Factor -15% |
| 18 | **Survivor** · Heal injuries faster and take less damage. Injury Healing Factor +65%, Incoming Damage Factor -12% |

### Battle Master

| Rank | Features and effects |
|---:|---|
| 3 | Choose the first maneuver here and two more in Martial. Each costs one Superiority Die. Precision adds +8 accuracy and Parry blocks 24 + twice the positive DEX modifier. Auto requires 20 / 12 / 5 damage. Reactions share a 6 s lock. Other maneuvers each have a 6 s cooldown.<br>**Maneuver** · choose one<br>• Quick Toss · You hurl a pilum at an enemy within 8 cells. You need a clear line of fire.<br>Cost   ·   1 Superiority Die<br>• Parry · You guard against a melee blow for 3 seconds. You block up to 24 damage plus twice your Dexterity modifier, with a minimum of 24.<br>Cost   ·   1 Superiority Die on impact<br>• Precision Attack · You steady your next weapon attack within 10 seconds, gaining +8 accuracy. This rises to +10 at Fighter level 10 and +12 at level 18.<br>Cost   ·   1 Superiority Die when you attack<br>• Lunging Attack · You close the distance to a foe within 3 cells and make a melee attack.<br>Cost   ·   1 Superiority Die when you strike<br>**Student of War** · Build defenses and finish general labor faster. Construction Speed +15%, General Labor Speed +10% |
| 7 | Learn the remaining maneuver. Superiority Dice increase to 5.<br>**Know Your Enemy** · Find weak points in melee and recover sooner between bursts. Melee Damage Factor +12%, Ranged Cooldown Factor -8% |
| 10 | Parry now blocks 30 plus its DEX bonus. Precision Attack adds +10 accuracy.<br>**Improved Superiority** · Soften incoming hits and return blows sooner. Incoming Damage Factor -10%, Melee Cooldown Factor -8% |
| 15 | Superiority Dice increase to 6.<br>**Relentless** · Shorten staggers and bring sights on target faster. Stagger Duration Factor -30%, Aiming Delay Factor -15% |
| 18 | Parry now blocks 36 plus its DEX bonus. Precision Attack adds +12 accuracy.<br>**Master of Maneuvers** · Land heavier blows and shorten the pause between bursts. Melee Damage Factor +22%, Ranged Cooldown Factor -15% |

### Eldritch Knight

| Rank | Features and effects |
|---:|---|
| 3 | [Fire Bolt, Mage Armor and Shield](#spellcasting)<br>Reserved · **Spellcasting** · Study arcane spells alongside weapon drills.<br>**War Bond** · Hit harder and absorb lessons faster. Melee Damage Factor +10%, Global Learning Factor +12% |
| 7 | [Scorching Ray](#spellcasting)<br>Reserved · **War Magic** · Weave a cantrip into a weapon attack. |
| 10 | Reserved · **Eldritch Strike** · Weaken resistance to follow-up spells. |
| 13 | [Haste](#spellcasting) |
| 15 | **Arcane Charge** · Cross ground faster with less time lost to stagger. Move Speed +17%, Stagger Duration Factor -20% |
| 18 | Reserved · **Improved War Magic** · Weave a leveled spell into an attack. |

### Psi Warrior

| Rank | Features and effects |
|---:|---|
| 3 | **Psionic Power** · Soften blows and haul heavier stacks. Incoming Damage Factor -7%, Carrying Capacity +15% |
| 7 | **Telekinetic Adept** · Move faster and add force to melee attacks. Move Speed +12%, Melee Damage Factor +10% |
| 10 | **Guarded Mind** · Tolerate more pain and regain rest faster. Pain Shock Threshold +15%, Rest Rate Multiplier +20% |
| 15 | **Bulwark of Force** · Reduce damage reaching the body. Incoming Damage Factor -14% |
| 18 | Reserved · **Telekinetic Master** · Use telekinesis while fighting. |

## Monk

**Proficiencies** · Scouting · Investigation · Athletics · Field Engineering

| Rank | Features and effects |
|---:|---|
| 1 | **Martial Arts** · Strike faster and harder with any melee weapon. Melee Cooldown Factor -8%, Melee Damage Factor +6%<br>**Unarmored Defense** · Reduce damage in any outfit. Incoming Damage Factor -5% |
| 2 | **Flurry of Blows** (active). Reduce melee cooldown by 45% and increase melee hit chance by 15%.<br>Duration   ·   5–11 seconds   ·   Costs 1 Focus. Recover on a short rest.<br>**Unarmored Movement** · Move faster in any outfit. Move Speed +10%<br>**Uncanny Metabolism** · Recover rest and heal wounds faster. Rest Rate Multiplier +15%, Injury Healing Factor +15% |
| 3 | **Choose a subclass** · Warrior of Mercy, Warrior of Shadow, Warrior of the Elements, Warrior of the Open Hand<br>**Deflect Attacks** · Arm for 3 s or enable automation. Block up to 15 + Monk rank + positive DEX modifier in physical damage. Uses the shared 6 s reaction lock. |
| 4 | **Ability improvement** · +2 points<br>**Slow Fall** · Find footing sooner after a staggering hit. Stagger Duration Factor -25% |
| 5 | **Extra Attack** · cooldowns ÷2<br>**Stunning Strike** · Drive harder blows into vulnerable spots. Melee Damage Factor +15% |
| 6 | **Empowered Strikes** · Add force to each melee strike. Melee Damage Factor +12% |
| 7 | **Evasion** · Spring fewer traps and take less damage. Pawn Trap Spring Chance -25%, Incoming Damage Factor -5% |
| 8 | **Ability improvement** · +2 points |
| 9 | **Acrobatic Movement** · Cover difficult journeys faster. Move Speed +12% |
| 10 | **Heightened Focus** · Shorten the pause between melee attacks. Melee Cooldown Factor -10%<br>**Self-Restoration** · Heal wounds and gain immunity faster. Injury Healing Factor +30%, Immunity Gain Speed +25% |
| 11 | No new base feature. Check your subclass below. |
| 12 | **Ability improvement** · +2 points |
| 13 | **Deflect Energy** · Reduce damage from incoming hits. Incoming Damage Factor -10% |
| 14 | **Disciplined Survivor** · You gain proficiency in all saving throws, withstand pain and recover from staggers faster. Pain Shock Threshold +15%, Stagger Duration Factor -20% |
| 15 | **Perfect Focus** · Follow up swings and acquire ranged targets faster. Melee Cooldown Factor -10%, Aiming Delay Factor -12% |
| 16 | **Ability improvement** · +2 points |
| 17 | No new base feature. Check your subclass below. |
| 18 | **Superior Defense** · Turn aside a larger share of incoming damage. Incoming Damage Factor -15% |
| 19 | Reserved · Epic feat |
| 20 | **Body and Mind** · Hit harder, move faster and learn faster. Melee Damage Factor +35%, Move Speed +20%, Global Learning Factor +50% |

### Warrior of Mercy

| Rank | Features and effects |
|---:|---|
| 3 | Flurry also heals up to 3 damage on yourself.<br>**Hand of Healing** · Improve tend quality and operate faster. Medical Tend Quality +12%, Medical Operation Speed +20%<br>**Hand of Harm** · Strike with greater force in melee. Melee Damage Factor +10% |
| 6 | **Physician's Touch** · Improve surgical success and gain immunity faster. Medical Surgery Success Chance +12%, Immunity Gain Speed +20% |
| 11 | **Flurry of Healing and Harm** · Recover between strikes and perform operations faster. Melee Cooldown Factor -12%, Medical Operation Speed +30% |
| 17 | **Hand of Ultimate Mercy** · Improve tending and surgery while healing personal injuries faster. Medical Tend Quality +25%, Medical Surgery Success Chance +20%, Injury Healing Factor +40% |

### Warrior of Shadow

| Rank | Features and effects |
|---:|---|
| 3 | **Shadow Arts** · Stalk prey quietly and spring fewer traps. Hunting Stealth +25%, Pawn Trap Spring Chance -15% |
| 6 | **Shadow Step** · Move faster across the map. Move Speed +14% |
| 11 | **Improved Shadow Step** · Close distances and follow up blows faster. Move Speed +10%, Melee Cooldown Factor -10% |
| 17 | **Cloak of Shadows** · Take less damage and hunt more quietly. Incoming Damage Factor -16%, Hunting Stealth +45% |

### Warrior of the Elements

| Rank | Features and effects |
|---:|---|
| 3 | **Elemental Attunement** · Channel more force through melee attacks. Melee Damage Factor +12% |
| 6 | **Elemental Burst** · Shorten recovery between swings. Melee Cooldown Factor -10% |
| 11 | **Stride of the Elements** · Move faster and spring fewer traps. Move Speed +20%, Pawn Trap Spring Chance -20% |
| 17 | **Elemental Epitome** · Hit harder and withstand incoming damage. Melee Damage Factor +30%, Incoming Damage Factor -10% |

### Warrior of the Open Hand

| Rank | Features and effects |
|---:|---|
| 3 | **Open Hand Technique** · Hit harder and recover balance sooner. Melee Damage Factor +10%, Stagger Duration Factor -15% |
| 6 | **Wholeness of Body** · Heal injuries and regain rest faster. Injury Healing Factor +35%, Rest Rate Multiplier +15% |
| 11 | **Fleet Step** · Move faster and recover sooner between attacks. Move Speed +14%, Melee Cooldown Factor -8% |
| 17 | **Quivering Palm** · Deliver exceptionally heavy melee strikes. Melee Damage Factor +42% |

## Paladin

**Proficiencies** · Diplomacy · Performance · Medicine · Investigation

| Rank | Features and effects |
|---:|---|
| 1 | **Lay on Hands** (active). Your touch heals up to 10–48 points of injury damage on yourself or an ally.<br>Recharges in 12 hours.<br>**Weapon Mastery** · Put more weight behind each melee attack. Melee Damage Factor +8% |
| 2 | **Fighting Style** · choose one<br>• Defense · Incoming Damage Factor -5%<br>• Dueling · Melee Damage Factor +10%<br>• Interception · Stagger Duration Factor -20%, Pain Shock Threshold +8%<br>Reserved · **Paladin's Smite** · Channel divine magic through a melee hit. |
| 3 | **Choose a subclass** · Oath of Devotion, Oath of Glory, Oath of the Ancients, Oath of Vengeance<br>**Channel Divinity** · Build immunity faster and make a stronger impression. Immunity Gain Speed +15%, Social Impact +15% |
| 4 | **Ability improvement** · +2 points |
| 5 | **Extra Attack** · cooldowns ÷2<br>Reserved · **Faithful Steed** · Summon a mount. |
| 6 | **Automatic** · Other colony pawns within 6 cells take 10% less attack damage. Multiple paladin auras do not stack.<br>**Aura of Protection** · Reduce the paladin's own incoming damage. Incoming Damage Factor -10% |
| 7 | No new base feature. Check your subclass below. |
| 8 | **Ability improvement** · +2 points |
| 9 | **Abjure Foes** · Regain balance sooner and hit harder. Stagger Duration Factor -20%, Melee Damage Factor +10% |
| 10 | **Aura of Courage** · Raise the paladin's own pain tolerance. Pain Shock Threshold +15% |
| 11 | **Radiant Strikes** · Add force to every melee strike. Melee Damage Factor +22% |
| 12 | **Ability improvement** · +2 points |
| 13 | No new base feature. Check your subclass below. |
| 14 | **Restoring Touch** · Improve tend quality and perform operations faster. Medical Tend Quality +18%, Medical Operation Speed +25% |
| 15 | No new base feature. Check your subclass below. |
| 16 | **Ability improvement** · +2 points |
| 17 | No new base feature. Check your subclass below. |
| 18 | **Automatic** · Aura of Protection reaches other colony pawns within 12 cells.<br>**Aura Expansion** · Further reduce personal damage taken and gain immunity faster. Incoming Damage Factor -12%, Immunity Gain Speed +30% |
| 19 | Reserved · Epic feat |
| 20 | No new base feature. Check your subclass below. |

### Oath of Devotion

| Rank | Features and effects |
|---:|---|
| 3 | Lay on Hands heals 5 more damage.<br>Reserved · **Oath Spells** · Prepare the spells of the chosen oath.<br>**Sacred Weapon** · Strike harder in melee. Melee Damage Factor +15% |
| 7 | **Aura of Devotion** · Withstand more pain and recover balance faster. Pain Shock Threshold +12%, Stagger Duration Factor -15% |
| 15 | Reserved · **Smite of Protection** · Grant cover through a divine smite. |
| 20 | **Holy Nimbus** · Strike harder and heal injuries faster. Melee Damage Factor +35%, Injury Healing Factor +50% |

### Oath of Glory

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Oath Spells** · Prepare the spells of the chosen oath.<br>**Peerless Athlete** · Move faster and carry more. Move Speed +10%, Carrying Capacity +25% |
| 7 | **Aura of Alacrity** · Increase the paladin's own movement speed. Move Speed +12% |
| 15 | **Glorious Defense** · Take less damage and recover faster after swings. Incoming Damage Factor -12%, Melee Cooldown Factor -8% |
| 20 | **Living Legend** · Make a commanding impression and land heavier blows. Social Impact +60%, Melee Damage Factor +35% |

### Oath of the Ancients

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Oath Spells** · Prepare the spells of the chosen oath.<br>**Nature's Wrath** · Hit harder and forage more on caravan routes. Melee Damage Factor +10%, Foraged Nutrition Per Day +25% |
| 7 | **Aura of Warding** · Reduce the paladin's own incoming damage. Incoming Damage Factor -10% |
| 15 | **Undying Sentinel** · Mend injuries faster and withstand greater pain. Injury Healing Factor +50%, Pain Shock Threshold +15% |
| 20 | **Elder Champion** · Swing sooner, gain immunity faster and hit harder. Melee Cooldown Factor -18%, Immunity Gain Speed +40%, Melee Damage Factor +20% |

### Oath of Vengeance

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Oath Spells** · Prepare the spells of the chosen oath.<br>**Vow of Enmity** · Deliver stronger blows in quicker succession. Melee Cooldown Factor -10%, Melee Damage Factor +8% |
| 7 | **Relentless Avenger** · Close the distance faster. Move Speed +14% |
| 15 | **Soul of Vengeance** · Increase the force of melee attacks. Melee Damage Factor +25% |
| 20 | **Avenging Angel** · Move faster, hit harder and take less damage. Move Speed +20%, Melee Damage Factor +30%, Incoming Damage Factor -10% |

## Ranger

**Proficiencies** · Animal Handling · Survival · Medicine · Scouting

| Rank | Features and effects |
|---:|---|
| 1 | **Weapon Mastery** · Aim sooner and shorten melee recovery. Aiming Delay Factor -6%, Melee Cooldown Factor -5% |
| 2 | **Fighting Style** · choose one<br>• Archery · Aiming Delay Factor -10%<br>• Two-Weapon Fighting · Melee Cooldown Factor -10%<br>• Defense · Incoming Damage Factor -5%<br>**Deft Explorer** · Forage more on the road and spring fewer traps. Foraged Nutrition Per Day +25%, Pawn Trap Spring Chance -12% |
| 3 | **Choose a subclass** · Beast Master, Fey Wanderer, Gloom Stalker, Hunter |
| 4 | **Ability improvement** · +2 points |
| 5 | **Extra Attack** · cooldowns ÷2 |
| 6 | **Roving** · Cover more ground on foot. Move Speed +15% |
| 7 | No new base feature. Check your subclass below. |
| 8 | **Ability improvement** · +2 points |
| 9 | **Expertise** · Double one known proficiency that lacks expertise, if available. |
| 10 | **Tireless** (active). You catch your breath and recover 30–40% Rest.<br>Recharges in 12 hours.<br>**Tireless** · Regain rest faster and shorten staggers. Rest Rate Multiplier +25%, Stagger Duration Factor -20% |
| 11 | No new base feature. Check your subclass below. |
| 12 | **Ability improvement** · +2 points |
| 13 | **Relentless Hunter** · Recover sooner after bursts and hit harder in melee. Ranged Cooldown Factor -12%, Melee Damage Factor +15% |
| 14 | **Nature's Veil** · Hunt more quietly and take less damage. Hunting Stealth +35%, Incoming Damage Factor -10% |
| 15 | No new base feature. Check your subclass below. |
| 16 | **Ability improvement** · +2 points |
| 17 | **Precise Hunter** · Aim sooner and recover faster between swings. Aiming Delay Factor -18%, Melee Cooldown Factor -12% |
| 18 | **Feral Senses** · Spring fewer traps and move faster. Pawn Trap Spring Chance -30%, Move Speed +12% |
| 19 | Reserved · Epic feat |
| 20 | **Foe Slayer** · Strike harder and shorten recovery between bursts. Melee Damage Factor +38%, Ranged Cooldown Factor -20% |

### Beast Master

| Rank | Features and effects |
|---:|---|
| 3 | **Automatic** · Bonded colony animals within 12 cells take 20% less attack damage. Multiple bonds do not stack.<br>**Primal Companion** · Improve the odds of taming and training animals. Tame Animal Chance +25%, Train Animal Chance +25% |
| 7 | **Exceptional Training** · Train animals more reliably and move faster. Train Animal Chance +30%, Move Speed +10% |
| 11 | **Bestial Fury** · Hit harder and recover faster between bursts. Melee Damage Factor +20%, Ranged Cooldown Factor -8% |
| 15 | Reserved · **Share Spells** · Extend personal spells to a beast companion. |

### Fey Wanderer

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Fey Wanderer Spells** · Learn magic of charm and travel.<br>**Dreadful Strikes** · Land heavier melee hits. Melee Damage Factor +12%<br>**Otherworldly Glamour** · Make a stronger social impression. Social Impact +20% |
| 7 | **Beguiling Twist** · Shorten staggers and soften incoming hits. Stagger Duration Factor -20%, Incoming Damage Factor -7% |
| 11 | Reserved · **Fey Reinforcements** · Summon a fey ally. |
| 15 | Reserved · **Misty Wanderer** · Bring an ally along on a magical step. |

### Gloom Stalker

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Gloom Stalker Spells** · Learn spells of concealment and fear.<br>**Dread Ambusher** · Move faster and line up shots sooner. Aiming Delay Factor -12%, Move Speed +6%<br>**Umbral Sight** · Approach prey more quietly. Hunting Stealth +20% |
| 7 | **Iron Mind** · Tolerate more pain and recover balance sooner. Pain Shock Threshold +15%, Stagger Duration Factor -20% |
| 11 | **Stalker's Flurry** · Recover sooner between bursts and swings. Ranged Cooldown Factor -15%, Melee Cooldown Factor -10% |
| 15 | **Shadowy Dodge** · Take less damage and move faster. Incoming Damage Factor -15%, Move Speed +10% |

### Hunter

| Rank | Features and effects |
|---:|---|
| 3 | **Hunter's Prey** · choose one<br>• Colossus Slayer · Melee Damage Factor +10%, Ranged Cooldown Factor -6%<br>• Horde Breaker · Melee Cooldown Factor -10%, Aiming Delay Factor -10%<br>**Hunter's Lore** · Stalk prey more quietly. Hunting Stealth +20% |
| 7 | **Defensive Tactics** · choose one<br>• Multiattack Defense · Incoming Damage Factor -10%<br>• Escape the Horde · Move Speed +12%, Stagger Duration Factor -25% |
| 10 | Tireless restores an additional 10% rest. |
| 11 | **Superior Hunter's Prey** · Increase melee damage and shorten burst recovery. Melee Damage Factor +18%, Ranged Cooldown Factor -12% |
| 15 | **Superior Hunter's Defense** · Take less damage and shorten staggers. Incoming Damage Factor -14%, Stagger Duration Factor -25% |

## Rogue

**Proficiencies** · Scouting · Investigation · Athletics · Field Engineering

| Rank | Features and effects |
|---:|---|
| 1 | **Expertise** · Double one known proficiency that lacks expertise, if available.<br>**Thieves' Cant** · Make a stronger impression in conversation. Social Impact +12%<br>**Weapon Mastery** · Ready the next swing or aimed shot sooner. Melee Cooldown Factor -5%, Aiming Delay Factor -5%<br>**Sneak Attack** · Exploit openings for greater average melee damage. Melee Damage Factor +10% |
| 2 | **Cunning Action** (active). Move 50% faster and take 25% less damage from ranged attacks.<br>Duration   ·   6–15 seconds   ·   Recharges in 2 hours. |
| 3 | **Choose a subclass** · Thief, Assassin, Arcane Trickster, Soulknife<br>**Steady Aim** · Spend less time lining up shots. Aiming Delay Factor -12% |
| 4 | **Ability improvement** · +2 points |
| 5 | **Cunning Strike** · Strike harder in close combat. Melee Damage Factor +15%<br>**Uncanny Dodge** · Take less damage from incoming hits. Incoming Damage Factor -10% |
| 6 | **Expanded Expertise** · Double one known proficiency that lacks expertise, if available. |
| 7 | **Evasion** · Reduce incoming damage and spring fewer traps. Incoming Damage Factor -7%, Pawn Trap Spring Chance -20%<br>**Reliable Talent** · Learn faster and finish general labor sooner. General Labor Speed +20%, Global Learning Factor +20% |
| 8 | **Ability improvement** · +2 points |
| 9 | No new base feature. Check your subclass below. |
| 10 | **Ability improvement** · +2 points |
| 11 | **Improved Cunning Strike** · Hit harder and shorten the pause between bursts. Melee Damage Factor +18%, Ranged Cooldown Factor -10% |
| 12 | **Ability improvement** · +2 points |
| 13 | No new base feature. Check your subclass below. |
| 14 | **Devious Strikes** · Recover from swings and aim shots faster. Melee Cooldown Factor -12%, Aiming Delay Factor -12% |
| 15 | **Slippery Mind** · You gain proficiency in Wisdom and Charisma saves, recover from staggers faster and withstand greater pain. Stagger Duration Factor -25%, Pain Shock Threshold +15% |
| 16 | **Ability improvement** · +2 points |
| 17 | No new base feature. Check your subclass below. |
| 18 | **Elusive** · Move faster and take less damage. Move Speed +15%, Incoming Damage Factor -15% |
| 19 | Reserved · Epic feat |
| 20 | **Stroke of Luck** · Strike harder and fire successive bursts sooner. Melee Damage Factor +35%, Ranged Cooldown Factor -18% |

### Thief

| Rank | Features and effects |
|---:|---|
| 3 | Cunning Action also speeds work by 30%.<br>**Fast Hands** · Finish bench work and hacking faster. General Labor Speed +20%, Hacking Speed +15%<br>**Second-Story Work** · Move faster across the map. Move Speed +8% |
| 9 | **Supreme Sneak** · Hunt quietly and spring fewer traps. Hunting Stealth +35%, Pawn Trap Spring Chance -25% |
| 13 | **Use Magic Device** · Hack systems and acquire skills faster. Hacking Speed +40%, Global Learning Factor +25% |
| 17 | **Thief's Reflexes** · Shorten recovery after melee attacks and bursts. Melee Cooldown Factor -18%, Ranged Cooldown Factor -18% |

### Assassin

| Rank | Features and effects |
|---:|---|
| 3 | **Automatic** · Your first physical hit on a hostile pawn deals 40% more damage. Rearms after 15 seconds without landing another hostile physical hit.<br>**Assassinate** · Aim sooner and land heavier melee hits. Aiming Delay Factor -10%, Melee Damage Factor +12% |
| 9 | **Infiltration Expertise** · Move faster and approach prey quietly. Hunting Stealth +35%, Move Speed +10% |
| 13 | **Envenom Weapons** · Increase melee damage through precise cuts. Melee Damage Factor +20% |
| 17 | **Death Strike** · Strike much harder and acquire targets sooner. Melee Damage Factor +35%, Aiming Delay Factor -18% |

### Arcane Trickster

| Rank | Features and effects |
|---:|---|
| 3 | [Fire Bolt, Mage Armor and Shield](#spellcasting)<br>Reserved · **Spellcasting** · Study arcane spells for stealth and deception.<br>Reserved · **Mage Hand Legerdemain** · Manipulate objects with a magical hand. |
| 7 | [Scorching Ray](#spellcasting) |
| 9 | Reserved · **Magical Ambush** · Cast from hiding to hinder resistance. |
| 13 | [Haste](#spellcasting)<br>Reserved · **Versatile Trickster** · Distract an opponent with a magical hand. |
| 17 | Reserved · **Spell Thief** · Intercept another caster's spell. |

### Soulknife

| Rank | Features and effects |
|---:|---|
| 3 | **Psionic Power** · Learn faster and make a stronger social impression. Global Learning Factor +15%, Social Impact +15%<br>**Psychic Blades** · Add force to melee strikes. Melee Damage Factor +12% |
| 9 | **Soul Blades** · Move faster and follow up swings sooner. Move Speed +12%, Melee Cooldown Factor -8% |
| 13 | **Psychic Veil** · Hunt quietly and take less damage. Hunting Stealth +35%, Incoming Damage Factor -10% |
| 17 | **Rend Mind** · Hit harder and recover sooner from stagger. Melee Damage Factor +35%, Stagger Duration Factor -25% |

## Sorcerer

**Proficiencies** · Scholarship · Arcana · Medicine · Investigation

| Rank | Features and effects |
|---:|---|
| 1 | [Fire Bolt, Mage Armor and Shield](#spellcasting)<br>Reserved · **Innate Sorcery** · Improve sorcerer spell attacks and make spells harder to resist. |
| 2 | Reserved · **Font of Magic** · Exchange sorcery points and spell slots.<br>Reserved · **Metamagic** · Modify spells with sorcery points. |
| 3 | **Choose a subclass** · Aberrant, Clockwork, Draconic, Wild Magic<br>[Scorching Ray](#spellcasting) |
| 4 | **Ability improvement** · +2 points |
| 5 | [Haste](#spellcasting)<br>Reserved · **Sorcerous Restoration** · Regain sorcery points on a short rest. |
| 6 | No new base feature. Check your subclass below. |
| 7 | Reserved · **Sorcery Incarnate** · Combine multiple Metamagic options. |
| 8 | **Ability improvement** · +2 points |
| 9 | No new base feature. Check your subclass below. |
| 10 | Reserved · **Additional Metamagic** · Learn two more ways to modify spells. |
| 11 | No new base feature. Check your subclass below. |
| 12 | **Ability improvement** · +2 points |
| 13 | No new base feature. Check your subclass below. |
| 14 | No new base feature. Check your subclass below. |
| 15 | No new base feature. Check your subclass below. |
| 16 | **Ability improvement** · +2 points |
| 17 | Reserved · **Additional Metamagic** · Expand the available Metamagic options. |
| 18 | No new base feature. Check your subclass below. |
| 19 | Reserved · Epic feat |
| 20 | Reserved · **Arcane Apotheosis** · Waive a Metamagic cost during Innate Sorcery. |

### Aberrant

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Aberrant Spells** · Unlock the Aberrant spell list.<br>**Telepathic Speech** · Strengthen negotiation and social impact. Negotiation Ability +15%, Social Impact +12% |
| 6 | Reserved · **Psionic Sorcery** · Use sorcery points to cast psionic spells directly.<br>**Psychic Defenses** · Lower the break threshold and raise pain tolerance. Mental Break Threshold -18%, Pain Shock Threshold +10% |
| 14 | **Revelation in Flesh** · Move faster and heal injuries more quickly. Move Speed +15%, Injury Healing Factor +30% |
| 18 | **Warping Implosion** · Reduce damage and stagger duration. Incoming Damage Factor -16%, Stagger Duration Factor -35% |

### Clockwork

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Clockwork Spells** · Unlock the Clockwork spell list.<br>**Restore Balance** · Reduce food poisoning from cooking and improve surgical success. Food Poison Chance -20%, Medical Surgery Success Chance +8% |
| 6 | **Bastion of Law** · Reduce incoming damage. Incoming Damage Factor -10% |
| 14 | **Trance of Order** · Accelerate general labor and construction. General Labor Speed +25%, Construction Speed +30% |
| 18 | **Clockwork Cavalcade** · Increase global work speed and shorten ranged cooldown. Work Speed Global +18%, Ranged Cooldown Factor -15% |

### Draconic

| Rank | Features and effects |
|---:|---|
| 3 | **Draconic Resilience** (active). Draconic scales reduce damage from attacks by 25%.<br>Duration   ·   15–32 seconds   ·   Recharges in 6 hours.<br>Reserved · **Draconic Spells** · Unlock the Draconic spell list. |
| 6 | **Elemental Affinity** · Increase melee damage and mining speed. Melee Damage Factor +18%, Mining Speed +20% |
| 14 | **Dragon Wings** · Move faster and avoid traps more often. Move Speed +18%, Pawn Trap Spring Chance -25% |
| 18 | Reserved · **Dragon Companion** · Enhance a summoned dragon. |

### Wild Magic

| Rank | Features and effects |
|---:|---|
| 3 | **Tides of Chaos** · Aim faster and recover from stumbles sooner. Aiming Delay Factor -12%, Stagger Duration Factor -12%<br>Reserved · **Wild Magic Surge** · Trigger unpredictable magic after spellcasting. |
| 6 | **Bend Luck** · Spring fewer traps and improve surgery success. Pawn Trap Spring Chance -25%, Medical Surgery Success Chance +10% |
| 14 | Reserved · **Controlled Chaos** · Choose between two surge outcomes. |
| 18 | Reserved · **Tamed Surge** · Select a surge outcome directly. |

## Warlock

**Proficiencies** · Scholarship · Arcana · Medicine · Investigation

| Rank | Features and effects |
|---:|---|
| 1 | **Pact Boon** · choose one<br>• Pact of the Tome · Reading Speed +15%, Social Impact +10%<br>• Pact of the Blade · Melee Damage Factor +10%, Melee Cooldown Factor -5%<br>• Pact of the Chain · Train Animal Chance +15%, Bond Animal Chance Factor +25% |
| 2 | **Field Invocations** · choose one<br>• Devil's Sight · Hunting Stealth +15%, Pawn Trap Spring Chance -10%<br>• Eldritch Mind · Mental Break Threshold -10%, Global Learning Factor +8%<br>• Fiendish Vigor · Pain Shock Threshold +8%, Injury Healing Factor +15%<br>Reserved · **Magical Cunning** · Recover spent Pact Magic slots through a short ritual. |
| 3 | **Choose a subclass** · Archfey, Celestial, Fiend, Great Old One |
| 4 | **Ability improvement** · +2 points |
| 5 | **Further Invocations** · choose one<br>• Eldritch Might · Carrying Capacity +15%, Melee Damage Factor +12%<br>• Otherworldly Leap · Move Speed +10%, Stagger Duration Factor -20%<br>• Gaze of Two Minds · Aiming Delay Factor -10%, Ranged Cooldown Factor -8% |
| 6 | No new base feature. Check your subclass below. |
| 7 | **Eldritch Insight** · choose one<br>• Lessons of the First Ones · Global Learning Factor +12%<br>• Anatomical Insight · Medical Tend Quality +12%, Medical Surgery Success Chance +6% |
| 8 | **Ability improvement** · +2 points |
| 9 | **Invocations of Insight** · choose one<br>• Patron's Counsel · Research Speed +18%, Negotiation Ability +15%<br>• Witch Sight · Pawn Trap Spring Chance -30%, Aiming Delay Factor -15%<br>• Ancient Secrets · Hacking Speed +30%, Drug Synthesis Speed +25%<br>Reserved · **Contact Patron** · Use divination magic to consult the patron directly. |
| 10 | No new base feature. Check your subclass below. |
| 11 | Reserved · **Mystic Arcanum VI** · Gain a sixth-circle spell. |
| 12 | **Ability improvement** · +2 points<br>**Deepened Invocations** · choose one<br>• Unceasing Assault · Melee Cooldown Factor -10%, Ranged Cooldown Factor -10%<br>• Lifedrinker · Melee Damage Factor +18%, Injury Healing Factor +25% |
| 13 | Reserved · **Mystic Arcanum VII** · Gain a seventh-circle spell. |
| 14 | No new base feature. Check your subclass below. |
| 15 | **Protective Invocations** · choose one<br>• Eldritch Armor · Incoming Damage Factor -10%, Rest Fall Rate Factor -12%<br>• Deathless Flesh · Immunity Gain Speed +30%, Injury Healing Factor +35%<br>Reserved · **Mystic Arcanum VIII** · Gain an eighth-circle spell. |
| 16 | **Ability improvement** · +2 points |
| 17 | Reserved · **Mystic Arcanum IX** · Gain a ninth-circle spell. |
| 18 | **Final Invocation** · choose one<br>• Unyielding Will · Pain Shock Threshold +18%, Stagger Duration Factor -30%<br>• Devouring Blade · Melee Damage Factor +22%, Melee Cooldown Factor -14%<br>• Eternal Vigil · Rest Rate Multiplier +35%, Mental Break Threshold -18% |
| 19 | Reserved · Epic feat |
| 20 | Reserved · **Eldritch Master** · Restore more pact slots with Magical Cunning. |

### Archfey

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Archfey Spells** · Unlock the Archfey spell list.<br>Reserved · **Steps of the Fey** · Add effects to short-range teleportation magic. |
| 6 | Reserved · **Misty Escape** · Use teleportation magic in response to damage. |
| 10 | **Beguiling Defenses** · Lower the break threshold and improve negotiation. Mental Break Threshold -15%, Negotiation Ability +20% |
| 14 | Reserved · **Bewitching Magic** · Follow enchantment or illusion magic with a teleport. |

### Celestial

| Rank | Features and effects |
|---:|---|
| 3 | **Healing Light** (active). You heal up to 7–24 points of injury damage on yourself or an ally you can see within 12 cells.<br>Recharges in 12 hours.<br>Reserved · **Celestial Spells** · Unlock the Celestial spell list. |
| 6 | **Radiant Soul** · Build immunity faster and hit harder in melee. Immunity Gain Speed +18%, Melee Damage Factor +12% |
| 10 | **Celestial Resilience** · Heal injuries faster and withstand more pain. Injury Healing Factor +30%, Pain Shock Threshold +12% |
| 14 | **Searing Vengeance** · Reduce incoming damage and shorten melee cooldown. Incoming Damage Factor -12%, Melee Cooldown Factor -15% |

### Fiend

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Fiend Spells** · Unlock the Fiend spell list.<br>**Dark One's Blessing** · Raise the pain shock threshold and accelerate healing. Pain Shock Threshold +10%, Injury Healing Factor +15% |
| 6 | **Dark One's Own Luck** · Spring fewer traps and resist stagger. Pawn Trap Spring Chance -30%, Stagger Duration Factor -20% |
| 10 | **Fiendish Resilience** · Reduce incoming damage. Incoming Damage Factor -14% |
| 14 | **Hurl Through Hell** · Increase melee damage and shorten aim time. Melee Damage Factor +30%, Aiming Delay Factor -18% |

### Great Old One

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Great Old One Spells** · Unlock the Great Old One spell list.<br>**Awakened Mind** · Strengthen social impact and learning. Social Impact +15%, Global Learning Factor +10%<br>Reserved · **Psychic Spells** · Alter the damage and components of pact spells. |
| 6 | **Clairvoyant Combatant** · Aim faster and take less damage. Aiming Delay Factor -15%, Incoming Damage Factor -6% |
| 10 | **Thought Shield** · Lower the break threshold and tolerate more pain. Mental Break Threshold -22%, Pain Shock Threshold +10%<br>Reserved · **Eldritch Hex** · Weaken a hexed target's resistance to magic. |
| 14 | Reserved · **Create Thrall** · Strengthen a summoned aberration against a hexed foe. |

## Wizard

**Proficiencies** · Scholarship · Arcana · Medicine · Investigation

| Rank | Features and effects |
|---:|---|
| 1 | [Chill Touch and False Life](README.md#wizard-necromancy)<br>[Mage Hand, Find Familiar, Unseen Servant, Fog Cloud and Grease](README.md#wizard-conjuration)<br>[Fire Bolt, Mage Armor and Shield](#spellcasting)<br>**Ritual Adept** (active). Unseen Servant hauls and cleans indefinitely. Cast rituals without a spell slot. |
| 2 | **Arcane Recovery** (active). Once every 24 colony hours restore one spent slot, highest eligible first. Maximum slot rank is half Wizard rank rounded up, capped at 5.<br>**Scholar** · Extract more research from each session. Research Speed +15% |
| 3 | **Choose a subclass** · Abjuration, Divination, Evocation, Illusion<br>[Hold Person](README.md#saving-throws)<br>[Ray of Enfeeblement and Gentle Repose](README.md#wizard-necromancy)<br>[Misty Step, Web and Cloud of Daggers](README.md#wizard-conjuration)<br>[Scorching Ray](#spellcasting) |
| 4 | **Ability improvement** · +2 points |
| 5 | [Animate Dead and Vampiric Touch](README.md#wizard-necromancy)<br>[Summon Fey](README.md#wizard-conjuration)<br>[Haste](#spellcasting)<br>Reserved · **Memorize Spell** · Change a prepared spell after study. |
| 6 | No new base feature. Check your subclass below. |
| 7 | [Blight](README.md#wizard-necromancy)<br>[Dimension Door, Black Tentacles and Summon Elemental](README.md#wizard-conjuration) |
| 8 | **Ability improvement** · +2 points |
| 9 | [Cloudkill, Steel Wind Strike and Teleportation Circle](README.md#wizard-conjuration) |
| 10 | No new base feature. Check your subclass below. |
| 11 | [Arcane Gate](README.md#wizard-conjuration) |
| 12 | **Ability improvement** · +2 points |
| 13 | [Teleport](README.md#wizard-conjuration) |
| 14 | No new base feature. Check your subclass below. |
| 15 | No new base feature. Check your subclass below. |
| 16 | **Ability improvement** · +2 points |
| 17 | No new base feature. Check your subclass below. |
| 18 | Reserved · **Spell Mastery** · Cast selected low-level spells without spending slots. |
| 19 | Reserved · Epic feat |
| 20 | Reserved · **Signature Spells** · Keep two chosen spells ready for free casts. |

### Abjuration

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Abjuration Savant** · Add spells of this school to the spellbook.<br>**Arcane Ward** · Reduce incoming damage. Incoming Damage Factor -10% |
| 6 | **Projected Ward** · Steady the hands during treatment and surgery. Medical Tend Quality +15%, Medical Surgery Success Chance +8% |
| 10 | Reserved · **Spell Breaker** · Enhance countering and dispelling magic. |
| 14 | **Spell Resistance** · Further reduce damage and improve immunity gain. Incoming Damage Factor -15%, Immunity Gain Speed +25% |

### Divination

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Divination Savant** · Add spells of this school to the spellbook.<br>**Portent** · Anticipate traps and line up shots faster. Pawn Trap Spring Chance -25%, Aiming Delay Factor -10% |
| 6 | Reserved · **Expert Divination** · Recover spell slots through divination. |
| 10 | **Third Eye** · Spot safe paths and stalk prey more quietly. Pawn Trap Spring Chance -30%, Hunting Stealth +25% |
| 14 | **Greater Portent** · Anticipate blows and recover faster between shots. Incoming Damage Factor -12%, Ranged Cooldown Factor -15% |

### Evocation

| Rank | Features and effects |
|---:|---|
| 3 | Starter attacks deal +2 damage per hit.<br>Reserved · **Evocation Savant** · Add spells of this school to the spellbook.<br>Reserved · **Potent Cantrip** · Deal partial damage with unsuccessful cantrips. |
| 6 | Reserved · **Sculpt Spells** · Shield allies caught inside evocations. |
| 10 | Reserved · **Empowered Evocation** · Increase damage from evocation spells. |
| 14 | Reserved · **Overchannel** · Maximize spell damage at personal risk. |

### Illusion

| Rank | Features and effects |
|---:|---|
| 3 | Reserved · **Illusion Savant** · Add spells of this school to the spellbook.<br>Reserved · **Improved Illusions** · Extend illusion casting range. |
| 6 | Reserved · **Phantasmal Creatures** · Summon creatures made of illusion. |
| 10 | **Illusory Double** · Reduce incoming damage and stagger duration. Incoming Damage Factor -12%, Stagger Duration Factor -20% |
| 14 | Reserved · **Illusory Reality** · Give objects in illusions temporary substance. |

_Generated from the mod catalog with Tests/ClassGuide.ps1._
