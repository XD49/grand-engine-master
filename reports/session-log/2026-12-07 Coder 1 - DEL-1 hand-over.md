# DEL-1 hand-over (Coder 1, Mon 7 Dec)

Branch `coder1/m1v2-del1`, from main 0f1cf716. Job: "Deleting the old code" → DEL-1 in `reports/Lead - M1 v2 jobs.md`, with the Lead's scope call A (cut only the bot's calls into what is deleted; keep the rev sim and meltdown; anything tangled into the rev sim stays and is listed as a question).

## Lead review fixes (second push)

- **Tests restored** (9, in `Editor/Tests/SmelterTests.cs`, same GUID as main): live code with the Engine only as a fixture: `PackCap_MixedTake`, `Put_NeedsReach`, `CraftClip_Command`; the rev sim driven directly (`Run` ticks `EngineCore.I.SimTick(Sim.Dt)` instead of `Sim.Step`): `Ladder_PctAndTimer`, `Melt_LosesLoad_CoolsRevs_StageRunsOn`, `Stress_PerfectFree_WallCosts_Bleeds`, `PastWall_CountResets_AtTheWall`, `PastWall_TimerCap_HardMelt`; and `SiphonOre_TakesOnlyHopperOre_NoDebt` (its `Owed` line dropped: the debt is gone). All pass.
- **M2 gap**: none of the named tests needed the deleted loop. Still removed (they test trays, take-back, crank, tutorial, cold timer / warm-ring feed, the old stage feed): `TakeBack_NoFarm`, `TakeBack_DebtRunsOut`, `Tutorial_HandInAfterTakeBack`, `Hud_RingStates`, `ColdTimer_ClingDrainsFaster`, `Cold_HurtsOutsideTheRing`, `WarmRing_*` (5), `Hud_AtLeverOnly`, `Cycle_Ship_Refuse_Smelt_Cold_Crank`, `M1_11_TutorialStart`, `Stage_EndsOnTheShip_PastQuota_WhileRunning`.
- **How M2 re-attaches the rev sim**: put `EngineCore.I?.SimTick(Dt)` back at the top of `Sim.Step` and make `CmdEngine.ApplyEngine` call `ApplyRev(c, e)` again (one line each).
- **Rhythm hand mining restored**: `readyAt` / `noRoll` / `RhythmStrike(Deposit)` in Engineer.cs and the 6 knob rows (`mine_rhythm`, `mine_sweet_s`, `mine_twin_odds`, `mine_surge_odds`, `mine_surge_n`, `mine_offbeat_s`) are byte-for-byte main. It is dormant: its only caller was the old-vein `dep` block in `Act()` (`Deposit.Nearest` + `Tutorial.CanMine`), which I did NOT bring back. To use it on the patches, `RhythmStrike` needs a tile + ore type in place of the `Deposit` (it reads `dep.transform.position` and `dep.type` for the surge column only).
- **Player text**: `HudV1.ColdPrompt` is now empty (and `Hud` skips an empty prompt), HudBurn's "ore in the trays / coal" part cut, Hud's "No ore in the hopper" line is empty, the 3 `Engine capacity I-III` nodes removed from `Tech.Builtin` (techs.csv never listed them, so the window never showed them; the dangling `capacity2` reqs on `sockets2` / `tolerance1` are dropped by `Pacing.LoadTechs`).
- **Leftovers**: Builder passes `null` to `Check` (no `dep` local); EngineCore's `owed` / `owedT` / `OwedTick` / `Owed()` / `LastFree` gone (nothing writes a debt any more); `Cmds.Remove` clears `deposit.drill` for the old `Drill` again (as on main).

## Checks

- Compile: clean (no errors).
- EditMode (after the review fixes): **202 total / 201 pass / 0 fail / 1 skip**. First push: 193 / 192 / 0 / 1 (the known `PlayerText_HasNoCasinoWords` skip). Before: 223 / 222 / 1. **21 tests removed** in the end (30 at first, 9 restored):
  - `SmelterTests.cs`, whole file (24): the old smelting loop (trays, take-back, crank, stages, cold, freeze, tutorial steps, old veins). Sim.Step no longer ticks the loop, so none of them can run.
  - `OrePatchTests`: 3 knob/crossing tests (`EngineLoopOn_KeepsTheOldSpots_EvenWithPatchesOn`, `NoCrossing_WhilePatchesAreOn`, `KnobAt0_KeepsTheOldSpots`).
  - `RuleTests`: 1 (`IntegrityZero_StopsDrillAndBelt_MendRunsThemAgain`, the old dark rule).
  - `StoneSmelterTests`: 5 knob tests became 3 knob-free tests (net 2 fewer): smelter unlocked and runs with no Engine tie, integrity 0 is not dark, the engine takes no ore and refuses ignite.
