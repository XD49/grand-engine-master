# OFFICE-SWEEP-1: bug sweep of the combined world on seeds 2, 3, 7 and 13

**On 1f88dd04e the maze stood in his way to the hull on seed 1 too. It is out since e355da9f3. Still there on seed 1: a gap too narrow for him between the hull nose and the snow bank, on the way between the pile and his place (see 7). He can step back out of it.**

The seed 1 evidence for the maze is Coder 3's `reports/sleeper1/hull_creep_old_route_seed1.txt`: 19 stuck lines on the old route, with boulders on the way at (-0.1, -137.4), (-3.6, -142.3) and (-3.4, -148.7). The seed 1 night gate (cw34) still passed on 1f88dd04e.

One thing on seed 1 is also on every other seed: the slot between DEB_Mid_Crate1 and DEB_Mid_SeatsR in the mid hull (see 5 at the end). On seed 1 it was tested on purpose, 4 walks, not held; the bot stuck once beside the seats and got free with the gate's jump/turn.

The first sweep (up to "Follow-ups") was on **1f88dd04e1f241af58e9ddc7ec414daaf1f77a90**, the build this branch was cut from; each later section names its own build (e355da9f3, 69ea87f19, 044c93a59). All with graphics on an RTX 3070. No game code or gates were changed. One Unity process ran at a time.

## Switches used

20:00 is the default start. Noon was used only where it is written below.

| gate | switches | mode |
|---|---|---|
| cw22 | `-cw19 -cw22 -cwSeed N` | batch, graphics |
| cw24 | `-cw24 -cwSeed N` | batch, graphics |
| cw25 | `-cw25 -cwSeed N` | batch, graphics |
| cw28 | `-cw28 -cwSeed N` | batch, graphics |
| cw29 | `-cw29 -cw19 -cwSeed N` | batch, graphics |
| cw31 | `-cw31 -cw19 -cwSeed N` | batch, graphics |
| cw34 (night gate, 20:00) | `-cw34 -cwSeed N` | batch, graphics |
| cw30 (the walk) | `-cw30 -cwNoon -cwSeed N` | windowed, graphics |
| cw26 | executeMethod `CwProbe.GazeFieldAndQuit -cw26` | batch, graphics |

## Results (all on 1f88dd04e1f241af58e9ddc7ec414daaf1f77a90)

| gate | seed 2 | seed 3 | seed 7 | seed 13 | seed 1 control |
|---|---|---|---|---|---|
| cw22 | PASS | PASS | PASS | PASS | (Coder 3: pass) |
| cw24 | PASS | PASS | PASS | PASS | (Coder 3: pass) |
| cw25 | PASS | PASS | PASS | PASS | (Coder 3: pass) |
| cw28 | PASS | PASS | PASS | PASS | (Coder 3: pass) |
| cw29 | PASS | PASS | PASS | PASS | (Coder 3: pass) |
| cw31 | PASS | PASS | **1 FAILED**, PASS on the second run | PASS | PASS |
| cw34 | **2 FAILED**, the same on the second run | PASS | PASS | PASS | PASS |
| cw30 walk | 4 stucks (the maze, bug 1) | 2 stucks at the crate slot (OPEN), check 5 | 1 stuck at the crate slot (OPEN), check 5 | **FAULT: never leaves the crash**, the same on the second run; only check 3 failed | 2 stucks, check 5 |
| cw26 | cannot run per seed (see 4) | | | | ran once: PASS |
| crash yaw | 195 | 195 | 240, then **225 after a new start** | 285 | 15 |

There were no game exceptions in any of the 40 logs. Only the editor's UIElements.UIR render lines appeared; they are not counted. The cw31 NaN line is the gate's own forced test. The rock bank was taken out in frame 5 on every seed.

## Bugs

### 1. The PULL-1 boulder maze is laid against the crash hull (seeds 2 and 13; on seed 1 it stood on his way to the hull too)

