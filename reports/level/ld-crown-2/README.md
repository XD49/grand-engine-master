# LD-CROWN-2: closing the top, finer ground or cliff pieces

Counted on seed 1 of the 12 km land, with the Level Designer's tools. It is not the game's land. Nothing is built. 26 December 2026.

**Decided by the director, 26 December: the deep dip.** Dip B is dropped, and this page covers the deep dip only.

**Faults first:**

- **One seed only.** The other 49 tops are not measured.
- The cost in the game is read from the coders' code, not tested. A coder should confirm it.
- The pieces are counted, not placed. That a ring of them closes the top is reasoned, not tested.

**The problem.** The land keeps one height for each 9.8 m. On that, bare hands get past the cliff band. They hold up to 60 degrees, and the game lets them stay on up to 61.

## My pick: finer ground, set by rule

| | Finer ground at the top | Cliff pieces on the land |
|---|---|---|
| Closes the top | **Yes,** on seed 1 | Yes, if no gap is left |
| How much | One square, 440 m across | About 110 pieces, 10 m wide each |
| Looks | One rock with the mountain, but smooth | Sharp rock near by. The joins must be hidden |
| Climbing gear | Works, it is ground like any other | The code seems to allow it. Not tested |

**Cost in my tools**

- **Finer ground:** 33,000 more heights on a land of 1.7 million, about 2 %. My walk, rail and sight tools read one even grid, so they need the ring marked as closed. That is a small change.
- Making the whole land that fine would be 16 times the heights. I would not.
- **Pieces:** a rule to seat them, and the same closed ring in my tools.

**What the game would need**

- **Finer ground:** the game already draws the ground near the player with one height for each 0.5 m. It also has a rule for cliff bands on valley walls: the steep side of the valley climbs in bands 28 m high, about a third of each a cliff (`Banded` in `ValleyMap.cs`, line 298, numbers in `TerrainSettings.cs`, lines 163 to 165, on the branch `survival/sleeper-1`). It is not the shelf bands on the giant, and not the older sheer face. So the band can be one more term in the height rule. **No new models.** The far land is drawn coarser, so from far away the band may look softer.
- **Pieces:** models from Art, about 110 placed on each seed, and a check that no gap is left. The ground rises and falls along the ring: from one piece to the next it is 1 m in the middle, and 20 m at worst. So a few pieces must be much taller. A top 25 m over the ground needs a piece 13 to 14 m deep on the middle spot. On 4 to 7 spots even 60 m is not deep enough.

**Pieces can still come later,** as Art's rock on top of the finer ground. Then they are only for looks, and a gap does no harm.

## How fine the ground must be

Ways to lay the grid where bare hands reach the top:

| One height for each | Hands hold 60° | Hands hold 61° |
|---|---|---|
| 1.2 m | 0 of 4 | 0 of 4 |
| 1.8 m | 0 of 9 | 0 of 9 |
| **2.45 m** | **0 of 16** | **0 of 16** |
| 3.7 m | 0 of 36 | 0 of 36 |
| 4.9 m | 4 of 16 | 4 of 16 |
| 9.8 m, today | 16 of 16 | 16 of 16 |

- **On seed 1 the deep dip is closed at 2.45 m,** even if the hands could hold 65 degrees. The other 49 tops are not measured, so this is not a rule for every land yet.
- The game's own 0.5 m is finer than that.
- With pieces, seed 1 needs 107.

The band itself is the one drawn in [LD-CROWN-1](../ld-crown-1/README.md). Tool: `tools/level/ld_gen8/crown_ways.py`. All counts are in `numbers.json`.
