# Check: ART-WRECK-S1, the small wreck for the first night

**PASS WITH NOTES.** Every number of the page repeats. But the man was measured too thin: in the game he is 70 cm wide, not 60. He still fits through both ways in, with about 3 cm to spare at T's door.

Checked at `4fdfc5838`: the page, all four pictures, the scripts and both FBX files opened in Blender. I read the game's code on `coder4/food-2`. I ran no Unity.

1. **"He needs 0.30 m" is wrong (page lines 15 and 37).** The game's body has a radius of 0.35 m (`OneValleySettings.asset` line 64, the same on four branches).
   - By the page's own table, 0.32 m at T and 0.34 m at N, he would fit through neither.
   - He does fit. Art measured one fixed line, and there is a better one about 7 cm beside it at T.
   - I walked a round body through both models in 5 cm steps. At T a radius of 0.37 m gets in and 0.39 m does not. At N 0.45 m still gets in.
   - Unity keeps a skin of 4 cm round the body. With it he needs 0.39 m if it counts in full. So T's door is the first thing to try in the game.
2. **T's sill is about 0.34 m at its highest, not 0.30.** From snow at the height of the drawing that is over his automatic step of 0.30 m. The snow drawn in front of the door is 0.15 m high, and from there he steps over it. The comment in `check_wreck.py`, "the game steps up to 1.10 m by itself", is not right: from 0.35 m up it is a climb with a key (`MoveAct.cs` line 20).
3. **"A roof changes nothing in the game today" is only half right (line 66).** The wind rule does not look at roofs. The fire has a roof rule: under a roof no snow lands on it, and wet wood dries (`WoodFire.cs` lines 232 and 373).
   - A roof has to be entered by hand as a box. Today only one test board is.
   - So the Coder must enter the wreck's roof. The box also decides whether T's hole over the fire counts. That answers part of con 3.
4. **"Stops 92% of the wind" is not what he feels.** The game takes off 85% of that number at most. 92% becomes 78%, and N's 11% becomes 9%. The comparison with the crash hull's 89% is right, because both are the same kind of number.

Holds up:
- All 16 shelter numbers, the floors, the headroom, the distances and the lamp heights repeat.
- Art's copy of the wind rule matches the game's code: five rays, 40 degrees to each side, 24 m, the low ray counts 0.6.
- **T may be turned any way.** I counted the night with Systems' cold rules at each wreck's own height, in the suit, with a fed fire. Even from T's worst side (57% beside the fire) he stays warm on seeds 1, 2 and 3.
- **N with its mouth to the storm kills him.** If the fire burns there as in the open, he is dead after 7.7 and 8.4 minutes on seeds 1 and 2, and at 26 health on seed 3. The page's con 5 is right.
- Triangles, solid shapes, `LIGHT_`, `FIRE_`, `BED_` and the loose door snow are in the files as stated.

**The corrections on the earlier pages:**
- ART-PILOT-1, ART-CLIFF-5, ART-CLIFF-10 and ART-MAST-2 now say what my notes asked.
- `check8.py` now saves only when it gets an output name. Read, not run.
- **ART-MAST-3: 240 m is still too near.** Art's eight sides are 45 degrees apart, and the bad ones lie between them. I drew those eight with Art's own script:

| Two crossed cloths, limit 3 | 22.5 | 67.5 | 112.5 | 157.5 | 202.5 | 247.5 | 292.5 | 337.5 |
|---|---|---|---|---|---|---|---|---|
| 240 m from the mast | 2.4 | 3.0 | 2.3 | 1.3 | 1.4 | **3.4** | 1.7 | 2.1 |
| 270 m from the mast | 2.7 | 2.2 | 2.2 | 1.5 | 1.6 | 2.4 | 1.7 | 1.7 |

   So 270 m holds from all 16 sides.
- **ART-MAST-3 lines 14 and 28 are not corrected.** The tent look is also there at 22.5 and 247.5 degrees. The wound sheet is 15% stronger from its end, not a third.

For the Lead:
- Card art-wreck-s1: "2 cm spare" should read "about 3 cm for the game's 70 cm body, not tried".
- Card or notes with the mast's swap at 240 m: 270 m.

Not proved: no real body went through the door, and nobody has dug the door free. The page says the second itself.
