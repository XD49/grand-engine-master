# Check: FIRE-WORDS-1, a second fire with a wrong yes, and the narrower "too soon" (945cc90e4) (Coder 2)

**PASS WITH NOTES as a worked-out page. Nothing is built.** The second fire is real, and my own tables missed it too.

Checked at `945cc90e4`, 27 Dec, park read to add 461. I counted it again with my own script: 20 calm fires, flat 15 s, dawn from 400 to 1800 s in steps of 25.

1. **Same result.** The plain count gives a wrong yes at two fires: the slope fire with dawn 650 s or more off, and "side by side, 2" of run 2 on flat ground with dawn 1350 to 1550 s off, up to 10 counts. The three states give none at any step.
2. **My check of `b2384fe64` says "60, one fire" at 1200 and 1800 s.** Those rows are right, but they step over the second fire.
3. Older text on the page still says every wrong yes is the slope fire. Coder 2 says so. Please mend it where it stands.
4. The slope limit rests on one fire: 17 degrees catches it, 18 does not. The page says it.
5. The Lead has ruled (add 459): the wide one stays as built until the wind, four-log and 47 cm fires are in.

**Not checked:** the slope and moved-log rows, and the arithmetic for share 0.87 with the 15 % margin.

---

## Older check

### Check: FIRE-WORDS-1, the page with the right night (e81e38443) (Coder 2)

**The numbers are right now. The verdict of `b2384fe64` stands: PASS WITH NOTES for the runs, no merge pass.**

Checked at `e81e38443`, 27 Dec: the page and `facts/night.txt`. No game code changed.

1. The new table has the night at 600 s and dawn at one fixed moment. All five of my rows come out the same.
2. The old tables stay and are marked wrong.
3. The page says it plainly: at nightfall "too soon" shows for about 5 of the 10 minutes in 14 of 20 fires, and all of those fires lasted. The guard changes the outcome of one fire only, the slope fire, with dawn 700 s or more off.
4. The third state is still a stand-in until the director has seen the card. The card needs these numbers.

---

## Older check

### Check: FIRE-WORDS-1, the guard and the third state (b2384fe64, with 3b13d13bb and f920560c4) (Coder 2)

**PASS WITH NOTES for the runs, by reading. No merge pass: no test of the guard has run. The table under the Lead's ruling uses the wrong night, and part of that is my fault.**

Checked at `b2384fe64`, 27 Dec, park read to add 457: the code, the tests, the roll log, the page, the clock settings. I ran `guard2.py` again: same output. I ran no Unity.

**The numbers**
1. **The night is 600 s, not 370, and dawn can be up to 1800 s off, not 550.** `OneDaySettings.asset` has 20 min of day and 10 of night. Coder 2's own gate logs say "at dusk … dawn in 10.0 min", and line 380 of the page says 600 s. 550 s is only the crash's start at 20:00. **I wrote "up to about 550 s" in my last check without looking at the clock. That was wrong, and it went into the page and to the Lead.**
2. **A table row is not a night.** Each row keeps dawn the same distance away while the fire burns. In play it comes nearer. I repeated that fault in my own rows. Counted with dawn at one fixed moment, the same 20 calm fires, the game's flat 15 s, the state kept as the code keeps it:

   | dawn, after the laying | plain count: wrong yes | three states: wrong yes / wrong no | "Too soon to tell" |
   |---|---|---|---|
   | 550 s (the 20:00 start) | 0 | 0 / 69 of 1594 | never |
   | 600 s (laid at nightfall) | 0 | 0 / 107 of 1654 | 14 of 20 fires, to about 5 min |
   | 700 s | 60, one fire | 0 / 19 of 1787 | 14 of 20 |
   | 1200 s | 60, one fire | 0 / 45 of 2111 | 14 of 20 |
   | 1800 s (laid at dawn) | 60, one fire | 0 / 11 of 2146 | 15 of 20 |

   With the ruled margin the 20:00 start also shows it: 13 of 20 fires, for about 2.5 min.
3. **What that changes.** At nightfall most of these fires say "too soon" for the first 5 of the 10 minutes. The page says this happens "by day" and in 5 to 6 % of counts at night. The ruling itself still gets no wrong yes at any length. The page and the card to the director need the right night.
4. **The page's own warning applies now.** It says "If the night is ever made longer than about 10 min this must be read again". It is 10 min.

**The code**
5. **The table still takes "sticks burn" as the first 330 s.** The game asks for a burning stick. My table has the same limit. The gate now writes it at each count, so the next runs can answer it.
6. **The third words are not the director's yet.** His two texts are "Lasts the night" and "Will not last the night" (`fire-status-and-forecast`). The page says it goes to him as a card. Until then it stays a stand-in.
7. **One test is red: two logs at 33.75 degrees went 10 and 10 cm, limit 10.** It is told openly. Whether `1ab3a149e` made it is not known.

**Holds up:**
- A yes needs both counts. Only the guard short gives "too soon". The plain count short gives no.
- The second count is made only after a plain yes, in a frame of its own, by the same code the gate uses.
- After `1ab3a149e`: 235 of 236 tests; a body made new goes 0.0 cm in 8 directions, five times.
- My notes on the slope test, the commit names and the log mend are answered. The slope test is written, not run.

**Not proved:** the guard's test, the slope test, wind, four logs, the 47 cm fire, the longest frame with a second copy, the fire-status gate with three states. All my counts are calm fires.

---

## Older check

### Check: FIRE-WORDS-1, a body made new (1ab3a149e) and the calm fires (4dcbace53) (Coder 2)

**PASS WITH NOTES for the runs. The mend may stay on the branch and the queued fires may run on it. No merge pass.** The mend's sum is right for level ground. On a slope it does not mend the fault.

Checked at `1ab3a149e`, 27 Dec, park read to add 454: the code change, the roll tests, all six new facts files, the new page part. I ran `guard.py` again: the output is the same as the committed file. I ran no Unity.

**The mend (WoodBodies.cs)**
1. **On a slope a log can still move at EVERY load, not once.** "Flat" is taken from the level. On ground that slopes sideways under the log, the new body starts off its flat by the slope's angle, up to 22.5 degrees. The next load starts it there again. The page says "may still tip once after a load". In the red test 11 to 17 degrees off was 1 to 7 cm each time.
2. **No test loads a log on a slope.** The body-made-new test is on level ground only. `ALogStillMovesWhereItShould` does lay logs on 10 to 45 degrees, so it must be run again on this commit, because every new body now starts differently. Please add the slope case to the new test, or write on the page that it is not covered.
3. **The mend is not run.** The five red directions must be green on it, and the balanced 22.5 log read again.
4. **The fires after this commit are not the same as the 31 before it.** A newly laid log now starts on a flat. So the wind and four-log fires cannot be compared one to one with the calm sets. Name the commit on each set.

