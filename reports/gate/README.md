# TRUNK-GATE-1: the trunk gate (v1)

Office Coder, 29 Dec 2026, branch `office/trunk-gate-1`, made from `origin/survival/sleeper-1` at 3ef998a2c. No game code was changed.

## What the gate does NOT prove (read this first)

1. **Very little of the game is covered.** Only five checks on the trunk run without a window and pass today:
   - compile
   - the seed 1 start
   - the plain start walk (cw37)
   - the warmth-rays run (cw32)
   - the player-rig count

   A green gate means: it builds from git's files alone, the crash world starts on seed 1 with no refused sheet and no exception, he walks 40 m from the plain start, cw32 runs to its end, and there is one player. It does **not** cover wood, fire, cold, raids, climbing, the camera, the HUD, how anything looks, save and load, the restart, the night, or any seed but 1.
2. **Most bot checks need a real game window.** Without graphics they crash while drawing (`Camera.Render` → `GfxDevice::DrawSharedGeometryJobs`, exit 139) or fail on `RenderTexture.Create`. They stay out; see "Needs a window" below.
3. **The clean start does not prove that his laptop can download the LFS files.** The gate's fresh checkout takes LFS files from this PC's local store. The Office Lead tests the download.
4. **Unity's Library cache is kept between runs**, so a run takes minutes. Unity checks it against the files and rebuilds what changed, so a file missing from git still goes missing in the gate. A Library that is broken in some other way could hide a fault that a truly empty Library would show. A first run on a new PC imports everything and can take longer than the compile step's 900 s limit (it then goes RED).
5. **cw32 (warmth-rays) is a measure, not a judge.** It goes red only if it crashes, does not finish or loses its RESULT line. The same holds for any part of a check that only reports.
6. **The checks run in order and each starts Unity again.** A timed-out Unity is killed with `timeout -k 30`; its helper processes may stay alive for a while afterwards.

## How to run it

From any checkout of the play branch (bash: Git Bash on Windows, or a normal shell on mac or Linux). No path of one PC is written in.

```
bash tools/studio/trunk-gate.sh                                       # tests this folder's last commit (HEAD)
bash tools/studio/trunk-gate.sh --commit origin/survival/sleeper-1    # tests another commit, e.g. the trunk
bash tools/studio/trunk-gate.sh --steps tools/studio/trunk-nightly.txt  # the nightly list
bash tools/studio/trunk-gate.sh --list                                # prints the steps
```

