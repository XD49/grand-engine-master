# AUDIT-STATICS-1: what survives from one Play to the next

Job: read-only audit of every static in the runtime code, because Play enters with domain reload off.
Code read: `survival/siege-join` 219e5ff20, compared with `claude/coder6-freeclimb-0f9443` c48cb579a and the raid fix 305a41f00.
Paths are under `GrandEngine/Assets/_Survival/` unless said otherwise.
Method: code reading and the raid gate's log only. Unity was not run, so no finding below has been seen happening.

## 1. Gaps first

1. **The raid fix is not on siege-join and not on the climb branch.** All 31 static declarations it resets are still unprotected there. This is the most urgent item, because it already broke a Play.
2. **Three more leaks can change what the director sees or make errors** (F1, F2, F3).
3. **Six smaller leaks** give a wrong first frame, wrong fog in another scene, or extra axe wear (F4 to F7, F9, F10).
4. **41 declarations are gate, probe or A/B switches with no reset.** They go wrong only when a gate or probe is stopped half way. `CursorGate.Driven` (F8) is the worst of them.
5. **The 46 "other owners" statics in the TwoPlays log are harmless, except one.** The one is `WoodFire.NameHook` (F2).
6. **That gate cannot see most of this list.** It plays one scene twice and compares fields, so it misses scene changes, aborted gates, and handlers left on Unity's own events.
7. **A blanket reset would break gates.** Some statics are set by the editor just before Play on purpose (section 4).
8. **The raid fix brings one new leak with it** (F12): after its blast-off gate, later Plays in that editor have no last pulse blast.
9. **One editor menu can move the player in later Plays** (F13): 'Director walk (river-net map, seed 1)' stays active until the editor is closed.

The project setting is `m_EnterPlayModeOptions: 1` in `GrandEngine/ProjectSettings/EditorSettings.asset`: the domain is kept, the scene is reloaded.
A script compile clears all statics, so a leak needs two Plays with no compile between them.
A standalone build is not affected, because it has one Play per start.

## 2. Findings, sorted by severity

"Reset?" means a reset at SubsystemRegistration or a clear by the owner.

| No. | Severity | Static (file:line) | Owner | What goes wrong on a second Play | Reset? |
|---|---|---|---|---|---|
| F0 | **High** | `Swarm/*`, `Core/IBreakCell.cs:21,23,31`, `Loop/GunPlay/LoopGun.cs:105,109,111` | Swarm, Gun | Dead breakers, sleepers, walls and rigs stay in lists; one-rifle mode or a held trigger stays on. | Only on 305a41f00 |
| F1 | **Medium** | `FireScene/FakeBounce.cs:22 GroundY` | FireScene (night look) | The hand lamp aims at the last Play's ground until night first falls. | No |
| F2 | **Medium** | `Fire/WoodFire.cs:266 NameHook` | Loop | Naming a piece of wood calls a destroyed `LoopRig`; this can throw an error. | No |
| F3 | **Medium** | `Weather/Look/SnowIntensity.cs:28 YieldShare` | Weather, FireScene | Stop Play at night, press Play: falling snow is thin or missing until the next dusk. | No |
| F8 | **Medium**, after an aborted gate | `Core/CursorGate.cs:9 Driven` | Core | The game thinks the mouse is locked, so the view turns and clicks act with a free cursor. | No |
| F7 | **Medium**, after an aborted gate | `Snow/GateRun.cs:11 Dt` | Snow | Every frame counts as 1/30 s, so the game runs too fast or too slow. | It re-applies on purpose (:15-16) |
| F12 | **Medium**, only after one gate, on 305a41f00 | `Swarm/Editor/SwarmGateFirstRaid.cs:225` (editor code) | The last pulse blast stays off in every later Play until a compile. | No |
| F13 | **Medium**, only after that menu was used | `Terrain/Editor/DirectorWalk.cs:21,38` (editor code) | Every later Play of a scene with `TerrainOne`, Survival_Loop included, moves the player to a river junction. | No; it also survives a compile |
| F4 | Low to medium | `Core/ViewOptions.cs:7,8,14` | Core, Terrain | Play Survival_Loop, then a scene without `TerrainOne`: the big world's fog, flakes and hidden help stay. | Only in scenes with `TerrainOne` (`Terrain/TerrainOne.cs:80`) |
| F6 | Low, only if the axe is in hand on the first frame | `Loop/LoopCraft.cs:214 ExtraStrikes` | Loop | All enemy strikes of the last Play are charged to the new axe at once. | No |
| F5 | Low | `Haul/TrunkRig.cs:218 SaidAllN, SaidAll` | Haul | Survival_Fire shows the last Play's trunk message on its first frame. | No |
| F10 | Low | `Items/ItemsRig.cs:73`, `CrashWatch/CrashWatchRig.cs:24` `hooked` | Items, CrashWatch | One more scene-load handler piles up per Play. | The reset itself causes it |
| F9 | Low | `Loop/LoopInventory.cs:76 WoodRules`, `Hold/HoldPiece.cs:36 Words` | Loop | Another scene's wood names and stack sizes until `LoopRig` is ready; the Hold bench keeps loop names. | No |
| F11 | Low, after an aborted gate | 40 other gate, probe and A/B switches (section 5) | Several | A test look or a held test button stays on. | No |