**The guard numbers**
5. **The page has no row between 370 and 600 s to dawn.** 370 s is dawn counted from nightfall. A fire laid by day has dawn up to about 550 s off. I ran the same script for those lengths, with the mend, 20 fires:

   | dawn in | plain count: wrong yes | the milder guard: wrong yes / wrong no in the first 330 s |
   |---|---|---|
   | 370 s | 0 | 0 / 160 of 1294 |
   | 450 s | 6 | 0 / 444 of 1294 |
   | 500 s | 22 | 0 / 665 of 1294 |
   | 550 s | 39 | 0 / 854 of 1294 |

   All the wrong yes are the slope fire. So "guards against nothing that happened" is true at 370 s only. The Lead's ruling (add 454) quotes 160 of 1294; for a fire laid before nightfall the milder guard says a wrong no up to 854 of 1294 times.
6. **The table uses a flat 15 s margin.** The ruled margin is 10 % of the time to dawn, never under 15 s: 37 s at 370 s, 55 s at 550 s. The table should be made again with it. Wrong no will rise.
7. **"No wrong yes at any of the four lengths" holds only with the log mend.** Before the mend the milder guard gives 1, 2 and 8 wrong yes at 370, 600 and 1200 s. The page should say so.

**Holds up:**
- The turn is right: the prism's flats lie at every 45 degrees round the axis, and the code turns the nearest one down. The log's place and direction do not change.
- Red test: 5 of 8 directions, 1.0 to 7 cm each time, 4.9 to 17.5 cm after five.
- Out before 40 min: 5 of 11, 1 of 11, 3 of 9. No measure: 1, 1 and 3 of 12.
- Log moved, middle and most: 38 and 62, 8 and 18, 16 and 58 cm.
- Counts too long: 5 fires before, 0 and 3 with the mend. Two of the three lay 13 to 19 cm apart from the start; the third is the slope fire (10.5 min, 164 min said first).
- All 31 fires burnt over 600 s; the shortest 612 s.

**Not proved:** wind, four logs, the 47 cm fire, the mend itself. These are calm fires, 20 with the mend.

---

## Older check

### Check: FIRE-WORDS-1, the mend for the travelling logs (Coder 2)

**PASS WITH NOTES: the code may be used for the reruns. Not a merge pass yet.** The cause is shown before the mend, the mend fits it, and the wood is not glued. It is proved in tests on flat ground only.

Checked at `b153983fe` (`WoodBodies.cs`, 5 lines in, 2 out), page `ca773ecb6`, 26 Dec, park read to add 447. I read the code round it, both test outputs and the test file. I ran no Unity.

1. **The side is still lost when a body is made new.** The body forgets its side when the wood gets a new body: after a load, or when its page of the world comes back (`Drop`, then `Add`, which starts from no turn). By reading, such a log can stand on an edge again and tip once at its first wake, 1 to 6 cm. Once, not again and again. It is not tested and not on the page.
2. **Two logs still close up in two of four directions.** At 0 and 34 degrees the gap goes from 5 to 0 cm after the mend, with 6 and 4 cm in one second at 171 s for the 34 degree pair. So the count still meets moves it cannot know. The test only asks for under 10 cm.
3. **At 0 degrees nothing is better.** The logs went 2 and 7 cm before, 6 and 5 after. That fits the cause: at 0 degrees a log already lies on a flat.
4. **The changed test for the balanced log is fair.** It allows one fall, only from an edge, under 5 cm, and nothing after it. It has not run yet, so the last full run stays 226 of 228.
5. **The wood pile's rises changed a lot, not only the one pop.** Tips over 2 cm per pile, seeds 1 to 5: before 0, 6, 1, 196, 1; after 25, 4, 4, 3, 52. The highest was 6.2 cm, now 12.0 cm (seed 4). Tips are not counted as a fault by the test. The page gives the pops only.
6. **The hull mouth fire is called calm, but the weather was a blizzard.** The walk's log says so at 23:53. The page means that no wind reached the fire. The stored files do not hold the wind there, so I could not check that.

**Holds up:**
- Untouched log, woken ten times: 10 to 34 cm in 5 of 8 directions before, 0 after.
- Two logs on burning sticks: 2 to 55 cm before, 1 to 9 after.
- Slopes, the drop and the lost rest are as before. Pushed: 24 to 25 cm in all four directions (6 to 25 before).
- Only the turn is changed. Friction, waking, freezing and the floor rule are not touched.
- Hull mouth: the eleven jumps of the told end each come in the same second as a change in the branches' heat. That the branches moved is read from the heat, as the page says.

**Not proved:** a real fire in the game, wind, uneven ground, crossed or dropped logs on burning sticks, normal speed, the hull mouth after the mend.

**Before a merge I need:** the calm fires with and without the mend, the wind rounds, the full tests, the hull mouth walk again, and one log woken after a load.

---

## Older check

### Check: FIRE-WORDS-1, logs move apart in most two-log fires (Coder 2)

**PASS WITH NOTES as a finding.** 8 of the 11 measured fires went out early while the count said hours, and in the six replayed fires the wood's moves are the cause. Nothing is mended, and only a calm is measured.

Checked at `0e395b51a`, 26 Dec (run on `f74fe3556`), park read to add 442. I recounted the stored run (`roll_calm_run1.txt`, 1,297 lines) and read the code that lays and moves the wood. I ran no Unity. The newer tests at `13e438671` are not read.

1. **What the 12 cm gap costs is not on the page.** Side by side 1 burnt past the hour. With 12 cm its count fell to 5 min at 346 s and to 0 from about 10 min on. The fire then had over 50 min left. So with the guard this fire reads as nearly out. The rule allows words that err short, but the Lead should know the size. The other two lasting fires keep their long counts with 12 cm.
2. **The cause is not proved for the two fires that lasted about half an hour** (as the gate lays them 2, 30.9 min; dropped 3, 32.7 min). The code drops the replay after 900 s, so they have none. The page says "six fires", but not that these two are left out. They are also the only two behind "after the sticks no count with 12 cm was too long" (47 and 25 counts).
3. **"Roll apart" is in the heading, but the page says it does not know if they roll, slide or are pushed.** The code holds back rolling: every physics step a log keeps only 20 % of its spin about its own length (`WoodBodies.cs`, `NoRoll`, `RollKeep`). "Move apart" is what is shown.
4. **"Side by side, as the armful is laid on a fire" copies the spacing, not the moment.** The gate lays the logs on cold sticks and then lights them. In the game the armful goes onto a fire that already burns.
5. **Crossed 2 was not alone.** Its replay lists 3 pieces of a neighbour fire in the copy. The other five list none. Its end is still matched by the moves alone (609 s).
6. **The run was at six times speed**, and the section does not say so. The wood's physics step is the same length as in play. That logs go as far at normal speed is not shown.
7. The heading has an empty place: "twelve new fires in a calm, )".

