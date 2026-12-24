# Check: ART-CLIFF-5, far cliff pieces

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
