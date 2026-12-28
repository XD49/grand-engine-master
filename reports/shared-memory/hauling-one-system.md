---
name: hauling-one-system
description: 28 Dec DECIDED - enemy bodies can be hauled home for something no field loot gives; dragging, wood, bodies and the later sledge are ONE hauling system
metadata:
  type: project
---

**28 Dec DECIDED (director).** He asked whether dead enemies could be hauled or only looted. Lead proposed both; he answered: "yes I agree that hauling body home give seomthing spacial that no loot can give.. I like the idea.. so should have same dragging and later putting wood or enemy in the sleight should all translate as the same system player can easily understand".

- Loot on the spot always works and stays the normal way.
- Hauling a body home to the bench gives something special that no field loot gives (what exactly: not designed yet).
- ONE hauling system: dragging a log, dragging a body, and later loading wood or a body on a sledge all work the same way, so the player learns it once.

Lead's proposals, not yet confirmed by him: only small machines can be dragged, big ones are stripped where they fall; the cost is exposure (slow, hands full, drag trail, night hauler and scavengers want the same body); bodies must sleep like cold wood for frame time.

**Why:** fits bodies-stay and the night hauler ([[story-holy-foundry]]), and reuses log hauling ([[wood-and-building-rules-12-18]], [[inventory-direction-12-16]]).

**How to apply:** not in the first crafting slice; it comes after the bench, the parts list and machine drops exist. When hauling code is touched, build it as one carrier rule for any big item, never a wood-only or body-only path. Keep loot on the spot good enough so hauling never becomes a chore ([[design-frame-factorio-helldivers]]).

**28 Dec, later (director):** "agree.. hauling is a system.. later we do it with rocks. iron ore.. and many stuffs.. in the end it turn into Factorio style material processing later and all hauling is automatic later.. please consider optimization since the current state". So: the same hauling system later carries rocks, iron ore and many materials, and ends as Factorio-style processing with automatic hauling. OPTIMISATION IS A REQUIREMENT FROM NOW: the laptop already runs 37-40 ms a frame with ~1,180 loose wood pieces (wood work = 18-20 ms). Lead rules for coders (Lead interpretation): every haulable item must be able to sleep when nothing touches it; counts must scale to thousands (resting items as cheap data, a real physics body only while held, moving or near the player); no per-frame loop over all items; one item rule for wood, bodies, rocks, ore.
