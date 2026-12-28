# Check: ART-WRECK-FOOT-1, the snow foot after the third fix

**PASS.** The last note is closed.

Checked at `36b17c820`: the page text, the four exported snow files and the scripts. I did not open the new sheet picture.

**Holds up:**
- By my own test no triangle of the 856 looks down, in the solid snow and in the visible snow, in all four files.
- `check5.py` gives 0 of 40 places with a gap. `chk_edge.py` gives 0 of 40, and marks none of the 24 made grounds.
- The sentence on the page is corrected.

**A correction of mine:** the "about 0.3 m²" in the check below is the area seen from straight above. The faces themselves had 1.11 m² in the 15 degree file, as Art says.

**Not proved:** walking on the snow in Unity. The page says so.

---

## Older check

### Check: ART-WRECK-FOOT-1, the snow foot after the second fix

**PASS WITH NOTES.** Both faults are fixed in the exported files. One sentence on the page is a little too strong.

Checked at `d3093ae70`: the page, the sheet, and the four snow files. I ran `check5.py` and `chk_edge.py` again in Blender, and wrote my own test for which way the solid snow faces.

1. **"Every face looks up" is not exact.** In the four solid snow files 9 to 11 triangles of 856 still look down, about 0.3 m² in each. On even ground all of them lie under the ground, so nobody meets them there. I did not test them on the 40 real places.

**Holds up:**
- `check5.py` gives 0 of 40 places with a gap. `chk_edge.py` gives 0 of 40, and marks none of the 24 made grounds. My 15 degree case is closed.
- The fault with the ramp was real. In the old 15 degree file 123 triangles of the solid snow looked down. Seen from above, that was 9% of its area. In the new file it is 0.04%.
- The snow is 856 triangles.
- The solid snow of the camp, the chute, the wing and the mast looks up everywhere, as Art says in the message. The page does not say this.
- No small wreck file is in the game on any branch on the server.

**Not proved:** walking on the snow in Unity. The page says so.

---

## Older check

### Check: ART-WRECK-FOOT-1, the snow edge closed

**PASS WITH NOTES.** The open edge is closed on all 40 real places. One made case is missing on the page, and it is the worse one.

Checked at `cd1d60da9`: the page, the sheet and the scripts. I ran `check5.py` and `chk_edge.py` in Blender, and `chk_edge.py`'s count once more with every mark printed.

1. **The page says "One made case on a 20 degree hill still shows a gap: 0.17 m". There are two.** `chk_edge.py` itself also prints the 15 degree hill that leans toward the door, with 0.37 m. It is marked at six points, on the last 0.4 m of the edge from (-5.08, 3.35, -2.44) to (-4.83, 3.30, -1.24). That is not only the last 4 cm. The 15 degree file is the one that most real places use.
2. **`check5.py` does not see these two cases.** It gives no gap for either. So "0 of 40" must come from both scripts together.

**Holds up:**
- 0 of 40 places with 21 points on each edge.
- 15 places still marked, by up to 0.21 m, only on the last 3% of one edge. That is 4 cm at most, as the page says.
- 854 triangles in each file, lift from -0.15 to 0.37 m, no ground through the floor, steepest ramp 40 degrees.
- ART-PLANE-1 now says on which ground the humps were counted, and calls the engine a small change.

**Not proved:** the game. I did not open Art's close pictures of seeds 7, 10 and 31. The page says that slopes of 3 and 20 degrees were only tried on made ground.

---

## Older check

### Check: ART-WRECK-FOOT-1, a deep snow foot for the small wreck

**PASS WITH NOTES.** The foot works. "0 of 40" is not exact: a small corner stays open at 14 places.

Checked at `0d8fa9dfd`: the page, the sheet and the scripts, and the line added in `3d10928b0`. I ran `check5.py` again in Blender, and every number on the page came out the same. Then I measured the edge more closely.

1. **One corner of the snow stands over the ground at 14 of the 40 places.** `check5.py` tests three points on each edge and misses it. I took 11 points on each edge and asked if a standing man can see it from 7, 11 or 15 m.

| | Version 4 | Version 5 |
|---|---|---|
| Places where he can see an open edge | 40 of 40 | 14 of 40 |
| Worst height over the ground | over 1.4 m | 0.21 m |

   - On 11 of them it is the front corner of the ramp, on the uphill side: at (-4.83, 3.30, -1.24) in the 15 degree file. The open edge is about 0.3 m long. Seeds 10, 14, 17, 18, 26, 27, 29, 30, 31, 33 and 35. Worst on 31.
   - On seeds 4, 7 and 24 it is another small corner, by 0.13 m at most.
2. **The other page still says "humps up to 0.6 m? Yes".** ART-PLANE-1 does not say on which squares. On the 1 m ground the same places have 0.71 to 0.96 m. The Level Designer needs one number with its measure.
3. **All 40 places have slopes from 10 to 16 degrees.** So the 3 and 20 degree files were only tried on made ground. The two gaps on 20 degrees are on the page.

**Holds up:** 0.71 to 0.96 m, 1.44 m, 3 places with ground through the floor and now 0, ramps of 37 and 40 degrees, the lift from -0.15 to 0.37 m, 412 and 838 triangles, 0.29 and 0.04 m. The sheet says that it is Blender. Cons come first.

**Not proved:** the game, the wind in the room, the fit inside and the far swap. The page says so. I did not check the numbers for the fin and the pieces of wood.
