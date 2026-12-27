# OFFICE-AUDIT-2: the old scenes go, one playground stays

Office Coder, 27 Dec 2026. Read only, measured at **e0e19ed41** (origin/survival/sleeper-1, the same as audit-1). The director's word, passed on by the home Lead: keep only the playground among the old test scenes, and later have one playground.

All deletions were made only in the scratch worktree `GE-auditproof-office`, detached at e0e19ed41. Nothing is committed there or pushed. **Nothing is deleted for real** until he has played the combined world and home's Checker has read this page.

Script: `audit2_steps.py`, which reuses audit-1's name graph. Its output is `steps.json`. The scratch copy's logs and step lists are in `GE-auditproof-office/proof-logs/audit2_*`.

## Weak or not proved: read first

1. **A compile proves only that nothing breaks.** It does not prove that a deleted tool was unwanted, or that the world still plays the same.
2. **The gate after the last step is thin.** The only combined-world gate that runs in batch with no graphics is `cw40`.
   - Its clothes run fails at e0e19ed41 even with nothing deleted (audit-1, section 2D).
   - So I ran its coat-only run (`-cwClothes 0`). It **passes** on the fully reduced copy. But it covers only about 6 s of play: the wake, the crewman's coat and the teaching. It does not walk to the hull or touch fire, the gun or the Watcher.
   - A windowed gate, or the director's own play, is needed for more. Windowed means the GPU, which needs XD MAN's OK.
3. **Some kept tools still name a deleted scene** (list in section 1C). They compile, but the part that opens that scene would fail when run.
   - Removing them needs code edits, which this job may not make.
   - One of them is a live combined-world gate case: `CwProbeCalls.cs:121`, cw26, which opens Survival_SiegePlay.
4. **The build list breaks.** `ProjectSettings/EditorBuildSettings.asset` lists only `Survival_Fire2`, which step 5 deletes. This is a project-settings edit, so it is home's call.
5. **Ties are found by text.** A tool is tied to a scene when its code holds the scene's name as a whole string or a `.unity` path, or when it names a tool that is tied. A tool that builds a scene path from pieces would be missed.
6. **The same weak points as audit-1 apply:** "reached" means named, not run; the startup guards were read by hand.
7. **Parts 2 and 3 are reading only.** Fog colour at dusk and one climbing case need a run (section 3).

## Corrections to audit-1

- **DigRig:** audit-1 first listed `Dig/DigRig.cs` as deletable alone. `Dig/Editor/DigSceneTools.cs:45` and `:92` name it. This was fixed on the audit-1 page in 48f2e9429 (the "delete together with" column). Here DigRig goes in step 2 with its tool and its scene.
- **CwBlackStart (new, found in this audit):** audit-1 set B listed `CrashWatch/Editor/CwBlackStart.cs` as safe to delete. **It is not.** It is an `[InitializeOnLoad]` hook (`CwBlackStart.cs:11-15`) that makes the world's own Play start in the black scene `CwBlackStart.unity`. Deleting it would bring back the 10-13 s of "No cameras rendering" at Play.
  - The cause: audit-1's script did not count editor load hooks as roots.
  - The other standing editor hooks in set B are harmless to lose:
    - `PerfOldPassToggle` only forces `WoodFire.OldPass` back to its default, false.
    - `DirectorWalk` acts only when a session flag is set.
    - `FreeClimbQuiet` and `HudTests` belong to the playground and the HUD, and stay.
    - `FrostTexImport` is a texture import rule and stays.