### Notes on each

**F0, raid statics.**
- The resets are on 305a41f00 at `Core/IBreakCell.cs:34`, `Swarm/FirstRaid.cs:29`, `SwarmBreaker.cs:39,84,362`, `SwarmLife.cs:140`, `SwarmRig.cs:70` and `SwarmSleeper.cs:79`.
- The cure is a merge, not new code.

**F1, lamp ground.**
- `FireScene/LookTest.cs:339` sets it only while the night look is on, and nothing clears it.
- `FireScene/ColdMannequin.cs:98` aims the lamp through it every time.
- A first Play uses a physics ray instead (`FakeBounce.cs:61-66`), so first and second Play differ.
- In the same scene the error is the old dug or snowed ground; in another scene it is a different landscape.
- It also keeps the whole old ground in memory.

**F2, wood name.**
- `Loop/LoopRig.cs:67` sets it each frame, and nothing clears it.
- `Fire/WoodFire.cs:47` calls it whenever a piece is named.
- `LoopRig.cs:279` then calls `TryGetComponent` on the destroyed rig, for a stick, when `buildPlayRules` was on.
- That is a `MissingReferenceException` by Unity's rules.
- The clear case: play BuildPlay, GridPlay or GunPlay, then Cold1, Night1, Fire2 or Terrain1bWood, which have wood fire but no `LoopRig`.
- In a second loop Play the window is short: only until `LoopRig` is ready (`:56`).

**F3, thin snow.**
- `LookTest.cs:369` writes the night's share each frame while the night look is on.
- `LookTest.cs:163` clears `YieldToLookTest` and `BlizzardShare` on destroy, but not `YieldShare`.
- `SnowIntensity.cs:89` multiplies the flake count by one minus that share by day.
- Stopped at full night, the share is 1, so no flakes are counted the next day.
- This hits the normal way of testing: stop at night, play again from the day.

**F4, view options.**
- `TerrainOne.cs:113-116` and the H key (`Snow/SnowRig.cs:386`) write them; `SnowRig.cs:416,426` reads them in nearly every scene.
- Affected next scenes include SiegePlay, GunPlay, GridPlay, Swarm and Night1.

**F5, trunk message.** `FireScene/FireRig.cs:1139,1143` compares the static count with an instance count that starts at 0.

**F6, axe wear.**
- `LoopGun.cs:854` adds to it; `LoopCraft.cs:145,196-206` compares it with an instance count that starts at 0.
- If the first ready frame has no axe in hand, the count catches up and nothing happens.
- I did not prove which case each scene gives.

**F7, fixed step.**
- `GateRun.Begin()` runs before Play on purpose, and gates that finish call `End()` (for example `FireScene/Editor/Night1Gate.cs:48`).
- Pressing Stop during a gate skips that, and `GateRun.cs:16` applies the step again on the next Play.

**F8, mouse lock.** Each gate clears it in its own normal finish (for example `FireScene/Editor/WoodFireGate.cs:67`), so only a stopped gate leaves it on.

**F9, wood rules.** `LoopRig.cs:66,68` writes both once ready; Survival_SiegePlay and Survival_Swarm have the rules off, BuildPlay, GridPlay and GunPlay have them on.

**F10, scene-load handlers.**
- `ItemsRig.cs:74,78` and `CrashWatchRig.cs:25,29` set `hooked` back to false and then add a new lambda each Play.
- No double rig is made, because `ItemsRig.cs:87` and `CrashWatchRig.cs:38` check first.
- The old handler does make the rig earlier than in a first Play, at scene load.
- The right pattern is already in `Swarm/FirstRaid.cs:27`: remove a named handler, then add it.
- That Unity keeps these handlers across Plays is its documented behaviour; I did not test it here.

