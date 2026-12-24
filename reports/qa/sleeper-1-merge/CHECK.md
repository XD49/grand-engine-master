# Check: sleeper-1, the merge of one-1 and watch-beam-1

**PASS WITH NOTES, as the base for the walk gate. It is not yet proof for the director's play:** the crash, gaze and raid gates do not switch on the player that the start line gives the director.

Checked at `b3becce2b` on `survival/sleeper-1`: the message, the changed code, the fact files, and eight stills. I did not run Unity.

1. **The gates and the start line play two different players.** The start line switches four things on. One is the one player with the new body. `CwProbe.cs:34` switches on the crash, the gaze and the light, but not the one player. So cw22, 24, 25, 28 and 29 ran with the old body, unless `-onePlayer` was on the command line. No file says that it was. The raid at a sleeper with the new body is then not tested, and the message does not say so.
2. **The green SleeperWorldGate has no result file after the merge.** The one on the branch, `reports/one1/sleeper1/sleeper_world_gate.txt`, is from `87201f96e`, before the merge. It says "2 of 4 switches", with the light and the gaze not on the branch. So nothing on the branch shows a run with all four.
3. **The red line in cw24 is new.** The five earlier versions of the file that I read say 0.00 m, on all three seeds. By my reading of `GazeRig.cs`, the light ends the lock exactly on his feet, then follows him at 2.3 m a second. The file shows no extra loss of the lock. So he moved faster than the light after the keys were let go, or one frame was very long. I can not tell which. One run does not show whether it comes back.
4. **The step 2 page is out of date again.** It still has the old machine numbers, and it still calls cw25 red.

| | Page | Fact files now |
|---|---|---|
| Machines made, seeds 1 / 2 / 3 | 55 / 54 / 51 | 60 / 56 / 56 |
| Reached the fire or him | 55 / 51 / 50 | 60 / 54 / 56 |

5. **Two notes from my last check are still in the files.** The line "found starts the raid clock" still passes at 0.0 s with "found 0". The quickest machine still needs 0.0 s from its birth.
6. **Five of the 40 seeds have no easy place:** 6, 8, 12, 20 and 35. The start line does not look at the seed. It plays seed 1, which has two easy places.

**Holds up:**
- cw22, 25, 26, 28 and cw29 on seeds 1 to 3 say PASS in files of this commit.
- The sleeper list is the same file as on main (`40b23fdab`), and seeds 1 to 3 have not moved.
- The three commits past `ec9ca0f22` change only pages and one editor file.
- The light is off on disk, and the start line switches it on for one Play.

**For the Lead:** way A is still in this branch, and it still has no final verdict.

**Not proved:** the walk, felling and carrying, the wreck's matches, the core, the run home, sleepers 2 and 3 in a raid, and the EditMode tests. The message says all of these.
