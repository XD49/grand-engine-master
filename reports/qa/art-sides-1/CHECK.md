# Check: ART-SIDES-1, the two sides in Blender

**PASS WITH NOTES.** All four parts of the order are there, and every triangle count and texture size matches the files. The notes are about sizes on the building grid, which matter before these become real kit pieces.

Checked at `c19a77a7c` on main: the page, all 13 pictures, both .blend files, both .fbx files, all 35 textures and `scene.py`. I ran no Unity.

1. **The rebel doorway is too low for the game's man.** The blue-green band hangs down to 1.79 m. His body in the game is 1.80 m high (`ValleySettings.cs:68`, sleeper-1). With the bolted floor in the doorway, about 1.74 m is left. If the band gets collision, he cannot go in. The page does not say this.
2. **The rebel curtain covers nearly half the doorway.** It hangs from the left bar to the middle of the piece. That leaves less than 0.5 m, and his body is 0.70 m wide (`ValleySettings.cs:69`). So the curtain must have no collision. The page does not say so.
3. **The poured pier is not 1 m wide.** The table says "1 x 4". Its foot is 1.48 x 1.48 m, so it stands 0.24 m into the cell on each side. Weak point 1 says that all four poured pieces cover more than one cell; the table should give the real width.
4. **The scenes leave the grid in places, and the page does not say so.** The order asked for scenes made from the pieces on the building grid. In `scene.py`:
   - the dugout's walls stand on the lines between cells, while the page says a wall stands in the middle of its cell. Front and side walls are half a cell apart, so they cannot both be right on one grid;
   - three of the dugout's four posts and its porch roof are off the cells too;
   - the works roof lies at 3.24 m and the dugout roof at 2.08 m, not on whole levels.
   So the dugout as drawn could not be built in the game with these pieces.
5. **Table and text leave out some sizes.** The poured doorway is 1.24 m deep, the poured wall 1.0 m. The bolted doorway is 2.07 m high with its lamp, not 2.
6. **Each material has five pictures, not one:** colour, roughness, metal, normal and a snow mask. The table reads as one each. That is 35 files for seven materials.
7. **Light leaks through the dugout's walls at night.** Thin pale streaks lie on the snow beside it in `both_night.jpg` (right of the dugout) and `shelter_night.jpg` (left of it). They look like light through gaps between the wall pieces. Not on the weak points list.
8. **Small dark splinters stick out of the snow by the giant** in `giant_side_day.jpg` (left) and `giant_back_day.jpg` (right). They look like corners of its buried plates.

**Holds up:**
- Triangles: all eight pieces, and the giant's 2,701 + 16 + 1,755. The .blend and the .fbx agree.
- Textures: all sizes as in the table. Measured on the pieces, the large faces are at 64 pixels a metre.
- The giant: 11.5 m to the hood, 13.6 m with the aerials.
- The order's look rules: no words, no ring on a building, no bolts on the poured side, warm light on one side and cold white on the other, a colour band in place of letters, a day and a night picture, Eevee.
- The page puts its weak points first, and the ones I could check in the pictures are true.

**Not proved, and the page says so:** import into Unity, and walking under the giant.

**For the Lead:** one grid question. Four of the pieces are wider than a cell, and the game places one cell at a time. Should round 2 cut them to one cell, or will the build code learn wide pieces? Nobody has ruled on it, as far as I can find.
