# Typed resistance and immunity

A hit passes through typed protection before finite wards and reactions. Matching immunity cancels damage. Otherwise one or more matching resistances halve the hit once. Ordinary armor, general incoming damage, Constitution and hit dice remain separate.

## Sources

* Rage halves bludgeoning, piercing and slashing damage. Bear adds acid, cold, fire, lightning, poison and thunder for the same duration. Avatar of Battle grants physical resistance permanently.
* Elemental Affinity uses fire and Fiendish Resilience uses piercing, including bullets. These are fixed choices to preserve saved class decisions. Psychic Defenses protects against psychic damage and Radiant Soul against radiant damage. Aura of Warding protects its owner against necrotic, psychic and radiant damage.
* Spell Resistance applies to tagged spells. Nature's Ward grants poison damage immunity. Protection from Poison grants poison resistance. Immunity gain still affects disease progression.

## Attribution

Direct effects and pulses scope a spell ID to one matching victim, instigator and wound type. Arcane bolts save the spell ID alongside their existing launcher and damage data. Legacy bolts default to Fire Bolt. A missing launcher does not remove spell attribution. Field IDs and prayer timers reconstruct pulse identity on load. Existing concentration termination rules still apply.

A beam is radiant only when a matching spell labels it. Steel Wind Strike and Spiritual Weapon deal force damage. Flame Strike scales equal fire and radiant components individually before passing a single burn wound to armor and reactions. Ground fires and subsequent burns use ordinary fire rules. Stuns, ignition, healing prevention and unrelated health conditions keep their own rules. Cloudkill checks the remaining toxic exposure after vanilla protection and avoids halving it twice. Nature's Ward blocks Cloudkill exposure without preventing food poisoning or fallout.

A mod can add a family to a DamageDef using its modExtensions list. Use one DamageFamily value per wound. For example,

```xml
<modExtensions>
  <li Class="RimDND.DamageFamilyExtension">
    <family>Lightning</family>
  </li>
</modExtensions>
```

Unknown damage definitions remain unchanged. ResistanceChecks covers inactive and active Bear, multiclass overlap after progression reload, mixed damage, tagged pulses and projectiles without a source, unmapped beams, mod mappings and poison overlap. Live projectile save/load, source death during flight and secondary ignition still warrant in-game verification.
