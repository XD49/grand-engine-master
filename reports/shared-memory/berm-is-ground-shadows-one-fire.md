---
name: berm-is-ground-shadows-one-fire
description: 29 Dec DECIDED - berm is part of the ground height surface (no berm mesh); only real fires cast shadows; the 2 brightest in the area cast at all times, 3 or more = still top 2
metadata:
  type: project
---

Director, 29 Dec 2026, after playing ba269c6f0 on the laptop. Fault he saw: "the burm have two mesh overlapping each other.. and i walked right passed one". Shadows: "sometime the light cast shadow.. and sometimes it didnt".

**DECIDED ("Yes"):**
- Berm = written into the ground's height surface; no separate berm mesh; hull models carry no snow bank; lumps and dark earth are loose props on top. Rule for every wreck and later crater. He judges the berm only on the new crash layout.
- Fire shadows: burning sticks and small flames never cast; only real fires can. His addition, his words: "if there are multiples fire nearby just slowly turn off all shadows there."
- Lead's reading of that addition (mine, not his words): a fire casts only while it clearly dominates the light on him; several near = all fade out slowly; at most one casting lamp.

**How to apply:** no new mesh that stands in for ground; light changes always fade. Orders: Coder 3 (berm, inside crash-rebuild-clean), Coder 6 (FIRE-SHADOW-RANK-1). Related: [[foundation-terrain-decisions]], [[build-systems-properly-once]].

**CHANGED the same day (director: "Sorry changed my mind"), this OVERRULES the fade-all-off line and my "dominates" reading above:**
- "top 2 brightest fire get shadow at all times in a certain area"
- "if there are many big fires around 3 and more. We still shows only top 2 brightest."
- Kept from before: burning sticks and small flames never cast; hand-overs fade, never pop. Brightest = the fire's own brightness (Lead's reading).
