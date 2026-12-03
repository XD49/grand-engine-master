# Office Coder - rebuild state (2026-12-04, after Office briefs 7, 8 and 9)

## Office brief 9 hand-back (Fri 12-04)
| branch | sha | what |
|---|---|---|
| **coder1/sim-split** | **c420734** (code) | item 1 test hygiene, on top of 1a6a920 (brief 8 bot guard). This note is in the commit after it. |
| **coder1/third-person** (new, cut from c420734) | **30db3f1** | item 2 third person part 1: the ViewMode split |

### Item 1: the play-mode state leak (c420734)
- **Cause:** play mode here skips the domain reload (Enter Play Mode Options), so a bot run leaves the game's statics as the run ended.
  - The culprit was the omen. Bot run `06-08` drew "Sluggish Belts" (`Omens.BeltMult` 0.6), and `BeltTests.Inserter_PicksMidLine...` then lost an item (20 vs 19).
  - Reproduced by setting `Omens.BeltMult = 0.6` by hand.
  - The Tech speed multipliers (crude 0.5 after `Tech.Reset`) leak the same way, but alone they don't break a test.
- **Fix:** test-side, because the game resets these itself at game start (`Shift` → `Omens.Clear`, `Tech.Reset`). The tests assumed a fresh editor.
  - `Editor/Tests/FreshStatics.cs` sets `Tech.Belt/Inserter/Arm/DrillMult` and `Omens.Belt/Copper/AuriteMult` to 1 for each Belt, Sim and Sleep test, and puts the old values back after.
- **Check:** bot 20 x1, then tests in the same editor: 47 pass + 1 skip, twice. Also passes with the omen and crude speeds set by hand, and the values come back after.

### Item 2: third person part 1, the ViewMode split (30db3f1)
- `public enum ViewMode { Third, Build }` and `IsoCamera.Mode` (static, default `Build`), with `IsoCamera.Third`. The camera owns them.
- `Fight.On` now only means "gun out / strokes armed".
- **Part 1 changes nothing a player sees:**
  - The default view is Build (iso).
  - Fight sets `Mode` at all 4 places it sets `On`: game-start reset, fight key, raid swoop, `ToEngine`. Nothing else writes `Fight.On`.
- **Count:** 39 reads now, not the plan's 42 in 18 files (counted before the rebuild): 31 in 13 files plus 8 inside `Fight.cs`. Gleaner, Nest, Fronts and Gasket don't read `Fight.On` any more.
- **Checks (GE-third-office worktree, one editor):**
  - compile clean
  - tests 47 + 1 skip
  - bench identical: A 162 bars, B steady 3.237/s, C 331, D steady 3.235/s
  - tutorial PASS, with the same output as the merge-check run
  - bot 20 x2 (`06-36`, `06-40`): ships 12 / 13, flameouts 0, meltdowns 0, integrity 100, inside the new range
  - fight smoke `run.sh fight` (new, `tools/bot/fight.cs`): PASS. Fight key gives On + Third with blend 1; a raid with 40 shots and 16 hits; fight key back gives Build with blend 0; `ToEngine` gives Build.
  - Logs: `reports/playtest/office-brief9-third-person-part1-checks.txt`, plus the bot and tutorial logs (on coder1/third-person).
  - Run `06-40` built 4, not 5: the copper drill never came, because the run was copper-short. Known bot variance: 2 of the 42 earlier bot 20 runs did the same, including `23-07` on sim-split before this change.

**The Fight.On sort (every read)**
Rule: **camera** = only what's about the view itself (camera blend, mouse-look and cursor, body facing, placing buildings, iso hover info, burn camera). Everything else stays **fighting**. The HUD and key choices aren't mine (brief), so HUD declutter stays fighting and is listed as a part-2 question.

