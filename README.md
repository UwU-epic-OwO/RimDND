# RimDND — Attributes

RimWorld 1.7.5041, Core only. Enable **RimDND — Attributes** in Mods, restart, then select a pawn on a map and open **Attributes**. You can use an existing colony. Make a backup before testing on a long-running save.

- Select an ability to see the stat changes it contributes to. Shared effects show the combined adjustment from all relevant abilities. Hover a row for the source and formula. Accuracy ratings feed RimWorld's own probability curves. Percentage points (pp) modify a threshold directly.
- **Origins** shows the natural roll and background contributions, capped at +3 per score. Adult backgrounds can be added later. An existing pawn gets an origin on first use. Scores are saved with the pawn.
- **All effects** lists the stats touched by the six abilities. Change shows the combined attribute adjustment before vanilla limits. Current shows the in-game value including other modifiers. Green means beneficial, red means detrimental. For example, less time between attacks is beneficial. Vanilla skills and passions remain on the Bio tab.
- Click an origin row to jump to its ability. This build has no class selection, spellcasting or leveling yet.
- **Options → Mod settings → RimDND** offers Living world, Neutral (all 10s) and Classes only (fully inactive in this build). The exclusion field accepts comma-separated race ThingDef names. Mode changes preserve origins.
- Choose a sheet theme in the same settings. **Moonrise** is the default. **Ember** uses a sunset citadel and bronze trim. **Classic** keeps RimWorld's plain dark panels. The choice applies to every pawn and has no gameplay effects.
- Major effects improve at even scores. STR 14 and 15 both grant +28% melee damage, while STR 16 grants +48%. Minor effects such as carrying capacity improve at every point. Existing saves keep their rolled abilities and use the new effect schedules.

Humanlike pawns use the same starting distribution regardless of faction. Core animals use species templates and individual variation. Their ordinary stat changes are measured against their own template. Unmapped nonhuman creatures default to neutral. The interface currently uses English labels alongside localized vanilla names.

## In-game screenshots

![Strength and combined effects](Screenshots/Strength.png)

[Ember](Screenshots/Dexterity.png) · [Classic](Screenshots/Classic.png) · [Origins](Screenshots/Origins.png) · [All effects](Screenshots/AllEffects.png) · [Animal origins](Screenshots/Animal.png)

The development build supports `-rimdndscreens` with a dedicated test profile containing an autostart colony. It pauses the simulation, selects a colonist, captures four PNGs and an optional animal sheet in the profile directory, then exits. This flag has no effect in the release build.

## Build and verify

Use PowerShell and a .NET SDK (8 or newer). Run `./Build.ps1` to compile the release DLL against the local game. Pass `-GameDir` for another install. Run `./Tests/Check.ps1` in a fresh PowerShell 7.6 process for the assembly and definition checks. Use a new process after rebuilding to avoid reusing the previously loaded DLL.

Deploy **About**, **Assemblies**, **Languages** and **Textures** under one RimDND mod folder. Keep the project and test profiles outside the game's Mods directory. No Harmony or DLC dependency.

`Build.ps1 -Smoke` writes a separate development DLL to Tests/Probe. The probe is for an isolated test profile only. With the explicit -rimdndprobe argument it opens the sheet, writes a test save and exits. Never ship that DLL. See DESIGN.md for balancing assumptions and planned features.
