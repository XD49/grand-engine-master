# Check: ART-DRIFT-1, snow drifts for the gaps round the hull (Art)

**PASS WITH NOTES.** The numbers are right and the pieces join without a gap. How they close a gap in the game is open, and nothing has been in Unity.

Checked at `86c8b576c` (`main`), 25 Dec, park read to add 240: the page, the scripts, all six pictures. I ran `check.py` again on the two FBX files. I ran no Unity. I know the Lead's order only as Art quotes it.

1. **The set has nothing that closes a gap inside the hull.** On seed 1, 13 of the 22 closed cells lie under wreck steel (Coder 3's page, `db08a6aed`). The Lead allows no heap inside the hull (add 239). `SNOW_Inside` is 0.2 m high, so it covers the floor and stops nobody. The page does not say this.
2. **If the drawn mesh is the collider, he may walk over the drift.** The page offers it as a choice (For Coder 3, 8). The long side is about 33 degrees, and the game treats a bank named `BERM_` or `COL_` as ground he walks over (`CrashWatchRig.cs:670-672`). Behind the crest is a trough at the wall, about 0.25 to 0.5 m wide and up to 0.56 m deep. His body is 0.78 m wide. Whether he can be held there is not tested.
3. **"The joined row still rises and falls a little" is too mild.** The long piece peaks at 1.4 m and every joint is at 0.8 m, a swing of 0.6 m. `4_joined_row.jpg` shows two clear humps. The Lead asked for one continuous low bank (add 239).
4. **The mound question is not only about the small piece.** The page names `DRIFT_S` only. Seen from the front, `2_medium.jpg` and `3_long.jpg` also show one hump with one top, and the short steep side is hidden. The crest reads as wind snow only in `5_crest.jpg`, from above.
5. **"About 33 degrees" is the middle of a piece.** `check.json` gives the steepest face of the long side: 70 degrees on `DRIFT_S`, 63 on `DRIFT_M`, 53 on `DRIFT_L`, 59 and 60 on the end pieces. These are near the ends. The page should give them, because over 60 degrees he cannot climb with bare hands.
6. **The joining pieces and the ends have no still of their own.** The order asks for one of each by day and at 20:00. They are seen only in the row and crest pictures.
7. **Small:** in `5_crest.jpg` the two captions run into each other.

Holds up:
- My run of `check.py` gives the same numbers as `check.json`.
- All 16 joints: gap 0 mm, shading step at most 0.56 degrees, also on tilted ground.
- No drift face is at risk of rock by the shader's rule, also with the rock starting 10 degrees earlier.
- Triangles (50 to 154), sizes and flat backs match the page. Heights are 0.6 to 1.4 m, as ordered.
- The lengths over the order (2.0, 3.4, 5.4 m) and the split into "alone" and "joins" are stated openly. The joining pieces are exactly 1.5, 3 and 5 m.
- Every picture says it is Blender, and that the night is Art's own.

Not proved (the page says so): Unity, the direction of the back after import, the look in the game's snow and light.

For the Lead:
- What closes the gaps under the wreck steel, if no heap may stand there?
- Is a row with 0.6 m humps the "one continuous low bank" you asked for?
- Do you accept the split into "alone" and "joins", and the longer single pieces?
