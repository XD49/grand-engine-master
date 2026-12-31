---
name: gathering-rules-12-16
description: 12-16 agreed gathering rules: three ways by size, tap/hold pick-up, trees never come back (plenty to spare, edge slowly retreats), wind drops twigs and branches, snow does NOT hide gatherables unless a prototype feels good
metadata:
  type: project
---

Director, 16 Dec 2026: "I agree to all. Only some notes."

Agreed:
- Three ways to gather by size: small = pick up into the inventory; medium = work it (punch, chop, strike) and it falls into pieces; big = haul.
- Tap the key = take one; hold = take everything of that kind within arm's reach.
- **Trees never come back.** His condition: there must be PLENTY to spare; it should only slowly feel that the nearby trees are further away because we used them. The only answer is to go out and find more resources.
- Twigs and branches appear around the starter area when the wind blows (wind brings down deadfall; only where trees still stand was the Lead's detail).
- No markers; things lie where nature puts them ([[item-sheet-decisions]]).

NOT agreed:
- **Snow hiding gatherable things: NO for now.** "I don't think we should have snow hide things for gathering. Or if we want, we have to prototype this feel first." Do not build or brief it; only as a prototype if he asks.

**Why:** scarcity should arrive slowly and by the player's own use, never as a sudden wall; hidden items risk feeling like a chore.

**How to apply:** tree counts in the bowl are a balance dial set generous; never propose regrowth. Related: [[inventory-direction-12-16]], [[crafting-mechanic-12-16]], [[exploration-design-talk-12-16]].

**12-17, director, from his first LOOP-C play (tier 0):** branches and twigs must lie around the area GENERALLY, so "we can always walk a bit out and grab twigs and branches; it is always around you, just that there are many under the trees". Ordered: thin general scatter + denser under trees, live densities, both in the test scene (Coder 2) and the river-land camp (Coder 4).

**Revised 12-18:** director now says sticks and rocks must regenerate and "at the end trees have to grow back too" (long world must not run dry). See [[thaw-siege-design]].

**31 Dec 2026 DECIDED (director, "I like your proposal"):** a NARROW despawn rule: wood under a dead tree that he never touched, above the tree's stock (22), is removed while out of sight; NOTHING he touched, dropped, cut or hauled ever vanishes (one long world: a stockpile must never disappear). Ordered at the office after its extra-wood mend (deadfall-1: trees laid their 22 again after every load, no limit). No general despawning; too many things is solved by ceilings at the source and putting far ground away.
**Minutes later, WITHDRAWN by the Lead (told to him):** the office showed the removal rule is not needed and would be unsafe: with the mend a tree stops at its stock, and in an OLD save a stick he dropped cannot be told from one the tree laid, so a rule could take his own wood. Instead (office, Deadfall.cs only): at the first load of an old save the tree counts the wood under it as its own and lays none extra; nothing is ever removed. No removal rule was ordered. OPEN: his question "is 22-24 the 0.6 less wood I asked" - no record at home, asked the office.
**31 Dec, his answer:** "I ask for less stick lying on the ground. For about 0.6 of that playtest." -> lying sticks in the start forest = about 0.6 of what he played (forest play, before joint-14). It was never ordered: the Lead had only the 30 Dec line "20 sticks under 1 tree ... too much" ([[placement-system]]) and no number. The dead trees' stock of 22 is NOT that reduction. Ordered at the office 31 Dec (rows; Lead's pick stock 22 -> 13; count before/after per hectare). Lesson: a number he gives in passing must become an order the same day.
**CORRECTION, same hour (office found it):** he DID give a number before: 30 Dec, "we can reduce the number of stick laying around abit. Around 0.7 of the current rate", sent by the Lead's own mail 20261230-095125 and built: forests.csv row dead_tree, litter_stick_rate 0.7, litter_cap_tree 3, in the trunk since joint-13. It missed a SECOND source: the 46 dead trees round the wreck get wood from Deadfall.cs (13 Dec, stock 22 a tree), never capped. Now ordered: wreck trees follow the same row, total within 100 m of the wreck = about 0.6 of his 30 Dec forest play; first night's firewood must stay plenty. Lesson for the Lead: the 0.7 was in my mail but not in memory, so I told him "no record": save every number he gives to memory, not only to the mail.
