# Check: ART-CLIFF-6, two step pieces for the 2 m jumps

**PASS WITH NOTES.** The four steps hold every shape test. The swap to the far piece at 120 m does not hold on the real cliffs.

Checked at `83eaef5f7`: the page, the sheet, and the scripts. I ran `back11`, `check11` and `cover11` again, on the drawn shapes and on the solid shapes read from the FBX files. I ran no Unity.

1. **At 120 m the swap will show.** The page gives 2.4 to 3.7 grey steps. That is with the cliff foot at the height of the crash. The feet he sees from the crash stand 14 to 41 m higher, where the game's day fog is thinner. I ran Art's own far test again with the foot raised:

   | Worst patch at 120 m | Foot at 0 m | 20 m | 30 m |
   |---|---|---|---|
   | Gully Up | 3.7 | 5.2 | 6.3 |
   | Gully Down | 2.4 | 3.6 | 4.3 |
   | Nose Up | 2.6 | 3.9 | 4.7 |
   | Nose Down | 3.7 | 4.9 | 5.9 |

   Art's limit is 3. This is the same fault as in ART-CLIFF-5, so one new distance can mend both.
2. **Even as written, two of the four are over the limit.** Gully Up and Nose Down are at 3.7. The page calls that "at the edge of what I call invisible" (line 45).
3. **"No bare-hand way up" is a shape test, not a climb.** The page says that lying snow, his jump and the game's ledge finder are left out (line 19). Those three decide it in the game.
4. **One spot to try first in Unity: Gully Down, inside the crack, 17 to 18 m up.** With the older, looser limit it has a row of places there. The plain wall has no such row. It starts far above the ground, so it is no way up by itself.

**Is the new limit fair? Yes.**
- The new patch is 0.5 m wide. His body in the game is 0.7 m wide, so the limit is still on the strict side.
- With the old limit the plain wall gives 41 places and the four steps give 30, 55, 44 and 38. So the steps are about as bare as the wall he approved.
- The ledge wall still gives 3,285. The test can find a real ledge.
- Not counting the slanted front test is right. It calls the plain wall climbable too: 185 and 1,446 holds.

Holds up: 0.000 m at the sides and at the snow caps, 0 holds, 0 places, 0% bare rock, one closed solid shape in every file.

Not proved: a ledge piece beside a step (the page forbids it), and how it looks in the game.
