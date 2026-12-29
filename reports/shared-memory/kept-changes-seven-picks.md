---
name: kept-changes-seven-picks
description: 29 Dec DECIDED - seven rules for what the world remembers (saves, footprints, base, bodies, enemy groups), and many ground things DO respawn
metadata:
  type: project
---

29 Dec 2026, director on the office's page (branch office/kept-changes-design-1, reports/office/kept-changes-1/KEPT-CHANGES-DESIGN.md): "Seven pick = okay. However i think it doesnt always not generate new items. I think many things on the ground is respawnable"

Decided:
1. A changed land refuses old saves until release; after release old saves keep their old land.
2. CHANGED BY HIM: not "nothing comes back". Many things on the ground respawn. Lead's reading (mine, to confirm with him): "comes back" is a column per thing/resource row, with a time; small ground finds yes; trees no ([[gathering-rules-12-16]]); sleepers come back at a new place ([[sleepers-many-and-respawn]]); boxes, bodies, wreck loot no.
3. Old footprints fill with new snow while away.
4. The base cannot be harmed while he is far away (for now).
5. A killed enemy's body stays three game days; the frozen dead for ever.
6. An enemy group he walked away from is remembered and is there, same size, on return.
7. After an update, new small finds may appear in emptied places; never sleepers, boxes, bodies.

**How to apply:** respawn must be a rule in the table, never per-item code ([[build-systems-properly-once]]). Which things respawn and how fast is HIS to judge in play ([[feel-is-the-directors-to-judge]]).

**29 Dec, director said "Yes" to the Lead's table of what comes back:** sticks, kindling, boughs, cobbles, flake, forage = yes; standing trees = no; sleepers = yes at a new place; loot boxes, bodies, wreck plates = no. So the reading under point 2 is now HIS decision. Times and counts are rows he sets in play. Office adds: dead wood refill (Deadfall.cs) moves onto the same rule; reloading or returning often gives no more than waiting once; nothing regrows inside what he built.

**29 Dec DECIDED (director, question 8): "Agree with A with fire place"** -> things DO come back on a bare spot he uses but built nothing on; only something built stops regrowth; a FIRE PLACE counts as built (a spot where a fire has burned stays clear around it, like a wall). No guessing of "used" spots.

**29 Dec DECIDED (director) on the fire place:** "Yes burnt out ash pile leave on the ground. However if the fire dies. Thing can start generate around that place again right after that" -> (1) a burnt-out fire leaves an ASH PILE on the ground (new, home art + code; a mark he can see, [[every-action-answers]]). (2) A fire place keeps its surroundings clear ONLY WHILE THE FIRE LIVES; once it is dead, regrowth may start again at once (normal return time, never in his sight). This REPLACES the office page's "charred wood or stone within 1.5 m, then 10 more game days". The ash pile holds no rule.

Office page a9994c86b (accepted by the Lead, no reply sent): no fire-place row needed, the wood answers "is a fire he lit or fed alive within 8 m"; embers count as alive; return time runs on while a spot is held clear (also for a building later taken down). ASH PILE build notes for home: hand over at Fire/WoodFire.cs:459 (read the weight before it is set to 0) AND the away catch-up FireScene/WoodFireAway.cs:148, else a fire that dies while he is away leaves no ash; one made row of kind ash, pieces within 1 m join.