- Changed, not removed: `HeatTests.KnobZero_KeepsTheOldRules` (the smelter half cut), `OrePatchTests.DrillRecipe_EatsAStoneSmelter` (no knob 0 half), `ReplayTests` (the engine feed + ignite are now expected to be refused, the same way on the replay; "engine Idle" instead of "engine Burning"), `FreshStatics`/`ScaleTests` (knob sets gone).
- Play-mode smoke check, sound muted: the sim ticks, 4 ore patches, a belt and a stone smelter place, a Put into the engine and an Ignite are refused ("the Engine does not smelt"), console 0 errors / 0 warnings.

## Lines

`git diff --shortstat fc7cc5db -- GrandEngine` after the review fixes: 49 files changed, 96 insertions, 2588 deletions (first push: 87 / 2603). The table below is the first push.

| File | removed | added |
|---|---|---|
| Editor/Tests/SmelterTests.cs (+ .meta) | 658 | 0 |
| Scripts/Layout.cs | 479 | 2 |
| Scripts/Tutorial.cs (now a stub) | 386 | 6 |
| Scripts/Engineer.cs | 129 | 5 |
| Scripts/Machines2.cs (Crossing) | 93 | 0 |
| Scripts/HopperDrop.cs (+ .meta) | 86 | 0 |
| Scripts/HudV1.cs | 80 | 1 |
| Scripts/EngineSmelter.cs | 69 | 1 |
| Resources/Data/knobs.csv | 64 | 0 |
| Scripts/Bootstrap.cs | 60 | 2 |
| Scripts/EngineCore.cs | 53 | 3 |
| Editor/Tests/OrePatchTests.cs | 47 | 1 |
| Editor/Tests/StoneSmelterTests.cs | 45 | 7 |
| Scripts/CmdItems.cs | 40 | 6 |
| Scripts/Builder.cs | 34 | 5 |
| Scripts/HudBuilding.cs | 33 | 0 |
| Resources/Data/tutorial.csv + hints.csv (+ .meta) | 41 | 0 |
| Editor/Tests/RuleTests.cs | 26 | 0 |
| Scripts/HudWindows.cs | 24 | 6 |
| Scripts/HudBurn.cs | 24 | 1 |
| Scripts/Cmd.cs | 18 | 6 |
| Scripts/Belts.cs (CrossingView) | 18 | 0 |
| Scripts/BotPlayer.cs | 12 | 2 |
| Power, Gasket, HudAlt, Progress, Shift, OrePatches, HeatTests, CmdEngine, FreshStatics, Hud, ReplayTests, Heat, Grid, EngineDock, Pack, Sim, ScaleTests, Ruin, Deposit, BurnerDrill | 10 or fewer each | |

## What went

- **Trays / feeding**: `EngineCore.CanTake/HandAccepts/Take/TakeBack/HandFeed`, `CoalLimit` + `ResetSettings` (and the engine branch of `ApplySetLimit`), `EngineDock.CanTake` → false, `HopperDrop.cs`, `Cmds.TakeBack`, the trays UI (engine window tray row + coal limit row, HudV1 engine corner + trays plate, HudAlt fuel/ore tray labels, shift-click into the trays, `Pack.TrayVerbs`, `Progress.TrayPutSent`), Engineer feed/trayTap ("Open the trays" E key) code and hints.
- **Crank**: `CrankTap`, `CrankTick`, `JumpCrank`, `Chuffed`, `Cmds.Crank` and its case, HudBurn `CrankBar` and the crank text. `CmdKind.Crank` stays as a name only (comment says why: later kinds keep their numbers).
- **Knob engine_smelter_on**: gone with every branch. Sim.Step no longer calls `EngineCore.SimTick`; `ApplyEngine` refuses every engine command ("the Engine does not smelt"); the old switch is kept, uncalled, as `ApplyRev` (revving code).
- **Knob ore_patches_on**: gone with every branch (Builder, Engineer, Bootstrap, Hud, HudWindows, Progress drill recipe, Layout.MapHalf).
- **Old single ore spots**: Bootstrap's old vein branches + `PlaceAt`/`PlaceVein`; Layout's vein generator (`PlaceVeins`, Three Rings, scatter, clusters, frozen slots, `Patches`, `MakePatchLooks`, `SouthTrayTiles`, `StarterRun`, `Blocked`); Builder's old vein-drill rule; Deposit freeze (`Frozen` → false).
- **Old warm-ring rules**: `Power.Dark`, the old ring branches of `Power.At` (now `Heat.On ? Heat.At(b) : 1f`), `Builder.TooCold`, `Gasket.BuildSays`, `Layout.ZoneSays`, `Shift.EngineDark` body.
- **Old tutorial**: `Tutorial.cs` is a 12-line stub (`Active => false`, `Line`, `HintNow`, `Off()`), kept only because Coder 2's FightGym (and GymScene, the old bot) call it. tutorial.csv and hints.csv removed.
- **Belt crossing**: `Crossing` class, `CrossingView`, its item drawing, Grid/Power/Ruin references, `Builder.CanCross`.
- **Knob rows**: 64 rows that nothing reads any more (list in the commit; `smelt_wall_stress_1..4` kept: the rev sim reads them by a built name).

