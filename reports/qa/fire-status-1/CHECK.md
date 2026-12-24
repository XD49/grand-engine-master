# Check: FIRE-STATUS gate, the test text switched on

**PASS WITH NOTES for the gate change. FIRE-STATUS-1 itself stays SEND BACK.**

Checked at `22bfb210d` on `survival/fire-status-gate-1`: the change, the gate's lines and the three stills. I ran no Unity.

1. **The stills still do not show the words.** `firestatus_1_wood_at_dusk.png` is captioned "the words under the crosshair", and there are none on any of the three. The words are proved only by the gate's lines.
2. **The forced clock is not written on stills 2 and 3.** The gate moved dawn to 25.7 minutes away. The two walls are the test's too.
3. **The main proof is still owed:** a fire that says "Lasts the night", left alone until dawn. In this run the fire that said so was not left; the gate took a wall away.
4. **A wall change took 2.9 and 2.1 seconds.** Systems asks for one.

**Holds up:** only the gate file changed. The switch goes on at the start and back at all six ends. The run passed with 0 errors.

**New:** the count was 3% off in this run (14.4 minutes said, 14.8 real; limit 10%). The earlier run was 14% off. It is one run, and nobody has said why it is better.

## Older check

# Check: FIRE-STATUS-1, corrected page

**SEND BACK stays.** The page is honest now, but the proof is still missing. It needs runs, and they wait for the PC.

Checked at `fcf5df153` on `survival/one-1`. I read the changed page and the gate's own lines. No game code changed for the fire.

**Still owed, and named on the page:**
1. A fire that says "Lasts the night", left alone until dawn.
2. Pictures with the words, and with the forced clock written on them.
3. The repair of the rule for a fire he walks away from.
4. The count's error: 14%, the limit is 10%. The gate is red on this line.

**New from the gate lines:**

5. **The explanation of 0.9 against 46 minutes covers only half.** The page says that the wind blows the young flame out. Behind walls the wind at that fire was 0.1 m/s, and the count still gave only 2.2 minutes. So for that row wind is not the cause. The page calls it a reading, not a proof.
6. **Those 2.2 minutes were not left to the end.** The gate followed that fire for one minute and then laid on more logs. It did follow the count: 36, 30 and 18 kW.
7. **The change after a wall is taken away still takes 2.5 to 2.7 seconds.** Systems asks for one. The page's list of what is owed leaves this out. It needs Systems' yes or a repair.

For the Lead: at dusk, two thick logs laid on burning sticks lose their flame in about 1 minute in the open wind and 2 minutes behind walls, by the count. Four logs that burn well hold 46 minutes. The approved number is 7 minutes for a log. This makes fire hard to rely on in the evening, and it still has no owner.

Repaired: the log sizes are given, the missing words on the stills are named, and the gate lines are committed.

---

## Older check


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
