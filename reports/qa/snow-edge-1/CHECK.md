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
