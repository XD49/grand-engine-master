# AUDIT-STATICS-1, appendix: every static found

Source: survival/siege-join 219e5ff20, paths under `GrandEngine/Assets/_Survival/`. Editor and Tests folders are left out.

One row is one declaration, so one row can hold several fields. Constant tables made only of values (colours, strings, shader ids) are not listed.

| Verdict | Rows | Meaning |
|---|---|---|
| FIX | 14 | goes wrong on a second Play; see the finding in the main report |
| gate-only, no reset | 41 | only an aborted gate, a probe or an A/B switch can leave it wrong |
| reset on raid branch only | 31 | fixed on 305a41f00, not on siege-join or the climb branch |
| has a reset | 12 | reset at SubsystemRegistration |
| cleared by its owner | 42 | cleared or rewritten by the object that sets it |
| harmless | 116 | cache, buffer, counter, constant, or a switch nothing writes |

| File:line | Field | Verdict | Note |
|---|---|---|---|
| Core/ViewOptions.cs:7 | FogEndM, FogStartM | FIX | F4 |
| Core/ViewOptions.cs:8 | FlakeMul | FIX | F4 |
| Core/ViewOptions.cs:14 | HelpShown | FIX | F4 |
| CrashWatch/CrashWatchRig.cs:24 | hooked | FIX | F10 |
| Fire/WoodFire.cs:266 | NameHook | FIX | F2 |
| FireScene/FakeBounce.cs:22 | GroundY | FIX | F1 |
| Haul/TrunkRig.cs:218 | SaidAllN | FIX | F5 |
| Haul/TrunkRig.cs:218 | SaidAll | FIX | F5 |
| Hold/HoldPiece.cs:36 | Words | FIX | F9 |
| Items/ItemsRig.cs:73 | hooked | FIX | F10 |
| Loop/LoopCraft.cs:214 | ExtraStrikes | FIX | F6 |
| Loop/LoopInventory.cs:76 | WoodRules | FIX | F9 |
| Snow/GateRun.cs:11 | Dt | FIX | F7 (set on purpose before Play) |
| Weather/Look/SnowIntensity.cs:28 | YieldShare | FIX | F3 |
| Camp/DayFog.cs:22 | ForceDrift, ForceLift | gate-only, no reset | fog held at one value; LoopGate.cs:164-180 |
| Core/CursorGate.cs:9 | Driven | gate-only, no reset | F8 |
| Core/GroundChunks.cs:522 | OldDrawing | gate-only, no reset | old drawing look; SmoothTools.cs:99-104, SnowEdgeProbe.cs:33-110 |
| Core/GroundChunks.cs:527 | OldEdge | gate-only, no reset | old drawing look; SmoothTools.cs:99-104, SnowEdgeProbe.cs:33-110 |
| Core/GroundChunks.cs:528 | EdgeWide | gate-only, no reset | old drawing look; SmoothTools.cs:99-104, SnowEdgeProbe.cs:33-110 |
| Core/GroundChunks.cs:528 | EdgeBlend | gate-only, no reset | old drawing look; SmoothTools.cs:99-104, SnowEdgeProbe.cs:33-110 |
| CrashWatch/CrashWatchRig.cs:20 | ForceOn | gate-only, no reset | probe switches; CwProbe.cs:44 clears them at a normal end |
| CrashWatch/CrashWatchRig.cs:21 | ProbeClearAir | gate-only, no reset | probe switches; CwProbe.cs:44 clears them at a normal end |
| CrashWatch/CrashWatchRig.cs:22 | ShowOverride | gate-only, no reset | probe switches; CwProbe.cs:44 clears them at a normal end |
| CrashWatch/CrashWatchRig.cs:482 | HideBeam, HideGlow, HideBody | gate-only, no reset | probe switches; CwProbe.cs:44 clears them at a normal end |
| Fire/WoodFire.cs:182 | TraceT0 | gate-only, no reset | debug trace: log spam and a small leak |
| Fire/WoodFire.cs:182 | Traces | gate-only, no reset | debug trace: log spam and a small leak |
| Fire/WoodFire.cs:183 | traceWhy | gate-only, no reset | debug trace: log spam and a small leak |
| Fire/WoodFire.cs:184 | traceWas | gate-only, no reset | debug trace: log spam and a small leak |
| FireScene/FirePieces.cs:47 | Bark, StickGlow | gate-only, no reset | A/B look number |
| FireScene/FireView.cs:28 | SteepFace | gate-only, no reset | A/B look switch |
| FireScene/FireView.cs:29 | TightGlow | gate-only, no reset | A/B look switch |
| FireScene/FireView.cs:30 | BodyShader | gate-only, no reset | A/B look switch |
| FireScene/FireView.cs:31 | OneBody | gate-only, no reset | A/B look switch |
| FireScene/FireView.cs:31 | BodyTongues | gate-only, no reset | A/B look switch |
| FireScene/FireView.cs:40 | Crown | gate-only, no reset | A/B look switch |
| FireScene/FireView.cs:43 | FullNear, LightNear | gate-only, no reset | FireCrowdMenu.cs:10-14, a menu choice |
| FireScene/WoodBodies.cs:43 | TouchM, MovedM | gate-only, no reset | tuning number |
| FireScene/WoodBodies.cs:43 | ByEnds | gate-only, no reset | tuning number |
| FireScene/WoodBodies.cs:55 | SceneMaker | gate-only, no reset | tests only |
| FireScene/WoodBodies.cs:64 | SolverIters | gate-only, no reset | tuning number |
| FireScene/WoodBodies.cs:73 | BedM | gate-only, no reset | tuning number |
| Hold/HoldRig.cs:35 | CamClipOn | gate-only, no reset | A/B switch; HoldTools.cs:39 sets SpinRestOn before Play |
| Hold/HoldRig.cs:722 | SpinRestOn | gate-only, no reset | A/B switch; HoldTools.cs:39 sets SpinRestOn before Play |
| Loop/Grid/GridBuild.cs:61 | GateTurn | gate-only, no reset | one stray turn |
| Loop/Grid/GridBuild.cs:78 | GateB, GateLeft, GateRight | gate-only, no reset | one stray press |
| Loop/GunPlay/LoopGun.cs:130 | GateTrigger, GateAim, GateReload | gate-only, no reset | gate buttons; GateAim holds the aim |
| Loop/LoopInventory.cs:74 | FClaimed | gate-only, no reset | F gathers nothing; GunPlayTools.cs:74-75 |
| Loop/LoopInventory.cs:292 | OldBarSpawn | gate-only, no reset | old drop position |
| Loop/LoopInventory.cs:447 | StillMode | gate-only, no reset | HUD drawn for a still camera |
| Loop/LoopInventory.cs:447 | StillCam | gate-only, no reset | HUD drawn for a still camera |
| Terrain/ValleyMap.cs:255 | SpruceIslands | gate-only, no reset | map A/B switch; Biome1Tools.cs |
| Terrain/ValleyMapNet.cs:933 | NoHangCut | gate-only, no reset | map A/B switch; Biome1Tools.cs |
| Terrain/ValleyMapNet.cs:935 | NoCrossCut | gate-only, no reset | map A/B switch; Biome1Tools.cs |
| Terrain/ValleyNet.cs:112 | Probe | gate-only, no reset | probe hook |
| Weather/Look/SnowIntensity.cs:24 | ForceFallCmH | gate-only, no reset | snowfall held; Night1Ladder.cs:118,177 |
| Core/IBreakCell.cs:21 | all | reset on raid branch only | reset exists on 305a41f00 only |
| Core/IBreakCell.cs:23 | Version | reset on raid branch only | reset exists on 305a41f00 only |
| Core/IBreakCell.cs:31 | stacks | reset on raid branch only | reset exists on 305a41f00 only |
| Loop/GunPlay/LoopGun.cs:105 | GateHold | reset on raid branch only | gate switch; reset on 305a41f00 only |
| Loop/GunPlay/LoopGun.cs:109 | RifleOnly | reset on raid branch only | reset on 305a41f00 only |
| Loop/GunPlay/LoopGun.cs:111 | HeavyShot | reset on raid branch only | reset on 305a41f00 only |
| Swarm/FirstRaid.cs:15 | I | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmBreaker.cs:34 | BreakerStunS | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmBreaker.cs:58 | HuntsHim | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmBreaker.cs:59 | Deferred | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmBreaker.cs:61 | All | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmBreaker.cs:63 | Died | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmBreaker.cs:350 | Heard | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmLife.cs:129 | Players | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmLife.cs:137 | I | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmLife.cs:394 | dark | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmRig.cs:67 | I | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmRig.cs:311 | RelaxPasses | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmRig.cs:622 | GateOldMove | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmRig.cs:637 | PileWhy | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmRig.cs:638 | PressN | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmRig.cs:639 | PressSaid | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:74 | All | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:75 | claimant | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:75 | baseBlocked | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:75 | blockRig | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:280 | WaveHorn | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:280 | cueUntil | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:337 | GateTake | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:373 | BoomAlt | reset on raid branch only | reset exists on 305a41f00 only |
| Swarm/SwarmSleeper.cs:376 | GateBlastOff | reset on raid branch only | reset exists on 305a41f00 only |
| Anim/Mix/FreeClimb/FreeClimber.cs:272 | Trace | has a reset | reset :274 |
| Anim/Mix/FreeClimb/FreeClimberFeet.cs:25 | FeetHold | has a reset | reset FreeClimber.cs:274 |
| Core/SizeLook.cs:11 | Wood, Tall, Rock | has a reset | reset :14 |
| Core/WalkerEnv.cs:36 | sources | has a reset | reset :46 |
| Core/WalkerEnv.cs:37 | walkers | has a reset | reset :46 |
| CrashWatch/CrashWatchRig.cs:23 | I | has a reset | reset :25 |
| Move/MoveAct.cs:37 | All | has a reset | reset :43 |
| Move/MoveAct.cs:40 | KnockedUntil | has a reset | reset :43 |
| Move/MoveAct.cs:95 | puff | has a reset | reset :43 |
| Move/MoveAct.cs:276 | Puffs | has a reset | reset :43 |
| Move/MoveAct.cs:277 | Heard | has a reset | reset :43 |
| Playground/PlaygroundFeelTune.cs:27 | TestPath | has a reset | reset :29 |
| Camp/FrozenDead.cs:39 | I | cleared by its owner | cleared :57 |
| Camp/FrozenDead.cs:40 | ClothesOn | cleared by its owner | cleared :57 |
| Camp/PlayLog.cs:148 | live | cleared by its owner | rewritten :35; fake-null checked :149 |
| Camp/WindShelter.cs:38 | BodyShelter, Quiet | cleared by its owner | cleared :47 |
| Camp/WindShelter.cs:39 | I | cleared by its owner | cleared :47 |
| Core/ViewOptions.cs:10 | FarClipMinM | cleared by its owner | zeroed at TerrainOne.cs:301 |
| Core/ViewOptions.cs:12 | DebugKeysNeedAlt | cleared by its owner | rewritten each frame, OneRig.cs:169 |
| CrashWatch/CrashWatchRig.cs:32 | PlayOn | cleared by its owner | editor sets it before Play and clears it, CwTools.cs:46 |
| FireScene/FireRig.cs:705 | ItemsCost | cleared by its owner | cleared ItemsRig.cs:259-267 |
| FireScene/FireRig.cs:705 | ItemsTake | cleared by its owner | cleared ItemsRig.cs:259-267 |
| FireScene/FireView.cs:25 | Eye | cleared by its owner | set by FireRig; falls back to Camera.main |
| FireScene/FireView.cs:46 | shows | cleared by its owner | dead views pruned :53 |
| FireScene/FireView.cs:46 | rankEye | cleared by its owner | dead views pruned :53 |
| FireScene/FireView.cs:46 | all | cleared by its owner | dead views pruned :53 |
| FireScene/LookTest.cs:22 | StreakHush | cleared by its owner | zero at WindShelter.cs:47 |
| FireScene/LookTest.cs:110 | I | cleared by its owner | cleared :163 |
| FireScene/LookTest.cs:112 | HandLamp | cleared by its owner | cleared ColdMannequin.cs:45 |
| FireScene/LookTest.cs:143 | BlizzardShare | cleared by its owner | cleared :163 |
| FireScene/Night/NightScene.cs:191 | ColdShiftC | cleared by its owner | zero at FrozenDead.cs:57 |
| FireScene/Structures/BuildRig.cs:29 | All | cleared by its owner | each removes itself, :43 |
| FireScene/Tools/ToolBar.cs:19 | I | cleared by its owner | cleared :46 |
| FireScene/WoodAxe.cs:39 | Guides | cleared by its owner | LoopCraft.cs:29, LoopHaul.cs:38 |
| FireScene/WoodAxe.cs:40 | SplitHook | cleared by its owner | null at LoopWood.cs:45 |
| FireScene/WoodFireRig.cs:209 | RadiusHook | cleared by its owner | null at LoopWood.cs:45 |
| Haul/TrunkRig.cs:31 | All | cleared by its owner | each removes itself, :34 |
| Haul/TrunkRig.cs:32 | Aimed | cleared by its owner | null at FireRig.cs:75 |
| Haul/TrunkRig.cs:42 | DebugKey | cleared by its owner | set each Play, :46 |
| Loop/GunPlay/GunDummy.cs:14 | All | cleared by its owner | each dummy removes itself, :50 |
| Loop/GunPlay/GunDummy.cs:22 | PlayerAt | cleared by its owner | null at LoopGun.cs:243 |
| Loop/GunPlay/LoopGun.cs:83 | TriggerTaken | cleared by its owner | null at LoopGun.cs:243 |
| Loop/LoopCraft.cs:217 | BenchHook | cleared by its owner | null at FrozenDead.cs:57-58 |
| Loop/LoopCraft.cs:217 | BenchLine | cleared by its owner | null at FrozenDead.cs:57-58 |
| Loop/LoopFeedback.cs:29 | Played | cleared by its owner | LoopSfx.cs:35 and PlayLog.cs:47 unsubscribe |
| Loop/LoopInventory.cs:75 | DigitsTaken | cleared by its owner | false at LoopGun.cs:243 |
| Loop/LoopRig.cs:281 | MouseHint | cleared by its owner | null at LoopGun.cs:243 |
| Loop/LoopRig.cs:282 | HandsTaken | cleared by its owner | null at LoopGun.cs:243 |
| One/OneRig.cs:36 | PKeyTaken | cleared by its owner | cleared PlayLog.cs:47 |
| Snow/SnowRig.cs:464 | ShelterWord | cleared by its owner | cleared WindShelter.cs:47 |
| Snow/SnowRig.cs:465 | ClothesC | cleared by its owner | zero at FrozenDead.cs:57 |
| Terrain/TerrainOne.cs:363 | DebugHud | cleared by its owner | restored PlayLog.cs:47 |
| Weather/Look/SnowIntensity.cs:26 | YieldToLookTest | cleared by its owner | false at LookTest.cs:163 |
| Weather/Look/SnowIntensity.cs:29 | LampBeam | cleared by its owner | rewritten each frame, ToolBar.cs:125 |
| Anim/Mix/FreeClimb/FreeClimber.cs:416 | cols | harmless | work buffer |
| Anim/Mix/FreeClimb/FreeClimberMore.cs:503 | seeHits | harmless | work buffer |
| Anim/Mix/FreeClimb/FreeClimberMore.cs:503 | seeCols | harmless | work buffer |
| Anim/Mix/LedgeFind.cs:34 | buf | harmless | work buffer |
| Anim/Mix/LedgeFind.cs:120 | cols | harmless | work buffer |
| Anim/Mix/MixBody.cs:67 | hits | harmless | work buffer |
| Anim/Mix/MixClimberWorld.cs:23 | cols | harmless | work buffer |
| Anim/Mix/MixPlayTune.cs:154 | rich | harmless | asset or material cache, rebuilt when missing |
| Anim/TorsoShape.cs:21 | Torso | harmless | constant table or cache |
| Camp/Expedition.cs:463 | TestHand | harmless | nothing writes it |
| Camp/LoopSfx.cs:20 | map | harmless | constant table or cache |
| Camp/LoopSfx.cs:34 | Voiced | harmless | counter |
| Core/BodyHold.cs:10 | marks | harmless | keys are old walkers; small leak |
| Core/DriftRules.cs:14 | Default, carryPerMs3, shelterReach, shelterFullDeg | harmless | constant table or cache |
| Core/FollowCamera.cs:72 | castHits | harmless | work buffer |
| Core/FollowCamera.cs:113 | FromDeg, FullDeg, Travel, SmoothS, Right | harmless | nothing writes it |
| Core/FollowCameraClip.cs:64 | FadeShader | harmless | asset or material cache, rebuilt when missing |
| Core/FollowCameraClip.cs:117 | overlap | harmless | work buffer |
| Core/FollowCameraClip.cs:291 | rs | harmless | work buffer |
| Core/GroundChunks.cs:376 | pRing, pRecheck, pFlush, pB | harmless | profiler marker |
| Core/Sfx.cs:12 | Master | harmless | Root() rebuilds, :27-28; a missing clip is remembered until a compile |
| Core/Sfx.cs:13 | clips | harmless | Root() rebuilds, :27-28; a missing clip is remembered until a compile |
| Core/Sfx.cs:14 | loops | harmless | Root() rebuilds, :27-28; a missing clip is remembered until a compile |
| Core/Sfx.cs:15 | next | harmless | Root() rebuilds, :27-28; a missing clip is remembered until a compile |
| Core/Sfx.cs:15 | root | harmless | Root() rebuilds, :27-28; a missing clip is remembered until a compile |
| Core/Sfx.cs:15 | pool | harmless | Root() rebuilds, :27-28; a missing clip is remembered until a compile |
| Core/SnowPrints.cs:420 | pLate, pHeights, pVerts, pU | harmless | profiler marker |
| Core/WalkerEnv.cs:49 | sw | harmless | timing read-out |
| Core/WalkerEnv.cs:51 | LastFeedMs, WorstFeedMs | harmless | timing read-out |
| CrashWatch/CrashWatchRig.cs:72 | fallTopF | harmless | reflection |
| Dig/DigRig.cs:202 | hits | harmless | work buffer |
| Dig2/Dig2Rig.cs:340 | hits | harmless | work buffer |
| Dig2/Dig2Rules.cs:44 | near, near2 | harmless | work buffer |
| Dig2/Dig2Rules.cs:105 | sr, sw, sh, sa, sm, sl | harmless | work buffer |
| Dig2/Dig2Rules.cs:106 | idx | harmless | work buffer |
| Dig2/Dig2Rules.cs:107 | so | harmless | work buffer |
| Dig2/Dig2Rules.cs:107 | sk | harmless | work buffer |
| Fire/WoodFire.cs:248 | Kinds | harmless | constant table |
| FireScene/ArmfulSettings.cs:22 | live | harmless | asset or material cache, rebuilt when missing |
| FireScene/FirePieces.cs:58 | cracks | harmless | asset or material cache, rebuilt when missing |
| FireScene/FirePieces.cs:61 | charUp | harmless | asset or material cache, rebuilt when missing |
| FireScene/FireView.cs:47 | byNear | harmless | constant table or cache |
| FireScene/FireView.cs:68 | puff, flameTex, coalTex, noiseTex | harmless | asset or material cache, rebuilt when missing |
| FireScene/FireView.cs:68 | flameMat, glowMat, bodyMat, woodFlameMat | harmless | asset or material cache, rebuilt when missing |
| FireScene/FireView.cs:234 | smokeTex | harmless | asset or material cache, rebuilt when missing |
| FireScene/FireView.cs:565 | puffAlpha, new | harmless | constant table or cache |
| FireScene/LookTest.cs:482 | mpb | harmless | asset or material cache, rebuilt when missing |
| FireScene/QuenchView.cs:18 | hissClip | harmless | asset or material cache, rebuilt when missing |
| FireScene/QuenchView.cs:18 | puffMat | harmless | asset or material cache, rebuilt when missing |
| FireScene/Tools/ToolBarSettings.cs:9 | live | harmless | asset or material cache, rebuilt when missing |
| FireScene/WoodBodies.cs:65 | made_n | harmless | counter |
| FireScene/WoodBodies.cs:121 | prism | harmless | asset or material cache, rebuilt when missing |
| Hold/HoldPiece.cs:70 | wood | harmless | asset or material cache, rebuilt when missing |
| Hold/HoldPiece.cs:87 | heldWood | harmless | asset or material cache, rebuilt when missing |
| Hold/HoldPiece.cs:131 | mpb | harmless | asset or material cache, rebuilt when missing |
| Items/ItemShapes.cs:27 | sphere, cylinder, cube | harmless | asset or material cache, rebuilt when missing |
| Items/ItemShapes.cs:27 | mats | harmless | asset or material cache, rebuilt when missing |
| Items/ItemShapes.cs:84 | later | harmless | work buffer |
| Items/ItemsRig.cs:29 | Off | harmless | nothing writes it |
| Items/ItemsRig.cs:215 | HideInRocks | harmless | nothing writes it |
| Items/LandFacts.cs:99 | SegByK | harmless | constant table or cache |
| Loop/BuildPlay/BuildPlayRules.cs:160 | rich | harmless | asset or material cache, rebuilt when missing |
| Loop/Grid/GridBuild.cs:328 | Steps6 | harmless | constant table or cache |
| Loop/Grid/GridFloor.cs:39 | seam | harmless | asset or material cache, rebuilt when missing |
| Loop/Grid/GridWall.cs:120 | stairModel | harmless | remembers a missing stair model until a compile |
| Loop/Grid/GridWall.cs:120 | stairLooked | harmless | remembers a missing stair model until a compile |
| Loop/Grid/GridWall.cs:120 | wedge | harmless | remembers a missing stair model until a compile |
| Loop/GunPlay/GunDummy.cs:15 | Kills, HitsTaken, WeakHits | harmless | counters; gates read differences |
| Loop/GunPlay/GunDummy.cs:15 | LastDmg | harmless | counters; gates read differences |
| Loop/GunPlay/GunDummy.cs:64 | GnawDps, Gnaws | harmless | counters; gates read differences |
| Loop/GunPlay/LoopGun.cs:147 | buf | harmless | query buffer |
| Loop/GunPlay/LoopGun.cs:147 | overlap | harmless | query buffer |
| Loop/GunPlay/LoopGun.cs:674 | I | harmless | stateless comparer |
| Loop/GunPlay/LoopGun.cs:997 | has | harmless | remembers a missing clip until a compile |
| Loop/LoopCraft.cs:151 | fSwingT, fSwingTool | harmless | reflection |
| Loop/LoopCraft.cs:151 | mTiming | harmless | reflection |
| Loop/LoopFeedback.cs:30 | Counts | harmless | counter |
| Loop/LoopFeedback.cs:31 | VoicedFrame | harmless | counter |
| Loop/LoopGrip.cs:66 | fPick | harmless | reflection |
| Loop/LoopGrip.cs:267 | sizeLook | harmless | reflection |
| Loop/LoopGrip.cs:267 | sizeLookTried | harmless | reflection |
| Loop/LoopInventory.cs:332 | MatchSfx | harmless | counter |
| Loop/LoopInventory.cs:517 | onTop | harmless | asset or material cache, rebuilt when missing |
| Loop/LoopRig.cs:137 | helpField, S | harmless | reflection |
| Loop/LoopRig.cs:155 | fireNearAim, Sys | harmless | reflection |
| Loop/LoopSwing.cs:33 | fT, fTool | harmless | reflection |
| Loop/LoopSwing.cs:33 | mTiming | harmless | reflection |
| Move/MoveCourse.cs:21 | Lanes, U | harmless | constant table or cache |
| Move/MoveCourse.cs:30 | Ramps, new | harmless | constant table or cache |
| Move/MoveRig.cs:135 | pLate | harmless | profiler marker |
| Move/WalkPlay/WalkPlayFeel.cs:57 | has | harmless | constant table or cache |
| Move/WalkPlay/WalkPlayTune.cs:116 | rich | harmless | asset or material cache, rebuilt when missing |
| Playground/PlaygroundFreeClimb.cs:15 | Faces, Deg, X, W | harmless | constant table or cache |
| Playground/PlaygroundYard.cs:21 | Blocks | harmless | rebuilt with the yard, :39 |
| Playground/PlaygroundYard.cs:21 | Shapes | harmless | rebuilt with the yard, :39 |
| Playground/PlaygroundYard.cs:21 | Missing | harmless | rebuilt with the yard, :39 |
| Playground/PlaygroundYard.cs:28 | GapAtX | harmless | rebuilt with the yard, :39 |
| Playground/PlaygroundYard.cs:28 | GapGroundY | harmless | rebuilt with the yard, :39 |
| Playground/PlaygroundYard.cs:107 | CrashBounds | harmless | rebuilt with the yard, :39 |
| Snow/SnowRig.cs:411 | pLate | harmless | profiler marker |
| Swarm/SwarmBreaker.cs:237 | near | harmless | query buffer |
| Terrain/FarLand.cs:109 | FarSnow | harmless | nothing in runtime writes it |
| Terrain/FarLand.cs:195 | pLate | harmless | profiler marker |
| Terrain/Skirts.cs:26 | pLate | harmless | profiler marker |
| Terrain/TerrainGen.cs:160 | wbuf | harmless | work buffer |
| Terrain/ValleyMapNet.cs:749 | jWin | harmless | work buffer |
| Terrain/ValleyMapNet.cs:822 | ShoreBefore | harmless | command-line flag |
| Terrain/WaterSurfaces.cs:18 | RiverStrip | harmless | command-line flag |
| Terrain/WaterSurfaces.cs:19 | LastRiverSmallPools | harmless | read-out |
| Terrain/WaterSurfaces.cs:20 | LastRiverShoreSlivers | harmless | read-out |
| Terrain/WaterSurfaces.cs:20 | LastRiverShoreSliverDeep | harmless | read-out |
| Terrain/WaterSurfaces.cs:21 | LastRiverHoles | harmless | read-out |
| Terrain/WaterSurfaces.cs:21 | LastRiverFloating | harmless | read-out |
| Terrain/WaterSurfaces.cs:22 | LastRiverCells | harmless | read-out |
| Terrain/WaterSurfaces.cs:22 | LastRiverMs | harmless | read-out |
| Weather/WeatherSim.cs:132 | Live | harmless | nothing writes it |