**Holds up:**
- All ends, gaps and first counts in the table. Six fires out after 10.4 to 10.5 min, first counts 1.9 to 3.2 hours.
- Six replays: with the moves alone each ends within 1 s of the real burn. Snow, shelter, wind and joined sticks change nothing.
- Logs moved 2 to 72 cm while the sticks burnt. Five pairs were within 9 cm when the sticks were out; three of them burnt past the hour.
- With 12 cm, hours were still counted in six of the eight. After the sticks, 21 of 25 counts with 8 cm were too long in one fire.
- The gate's own FAIL (timeout), the thin numbers and the missing wind rounds are told first.

**Not proved:** 3 and 6 m/s, four logs, the 47 cm fire, normal speed, a log laid on a burning fire, and why the logs go so far.

---

## Older check

### Check: FIRE-WORDS-1, four logs burnt to the end in a calm (Coder 2)

**PASS WITH NOTES.** With two more logs laid on top of the first two, the count held to the end in all three fires. The words are still not ready: nothing is mended.

**Corrected, 26 Dec:** I repeated the page's "laid across" without looking. The gate's code lays the second pair the same way as the first, each log turned about 14 degrees. Crossed logs are not measured. I also gave 124 s as the start of the judged counts; that is when the second pair caught. The code judges from 60 s after the laying at 109 s, so from 169 s. Coder 2 found both. All three notes below are settled on the page at `963359eef`.

Checked at `92b526b49`, 26 Dec (run on `36bcb580b`), park read to add 435. I recounted the stored run (336 lines). I ran no Unity.

1. **"0 of 566 counts too long" starts at 169 s, a minute after the second pair was laid.** Before that the same fires said up to 179, 53 and 187 min, and fell to 9, 9 and 54 min before the second pair came. Those counts are not judged, because wood was added. The page tells the fall, but not that it lies outside the 566.
2. **All three first pairs were rolling apart, not two.** Fire 3 went from 177 to 54 min in the last seconds before the second pair (logs 1 to 11 cm apart). The page names only the two that reached 10 min.
3. **"Whatever the fire's size" is shown for 2 to 6 pieces only.** All 13 steps of 3.15 to 3.24 ms are in fires of 2, 4 or 6 pieces. The six heat steps this run lists with 7 to 14 pieces took 3.41 to 5.11 ms.

**Holds up:**
- Out after 154.7, 150.0 and 150.0 min; first counts 147, 154 and 147; real 152, 147 and 147. The two logs beside them: 10.5 min.
- 15 of 121,097 steps over 2.5 ms, all 15 listed, the longest 5.29, none with a finished collection, two of them outside the heat part.
- 13 of 30 listed steps in the two runs. This project has the memory slices on, and no script changes their length. That this is the cause is marked as not proved.
- The page says that a calm does not prove the 130.7 min behind walls, and that it is one run and one way to lay the logs.
- My seven notes on the flip are on the page (`f74fe3556`).

**Not proved:** four logs behind walls, in wind, or crossed.

---

## Older check

### Check: FIRE-WORDS-1, the cause of the two-log flip (Coder 2)

**PASS WITH NOTES as a finding. The words are still not ready: nothing is mended, and the page says so.** The distance between the logs does change the count from hours to minutes, and logs do roll while they burn. But that explains one of the three fires counted too long, not all.

Checked at `4e32d20e3`, 26 Dec (run on `0e72c4671`), park read to add 432. I recounted the stored run (561 lines) and the map. I ran no Unity and did not rerun the map. The newer gate `d789f1177` has no run yet.

1. **Rolling explains one of the three fires counted too long.**
   - The 47 cm fire moved by 3 cm at most in the whole burn, yet 43 of its 50 counts were too long. Its told end crept nearer all the time: 500 s, then 470, 450 and 391. So the count runs too slow there, without any roll. The page calls it unexplained, which is right.
   - The calm pair two hours in (said 32.4 min, real 28.2) has no cause on the page, and the page does not say that one is open.
2. **"So both answers of the five burns were right for the wood as it lay" is not proved.** The logs of those five burns hold no distance between the logs. It is a likely reading, not a result.
3. **Run 1's flip at dusk is not covered by the map.** There the same two logs counted 9.1 min behind walls and 17.5 min in the open wind. In the map, wind makes a pair last longer in one place only, by 0.3 min (16 cm near, 30 cm far, 10.3 to 10.6). The page says "only the edge can do that". The map does not show it.
4. **The worst wrong count was a short one, and the page leaves that out.** The fire that said 61.8 min was counted too long from 16 s to 31 s after the start. From 34 s on it said about 6 min, and that was right. The danger is a man who reads the words in those first seconds and leaves.
5. **All 11 jumps not given to the wood are in one fire** (6 m/s, laid 40 cm apart), and 8 of them are one thing. For its last 7 minutes the count said 0 s while one log still flamed. That is the safe side, but it is a wrong count and the page does not name it. Three are left to explain: at 661, 1,201 and 1,801 s.
6. **The slow step: the log lists 15 of the 17 steps over 2.5 ms.** The shortest one listed is 3.17 ms. So "the twelve of 2.5 to 4.6 ms had no finished collection" is shown for ten.
7. **The page's table skips the 10 cm row,** which lies between its two groups: 75 to 149 min.

**Holds up:**
- 1.08 kW to keep a 20 cm log's flame: the rule in WoodFire.cs gives it.
- The table's other rows match the map.
- All eight burns, the first counts, 3 of 8 too long, 28 jumps and 17 by the wood match the log.
- The pair that went from 3 to 24 cm in 6 s and was back at 0.4 cm about 90 s later is in the log.
- 232,961 steps, middle 0.04 ms, longest 10.3 ms; the five longest each had one memory collection. The sort as the cause is marked as not proved.
- My five notes on the five burns are on the page (`36bcb580b`).
- No share of the time can cover a fall of ten times: right by the numbers.

**Not proved:** how often logs roll in play (one run, eight fires); that a safety gap covers it; four logs behind walls to the end.

---

## Older check

### Check: FIRE-WORDS-1, five burns at the game's wood life (Coder 2)

**PASS WITH NOTES as a report. The words are not ready: all five gates are red.** The page's numbers match the logs, and it says plainly what is wrong. But the "over 130 min" reaches further than the page says.

