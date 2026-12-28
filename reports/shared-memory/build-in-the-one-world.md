---
name: build-in-the-one-world
description: 12-18 director approved: new mechanics are built and tested directly in the new-world scene, no separate flat test scenes that need a later join
metadata:
  type: feedback
---

From 18 Dec every new mechanic is built and gated directly in the one new-world scene (Survival_Loop on survival/oneworld). A small bench scene is allowed only for pure feel tuning.

**Why:** the director said each new mechanic "feels like starting from zero almost every time, like fixing the same bug": mechanics passed in Coder 2's flat test scene and broke when joined into the world (bench click, sticks sinking in loose snow, pale pit floor). He answered "Yes build in the same world".
**How to apply:** brief coders to work in the world scene, gate through real input, keep the folder split ([[coder-split-and-merge-check]]); do not plan a "join" step for a mechanic. Also 12-18: fog distance must come from the dynamic weather (start area's normal weather gives ~90 m by itself), not a fixed override; later per biome ([[biomes-are-a-system]]).
