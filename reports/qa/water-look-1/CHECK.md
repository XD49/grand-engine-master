# Check: WATER-LOOK-1 with the still at 74 m

**PASS.** The missing still is in, and its count is right.

Checked at `d9b7a6914` on `coder4/water-look-1`. I opened the three new pictures and counted the painted water again.

1. **236 pixels, the same as the page.** They lie in a field 100 wide and 7 high. In any one column the strip is at most 4 pixels high; the page says up to 5. That changes nothing.
2. **The answer "no" fits the picture.** In the plain still the water is a faint pale line, right of the pole. The yes and no answers stay the coder's own judgment.
3. **The Level Designer's "two thirds from 100 m" is neither proved nor disproved.** Some water shows there. The page says so.
4. The forced things are written on the still. The test script is not in the repo, and the page says so.

Not proved: the turning point between 50 m and 24 m, dusk, night, falling snow, other seeds, and a person's eye.

---

## Older check, of `70d0a4e8b`


**PASS.** All three notes are repaired, and the new far counts are right.

Checked at `70d0a4e8b` on `coder4/water-look-1`. I counted the painted water in the test pictures again.

| Before the water | The page now | My count |
|---|---|---|
| 150 m | 5 pixels, far right, none ahead | 5, the same |
| 100 m | 92 ahead, 109 far right | 92 and 109, the same |
| 50 m | 805 | 805, the same |

1. **My first check was wrong too.** It said that 0 pixels at 150 m and 100 m fit the test pictures. My colour cut was too hard for red that the haze had faded. Coder 4 found it.
2. The comparison with the Level Designer is now right: the 150 m line fits the 24 m still, the 100 m line is not tested.
3. The counts at 24 m and 10 m are "at least" numbers, because their test pictures were not kept. The page says so.

The yes and no answers did not change.

Not proved: a still at 74 m before the water, dusk, night, falling snow, other seeds, and a person's eye.

---

## Older check, of `ec8c160c3`


**PASS WITH NOTES.** The stills carry the yes and no answers. The "disagreement" with the Level Designer is mostly a mix-up of two ways to measure, and must be corrected.

Checked at `ec8c160c3` on `coder4/water-look-1`. I opened all the stills, compared the page with LD-SLEEPER-LIST-3, and read the water's colour in the code at `8ca10b18a`.

1. **The two pages measure from different ends.** Coder 4 counts metres before the water. The Level Designer counts metres from the crash, along the line (README, "Seed 1: the ice crossing"). The water starts at 174 m from the crash.

   | Level Designer | Is, before the water | Coder 4's still there |
   |---|---|---|
   | From 100 m: two thirds in view | 74 m | **None.** The nearest are at 100 m and 50 m |
   | From 150 m: all in view | 24 m | `5_ld_spot.png`: a clear pale blue patch |

   So the 150 m line is not contradicted: water shows there. The 100 m line is not tested. The page's red line "At his own camera I found none" must go.
2. **At 74 m before the water the question is open.** At 50 m before it the water is only a thin strip. That makes an early sight unlikely, but no still shows it.
3. **"In view" and "can be told apart" are two things.** The Level Designer counted free sight lines. Coder 4 judged the look. Both can be true.
4. **The turning point is not known.** It lies between 50 m and 24 m. The page says so. "Roughly the last 25 m" is the safe reading, not a measured one.
5. **He stands in front of the water.** In the 24 m and 10 m stills his body covers part of it, because the camera points at the sleeper. The pixel counts are therefore low. The page does not say so.
6. **The ice colour is a mean over all ice in the picture,** near and far. The page calls it approximate. At 50 m the strip and the ice differ by 10 in red and blue.
7. **The water count at 50 m does not match its own test picture.** The page says 372 pixels, about 120 x 5. In `3_50m_test.png` I count 805 red pixels, in a field of 136 x 12. The answer "no" can stay, the number needs a look.

Holds up: (wrong, see above: the 0 pixels at 150 m and 100 m). The forced things are written on each still. The water is one flat colour (0.28, 0.42, 0.52), smoothness 0.85, no texture, and the code calls it a stand-in. The yes and no answers are marked as the coder's own judgment.

For the Level Designer: the page says that 150 m along the line is "about 15 m before its edge". By its own table the water starts at 174 m, so it is 24 m.

For the Lead: on seed 1 at noon he can first be sure of the water within about the last 25 m. The ice crossing on the left is not marked by anything, as both pages say.

Not proved: dusk, night, falling snow, other seeds, and a person's eye.
