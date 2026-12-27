# Check: HULL-PICTURE-1, why the picture at his hull place is bad, and a proposed camera mend (Coder 5)

**PASS WITH NOTES as a proposal. The red turns match all twelve logs, and the gain is far larger than the run-to-run noise. It is not ready to merge: aiming was not run, and the aim claim for the new pose does not fit the log.**

Checked at `838d3ccb5` (`survival/look-through-h3`), 28 December, park read to add 510. I read the page, the camera change against `02157ea13`, and all 96 turns in the twelve logs. I opened the four stills. I ran no Unity.

1. **"The aim point is on the far wall" (weak point 3) is not what the log says.** For seed 4 at 315 degrees the log says the middle of the picture meets "body keep-out", the unseen capsule round him, at 0.51 and 0.59 m.
   - It does not name what lies behind the capsule. In the still the middle lies on the floor, not on a wall. The view looks 52 degrees down, and the log finds no wall ahead of him.
   - The same capsule is in the middle in both timed stills of seed 2 at 270, seed 3 at 90 and seed 4 at 270 degrees.
   - Whether a shot from this pose goes where he looks was not run.
2. **The looking-down pose comes in five turns, not one.** It is full on seed 2 at 270 and 315 and on seed 4 at 270 and 315 degrees, looking 50 to 59 degrees down. It is 0.72 in on seed 3 at 90.
   - Both turns at 270 degrees were already inside the limits with the later camera alone. The addition changes them too.
   - The page describes the strange picture for one turn only.
3. **The one red turn is new, it does not "stay".** Seed 2 at 45 degrees is ok with the play branch's camera (0.18 covered). The later camera makes it red (0.28 for 2.33 s), and the addition does not change that.
4. **The later camera goes over his left shoulder in 10 of the 32 turns;** the play branch's camera does so in none. The page says that it does this, not how often.
   - Whether the camera may change shoulder is still an open question for the director.
   - Aiming from the left shoulder has never been shown (my checks of HULL-CAM-1).
5. **The addition mends three turns, not four.** They are seed 2 at 315, seed 3 at 90 and seed 4 at 315 degrees.
   - Seed 3 at 225 reads 0.31 for 0.50 s with and without the addition. It counts red once and ok once by rounding.
6. **The addition does not act on every arm under 0.7 m, as the page and the setting's text say.** It measures the room from another point than the arm it is meant to judge.
   - Seed 3 at 45 degrees has an arm of 0.48 m and seed 3 at 0 degrees 0.65 m; the new pose is 0.00 in both. Seed 1 at 315 has 0.49 m and 0.03.
   - Two of these stay near the time limit of 0.5 s: under half of him in the picture for 0.44 s (seed 3 at 45) and 0.34 s (seed 1 at 315).
7. **Cause A is worded wider than its own table.** In two of its seven rows the wall behind him is not near: "open" on seed 1 at 0, and 2.94 m on seed 3 at 135 degrees. There the near wall is on his right. "A near wall behind or beside him cuts the arm" fits all seven.

**Holds up**

- Red turns of 8 on seeds 1 to 4: play branch's camera 1, 4, 4, 6; the later camera 0, 2, 2, 1; with the addition 0, 1, 0, 0. In all 11 of 32 fall to 1.
- The camera file is the one at `02157ea13` plus the addition and nothing else.
- No wall between his head and the camera in any turn with either new camera. The play branch's camera has one for 0.77 s (seed 2) and 1.62 s (seed 4).
- He rises in 5, 4 and 3 of 8 turns on seed 2 and in all turns on the other seeds. The page says so.
- The four stills are what the page describes, but for the aim point. In the stills of seeds 1 and 2 I see a dark shape along his right arm. It may be the rifle; I cannot tell.
- The page lists the gates that were not run, and that the climber's half is missing.

**Not proved:** aiming and shooting from the new pose or from the left shoulder, turning the view while the pose comes and goes, the walk through the mouth, climbing, the cost, open ground, a pack on his back. Round 9's full aim run on seed 4 is red with the later camera; the page says that stands.

**For the Lead**

- The proposal is really two decisions: taking the later camera (left shoulder included), and the looking-down pose. Both change what the director sees, so both are his to judge by eye.
- Before anything is merged, the aim run is the one that matters most.
