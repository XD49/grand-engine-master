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
6. **The same weak points as audit-1 apply:** "reached" means named, not run; the startup guards were read by hand. The "named by" column in audit-1's `reach.tsv` can name a different (equally valid) namer from run to run, because Python's set order varies. The verdicts do not change.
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

One test goes: `Move/Tests/MoveMove3Tests.cs` (step 4), which opens a terrain scene. The test assemblies compile in every step.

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

## 2. One playground: the plan (no code)

Read from the code, with file:line. No run.

### What is already true

**The playground already runs most of the combined world's own code.** `Playground/Editor/PlaygroundWorldTools.cs:14-41` builds these into `Survival_Playground.unity`, wired to `PlaygroundHost`:
- SnowRig, Dig2Rig, OneRig
- WoodFireRig, NightScene, ColdBody
- LoopRig, LoopInventory, LoopCraft, LoopHaul, GridBuild
- PlaygroundWorld

`PlaygroundTools.MakeScene` adds them unless `PG_BARE=1` is set (`PlaygroundTools.cs:34,44`).

The body is the same PlayerRig in both scenes (MixBody, MixClimber, FreeClimber; `Rig/PlayerRig.cs:44-91`), built from the one `PlayerRigSettings` asset.

**Both grounds talk through one interface.** `Core/IGroundHost.cs:10` is implemented by both `PlaygroundHost` and `TerrainOne`. LoopRig, LoopInventory, LoopCraft, ColdBody, NightScene and WoodFireRig reach the ground only through `OneRig.Valley`, which is an IGroundHost (`One/OneRig.cs:40`).

