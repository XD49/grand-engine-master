# TRUNK-GATE-1: the trunk gate

Office Coder, 29 Dec 2026, branch `office/trunk-gate-1` made from `origin/survival/sleeper-1` at 3ef998a2c. No game code was changed.

## Weak points first

1. **The gate covers very little of the game.** Today, only 4 checks on the trunk pass in batch `-nographics`: compile, the seed 1 start, the plain start walk (cw37) and the player-rig count. Nearly every other bot gate takes stills through a camera. Without graphics, Unity crashes in `Camera.Render`, or the check fails on `RenderTexture.Create`. This includes the sleeper-world, trail, plate, axe, playground-carry, climb, ice, swim and anim checks. Those need a window (and so the GPU) and stay out. A green gate means "it builds, the world starts on seed 1 without a refused sheet or an exception, he walks 40 m from the plain start, and there is one player". It does not mean wood, fire, cold, raids, climbing or the camera still work as he liked them.
2. **Several checks on the trunk are red today.** They are not in the gate because they do not pass now. The table below lists each one. They need their owners, not the gate.
3. **The cw40 clothes gate is red 3 times out of 3 on the trunk** (seed 1). Two runs ended DEAD ("the machines tore you down" while searching for cloth) and one ended FAULT (0 of 4 bench pieces). On its own branch it flaked. On the trunk it does not pass at all, so it is on the "fails today" list, not the nightly list.
4. **The checks write into the checkout.** They write their own report files, and the anim check rewrites `Anim/Settings/AnimSettings.asset` (clip speeds). The gate notes which tracked files were already changed before it ran. After each step it puts back any tracked file that the step changed (`git checkout -- <file>`) and says how many. Files you had already changed are never touched. Untracked files that the checks make (stills, frames) are left where they are.
5. **A timed-out Unity is killed with `timeout -k 30`.** Its helper processes (import workers, shader compiler) may stay alive for a while afterwards. If the next run then reports "another Unity has this project open", wait a minute.
6. **One seed, no window, no GPU.** The gate does not check how anything looks, nor any seed other than 1.
7. **Timing is from this PC.** These times are with a warm Library. A first run on a fresh checkout imports everything and can take far longer than 15 minutes. The compile step has a 900 s limit and goes RED if the limit runs out.

## How to run it

From any checkout of the play branch (bash: Git Bash on Windows, or a normal shell on mac or Linux):

```
bash tools/studio/trunk-gate.sh
```

- **Unity:**
  - If `UNITY` is set, the gate uses that path.
  - Otherwise it takes the version from `GrandEngine/ProjectSettings/ProjectVersion.txt` (6000.6.10f1) and looks in the Unity Hub's usual folders on Windows, mac and Linux, then in the Hub's own other install folder (`secondaryInstallPath.json`).
  - No path of one PC is written in the script.
- **Batch only:** every step runs `-batchmode -nographics`, with no window, one Unity at a time. Close the Editor on this project first.
- **Output:**
  - One line per step: `GREEN <step> (<s>)` or `RED <step> (<s>): <why>`.
  - The last line is `GATE GREEN` (exit 0) or `GATE RED` (exit 1).
- **Report file:**
  - Everything is written to `reports/gate/<commit>.txt`.
  - The commit gets `-dirty` when Assets, ProjectSettings or Packages have changes that are not committed.
  - Unity logs go to `reports/gate/logs/<commit>/`, which git ignores.
- **What counts as RED:** a step is RED if any of these happens:
  - Unity was not found, did not start or left no log.
  - The step timed out.
  - Unity crashed.
  - The log has a compile error or `SHEET REFUSED`.
  - The exit code is not 0.
  - The step's own pass line is missing from its log.
  - The seed 1 start step also goes RED on any exception.
- **Nightly list:** `bash tools/studio/trunk-gate.sh --steps tools/studio/trunk-nightly.txt`
- **Steps:** `bash tools/studio/trunk-gate.sh --list` prints them.

## What the gate runs (merge gate, about 4 minutes)

| step | what | time on this PC | pass line |
|---|---|---|---|
| compile | Unity opens the project in batch and quits | 52 s | exit 0, no `error CS` |
| seed1-start | crash world, seed 1, the sleeper start (`CwProbe -cw38 -cwQuiet15 -cwQuietStand -cwQuietMin 1`): he wakes, stands one minute | 97 s | `RESULT cwQuiet15 seed 1: PASS`, no `SHEET REFUSED`, no exception |
| plain-start-walk | `CwProbe -cw31 -cw37`: the plain Play start of the sleeper world at 20:00, W alone for 40 m, no climb begins | 66 s | `RESULT cw37 seed 1: PASS` |
| player-rig | `PlayerRigGate.Gate`: one player at every moment a second could appear (Playground) | 18 s | `PLAYER RIG GATE PASSED` |

## Nightly (passes, but about ten minutes or more)

| check | time | note |
|---|---|---|
| cw34 first night (`CwProbe -cwSeed 1 -cw34`) | 600 s | `RESULT cw34 seed 1: PASS` on 29 Dec |

## Every batch check found on the trunk, and where it stands (run 29 Dec on 3ef998a2c, seed 1, `-nographics`)

**Passes, in the gate:** compile; seed1-start; cw37 plain start walk; PlayerRigGate.

**Passes, nightly:** cw34 first night (600 s).

**Red today (not flaky, real fails; for their owners):**