Checked at `949976110`, 26 Dec (burns on `ee75a0443`), park read to add 429. I read all five gate logs and ran `fit5.py` on the stored small fires. I ran no Unity.

1. **"Over 130 min" is not only on two fresh logs. The four-log fire behind walls counts 130.7 min in all five runs.**
   - Check 3 passes in runs 2 to 5 on that answer. No run burnt such a fire to its end: every long burn had the upwind wall gone.
   - So "Lasts the night" on a well fed walled fire is unproved in length too. It may be true.
   - The new gate (`0e72c4671`) burns only two logs, in a calm and at 6 m/s. It will not settle the four.
2. **The flip shows in run 1 already at dusk.** The same two logs were counted at 9.1 min behind the walls and 17.5 min in the open wind of 6 m/s. More wind gave a longer count. Runs 3, 4 and 5 say 2.4 min there. The page does not name it.
3. **The slow single step is not one event.** The longest single step was 2.51, 8.60, 2.76, 1.16 and 2.82 ms. In four of five runs one step alone breaks the 2.5 ms limit, so a smaller share of the frame cannot mend it. The page and the message name only the 8.6.
4. **The silence is longer than the page says.** Point 7 says "up to 1.4 s". These five runs give 2.10, 2.27, 2.75, 2.32 and 2.43 s. It is still the forced case only; walking up is 0.0 s in all five.
5. **Check 7: the page tells only the runs that went red.** In runs 1 and 4 the first words at half power were "Will not last the night", on fires that burnt 12 and 20 min past the dawn at 29.0. By the page's own reading of this check, those words were too gloomy. That is the safe side, but it is not said.

**Holds up:**
- The table of five: +7, -4, +16, -17, +25 %, and within 3.2 % with the wood moved as it moved.
- 0.87 is the largest full percent with none of the five over 10 % long: 9 % long, 27 % short at worst.
- The margin table comes out the same: 16 of 479 and 11 of 174 with 10 %, 0 and 11 with 15 % for two minutes. The price of 12.6 and 13.2 min too. The page says these are a fit, not a proof.
- Check 4 is wrong, not the words: every fire burnt past the dawn at 29.0 min.
- No errors logged in any run.

**Not proved:** that the distance of the logs makes the flip. The page says so. An older run did show jumps of up to 153 s from logs settling by 2 to 9 cm (page, point 9).

---

## Older check

### Check: FIRE-WORDS-1, three hull walks on the new count (Coder 2)

**Read again at `511a3b176`, 26 Dec:** the page now says that the cold dry 20 cm log has no measure. Settled.

**The rewritten tests read at `18195f1d7`, 26 Dec: the page matches the stored file.** 211 of 212 pass, the red one is the crib on seed 1. In the tests, snow changes only the single branch, and the page says so. Three cases have no measure, which the page does not say: a cold dry 20 cm log on 5, 7 and 10 kW, because the fire lit the log after 20 to 21 s. The stored file is a summary of the run, not its full log. Still owed: the five burns at x3 (the first one failed checks 3 and 4, says Coder 2), the red small-fires gate, the crib.

**Read again at `0549f08f9`, 26 Dec: notes 1, 2 and 3 are settled.** Walk 3 has its blizzard measure on the page, the 22 % stands beside 120/110, and the counts just over 10 % are named. Coder 2 counts 11 or 12 a walk with 10 s or more left; my 20 took in the last seconds too. The tests and the five burns are still owed.

**PASS WITH NOTES for the walks.** In the blizzard and by day the new count is right within 7 s and 4 s. The words are still not ready: the small-fires gate is red and the rewritten tests have no result.

Checked 26 Dec at `ddc6f0f9a` (`survival/fire-words-1`; build `6b410b2f1`, game code the same as `32bc80fab`), park read to add 416. I ran `over.py` and `ahead.py` on all six logs and counted again from the raw lines with my own script. I ran no Unity.

1. **Walk 3 does have a blizzard measure, and it is good.**
   - The page says "no measure, he fed it before it went out". The log says the flames were out from 407.5 s, and the new branch came at 408.1 s.
   - `over.py` misses it: it only sees an end when the flames stay away for 20 s. Here they were back after 10 s.
   - Counted to the last flame at 406.5 s: 0 of 120 too long, worst +7 s (128 said, 121 real). Without snow the same counts are 137 to 141 s over.
2. **Walk 3, first burn, calm: 33 of 163 too long, 10 s at most.** The page says the cause is not shown. Near its end the share is larger than "120/110" suggests: 38 said, 31 real, 22 % too long. The planned margin of at least 15 s covers all 33.
3. **"Right to 7 s" leans on the 5 s allowance near the end.** In the blizzard about 20 counts in each of walks 1 and 2 are just over 10 % too long, but by under 5 s (28 said, 25 real). That is small, and the margin covers it.
4. **One count took 2.81 ms a frame**, over the 2.5 ms limit. The page says so. The whole frame was not measured.

**A correction to my own older check:** I passed 198, 199 and 198 for the old day burn. By the rule written on the page it is 242 of 384, 250 of 382 and 244 of 397. Coder 2 found it; I confirm it.

**Holds up:**
- **Falling snow is the cause of the blizzard miss and of the day miss.** The same counts made without snow give the old misses back: 67 to 153 s over in the blizzard, 18 to 27 s by day. My doubt from the third burn is settled: there the count is right with or without snow, and its wood burnt to the very end (0.15 left) in all three walks. The day branch went out with 0.21 left, the blizzard branch with 0.27 to 0.42.
- Day: 0 of 383, 0 of 395, 0 of 288, worst +4 s. Third burn: 0 of 69, 70, 50.
- No false "Lasts the night" in the three walks. It came only from 416 to 434 s, on fires that burnt 51 to 72 s past dawn.
- No count of a burn with a known end was too long by more than the planned margin (10 %, at least 15 s).
- The weather told ahead was wrong only around the turns, as the page says.

**Not proved:** the three walks are one course with one kind of branch, so they show that it repeats. Other wood, a log, a joined crib and a stronger wind at the hull are not in them. The five burns and the tests are still to come.

**For the Lead:** nothing to decide. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, small-fires run 3 and the fire tests (page `af62b7669`, runs on code `32bc80fab`)

**PASS WITH NOTES for the page. The words are NOT ready: the gate is red, and the new tests that should prove the mends have not run.**

**Page mends read at `ee75a0443` (page only): notes 4, 5, 6 and 7 are settled.** Notes 1, 2 and 3 stay open: the gate is red, the margin does not cover the three red cases, and the rewritten tests have not run.

