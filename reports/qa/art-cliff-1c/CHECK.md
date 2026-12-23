# Check: ART-CLIFF-1c, two hand ways he can see from far

**PASS WITH NOTES.** Both ways can be climbed, and nothing beside them. The camera angle in the far pictures is the old game's, not ours.

Checked at `3d78c73a9`: the page, the sheet, both board pictures, the models and `check5.py`, run again in Blender at 3.2 m and 2.9 m. I added mixes, neighbours and a depth measurement of my own. Not run in Unity.

1. **"The game's own 60 degrees" (line 25) is wrong.** `fight_cam_fov` in `knobs.csv` belongs to the old game (`_Game/Scripts/Fight.cs`). Our game uses **70**, in every camera settings file on `survival/one-1` (for example `One/Settings/OneValleySettings.asset` line 71), and up to 5 more when he runs. At 70 the cliff looks about 18% smaller than in the pictures. The words "true 60 degrees" on the sheet must go too.
2. **The far pictures for the board do not say what they are.** `far150_wayA_60deg.png` and `far150_wayB_60deg.png` carry no words. Write "Blender, not the game" on them.
3. **The page gives no depth for the rest shelves.** The Level Designer now counts on Art's 1.6-2.3 m, which was way 1b. Way A's first one is shallower. I counted only floor with 1.2 m of free room above it:

   | Way | Shelf, about | Deepest | Typical |
   |---|---|---|---|
   | A | 5.9 m up | 2.4 m | 1.0 m |
   | A | 11.9 m up | 2.3 m | 1.6 m |
   | A | 17.8 m up | 2.8 m | 1.9 m |
   | B | 5 m up, slanting | 1.7 m | 1.6 m |
   | B | 13.6 m up, slanting | 1.7 m | 1.7 m |
   | B | 19.4 m up | 1.5 m | 1.4 m |

4. **Still faint from 150 m,** and the page says so. I measured the way 4-5 grey steps paler than the wall, and the sky 23. LD-CLIFF-1 says hand ways must be seen from far, so this is not solved yet.
5. **The cones' size is not on the page.** Cone A is 14.6 m wide and 3.0 m high, Cone B 11.2 m and 2.7 m. The Level Designer still works with a guess of 14 m and 4 m, and asked for it.

Holds up:
- Both ways reach the top in all three wall orders, at both reaches. No floor outside. Both controls fail, as they must.
- **A mixed with B works too.** I ran all six mixes: the top is reached, and no floor outside the way.
- With the new tops of ART-CLIFF-3, or Top_D and Top_E, on both sides: the same result.
- `cliff2.py`: by reading, the new switches do nothing for older pieces. No older model or picture changed in these commits.

Not proved, and the page says so: Unity, lying snow, his jump, the game's ledge finder.
