# RimDND • Magic and active abilities

**Design draft 1 · RimWorld 1.7.5041**　[Try the command tray](AbilityTray.html)　[Class conversion plan](ClassActions.md)　[Current playable build](../CLASS_GUIDE.md)

A War Cleric is recovering from a hammer swing when a raider reaches the doctor. Click **War Priest** and target the raider. The cleric gets one extra strike immediately. The old recovery keeps counting down, the cleric spends one use, and a six-second timer appears. If the dog is already between the cleric and the target, the player can see the blocked reach before spending anything.

That is the standard for a good conversion. Preserve the decision, the cost and the consequence. Use RimWorld to resolve the attack, the wound, the cover and the fallout.

This document proposes new behavior. The installed mod still has the original powers, starter Wizard spells and passive approximations. All numbers below are playtest settings.

## What the player sees

- **Abilities** occupies one ordinary pawn command. Click it to unfold a nonmodal tray above the command bar. Leave the map visible and time running. Up to three pinned commands remain available while collapsed. Never hide vanilla or other mods’ commands.
- Open on the last category for that pawn. Show only populated categories among All, Techniques, Spells, Reactions and Utility. Search by name, class or effect. Within Spells, filter by rank. A multiclass pawn gets one combined list. Show each castable spell once with a source choice if the ability score, cost or effect differs.
- Each action has art, a readable name, a cost symbol and count, and a timer or Armed label. Empty pools show 0 and a reason. Pinned commands and tray entries read the same live state. No color-only distinctions. Keep an active concentration indicator and an End command outside the scroll area.
- Show relevant resources in the tray header, with full details on hover. Hover an action for range, affected targets, casting time, costs, recharge rule and restrictions. Paint the actual area, cover or trajectory on the map. Distinguish friendly exposure. Area effects and fire stay manual.
- Click once for an untargeted action. A targeted action collapses the tray and starts vanilla targeting. Right-click or Escape cancels targeting without cost. Return to the same category and scroll position. Clicking the pin affordance never activates an action. For different selected pawns show names and individual charges. Start with single-pawn orders, avoiding accidental group expenditures.
- The separate **Spellbook** handles learning, preparation, upcasting defaults and class sources. **Overview** shows learned actions and pools. The level planner shows unlocks, new capacity, improved powers and pending learning picks. Learning several spells or maneuvers uses a page with a remaining count, not additional planner branches. Existing proficiency and ASI choices stay in their respective pages.
- Reuse the sheet's gilded separators, dark translucent surface, Ember and Moonrise art and Classic fallback. Keep map targeting native. Verify at 1280×720 and higher UI scales. Limit the tray to available height and scroll by rows. No window per resource.

The HTML mockup is an interaction test with sample data. Targets, combat outcomes and time controls there stand in for the game.

## Different actions need different clocks

Use simulation ticks. At normal speed 60 ticks equal one second. A six-second lock lasts 360 ticks at any game speed. Pausing freezes it. A colony hour is 2,500 ticks and a day is 60,000. Combat durations use normal-speed seconds. Rest and long-lived effects use colony time.

| Behavior | Starting rule | Examples |
|---|---|---|
| Ordinary cast | A pawn job with sight, warmup and interrupt rules, generally 0.5–2 s. One ordinary cast at a time. | Fire Bolt, Haste, teleport |
| Quick self action | Resolves without abandoning a move, job or existing recovery. Reject unconscious, stunned or otherwise invalid users. | Rage, Second Wind |
| Bonus attack | One extra legal attack with its own lock. No repeated shot per pellet, hit or target. | War Priest, Action Surge |
| Armed reaction | Enable in advance. Recheck at the event, spend only if effective. One shared six-second reaction lock per pawn. | Parry, Shield, Deflect Attacks |
| Next attack | Arm for up to 10 s. Commit at the next eligible release. Cancel free before release. | Precision Attack, smite |
| Sustained effect | One concentration per pawn. Show remaining time. Replace only on successful new cast. | Bless, Haste |
| Persistent rule | No command unless there is a real player decision. | Extra Attack, passive aura, armor training |

Start with 2–4 s for hard control, 8–15 s for a tactical advantage, 20–40 s for a stance or concentration spell and colony hours for exploration wards. Tune against **actions actually delivered**. A short accuracy effect should cover at least two ordinary rifle shots. If the pawn loses the whole window to aiming, use a next-attack effect instead. No six-second global cooldown on every spell.

## First combat conversions