Checked: the run 3 log, the every-second trace, the test results, the new test code, the page, and `worst.py`, which I ran again on the two files. The page `af62b7669` came after the message (`a751f5042`), so I read that one. No Unity was run.

1. **The gate still fails: 4 checks in 3 cases.** At 6 m/s, a log and 2 sticks on a fresh fire: 546 s said, 479 s real, 14 % too long, and 101 of 479 later counts too long. At 6 m/s, one stick on a settled fire: 11 of 174, worst 76 said and 35 real. In snow, a log and 2 sticks on a settled fire: 1 of 259. The page says all this.
2. **A false "Lasts the night" is still possible in all three cases, even with the margin of 10 % and at least 15 s.** My rerun gives the page's own counts: 98 of 479, 11 of 174 and 1 of 258. The margin rule is not built yet, so this is arithmetic, not the game.
3. **The mends are not proved by tests.** Six of the seven failed tests are the new ones for snow, the weather told ahead and the cold branch. They were set up wrong, are rewritten, and have only been compiled. The replays in the gate log speak for the mends in snow, but they are replays of single fires.
4. **"The big miss goes with the log more than with the first minutes" (page, under the new table) is wider than the run.** Five unjoined fires with a log were measured. Two missed by more than 10 s (+121 and +47 s). The other three missed by 8 s at most: calm fresh, 6 m/s settled, snow fresh. The percentages (26, 21, 14) come from one fire. What is shown: in that one fire the miss lasted past the first minutes.
5. **One pass leans on the 0.92 share, which the page itself calls void.** In snow, a log and 2 sticks on a settled fire: the bare count was 286 s against 258 s real, 11 % too long. The first-count line is green only because of the share. Without it two first counts would be red, not one.
6. **"32 small fires" are 30 measured ones.** In calm, a log and 2 sticks on a settled fire never flamed, unjoined and joined. Those two lines are green because the count said 0 s. So a log on a settled fire in calm has no number.
7. **The new table leaves out the joined fires.** It says so. Their worst was +9 s (512 said, 503 real), so nothing bad is hidden; one line would close it.

**Holds up:** every number in the message and in the new table matches the logs. The five snow replays are right (167/168/338, 263/263/381, 110/110/143, 178/163/188, 258/287/453 s). The wood-moves cause is supported for the first red: the replay with the wood moved gives 478 s, without it 595 s. The lone stick is told rightly: a jump from 48 to 93 s, 11 s long, then 0 s while it flamed 34 s more. The page says these are not the same fires as run 2 and does not credit the mends with the better total.

**Not proved:** one fire of each kind, so the table shows misses seen, not the worst there is. "2 sticks in snow, 0 of 180" is one run. The hull, the game's own weather and the last minutes before dawn are not in this gate.

**For the Lead:** your ruling (add 410) says the words may err short, never long. The planned margin does not reach that for finding 2. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, three hull walks on the old count (Coder 2)

**PASS WITH NOTES for the page.** The numbers are right. The cause named for the day burn does not fit the page's own third burn.

Checked 26 Dec at `634a57461` (`survival/fire-words-1`; the walks ran on `0872d3006`), park read to add 408: the page's new part, the three logs and `hull.py`. I counted again from the raw lines with my own script. I ran no Unity.

1. **Falling snow alone does not explain the day burn.** The page calls it "the likely cause of both".
   - After dawn the third burn stands in the same snow (0.2 cm/h) and the same wind (0.02 m/s). There the count is right to 1 s, in all three walks.
   - The day burn is 24 to 26 s too long from its first count to its last.
   - One difference I see: the third burn has two branches, and the day burn ends on one branch alone. That is not a proof either.
   - So the mend may fix the blizzard and leave the day burn. Please judge the two burns apart in the new walks.
2. **In the blizzard burn the words came very close to a false "Lasts the night".**
   - The count came within 1 to 3 s of dawn in walks 2 and 3, and passed it by 2 s in walk 1. The fire really died about 143 s before dawn.
   - Only the margin rule (10 % of the time to dawn, never under 15 s) held the words back. The page does not say this.
   - The words shown were right: none of the three walks promised a night to a fire that then died.

**Holds up:**
- Blizzard burn: 120 of 120, 121 of 121 and 120 of 120 counts too long. First counts 256/120, 257/121 and 259/120 s.
- Day burn: 198 of 390, 199 of 387 and 198 of 403 too long. First counts 415/391, 414/390 and 429/404 s.
- The third burn gives no measure before dawn. The correction in `634a57461` is right.
- The first burn: 0 of 158 too long, in walk 1 only.
- Cover and quench are 0 on the last branch, and no part was under a roof.
- Snow takes 7 % of the fire in the blizzard and 1 % by day, by `hull.py`. I ran that script; I did not work the formula out again.

**Not proved, and the page says so:** that falling snow is the cause at the hull. The three walks are one course, so they show that it repeats, no more.

**Not checked:** the full logs, and the top of "27 to 43 % of its wood left". The pushed logs hold the wood each fifth second and show 28 to 40 %.

**For the Lead:** nothing to decide. The words still stay out of the play branch.

**Update, 26 Dec:** both notes are on the page at `6b410b2f1`. The 27 to 43 % is right too: it stands in the logs' OUT lines (0.270 to 0.426), which I had missed.

---

## Older check

### Check: FIRE-WORDS-1, small-fires run 2 at x3 (Coder 2)

**PASS WITH NOTES for the page. The gate itself is red, and the page says so.** The cause named is right for three cases in snow. Two red cases are missing from the page.

Checked 26 Dec at `bfb5fa29a` (the run is on `0872d3006`), park read to add 403: the page's new part, `small_fires_run2.txt`, `small_fires_run2_every5s.txt` and `WoodFireLast.cs`. I ran no Unity.

1. **Missing: a log and 2 sticks on a fresh fire, joined round.** 410 of 541 later counts are too long. The worst says 397 s for 2 s.
   - The page and the message name only the 4 sticks (472 s for 242 s).
   - From 160 s after the feeding the trace has 11 pieces in the count and 4 in the fire. So it looks like the same neighbour fault, and it is the larger of the two.
2. **Missing: 2 sticks on a fresh fire in snow.** 42 of 173 later counts are too long, the worst 36 s for 18 s.
   - The page puts this case under "the other four", which reads as fine. That is true of the first count only.
   - Neither named cause is shown for it. The replays from the first count and from 60 s later do not change with the snow. In the trace the count and the fire both hold 4 pieces.
   - So this one is unexplained, like 1 stick on an old fire in dry wind (b). The planned mend may leave both red.
