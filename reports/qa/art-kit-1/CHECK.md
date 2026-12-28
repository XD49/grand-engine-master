# Check: ART-KIT-1, fourth pass, with the new pieces

**PASS.** The six new pieces are in the kit, and the page names what is still open.

Checked at `4062b29d6`; the kit has not changed since. Park read to add 317. I compared the page's tables with `stats.json` and looked at the new pictures, some of them small. I did not compare the .fbx, and I ran no Unity.

**Holds up:**
- 34 pieces, 25 poured and 9 bolted, and one loose prop. Sizes and triangles match the measured list.
- New: flue, splitting channel, T wall, roof edge, its corner, and the pier 3 levels high.
- The bolted walls reach the ground. The light streaks beside the hut are gone in `bolted_hut_night.jpg`.
- The page says that the bolted doorway (1.94 m) and the bolted roof (2.0 m) break the 2.4 m rule.

**For the Lead:**
- Does the 2.4 m rule also hold for the bolted kit? It would make every bolted wall 3 levels high.
- The building code ruling is still open: pieces wider than a cell, pieces several levels high, missing kinds, floors on the ground.

---

## Older check

### Check: ART-KIT-1, third pass

**PASS.** All my notes from the first two passes are answered on the page.

Checked at `0623d1d06`, park read to add 313. I measured every piece in `TwoSides_Kit_v03.blend` and opened the page's pictures. I did not compare the .fbx again, and I ran no Unity.

**Holds up, measured in the file:**
- 28 pieces, 19 poured and 9 bolted, and one loose prop.
- The sizes and triangle counts that I compared match the page's tables.
- The heart has its feeding mouth and the intake has its archway.
- The page now lists what differs from the building code: pieces two levels high, the missing kinds, and no floor on the ground.

**For the Lead:** the building code ruling is still open. It covers pieces wider than one cell, pieces two levels high, missing kinds, and floors on the ground.

---

## Older check

### Check: ART-KIT-1, second push

**PASS WITH NOTES.** The three changes are real and correct in the files. The page still has the lines I noted on the first push; both pushes crossed, so Art had not read them yet.

Checked at `8faa3fe6b` on main: the page's changes, the new pictures of the poured side, the .blend and the .fbx.

1. **Still open from the first check:** notes 1 to 6 below. Notes 1 to 3 matter most, because the Lead rules on the build code from that list.
2. **The heart's extra changed with its size.** It is now 6.23 m deep at the tap, for 6 cells in the table.
3. **The melt pot now sticks out more at the front.** It reaches 0.49 m past its cells, where the metal falls. Before it was 0.24 m. The table still says 2 x 2 and 2.5 levels; it is 2.7 m high.

**Holds up:**
- 27 pieces and one loose prop, in both files. The solid block is 2 x 2 x 1 m with 10 triangles. The heart keeps 436.
- Note 7 of the first check is answered: the daughter foundry shows the poured pieces joined.

---

## Older check

### Check: ART-KIT-1, the first full kit for both sides

**PASS WITH NOTES.** Every kind of piece the Lead asked for is there on both sides, and all 27 triangle counts match the files. The page's list of what the build code needs is too short, and that list is what the Lead will rule on.

Checked at `74d430d10` on main: the page, all 7 pictures, the .blend, the .fbx, `kit.py`, `scene.py`. The build code was read at `fbb1c412a` (sleeper-1): `GridBuild.cs`, `GridWall.cs`, `GridFloor.cs`. I ran no Unity.

1. **The game's walls are one level high; the bolted ones are two.** In the game a wall piece is 1 m high and he stacks them (`GridWall.cs:18`). The bolted wall, window, corner, doorway and post are each 2 levels in one piece. The page gives both numbers but does not say that the code cannot place a piece two levels high.
2. **More than the doorway is missing in the code.** The page says "the code has no doorway piece". The code has wall, floor, stair, ammo box and slab (`GridBuild.cs:64`). So window, corner, post, roof and low wall have no piece of their own either. Corners in the game form by themselves, when walls meet.
3. **The hut could not be built in the game as drawn.** Its 20 floor pieces lie on the ground. The game refuses that: "a floor goes on a wall top" (`GridBuild.cs:416`). The page shows the hut as proof that the pieces join on the grid, and does not name this rule.
4. **The porch roof of the hut is off the grid.** `scene.py` puts it at 1.94 m, and the main roof at 2.0 m. The page calls the hut a proof of the grid.
5. **The bolted doorway is still too low, and the page does not say so.** This was note 1 on ART-SIDES-1. The band hangs at 1.79 m and his body is 1.80 m. On the hut's floor (0.07 m) about 1.72 m is left. The curtain still covers about half the opening. Weak point 7 says only that nobody has walked through a doorway.
6. **Four poured pieces are bigger than their cells in the table.** Only the pier's extra is named.
   - Doorway: 1.24 m deep, table 1.
   - Heart: 5.23 m deep at the tap, table 5.
   - Melt pot: 2.32 m long, table 2. It is 2.7 m high, table 2.5.
   - Plain walls: 1.06 m deep with the rib, table 1.
7. **No picture shows poured pieces joined.** They stand apart in rows. So the new corner, plain walls, roof, ramp, turning channel and mould are not yet shown to fit each other. The page does not say this. The daughter foundry is meant to show it.

**Holds up:**
- 17 poured pieces, 9 bolted and one loose prop. The .blend and the .fbx agree on every size and count.
- The order's list is complete on both sides: wall, wall with window or slot, corner, floor, roof, doorway, pier or post, stair or ramp.
- Each piece has its cells, as ordered.
- The grid facts are right: 1 m cells, 1 m levels, a wall in the middle of its cell, one cell for each piece.
- The bolted stair matches the game's stair: one cell, 1 m up, four steps of 0.25 m.
- The hut's walls and corners stand in the middle of their cells, which the dugout of ART-SIDES-1 and 2 did not do.
- No ring, no words, and no bolts on the poured side in any of the 7 pictures.
- Weak points come first.

**Not proved, and the page says so:** Unity import, the doorway and the ramp in the game.

**Coming, by Art's message:** the heart goes from 5 to 6 cells wide, and a solid block joins the set. This check does not cover them.

**For the Lead:** your ruling on the build code has four parts, not two: pieces wider than a cell, pieces two levels high, the missing kinds of piece, and floors on the ground.
