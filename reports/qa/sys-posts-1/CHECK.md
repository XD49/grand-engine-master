# Check: SYS-POSTS-1 mended, posts that stand in the ground

**PASS.** All eight notes are mended, in the page, the script and the picture.

Checked 26 Dec 2026: `4cde3d5e4`, the page, the picture and `posts.py` (run again). Park read to add 429.

1. **One small thing is left.** Weak point 2 and question 3 tell the director that long posts get weaker than the rule of 20 Dec. The ground does the same: on bare rock and ice the reach goes from 3 today to 1. Only the picture says "today it is 3 everywhere". Question 2 should say that this is a change too.

Holds up:
- The deepest floors are 10.1, 7.2 and 5.5 m in the table and the script, and 10 and about 7 m in the picture.
- The free foot keeps a 1 m wall at one piece and 3 sticks. The post sticks 24, 36 and 42 come out of the script.
- 16 of 36 pieces falling at reach 1 is said. So are the two columns side by side.
- A post that is not in the ground is now question 2, with the stricter way named.

Not proved: nothing was run in Unity. LD's count of 25, 35 and 45 degrees is still not on main.

---

## Older check

### Check: SYS-POSTS-1, posts that stand in the ground, and the foundation block later

**PASS WITH NOTES.** The rule fits the crumbling floor in most cases, but one table row is worked out wrongly and three effects of the rule are not said. Mend notes 1 to 4 before the director reads it.

Checked 26 Dec 2026: `1de6bc015`, the page, the picture and `posts.py` (run again). Code read at `399ce7671`. Park read to add 429. The three web pages were read by a subagent of mine.

1. **The "deepest floor" row does not use the page's own posts** (line 103, line 84, and the picture). It puts the last post at the very edge of the floor. The table row above it, the script and the picture put that post 1.5 m in from the edge. With the page's own layout a post passes 4 m at 10.1 m, 7.2 m and 5.5 m of floor for 25, 35 and 45 degrees, not 8.6, 5.7 and 4.0. The 35 degree panel shows the clash: a 6 m floor "works", and under it "deeper than 5.7 m, he must step the floor". The 25 degree panel says 8 m, the table 8.6 m.
2. **The rule changes every wall on flat ground, and the page does not say so** (lines 42 and 48). The post is the same 1 m wall piece he builds with today, and today it stands on the ground. If the lowest piece must sink at least 0.5 m, one piece gives a wall of 0.5 m or less. A 1 m wall then needs two pieces, so 6 sticks and not 3. If walls are meant to be excepted, the page must say it.
3. **"A weak post does not make a floor fall by itself" is not true at reach 1** (line 59). The page's own table has only 20 of 36 pieces held at reach 1. So when all four posts drop from 3 to 1, by digging (line 49) or by losing a tie (line 70), 16 pieces fall with no post broken. It holds for reach 2.
4. **The tie rule lets him walk round the length rule** (lines 70 and 71). A tie is any wall piece that joins two held posts, and a wall counts as tied. So two columns side by side are tied all the way up and keep reach 3 at any height. The long post then only costs double. The page does not say this.
5. **A decided rule gets narrower, and only question 3 hints at it.** On 20 Dec the director decided floors on any wall height and a 3 m reach (memory `floor-and-structure-decisions-12-20`). Today a single column of any height gives reach 3. Under this rule a lone column over 4 m gives 2, and over 8 m gives 1, on flat ground too. Line 71 says "any wall height stays true", which holds only for walls. The change should be told to the director as a change.
6. **A post that is not in the ground still holds 1 piece out** (line 44). The director said that a post must dig in "to be stable". This is a reading of his words and is not among the questions. Question 2 asks only about rock with a stone foot.
7. **Small: the ground at 25 degrees is frozen earth, not "earth, rubble"** (line 106). In the land settings the loop world uses, rubble starts at 30 degrees.
8. **Small: the reach over 3 pieces is shared by the floor, not by a post.** On a floor with one weak post beside good ones, the good posts still hold their part. The page gives numbers only for four equal posts.

Holds up:
- **The 42 degree rock line is right.** `TerrainGen.cs:342` with `LoopTerrainSettings.asset` makes rock from 42 and rubble from 30, so 35 degrees is rubble. The rock colour on the ground already begins at 36.
- Every number the script prints is on the page as printed. The counts 3 and 7 for a broken post agree with Coder 2's finding of 20 Dec.
- Reach 3, floor pieces held only sideways on one level, 3 sticks a wall piece, 2 a floor piece, 3 stones the slab: all as in `GridBuild.cs`.
- Dig and raise 2 m, and earth slumping over 55 degrees: as in the dig settings.
- "A square is refused above about 10 to 15 degrees" is right: 10.4 degrees with the slope across the corners, 14.6 along the side.
- 76 cubic metres, about 600 stones, 33 degrees for digging flat and 14 m of rise all come out.
- The Valheim facts match the sources, with no depth rule on any of the three pages. The heights 16, 24 and 50 m and the 8 m sideways come out for 2 m pieces. They are marked as own sums.
- Weak points come first, limits are marked as stand-ins, and the picture says that nothing in it is from the game.

Not proved: nothing was run in Unity. How he stands or walks at 35 to 45 degrees was not checked by me. LD's count of 25, 35 and 45 degrees is still not on main.
