# RimDND — Attributes and Classes

RimWorld 1.7.5041, Core only. Enable **RimDND — Attributes and Classes** in Mods, restart, then select a pawn on a map and open **Attributes**. The package ID is unchanged. Make a backup before testing on a long-running save.

## Class progression

Select a free humanlike colonist on a map and use **Choose class**. The first level is free. Choose training and any class-specific options. Confirm to keep the level permanently. Later levels default to the last class. Use **Change class** to multiclass. A new class gains its own training at rank 3.

- All twelve classes share a 20-level limit. Each class offers four subclasses at its own rank 3. See the [class guide](CLASS_GUIDE.md) for individual benefits and decisions. Native skills, passions and origins stay intact.
- Click a named feature to inspect its effects. **Compare classes** shows independent ranks. Click future classes on the timeline to test a different route. Predictions do not spend XP. Grey reserved features have no effect.
- Training bonuses grow at ranks 5, 9, 13 and 17. Extra Attack divides melee and ranged cooldowns by the best unlocked multiplier. Multiple classes granting Extra Attack do not multiply it again.
- Spend two points per ASI on the Attributes page, up to 20 per ability. ASIs occur at class ranks 4, 8, 12 and 16, plus Fighter 6 and 14 and Rogue 10. Rank 19 leaves the epic feat open. Feats, ranked spell slots and spell-only features are deferred. Some caster branches have little or no immediate benefit.
- Every 250 ticks of qualifying work grants 2 XP, or 5 XP for recent hostile combat instead. Daily cap is 240. Each level after the first costs 600 plus 90 per previous paid level. Level 20 takes 26,790 XP, about 149 days at 180 XP/day. In developer mode use **DEV +level XP** for accelerated testing.
- Active powers appear as pawn commands. Wild Shape applies a temporary bear combat profile while keeping the pawn's race and graphics. Most passive features translate directly into vanilla stat modifiers. Enemy classes are outside this release.
- The original Wizard playtest still has Fire Bolt, Mage Armor and Scorching Ray. Fire spells can hit allies and ignite targets. Ordinary armor works with Mage Armor. A shield belt suspends it. Wizard charges remain a single pool.

[First class](Screenshots/ChooseClass.png) · [Subclass](Screenshots/Subclass.png) · [Maneuver](Screenshots/Maneuver.png) · [Spend points](Screenshots/SpendPoints.png) · [Overview](Screenshots/ClassOverview.png) · [Level 20](Screenshots/Level20.png) · [Compare classes](Screenshots/ClassPaths.png)

## Wizard interface preview

Enable developer mode, open the class planner on a free colonist and choose **DEV Wizard preview**. This opens a separate sample character, Ilyra Vale. Try Wizard 8, choose two attribute points or a feat, then visit Attributes, Spellbook and Overview. The preview uses temporary data. Closing the preview discards it. Nothing is written to your pawn or save.

[Level up](Screenshots/WizardLevel.png) · [Attributes](Screenshots/WizardAttributes.png) · [Learn spells](Screenshots/WizardLearn.png) · [Spellbook](Screenshots/WizardBook.png) · [Overview](Screenshots/WizardOverview.png)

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

Deploy **About**, **Assemblies**, **Defs**, **Languages** and **Textures** under one RimDND mod folder. Keep the project and test profiles outside the game's Mods directory. No Harmony or DLC dependency. Run `./Tests/Progression.ps1` in a separate PowerShell process for XP, training, saves and all 48 subclasses and mixed builds.

`Build.ps1 -Smoke` writes a separate development DLL to Tests/Probe. The probe is for an isolated test profile only. With the explicit -rimdndprobe argument it opens the sheet, writes a test save and exits. Never ship that DLL. See DESIGN.md for balancing assumptions and planned features.
