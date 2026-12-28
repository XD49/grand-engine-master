# Check: CRIB-1, the two answers the Lead asked for (Coder 2)

**PASS WITH NOTES. I agree that branch 30's second rise is not a push out. Seed 4 stays not green until the third rise has its print, as the Lead ruled (add 474).**

Checked at `d2c64f9e0` and `a089a3eb6`, 27 Dec, park read to add 474: every line of `branch30.txt` and `old_pop_new_count.txt`, the page, the test change. I ran no Unity.

**Why it is not a push out, from the file**
- It is at most 0.3 cm inside another piece all the way up. The old real pops were 1.7 to 4.5 cm inside.
- One end rises about 5 cm. The other moves 0.1 cm.
- Branch 28 came down 2.8 cm and branch 23 1.6 cm in the same 0.68 s.
- That shows weight moving. It does not show what started it. The page says so.

**The old known pop is still red with the new count:** seeds 1, 2 and 3 at 4.2, 4.0 and 8.6 cm, the same both ways. The Lead's condition is met.

1. **The third rise is partly in the file already.** The page says what the others did was not printed. The trace has it line by line: branch 21 fell 1.7 and 3.5 cm just before the turn (85.40 and 85.48 s), and branch 22 fell 1.2 and 0.9 cm as the rise began (85.56 and 85.60 s). Branch 30 is at most 0.6 cm inside another piece. So something did fall beside it. The whole-rise print is still owed.
2. **The 2.7 cm belongs to the third rise, not the second.** The second is 2.6. The most counted, 2.7, is logged at 1.4 min, which is the third. The page gives 2.7 to the second. A limit of 2.5 would catch both.
3. **The third rise may not have ended.** The trace stops at 86.16 s with the branch still going up. The old print stopped a swing at its next turn or at 100 s. The new code goes to 300 s and says if it had not turned.
4. One run, wood at x1. In the game it burns x3. The page says both.

**What the test no longer catches is on the page,** as the Lead asked: a push out under 3 cm after a clean tip, and a lift of up to 5.8 cm that gets inside another piece on its way.

---

## Older check

### Check: CRIB-1, the new count run (Coder 2)

**PASS WITH NOTES. The conditions of the Lead's ruling (add 457) are met: all five seeds are green and all 72 push outs are caught. Two things are not shown: what branch 30's second rise is, and that the new count still catches the old known pop.**

Checked at `b2ece4aed` (code `8f680492f`), 27 Dec, park read to add 465: the page change, every line of `new_count.txt`, `WoodRise.cs`, the crib test. I tried the count on made up lifts with my own copy of it. I ran no Unity.

1. **Branch 30 (seed 4) rose twice, and nobody has judged the second rise.** It tipped up 5.3 cm and sat inside another piece 9.8 s after its lowest. By 0.8 min it was only about 3.6 cm up (ends +7.2 and -0.1 cm), of which 2.0 is counted as new. So it had come down to about 1.6 cm in between and risen again. The page does not say that. The Lead looked at the first rise only. This second one is the 2.7 cm that is green by 3 mm.
2. **"A slow rise, over 25 s" is not shown.** The 25.12 s runs from its lowest, so it holds the first tip, the lying still and the fall back. The second rise had at most about 15 s, and could have been quick. For it: one end stayed down, so it looks like a tip again. That is likely, not proved. Print height and time for branch 30 from 0.6 to 1.4 min.
3. **The old known pop was not run with the new count.** At `62cea2067` the strict rule was red on seeds 1, 2 and 3 (`old_pop.txt`). It is the only real pop in a pile there is. The 72 push outs all begin inside, so by the page's own words they do not try the weak side. If the old pop is still red with the new count, that is the best proof there is.
4. **The weak side is as the page says.** My copy gives the same: 2.9 cm before and 2.9 after counts 2.9; 2.9 and 3.2 is caught; after a clean tip of 5 cm a push of 2.9 cm passes. After a higher tip the hidden part is higher too: the whole tip is cut, whatever its height.
5. One run, wood at x1. In the game it burns x3. The page says both.

