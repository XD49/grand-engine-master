---
name: proximity-crafting-and-camp
description: "12-11 director's crafting/building direction (in discussion, nothing briefed): craft from materials near you, ghosts filled piece by piece, fire wood slots, lean-to first, furniture vs structure words"
metadata:
  node_type: memory
  type: project
  originSessionId: 2da17efd-1013-4c13-8481-c8bcf09d0b83
  modified: 2026-12-11T03:19:16.335Z
---

Fri 11 Dec 2026, director's idea, still a DISCUSSION ("we need to discuss this a lot more"); no brief sent, no code.

Decided by him in the talk:
- Crafting/building uses materials found within a radius (he said about 4-5 m): on the ground now, later inside chests, the sledge, vehicles. One system that scales.
- Buried materials COUNT; opening the crafting menu highlights the pieces it can use so the player sees them.
- The fire has placing slots around it (ghosts showing how many twigs/logs fit). Wood placed there is drying/fuel and is NOT crafting material (stops recipes eating the fuel).
- Words: a bed is furniture, not a building. ("Building" was the factory-machine word.) Lead suggested: structure = walls/roofs/floors, furniture = bed/bench/chest, machine = factory things later.
- First recipe he wants: a bushcraft lean-to shelter. He likes The Forest's way: place the ghost, bring materials in one by one.
- He believes a Valheim-style modular building system "definitely needs to exist", plus furniture inside.

Lead's position given (he has not answered): pre-made camp pieces first (ghost with slots, filled piece by piece), modular later on the same slot mechanism once processed wood exists. Lean-to in 3 stages: back wall of 3 x 2 m trunk lengths + 4 branch stakes; roof of 9 thin poles + ~12 boughs (new materials: young tree, living spruce); snow shovelled on top. Scan radius measured from the ghost.

**Why:** makes the trunk drag matter, removes inventory shuffling, one rule from ground to chest to vehicle.

**How to apply:** do not brief coders until he says build. Open questions put to him: are thin trees + boughs OK as new materials or stage 1 only; does he want a picture of the stages first (he usually wants visuals, see [[cards-need-visuals]]). Related: [[inventory-and-campfire]], [[fuel-day-clock-big-rounds]], [[need-loop-automation-late]].

**Update 12-11 ~10:40:** he saw the 3-stage side-view picture and picked "wall only first" (stage 1: 3 x 2 m trunk lengths + 4 branch stakes). Roof (poles + boughs) comes after, if dragging logs into the ghost feels good. Lead presented the build plan (CAMP-1) and waits for his yes before briefing; planned for Coder 3 after survival/trunk5.

**Update 12-11 afternoon:** director said yes to building the "cut the trunk in two where you stand" length cut now, ahead of the wall (CUT-1, Coder 3, after survival/trunk7). The wall ghost, stakes and fire wood slots (CAMP-1) are still NOT approved to build.
