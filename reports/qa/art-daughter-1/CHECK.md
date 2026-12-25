# Check: ART-DAUGHTER-1, the small daughter foundry, second pass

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

## Older check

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