**The game's fault, not the gate's or the bot's.** `Expedition.Maze()` (Camp/Expedition.cs, around line 176) places the maze toward the nearest wall, 14 to 30 m from the camp centre. Its `Free()` check keeps boulders off three things only: the camp circle (9 m plus the boulder's size), the lying tree and water. **Nothing keeps them off the crash wreck.** On seeds 2 and 13 it lies on the hull. On seed 1 (wall at 191 degrees, hull at yaw 15) it does not touch the hull, but its boulders stood on his way to it (Coder 3's file, above).

- **Seed 2, cw34** (night gate, 20:00):
  - FAIL 2: "he reaches his place in the hull from where he wakes, on his own feet".
  - FAIL 4: "the probe never had to put him at his place (helped 4, put back 0)".
  - The gate's way rule: "!! NO way on foot from where he wakes to his place in the hull by the way rule (straight 18.3 m)".
  - Where he stops: "20:22 he is STUCK on the way to the hull at (23.4, -126.8), 2.0 m to go". He touches `HULL_Mid` and an `items set by hand/boulder`. Maze boulders lie at (24.9, -126.9) (2.6 x 3.6 m, 2.0 m high), (20.5, -132.3) and (23.3, -122.7).
  - PULL-1 line: "wall at 101 deg; maze 12 boulders at 22 m".
  - **Second run: the same, at the same spot.**
- **Seed 13, cw30** (walk, noon):
  - "FAULT (the walk: stuck 9 times on the way, 359.1 m off); stuck 11 times; walked 51 m". He never leaves the crash.
  - Where he is held: (6.4 to 7.3, -143.1 to -143.9). He touches `HULL_Mid`, `DEB_Mid_SeatsR`, `DEB_Mid_Crate1` and `items set by hand/boulder`.
  - One maze boulder is 9.7 x 7.6 m with its middle at (18.2, -145.5): "the way passes 0.00 m from its box".
  - PULL-1 line: "wall at 180 deg; maze 11 boulders at 22 m".
  - **Second run: the same, 11 stucks, 51 m.**
- **Seed 1 (same build):** cw34 PASS, but the maze stood on his old route to the hull (19 stuck lines in Coder 3's file).
- **Why not the bot:** the spot is the same on every run.
- **What the maze explains on seed 2:** FAIL 2, the walk into the hull. It does **not** explain FAIL 4: check 4 stays red with the maze out (e355da9f3). That is bug 1b below.

### 1b. Seed 2: no standing way from the hull place to the wood pile, by the night gate's way rule (e355da9f3 and 69ea87f19; Coder 3 has seed 2 green on 819bd9abf)

- On e355da9f3, cw34 seed 2: "NO way on foot from his place to the pile for a standing body", then 58 stucks 3.5 m short.
- **Why the rule finds no way: its search box**, shown on 69ea87f19 by my office test cw42 (see 5). Not the crate, the corner rule or the world's things.
- **Outside the box:** whether it is walkable is open. The walks along it did not arrive, but the test stopped steering after each hold (see 5), and its narrowest place fits his body by 1 cm.

### 2. A new start lays the crash at a different angle on seed 7 (a wrong state, not on seed 1)

- **Gate:** cw31, seed 7. The first lay was at yaw 240. After the gate's forced new start (`Relay`) the crash was laid at **yaw 225**.
- The gate's "same world" check still passes ("the wake spot moved 0.00 m ... cover rocks 102 for 102"), because it does not compare the crash angle.
- **Repeats:** yes, 240 then 225 again on the second run.
- **Other seeds:** 2 and 3 keep 195/195, 13 keeps 285/285, and seed 1 keeps 15/15.
- **Gate or game:** the new start is the game's own lay, so the game. **On this build only the gate's forced new start is known to reach it**; Alt+R lays none (its note: `OneRig.StartOver` "laid NO new start within 15 s").
- Tested on 69ea87f19 (death restarts fresh): the angle stayed 240 over 3 lays (see "On 69ea87f19").

### 3. cw31 seed 7, item 2: a machine clips the rock (it repeated: 3 of 4 runs, 14, 0, 18 and 4 frames)

- First run: "FAIL 2: with the fix no machine was ever inside the rock (14 frames) and 6 of 6 reached him round it". 1 of 6 bodies was inside CoverRock_A; the control with the fix off had 1,299 frames.
- **Second run: PASS, 0 frames.** Seed 1 control: PASS.
- **Read as the gate:** the machines are forced 31 m away, straight through the rock. It came back in later runs (see "3 again" and the 69ea87f19 table): 3 of 4 runs on seed 7.

### 4. cw26 cannot run on a seed (the gate is made for seed 0 only)

`CwProbe.GazeFieldAndQuit` opens its own siege-field scene and sets the seed to 0 (CwProbeCalls.cs:124), so `-cwSeed` has no effect. It ran once: PASS. It was not rewritten.

## Open (not decided as the bot)

- **Check 5 of the walk gate** covers two different failures:
  - the thin tree's end out of reach for F ("the thin tree's end is out of reach (1.7 to 2.0 m): walk to its end"), on seeds 3 and 7. OPEN (ONE-WORLD-1.md: 5 of 10 runs on seed 1).
  - the wood set down far from the fire: seed 1 (36.6 m, ONE-WORLD-1.md:151) and on e355da9f3 seed 1 (34.3 m) and seed 13 (2.2 m).
  - Seed 13 did not have the F failure: only check 3 failed there, on both runs.
- **The crate snags at the mid hull without a maze boulder** (seed 3: 2, at DEB_Mid_Crate1/SeatsR + HULL_Mid; seed 7: 1, at DEB_Mid_Crate1 + HULL_Mid). He got free each time. On seed 1: tested on purpose, 4 walks, not held; the bot stuck once beside the seats and got free with the gate's jump/turn (see 5).

## Not findings

- **Seed 1 walk:** 2 stucks at (24.5, 174.4) on a rising slope with no objects touched. This is the bot.
- Deaths in the walk are not findings.

## Files

- `summary.txt`: one line per run (exit code, time, result).
- `traces/`: every run's CWPROBE / CW / PULL-1 lines as .txt, scrubbed of user names and home paths. `_again` = second run; `_ctrl` = the seed 1 control. (Folders named `logs` are ignored by the repo's .gitignore, so the first push had none.)
- `traces-e355da9f3/`: the same for the follow-ups.
- `traces-69ea87f19/`: every run on 69ea87f19 + my office tests (office/crate-2): cw42, cw43, cw44, cw34, cw31, cw30, cw26.

## Follow-ups on e355da9f3 (the maze taken out)

The Lead's order after the sweep. Builds:
- **e355da9f3**: clean survival/sleeper-1, with the maze taken out (startMazeOff).
- **e355da9f3+cw41**: office/crate-1 @ bff2826b7. This is e355da9f3 plus my test CwProbeCrate.cs (-cw41) and its line in CwProbe.cs's dispatcher. The game code is the same.

| run | build | result |
|---|---|---|
| cw41 (the crate test) seed 1, windowed, measuring at 20:00, walks at noon | e355da9f3+cw41 | measured; 4 walks, held 0 times |
| cw33 (Coder 3's hull place to wood pile) seed 1 | e355da9f3+cw41 | measured: the way is open (0.10 m from the pile) |
| cw33 seed 2 | e355da9f3+cw41 | measured: the way rule reaches 0.03 m from the pile; the straight line hits HULL_Mid at 3.25 to 4.5 m |
| cw30 seed 13 (`-cw30 -cwNoon`) | e355da9f3+cw41 | **accepted**: stuck 0 times, 445 m, maze out; DEAD in the raid (not a finding); FAIL 5 is the wood set down 2.2 m off ("Q lets the tree go") |
| cw34 seed 2 | e355da9f3 | **1 FAILED** (item 4, helped 4): "NO way on foot from his place to the pile for a standing body", then "STUCK on the way to the pile (3.5 m to go)" 58 times |
| cw30 seed 2 | e355da9f3 | HOME with the core, 0 FAILED, stuck 1 (at the crate slot) |
| cw34 seed 1 | e355da9f3 | PASS |
| cw30 seed 1 | e355da9f3 | stuck 0; DEAD carrying wood; FAIL 5 is the known one (the wood lies 34.3 m from the fire) |
| cw31 seed 7 | e355da9f3 | **1 FAILED**: 18 frames, 2 bodies inside the rock; the crash at yaw 240, then 225 again |
| cw31 seed 1 | e355da9f3 | PASS, 0 frames; yaw 15/15 |
| cw26 (its own field, seed 0) | e355da9f3 | PASS |

There were no game exceptions in any of these logs. The traces are in `traces-e355da9f3/`.

### 5. The slot between DEB_Mid_Crate1 and DEB_Mid_SeatsR (every seed, the wreck itself)

The wreck's own frame: the root is the wake spot, and across/along are metres in the wreck's turn. The crate's middle is at (-14.1, -3.2) and the seat row's middle at (-14.6, -1.7).

**Every crate stuck from the sweep lands within about 1 m of the slot's middle (-14.4, -2.2):**
- seed 2: (-13.0, -3.0), and on e355da9f3 (-13.8, -1.9)
- seed 3: (-14.9, -2.5) and (-15.2, -3.4)
- seed 7: (-14.6, -4.4)
- seed 13: (-13.6 to -13.9, -1.5 to -1.8)

**The gap against his body** (measured on the line between the two parts' middles only, so crude):
- His width: CharacterController radius 0.35 + skin 0.04, both sides = **0.78 m**. The way rule's body is 0.30 m radius, 0.60 m wide.
- Crate to DEB_Mid_SeatsR: 0.50 m free, from knee to head. 0.28 m less than his width.
- Crate to DEB_Mid_SeatsL: 0.86 m. 8 cm more than his width.

**Toward it by W and the mouse, seed 1 (cw41):** he reached the far side both ways at both gaps, in 2.1 to 3.9 s; the path was not recorded. Not held in 4 walks.
- On the way to the start spot he was counted stuck once (3 s without 0.3 m of movement while W was held) at wreck (-11.1, -4.5) = world (-3.7, -131.0), touching DEB_Mid_SeatsL, HULL_Mid and the body keep-out. The gate's Space + 60 degree turn freed him, so whether W alone frees it is unknown.

**Seed 2: the pile trip and the night gate's red (proved on 69ea87f19 + office test cw42).**
- His place: wreck (-15.8, -6.2) in HULL_Mid; the pile: wreck (-16.2, +0.9); straight 7.1 m. The crate's middle is 1.86 m from the straight line, SeatsR's 1.44 m, SeatsL's 3.23 m.
- One flood with WayOnFoot's own rules (0.25 m cells, a 0.3 m step, a 0.30 m body, the ends at the nearest free cell within 0.75 m), on four grids:

| grid | result | nearest to the pile |
|---|---|---|
| cw33's 24 m square | way, 19.8 m | 0.03 m |
| the same, with the world's fixed things | way, 19.6 m | 0.50 m |
| cw33's grid cut to cw34's box (x 18.71 to 30.21, z -139.68 to -122.68) | **no way** | 3.71 m |
| cw34's own box and grid (the game's WayOnFoot) | **no way** | 4.01 m |
| cw34's grid widened 7 m each side | way, 19.6 m | 0.00 m |

- **The search box decides.** The corner rule (no diagonal past a taken corner) is the same line in both and changes nothing when switched off. The world's things change nothing.
- cw33's way (63 cells, 19.8 m) goes out through the hull's east side and round outside. It leaves cw34's box on the east only, by 0.97 m (its points 21 to 35). It does not pass the crate.
- Its narrowest place for his real body: wreck (-21.5, -7.0), free to a radius of 0.40 m, by DEB_Mid_Jam1. His radius with skin is 0.39 m.
- **Walked along cw33's way with W and the mouse** (69ea87f19 + office test cw42 @ 0838d43f8; FORCED: noon, the machines held, put at his hull place to start): 4 walks and their walks back, none arrived.
- **A fault in my test (found 12-25):** after a hold is counted, the test prints for about 3 s with W held and the mouse not steering, so he walks wherever the camera last faced (the trace's -0.59 to -0.99 "along"). The later holds and the ends 10.1 m and 7.4 m short can come from that.
- **The first hold of each walk was steered**, and it is not a body stuck in a gap: walk 1 at wreck (-20.1, -9.2), still moving at 1.14 m/s (+0.81 along), touching only COL_BERM_Wedge_Mid_Front within the skin; walk 2 at wreck (-20.2, -9.2), moving at 1.35 m/s but -0.59 along, away from his aim, the same touch. The test counts a hold as under 0.3 m in 2.5 s. Both were at point 6 to 7 of the way, not at its narrow place (point 28, wreck (-21.5, -7.0)), and not touching DEB_Mid_Jam1.
- **So "too narrow for him" at DEB_Mid_Jam1 is open:** the narrowest place is free to 0.40 m and he needs 0.39 m. Back 1's first hold IS there, at wreck (-21.2, -7.5), 0.00 m/s, touching DEB_Mid_Jam1 and COL_BERM_Wedge_Mid_Front; but back 1 started from where walk 1's unsteered print left him, so it proves no narrow place either. What stands for seed 2 is the search box (no way inside it). The way rule counts COL_ and BERM_ as walkable bank (CrashWatchRig.cs:670-674). Coder 3's new way on 819bd9abf does not depend on this.
- The walks, one by one (`traces-69ea87f19/cw42_walks_seed2.txt`):
  - walk 1, from his place: first hold (steered) at wreck (-20.1, -9.2) while moving; then held at wreck (-20.7, -8.2) after the unsteered print;
  - back 1, from where walk 1 stopped: held at wreck (-21.2, -7.5);
  - walk 2, from where back 1 stopped: first hold (steered) at wreck (-20.2, -9.2) while moving, then at wreck (-21.9, -6.3); ended 7.4 m from the pile;
  - walk 3, from where back 2 stopped (not from his place): held at (25.4, -131.7) by HULL_Mid, ended 3.4 m from the pile;
  - walk 4 and back 4 do not count: 0.0 s each, he was freezing (the clock had run on), and "You died (you froze)" followed.

**Without the maze, the crate alone does not hold the walk on seed 13** (stuck 0). The 9 stucks on the old build needed the maze boulder as well.

### 6. The crash angle after a new start (seed 7): why, and whether a player meets it

- `CrashWatchRig.LayCrash` picks the angle, in 15 degree steps, with the smallest height spread of `T.Ground.SurfaceHeight` (the live snow surface) under the fire points and the three hull parts. Nothing is refused.
- `LayStart` pins the spawn per seed (`pinAt`) but not the angle. So a new start searches again on snow that has changed, and on seed 7, where 240 and 225 must be close, it flips. This happened in 3 of 3 runs.
- **What a player can do:**
  - Death respawns him in place, with no new lay (LoopInventory.cs:382).
  - Loading a debug save (`OneRig.LoadDebug`) restores the ground, the snow and the player, and does **not** re-lay the crash.
  - A new lay comes only from the night scene's relay: the gate, or the debug Alt+R valley rebuild, which also resets the snow.
- **No normal-play path was found on e355da9f3.** That holds for e355da9f3 only: on 69ea87f19 death restarts fresh (see 2). A fix idea for the owner: pin the angle with `pinAt`, or search on `T.Gen.Height`.

### 3 again: cw31 seed 7, inside the rock

Seed 7 failed in 2 of 3 runs here (14, 0 and 18 frames), and again on 69ea87f19 (4 frames): 3 of 4; seed 1 had 0 frames in 2 of 2 runs. The gate sets the machines 22 m beyond the rock, so every inside frame comes while they walk round it. One or two bodies clip a corner of CoverRock_A (7.3 x 8.1 m) for about half a second. Low weight.

### 7. The nose spot on seed 1, with the lath (69ea87f19 + office test cw43 @ 994501a3b)

FORCED: noon, the machines held, put at the pile before each walk. The walks are W and the mouse.

- **The lath is not the cause.** In play, at the pile and after a walk: the stick's CapsuleCollider is enabled, not a trigger, kinematic, and `GetIgnoreCollision` with his controller is True. His controller is the same with and without it: radius 0.350, skin 0.040 (0.78 m wide), height 1.800, centre (0, 0.90, 0), step 0.30.
- **The pair, printed in play at every hold:** `Physics.GetIgnoreCollision` of his controller with the lath is True, and with the body keep-out (HoldRig's shieldCol, "Hold (hosted)/body keep-out") is True as well (the "[ignored]" in each hold line). Neither pushes him.
- **14 walks**, the pile to his place (10 with the lath, 4 empty). 7 went along the way rule's way, 7 aimed straight through (-22.8, -151.7); side offsets -0.30 to +0.30 m.
- **None of the 14 walks arrived.**
- **4 holds on the pile side of the nose; 1 of them (walk 10) is the narrow gap; the cause of 5, 7 and 13 is open, the test's own steering is not ruled out.** The push test at each (metres got of 0.60 by side, 0 = north; the same with overlap recovery on and off):
  - walk 5 (lath, way): (-24.64, -152.94), touching COL_BERM_Wedge_Nose_Open: N 0.60, NE 0.60, E 0.38, SE 0.33, S 0.60, SW 0.60, W 0.60, NW 0.60. He walked again 0.5 s later, at 1.5 to 1.6 m/s.
  - walk 7 (lath, way): (-25.04, -153.24), touching only the ground chunk (Chunk 7,7) within the skin: N 0.60, NE 0.60, E 0.55, SE 0.53, S 0.60, SW 0.60, W 0.60, NW 0.60.
  - walk 10 (lath, straight): (-23.25, 15.59, -151.63), touching COL_BERM_Wedge_Nose_Open and HULL_Nose: N 0.60, NE 0.60, E 0.57, SE 0.00, S 0.17, SW 0.56, W 0.60, NW 0.60. **The narrow gap.**
  - walk 13 (empty, way): (-23.77, 15.36, -151.66), touching COL_BERM_Wedge_Nose_Open: N 0.60, NE 0.60, E 0.56, SE 0.23, S 0.47, SW 0.60, W 0.60, NW 0.60.
  - In 5, 7 and 13 the west side he asks for gives the full 0.60 m. After the holds in walks 5 and 7 the trace prints about 1.5 m/s at -0.79 to -1.00 "along": he walks away from the point he asks for, for 2 s and more. Either the test turns him the wrong way or the print has the sign wrong. It is the test: after a hold is counted it prints for about 3 s with W held and no steering (see 5). That explains why the walks did not arrive, but not the first hold in walks 5, 7 and 13 (one each): their cause stays open. Before the walks are repeated: the fix, one walk on open snow that must arrive, and a print of the last 2 s before each hold.
- Too few walks to say by counting that the lath makes no difference. The proof is the printed pair above: it ignores his controller. Walk 10's cause is Coder 6's: the gap between HULL_Nose and COL_BERM_Wedge_Nose_Open takes a body 0.70 m wide, not 0.72; he is 0.78 m.
- **At walk 10:** asked at walk speed, got 0.00 m/s, with COL_BERM_Wedge_Nose_Open and HULL_Nose both within the skin, no overlap, and the pushes summing to 0.0 cm.
- **Coder 6's push test at walk 10** (20 steps of 3 cm, metres got of 0.60; 0 = north): N 0.60, NE 0.60, E 0.57, SE 0.00, S 0.17, SW 0.56, W 0.60, NW 0.60. The same with overlap recovery on and off. His place is to the south.
- **The same shape as seed 2:** held between a BERM_ wedge and the hull, which the way rule counts as walkable bank.
- The other holds were inside the nose, 0.6 to 0.8 m short of his place (HULL_Nose_Rack, Bunk, SeatR, BulkR, COL_BERM_Wedge_Nose_Tip). They are only in the straight-aimed walks (2, 4, 6, 8, 12, 14). This is the test's straight aim, not a bug: the walks along the way rule's way were never held there and ended when the 25 s ran out, and cw34 arrives 0.06 to 0.12 m from his place along the route on 69ea87f19 and 044c93a59.

## On 69ea87f19 (death restarts fresh; Alt+R loads the scene again)

The game code is survival/sleeper-1 @ 69ea87f19ab8dfde9b7d543cf95ddc8605cddfdb. The play copy carried my office tests on top (office/crate-2 @ bf77770f7, then fd0efeea5); no game code or gates were changed. Traces are in `traces-69ea87f19/`. No game exceptions in any of these logs.

| run | switches | build | result |
|---|---|---|---|
| cw31 + cw36, seed 7 | `-cw31 -cw36 -cw19 -cwSeed 7` | 69ea87f19 (+ office tests bf77770f7) | restart part PASS (10.9 s, then 10.8 s); **check 7 ok**: "turned 240.0 degrees (before 240.0) ... (3 lays took the first lay's turn)"; 1 FAILED: FAIL 2, the machine clip in the rock, 4 frames |
| cw31, seed 7 | `-cw31 -cwSeed 7` | same | 2 FAILED, but check 7 never ran: without `-cw19` there are no sleepers ("no sleeper or no patrol after the new start"); not the director's world |
| cw44, seed 1 (office test: die and Alt+R three times in one Play) | `-cw44` on the director's start line | 69ea87f19 (+ fd0efeea5) | **PASS**, 0 errors; see below |
| cw34, seed 1 | `-cw34` | same | PASS, but STUCK once: "02:22 he is STUCK on the way to the pile (3.6 m to go)" |
| cw31, seed 1 | `-cw31 -cw19` | same | **1 FAILED**: FAIL 7, "cover rocks 70 for 67" after the gate's forced new start (below) |
| cw30, seed 1 | `-cw30 -cwNoon` | same | stuck 0; FAIL 5 is the known one (the wood set down 24.7 m from the fire spot); then DEAD to the machines (not a finding), and the world stopped |
| cw26 (its own field, seed 0) | `GazeFieldAndQuit -cw26` | same | PASS |

**The seed 7 angle (bug 2) is gone on 69ea87f19.** The wreck kept yaw 240 over 3 lays, a death restart included.

**Three restarts in one Play, seed 1 (cw44).** cw44 uses Coder 3's cw36 parts, with cw36's FORCED set (moved, the clock turned, warmth cut, killed by a call) plus 3 s of W for footprints. Alt+R goes through the input system.
- Each restart came: the scene was in again in 10.3 / 10.3 / 10.2 s (Coder 3: 12 to 13 s), and the world had settled 21 s after the key.
- After each one: the same wreck (yaw 15), the same pile and hull place (0.000 m). The clock, warmth 100, health 100, deaths 0 and the 3 matches were as at the first start, and so were the 3 sleepers, the gaze and the patrol's clock.
- No old footprints: 0 pressed snow points, against 109 to 129 before each death. No old wood or fire. Nothing doubled.
- No error or exception.
- Memory: managed 144 / 145 / 145 / 146 MB; Unity allocated 949 / 910 / 914 / 914 MB. Scene objects 4211 / 4243 / 4247 / 4247; materials 357 / 418 / 418 / 418. It steps up after the first restart, then holds: no leak over three.
- A first pass without the sleeper switches (`cw44_seed1_plainstart`) had no sleepers at the first start, and a 14-boulder maze after each restart. That came from my switches, not the game.

**State the restart does not clear (code read).** The restart clears statics only through SubsystemRegistration methods (CrashWatchRestart.Fill), and 57 game files hold statics with none.
- The hooks (FireRig.ItemsCost/ItemsTake, WoodFire.NameHook, WoodAxe.SplitHook, WoodFireRig.RadiusHook, LoopRig.MouseHint/HandsTaken, LookTest.HandLamp, TrunkRig.Aimed, the LoopSound.Played subscribers) all unhook in OnDisable/OnDestroy.
- Left as they were: counters and switches, such as CrashWatchRocks' Drifts, BySleeper, Note and Tried/Allowed, GunDummy's counters, TrunkRig.SaidAll and WaterSurfaces' Last* values. None showed in play.

**cw31 seed 1, FAIL 7: cover rocks 70 for 67 after the gate's forced new start (Relay).**
- First lay: 70 rocks. 2 s later, a group of 3 was taken away: "dead tree stands on its spot (it came after the rocks) ... 410 m from the wake spot; 67 rocks stand".
- After the Relay: 70 rocks again, and no take-away line followed. So one group of 3 stands on a dead tree's spot, 410 m out.
- Under Alt+R (cw44) the count matched every time, so far this is only seen through the gate's Relay. On e355da9f3, cw31 seed 1 passed. Seen once.

### 044c93a59: death restarts by itself (an observation, not a gate)

On survival/sleeper-1 @ 044c93a59, I started it the director's way (GE > Play the sleeper world, seed 1) in a window, and no key was pressed for about 25 minutes (screen control was not granted, so this is not the hand play):
- "You died (the machines tore you down)" came 4 times. Each time the restart came by itself, 3.0 real s after the line, and the scene was in again after 10.7 / 10.3 / 10.3 / 10.2 s.
- After every restart the log reads "the old test's boulder maze is taken out ... 14 boulders ... 0.02 s after the scene loaded". So the maze does not come back after a death on the director's start line, by the log. No still.
- 0 exceptions.

## On 044c93a59 (death restarts by itself), seed 1

The game code is survival/sleeper-1 @ 044c93a59afdddfcc29ce107a0e0e085dee8ef42. The play copy carried my office test cw44 on top (office/crate-3 @ 54498c8df). No game code or gates were changed. Windowed, with Coder 3's switches plus `-cw19`. Traces are in `traces-044c93a59/`. 0 exception lines in every log.

| run | switches | result |
|---|---|---|
| cw44 (office test: three deaths in one Play, no key) | `-cw44` on the director's start line | PASS |
| cw31 | `-cw31 -cw19` | PASS |
| cw31 + cw36 | `-cw31 -cw36 -cw19` | 1 FAILED: "cover rocks 70 for 67" (below) |
| cw29 + cw36 | `-cw29 -cw36 -cw19` | 2 FAILED: the same rock line, after each of the two deaths |
| cw34 (the night) | `-cw34` | PASS, but STUCK once, the same as on 69ea87f19: "02:22 he is STUCK on the way to the pile (3.6 m to go)" |
| cw31 + cw38 (rifle, magazines) | `-cw31 -cw38 -cw19` | PASS |
| cw31 + cw39 (the raid sound) | `-cw31 -cw39 -cw19` | PASS |
| cw30 (walk) | `-cw30 -cwNoon` | stuck 0, 469 m; FAIL 5 is the known one (the wood set down 31.2 m from the fire spot); then DEAD to the machines while carrying wood (not a finding) |

**Three deaths, no key (cw44).**
- Each restart came by itself. He stood in the world 13.3 / 13.1 / 13.4 real s after the death line, 3 s of it the line.
- Every time: the same wreck, pile and hull place, and the first start's clock, warmth, health and pack (4: 1 magazine, 3 matches). The 3 sleepers, 70 cover rocks, no old footprints, nothing doubled.
- The maze, read at 8 s and at 15 s after each start: MazeRemoved 14, ProbeKeepMaze False, startMazeOff True. It does not come back.
- Memory: managed 143 / 145 / 145 / 146 MB; Unity allocated 942 / 917 / 919 / 919 MB. No leak.
- The scene's objects by name against the first start: +21 / +37 / +33. "snow pad" +11 / +27 / +23, and every time the same +10 of dead-tree parts (stem +5, charred stump +3, charred snag +1, charred trunk +1). The dead trees come back with 10 parts more than at the first start. Cause not looked at.

**Bug: the cover rocks are not always the same world on seed 1** (also on 69ea87f19, cw31, above).
- The first lay of a Play comes out one of two ways:
  - 31 groups, 73 rocks, refused "something stands there 1 (last: snag 21 m)"; the late look then takes the group of 3 on a dead tree 410 m out: **70**.
  - 30 groups, 70 rocks, refused "something stands there 2 (last: marker)"; the late look still takes the 410 m group: **67**.
- Every restart got 70. The lay after the Relay refused the dead tree's spot, so **70 is the usual world and the first lay with 67 is the faulty one**. The gates that compare the first start with a restart fail when the first start got 67. Low weight: seen only through the gate's Relay and restarts.
- "marker" is FrozenDead's rifle pole beside a frozen body (Camp/FrozenDead.cs:294). It is made as a primitive, and its collider is removed with Destroy(), which acts only at the end of the frame. Not proved: the lay's overlap test may sometimes see that collider before it goes.

**A plain Play, no key (an observation).** Started the director's way (GE > Play the sleeper world), seed 1, nothing pressed for about 25 min (`plain_play_unattended_seed1.txt`):
- 4 deaths to the machines. Each restart came by itself 3.0 s after the line, and the scene was in again after 10.7 / 10.3 / 10.3 / 10.2 s.
- The maze was taken out after each one.

**OFFICE-FIRST-TEN-1:** scripted, see office/first-ten-1 (scripted input events, not a hand play).
