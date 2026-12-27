# OFFICE-AUDIT-1: what the combined world really uses in `_Survival`

Read only. Measured at **`e0e19ed41`** (origin/survival/sleeper-1, 27 Dec). Under `GrandEngine/Assets/_Survival` the code is the same as the last code join, `fa3e69eb4`: `git diff` shows no change.
Branch `office/audit-1`. Nothing deleted, no game code changed, Unity not opened.
Script: `audit_reach.py` (run from the repo root, takes under 2 s). It writes `reach.tsv` (one row per file, with the reason it is reached) and `not_reached.tsv`.

## Weak or not proved: read first

1. **"Reached" means named, not run.** A file counts as used when the chain from the world's start names one of its types. A file that is named but switches itself off still counts as used. Examples:
   - `Haul/TrunkRig` returns early in Survival_Loop.
   - The old `FireScene/FireRig` is named only for two static helpers.
   - SnowRig's and WoodFireRig's own HUDs are switched off.

   So "used" is an **upper bound**, and section 3 corrects it by hand for the duplicates. "Not reached" is the strong claim: nothing in the world or in any gate of it names that file.
2. **"Gate of the combined world" is a rule I chose.** It means an editor file that names `SleeperStart`, `Survival_Loop`, or `LoopSceneTools.ScenePath`, minus two that only mention the scene: `PlaygroundWorldTools` and `BuildPlayTools`. Adding `LoopSceneTools.ScenePath` alone moved about 6,000 lines from "not reached" to "gate only", so this bucket is soft.
   - The editor code is tightly linked. Hub files (`Loop/Editor/LoopTools.cs`, `LoopPlay.cs`, `LoopSceneTools.cs`) name the tools of every old scene, so one real gate pulls in many.
3. **Scene-load boot guards were read by hand,** 19 of them, listed in `BOOTS` in the script. If a guard changes, the result changes.
4. **A compile proves less than it seems.** Sets A and B, deleted together, compile clean (section 2D). That proves only that nothing breaks. It does not prove the editor tools are unwanted. The one batch gate I could run on the combined world fails at this commit even with nothing deleted, so the run proves nothing either way.
5. **Text-only search.** Reflection, `Resources.Load` and `GetType("…")` count only through strings written in the code. A name built at run time (string concatenation) would be missed. I saw none on the paths that matter: SleeperStart and CrashWatchRestart use whole type names.
6. **Partial classes** are linked part to part by the members each part declares, or by Unity messages (Update and so on). Any part that holds a Unity message is counted as live whenever its type is.

**Home's counts check out:** 624 C# files and 133,937 lines.
- Editor code: 55,675 lines.
- Tests: 9,966 lines.
- Runtime gate and bot helpers: 933 lines.
- That is 56,608 lines of gates, probes, editor and bot code without the tests (home said about 56k), or 66,574 with them.

## 1. Per folder

"Game" means runtime code (not Editor or Tests). The world's chain starts from:
- the 13 scripts in `Survival_Loop.unity`, plus the scripts of every asset the scene holds;
- the four SleeperStart switch types;
- the scene-load boots whose guard passes in Survival_Loop.