| Feature | Proposed player action | Cost and boundaries |
|---|---|---|
| War Priest | Select an in-reach opponent for one extra weapon or unarmed attack. No free movement. A normal roll can miss. | WIS modifier uses, minimum one, restored on short or long rest. Independent 6 s cooldown. Melee first. Ranged only when the gun can fire legally. |
| Guided Strike | Trigger a 10 s, 9-cell moving aura on the cleric. Allies in sight including self gain +4 shooting accuracy rating and +4 melee hit rating, subject to vanilla curves. | One Cleric Channel Divinity. No stacking from multiple clerics. Avoid retroactively rewriting a launched projectile. Compare with a single attack blessing in playtests. |
| Action Surge | Pick a target for one immediate additional weapon action. Use the current legal hostile target as a one-click shortcut. A later option offers an emergency sprint for repositioning instead. | Fighter 2 gets one use per short rest, Fighter 17 gets two. Six seconds between surges. Never grants a second spell, resets a power or grants another Surge. Retire the existing 10 s work and cooldown multiplier. |
| Rage | Enter instantly for 30 s. Keep the current +30% melee damage and 25% less attack damage. A hostile exchange refreshes 6 s of remaining time up to 60 s total. End manually or on incapacitation. | Two uses initially. Recover one on a short rest and all on long rest. Disallow spells while raging. Warn before ending concentration. Heavy armor restrictions need a later apparel compatibility pass. |
| Precision Attack | Arm the next melee strike or aimed weapon volley for extra accuracy. | One Superiority Die at release, including on a miss. No second maneuver on that attack. |
| Parry | Armed off by default. Reduce a direct melee hit by up to 8 damage before the injury is applied. Show the amount stopped. | One die and the shared reaction lock. Never spend on a hit already fully absorbed or a second damage packet of the same attack. |
| Lunging Attack | Select an enemy within 3 cells, take a short legal approach and strike. | One die on strike. No path through walls, forbidden doors or occupied cells. No charge lost on failed approach. |
| Quick Toss | Retain the existing pick as a RimDND technique. Quick short-range thrown attack with a real projectile and clear friendly-fire preview. | One die. No conjured copy of the equipped weapon or consumable. |

Battle Master learns three techniques at Fighter 3, then two more at 7, 10 and 15. Start with four dice, increase to five at 7 and six at 15. Use deterministic effect magnitudes indexed by die size. For example, Parry blocks 8, 10 or 12 at Fighter 3, 10 or 18. Keep existing selections and grant outstanding learning picks. Add Trip, Pushing Attack, Rally, Riposte and Menacing Attack before enabling the full nine-pick progression.

**Avoid duplicate rewards.** Replace the existing War Priest cooldown and Guided Strike aiming passives. Convert the four existing maneuver picks into learned actions, removing their passive bonuses when each replacement ships. Bind rage-only riders to Rage. Preserve unrelated statistics and unlock history. Do not run both old and new implementations of the same benefit.

## Spellcasting

A spell has a stable ID, source, rank, cast profile, target rule, cost, effects, stacking policy and presentation. A character learns a spell from a specific class. Ability checks use that source's stat. A scroll, innate cast or subclass grant can supply another payment method for the same spell. Never deduct both a free use and a slot.

- Full casters contribute all Bard, Cleric, Druid, Sorcerer and Wizard ranks to shared slots. Count half of Paladin and Ranger levels rounded up per class, and a third of Eldritch Knight and Arcane Trickster ranks rounded down per class. Use the 2024 multiclass slot table and single-class progression for a sole casting class. Warlock Pact Magic stays a separate short-rest pool, selectable where legal. Mystic Arcanum has individual daily uses.
- Learn and prepare per class rank. Wizard 3 / Cleric 2 gets the slots of caster level 5, including rank 3 slots. It can learn Wizard spells through rank 2 and prepare Cleric spells through rank 1. It may upcast an eligible spell with a rank 3 slot. Never silently substitute a more expensive slot.
- A cantrip is free with a real cast time. Scale damaging cantrips at character levels 5, 11 and 17. Use class rank for feature upgrades. Intelligence powers Wizard and martial arcane subclasses, Wisdom powers Cleric, Druid and Ranger, Charisma powers Bard, Paladin, Sorcerer and Warlock.
- Keep weapon attacks and ordinary projectile collision on vanilla paths. Use a save only when an effect genuinely needs one. For an initial spell-only test use DC 8 + D&D proficiency bonus + casting modifier, and a target ability save with the corresponding modifier. This bonus is 2 to 6, separate from the sheet's ×1 to ×5 training tiers. Do not add a second avoidance check to a shot already resolved by vanilla. Show odds before targeting. Reserve psychic sensitivity for mental effects.
- Only one concentration effect per caster across classes. After actual injury, test CON against the greater of 10 or half the damage rounded down, once per attack. End on death, downing, Rage, intentional dismissal or failed check. Transient map-bound effects end when the caster leaves the map. No checks for absorbed hits. Do not erase the previous spell on a canceled replacement.
- Prepared spells change outside combat after a long rest. Learning choices remain available until spent. A newly granted domain spell is always prepared and does not use a normal preparation choice. Access to spells, prepared lists, slot capacity and remaining casts must be visible separately.

