---
name: wood-and-tree-cutting-feedback
description: 12-12 director on tree cutting and wood handling: too complicated, not fun; no stacking/storing, always-on crosshair, pile overlaps, cutting has no guide or payoff; hauling OK
metadata:
  type: feedback
---

Sat 12 Dec, director (condensed from his words): tree cutting is "a bit too complicate too.. same as fire", and carrying, moving, drying, placing wood on the fire "doesnt feel fun yet".
- After cutting there is no way to organize wood: no pile to store it, no neat stack for drying; "we cant control it".
- Throwing wood into the fire needs a crosshair; it should probably be always on. He threw wood in the wrong place all the time.
- Wood on the campfire overlaps itself; much wood goes in but the fire is not bigger.
- Hauling is okay.
- Cutting into small pieces: UI/UX not great, maybe no guideline; and after all the cutting the wood pile barely grows, "so it feels bad".

**Why:** effort must show as a visible, growing, ordered result.
**How to apply:** crosshair + non-overlapping growing pile go into fire step 1; the cutting + stacking redesign is its own talk with him (Lead prepares a proposal, plan needs his yes). Related: [[fire-v2-direction]], [[proximity-crafting-and-camp]], [[discuss-before-fixing]].

**13 Dec, after playing cut-1 (cd748bb7) on the laptop:**
- Thin wood is OK now, do not change it. Felling the big tree may stay at 7-8 hits.
- Processing the felled big tree (cross cuts to rounds, splitting) is too slow at 7-8 hits per cut: make it "quicker a bit". Lead's number: 4-5 per cross cut, splitting by the same share (briefed to Coder 3).
- Remove the scroll wheel for the cut place: the ring snaps to the nearest useful length from where he points. One less key. (Lead's call: lengths count from the nearest end.)
- **Design point (his own words, compared with farming wood in Valheim):** the base he wants will need a great deal of wood, so wood must not be the scarce thing; "the needs should come from somewhere else". **How to apply:** do not create pressure by making wood slow or rare; put the pressure in other needs (cold, night, food, threats). Same line as [[fire-easy-juggling-hard]].
