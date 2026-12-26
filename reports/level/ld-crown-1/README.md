# LD-CROWN-1: the new top

Seed 1 of the 12 km land. Drawn by the Level Designer's tools, not from the game. 26 December 2026.

**Faults first:**

- **No land is built like this.** The cliff band is raised only in the picture. It is tested on seed 1 only.
- **The band cannot go into the land as it is drawn.** The land keeps one height for each 9.8 m. That is too coarse, and bare hands get through again. See the table below.
- **With dip B there is almost no room to spare.** The game's limit for bare hands is exactly 60 degrees. At 62 the top is open. The deep dip stays closed at 65.
- **Dip B is not the dip in the lands we count on.** All 50 lands, and the count of 24 daughters, have the deep dip. Choosing B means building the 50 lands again and counting again.
- The two answers of 26 December do not agree. At about 03:40 the director liked "the last version more", which is the deep dip. The card, answered later, says yes to dip B. The card still showed the older question.
- The rock is smooth and lumpy close up. That is Art's work later.

![The new top](new_top.png)

**The tower's light stands 60 m over the top.** That height is a guess, and it is the scale in both views. A man would be one thirtieth of it, too small to see here.

**The cliff band.** I went out from the top in 72 straight lines and took the highest unbroken piece of rock over 60 degrees near the foot of the band.

| Rock over 60 degrees | A quarter of the lines have less than | Middle line | A quarter have more than |
|---|---|---|---|
| Only inside the blue band | 32 m | 40 m | 57 m |
| Near the foot, from 24 m inside to 10 m outside | 35 m | 44 m | 80 m |

The second row is the higher one, because there the mountain itself falls away under the band. One line of the 72 crosses no rock over 60 degrees: it meets the cliff at a slant. Numbers like these change with the way of measuring. The Checker got 33 m in the middle inside the band, and 61 m with all steep rock near the foot.

A narrow ledge lies above the band. The top keeps its height, about 1,040 m over the start, and its shape. The crown inside the band is about 290 m across.

**Does it close the top?** Only on fine ground. On seed 1, bare hands (up to 60 degrees) reach the top without the band. With it:

| One height for each | Dip B | Deep dip |
|---|---|---|
| 2.45 m (the picture) | Closed | Closed |
| 4.9 m | Open in 1 of 4 ways to lay the grid | Open in 1 of 4 |
| **9.8 m (the land today)** | **Open in 12 of 16** | **Open in 16 of 16** |

So the band needs finer ground at the crown, or cliff pieces set on the land. Which one is not decided, and neither is built.

A higher band, 40 to 55 m, was tried first. It made the top a flat block, so it was dropped.

## Dip B beside the deep dip

![Two dips](two_dips.png)

**The Level Designer's pick: the deep dip.** The peak stands alone and reads as the highest place. With dip B the crest runs nearly level on both sides, and the top looks lower. The deep dip also needs no new count of the 24. The band is drawn the same way for both, but it closes better on the deep dip.

## Question for the director

**Dip B, or the deep dip?** Until there is an answer, nothing is built again.

Tool: `tools/level/ld_gen8/crown_draw.py`. `measure` prints the two tables.
