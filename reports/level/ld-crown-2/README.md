# LD-CROWN-2: closing the top, finer ground or cliff pieces

Counted on seed 1 of the 12 km land, with the Level Designer's tools. It is not the game's land. Nothing is built. 26 December 2026.

**Faults first:**

- **One seed only.** The other 49 tops are not measured.
- The cost in the game is read from the coders' code, not tested. A coder should confirm it.
- The pieces are counted, not placed. That a ring of them closes the top is reasoned, not tested.

**The problem.** The land keeps one height for each 9.8 m. On that, bare hands get past the cliff band. They hold up to 60 degrees, and the game lets them stay on up to 61.

## My pick: finer ground, set by rule

| | Finer ground at the top | Cliff pieces on the land |
|---|---|---|
| Closes the top | **Deep dip: yes.** Dip B: only on very fine ground | Yes on both, if no gap is left |
| How much | One square, 440 m across | About 110 pieces, 10 m wide each |
| Looks | One rock with the mountain, but smooth | Sharp rock near by. The joins must be hidden |
| Climbing gear | Works, it is ground like any other | The code seems to allow it. Not tested |

**Cost in my tools**

- **Finer ground:** 33,000 more heights on a land of 1.7 million, about 2 %. My walk, rail and sight tools read one even grid, so they need the ring marked as closed. That is a small change.
- Making the whole land that fine would be 16 times the heights. I would not.
- **Pieces:** a rule to seat them, and the same closed ring in my tools.

**What the game would need**

- **Finer ground:** the game already draws the ground near the player with one height for each 0.5 m. It also has a rule for cliff bands on valley walls. So the band can be one more term in the height rule. **No new models.** The far land is drawn coarser, so from far away the band may look softer.
- **Pieces:** models from Art, about 110 placed on each seed, and a check that no gap is left. The ground rises and falls along the ring: from one piece to the next it is 1 m in the middle, and 20 m at worst. So a few pieces must be much taller. A top 25 m over the ground needs a piece 13 to 14 m deep on the middle spot. On 4 to 7 spots even 60 m is not deep enough.

**Pieces can still come later,** as Art's rock on top of the finer ground. Then they are only for looks, and a gap does no harm.

## What it means for the dip

Ways to lay the grid where bare hands reach the top:

| One height for each | Deep dip, up to 60° | Deep dip, up to 61° | Dip B, up to 60° | Dip B, up to 61° |
|---|---|---|---|---|
| 1.2 m | 0 of 4 | 0 of 4 | 0 of 4 | 0 of 4 |
| 1.8 m | 0 of 9 | 0 of 9 | 0 of 9 | 0 of 9 |
| **2.45 m** | **0 of 16** | **0 of 16** | 0 of 16 | **5 of 16** |
| 3.7 m | 0 of 36 | 0 of 36 | 2 of 36 | 17 of 36 |
| 4.9 m | 4 of 16 | 4 of 16 | 4 of 16 | 8 of 16 |
| 9.8 m, today | 16 of 16 | 16 of 16 | 12 of 16 | 14 of 16 |

- **The deep dip is safe at 2.45 m,** even if the hands could hold 65 degrees.
- **Dip B needs 1.8 m or finer.** The game's own 0.5 m would do. But at 65 degrees dip B is open on every grid, so it has little room.
- With pieces the dip makes almost no difference: 107 pieces for the deep dip, 111 for dip B.

This supports the deep dip. It does not rule out dip B.

The band itself is the one drawn in [LD-CROWN-1](../ld-crown-1/README.md). Tool: `tools/level/ld_gen8/crown_ways.py`. All counts are in `numbers.json`.
