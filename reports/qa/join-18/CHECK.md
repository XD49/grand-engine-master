# Check: JOIN 18, CORE-WORDS-1 on the play branch (Coder 3)

**PASS WITH NOTES. The join is clean and seed 1 is green. The notes are page lines; nothing holds join 19.**

Checked at `5aae90aa2` (`survival/sleeper-1`), 28 December, park read to add 521. I read the merge, the new check's code, the page and the output files. I ran no Unity.

## Notes

1. **"I found nothing else in the game that reads the mark" is not right.** `Hud/World/WorldHud.cs` line 264 reads the sleeper's `Aimed` too. It also asks "not taken", so the left-over mark does no harm there. The page should name it.
2. **The new check has never been shown to catch a claim that stays on.** Its one red came from the left-over mark, not from the claim. There is no control with the claim held on. What it shows is that F was the core's for 0 frames in this run.
3. **The clothes line was read with the bench ghost under his crosshair, put there by the gate.** The page says the ghost is forced. It does not say that no clothes line was read without a bench in his aim.

## Holds up

- The merge `abbd1b2a1` is the same as git's own merge. The game code is the same as `80c4246af`, which I checked before (`98121986a`). Only gate code was added.
- I recounted the output files: hold gate 147 ok as merged and 157 ok with the check, first black 4, death to raid 78, night 7 with stuck 0, rifle 20, sound 20, gaps 4, axe 22. No FAIL line in any of them, all exit 0, 0 exceptions.
- The first red run is kept: 156 ok and 1 FAIL. The mend is fair: after a take the game asks "not taken" beside the mark (`SwarmSleeper.cs` line 102).
- After both holds the bench line and then "left mouse or F: set the bench here" come.
- My two notes on the CORE-WORDS-1 page are in (lines 26 and 37). That page is closed.

## Not proved

- The dig, box and soldier lines after a hold. The page says so.
- Other seeds, a quiet PC, and the lines seen on a screen. The page says so.
- The seven other gates with the new check in. It is gate code only.