- **Playground/Editor** (5,900 lines) is out of set B, by the director's word.
- **Set B as a whole is replaced by the steps below.**
  - A+B files that are **not** in the steps stay for now; they are tied to no deleted scene: `Anim/Editor/RunCompare`, `Anim/Mix/Editor/MixImport`, `CrashWatch/Editor/CwScan`, `FireScene/Editor/FireCrowdMenu` with `FireScene/FireCrowd`, `FireScene/Editor/FrostTexImport`, `Hud/Editor/HudTests`, `Items/Editor/ItemsDiag`, `ItemsSpeed` and `ItemsTools`, `Loop/Editor/PlaygroundCarryGate` (a playground gate), `LoopScene/Editor/LoopHomeGate`, `Rig/Editor/PlayerRigTools`, `Terrain/Editor/Biome1Tools` and `ValleyNetDump`, and `World/Editor/StripeProbe`.

## 1. The delete list, in steps

Kept scenes:
- `LoopScene/Scenes/Survival_Loop.unity` (the combined world)
- `Scenes/Survival_Playground.unity`
- `CrashWatch/CwBlackStart.unity`: the world's Play start, loaded by `CrashWatchRestart.cs:136-145`, so not a test scene

The other **27 scenes go, in 5 steps: 80 .cs files, 21,948 lines (1,310 of them game code), plus 1 asset.**

Each step is cumulative: step *n* assumes steps 1 to *n*-1 are already done.

### 1A. Proof per step

Every step was compiled in the scratch copy, in order, starting from the full code. Tundra rebuilt 18-122 items each time, so each step really compiled.

After each step I followed every GUID from `Survival_Loop`, `Survival_Playground` and `CwBlackStart` through their prefabs and assets. A missing script is one whose .meta exists at e0e19ed41 but not in the reduced copy.

| step | scenes that go | .cs files | lines (game) | compile | missing scripts in the 3 kept scenes |
|---|---|---|---|---|---|
| 1 body and animation | Survival_WalkPlay, Survival_Move, Survival_Anim, Survival_AnimMix | 12 (+ `Weather/ClimateMap.asset`) | 3,614 (586) | 0 errors | none |
| 2 digging | Survival_Dig, Survival_Dig2, Survival_Dig3 | 5 | 1,730 (633) | 0 errors | none |
| 3 loop side scenes | Survival_LoopC, Survival_SiegePlay, Survival_GunPlay, Survival_IcePlay, Survival_BuildPlay, Survival_GridPlay, Survival_Swarm | 10 | 2,885 (91) | 0 errors | none |
| 4 terrain and world | Survival_Terrain1, Survival_Terrain1b, Survival_Terrain1bWood, Survival_Valley, Survival_World | 12 | 3,223 (0) | 0 errors | none |
| 5 fire, cold, first scenes | Survival_Fire, Survival_Fire2, Survival_Night1, Survival_Cold1, Survival_Snow, Survival_Hud, Survival_Hold, Survival_One | 41 | 10,496 (0) | 0 errors | none |
| gate after step 5 | | | | `cw40` coat-only, seed 1: **PASS** (thin, see "Weak" 2) | |

The 5 compiles and the gate were run with Unity 6000.6.10f1 in batch mode with `-nographics`, one Unity at a time.

Not every step brings a test along: no test file had to go. The test assemblies compile in every step.

### 1B. The files of each step (each with its .meta)

- **Step 1:**
  - `Anim/Editor/AnimCheck.cs`, `AnimSceneTools.cs`, `DensitySetTool.cs`, `TexSizes.cs`
  - `Anim/Mix/Editor/MixPlayTools.cs`
  - `Move/Editor/MoveSceneTools.cs`
  - `Move/WalkPlay/WalkPlay{Course,Feel,Host,Tune}.cs` and `Move/WalkPlay/Editor/WalkPlayTools.cs`
  - `Weather/ClimateMap.cs` and `ClimateMap.asset`
  - Note: `MixPlayTune` stays. Its live sliders are the only movement tuning (part 2).
- **Step 2:** `Anim/FrameGrabber.cs`, `Dig/DigRig.cs`, `Dig/Editor/DigSceneTools.cs`, `Dig2/Editor/Dig2SceneTools.cs`, `Dig2/Editor/Dig3SceneTools.cs`.
  - `DigRules`, `Pieces` and `CameraKick` stay: Dig2 uses them.
