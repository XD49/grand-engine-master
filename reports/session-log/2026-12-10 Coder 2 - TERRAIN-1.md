# TERRAIN-1 - terrace test bench (Coder 2), 10 Dec 2026

Branch `coder2/terrain-1`, off `origin/explore/frontier-ring1` 36da870a (still the trunk tip at the final run).
Bench code and stills: fe720399. This report is in the commit after it; the mail gives the last sha.

## What is there

- **Scene:** `Assets/_Game/Scenes/Bench_Terrace.unity`.
- **Scripts:** `Scripts/Explore/TerraceBench.cs` and `Scripts/Explore/Editor/TerraceBenchTools.cs`. All files are new. No Start1, fire, cold, weather or HUD file was touched.
- **Knob:** `ring1_terrain_bench` ships at 0. Set to 1, pressing Play in Graybox loads the bench. 11 `terrace_*` shape knobs were added; no duplicate keys, 0 CR in the blob.
- **Grey boxes:**
  - Three shelves, 60 x 55 m, at 0 / 4 / 8 m.
  - A 15° ramp (6 m wide) from shelf 0 to 1, and a 30° ramp (3 m wide) from 1 to 2.
  - Cliffs elsewhere, with a 6 m rim round the edge.
  - A "climb later" ledge on the 1-to-2 cliff. Its ladder is broken and has no colliders: one rung snapped, one on the ground, one hanging.
- **Factory:** a lit fire on the middle shelf. Next to it, inside the warmth: an ore patch, a burner drill, 4 belts and a chest.
- **Belt ramp:** belt tiles up the gentle ramp, ending in a chest on shelf 1.
- **Hanging line:**
  - pylons on shelf 0 and shelf 2, 8 m tall;
  - a sagging cable over both cliffs;
  - a bucket going back and forth at 2 m/s, with no loading.
- **Batch Play run:** `Unity.exe -batchmode -projectPath . -executeMethod GrandEngine.Explore.TerraceBenchTools.Run`. Do not use `unity run`: it adds `-quit`, so Play never starts.

## Suite

610 total, 609 passed, 0 failed, 1 skipped (EditMode). Run on knobs.csv as committed, after the trunk merge (already up to date).

## Stills

`reports/playtest/2026-12-10_terrain1_01..10_*.png`:
- 01-02: the sledge on the gentle and the steep ramp.
- 03: looking down from the top shelf edge.
- 04: looking up at the cliff and the ledge.
- 05-06: the hanging line, from below and from the top.
- 07-08: the factory and the belt ramp.
- 09-10: the build view.

Fog and sight are as in the game (Ring1Mood): 11..77 m in third person, 93..186 m in the build view. From the top edge, shelf 0 is readable. The far cliff fades into fog.

## Walking (third person, sledge hooked)

- **Gentle ramp:** walked up in 12 s, smooth, never in the air.
- **Steep ramp (30°):** walked up just as easily. CharacterController slopeLimit is 45, so 30° costs nothing: no slow-down, no slide. If steep must mean hard, it needs a slope rule (speed factor or limit). Today it is just a narrower path.
- **Cliff:** a 4 m cliff blocks the player as it should.
- **Off a shelf edge:** the player drops 4 m (about 3 s in the air at batch frame rate). No damage, no stumble.
- **Sledge: broken on any height.** `Sledge.Behind` hard-codes y = 0, so the sledge stays at shelf 0 height:
  - 3.4 m under the gentle ramp's top;
  - 8 m under shelf 2 after the steep ramp.
  It is drawn inside the ground, so you don't see it. Its x/z follow correctly. The fix is small (about 1 h): set y from `Ground.Y` in `Sledge.Behind` and in the view, and tilt it to the slope. That is in Coder 3's sledge area, so I did not touch it.

## Point 4 - warmth across height

The fire's heat point is stored at y = 0: `Building.Centre` is flat, and `WarmAt` / `HotAt` drop y. The reach is a flat 4 m disc.
- A spot on shelf 0, 4 m below the fire and 3.5 m away flat, is **warm**.
- The same spot 100 m up in the air is also **warm**.
- Warmth ignores height and goes straight through cliffs.

