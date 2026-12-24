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
