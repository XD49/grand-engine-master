# Session log 2026-12-03 (eve): rebuild days 11-13, golden set, coding to the office (Lead)

## Done (coder1/sim-split, pushed)
| sha | What |
|---|---|
| a87867a | day 11: BotPlayer onto commands; the engine Put uses HandAccepts (mend parts) |
| ee8dbe4 | bot burn guard: don't rev a push that empties the chamber (day 11 flameouts 5/4/7 → 0) |
| 3cf8aba | engine split +3/+4 (EngineView, CmdEngine) + views step (wreck look/rotation in the View base) |
| 51acab4 | day 14 speed pass tool (stress.cs, run.sh stress) + SpendPoints log after apply |
| 686a356 | speed fixes: strike pop/klink → DrillView pooled, Sfx warm at load, StressRun player probe, Engineer BotOn (player builds were broken on night too) |
| 789d838 | **day 12: merge Coder 2's coder2/sim-fight 7ca0ce4** (DamageBuilding bites, WallView, `!= null`) |
| 821d9be | walls.cs check script |

- **Night commits:**
  - Logs: f3d0088, cc2c0d6, 3ff9c4e, d0b69e3, e515be1, fae0305, caaf214.
  - Speed report: 52dd5c9.
  - Golden doc: 1166ac7.
  - Plain-data plan: 8bad8b3.
  - Office brief 6: a1487b3.
- **PC1 golden set** landed: f27165a, reports/playtest/PC1_golden_2026-12-03_summary.md, night @ 6640284 with the old bot.
- **Range decisions (Lead):**
  - Bot 20 from ee8dbe4: ships 11-13, flameouts 0-1. Compare with PC1 on burns, shipped and bars.
  - Bot 60: short shifts 6-12. Day 13 found grading unchanged: 681 vs 313 releases, KS p 0.70. Bars at the low edge follow the machine.
- **Day 12 golden check: PASS.**
  - Walls: wreck look, break to ruin and a live raid all OK.
  - Bot 20 ×3 in range.
  - Bot 60: research 5 once (noise).
- **Speed:**
  - Rebuild sim 2.5 ms per game second vs night 83.7 on 1,000 belts / 200 machines.
  - Player build x8 frame p95 ~2.8 ms.
  - Left open: Views/ItemDraw 0.5 ms per frame, 13 gen-0 GCs per 600 frames.
- Day 10's 17-16 copper stall accepted as bot noise. The Gather copper-pick fix is parked until after the rebuild.

## Decisions
- **Token plan (director, 12-03 ~20:10):** home weekly is at 94%, with the reset on Fri 12-04 ~22:00.
  - ALL coding goes to the office (work account) tonight until **Fri 12-04 12:00**.
  - After that it comes back home and uses the last ~6% to 100% by ~22:00.
  - Brief 6 has been mailed. Conditions asked: Unity 6000.6.10f1 on the office PC, XD49 lead OK, 40% cap.
- **Plain-data base plan** (8bad8b3) approved, option a: Coder 1 makes the mechanical lines in Coder 2's files and lists them for Coder 2's review.

## Open / waiting
- **Office reply** to the question (msgs/20261203-130806) and brief 6. If no: home coding pauses until Fri noon.
- **Home Coder 1:** idle until the office's hand-back sha on Fri noon. Writing a "Coder - handover.md" update.
- **Coder 2 (PC1):** idle, editor closed. Next job not picked yet. They review Coder 1's line list after the plain-data step.
- **Fri noon:**
  - Pull the office hand-back.
  - Copy logs onto night.
  - Send Coder 1 the sha.
  - Spend home tokens to ~100% by 22:00.
- **Director items still open:** landmarks v1, fight feel eye check, Knocker A scale (2.2 vs 5.4 m), heat A1 playtest.
- **Night player builds are broken** (Engineer uses the editor-only BotPlayer.I). It's fixed only on the rebuild branch. Ask the director whether to hotfix night.
- **Not mine, leave uncommitted:** reports/board/status.json, ArtSource/*, T19_Calib, LD greybox, ore fbx.
