# Check: CLOSED-BOX-1, a closed box always shelters inside (Coder 4)

**PASS WITH NOTES.** The rule does what the page says, and every number on the page is in the gate logs. Four statements on the page are read from the code only.

Checked at `c97db1cba` (`coder4/walls-cw-patrol`). I read the code change and all ten gate logs, and opened the picture. I ran no Unity. Newest park note: add 202.

1. **Not tested, and the page does not say so:** a stair in the ring counts as a gap, 8 walls round one cell are enough, and under a floor counts as inside. The code says all three, but no gate line does. The gate only tried rings of 16 walls with no stair in the ring.
2. **"It is kept between Plays" has no proof.** The two-Plays gate checks other settings of the same panel (the slab, the joining distance, the biggest step), not this switch. The code does save it.
3. **The page shows only 20 degrees. On 10 degrees the switch also changes a lot.** On a box begun downhill he goes from 0.57, 0.58, 0.11, 0.59 and 0.00 to 0.59 at all five places. The fire goes from 0.56 to 0.98 at its worst place. The logs have this; the page does not. Flat ground was not run.
4. **"In any wind" is eight directions at five places inside.** How strong the wind is plays no part in the rule.
5. **Small:** his own screen in the stills shows a slope of 34, 32 and 29 degrees where he stands. The caption says a 20 degree slope. One line should say why.

**For the Lead:** with the switch off, which is the default, the walls gate now fails on a box begun downhill. The page says so. It stays red until the director decides on the rule.

**Holds up:**
- The five places on 20 degrees, seeds 3 and 1. With one side wall or one corner missing the switch changes nothing.
- 225 points inside are all sheltered, and 864 points on the walls and outside do not change.
- One broken wall opens the box.
- The three stills match their log: -9.9, -0.2 and -11.3. What the test forced is written on the picture.
- With the switch off, the code gives the wind rays alone, as before. No errors in any run.
- The rule makes shelter more dependable, not less.

**Not proved:** walking into a closed box by hand, and a snowed-under wall. The page says both.
