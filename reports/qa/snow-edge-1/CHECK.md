# Check: SNOW-EDGE-1, smooth frames after a load (Coder 2)

**PASS WITH NOTES.** It may go to Coder 3. The gain with 16 raids is real by day and when he stands still at night. Walking off at night, the slow frames are mostly moved later, not removed (note 4, corrected 25 Dec after Coder 2's own message).

Checked at `0e64df285` (code `e383e694a`, `survival/snow-edge-1`), 25 Dec, park read to add 239: the page, the changed code, the three frame logs, the trail, compile and unit test logs, the picture. No Unity run.

1. **The last far tracks can come much later than "about 20 s".** That figure is for standing still or walking at 3 m/s. In the same logs, running off at 5 m/s with 16 raids by day, the last piece came 55 s after the load (both runs). With 8 raids it took up to 12.8 s, not 4 to 7 s. Those runs are slowed by the test itself, so they are an upper figure, but the page does not give them.
2. **With 4 raids, and with 8 raids when he walks, the share of slow frames did not get better.** From 1 to 10 s it is 3 to 8 % now and 5 to 7 % before. Only 8 raids standing still improved (6 % to 3 %). What got better there is the worst frame of the first second, except for 4 raids standing still (65 ms before, 89 and 72 now). The page says this for 4 raids, not for 8 raids walking.
3. **"Before" is one run.** The page says so. Small differences prove nothing.
4. **Walking off at night with 16 raids' tracks, the slow frames are spread out, not gone.** My first version missed this: I compared only 1 to 10 s, as the page does. Coder 2 reported it, and I recounted it from the logs. Share of frames over 25 ms, before, then now (two runs):

| after the load | walks off, before | now | stands still, before | now |
|---|---|---|---|---|
| 1 to 6 s | 100 % | 28, 25 % | 98 % | 6, 7 % |
| 6 to 10 s | 37 % | 36, 39 % | 47 % | 9, 8 % |
| 10 to 15 s | 9 % | **29, 23 %** | 4 % | **10, 9 %** |
| 15 to 25 s | 6 % | **14, 13 %** | 3 % | **8, 7 %** |
| all 25 s | 25 % | 24, 22 % | 22 % | 9, 8 % |

   Standing still is also worse after 10 s, but much better over the whole 25 s. By day with 16 raids the whole 25 s falls from 11 % to 4 to 7 %.

Already ruled by the Lead (add 239): 3.1 to 3.2 s is accepted, `LoadSeeM` stays 60 m, and frames that are slow for other reasons are the next job (SNOW-EDGE-2).

Holds up:
- I counted the frame table again from the logs: every percentage, worst frame and middle frame agrees.
- 16 raids by day: 33 to 34 % slow frames before, 4 to 10 % now. Night, standing: 72 % before, 7 to 8 % now.
- Slabs in view 0 and nothing missing nearer than 58 m; the nearest plain ground is 62 m off.
- The picture shows what the page says: slabs in the old way, and fine lines on the far hilltop as the only late thing.
- Trail gate passes with 24 / 24 / 24. Unit tests 147 of 147. Compile 0 errors.
- The branch merges with `db08a6aed` without a clash.

Not proved (the page says so): a build; the joined game compiled or run.

For the Lead: is `e383e694a` still taken in, now that the night walk gains only in the first 6 s?

## Older check

# Check: SNOW-EDGE-1, the limit on the loading time (Coder 2)

**PASS WITH NOTES.** The slabs are gone near him and the drawing time no longer grows with the raids. "Under 3 s" is not safe yet, and far tracks still come late. Both are the Lead's to rule on.

Checked at `8275a3a32` (`survival/snow-edge-1`), 25 Dec: the page, the changed code, the three run logs, the speed, trail and unit test logs, both new pictures. I ran no Unity. Newest park note: add 227.

1. **"Under 3 s" failed in most of run 2.** By day 9 of its 12 loads stood 3.0 s or longer: one with no raid, two with 4 raids, all with 8 and 16. The page's weak point 2 does not name the 4 raids (up to 3.4 s); its table does.
2. **What is over the limit is the load itself, not the drawing.** Over all day loads the drawing takes at most 0.70 s in the loading frame. The load alone takes 1.9 to 2.95 s. The page gives 2.2 to 2.7 s for run 2; the log says 2.1 to 2.95 s. Nobody has found the cause of the slow run.
3. **"No piece he can see may arrive late" holds only within 60 m.** The page says so first. The pictures show it: thin lines on the far hill are missing at first. The counts (588 and 893 pixels) come from one place and one direction in each run. In the picture with 588, the same moment drawn twice already differs by 118.
4. **Four dead trees are missing in the first picture after a load.** They are back 3 s later. This is not Coder 2's change (`TerrainTrees.cs`), and it has no owner.
5. **"The speed commit comes out, compiled, 0 errors" has no log in the folder.**

Holds up:
- Every time in the table matches the logs. Slabs in view 0 and missing pieces nearer than 58 m 0, in all 45 loads drawn the new way, also while he turns.
- The test can see the fault: the old way in the same runs shows up to 10,092 slabs.
- 8 and 16 raids draw about the same number in the loading frame (3,900 to 4,300). At night, on the committed code, 0 pixels change afterwards.
- Speed: the four mesh hashes are the same before and after; 0.364 to 0.111 ms a piece.
- The trail gate passes, 25 / 25 / 25. Unit tests 147 of 147.
- The limit and fix 2 come out without a clash; fix 1 does not, as the page says. The branch merges with the play branch `044c93a59` without a clash.
- My three older notes are closed.

Not proved (the page says so): a build; the join with the play branch or the map.

For the Lead:
- Is it acceptable that tracks farther than 60 m come up to 8 s late by day?
- Is 3.0 to 3.7 s in a slow run acceptable? If not, the next work is the load itself.

## Older check

# Check: SNOW-EDGE-1, the two snow fixes after a load (Coder 2)

**PASS WITH NOTES.** Both fixes do what the page says. They may go to Coder 3 once the Lead has answered the load time question.

Checked at `739487a23` (`survival/snow-edge-1`): the page, the code, all six logs and the picture. I ran no Unity. Newest park note: add 224.

1. **The load time is the Lead's to rule on.** The Lead accepted 4.1 to 4.6 s for four raids (park add 65). Four raids now take 3.8 s, or 4.1 to 4.3 s with the later night's tracks. About eight raids take 4.9 s, and the picture stands still all that time. The page says this first, and says there is no limit.
2. **The lower picture is not "1 s after the load".** The test takes it at the first frame drawn after the load, about 1.8 s after the load call returns, because drawing all the snow holds that frame (`WatchBeamTools.cs:391`; the log says 1.8 s). The label on the page should say so.
3. **Four dead trees are missing in the lower picture, and the page does not mention it.** From the code this is not the fix. The trees are put back 24 squares of land a frame (`TerrainTrees.cs`, `Update`), so they need about 13 frames after he comes back from 600 m away. In the old LOAD-1 picture, a real 1 s after the load, they stand. No run shows them back in this build; one still a second later would settle it.
4. **The "147 of 147" unit tests have no log in the folder.** The same goes for "fix 1 alone compiles".

**Holds up:**
- Soft edge: on the old code the trail gate is red on exactly the two soft-edge lines (25 to 0, twice). With the fix both read 25 and the gate passes with 0 errors.
- Save and load keep 72 of 72 edges by day and 101 of 101 by night, and 0 of 90,601 points read another depth.
- Slabs: every time in the table matches the logs. In all 20 loads with the fix, 0 pieces wait one frame after the load; before, up to 7,011 did.
- Walking back: the long waits are 5.4 to 12.7 s and end 191 m or more away. Nearer than 150 m the longest is 0.8 s.
- Either commit comes out of the branch without a clash, and the branch merges with the play branch `69ea87f19` without a clash.

**Not proved (the page says so):** a build; the join with the play branch or the map; a real old save file; fix 1 alone in the game.
