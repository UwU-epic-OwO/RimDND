# Class actions • Conversion plan

[System draft](Abilities.md)　·　[Installed class guide](../CLASS_GUIDE.md)

These are proposed playable interactions for the current twelve classes and 48 subclasses. Each row names a representative feature to convert first. It is a backlog, not an assertion that every named behavior exists in the game or maps to one printed rule. Keep passive benefits when they are genuinely passive. Remove temporary stand-ins only when the corresponding action works. All swaps preserve acquired class ranks and picks.

## Martial and hybrid classes

| Class | First actions and common resource | First conversion in each subclass |
|---|---|---|
| Fighter | Second Wind heals self from its own uses. Tactical Shift adds a reposition option. Action Surge has its own pool. Indomitable arms a save retry. | **Champion** keeps improved critical outcomes passive. **Battle Master** spends shared dice on attacks, defenses and orders. **Eldritch Knight** recalls a bonded weapon and weaves a cantrip into a weapon sequence. **Psi Warrior** spends energy dice on a protective reaction, force strike or telekinetic move. |
| Barbarian | Rage uses scale with class rank. Reckless Attack is a stance with incoming risk. Brutal Strike trades accuracy for a selected rider. | **Berserker** attaches Frenzy to the first qualifying hit in each interval. **Wild Heart** selects a beast aspect on entering Rage. **World Tree** pulls a target to a legal adjacent cell. **Zealot** spends healing dice and gets a limited emergency survival reaction. |
| Monk | Focus points equal class rank. Spend on Flurry, Patient Defense or Step of the Wind. Offer a free Deflect Attacks reaction, with optional paid redirection. | **Warrior of Mercy** chooses a healing or harmful touch. **Warrior of Shadow** steps between dark cells. **Warrior of the Elements** arms reach and elemental strikes. **Warrior of the Open Hand** adds shove or stagger to Flurry. |
| Rogue | Cunning Action offers a quick dash or evasive retreat. Sneak Attack checks an opening once per interval. Cunning Strike trades part of the bonus for a rider. | **Thief** gets quick item use with an actual inventory check. **Assassin** retains an opening strike trigger. **Arcane Trickster** targets a nearby object with a spectral hand. **Soulknife** throws psychic blades or spends energy dice to teleport to a valid cell. |
| Ranger | Hunter’s Mark can use a free class use or slot, with manual transfer. Tireless restores endurance. | **Beast Master** orders a bonded companion to engage, guard or return. **Fey Wanderer** redirects a resisted fear or charm. **Gloom Stalker** spends Dreadful Strike uses on a selected hit. **Hunter** reads the marked target’s defenses and selects an attack rider. |
| Paladin | Lay on Hands has a divisible five-points-per-rank healing pool. Arm Divine Smite with a slot ceiling, spend only on a qualifying hit. Keep auras passive. Paladin Channel Divinity has its own recharge. | **Oath of Devotion** empowers the current weapon. **Oath of Glory** grants nearby protection after a smite. **Oath of the Ancients** restrains nearby enemies with roots. **Oath of Vengeance** marks one foe for focused attacks. |

## Full casters and pact magic

| Class | First actions and common resource | First conversion in each subclass |
|---|---|---|
| Cleric | Channel Divinity starts with two uses. Divine Spark heals or harms one target. Turn Undead uses explicit creature tags. Divine Intervention opens a legal spell shortlist. | **Life** distributes a finite healing budget to injured allies. **Light** arms Warding Flare against an incoming attack. **Trickery** places a decoy with a controlled swap. **War** has separate War Priest uses and Guided Strike from the cleric pool. War God’s Blessing later adds two alternative Channel Divinity casts. |
| Druid | Wild Shape spends form uses. Choose a movement, combat or utility profile. Keep the existing pawn, injuries and equipment identity. Wild Companion draws from the same pool. | **Land** calls a small nature burst with a healing center. **Moon** gains tougher combat forms. **Sea** summons a mobile storm with a controlled push. **Stars** spends a shape use for Archer, Chalice or Dragon stance. |
| Bard | Give an ally a Bardic Inspiration charge, limited by the bard’s Charisma pool. Use it on a selected action or an armed eligible event. Recharge changes with Font of Inspiration. | **Dance** converts inspiration into quick ally movement. **Glamour** offers a group retreat and short protection. **Lore** spends a reaction on Cutting Words. **Valor** lets the recipient consume inspiration on a weapon hit or defense. |
| Wizard | Learn through a spellbook, prepare a subset and recover selected spent ranks through Arcane Recovery. Show remaining recovery capacity. | **Abjuration** accumulates a ward and can project it to an ally. **Divination** stores limited favorable or unfavorable outcomes for saving throws. **Evocation** can exclude selected allies from a blast, with separate ignition warnings. **Illusion** places a temporary decoy and can reshape it. |
| Sorcerer | Innate Sorcery starts a casting stance. Spend Sorcery Points on metamagic attached to the chosen spell. Font of Magic converts resources at explicit rates. | **Aberrant** offers psionic payment on eligible spells. **Clockwork** arms a reaction against a hostile advantage. **Draconic** activates flight or a terrain-crossing move on supported maps. **Wild Magic** presents Tides of Chaos and a visible surge condition. |
| Warlock | Pact slots recharge on short rest. Invocations modify eligible actions. Magical Cunning recovers pact capacity. Each Mystic Arcanum has a distinct long-rest use. | **Archfey** selects a rider for a limited teleport. **Celestial** allocates Healing Light dice to a visible ally. **Fiend** arms a limited saving throw boost. **Great Old One** links minds with a target and enables a focused psychic assault. |

## Delivery order

1. Weapon attacks, stances, shared charges, defensive reactions and temporary targeting modifiers. Prove them with Battle Master, War Cleric and Barbarian.
2. Projectiles, wards, concentration, healing, multi-target selection and area preview. Migrate Wizard first. Reuse those primitives for smites, inspiration, monk attacks, cleric healing and sorcery.
3. Movement and terrain validation, forms, companion orders, summons and decoys. Every temporary map object needs an owner, expiry, map exit policy and cleanup on load.
4. Add advanced automation after manual play reveals which commands players repeat. Preserve the same resource and targeting checks for automation, hostile AI and manual actions.

**Dependencies to resolve before promising a full conversion.** Mind-affecting powers need clear immunity and faction consequences. Teleports must respect roofs, doors and map boundaries appropriate to each action. Weapon reactions need a reliable attack identity. Effects requiring an actual missed projectile, such as a literal Guided Strike rewrite, stay approximated until there is a safe event to observe. No automatic attack may consume resources on a friendly target.
