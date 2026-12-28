# Check: FIRE-STATUS-1, dawn runs on real time

**PASS WITH NOTES for the page and the gate. FIRE-STATUS-1 itself stays open: the count can still make a false promise.**

Checked at `cd023c6d2` on `survival/fire-status-gate-1`, 25 Dec: the page, the gate change, all seven line files, the normal gate's lines, the count's code and the new still. I ran no Unity. Newest park note: add 231.

1. **The page leaves out the clearest difference between the bad run and the good ones.** Each log has three parts. When he left in fd32, the two logs still in flame were burning in 1 and 2 of 3 parts. In all six good runs every flaming log was burning in 3 of 3. This is one bad run, so it is a lead and not a proven cause.
2. **"Two of the four logs were already glowing" does not explain fd32.** The same was true of fd31 and fd41, and both had a flame at dawn.
3. **The count jumps during the whole burn, not only "near the end".** Nobody feeds the fire, yet the count goes up. In fd42 it goes from 31.1 to 40.6 minutes in 30 s. In fd43 it goes from 22.1 to 27.3 minutes in 30 s, about 25 minutes in. In fd120 no 30 s step does this. If dawn falls inside such a jump, the words can change with nothing done to the fire.
4. **Systems' 10% limit is broken in 2 of 7 runs** (19% and 30%). The page says so. The normal gate's 1% is one fire in the open wind, so its PASS does not cover this.
5. **The finer-step test was not run on fd32, fd33, fd31 or fd120.** The page says that it clears the step for good runs only, and that is right.
6. **Still owed, and named on the page:** the rule for a fire he walks away from, and the wall change (1.3 to 4.3 s; Systems asks for one).

Holds up:

- All seven table rows match the log lines. I worked out the percentages again.
- The time is now `Time.time` in steps 6 and 7, and dawn is read at 0.00 s in every run.
- The still matches its line: at dawn one log has a small flame and the rest glow. The forced clock and the test walls are named in the caption.
- Only the gate file changed. The normal gate passed with 0 errors.
- My five corrections of the first page are all taken over correctly.

Not proved: why fd32 ended early; why the first page's run 1 burned so short; the crash world; a running clock from dusk; a "Lasts" with more than 112 s to spare.

For the Lead: the words were true in 6 of 7 runs. The false one had 22 s to spare. That is not a reason to raise the 15 s margin, because the count was 137 s too long there.

## Older check

# Check: FIRE-STATUS-1, a fire left alone until dawn

**SEND BACK. One of the two red runs is a timing fault in the gate. The other is a real false "Lasts the night", and it is larger than the page says.**

Checked at `80f59cf12` on `survival/fire-status-gate-1`, 25 Dec: the page, the gate's code, the three line files, the four stills. I ran no Unity. The times below are my sums from the gate's code and lines. Newest park note: add 227.

1. **Run 2 did have a flame at dawn, by my sum.** The gate adds 5 s for each step (`FireStatusGate.cs`, step 7: `seen7 += 5f`). A step really burns about 5.17 s: 19 frames at 8 times speed, then 3 more frames. The last flame was seen at step 99, so about 511 s after he left; dawn was at 498 s. The gate's own line agrees that it looked late: "at dawn (clock 07:19)" is about 32 s after 07:00.
2. **So the page's main reason falls away.** "15 s is too thin" rests on counts 6% and 8% too long. With the real time they are about 2% and 5%. Run 3's last flame is then about 59 s after dawn, not 43 s.
3. **Run 1 is a real fault, and not only near the edge.** After the second feeding the count said 30.6 minutes. The flame ended about 12.8 minutes later. The words were "Lasts the night" with dawn set 28.6 minutes away, and again after the wall was put back. In runs 2 and 3 the same sum fits: 46.5 said and about 49 real, 50.7 said and about 47 real.
4. **"55% too long" is the wrong way round.** When he left, the count said 356 s and the flame lasted about 165 s. The count was about 2.2 times too long.
5. **"In all three the fire still gave 5 to 10 kW at dawn with no flame" is wrong for run 3.** Its line and its still show a flame.
6. **Step 6 has the same timing fault.** Its last run said 14.4 minutes against 14.8. The real time is about 15.3, so 6% off and not 3%. It stays under Systems' limit of 10%.
7. **Still owed from before:** the rule for a fire he walks away from, and the wall change. In these runs it took 1.3 to 4.3 s; Systems asks for one second.

Holds up:
- Only the gate file changed. The new step is skipped without `FS_DAWN_S`.
- The forced clock, test walls, held wind and laid logs are named on the page and in the captions.
- The stills match the lines: no flame in run 1 at dawn, a flame in run 3.
- Whether a glow counts is already answered: SYS-COAL-2 section 5 says the words go by the flame.

Not proved: why run 1 burned so short; a "Lasts" with minutes to spare left alone until dawn; the crash world; the normal gate after this change.

For the Lead: do not raise the 15 s margin on these runs. A margin would not have caught run 1.

## Older check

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
