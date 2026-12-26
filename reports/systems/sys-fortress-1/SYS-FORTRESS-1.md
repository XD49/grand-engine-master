# SYS-FORTRESS-1: what carries a fortress on 35 degrees

26 December 2026, Systems Designer, for Art and the Lead. A proposal on paper. Counted on Art's fortress of ART-COMPOUND-1. Nothing is built, and nothing was run in Unity.

![Three ways](SYS-FORTRESS-1_sheet.png)

**My pick: C. Keep Art's design, and make each pier of foundation blocks up to 4 m under the floor.** Ordinary posts carry only the last 4 m.

## Weak points first

1. **The director said the foundation block comes later.** C brings it forward for what the world builds. He must say yes. The player still gets it later.
2. **My length limit is not what fails here.** A pier is several columns side by side, and by SYS-POSTS-1 they tie each other. So Art's piers pass at 34 m. What fails my rule are 78 columns that stand alone, 63 of them longer than 8 m.
3. **C does not make a broken pier cheaper in itself.** If a whole top goes, as much falls as before, 104 blocks at worst. It works because almost nobody can get at the tops.
4. **A shot still reaches them.** I counted what the swarm can bite from the ground, not what a gun or a bomb can hit.
5. **I tried one fortress on one even slope.** The Level Designer's real land gives posts of up to 38 m. I did not run it there.
6. **The new pier places may stand in a doorway or on a way under the floor.** I did not check that. Art must.
7. **The boss's room is a separate fault and C does not mend it.** Its ceiling is 25 x 20 m, and a floor may reach 3 m.

## The three ways

| | As drawn | A. Lower terraces | B. Ties | **C. Foundation piers** |
|---|---|---|---|---|
| What it is | Piers of 2 x 3 posts | Floors only 7 m deep, one step after another | Beams between the piers, every 4 m | Piers of blocks, 4 m of post on top |
| Post blocks | 28,457 | about 13,200 | 28,457 | **6,267** |
| Other blocks added | 0 | 4,080 for walls between the steps | 4,052 beams | **20,708 foundation** |
| Longest post | 34 m | 12 m | 4 m to the next tie | **4 m** |
| Piers that can be bitten from the ground | all 264 | all | all 264 | **14 of 378** |
| One of those piers goes | usually 5 blocks fall, at worst 125 | not counted | at worst 129 | **usually none, at worst 9** |
| Triangles, cubes merged | 201,930 | not counted | more, not counted | **126,150** |
| What the design pays | nothing | all eight stations stand on 3 to 6 levels | beams everywhere under it | one new block |

**A. Lower terraces do not fit the stations.**

- The smallest station is 13 m deep and the melt house 35 m. On steps of 7 m every one is cut.
- The melt house would stand on 6 levels. Hot metal cannot run in a straight runner over that, and each step needs a stair.
- Steps of 12 m still cut every station in 2, the melt house in 4. The longest post is then 15 m.

**B. Ties do almost nothing.**

- Floors do not fall because a pier is long. They fall because a pier is gone, and the next pier's beam is still farther than 3 m from most of that floor.
- With ties the worst case is 129 blocks, not 125, because the beams come down too.
- If only the foot is bitten away it is no better: 163 blocks at worst without ties, 170 with them.

**C. Foundation, and not everywhere.**

- Filling the whole space under the floors would take 110,636 blocks. The piers take 20,708.
- A foundation block counts as ground, so length starts again on it. It also holds on bare rock.
- It does not cut the rock, so it keeps the 35 degree decision.
- It looks heavier and more poured. That fits the machines' side.
- A plain cube merges with its neighbours. That is where the saved triangles come from.

## The pier pattern matters too

This helps with or without foundation blocks.

| Piers | Post blocks | One pier gone: nothing falls | Usually | At worst |
|---|---|---|---|---|
| 2 x 3, every 6 m across and 5 m up the hill (as drawn) | 28,457 | 44 of 264 | 5 | 125 |
| 2 x 3, every 6 and 4 | 33,013 | 101 of 324 | 2 | 99 |
| 2 x 2, every 6 and 4 | 24,627 | 73 of 324 | 3 | 113 |
| 2 x 2, every 5 and 5 | 25,330 | 91 of 308 | 2 | 128 |
| **2 x 2, every 5 and 4 (my pick)** | **26,975** | **218 of 378** | **0** | **104** |
| 2 x 2, every 4 and 4 | 31,383 | 304 of 459 | 0 | 81 |

- **Thinner and closer beats thick and far.** The pick uses fewer posts than today, and most piers can go with nothing falling.
- **The worst cases are where piers have grown together** under a wall. Up to 71 columns are one lump. If a whole lump goes, up to 977 blocks fall as drawn and 799 with my pick. Nobody breaks 40 columns at once, but it shows where the weight hangs.

## What Art can do, in this order

1. Change the piers to 2 x 2, every 5 m across and 4 m up the hill. This needs no new block and no answer from the director.
2. If the director says yes: foundation blocks up to 4 m under the floor.
3. **Never one column alone.** Put a second one beside each of the 78, or a foundation block under it.
4. Check that no new pier stands in a doorway or a passage.

**If the director says no to the block:** keep posts, take step 1 and step 3. The fortress then stands by the rule. But every pier can be bitten.

**The compounds on gentle ground** have posts of 6 m typically and 17 m at worst. The same two rules serve them. I counted nothing there.

## Questions for the director

| # | Question | My pick | Weak side |
|---|---|---|---|
| 1 | **May the machines use the foundation block now, and the player later?** | Yes | He sees a block that he cannot make yet |
| 2 | **Can a foundation block be broken?** | No, not by the swarm. He may take his own away | A fortress cannot be brought down from below. He may miss that |

## How it was counted

- `python -B fortress_posts.py --piers` gives the pier table, `--found` gives C, and no option gives A and B as well.
- It reads Art's `fortress_v02/fortress.py` and changes nothing there. "Fall" means farther than 3 pieces from a hold, the rule in the game.
- The boss's ceiling is left out of the test, as in Art's own.
- My quicker test looks only near the cut. On 18 piers it gave the same number as Art's full test each time.
- "Can be bitten" means that the post part of a column starts 2 m or less above the ground under it.
- About 13,200 posts for A is 11,567 under the floors and 1,624 outside the wall.