What the heat field needs to respect height:
1. Each heat point keeps its real y: `Ground.Y` at the tile, or the building's y.
2. A vertical limit: warm only within about 2 m above or below the point (a knob), or a true 3D distance.
3. No warmth through rock. Two ways to do it:
   - **Cheap:** a "same shelf" rule. Give each tile a shelf id from its ground height band, and let a point warm only its own shelf.
   - **Better:** a ray test from the point to the spot against the ground collider. This costs more per query, so it must be cached per tile.
4. Anything that caches warmth by x/z (the warm ring view, ColdRule) has to key by shelf too.
   - `Ring1WarmRing` is drawn at y 0.05, so on the middle shelf the ring sits under the ground.

I did not change the field.

## Point 5 - placing machines on a shelf (middle shelf, 4 m up)

- **The sim works:** the drill mines and fills its chest (8 ore in 40 s). Cold and warm checks work because they are flat. The grid is 2D, so a shelf is just tiles.
- **Grid height:**
  - Height-aware: belts, chests, inserters and the campfire. They use `Grid.ToWorld`, which reads `Ground.Y`.
  - **Not height-aware:** `Building.Centre` (y = 0). The **burner drill view** (also the Assembler and the deposit) is drawn at y 0, **4 m inside the shelf: invisible**.
  - Also at y = 0: `ColdRule.SetDownAt` (a stove or bunk set down on a shelf would be buried), the warm ring (y 0.05) and the mine mark (0.16).
- **Picking (the worst one):** `In.GroundUnder` and `Pick.Along` cast to the y = 0 plane. On the middle shelf, the mouse over (30, 4, 82) picks (30, 0, 86), **4 m off**. It would be about 8 m off on shelf 2. You place on the wrong tile and reach checks hit the wrong tile. Fix: cast to the ground collider or march `Ground.Y` along the ray. Small, but it touches every pick.
- **Ghost:** the ghost uses `Grid.ToWorld`, so it should sit at shelf height. In the bench it stayed hidden (no tool picked), so stills 09-10 do not show it. Not checked by eye.
- **Belt items:** on flat shelves they sit right (0.28 m). On the ramp they ride at each tile's corner height, so they climb in 0.5 m stairs (0.16..0.41 m over the slope). They do get up: 78 items reached the shelf 1 chest in 40 s.
- **Build view:** it works and the fog is fine. The only problem is the picking error above.
- **Bench-only note:** a belt fed by hand does not wake its sleeping line, so the bench sets `sim_sleep` 0 for the feed. In the game a drill or inserter wakes it. This is not a terrain bug.

## Point 6 - belt ramp

**Cheapest honest version (done in the bench):** normal belt tiles laid along the gentle ramp. Items reach the top in the sim. They look stair-stepped, and the belt mesh is flat tiles following the slope, with small steps at tile seams (still 08).

**Real ramp: about 16 h.**

| Part | Hours |
|---|---|
| Slope-aware `ItemPos` (blend tile start/end height) | 3 |
| BeltDraw ramp mesh | 4 |
| Placing rule: only along the slope, max rise per tile, no belt down a cliff step | 3 |
| Ghost on ramps | 2 |
| Save | 1 |
| Tests | 3 |

This assumes the picking fix from point 5 is done first (about 2 h, not counted).

## Point 7 - hanging line

**Mock-up:** two pylons, a cable sagging 3 m, and a bucket at a fixed speed. It reads well from both ends (stills 05-06). From below, the cable is lost in fog past about 70 m.

**Real line: about 26 h.**

| Part | Hours |
|---|---|
| Two-end building type: place pylon A, then B; range and height rules; ghost line | 6 |
| Cable path and view | 3 |
| Buckets as items in flight (count, spacing, speed) | 5 |
| Load and unload at each end through inserters or belts | 4 |
| Save and load | 2 |
| Ring 1 cost and cold rule | 2 |
| Tests | 4 |

This also needs the height fixes in point 5.

## Height work this all rests on (one list)

| Fix | Hours |
|---|---|
| Picking against the ground | 2 |
| `Building.Centre` y for drill, Assembler and deposit views | 1 |
| SetDownAt, warm ring and mine mark y | 1 |
| Sledge y and tilt | 1 |
| Heat field height (point 4, same-shelf version) | 4 |
