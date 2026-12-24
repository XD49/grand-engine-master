# Check: ART-MAST-2 and the notes in ee38544c9

**PASS WITH NOTES.** The pixel table is right. The far versions pass at 210 m only from the side Art measured. From 45 degrees all four are over the limit.

Checked at `d5aecaff1` and `ee38544c9`: the page, all five pictures and the FBX files. I drew the stills again with Art's scripts and counted them. I ran no Unity.

1. **The far mast shows at 210 m from the sides.** Art's own numbers repeat (2.6 / 2.8 / 1.0 / 2.2), from one side. I drew 45 degrees to the left and right, 210 m from the mast. The limit is 3 grey steps:

| Worst patch | Today | Tall | Cloth | Tall + cloth |
|---|---|---|---|---|
| Front, 210 m from the mast itself | 3.1 | 3.7 | 1.7 | 1.3 |
| 45 degrees left | 4.7 | **7.9** | 3.7 | 4.5 |
| 45 degrees right | 5.0 | **6.9** | 3.9 | 4.5 |

   - Tall + cloth passes at 260 m from both sides (2.4 and 2.7). Today's passes at 320 m. Tall passes at 400 m, not at 320.
   - From behind, on the upper land, all four pass (0.4 at most).
   - My front numbers are not the same as Art's (three higher, one lower). Art stands 210 m from the cliff and 20 m to the side. I stand 210 m from the mast, which is 11 m further back. Small moves change the number.
   - So the line "Swap at 210 m, the same as the cliff" does not hold yet.
2. **"Seen from the end it is a thin line" now has a number.** I turned tall + cloth in the 300 m still. Up to 45 degrees it keeps 399 to 445 changed pixels. At 90 degrees it has 239, which is the tall mast alone (230). The page gives no such number.
3. **"Five times as much of the picture" is summed darkness.** By changed pixels it is 3.8 times (445 against 118). The page does not say which one it means ("My pick").
4. **The lamp still was drawn on today's mast, not on tall + cloth.** The page's pick has no lamp picture. The page does say that the glow is a guess.
5. **ART-CLIFF-5, line 11, is out of date.** It says 210 m "still waits for the Lead's word". The Lead has said yes, as the working number until Coder 6 tests it.

Holds up:
- The whole pixel table, the triangles and the far triangles. All ten FBX files read back with two picture maps each. The three new masts carry a solid shape and a light point.
- The solid shapes cover the mast, not the cloth, the cables or the plates, as the page says.

**ee38544c9, the older pages:**
- **CLIFF-6:** my run at 210 m gives Art's table again, 2.5 at worst over all four views and feet of 0 to 40 m.
- **The far side edges Art had not read back are fine.** On all 12 far step walls, the seen edge is the same as the plain far wall's. Only two points of the hidden back lip under the edge differ, by 0.26 to 1.44 m, and they lie behind the wall. The far caps are 0 to 0.04 m off, like the older ones.
- **CLIFF-1f:** `check5.py` with its new limit runs and gives the right answer. I gave it three blend files, because two do not hold every piece: ways A and B reach the top in all six mixes, and both controls fail.
- **CLIFF-5 and 8:** my notes are on the pages.

For the Lead: which mast, and the lamp (on by day, amber, and the old far light going away), are the director's. None of it is decided.

Note on finding 1: the swap distance of the mast can differ from the cliff's. That is for Art and Coder 6.

Not proved: nothing was seen in the game. Rock behind the mast was not drawn. I did not check ART-CLIFF-9 or ART-CLIFF-10.