| folder | files | lines | game | test/editor | game: world reaches | game: only gates reach | game: nothing reaches | test/editor: gates reach | test/editor: nothing reaches | used by the world |
|---|---|---|---|---|---|---|---|---|---|---|
| FireScene | 126 | 23,539 | 9,408 | 14,131 | 9,285 | 74 | 49 | 5,743 | 8,388 | partly |
| Loop | 57 | 14,555 | 7,036 | 7,519 | 5,907 | 1,129 | 0 | 7,507 | 12 | partly |
| Anim | 48 | 12,042 | 8,494 | 3,548 | 8,029 | 423 | 42 | 0 | 3,548 | partly |
| CrashWatch | 43 | 10,803 | 4,127 | 6,676 | 4,127 | 0 | 0 | 6,571 | 105 | yes |
| Playground | 49 | 10,746 | 2,840 | 7,906 | 0 | 2,840 | 0 | 2,006 | 5,900 | **no** |
| Terrain | 26 | 7,737 | 5,056 | 2,681 | 5,056 | 0 | 0 | 415 | 2,266 | yes |
| Core | 42 | 6,660 | 5,135 | 1,525 | 4,933 | 202 | 0 | 0 | 1,525 | partly |
| Swarm | 20 | 6,431 | 3,637 | 2,794 | 3,546 | 0 | 91 | 0 | 2,794 | partly |
| Hud | 28 | 4,464 | 1,864 | 2,600 | 1,749 | 115 | 0 | 2,565 | 35 | partly |
| Move | 24 | 3,837 | 2,204 | 1,633 | 1,640 | 0 | 564 | 0 | 1,633 | partly |
| Dig2 | 15 | 3,506 | 2,113 | 1,393 | 2,113 | 0 | 0 | 0 | 1,393 | yes |
| Hold | 6 | 3,413 | 1,866 | 1,547 | 1,866 | 0 | 0 | 0 | 1,547 | yes |
| Fire | 19 | 3,327 | 1,791 | 1,536 | 1,791 | 0 | 0 | 0 | 1,536 | yes |
| Snow | 18 | 3,019 | 1,732 | 1,287 | 1,732 | 0 | 0 | 0 | 1,287 | yes |
| World | 14 | 2,687 | 1,666 | 1,021 | 131 | 1,535 | 0 | 0 | 1,021 | **barely** (Noise, WorldSave) |
| Items | 14 | 2,388 | 1,355 | 1,033 | 1,355 | 0 | 0 | 0 | 1,033 | yes |
| Haul | 7 | 2,351 | 797 | 1,554 | 797 | 0 | 0 | 0 | 1,554 | named; **switched off** here |
| One | 13 | 2,277 | 597 | 1,680 | 597 | 0 | 0 | 0 | 1,680 | yes |
| Camp | 11 | 2,155 | 2,155 | 0 | 2,155 | 0 | 0 | 0 | 0 | yes |
| Dig | 7 | 1,685 | 1,162 | 523 | 571 | 0 | 591 | 0 | 523 | partly (a library for Dig2) |
| LoopScene | 6 | 1,586 | 0 | 1,586 | 0 | 0 | 0 | 1,513 | 73 | no game code (it builds the scene) |
| Weather | 9 | 1,169 | 954 | 215 | 932 | 0 | 22 | 0 | 215 | partly |
| WatchBeam | 4 | 1,036 | 357 | 679 | 357 | 0 | 0 | 641 | 38 | yes |
| Inventory | 4 | 790 | 740 | 50 | 740 | 0 | 0 | 0 | 50 | yes |
| Food | 5 | 770 | 492 | 278 | 0 | 492 | 0 | 0 | 278 | **no** |
| Rig | 4 | 395 | 330 | 65 | 239 | 91 | 0 | 0 | 65 | partly |
| WatchGaze | 4 | 388 | 388 | 0 | 388 | 0 | 0 | 0 | 0 | yes |
| Smooth | 1 | 181 | 0 | 181 | 0 | 0 | 0 | 0 | 181 | no game code |
| **all** | **624** | **133,937** | **68,296** | **65,641** | **60,036** | **6,901** | **1,359** | **26,961** | **38,680** | |

**How I know:** every file's row in `reach.tsv` gives its reason. That is the scene, a switch, a boot, or "named by X", and following the X's leads back to a root.

**On home's three suspects:**
- **FireScene (23.5k):** the game part is live. WoodFireRig, ColdBody and ColdMannequin are in the scene. 14.1k is editor and tests, and 8.4k of that is reached by nothing.
- **Playground (10.7k):** no Playground code runs in the combined world. Its boots need a `PlaygroundHost`, and the scene has none. Its 2.8k of game code is named only by gates, through the hub file `Loop/Editor/LoopTools.cs`.
- **CrashWatch (10.8k):** the 4.1k of game code is all live. The 6.7k of editor code is almost all CwProbe and its gates.

Game code named only by gates (6,901 lines) means nothing in the world uses it, but a gate still names it:
- Playground: 2.8k
- World: WorldGen, SurvivalWorld, WorldStreamer and the rest, 1.5k
- Loop/IcePlay: 0.9k
- Food: 0.5k
- Anim/Mix play host: 0.4k
- BuildPlay and Siege rules: 0.2k
- Core/WorldDrift: 0.2k
- Rig/PlayerCount: 91 lines
- Hud/HudBench and HudShot: 115 lines
- FireScene/ColdScene: 74 lines

