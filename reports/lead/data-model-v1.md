# Data model v1 (Lead, 29 Dec 2026) — for the director to correct

Rule (director, 29 Dec): a new system is built for the whole game. One kind of thing, with parts it switches on. A part is a tab; a thing without a row in a tab does not use that part. Parts are added at their first real use.

Decided so far: parts not types; modifiers rolled on finds and changeable at a bench; buildings plain; damage kinds bullet / blast / cut / crush; critical by aim; noise is a stat; rarity Normal 0 lines, Rare 1-2, Special 3-6, Unique fixed.

## Tab THINGS (every thing has one row)
id | name | tier 1-8 | weight kg (ONE real weight per thing, director 29 Dec; small ingredients do not burden him, hauled things do) | stack | carried (pack / hands / hauled / fixed) | model | icon | sound set

## Part tabs (a row only if the thing uses the part)
| Part | Columns | Used today by |
|---|---|---|
| Held | grip, second hand, where it stows, clip set | rifle, axe |
| Attack | shape (projectile / blast / slash), damage kind, damage, per second, range, spread, weak-point x, stagger, noise, stamina per use, magazine, ammo id, reload s, mod slots | rifle, pistol, launcher, axe, later pick |
| Work | job (dig, raise, level), speed, stamina per use | shovel |
| Consumable | effect (stat, amount, seconds), uses, use seconds, use action | injector, food, match, flashbang |
| Equipment | slot, stats it gives | coat, suit, pack, snowshoes, climbing gear, lamp |
| Fuel | energy per kg, lights from (match / flame only), liquid yes/no | twig, stick, log, oil |
| Placeable | footprint, snap kind, health, material, shelter share, needs under it | wall, floor, roof, stair, bench |
| Processor | recipe group, speed, needs (fuel / nothing), module slots (0 for now) | bench, later smelter |
| Container | slots, most kg, accepts | pack, sledge, locker, ammo case |

Lead's change to the first list: Weapon and Tool are ONE part, Attack. With damage kinds and the health rule, an axe and a rifle differ only in numbers. Work is left for jobs that are not damage (shovel).

## Shared tables (built once)
| Table | Columns |
|---|---|
| STATS | id, name, unit, where shown. Body: health, stamina, warmth, carry kg, speed, snow slow, climb. Plus every Attack and Equipment number above. |
| MODIFIERS | id, stat, flat or percent, lowest and highest per tier, fits (which part or slot), how common |
| MODS (decided 19 Dec) | id, fits shape, what it changes, its drawback |
| SLOTS | owner (body / weapon / vehicle / building), slot name, accepts. Body: body, back, feet, climbing, lamp, weapon 1, weapon 2, quick use |
| MATERIALS | id; share of harm taken from bullet, blast, cut, crush, heat; density; heat numbers (takes, holds, loses, what happens at which temperature); hit sound and debris (what a hit on it sounds and looks like, NOT kinds of harm). Wood, rock, ore, ice, machine, snow |
| RECIPES | id, inputs, outputs, made where (hand / bench / in place), seconds, tool needed, unlocked by |
| RESOURCES | id, material, health from (thickness or fixed), gives (loot id), comes back yes/no | tree, rock, ore, wreck plate |
| LOOT | source, tier, thing, count, chance, rarity odds |
| ENEMIES | type id, tier, health, speed, senses, attack, material, drops (loot id), behaviour parts |
| WAVES / PATROLS | which enemy type, count, when, route |
| ZONES | id, rule (far, high), wind, trees, resources, loot, enemy types |
| KEYS | action, key, shown as |

## The one formula
final = (base + all flat) x (1 + all percent added together). Damage taken = damage x the target material's share for that kind.

## Order of building
0 table reader (office) · 1 THINGS · 2 RECIPES · 3 STATS + MODIFIERS · 4 Held + Attack, ammo as a thing · 5 ENEMIES · 6 LOOT + Container · 7 Placeable (one building system) · 8 ZONES. KEYS at any time.

## Open, for the director
1. Body slots: body, back, feet, climbing, lamp, two weapons, one quick use. Right?
2. Does a tool wear out? (19 Dec: guns do not. The axe has a durability of 120 in code today.)
3. Weapon and Tool as one Attack part: agreed?

## Closed by the director, 29 Dec
Body slots as listed. No durability on anything for now. Weapon and Tool are one part, Attack. One weight per thing, decided 29 Dec: "sticks ... are ingredients ... it shouldn't weigh the player. Only the hauling ... like log or rocks."

## Approved by the director, 29 Dec (later)
Every thing in the world has a material: items, trees, rocks, buildings, enemy armour. Heat is the fifth kind of harm beside bullet, blast, cut and crush. MATERIALS carries, per row: the share taken from each kind of harm, density, how fast it takes heat, how much it holds, how fast it loses it, and what happens at which temperature (catches, softens, melts, nothing). One weight per thing = volume x density. Built now: the heat rule for wood and rocks, with temperature. Built later with their features: burning buildings, melting in a furnace, enemy armour plates.