| file:line (on 30db3f1) | read | sort | now reads |
|---|---|---|---|
| Fight.cs:116 | `PlayerLook`: the body faces the aim yaw | camera | `IsoCamera.Third` |
| Fight.cs:189 | camera `Blend` toward third person | camera | `IsoCamera.Third` |
| Fight.cs:190 | `look`: mouse-look + cursor lock | camera | `IsoCamera.Third` |
| Fight.cs:191, 194, 209, 210 | aim, reload, fire (were `look`) | fighting | `armed = look && On` |
| Fight.cs:179, 187, 655 (`if (!On)`), 657 | the toggle, swoop, `ToEngine` guards | fighting | `On` (each write also sets `Mode`) |
| Builder.cs:57 | no building in fight mode | camera | `IsoCamera.Third` (build only in Build) |
| HudAlt.cs:93 | Alt overlay held | camera | `IsoCamera.Third` |
| HudAlt.cs:106 | Alt overlay drawn | camera | `IsoCamera.Third` |
| HudAlt.cs:76 | only warning icons in fight mode | fighting | `Fight.On`; **Q1** |
| IsoCamera.cs:115 | relic/burn view not in fight mode | camera | `IsoCamera.Third` |
| IsoCamera.cs:184 | `burnView` not in fight mode | camera | `IsoCamera.Third` |
| BotPlayer.cs:1003, 1004 | `EnterFight` / `LeaveFight` (tap the fight key) | fighting | `Fight.On` |
| Engineer.cs:134 | dash (Overdrive) in fight mode | fighting | `Fight.On` |
| Engineer.cs:149 | engine keys when not fighting (Q/E stroke clash) | fighting | `Fight.On` |
| Engineer.cs:173 (x2) | ignite from fight mode: `ToEngine`, rev lock | fighting | `Fight.On` |
| Engineer.cs:180 | combo arm on right-click (right = aim) | fighting | `Fight.On` |
| Engineer.cs:210 | no rev lock in fight mode | fighting | `Fight.On`; **Q2** |
| Engineer.cs:234 | body turns to aim while aiming/firing | fighting | `Fight.On` |
| HudFight.cs:96 | crosshair | fighting | `Fight.On` |
| HudFight.cs:126 | strike-call prompt | fighting | `Fight.On` |
| HudFight.cs:140 | health plate | fighting | `Fight.On` |
| HudFight.cs:157 | the mag | fighting | `Fight.On` |
| HudV1.cs:43 | hotbar hides | fighting | `Fight.On`; **Q1** |
| HudV1.cs:45, 46 | fight hint on entering | fighting | `Fight.On` |
| HudV1.cs:123 | objective line dims | fighting | `Fight.On`; **Q1** |
| HudV1.cs:198 | trays plate folds into the gauge | fighting | `Fight.On`; **Q1** |
| HudV1.cs:226 | carry plate gives way to the health plate | fighting | `Fight.On` |
| HudWindows.cs:283 | craft queue hides | fighting | `Fight.On`; **Q1** |
| MarkUp.cs:131 | telemetry field "fight" | fighting | `Fight.On` |
| RevGauge.cs:33 | rev gauge hidden in fight mode | fighting | `Fight.On`; **Q2** |
| SoundSet.cs:37, 50 | factory sound ducks in a fight | fighting | `Fight.On` |
| StrikeCall.cs:90 | strike call usable | fighting | `Fight.On` |
| Tutorial.cs:279 | raid step | fighting | `Fight.On` |

