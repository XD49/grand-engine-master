# Ring 1 mechanics: every new mechanic, its reference and its first rule (DRAFT)

Written by the Lead on Tue 8 Dec 2026. Asked for by the director: "identify all new game mechanics; come up with a design for each, or just reference another game." It belongs to the week plan of 11 to 18 Dec. Every number is a starting value for the test. Walking speed is taken as 5 m a second.

## The list

| # | Mechanic | Copied from | New or changed |
|---|---|---|---|
| 1 | Warmth meter | Subnautica oxygen | Changed (a part exists) |
| 2 | Warmth upgrade | Subnautica oxygen tanks | New |
| 3 | Death and return | Valheim | Changed |
| 4 | Hand mining and the sack | Valheim | New |
| 5 | The sledge (our own slow hauler) | Our own; numbers checked against Valheim's cart | New |
| 6 | The field burner | Valheim campfire | New |
| 7 | Heat number and visits | Factorio pollution and biter attacks | New |
| 8 | What a visitor does | Factorio biters, our Siphon rules | Changed |
| 9 | Slow belts paid per tile | Factorio belts | Changed (numbers) |
| 10 | Many drills on a field | Factorio ore patch | Exists |
| 11 | Key part | Create blaze burner, Subnautica blueprints | New |
| 12 | Finding your way | Subnautica beacons | Nothing to build in ring 1 |
| 13 | Blizzard | Frostpunk storm | New, first to cut |
| 14 | Feedback for every mechanic | none | New (mockup level) |

## 1. Warmth meter (Subnautica oxygen)

In Subnautica oxygen is the leash: it counts down away from air, warns you twice, and refills at once when you surface.

- Full meter: 90 seconds in the open.
- Warnings at 30 and at 10 seconds: a sound and frost creeping in from the screen edges.
- Refill: 10 seconds near any heat source.
- Empty: health drains; dead in about 20 seconds.
- One bar on screen, nothing else.

## 2. Warmth upgrade (Subnautica oxygen tanks)

In Subnautica bigger tanks are the first thing you craft, and each one lets you go deeper. Ours is a heater worn on the back.

| Heater | Meter | How far out and back, with time to work | Made from |
|---|---|---|---|
| I (start) | 90 s | about 100 m | scrap pile |
| II | 150 s | about 250 m | smelted ore from the near field |
| III | 240 s | about 450 m | needs a ring 2 key part (not in the slice) |

- Heater II is in the slice. It is the reward for the hand and cart stages, and it lets the player look past the field.
- Rule for later rings: no heater alone reaches the next ring comfortably. A vehicle is a moving heat source, as the Seamoth carries air.

## 3. Death and return (Valheim)

- You wake at the base.
- Your sack lies where you fell and can be fetched. The cart stays where it stood.
- Nothing else is lost.

## 4. Hand mining and the sack (Valheim)

- Hold to mine: 3 seconds for one ore.
- The sack holds 10 ore. No weight system.
- With the item value idea, 10 ore is a useful amount: one trip buys a real thing.

## 5. The sledge (our own design; director, 8 Dec: "a very slow vehicle that carries a large amount of ore")

A heavy ore sledge on runners, pulled on a harness so the hands stay free. Each number is chosen for what it does to play:

| Number | Value | What it does |
|---|---|---|
| Load | 60 ore (6 sacks) | One trip buys a real thing (a heater, 15 tiles of belt). |
| Speed | 50% of walking (2.5 m a second) | The 80 m crossing takes 32 s instead of 16 s: twice as long in the open. |
| No running | always | You cannot flee with it. You choose: leave the ore or stand and fight. |
| Unhook | 1 s | Leaving it is a decision, not an accident. |
| Filling it | 2 s for one ore, about 2 minutes for a full load | Longer than the warmth meter, so the field burner becomes necessary. |
| Cost | 30 ore | Three hand trips. |

