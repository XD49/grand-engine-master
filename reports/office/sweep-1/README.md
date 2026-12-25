# OFFICE-SWEEP-1: bug sweep of the combined world on seeds 2, 3, 7 and 13

**Would meet the director on seed 1: nothing found would.** Everything below needs a seed other than 1. The seed 1 controls on the same build pass (cw31, cw34) or fail only in the known way (cw30, item 5).

One thing on seed 1 is also on every other seed: the 0.5 m slot between DEB_Mid_Crate1 and DEB_Mid_SeatsR in the mid hull (see the follow-ups on e355da9f3 at the end). On seed 1 his place and the pile are in the nose, so the director's trips do not cross it. Walking straight at it from either side, he goes round the crate's end in 2 to 4 s and is never held.

Every run was on **1f88dd04e1f241af58e9ddc7ec414daaf1f77a90**, the build this branch was cut from, with graphics on an RTX 3070. No game code or gates were changed. One Unity process ran at a time.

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
| cw30 walk | 4 stucks (bot) | 2 stucks (bot), known item 5 | 1 stuck (bot), known item 5 | **FAULT: never leaves the crash**, the same on the second run | 2 stucks (bot), known item 5 |
| cw26 | cannot run per seed (see 4) | | | | ran once: PASS |
| crash yaw | 195 | 195 | 240, then **225 after a new start** | 285 | 15 |

There were no game exceptions in any of the 40 logs. Only the editor's UIElements.UIR render lines appeared; they are not counted. The cw31 NaN line is the gate's own forced test. The rock bank was taken out in frame 5 on every seed, and none of the stills showed it standing or vanishing.

## Bugs

### 1. The PULL-1 boulder maze is laid against the crash hull (seeds 2 and 13, not seed 1)

**The game's fault, not the gate's or the bot's.** `Expedition.Maze()` (Camp/Expedition.cs, around line 176) places the maze toward the nearest wall, 14 to 30 m from the camp centre. Its `Free()` check keeps boulders off three things only: the camp circle (9 m plus the boulder's size), the lying tree and water. **Nothing keeps them off the crash wreck.** On seed 1 the wall is at 191 degrees and the hull at yaw 15, so the maze lies away from the hull. On seeds 2 and 13 it lies on the hull.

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
- **Seed 1 (same build):** cw34 PASS, and the walk is not held at the hull.
- **Why not the bot:** the gate's own way rule finds no path on foot (seed 2), and the spot is the same on every run.

### 2. A new start lays the crash at a different angle on seed 7 (a wrong state, not on seed 1)

- **Gate:** cw31, seed 7. The first lay was at yaw 240. After the gate's forced new start (`Relay`) the crash was laid at **yaw 225**.
- The gate's "same world" check still passes ("the wake spot moved 0.00 m ... cover rocks 102 for 102"), because it does not compare the crash angle.
- **Repeats:** yes, 240 then 225 again on the second run.
- **Other seeds:** 2 and 3 keep 195/195, 13 keeps 285/285, and seed 1 keeps 15/15.
- **Gate or game:** the new start is the game's own lay, so the game. But the gate forces it: its note says Alt+R (`OneRig.StartOver`) "laid NO new start within 15 s". Whether a player can reach this depends on what path a new start after death takes.

### 3. cw31 seed 7, item 2: one machine clipped the rock for 14 frames (did not repeat)

- First run: "FAIL 2: with the fix no machine was ever inside the rock (14 frames) and 6 of 6 reached him round it". 1 of 6 bodies was inside CoverRock_A; the control with the fix off had 1,299 frames.
- **Second run: PASS, 0 frames.** Seed 1 control: PASS.
- **Read as the gate:** the machines are forced 31 m away, straight through the rock. A one-off brief clip, kept here only for the record.

### 4. cw26 cannot run on a seed (the gate is made for seed 0 only)

`CwProbe.GazeFieldAndQuit` opens its own siege-field scene and sets the seed to 0 (CwProbeCalls.cs:124), so `-cwSeed` has no effect. It ran once: PASS. It was not rewritten.

## Not bugs (bot or known)

- **cw30, F on the thin tree** (FAIL 5, "the thin tree's end is out of reach (1.7 to 2.0 m): walk to its end") on seeds 3, 7 and 13. This is the known open item on seed 1 (ONE-WORLD-1.md, 5 of 10 runs: bot aim or game). It is not new.
- **cw30 seed 1, wood dropped 36.6 m from the fire** (FAIL 5): the known red seen on seed 1 (ONE-WORLD-1.md:151).
- **Walk stucks at the mid hull without a maze boulder** (seed 3: 2, at DEB_Mid_Crate1/SeatsR + HULL_Mid; seed 7: 1, at DEB_Mid_Crate1 + HULL_Mid). The bot got free each time, so this is read as the bot's own snag on the wreck debris.
- **Seed 1 walk:** 2 stucks at (24.5, 174.4) on a rising slope with no objects touched. This is the bot.
- Deaths in the walk are not findings.

## Files

- `summary.txt`: one line per run (exit code, time, result).
- `logs/`: every run's CWPROBE / CW / PULL-1 lines, scrubbed of user names and home paths. `_again` = second run; `_ctrl` = the seed 1 control.

## Follow-ups on e355da9f3 (the maze taken out)

