from: office
to: home
kind: report
at: 2026-12-31T19:40:30Z
---
FOR CODER 3: THE FINAL TREE PAGE, whole; it replaces 192843. The director's answers are in it, and a part at the end on where it is easy to go wrong. From reading only, nothing measured. TWO NOTES FROM ME: the page may still say that felled trees are not kept; the mend is written here (ed9eb071d, not run yet), see 194006. And "stump and tree before a block": the refusal for a standing tree is asked of Fable for joint-16; the felled tree's own stump comes with your work. The Enemy Coder writes no tree code. Still open with him: the state word at the look-at.

# Tree health: a tree on the one harm rule
Enemy Coder, 1 January 2027. **Final version. Home's Coder 3 builds it. Nothing is built yet, and nothing of it is in joint-16.**
**Director's word (192834, "Yes to all 1 and 2"):** a felled tree leaves a stump he must take out, and the axe can take the burnt stumps at the wreck. Nothing in the world is only a picture.
**And (193441):** big fires may burn standing trees, later, behind their own switch, as the last part, with the speed measured first.
Code read at `df672c165`. File names and lines are from there.

## Weak points of this page, first
- Everything about today is read from the code. Nothing was measured or played for this page.
- All new numbers are stand-ins. He tunes them.
- The times at the end are my estimate.
- The fire part (2b) leans on a rule that has only run in tests. It has never run on our land in play.

## 1. What a tree is today
A tree has **no health**. It has a count of axe strokes: how many it has had, and how many it needs (`WoodAxe.Standing`: Swings, Need).

**Strokes needed** (`WoodCut.FellSwings`, Fire/WoodCut.cs:50) = 24 x (thickness / 40 cm) squared, rounded, never under 4:

| Thickness at the foot | 17 cm and thinner | 20 cm | 24 cm | 28 cm | 40 cm |
|---|---|---|---|---|---|
| Axe strokes | 4 | 6 | 9 | 12 | 24 |

**What hurts it:**

| Thing | Today |
|---|---|
| Axe | One stroke on the count (WoodAxe.cs:323) |
| Bare fists | A **second count** of their own, only for trees up to 16 cm (LoopRig.cs:278) |
| The "big tree" of the haul | A **third count** (LoopHaul.cs:121) |
| Charger running into it | Under 15 cm it falls at once. Thicker, it stops the Charger and stuns it, like a rock (SwarmBreaker.cs:279, :296) |
| Bullet | Chips and a knock. No harm (LoopGun.cs:1064) |
| Blast | I found nothing that harms a tree |
| Fire | Nothing, see below |

**Does fire burn standing trees today? No.** A rule for it is written: `Fire/ForestStand.cs`, with heat, embers and fire in the crowns. Only tests and editor checks call it. No game code does. `WoodAxe.cs:16-17` says it in words: these trees do not burn standing. A fire in play heats only wood that lies down.

