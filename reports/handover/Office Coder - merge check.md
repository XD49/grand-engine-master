# Office Coder - merge check (Brief 7 item 4, 2026-12-04)

The merge-check points from `reports/explore/Coder 1 - Sim-view split plan.md` ("The merge check"), run on **coder1/sim-split at 3fd48ad** (code at 2802213) in the office worktree editor. Points 5 (bot 60 on PC1) and 8 (the director plays) are left for Home. Bot 60 #3 was run here because it was before 02:00 UTC.

## Summary
| # | check | result | verdict |
|---|---|---|---|
| 1 | editor tests | 47 pass, 1 skip (casino-words, a known skip) | pass |
| 2 | factory bench | A 162 bars, B steady 3.237/s, C 331, D steady 3.235/s; identical to before Brief 7 | pass (163 ±3%, 3.24/s ±1%) |
| 3 | tutorial | steps 1..12 in order, done=True, belt/drill/inserter/lab/wall all True | pass |
| 4 | bot 20 seed 2, 6 runs | every fixed build/research/stage number matches; every range number fits except burns in 1 run, flameouts (0 in all 6), and meltdowns 1 in 2 runs | **see below**: these were already there before Brief 7, not caused by it |
| 6 | telemetry | the same event types; counts inside the golden ranges, or explained by the same burns/raid changes | pass, with the notes below |
| 7 | frame time | stress map in the editor: better than night at x1 and x8; player build better than before Brief 7 | pass |
| - | GUID search | no scene or prefab references a deleted or renamed MonoBehaviour | pass |
| - | bot 60 #3 | stage 3, research 6, 389 bars, 28 ships, 0 flameouts, 0 meltdowns | inside the golden numbers (bars 369 ±15%) |

## 4. Bot 20 (seed 2, `run.sh bot 20 8`), six runs
Runs: `2026-12-03_23-58`, `2026-12-04_00-02`, `_00-06`, `_00-12`, `_00-16`, `_00-20` (`_bot20.txt/.jsonl`).

| run | shipped | bars | burns | ships | flameouts | meltdowns | integrity | raid held/lost | destroyed |
|---|---|---|---|---|---|---|---|---|---|
| 23-58 | 3000 | 135 | 11 | 11 | 0 | 0 | 100 | 1/0 | 2 |
| 00-02 | 2730 | 127 | **10** | 9 | 0 | **1** | **75** | 1/0 | 0 |
| 00-06 | 3810 | 155 | 12 | 12 | 0 | 0 | 100 | 1/0 | 1 |
| 00-12 | 3290 | 137 | 12 | 12 | 0 | 0 | 100 | 1/0 | 1 |
| 00-16 | 3300 | 143 | 12 | 12 | 0 | 0 | 100 | 0/1 | 0 |
| 00-20 | 2980 | 135 | 12 | 11 | 0 | **1** | **81** | 0/1 | 1 |
| golden (±10%) | 2670-3910 | 133-163 | 12-13 | 8-11 | 1-4 | 0 | 100 | held 1 of 3 | 1 |

- **Match in every run:** stage 2, research 3, engine level 3 (3 nodes, 1 core), the same 5 builds, place fails 0, teleports 0, first raid at 12.0-12.1 min, 1 raid.
- **Inside the ranges widened by 10%:** shipped, bars, ships (12 is inside 8-11 +10%), shifts.
- **Outside:**
  - **Flameouts are 0 in every run** (golden 1-4). The plain-data runs before Brief 7 also had 0 (13/12/12 ships, 0 flameouts), so this isn't from Brief 7. It came in with the night merge that brought Coder 2's fight commits. The golden report says PC1 should re-take the bot golden numbers after that merge.
  - **Meltdown 1 in 2 of 6 runs** (golden: 0). Integrity 75/81 in those two runs comes from the meltdown. Burns 10 in run 00-02 (golden 12-13) also follows from it. Both meltdowns came just after the 12.0 raid (at 12.4 min in 00-02).
    - Meltdowns also showed up in Coder 1's rebuild runs on 12-03 before Brief 7: `14-42`, `15-15`, `15-42` and `16-01` each had 1. So the bot was already doing this before Brief 7.
  - **Quota 7799 in run 00-12:** the stage 1 reward pick was "Mend the engine +50%" (the golden runs picked other rewards). It's a random pick, not a code change.
  - **Raids held 4 of 6** (golden 1 of 3): the fight commits from night.