- A full trip is about 3 minutes for 60 ore. By hand the same ore takes 6 trips and about 6 minutes. So the sledge doubles the rate, and pays for it with exposure.
- The sledge is cold and gives no heat. Visitors ignore it.
- Lead's note for ring 2: the first real vehicle is the same idea with an engine, and an engine gives heat.

## 6. The field burner (Valheim campfire)

- A small heat source the player places.
- Warms a circle of 8 m and refills the meter.
- Burns 1 fuel every 2 minutes. Can be switched off.
- Heat number: 10.

## 7. Heat number and visits (Factorio pollution)

In Factorio every machine gives off pollution, and biters attack when enough of it reaches them. We copy that with heat.

| Machine | Heat number |
|---|---|
| Home heat source | 10 |
| Field burner | 10 |
| Drill | 15 |
| Smelter | 5 |
| Belt, wall, turret, chest, sledge | 0 |

- A site is all the machines close together. Its heat is the sum.
- Time between visits: 6 minutes, less 1 minute for every 25 heat, never under 3 minutes.
- Size of a visit: 1, plus 1 for every 15 heat.
- Examples: a burner alone (10) gives 2 visitors about every 5 and a half minutes. A burner and 4 drills (70) gives 5 or 6 visitors about every 3 minutes.
- A site with no heat gets no visits.
- **The home base is a site like any other (director, 8 Dec: "enemy come to home base too").** At the start (heat 10) it gets 2 visitors about every 5 and a half minutes; with two smelters (20) the same pair comes a little sooner. Visitors that drain the home heat source leave the base cold.

## 8. The enemy for this round: the director's rules (8 Dec)

The Lead's "Drinker" proposal (kneels, drains, leaves when fed) is withdrawn. Director: the fight was bland because the Siphon is not aggressive, "I don't even have to try to fight it". No Siphon-style enemy in a raid; a thing like that could exist later as a neutral creature, not a raid. The point of the enemy is to destroy the base, as in Factorio.

**His rules**

1. It destroys the nearest building. If two are at the same distance, it takes the one with more heat.
2. When a building is destroyed it explodes, and the enemy takes the energy from the explosion.
3. If the player is within range, they all attack the player.
4. It is fast. Slower than the player running, faster than the player walking while shooting. Running gains distance; shooting lets them close in.
5. Left unprotected, the base can be gone in one raid.

**Starting values (Lead)**

| Thing | Value |
|---|---|
| Player running | 6 m a second |
| Enemy | 5 m a second |
| Player walking while shooting | 3 m a second |
| Player with the sledge | 2.5 m a second (cannot escape; must unhook) |
| Range at which they turn on the player | 12 m, or when shot |
| Time for one enemy to destroy a building | 8 s for a small one, 20 s for the home heat source |
| Toughness | 5 pistol hits |
| Its hits | 4 kill the player |
| A raid ends | when every enemy is dead or every building of the site is gone |

- Raids are still drawn by a site's heat (section 7). Heat decides when and how many; once they arrive, rule 1 decides what they hit.
- One kind only in pass 1. **Four-legged (director, 8 Dec): "since they're quite fast, let's have them as four-legged something first."** The project has no four-legged model, so pass 1 uses a grey-box one built from plain boxes (a body, four legs that swing, one lantern). A real model is art work for after the test.
- The bunk's warm spot cannot be destroyed, so a lost base is not a dead end.
- Lead's proposals, not agreed: a destroyed building leaves a wreck that gives back half its cost; walls count as buildings, so a wall in front is hit first; the energy an enemy takes from an explosion shows as its lantern flaring and heals it a little.
- **Belts (director, 8 Dec, for the test): belts are destroyed too.** "Never try never know. We decide later. We might end up building a wall around it." A belt tile still gives no heat and calls no raid, but once a raid is there it is a building like any other. Starting value: 2 s to destroy one tile.
- **Walls are the player's own choice (director).** A wall means a bigger place to protect; ore further away means a decision about where to spend. Nothing forces a wall.

