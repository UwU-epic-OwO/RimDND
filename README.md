# RimDND — Attributes and Classes

RimWorld 1.7.5041, Core only. Enable **RimDND — Attributes and Classes** in Mods, restart, then select a pawn on a map and open **Attributes**. The package ID is unchanged. Make a backup before testing on a long-running save.

## Wizard interface preview

Enable developer mode, open the class planner on a free colonist and choose **DEV Wizard preview**. This opens a separate sample character, Ilyra Vale. Try Wizard 8, choose two attribute points or a feat, then visit Attributes, Spellbook and Overview. The preview uses temporary data. Closing the preview discards it. Nothing is written to your pawn or save.

[Level up](Screenshots/WizardLevel.png) · [Attributes](Screenshots/WizardAttributes.png) · [Learn spells](Screenshots/WizardLearn.png) · [Spellbook](Screenshots/WizardBook.png) · [Overview](Screenshots/WizardOverview.png)

## First class playtest

Select a free humanlike colonist on a map and use **Choose class**. The first level is free. Pick a training and, for Fighter, a style. Confirm one permanent level or cancel to discard the preview. The planner opens from the character sheet at any time. In Classes only mode an unclassed colonist uses the command at the bottom of the game screen.

| Class | Rank 1 | Rank 2 | Rank 3 |
|---|---|---|---|
| Fighter | Archery, Dueling or Defense | Action Surge | Champion grants 10% more melee damage |
| Wizard | Fire Bolt and Mage Armor | Arcane Recovery | Evocation adds 2 damage per spell hit and unlocks Scorching Ray |

- Use the left list to choose your first class. On later levels, the planner continues the last class and opens its next decision or automatic rewards. If that class is capped, choose another class explicitly or cancel to bank XP.
- Click **Change class** to switch. For a Fighter, choosing a style opens training when needed. Revisit a choice from the bottom-left summary or its pending feature on the right. The window keeps separate drafts until closed. Confirming spends XP and commits only the pending level.
- The right table lists character levels in order. The numbered crest marks the current level. Click a feature to inspect it or a number to scroll to that level. Predictions continue the selected class. Click a future class name to plan a switch, or choose **Continue previous class** to remove that switch. Anything beyond a playable rank is marked **Proposed**.
- **Compare classes** shows class ranks 1–20 independently. The emerald marks an ability score improvement (ASI) or feat, crossed swords mark Extra Attack, and blue crystals mark new spell slot tiers. Ranks above 3 are design proposals. **Back to build** returns to your pending choices.
- Each class currently stops at rank 3. A second class grants training at its own third level. You can bank XP while waiting for more ranks in a single class.
- Every 250 game ticks, a colonist performing a work assignment, hauling, rescuing or tending earns 2 XP. Recent hostile combat earns 5 XP instead. The daily limit is 240. Leveling spends 600 times the current character level. For a quick playtest enable developer mode and use **DEV +level XP** in the planner.
- Action Surge boosts global work speed by 50% and cuts melee and ranged cooldowns and aiming delay by 35% for ten normal-speed seconds. It recharges after six colony hours.
- Fire Bolt and Scorching Ray are manual shots at a visible pawn within 24 cells. Both can strike allies and ignite targets. They share a five-second cooldown. Fire Bolt is free and uses Intelligence. Scorching Ray costs two slots and launches three shots.
- Mage Armor costs one slot and absorbs 30 ranged damage for six colony hours. Ordinary armor is allowed. A shield belt suspends the barrier. Arcane Recovery restores one spent slot once per rest cycle. Wizards have 2, 3 or 4 slots. Spent slots refill after four accumulated hours asleep on a map or one day from first use on the next map update.
- This build uses one pool of spell charges. Spell preparation, ranked slots, feats, additional classes, enemy progression and advanced levels remain future work. No new class is assigned automatically.

[First class](Screenshots/ChooseClass.png) · [Fighting style](Screenshots/Style.png) · [Fighter training](Screenshots/Fighter.png) · [Wizard](Screenshots/Wizard.png) · [Multiclass planner](Screenshots/Multiclass.png) · [Class paths](Screenshots/ClassPaths.png) · [Automatic gains](Screenshots/Automatic.png) · [Pawn commands](Screenshots/Powers.png)

## Attributes

- Select an ability to see the stat changes it contributes to. Shared effects show the combined adjustment from all relevant abilities. Hover a row for the source and formula. Accuracy ratings feed RimWorld's own probability curves. Percentage points (pp) modify a threshold directly.
- **Origins** shows the natural roll and background contributions, capped at +3 per score. Adult backgrounds can be added later. An existing pawn gets an origin on first use. Scores are saved with the pawn.
- **All effects** lists the stats touched by the six abilities. Change shows the combined attribute adjustment before vanilla limits. Current shows the in-game value including other modifiers. Green means beneficial, red means detrimental. For example, less time between attacks is beneficial. Vanilla skills and passions remain on the Bio tab.
- Click an origin row to jump to its ability.
- **Options → Mod settings → RimDND** offers Living world, Neutral (all 10s, retain class effects) and Classes only. The exclusion field accepts comma-separated race ThingDef names. Mode changes preserve origins.
- Choose a sheet theme in the same settings. **Moonrise** is the default. **Ember** uses a sunset citadel and bronze trim. **Classic** keeps RimWorld's plain dark panels. The choice applies to every pawn and has no gameplay effects.
- Major effects improve at even scores. STR 14 and 15 both grant +28% melee damage, while STR 16 grants +48%. Minor effects such as carrying capacity improve at every point. Existing saves keep their rolled abilities and use the new effect schedules.

Humanlike pawns use the same starting distribution regardless of faction. Core animals use species templates and individual variation. Their ordinary stat changes are measured against their own template. Unmapped nonhuman creatures default to neutral. The interface currently uses English labels alongside localized vanilla names.

## In-game screenshots

![Strength and combined effects](Screenshots/Strength.png)

[Ember](Screenshots/Dexterity.png) · [Classic](Screenshots/Classic.png) · [Origins](Screenshots/Origins.png) · [All effects](Screenshots/AllEffects.png) · [Animal origins](Screenshots/Animal.png)

The development build supports `-rimdndscreens` with a dedicated test profile containing an autostart colony. It pauses the simulation, selects a colonist, captures four PNGs and an optional animal sheet in the profile directory, then exits. This flag has no effect in the release build.

## Build and verify

Use PowerShell and a .NET SDK (8 or newer). Run `./Build.ps1` to compile the release DLL against the local game. Pass `-GameDir` for another install. Run `./Tests/Check.ps1` in a fresh PowerShell 7.6 process for the assembly and definition checks. Use a new process after rebuilding to avoid reusing the previously loaded DLL.

Deploy **About**, **Assemblies**, **Defs**, **Languages** and **Textures** under one RimDND mod folder. Keep the project and test profiles outside the game's Mods directory. No Harmony or DLC dependency. Run `./Tests/Progression.ps1` in a separate PowerShell process for XP, training, saves and all 20 possible full builds.

`Build.ps1 -Smoke` writes a separate development DLL to Tests/Probe. The probe is for an isolated test profile only. With the explicit -rimdndprobe argument it opens the sheet, writes a test save and exits. Never ship that DLL. See DESIGN.md for balancing assumptions and planned features.