- `Fight.Aiming` (IsoCamera FOV and distance) is the gun, so it stays.
- `Fight.Yaw/Pitch/Blend` are camera state but still live in `Fight.cs`. Moving them into the camera is part 2 (Coder 2's file).

**Design questions for part 2 (not decided here, per the brief):**
- **Q1, HUD in third person without the gun:** these hide or dim today in "fight mode": hotbar (HudV1:43), objective line (:123), trays plate (:198), craft queue (HudWindows:283), and state icons down to warnings only (HudAlt:76).
  - With Third as the default, should that follow the view (Third) or the gun (`Fight.On`)? Left on the gun, so part 1 changes nothing. UI / home decide.
- **Q2, the burn from third person:** the rev lock (Engineer:210) and the rev gauge (RevGauge:33) switch off in fight mode.
  - Today ignite from fight mode leaves it (`ToEngine`), so they never meet. With Third as the default, part 2 must decide whether ignite also puts the view somewhere (the F rev view already glides).

**Coder 2 line list (`Fight.cs` only; Gleaner, Nest, Fronts and Gasket are untouched).** These are the lines on 30db3f1; every one is a mechanical swap:
- 116: `if (On)` → `if (IsoCamera.Third)` (PlayerLook)
- 160: `On = false;` + `IsoCamera.Mode = ViewMode.Build;` (the game-start reset)
- 179: `On = !On;` + `IsoCamera.Mode = On ? ViewMode.Third : ViewMode.Build;`
- 187: `On = true;` + `IsoCamera.Mode = ViewMode.Third;` (raid swoop)
- 189: `Blend` toward `IsoCamera.Third ? 1 : 0` (was `On`)
- 190: `bool look = IsoCamera.Third && ...` (was `On && ...`)
- 191: new `bool armed = look && On;`
- 194: `Aiming = armed && In.RightHeld;` (was `look &&`)
- 209: reload `if (armed && ...)` (was `look`)
- 210: fire `if (armed && ...)` (was `look`)
- 657: `ToEngine`: `On = false;` + `IsoCamera.Mode = ViewMode.Build;`

**What part 2 (home Coder 1) starts from:**
- Branch coder1/third-person at 30db3f1.
- `IsoCamera.Mode` is the one switch for the view. For the B switch, set `Mode` without touching `Fight.On`.
- For the Third default, set `ViewMode.Third` in Fight.cs:160 (the reset) and stop the fight key from also setting `Mode` (Fight.cs:179/187/657). Those 4 places are where the coupling lives.
- The camera already follows `Mode` (Blend, mouse-look, the burn camera), Builder only builds in Build, and the gun needs `Fight.On`. So Third without the gun means walking with mouse-look and no shooting.
- Answer Q1/Q2 first.
- Moving Yaw/Pitch/Blend into the camera, and the stroke-key rule, is Coder 2.
- `run.sh fight` will need updating once the fight key no longer switches the view.

### Unity / GPU log (this PC, UTC, 12-03)
- **Brief 8:** 22:44:57 → 23:14:33, ≈ 30 min (bot 20 x6, tests)
- **Brief 9:** 23:19:10 → 23:31:14 (sim-split: bot 20 x2, tests), then 23:34:42 → 23:46:49 (GE-third-office: tests, bench, tutorial, bot 20 x2, fight smoke). ≈ 24 min.
- **Total since Brief 7:** ≈ 54 min, one editor at a time. Unity is closed. All play-mode work ended at 23:47 UTC (06:47 +07), before 09:00 +07. No ComfyUI or Blender.
- **New worktree:** `D:\Game Dev\Grand Engine Master\GE-third-office` (coder1/third-person), with its Library copied from GE-rebuild-office (1.4 GB).

## Brief 7 state
- **coder1/sim-split**, pushed. Last code commit 2802213; this note is in the commit after 57f8e49.
- **Brief 7 is done, all four items:**

| item | commit | result |
|---|---|---|
| 1 Views/ItemDraw LateUpdate | 985b787 | 0.80 → 0.42 ms per frame (x1, stress map) |
| 2 gen-0 GCs | 2802213 | 19 → 7 per 600 frames at x1 (target ≤ 12); 3 per 300 at x8 |
| 3 player-build stress | 3fd48ad | p95 x1 4.63 → 4.22 ms, x8 5.52 → 4.51 ms (medians of 3) |
| 4 merge check | 57f8e49 | `reports/handover/Office Coder - merge check.md` |

- **Merge check in one line:**
  - Pass: tests 47+1 skip, bench identical, tutorial, telemetry types, frame time better than night, GUID search clean, bot 60 #3 in range.
  - **Bot 20 is strictly outside** the old golden numbers in 3 ways: flameouts 0 (golden 1-4), a meltdown in 2 of 6 runs, and burns 10 in 1 run.
  - Those numbers were already there before Brief 7: the meltdowns show in Coder 1's rebuild runs on 12-03, and 0 flameouts in the plain-data runs. The fight commits from night also moved raids and gleaner counts.
  - Home's call: PC1 re-takes the bot 20 golden numbers on night with the fight commits, as the golden report already says.

## Next (not started, per the brief)
- Bot 60 on PC1 (point 5) and the director's 15-minute play (point 8).
- Coder 2's review of the plain-data lines in their files (list in `Office Coder - plain-data state.md`).
- Re-taking the bot golden numbers on night.
- Then the merge into night (Home decides).

## What Brief 7 changed (code)
- `Views`:
  - One `Views.DrawAll(dt)` loop from `Factory.LateUpdate` replaces 1300 per-view LateUpdates.
  - Views sit in a list with swap-remove, and destroyed views are unlisted.
- `ItemDraw` keys its arrays by `(int)OreType`, builds matrices directly, and walks `Crossing.All` instead of the whole grid. `Grid.Clear` clears `Crossing.All`.
- HUD:
  - Pooled GUIStyles: `HudV1.GS(...)`, reset each OnGUI by `StylesRestart()`. They replace about 55 `new GUIStyle` calls per frame.
  - Quickbar uses cached digit and number strings, and builds its hover text only under the mouse.
- `Layout.LeverSouth` is cached once per frame in Play mode, and the lever pivot is found once per model (it was 4.7 KB per call).
- The Inserter dock pick uses a field-backed delegate. Before, it allocated a closure on every Tick.

## Gotchas
- **Profiling GC on this Unity (Mono):**
  - `GC.GetAllocatedBytesForCurrentThread` returns 0, so it is useless.
  - Use `GC.GetTotalMemory(false)` deltas over 1000 calls, or the Profiler with temporary `Profiler.BeginSample` markers.
  - Deep profiling via ProfilerDriver doesn't apply without a domain reload.
- **Player builds:**
  - `BuildPipeline.BuildPlayer` from an eval can drop the CLI connection ("the Editor closed the connection") while the build carries on. Wait for `editor.status` before you check the output folder.
  - A clean build took 7.8 min; the second one took 72 s.
- **Stress player:** `GrandEngine.exe -stress -stressOut <file> -screen-fullscreen 0 -screen-width 1920 -screen-height 1080`. It quits by itself after about 1 minute.
- **Noise:** p95 on the stress map is noisy at about 300 fps (one 5 ms run on either side). Compare means and GC counts, and use 3 alternating runs.
- **Bot 20 at seed 2 is not repeatable.** A random stage reward ("Mend the engine +50%") can set the stage 2 quota to 7799.
- The URP GlobalSettings asset, .vsconfig and GrandEngine.slnx change by themselves, and they are not committed.

## Unity / GPU log (this PC, UTC)
- **Unity open:** 15:59:45 → 17:41:34, ≈ **1 h 42 min**, on this one worktree editor only.
- **Bot-run minutes ≈ 46:**
  - bot 20: about 4.3 min each × 8 (item 1, item 2, merge ×6)
  - bot 60: 11.7 min
- **Other:**
  - two player builds: 7.8 min + 1.2 min, plus a dropped connection mid-build
  - player stress runs: 6 × about 1 min
  - editor stress: 2 × about 1 min
- **GPU time** = Unity open time plus the player runs, ≈ 1 h 45 min.
- No ComfyUI or Blender.