None of these is safe to delete until the gates that name them are changed.

## 2. Files safe to delete

> **Corrected 27 Dec by OFFICE-AUDIT-2** (`reports/office/audit-2/README.md`). The director keeps the playground, so `Playground/Editor` is out of set B. Set B is replaced by audit-2's five steps, which are scene by scene and each compile-proved. `CrashWatch/Editor/CwBlackStart.cs` was wrongly in set B: it is an `[InitializeOnLoad]` hook the world's own Play start needs. **Do not delete it.**

For every item below, all of this holds:
- (a) nothing reached by the world or by any gate of it names the file;
- (b) it has no scene-load boot that acts in Survival_Loop;
- (c) its GUID is held only by the old scene or asset named, never by Survival_Loop or anything it holds;
- (d) no code outside `_Survival` names `GE.Survival` at all.

**A. Dead game code, with its old scene** (1,356 lines).

Mended 27 Dec, after the Lead's check. "Named by nothing reached" does not mean "deletable alone". Each file below is still named by editor tools that are themselves unreached, so they must go in the same step. The "delete together with" column is the full closure of every file that names it, worked out by the script. All of those files are editor tools from list B. No test names any set-A file.

| file | lines | delete together with (code) | scenes/assets left holding it | proof beyond (a)-(d) |
|---|---|---|---|---|
| `Dig/DigRig.cs` | 591 | `Dig/Editor/DigSceneTools.cs` | `Scenes/Survival_Dig.unity` (would show a missing script) | Dig2Rig is the one in the world. Keep `DigRules`, `Pieces` and `CameraKick`: Dig2 uses them. |
| `Move/WalkPlay/WalkPlay{Host,Course,Feel,Tune}.cs` | 564 | `Move/WalkPlay/Editor/WalkPlayTools.cs` (195) | `Move/WalkPlay/Scenes/Survival_WalkPlay.unity` (missing script) | |
| `Swarm/SwarmCrowd.cs` | 50 | `Swarm/Editor/SwarmGate*.cs` (7 files: SwarmGate, Death, Draw, FirstRaid, Leave, RaidClock, TwoPlays) | none | |
| `Swarm/SwarmMeasure.cs` (runtime gate helper) | 41 | the same 7 `SwarmGate*` files + `Swarm/Editor/SwarmTools.cs` | none | |
| `FireScene/FireCrowd.cs` | 46 | `FireScene/Editor/FireCrowdMenu.cs` | none | |
| `Anim/FrameGrabber.cs` (runtime gate helper) | 42 | `Anim/Editor/AnimCheck.cs`, `Anim/Mix/Editor/MixPlayTools.cs`, `Dig2/Editor/Dig2SceneTools.cs`, `Dig2/Editor/Dig3SceneTools.cs` | none | |
| `Weather/ClimateMap.cs` | 22 | `Weather/ClimateMap.asset` (the asset, which no code loads) | none once the asset goes | |

Set A with its together-files is 26 files (25 .cs and 1 .asset, each with its .meta).

Not safe, although nothing names it: `FireScene/AssemblyInfo.cs`. It holds `InternalsVisibleTo` for the FireScene tests.

**B. Editor tools nothing reaches** (108 files, 28,714 lines). These are menu tools and gates for the old scenes:
- FireScene/Editor: 6,910
- Playground/Editor: 5,900
- Swarm/Editor: 2,794
- Terrain/Editor: 1,783
- Anim/Editor: 1,757
- Anim/Mix/Editor: 1,546
- One/Editor: 1,442
- Hold/Editor: 1,412
- Haul/Editor: 929
- World/Editor: 856
- Dig2/Editor: 768
- Items/Editor: 713
- smaller ones: about 1,900

Deleting them cannot break the world or its gates. It does end the old scenes' own gates, so delete each together with the old scene it serves (`Survival_Fire`, `Survival_Dig`, `Survival_Playground`, and so on). The list is in `not_reached.tsv`, kind `editor`.

