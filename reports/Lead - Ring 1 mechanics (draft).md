# Ring 1 mechanics: every new mechanic, its reference and its first rule (DRAFT)

Written by the Lead on Tue 8 Dec 2026. Asked for by the director: "identify all new game mechanics; come up with a design for each, or just reference another game." It belongs to the week plan of 11 to 18 Dec. Every number is a starting value for the test. Walking speed is taken as 5 m a second.

## The list

| # | Mechanic | Copied from | New or changed |
|---|---|---|---|
| 1 | Warmth meter | Subnautica oxygen | Changed (a part exists) |
| 2 | Warmth upgrade | Subnautica oxygen tanks | New |
| 3 | Death and return | Valheim | Changed |
| 4 | Hand mining and the sack | Valheim | New |
| 5 | The cart | Valheim | New |
| 6 | The field burner | Valheim campfire | New |
| 7 | Heat number and visits | Factorio pollution and biter attacks | New |
| 8 | What a visitor does | Factorio biters, our Siphon rules | Changed |
| 9 | Slow belts paid per tile | Factorio belts | Changed (numbers) |
| 10 | Many drills on a field | Factorio ore patch | Exists |
| 11 | Key part | Create blaze burner, Subnautica blueprints | New |
| 12 | Finding your way | Subnautica beacons | Nothing to build in ring 1 |
| 13 | Blizzard | Frostpunk storm | New, first to cut |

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

## 5. The cart (Valheim)

In Valheim you pull a cart that slows with its load and stays in the world.

- Holds 60 ore.
- Walking speed with the cart: 60%.
- Let go to fight; take hold again to move.
- It cannot go in a pocket. Visitors ignore it.
- Cost: 30 ore.

## 6. The field burner (Valheim campfire)

- A small heat source the player places.
- Warms a circle of 8 m and refills the meter.
- Burns 1 fuel every 2 minutes. Can be switched off.
- Heat number: 10.

## 7. Heat number and visits (Factorio pollution)

In Factorio every machine gives off pollution, and biters attack when enough of it reaches them. We copy that with heat.

| Machine | Heat number |
|---|---|
| Field burner | 10 |
| Drill | 15 |
| Smelter | 20 |
| Home heat source | 40 |
| Belt, wall, turret, chest | 0 |

- A site is all the machines close together. Its heat is the sum.
- Time between visits = 3000 divided by the site's heat, in seconds, never under 3 minutes or over 6.
- Size of a visit = 2, plus 1 for every 25 heat.
- Example: a burner alone (10) gives 2 visitors every 5 minutes. A burner and 4 drills (70) gives 4 or 5 visitors every 3 minutes.
- A site with no heat gets no visits.
- Home in the slice: visits switched off, or one late visit, so the test is about the field. (Lead's choice; the director may want home visits on.)

## 8. What a visitor does (Factorio biters, our Siphon rules)

- Comes out of the fog toward the hottest machine of the site.
- Stands on it and drains it: the burner goes out, a drill stops and takes damage.
- Never touches belts.
- Attacks the player when shot or when within 10 m (the locked Siphon pack rule stays).
- Uses today's small raider model.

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

## Not designed here

The vehicle, the outpost kit, the siren board, the rail, new enemies. They belong to ring 2.
