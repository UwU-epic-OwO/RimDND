# Transformations

A transformed pawn keeps its identity, faction, mind, health records and inventory. The active body provides its own sprite, portrait, ability scores, movement profile, natural attacks and vitality. The character sheet shows those scores and the remaining vitality. Origins still shows the original scores. Spend ability points after reverting.

## Choosing a body

Use **Martial → Wild Shape** from Druid 2. Picking a beast consumes one charge. Automatic Wild Shape remembers the last successful choice. Its first choice is a timber wolf or a grizzly once available. Wild Shape lasts one colony hour and needs no concentration. Druid 18 grants Beast Spells during Wild Shape only.

| Form | Druid | Moon | Base vitality |
|---|---:|---:|---:|
| Hare | 2 | 2 | 6 |
| Timber wolf | 2 | 2 | 28 |
| Muffalo | 2 | 2 | 44 |
| Cougar | 4 | 2 | 38 |
| Grizzly | 6 | 3 | 58 |
| Warg | 6 | 3 | 46 |
| Rhinoceros | 8 | 5 | 78 |
| Elephant | 10 | 7 | 90 |
| Megasloth | 12 | 9 | 104 |
| Thrumbo | 16 | 13 | 150 |

Wild Shape adds one vitality per Druid level, or three for Circle of the Moon. Switching to a beast stows the equipped weapon in inventory. The same item returns if still present, usable and the equipment slot is free. A weapon sold, dropped or taken while transformed stays with its new owner. Equipment, implants and apparel remain real items. Ordinary RimWorld effects from the underlying anatomy, gear, genes or health conditions can still apply.

## Spells

All transformations in the spellbook require concentration. The duration is one colony hour unless noted. Use **Revert** for your own form or release the spell in the caster’s Spells tray. Hostile Polymorph cannot be dismissed by its victim.

| Rank | Spell | Rules |
|---|---|---|
| 2 | Alter Self | Take a human guise with 36 vitality and human physical scores. Keep mental scores and training. |
| 3 | Gaseous Form | Touch an ally or yourself. Gain 20 vitality, resistance to physical damage and a movement base of 6.5 cells/s. Avoid traps. No attacks or spells. Vanilla pathfinding still applies. |
| 4 | Polymorph | Replace all six scores with a beast’s. Suspend class actions and class stat bonuses. Enemies make a Wisdom save. |
| 9 | Shapechange | Keep mental scores and training. Change bodies every six seconds. Vitality can only decrease and the original deadline stands. |
| 9 | True Polymorph | Replace all scores for up to 24 colony hours. Choose a creature, including a human who can use the subject’s training. Hostile creatures make a Wisdom save. Creature targets only. |
| 9 | Power Word Kill | At 100 vitality or less, kill the original creature outright. Otherwise deal 45 base necrotic damage. Death Ward negates one use. Hover over a valid target to preview the result. |

Power Word Kill and Power Word Stun use the current form’s remaining vitality. For an untransformed creature, start with 50 × health scale. Add internal class hit points, including Tough and the Boon of Fortitude. Add the Constitution modifier for each level, with a minimum gain of one point per level. Multiply by RimWorld’s overall health percentage and round up. Constitution does not grant another damage reduction through this calculation.

A level 20 Wizard with Constitution 12 has 152 vitality at full health. Tough raises that to 192. At half health those values fall to 76 and 96. A healthy Wizard with Constitution 10 and no durability feats has 132 vitality. At level 1 that Wizard has 56, up from 50 before training. Unclassed creatures retain 50 × health scale × current health fraction. The preview can change during warmup. The outcome is checked at release.

## Damage and recovery

1. Apply damage defenses and eligible wards. A transformed body absorbs wound damage with its own vitality. Damage can break concentration.
2. At zero vitality, shed the body. Excess damage passes into the next body. Only the remainder reaches the original anatomy.
3. Polymorph can cover Wild Shape. The underlying form keeps its injuries and its timer continues. Other nested transformations are rejected.
4. A real downing from illness, pain, blood loss or excess injury ends all forms. The pawn stays down if the underlying condition warrants it. An outright death leaves the original corpse. Leaving the map ends transformations.

Wounds, diseases and other health effects on the original pawn continue to exist. Changing form never performs a medical cure or replaces a missing body part. The work and combat restrictions cover vanilla systems and RimRealms abilities. Third-party verbs, implants and custom jobs may require individual compatibility checks.

## Adding creatures

A future monster can call `pawn.GetComp<OriginComp>().AssumeInnateForm("Human", durationTicks)` and `DismissForm()`. The caller controls costs and AI. An innate human guise supplies the speech and gestures needed by an otherwise nonhuman caster. It does not teach spells or assign a class.

An animal ThingDef with adult graphics and natural melee tools can opt into the selection menu. Add a mod extension under its existing `modExtensions` list, for example

```xml
<li Class="RimDND.FormProfile">
  <vitality>130</vitality>
  <wildRank>0</wildRank>
  <beast>false</beast>
  <canCast>true</canCast>
  <scores><li>22</li><li>12</li><li>19</li><li>16</li><li>14</li><li>18</li></scores>
</li>
```

Scores are STR, DEX, CON, INT, WIS and CHA. Omit them to use the species template. Set beast to false to restrict the form to Shapechange, True Polymorph and innate use. A wildRank of zero excludes the form from Wild Shape. The canCast flag supplies spell components for innate forms and Shapechange. Polymorph into an animal always blocks casting.
