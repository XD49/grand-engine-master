# Check: AXE-1, the corrected page

**PASS.** All four notes of my last check are on the page. The swing itself is superseded by the Mixamo redo (park add 214).

Checked at `0a7783d03` on `survival/watch-beam-1`. I ran no Unity.

- **"Nothing new is red" now holds.** The red lines of both full runs are in `gates.txt`. The new run has the same red lines, less the axe line and swarm 2c. The numbers inside some lines differ a little.
- The lines behind the arm steps are in `axe_lines.txt`: at most 15 degrees on the way out and 16 on the way back, on the frames that were run.
- **The held mouse:** the quoted line of this run (215 of 215 frames out of focus) is only on the page, not in a log in the repo. Six earlier runs with the window in focus also chopped the tree with the held mouse (`rerun_lines.txt:61` to `:96`), on code before the second step.
- Hand-over to Coder 5: the swing's 1.5 s, the hit at 1.05 s, the quicker first swing (`axePressToHitS`) and who sets the length match the code. I did not check every file it names.

**Not proved, and dropped with the redo:** the overhead cut on the new code, and a run of it in focus.

## Older check

# Check: AXE-1, the second step and the full gates

**PASS WITH NOTES.** The code does what the page says, and the axe line passes in all four runs. But the lines of the new full gate run are not in the repo, so I could not check "nothing new is red".

Checked at `f76d6dfe0` (page) and `6adb2b769` (code) on `survival/watch-beam-1`. I read the code change and every line in `axe_lines.txt`, and calculated the swing outside the game. I ran no Unity. Newest park note: add 213.

1. **The new full gate run has no lines in the repo.** `gates.txt` was last changed on 24 December and ends with the run before the axe work. The page's table is the only proof of "the same 8", "the same 11" and "the same lines". Please add the red lines of this run, as for the runs before.
2. **The arm steps after the hit have no lines either.** `axe_lines.txt` gives the frames before each hit, not after. So the row 15 / 12 / 15 / 15 and "16 against 11 on the way back" rest on the page's word.
3. **"15 degrees at most" is true for the first two steps after the hit, not for the way back.** The page's 16 there holds for the frames it ran. By my calculation, with a hit 84 ms late, the way back steps up to 21 degrees if the frames after it take 50 ms, and about 30 if they take 80 ms. With 17 to 30 ms frames it stays at 12 or less.
4. **The overhead cut uses the new code too, and was never run with it.** The page says it was not tested. Its "through the wood" share is the one set for the sideways cut (`After` uses `sideFollowShare`).
5. **It is not in the play branch.** `survival/sleeper-1` still has the old swing. This branch merges there without a clash today.

**Holds up:**
- One file changed. The hit frame and the count of hits use the real clock, as before.
- The lost time is made up exactly by the end of the swing, so the swing does not get longer.
- The two frames through the wood cannot pass 15 degrees each: half of that part is half of 30 degrees.
- Plain 1 of 1 and forced late 3 of 3, all at -25.0 degrees; the hit frames were 0 to 84 ms late.
- The older red lines on the page match `gates.txt`. The axe line was red there, 2 of 3.
- The weak points come first, and they name the lost focus, the two runs not made and the time limit.

**Not proved:** how it looks in motion (only Coder 2 has seen the clips), holding the mouse to chop, the overhead cut, and everything in the Loop gate after its time limit.

## Older check

# Check: AXE-1, the arm pictures

**PASS WITH NOTES.** The pictures show what the page says, and the page does not hide that the skip has moved to the next frame. The full gates are still owed.

Checked at `310b3a550` on survival/watch-beam-1. I opened all five pictures and compared every angle with the page. I did not run Unity.

1. **The skip after a late frame is still there, one frame later.** The arm goes from -25 to -52 .. -55 in one frame, in 4 of 4 forced blows. The page says so first. The Lead has already ordered a second step (park add 162).
2. **The frame times on the page are too low.** It says that filming makes frames 25 to 40 ms. With nothing forced, the picture shows frames of 45 to 52 ms and one of 82 ms.
3. **Weak point 4 is out of date.** Line 10 still says "Nobody has looked at this by eye". The new part, from line 39, does that.
4. **The filmed runs have no lines in the repo.** "The gate's line passes, 3 of 3" and "fails, 0 of 3" for these runs rest on the page's word. The angles can be read on the pictures.

**Holds up:**
- FORCED is written on all four forced pictures, in the title and on every frame. The fifth says "nothing forced".
- New code, forced: -25 at the hit in 4 of 4. Old code, forced: -32, -36, -54, -31. New code, nothing forced: -25 in 4 of 4.
- The next step is 27 to 30 degrees new and forced, 8 to 13 with nothing forced, and 1 to 18 in the old code. All three match.
- From the game's camera the axe head cannot be seen at the hit or just after it, in the old code and the new.
- In blow 4 the body stands up straight in the frame of the hit, in all three side pictures. So it does not come from this fix. Nobody has this fault yet.
- Both notes of my last check are repaired at `26a98e2ff`.

**Not proved:** how it looks in motion, the overhead cut, other trees, and the whole Loop gate on this commit.

## Older check

# Check: AXE-1, the axe's blow lands at the same angle on a slow frame

**PASS WITH NOTES.** The fix does what the page says, and no blow is lost or counted twice in the runs. It is not proved by eye, and not yet by the whole gate.

Checked at `5fb45019b` (code) and `8a293cf92` (page), both on survival/watch-beam-1. I read the code change and every run line. I did not run Unity.

1. **The forced slow test cannot be repeated from the repo.** The code that adds the sleep and prints the "AXEW blow" lines is not on the branch, and the page does not say so. Say it, or commit the probe.
2. **One table row says the wrong thing.** "The same blow counted 56 to 60 times" is the count for all three blows together. The same goes for "22 to 24 times". Weak point 1 on the page has it right.
3. **Nobody has looked at the arm's skip after a late frame.** The page says so, and the Lead has asked for stills.
4. **The whole Loop gate and the other gates have not run on this commit.** The page says so. Until then this proves only the one axe line.
5. **The fix is not in the play branch.** survival/sleeper-1 has the old `LoopSwing.cs`, so an axe blow on a slow frame still overshoots in tonight's play. The Lead has ruled that nothing merges there before the play.

**Holds up:**
- One file changed, `LoopSwing.cs`. The check and its limit of -28 degrees are untouched.
- The real clock is kept apart from the shown pose, so the next frame cannot count the same blow again.
- Plain runs: 5 of 5 pass, 1 to 29 ms late. Forced slow runs: 6 of 6 pass, 32 to 84 ms late. Every run has 3 of 3 blows.
- The old code failed both forced slow runs, at up to -39.6 degrees. So the forced frames do bring out the fault.
- The first version failed 10 of 10, and the page says so first.
- The run that hung is named and not counted.
- The page is right that the check can no longer fail because of a late frame.

**The third new red line of WB-11 (the axe) now has a cause and a fix.** Swarm 2c is still open.

**WAYA-1:** both of my notes are repaired at `170fd20e3`. The page says where the code already is, and `tests_waya.txt` lists 80 of 80 tests passed, 13 of them for the ground fill.

**Not proved:** the overhead cut, a frame longer than the rest of the swing, and a real build. The page names the first two.
