# The lake at (15–31, 38–52), seed 1: facts for a ruling

**Game build: survival/sleeper-1 @ 3c907c0f7.** Tests on office/retest-5:
- `Lake73.cs` at d1e58d107 (seed 1 all parts; seeds 2 and 3 map only);
- `CwTrace73.cs` at d39e75526 (cw30's way logged every 0.25 s; it reads only).

Every frame logs Move and the focus. Held keys are sent again on every update, so no try lost a key (12 tries, 0 not valid).

## What it is

It is not a lake of its own. It is the **west arm of the big start pond**:
- water body 0, box x −15..181, z −347..103;
- level 13.06;
- frozen by its kind (True).

West of x ≈ 12 lies a second, lower water (level 11.97), open and shallow.

## 1. Ice

The clock was **NOT set**. The first start is at night: T 1250 of an 1800 s cycle, daylight 0, air −17 °C.

**The ice map, 1 m apart.** `lake_map_start.csv` covers x 0..45, z 25..80 and gives, for each point: ground, level, born depth, born ice, live depth and live ice. In the pictures below, columns run x 0..45 from left to right and rows run north (top) to south.

- An **open strip** with no ice runs north-south through x ≈ 13–28 from z ≈ 43 to z 80 and beyond. It is 1.3–5 m deep.
  - The deepest open water inside (15..31, 38..52) is 4.78 m at (28, 52).
- East of x ≈ 28–30 the ice starts at 0.05–0.08 m. It thickens to 0.30 m from x ≈ 35.
- South of z ≈ 42 the arm is ice of 0.05–0.15 m.
- In the map: 1210 cells of walkable ice (0.05 m or more) and 451 open cells.

**Is it open from the start, or has something opened it?** It is open as the generator makes it.
- The born ice in the open strip is 0.000–0.049 m. That is under `MinWalkIce` (0.05 m), so the ground counts it as open water.
- 275 cells read live ice 0 where the born ice was 0.001–0.049 m. All of these were already under 0.05. **No cell with walkable ice was changed.**
- Placing him and setting the clock did not open it. The clock was not set for part 1, and `lake_map_later.csv`, 6 min later, is the same: 1210 cells of ice, 451 open, the same 275.
- From the code (ValleyMapNet / ValleyMap.WaterLevelM), pond ice = 0.30 m × (0.25 at the shore rising to 1 in the middle) × MouthShare. MouthShare is 0 within 6 m of where a river or creek enters or leaves the pond, and it grows to full over the next 25 m.
- My reading: the open strip has the shape of the river's line through the pond. Ice has no clock rule in the code.

**Walking in with W from each side** (placed FORCED; warmth held):

| From | Onto ice | Into water (off the ice or the bank) | Ended |
|---|---|---|---|
| North, start (28, 85) | (28.0, 75.2): ice 0.051, born depth 0.27 | (27.6, 55.5): ice 0.048, born depth 5.04 | on the bed at (27.3, 52.7), 4.66 m under |
| South, start (28, 6) | (28.0, 15.4): ice 0.056 | (27.7, 45.5): ice 0.051 → under 0.05, depth 4.18 | on the bed at (27.3, 51.3), 4.54 m under |
| West, start (5, 52) | none | a small pool, 0.47 m; then from the bank at (14.3, 52.0), 1.54 m at once, no ice | on the bed at (27.0, 52.0), 4.52 m under |
| East, start (97, 52) | at once: 0.30 m | none | at 50 s still on ice at (33.9, 52.0); did not reach the open water at x ≈ 30 |

There is no "break": he walks onto ice while it is 0.05 m or more. Where it is thinner he simply steps down onto the bed, 4–5 m below the surface, and walks on.

**Depth** (. dry, 1 under 0.5 m, 2 0.5–1.2, 3 1.2–1.7, 4 1.7–3, 5 over 3 m):
```
 80 .....................................111112222
 79 ...................................11222222233
 78 ...................................11222222333
 77 ..................................112222223334
 76 .................................1122233333444
 75 ............................111122233344444444
 74 .........................122222223344444444445
 73 ......................112223333344444444555555
 72 .................11222223344444444455555555555
 71 ................122223334444444445555555555555
 70 ...............1223333444444555555555555555555
 69 ..............12233444444455555555555555555555
 68 ..............12233444444455555555555555555555
 67 ..............12233444444455555555555555555555
 66 ..............12234444444555555555555555555555
 65 ..............12334444445555555555555555555555
 64 .............222344444455555555555555555555555
 63 .............223344444555555555555555555555555
 62 .............223444445555555555555555555555555
 61 ............2223444555555555555555555555555555
 60 ............2224445555555555555555555555555555
 59 .11111......3334445555555555555555555555555555
 58 111111......3334445555555555555555555555555555
 57 1111111.....3333445555555555555555555555555555
 56 1111111......333444555555555555555555555555555
 55 11111111.....333444445555555555555555555555555
 54 111111111.....33344444555555555555555555555555
 53 11111111111...33344444455555555555555555555555
 52 111111111111...3334444445555555555555555555555
 51 1111111111111..3334444445555555555555555555555
 50 1111111111111..3333444445555555555555555555555
 49 1111111111111..3333444445555555555555555555555
 48 1111111111111...333444445555555555555555555555
 47 1111111111111...333334444555555555555555555555
 46 11111111111111..333333444555555555555555555555
 45 11111111111111...33333344455555555555555555555
 44 111111111111111...3333334455555555555555555555
 43 111111111111111....333334445555555555555555555
 42 1111111.......11......333445555555555555555555
 41 11....................223444555555555555555555
 40 .......................22444555555555555555555
 39 .......................22444555555555555555555
 38 .......................22344555555555555555555
 37 .......................22344555555555555555555
 36 .......................12344455555555555555555
 35 ........................2344455555555555555555
 34 ........................1244444555555555555555
 33 ........................1234444455555555555555
 32 .........................234444455555555555555
 31 .........................234444455555555555555
 30 .........................234444455555555555555
 29 .........................234444455555555555555
 28 .........................224444445555555555555
 27 .........................123444445555555555555
 26 .........................123444445555555555555
 25 ..........................23444444555555555555
```

**Ice, live** (. dry, o open, t thin under 0.05 m, i 0.05–0.15, I 0.15 or more):
```
 80 .....................................iiiiiiIII
 79 ...................................iiiiIIIIIII
 78 ...................................iiiIIIIIIII
 77 ..................................iiiIIIIIIIII
 76 .................................iiIIIIIIIIIII
 75 ............................iiiiiIIIIIIIIIIIII
 74 .........................iiiIIIIIIIIIIIIIIIIII
 73 ......................iiiIIIIIIIIIIIIIIIIIIIII
 72 .................iiiiiiIIIIIIIIIIIIIIIIIIIIIII
 71 ................iiiiiIIIIIIIIIIIIIIIIIIIIIIIII
 70 ...............iiiiIIIIIIIIIIIIIIIIIIIIIIIIIII
 69 ..............oiiiiIIIIIIIIIIIIIIIIIIIIIIIIIII
 68 ..............oiiiiiiiiIIIIIIIIIIIIIIIIIIIIIII
 67 ..............ooiiiiiiiiiIIIIIIIIIIIIIIIIIIIII
 66 ..............ooiiiiiiiiiiiIIIIIIIIIIIIIIIIIII
 65 ..............ooiiiiiiiiiiiiIIIIIIIIIIIIIIIIII
 64 .............oooiiiiiiiiiiiiiIIIIIIIIIIIIIIIII
 63 .............ooooiiiiiiiiiiiiiIIIIIIIIIIIIIIII
 62 .............ooooooooiiiiiiiiiiIIIIIIIIIIIIIII
 61 ............oooooooooooiiiiiiiiiIIIIIIIIIIIIII
 60 ............oooooooooooooiiiiiiiIIIIIIIIIIIIII
 59 .iiooo......ooooooooooooooiiiiiiiIIIIIIIIIIIII
 58 iiiooo......ooooooooooooooiiiiiiiIIIIIIIIIIIII
 57 iiooooo.....oooooooooooooooiiiiiiiIIIIIIIIIIII
 56 iiooooo......oooooooooooooooiiiiiiIIIIIIIIIIII
 55 iooooooo.....oooooooooooooooiiiiiiIIIIIIIIIIII
 54 ioooooooo.....ooooooooooooooiiiiiiiIIIIIIIIIII
 53 ioooooooooo...oooooooooooooooiiiiiiIIIIIIIIIII
 52 iooooooooooo...ooooooooooooooiiiiiiIIIIIIIIIII
 51 ioooooooooooo..ooooooooooooooiiiiiiIIIIIIIIIII
 50 ioooooooooooo..ooooooooooooooiiiiiiIIIIIIIIIII
 49 ioooooooooooo..ooooooooooooooiiiiiiIIIIIIIIIII
 48 ioooooooooooo...oooooooooooooiiiiiiIIIIIIIIIII
 47 ioooooooooooo...ooooooooooooiiiiiiiIIIIIIIIIII
 46 iooooooooooooo..ooooooooooooiiiiiiIIIIIIIIIIII
 45 iioooooooooooo...oooooooooooiiiiiiIIIIIIIIIIII
 44 iiooooooooooooo...oooooooooiiiiiiiIIIIIIIIIIII
 43 iiioooooooooooo....oooooooiiiiiiiIIIIIIIIIIIII
 42 iiioooo.......oo......ooooiiiiiiiIIIIIIIIIIIII
 41 ii....................oooiiiiiiiIIIIIIIIIIIIII
 40 .......................ooiiiiiiiIIIIIIIIIIIIII
 39 .......................oiiiiiiiIIIIIIIIIIIIIII
 38 .......................oiiiiiiIIIIIIIIIIIIIIII
 37 .......................oiiiiiIIIIIIIIIIIIIIIII
 36 .......................oiiiiIIIIIIIIIIIIIIIIII
 35 ........................iiiIIIIIIIIIIIIIIIIIII
 34 ........................iiIIIIIIIIIIIIIIIIIIII
 33 ........................oiIIIIIIIIIIIIIIIIIIII
 32 .........................iIIIIIIIIIIIIIIIIIIII
 31 .........................iIIIIIIIIIIIIIIIIIIII
 30 .........................iIIIIIIIIIIIIIIIIIIII
 29 .........................iIIIIIIIIIIIIIIIIIIII
 28 .........................iIIIIIIIIIIIIIIIIIIII
 27 .........................iIIIIIIIIIIIIIIIIIIII
 26 .........................iIIIIIIIIIIIIIIIIIIII
 25 ..........................iIIIIIIIIIIIIIIIIIII
```

## 2. Under water, warmth and health NOT held

Night, as the first start (T 1390–1490). Air −20 to −21 °C.

At the start of each 60 s (FORCED): wet 0, warmth 100, health 100, the first start's values. Then no keys and nothing held.

| s | dry snow (18.0, 36.4): wet / warmth / health | under 4.52 m at (27.0, 52.0): wet / warmth / health |
|---|---|---|
| 0 | 0.00 / 100 / 100 | 0.00 / 100 / 100 |
| 5 | 0.00 / 93.6 / 100 | 1.00 / 89.1 / 100 |
| 10 | 0.00 / 87.1 / 100 | 1.00 / 77.9 / 100 |
| 20 | | 1.00 / 56.0 / 100 |
| 30 | | 1.00 / 33.6 / 100 |
| 35 | 0.00 / 55.7 / 100 | 1.00 / 22.4 / 100 |
| 40 | 0.00 / 49.3 / 100 | 1.00 / 10.3 / 100 |
| 45 | 0.00 / 42.7 / 100 | 1.00 / 0.0 / 96.0 |
| 50 | 0.00 / 35.9 / 100 | 1.00 / 0.0 / 76.4 |
| 55 | 0.00 / 29.1 / 100 | 1.00 / 0.0 / 56.4 |
| 60 | 0.00 / 22.7 / 100 | 1.00 / 0.0 / 36.5 |

Every 5 s is in `runlines/lake_s1.txt`.
- Felt cold: −19 °C on dry snow; −34 to −40 °C under water, of which the wet part is −15 °C.
- Warmth falls about 1.7 times as fast under water. When it is 0, health falls about 20 every 5 s, so he would die at about 70 s.

**What happens because his head is under:**
- His head is 2.67 m under the surface and the camera 2.29 m under.
- Nothing else happens. There is no breath and no drowning, and no code reads the head's or the camera's depth.
- The harm is the wet chill above, which would be the same in water 1.2 m deep.

**What he sees** (`under_water_day.png`, `_night`, `_first`): grey fog and the bed. There is **no water look**: no surface seen from below, no tint, no other sign.
- The fog's density rose from 0.050 to 0.100 and its colour lightened while he stood there.
- On dry snow it stayed at 0.050 over the same minute. The cause is not known; it may be the weather or the night, not the water.

**Can he walk out?** From (27.0, 52.0), to dry ground or ice, up to 45 s. Warmth held (FORCED). Where the bank refused him for 1.5 s, Space was tapped every 0.5 s with W held.

| Way | Result |
|---|---|
| W to the west shore | **OUT on dry ground at (14.4, 51.0) in 43.6 s.** Refused at (15.3, 51.7) at 40.6 s (slope 28°, 1.54 m of water); 6 taps took him up. |
| Back: S 1 s, the mouse 180°, W (west here too) | **Not out in 45 s.** Refused at the same bank, (15.0, 52.0), at 38.3 s (slope 31°); 13 taps; at 45 s in 1.19 m of water at (14.4, 52.2). |
| W to the north shore | **Not out.** Refused at (25.6, 57.1) at 10.7 s, slope 25°, 4.7 m of water; 68 taps; at 45 s in 3.98 m. |
| W to the east shore (the ice) | **Not out.** Refused at once at (27.3, 52.1): slope −1°, 4.6 m of water, under the ice edge. 86 taps; did not move. |
| W to the south shore | **Not out.** Refused at (25.7, 44.1) at 22.3 s, slope 26°, 3 m of water; 45 taps; at 45 s in 2.51 m. |

From the deepest open water, only the west bank lets him out, and it takes about 44 s. Unheld, at night, that is as long as his warmth lasts.

## 3. The two ways

**cw30's way, logged** (`cw30_way_trace.csv`, cw30 run 1; cw30 sets the clock to 12:00 itself):
- **Out, crash → sleeper 1:** cw30 keeps west of the arm, at x ≈ 0–3 through z 41–59, on ice 0.055 m. He is in water for 2 rows only, 0.02 m deep, at (2.2–3.0, 58.3–59.3). The deepest born water under him is 0.47 m, all under walkable ice. **It does not go into the lake.**
- **Home with the core:** **into the lake, over his head.** He is in water for 142 rows (about 58 s, t 694.8–753.1), from (27.7, 53.5) to (22.6, 35.6). The deepest is **4.73 m** at (27.4, 53.0).
  - He walks the bed of the open strip from north to south and comes out on its south bank, where cw30's two STUCKs are: (23.3, 37.8) and (22.7, 37.6).
  - cw30 takes water only as a cost, so it does not keep out of it.

**The straight line a player would take** (crash (7.0, −130.1) ↔ sleeper 1 (28.2, 230.5), 361 m; home is the same line back):
- It is in water from 175 m to 204 m, entering at (17.3, 44.6): the open strip, with no ice.
- The deepest is **3.19 m** at (18.1, 58.6). That is over his head (about 1.7 m) both ways.

**Deep places (deeper than 1.2 m) within 60 m of the straight line, from the map only** (born depth, 2 m grid):

| Seed | Sleeper 1 | Places | What |
|---|---|---|---|
| 1 | (28.2, 230.5), 361 m | 1 | The start pond: 11500 m², deepest 5.23 m at (38, −180), ice 0–0.30 m (part open). The line crosses it. |
| 2 | (−281.7, 90.4), 363 m | 1 | A pond west of the crash: 21576 m², deepest 5.04 m at (−68, −116), ice 0–0.30 m (part open). The line crosses it (0 m). |
| 3 | (27.7, −530.4), 400 m | 0 | none |

For seeds 2 and 3 I logged neither the line's own depths nor a walked way. Those maps are in `seed2_map/` and `seed3_map/`.

## 4. Stills from his own camera

| | the first start's clock (night, not set) | day (FORCED, set to midday) | night (FORCED, the middle of the night) |
|---|---|---|---|
| Under water at (27.3, 52.0), camera 2.36 m under | `under_water_first.png` | `under_water_day.png` | `under_water_night.png` |
| From the south shore (24.6, 22.2) toward the lake | `shore_to_lake_first.png` | `shore_to_lake_day.png` | `shore_to_lake_night.png` |
| Where the straight way meets the water, 6 m before, at (16.9, 38.7) | `way_meets_water_first.png` | `way_meets_water_day.png` | `way_meets_water_night.png` |

By day, from the shore, the open water shows as blue among the snow. Under it, he sees grey fog only.

## My reading (after the numbers)

- The arm's open strip is open by the generator's own rule (thin ice by a mouth), not by anything the tests did. It is over his head and has steep banks.
- cw30's way home walks its bed for about 58 s. The straight line a player would take crosses it too.
- Under it at night, warmth is gone in about 45 s and health follows.
- From its deepest point, only the west bank lets him out, at about 44 s.
- Seed 2's straight way also crosses a large, part-open pond. Seed 3's does not.

## FORCED

- Placed at each start (walks in, measures, ways out, stills).
- Warmth held at 70 or more and health at 85 or more, except during the two 60 s measures.
- The measures start at wet 0, warmth 100, health 100.
- The clock is set only for the day and night stills; part 1 and part 2 run on the clock as it ran.
- Frames are not stepped at a fixed rate in this test.

All the moving is real keys and mouse through GateInput.

## Files

- `lake.txt` and `runlines/lake_s1.txt`: the run's own lines.
- `lake_map_start.csv` and `lake_map_later.csv`: the 1 m maps.
- `frames/`: Move, focus, refusal, water and ice for every frame of every try.
- `cw30_way_trace.csv` and `runlines/cw30_trace.txt`: cw30's way.
- `seed2_map/` and `seed3_map/`.
