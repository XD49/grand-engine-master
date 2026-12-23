# LD-ROCK-1: the rule for rocks to hide behind

Level Designer, 24 Dec 2026. A proposal a coder can build. Nothing here is built.
**Version 2, same day:** the groups now use Art's seven real rocks (ART-ROCK-1), and the way home keeps to one sprint on firm snow. Checker's notes are worked in.

(An older job had the same name: the three climbing rocks of 22 Dec. This is a different one.)

**The answer:** one rule, from the seed alone. Cover within one sprint (45 m) goes from about 23% to about 70% of the open ground the Watcher sees. About 30% stays bare.

Pictures: `rock_groups.png` first, then `rocks_seed1.png`, `rocks_seed2.png`, `rocks_seed3.png`.

## Faults first

1. **Low rocks hide nobody today.** This holds only until the code is changed: the director decided on 24 Dec that crouching helps him hide. The Watcher looks down at about 25°. The game tests two points on him, 1.6 m and 0.9 m up, and it does not lower them when he crouches.
2. **Only Art's rocks A, B and C can lead a group.** Sunk into the snow, they still show 3 m or more. D can only be the second rock. E hides almost nobody.
3. **The Watcher sees just as much land as before.** 83%, 83% and 76% within 1 km. Rocks hide spots, not land: all of them together shade less than 0.1%.
4. **One hand-placed rock does not fix seed 2.** His longest run home stays 98 m, and a sprint on firm snow is 45 m. Seeds 1 and 3 have the same hole, 82 m and 94 m. Step 7 fixes all three, but it breaks the spacing rule there: 5-6 groups each, nearly all only 21-40 m from the next one. It can look like a row.
5. **A tall rock may be a safe perch.** Machines climb walls up to 1.5 m. On top of a 3-4 m rock they may not reach him. The Watcher still sees him there. Systems should judge it.
6. **It can look like a rock garden.** 126-161 groups within 1 km. On the bare south of seed 1 they stand in an even spread. Only a look in the game can judge it.

## The numbers

| Within 1 km of the crash | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Cover within 45 m, today | 22% | 20% | 27% |
| **Cover within 45 m, with the rule** | **69%** | **69%** | **74%** |
| Farthest he can be from cover, today | 363 m | 423 m | 287 m |
| Farthest, with the rule | 159 m | 176 m | 154 m |
| The Watcher sees, before and after | 83% | 83% | 76% |
| Groups within 1 km | 161 | 126 | 141 |
| Groups on the whole 5 km map | 711 | 715 | 744 |
| **Longest run home from the first sleeper, today** | 207 m | 259 m | 166 m |
| With the rocks, before step 7 | 82 m | 98 m | 94 m |
| **With step 7** | **42 m** | **43 m** | **43 m** |
| Groups that step 7 adds | 6 | 6 | 5 |

The percentages count seen ground of 30° or less, without lakes. The run home ends 100 m from the crash, where the wreck field begins.

## The rule

**It runs after:** the land, the Watcher's place, the sled roads and the first sleeper's place. It needs all four.

1. **Cut the map in cells of 64 m.** The game's item placer already uses this size.
2. **Try 4 spots in each cell.** Place and rank come from a hash of seed, cell and try number. So no cell depends on load order.
3. **Drop a spot that is not allowed.**

| Never here | Why |
|---|---|
| Within 100 m of the start | Keeps the crash field clear. My proposal. The flat ground itself is 120 m across, decided 17 Dec |
| Within 12 m of a sled road's middle | The sled and later vehicles must pass |
| Within 12 m of a lake or creek | Ice and water have their own rules |
| On ground over 25° | A rock there looks wrong |
| Where the Watcher does not see, or cover is within 45 m | Not needed |
| Within 28 m of the first sleeper | Room for the raid |
| In a bare field (step 4) | Empty on purpose |

4. **Bare fields.** A smooth noise from the seed, 140 m from wave to wave. Where it is over 0.70, no rocks. He must choose: cross it, or go round.
5. **Spacing, the beat rule.** Groups stand at least 62 m apart. Of two spots too close, the higher rank stays. Do this three times, so gaps fill up. Half of all groups then have a neighbour within 80 m, and the gaps differ, so it is no grid.
6. **Pick the group from the hash.**

| Group | Share | Rocks | Room to stand hidden |
|---|---|---|---|
| Lone rock | 4 of 10 | B, and a low one | 9 m² |
| Two stones | 4 of 10 | C and E, and a low one | 11 m² |
| Long wall | 2 of 10 | A and D, 14 m wide | 16 m² |

   Measured on Art's models, sunk 0.3 m, at 25°, by the game's two points. At 35°, the steepest places, it is 5, 5 and 8 m².

   - **Turn the long side to the Watcher,** plus or minus 30°. Then about 7 / 9 / 12 m² or more stay hidden. From the narrow end it is 0-6 m². The snowy side may face the wrong way.
   - Keep 1.5 m between the tall rock and open ground on the hidden side, so he and the machines can pass.
   - Put the middle of the whole group on the spot, not the middle of its first rock. Otherwise the long groups reach into the sled road.
   - Sink A to E by 0.2-0.4 m. Do not sink the low ones. They are there for the look until crouching works, then they hide him too.
7. **Mend the way home from the first sleeper.** Find the longest run between two hiding places on the way to the crash. Put one group in its middle, always a Lone rock. Repeat until no run is over 45 m.
   - **This step may break two limits:** groups may stand 20 m apart instead of 62, and in a bare field (one does, on seed 3). All other limits hold.
   - With only 3-4 groups the longest run is 45 / 50 / 51 m. That is one sprint in ankle-deep snow (57 m), but not on firm snow.

**Sliders to keep:** the 62 m spacing, the bare share (0.70), the 140 m, and the shares of the three groups.

## What it costs (all my guesses, no coder has seen them)

| Work | Days |
|---|---|
| Steps 1-6, on top of the item placer | 1.5 |
| Step 7 | 0.5 |
| A check in the game on three seeds: is he really hidden behind each kind of group? | 0.5 |
| Lower the two test points when he crouches (decided: yes) | 0.25 |

Art's rocks are done, so no art time is left in this.

My first guess in LD-GEN-2 was 1 day in all. It was too low.

## What is not verified

- **Nothing was run in the game.** The land is the generator's own data, one point each 9.8 m.
- **The hidden room is measured in Blender,** on flat ground. A slope changes it.
- **The angle changes with the place:** 19-36° within 1 km. The table above gives both ends.
- **The sight test stops at any solid body within 400 m.** I read this in Coder 3's code, I did not test it. It works only if the rocks have collision and are loaded.
- **The sled roads do not exist yet.** The dashed lines on the maps are my stand-in. When the real ones come, the rocks move.
- **The runs home are straight lines.** They do not check for a lake or a steep bit in between.
- **Frame time** with 700 groups on the map was not measured.
- **The Watcher's place is typed in for seeds 1-3 only.** Other seeds need it found first.

## For the director

1. **Should crouching help him hide?** DECIDED 24 Dec: yes. Then Art's two low rocks give him 1-2 m² each, and crouching gets a use. SYS-WATCH-1 already assumes it helps, but the code does not do it.
2. **Is it right that some fields stay fully bare, up to about 170 m from cover?** DECIDED 24 Dec: yes. That is where the Watcher is frightening.

Scripts: `tools/level/ld_gen2/rocks.py` (the rule), `rock_groups.py` (hidden room on Art's models) and `rocks_draw.py`.
