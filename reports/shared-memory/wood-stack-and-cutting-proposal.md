---
name: wood-stack-and-cutting-proposal
description: "12-12 wood stacking + cutting: design APPROVED by the director with changes (see bottom); build order needs his yes before building"
metadata:
  node_type: memory
  type: project
  originSessionId: 2da17efd-1013-4c13-8481-c8bcf09d0b83
  modified: 2026-12-12T00:08:30.030Z
---

Sat 12 Dec 2026, Lead proposal answering [[wood-and-tree-cutting-feedback]]. Status: presented in chat while the director slept; NOT approved. Nothing built.

1. Three sizes only: kindling (twigs+sticks as one armful), split log (~2 kg, feeding), round (~15 kg, long burn). The trunk is not a carried piece; it is the thing you cut.
2. Cutting = one cut per swing series at the marked ring: the trunk shows the next cut line (a notch ring) where you aim; each finished cut drops one round. Round + axe = 6 split logs in one action series. No free cut placement.
3. The stack is the reward: put a piece down next to an existing one and it snaps into a row (the hold bench ghost+snap, already working for 6 pieces). A stack is the store: no chest for wood. One tree = one visible stack about 2 m long, 1 m high.
4. Drying is where the stack stands: within reach of the fire's heat or under a roof it dries; in open snow it gets wet. Dry/wet shown by the wood itself (dark wet, pale dry, snow on top), no gauge.
5. Feeding from the stack: standing at the fire with a stack within ~4 m, one key takes the next piece (the proximity rule from [[proximity-crafting-and-camp]]).
6. Crosshair only while holding something throwable.

Cons the Lead named: fixed cut rings lose the freedom of cutting anywhere; snapping stacks is less physical than the physics hold he liked; 3 sizes means branches lose their own role (they become kindling).

**How to apply:** ask him for a yes/no per point when he wakes; depends on his A vs B hold choice ([[physics-hold-idea]]). Related: [[fire-v2-direction]], [[fuel-day-clock-big-rounds]].

**Director's answers, Sat 12 Dec 2026 afternoon (partly approved, still nothing built):**
- Fixed cut notches: OK.
- Feeding: he wants to place/throw wood into the fire himself; a direct "add wood" option as well is OK.
- Dragging the whole trunk: yes.
- Stick stays its own piece (also as a poker at a big bonfire).
- He asked "can't a whole log catch fire?": it can and does in the model (a trunk burns at about 130 kW); the Lead dropped "the trunk is not fuel".
- Not yet answered by him: stack snapping as the wood store, drying by where the stack stands, crosshair only when holding a throwable.
- Later the same day: YES to all three remaining points (stack snapping as the store, drying near fire / wet in open snow shown on the wood, crosshair only when holding a throwable). The whole proposal is now APPROVED IN DESIGN with his changes above. Build order presented by the Lead (carry into Fire2 -> stack snap -> cutting at notches + trunk drag -> drying -> direct add key); needs his yes before building.
- Build order APPROVED by the director (12-12): 1 finish carry bench + he approves the camera; 2 new carry into Fire2 (crosshair rule here); 3 stack snapping on the bench; 4 cutting at notches + trunk drag; 5 drying/wetting; 6 direct add-wood key. Coder 4 = steps 1-3, Coder 3 = step 5 after the ember fix (sketch first), step 4 = whoever is free.
- Drying APPROVED 12-12 (Coder 3 building from trunk 5da866ad): snow sits on wood as snow, melts in near heat, shaken off on pick-up; drying reach grows with fire size (campfire ~1.2 m, big fire ~5 m); a simple board as placeholder roof; a log by a campfire dries in ~5 play-minutes (20 was too long).
- Cutting numbers APPROVED 12-12 ~17:15: swings doubled (thick 40 cm tree ~180 swings, ~3 min; thin poles quick); thick trees realistic and big but rare near camp, more common in farther rings (his words: "so it spawn more in further rings"); near camp mostly thin poles. Lead calls: WoodFire density stays 500; Coder 3 adds axe = tool 5. Coder 3 builds CUT-1 (survival/cut-1) after the look fixes, the stress measurement and the cold-hurts sketch.
- **18 Dec:** the first-loop build had drifted (twig, stick, branch + burnt pieces + thin-dead pieces + logs). Director asked to recall, then said "wood go to what we agree". Ordered Coder 2: four pieces only = kindling (twigs, armful), stick, split log, round; branch removed; scatter gives kindling + sticks; burnt tree -> sticks; thin dead -> sticks + a few split logs; big tree -> rounds; round splits into 6 split logs. **How to apply:** check any new item list against this before building.