- **`--tests "ASM;ASM" --baseline FILE`** adds an EditMode test step for those assemblies. The failed tests go to `reports/gate/<commit>-tests.txt`. With a baseline (that list from the trunk), only a failure NOT on it is red. The merges use it for the fire tests (`GE.Survival.Fire.Tests;GE.Survival.FireScene.Tests`).
- **switches-list** (no Unity, always on): RED when `reports/gate/SWITCHES.md` and the game's own list of the director's switches (the `Sw` rows in the game's code: each area registers its own, SHEET-READER-1) name different switches.

- **Unity:** `UNITY` if set. Otherwise the version in `GrandEngine/ProjectSettings/ProjectVersion.txt` (6000.6.10f1), from the Unity Hub's usual folders, then the Hub's own other install folder.
- **The gate never runs in your folder.** It tests the commit in its own checkout beside it (`<your folder>-gate`, or `TRUNK_GATE_DIR`).
  - **Each run:** `git checkout -f --detach <commit>` (his fetch), then every file git does not know is removed, except Unity's Library cache. The step is RED if any file git does not know is left, or if a file reads changed right after checkout.
  - **What this means:** a file that is not in git cannot make it green, a change you have not committed is not tested (the gate says so), and your own Unity Editor can stay open.
- **Batch only:** `-batchmode -nographics`, no window, one Unity at a time.
- **Output:**
  - One line per step: `GREEN <step> (<s>)` or `RED <step> (<s>): <why>`, plus the step's own fail lines.
  - The last line is `GATE GREEN` (exit 0) or `GATE RED` (exit 1).
  - It is all written to `reports/gate/<commit>.txt`.
  - Unity logs go to `reports/gate/logs/<commit>/`, which git ignores.
- **What counts as RED:** a step is RED if any of these happens:
  - Unity was not found or did not start.
  - The step left no log or timed out.
  - Unity crashed.
  - The log has a compile error or `SHEET REFUSED`.
  - The exit code is not 0.
  - The step's own pass line is missing.
  - The seed 1 start step also goes RED on any exception.
  - After a red compile, the other steps are "not run" and count as RED.

## The steps (about 6 to 7 minutes on this PC)

| step | what | time | green when |
|---|---|---|---|
| fresh-checkout | the commit alone in the gate's checkout, as his laptop fetches it | 98 s the first time, 0-8 s after | nothing but git's files and the Library |
| compile | Unity opens the project in batch and quits | 55-138 s (more when much changed) | exit 0, no `error CS` |
| seed1-start | crash world, seed 1, the sleeper start (`CwProbe -cw38 -cwQuiet15 -cwQuietStand -cwQuietMin 1`): he wakes, stands one minute | 97 s | `RESULT cwQuiet15 seed 1: PASS`, no `SHEET REFUSED`, no exception |
| plain-start-walk | `CwProbe -cw31 -cw37`: the plain Play start at 20:00, W alone for 40 m, no climb begins | 67 s | `RESULT cw37 seed 1: PASS` |
| warmth-rays | `CwProbe -cw32`: the NaN-warmth source probe, runs to its end | 88 s | a `RESULT cw32 seed 1:` line, exit 0 |
| player-rig | `PlayerRigGate.Gate`: one player at every moment a second could appear (Playground) | 17 s | `PLAYER RIG GATE PASSED` |

## Proof

**Green on the trunk**, from a fresh checkout of 3ef998a2c:
```
TRUNK GATE 3ef998a2c (Art's corrected Nose, Mid, Tail (main 594c98867 + f8199b729) re-import), 2026-12-29 04:29, Unity 6000.6.10f1
GREEN fresh-checkout (98 s): 3ef998a2c checked out alone, nothing but git's files and Unity's Library cache
GREEN compile (122 s)
GREEN seed1-start (97 s)
GREEN plain-start-walk (67 s)
GREEN warmth-rays (88 s)
GREEN player-rig (17 s)
all steps: 391 s; logs in reports/gate/logs/3ef998a2c/
GATE GREEN
```
The four-step version before it was green 3 times on the trunk, in 188-194 s.

**Red on two planted faults.** Both were local commits made with git plumbing on top of 3ef998a2c, never pushed, deleted after.

1. Compile error (one new file returning a string as an int):
```
TRUNK GATE 7cd0096b4 (scratch (local only, never pushed): planted compile error), 2026-12-29 04:45
GREEN fresh-checkout (8 s): 7cd0096b4 checked out alone, nothing but git's files and Unity's Library cache
RED   compile (55 s): compile error: _Survival\Swarm\GateRedScratch.cs(1,99): error CS0029: Cannot implicitly convert type 'string' to 'int'
RED   seed1-start (0 s): not run, the compile step is red
RED   plain-start-walk (0 s): not run, the compile step is red
RED   warmth-rays (0 s): not run, the compile step is red
RED   player-rig (0 s): not run, the compile step is red
GATE RED
```
2. Behaviour fault. The sheet row `player.walk,1.5` was changed to `player.walk,0.2`, a value inside the row's own range, so the loader accepts it. The sheet loads and the world starts. The walk check goes red on what he does:
```
TRUNK GATE a42ba245b (scratch (local only, never pushed): planted behaviour fault player.walk 0.2), 2026-12-29 04:38
GREEN fresh-checkout (0 s)
GREEN compile (138 s)
GREEN seed1-start (100 s)
RED   plain-start-walk (70 s): exit code 1: CWPROBE RESULT cw37 seed 1: 1 FAILED
      fail line: CWPROBE   FAIL W alone for 40 m: he HUNG 1.9 m out (W held, less than 0.3 m in 3 s); after Left Ctrl and W he moved 2.4 m
GREEN warmth-rays (87 s)
GREEN player-rig (16 s)
GATE RED
```
3. Before these two, an earlier run of the planted compile error went red at `fresh-checkout`. I had stored the file with Windows line ends, so git showed it changed right after checkout. That was a fault in my planting, not in the code. It shows that the checkout check catches a commit that does not check out to itself.

## Nightly (passes, but takes about ten minutes or more)

| check | time | note |
|---|---|---|
| cw34 first night (`CwProbe -cwSeed 1 -cw34`) | 600 s | `RESULT cw34 seed 1: PASS` on 29 Dec |

## Needs a real game window

These crash or fail without graphics, so the gate leaves them out. The laptop or the home desktop can run them in a window.
- SleeperWorldGate, TrailWorldGate, PlateGate, AxeWorldGate
- PlaygroundWorldGate, PlaygroundCarryGate
- FireStatusGate (its own header says it must run windowed)
- OneSceneTools.Check, AnimCheck.Check (AnimCheck also rewrites `Anim/Settings/AnimSettings.asset`)
- CwProbe `-cwIce`, `-cwSwim`, `-cw31 -cw38`, `-cw31 -cw39`
- By their own headers ("no -nographics"): FreeClimbGate.Gate, PlaygroundClimb.Gate, the MixPlayTools climb, crouch, dodge and hand gates

## Red today on the trunk without a window (cause not known; for their owners, not the gate)

| check | time | what it said | cause |
|---|---|---|---|
| cw40 clothes (`-cw40`) | 130-211 s | red 3 of 3: DEAD twice ("the machines tore you down" while searching for cloth), FAULT once (0 of 4 bench pieces) | not known |
| LoopHomeGate (seeds 1-8) | 56 s | `HOMEGATE FAIL seed 5: flat circle ... height range 5.5 m (page rule 5)`, a near miss on one seed | not known (the Office Lead is reading it) |
| cw41 + cw19 sheet load | 67 s | `RESULT cw41 seed 1: 2 FAILED` | not known |
| cw31 + cw36 restart | about 24 min | `RESULT cw36 seed 1 (the restart part): 16 FAILED` | not known |
| cwCoreF hold gate | 348 s | exit 1 | not known |
| cwFallSave | 421 s | `1 FAILED (the world did not come up)` | not known |
| cwFirstBlack | 820 s | `1 FAILED` | not known |
| cwNoHull | 420 s | `2 FAILED` | not known |

**Not checks:** ItemsTools.Proof (pictures), and the MakeScene, MakeAssets, Stills and Film entries.

**Not run:** the checks of older prototype scenes that the play branch no longer starts from:
- the FireScene Night1, Cold1, Terrain1b, Biome1 and Stam1 probes
- Terrain1/1b
- the Siege, Gun, Grid, Stair, Swarm3, Floor and Ice-night scenes
- SwarmGate
- WatchBeam, Dig, Snow, Move, World and Core scene checks
- tools/bot

In all there are 219 batch entry methods in the Editor code. The 30 runs on 29 Dec covered 25 checks.

## Later (not in v1)

- **Compare with the trunk:** for checks that run without a window but are red on the trunk, keep the trunk's fail lines and go red only on a new one. Only checks that give the same fail lines twice in a row qualify.
- **SWITCHES.md, checked by the gate:** red when a switch named there no longer exists, or when it differs from the list the code reads (comes with the director's local switches file).
- **The window checks** on the laptop or the home desktop.