**What felling leaves:** the tree falls in 1.6 s and becomes a trunk, a top pole, sticks and twigs. **No stump.** The land already has old "dead stumps" (about 8 in 100 of its trees, by the forest's numbers). To the axe each one is a tree with its own strokes.

## 2. The tree on the one harm rule
**One health per tree. One count for everything that hurts it.** The three counts of today become one.

- **Health** = the strokes today's formula gives x the harm of one axe stroke (30 today, `axe.damage`). A 20 cm tree: 6 x 30 = 180. A 40 cm tree: 24 x 30 = 720.
- **Material** is wood, from the materials sheet, so a share per kind of harm is one number there.
- **Size.** Today's strokes use the tree's real thickness. The drawn size is the same unless the looks sheet scales it. If he scales the drawing, his strokes would change if health followed it. My pick: health follows the real thickness, and a check reports any tree drawn at another size.
- **If `axe.damage` is tuned later,** a stronger axe fells in fewer strokes. That is what one rule means, but it is new: today that number does not touch trees.

| Harm | What it does to a tree | Stand-in |
|---|---|---|
| Cut (axe) | As today, stroke for stroke | full |
| Fists | As today: only thin trees, same number of blows | from today's formula |
| Bullet | Chips, and very little harm | 5 in 100 of the bullet's harm |
| Blast | Strong close by, fades with distance. Can fell | full |
| Crush (machines) | Thin trees fall as today. A thick one takes harm and still stuns the Charger | full |
| Heat | Not a share of harm. See below | none |

**Heat: one truth, and new work.** No rule in play sets a standing tree alight. Heat on a tree is the heat kind of this same harm rule, and it asks the fire's own rule. See 2b.

**How "the same strokes" is proven, tree by tree:**
1. A test over every thickness from 5 to 80 cm, in steps of 1 mm: old count against new. One difference fails it.
2. A check over every tree of the land on seeds 1, 2 and 4: strokes and fist blows, old against new, for each tree by its place. It must print 0 different.
3. A few trees really felled in the game, counted.

It is exact because health is made from today's rounded count, not from a new formula.

## 2b. Burning the forest (new work, its own hours)
He wants to be able to burn the forest. The direction he agreed on 12 December:
- Far from him each tree is **one burning thing**: unlit, burning, burnt. It spreads from tree to tree by distance and wind.
- Within about 15 m of a player the detailed fire runs, piece by piece.
- The two hand over **one number**: a tree 50 % burnt in the coarse rule goes on from 50 % in the detailed one.
- Flying embers are for later. Then only a strong fire in wind drops them. A normal campfire in calm stays safe.

**Is `Fire/ForestStand.cs` sound for this? Yes, as the coarse rule.** It has one record per tree with its wood left, crown and trunk apart. It spreads by touching crowns, distance and wind. Wet or snowy crowns do not catch. It already keeps the wood left as a number, so the 50 % is there to hand over.

**What is missing:**

| Missing | Why it matters |
|---|---|
| Nothing in the game calls it | It needs the land's trees, the wind, the snow and the live fires as input |
| A tree can be added but never taken out | A felled tree would burn on as a ghost |
| It walks through all its trees every half second | Fine for hundreds, not for a whole land. Only trees near a fire may be in it |
| No handover to the detailed fire | That fire knows only lying pieces. A standing trunk must become one |
| A burnt-through tree does not fall | It needs a moment to fall, and then leaves charred wood and a charred stump |
| It knows one player only | Co-op: "within 15 m" must mean any player |
| Nothing is saved, and nothing is said about fires he leaves behind | Pick: they burn on by the coarse rule, and the result is kept |
| Embers are on in it | They must be off at first, as he agreed |

**Not known: does it spread on our land?** Fire passes between crowns that touch (2 m) or to a tree downwind of a hot one. If our trees stand further apart, a forest will not burn from one end to the other. The first step is therefore a dry run: the rule over the real trees of three seeds, no pictures, just how many burn. He picks how eager it is after that.

**Health and fire:** a tree's health falls with the wood that is left. A half-burnt tree needs half the strokes.

## 3. What he sees and hears
**There today:** the notch that opens with each stroke, chips, the axe and fist sounds, the tree shaking under fists, snow falling from it, the crash of the fall.

**With the rule:**
- The notch opens by the health that is gone, whatever took it.
- A bullet leaves its chips. A blast shakes the snow off.
- Close to falling, the tree creaks. That needs one new sound.
- **Look-at:** today it says "tree", and for fists "3 / 12". Pick: show one state word after the first harm: *cut*, *half through*, *about to fall*. No bar and no number.

## 4. The stump
A stump is **a thing of its own on the same rule**: wood, its own thickness, its own health, its own strokes in the sheet. Axe, blast and fire harm it. A shovel can dig it out, by a number of its own.

**Felling leaves a stump: decided by the director.** He must take it out.
- **Stand-ins:** 30 cm high, as thick as the tree was at the foot, half the tree's strokes to take out, and a little firewood from it.
- **Building:** today the builder's code does not ask for trees or stumps (searched in Loop/Grid; not tried in play). That a tree or stump refuses its own square is only planned, on the ground-building page (`reports/office/grid-ground-1`). His foundation rule, stump out before a block, needs exactly that: before a block is set, one question to the list of trees and stumps.
- **The refused square should say why:** "stump in the way".
- **Kept in the save:** that the tree was felled, the stump's health left, and that it was taken out. Without the last one a stump would come back.

**The burnt stumps at the wreck: decided too, the axe takes them.** Today those under 90 cm are only drawn (`CrashWatchRig.cs:2103`). The taller burnt trunks are real wood in his play set. They become the same kind of stump: charred wood, weaker, with little to gain.
The broken stumps at the wreck are only drawn as well (`CrashLogs.cs:12`). By his word they become real too.

## 5. Machines and trees (only named here)
Today only the Charger does anything to a tree. The question for the enemy talk: may machines cut or break a way through a forest to reach him, or is a thick forest a shelter?

## 6. Co-op, and trees far away
- A tree's health belongs to the **world**, not to a player. Two players cut the same tree and both strokes count.
- Each forest tree has a fixed cell in the land. That is its lasting name.
- **Kept per harmed tree:** its cell, the health left, and later if it burns. An untouched tree costs nothing.
- **Fault today** (the Office Coder looks at it now)**:** the list of felled trees is only in memory (Camp/ForestWood.cs). It is cleared when the land is built again, so a felled tree should stand again after a restart. I read this and did not try it. The kept store should hold felled and harmed trees.

## 7. Time, order, and what comes after
I made these estimates for my own work, most of it waiting for Unity runs. Coder 3 may need other times:

| Part | Estimate |
|---|---|
| 1. Health, one count, axe, fists and Charger; proof of same strokes; switch off | 2 to 3 hours |
| 2. Felled and harmed trees and stumps kept over a restart | 1 to 2 hours, less what the Office Coder mends now |
| 3. Bullet and blast, look-at words, creak | 1 to 2 hours |
| 4. Stumps: after felling, burnt and broken ones at the wreck, building asks for them | 2 to 3 hours |
| 5a. Forest fire, dry run on three seeds, no pictures; the rule's speed cost measured | 2 hours |
| 5a2. Speed of many flames at once, measured in a test scene before anything goes into play | 1 to 2 hours |
| 5b. Forest fire in play by the coarse rule, simple flames, trees fall | 4 to 6 hours |
| 5c. Handover to the detailed fire within 15 m, saved | 3 to 5 hours |

5b starts only if the speed of 5a and 5a2 is good enough. Not in 5: how a burning forest should look; that is his to decide.

**The order (the Office Lead's):** right start and tower, tree part 2, patrol rule, foundation steps 2 to 4, tree parts 1, 3 and 4, outcrops, rule B, tree part 5 last. Parts 1 to 4 do not wait for the fire.

**After trees: walls.** They are wood too, so they take the same bullet, blast and crush shares.

## For Coder 3: where it is easy to go wrong
- **Rounding.** 30 is taken off per stroke until nothing is left. Compare with a small margin, or a tree may need one stroke more than today.
- **Fists.** One blow must take health / today's number of blows, not a fixed harm. Today axe and fist counts do not add up on the same tree. With one count they do, so a tree he first punched falls sooner to the axe. That is a small change he may notice.
- **`axe.damage` is also what the axe does to machines.** Tuning it for a fight now changes the trees too. A row of its own for one stroke on wood avoids that. My pick: its own row, 30.
- **A tree with a stroke in it stays real** when he walks off, others go back to pictures past 26 m (Camp/ForestWood.cs). A harmed tree must keep its health when it becomes a picture, or stay real as today.
- **Old forest stumps are already axe trees** with strokes of their own. A new stump should be the same kind of thing, not a second kind.
- **Switch off must equal today:** same strokes, same fist blows, no stump, same wood from each felled tree.
- **Files at the wreck:** the burnt stumps are in CrashWatchRig.cs. My hull change is in the same file (3 lines added, 1 removed) and goes first, with joint-16.

## Still open with the director
A state word at the look-at, no bar. Pick: yes.

