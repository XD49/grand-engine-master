# FIRE-WORDS-1: what the fire says when he looks at it

Branch `survival/fire-words-1`, off build-1. Not merged; nothing of it enters the play build before the director's first play.
The words show only behind F12. This page replaces the one the Checker read at 8619e6590.

## Weak points first

0. **Standing: a gate result is not proof for the game.** All fire words gates (status, flicker, small fires) burn in the Playground.
   What differs from Survival_Loop, read from the two scenes and the code, not measured:

   | | Playground (the gates) | Survival_Loop (the game) |
   |---|---|---|
   | **how long wood lasts** (`fuelLastsMul`) | **x1** (the scene's value; the gate's log says "wood lasts x1.0") | **x3** (CampRig sets it from CampSettings at the start) |
   | joining sticks (`buildPlayRules`) | on: more than 3 loose sticks become 3 bundles | off |
   | wind eats the wood | added by the gate itself, x(1 + 0.25 per m/s) | the same, from the camp |
   | place | flat bare yard, no roof, no hull | valley snow; the hull fire lies in the crash's hull |
   | weather, wind, clock | set and held by the gate | the game's own |
   | day and cold | held at noon, cold held (the gate moves the clock) | run |
   | wood | the camp's logs and the gate's sticks | wreck wood, branches, what he finds |

   So **0.92 and 35 % were fitted to five fires whose wood burns three times as fast as the game's.** **The Lead has declared both void** until
   they are fitted again on five new burns at x3. The fire-status and flicker gate now take the wood life from CampSettings and join no sticks, and
   are red if that does not take (compiled, not run). Left open: the hull and its roof, the game's own weather and clock. The gate needs a
   held wind to compare a count with a burn, and a hull stand-in would be a new thing to build. The small-fires gate now sets x3 itself, from the camp's settings; its first run was at x1. Joins happened in every FIRE-STATUS and flicker log that was looked at (1 to 5 a run,
   the first always 6 pieces into 3 bundles).
   The night walks run in Survival_Loop, so they do have the game's values.