**Holds up:**
- 72 of 72 caught, the least at 4.5 cm. None counts less than before.
- Branch 22 (seed 2): 5.2 old, 4.9 new, green by its name only. 4 others moved further.
- The table of pieces over 2 cm, and seeds 3 and 5 with none.
- Only test code changed. No game rule or limit moved.

**For the Lead:** whether the weak side may stay is yours. Points 2 and 3 are one short run each and would show whether it hides anything real.

---

## Older check

### Check: CRIB-1, the follow-up (8f680492f) (Coder 2)

**PASS WITH NOTES by reading: it may be run. Notes 1 to 3 of my last check are mended. It still counts only when all 72 push outs are caught.**

Checked at `8f680492f`, 27 Dec: the change in `WoodRise.cs`, the new test, the page. Not run.

1. The named exception compares with the whole rise from the lowest again (`k.H - k.Low`), so it gets no easier. The printed list uses the same number.
2. The new test lifts one log in one go: 29 mm before it is inside, then 10 to 40 mm. It expects 10, 20 and 29 to pass, 32 and 40 to be caught, and all five caught the old way. It reads right.
3. The wider weak side is in the comment and on the page.
4. After the run, still to be written: branch 22 of seed 2, old and new number, and how many of the 72 logs count less than before.
5. A narrower rule that would close the weak side is on the page, not built. Whether it is wanted is the Lead's call.

---

## Older check

### Check: CRIB-1, a rise counted anew (15b13ca54) and seed 4 (64a53f156) (Coder 2)

**PASS WITH NOTES by reading: it may be run. It counts only when the 72 push outs are all caught again.** The code does what the Lead ruled (add 457). It is test code only.

Checked at `15b13ca54`, 27 Dec, park read to add 457: `WoodRise.cs` whole, both test files, the page, the log of seed 4. Not run. I ran no Unity.

1. **It cuts more than a clean tip.** The code starts the count again at the first time over 1 cm inside, whatever the rise before was. It does not ask that the rise was a tip, or that it was over. So one single lift that begins outside and gets 1 cm inside on its way loses the part before. A lift of 2.9 cm before and 2.9 cm after passes. The page and the comment name only "a piece that rose cleanly".
2. **Such a rise exists in the piles.** Branch 22 in seed 2 began 0.2 cm inside and reached 3.4 cm inside while it rose. The run will show it: read its old and new number, not only the colour.
3. **No test covers note 1.** Both hand tests put a still pause between the tip and the push. Please add one lift without a pause, or write it with the weak side.
4. **The named exception gets a little easier.** "Others moved further than it rose" now compares with the smaller, new rise. It touches branches 22 and 30 only.
5. **The push-out test prints how many logs count less than before, but does not fail on it.** Please put that number on the page.

**Holds up:**
- Seed 4: over 1 cm inside first at 9.76 s after its lowest, already 5.3 cm up. 8 others moved further, up to 24.5 cm. As the page says.
- "The rest fell 0.0 times" was not a measure. The code wrote 0 when the lowest was over 2.5 s back. **My check of 26 Dec repeats that number from the page; it is dropped.** The text now says "not measured".
- After it has been inside, a rise can no longer pass as a tip or as carried.
- A piece that sinks further is counted from the lowest since. A slow push is not started over.
- Only tests use `WoodRise`. The old way is printed beside the new.

**Not proved:** everything that needs the run: the 72, seeds 1 to 5, the weak side's limit. 17 of 18 at `4a0b93508` is Coder 2's word; the file holds the pile lines, not the total.

---

## Older check

### Check: CRIB-1, the crib test mended

**PASS by reading; not run.** At `eff685358` the watcher starts again, and the test fails if it does not follow every piece of the crib. An empty green cannot come back that way.

Checked 26 Dec: the change since `bc4bee1a1`. Nothing else changed. I ran no Unity.

**Not proved:** the five seeds with the two named exceptions, and how far the other logs round branch 30 moved. If fewer than 3 moved further than it rose, seed 4 is red and the Lead looks again.

