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
- Coder 3 `local_67ae5f01-1d09-4f34-944e-c2534c75b51e`, worktree D:/Game Dev/GE-raider (director's play editor): BORN-DRIFT MERGED (trunk 4957fe59, J in Survival_World). Now S0-FIRE stage 1 (pure rules + tests) on survival/fire; scene Survival_Fire waits for snowmerge on the trunk.
- Art `local_996a856d-0055-4774-a566-b2ebbf8b93f2`, main checkout, commits nothing (AnimCheck ~370 MB uncommitted; mp4 not in LFS). Idle, GPU free. Wade salvage on A2b: _gates/ANIM1_r6_wade_salvage_A2b_sbs_v01.mp4. New refs w14e_walk_s33 / w14e_trudge_s55.
- Clearing a seat: it must be idle with no background task; copy its hand-over from side-session-notes into its worktree's reports/session-log first.

**Waits on the director:** wade video (gait right? 1.4 vs 1.0 s per step; Lead + Art pick 1.0); Art remake crate + drill at full texture density (330 px/m) yes/no; upload w14e_walk_s33_conv_full5s.mp4 to Rokoko yes/no (~20 free s left; export button in Rokoko Studio needs a tiny drag-click); wearables foundation brief (3 decisions); delete 5B model.

**Open design, not decided:** [[sleep-and-blizzard-open]]; rarity/trigger of clear weather ([[weather-system-approved]]); remaining foundations list and the plan to play Survival_One first ([[first-30-minutes-plan]]). Cascadeur parked. Stamina cost for big dig tools (Coder 4's proposal) not presented as a decision yet.

**Lead owes:** WIND-1 brief after the snow merge; commit Art's files (needs LFS rule for mp4); PA mail copy of the late decisions (snow merge, fire, clear weather approved); stop quoting "coder days" (a 3.5-day estimate took about an hour).

**Update ~01:40 Fri 11 Dec:** trunk = 5a2b3624: BORN-DRIFT, S0-FIRE stage 1 (rules only, _Survival/Fire) and S0-SNOW-MERGE step 1 all merged (suite 786 pass / 1 skip). Survival_One: keys 5-8 weather (8 = clear), N +3 min, Shift+N next dusk/dawn, P pause, Y time scale, F5/F9 save, R restart. Known cons: born drift 190 ms at valley build, CLEAR look needs a second pass (shadow blue too strong, no orange on snow, flat valley edges; director not yet answered "soften the blue?"), 30-50 chunks wait to redraw in a blizzard. Coder 3 (fresh chat) = PACKED-BASE on survival/packedbase (approved: packed base under born snow, 5-10% bare), merging the trunk first so the director's editor (GE-raider) gets Survival_One. Coder 4 idle, hand-over 3 in its session-log; next for it: snow merge step 4 (coarse whole-world drift) or the CLEAR second pass. Step 3 (fine drift window) is effectively done inside step 1. S0-FIRE stage 2 (Survival_Fire scene) is now unblocked, not assigned.

**Update ~02:30 Fri 11 Dec:** trunk = 4201538c: + CLEAR shadow look, Survival_Fire scene (felt heat cap +35, firelight), PACKED-BASE (bare 28% -> 8%, SnowPrints fix). Suite 799 pass. Director played Survival_One on the PC1 laptop (Playtester PC1 address: bridge:session_01YRMHyfWLRWSJxs5R82SRXu; "GE coder and tester" = office PC): fps 44-67 avg in the editor with hitches up to 823 ms; tools "wonky"; see [[dig-feedback-12-10]]. In flight: Coder 4 = SMOOTH-1 (survival/smooth, drawing-only smoothing) then LEVEL-PACK (level packs snow in place + shovel hold = one big carried scoop); Coder 3 = WORLD-DRIFT (snow merge step 4, survival/worlddrift). Open with the director: fire look pass before or after he plays Survival_Fire; his overall feel of Survival_One (asked, not answered). Give him a "what to judge / what to ignore" list with every scene.

**Update ~04:00 Fri 11 Dec:** trunk = 1b3f7c40 (+ crust-walk fix: walker speed/HUD use loose snow only; suite 802 pass, ONE check not run on it; laptop still on 4201538c). Director stopped playing: "make it proper first before let me judge again" -> [[proper-before-director-plays]]: NO play requests until the Lead has watched a full unedited play-through. Coder 4 queue: SMOOTH-1 (survival/smooth) -> LEVEL-PACK + shovel hold = one big carried scoop -> JOB 3 fire scene defects (shovel dead in Survival_Fire, red hurt flash cue, "calm" label lie, 81 ms swing / 114k tris, unreadable night, HUD overlap); Lead proposed adding the flame look pass to that batch (he has not objected). Coder 3: WORLD-DRIFT option A (wip 3a93743f local on survival/worlddrift; p99 0.46 ms, 3.1 ms redraw spike to fix; checkpoint push then the seam in Survival_One). Fact: no Move rule uses wind or carried load.

**Update 02:25 Fri 11 Dec (director asleep, works early, plays again Fri EVENING):** trunk = 79aace5c (+ SMOOTH-1, WORLD-DRIFT checkpoint). Tokens 58% weekly, reset Fri 22:00: spend, do not save. Approved tonight: wind + load slow walking (MOVE-LOAD, Coder 3, then the drift seam); FLAME LOOK pass (Coder 4 JOB 4, after LEVEL-PACK on survival/levelpack and JOB 3 fire defects); LAPTOP PERFORMANCE job (Playtester PC1 measures + profiles, Lead routes causes to coders). Promise to him: morning = one short message with 2-3 videos (shovel, levelling, wind/load walk), yes/no only; evening = gated Survival_One + Survival_Fire with a what-to-judge list. No new foundations before the reset.
