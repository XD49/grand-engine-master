# TERRAIN-2 - a small natural valley on the shelf system (Coder 2), 10 Dec 2026

Branch `coder2/terrain-2`, off `origin/explore/frontier-ring1` 829eb769 (still the trunk tip at the final run, so the merge was a no-op).
The mail gives the last sha.

## What is there

- **Scene:** `Assets/_Game/Scenes/Bench_Valley.unity`.
- **Scripts (new):**
  - `Scripts/Explore/ValleyGen.cs`: the generator (pure data).
  - `Scripts/Explore/ValleyBench.cs`: draws the valley and places the factory.
  - `Scripts/Explore/Editor/ValleyBenchTools.cs`: makes the scene and runs it in batch Play.
  - `Editor/Tests/ValleyGenTests.cs`: 3 tests.
- **Changed:**
  - `TerraceBenchTools.cs`: one line, so that knob value 1 = terraces and 2 = valley. It is my file from TERRAIN-1.
  - `knobs.csv`: the `ring1_terrain_bench` text now mentions 2, and `valley_seed` (1) is appended at the end. The bench knob ships 0.
- No Start1, fire, cold, weather, sledge or HUD file was touched.
- **Batch Play:** call Unity.exe directly with `-executeMethod GrandEngine.Explore.ValleyBenchTools.Run` (seed 1) or `.RunSeed2`. Do not use `unity run`, which adds `-quit`.
- **Colours:** grey and white only. Snow 0.9, scree 0.42, rock 0.2, footings 0.55.

## How the valley is made (the first look at the generation)

1. A 190 x 240 m grid with 0.5 m cells. The valley runs along +z (200 m long) and is 150 m across.
2. **Raw height H:** a profile across the valley times a few Perlin octaves.
   - The floor is flat (±0.25 m) and 35..55 m wide. Its centre line wanders a few m.
   - The gentle side rises 8.5..12 m over 24..44 m, with rolling noise and a crest at the top.
   - The steep side rises 11..18 m over 14..30 m. Its face lines wiggle about ±5 m (a 24 m noise term).
   - Snow hills close the two ends. 1 or 2 rock outcrops stand on the floor.
3. **Hidden shelves S:** H rounded to levels.
   - Gentle side: even steps of 1..1.5 m (from the seed).
   - Steep side: 2 or 3 uneven levels, each face 3..6 m (from the seed). These are the rock benches.
   - Buildings stand on S: `Ground.Y` reads it, so a footprint is always level.
4. **Visible surface V (mesh and collider):** S blurred.
   - Gentle side: a wide blur (a 4-cell box blur, 3 passes, about ±3 m). This gives soft banks and no stairs. Drift noise is added on top.
   - Steep side: a 1-cell blur, so the faces stay faces.
   - Foot of each face: a lowered, extra-wide blur of S with noisy "tongues". This is the scree.
5. **Gully:** one ramp from the floor to the top bench, 6 m wide, wandering ±3 m. It is cut through the benches and filled over the foot (a debris fan). Its floor is ≤ 25°.
6. **Ground type:**
   - Slope on the steep side decides it: over 50° is rock, 24..50° is scree, below that is snow.
   - The gully path and outcrops are marked by the generator. All three are no-build.
   - Rubble: 260 boulders (no colliders) are scattered on the scree, with the gully kept clear.
7. **Seed:** everything above comes from it: side, steps, levels, widths, gully z and outcrops. It takes about 0.45 s to generate, and the mesh is 389 x 489 cells.
8. **Factory site search:**
   - Belts: a 10-tile straight run on one gentle shelf (a contour). It must be all snow, with the snow at most 0.35 m over the shelf.
   - Drill, chest and stove: each gets its own best spot near the belts. The best spot is one shelf under the footprint with a visible gap of 0.3..1.2 m.
   - Each building gets a footing block from below the snow up to its shelf.

| | seed 1 | seed 2 |
|---|---|---|
| Gentle step | 1.29 m | 1.42 m |
| Steep faces | 5.7 + 5.4 m (2 benches) | 3.2 + 4.9 + 3.0 m (3 benches) |
| Gully z | 82 | 86 |
| Outcrops | 1 | 1 |
| Ground | 94% snow, 3% scree, 3% rock, 1% gully | 92 / 4 / 3 / 1 |
| Gentle side buildable with a footing under 0.3 m | 34% | 31% |
| Steepest snow on the gentle side | 28° | 30° |

Both seeds put the gentle side on the west. The side is a coin flip per seed, and seeds 1 and 2 both landed west.

## Walk (batch Play, third person, sledge hooked)

- **Up the gentle side:** 36 m in 16 s, up 8.9 m to the rim. Feet gap max 0.11 m, 0 frames in the air. No stairs felt.
- **Up the gully:** 48 m in 22 s, up 11.05 m to the top bench (11.1 m). Feet gap max 0.11 m, 0 frames in the air.
- **Straight at the steep side, away from the gully:** the player climbs the scree to 1.9 m, then the rock face stops them, 11.5 m in.
- **Sledge:** it follows on both climbs and is never under the snow (0.00 m).
  - This uses the **bench-only workaround**: each LateUpdate, `ValleyBench` sets the sled's y to the snow height, tilts its view to the slope and moves the tow line.
  - The real cause is still `Sledge.Behind` writing y 0. That is Coder 3's file, and I did not touch it.