---

## Older check

### Check: CRIB-1, the two named exceptions

**SEND BACK.** At `9ce2795fe` the crib test measures nothing. It would be green on every seed.

Checked at `9ce2795fe` and `bc4bee1a1` on `survival/crib-1`, 26 Dec, by reading the code and the page. Neither has run. I ran no Unity.

1. **The watcher is never started.** In `CribProbeTests.cs` line 107, `rise.Start(crib);` now stands behind a new comment on the same line. So `WoodRise` follows no piece, finds no pop, and `rise.Fail` is always false. It still compiles. A green result from this commit proves nothing.

**Holds up, by reading:**
- The exceptions are two names, for that seed and that branch only. All else stays strict.
- They also need 3 other pieces that moved further than the rise. The 3 is Coder 2's number, and the page says so.
- The page says that branch 30 does not fit the ruling by the numbers: the rest of the pile came down 0.0 times what its rise took.
- My three notes on the page are mended.

**For the Lead:** do not take a green crib test before line 107 is mended.

---

## Older check

### Check: CRIB-1, the corrected page and the two branches

**PASS WITH NOTES.** All six of my notes are mended, and the facts match. One warning for the exception the Lead has now ruled.

Checked at `c829cf8c4` on `survival/crib-1`, 26 Dec, park read to add 374: the page, `push_outs_2.txt`, `clips.txt`, and three pictures: both close six-frame stills and the eye still of branch 30. I did not see the clips. I ran no Unity.

1. **The exception must name the two branches, not the condition.** The Lead ruled both branches settling, if other logs of the same pile move in the same window. But in all 72 made-up push outs other logs fall at the same time. The first rule excused falling piles and hid 43 of those 72. So if "other logs move" goes into the code as a general rule, it can hide real push outs again.
2. **The page still says the two branches wait for the Lead's eye.** Add 374 has answered that. The crib test stays red until the exception is in.
3. **Small number differences are not explained.** Branch 22 is 5.2 cm in one table and 5.1 in the other. Branch 30 is 5.4 and 5.3.

**Holds up:**
- The condition holds in the stills. Seed 2: a log at the right turns and falls as branch 22 tips. Seed 4: logs on the right slide down between the first two frames, while branch 30 rises 3.5 cm.
- The strict rule hid 0 of 72. The rule before CRIB-1 hid 12 of 36 and 13 of 36.
- All eleven proofs are listed as passed.
- 4.5 cm, "about three cases", and the old pop red only on seed 3 are all on the page now.
- Only test files, the page, facts and stills changed since my last check.

**Not proved:** the crib test with the exception in.

---

## Older check

### Check: CRIB-1 second push, the strict rule (Coder 2)

**PASS WITH NOTES.** The page is open that the test is still red, and the facts match it. But its reason for keeping the old rule, "no real pop hidden", does not hold by the code. Do not merge the branch as it stands.

Checked at `c64bdf8fe` on `survival/crib-1` (code last changed at `085874d85`), park read to add 327. I read the page, the new fact files, `WoodRise.cs`, `RiseWatch.cs` and the test changes. I ran no Unity.

1. **The old rule also hides real push outs.** The page's own pick says "One known red line, no real pop hidden". But the old rule (`RiseWatch.cs`) lets a tip pass at any height, with the same test for a tip as the first new rule. The page says that test let off 12 of the 36 push outs as tips. Those are the 8 cm ones, with ends such as +6.3 and -0.3 cm. So by the code the old rule would let them off too. Nobody has run the old rule on the 36.
2. **The branch does not do what the page picks.** The page says the strict rule "is not taken". In the code the crib test already fails by the strict rule (`CribProbeTests.cs`, `Assert.That(rise.Fail …)`) and the old rule is only printed. Merged today, seeds 2 and 4 go red.
3. **"0 of 36" is about three cases, not 36.** All twelve push outs of the smallest depth move the same to the millimetre, and so do all twelve at 6 cm. The twelve at 8 cm differ by 2 mm at most. The other logs land about 1.2 m away and never touch the pushed log. So a push out inside a falling pile is still not tested.
4. **The smallest depth is 4.5 cm, not 5.** The code sets 0.045 m and the log rounds it to 5. The last commit wrote "5, 6 and 8 cm" into the page.
5. **The old known pop is "still red" only on seed 3.** On seeds 1 and 2 the old rule passes `62cea2067` and only the strict rule is red (`old_pop.txt`). Those two may be the same kind of doubtful red as branches 22 and 30, so they are no proof for the strict rule.
6. **"All ten proofs pass" has eight behind it.** `push_outs.txt` lists eight. `TheEndThatIsAshDoesNotCount` and `TurningToAshIsNotARise` are not in it.

