# PLAY-1 step 1 report (Coder 2, 2026-12-16)

Branch `survival/playground`, cut from origin/survival/oneworld @ 31e44301. New files only: `GrandEngine/Assets/_Survival/Playground/` (+ Editor) and the scene `Assets/_Survival/Scenes/Survival_Playground.unity`. No walker, move rule, ValleyNet, TerrainOne, terrain settings or snow file is changed.

## Cons first
1. **Walking uphill costs no stamina today.** `MoveSettings.asset` has `stamina.drain 0` and `drainPerMetre 0`. Only running (6.67 per s) and loads over 10 kg drain. So "stamina per 10 m of height" is 0 on every ramp, and the 300 m slope at 30 deg ends at 100 stamina (`long_slope.csv`). That is what the game does, not a bench bug.
2. **Packed snow slides from about 39 deg; deep snow holds to 50.** Packed snow has no loose snow, so the rules treat it as bare frozen soil: the slide starts at `slideSnowDeg` 33 x stretch 1.19 = 39 deg. SLOPE-50b ("snow slides at the walk cap") only applies to loose snow. So the player walks up 40-50 in knee-deep snow and on rock, but slides back on packed snow at 40. Please check that this is what the director wants.
3. **Bare ice at 10 deg can't be climbed** (`slideIceDeg` 9): he slides back on the first metre. That's the current rule.
4. **From 55 deg up, the CharacterController stops him at the foot**, before the rules can say "refused". Its slope limit is walk cap 50 + 5. Rock at 50 is "refused" by the rules after 0.9 m.
5. **Ledges: 0.5 m goes up, 1 m and more are blocked.** A ledge is a step in the ground grid, one 0.5 m cell wide (the game's land has no vertical faces). It's not a box with a real vertical face.
6. **Speed is the same on rock and packed snow** (rockSpeed 1.0): 1.5 m/s flat, 0.68 m/s along the ground at 30 deg (20 m/min of height).
7. **The painted angle numbers don't show.** They are legacy TextMesh signs at each lane foot, and they don't render in URP. The readout names the lane instead ("lane 40 rock"). The fix is a TMP or quad-texture sign, which is a small job I haven't done.
8. Down speeds on lanes he slides on are slide speeds (top 9.4 m/s on packed snow and scree).
9. The readout is OnGUI, so it isn't in the stills; each still's readout values are in `stills.txt`.
10. The suite has the one known failure, `ForestStandTests.CostOfABurningStand` (timing, 0.25 against 0.20 ms), which you route. Otherwise 515 total, 505 passed, 9 skipped.

## What it is
- **Menu "Survival/Playground"** makes the scene if it's missing and opens it (no Play). Keys: WASD/Shift/mouse as the game; `]` / `[` next / previous lane; 1-9 jump to the packed lane of angle 0..60; 0 jumps to the long slope; Tab hides the readout.
- **The player** is the game's walker (ValleySettings.walker) with the game's MoveSettings.asset through MoveRig, as in the director's walk: refuse 42 x stretch 1.19 = 50, scramble 35 x 1.19 = 42, slides as listed above. The daylight review look is the move bench's.
- **Lanes, 4 m wide, 7 m apart.** Each starts from a 15 m flat run-up; each ramp is 30 m long along the ground, with an 8 m flat top:
  - 0/10/20/30/35/40/45/50/55/60/70 deg in packed snow (30 cm, all packed), deep snow (45 cm loose, knee) and bare rock;
  - ice at 10 and 20; scree (rubble) at 36;
  - ledges 0.5/1/1.5/2/3 m;
  - one 300 m slope at 30 deg in packed snow.
- **Readout:** lane, slope under the feet (fall line) and along the way, speed along the ground, climb rate in m/min, stamina, and state (walk / scramble / slide / refused).
- **Batch:** `-executeMethod GE.Survival.Playground.EditorTools.PlaygroundTools.Table`, with no -quit; it exits by itself. It makes the scene, enters Play at a fixed 60 fps of game time, takes the 3 stills, then walks the walker up and down every lane. It writes `table.csv`, `table.txt`, `long_slope.csv` and `stills.txt` here. It takes about 8 minutes, with 0 errors logged.
- **Measures:** speed is the lane length (30 m) over the time from the foot to the top (or back). The climb rate uses the real height gained.

## The table (what the game does today)
```
lane                    up m/s  m/min down m/s stam/10m  up / down
0 packed                  1.50    0.0     1.50           up (walk) / down (walk)
0 deep                    0.69    0.0     1.17           up (walk) / down (walk)
0 rock                    1.50    0.0     1.50           up (walk) / down (walk)
10 packed                 1.14   11.8     1.75      0.0  up (walk) / down (walk)
10 deep                   0.54    5.6     1.32      0.0  up (walk) / down (walk)
10 rock                   1.14   11.8     1.75      0.0  up (walk) / down (walk)
20 packed                 0.88   17.9     1.83      0.0  up (walk) / down (walk)
20 deep                   0.41    8.5     1.38      0.0  up (walk) / down (walk)
20 rock                   0.88   17.9     1.83      0.0  up (walk) / down (walk)
30 packed                 0.68   20.4     1.99      0.0  up (walk) / down (walk)
30 deep                   0.32    9.6     1.50      0.0  up (walk) / down (walk)
30 rock                   0.68   20.4     1.99      0.0  up (walk) / down (walk)
35 packed                 0.60   20.6     2.11      0.0  up (walk) / down (walk)
35 deep                   0.28    9.6     1.59      0.0  up (walk) / down (walk)
35 rock                   0.60   20.6     2.11      0.0  up (walk) / down (walk)
40 packed                                 8.07           slid back at 0.8 m up (3% of the ramp) / down (slid)  (slide top 9.4 m/s down; slid going up (top 0.4 m/s))
40 deep                   0.26    9.8     1.97      0.0  up (walk) / down (walk)
40 rock                   0.53   20.2     2.25      0.0  up (walk) / down (walk)
45 packed                                 9.09           slid back at 0.6 m up (3% of the ramp) / down (slid)  (slide top 9.4 m/s down; slid going up (top 0.4 m/s))
45 deep                   0.22    9.3     2.14      0.0  up (scramble) / down (walk)
45 rock                   0.46   19.3     2.44      0.0  up (scramble) / down (walk)
50 packed                                10.23           slid back at 0.5 m up (2% of the ramp) / down (slid)  (slide top 9.4 m/s down; slid going up (top 0.4 m/s))
50 deep                   0.19    8.6     2.35      0.0  up (scramble) / down (walk)
50 rock                                   3.78           refused at 0.9 m up (3% of the ramp) / down (slid)  (slide top 5.1 m/s down)
55 packed                                 5.07           stopped at the foot / down (slid)  (slide top 3.1 m/s down)
55 deep                                   1.35           refused at 0.9 m up (3% of the ramp) / down (slid)  (slide top 2.4 m/s down)
55 rock                                   4.89           stopped at the foot / down (slid)  (slide top 3.1 m/s down)
60 packed                                 4.85           stopped at the foot / down (slid)  (slide top 2.6 m/s down)
60 deep                                   1.53           stopped at the foot / down (slid)  (slide top 2.1 m/s down)
60 rock                                   4.76           stopped at the foot / down (slid)  (slide top 2.6 m/s down)
70 packed                                 5.25           stopped at the foot / down (slid)  (slide top 3.1 m/s down)
70 deep                                   4.47           stopped at the foot / down (slid)  (slide top 1.7 m/s down)
70 rock                                   5.23           stopped at the foot / down (slid)  (slide top 3.1 m/s down)
10 ice                                    4.66           slid back at 0.2 m up (4% of the ramp) / down (slid)  (slide top 7.8 m/s down; slid going up (top 1.1 m/s))
20 ice                                    6.52           slid back at 0.2 m up (1% of the ramp) / down (slid)  (slide top 9.4 m/s down; slid going up (top 1.2 m/s))
36 scree                                  7.06           slid back at 0.7 m up (4% of the ramp) / down (slid)  (slide top 9.4 m/s down; slid going up (top 0.4 m/s))
ledge 0.5 m                                              up / down
ledge 1.0 m                                              blocked (stopped 0.7 m short) / down
ledge 1.5 m                                              blocked (stopped 0.8 m short) / down
ledge 2.0 m                                              blocked (stopped 0.8 m short) / down
ledge 3.0 m                                              blocked (stopped 1.1 m short) / down  (slide top 3.5 m/s down)
30 packed long 300 m      0.68   20.3     1.99      0.0  up (walk) / down (walk)
```

## What I did not check
- The scene hasn't been played in a window: only the batch Play ran, and no keys were sent. So the key bindings and the readout on screen are untested by a human.
- No sprinting on the ramps (the table is the walk). No loads, wind, cold-capped stamina or exhaustion (none happens without drain).
- Traverses across a slope, and walking off the side of a ramp.
- The ledge results depend on the 0.5 m grid cell.
- Deep snow is one depth (45 cm). Packing by passes is on, but each lane is walked only once up and once down, and the down pass walks the up pass's track.

## Step 2 plan
Sent separately; see `PLAY-1 step 2 plan.md`.