- **Errors in Play:** 0 (seed 1 and seed 2).

## Stills

`reports/playtest/2026-12-10_terrain2_01..13_*.png`, with the game's fog and sight: 11..77 m in third person, about 103..235 m in the build view (it follows the camera height).

| # | What |
|---|---|
| 01 | Floor, looking at the gentle side |
| 02 | Floor, looking at the steep side and the gully |
| 03 | Gentle rim, looking down the valley |
| 04 | Blizzard (weather on, storm forced; fog 1..14 m) |
| 05 | Night (weather on, clock at midnight) |
| 06, 07 | Footings close up, from two sides |
| 08 | Build view of the factory |
| 09, 10 | Sledge up the gentle side and up the gully |
| 11, 12, 13 | Seed 2: floor at the steep side, rim view, build view |

The weather knobs work in the bench.

## What looked wrong

1. **Steep side at dusk:** the rock reads at once as dark bands against the white floor (02, 11), and the gully reads as a white tongue between them. From the floor at eye level, though, you cannot see the bench tops, so 2 or 3 benches read as one dark wall with ledges. From the rim it is clearer.
2. **Rock edges are saw-toothed:** ground type is chosen per 0.5 m quad, so the line between snow and rock is stepped (visible along the bench tops in 02). A slope blend in a shader, or vertex colours, would fix it.
3. **Gentle side reads as smooth dunes:** no stairs at all (01, 03), as asked. It may be too soft and blobby; there are no flat shelf tops you can see.
4. **Blizzard:** at 14 m sight the steep side is gone (04). Expected, but the valley shape does not help you navigate in a storm.
5. **Night is today's dusk** (the night row is empty by design), so 05 looks like 02.
6. **Footings:**
   - They read as dark blocks at dusk.
   - The 10 belt footings join into one low wall (gap 0.38..0.58 m).
   - The chest model itself floats 0.3 m over its tile. That is its own art (drawn from y +0.30 on the flat game too), so on a footing it shows a gap.
7. **Seeds 1 and 2 both have the gentle side west,** so the floor stills look alike at a glance. They differ in benches (2 against 3), gully and outcrop.

## Where the old height problems showed again (not fixed here)

- **`Building.Centre`, flat y 0:**
  - The drill view and the stove view (HomeHeat) are drawn at y 0.
  - The bench lifts both views to their shelf every frame (bench-only). Without that, they are buried 1.3 m (seed 1) and 7.1 m (seed 2).
- **Heat field:**
  - The stove's heat point is at y 0, 2.6 m under the stove (seed 1: `home (-31.0, 0.0, 30.0) r 10`).
  - Seed 2: 7.1 m under it.
- **Mouse picking (build view, mouse over the belt middle):**
  - Seed 1, shelf 1.3 m: it picks 2.9 m off, tile (-30, 29) instead of (-27, 30).
  - Seed 2, shelf 8.5 m: it picks **15.9 m off**, tile (-63, 33) instead of (-47, 30). On a real valley you cannot place anything on a high shelf without this fix.
- **Sledge y 0:** see the walk section (bench workaround).

## Suite

613 total, 612 passed, 0 failed, 1 skipped (EditMode).
- The 3 new tests pass: same seed gives the same valley, seed 2 differs; shelves sit on their levels; the gully stays under 40° for seeds 1..3.
- Run on knobs.csv as committed (`ring1_terrain_bench` 0), after the trunk merge (already up to date).

## Hours to make it a real system (about 50 h)

| Part | Hours |
|---|---|
| Generator in the game world: the ring 1 map from a seed (replace or extend Ring1Terrain), the seed in the save, start and home spot rules | 8 |
| Two heights in one API: `Ground.Shelf` (buildings, grid) and `Ground.Surface` (player, sledge, drops, raiders, sacks); every caller picks one | 4 |
| Footings as part of every building: drawn from shelf to snow, removed with it, in the ghost | 4 |
| Placing rules: one shelf under the footprint, max gap, no rock/scree/gully; ghost red/green with the footing | 5 |
| The height fixes from TERRAIN-1: picking 2, Centre y 1, SetDownAt/ring/mark 1, sledge 1, heat field same-shelf 4 | 9 |
| Rock/snow look: slope blend instead of stepped quads, a rubble mesh instead of cubes, snow caps on bench tops | 5 |
| Generator guarantees: every steep side has a gully within N m, every face 3..6 m, a buildable share checked per seed | 3 |
| Raiders on shelves: paths around faces and up gullies (Raider4Rig already reads the surface height) | 6 |
| Tests and a seed sweep (50 seeds: walkable, buildable share, no buried spawn) | 4 |
| **Total** | **48** |

## For the director

The laptop editor (GE-coder2) is switched to this code, with `ring1_terrain_bench` 2 as a local-only edit. Press Play in Graybox to walk the valley. Set `valley_seed` to try another valley.
