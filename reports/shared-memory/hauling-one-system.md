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

**28 Dec (director):** "please research how factorio did it in optimzation of the millions of item on the belt.. we should use the same system". Research (Factorio Friday Facts #176, 2017, and #421, 2024):
- Belt items have no stored position. A "transport line" (a run of joined belt pieces, up to ~100 tiles) holds one list of GAPS between items plus a gap at each end.
- Per tick a free-flowing line changes two numbers (the end gaps), whatever the item count. A blocked line changes the last non-zero gap, whose index is cached. Stated gain: about x50-100 on item movement, x5-10 expected overall (a development estimate).
- Lines are merged as long as possible; handing an item from one line to the next is the costly part.
- #421: idle things are switched off and woken by an event (roboports 1 ms -> 0.025 ms a tick); robots are updated every 20-60 ticks with drawing predicting between; read-only work runs on several threads.
- Not stated in the posts: how items are drawn, and the steps for adding or removing mid-line.
Lead's reading for our game: an item on a belt, in a pile or lying untouched is DATA on its carrier, never a physics body; only what the player holds, throws or stands next to is physical; idle things sleep and wake on an event; drawing is batched and only near the camera. Belts do not exist yet; the rule applies now to loose wood and loot.

**1 Jan 2027 ~22:58 (director): "I think currently the sledge doesnt work too.. can we discuss sledge interaction abit.."** Discussion opened. Lead said frankly he has not played or read the sledge code today (Loop/LoopHaul; office stand-in price 6 sticks + 2 cloth + 1 metal) and proposed: grab the rope and pull (slower, no weapon while pulling, drop at once to fight), load by carrying a thing to it or a key on a thing beside it, loaded things are data not physics, weight slows him, own packed trail makes it easier, materials on the sledge count at the bench within 5 m, bodies ride on it, co-op = one puller, world state. Nothing decided, nothing ordered; asked what fails for him today.
**1 Jan 2027 ~23:05 (director): "since the wood can be drag into places.. i want the interaction of dropping the log on to the sledge felt physical. And real. Can you propose that ? It should work with all rocks and ore too and even log that are smaller."** = REQUIREMENT: loading the sledge is a PHYSICAL drop, for every haulable (logs of any size, rocks, ore). Lead PROPOSAL given (not yet approved): the sledge has a real bed with low side rails; he drags or carries a thing over it and lets go; it falls with real physics, lands with a thud, the sledge dips; once it rests about a second it LOCKS to the sledge exactly where it landed (becomes data on the carrier, per the optimisation rule) so the pile looks as he built it and never jitters or falls while pulling; what does not land inside the rails rolls off; limit = space and weight (runners sink deeper, he slows); long logs overhang the back; unloading = take one piece off by hand (it wakes into physics) or TIP the sledge to dump the whole load tumbling out; small ore and rocks are real pieces too but lock faster; co-op: locked load is world state, the falling piece is owned by who dropped it. Risks told: pieces bouncing off = annoyance (answer: rails + a soft catch near the bed), frame cost of many loose pieces (answer: lock on rest), tuning time. Nothing ordered.
