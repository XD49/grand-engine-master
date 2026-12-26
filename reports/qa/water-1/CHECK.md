# Check: WATER-1 step A, he swims and never walks under water

**PASS WITH NOTES, not ready to merge.** The swimming does what the Lead ordered on seed 1. Note 1 is a bug to mend first, and four old gates are still running.

Checked 26 Dec at `fcd68c07d` (game code as run `4a13d73cd`), park read to add 388. I read all the game code that changed, the swim gate, and its four logs, and opened the four stills. Nothing was run by me.

1. **A fall into deep water still hurts him like a fall on hard ground.** This is read from the code, not run.
   - `MoveBody.Step` calls `FallStep` before it asks whether he swims. The first swimming frame counts as a landing, and the drop is measured to his feet, 1.3 m under the surface.
   - The gate's drops were about 1.34 m. A drop is free up to 1.5 m, so the gate could not show it.
   - A jump with Space off the same ice edge adds 0.51 m: about 1.85 m, about 7 health.
   - Walking off a bank 1 m over the water: about 2.3 m, about 13 health.
   - SYS-WATER-1 line 127 says: "Falling into water deeper than the waist does no fall damage. My rule." That is Systems' rule, not yet the director's.
2. **The climb-down now leaves him to that fall.** `DropFloor` counts an edge down to the water's top, so under 1.5 m he walks off. His fall is counted 1.3 m deeper. Mending note 1 mends this too.
3. **"No splash, no sound" is not right.** By the same code, a drop of 1 m or more plays the landing thud on snow and dips the view (`FallHurt.Landed`). So he should hear a snow thud as he goes into the water.
4. **The Office's list of 22 places is not answered.** The page does not name it. By my own measuring, the gate went in or out within about 3 m of rows 1, 7 to 9, 13 and 15 to 17, and crossed row 12. Not touched:
   - rows 2 to 6, the south channel
   - rows 18 and 19, the way home with the core
   - rows 20 to 22, seed 2
5. **cw30 and cw39 are not on the page's list of gates still owed.** cw30's old pass walked 58 s on this lake's bed, so its way home must be walked again on this code.
6. **"Froze to death after about 71 s" is time on the PC's clock.** It comes from the log's time stamps. The gate runs at a fixed 30 frames a game second, so the game's own time may differ. The page does not list the fixed 30 frames as forced.
7. **The stills do not say on them that noon and the start place were forced.** The page does.

**The two changes Coder 4 asked about:**
- **`SlopeAt`:** I found no fault. Only a body that can swim reads it, so machines are untouched. Water under 0.25 m reads the bed as before, and from 0.5 m it reads the surface. On dry land it changes only what lies within reach of deep open water: he no longer slides off a flat edge. The legs and trail gates must still show that.
- **`LetGo`:** I found no fault. It runs only when no climb is on. The climber already set `Player.Held` every frame, and the only other holder is a vehicle seat, which is left out. With full hands it also clears a slowed walk that could have stayed on before.

**Holds up:** 26.1 s over the line, 0 of 784 frames under, 12 of 12 sides, 8 ice edges and 4 banks, lowest camera 0.47 m and lowest head 0.50 m over the water. The two red runs are shown, and each has its mend in the code. The rifle fires.

**Not proved:** the old gates and their "before" runs, the red `WorldDriftTests`, the new water level test (compiled, not run), another lake, a river, night, wood in his hands, a sledge.
