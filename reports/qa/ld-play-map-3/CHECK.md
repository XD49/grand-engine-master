# Check: LD-PLAY-MAP-3, the dry way to each sleeper

**PASS WITH NOTES.** The count is right, and the weak points come first. The maps of seeds 2 and 3 do not fit the game as it is now, and the "ok" of the rule is weaker than it looks.

Checked at `b7132637a`: the page, the three maps, both lists, the nine ways, both scripts and the five correction lines. I ran `dry1.py` again on all 40 seeds for both lists: all 240 rows are the same. I also counted the open water on the straight lines with a script of my own: 46 of 120 on both lists. Not played, and I did not run Unity.

1. **The maps of seeds 2 and 3 show a crash that the game does not have yet.** They use the new crash places. The play branch (`8ca10b18a`, `first_sleepers.txt`) still has the crash at (8, -130) on both seeds, and other sleepers. The page says "the new ones" in its first lines. But each map says "On the land the game has today", and the points file says "the land the game's crash world runs on". A tester who opens seed 2 or 3 today gets a wrong map. Seed 1 is right.
2. **The 3 m margin is smaller than the error the page names.** Weak point 5 says the edges are up to 5 m off the game's. Yet "dry" in the rule means 3 m from open water. So "ok" does not prove a dry way in the game. I counted the new list again with 8 m:

| Margin to open water | Fail part 1 |
|---|---|
| 3 m (the page) | 5 of 120 |
| 8 m (3 m and the 5 m error) | **8 of 120** |

   The three more are seed 10 place 3 (110 m longer), seed 12 place 2 (81) and seed 19 place 1 (178).
3. **"5 cm of ice counts as dry" is for an empty pack.** By the ice rule in SYS-ENV-1 (lines 104 to 107) he needs 4.8 cm empty and 7.2 cm with a full pack. It matters little today: the thinnest ice on any of the 75 ways with ice is 7.0 cm (seed 31, place 3). It matters more if the pond edge becomes 6 cm, as SYS-ENV-1 plans.
4. **Three answers have no list or script.** They are the 91 far places with 13 over open water, the 413 beat things, and "the walks are not checked". I could not repeat them. The two crash distances (10 m on seed 12, 12 m on seed 20) are right.
5. **"The bot walked straight" is only its first run.** After that it walked the bank and crossed on ice 15 m to the west (`STEP-3_walk_gate.md`). Weak points 6 and 7 are about that later walk.

**On your proposal, facts only:**
- Part 1 alone misses seed 1, place 1, as you say: 365 m dry against 361 m straight.
- Part 1 picks another place. It does not bend the land, so it does not break the rule against hand-made plans.
- The shortest dry way can be steep. For seed 1, place 1 it climbs 35 degrees at its steepest. A way that also avoids steep ground is more than 50 m longer on 11 places, as the page says.

**Holds up:** all nine ways have 0 m of open water and stay 15 m clear of it. Lengths, metres on ice, heights and minutes match the points file. The maps show the same numbers as the page. The five older pages now carry a correction line. The page says on its first line which land it is.

**For the Lead:**
- Your note says "LD's sheet wrong" (park, add 125). The sheet's way was dry; it did not say that the straight line is not.
- Open for you: part 2 of the rule, the margin, and new places for those that fail.

**Not proved:** that anybody can walk these ways in the game, rocks on the way, and the minutes. The page says all three.
