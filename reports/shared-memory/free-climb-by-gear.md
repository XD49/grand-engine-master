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
3 Jan, director on climbing (item D): "I thought i asked last time was that when i walk up the berm.. i dont go and climb... so we raise the angle we can walk... which i think this is the right feel.. so what is the problem ??" = the raised angle (climb.from_deg 60) is RIGHT and stays; do not offer to lower it again. His "I feel like i lose the ability to climb" is unexplained: Coder 2 asked for the exact facts (walk limit, 42-60, above 60, ledge climb, refusals in his log); Lead asked him what he tried to climb.
**3 Jan 2027, director explains his lost climbing: "Climbing.. I think it is because I cant ledge climb on the wall i built.. 1 high. or two high.. I cant climb up the wall.. i can only climb up the one floor i place and cant remove"** = the fault is the Space ledge climb failing on built walls (1 and 2 blocks high); a placed floor works. Not the slope angle. Ordered from Coder 6: diagnose (table piece/height/climbs/reason) then mend behind climb.ledge_on_built; no raising of the bare-hand ledge height without asking him.
3 Jan, Coder 2 read (not run): climb.from_deg 42->60 on 28 Dec also turned bare-hand slope climbing OFF everywhere (Able = Gear OR (slopes on AND NOT WalksSlopes)); no gear exists in Survival_Loop. Today bare hands: walk to 60 (slowed from 42), over 60 nothing; ledge climb needs face 75+ deg, top 0.7-3.2 m, top depth 0.4 m, headroom 1.2 m. GAP: faces 60-75 deg neither walked nor climbed. Told to the director; offer = give bare hands back on 60-75 by separating the two rules (berms still never start a climb). His answer pending. Passed to Coder 6.
**3 Jan 2027, DECIDED (director): "No bare hand climb at 60-75. Degree. Only allow ledge climbing that i have ask for. This will make climbing feel satisfied"** = bare hands: walk to 60 deg, ledge climb on Space (face 75+ deg, top in reach), NOTHING else; the 60-75 gap is on purpose and stays; bare-hand slope climbing stays off. Do not offer it again. Free climbing comes only with gear (not built). Open work: ledge climb onto built walls (Coder 6).