| First spells | Purpose and test |
|---|---|
| Fire Bolt / Scorching Ray | Preserve manual fire, real projectiles and friendly fire. One rank 2 slot buys the whole three-ray cast. Each higher rank adds a ray. |
| Mage Armor | One rank 1 slot for the existing 30-point ranged barrier lasting six colony hours. Clothing and armor allowed. A shield belt suspends the barrier. No stacking or recharge by re-equipping. |
| Shield | Optional armed reaction to an eligible incoming attack. One rank 1 slot creates a brief barrier before damage. Check ordinary barriers first. |
| Haste | Rank 3 concentration, 20 s. Double movement and global work speed. Halve aim delay and weapon recovery. Keep reloads and burst timing. Measure actual attack and production throughput. |
| Bless | Rank 1 concentration. Select up to three allies for a short accuracy bonus. Define a shared accuracy-buff category with Guided Strike, strongest only. |
| Healing Word / Cure Wounds | Fast limited ranged aid versus stronger touch healing. Treat eligible injuries, never recreate a missing limb or erase a chronic disease through ordinary healing. |
| Misty Step | Rank 2. Select a visible, walkable, unoccupied cell within 10 cells. Validate destination again on release. |
| Fireball | Rank 3. Manual ground target. Preview a 4.9-cell blast and ignition risk. Walls and collateral follow the explosion resolver. No automatic ally immunity. |

## Spending and recovery

Keep one authoritative balance per resource. Never give each maneuver its own copy of the same four dice. Store spent amounts, recharge progress, next-use ticks and current effect owners with the pawn. Recompute capacity from class rank, attributes and choices. A temporary modifier expiring must not refill spent charges.

- Short rest in the first prototype means 2,500 consecutive ticks without hostile activity, below a combat alert for that pawn, and resting or doing recreation. It may trigger once per 15,000 ticks. An interrupted rest resets its progress. No mandatory manual Rest button.
- Long rest follows the existing accumulated 10,000 sleeping ticks or one-day fallback from first expenditure for sleepless pawns. Limit a long refill to once per 60,000 ticks. A long rest includes short-rest recovery once. No rebuild, caravan transition, downing, save/load or level-up refill. Show progress and the reason a clock is stopped.
- An action checks legality at selection, reserves only when the job starts, then rechecks resources, equipment, range, sight, allegiance and target at release. Cancel before release frees the reservation. A miss after release costs the use. Save the job and reservation together. Release orphaned reservations on load. A new order cannot double-spend the last slot.
- Reactions use deterministic priority. Block immunity and existing shields first, then a chosen reaction, then damage and any concentration check. Only spend on an effective trigger. Never interrupt the player with a modal question for every bullet. Defaults for limited resources are off. Later policies can include minimum damage, priority, reserve last use and allowed targets. General AI casting is a later feature.

## Implementation notes from the installed game

