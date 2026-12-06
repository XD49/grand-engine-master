---
name: factorio-scale-tech
description: director rule 12-07 — the tech must carry Factorio-like item counts on belts; M1 scale target and where it is written
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T19:53:21.569Z
---

Director, Mon 7 Dec 2026 ~02:50: "Factorio is very optimized to make everything possible for many items on the belt. We have to be like that too. Please make sure the tech is possible for our vision."

**Why:** the game follows Factorio's pattern ([[direction-rethink-12-06]]); "build more" only works if the engine never becomes the cap.

**How to apply:** every factory job is measured on a stress map; a new building kind must sleep when idle and keep plain data. M1 target [the Lead's guess, not measured]: 20,000 belt tiles, 50,000 items, 5,000 machines, rules step under 4 ms, 60 fps. The scale done list sits in `reports/Lead - M1 v2 jobs.md` section "Scale" and is part of job C1-3 (two-lane belts). Code read 12-07: belts already use gap-list lines + sleeping + instanced items (good base); weak spots are per-item tick, RemoveAt(0), whole-map line rebuild, no draw culling, one view object per belt tile.
