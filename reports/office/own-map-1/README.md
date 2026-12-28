# OWN-MAP-1: one owner per code folder, and the ten worst tangles

**RULED 29 Dec 2026 by the home Lead (msgs/20261228-191747):** owners as below, but Swarm, Siege and the sheet reader stay with the office only until about 7 January; then Swarm goes to Coder 4 and the reader to a home coder. All three contracts: yes. The working list is `GrandEngine/Assets/_Survival/OWNERS.md`.

Trunk read: `origin/survival/sleeper-1` at 3ef998a2c, 2026-12-29. Read only. Nothing was compiled as a game or run.
Paths are under `GrandEngine/Assets/_Survival/` unless said. Owners and contracts are proposals.

## The answer
1. **Coder 2:** Fire, FireScene, Haul, Hold, Items, WatchBeam, and the building part of Loop.
2. **Coder 3:** CrashWatch and WatchGaze. The balance sheet reader leaves this folder.
3. **Coder 4:** the land: Terrain, World, Snow, Weather, One, Dig, Dig2, Smooth, Camp, LoopScene, Food. Also gatekeeper of Core.
4. **Coder 5:** Anim, Anim/Mix, Rig, and in Loop: the gun, the craft and bench, the axe swing.
5. **Coder 6:** Hud, Inventory, Move, FreeClimb, Playground, and in Loop: the bag and the F key.
6. **Office Coder:** Swarm, the balance sheet reader, Siege, the shared test tools. IcePlay is parked there.
7. **Three contracts first:** (a) the swarm owns its ground rules and the crash site only names its solids; (b) the sheet reader moves out and each area registers its own rows; (c) the fire lays and moves wood when asked.
8. **One holder now:** `numbers.csv`, `Mannequin_v03.controller`, `MixSettings.asset`, `ItemTable.asset`, `FreeClimbSettings.asset`, `MoveSettings.asset`, `Survival_Playground.unity`, ProjectSettings (full list in part 4).
9. **Only one asset file truly conflicts today:** `Mannequin_v03.controller`, on `walk-unarmed-1`. The other conflicts are in code.
10. **Do not start (a) before water-1b is settled.** That branch changes the same swarm and patrol files.

## 1. The folders
### How I counted
- A C# compiler tool (Roslyn) tied every name in all 632 .cs files to the place where it is defined.
- One count = one use of a type, method, property, field, event or constant that is defined in another first-level folder.
- `using` lines, locals and comments do not count.
- "All" includes tests and editor gates. "Game" is game code only. All: 55,674. Game: 18,242.
- 12,445 names did not bind. Most are Unity input keys and test library names, not game code.
- All game code sits under `_Survival`. There is no other code folder under Assets.

### Who wrote it, and the proposed owner
"Old Coder 3" is the later "raider coder". That coder is not in today's list, so that work needs a new owner.