Some old docs and scripts call these entry points from the command line, so they are still mentioned there: `FreeClimbGate.Gate`, `ItemsTools.Proof`, `PlaygroundTools.Table`, `DigSceneTools.*`, `AnimCheck.*`, `MixPlayTools.Gate`, `FlameSheet.Run`, `FireDrive.Take`, `OneSceneTools.Check`, `PlayDriveTools.LevelPack`.

**C. Tests:** 84 files, 9,966 lines, and none is reached (nothing names a test class). Only `Food/Tests/FoodHudTests.cs` and `Food/Tests/FoodRulesTests.cs` (278 lines) test code that is not live, and those two are safe. **The other 9,688 lines test live code. Keep them.**

**D. Compile proof** (27 Dec, with the Lead's OK). Run in the scratch worktree `GE-auditproof-office`: detached at e0e19ed41, nothing committed or pushed. Unity 6000.6.10f1, `-batchmode -nographics`, one Unity at a time. The logs and the two delete lists are in that worktree's `proof-logs/`.

| step | what was deleted | result |
|---|---|---|
| 0. baseline | nothing | compiles, 0 `error CS` |
| 1. set A | the 26 files of A, with their together-files and .meta | compiles, 0 errors; nothing had to be dropped from A |
| 2. sets A + B | A, plus the other 93 editor files of B (108 in B; 15 were already in A): 118 .cs and 1 .asset in all | compiles, 0 errors. Unity only warns that 17 editor asmdefs now have no scripts; delete those asmdefs in the same step. |
| 3. gate, reduced copy | A + B | `cw40` (clothes, seed 1, 1 run): **FAIL** |
| 4. gate, full copy | nothing (files put back) | `cw40` the same: **FAIL**, with the same fault line |

- The gate failure was already there before the deletions: the axe never cuts the tree, so the bench never gets its pieces. The reduced copy and the full copy give the same result line.
- Note: home's join of my gate is not my CLOTHES-CW-1 commits (they differ by about 330 lines). That gate fault is a separate item for home.
- `CwProbe -cwLite` cannot run with no graphics device: it crashes in `CwProbe.Shot` (camera to texture). I did not count it.
- Scenes left with missing scripts after A+B: `Scenes/Survival_Dig.unity` (DigRig) and `Move/WalkPlay/Scenes/Survival_WalkPlay.unity` (WalkPlayHost). No prefab or other asset is left with a missing script. Delete both scenes together with A.
- **A compile proves only that nothing breaks. It does not prove the editor tools are unwanted.** Whether the old scenes' tools may go is the director's call.

## 3. Mechanics written more than once

From a separate read of the code, which I spot-checked: `WeatherSim.Live` is never set, and `LoopRig.buildPlayRules` defaults to false and is not set in the scene. Paths are under `_Survival/`.

| mechanic | the copy the world uses | the other copies | still tied to live code? |
|---|---|---|---|
| player body | `Rig/PlayerRig` → `Anim/Mix/MixBody`, MixClimber, FreeClimber (WorldPlayer.cs:26 sets TerrainOne.PlayerMaker; PlayOn) | TerrainOne's own capsule walker; `FireScene/ColdMannequin` + `Anim/AnimRig`, switched off at WorldPlayer.cs:34 | both sit on `Core/Walker`. ColdMannequin is in the scene and comes back when PlayOn is off. |
| footprints | `Loop/WorldFeet` (WorldPlayer.cs:35) | ColdMannequin.PressFoot; SnowRig's own tracks (off: OneRig.cs:68) | yes, both still compiled |
| HUD | `Hud/GameHud` + `Hud/World/WorldHud` + `Hud/Top/HudTop` (WorldHud.cs:37-51 sets OldHud.Off) | SnowHud, WoodFireRig's canvas, NightHealth/LifeBar, LoopInventory's old pack screen (all hidden, and they come back with H or F12); PlaygroundHud; FoodHud | yes, the old HUDs live inside live rigs |
| fire | `Fire/WoodFire` + `FireScene/WoodFireRig` (in the scene) | `FireScene/FireRig` (1,189), FireRigTrunksAndOil, `Fire/Burn`, OilAndSpread, for the old Survival_Fire | yes: FireRig.FeltCap, FireRig.AimCostOf and Burn.Look are called live, so move those before deleting |
| wood kinds | the old twig/stick/branch/log/round (LoopRig.cs:68) | `Loop/LoopWood` (341), only when `buildPlayRules` is on (default false, not set in the scene) | named by LoopRig; off |
| dragging logs | WoodFireDrag2 + HoldRig, read by `Loop/LoopHaul` | `Haul/` TrunkRig, TrunkRules, TrunkSnow and TrunkView (797), which turn off in Survival_Loop (TrunkRig.cs:46-47) | TrunkRules is used by the old FireRig |
| tool bar | the LoopInventory bar, keys 1-0 | `FireScene/Tools/ToolBar` (off at :38 in Survival_Loop); Dig2's tool keys (off at LoopRig.cs:75) | still compiled |
| inventory | `Loop/LoopInventory` (in the scene) on `Inventory/Inventory` | `Playground/Pack/PlaygroundPack` (699, needs PlaygroundHost); `Items/ItemsPack` (23, a record only) | Playground: gates only |
| digging | `Dig2/Dig2Rig` + Dig2Rules (in the scene) | `Dig/DigRig` (591) | Dig is still a library (DigRules.Weight, CameraKick) |
| terrain | `Terrain/TerrainGen` + TerrainOne + ValleyNet (in the scene) | `Core/ValleyGen` + SurvivalValley (old scenes); `World/WorldGen` + SurvivalWorld + WorldStreamer (Survival_World) | ValleyGen types are still named by OneRig, SnowRig and LoopHaul; World/ only by gates |
| weather | Snow's `WeatherState` (Felt.cs:54) | `Weather/WeatherSim` (199): `Live` is never set, so its branches in DayLook and SnowIntensity never run | dead branches in live files |
| day light and fog | OneRig.ApplyLight plus `Weather/Look/DayLook` (both run: an overlay) | two classes named `DayLookSettings` (One/DayClock.cs:27 and Weather/Look) | **UNSURE:** five systems write fog (TerrainOne, Camp/DayFog, SnowRig, DayLook, SnowIntensity); which one wins was not checked |
| start over | `CrashWatch/CrashWatchRestart` (OneRig.RestartHook) | OneRig.StartOver, which runs only if the hook refuses | yes |
| building | LoopCraft's bench and `FireScene/Structures/BuildRig` (lean-to), both live with the same "ghost, then F" pattern | `Loop/Grid/GridBuild` (819), never added in Survival_Loop | GridBuild: named by Siege/FloorTune, whose boot runs in every scene |

Not duplicates, checked: the cold chain is a single chain (Snow/Felt → Fire/Cold → FireScene/ColdBody), and `One/DayClock` is the only day clock (`Swarm/RaidClock` is a raid timer).

## 4. What I could not decide

- **Climbing:** `Move/MoveAct` (the ledge climb and dive) runs next to MixClimber and FreeClimber, which read `MoveAct.Busy`. Layered or duplicated? Both run.
- **Which fog wins** (see the table).
- **`Loop/Siege/FloorTune`:** its boot adds itself to **every** scene, Survival_Loop included, and it names GridBuild and SwarmPlay. Does it do anything in the sleeper world? Not checked; it may be a leftover that runs everywhere.
- **The scene builder:** `LoopScene/Editor/LoopSceneTools.cs` builds the Survival_Loop scene. The director's start opens the saved scene, so the builder is not needed to play. But if the scene is ever rebuilt, everything the builder names comes back into play. I counted it as a gate.
- **Old scenes:** the scenes under `Scenes/` (Survival_Fire, Fire2, Dig, Hold, One, Playground, World and others) are not the combined world. Whether the director still wants any of them is his call. Deleting a scene frees its own tools (section 2B) and its own game code. The build settings still list only `Survival_Fire2`.
- **Whether the world still plays with A and B gone.** The one batch gate (`cw40`) fails at e0e19ed41 even with nothing deleted, so it cannot answer this (section 2D). This needs a gate that passes at this commit.
