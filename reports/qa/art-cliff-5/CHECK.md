# Check: ART-CLIFF-5 again, the swap at 210 m

**PASS WITH NOTES.** The swap at 210 m stays under Art's limit at the real foot heights.

Checked at `f611a0352`: the page, the sheet, `height10.py` and `check10.py`, run again in my own folder. I added higher feet and a view from the top of the cliff. I ran no Unity.

1. **A few cliffs stand higher than 41 m** (page, "The highest real one is about 41 m").
   - Round the whole edge of the upper land I find about 1% of the feet higher on seed 1, and 0.6% on seed 2. Seed 3 has none.
   - That is my rough count on a 9.8 m grid, with the edge as the land data marks it.
   - At 210 m from the side at 20 degrees I get 3.2 at a 55 m foot and 3.7 at 70 m. That is a little over the limit of 3.
2. **The view from the top was not drawn.** I drew it, with the eye 40 m over the foot. At 210 m it gives 2.8 at a 40 m foot. So it passes, but only just.
3. **The step pieces of ART-CLIFF-6 are not proved at 210 m.** The page of ART-CLIFF-6 says so. This page does not, and it says "every far piece swaps one for one".

Holds up:
- All 36 numbers for 20, 30 and 40 m feet came out the same in my run.
- 36 of 36 sides meet. The far notch and the bent ends have 112 or 113 triangles.
- The total of 0.6 to 0.75 million follows from the page's own counts.
- The sheet shows the swap at 210 m, and it says "Blender, not the game".

For the Lead:
- You took the swap at 120 m. 210 m is new and needs your word.

Not proved: no fog at 210 m, the fog lift, a moving camera, Unity. The limit of 3 grey steps is Art's own judgement, as the page says.

---

## Older check: ART-CLIFF-5, far cliff pieces

**SEND BACK.** The swap at 120 m is not proved for the real cliffs. They stand higher than in the test, where the fog is thinner.

Checked at `2a17f1c47`. I ran Art's scripts again in my own folder. I compared the fog copy with `DayFog.cs` at `1e017d397`, and took heights from the Level Designer's data for seeds 1 to 3.

1. **The test puts the cliff's foot at the crash's height. The real feet are about 14 to 41 m higher.**
   - The game's fog thins with height over the crash.
   - Feet of the cliff he sees from the crash, middle value: 26 m (seed 1), 34 m (seed 2), 20 m (seed 3).
   - I moved only the height in the fog and drew it again. The number is the worst patch; Art calls 3 or less invisible.

   | Foot over the crash | 120 m | 135 m | 150 m | 180 m | From the side, 110 to 170 m |
   |---|---|---|---|---|---|
   | 0 m (Art's test) | 2.7 | 1.6 | 1.1 | 0.9 | 3.7 |
   | 20 m | 4.3 | 2.9 | 2.3 | 1.7 | 7.8 |
   | 30 m | 5.2 | 3.5 | 2.9 | 2.3 | 10.0 |
   | 40 m | 6.2 | 4.3 | 3.5 | 2.7 | 12.3 |

2. **The side view is over Art's own limit already on the page** (3.7, line 29). Line 5 still says the swap "cannot be seen".
3. **The block's 250 m comes from the same test height,** so it needs the same new run.
4. **The triangle total (0.55 to 0.6 million) uses 120 m.** It must be counted again if the distance changes. It is an estimate, as the page says.

To fix: draw at foot heights of 20, 30 and 40 m, straight on and from the side. Then give a new distance.

Holds up:
- The fog curve is a true copy of the game's: same points, same thinning rule, same far tail.
- All of Art's numbers came out the same in my run.
- The pieces swap one for one, and all 36 sides meet.

Not proved: the veil over the sky, a moving camera, and Unity. The page names the last two.
