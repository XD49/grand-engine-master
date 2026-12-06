---
name: night-queue-12-07
description: "state when the director went to sleep Mon 7 Dec ~03:50; night orders, token state, what is merged and what waits"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T20:29:08.136Z
---

Director, Mon 7 Dec 2026 ~03:50 (real clock): going to sleep, checks in the morning. Orders: keep the work going overnight, watch tokens, spend only on what matters most for Milestone 1 v2.

**Tokens at 03:50:** weekly all models 72%, weekly Fable 56%, reset Fri 11 Dec 22:00 local. That is far over pace (4.7 days left). With the 15% reserve only about 13% is left to spend this week. Each sonnet review cost 125-165k tokens. Night rule (the Lead's call): one review per job, not per part or per fix; small fix diffs the Lead reads itself; PC1 runs compile + tests only; Coder 2 stops after the C2-A hand-over; no new research, no art, no board work.

**State at ~04:45:** main 719dd835. MERGED tonight: Coder 2 pushes 2+3, C1-1 smelters + C1-2 ore patches (PC1 160/0), C2-A warmth (Coder 2 on PC1: 169 pass; Sump at 118.5 m, first raid ~min 21). Coder 2 is stopped until the Lead sends a job (next = C2-B turret, wall, first guns; needs C1-5 research). NOT merged: C1-3 belts `coder1/m1v2-belts` 48c96c97 (parts 1+2; compile fails in ScaleTests.cs: use UnityEngine.TestTools.Constraints.Is; fix queued at Coder 1 with hiding the quota bar + COLD pill at knob 0); Coder 1 is on part 3 (local rebuild, instanced belt tiles, distance tiers, fog_far_m, build_cam_pitch presets). One review of the whole C1-3 when part 3 is in and PC1 is green. PC1: screenshots 1-2 on pc1/qa-12-06 (camera PASS; old quota bar and COLD pill still show), 3-5 owed. tools/bot/tutorial.cs crashes with the tutorial off (fix in C1-6). Lead calls tonight: belt crossing off (Factorio has none); raid = exactly one group, next only when the last is gone.

**Merge order when green:** smelters → patches (PC1 compile + tests on the fixed shas, counts only) → five screenshots on main → C2-A (one review + PC1) → belts parts. After a merge commit push WITHOUT `pull --rebase` (it replays the merge and gets stuck).

**Owed to the director in the morning:** the five screenshots; answer whether screenshots must come before every merge; token state; the open [mine] numbers. Deletion jobs DEL-1/DEL-2 are approved ([[old-code-deletion-approved]]). Scale rule: [[factorio-scale-tech]]. Home PC quiet rule LIFTED by the director ~04:50 ("Arm is finish"): Coder 1 compiles and tests locally before each push; sound off at night.

**State at 04:14 (after a context compaction):** main 6d37dc8e (C1-4 heat brief 5a12c12e is on it; PC1 screenshots of the belts branch committed). Belts `coder1/m1v2-belts` 3f9cab13: green on both PCs (189/0), review verdict = MERGE AFTER FIXES. Fix list sent to Coder 1 (queued): hidden underground items pickable at the entry; one underground end removed overfills the lane; sleeping line only wakes for a ComboArm (check Lab, Fitter, splitter, drill call Touch); Changed() wakes all watchers per insert (batch per step); watchers.Contains quadratic (HashSet); rebuild count tests; plus no visible fog in third person, clipped smelter window labels, old tutorial hint at knob 0. Deferred until the stress numbers: whole-line rebuild cost, ItemDraw per item before cull, lane sum float drift. NEXT: Coder 1 pushes the stress numbers file + the fixes → the Lead reads the fix diff itself (no second review) → PC1 or Coder 1 green → merge (push without pull --rebase) → Coder 1 clears and starts C1-4 → DEL-1 after C1-4. PC1 and Coder 2 are stopped for the night.

**State at 04:31:** C1-3 belts MERGED, main 89750a12 (fixes 86568f82 read by the Lead; home PC tests 199/0/1; stress 20x rules step 1.91 / 3.90 ms = target met; editor frames 51-56 fps at 20x, 32.5k items not 50k). Coder 1 told to clear and start C1-4 heat on `coder1/m1v2-heat`. PC1 asked (for when awake) for compile + tests on main and 4 screenshots (grey fog, tilt 60/35, smelter labels, error line). Deferred scale job (after C1-4, not yet briefed): Factory.LateUpdate view pass + ItemDraw chunk culling (4.2 ms), Hud.OnGUI / HudAlt (2.8 ms), whole-line rebuild on a side-feed, lane sum drift; notes in reports/session-log/Coder 1 - C1-3 review fixes.md. Then: C1-4 review + merge → DEL-1 → C1-5 (check [memory] recipes first) → C2-B for Coder 2.