- **Brief 7's sim-side code reviewed for behaviour changes:**
  - The Inserter `pickOk` delegate reads `origin`, a field, and `pickFront`, set before each call. That gives the same answer as the old lambda.
  - `Layout.LeverSouth` reads its knobs every frame. The cached pivot transform's position is read live, and the pivot is looked up again when the model source changes.
  - Bench and tests are identical before and after.
- **My read:** nothing here comes from Brief 7 (views, HUD and GC only). The outside numbers match what the branch already showed before Brief 7, plus the fight changes from night. Strictly by the golden pass rule this is a fail, until PC1 re-takes the bot 20 golden numbers on night with the fight commits in. **Home's call.**

## 6. Telemetry (6 runs vs the golden 3)
- **Event types:**
  - Every golden type appears. `flameout` is missing only because all 6 runs had 0 flameouts.
  - `meltdown` (2 runs) and `snapshot` (one run) are added.
- **Fixed counts that match:** place 24, craft_done 27, research 3, raid 1, raid_group 6, raid_warning 1, strain 119.
- **Ranges that fit:** mine_strike 231-269 (golden 238-262 ±10%), push 41-46, chest_take 27-33, window_put 28-31, surge 2-8, charge_found 10-16, shift 41-47 (46-52, -10% = 41.4: one run at 41).
- **Counts that follow burns** (one per burn, so 9-12 when burns are 10-12): batch_add, luck_bank and resonance are 9-12 (golden fixed 12).
- **Counts that follow the raid** (fight changes from night): gleaner_kill 5-9 (golden 4-6), gleaner_escape 1-5 (golden 4-6), building_destroyed 0-2 (golden 1).

## 7. Frame time
- **Stress map in the editor** (`run.sh stress rebuild`, same editor, after the bot runs). Night's numbers are from the plain-data note, pair 2.

| | night (step 0) | now (3fd48ad) |
|---|---|---|
| x1 mean / p95 | 3.86 / 4.82 ms | **3.15 / 3.86 ms** |
| x8 mean / p95 | 4.40 / 6.74 ms | **3.51 / 5.46 ms** (an earlier run: 4.20 / 6.51) |
| gen0 GCs x1 / x8 | 18 / 9 | 9 / 4 |
| sim per step | 0.136 ms | 0.134 ms |
| MonoBehaviours | 2847 | 1543 |

- **Player build:** see `reports/playtest/office-brief7-item3-player-stress.md`. Medians of 3, before Brief 7 → after: p95 x1 4.63 → 4.22 ms, x8 5.52 → 4.51 ms.
- **Bot runs:** the bot logs don't record frame times, so the "same bot run" comparison is by the stress map only.

## GUID search
- No .cs file was deleted or renamed between the merge base with night (fbc9b85) and the branch.
- Scenes and prefabs reference script GUIDs for only `KnockerTest.cs` (MonoBehaviour) and `Readme.cs` (ScriptableObject). Both exist on the branch and on night.
- Four unresolved GUIDs in `Assets/Settings/DefaultVolumeProfile.asset` are URP's built-in volume components, and that file is identical to night.
- Result: no reference to a missing script.

## Logs
- `reports/playtest/2026-12-03_23-58_tutorial.txt`
- `2026-12-03_23-58_bot20.*` and `2026-12-04_00-{02,06,12,16,20}_bot20.*`
- `2026-12-04_00-25_bot60.*`
- `office-brief7-merge-stress-editor.txt`
