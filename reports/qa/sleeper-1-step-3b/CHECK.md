# Check: SLEEPER-1 step 3b, the answers to the merge, step 2 and the ten runs

**PASS WITH NOTES for the push. The first part of the step 3 page still needs its corrections.** I found nothing in the code that stops tonight's play on seed 1.

Checked at `aefe24ade` on `survival/sleeper-1`: both pages, all changed code, and the rerun files. I did not run Unity.

1. **The two runs after the gaze fix do not show the fix.** The fault needs a long frame. In those two runs the longest frames were 22 and 48 ms. The runs before the fix also gave 0.00 m on such frames. One of them, run 5, even had a 333 ms frame and gave 0.00 m. By reading, the fix is right. By test it is not shown.
2. **The gaze fix also changes something the page does not say.** When he leaves the light and steps back into it, the light now jumps onto him in one frame, by up to 6 m. Before, it followed him at 2.3 m a second. The reason: this way back counts as a new lock with the narrowing already done (`GazeRig.cs` lines 144 and 151). Read, not seen.
3. **After midnight the new map rule can call the patrol back.** At midnight the patrol is sent away, and its goal is set once. If he then comes near a sleeper, or leaves one, the map moves and the goal becomes that fire (`CrashWatchPatrol.cs`, line 271). Nothing sends them away again. They still can not see him. Read, not seen.
4. **The first part of the step 3 page still has the faults of my last check.** The main ones: con 4 still blames the Level Designer's sheet for the open water, "it kills 12 to 21" should be 5 to 21, and "27 to 40 alive at thaw's end" was not measured. How weak he is when the raid starts (health 23 to 37) is not there.
5. **The files do not say which body was used.** `cw24_one.txt` and `cw29_one.txt` have no line about it. The message says the logs show it; the logs are not in the commit.
6. **A refused seed is told only in the log.** The player who types seed 12 gets seed 1 with no word on the screen. The page says that the world after a refusal is not proven whole.

**Holds up:**
- **watch-beam-1 at `a189cec89`: I agree.** The three commits past the one I passed change two pages, one text file and one editor probe. No game code.
- The step 2 table now matches the three fact files, and 164 of 170 is right. The changed standing-still check, "found" and "quickest 0.0 s" are said plainly.
- The five runs before the light fix, the two after, and the runs with the new body all say PASS. The reading of the second lock as a long frame fits run 2: 0.69 m off, with 234 ms.
- cw25 now prints the game's own time: 10.00 and 10.02 s. The limit is unchanged.
- SleeperWorldGate passes with 4 of 4 switches after the merge.
- The ten refused seeds are the ones on the Level Designer's fault list.
- The map near a sleeper: 90 m in, 110 m out, a taken sleeper left out. The code does what the page says.

**For the Lead:** run 11 is the third of 11 runs in which the patrol killed him while he carried wood, with the rifle on his back. The start line still has the Watcher's light ON; the page says you had asked for off.

**Not proved:** a box built at the sleeper before the raid, on the new map; cw22 and cw29 after the light fix; cw25 and cw28 with the new body; the EditMode tests; a core brought home (0 of 11).
