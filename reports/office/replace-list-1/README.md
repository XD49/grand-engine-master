# REPLACE-LIST-1: what the one playground would replace, and what would be lost

Office Coder, 27 Dec 2026. Branch `office/one-playground-1`. This is a page only; no code was changed and nothing was deleted.

It builds on audit-2 (`reports/office/audit-2/README.md` on `office/audit-1`, measured at e0e19ed41): **27 scenes in 5 steps, and the kept tools that still name a deleted scene** (its section 1C, counted there as about 20). I did not redo those lists.

**Method:**
- **Read** means read from each gate's own header and code, with no run. Almost every row here is read.
- **Run** means settled by a batch run. The only runs are this branch's own: the one-playground probe, the pack gate, PlayerRigGate and cw40.
- Nothing was opened in a window, and none of the old gates was run. So "it proves X" below means "it was written to prove X". Whether each old gate still passes today is not known.

## What changed on the play head since e0e19ed41

`survival/sleeper-1` is now at **3e24f034a**: 8 commits since audit-2.

- A 15-minute load probe (`-cw38 -cwQuiet15`, plus `-cwQuietStand`; new file `CrashWatch/Editor/CwProbeQuiet.cs`).
- A start-view change in the editor (START-VIEW-1).
- Report pages.

No scene, scene maker or gate was added or removed. **Audit-2's 27 scenes, 5 steps and kept-tools list stand as written.** (Read: `git diff --name-status e0e19ed41 3e24f034a`.)

---

## WHAT WOULD BE LOST: for the director to decide

These are the scenes and gates that prove something nothing else proves today: not the combined world's gates, not the one playground's, and not the unit tests. Deleting them loses that proof until something replaces it.

