# Optional integrations

These are backlog items. The current build adds no dependencies on these mods.

## Combat Extended

Check the installed version’s melee critical hit API. Let Champion’s Improved Critical and Superior Critical widen its critical window, with one outcome per strike. Keep the Core fallback when the hook is absent. Test parries, armor penetration, shotgun pellets, deflections, damage from spells and follow-up attacks. A single attack must not count twice because two mods report a hit.

## Giddy-Up

Let Faithful Steed summon a mount the rider can actually saddle and ride. Reuse the summon ownership and death rules. Check safe dismounts on expiry, caravan transitions, map departure, incapacity and save loading. Remove the current movement and carrying bonus while a real mount supplies it.

## Humanoid Alien Races

Check existing race and backstory inference first. Exercise generated attribute baselines, race restrictions, spell components and healing on alien bodies in a separate test profile. Add a targeted compatibility patch only where the common pawn APIs fall short.

## Classed raiders

Power Word Kill is reserved for manual player casts. Exclude it from enemy loadouts and automatic choices. A future lich encounter could have an explicit exception after separate design and playtesting.

Keep hostile control separate from player preferences. The current automatic actions require a drafted player pawn. A future combat controller should supply its own known spells, resource budget and target choices. Reuse target validation, time limits, concentration checks, payment and the actual effect code. Do not issue player targeting commands or use a colony’s materials on behalf of another faction.

Test a hostile caster against a player group with friendly fire, partial cover and changing sight lines. Include a melee defender with a shield, multiple enemy healers competing for one casualty, retreat and surrender, and a raid whose caster has exhausted all spell slots. Measure expensive target scans with many simultaneous casters.
