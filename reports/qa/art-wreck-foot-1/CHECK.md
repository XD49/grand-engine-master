# Check: ART-WRECK-FOOT-1, a deep snow foot for the small wreck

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
