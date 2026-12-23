# Coder 3: WORLD-CW-13a, the cleared zone round the crash (12-22)

Switch still OFF on disk. Code only in `_Survival/CrashWatch/`. No rule changed.

## Gaps first
- It is not done in generation. The trees are planted by Camp, Loop and Night code, which I may not edit. My rig takes each tree away as it appears inside the zone (checked 4 times a second) and stands a charred piece in its place. The result on screen is the same; a real generation exclusion needs a grant in those folders.
- With the zone on, the probe found NO tree he can fell anywhere it looked: the wake spot, the hull and six stops 150 m out, on all three seeds. Today's fellable trees are only planted near the start. So "trees are the day-two resource" has no trees yet outside the zone. The land's drawn scatter trees (66 to 83 in view) cannot be felled by anything.
- The trip proof therefore runs to the zone's edge (the nearest a tree could stand), not to a real tree.
- The charred pieces are a stand-in: the normal tree shapes cut short or laid flat, in a flat black material. No Art piece. Listed below.
- Striking a charred stump or snag gives no answer (no sound, no word). The "every action answers" rule is not met there.
- The 21:00 trip is close: he goes down 21 to 33 m short of the pile on the way back. A player who cuts the felling short would make it. See the radius note.
- Deadfall may still drop loose branches where zone trees stood. Not counted this round.
- Axe-cut wreck pieces: checked by reading the cut rule only, not by a run.

## The radius, in two lines
90 m from the wake spot, every crash fire and the hull fire: at the evening's -15.6 a run to the edge, a 21 s felling and the run back empties the bar at 60 s and he goes down 92 s in, before he is home.
From 23:00 he goes down 67 s in, still 73 to 78 m out; in the blizzard he goes down at the tree; a wreck trip costs 3 to 15 warmth, and no feed interval (70 to 140 s) fits a 92 s trip he does not survive.

Frank note: 90 m is the smallest radius that fails at 21:00 with a full felling. If the first hour must be safe from a player who runs and fells fast, 110 m is the honest number. It is the live setting `noTreeM` on the CrashWatch settings; `sightLineM` (6 m) keeps the line from the wake spot to the nose to low stumps only.

## What was built
- `CrashWatchSettings`: `noTreeM` 90, `sightLineM` 6.
- `CrashWatchRig`: every standing tree not yet struck inside the zone is removed from the axe's list and replaced by a charred stump (0.3 to 0.8 m), a leaning burnt snag (1.3 to 3 m) or, one in five thick ones, a flattened charred trunk. None is in the axe's list, none is wood: nothing can be taken from them.
- Probe `-cw15`: the tree count, the nearest fellable tree from the wake spot, the hull fire and the pile, and three running trips.

## Proof, three seeds
| | Seed 1 | Seed 2 | Seed 3 |
|---|---|---|---|
| Trees removed by the zone | 48 | 48 | 40 |
| Charred stumps / snags / flattened trunks | 18 / 26 / 4 | 28 / 17 / 3 | 19 / 14 / 7 |
| Fellable trees inside the zone | 0 | 0 | 0 |
| Nearest fellable tree from the hull, the wake spot | none found | none found | none found |
| Trip at 21:00 (100 m out, 21 s felling, back) | down at 92 s, 26 m from the pile | down at 92 s, 33 m | down at 92 s, 21 m |
| Trip at 23:00 | down at 67 s, 75 m out | 66 s, 78 m | 67 s, 73 m |
| Trip in the blizzard | down at the tree, 51 s | 50 s | 50 s |
| Fed hull night with the zone on: lowest warmth / health | 86 / 100 | 81 / 98 | 92 / 100 |
| Feeds missed / probe help | 0 / 0 | 0 / 0 | 0 / 0 |
The fed hull night is the same as CW-12 (lowest warmth then 91 / 74 / 92). The charred pieces did not block his way: one side-step on seed 1, solved by himself. No exceptions in any log.

## The axe on wreck pieces (your "allow it")
By the cut rule's code a cut makes two fresh pieces. So the two halves of a wreck piece are normal sticks: they lose the one-at-a-time flag and carry as an armful. Nothing changed. Not run in the game.

## Stand-in list
- Charred stump, burnt snag, flattened charred trunk: one look, "Charred wood (CW-13a stand-in)". Wanted from Art: a burnt, split, branchless look and a char texture.
- A dull knock sound and a word when the axe strikes charred wood.

Raw files: reports/world/crash-watcher/facts13a_seed1..3.txt (zone and trips), facts13a_night_seed1..3.txt (fed hull night).