| Folder | What it does | Wrote most of it | Proposed owner |
|---|---|---|---|
| Core | ground data, walker, camera, sound, F key base | not clear (many hands) | **4 as gatekeeper**; camera files: 5 |
| Terrain | makes the valley, far land, water, ice | 4 | **4** |
| World | drifting snow, noise, world save | not clear (old Coder 3 in part) | **4** |
| Snow | snow depth, tracks, felt weather | 4; edge and plate: 2 | **4** |
| Weather | weather model and looks | old Coder 3 | **4** |
| One | joins land, snow, dig, day clock in one world | 4 | **4** |
| Dig, Dig2 | digging, tool swing | Dig: not clear; Dig2: 4 | **4** |
| Smooth, LoopScene | smooth ground test; the loop's scene | 4 | **4** |
| Camp | camp, frozen dead, day fog, sounds | 4 | **4** |
| Food | food rules and settings | 4 | **4** |
| Fire | the fire and wood model, cold | old Coder 3; late mends: 2 | **2** |
| FireScene | fires, axe on wood, night, cold body | 4 and old Coder 3; late mends: 2 and 3 | **2** |
| Haul | trunks and hauling | old Coder 3 | **2** |
| Hold | holding a piece in the hands | 4 | **2** (Lead's split of 17 Dec) |
| Items | item table and items in the world | 2 | **2** |
| WatchBeam | the Watcher's light | 2 | **2** |
| CrashWatch | the crash site, patrol, search, death | 3 (part: raider, 4) | **3**, less the sheet |
| WatchGaze | the Watcher's look | 3 | **3** |
| Anim, Anim/Mix | his body and clips | old Anim: not clear; Mix: 5 | **5** |
| Anim/Mix/FreeClimb | climbing | 6 | **6** |
| Rig | the one player | 5 | **5** |
| Move | walking, stamina, falls, dive | 2, 4 and early work; late: 6 | **6** |
| Inventory | bag rules and view | rules: 2; view: 6 | **6** |
| Hud | all screen marks | 6 | **6** |
| Playground | test yard for body and climb | 2 at first; then 5, 6, 4 | **6** |
| Swarm | the machines and raids | 4; later raider and 3 | **office** |

**Loop is a catch-all.** It splits like this:

| Part of Loop | What it does | Wrote most of it | Proposed owner |
|---|---|---|---|
| Grid, BuildPlay | walls, floors, building | 2 | **2** |
| LoopWood, LoopHaul, LoopGrip, LoopRig, LoopSettings, LoopFeedback | wood in the loop, the joining rig, hit sounds | 2 | **2** |
| GunPlay | the gun, targets | 2; late fixes: 5 | **5** |
| LoopCraft, LoopSwing | craft, bench, axe swing | 2; axe mix: 5 | **5** |
| LoopInventory | bag in the world and the F key | 2; late: 6 | **6** |
| WorldPlayer, WorldFeet | the one player, footprints | not clear (5 or 6) | **5** |
| Siege | raid on a built base | 2 | **office** (goes with Swarm) |
| IcePlay | ice bench | raider | **office** (parked) |
| Editor | 31 gate and test files | 2; now all | **office** for `GateInput.cs`; the rest follows its part |

**Differences from the Lead's split of 17 Dec** (Coder 2 = Loop, Inventory, Items, Move, Hold; Coder 4 = Terrain, One, LoopScene, Camp):
- Inventory and Move go to Coder 6. Coder 6 did the late work there.
- Gun and craft go to Coder 5. Craft-slice-1 is Coder 5's open job.

### Files that other folders reach into (all / game)
| Folder | Total | The files most reached, and who reaches |
|---|---|---|
| Core | 13,338 / 5,625 | `GroundData.cs` 4,424/1,846; `Walker.cs` 1,832/685; `IGroundHost.cs` 1,618/748 (already a proper contract); `FollowCamera.cs` 1,234/255; `ValleySettings.cs` 643/402 |
| Fire | 11,174 / 4,165 | `WoodFire.cs` 8,246/3,194 (FireScene, Loop, CrashWatch); `Burn.cs` 1,818/484; `WoodCut.cs` 237/143; `Cold.cs` 235/114 |
| FireScene | 5,880 / 1,660 | `WoodFireRig.cs` 1,450/499 (Loop, CrashWatch); `WoodAxe.cs` 1,252/464; `ColdBody.cs` 1,140/149; `NightScene.cs` 524/170 |
| One | 4,315 / 1,167 | `OneRig.cs` 3,070/979; `DayClock.cs` 1,107/178 |
| Loop | 2,928 / 672 | `Editor/GateInput.cs` 876/0; `LoopGun.cs` 579/172 (CrashWatch, Swarm); `LoopInventory.cs` 524/225 (CrashWatch); `LoopCraft.cs` 339/88; `GridBuild.cs` 91/13 |
| Anim | 2,928 / 352 | `FreeClimber.cs` 804/47 (Playground); `MixBody.cs` 609/72; `FreeClimbSettings.cs` 276/64 |
| Snow | 2,846 / 604 | `SnowRig.cs` 1,170/282; `SnowTestSettings.cs` 733/120; `Felt.cs` 492/94 |
| Swarm | 2,308 / 690 | `SwarmRig.cs` 1,028/292 (CrashWatch, Loop, WatchBeam); `SwarmSleeper.cs` 663/122; `SwarmLife.cs` 287/136 |
| Move | 2,305 / 678 | `MoveAct.cs` 772/177; `MoveBody.cs` 711/258; `MoveRig.cs` 488/47; `MoveSettings.cs` 301/173 |
| Terrain | 1,926 / 504 | `TerrainOne.cs` 1,159/274 (CrashWatch 810 of all); `TerrainGen.cs` 247/96 |
| Inventory | 1,199 / 396 | `Inventory.cs` 939/255; `InventoryView.cs` 133/83 |
| Dig2 | 729 / 183 | `Dig2Rig.cs` 548/125 |
| WatchGaze | 712 / 11 | `GazeRig.cs` 584/11 (crash gates) |
| Camp | 699 / 210 | `FrozenDead.cs` 366/139 (CrashWatch) |
| Haul | 431 / 324 | `TrunkRig.cs` 242/199; `TrunkRules.cs` 189/125 (FireScene only) |
| Rig, Food | 335 / 55, 240 / 155 | `PlayerRig.cs` 257/48; `FoodRules.cs` 106 and `FoodSettings.cs` 79 of all (Playground only) |
| CrashWatch | 238 / 79 | `CrashWatchRig.cs` 153/50 (WatchBeam, Hud) |
| Hud, World | 226 / 179, 225 / 192 | `OldHud.cs` 134/122; `Noise.cs` 156 of all; `WorldSave.cs` 43/36 |
| Items, Hold, Weather | 223 / 138, 166 / 143, 146 / 37 | `ItemsRig.cs` 133/65; `HoldPiece.cs` 86/82; `SnowIntensity.cs` 92/25 |
| Playground, WatchBeam, LoopScene, Dig | 77, 51, 20, 9 (all) | small |

Read it this way: CrashWatch is hardly reached into (79 in game code), but it reaches into nearly everything.
Its biggest game reaches: Fire 742, Swarm 539, FireScene 502, Loop 298, One 215, Terrain 208, Camp 206.

### Assembly directions
- There are no import cycles.
- CrashWatch imports 17 of our assemblies. WatchBeam, WatchGaze and Hud.World sit above it, so the light needs the whole crash site to build.
- Swarm imports Loop, Fire and FireScene. So Loop cannot call Swarm, and people use static hooks instead.
- The sheet reader is inside CrashWatch. No lower folder can ask it for a number.

## 2. The ten worst tangles
**How I ranked:** four marks, 0 to 3 each: coders who meet there; how much one side writes into the other; harm already seen; open work there now. The marks are my judgment. The counts and lines are facts.

| # | Tangle | Meet | Writes | Harm | Open | Sum |
|---|---|---|---|---|---|---|
| 1 | Enemy ground rules | 3 | 2 | 3 | 3 | 11 |
| 2 | Patrol rewrites the swarm's numbers | 3 | 3 | 2 | 2 | 10 |
| 3 | The balance sheet reader | 3 | 3 | 1 | 3 | 10 |
| 4 | Crash code edits wood inside the fire | 2 | 3 | 2 | 2 | 9 |
| 5 | Who owns the F key | 3 | 2 | 2 | 2 | 9 |
| 6 | The land's making (`TerrainOne.Rebuild`) | 3 | 1 | 1 | 3 | 8 |
| 7 | The axe has three bosses | 3 | 2 | 2 | 1 | 8 |
| 8 | The wind has many writers | 3 | 2 | 2 | 1 | 8 |
| 9 | Crash code runs the gun | 2 | 2 | 1 | 1 | 6 |
| 10 | Private fields read by name | 3 | 1 | 1 | 1 | 6 |

**1. Enemy ground rules.** Coder 3 x office Coder (x Coder 4 through water-1b).
- Crash side: `CrashWatch/CrashWatchSheet.cs:157-160` writes the four enemy.* rows. `CrashWatch/CrashWatchPatrol.cs:362-363` decides which banks are closed (BankOpen, BanksBlock). `:528` plugs in the solids.
- Swarm side: `Swarm/SwarmRig.cs:58` (the switch and shares), `:115` and `:118` (the hooks), `:194-196`, `:578`, `:620-627`.
- Why it hurts: the office Coder has the job, but half of the rule sits in files that are read-only for that coder.
**2. Patrol rewrites the swarm's numbers.** Coder 3 x whoever holds Swarm (so far Coder 4, the raider coder, now the office).
- Crash side: `CrashWatch/CrashWatchPatrol.cs:534-535` writes health, bite and reach into the swarm's settings while it runs. `:335-340` puts the old ones back for a raid. `CrashWatch/CrashWatchOwnJob.cs:243,252,256` moves its target.
- Third writer: `CrashWatch/CrashWatchSheet.cs:150,152` writes the same bite numbers.
- Swarm side: the settings of `Swarm/SwarmRig.cs` and `Swarm/SwarmLife.cs`.
- Why it hurts: one number has two writers, plus a saved "was" copy. A swarm change can be overwritten without a word. `CrashWatchPatrol.cs:338` already has to ask the sheet to write again.
**3. The balance sheet reader.** Every coder x Coder 3.
- Crash side: `CrashWatch/CrashWatchSheet.cs:78-90` (day, night, cold, wind), `:129-135` (gun, axe), `:150-160` (swarm). It writes into settings of One, Snow, FireScene, Fire, Camp, Loop, Swarm, Move and Anim.
- Other side: `Assets/StreamingAssets/Balance/numbers.csv`, plus each area's own settings.
- Why it hurts: a new row by anyone is an edit in Coder 3's file. Craft-slice-1 (Coder 5) does this now, 13 lines. Other scenes get no sheet numbers.
**4. Crash code edits wood inside the fire model.** Coder 3 x Coder 2.
- Crash side: `CrashWatch/CrashWatchRig.cs:611` (sets a burning part to embers), `:901` (moves pieces), `:1047` (makes pieces), `:2034` (sets heat and char).
- Fire side: `Fire/WoodFire.cs:14-47` (WoodSeg, WoodPiece); hooks `FireScene/WoodFireRig.cs:45,186` and `FireScene/WoodFireHold.cs:167,171`.
- Why it hurts: a change in how wood is stored can break the crash fire. `WoodFire.cs` or `WoodBodies.cs` is changed on six open branches.
**5. Who owns the F key.** Coder 6 x Coder 3 x Coder 4 (x Coder 5 through craft-slice-1).
- Owner side: `Loop/LoopInventory.cs:82` (the claim), `:110`, `:121`.
- Others: `CrashWatch/CrashWatchPatrol.cs:77,92` and `CrashWatch/CrashWatchSearch.cs:114,204` each wrap the last claim and put it back later. `Camp/FrozenDead.cs:134` writes the "F did something" frame. `Swarm/SwarmSleeper.cs:352` reads it.
- Why it hurts: if two claims end in the wrong order, one is lost or an old one comes back. Each new F action makes the chain longer.
**6. The land's making.** Coder 3 x Coder 2 x Coder 4.
- Land side: `Terrain/TerrainOne.cs:139` (Rebuild).
- Both open: `crash-rebuild-1` adds the crash's land stamps in Rebuild. `land-keep-1` rewrites Rebuild to keep the land between lives.
- Why it hurts: I test-merged the two, and `TerrainOne.cs` conflicts. There is a quieter risk too: land-keep's key does not name the stamps, so a kept land could be the wrong one after a stamp switch. Read, not run.
**7. The axe has three bosses.** Coder 5 x Coder 3 x Coder 2.
- Axe side: `Dig2/Dig2Rig.cs:60,65` (hooks), `:406`, `:432-435`.
- Bosses: `FireScene/WoodAxe.cs:96`; `Loop/GunPlay/LoopGun.cs:837-840`, undone at `:247`; `CrashWatch/CrashWatchPatrol.cs:229-236`.
- Why it hurts: each replaces the last one's hook and must put it back. The patrol notes at `:234` record a swing that was refused because of this.
**8. The wind has many writers.** Coder 4 x Coder 2 x Coder 3.
- Wind side: `Snow/Felt.cs:58,73,78` (WindAdd).
- Writers: `FireScene/Night/NightScene.cs:87,123`; `FireScene/FireRig.cs:92,335`; `FireScene/WoodFireRig.cs:188`; `Loop/BuildPlay/BuildPlayRules.cs:90-91`; `Snow/SnowRig.cs:129-130`. The crash writes the night wind too: `CrashWatch/CrashWatchRig.cs:1767,1793` and `CrashWatchSheet.cs:86-88`.
- Why it hurts: the last writer wins. It already gave one bug (WARMTH-SWING-1, commit ecfc93708).
**9. Crash code runs the gun.** Coder 3 x Coder 5.
- Crash side: `CrashWatch/CrashWatchPatrol.cs:93,205-206`; `CrashWatch/CrashWatchMags.cs`; `CrashWatch/CrashWatchSheet.cs:129-135` (reaches into gun frame number 3).
- Gun side: `Loop/GunPlay/LoopGun.cs:109` (RifleOnly, one switch for the whole game), `:222`, `:477`.
- Why it hurts: "he owns a rifle" is spread over several switches. A new gun or a new order of guns breaks the crash start.
**10. Private fields read by name.** Coder 3 x Coder 6 and Coder 2; also FireScene x Snow.
- `CrashWatch/CrashWatchRig.cs:74-75`, written at `:125` -> `Move/MoveBody.cs:36`.
- `CrashWatch/CrashWatchRestart.cs:302-308` -> `FireScene/ColdBody.cs:46,205-210`.
- `FireScene/ColdScene.cs:37` -> `Snow/SnowRig.cs:272`.
- Why it hurts: a rename still compiles. The first one then fails while playing, the second logs an error, the third does nothing, silently.

**Just below the ten:**
- The light reads the crash rig: `WatchBeam/WatchBeamRig.cs:69,119-120`. The rebuild may move the eye.
- The screen reads many insides: `Hud/World/WorldHud.cs:161-164,262-264`. It only reads.
- The clothes page writes Camp's numbers: `CrashWatch/ClothesTeach.cs:207-223`.
- `CrashWatch/Editor/CwProbe.cs` had 66 trunk commits in two weeks. It is test code, but it conflicts on many branches. Split it into one file per gate.

## 3. The smallest contract for each
| # | One call, in plain words | In | Out | Owner |
|---|---|---|---|---|
| 1 | "Is this spot closed to a machine, and how slow is it?" The swarm works it out. The crash site only hands over a list of its solids. | a place, the way it goes | closed or open; speed share 0 to 1 | office (Swarm) |
| 2 | "Run the machines in this mode." The swarm keeps one number set per mode. | mode: patrol or raid; a target place | none; the mode now on can be read | office (Swarm) |
| 3 | "These rows are mine." Each area registers its rows at start. The reader sits in its own low folder. | row name, how to read it, how to set it | the value set, or a clear refusal | office (reader); each area owns its rows |
| 4 | "Lay this wood here, in this state" and "move this fire by this much." | kind, place, direction, length, state | a handle to the pieces | 2 (Fire) |
| 5 | "I want F now." Claims go in a list with a rank. Nobody wraps anybody. | who, rank, is it live | yes or no; who has F | 6 (a home exists: `Core/FKey.cs`) |
| 6 | "Here are my stamps for this seed." Kept land must carry the stamps in its key. | seed, start place | list of stamps | 4 (Terrain) |
| 7 | "What does this swing hit?" Each area offers a target. The axe picks by one fixed order. | swing start, direction, reach | the target and what was done | 5 (axe) |
| 8 | "My wind wish." Each writer has a named wish. The weather adds or picks by one rule. | name, wind in m/s, or "none" | the wind now | 4 (Snow) |
| 9 | "Give him this gun with this many magazines" and "take it away." | gun kind, magazines, rounds | done or refused | 5 (gun) |
| 10 | Three small public calls: "forget this fall", "how long has he been falling dead", "place the wall now". | none | none; seconds; done | 6, 2, 4 |

Notes:
- **6 is half built.** `crash-rebuild-1` has `Terrain/LandStamps.cs`, with a list where landmarks add their maker. Finish that one. Do not write a new one.
- **10 is the cheapest.** Three short edits, and it can go in any quiet day.
- **1 and 2 touch the same lines.** One coder should do both, one after the other.
- **4 must not change how the fire feels.** The director has locked that.

**Order:** 1, 3, 4 first. 1 frees a blocked job. 3 stops every coder from editing Coder 3's file. 4 is best done before the crash rebuild lays its wood again.

## 4. Scenes, prefabs and asset files
**How I looked:** every branch under `origin/survival/*` and `origin/office/*` with a tip since 2026-12-15.
I counted commits, not branch names. For open branches I compared the file's content with the trunk and with the split point. I also test-merged the main open branches with the trunk (scratch only).

- **30 branches are fully merged.** Examples: water-1, env-1, floor-1, items, hang-port-1, step-over-1, snow-edge-1, snow-plate-1, turn-aim-1, ice-crack-1, raid-fix-1, sleeper-1-mend7 to 9b.
- **Some branches look open but their files are already in the trunk:** axe-mix-1 (its clips and controller) and plate-2-merged (its raid sounds).

### Still open: what matters now
| File | Open branches with their own change | Would it conflict? |
|---|---|---|
| `Anim/Mix/Mannequin_v03.controller` | walk-unarmed-1, water-1b | **Yes.** walk-unarmed-1 conflicts with the trunk and with water-1b. water-1b alone is clean here. |
| `Anim/Mix/Settings/MixSettings.asset` | walk-unarmed-1 | No, the trunk did not change it since. |
| `StreamingAssets/Balance/numbers.csv` | craft-slice-1 | No today. The next row change beside it will. |
| `Scenes/Survival_Playground.unity` | office/one-playground-1 | No in this file. (The branch conflicts in `CwProbe.cs`.) |
| `ProjectSettings/EditorBuildSettings.asset`, `GraphicsSettings.asset` | **one** change (BUILD-1), carried by build-1, crib-1, fire-words-1, log-side-1, roof-1, roof-mouth-1, wind-rays-1 | No. Same content in all seven. The first merge brings it for all. |
| `Loop/Resources/BuildKeep/*` (20 files) | the same BUILD-1 change | No, same content. |
| Six `swim *.fbx` clips | swim-clips-1 and water-1b, same content | No. |

### Changed by two or more lines of work, already in the trunk
None of these conflicts now. They show where people meet, so they need one holder.
The work line is git's nearest-branch guess, so the names are a guide. Lines named claude/* and coder4/* came in through merges.

| File | Commits | Lines of work | Proposed holder |
|---|---|---|---|
| `Anim/Mix/Settings/MixSettings.asset` | 41 | coder6, raid-fix-1, coder4 pull, walk-unarmed-1 | 5 |
| `Anim/Mix/Mannequin_v03.controller` | 23 | coder6, coder5, coder4 pull, axe-mix-1, others | 5 |
| `StreamingAssets/Balance/numbers.csv` | 17 | lag, corpse-count-1, step-over-1, craft-slice-1, others | office (each area asks) |
| `Items/Resources/ItemTable.asset` | 12 | oneworld, items, raid-fix-1, gun3, loop-c, loop-f | 2 |
| `WatchBeam/Resources/WatchBeam/WatchBeamSettings.asset` | 12 | coder3, waya-1 | 2 |
| `Anim/Mix/FreeClimb/Resources/FreeClimbSettings.asset` | 10 | coder6, raid-fix-1, coder4 food, siege-join | 6 |
| `Scenes/Survival_Playground.unity` | 9 | coder6, playground, one-playground-1, coder4 cloth | 6 |
| `Loop/Settings/LoopSettings.asset` | 8 | oneworld, loop-c, loop-f | 2 |
| `Move/Settings/MoveSettings.asset` | 7 | oneworld, swarm3-try, loop-f, playground | 6 |
| `Loop/Siege/Scenes/Survival_SiegePlay.unity` | 6 | gun3, env-1 | office |
| `Swarm/Scenes/Survival_Swarm.unity` | 5 | env-1, gun3, oneworld | office |
| `Hud/Resources/HudLook.asset`, `Scenes/Survival_Hud.unity`, `Hud/Top/HudTopLook.asset`, `Hud/Top/Art/gutter.png` | 5, 4, 3, 2 | coder6, office snow-reload-1 | 6 |
| `CrashWatch/.../CrashSite_v02.fbx`, `CrashDrifts_col.fbx` | 4, 2 | coder3, trail-pack-2, coder6 | 3 |
| `Inventory/Settings/CarrySettings.asset` | 4 | coder4 food, coder6 | 6 |
| `Loop/Settings/LoopNight.asset` | 3 | oneworld, loop-c | 2 |
| `Loop/IcePlay/Scenes/Survival_IcePlay.unity` | 3 | env-1, coder3 | office |
| `Loop/GunPlay/Scenes/Survival_GunPlay.unity` | 3 | loop-g, gun3 | 5 |
| `Loop/Grid/Scenes/Survival_GridPlay.unity` | 2 | loop-g, gun3 | 2 |

ProjectSettings is not in this second list. Give it one holder anyway (office Coder, who builds the gate).
Outside the game, three report pictures differ between branches: `reports/loop/firestatus_1` to `_3` (.png). They can wait.

### The rule I propose
- One holder per file. Others send the holder the change in words or numbers.
- Pictures and models (.png, .fbx) can never be merged. For them the rule is strict.
- `.gitattributes` names a special Unity merge for scenes and settings, but **this clone has no such tool set up**. Git then merges them as plain text. Check each PC.

### Code conflicts between open branches (test merges)
| File | Branches |
|---|---|
| `FireScene/WoodFireRig.cs` | roof-1 with the trunk itself |
| `FireScene/WoodBodies.cs` | crib-1 with fire-words-1, log-side-1; lag-mend-a with crib-1, fire-words-1, log-side-1, water-1b |
| `Terrain/TerrainOne.cs` | land-keep-1 with crash-rebuild-1, water-1b |
| `Swarm/SwarmRig.cs`, `CrashWatch/Editor/CwProbe.cs` | water-1b with the trunk itself |
| `CrashWatch/CrashWatchSearch.cs` | craft-slice-1 with water-1b |
| `FireScene/Night/NightScene.cs` | water-1b with roof-1, fire-words-1, log-side-1 |

Older open branches that also conflict with the trunk, in code: beat-place-1, watch-beam-1, office/clothes-cw-1, office/one-playground-1.
Craft-slice-1, crib-1, cam-tight-1, fire-words-1, log-side-1, crash-rebuild-1 and land-keep-1 each merge clean with the trunk alone.
Craft-slice-1 also puts a new 514-line file, `CraftSlice.cs`, in Coder 3's CrashWatch folder. It should move to the craft part of Loop later.

## Weak points of this page
- **Authors are partly a guess.** Git names are shared between coders. I used messages, branch names and the Lead's log. "Not clear" means just that.
- **The owners are my proposal.** They weigh late work and the load per coder, not only who wrote the most. Swarm for the office Coder is the boldest pick: Coder 4 wrote most of it.
- **Coder 4 has eleven folders plus Core.** Most are quiet, but water and land work is not. Watch this load.
- **The rank is judgment.** Tangles 1 to 5 are close. I would not argue about one place up or down.
- **Counts show reach, not harm.** A thousand reads of a good contract (`IGroundHost.cs`) are fine.
- **Counts miss some links:** fields read by name, and links made in scenes and prefabs.
- **"Would conflict" is about text only.** Two branches can merge clean and still break the game.
- **I did not test every pair of open branches**, only ten main ones against each other, and about 25 against the trunk.
- **Line numbers are for 3ef998a2c.** They move with the next merge.

## Checked by the Office Lead
- Opened at the source: tangles 1, 2, 3, 4, the first half of 9 and 10, and the conflict between land-keep-1 and crash-rebuild-1 (`Terrain/TerrainOne.cs`). All as written.
- **I would not give the office Coder Swarm or the sheet reader for good.** The office account is free this holiday only; from about 7 January company work goes first, so an owner there would often be asleep. Better: the office does contracts 1 and 3 now, then Swarm goes to Coder 4 (wrote most of it) and the sheet reader to a home coder.
- `office/enemy-ground-1` also changes `SwarmRig.cs`, the same file as water-1b. Whichever lands second must resolve it.