- **Step 3:**
  - `Swarm/Editor/SwarmGate*.cs` (7 files) and `Swarm/Editor/SwarmTools.cs`
  - `Swarm/SwarmCrowd.cs`, `Swarm/SwarmMeasure.cs`
  - Note: the Swarm game code (SwarmPlay and the rest) stays. The playground scene holds SwarmPlay, and FloorTune names it.
- **Step 4:**
  - `Core/Editor/ValleySceneTools.cs`
  - `FireScene/Editor/Biome1Stills.cs`, `Terrain1bWoodGate.cs`, `Terrain1bWoodScene.cs`
  - `Items/Editor/ItemsScene.cs`
  - `Move/Tests/MoveMove3Tests.cs` (it opens a terrain scene)
  - `Terrain/Editor/ConditionsProbe.cs`, `DirectorWalk.cs`, `Terrain1bGate.cs`, `Terrain1bWalkGate.cs`
  - `World/Editor/BornSnowTools.cs`, `WorldDriftTools.cs`, `WorldSceneTools.cs`
- **Step 5:**
  - `FireScene/Editor/` (32 files): Cold1Probe, Fire2PlayGate, FireDrive, FireMeasure, FlameSheet, ForestCheck, HandAimFilm, HillProbe, MoveLoadVideo, the 13 Night1* gates and tries, PerfOldPassToggle, PerfProbe, ShelterPrepProbe, SnowEdgeProbe, WoodDirectorPack, and the Wood* gates (Dry, Ember, Fire, Forest, ShovelFix, Shovel, Smother)
  - `Haul/Editor/TrunkVideo.cs`
  - `Hold/Editor/HoldTools.cs`
  - `One/Editor/` (5): BoostStillsTools, OneSceneTools, PerfCheckTools, PlayDriveTools, SeamCheckTools
  - `Smooth/Editor/SmoothTools.cs`
  - `Snow/Editor/SnowSceneTools.cs`
  - Exact paths for every step: `steps.json`.

Never delete `FireScene/AssemblyInfo.cs`, although nothing names it: it holds `InternalsVisibleTo` for the FireScene tests.

### 1C. Kept, but still naming a deleted scene (they need an edit later, not now)

These stay because kept code names them, so deleting them breaks the compile. Their scene-opening part would fail when run.

- **Live combined-world gate:** `CrashWatch/Editor/CwProbeCalls.cs:121`, cw26, opens Survival_SiegePlay.
- **Count tool:** `Hud/Editor/HudCount.cs` names BuildPlay, GridPlay, GunPlay and SiegePlay, as well as Survival_Loop.
- **Scene makers whose helpers live gates call:**
  - FireScene/Editor: ColdSceneTools (Cold1), FireSceneTools (Fire), NightSceneTools (Night1), WoodFireSceneTools (Fire2)
  - Hud/Editor/HudImport (Hud)
  - Loop/Editor: BuildPlayTools, GridPlayTools, GunPlayTools, IcePlayTools, SiegePlayTools, LoopTools (LoopC)
  - Terrain/Editor: Terrain1Tools and Terrain1bScene
- **Old gates kept through shared classes:** FireScene/Editor/Fire2RestGate, LeanToGate, LookTestGate, StressGate, WoodCutGate and Night1StreakPair.
- **Game code** (compiles; becomes a no-op):
  - `FireScene/LookTest.cs:158`: its own boot is Fire2-only, but NightScene still creates it in the world.
  - `Swarm/FirstRaid.cs`: SiegePlay-only, so it is dead after step 3.
  - `WatchGaze/GazeRig.cs`: a scene-name check.

A later step 6 could take these out, but only with code edits: split the helpers off the scene makers. That needs home's OK.

## 2. One playground: the plan

To follow in the next commit.

## 3. The three open points

To follow in the next commit.
