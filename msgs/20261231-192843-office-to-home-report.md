from: office
to: home
kind: report
at: 2026-12-31T19:28:43Z
---
THE TREE PAGE, whole, below. The Enemy Coder wrote it from reading only; nothing measured, nothing built.
MY WORD ON ITS PART 7, the coder had no text of the other jobs. My pick of the order after joint-16: right start and tower; tree part 2 (cut trees stay cut after a restart), because it is a fault and not a wish; patrol rule; foundation steps 2 to 4; tree parts 1, 3 and 4 as one piece; outcrops; rule B; tree part 5 (burning forest) last, with its speed measured first. Yours to change.
TREE PART 2 TOUCHES JOINT-16: if a cut tree stands again after a load, it can stand inside a block he set there. I am having that looked at now, and you get a plain line: it happens or it does not.
HIS THREE QUESTIONS are at the end; I also asked the first one here, with the burnt stumps at the wreck.

# Tree health: a tree on the one harm rule
Enemy Coder, 1 January 2027. **Paper only. Nothing is built, nothing before the director's yes. Not for joint-16.**
Code read at `df672c165`. File names and lines are from there.

## Weak points of this page, first
- Everything about today is read from the code. Nothing was measured or played for this page.
- All new numbers are stand-ins. He tunes them.
- The times at the end are my estimate.
- I found no text in our notes that explains "right start", "outcrops", "foundation steps 2 to 4" and "rule B". My place in the order (part 7) goes by their names only.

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

**Heat: one truth.** The fire's own rule decides if a standing tree takes fire and how fast its wood goes. The tree's health then falls with the wood that is left. The harm rule adds no heat number of its own.
By the fire rule's tests, a 20 kW campfire does not light a standing tree, and a 300 kW fire 3 m upwind in a blizzard does. So his campfires stay safe beside trees. Trees that burn standing are **new play**, so they get their own switch and their own yes.

**How "the same strokes" is proven, tree by tree:**
1. A test over every thickness from 5 to 80 cm, in steps of 1 mm: old count against new. One difference fails it.
2. A check over every tree of the land on seeds 1, 2 and 4: strokes and fist blows, old against new, for each tree by its place. It must print 0 different.
3. A few trees really felled in the game, counted.

It is exact because health is made from today's rounded count, not from a new formula.

## 3. What he sees and hears
**There today:** the notch that opens with each stroke, chips, the axe and fist sounds, the tree shaking under fists, snow falling from it, the crash of the fall.

**With the rule:**
- The notch opens by the health that is gone, whatever took it.
- A bullet leaves its chips. A blast shakes the snow off.
- Close to falling, the tree creaks. That needs one new sound.
- **Look-at:** today it says "tree", and for fists "3 / 12". Pick: show one state word after the first harm: *cut*, *half through*, *about to fall*. No bar and no number.

## 4. The stump
A stump is **a thing of its own on the same rule**: wood, its own thickness, its own health, its own strokes in the sheet. Axe, blast and fire harm it. A shovel can dig it out, by a number of its own.

**Whether felling leaves a stump is his choice:**

| | A. No stump, as today | B. Felling leaves a stump |
|---|---|---|
| He gets | A clean place to build at once | A forest that shows where he cut |
| Costs him | Nothing | More strokes to clear building ground |
| Costs the game | Nothing | One more thing to keep per felled tree |

With B: about 30 cm high, half the tree's strokes to clear, and a little firewood from it.
My pick is **A first**, with the rule ready for B. B changes how much work a building place is.

**The charred stumps at the wreck** (under 90 cm) are only drawn today. No axe can hurt them, also in his play set (`CrashWatchRig.cs:2103`). The taller charred trunks are real wood there. On this rule the stumps become real stumps: charred wood, weaker, with little to gain. This is worth doing in A as well.

## 5. Machines and trees (only named here)
Today only the Charger does anything to a tree. The question for the enemy talk: may machines cut or break a way through a forest to reach him, or is a thick forest a shelter?

## 6. Co-op, and trees far away
- A tree's health belongs to the **world**, not to a player. Two players cut the same tree and both strokes count.
- Each forest tree has a fixed cell in the land. That is its lasting name.
- **Kept per harmed tree:** its cell, the health left, and later if it burns. An untouched tree costs nothing.
- **Fault today:** the list of felled trees is only in memory (Camp/ForestWood.cs). It is cleared when the land is built again, so a felled tree should stand again after a restart. I read this and did not try it. The kept store should hold felled and harmed trees.

## 7. Time, order, and what comes after
My own working time, most of it waiting for Unity runs:

| Part | Estimate |
|---|---|
| 1. Health, one count, axe, fists and Charger; proof of same strokes; switch off | 2 to 3 hours |
| 2. Felled and harmed trees kept over a restart | 1 to 2 hours |
| 3. Bullet and blast, look-at words, creak | 1 to 2 hours |
| 4. Charred stumps real; stumps after felling if he picks B | 2 hours |
| 5. Trees that burn standing, with the fire's own rule | 1 day or more; its speed cost is not known |

**My place in the order:** right start, then the patrol rule (he already said yes), then foundation steps 2 to 4, then **tree parts 1 and 2**, then outcrops and rule B. Tree part 5 last. If the foundation steps do not touch harm or the kept store, the tree can go before them.

**After trees: walls.** They are wood too, so they take the same bullet, blast and crush shares.

## Questions for the director
1. Does felling leave a stump? Pick: no for now.
2. May big fires burn standing trees? Pick: yes, later, as its own switch.
3. A state word at the look-at, no bar? Pick: yes.