3. **The snow mend is a replay, not a run.** It uses the snow that really fell. The later counts were replayed at one moment only, 60 s after the first count. There too it comes right: 253 for 253, 37 for 34, 111 for 108, 242 for 240 s.
4. **"Lying snow at most 0.19" is read from every fifth second.** That is what the pushed trace holds. It is far under the 0.6 that puts a flame out.

**Holds up:**
- The table's numbers are the log's.
- Totals: 32 small fires, 3 first counts over 10 % too long, 8 fires with later counts too long.
- Dry air without joining: 14 counts, 4 % too long to 11 % too short.
- A log and 2 sticks in dry air without the share: 14 % and 9 % too long. With the wood's real movement the replay gives the real 524 and 547 s.
- The run burns at x3, and the snow asked for did fall.
- The count's own comment in `WoodFireLast.cs` already says it leaves falling snow out. So the run shows how much that costs.
- No fire reached the 4500 s limit.

**Not proved, and the page says so:** the hull fire of the walk, snow that starts later, one case with no measure.

**For the Lead:** the words still stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, the turning words' table with its logs (Coder 2)

**PASS for the page.** Page and logs only. Nothing new is shown for the game.

Checked 26 Dec at `0872d3006`: the page's change and the four logs, counted again with my own script.

1. **The rule is now "10 %, and never less than 15 s".** With it I get 0 turning dawns in all four long looks and all four short ones, as the page says.
2. **The table is right.** My numbers for the long looks are the same, except with a hold of 60 s: 30 against 31, and 93 against 105. That comes from how each script counts, and it changes nothing.
3. **With 10 % alone I also get 3 and 4 s** on two short looks. My 7 s in the check below was too high, because my script counted on after dawn.
4. **Still not shown, and the page says so:** jumps with dawn 600 s away or less, a smaller fire, and anything at x3.
5. Cause run 2 has no jump over 3 s. So the jumps of 50 to 154 s were not there in the second run of the same test.

**Not proved:** the 10 s hold, the cause of the 60 % error. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, the gates at the game's burn time, and the proposed 10 % rule

**The gates: PASS by reading, not run. The 10 % rule: not shown for the times that matter.** No fault stops run 2.

Checked 26 Dec at `52fe76d77`: all changes since `bacfc39fb`, the proposal's table, and the added lines in CRIB-1 (`8bd44266b`) and PIT-DROP-1 (`96e833a68`). I ran no Unity. I counted the table again from the one log that is pushed.

1. **The 10 % rule was tried only on fires with a long time to dawn.**
   - Look 1 of the table is the pushed look, about 1,900 s before dawn. Ten per cent is then 190 s, more than the largest jump of 154 s.
   - The night lasts 10 minutes. From nightfall on, ten per cent is 60 s at most, less than two of the three jumps the gate caught.
   - Those jumps came from a big fire with half an hour left. How large they are near dawn, or at x3, is not known.
2. **Close to dawn the 10 % rule is weaker than today's 15 s.** If it replaces the 15 s, the margin is under 15 s in the last 150 s. On the short look in the same log (a count of 30 to 40 s) today's rule never turns twice. With 10 % only, I count dawns 7 s wide where it does.
3. **Looks 2, 3 and 4 of the table cannot be checked.** Their logs are not in the pushed files, and the page does not say which fires they are.
4. **The margin comes on top of the share of the count that is believed.** The page gives the price of the margin alone. A fire that lasts must then beat both.

**Holds up:**
- Look 1 of the table is right. I get 137, 34, 30, 60, 9 and 0 s; the page has 31 for the third.
- The status and flicker gates take the wood life from the camp's settings, join no sticks, and are red if either does not take.
- The small-fires limit is now 4500 s. That covers what I worked out for a log at x3 in 1 m/s.
- CRIB-1 and PIT-DROP-1 now say which runs burn at x1. In CRIB-1 that is every run, the green seeds too.

**Not proved:** everything at x3, the hold of 10 s, the cause of the 60 % error. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, wood burns three times as fast in the gates as in the game

**The small-fires gate: PASS WITH NOTES, by reading, not run. The page's older gate numbers do not stand for the game.** Coder 2 found both faults and says so on the page.

Checked 26 Dec at `bacfc39fb`: the changes since `847f474d1`, the camp's settings, both scenes' fire settings, the five runs' logs and the flicker log. I ran no Unity.

1. **0.92 and 35 % are not shown for the game.**
   - `CampRig.cs:41` sets "wood lasts" to 3 in the world he plays. The Playground has no camp and keeps 1.
   - All five fitted runs say "wood lasts x1.0" in their own logs. By Coder 2's word they also had stick joins, which the game does not do.
   - My older checks below took those runs as proof. For the game they are not. The Checker missed the "x1.0" in the logs.
   - The other old gate passes of the words (`gate_pass.txt` and later) were made in the same Playground, so they need the same new runs.
2. **The small-fires gate may stop before its log fires are out.**
   - Each round waits at most 1500 s, and this was set when wood lasted x1.
   - By the fire's own rule, a 10 cm log at x3 has about 2,900 s of flame in still air, and about 2,300 s in 1 m/s. That is if its neighbours keep it burning at the normal rate.
   - It may go out sooner once the sticks are gone. I cannot tell by reading.
   - If it does not, the case ends red as "no measure", so nothing false can pass. But a night of runs could be lost.
3. **The flicker's cause is shown for one fire, in one run, at x1 and with joins on.** The log matches the page: three jumps of 50, 103 and 154 s, and each is gone when the wood lies as it lay a second before. Nothing shows yet how large the jumps are in the game.
4. **The 70 frames without words and the short "Catching." are still open.** The third look, at a fire near 1 kW, was not measured: its count was 0 s.

**Holds up:**
- The gate takes x3 from the camp's settings and is red if it does not take.
- I compared the fire settings of the two scenes. Apart from x3 and the wind rule, which the gates add, I found no other difference in how wood burns.
- The night walks run in `Survival_Loop`, so the 60 % error itself was seen at the game's x3.
- The new walk log prints, once a second, the snow top, cover, quench, wetness, heat and wood left of each part at the hull fire, and the count with its inputs. That is what the snow guess needs.

**Not proved:** the words at x3, the cause of the 60 % error, the snow guess. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, the small-fires gate with joining off

**PASS, by reading.** At `847f474d1` the gate burns its fires by the wood rules of the world he plays. It has not run. The cause of the 60 % error is still not found.

Checked 26 Dec: the one code change since `0d9bc6ac1`, the setting that turns joining on, and the walk's whole player log. I ran no Unity.