## Bot methods cut (BotPlayer.cs, smallest edit that compiles)

1. The integrity-0 `MendDark()` call (step 0c) in the main loop: `Power.Dark` is gone. `MendDark` itself stays, uncalled.
2. The lab placement's `Layout.ZoneSays` check (2 lines).
3. `WillTake(OreType)` → `false` (it asked `HandAccepts`): every feed plan now plans nothing.
4. The crank note: dropped the `spin {E.Crank.Spin}` part.

## Kept, as questions (for the Lead / M2)

1. **Rev sim and everything tangled into it**: `EngineCore.SimTick` (now not called), Ignite, ApplyShift, spool, ship ladder, stress, meltdown, smelting stages, COLD timer, quotas (`Shift.cs`), `ZeroNeed` / `NeedsCrank` (CanIgnite, Power, Players, HUD read them), `EngineSmelter` smelting, `ComboArm`/`Rack`/`FireArm`, `BarDrop`, the bar shelf and the engine window's shelf row. M2 decides.
2. **Coder 2's files read these, so they stay**: `Deposit` class (Fight, FightGym), the old `Drill` class (Raider), `Shift.I` / `Shift.EngineDark()` (Fight, StrikeCall; the method is now empty), `EngineCore.SiphonOre/SiphonOreLeft` (Raider), `Power.Radius/HalfWidth/HeatS` and the warm-ring sim behind them (Fight, Raider, the frost shader), `Tutorial` stub (FightGym), `Layout.OreOn` (Fight.EdgeFar).
3. `heat_amount_on 0` now means "every building runs at full" (no old ring rules to fall back to). Keep the knob?
4. `Layout.TraysOn` geometry, trays modules, LeverStand, EngineView, Rev* files: Engine body and view, kept.
5. `Builder.ColdSays/IsCold` still exist (rev/cold side, left for M2); the `ColdPrompt` text is now empty.
6. EngineSmelter's "feed ore into the trays" pause text is in code that no longer runs in M1 (SimTick not called); left.

## Every place still naming EngineCore (73 files, count per file)

Scripts: Power 35, EngineCore 19, Engineer 18, EngineView 18, Raider 16, PushDrill 16, BotPlayer 16, HudV1 14, Layout 13, Hud 10, FCamCut 10, IsoCamera 9, Fight 9, RelicBuild 8, HudBurn 8, EngineVoice 8, TuningPanel 7, RevScreen 7, Builder 7, StrikeCall 6, RevGauge 6, RevBench 5, Heat 4, GymScene 4, EngineDock 4, BarDrop 4, Warmth 3, Players 3, Machines2 3, Gasket 3, Swarm 2, RelicRig 2, LeverStand 2, HudFight 2, HudBuilding 2, HudAlt 2, FightGym 2, EngineSmelter 2, CmdEngine 2, Bootstrap 2, Surges 1, StressRun 1, StressMap 1, Shift 1, Sfx 1, Progress 1, OrePatches 1, Nest 1, MarkUp 1, LoudLog 1, HudWindows 1, HudTree 1, HordeStress 1, Grid 1, GameState 1, EngineHum 1, Director 1, Deposit 1, CmdItems 1, Belts 1.

Editor/Tests: KindlerTests 9, ReplayTests 8, SiphonLootTests 5, TurretTests 4, StoneSmelterTests 4, RuleTests 2, OrePatchTests 2, WarmthTests 1, SiphonPackTests 1, SiphonIdleTests 1, HeatTests 1, HeatSeekTests 1, HeatReviewTests 1.

Most are the Engine body (Half, R, SideOpen, I for position) and the rev view; DEL-2 and M2 take the rest.