The Lead's order after the sweep. Builds:
- **e355da9f3**: clean survival/sleeper-1, with the maze taken out (startMazeOff).
- **e355da9f3+cw41**: office/crate-1 @ bff2826b7. This is e355da9f3 plus my test CwProbeCrate.cs (-cw41) and its line in CwProbe.cs's dispatcher. The game code is the same.

| run | build | result |
|---|---|---|
| cw41 (the crate test) seed 1, windowed, measuring at 20:00, walks at noon | e355da9f3+cw41 | measured; 4 walks, held 0 times |
| cw33 (Coder 3's hull place to wood pile) seed 1 | e355da9f3+cw41 | measured: the way is open (0.10 m from the pile) |
| cw33 seed 2 | e355da9f3+cw41 | measured: the way rule reaches 0.03 m from the pile; the straight line hits HULL_Mid at 3.25 to 4.5 m |
| cw30 seed 13 (`-cw30 -cwNoon`) | e355da9f3+cw41 | stuck **0** times, 445 m; DEAD in the raid (not a finding); FAIL 5 is the wood set down 2.2 m off ("Q lets the tree go") |
| cw34 seed 2 | e355da9f3 | **1 FAILED** (item 4, helped 4): "NO way on foot from his place to the pile for a standing body", then "STUCK on the way to the pile (3.5 m to go)" 58 times |
| cw30 seed 2 | e355da9f3 | HOME with the core, 0 FAILED, stuck 1 (at the crate slot) |
| cw34 seed 1 | e355da9f3 | PASS |
| cw30 seed 1 | e355da9f3 | stuck 0; DEAD carrying wood; FAIL 5 is the known one (the wood lies 34.3 m from the fire) |
| cw31 seed 7 | e355da9f3 | **1 FAILED**: 18 frames, 2 bodies inside the rock; the crash at yaw 240, then 225 again |
| cw31 seed 1 | e355da9f3 | PASS, 0 frames; yaw 15/15 |
| cw26 (its own field, seed 0) | e355da9f3 | PASS |

There were no game exceptions in any of these logs. The logs are in `logs-e355da9f3/`.

### 5. The slot between DEB_Mid_Crate1 and DEB_Mid_SeatsR (every seed, the wreck itself)

The wreck's own frame: the root is the wake spot, and across/along are metres in the wreck's turn. The crate's middle is at (-14.1, -3.2) and the seat row's middle at (-14.6, -1.7).

**Every crate stuck from the sweep lands within about 1 m of the slot's middle (-14.4, -2.2):**
- seed 2: (-13.0, -3.0), and on e355da9f3 (-13.8, -1.9)
- seed 3: (-14.9, -2.5) and (-15.2, -3.4)
- seed 7: (-14.6, -4.4)
- seed 13: (-13.6 to -13.9, -1.5 to -1.8)

**The gap against his body:**
- Crate to DEB_Mid_SeatsR: 0.50 m free, from knee to head. This was measured on the line between the two parts' middles only, so it is crude.
- Crate to DEB_Mid_SeatsL: 0.86 m.
- His body: a CharacterController of radius 0.35, so 0.70 m wide. The way rule's body is 0.30 m radius, 0.60 m wide.

**Through it by W and the mouse, seed 1:** through both ways at both gaps, in 2.1 to 3.9 s, never held, because he slides round the crate's end. On the way to the start spot the bot stuck once, at (-11.1, -4.5), and freed itself.

**Seed 2's pile trip goes through it.** On seed 2 his hull place is in HULL_Mid, at (-15.7, -6.2), and the pile is at (-16.2, +0.9). The night gate's "3.5 m to go" is at (-16.0, -2.6), at the slot. cw33's flood fill (a 0.30 m body) reaches the pile, while cw34's way rule says there is no way. Neither fits his 0.35 m body.

**Without the maze, the crate alone does not hold the walk on seed 13** (stuck 0). The 9 stucks on the old build needed the maze boulder as well.

### 6. The crash angle after a new start (seed 7): why, and whether a player meets it

- `CrashWatchRig.LayCrash` picks the angle, in 15 degree steps, with the smallest height spread of `T.Ground.SurfaceHeight` (the live snow surface) under the fire points and the three hull parts. Nothing is refused.
- `LayStart` pins the spawn per seed (`pinAt`) but not the angle. So a new start searches again on snow that has changed, and on seed 7, where 240 and 225 must be close, it flips. This happened in 3 of 3 runs.
- **What a player can do:**
  - Death respawns him in place, with no new lay (LoopInventory.cs:382).
  - Loading a debug save (`OneRig.LoadDebug`) restores the ground, the snow and the player, and does **not** re-lay the crash.
  - A new lay comes only from the night scene's relay: the gate, or the debug Alt+R valley rebuild, which also resets the snow.
- **No normal-play path was found.** A fix idea for the owner: pin the angle with `pinAt`, or search on `T.Gen.Height`.

### 3 again: cw31 seed 7, inside the rock

Seed 7 failed in 2 of 3 runs (14, 0 and 18 frames); seed 1 had 0 frames in 2 of 2 runs. The gate sets the machines 22 m beyond the rock, so every inside frame comes while they walk round it. One or two bodies clip a corner of CoverRock_A (7.3 x 8.1 m) for about half a second. Low weight.
