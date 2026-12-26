---
name: art-session-state
description: "Art session handover (27 Dec 2026): what is delivered, what waits on whom, how to make Codex pictures and block-kit renders"
metadata:
  type: project
---

State of the Art session on 27 Dec 2026. Reports are in `reports/art/<task>/`.

**Delivered**
- ART-COMPOUND-1 v5.
- ART-SHIFT-1, mended after the Checker's PASS WITH NOTES (`6e35ef02f`).
- ART-SCOUT-1, the scout tower (`fabec63a1`): 4 Codex pictures + block-kit sheet. Checker's verdict had not come.

**Waiting for an answer (not decided)**
- Did the human rebels attack the foundry, and does the breach picture (C6) stay? 16 old pictures wait.
- The toothed groove on the machine's cradle (S2, S3): allowed or not? The Checker put it to the Lead.
- Should the scout tower's lookout keep its blind side behind the tall slab? Art would keep it.
- No daughter has a station for the place of transfer, and no tower is placed in the compound generator yet (needs 16 x 7 m).

**Why:** the chat was compacted; these facts are spread over several reports.

**How to apply:**
- Codex pictures: `python -B run.py <out_root> <name[:tries]>` in `ArtSource/Concepts/ScoutTower/v01/`. Never touch the Codex account.
- Scout tower blocks: `ArtSource/Buildings/Blocks/scout_v01/` (`tower.py` = support and climb test, `tower_scene.py` = Blender, `sheet.py` = labels).
- Open every picture full size before sending. Weak points first. Deliver to the Checker and the Lead together.
- Related: [[story-holy-foundry]], [[concept-art-leads]], [[one-building-kit]], [[checker-session]].
