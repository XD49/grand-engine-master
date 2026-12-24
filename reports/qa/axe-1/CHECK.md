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