1. **Joining sticks is out as the walk's cause.**
   - `LoopWood` is added only when `LoopRig.buildPlayRules` is on (`LoopRig.cs:71`). It is off by default.
   - `Survival_Loop.unity` does not set it. I read this at the walk's build `ab71f77f4`, and on the play branch `3c907c0f7`.
   - Only the test scenes and the Playground turn it on.
2. **This corrects my two older checks below.** They said "the game" joins sticks. The world he plays does not. The Checker missed the setting, and so did the gate.
3. **"0 join lines" proved nothing,** as Coder 2 now says. The whole log has no BUILDPLAY line at all.

**Holds up:**
- Three rounds run with joining off, and go red if anything joins. A fourth at 1 m/s has it on, for the Lead's case.
- The fourth round lies on ground no other round used. The setting is put back at the end.
- The whole log agrees with the extract at 01:25, 03:41, 04:05 and 04:09.

**Still open:** the log does not print snow height or cover at the hull fire, so it cannot test the snow guess. Coder 2 will put that limit on the page.

**Not proved:** everything the gate is for. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, the small-fires gate before run 2

**PASS WITH NOTES, by reading.** At `0d9bc6ac1` the gate logs every join and every lost flame, and replays both leads. It has not run. The cause of the 60 % error is still not found.

Checked 26 Dec: the change since `5eda4718f`, the join and snow code, and the walk's pushed extracts. I ran no Unity.

1. **A join does not explain how the walk's flames went out. Coder 2 is right.**
   - By the code, a join gives the new piece the hottest state of its parts. So it does not put a flame out by itself.
   - A join always leaves three loose pieces. The walk's fire had 2 hot pieces at 04:05 and 1 at 04:09.
   - Limit: the walk counts only hot pieces, so cold sticks beside them would not show.
   - The "0 join lines" cannot be checked. The pushed `walk_night_2.txt` is an extract with no BUILDPLAY line of any kind. Please push the full log, or a count of its other BUILDPLAY lines.
   - A join can still make the count wrong in other fires. That stays a fair thing to replay.
2. **Snow fits the speed, but the gate's fires do not stand where the walk's did.**
   - By the code, a part that snow covers far enough loses its flame in one step and becomes an ember. The count's copy has no snow. That fits flames gone in about 3 seconds.
   - The walk's fire was the hull fire. The gate's fires burn in the open. If snow puts them out, that shows the model can do it, not that snow lay round the hull fire.
   - What would settle it is the snow height and cover at the hull fire itself.
3. **The replay with joins is not a clean measure of the join alone.** The new piece comes in with its real state. Coder 2 says this.

**Holds up:** my earlier note is mended: a replay puts the joins back, and "all of them" has it too. The log gives each part's state, heat, wood left, snow cover and quench before and after. "4 sticks on an old fire" is red if nothing joins. Only the gate's file changed.

**Not proved:** everything the gate is for. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, the small-fires gate after run 1

**PASS WITH NOTES, by reading.** The three faults of run 1 are mended at `5eda4718f`. It has not run, and it still leaves out the join itself. The cause of the 60 % error is not found.

Checked 26 Dec: the change since `fa41f152a`, `LoopWood.JoinBundles` and `LastStart`. I ran no Unity. I have not seen run 1's log, so its numbers are Coder 2's.

1. **The count knows nothing of the join, and the gate does not test for it.**
   - `LoopWood.JoinBundles` keeps at most three loose stick pieces in a fire that flames. It checks every 0.25 s.
   - The joined piece takes the hottest state of its parts, on every segment. One flaming segment sets the whole piece in flames.
   - `LastStart` copies the pieces as they lie. Nothing in the copy ever joins them.
   - A fire with no flame is not joined. So sticks laid on embers can be counted first and joined later, when the first one flames.
   - None of the seven replays puts a join back. If a join is the cause, "all of them" still misses, and the gate cannot name it.
   - This is a possible cause, not a proved one. The Lead's guess in park add 389 points the same way.
2. **The three fires that were measured are the only ones that could not join.** "1 stick on a fresh fire" is three sticks. All the others reach four or more. So run 1 clears only fires without a join.
3. **Three limits are Coder 2's stand-ins,** and the message says so: 5 s after the wood is hot, 10 s of slack for later counts, and later counts only while something flames.

**Holds up:**
- The gate now takes the wood that lies within 1.4 m each frame. The fires are 3 m apart, so none reads another's wood.
- The snow is set in the weather's own preset, which `NightScene` does not overwrite for a weather it does not drive. The preset is put back at the end. The snow round is red under 0.5 cm/h.
- The replay with the wind as it blew now keeps the fire's shelter.
- The other files changed are the flicker measure only. No game code changed.

**Not proved:** everything the gate is for. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, the small-fires gate, both notes mended

**PASS by reading; not run.** At `fa41f152a` a fed fire that never flames ends normally and is judged, and every later count is judged too.

Checked 26 Dec: the change since `d68cfcb96`. I ran no Unity.

1. **The first count can be red although it is right.** If the fed wood goes out before the first count is read, the real time is negative, and a right "0 s" comes out as too long. This can only give a false red, not a false green.
2. **Two limits are Coder 2's stand-ins, not the Lead's:** 5 s of promised flame for wood that never flames, and 10 s of slack for later counts.
3. **Later counts are taken only while something flames.** Coder 2 says so.

**Not proved:** everything the gate is for. The stick fire's cause is not known, and the words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, the small-fires gate before its run

**PASS WITH NOTES, by reading.** The gate at `d68cfcb96` now has old fires and falling snow, the two things I missed. It has not run.

Checked 26 Dec: `FireStickGate.cs`. I ran no Unity.

1. **A fed fire that never flames ends in the wrong branch.** `OutAt` becomes -1, and the loop reads that as "not out yet". The round then waits the full 1500 s and the fire ends red, as "no measure". The line "the fed wood never flamed" cannot be reached. If it is mended, a count that promised flames there must not pass silently.
2. **Later counts are printed, not judged.** The gate is red only for the first count of each fire. The words also go by every later count.

