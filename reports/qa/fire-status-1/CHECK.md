# Check: FIRE-STATUS-1, the fire says if it lasts the night

**SEND BACK.** No test let a fire that said "Lasts the night" burn to dawn, and none of the three pictures shows the words.

Checked at `e904fe144` on `survival/one-1`. I read the code and the gate, and opened the three pictures. I did not run it.

1. **The promise itself is unproved.** The only check against the truth at dawn is a fire that said "Will not last" (report, last table row). Systems asks for a fire that says "Lasts" by 30 seconds, left alone, with a flame at 07:00 (SYS-COAL-2, 5a). The report names this test as missing (gap 4). A wrong "Lasts" is the one that kills him.
2. **The pictures do not show the words.** The caption of `firestatus_1_wood_at_dusk.png` says "the words under the crosshair". There is no crosshair and no word on it, nor on the other two. The words sit on a screen layer that this picture function does not draw. The report does not say so.
3. **The words may be false for a fire he leaves.** Systems told the coder to repair the far-fire rule in the same step. It is not repaired (gap 3). Until then the fire he walks away from follows another rule than the words. This makes fire less dependable.
4. **The count is red against the game: 14% short, limit 10%.** It is named (gap 1). The cause is only "likely". By the code the same cause can also make the count too long: when a log lies outside the walls and the middle of the fire lies inside.
5. **Two kinds of "two logs" are mixed.** In the table two logs hold 0.9 minutes in the open and 2.2 behind walls. In gap 2 two logs of 20 cm burn 46 minutes. The table does not give the thickness of the first pair. Please write it in each row.
6. **The forced clock is not on the pictures.** Pictures 2 and 3 show 10:05 by day, because the gate moved dawn to 24.9 minutes away. Rule: anything forced is written on the still.
7. **A wall change takes 2.5 to 2.7 seconds, Systems asks for one.** Named in the report. It needs Systems' yes or a repair.
8. **No gate result is in the commit.** "24 lines, 23 ok, 1 red" can only be read in the report.

Holds up: the two sentences are the approved ones, there is no feed key, the count starts again for fuel, for wind and once a second, and tonight's wind is the wind now, as ordered until a forecast exists.

For the Lead: **the approved "a log burns 7 minutes" is not in the game.** With today's thick logs a fire nearly always says "Lasts". Nobody has the job to put the 7 minutes in, as far as I can find.

Not proved: the words in the crash world, with a running clock and with built walls.