## 9. Slow belts paid per tile (Factorio)

- 4 ore for each tile of belt.
- Speed: half of today's belt.
- The run to the field is about 80 tiles, about 320 ore.

## 10. Many drills on a field (Factorio)

- Exists today. The field is made large enough for 4 to 6 drills.

## 11. Key part (Create, Subnautica)

- The slice ends on a recipe that shows one part the player has never seen.
- In the slice it cannot be found. The picture of the missing part is the pointer outward.

## 12. Finding your way (Subnautica)

- No map and no markers.
- In ring 1 the only guides are the glow of the base and the glow of the field burner through the fog. Nothing to build.

## 13. Blizzard (Frostpunk), first to cut

- A wind sound 30 seconds before.
- For 3 minutes: warmth drains twice as fast and sight is halved.
- Once in the slice.

## 14. Feedback for every mechanic (director, 8 Dec: visual or sound feedback, mockup is fine)

A tester must be able to read every mechanic without being told. Mockup level: plain shapes, today's sounds reused.

| Mechanic | What you see | What you hear |
|---|---|---|
| Warmth | One bar; frost creeping in from the screen edges under 30 s | Breathing gets harder; a tick at 30 s and at 10 s |
| Refill | The bar fills; frost clears | A soft rush of warm air |
| Heater tier | A small I or II next to the bar | none |
| Death | Screen whitens out; your sack is left with a small flag | Wind, then silence |
| Hand mining | Chips fly on each hit; a count on the sack (7/10) | A pick strike for each ore |
| Sledge | The ore pile on it grows; a count (40/60) | Runners scraping; a creak when full |
| Field burner | Fire and a pool of light; a fuel needle | Crackle; a cough when fuel is low |
| Heat number | A number on each machine while building; the site's total at its heat source | none |
| Visit coming | Nothing on screen: no marker, no arrow | A far call from the direction they come, about 20 s before |
| Belt cost | The price runs up as you drag the belt out | A click for each tile |
| Key part | A dark outline with no name in the recipe | none |
| Enemy attacking a building | Sparks and dents; the building shakes; a damage bar over it | Heavy blows |
| Building destroyed | It explodes; the enemy's lantern flares as it takes the energy | A blast, then a rising whine |
| Enemy turning on you | All lanterns swing to face you | One sharp call |
| Enemy closing while you shoot | none needed: you see them gain | Their steps get louder |
| Receiving hopper | A fill bar on its side; ore pours in from sack, sledge or belt | Ore rattling down |
| Fuel needle | A needle on every burning machine; it turns red under a quarter | The fire's sound thins |
| Coal seam | Black rock, unlike the ore | A duller pick strike |
| Hand making | A menu with pictures; a thing you cannot make yet is grey with the missing material lit | A click when made |
| New recipe | The picture flashes once in the menu when you first hold its material | A soft chime |
| Pockets | 8 squares at the bottom of the screen | none |
| Sledge supplies | Crates for fuel and rounds on the sledge beside the ore | none |
| Field mast | A pole with a small lamp; a faint circle on the ground shows where you can build | A hum close by |
| Long belt | The build circle moves with the belt's end as you lay it | A click for each tile |
| Coal drill feeding drills | Coal visibly riding the short belt into each drill | none |
| Relight | A ring fills while you hold; the fire catches | A strike, then the fire |
| Repair | A ring fills; the machine's frost and dents clear | Hammering |
| Bunk warm spot | A small steady glow that never goes out | A quiet tick of a stove |
| Healing | The health bar creeps up while the warmth bar is full | none |
| Wreck | The body stays, lantern dead; scrap glints on it | none |
| Field pylon | A tall dark tower with one weak lamp | none |
| Blizzard (cut) | The fog closes in; snow streaks | Rising wind 30 s before |

## Not designed here

The vehicle, the outpost kit, the siren board, the rail, new enemies. They belong to ring 2.