**Holds up:**
- The point I asked for is there: a push out while other logs fall is red, in the cases tried.
- The first rule let off 23 of 36, the strict one none.
- Seed 1 is green, seeds 2 and 4 are red, 3 and 5 green. Branch 22 and branch 30 read as the page says.
- With `sureCatchS = 0`, log 16 still rises 3.0 cm on `2d7372dbb`, and 4.9 cm with 15 s. So the sure catch is not the whole cause.
- `Fire2RestGate` and `RiseWatch.cs` are unchanged. `InsideOf` only reads, and the game does not call it.
- My five notes on the first push are answered.

**Not proved:** whether branches 22 and 30 are real pops. Nobody has looked at them. The page says so.

**For the Lead, before choosing a rule:**
- Neither rule is clean. The old one is red on seed 1 and by its code lets tilted push outs pass. The strict one is red on seeds 2 and 4.
- One run of the old rule on the same 36 push outs would settle finding 1.
- If the old rule stays, the assert in `CribProbeTests.cs` must go back to it before a merge.

---

## Older check

### Check: CRIB-1, the crib test on seed 1 (Coder 2)

**PASS WITH NOTES.** The stills and the steps show a pile that falls over, not a log that jumps. The rule for the test needs one more line before it is written.

Checked at `c0693422e` on `survival/crib-1`, park read to add 314. I read the page, the four fact files, `CribStills.cs`, `RiseWatch.cs` and the code changes, and opened all five stills. I ran no Unity.

1. **The new rule does not say if tips still pass.** Today a tip passes at any height. The page says "a rise over 3 cm is not a pop only when all three hold". If tips lose their pass, two more rises could turn the test red:
   - Seed 2, branch 22: 5.2 cm in 1.42 s.
   - Seed 4, branch 30: 5.4 cm in 9.8 s.
   The Lead granted the change (add 314), so the rule should say that tips stay as they are.
2. **"It is a fault of the test, not of the game" is said more firmly than it is proved.** It is shown for log 16 on seed 1. Weak point 2 says the cause is not proved. The run of `2d7372dbb` with `sureCatchS = 0` is still owed.
3. **"A real end rises at most 0.67 m/s" is not shown for all pieces.** `real_ends.txt` lists only some pieces. On seed 1, `five_piles.txt` gives branch 30 at 0.8 m/s at 23.0 s, and that count may include ash. The 2 m/s count on real wood does cover all pieces, and it finds none.
4. **"Three runs are the same to the byte" has no file behind it.** Only one run is stored.
5. **The new rule reaches further than this test.** `Fire2RestGate` uses the same `RiseWatch`. The page does not say so.

**Holds up:**
- Log 16 rises 5.2 cm in 0.50 s, 0.24 m/s at most, and 11 cm sideways. The rest of the pile falls 3.5 cm.
- `2d7372dbb` is the first bad commit. 38 commits lie between it and the last good one tested, but only this one touches the fire code.
- The game is unchanged. Two values got names and kept their old numbers.

**Not proved:** nobody has watched it move, and the flames are not drawn. The page says both. The new rule is not written, so nothing shows yet that it still fails on a log really pushed out.

**For the Lead:** the test stays red until the new rule is in and shown to fail on a real push out.