1. **Enemies on a test pad.** The rushers' swarm field, the siege, the rifle against rushers, and the swarm on a real fence: Survival_Swarm, SiegePlay, GridPlay and GunPlay. The one playground has no enemies yet (piece 5 is a write-up). The combined world's enemies (CrashWatch's sleepers and machines) are proven only in the world, by the cw gates.
2. **The other weapons.** The pistol and the launcher frames, and the automatic rifle's GUN-4 rules: Survival_GunPlay, in a window. The one playground is rifle-only.
3. **The foot-slide measurement.** How far his feet slide in 8 directions, at walk, run, sprint and crouch: the Survival_AnimMix bench. No other gate measures it.
   - The live movement sliders (`MixPlayTune`) are also used only on that bench today, until the one tune window (piece 4).
4. **The digging measures in Play.** The dug depth and profile, and the A/B/C measures: Survival_Dig2 and Dig3. Dig2 is the world's own digging. Its 5 unit tests cover rules, not the measured profile in Play.
5. **The walk tables.** The S0-MOVE autopilot course with its tables of speed on slopes and ice (Survival_Move), and the day-1 walk course (Survival_WalkPlay, in a window). The playground's lanes and the free-climb gates cover the feel, but not these tables. The free-climb gates need a window.
6. **The night camp fixes, on the world's own code:** Survival_Night1, 17 gates and tries. NightScene and the wood fire are the world's code, but these checks are not made anywhere else:
   - he burns standing in the fire, and it stops when he steps out;
   - the dusk and dawn blend, measured;
   - the camera does not flicker on Q;
   - the shallow drag trace between prints;
   - the match leg from the start kit;
   - felling a snag and taking its pole;
   - the measured hard start.
   - (Dying and waking again is now also proven in the world by the restart gate `-cw36`.)
7. **The wood fire's own gates, on the world's own code:** Survival_Fire2, 13 gates and probes, mostly in a window. WoodFireRig is the world's fire. These are proven only there:
   - **the lean-to build;**
   - a wet log drying by the fire;
   - the cut of a thin pole and of a 40 cm tree, stage by stage;
   - the shovel fixes;
   - the rest rules;
   - **the cost of a burning forest or a big bonfire (STRESS-1);**
   - the night look test and the flame stills;
   - the snow edge look.
   - The fire's 27 unit tests and cw40 (felling and burning on the way to the clothes) cover part of it.
8. **The cold look:** the hand torch, its tube, and the wind streaks the director liked: Survival_Cold1, which needs a GPU. ColdBody is the world's, but these look proofs exist only there.
9. **The ice table.** Each weight on each ice thickness (silent, creaks, breaks): Survival_IcePlay, in a window. The world's ice gate (`-cwIce`, in a window) proves cracking at the world's start places, not the table.
10. **The hold pile.** Its rest, the shrinking pile, the snow collider's lag, and 100 or 500 pieces: Survival_Hold, in a window. HoldRig is used by the world's wood fire (`FireScene/WoodFireHold.cs`).
11. **Snow in one place:** readings, tracks, the shovel, fire on snow, and a blizzard drift: Survival_Snow. The world has TrailWorldGate and PlateGate for prints (both in a window) and 9 snow unit tests. **The blizzard drift has no other gate.**
12. **The fifty-sticks frame-rate bench** (BurnBench in Survival_BuildPlay, a measure only). The new load probe (`-cwQuiet15`) measures the world's frame times over 15 minutes, but not a big fire.

Lost with **no** loss to the game (the code they test is not in the game any more, by reading):
- the old fire (FireRig, Burn: Survival_Fire);
- the old dig rig (DigRig: Survival_Dig);
- the old land systems (Survival_Terrain1, Terrain1b, Terrain1bWood, Valley);
- the old world and its save (Survival_World; `WorldSave` is used by no game code outside `World/`).

Their measured numbers stay readable in the reports.

## Gates that must be retargeted before any deletion

These are kept and live, but they open or name a scene that would go. Each would break, or stop proving what it proves, if its scene were deleted.

| gate or tool | names | why it matters | window? |
|---|---|---|---|
| **cw26** (`CrashWatch/Editor/CwProbeCalls.cs:121`) | Survival_SiegePlay | a live combined-world gate: a core's beat calls the gaze; it needs SiegePlay's cores | batch (cw probe) |
| **HudCount** (`Hud/Editor/HudCount.cs:22`) | SiegePlay, BuildPlay, GridPlay, GunPlay (and Loop, Playground) | one player and one HUD per live scene. **It is also the only gate that makes real clicks on the world's pack in the playground** (`WorldClicks`) | window (Game view) |
| `Move/Tests/MoveMove3Tests.cs` | a terrain scene (step 4) | a unit test that opens a scene; it goes in step 4 | test runner |
| The scene makers whose helpers live gates call: `LoopTools` (LoopC), `BuildPlayTools`, `GridPlayTools`, `GunPlayTools`, `IcePlayTools`, `SiegePlayTools`, `ColdSceneTools`, `FireSceneTools`, `NightSceneTools`, `WoodFireSceneTools`, `HudImport`, `Terrain1Tools`, `Terrain1bScene` | their own scenes | they compile and their helpers are used, but their scene-opening part would fail. They need splitting first (audit-2's "step 6", home's OK) | — |
| The old gates kept through shared classes: `Fire2RestGate`, `LeanToGate`, `LookTestGate`, `StressGate`, `WoodCutGate`, `Night1StreakPair` | Fire2, Cold1 | they stay because other code uses their classes. Run, they fail on the missing scene. They are also the gates of loss items 7 and 8 | window |
| `PlaygroundPackGate` (the old pack gate) | the playground with `PG_BARE=1` | not a deletion matter. Since piece 2 it applies only to the bare playground; the one pack's gate is `OnePlaygroundProbe.Pack` (PACK-GATE-1) | window |

---

## Every scene, row by row

Verdicts:
- **replaced now:** what it proves is proven elsewhere today.
- **replaced after piece X:** the one-playground plan covers it, but not yet.
- **not replaced, would be lost.**

"Who else" names the gate and says whether it needs a window. All rows are by reading, except where marked **run**.

### Step 1: body and animation

| scene | what its gates prove | who else proves it | verdict |
|---|---|---|---|
| Survival_WalkPlay | WALK-PLAY: the day-1 walk course and its feel, in a window | the playground's lanes and slopes (the same body); PlayerRigGate (batch, **run**: one player, the same rig); the probe's walk (batch, **run**: W walks 2.1 m in 1 s); the free-climb gates (window) | **replaced now** for "he walks on the same body"; the day-1 course itself is not kept |
| Survival_Move | S0-MOVE: an autopilot course, the speed tables on slopes and ice, Play twice; batch | 11 Move unit tests (rules); the playground's lanes (no tables) | **not replaced, would be lost:** the measured tables (loss 5) |
| Survival_Anim | ANIM-1: the reference body's import, the blend tree's clips, Play numbers, stills; batch | 2 Anim unit tests; PlayerRigGate (**run**) builds the rig the world uses | **replaced now** for the rig; the reference body's own check goes |
| Survival_AnimMix | ANIM-1 bench: the foot slide in 8 directions at 4 gaits; stills; batch with a GPU. The only place `MixPlayTune`'s live sliders are used | none | **not replaced, would be lost** (loss 3); the sliders return after piece 4 |

### Step 2: digging

| scene | what its gates prove | who else proves it | verdict |
|---|---|---|---|
| Survival_Dig | S0-DIG: the old DigRig digs, raises, levels, places, a snow trench | DigRig is not in the game | **replaced now** (old code) |
| Survival_Dig2 | S0-DIG-2: the world's dig rules, A/B/C measures, stills, Play twice | 5 Dig2 unit tests (rules); the playground holds Dig2Rig, but no gate digs there | **not replaced, would be lost:** the measures in Play (loss 4) |
| Survival_Dig3 | S0-DIG-3: rules in Play, the dug profile (depth, width) | as Dig2 | **not replaced, would be lost** (loss 4) |

### Step 3: the loop side scenes

| scene | what its gates prove | who else proves it | verdict |
|---|---|---|---|
| Survival_LoopC | LOOP-C: Night1's rigs with Loop's own night settings | the combined world (cw40, cw34 first night: batch) | **replaced now**; but `LoopTools` must stay (its helpers) |
| Survival_SiegePlay | SIEGE-JOIN: the swarm field; FLOOR-1 and STAIR-1 on 8 m slabs; GUN-4; SWARM-1b and SWARM-3, all in a window. **cw26 opens it** | the world's enemies only in the world (cw29 sleepers, cw31/38: batch) | **not replaced, would be lost** (losses 1, 2) until piece 5; **retarget cw26 first** |
| Survival_GunPlay | GUN-PLAY-1/2: the pistol, launcher and axe frames, a range; GUN-3 and GUN-4 (window) | the rifle in the playground (probe piece 3, **run**); the world's rifle (cw38 rifle gate, batch; HudRifle, window) | **rifle replaced now; pistol, launcher and GUN-3/4 would be lost** (loss 2) |
| Survival_IcePlay | ENV-1: ice weight × thickness table, the fire at real speed, two Plays (window) | `-cwIce` (window): cracking in the world at its start places | **not replaced, would be lost:** the table (loss 9) |
| Survival_BuildPlay | BUILD-PLAY-1: the build pad; BurnBench (50 sticks, a measure) | the playground holds the same rigs (GridBuild, wood, pack, bench); PlaygroundCarryGate and PlaygroundWorldGate (window) | **replaced now** for the pad; **BurnBench would be lost** (loss 12); HudCount names it |
| Survival_GridPlay | GRID-1/2: the build grid and the wood wall, with the rushers | the playground holds GridBuild; no gate builds a wall there | **build: replaced after a playground grid gate** (none planned yet); **rushers: lost until piece 5**; HudCount names it |
| Survival_Swarm | SWARM-1: the swarm on the standard playground; 7 SwarmGates (window) | none outside the world's own enemies | **not replaced, would be lost** until piece 5 (loss 1). Audit-2 says the playground holds SwarmPlay; the scene file holds no SwarmPlay (**read**, grep of the .unity), so it may be added at run time. Not checked |

### Step 4: terrain and world

| scene | what its gates prove | who else proves it | verdict |
|---|---|---|---|
| Survival_Terrain1 | TERRAIN-1: generation time, the start at the lowest point, the shape census (window) | TerrainOne in the world (every cw gate starts it, batch) | **replaced now** (older land) |
| Survival_Terrain1b | TERRAIN-1b: the land as a window that follows the walker; the walk gate; ITEMS-1 on the net | the world's land (cw gates); `-cwQuiet15` (load over 15 min) | **replaced now** |
| Survival_Terrain1bWood | wood and fire on the moving ground window, through many shifts | the world (cw40 fells and burns on TerrainOne, batch) | **replaced now** |
| Survival_Valley | S0-CORE: walks, a ground edit, Play twice | the world | **replaced now** (old code) |
| Survival_World | S0-WORLD: map, streaming cost, fell, ice, dig, **save, quit, reload**; the world drift and born snow stills | the world for streaming and felling (`-cwQuiet15`, cw40); **save: nothing** (WorldSave is used by no game code, read) | **replaced now** for the game; the save has no game use |

### Step 5: fire, cold, the first scenes

| scene | what its gates prove | who else proves it | verdict |
|---|---|---|---|
| Survival_Fire | S0-FIRE: the old FireRig and Burn; FireDrive, FireMeasure (fuel numbers), FlameSheet, ForestCheck, MoveLoadVideo (walking into wind), PerfProbe | the world's fire is WoodFireRig; the fire unit tests (27) | **replaced now** for the game (old fire). MoveLoadVideo (walking into a 15 m/s wind) has no other gate; it is a film, not a check |
| Survival_Fire2 | FIRE-WOOD-1 and 12 more on the world's wood fire: the lean-to, dry, cut, shovel fix, rest, look test 1/2, stress, snow edge, flame shots, hill probe | cw40 (fells, burns, crafts: batch); AxeWorldGate (window); FireStatusGate (playground, the fire's words); the fire unit tests | **not replaced, would be lost** (loss 7); six of its gates are kept through shared classes (see the retarget table) |
| Survival_Night1 | NIGHT-1: 17 gates and tries on the world's NightScene and fire | cw34 first night (batch); cw36 restart (batch); SleeperWorldGate (window) | **not replaced, would be lost:** the burn, dusk blend, flicker, drag trace, match leg, snag pole, hard start (loss 6). Dying and waking is replaced (cw36) |
| Survival_Cold1 | COLD-1: the cold gate, the hand torch, the tube, the streaks (window or GPU) | ColdBody in the world (cw40: he makes the clothes and stays warm, batch) | **cold rules replaced now; the torch and streak looks would be lost** (loss 8) |
| Survival_Snow | S0-SNOW: readings, tracks, the shovel, fire on snow, a blizzard drift | TrailWorldGate and PlateGate (window); 9 Snow unit tests | **tracks replaced now (window); the blizzard drift would be lost** (loss 11) |
| Survival_Hud | HUD-1: the place of each HUD part, from the UI designer's positions file (HudImport) | the one HUD is in both kept scenes (HudSleeper, HudGate: window) | **replaced now** for the HUD; HudImport stays (it is a tool, and it names this scene) |
| Survival_Hold | HOLD-A/B: the hold pile, rest, shrink, the snow collider's lag, 100 and 500 pieces (window) | HoldRig is used by the world's wood fire; Hold has 1 unit test | **not replaced, would be lost** (loss 10) |
| Survival_One | S0-SNOW-MERGE: the fixed valley with Move, Dig and Snow; PlayDrive (real keys), the chunk collider bake (PERF-1), the world drift seam, smooth drawing, boost stills, the trunk video | OneRig runs in the world on TerrainOne; `-cwQuiet15` (load); every cw gate starts OneRig | **replaced now** for the game; the fixed-valley seam and smooth stills go |

---

## Weak points of this page

- **Nearly all of it is read, not run.** I did not run any old gate, so I don't know which of them still pass today. One might already be red, and would then prove nothing now. A cheap next step, if wanted: run the batch ones once (Move, Dig2, Dig3, Snow, Valley, World, Anim) before any deletion, to see which still pass.
- **"Who else proves it" names gates by their headers.** Where I wrote that a window gate covers something, that gate was not run here either.
- **The list of what would be lost follows the gates' own words.** A row can prove less than its header says. The honest direction is to keep a row on the lost list when in doubt, and I did.
- **The verdict for enemies is fixed by the plan:** not replaced until piece 5 is built. That is the biggest single loss.
