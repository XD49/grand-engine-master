# Check: ART-SIDES-2, the two sides, third pass

**PASS.** My last note is mended, and the page now names the low doorway and roof.

Checked at `4062b29d6`, park read to add 317. I looked at the four new pictures, small, and at the hut by night in full size. I ran no Unity.

**Holds up:** the light streaks beside the hut are gone. The new weak point 8 gives the rebel doorway (1.94 m) and the dugout's roof (2.0 m) as lower than the 2.4 m rule.

**For the Lead:** the ruling on the 2.4 m rule for the rebels' side.

---

## Older check

### Check: ART-SIDES-2, the two sides, second pass

**PASS WITH NOTES.** The giant's head, the doorway, the grid and the sizes are now in the file as the page says. One small thing is left.

Checked at `0623d1d06`, park read to add 313. I opened all 11 pictures and measured the .blend files. I did not compare the .fbx files again, and I ran no Unity.

1. **Small: the page does not name the light streaks beside the bolted hut at night.** They show in `bolted_hut_night.jpg`. The kit page names their cause, the gaps in the bolted walls (weak point 4).

**Holds up, measured in the files:**
- The giant is 10.32 m high with 2,712 triangles. His head is lower than his shoulders: top 8.8 m, shoulders 9.2 and 8.7 m.
- The rebel doorway is open to 1.94 m. The tied curtain leaves about 0.75 m.
- The fire now lies on the snow.
- The hand, the foot and the man beside the giant can now be seen.

**Not proved:** the curtain needs no collision in the game, and nothing is in Unity. The page says both. I did not read the grid code of `scene.py` line by line.

---

## Older check

### Check: ART-SIDES-2, the two sides, round 2

**PASS WITH NOTES.** All four points of the Lead's order were worked on, and the triangle counts match the files. One claim about the giant's head is not true as written, and most notes from round 1 are neither fixed nor named.

Checked at `d8ad5c06f` on main: the page, all 11 pictures, both .blend files, both .fbx files, `kit.py`, `scene.py`, `giant.py`, and the steel and concrete bump pictures. I ran no Unity. ART-KIT-1 (`74d430d10`) came in during this check and is not covered here.

1. **The head does not hang below the shoulders' line.** The page says it does. In `giant.py` the head runs from 10.0 m down to 6.9 m, and the shoulders are at 9.2 and 8.7 m. So its lower part hangs below them, but its top is above both. In `giant_front_day.jpg` the hood is the highest point of the figure. The order was "head bowed lower".
2. **The hand on the ground is hard to see.** In `giant_front_day.jpg` the man stands in front of it, and a snow bank covers the ground there. The order asked for this to read by day from the front.
3. **The rebel doorway is unchanged and still not named.** It was note 1 and note 2 of round 1. The band hangs at 1.79 m and his body is 1.80 m. The curtain still covers about half the opening. The page says only that the old pieces "keep their counts".
4. **The scenes are still off the building grid, and the page does not say so.** In `scene.py` the dugout's walls stand on the lines between cells, and three of its four posts and the porch roof are off the cells. The works roof is still at 3.24 m. This was note 4 of round 1.
5. **Two sizes in the tables are too small.** The melt pot is given as 2 x 2 cells, but it is 2.32 m long with its falling metal. The old pier is still 1.48 m wide at the foot, not 1 m.
6. **The night fire under the giant floats.** In `giant_night.jpg` the glowing lump hangs above the snow with a dark spot under it. `giant.py` puts its base 0.28 m up. Not on the weak points list.
7. **Dark splinters still stick out of the snow** in `giant_side_day.jpg` (left) and `giant_back_day.jpg` (right). This was note 8 of round 1.
8. **Thin light streaks still lie on the snow left of the dugout** in `shelter_night.jpg`. This was note 7 of round 1.
9. **One number in the giant's `stats.json` is typed in, not measured:** `head_low_m` 7.5. The head's own line in `giant.py` ends at 6.9 m.

**Holds up:**
- Triangles: the four new pieces, the eight old ones, the giant's 2,712 and the cloak's 1,586. The .blend and the .fbx agree.
- The stack is 3 x 3 m and 12 m high. The stair is one cell and 1 m high, with four steps.
- The giant is 10.3 m high. With the cloak it is 10.5 m.
- The steel bump: measured on the pictures, the average tilt went from 0.285 to 0.139, so about half.
- The dugout: its floor is 1 m under the snow, and its roof is within 10 cm of the top of the bank.
- The works shows the stack, the tipped pots, the channel out through the gate, the slag heap and the cast blanks. I saw no ring, letter or bolt on it.
- The cloak falls to the snow on one side, and the right arm is bare.
- The nine weak points on the page are true where the pictures can show them.

**Not proved, and the page says so:** import into Unity.

**For the Lead:** the question from round 1 about pieces wider than one cell is on your own list for after the kit. Nothing new needs an answer from you.