1. **One small fire was counted about 60 % too long.** Night walk, 01:25: a stick was fed, the count said 208 s, the flames were gone after
   about 130 s (04:05 to 04:09). At 04:05 it still said 91 s. The words were right only because dawn was 279 s away; with dawn 150 s away it
   would have said "Lasts the night" and been wrong. The gate's line 6 does not see this: it burns four big logs, never sticks.
   Cause not known. Wood that moved early in the burn does not explain it (the Checker's point; the first version of this page called it
   likely): the game counts again about every second on the wood as it lies. At 03:41 and 04:05 the pile already had 2 pieces, and the fresh
   counts still said 109 and 91 s. Then, within about 3 seconds, all flames went out, the pile went from 2 pieces to 1 and from 2.33 to
   1.44 kW. What put them out the log does not show (`walk_night_2.txt`).
   **Small-fires gate, run 2 (0872d3006, wood x3, `small_fires_run2.txt`, one run, red): the count leaves out the falling snow.** Flames after the feeding, in s; the third column
   burns the same copy again with the snow that fell and nothing else changed:

   | 6 m/s and 3 cm/h of snow | real | the count | the count + falling snow |
   |---|---|---|---|
   | a log and 2 sticks, fresh fire | 313 | 502 | 306 |
   | 1 stick, old fire | 94 | 153 | 96 |
   | a log and 2 sticks, old fire | 300 | 432 | 302 |
   | 2 sticks, old fire | 168 | 188 | 174 |
   | the other four | 151 to 176 | 164 to 177 | the same as the count |

   Snow landing on burning wood costs it heat, and a weak flame drops to embers. Lying snow is not the cause here: it covered at most 0.19 of the thickness of
   any wood in the snow round, and the replay with it added gives the same end as the count. So my earlier guess (snow over the last stick) is wrong for this gate.
   Limits: the gate burns in the open, so this is **not proof for the hull fire of the walk**, which may stand under a roof; the three night walks decide that. The count takes
   the snow that falls now; if snow starts later the count will still be too long.
   In dry air and without joining all 14 counts that could be compared came right with the share (4 % too long to 11 % too short); without the share (0.92) a log and 2 sticks came out
   14 % and 9 % too long, because the wood moves (replayed with its real movement: right).
   Two other faults in the same run:
   (a) **it counts a neighbour fire's flames.** Joined round, 4 sticks: 47 s after the first count it said 472 s, real 242 s. From then on the copy held 4 to 5 pieces, the fire 3. The copy takes
   all hot wood within the fire's radius + 1.5 m, and the count ends at the last flame of any of it. The gate's fires lie 3 m apart, so this is easier there than in play.
   The worst case of it is the joined round's log and 2 sticks on a fresh fire: 410 of 541 later counts too long, the worst 397 s for 2 s; from 160 s on the copy held 11 pieces, the fire 4 (the Checker).
   (b) 1 stick on an old fire in 6 m/s: 10 of 178 later counts too long, the worst 61 s for 38 s. A lone stick at about 1.5 kW near the edge of being blown out. **Open; left as it is (Lead).**
   (c) snow round, 2 sticks on a fresh fire: 42 of 173 later counts too long, the worst 36 s for 18 s. Neither named cause is shown for it: the falling snow changes nothing in
   its replay, and the copy and the fire both hold 4 pieces. **Open;** the mend may leave it red (the Checker).
   Not measured: a log and 2 sticks on an old fire in 6 m/s (the fed wood went out after 7 s; the gate asks for a count by then).
   **Mended in 78005b632, not proved yet:** the count takes the snow that falls now, not under a roof, and only the flames of the fire he looks at. To run: the tests, this gate again, the walks again.
   **Tonight's weather (the director 12-24: the words count tonight's weather). Built (Lead 12-26), compiles, not run yet.** The game knows the night ahead. In the played scene (LoopNight, `NightScene.MildWeather`) it is a
   fixed rule without chance: day 1.2 m/s and 0.2 cm/h; from nightfall 180 s calm and clear (0.5 m/s, no snow); then a blizzard to dawn, 1.5 cm/h, its wind rising to 6 m/s in 32 s.
   Seen in the first walk: Clear up to 177.9 s, Blizzard and 1.50 cm/h at 181.9 s. So a count made in the calm dusk knows nothing of the blizzard that comes within 3 minutes.
   Seeded, changing weather (`WeatherSim`) exists, but no scene uses it; its tests show one seed gives one timeline, so it could be run ahead the same way.
   **How:** `ITonightWeather.Ahead(seconds)` gives wind and snowfall that far ahead; the count asks it at each of its steps. NightScene answers with the fixed rule; a scene on `WeatherSim` can answer the same
   question later (not built). Where the weather was set by hand the answer is "not known" and the count takes the weather of now, as before. Limits: the 6 s blend from one weather to the next is left out;
   the rule stands a second time beside `MildWeather`, so whoever changes one must change the other: a test and the walk's log (AHEAD lines, against the weather that came) are there to catch it.
   **FOR THE MERGE: `FireScene/Night/NightScene.cs` is outside my usual grant** (Lead's grant of 12-26, this branch only): `Ahead` and `RuleAt` added, `GustNow` can be asked ahead, and `Start` hands the
   scene to the fire rig. What the weather does is not changed. The tests' assembly now also refers to `GE.Survival.One`, for the day clock.
   **The hull fire, three night walks on the OLD count (0872d3006, in the build; `facts/hull_walk_old_count_1..3.txt`, read with `facts/hull.py`).** Counts from 30 s after the wood was laid to the last flame
   before 20 s without one; "too long" = more than 10 % and 5 s over:
   | burn | weather | counts too long, walk 1 / 2 / 3 | first compared count, said / real |
   |---|---|---|---|
   | wood laid at 256 s | blizzard all through | 120 of 120 / 121 of 121 / 120 of 120 | 256 / 120 s, 257 / 121 s, 259 / 120 s |
   | at 681 s | by day, 0.2 cm/h | 198 of 390 / 199 of 387 / 198 of 403 | 415 / 391 s, 414 / 390 s, 429 / 404 s |
   | at 426 s | blizzard, then day | 0 / 0 / 0 | no measure until dawn: a count stops once it is past dawn (93 s away). After dawn exact: 64 / 64 s |
   The first burn (wood at 50 s, calm until its last minute) has an end that can be measured in walk 1 only: 0 of 158 too long.
   - In the blizzard the last branch lost its flames with 27 to 43 % of its wood left (burnt down, a part stops at 15 %), in all three walks. Cover 0, quench 0, wet 0, no roof: snow lying over the wood is ruled out there.
   - By day the count is about 25 s too long all the way down, so its share passes 10 % only near the end. The last branch, alone, went out with 21 % left.
   - **Near miss (the Checker):** in the blizzard burn the count came within 1 to 3 s of dawn in walks 2 and 3 and passed it by 2 s in walk 1, while the fire died about 143 s before dawn. Only the margin rule held back a
     false "Lasts the night". The words shown were right in all three walks.
   - Falling snow is the likely cause in the blizzard, not proved: the same walks with the mend must show it.
   - **(Since settled by the new walks below: it was falling snow.)** The day burn is not explained by falling snow alone (the Checker): after dawn the third burn stands in the same snow (0.2 cm/h) and wind (0.02 m/s), and there the count is right to 1 s in all three walks. One difference:
     the day burn ends on one branch alone, the third burn has two. Not proved either. The two are judged apart in the new walks; the mend may leave the day burn as it is.
   - **What the snow takes** (worked out from the logs with the fire's own formula): blizzard 0.27 kW of 4.04 kW, 7 %, at most 0.66 kW; by day 0.02 of 1.75 kW, 1 %. The same in all three walks. No part was ever under a roof.
   - The logs here have every second's line and every count; the wood part by part only each fifth second.
   **Small fires, run 3, with the two mends (32bc80fab, x3; `facts/small_fires_run3.txt`): the gate still FAILS, 4 failed checks in 3 cases (run 2: 12 in 9).** Not the same fires as run 2: every run builds and feeds its own.
   | still red | said / real | cause |
   |---|---|---|
   | wind 6, a log and 2 sticks on a fresh fire | first count 546 / 479 s, 14 % too long; 101 of 479 later counts | the wood moves as it burns: the same count with the wood moved as it really moved gives 478, without 595. New in this run |
   | wind 6, 1 stick on an old fire | 11 of 174 later counts, worst 76 / 35 s | known and left open (Lead) |
   | wind 6 and snow, a log and 2 sticks on an old fire | 1 of 259 later counts, worst 272 / 249 s | each piece's own shelter and the wood's movement together: 253; neither alone |
   - **What the mends did,** same fires, real / count now / count as it was: in the snow 4 sticks fresh 167 / 168 / 338, log and 2 fresh 263 / 263 / 381, 1 stick old 110 / 110 / 143, 2 sticks old 178 / 163 / 188, log and 2 old
     258 / 287 / 453. The old count lacks both mends, so these pairs do not say which of the two did it. Without snow, by a neighbour: 4 sticks old 305 / 304 / 323.
   - 2 sticks on a fresh fire in the snow (run 2: 42 of 173 too long): 0 of 180 now. One run, not shown to be gone.
   **Fire tests at 32bc80fab: 208 of 215 passed, 7 FAILED (`facts/fire_tests_32bc80fab.txt`).** One is the crib on seed 1, known. The six others are new tests of mine whose set-up was wrong, so **falling snow, the weather ahead and the
   cold branch by a neighbour are not proved by unit tests yet**: the 5 kW fire was still growing with cold wood in it that caught later (count 24 s, fire 233 s: what the ruling "only hot wood counts" gives), the 2 kW one had no
   flame left, 3 kW burnt out before the snow came, at clock x3 the blizzard is shorter than the test asked for, and the cold branch lay too far off to be in the copy. Now they burn piles that are all alight, 1 to 6 branches. Compiled, not run.
   **How far the count is over at its worst (Lead 12-26: wood that moves is a limit of the count, no forecast of it).** The count without the 0.92, each second after the feeding, run 3 (`facts/worst.py` on
   `small_fires_run3.txt` and `small_fires_run3_every1s.txt`); seconds over, (said / real) then:
   | fires, not joined | 0-60 s | 60-120 s | 120-240 s | after |
   |---|---|---|---|---|
   | calm, fresh fire (4) | +1 (302/301) | 0 | 0 | 0 |
   | calm, settled fire (3) | +4 (317/313) | +3 (270/267) | +1 | 0 |
   | 6 m/s, fresh fire, sticks only (3) | +1 | 0 | 0 | - |
   | **6 m/s, fresh fire, a log and 2 sticks** | **+121 (579/458)** | **+114 (551/437)** | **+78 (455/377)** | **+36 (293/257)** |
   | 6 m/s, settled fire (4) | +12 (186/174) | +7 (136/129) | **+48 (93/45), the lone stick** | +8 (41/33) |
   | 6 m/s and snow, fresh fire (4) | +6 (163/157) | +1 | 0 | 0 |
   | 6 m/s and snow, settled fire (4) | +47 (296/249) | +43 (259/216) | +2 | 0 |
   - One fire of each kind, so these are the misses seen, not the worst there is. In run 2 (old count, dry) the log and 2 sticks were over by 69 s (593/524) in the calm and by 46 s (593/547) at 6 m/s.
   - **In this one fire (6 m/s, fresh, a log and 2 sticks) the miss lasted past the first minutes:** 26 % of the real time in the first two minutes, 21 % in the next two, 14 % after that. A wider margin for the first minute or two alone would
     not have covered it. It does not go with every log: of the five log fires measured, not joined, two were over by more than 10 s (+121 and +47), the other three by 8 s at most (the Checker).
   - **6 m/s and snow, settled fire, a log and 2 sticks:** its first count is 286 against 258 s, 11 % too long. The gate's line for it is green only because of the 0.92, which is void until the refit (the Checker).
   - The gate feeds 32 fires; 30 are measured. A log and 2 sticks on a settled fire in the calm never flamed, not joined nor joined: no number for it. The joined fires (7) were over by 9 s at most (512/503).
   - With the 0.92 and the margin of max(15 s, 10 %) a false "Lasts the night" was still possible, had dawn lain just so, in 98 of 479 counts of that fire, 11 of 174 of the lone stick and 1 of 258 of the log and 2 sticks in snow; in none of
     the others.
   - **The lone stick, what the count misses:** the stick is on the edge of being blown out, and a small change of the heat round it tips the count from "to the end of its wood" to "out now". At 144 s the fire fell from 2.95 to 1.40 kW and from 5
     pieces to 3, the count jumped from 48 to 93 s, stayed there 11 s and then said 0 s while the stick flamed 34 s more. The 10 s hold for a better word is just too short for it. Not mended.
   **The weather told ahead against what came, in the walk logs:** each second `AHEAD <s> <clock> +0s <m/s> <cm/h> +30s ... +60s ... +120s ... +240s ...` is what is told; what came stands in the `SEC` line 30, 60, 120 or 240 s later
   ("falls X cm/h, wind Y m/s"). The logs of the old count have no `AHEAD` lines.
   **The same three night walks with the mends and the weather told ahead (6b410b2f1, count code of 32bc80fab; `facts/hull_walk_new_count_1..3.txt`, read with `facts/over.py` and `facts/ahead.py`).** Too long = more than 10 % and more
   than 5 s over, both sets of walks counted again with that one rule (the table further up, from `hull.py`, let up to 5 s more pass: 198 there is 242 here):
   | burn | old count: too long, worst | new count: too long, worst |
   |---|---|---|
   | first, calm (wood at 50 s) | 0 of 164, no measure, 0 of 170; +4 s | 0 of 164, 0 of 163, **33 of 163**; +3, +2, **+10 s (120/110)**, worst share 22 % (38/31) |
   | second, blizzard | 121 of 121, 121 of 121, 120 of 120; +145 s | 0 of 120 in all three; +7 s (129/122). Walk 3's flames were out only 10 s before the new branch burnt: `over.py <log> 5` shows it (the Checker) |
   | third, after dawn | 0 of 69, 68, 69 | 0 of 69, 70, 50; +1 s |
   | fourth, by day | 242 of 384, 250 of 382, 244 of 397; +26 s | 0 of 383, 395, 288; +4 s (237/233) |
   - **Falling snow is the cause of both misses, the day burn too.** Each new count was also made without falling snow, same wood, same second: that one is 67 to 153 s over in the blizzard and 18 to 27 s over by day, the old misses. Why the
     third burn did not need it: the same count without snow is right there too, so its two branches burn to the end of their wood with or without it.
   - **Still over:** walk 3, first burn, 33 of 163 counts (175 to 207 s), 10 s at most, in the calm and the same with or without snow, so another cause; the wood's movement is likely, not shown. In the blizzard the count is
     1 to 7 s over all the way, about 6 %; toward the end 11 or 12 counts a walk with 10 s or more left are over 10 % but by less than 5 s (28/25, at worst 12/10).
   - **The words:** "Lasts the night" came only from 416 to 434 s until dawn, on a fire that burnt 51 to 72 s past dawn. No false one. Three walks of one course.
   - **Told ahead against what came,** 30, 60, 120 and 240 s ahead, about 1,000 seconds each: the snow was wrong 0 to 2 times, always the second in which the weather turned (180 and 490 s). The wind was off by more than 0.3 m/s only in the
     5 to 6 s after a turn and the first 3 s of the walk; after dusk's turn the game's own wind swings to -13.8 m/s (Coder 3 has it).
   - **Cost:** asking the weather ahead 0.44 us, one step of the count 0.04 ms, a whole count 4 ms in the middle and 24 ms at most, spread over up to 13 frames. One count of 3,503 took
     2.81 ms a frame on average, over the 2.5 ms limit; the rest 2.37 ms at most. The game's whole frame was not measured here.
   **The rewritten fire tests (ee75a0443; `facts/fire_tests_ee75a0443.txt`): 211 of 212 passed; the one red is the crib on seed 1, known.** Weak: of the piles of 1, 2, 3, 4 and 6 branches the snow (9 cm/h) made a difference to the single
   branch only: 58.7 s dry, out at once in the snow, 40.1 s when the snow comes after 40 s, count and fire the same each time. The bigger piles burn 225.1 s with or without snow. The cold branch by a neighbour is now in the copy, catches there, and
   is told as the neighbour's: "Embers. Will not last.", as it should.
   No measure for a cold DRY 20 cm log laid on a fire of 5, 7 or 10 kW: the fire lit the log after 20 to 21 s, so the count without it could not be held against a real end. Only the soaked log is measured there (1 to 2 s short).
   **THE FIVE BURNS AT THE GAME'S WOOD LIFE (x3, sticks not joined; code of ee75a0443; `facts/gate_x3_run1..5.txt`). All five gates are red.** Weak points first:
   - **A wrong or unproved "Lasts the night" on a fresh fire of two logs, runs 1 and 2. A bug, open.** Two logs lying close can keep each other alight in the count, and then it finds no end within its 130 min; a little further apart
     they go out after about 8.5 min. Run 2 at dusk behind walls: "Lasts the night" (over 130 min), half a minute later 8.2 min with dawn 9.5 min away. In the open wind: 50.8 min where runs 1, 3, 4 and 5 say about 3. Run 1 turned the other way:
     9.1 and 8.3 min, then 80.8, then over 130. Runs 3, 4 and 5 stayed at 7.9 to 8.7 min from dusk. The distance of the logs as the cause is my reading, not measured. Which answer was true is not known either: every run feeds again
     after 1.5 min, so two logs alone were never burnt to their end. **No margin below covers this.**
   - **Run 5: the count is 15 % too long after the 0.92 (limit 10 %).** Four logs, wind at the fire 5.7 m/s, dawn 29.0 min away:

   | run | plain count, min | with 0.92 | real, min | plain over real | the same wood moved as it really moved |
   |---|---|---|---|---|---|
   | 1 | 43.8 | 40.3 | 41.0 | +7 % | 40.7 |
   | 2 | 45.7 | 42.1 | 47.6 | -4 % | 47.7 |
   | 3 | 48.0 | 44.1 | 41.3 | +16 % | 41.1 |
   | 4 | 41.2 | 37.9 | 49.4 | -17 % | 51.0 |
   | 5 | 51.3 | 47.2 | 40.9 | **+25 %** | 41.0 |

     With the wood moved as it moved the end comes within 3.2 %, so the moving logs are the spread. The words in this check were right in all five: each fire burnt past dawn.
   - **The frame limit of 2.5 ms is broken in four of five runs** while a near fire is counted before he looks: 2.53, **8.62**, 2.78, 2.44, 2.83 ms. In run 2 one single step took 8.60 ms and no memory was collected in that count. Cause not known.
   - **Which checks are wrong and which words.** I told the Lead after run 1 that the checks were wrong and not the wood. That was only partly right:

   | check | red in runs | what is wrong |
   |---|---|---|
   | 1 and 2, two logs at dusk must say "Will not last" | 2 | **the words** (the bug above) |
   | 3, before the second feeding, and while the new logs are cold | 1 | **the words or the check, not known** (the same bug: over 130 min on two logs) |
   | 4, the upwind wall gone: must say "Will not last" | all | **the check.** It was written for wood that lasts x1. Dawn 29.0 min away, the count 42.3 to 52.3 min, the real burns after it 40.9 to 49.4 min |
   | 6, count against burn | 5 | **the count** (15 % too long) |
   | 7, at half its power it must not say "Lasts" | 2, 3, 5 | **the check.** At x3 a fire at 20 to 31 kW still has long to burn; these fires were out only after 40.9 to 47.6 min, past the dawn at 29.0. The log does not print dawn's distance at that second look, so this is worked out, not read |

   **The fit, from these five burns only (stand-ins for the director):**

   | share believed | worst too long | worst too short |
   |---|---|---|
   | 0.92 | 15 % | 23 % |
   | 0.88 | 10.4 % | 27 % |
   | **0.87** | **9 %** | **27 %** |
   | 0.80 | 0.3 % | 33 % |

   - **0.87**, the largest full percent with none of the five over 10 % long. A sixth burn can break it. "Too short" is then told up to 30 % instead of 35 %.
   - **The margin, on top of the share, tried on the small fires of run 3** (`facts/fit5.py`; 8,203 counts of 30 fires: how many could say a false "Lasts the night", had dawn lain just so):

   | rule, with 0.87 | a log and 2 sticks, fresh, 6 m/s | the lone stick, settled, 6 m/s | all others |
   |---|---|---|---|
   | 10 % of the time to dawn, at least 15 s | 16 of 479 (40 to 80 s after the feeding) | 11 of 174 | 0 |
   | **15 % for 2 min after a feeding, then 10 %, at least 15 s** | **0** | 11 of 174 | 0 |
   | 15 % for 1 min, then 10 % | 15 of 479 | 11 of 174 | 0 |

   - The lone stick's 11 lie in one stretch of 11 s, so a better word has to hold **12 s**, not 10. By arithmetic only.
   - **Weak: the margin and the hold are chosen on the same small fires they are tried on.** That is a fit, not a proof; new runs have to show it.
   - **The price:** with dawn 10 min away the plain count must reach 12.6 min, and 13.2 min in the first two minutes after a feeding, before it says "Lasts the night" (now 11.1).
   - Not measured: how often the words turn at x3. No long look at x3 exists; the turning table further down is at x1.
   **By wind and by age of the fire, plain count, worst over:** the small fires stand in the table above; four logs, settled, 5.7 m/s: +25 % (run 5). In the walks (calm, first burn): +22 % (38 against 31 s).
   **Added after the Checker's reading of the five burns (12-26):**
   - **The four-log fire has the same open question.** Behind walls it counts 130.7 min in all five runs, and check 3 passes in runs 2 to 5 on that answer. No run burnt that fire to its end behind walls (the upwind wall was gone), so those passes prove nothing about 130 min. The two-log gate now has a round with four logs in a calm, burnt to the end.
   - **Run 1 shows the flip already at dusk:** the same two logs count 9.1 min behind walls and 17.5 min in the open wind of 6 m/s. More wind cannot make them last longer: only the edge can do that.
   - **The slow single step is not one event.** The longest steps are 2.51, 8.60, 2.76, 1.16 and 2.82 ms: in four of five runs one step alone breaks 2.5 ms, so giving the count less of a frame cannot mend it.
   - **Check 7, runs 1 and 4: too gloomy.** At half power the first words were "Will not last the night", and those fires burnt 12 and 20 min past dawn. That is the safe side, but it is wrong.

   **THE FLIP, CAUSE FOUND (two logs burnt alone to the end, code 0e72c4671, one run of eight fires; `facts/two_logs_run1.txt`).** Weak points first:
   - **The count can be wrong by ten times when a log rolls.** At 6 m/s, two logs laid as the gate lays them: the count said 61.8 min with the logs 11 cm apart, then they rolled to 1 m apart and the fire was out after 6.0 min. This count was too long only from 16 to 31 s; from 34 s on, with the logs 18 cm apart and more, it said about 6 min, which was right.
   - 3 of 8 fires were counted too long (over 10 % and 15 s) at some time. The second one: 7.0 min said, 5.2 real, with the logs 47 cm apart and the logs moving 3 cm at most. Its told end crept nearer the whole time (500, 470, 450, 391 s). **Not explained yet, open.** The third: 32 min said, 28 real, two hours into a calm burn: **no cause known, open.** So rolling explains one of the three.
   - The gate's own hint "not the wood's move" compares with one sample before only (up to 60 s), so 11 jumps were not given to the wood. All are in the fire at 6 m/s laid 40 cm apart: 8 in its last 7 minutes, when the count said 0 s and one log still flamed (too short, not explained), and three at 661, 1,201 and 1,801 s.
   - One run. Nothing is mended.

   **The cause.** A 20 cm log does not keep its own flame: it needs 1.08 kW, and most of that must come from the other log. The heat between them falls fast with the gap. The fire rule run alone (outside Unity, `facts/two_logs_map.txt`) gives the edge, two logs on six sticks in a calm:

   | gap at the near end | the fire lasts |
   |---|---|
   | 0 to 6 cm | 146 to 187 min |
   | 10 cm | 149 to 75 min, by how far the far ends lie apart |
   | 13 cm | 93 to 11 min, by how far the far ends lie apart |
   | 16 cm or more | 10 min (the sticks' own life), 23 to 55 min if the far ends are within 20 cm |

   The real burns agree: 12.8 cm apart, out after 10.5 min (said 10.2); close together 161 and 165 min; a pair laid 40 cm apart rolled together after 3 min and lasted 166 (said 10.2 at first), and one at 6 m/s did the same: said 5.7, real 130. **So the likely reading of the five burns is that both answers were right for the wood as it lay at that moment.** Not proved: those logs do not hold the distance between the two logs. Run 1's dusk flip (9.1 min behind walls, 17.5 in the open wind) is not explained by the map: there wind makes a pair last longer in one place only, by 0.3 min. At the great jumps (minutes to hours, or back) the count of the same moment with the wood put back where it lay before gave the old answer again. The wood moves most while the sticks under the logs burn: one pair went from 3 to 24 cm in 6 s and was back at 0.4 cm 90 s later.

   **What follows for the mend.** No share of the time can cover this: the fall is ten times. The open question is a safety gap: say "Lasts the night" only if the count still reaches dawn with the wood set a few cm further apart. A run on 36 new fires tries 4, 6, 8 and 12 cm.

   **The slow step, measured one by one (233 thousand steps of 2,650 counts, up to 11 pieces).** The middle step takes 0.04 ms; 17 took over 2.5 ms, the longest 10.3. The processor really worked in them, so nothing else on the computer took the time. All of it sits in one part of the step, the heat passed between pieces. In the five longest (8.7 to 10.3 ms) memory was collected in that step. Ten of the other twelve, 3.2 to 4.6 ms, had no finished collection; the log does not list the last two. The size of the fire does not matter: 2 pieces took 3.2 ms. My reading, not proved: that part asks for a little memory each step (a sort), and that starts the clean-up. The next run measures the bytes, and the same steps without the sort.

   **FOUR LOGS IN A CALM, BURNT TO THE END (code 36bcb580b, one run, `facts/four_logs_run1.txt`; the gate passed).** Three fires of two logs on six sticks, two more logs laid on top at 109 s, **the same way as the first two (each turned about 14 degrees), not crossed**, and one fire of two logs beside them.
   - **Weak: a calm, not the walls of the five burns.** It supports their 130.7 min, it does not prove it. One run, one way to lay them.
   - The three fires were out after 154.7, 150.0 and 150.0 min. 0 of 566 counts were over 10 % and 15 s too long. **Those 566 start at 169 s, a minute after the second pair was laid.** The counts before that lie outside them and are not judged: they said up to 179, 53 and 187 min and fell to 9, 9 and 54, and the second pair then changed the fire. The first counts said 147, 154 and 147 min; real 152, 147 and 147.
   - **Before the second pair was laid, all three first pairs were rolling apart:** the count fell from about 180 min to 9 (logs 16 cm apart), from 53 to 9 (15 to 23 cm) and from 177 to 54 (11 cm). The second pair, once it caught at 124 s, brought all three to 2.5 h, although the first pair ended 75 to 90 cm apart. So two more logs on top hold a fire that two logs alone lose. (An earlier text here said "crossed"; that was wrong. Crossed logs are first tried in the 60 fires.)
   - The two logs alone lay 26 cm apart and were out after 10.5 min (first count 10.2 min, real 10.2).
   - **Slow steps again: 15 of 121 thousand over 2.5 ms, the longest 5.29, and none had a finished memory collection.** Two of the 15 sit in other parts of the step (moving on, and the groups). So my reading that the sort alone does it is too narrow.
   - **A stronger reading, not proved:** 13 of the 30 slow steps listed in both runs spent 3.15 to 3.24 ms in the heat part, with 2 to 6 pieces in the fire. It is not one time for every size: the six heat steps this run lists with 7 to 14 pieces took 3.41 to 5.11 ms. Unity cleans up memory in slices of 3 ms by default, and this project has the slices on. That would be one slice, started when the step asks for memory. The next run measures how much memory a step asks for.

   **LOGS MOVE APART IN MOST FIRES, AND NO SMALL SAFETY GAP HELPS (code f74fe3556, twelve new fires in a calm, `facts/roll_calm_run1.txt`).** Two logs of 20 cm on six sticks, an hour each, laid in four ways.
   - **Weak: only the calm round is in.** The gate stopped at its own limit of one hour, so 3 and 6 m/s, four logs and the memory measure did not run; they run again in parts. Three fires per way are few. "Dropped" is a log let go at 0.45 m, not the real hand. One dropped fire never caught both logs and gives nothing. The game ran at six times its speed; the same distances at normal speed are not shown. "Move apart", not "roll": which it is is not known, and the wood's own rule (`WoodBodies.NoRoll`) keeps only 20 % of a log's spin about its length at each physics step.
   - **8 of 11 fires were out early, 6 of them after about 10.5 min, while the first count said 1.9 to 3.2 hours.** Left alone, no wind, no feeding:

   | laid | 1 | 2 | 3 |
   |---|---|---|---|
   | side by side, with the armful's 5 cm between; on cold sticks lit afterwards, where in the game the fire already burns | burns after 60 min (gap 8 cm) | **out 10.5** (0 to 20 cm) | **out 10.5** (1 to 26 cm) |
   | as the gate lays them | **out 10.4** (6 to 69 cm) | **out 30.9** (4 to 18 cm) | **out 10.5** (13 to 54 cm) |
   | crossed, one on the other | burns after 60 min (0 cm) | **out 10.5** (13 to 40 cm) | **out 10.5** (0 to 18 cm) |
   | dropped | burns after 60 min (1 cm) | no measure | **out 32.7** (1 to 14 cm) |

   (In brackets the gap between the logs, at rest and at its widest.)
   - **The cause is proved for six of the eight:** those were replayed in the fire rule with one difference put back at a time. With the wood moved as it really moved, all six end within 1 s of the real burn. Snow, shelter, wind and joined sticks change nothing. The two that went out after 30.9 and 32.7 min have no replay (the gate drops it after 15 min), so theirs is not proved. The replay of crossed 2 holds three pieces of a neighbour fire.
   - **When:** nearly all of it in the first 5 min, while the sticks under the logs burn. In that time a log moved 2 to 72 cm. Five pairs were still within 9 cm when the sticks were out: three of them burnt on past the hour, two went out after 31 and 33 min.
   - **A log that drops the few cm of a stick cannot slide 20 to 70 cm by itself:** with the friction the wood has (0.7) a drop of 5 cm is worth about 7 cm of sliding. So they roll, stand on a slope or are pushed. Not known which; the next run writes each move down.
   - **The safety gap fails while the sticks burn.** Setting the wood 4, 6, 8 or even 12 cm apart in the count still counted hours in six of the eight fires that went out. After the sticks were out no count with 12 cm was too long; with 8 cm many were (21 of 25 in one fire). Only two of the fires that went out were still close by then, so that is thin proof: the same two whose cause is not proved. **And the 12 cm has a price:** side by side 1 burnt past the hour, but with 12 cm its count is 5 min at 346 s and 0 from about 10 min on. The other two lasting fires keep long counts.

   **WHY THE LOGS TRAVEL, AND THE MEND (cause shown at 13e438671, mended in its own commit b153983fe; `facts/roll_tests_before_7bc6c9141.txt`, `facts/roll_tests_after_b153983fe.txt`).**
   **Still open first.** The mend is proved in tests on flat ground; the same twelve calm fires with and without it, and twelve new ones, are running. How often the "guard" would be wrong is not measured. Two tests are red after it: (1) a log laid exactly balanced on an edge falls over once, 3.8 cm, and then stays; that is a real fall, so the test now allows that one (not run again yet). (2) The wood pile test: before, seed 1 was red (a log up 4.9 cm); now seed 1 is green and seed 4 is red (branch 24, up 5.1 cm at 2.7 min). One pop in five piles both times; the piles fall differently, and the mend does not cure it. **That pop is a fault of its own, not this mend's (Lead 12-26);** its cause is looked for after the calm fires.
   **The cause is none of the four asked about by itself: not the physics step, not a slope, not a push.** It is what the game does when it wakes the wood. For the physics a log has eight flat sides. Each time a stick under it burns thinner the log is woken, and its body was turned anew from its direction alone: the side it lay on was forgotten. Unless the log points along an eighth of a turn it then stood on an edge, tipped onto a flat, and came to rest 1 to 6 cm further on. Next wake, the same again, mostly the same way.
   **Shown without any fire:** a log lying still on flat ground, woken ten times with nothing changed, went 10 to 34 cm by itself in five of eight directions, and 0 in the three where it lies on a flat or balances. **With fire:** two logs on six burning sticks on flat ground, no wind:

   | the logs point (degrees) | before: each log went | the gap before | after: each log went | the gap after |
   |---|---|---|---|---|
   | 0 | 2, 7 cm | 5 to 0 cm | 6, 5 cm | 5 to 0 cm |
   | 11 | 38, 37 | 5 to 9 | 1, 2 | 5 to 5 |
   | 22 | 25, 55 | 1 to 33 | 5, 7 | 1 to 2 |
   | 34 | 23, 44 | 5 to 35 | 9, 9 | 5 to 0 |

   **The mend** (`WoodBodies.cs`, two places, one short function): the body is turned to its direction from the turn it has, so it keeps the side it lies on. Nothing is held: friction, waking, rest and collapse are as they were.
   **It is not glued** (before, after): a log across a slope of 20 degrees goes 1.6 to 1.7 m, both; at 45 degrees about 5 m, both; at 10 degrees 0 to 13 cm, both. Pushed at 2 m/s: 6 to 25 cm before, 24 to 25 after. Dropped aslant from 1.2 m it comes to lie the same. One of two logs taken from under it: it falls 8 to 10 cm.
   The table of the calm fires above was measured before the mend; its numbers for the 12 cm gap must be read again after it.

   **The Checker on the mend (b153983fe): PASS WITH NOTES; still open from it:**
   - The side is also lost when a log's body is made anew: after a load, or when its page of the world comes back. By reading, such a log can tip once at its first wake. **Shown (test at 4b4a689f2, `facts/body_made_new_before.txt`):** red in 5 of 8 directions, the log goes 1 to 7 cm each time its body is made anew, 5 to 18 cm after five times. So every load could shift the wood. **Mended in its own commit (1ab3a149e), not read by the Checker yet:** a new body begins on a flat side. **Run (`facts/roll_tests_after_1ab3a149e.txt`): 0.0 cm in all 8 directions, five times over; 236 tests, 235 pass.** A log still goes where it should: 1.7 m on a 20 degree slope, 25 cm when pushed, 8 cm down when a log under it is taken away. The five wood piles pass by the old rise rule on this branch; tips over 2 cm are 3, 1, 0, 52, 2, the highest 10.0 cm (seed 5), so high tips are not gone. **One test is red:** two logs on burning sticks, turned 33.75 degrees, went 10 and 10 cm against my limit of 10; it was 9 and 9 before this commit. They came together (gap 5.0 to 0.0 cm), not apart. The limit is not changed and the cause is not looked into. The log after a real load in the game is not run, only the body made anew in a test. **On a slope it may move at every load, not once** (the Checker): flat is by the level, so each new body begins off the side the log lay on. A slope test is written (5 and 10 degrees, `OnASlopeALogWhoseBodyIsMadeNewStaysWhereItLies`), not run; it may well be red. Weak point: "flat" is by the level, not by the ground, so a log lying along a slope's side may still tip once after a load. It also takes away the one tip of a newly laid log.
   - At 0 and 34 degrees the gap still closes from 5 to 0 cm: the count still meets moves it cannot know.
   - The wood pile tips differently. Tips over 2 cm, seeds 1 to 5: before 0, 6, 1, 196, 1; after 25, 4, 4, 3, 52. The highest was 6.2 cm, now 12.0 (seed 4). A tip is one end going up as the piece turns, not a pop; why the highest grew is not looked into, and goes with the pop's cause.
   - Before a merge: the calm fires with and without the mend, the wind rounds, the full tests, the hull mouth walk again, the log after a load.

   **THE CALM FIRES WITH AND WITHOUT THE LOG MEND (b153983fe against 7bc6c9141; `facts/calm_*.txt`).** Two logs on burning sticks, no wind, watched 40 min, 12 fires a set.
   **Weak points first.**
   - Logs still part sometimes. With the mend 4 of 20 fires went out before 40 min. In two of them the logs lay 13 to 19 cm apart from the start (22 and 37 min); in one they stayed close and it still went out at 10.2 min; no count said too long there (the first said 5.0). The fourth is the real one: on ground that falls 31 cm in a metre a log slid 52 cm and the fire was out after 10.5 min, with 164 min said at first.
   - "Same laying" is the same four ways of laying at the same places, not the same fire twice: the logs did not point the same way in both sets. So read the sets, not pairs.
   - Four fires give no measure (their logs did not catch): 1 of 12 before, 1 and 3 of 12 after. The mend makes no wood catch less by its code; the numbers are too few to show it.
   - Calm only. Wind, four logs and the 47 cm fire are still to run.
   - **Which commit.** Before: 7bc6c9141. Both sets with the mend: b153983fe, before the new-body mend (1ab3a149e). From 1ab3a149e a newly laid log begins on a flat side, so the fires still to run (wind, four logs, 47 cm) start differently from these 31 and may not be put in one table with them without saying so.

   | | out before 40 min | because the logs parted as they burnt | counts too long | a log moved while the sticks burnt, middle and most |
   |---|---|---|---|---|
   | before the mend | 5 of 11 | 5 | in 5 fires, worst 2.6 h | 38 and 62 cm |
   | with it, same laying | 1 of 11 | 0 | none | 8 and 18 cm |
   | with it, new fires | 3 of 9 | 1, on the slope | in 3 fires, worst 2.3 h | 16 and 58 cm |

   No kind of laying that lasted before failed after, except that one on the slope and those whose logs lay wide apart from the start.

   **READ THIS FIRST: THE NIGHT IS 600 s (corrected 12-27, the Checker found it).** `OneDaySettings`: 20 min of day, 10 min of night. This page took a whole night as
   370 s. That was the time from dark to dawn in my crash walks, and the crash starts at 20:00, inside the night. A fire laid just after dawn has up to 1800 s to the next one.
   The three tables below also hold dawn at the same distance while the fire burns; in play it comes nearer. **They stay as a record; go by this one.** The same 20 calm
   fires, dawn at one fixed moment after the laying, the words kept as the code keeps them (`facts/night.py`, `facts/night.txt`; the Checker counted the same on its own):

   | dawn after the laying | plain count alone: wrong yes | three states: wrong yes | wrong no | "too soon to tell" |
   |---|---|---|---|---|
   | 370 s | 0 | 0 | 66 of 1354, one fire | never |
   | 450 s | 0 | 0 | 69 of 1454, one fire | never |
   | 500 s | 0 | 0 | 69 of 1534, one fire | never |
   | 550 s (the crash, 20:00) | 0 | 0 | 69 of 1594, one fire | never; with the ruled margin 13 of 20 fires, in most to about 2.5 min |
   | 600 s (laid at nightfall) | 0 | 0 | 107 of 1654, 3 fires | 14 of 20 fires, to about 5 min |
   | 700 s | 60, one fire | 0 | 19 of 1787 | 14 of 20, 4 to 5 min |
   | 1200 s | 60, one fire | 0 | 45 of 2111 | 14 of 20, 4 to 5 min |
   | 1800 s (laid at dawn) | 60, one fire | 0 | 11 of 2146 | 15 of 20, 4 to 5 min |

   **This table steps over a second fire with a wrong yes, on flat ground, with dawn 1350 to 1550 s off: up to 10 counts of the plain count, none with three states.**
   Flat 15 s margin, as the game now; the ruled 10 % changes the 550 s row as told, and the wrong no at 1200 s to 60.
   - **A fire laid at nightfall says "too soon" for the first 5 of the night's 10 minutes, in 14 of 20.** All of those fires did last. It is not "by day only", as this page said.
   - On the crash night the guard and the third state do nothing with the margin the game has now, and nothing was wrong there without them.
   - What they guard against is two fires of 20: the slope fire, with dawn 650 s or more off, and one on flat ground, with dawn 1350 to 1550 s off (found later, see the narrower one below). None at 600 s or less.
   - "The sticks burn" is still the first 330 s, so "to about 5 min" is mostly that number. The next runs write the game's own test at each count.

   **THE PAIR AGAINST THE WIDE ONE (the Lead's table, 27 December; `facts/pair.py`, `facts/pair.txt`, `facts/wind_fires.txt`). NOT COMPLETE: the four-log fires gave no counts (the gate ran past its hour, twice), so nothing is decided here and nothing is built.**
   46 fires: the 20 calm ones the rule was chosen on, and 26 NEW ones in wind (12 at 3 m/s, 11 at 6 m/s, 3 of the 47 cm set). Dawn at one fixed moment after the laying. "wrong no" is of all counts; "too soon" is how many fires show it.

   | all 46 fires | 600 s: wrong yes / wrong no / too soon in | 1200 s | 1800 s | wrong yes at any dawn, 400 to 1800 s |
   |---|---|---|---|---|
   | as built: always asked, share 0.92, 15 s | 0 / 109 / 31 fires | 0 / 47 / 33 | 0 / 15 / 34 | none |
   | **the pair: slope over 10 degrees, share 0.87, 15 % then 10 %** | 0 / 119 / **4** | 0 / 80 / **5** | 0 / 16 / **6** | **none** |
   | slope only, share 0.92, 15 s | 0 / 109 / 4 | 0 / 47 / 5 | 0 / 15 / 6 | 2 fires |
   | share and margin only, no second count | 0 / 119 / 0 | 60 / 80 / 0 | 60 / 16 / 0 | 1 fire |

   - **Weak: the new fires hardly test the slope half.** None of the 26 is a fire on a slope whose logs parted and went out early, which is what the slope half is for. That half still rests on the one calm fire it was chosen on.
   - **The share and margin half did get a new case, one:** 6 m/s, crossed logs, on almost flat ground, out at 536 s. With 0.92 and 15 s it says a wrong yes for dawns of 550 to 575 s (up to 6 counts) unless the second count is asked; with 0.87 and the margin it does not.
   - The pair says a few more wrong no's on the calm fires (117 of 1654 counts against 107 at 600 s, 78 of 2111 against 45 at 1200 s); on the new ones the same at both.
   - The 3 fires of the 47 cm set have no slope number, so the slope half cannot ask there. All three were told right without it.
   - The calm fires have no mark for "a stick burns"; their first 330 s stand for it. The new ones carry the gate's own mark.
   **The 47 cm fire:** laid 41.5 cm apart in 6 m/s, its logs drifted to 49.8 cm, so through 47. It was out at 6.8 min and 0 of 72 counts were too long. That is one fire and the log mends are in; what made the old one say 7.0 for 5.2 min is still not known. The fourth fire of that set never caught.
   **Two logs in wind (18de41a87):** no fire was counted too long by the gate's rule: 12 fires at 3 m/s and 11 at 6 m/s (one never caught). The end told jumped 13 and 10 times; 12 and 1 of those came from the wood moving.
   **Four logs:** calm and at 6 m/s both stopped at the gate's hour with nothing written. The gate can now make only the two counts the game makes, half as often (`TWO_GAPS=two`): compiled, not run.
   **Tests at 18de41a87: 236 of 245.** Red: the 33.75 degree one as before, and all eight new ones that make a log's body anew on a slope: it creeps about 0.8 cm each time on 5 degrees and about 2 on 10 (8.5 to 9.4 cm after five); only woken it does not move at all. The cause, by reading (27 December, nothing run or built):
   - **A new body begins on a flat side that is LEVEL (`WoodBodies.OnFlat`), but the log lay with its flat on the SLOPE.** So on the slope it stands on one long edge, and the first time it wakes it tips over that edge onto the slope, downhill. Which side it lay on is kept nowhere: not in the piece, not in the save.
   - The arithmetic fits: a log of 10 cm radius tipping by the slope's angle goes about radius x angle: 0.9 cm on 5 degrees (measured 0.8 to 0.9 each time), 1.7 on 10 (measured 1.5 to 2.1).
   - **A load alone does not move it.** The body comes back frozen where it lay; it tips when it next wakes: the wood under it or itself burns thinner, wood under it is taken or moves, or the snow under it goes. The test wakes it by hand after each new body. So the move is once for each load that is followed by a wake. The same for land that leaves the window and comes back, with no load at all.
   - A log lying straight down the slope has no such tilt. On other wood a log can lie turned by any angle, so there a new body can be up to 22.5 degrees off its side: about 4 cm by the same arithmetic. Not measured.
   - This is what is left of an older fault: before 1ab3a149e a new body could tip on flat ground too.
   - **My pick, not built, needs a grant:** keep the side as one number in the piece (`Fire/WoodFire.cs`), write it when the log comes to rest (`WoodBodies.cs`), save it (`WoodFireFreeze.cs`). **Careful: the save's reader throws away ALL wood of another format number,** so it must learn to read format 1 as well as 2; wood from an old save has no side and begins as now.
   - Smaller, one file: begin on a flat along the ground's slope. It mends single logs on the ground, not logs on other logs, and old saves gain from it too.
   **The red 33.75 degree fire: 1ab3a149e did not make it.** The two logs went 23 and 44 cm before the log mend, 9 and 9 after b153983fe, 10 and 10 after 1ab3a149e, each time at about 171 to 173 s; the limit is 10. So it lay just under the limit already, and the later commit took it over. Why they go at that moment is not looked into.
   **The step's time:** 9 of 112,512 steps over 2.5 ms, both passes together; the longest 3.9 ms in the pass as it is now, 4.4 in the old one. Still over the limit.

   **A NARROWER "TOO SOON"? (the Lead 12-27: work it out, do not build; `facts/narrow.py`, `facts/narrow.txt`.)** His condition: wrong yes 0, and "too soon" only on the slope
   fire. **Neither does it, so the wide one stays: by the move a yes comes too soon, and by the slope a fire on FLAT ground still says a wrong yes.** Same 20 calm fires, dawn at one fixed moment, flat 15 s margin; "shows in" = of 20 fires, in brackets how many
   of those lasted till that dawn:

   | the second count is asked | 600 s: wrong yes / wrong no | shows in | 1800 s: wrong yes / wrong no | shows in |
   |---|---|---|---|---|
   | always while sticks burn (as built) | 0 / 107 | 14 (14) | 0 / 11 | 15 (14) |
   | **ground over 10, 15 or 17 degrees** | 0 / 107 | **3 (3)** | **0 / 11** | **4 (3)** |
   | ground over 5 degrees | 0 / 107 | 3 (3) | 0 / 11 | 5 (4) |
   | ground over 18 degrees or more | 0 / 99 | 2 (2) | 60, the slope fire / 11 | 3 (3) |
   | a log has moved 2 cm or more | 0 / 107 | 13 (13) | 5 / 11 | 14 (13) |
   | a log has moved 5 cm or more | 0 / 107 | 10 (10) | 5 / 11 | 11 (10) |
   | a log has moved 10 cm or more | 0 / 107 | 5 (5) | 13 / 11 | 7 (6) |
   | a log has moved 15 cm or more | 0 / 99 | 3 (3) | 60 / 11 | 5 (5) |
   | never | 0 / 99 | 0 | 60 / 11 | 0 |

   Wrong no is of 1654 counts at 600 s and of 2146 at 1800 s.
   - **The two lengths in the table hide a second fire (corrected 12-27).** Every dawn from 400 to 1800 s in steps of 25: fire "side by side, 2" of run 2, on flat ground, went out at 1339 s, and
     its first counts said about 1690. With dawn 1350 to 1550 s off the plain count says a wrong yes there, up to 10 counts, and no slope limit catches it. The wide one does: none at any dawn.
     So this page was wrong to say that every wrong yes is the one slope fire; it had looked only at 180 to 600, 700, 900, 1200 and 1800 s.
     By arithmetic only: the numbers ruled before and not built (share 0.87, 15 % margin in the first 2 min) would also keep that flat fire from a yes, at every dawn.
   - **By the slope: at 600 and 1800 s the wrong yes stays 0 and "too soon" goes from 14 fires to 3 at nightfall.** But not only on the slope fire: also on two at 600 s and three at 1800 s that lay on steeper ground
     and lasted. The slope fire (17.3 degrees) is not the steepest: eight fires lay on sloping ground, 9.9 to 76 degrees, and four lay steeper than it and lasted 40 min.
   - **By the move: never 0 at 1800 s.** The slope fire says yes from 19 s on and its log first moves at 33 s: a move comes too late to warn.

   **Weak points.**
   - **The limit is drawn from one fire.** 17 degrees catches it and 18 does not. 10 is a guess with room, not a measured limit.
   - **On flat ground there would be no guard at all.** One of the 12 flat fires here says a wrong yes (above); before the log mend fires on flat ground did go out early. Wind, four logs and the 47 cm fire are not in these numbers.
   - The slope is the gate's own: the most the ground falls over 1 m through the fire. Above 45 degrees it is a step or a rock, not a slope. The game would have to ask the ground itself; not built, cost not known.
   - The moves are only those over 2 cm in one second, from 4 s after the laying. A slow creep is missed, a to and fro counts twice.
   - Still: sticks taken as the first 330 s, calm fires only, nothing run in Unity.

   **IS THE GUARD STILL NEEDED? (Lead: "measure again how often A's gloomy five minutes are wrong"; `facts/guard_worked_out.txt`.)** A = no "Lasts the night" while the sticks under the logs burn (330 s), then only if the count also holds with the logs 12 cm apart. Worked out from the 20 fires with the mend, not built. A yes here is the count x 0.92 against dawn plus 15 s.

   | dawn in | plain count: wrong yes / wrong no | A: wrong yes / wrong no in the first 330 s |
   |---|---|---|
   | 180 s | 0 / 44 of 2180 | 0 / 1294 of 1294 |
   | 370 s (a whole night here) | 0 / 59 of 2164 | 0 / 1285 of 1294 |
   | 600 s | 56, all in the slope fire / 25 of 2148 | 0 / 1171 of 1294 |
   | 1200 s | 60, the same fire / 35 of 2116 | 0 / 1144 of 1294 |

   (Wrong, see above: the night is 600 s.) In the game a night is about 370 s long, from nightfall near 180 s to dawn near 550. The sticks and the outsides of the logs alone burn over 600 s, so every one of the 31 fires here outlasted a whole night, also those whose logs parted. For this night A would be wrong almost every time, in all 20 fires, and guard against nothing that happened. Before the mend the plain count was wrong once in 1119 at 370 s. A milder guard (while the sticks burn, a yes only if the count also holds with the logs 30 cm apart; after that the plain count) gives no wrong yes at any of the four lengths, and at 370 s a wrong no in 160 of 1294.
   If the night is ever made longer than about 10 min this must be read again.
   **Corrected 12-27 (the Checker): that is only for a fire laid at nightfall.** Laid by day, dawn can be up to about 550 s off (wrong: up to 1800 s), and there the plain count is wrong too. All lengths, with the ruled margin (10 % of the time to dawn, at least 15 s) in place of the flat 15 s (`facts/guard_table_2.txt`); 20 fires with the log mend, wrong no in the first 330 s of 1294 counts:

   | dawn in | plain: wrong yes / wrong no | A: wrong yes / wrong no | the milder guard: wrong yes / wrong no |
   |---|---|---|---|
   | 180 s | 0 / 35 | 0 / 1294 | 0 / 35 |
   | 370 s | 0 / 60 | 0 / 1285 | 0 / 180 |
   | 450 s | 6 / 66 | 0 / 1268 | 0 / 599 |
   | 500 s | 22 / 50 | 0 / 1236 | 0 / 829 |
   | 550 s | 39 / 33 | 0 / 1202 | 0 / 854 |
   | 600 s | 56 / 30 | 0 / 1171 | 0 / 823 |
   | 1200 s | 60 / 43 | 0 / 1144 | 0 / 804 |

   Every wrong yes of the plain count in this table is the slope fire. **Not at every dawn (corrected 12-27): a second fire, on flat ground, says one with dawn 1350 to 1550 s off; this table steps over it.** "No wrong yes" of the milder guard holds only with the log mend: before it, 1 at 370 to 550 s, 2 at 600, 8 at 1200, in one fire. **So for a fire laid by day the milder guard says no wrongly in about two of three counts while the sticks burn**, not in one of eight. The Lead ruled on the 160 at 370 s and is told. The margin itself is not built yet: the game still has the flat 15 s.

   **THREE STATES (the Lead's reversible pick, 12-27; it goes to the director as a card). BUILT, NOT RUN YET.** It changes what the guard below does: when only the guard disagrees, the fire no longer says no.
   - Plain count yes and guard yes: "Lasts the night". Plain count no: "Will not last the night". **Plain count yes, guard no: "Still catching. Too soon to tell."** It ends when no stick under 5 cm burns there; then the plain count speaks.
   - The words are a **stand-in**, in one place (`FireLastSettings.unsure`); the wording is the UI's and the director's.
   - Counted again (`facts/three_states.txt`, `facts/three.py`), the same 20 calm fires; "to 330 s" = while the sticks burn, 1294 counts:

   | dawn in | margin | wrong yes | wrong no to 330 s / later | not known yet, to 330 s | not known yet, of all counts |
   |---|---|---|---|---|---|
   | 370 s | flat 15 s, as the game now | 0 | 58 / 1 | 102 (8 %) | 5 % |
   | 370 s | 10 %, at least 15 s, ruled | 0 | 60 / 3 | 120 (9 %) | 6 % |
   | 450 s | flat | 0 | 56 / 4 | 394 (30 %) | 18 % |
   | 450 s | ruled | 0 | 66 / 6 | 539 (42 %) | 25 % |
   | 500 s | flat | 0 | 50 / 3 | 637 (49 %) | 29 % |
   | 500 s | ruled | 0 | 50 / 6 | 801 (62 %) | 37 % |
   | 550 s | flat | 0 | 33 / 4 | 860 (66 %) | 40 % |
   | 550 s | ruled | 0 | 33 / 7 | 860 (66 %) | 40 % |

   **Weak points.**
   - (Not by day only, see READ THIS FIRST.) Two of three counts while the sticks burn say "not known yet": up to about five minutes after each laying with sticks. Most of those fires did last: of the 860 at 550 s the fire fell short in 39, all the slope fire (at 550 s; a second fire, on flat ground, falls short with dawn 1350 to 1550 s off).
   - The wrong no that is left comes from the plain count itself, not from the guard: 33 to 66 of 1294.
   - "The sticks burn" is taken as the first 330 s here; the game asks for a burning stick. The same calm fires as before, with the log mend b153983fe; no wind, no four logs, no 47 cm fire yet.
   - Out of "too soon to tell" a yes needs the whole margin past dawn, as after a no. So at the very edge it can go from "too soon" to no though the count had not changed.
   - The fire-status gate knows only yes and no: where it waits for the one and the fire says "too soon", it will be red. Not run, not mended.

   **THE GUARD, AS RULED: THE MILDER ONE, NOT A (the Lead's reversible pick, 12-26; the director's to judge). BUILT, NOT RUN YET.** While a stick still burns at a fire with two logs or more, "Lasts the night" also needs a second count, with the wood 30 cm further apart, to reach dawn. After that the plain count alone.
   - **It will sometimes say no at a fire that lasts.** Worked out from the 20 calm fires, with the flat 15 s the game has now: (before the third state, and with the wrong night; see READ THIS FIRST) with dawn in 370 s a wrong no in 160 of 1294 counts in the first 330 s after the laying, and 1 more in all the counts after; with dawn in 550 s in 854 of 1294. A wrong yes: none in these 20. A wrong no costs him a log, a wrong yes the night.
   - **Built a little differently from what was worked out.** The table takes "the first 330 s"; the game cannot know when he laid the wood, so it asks whether a stick (wood under 5 cm) burns there now. A stick laid on later turns the guard on again, also when it lies on top and holds nothing up. That errs to the no. The table must be read again with this rule: the gate now writes at each count whether the guard was on.
   - **A stick still cold does not turn it on**, though it may burn away under a log later. Not measured.
   - A fire without two logs (branches alone, as in the hull) has the plain count as before. So the red fire at the hull's mouth is not helped by this.
   - The 30 cm is one number in one place: `FireLastSettings.apartM`; 0 turns the guard off. The game and the gate move the wood apart by the same code (`LastSpread`).
   - Cost: a second count, only when the first says yes. It runs in the same 2.2 ms a frame, so a yes comes up to twice as late; until then the old words stand. The copy for it is made in a frame of its own: one more frame like the 5.45 ms one, which is still open.
   - **Not done until measured** (the Lead): in wind, with four logs, and at the fire with the logs 47 cm apart. Queued, with a test of its own (`WhileSticksBurnUnderTwoLogsLastsNeedsTheWiderCountToo`).
   - The fire on the slope (31 cm in a metre, a log slid 52 cm) stays as it is: a fire on a slope may fail. Only the words must not say yes there.

   **RED: A SHELTERED FIRE AT THE HULL'S MOUTH, 270 S SAID, 210 REAL (the walk of ROOF-1 at 399ce7671; `facts/hull_mouth_end_told.txt`).** Two branches; a blizzard blew, but no snow fell on them and the wind at the fire was 0.00 m/s all its time; 72 of 210 counts over 10 % too long. The words may err short, never long, so this stays red.
   What the log shows: the end the count told stood still for seconds and then jumped, from 491 s in eleven steps down to 437 (real 431). At each of the eleven the heat the branches give each other changed in the same second, on parts burning steadily: the branches had shifted. At 233 to 235 s they swung apart and back, and the told end went 476, 489, 494, 471. Lying closer, their outer ends burn faster. So the wood's own moves again, which the count cannot know; the walk has no log of the moves themselves, so that is read from the heat, not seen. Whether these shifts are the same fault as the travelling logs (a branch is woken as it burns thinner too) is not known: the walk is done again, twice without the mend and twice with it (survival/roof-mouth-1, af378db69, for the run only), and now writes where each branch's ends lie every second. Queued.

   **The same fire walked again, two times without the log mend and two times with it (27 December; walks of ROOF-1, `facts/mouth_walks.txt`).** Still weak: two walks with the mend only, and the branches fell differently each time. So it stays open here, not green.
   | walk | counts over 10 % and 5 s too long | said / real 30 s after laying |
   |---|---|---|
   | without, 26 December | 72 of 210 | 270 / 210 s |
   | without, 1 | 0 of 168 | 184 / 168 s (9.5 % too long, just inside the 10 %) |
   | without, 2 | 38 of 204 | 249 / 204 s |
   | with, 1 | 0 of 167 | 165 / 167 s |
   | with, 2 | 0 of 157 | 164 / 157 s |

   Without the mend all three said too much, by 60, 16 and 45 s; with it 2 s too little and 7 s too much. "With" is the build af378db69 (b153983fe on ROOF-1), not the later 1ab3a149e.

   **What proves what (the Checker 12-26):** the small-fires gate never asks for the weather ahead (its counts are made with the weather of now), so its rerun proves the two mends only. The weather ahead is proved
   by `NightAheadTests` and the walks alone. The gate's WHY lines now replay the count as it is now and, beside it, as it was before the mends; until 24326fc55 the old one stood there under the count's name.
   A cold piece that lies nearer to a neighbour fire now counts as that fire's (it mattered only for a fire of embers, the one case where cold wood is in the copy).
   **One source, for the combiner (accepted twice for now, Lead 12-26; I do not change `MildWeather`):** `MildWeather` keeps its `night` / `wasNight` / `nightFrom` lines, then takes its three numbers from the same
   function, in place of its own if / else: `RuleAt(settings, one.Clock?.S, T, scale, night, Time.time - nightFrom, 0f, out kindNow, out windNow, out fallNow)`, with `T` and `scale` as in `Ahead`. `FallSet = fallNow` in place of
   its own line. `Phase` stays with it: night and `into` under `duskCalmMin` = "dusk", later "night", else "day"; so do `PhaseWord`, `BlizzardShare`, the gusts and the air. Nothing the weather does should change by it; `NightAheadTests` then
   needs its own copy of the rule no longer, only numbers.
   **The wind of -11.4 m/s when the blizzard starts (not mine; the Lead passes it to Coder 3):** first walk, 181.9 s, 23:38. Cause as I read it: `NightScene.MildWeather` sets `WindAdd = windNow - p.windMs`, the
   blizzard's whole 15 m/s off at once, while `WeatherState.Update` (Snow/Felt.cs) takes 6 s to blend the wind up to those 15. So for the first seconds the sum is below zero. Not tested by a change.
   In the walk's hull the fire's shelter is 0.98, so there the coming wind changes little and the coming snow is what counts. The fire model knows only one roof, the test board: **the hull is no roof to it**,
   so snow lands on the hull fire in the model.
   My stand-ins in this gate: later counts are read only while something flames, and errors under 10 s are let go. Run 1 (x1) only clears fires that could not join.
2. **A sixth burn can break the numbers.** 0.92 and 35 % are the Lead's stand-ins, fitted to five burns. The cause is logs that move as they
   burn, which the count cannot know ahead. Five new runs with these numbers are queued; they are the proof, not the five below.
3. **It may say "Will not last the night" at a fire that just lasts.** Four of the five burns held longer than the count, by 18 to 34 %.
   At such a fire, with dawn between the count and the real end, the words are wrong on the safe side.
4. **The old 26.6 min burn is not explained.** The count said 14.1 min. It would still be red at 35 % (`gate_old_26min.txt`).
   In one earlier run two logs caught late (43 s). That did not come back in five runs and is not explained either.
5. **Two of my own tests were wrong.** Full FireScene and Fire tests at ab71f77f4: 200 of 208 passed, 2 failed, 6 gave no result.
   Failed: the crib on seed 1 (known, CRIB-1) and "a cold log adds nothing", which started from a fire with no flame. The 6 are the
   cold log test below 5 kW, where the test's fire never flames. Both changed in 9ef25cccc (test file only), **not run yet**. The cold log test
   now starts at 10, 7 and 5 kW instead of 2, 1.2 and 0.7, so it says nothing about a fire as small as the one in point 1 at its end.
6. **Worst frame over the 2.5 ms limit in four of the five runs** (2.42, 2.53, 2.61, 2.52, 2.52 ms). The share of a frame is now 2.2 ms instead of 2.5. Not measured yet with 2.2.
7. **Forced silence is up to 2.75 s** (the five runs at x3: 2.10, 2.27, 2.75, 2.32, 2.43 s; the older text of this point follows). If the game forgets a fire he is already looking at, the words are gone for 1.1 to 1.4 s. The gate makes
   this happen; it did not come up in the walks. Walking up to a fire: 0.0 s in all five runs.
8. The look test does not repeat the old fault at 0.6 kW (the old rule lost it 0 of 720 times there). The first walk does show it near there:
   08:18, 0.58 kW, 13.2 degrees by the old way, and the words are up.

9. **The counted end jumps by up to 153 s from one second to the next.** The cause is shown for all three jumps the gate caught (50, 103 and 154 s,
   one fire): **the logs settle by 2 to 9 cm.** Counted again with the wood lying as it lay a second before, the jump is gone (within 1 s); with
   the old wind, or the old state of the wood, it stays. So it is the fire's own rule, very touchy to how logs lie, and not a fault in the count's inputs.
   With dawn just inside those jumps the words would turn twice (a band of 140 s of dawns; worst case back in 3 s); at the dawn shown they turned 0 times.
   Limits: one fire, one run, wood life x1 and sticks joined (the Checker). Not proved for a gusty night. No more runs for it now (Lead). `facts/flicker_cause_run1.txt` (the jumps are all in this run; the second, `run2.txt`, had none over the 20 s from which the gate writes a line).
    **Proposed against it, not built; the Lead takes both as stand-ins, to be built after the five x3 burns and the fit:**
    (a) it says "Lasts the night" only when the count reaches past dawn by 10 % of the time to dawn, **and never by less than 15 s** (now: 15 s);
    (b) a better word must hold 10 s before it shows; a worse one shows at once.
    The margin comes on top of the believed share (0.92, void for now): a fire must beat both.
    **Weak: the 10 % is not shown for the times that matter (the Checker).** The four long looks are one kind of fire each time, logs fed to 38 to 53 kW
    that would burn 32 to 39 minutes, with dawn put near the counted end, about 1,900 to 2,300 s away; there 10 % is 190 s or more. In play, from nightfall, dawn is 600 s
    away at most: 10 % is then 60 s or less, and two of the three jumps were larger (103 and 154 s). How far a smaller fire near dawn jumps, or
    any fire at x3, is not measured. All looks are at x1 with sticks joined.
    Tried by arithmetic, every fifth second kept; dawns, in seconds of width, at which the words turn twice or more
    (`flicker_look_run1.txt`, `run2.txt`, `flicker_cause_run1.txt`, `run2.txt`, the lines "2, fed again ... ENDS"):

    | rule | look run 1 | look run 2 | cause run 1 | cause run 2 |
    |---|---|---|---|---|
    | now (15 s) | 8 | 114 | 137 | 0 |
    | 15 s and hold 10 s | 7 | 113 | 34 | 0 |
    | 15 s and hold 60 s | 7 | 105 | 31 | 0 |
    | 8 %, at least 15 s | 0 | 19 | 9 | 0 |
    | **10 %, at least 15 s** | **0** | **0** | **0** | **0** |

    The four short looks in the same files (two logs, 38 to 47 s left): with 10 % alone the words turn twice at 3 and 4 s of dawns in two of
    them; with at least 15 s, as now, in none. So the 15 s has to stay as a floor.
    The 10 s hold is for the "Catching." flash and is a guess, no run tests it. The price: a fire that would last by less than the margin says "Will not last the night".
10. **The 70 frames without words and the 0.6 s of "Catching." did not come back** in those two runs, so their cause is still open.
    The third look, at a fire near 1 kW, never ran because its count was 0 s.

## The five OLD runs at x1, void (19c2117a0, share 0.95, limits then 10 % long, 30 % short)

| run | count at 0.95, min | real, min | | gate | the same count at 0.92 |
|---|---|---|---|---|---|
| 1 | 13.3 | 15.7 | 16 % short | passed | 18 % short |
| 2 | 12.6 | 17.0 | 26 % short | passed | 28 % short |
| 3 | 15.2 | 13.5 | **12 % long** | **red** | 9 % long |
| 4 | 16.9 | 24.8 | **32 % short** | **red** | 34 % short |
| 5 | 13.3 | 15.9 | 16 % short | passed | 19 % short |

The last column is arithmetic on the same burns, not new runs. When the same wood is burnt again with the logs moved as they really moved,
the end comes within 0.1 min of the real one in four, and within 0.2 in run 2 (17.2 against 17.0). Wind and shelter do not close the gap.
Every line of all five runs, that second burn included: `gate_095_run1.txt` to `run5.txt`.

**For the balance sheet, marked "fitted to five burns at x3" (the old 0.92 and 35 % are void):** share of the count believed 0.87; line 6, too short allowed 30 %; margin 10 % of the time to dawn, 15 % for 2 min after a feeding, at least 15 s; a better word holds 12 s.

## What changed since 8619e6590

- **Empty words.** The cause was a new look, not a running count: looking away dropped the answer. A fire now keeps its last words while it
  still burns, has not lost its flame and has not fallen by more than a third. Gate line 7: a fire that burnt down while he was away never
  said "Lasts the night" (0 frames in five runs). In both new walks 0 of 121 readings were empty.
- **Counted before he looks.** Only the nearest fire within 10.5 m, again after 5 s. With 30 fires burning: 0.12 to 0.28 ms a frame on the
  mean, 2.42 to 2.61 ms in the worst frame.
- **Only wood that is already hot counts.** New logs were hot after 21 to 30 s in the five runs; until then it never said "Lasts the night".
  In those seconds he hears the log drop, sees it darken, wet wood smokes, and he hears it catch. What the fire should say then is a
  question for the director.
- **A cold log draws nothing from the count:** it fell by exactly the seconds that passed, in all five runs.
- **A flameless fire over 0.5 kW** gives new wood 90 s to flame, not 20. Test: a wet branch on 1.01 kW flamed after 48 s. With cold wood
  no longer counted this rule has no say in play over 0.5 kW, so such a fire says "Will not last the night", as the Lead ruled.
- **Each log with its own shelter** was tried and taken out: up to 16 % too long.
- Line 6 is a share of the real time, both ways. Words: "Embers. Will not last." and "Catching." stay stand-ins behind F12.

## Other gates

The gate was blind since e8fe272f2 put the words behind F12; mended in caedd3cea. No other gate reads anything that commit hid.
That is by reading the code, not by running them.

## Still to come

The mend for logs that roll; the 47 cm fire counted 7.0 for 5.2 min; the mend for the slow step; the share, margin and hold built and shown on new runs; checks 4 and 7 set to the game's wood life; how often the words turn at x3.

Facts: `facts/tests_2.txt` (with the commits of fw_t1 and fw_t3), `walk_night_2.txt`, `walk_low_2.txt`, `gate_095_run1..5.txt`, `gate_old_26min.txt`.
`gate_095_run1..5.txt` are from 19c2117a0. The other files without `_2` belong to 8619e6590.