**Holds up:** 8 fires in 3 rounds (1 m/s, 6 m/s, 6 m/s with the Snowfall weather's snow). Half are old and fed 2 s after their last flame. Each fire is burnt again with one left-out thing put back at a time.

**What it can and cannot show:** if falling snow makes the count too long, that is a possible cause. The walk's log does not say if snow fell at 04:05. Coder 2 says the same.

**For the Lead:** the count's copy knows neither falling snow nor roofs. The words stay out of the play branch.

---

## Older check

### Check: FIRE-WORDS-1, notes mended, and the small-fires gate read

**PASS for the page, all five notes mended** (`6e2c02a78`). The words stay out of the play branch: the stick fire's cause is not known.

Checked 26 Dec: the page's changes, and the new gate `a99a476d9` by reading only. The gate has not run.

**What the new gate cannot show:**
1. It holds snowfall at 0. So it cannot test Coder 2's idea that snow puts the real fire out.
2. Its fires are fresh: two sticks burn 20 s and are then fed. The fire that went wrong was old and had no flame when it was fed (2.0 kW, 3 pieces). No case starts like that, so a green gate does not clear it.

**Not proved:** the five new runs, the full tests, the frame at 2.2 ms.

---

## Older check

### Check: FIRE-WORDS-1, the page anew: five runs, walks, full tests

**PASS WITH NOTES for the page. The words are not ready for the play branch,** and the page does not claim they are. The numbers match the logs. The likely cause given for the stick fire does not fit the log.

Checked at `2fdf16d4e` on `survival/fire-words-1`, 26 Dec, park read to add 374: the page, the code since `ab71f77f4`, `WoodFireLast.cs`, both walks, the five runs, the old burn and the test list. There are no pictures. I ran no Unity.

1. **Moved wood earlier in the burn does not explain the stick fire.** The page calls moved wood likely, because the pile went from 4 pieces to 2.
   - The game counts again about once a second while he looks, on the wood as it lies then (`recountS = 1`). The log shows it: 144 counts at 01:41, 259 at 04:05.
   - At 03:41 and 04:05 the pile already had 2 pieces, and the new counts still said 109 and 91 s.
   - The flames went from 4 to 0 between 04:05 and 04:09. That is about 3 seconds. In the same step the pile went from 2 pieces to 1 and from 2.33 to 1.44 kW.
   - So the question is what put the flames out in those 3 seconds. The log does not show it.
2. **The mended test no longer tries a small fire.** `AColdLogThatNeverCatchesDoesNotShortenTheFire` ran at 5, 2, 1.2 and 0.7 kW. It now runs at 10, 7 and 5. The stick fire that went wrong had 6.2 down to 2.3 kW. The page says "mended", but not that the low end is left out. The gate has no small fire either, so today no test covers one.
3. **The frame limit was broken in four of the five runs, not one.** Worst frames: 2.42, 2.53, 2.61, 2.52 and 2.52 ms, limit 2.5. The page gives only the range.
4. **"Within 0.1 min in all five" is 0.2 in run 2** (17.2 against 17.0).
5. **The last line about the fact files is wrong.** It says files without `_2` belong to `8619e6590`. The five run files have no `_2` and are from `19c2117a0`.

**Holds up:**
- The stick fire: 208 s said at 01:25, flames gone after about 133 to 137 s by the game clock. That is 52 to 56 % too long; the page says about 60.
- It is the only one. I went through the other fires in both walks. None was counted more than 10 % too long, where the log lets me tell.
- The table of the five runs, and the column at 0.92, which I counted again: 18, 28 short, 9 long, 34, 19 short.
- Run 3 (12 % long) and run 4 (32 % short) are red in the logs, as the page says.
- 0 of 121 readings empty (61 and 60). Forced silence 1.14 to 1.42 s.
- Tests: 200 of 208, 2 failed, 6 without a result. The change after that is in the test file only.

**Not proved, and the page says so:** 0.92 and 35 %, the frame at 2.2 ms, the two mended tests, the 26.6 min burn.

---

## Older check

### Check: FIRE-WORDS-1, the fire's words at the edge and on embers

**PASS WITH NOTES.** Both changes do what the Lead asked, and the build walks show them. The cause of the empty moments is told wrong.

Checked at `8619e6590` on `survival/fire-words-1`: the page, the code since `7b757e767`, and the five fact files. There are no pictures in this job. I ran no Unity.

1. **The empty words come from a new look, not from the count running.**
   - All five empty readings come at the moment he has just walked up to the fire (walk_night 20:55, 22:38, 01:24; walk_low 20:36, 13:03).
   - In the code, looking away drops the count. A new look then shows nothing until its first count is done (WoodFireLast.cs, `LastTick`, "he looks at it").
   - Many other lines also say "counting" and still have words (walk_low 21:48, 12:50; walk_night 01:16, 04:40, 08:26).
   - Your BUILD-1 page told it right: "He has just turned to it".
   - It matters for the ordered mend. "Keep the last words" while he looks is already so. On a new look the last words can belong to another fire, or be old.
2. **At 0.6 kW the walk proves the mend, and the page does not say so.** At 08:18 the fire had 0.58 kW. The old way was 13.2 degrees off its middle, and the words were there. At 04:31 it had 1.15 kW, and the old way was 12.9 degrees off. BUILD-1 gives the old limit as 13 on such a fire, so both are just past it. Weak point 1 is true only of the test.
3. **The time without a flame but over 0.5 kW keeps the old words and the short wait.** In walk_low from 23:47 to 02:11 nothing flames, from 3.5 down to 0.6 kW, and it says "Will not last the night". For such a fire the count gives new wood 20 s to flame; embers get 90 s (`GoneS`). In the walk wood was hot after 12 s at 0.6 kW, and embers took 28 s at 0.4 kW. So wood that needs more than 20 s would be counted as never burning. That is from the code; no run shows it.
4. **The gate has one good run.** Line 6 went from 12 % to 1 %, and the page says so. The Lead has asked for five runs.
5. **The full tests are not from the last code.** 188 of 190 is from before the last test changes. After that only 7 were run again. The page says so, and the Lead has asked for all 190 before a merge.
6. **`facts/tests.txt` does not name its commits.** `fw_t1` and `fw_t3` stand there without one, so I could not tie the runs to the code.

**Holds up:**
- Look test: 0 misses of 720 at each of the three strengths. The old rule missed 0, 184 and 248.
- Edge test: the words turn off once at most.
- Embers: "Catching." at 0.4, 0.2 and 0.15 kW, and the wood flamed after 31.1, 34.1 and 34.2 s.
- Walks: 52 word lines in the night one, "not looked at" 0 times in both. "Embers. Will not last." and "Catching." are both there, from 0.50 down to 0.06 kW. The wood caught after 28 and 29 s. No errors in the low-fire walk.
- The blind gate: it read '' everywhere, with 0 counts. One line turns F12 on, and all lines then pass.
- The words stay behind F12. The fire model, the heat step and `WoodFireRig.cs` are not touched.
- It joins sleeper-1 at `fbb1c412a` with no clash. I tried it.

**Not proved:** the look at a wide fire or at two fires side by side, and how long the empty moment lasts.

**For the Lead:** the director decided two texts only, "Lasts the night" and "Will not last the night". So the FIRE-STATUS card must say that the two ember texts are new stand-ins.