| check | time | what it said |
|---|---|---|
| cw40 clothes (`-cw40`) | 130-211 s | red 3 of 3: DEAD twice (machines), FAULT once (0 of 4 bench pieces) |
| LoopHomeGate (seeds 1-8) | 56 s | `HOMEGATE FAIL seed 5: flat circle ... height range 5.5 m (page rule 5)` |
| FireStatusGate | 74 s | `LOOPC FAIL 0: the kindling pile lit with a match (6 tries)` |
| cw41 + cw19 sheet load | 67 s | `RESULT cw41 seed 1: 2 FAILED` |
| cw31 + cw36 restart | about 24 min | `RESULT cw36 seed 1 (the restart part): 16 FAILED` |
| cwCoreF hold gate | 348 s | exit 1 |
| cwFallSave | 421 s | `1 FAILED (the world did not come up)` |
| cwFirstBlack | 820 s | `1 FAILED` |
| cwNoHull | 420 s | `2 FAILED` |

**Needs a window or the GPU (Unity crashes in `Camera.Render` or fails on `RenderTexture.Create` without graphics; left out, by order):**
- SleeperWorldGate, TrailWorldGate, PlateGate, AxeWorldGate
- PlaygroundWorldGate, PlaygroundCarryGate
- OneSceneTools.Check, AnimCheck.Check
- CwProbe `-cwIce`, `-cwSwim`, `-cw31 -cw38`, `-cw31 -cw39`
- Also, by their own headers ("no -nographics"): FreeClimbGate.Gate, PlaygroundClimb.Gate, the MixPlayTools climb, crouch, dodge and hand gates.

**Not checks (tools, picture makers, measures that exit 0 whatever they find):**
- ItemsTools.Proof (pictures; stopped after 6 min)
- CwProbe `-cw32` (shows where the NaN warmth comes from; exit 0)
- the MakeScene / MakeAssets / Stills / Film entries

**Not run (older prototype scenes that the play branch no longer starts from; candidates for their owners to retire or move to nightly):**
- the FireScene Night1, Cold1, Terrain1b, Biome1 and Stam1 probes and gates
- Terrain1/1b gates
- Siege, Gun, Gun3/4, Grid, Stair, Swarm3, Floor and Ice-night scene gates
- SwarmGate (siege scene)
- WatchBeam tools, Dig, Dig2/3, Snow, Move, World and Core scene checks
- tools/bot (factory bench, older)

In all there are 219 batch entry methods in the Editor code (methods in a file that calls `EditorApplication.Exit`). The 30 runs above (25 checks; cw40 three times) cover the ones that start the play world (Survival_Loop crash world or Survival_Playground) or check it.

## Two runs on the clean trunk (3ef998a2c, warm Library): both GATE GREEN

Run 1, 194 s wall:
```
TRUNK GATE 3ef998a2c on office/trunk-gate-1, 2026-12-29 04:06, Unity 6000.6.10f1
GREEN compile (10 s)
GREEN seed1-start (96 s)
      (put back what the step wrote:1 files)
GREEN plain-start-walk (68 s)
      (put back what the step wrote:1 files)
GREEN player-rig (17 s)
      (put back what the step wrote:2 files)
all steps: 193 s; logs in reports/gate/logs/3ef998a2c/
GATE GREEN
```
Run 2, 188 s wall:
```
TRUNK GATE 3ef998a2c on office/trunk-gate-1, 2026-12-29 04:09, Unity 6000.6.10f1
GREEN compile (7 s)
GREEN seed1-start (95 s)
      (put back what the step wrote:1 files)
GREEN plain-start-walk (65 s)
      (put back what the step wrote:1 files)
GREEN player-rig (17 s)
      (put back what the step wrote:2 files)
all steps: 187 s; logs in reports/gate/logs/3ef998a2c/
GATE GREEN
```

## Proof that the gate can fail (scratch branch `scratch/trunk-gate-red`, local only, never pushed, deleted after)

1. A compile error (one new file returning a string as an int):
```
TRUNK GATE 2a194470e-dirty on scratch/trunk-gate-red, 2026-12-29 04:20, Unity 6000.6.10f1
RED   compile (4 s): compile error: _Survival\Swarm\GateRedScratch.cs(1,99): error CS0029: Cannot implicitly convert type 'string' to 'int'
RED   seed1-start (0 s): not run, the compile step is red
RED   plain-start-walk (0 s): not run, the compile step is red
RED   player-rig (0 s): not run, the compile step is red
all steps: 4 s; logs in reports/gate/logs/2a194470e-dirty/
GATE RED
```
2. A broken sheet row (`world.day_min,20` made `world.day_min,twenty` in numbers.csv). Compile and the player-rig gate (Playground, no sheet) stay green; both crash-world steps go red:
```
TRUNK GATE f4041cca8 on scratch/trunk-gate-red, 2026-12-29 04:20, Unity 6000.6.10f1
GREEN compile (21 s)
RED   seed1-start (95 s): SHEET REFUSED: GrandEngine/Assets/StreamingAssets\Balance/numbers.csv. world.day_min is twenty
      (put back what the step wrote:1 files)
RED   plain-start-walk (67 s): SHEET REFUSED: GrandEngine/Assets/StreamingAssets\Balance/numbers.csv. world.day_min is twenty
      (put back what the step wrote:1 files)
GREEN player-rig (17 s)
      (put back what the step wrote:2 files)
all steps: 202 s; logs in reports/gate/logs/f4041cca8/
GATE RED
```

## What the gate does NOT cover

- Anything seen through a camera: stills, the look, the HUD picture, animation by eye.
- Every check in the "needs a window" list.
- Seeds other than 1; the night (nightly only); raids; wood, fire and cold balance; save/load; the restart.
- A build of the player (`tools/unity/build_player.sh` is not run).