**F12, blast off.**
- `SiegeGateBlastOff` adds a handler to `playModeStateChanged` that sets `GateBlastOff` on every Play start, and never removes it.
- The new reset cannot help, because the handler runs after it.
- A batch run that quits the editor is not affected.

**F13, director walk.**
- The menu adds a handler to `playModeStateChanged` and never removes it (`DirectorWalk.cs:38`).
- `SessionState` puts it back after each compile (`:19-21`), which was meant for the walk scene.
- `Place()` never checks which scene is playing, so it teleports the player in any scene with `TerrainOne` and river junctions.
- The three-giants version leaves the player alone.

## 3. Fix list per owner

All commits carry one author name, so owners are taken from folders and commit subjects. "Lead to assign" means I found no clear present owner.
Standard reset: `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void ResetStatics()`.

**Whoever merges siege-join (Lead)**
1. Merge 305a41f00 into siege-join, then into the climb branch (F0).
2. Run `SwarmGate.TwoPlays` again after the merge.
3. Have the raid-fix author make the handler at `SwarmGateFirstRaid.cs:225` remove itself after one use (F12).

**Coder 4 (Loop, Gun, Grid, Siege, Items)**
1. `Loop/LoopRig.cs`: on disable, set `WoodFire.NameHook` to null and `WoodRules` to false, and put `HoldPiece.Words` back to `k => k` (F2, F9).
2. `Loop/LoopCraft.cs`: reset `ExtraStrikes` to 0 (F6).
3. `Loop/GunPlay/LoopGun.cs:130`: add `GateTrigger`, `GateAim` and `GateReload` to the reset.
4. `Loop/Grid/GridBuild.cs:61,78`: reset the four gate buttons.
5. `Loop/LoopInventory.cs:74,292,447`: reset `FClaimed`, `OldBarSpawn`, `StillMode` and `StillCam`.
6. `Items/ItemsRig.cs:78`: use a named handler, removed before it is added (F10).

**Coder 3 (CrashWatch)**
1. `CrashWatch/CrashWatchRig.cs:29`: the same named handler (F10).
2. Clear `ForceOn`, `ShowOverride`, `ProbeClearAir` and the three `Hide` switches on `EnteredEditMode`, beside `PlayOn` in `CrashWatch/Editor/CwTools.cs:46`.

**Coder 6 and Coder 5 (climb, animation, Playground, Move)**
1. No runtime static to fix; the resets there are complete.
2. `Anim/Mix/Editor/MixPlayTools.cs:467` is the only place that tool clears `CursorGate.Driven`, so an aborted run leaves it on. The Core fix below covers it.

**FireScene, Fire, Weather (Lead to assign)**
1. `FireScene/LookTest.cs:163`: on destroy, set `FakeBounce.GroundY` to null and `SnowIntensity.YieldShare` to 0 (F1, F3).
2. `FireScene/LookTest.cs:167`: also set `GroundY` to null when the look turns off, so day and night give the same rule in every Play.
3. `Fire/WoodFire.cs:266`: reset `NameHook`, as a second guard (F2).
4. `Weather/Look/SnowIntensity.cs:24`: reset `ForceFallCmH` to -1.
5. `Fire/WoodFire.cs:182-184`: clear the three trace collections.

**Terrain editor tools (Lead to assign)**
1. `Terrain/Editor/DirectorWalk.cs:43`: do nothing unless Survival_Terrain1b is the scene playing (F13).

**Core, Snow, Haul, Camp (Lead to assign)**
1. `Core/CursorGate.cs:9`: reset `Driven` to false. Every writer sets it during Play, so this is safe (F8).
2. `Core/ViewOptions.cs`: call the existing `Reset()` at SubsystemRegistration (F4).
3. `Snow/GateRun.cs`: clear `Dt` and `Time.captureDeltaTime` on `EnteredEditMode`, in editor code (F7).
4. `Haul/TrunkRig.cs:218`: reset `SaidAllN` to 0 and `SaidAll` to null (F5).
5. `Camp/DayFog.cs:22`: reset `ForceDrift` and `ForceLift` to -1.

## 4. Do not reset these at SubsystemRegistration

