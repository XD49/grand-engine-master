---
name: valheim-world-size
description: "Director wants the world like Valheim's (seed, biome rings, 64 m zones); test size 3-5 km first (2026-12-03); 240 m still locked; Factorio-style outposts that keep producing"
metadata:
  node_type: memory
  type: project
  originSessionId: 51a92348-1005-44b7-acd1-c43e24dbc5f1
  modified: 2026-12-03T05:45:31.434Z
---

Director, 2026-12-03, when discussing how big the map can be: "I would like it to be similar to valheim. Also the size too." After the research they chose: "testing start at 3 to 5 first" (3-5 km, same tech as 20 km, radius is a number we can grow).

Research: reports/explore/Lead - How Valheim builds its world (research).md (commit ba67a46).
Valheim: a 20 km disc from a seed, biomes in distance bands plus noise, 64 m zones (9x9 generated, 5x5 live), own tile mesh, only changes saved (ZDOs), far zones freeze.

They also want Factorio-style outposts that all keep producing, and to see things moving on the world map (trains). The Factorio research is in reports/explore/Lead - How Factorio keeps outposts running (research).md.

**Why:** extends [[one-long-world]]. It fits the GM's rare ore rings and Coder 1's 64 m chunks.

**How to apply:**
- Put the engine at the world centre (origin).
- Far outposts must NOT freeze like Valheim's.
- The 240 m map is still Locked until the director unlocks it.
- Building needs a plan approved first; see [[plan-needs-approval]].
- Save/load is blocker #1.
- 2026-12-03: Coder 1 asked for a tech view of the combined plan (answer only) → reports/explore/Coder 1 - Valheim + Factorio world plan (tech view).md; the Lead commits it and briefs the director. Shared-memory mirror for the office: reports/shared-memory/ (07f0314).
- **2026-12-03 director: "Rebuild first".** Order is now: factory rebuild (Coder 1 golden numbers ~0.5 wk + sim/view split on the 240 m map ~3 wk, merge only when bots match) → Milestone 1 → save/load + seed world + outposts. No new factory features from Coder 1 during the rebuild. Locked row world-rebuild-first (c49cef3).
- **2026-12-03 director: "Approve" on Coder 1's sim/view split plan** (reports/explore/Coder 1 - Sim-view split plan.md). 20 working days in worktree D:/Game Dev/GE-rebuild, branch coder1/sim-split; API freezes day 9, then Coder 2's Fight part; merge only when the golden numbers match + director plays it; third person comes right after. Locked row sim-view-split-plan.
