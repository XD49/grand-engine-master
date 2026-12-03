# Office Coder - rebuild state after Brief 7 (2026-12-04)

## State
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
