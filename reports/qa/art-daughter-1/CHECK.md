# Check: ART-DAUGHTER-1, the small daughter foundry, fourth pass

**PASS.** All three notes are mended.

Checked at `9583f1122`, park read to add 317. I ran `check_routes.py` and my own walk test on the Blender file, and looked at the remade pictures on contact sheets. I ran no Unity.

- The slag heaps stand by the outer walls. A way 0.96 m wide, with the slag counted, now reaches both sides of the yard, the hall and both gates. Before, 0.9 m did not pass.
- The table says to treat the glowing slag as hot until the Lead rules.
- The test script is on main and reports 0 faults.
- The kit is unchanged: 161 pieces, 6,404 triangles.

**Not proved:** nobody has walked it, and nothing is in Unity. The page says both.

**For the Lead:** does the slag burn him too?

---

## Older check

### Check: ART-DAUGHTER-1, the small daughter foundry, third pass

**PASS WITH NOTES.** The archway, the lids and the ways past the metal are in the model. The yard is tighter than Art's own rule once the slag counts.

Checked at `bd224dcfa`, which replaces `4062b29d6`. Park read to add 317. I measured `Daughter_Small_v01.blend` with my own walk test and looked at every picture; most of them small, on contact sheets. I ran no Unity.

1. **The slag heaps almost close the yard.** They lie between the yard gate and the rest of the yard, one on each side of the ramp. A body 0.7 m wide gets past. A way 0.9 m wide does not exist on either side.
   - Art's rules page (7.4) says no way is narrower than 1 m, and that this daughter passes.
   - Without the slag the test passes at almost 1 m, so the slag is the only cause.
2. **The slag glows, and the page does not say if it is hot.** The table of his ways past the metal names only the channel. If slag burns, the yard's row must name it.
3. **Art's test script is not on main.** The page says the routes were tested in a script. Nobody else can run it.

**Holds up, measured in the file:**
- 161 kit pieces of 23 kinds, 6,404 triangles.
- The archway is 2.40 m at its sides and 2.65 m in the middle. The gate leaves 2.65 m at its corners, the roof 2.93 m.
- A body 0.7 m wide reaches the yard, both halves of the hall and both gates from outside. It crosses no open metal.
- The channel is under a lid at both hall doors and in the yard.
- The flue, the roof edge and the T walls are in place.

**Not proved:** nobody has walked it, and nothing is in Unity. The page says both.

**For the Lead:** does the slag burn him too?

---

### Older check

### Check: ART-DAUGHTER-1, the small daughter foundry, second pass

**PASS WITH NOTES.** The feeding mouth, the way through the intake and the hall roof are now in the model. Both points left are small.

Checked at `0623d1d06`, park read to add 313. I opened every picture and counted the pieces in `Daughter_Small_v01.blend`. I ran no Unity.

1. **The page does not say that some pictures are a little old.** Art told me that the feeding mouth, yard and way in pictures were made just before the last change to the underside of the roof slab.
2. **The archway is lower at its sides.** It is 2.25 m high in the middle and 1.85 m at the sides. The man is 1.80 m, so only the middle leaves real room.

**Holds up, counted in the file:**
- 140 kit pieces of 19 kinds. Their triangles add up to 5,784, as the page says.
- The trough ends at the heart's feeding mouth.
- The archway is 2.0 m wide at its foot and joins the two halves of the yard.
- The roof covers 32 of 36 floor squares. The north wall stands in one line of cells.
- The metal channel is covered in both hall doors.

**Not proved:** nobody has walked it, and nothing is in Unity. The page says both.

**For the Lead:**
- May the 4 x 4 m roof hole over the press stay? A running daughter must be warm inside.
- Does hot metal burn him?

---

### Older check

### Check: ART-DAUGHTER-1, one small daughter foundry laid out by hand

**PASS WITH NOTES.** The order is met: poured kit only, laid along in, melt, cast, join, out, with a yard, a hall and a heart, by day and by night. The page says two things about the layout that the model does not show.

Checked at `8faa3fe6b` on main: the page, all 11 pictures, `Daughter_Small_v01.blend`, the kit .blend and .fbx, `kit.py`, `scene.py`. I ran no Unity.

1. **The scrap trough does not tip into the heart.** The page says it does. The trough ends at 3 m height, about 0.5 m short of the heart's wall. That wall has no opening there, only slits 0.22 m wide. The heart's one large opening is on top, at 7 m. This is the "in" step of the flow, and it is not on the weak points list.
2. **The ramp cuts the yard in two, and the page does not say so.** The ramps, the trough and the heart make one line from the yard gate to the north wall. The west door opens only into the east half. The west half is a dead end: the way in and out is over the ramp. The page's line "The west door joins the hall and the yard" hides this.
3. **The hall is partly open to the sky, and the page does not say so.** Roof slabs cover 22 of the 36 floor squares. The channel's south run and the press have none. A locked rule says "A running daughter is warm inside" (`WORLD-RULES-1.md:39`). The page should say if the open part is meant.
4. **Snow lies on the cast blanks inside the hall,** under the roof and near the hot channel (`casting_hall_day.jpg`, front left). The same rule applies.
5. **The hall roof does not reach the north wall.** The slabs end at y 3.5 and the top of that wall starts at y 3.8. The snow on the roof covers the 0.3 m gap in the pictures. The page says every piece landed on the grid; that is true, but here the grid leaves a gap.
6. **Both doors of the hall have the hot channel down the middle.** The hole is 2 m wide. About 0.78 m is left on each side of the glow, and his body is 0.70 m wide (`ValleySettings.cs:69`). The page says the routes were checked by the cells, but not this. Nobody has decided whether the metal burns him, as far as I can find.

**Holds up:**
- 129 pieces of 18 kinds, 5,310 triangles, counted in the .blend.
- 23 x 19 cells, with the stack behind.
- Every kit piece stands on whole cells. None overlaps another's cells, except the parts that stick out by design.
- The channel is unbroken from the heart's tap, through the west door, round the turn and out of the south gate.
- The two pots now pour into the double mould.
- No words, no ring on a building, and no bolts in any picture.
- The nine weak points on the page are true where the pictures can show them.

**Not proved, and the page says so:** Unity, and walking it.

**For the Lead:** two things to know before anything is generated from this. The kit has no piece that feeds the heart (note 1), besides the four gaps Art lists. And whether hot metal hurts is not decided (note 6).
