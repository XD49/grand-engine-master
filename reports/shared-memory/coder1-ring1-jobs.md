---
name: coder1-ring1-jobs
description: "Coder 1 ring 1 pass 1 job queue in GE-c5 (R1, R3 merged; R12 pushed a258c49f); order, rules, open notes for the next jobs"
metadata:
  node_type: memory
  type: project
  originSessionId: 88643092-8c3a-4dbf-9cb9-0a04ae3d8da6
  modified: 2026-12-08T17:35:44.230Z
---

Coder 1 (a side session of the Lead, local_02a763ff) does ring 1 pass 1 jobs in D:/Game Dev/GE-c5/GrandEngine.
- One branch per job, `coder1/ring1-<job>`, cut from the latest origin/explore/frontier-ring1. Only the Lead merges, and main is never touched.
- Rules: everything behind ring1_on, every number a knob, about 300 lines per job, one test per rule, a Play check, screenshots in reports/playtest/2026-12-09_<job>_*, a hand-over in reports/session-log/. Report the tip and the suite counts.

State on 2026-12-09:
- R1 merged 72b59482.
- R3 merged 06e0c915.
- R12 merged d755c695.
- R2 merged 479eca93.
- R10, R4, R5, R6, R11 merged; R7 (slow paid belts, Ring1Belts.cs) merged at fba88ce3.
- R14 (relight + repair by a hold ring, bunk warm spot, health creep, hide old belt recipe, DefenceTests Stock reset) PUSHED aa4ab8be on coder1/ring1-r14 (suite 307 passed, 1 skipped), waiting for the merge. After R14: R13 field mast, then R8 key part.

12-09 change: Coder 2's jobs moved to me (PC1 in use). The queue is now one list: R12, R2, R10, R4, R5, R6, R11, R7, R14, R13, R8. Briefs for R2, R6, R5 and R14 are in the "Coder 2" table of reports/Lead - Ring 1 briefs (pass 1).md. Cut R2 from explore at 997a0172 or later; R2 calls my own Sack.Drop on death. Build rule 2 is now mine, inside R6: every fighter has a side, one shared target and damage routine, buildings carry the placer's side. Wait for the Lead's merge before each next job. If a job will not fit one session, say so early.

**Open notes:**
- Ring 1 has only 8 pockets, so tests must empty the leftover GameState.Stock, Catalysts and Fight.Clips first.
- The ring 1 start kit fills 5 of the 8 pockets.

**How to apply:** after a clear, read the last hand-over (reports/session-log/2026-12-09 Coder 1 - R10.md) and wait for the Lead's merge message before cutting the next branch. Related: [[ring-1-slice-approved]], [[check-play-before-recompile]].