**What is missing in the playground today:**
- WorldPlayer (the world's way of making the body)
- CrashWatch: the Watcher and the enemies
- LoopGun: the rifle with rounds (`PlaygroundHud.cs:52`)
- CampRig with DayFog
- TerrainOne

Three things are tied to `TerrainOne` itself, not to IGroundHost:
1. `WorldPlayer.cs:26-37` builds the body through `TerrainOne.PlayerMaker`, and line 51 reads `T.Builds`.
2. `CrashWatchRig.cs:41` returns without starting if there is no TerrainOne. The CrashWatch files use `T.Gen`, `T.Seed`, `T.Chunks`, `T.SetFog`, `T.Player` and `T.Camera` 54 times (Rig 29, Sleepers 9, Rocks 7, Patrol 5, Search 3, Restart 1).
3. `CampRig.cs:39,65` looks for TerrainOne.

### The pieces, in order

Sizes are rough: lines changed or added.

| # | piece | files | size | risk |
|---|---|---|---|---|
| 1 | **One body path.** WorldPlayer starts the body on any IGroundHost, not only TerrainOne. PlaygroundHost stops calling `PlayerRig.Build` itself (`PlaygroundHost.cs:59`). | `Loop/WorldPlayer.cs` (80), `Playground/PlaygroundHost.cs` (234), `Core/IGroundHost.cs` | ~60-100 | low: the body is already the same class |
| 2 | **One HUD filler and one pack.** WorldHud already attaches to any LoopInventory, so in the playground both HUD fillers and both packs are probably on today: `PlaygroundPack.StandDown()` is called only from a gate, `PlaygroundPackGate.cs:697`. Keep WorldHud and LoopInventory. Move the playground's readout (backquote: slope, speed, climb, stamina) into a debug overlay. | `Playground/PlaygroundHud.cs` (120), `Playground/Pack/*` (757), `Hud/World/WorldHud.cs` | ~100 moved, then ~880 removable | low-medium: pack gates must be retargeted |
| 3 | **The gun.** Add LoopGun to the playground builder, with rounds. Its panel (K) comes along (`LoopGun.cs:414,1135-1184`). | `Playground/Editor/PlaygroundWorldTools.cs` (45) | ~20-40 | low |
| 4 | **One tune window.** One key opens a list of the panels that already exist: free-climb (`PlaygroundFreeClimb.cs:236-302`, saved by `PlaygroundFeelTune.cs`), movement (`Anim/Mix/MixPlayTune.cs`, 159, today on a bench only), Watcher (`CrashWatchPanel`, "."), gun (K), WatchBeam, FloorTune, food. Save all in one place: today it is `UserSettings/PlaygroundTune.txt`, which is per machine. | new `Core/TuneWindow.cs` (or in Playground) | ~150-250 | medium: key clashes |
| 5 | **Enemies on any ground.** Give CrashWatch a small ground interface (height, slope, seed, a fog hook) that both TerrainOne and the playground host can answer. Then let `CrashWatchRig` start on it, with a patrol yard in the playground. | `CrashWatch/CrashWatchRig.cs` (1,546) and 5 more CrashWatch files, `Terrain/TerrainOne.cs`, `PlaygroundHost.cs` | ~250-400 | **high**: 54 uses of the big terrain, the restart flow (`CrashWatchRestart`) and the sleepers |
| 6 | **The ground.** Keep the playground's own ground and courses: flat ground, slopes of 0-70° in three snow kinds, ice, scree, ledges (`PlaygroundCourse.cs`), the climb yard (`PlaygroundYard.cs`), the free-climb strip and fences. Add the CrashWatch patrol yard from piece 5. | Playground/* | ~50 | low |
| 7 | **Retarget the gates.** Keep the playground gates (PlayerRigGate, FreeClimbGate*, PlaygroundFoodGate, PlaygroundPackGate, PlaygroundCarryGate; about 9,000 editor lines) passing on the new playground. Add one batch gate that plays the playground with the world's own rigs. | Playground/Editor, Loop/Editor | ~200 | medium |
| 8 | **Remove the old copies** after the director has played it: PlaygroundHud, PlaygroundPack, and the playground's own health (`PlaygroundFreeClimb.cs:27`). | | about -1,000 | low, once the gates pass |

Order: 1 → 2 → 3 → 4 → 6 → 7 → 5 → 8. Do the enemies late: they are the biggest and riskiest piece, and everything else can be played without them. Total new or changed code: about 900-1,300 lines. Code removed afterwards: about 1,000.

### Risks

- **CrashWatch is welded to the big terrain** (54 uses). Making it ground-neutral touches the Watcher, the sleepers, the rocks and the restart. This is the one piece that could change how the combined world itself plays.
- **The scene is built by code.** `PlaygroundTools.MakeScene` rebuilds `Survival_Playground.unity`. Any hand edit in the scene is lost, so every piece must go through the builder.
- **Keys clash.**
  - The playground uses 1-9, 0, `[`, `]`, Home, C, G, N and backquote. With the world rigs present, 1-0 and C already go to the world's bar and match (`PlaygroundHost.cs:50` `WorldKeys`).
  - The world panels use "." and K.
  - The tune window needs one free key.
- **Two of each today.** Both HUD fillers and both packs are probably on at once in today's playground. Not run-proved; a windowed look would settle it.
- **Day and cold are held** by `PlaygroundWorld` (noon, cold held, refilling piles). That is good for testing, but it is not the world's day. It should become sliders (time of day, cold on/off), not a fixed rule.
- **No Camp or DayFog** in the playground, so its fog will not match the world's. That is fine for testing feel, but not for judging the look.

### Doubled mechanics that lose their old copy (of audit-1's 14)

- **HUD:** PlaygroundHud (and FoodHud, if Food goes) lose; WorldHud wins.
- **Inventory:** PlaygroundPack loses; LoopInventory wins. ItemsPack is a separate question.
- **Health:** the playground's own health in PlaygroundFreeClimb loses; ColdBody wins. This is not one of the 14, but it is a third copy.
- **Already settled by the steps in part 1:** digging (DigRig goes in step 2) and the WalkPlay body bench (step 1).
- **Not touched by the playground:** the body (the playground already uses PlayerRig), fire (the old FireRig stays because live code calls its helpers), footprints, the tool bar, wood kinds, dragging (LoopHaul is already in both), terrain (the playground's ground is a test ground by design), weather (WeatherSim is dead anyway), day light and fog, start over, and building (LoopCraft and GridBuild are already in both).

### What today's playground can do that the combined world cannot (so nothing is lost silently)

Paths are under `Playground/`.

- **Lane course:** ramps of 0-70° in packed snow, deep snow and rock, plus ice, scree, ledge steps, a 300 m slope, and a square of baked generated land (`PlaygroundCourse.cs`, `PlaygroundPatch.cs:5`).
- **Climb yard:** height ladders, tilted tops, the real stair, wall and hull pieces, rock slots, and jump gaps (`PlaygroundYard.cs:7-26`).
- **Free-climb strip:** faces at 55-90°, a 12 m wall, a ridge, a spire, an overhang and corners (`PlaygroundFreeClimb.cs:13-110`).
- **Host keys** (`PlaygroundHost.cs:165-232`): `[` and `]` change lane, Home goes to the first lane, 1-9 and 0 jump to lanes, C returns to the yard, G toggles snowshoes. Backquote shows the readout (slope, speed, climb rate, stamina, state).
- **Live sliders:**
  - free-climb: about 28 values, jump, gap catch, fall clips and a "tire him" button, saved per machine (`PlaygroundFreeClimb.cs:236-302`, `PlaygroundFeelTune.cs:14-35`)
  - food (`Food/PlaygroundFood.cs:367`)
  - pack weight limit (`Pack/PlaygroundPack.cs:667`)
  - N toggles the climbing gear (`PlaygroundFreeClimb.cs:78`)
- **Food:** eating and its panel, about 880 lines; E, Z, X, Q (`Food/PlaygroundFood.cs:194-197`). The combined world has no food. **The director should say whether food stays.**
- **Held world:** noon held, cold held, an axe and 5 matches given, and log, stick and kindling piles that refill (`PlaygroundWorld.cs:42-112`).
- **Fenced edges** (`PlaygroundHost.cs:120`).

## 3. The three open points

These were read by a separate agent. I checked the key lines myself:
- the execution orders 6000, 6100, 6150 and 6200
- `FloorTune.cs:18-22`
- `Survival_Loop.unity` holds neither GridBuild nor SwarmPlay
- `MixClimberWorld.cs:126` checks only `busy || MoveAct.Busy`

### 3.1 Which fog writer wins

**SETTLED for the daytime distances. NOT SETTLED for the colour, and for dusk and night.**

**By day, DayFog sets the distances the player sees:**
- `Camp/DayFog.cs` runs at order 6150 and is added by `CampRig.cs:53`.
- `LoopTerrainSettings` has `dayFogOn: 1`.
- It writes the linear start and end last (`DayFog.cs:77`).
- F8 switches it to the plain step distances (`:43`).

**The day colour comes from SnowIntensity:**
- DayFog never writes colour.
- `Weather/Look/SnowIntensity.cs` (6100, writes at `:103`) writes it on top of DayLook (6000) and OneRig (5000).

**At dusk and night LookTest writes last:**
- `FireScene/LookTest.cs`, order 6200, is made by `NightScene.cs:42`.
- It acts only when night share > 0 (`:187-192`, `:336`).
- It then blends mode, distances, density and colour from what DayFog wrote (`:351-363`).

**Switched off in this world:**
- NightScene's own short-sight fog: CampRig zeroes it, `CampRig.cs:54`.
- CrashWatchRig (7000): it writes only while `ProbeClearAir` is set, which only a probe does (`:130-133`, `:1434`).
- WatchBeamRig: it only reads the fog.

**The run that would settle the colour:** in Survival_Loop, log `RenderSettings.fogColor`, `fogStartDistance`, `fogEndDistance` and `fogMode` from a LateUpdate at order 8000. Do it once at noon and once at dusk (`LookTest.I.Weight` between 0 and 1). Compare against `DayFog.TailEndM` and SnowIntensity's colour. This needs a windowed run: the GPU, so XD MAN's OK.

### 3.2 Does Loop/Siege/FloorTune do anything in the sleeper world?

**SETTLED: no.**
- Its boot always adds it (`FloorTune.cs:13`).
- Once a second it looks for a `GridBuild` and a `SwarmPlay` (`:18`).
- Its OnGUI returns unless both exist and `play.Tune` is on (`:22`).
- No game code adds either one at runtime; only editor tools do.
- Neither is in `Survival_Loop.unity`: I checked, 0 hits.

It writes nothing. Its only cost is one find call a second. In the playground it may act, because the playground holds both.

### 3.3 MoveAct against the Mix and Free climbers

**SETTLED, except one case.**

- **MoveAct** is added by `MoveRig.cs:99`.
  - MixClimber turns MoveAct's input off every tick (`MixClimberWorld.cs:88`), so MoveAct's own Space ledge climb is off.
  - Its automatic climb out of water still runs (`MoveAct.cs:114`, `:146`).
  - Otherwise MoveAct only runs the jumps and dives that MixClimber asks for.
- **MixClimber is the ledge climber in this world.**
  - It is added by `PlayerRig.Enter` with World on (`PlayerRig.cs:87`), which `WorldPlayer.cs:54` calls.
  - It ticks at order -1.
- **FreeClimber also runs.**
  - `PlayerRigSettings.asset:86` sets free climb on; slope 1 and `slopeNeedsGear 0` mean it is able without gear.
  - It ticks at order 190.
  - It stands down whenever `Mix.Climbing`, `ClimbExiting` or `MoveAct.Busy` is true (`FreeClimber.cs:145,239`, `FreeClimberMore.cs:51`), and at the top it hands the top-out to the Mix climb (`FreeClimber.cs:398`).
  - **So MixClimber wins a ledge it has already started.**
- **Playground only:** `PlaygroundFreeClimb` boots only with a PlaygroundHost (`PlaygroundFreeClimb.cs:24`).

**The open case:** MixClimber's start guard (`MixClimberWorld.cs:126`) does not check `Free.OnWall`, so the Mix climb may start while FreeClimber is already on a wall.

**The run that would settle it:** in Survival_Loop, hold W into a steep face until `Free.OnWall` is true, then climb to a ledge within 1.1 m. Log `Rig.Free.OnWall`, `Rig.Mix.Climbing` and `Rig.Free.Now` every frame, and check whether two of them are ever true in the same frame. This is a windowed run, or a batch gate with the stand-in input, as cw40 uses.
