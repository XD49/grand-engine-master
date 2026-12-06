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

**State:** main 1e0ffa55 (PC1: compile clean, 138/0). Merged tonight: Coder 2 pushes 2+3. Not merged: C1-1 `coder1/m1v2-smelters` eb4bdd3d and C1-2 `coder1/m1v2-patches` f5962797 (both compile clean on PC1; tests fail only on renderer.material in edit mode; Coder 1 has that fix + five C1-2 review fixes queued); C1-3 part 1 `coder1/m1v2-belts` a00071ac (not compiled, not reviewed; review together with part 2); C2-A `coder2/m1v2-warmth` (Coder 2 says done, 142 tests, first raid at min 18; not pushed yet).

**Merge order when green:** smelters → patches (PC1 compile + tests on the fixed shas, counts only) → five screenshots on main → C2-A (one review + PC1) → belts parts. After a merge commit push WITHOUT `pull --rebase` (it replays the merge and gets stuck).

**Owed to the director in the morning:** the five screenshots; answer whether screenshots must come before every merge; token state; the open [mine] numbers. Deletion jobs DEL-1/DEL-2 are approved ([[old-code-deletion-approved]]). Scale rule: [[factorio-scale-tech]]. Home PC quiet rule still on (PA has not answered).
