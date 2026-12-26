# The lake at (15–31, 38–52), seed 1: facts for a ruling

**Game build: survival/sleeper-1 @ 3c907c0f7.** Tests on office/retest-5:
- `Lake73.cs` at d1e58d107 (seed 1 all parts; seeds 2 and 3 map only);
- `CwTrace73.cs` at d39e75526 (cw30's way logged every 0.25 s; it reads only).

Every frame logs Move and the focus. Held keys are sent again on every update, so no try lost a key (12 tries, 0 not valid).

**Correction (12-26, after the Checker):** Lake73 counted 60 frames as a second, but this run made 84–96 frames a second without a fixed step. Every time on this page now comes from the game clock (column `t` of `frames/`), not from frame counts. The 60 s measures lasted 39.7 s (dry) and 37.8 s (deep), and each "45 s" limit for the ways out lasted 28–31 s. The Space taps came about every 0.32 s, not 0.5 s, and the "1.5 s refusal" before them was about 1 s. The places, depths, ice and stills are as before. cw30's 58 s comes from its own `t` and stands, as do the walk-out and channel pages, which ran at a fixed 60 frames a second.

## What it is

It is not a lake of its own. It is the **west arm of the big start pond**:
- water body 0, box x −15..181, z −347..103;
- level 13.06;
- frozen by its kind (True).

West of x ≈ 12 lies a second, lower water (level 11.97), open and shallow.

## 1. Ice

The clock was **NOT set**. The first start is at night: T 1250 of an 1800 s cycle, daylight 0, air −17 °C.

**The ice map, 1 m apart.** `lake_map_start.csv` covers x 0..45, z 25..80 and gives, for each point: ground, level, born depth, born ice, live depth and live ice. In the pictures below, columns run x 0..45 from left to right and rows run north (top) to south.

- An **open strip** with no ice runs north-south through x ≈ 13–28 from z ≈ 43 to **z 69** (north of that the water is under walkable ice). It is 1.3–5 m deep.
  - The deepest open water inside (15..31, 38..52) is 4.78 m at (28, 52).
- East of x ≈ 28–30 the ice starts at 0.05–0.08 m. It thickens to 0.30 m from x ≈ 35.
- South of z ≈ 42 the arm is ice of 0.05–0.15 m.
- In the map: 1210 cells of walkable ice (0.05 m or more) and 451 open cells.

**Is it open from the start, or has something opened it?** It is open as the generator makes it.
- The born ice in the open strip is 0.000–0.049 m. That is under `MinWalkIce` (0.05 m), so the ground counts it as open water.
- 275 cells read live ice 0 where the born ice was 0.001–0.049 m. All of these were already under 0.05. **No cell with walkable ice was changed.**
- Placing him and setting the clock did not open it. The clock was not set for part 1, and `lake_map_later.csv`, 6 min later, is the same: 1210 cells of ice, 451 open, the same 275.
- From the code (ValleyMapNet / ValleyMap.WaterLevelM), pond ice = 0.30 m × (0.25 at the shore rising to 1 in the middle) × MouthShare. MouthShare is 0 within 6 m of where a river or creek enters or leaves the pond, and it grows to full over the next 25 m.
- The mouths are a private list in ValleyMap, and this test did not read their positions. So "it follows a river's line" is **not shown**, and I drop it. Ice has no clock rule in the code.
- **Why ice in the east and none in the strip:** by the rule above, ice is thin near the shore and thicker toward the pond's middle, and MouthShare takes it to 0 near a mouth. The east side lies toward the pond's middle (x 35+ has 0.30 m). The strip is where the rule gives under 0.05 m. Which mouth does it is not shown.
- **A warning before the drop from the ice?** None. The frames' MoveNote shows only snow, wind and load. There is no ice sound or message outside the separate ice play scene (IcePlay), and ValleyMap's own comment says that for thin ice "the crack warns, later".

**Walking in with W from each side** (placed FORCED; warmth held):

| From | Onto ice | Into water (off the ice or the bank) | Ended |
|---|---|---|---|
| North, start (28, 85) | (28.0, 75.2): ice 0.051, born depth 0.27 | (27.6, 55.5): ice 0.048, born depth 5.04 | on the bed at (27.3, 52.7), 4.66 m under |
| South, start (28, 6) | (28.0, 15.4): ice 0.056 | (27.7, 45.5): ice 0.051 → under 0.05, depth 4.18 | on the bed at (27.3, 51.3), 4.54 m under |
| West, start (5, 52) | none | a small pool, 0.47 m; then from the bank at (14.3, 52.0), 1.54 m at once, no ice | on the bed at (27.0, 52.0), 4.52 m under |
| East, start (97, 52) | at once: 0.30 m | none | after 34.8 s still on ice at (33.9, 52.0); did not reach the open water at x ≈ 30 |

There is no "break" and no warning: he walks onto ice while it is 0.05 m or more. Where it is thinner, he **falls** to the bed. He does not step down.
- From the north, at (27.6, 55.4), he fell 4.83 m in 0.59 s (fastest downward speed 14.3 m/s), 16.0 s into the walk.
- From the south, at (27.6, 45.6), he fell 4.18 m in 0.56 s (13.1 m/s), 22.0 s into the walk.
- My heights are his body's y, from the last frame on the ice to the lowest point. The Checker reads 4.67 m and 4.02 m; the start point differs.
- By the fall rule (MoveSettings.cs:132, FallRules: 10 at 2 m, plus 10 for each metre more), such a drop costs **about 36–38 health (north) and 30–32 (south)**. That is read from the code, not measured: health was held in the walk-ins. MoveBody.FallStep has no check for water under the landing.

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

At the start of each measure (FORCED): wet 0, warmth 100, health 100, the first start's values. Then no keys and nothing held. Each measure was 3600 frames: 39.7 s of game time on dry snow, 37.8 s in the deep place. The log's labels "5 s, 10 s …" are frames ÷ 60; the table gives the game time of each.

| dry snow (18.0, 36.4): game s | wet / warmth / health | under 4.52 m at (27.0, 52.0): game s | wet / warmth / health |
|---|---|---|---|
| 0.0 | 0.00 / 100 / 100 | 0.0 | 0.00 / 100 / 100 |
| 3.4 | 0.00 / 93.6 / 100 | 3.1 | 1.00 / 89.1 / 100 |
| 6.7 | 0.00 / 87.1 / 100 | 6.1 | 1.00 / 77.9 / 100 |
| 10.1 | 0.00 / 80.7 / 100 | 9.2 | 1.00 / 67.0 / 100 |
| 13.4 | 0.00 / 74.4 / 100 | 12.3 | 1.00 / 56.0 / 100 |
| 16.6 | 0.00 / 68.0 / 100 | 15.4 | 1.00 / 44.9 / 100 |
| 19.8 | 0.00 / 61.8 / 100 | 18.5 | 1.00 / 33.6 / 100 |
| 23.0 | 0.00 / 55.7 / 100 | 21.7 | 1.00 / 22.4 / 100 |
| 26.2 | 0.00 / 49.3 / 100 | 24.9 | 1.00 / 10.3 / 100 |
| 29.6 | 0.00 / 42.7 / 100 | 28.1 | 1.00 / 0.0 / 96.0 |
| 33.0 | 0.00 / 35.9 / 100 | 31.4 | 1.00 / 0.0 / 76.4 |
| 36.5 | 0.00 / 29.1 / 100 | 34.6 | 1.00 / 0.0 / 56.4 |
| 39.7 | 0.00 / 22.7 / 100 | 37.8 | 1.00 / 0.0 / 36.5 |

The log's lines are in `runlines/lake_s1.txt`; their "s" labels are frames ÷ 60.
- Felt cold: −19 °C on dry snow; −34 to −40 °C under water, of which the wet part is −15 °C.
- Under water, warmth is 0 at about **28 s** (10.3 at 24.9 s, 0 at 28.1 s): about 3.6 a second, against about 1.9 a second on dry snow (100 → 22.7 in 39.7 s). That is about 1.9 times as fast.
- From then on health falls about 20 every 3.2 s, so he would be **dead at about 44 s**. That is worked out from the rate, not seen: the measure ended at 37.8 s with health 36.5.

**What happens because his head is under:**
- His head is 2.67 m under the surface and the camera 2.29 m under.
- Nothing else happens. There is no breath and no drowning, and no code reads the head's or the camera's depth.
- The harm is the wet chill above, which would be the same in water 1.2 m deep.

**What he sees:** by day (`under_water_day.png`), grey fog and the bed. At night (`under_water_night.png`, `_first`), it is **nearly black**: only a faint grey patch and his outline. There is **no water look** at either time: no surface seen from below, no tint, no other sign.
- The fog's density rose from 0.050 to 0.100 and its colour lightened while he stood there.
- On dry snow it stayed at 0.050 over the same minute. The cause is not known; it may be the weather or the night, not the water.

**Can he walk out?** From (27.0, 52.0), to dry ground or ice, for 2700 frames each (28–31 s of game time; the log calls it "45 s"). Warmth held (FORCED). Where the bank refused him for about 1 s (90 frames), Space was tapped about every 0.32 s (30 frames) with W held.

| Way | Result |
|---|---|
| W to the west shore | **OUT on dry ground at (14.4, 51.0) in 27.8 s.** Refused at (15.3, 51.7) at 25.9 s (slope 28°, 1.54 m of water); 6 taps took him up. |
| Back: S 1 s, the mouse 180°, W (west here too) | **Ran out of time** (31.1 s) at the same bank: refused at (15.0, 52.0) at 25.2 s (slope 31°), 13 taps, and at the end in 1.19 m of water at (14.4, 52.2), 0.6 m from where the west try got out. Not held for good. |
| W to the north shore | **Ran out of time** (28.2 s). Refused at (25.6, 57.1) at 6.9 s, slope 25°, 4.7 m of water; 68 taps. **Still gaining** when time ran out: 4.31 m of water 10 s before the end, 3.98 m at the end, at (23.2, 59.8). |
| W to the east shore (the ice) | **Not out.** Refused at 1.2 s at (27.3, 52.1): slope −1°, 4.6 m of water, under the ice edge. 86 taps in 28.7 s; he did not move. |
| W to the south shore | **Ran out of time** (30.3 s). Refused at (25.7, 44.1) at 15.0 s, slope 26°, 3 m of water; 45 taps. **Still gaining**: 2.93 m of water 10 s before the end, 2.51 m at the end, at (25.3, 43.0). |

In about 30 s, only the west try got out (27.8 s). That does not show that only the west bank lets him out: the north and south tries were still gaining when time ran out, and cw30 walked out on the south side (#4). Only the east, under the ice edge, did not move at all. Unheld, at night, his warmth is gone at about 28 s.

## 3. The two ways

**cw30's way, logged** (`cw30_way_trace.csv`, cw30 run 1; cw30 sets the clock to 12:00 itself):
- **Out, crash → sleeper 1:** cw30 keeps west of the arm, at x ≈ 0–3 through z 41–59, on ice 0.055 m. He is in water for 2 rows only, 0.02 m deep, at (2.2–3.0, 58.3–59.3). The deepest born water under him is 0.47 m, all under walkable ice. **It does not go into the lake.**
- **Home with the core:** **into the lake, over his head.** He is in water for 142 rows (about 58 s, t 694.8–753.1), from (27.7, 53.5) to (22.6, 35.6). The deepest is **4.73 m** at (27.4, 53.0). He is over his head (more than 1.7 m of water) for about **30 s** of those 58 (t 694.8–724.8).
  - He walks the bed of the open strip from north to south and comes out on its south bank, where cw30's two STUCKs are: (23.3, 37.8) and (22.7, 37.6).
  - cw30 takes water only as a cost, so it does not keep out of it.

**The straight line a player would take** (crash (7.0, −130.1) ↔ sleeper 1 (28.2, 230.5), 361 m; home is the same line back):
- It is in water from 175 m to 204 m, from (17.3, 44.6) to (19.0, 73.6). That is 29 m, all of it deeper than 1.2 m up to 201 m. Profile: `seed1_map/straight_way_profile.csv`, 1 m apart.
  - **175–194 m, 19 m: open water** (ice under 0.05 m). It starts at once at 1.40 m deep at (17.3, 44.6). The deepest is **3.19 m** at (18.1, 58.6). That is over his head (about 1.7 m) both ways.
  - **194–204 m, 10 m: walkable ice**, 0.06–0.16 m, over 2.4 m of water at its edge, (18.4, 63.6).
- So, going out, he would walk the bed and meet that ice edge from below in 2.4 m of water. The east try under the ice edge at (27.3, 52.1) was refused at once. Coming home, he would walk off the ice edge and drop 2.4 m to the bed. Neither was walked on the line itself.

**Deep places (deeper than 1.2 m) within 60 m of the straight line, from the map only** (born depth, 2 m grid):

| Seed | Sleeper 1 | Places | What |
|---|---|---|---|
| 1 | (28.2, 230.5), 361 m | 1 | The start pond: 11500 m², deepest 5.23 m at (38, −180), ice 0–0.30 m (part open). The line crosses it. |
| 2 | (−281.7, 90.4), 363 m | 1 | A pond west of the crash: 21576 m², deepest 5.04 m at (−68, −116), ice 0–0.30 m (part open). **On the line itself: 201 m of walkable ice** (90–291 m out, from (−64.5, −75.3) to about (−224.4, 46.7)), 0.08–0.30 m thick, over water up to 5.04 m deep at (−85.2, −59.5). There is no open water on the line. The **nearest open water deeper than 1.2 m** beside it is at **(−106, 12), 44 m from the line**: 3.27 m deep, ice 0.048 m. |
| 3 | (27.7, −530.4), 400 m | 0 | none |

**Seed 2's line, from the map** (`seed2_map/straight_way_profile.csv`): it is on ice for its whole 201 m in the water. 198 of those metres are over water deeper than 1.2 m, and the thinnest ice is 0.081 m. Nothing was walked there.
- **Correction:** the first seed 2 run said "born ice 0.000 m at its thinnest (open water somewhere)". That was my test's bug: it counted the first dry point after the water (ice 0) as part of the water. Seed 1's "open water" stands, as the profile shows. Seeds 2 and 3's maps are in `seed2_map/` and `seed3_map/`; seed 1's map-only run is in `seed1_map/`.

## 4. Stills from his own camera

| | night, as the clock ran (not set): T 1619, **not** the first start's T 1250 | day (FORCED, set to midday) | night (FORCED, the middle of the night) |
|---|---|---|---|
| Under water at (27.3, 52.0), camera 2.36 m under | `under_water_first.png` | `under_water_day.png` | `under_water_night.png` |
| From the south shore (24.6, 22.2) toward the lake | `shore_to_lake_first.png` | `shore_to_lake_day.png` | `shore_to_lake_night.png` |
| Where the straight way meets the water, 6 m before, at (16.9, 38.7) | `way_meets_water_first.png` | `way_meets_water_day.png` | `way_meets_water_night.png` |

- The "first" stills were taken at T 1619 (night, air −24.8 °C), as the clock had run on through the test. They are not at the first start's T 1250, but both are night with daylight 0.
- In two of the "first" stills his legs lie flat out behind him. **Why is not known**: the test logged no pose for the stills.

From the shore the open water is plain to see near its edge, by day and also at night. In the night still it is the one pale shape in the dark. A dry strip of land lies between the two waters (the arm and the lower water to the west): about x 15–19 at z 43, running north-west to about x 7–12 at z 59 (from `lake_map_start.csv`). Under the water, he sees grey fog only.

## My reading (after the numbers)

- The arm's open strip is open by the generator's own rule (ice under 0.05 m), not by anything the tests did. It is over his head and has steep banks.
- cw30's way home walks its bed for about 58 s. The straight line a player would take crosses 19 m of it, open and up to 3.19 m deep, and then meets an ice edge from below.
- Seed 2's straight line stays on walkable ice over deep water.
- Under it at night, warmth is gone at about 28 s, and he would be dead at about 44 s (worked out).
- From its deepest point the west try got out in 27.8 s. North and south ran out of time while still gaining; east, under the ice edge, did not move.
- Seed 2's deep place is part open, but not on the line. Seed 3 has none.

## FORCED

- Placed at each start (walks in, measures, ways out, stills).
- Warmth held at 70 or more and health at 85 or more, except during the two measures (3600 frames each).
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

## The test list for step A (swimming)

One row per place, on seeds 1 and 2, game 3c907c0f7.
- **Depth and ice** are taken from the walk's own frame at that place where there was one. Otherwise they come from `lake_map_start.csv` (1 m grid).
- **Ice** means live ice. Under 0.05 m it counts as open water.

| # | Seed | x, z | Water depth | Ice | How he gets there | What happened on 3c907c0f7 |
|---|---|---|---|---|---|---|
| 1 | 1 | (15.75, 46.80) | 1.52 m | 0 | the west line (−8 m from the channel line), walking south with W from 12 m north | **refused** (MoveBody, slope 31°); Space gets him up the bank in 2.9 s; 90° west is refused again (46°); S + 180° gets 10 m away in 14.4 s, still in 2.51 m of water |
| 2 | 1 | (26.65, 45.89) | 3.9 m | 0 | from #1, the mouse 90° east, W | walked 10.9 m east on the bed, then **refused** (22° rise, fall 34°) under the water |
| 3 | 1 | (23.2, 47.0) | 2.5 m | 0 | the channel line, south with W from 12 m north | Stop70 try 4 stood there 10 s: a **lost key**, not the game; 16 tries on Stop71 went through |
| 4 | 1 | (23.3, 37.8) → (22.7, 37.6) (cw30 A) | 0.72–0.8 m | 0 | cw30's way home with the core, coming out of the strip south | **slow wade**: speed factor 0.14; stuck 6 s in cw30 runs 2 and 3; W alone goes on (13 of 14), S backs out |
| 5 | 1 | (22.2, 42.1) → (22.0, 42.0) (cw30 B) | about 1.2 m | 0 | cw30's way home | stuck about 6 s, cw30 run 3; the 2nd Space and 60° left got him on |
| 6 | 1 | (23.9, 41.3) (cw30 C) | about 1.3 m | 0 | cw30's way home | stuck about 3 s, cw30 run 1; the 1st Space and 60° right |
| 7 | 1 | (27.6, 55.5) | 5.04 m | 0.048 | from the north on ice, W toward (28, 52) | **falls** off thin ice to the bed: 4.83 m in 0.59 s, no warning; about 36–38 health by the code (not measured, health held) |
| 8 | 1 | (27.7, 45.5) | 4.18 m | 0.051 → 0.048 | from the south on ice | **falls** off thin ice to the bed: 4.18 m in 0.56 s, no warning; about 30–32 health by the code (not measured, health held) |
| 9 | 1 | (14.3, 52.0) | 1.54 m at once | 0 | from the west, off the bank | steps in off the bank, then walks the bed to (27.0, 52.0), 4.52 m down |
| 10 | 1 | (27.0, 52.0) | 4.52 m (deepest open 4.78 at (28, 52)) | 0 | #9 on with W | head 2.67 m under; warmth 0 at about 28 s, health 36.5 at 37.8 s, dead at about 44 s worked out (night, not held); the west try got out in 27.8 s with 6 Space taps at (15.3, 51.7); north and south ran out of time still gaining; east did not move |
| 11 | 1 | (17.3, 44.6) | 1.43 m | 0 | the straight line crash → sleeper 1, 175 m out | the line **enters** the open strip |
| 12 | 1 | (18.1, 58.6) | 3.19 m | 0.007 (open) | the straight line, 189 m out | the line's **deepest**, over his head |
| 13 | 1 | (18.4, 63.6) | 2.40 m | 0.061 | the straight line, 194 m out | **the ice edge on the line**: going out he meets it from below, on the bed; coming home he drops off it 2.4 m. Not walked |
| 14 | 1 | (19.0, 73.6) | 0 (the bank) | 0 | the straight line, 204 m out | the line **comes out** of the water, after 10 m of ice (0.06–0.16 m) |
| 15 | 1 | (27.3, 52.1) | 4.52–4.6 m | 0.032 (open), 0.05+ just east | from #10, W east | **refused at once under the ice edge** (slope −1°); 86 Space taps, did not move |
| 16 | 1 | (25.6, 57.1) | 4.7 m (map 4.78) | 0.042 (open) | from #10, W north | **refused** at 6.9 s, slope 25°; 68 taps; ran out of time at 28.2 s, still gaining (3.98 m) |
| 17 | 1 | (25.7, 44.1) | 3.0 m (map 3.17) | 0.043 (open) | from #10, W south | **refused** at 15.0 s, slope 26°; 45 taps; ran out of time at 30.3 s, still gaining (2.51 m) |
| 18 | 1 | (27.7, 53.5) | 4.98 m | 0.050 (the edge) | cw30's way home with the core, from the north on ice | **cw30 goes in here** off the ice edge, then walks the bed for 58 s (30 s of it over his head), up to 4.73 m at (27.4, 53.0) |
| 19 | 1 | (27.7, 53.5) → (22.6, 35.6) | up to 4.73 m | 0 | cw30's way home | the 58 s on the bed; it comes out at A (#4) |
| 20 | 2 | (−64.5, −75.3) → (−224.4, 46.7) | up to 5.04 m at (−85.2, −59.5) | 0.081–0.30 (walkable) | the straight line to sleeper 1, 90–291 m out | map only: **on ice all the way**, 201 m over deep water; no open water on the line. Not walked |
| 21 | 2 | (−68, −116) | 5.04 m | 0–0.30, part open | 0–60 m off the straight line | map only: the deepest point of the 21576 m² deep place; its open part is off the line. Not walked |
| 22 | 2 | (−106, 12) | 3.27 m | 0.048 (open) | 44 m beside the straight line to sleeper 1 | map only: the **nearest open water deeper than 1.2 m** to seed 2's line. Not walked |

Rows 1–3 come from Stop71 and Stop72 (`../stop_channel/`, `../stop_walkout/`). Rows 4–6 come from `../gates/`.
