**Counted on the new 12 km land in the Level Designer's tools, seed 1. It is not the game's land, and nothing here is in the game.**

# BIOME-LAYERS-2: everything placed again from the forest start

Level Designer, 31 Dec 2026. The land and the biomes are map B, unchanged. The earlier folders are unchanged.

**Answer: it works. Nothing at all stands within 1 km of the start, and the first special place is now 2.6 km from the mother's gate.**

**Weak points first**

1. **The first daughter is close.** A running Cut stands 1.3 km from the start. Our own rule wants her near.
2. **The old rebels are far away.** The nearest base is 3.7 km out, so the player meets them late.
3. **Four of the ten ritual places lie in the high crown basins.** That is the calmest ground, but it is late-game ground. One of the four is the one inside a special place.
4. **Seven ritual places see the massif but no daughter.** Calm ground near a daughter is rare.
5. **Nests in geyser fields are very far.** Three of the four lie 6.8 km out or more, on the storm coast.
6. **Seed 1 still cannot hold 14 / 6 / 2 / 2 daughters.** It holds 15 / 5 / 2 / 2 in the four tiers, as before.
7. **The war dead lie on special ground at 10 of 24 gates.** Four of those are on burning ground.

**What stands near the start**

| Straight distance | What |
|---|---|
| within 1 km | nothing |
| 1.1 km | ritual place, in sight of the massif and of a daughter |
| 1.3 km | the first daughter, a running Cut, with her war dead |
| 1.4 km | older crash site, cold |
| 1.4 km | the first special place, burning ground, to its middle |
| 1.6 km | the mother's gate |
| 1.7 km | a running Still Lake. Her war dead lie at 1.9 km |
| 2.0 km | ritual place |

**How many, and the nearest of each**

| Kind | Count | Nearest, straight | Nearest, on foot |
|---|---|---|---|
| Daughters | 24: 12 running, 6 crippled, 6 dead | 1.3 km | 1.4 km |
| War dead at a gate | 24 | 1.3 km | 1.4 km |
| Ritual places | 10 | 1.1 km | 1.2 km |
| Older crash sites | 8: 7 cold, 1 still warm | 1.4 km | 1.7 km |
| Scavenger nests | 12 | 2.0 km | 2.2 km |
| Old rebel bases | 8 | 3.7 km | 3.8 km |

At least one daughter of each of the eight types runs.

## 1. Which kinds share ground with which special places

A daughter counts if a tenth of the ground within 250 m of her is special. The other kinds count within 100 m. Each mark counts once, for the special place that covers most.

| Kind | Burning | Clear ice | Iron | Dead air | Geysers | Lightning | None |
|---|---|---|---|---|---|---|---|
| Daughters | 3 | 3 | 3 | 4 | 3 | 1 | 7 |
| War dead | 4 | 0 | 1 | 2 | 2 | 1 | 14 |
| Ritual places | 0 | 0 | 1 | 0 | 0 | 0 | 9 |
| Scavenger nests | 4 | 0 | 4 | 0 | 4 | 0 | 0 |
| Old rebel bases | 0 | 0 | 4 | 0 | 1 | 1 | 2 |
| Older crash sites | 0 | 0 | 0 | 0 | 0 | 0 | 8 |

- **Nests share by rule.** Ritual places and crash sites stay off by rule. The rest falls out of the land.

**Special land in each ring, height counted:** 10.5 % from 2 to 4 km, 25.2 % from 4 to 6 km, 37.9 % beyond. Moving the first place did not change this.

## 2. The rules I chose

No chance is used. Every number here is my guess.

| Kind | Rule |
|---|---|
| First special place | The best burning ground 1.3 to 1.6 km from the start and 2.5 km or more from the gate. It is 15 ha |
| War dead | One mark, 150 m out from each gate. The size of the field is not studied |
| Ritual places | 10, at least 1.8 km apart. Flat, sheltered ground, 100 m or more from any special place, that sees the massif or a daughter. Every tenth one looks only inside special places |
| Scavenger nests | 12, at least 900 m apart. Burning ground, geyser fields and iron ridges take turns |
| Old rebel bases | 8, at least 1.2 km apart. High ground 350 to 600 m from a daughter, at least 20 m above her, with her in view |
| Older crash sites | 8, at least 1.5 km apart. Open flat ground, away from every other kind. One lies within a short trip. The others lie as far as they can from the start and the daughters |
| The warm crash | The nearest one beyond 2 km, so the player finds a cold one first |

## 3. Where the Lead's guesses did not fit

- **"In sight of a foundry or the massif" is easy.** 73 % of the calm ground sees the massif, so the rule hardly chooses. Only 29 % sees a daughter within 2.5 km.
- **"Nothing hostile within 1 km" cost nothing.** No rule forced anything inside.
- **"Ridges that look over a daughter" are common.** 21 of the 24 daughters have one. The count of 8 is my choice, not a limit of the land.

## 4. Not counted

- Other seeds. The machine layer was placed on seed 1 only.
- The size of any place. Each mark is one spot.
- What an enemy sees or hears from its place, and patrol ways.
- Sight through fog. "In sight" here means a clear line over the bare land.
- The old wrecks and other small finds of the density study. They are not on this map.

**Picture, not in git, on the home PC:** `D:/Game Dev/Dopamine Factory/reports/level/biome-layers-2/G_three_layers_seed1.png`

**Tools:** `machines.py` places the kinds, `machines_draw.py` draws and counts, `new_start.py` moves the start. Numbers: `numbers.json`. Daughters: `daughters_seed1.json`.