The editor sets these before Play starts, so a reset at that moment would silently undo a gate or a menu choice.
Clear them on `EnteredEditMode` instead.

| Static | Set before Play at |
|---|---|
| `Snow/GateRun.cs:11 Dt` | `FireScene/Editor/Night1Gate.cs:39` and the other gates |
| `CrashWatch/CrashWatchRig.cs:32 PlayOn` | `CrashWatch/Editor/CwTools.cs:40,45` (already cleared at :46) |
| `CrashWatch/CrashWatchRig.cs:20 ForceOn`, `:22 ShowOverride` | `CrashWatch/Editor/CwProbe.cs:34` |
| `Hold/HoldRig.cs:722 SpinRestOn` | `Hold/Editor/HoldTools.cs:39-40` |
| `FireScene/FireView.cs:43 FullNear, LightNear` | `FireCrowdMenu.cs:10-14`, a menu choice that may be made before Play |
| `Terrain/ValleyMap.cs:255`, `ValleyMapNet.cs:933,935` | `Biome1Tools.cs`; map tools run outside Play, so check before adding a reset |

## 5. Gate, probe and A/B switches with no reset

All are low severity unless listed above. A human Play meets them only after a stopped gate or a test menu.

- **Input:** `CursorGate.Driven`, `LoopGun.GateTrigger/GateAim/GateReload`, `GridBuild.GateTurn/GateB/GateLeft/GateRight`, `LoopInventory.FClaimed`. `GateAim` keeps the gun aimed; `FClaimed` stops the F key from gathering.
- **Weather:** `DayFog.ForceDrift/ForceLift`, `SnowIntensity.ForceFallCmH`. The fog or the snowfall stays at the test's value.
- **Drawing:** `Core/GroundChunks.cs:522,527,528`, `FireView.cs:28-31,40,43`, `FirePieces.cs:47`, `CrashWatchRig.cs:20-22,482`, `LoopInventory.StillMode/StillCam`.
- **Rules and tuning:** `WoodBodies.cs:43,55,64,73`, `HoldRig.cs:35,722`, `LoopInventory.OldBarSpawn`, the three map switches, `Terrain/ValleyNet.cs:112`.
- **Debug:** `WoodFire.cs:182-184`.

## 6. Engine state that also survives

- `Swarm/SwarmMeasure.cs:20` turns vsync off and never puts it back. Only the measuring tool runs it.
- `FireScene/LookTest.cs:335,389` sets three shader globals and never clears them. A next scene without the night look keeps their values. I did not check how visible that is.
- The other shader globals are cleared by their owners (`DayFog.cs:166`, `DayLook.cs:80`, `TerrainOne.cs:301`).
- A stopped gate can also leave its own `EditorApplication.update` handler running. I saw this in passing and did not audit editor code.

## 7. Climb branch c48cb579a

- It sits directly on 219e5ff20, so every finding above applies to it too.
- It adds two statics, both harmless: `Anim/Mix/FreeClimb/FreeClimbLine.cs:40` (three fixed colours) and `Anim/Mix/MixBodyNear.cs:13` (a ray buffer).
- It removes none, changes no reset, and adds no static event or scene-load handler.

## 8. Harmless, no work needed

- **Caches that rebuild:** textures, materials, meshes and the `Sfx` pool are destroyed with the scene and made again, because each is checked with `if (!x)`.
- **Caches that remember "missing":** `GridWall.cs:120`, `LoopGun.cs:997`, `WalkPlayFeel.cs:57` and `Sfx.cs:13`. A model or sound added between two Plays with no compile stays missing until a compile.
- **Counters:** `LoopSound.Counts`, `LoopSfx.Voiced`, `GunDummy` counts. Gates should read differences, not totals.
- **Singletons and hooks cleared by their owner:** 42 declarations; the appendix names the clearing line for each.

## 9. What was checked and what was not

- Checked: all 256 changeable static declarations and static containers on 219e5ff20 have a verdict in [appendix-all-statics.md](appendix-all-statics.md).
- Checked: static events, `sceneLoaded` handlers, render-pipeline handlers, shader globals, time, vsync and `DontDestroyOnLoad`.
- Not checked: any behaviour in Unity.
- Not checked: settings assets changed during Play. They survive too, by a different road.
- Not checked in full: Editor and Tests folders. I read where they write a runtime static or hook the start of Play (F12, F13).
- Cheapest proof of F1 to F3: play Survival_Loop into the night, stop, play again, and read the three fields on the first frame.
