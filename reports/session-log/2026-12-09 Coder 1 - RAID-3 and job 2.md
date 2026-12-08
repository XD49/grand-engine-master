# Coder 1 - RAID-3 and job 2 (Wed 9 Dec)

Branch `coder1/raid-3`, cut from explore/frontier-ring1 dd89ed56. Suite on the cut: 338 passed, 0 failed, 1 skipped.

## Job 1 - RAID-3 (commit 0e7cb520)
- The ring 1 enemy wears the four-legged Raider4Body (knob `ring1_enemy_raider4` 1; 0 = the old walker).
- The hit lands when the spike tip lands (`OnStabHit`). If the view never reports it, the hit still comes after `ring1_enemy_stab_wait_s` (0.4 s), so a missing view never drops a hit. The in-reach check is unchanged.
- On death it falls to pieces (Raider4Body.Die).
- Tests: Raid3Tests (2). Stills: reports/playtest/2026-12-09_raid3_{Come,Stab,Kill}.png.

## Job 2 - Lead calls (second commit on the same branch)
- **a. No-fuel icon.** Uses the existing state icon (ICO_State_NoFuel_v01, the 1.5 s grace, the pulse). It shows over:
  - a smelter that holds ore and has no coal (it used to show "no input");
  - any stove that has gone out (home heat, field burner).
  - A stove switched off by hand shows nothing.
- **b. Belt price.** `ring1_belt_ore` 4 -> 2.
- **c. Down in ring 1.** The "Drop pod on its way" line is gone. While you are down the band is empty.
- **e. Pick-up hint.** It is now the E key cap, a pick-up icon (drawn in code, same plate as the state icons) and the count. The "Pack full" line is unchanged.
- **d. Heater III gate.**
  - What gated it before: only what you hold. You need Heater II (10 bars + 4 scrap) plus 10 bars, and the try ends the slice. Nothing else gated it: no place, no machine, no time.
  - New gate, all data:
    - `heater_iii` needs 40 bars (was 10). With Heater II that is 50 bars in all.
    - New knob `ring1_end_drill_ore` 400: drills must have mined 400 ore in ring 1 before the try counts. Under that, the try is refused with "Drills: n / 400". It is a count, not a sentence.
    - This is the cleanest form of "only a drill-fed line makes it". No new item, no new art: one sim counter (`Ring1End.DrillOre`, reset with ring 1).
  - Estimate, not measured:
    - A burner drill mines 0.25 ore/s, so 400 ore = 27 drill-minutes and about 60 coal.
    - With 2 drills from about minute 15, the try comes at about minute 30-35.
    - With 4 drills and a coal line it comes earlier, but every drill costs bars and coal first.
  - **I did not run the driver to 35 min.** The W1 driver can place a drill and some belt, but it has no step that keeps a drill line fed, and my context is too full to add one now. The knob is the dial: raise it if the evening play still ends before 35.
- Tests: Job2Tests (2), Ring1EndTests (+1, updated to 40 bars), Ring1BeltTests (default 2 asserted; the walk is pinned at 4).

## Note
My context is past 60% after job 2. Please clear and re-brief before SNOW-1 / HARD-1.
