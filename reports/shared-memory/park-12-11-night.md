---
name: park-12-11-night
description: "READ FIRST after a clear: state at ~00:50 Fri 11 Dec 2026: stage 0 passed, snow merge + fire approved, seats, branches, what waits on the director"
metadata:
  type: project
---

State at about 00:50 Fri 11 Dec 2026 (Lead chat nearly full; session log = reports/session-log/2026-12-05-home-check-up.md, last lines).

**Done 10 Dec:** official stage 0 playtest, all five scenes passed ([[dig-feedback-12-10]], [[snow-drift-three-layers]], [[character-motion-heavy-loaded]]). Trunk explore/frontier-ring1 = f5680018 (S0-DIG-3, ANIM-FIX-1 key Y, TEX-2 comparison, SNOW-UI-1 merged). Main checkout on `main`, pushed 9d41d6af+.

**Approved briefs (reports/):** Lead - S0-SNOW-MERGE brief.md (5 steps, 60 m window, blue-shadow snow look); Lead - S0-FIRE brief.md (8 rules, matches, hands + axe; build after snow merge step 1, NOT assigned yet, likely Coder 3).

**Seats:**
- Coder 4 `local_e2f477c5-5d20-4ef4-afbd-9793a85c7c22`, worktree .claude/worktrees/coder4-tur-1-77b5c4, branch survival/snowmerge (04bf0ee3: one grid, Survival_One check passed, snow conserved, drift 1.5 ms/frame). Doing: 30-min day/night clock (20/10), F5/F9 save, then CLEAR weather preset (real blue sky, orange dawn/dusk, coldest; refs ArtSource/Board/Reference/clear_weather/). Then trunk merge + full suite, Lead merges by plumbing.
- Coder 3 `local_67ae5f01-1d09-4f34-944e-c2534c75b51e`, worktree D:/Game Dev/GE-raider (director's play editor), branch survival/borndrift (08b0904a, suite was running): BORN-DRIFT = snow merge step 2.
- Art `local_996a856d-0055-4774-a566-b2ebbf8b93f2`, main checkout, commits nothing (AnimCheck ~370 MB uncommitted; mp4 not in LFS). Idle, GPU free. Wade salvage on A2b: _gates/ANIM1_r6_wade_salvage_A2b_sbs_v01.mp4. New refs w14e_walk_s33 / w14e_trudge_s55.
- Clearing a seat: it must be idle with no background task; copy its hand-over from side-session-notes into its worktree's reports/session-log first.

**Waits on the director:** wade video (gait right? 1.4 vs 1.0 s per step; Lead + Art pick 1.0); Art remake crate + drill at full texture density (330 px/m) yes/no; upload w14e_walk_s33_conv_full5s.mp4 to Rokoko yes/no (~20 free s left; export button in Rokoko Studio needs a tiny drag-click); wearables foundation brief (3 decisions); delete 5B model.

**Open design, not decided:** [[sleep-and-blizzard-open]]; rarity/trigger of clear weather ([[weather-system-approved]]); remaining foundations list and the plan to play Survival_One first ([[first-30-minutes-plan]]). Cascadeur parked. Stamina cost for big dig tools (Coder 4's proposal) not presented as a decision yet.

**Lead owes:** WIND-1 brief after the snow merge; commit Art's files (needs LFS rule for mp4); PA mail copy of the late decisions (snow merge, fire, clear weather approved); stop quoting "coder days" (a 3.5-day estimate took about an hour).
