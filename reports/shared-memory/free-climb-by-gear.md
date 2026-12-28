---
name: free-climb-by-gear
description: 12-22 DECIDED - free climbing at any angle is unlocked by climbing gear, not from the start; bare hands keep walk/hands/ledge limits
metadata:
  type: project
---

Director, 2026-12-22: "Unlock by gear." Free climbing on any angle (Breath of the Wild style) is unlocked by climbing gear, not available from the start.

- Bare hands: walk to 42 deg, hands on ground 42-50 (MoveSettings handsFromDeg/handsToDeg), ledge climbs up to reach (ANIM-2). Steeper = refused.
- With climbing gear: free climb on rock at any angle, paid in stamina; cold and wind drain it faster (Lead's proposal, he agreed to the gear unlock; the stamina/cold detail and "ice and loose snow stay refused until a later tool" are the Lead's proposal, not separately confirmed).
- Fact behind it: terrain grid is 0.5 m cells, so terrain steps are 63-80 deg slopes, dead ends without gear.

**Why:** keeps "going up is the objective" and gated places ([[going-up-is-the-objective]]), makes gear a big moment, early game stays harsh ([[playground-verdict-12-16]]).
**How to apply:** not built yet; needs a plan and his yes before building (after ANIM-2). Keep climb limits as live settings/profiles. See [[animation-redo-mixamo]].

**12-22 DECIDED (director):** "we should be able to climb to 60 degree from the start and gear make it higher". Bare hands climb slopes/faces up to 60 deg from the start; gear needed above 60. The crawl is removed; one climbing language. (60 kept as a live setting.)

**12-23 DECIDED (director):** "when we ran out of stamina we should fall not slide down, so we can take fall damage from that." Ordered from Coder 6: walls/steep faces = free fall with normal fall damage; 42-60 slopes = tumble with damage by height lost (Lead ruling, live switch); no gear catch at zero stamina; a warning before stamina runs out.

**12-23 DECIDED:** "Yes. Agree." to the stamina-out rules above; shown by CLIPS first ("Try the clip first"), ragdoll = later playground test, not ordered. Five Mixamo clips fetched into Coder 6 worktree Singles_14/fall1/ (Prone Roll, Falling To Roll, Falling Flat Impact, Getting Up Prone, Getting Up B).