Inspected stock Core and expansion definitions under Data/*/Defs/AbilityDefs plus public types in the shipped Assembly-CSharp.dll. The following are reference points, not assets to redistribute. Core-only compatibility remains the default. Use expansion hooks when active without requiring a psycaster implant, xenogene, ideology role or anomaly status for a class ability.

| Local example | Observed behavior or setting | RimDND use |
|---|---|---|
| Core AbilityTouchBase, CastAbilityOnThing and CastAbilityTouch jobs | Configurable cast verbs, jobs and capacity checks | Share targeting, movement and interruption rules with the game. |
| Royalty Stun, Skip, BulletShield | 0.25 s warmup on Stun, a selected destination on Skip, a spawned area shield with a 4.9 radius | Short control, two-stage teleport, persistent area objects. Keep neural heat and psyfocus on psycasts. |
| Biotech AnimalWarcall, Coagulate | Two independently cooling charges on AnimalWarcall, touch targeting for Coagulate | Charge feedback and range handling. Shared dice and slots still need a common owner. |
| Anomaly GhoulFrenzy, UnnaturalHealing | Noninterrupting self-cast with a timed hediff, and a 4.5 s touch warmup on healing | Rage while fighting and interruptible major healing. |
| Ideology CombatCommand, MarksmanCommand | Radius-based ally buff, self-applied aura condition | Guided Strike and paladin auras. |
| Odyssey LaunchFragGrenade | Projectile delivery with a targeted cell | Ballistic area spells with real impacts. |

### Proposed code boundaries

1. Give each unlocked action a stable definition. Record source unlock, tags, resource key, targeting, timing, effect components, UI art and automation permissions. A technique can be magical without counting as a spell for Rage or resource rules. Derive unlocks from the class build. Store acquisition choices separately from transient combat state.
2. Use Core AbilityDef, Ability, Verb_CastAbility and CompAbilityEffect where supported. Check the installed public Pawn_AbilityTracker.GainAbility / GetAbility / RemoveAbility methods. Reconcile only RimDND-owned definitions at change or load. Try overriding Ability.GetGizmos on RimDND abilities for custom presentation. Route target orders to QueueCastingJob and the appropriate Activate overload. Confirm job and tracker behavior in the game before migrating all commands.
3. Keep OriginComp as the saved resource owner. Replace the one-timer-per-class arrays in HeroPowers.cs with stable action IDs. Use native cooldowns when an ability owns them, external state for shared pools, never two simultaneous cooldown owners. The tray can initially wrap existing ClassPowers.cs and HeroPowers.cs commands. One command factory must serve favorites, tray and eventual AI. Do not hide another mod's gizmos.
4. Implement timed pawn conditions with hediffs where injuries, inspectability or persistence matter. Use short-lived map objects for walls and fields, projectiles for flight and custom code for reactions. Cache aura membership locally every 15–30 ticks, expire on death or departure, and invalidate only affected stats. Never scan the map every frame for every spell.
5. Derive preview and execution from one target validator and cost quote. Use one cast ID for all rays of a spell, one attack ID per swing or burst and one reaction decision per relevant event. Associate combat credit with the actual caster. Preserve the existing XP system. A later support-credit pass can recognize beneficial effects on participants.
6. Convert old starter Wizard charges conservatively. An active ward retains its amount and expiry. Track old spent charges as a temporary shared debt against rank 1/2 casts until the next long rest if their exact source cannot be reconstructed. Honor existing power cooldowns as locks until they expire. Allow a running legacy Surge to finish once. Clear old state only after a successful migration. Persist stable IDs, limits spent, deadlines, toggles, favorites, learned lists, effect ownership and casts in flight. Loading twice must be idempotent.

### Hardest technical question

A noninterrupting self-cast does not establish that a pawn can swing while already recovering. Probe Pawn_MeleeVerbs.TryMeleeAttack, the equipped Verb.TryStartCastOn and stance handling on an isolated pawn. Record job, stance, remaining recovery, burst state and attack times before and after the bonus action. An ordinary swing scheduled for tick 180 must remain due at 180 after an extra swing at 60. Never clear a pawn's entire busy stance, duplicate a projectile impact, skip ammunition checks or directly forge weapon damage. If a weapon cannot safely make an independent attack, visibly disable that variant with a reason. Test an explicitly labeled recovery-shortening alternative before supporting such weapons. Global patches are a last resort.

### Milestones and acceptance

1. **Tray and resources.** Wrap existing powers. Verify 30+ commands with three favorites, valid/disabled feedback, stack counts and no duplicate vanilla buttons. Test Core alone, each expansion, then combined. Confirm no missing Def references.
2. **Martial proof.** War Priest, Action Surge, Guided Strike, Rage, Parry and Precision Attack on a mixed pawn. Test target moving, stun, downing, switching a weapon, enemy death before release, cover, melee recovery, a firearm mid-burst and a pacifist. Verify one charge for one committed action. A blocked action spends zero.
3. **Spell proof.** Upgrade the existing three Wizard spells. Add Haste, Shield and a touch heal. Test shared slots, partial sleep, rest cooldown, multiclass access, caravan return, neutral settings, concentration replacement, same-tick reactions racing for the last slot and a canceled upcast. Test disabling a reaction during projectile flight.
4. **Scale.** Add one example of each missing delivery type. Test two aura sources, moving allies, hit attribution, saved mid-warmup and mid-effect games, target death during load and a large raid. Profile before expanding the catalog. Then iterate by the [class plan](ClassActions.md).

### Rules references

- The [2024 class rules](https://www.dndbeyond.com/sources/dnd/br-2024/character-classes) inform class resources, rest patterns and feature identity. The [multiclass rules](https://www.dndbeyond.com/sources/dnd/br-2024/creating-a-character) inform spell access and slot budgets.
- The supplied [War Domain reference](https://dnd2024.wikidot.com/cleric:war-domain) distinguishes the War Priest and Channel Divinity pools. The [Battle Master reference](https://dnd2024.wikidot.com/fighter:battle-master) informs learned choices and die progression. The timings, range, aura, deterministic damage and recovery conversion are RimDND proposals.
