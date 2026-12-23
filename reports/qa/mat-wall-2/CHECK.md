# Check: MAT-WALL-2

**PASS WITH NOTES.** The brightness table is right. All three of his wall requests are answered, but the day fix brings a new problem, and two gate claims have no log.

Checked: `reports/art/mat-wall-2/` at `3199acb52` (report, phone sheet, seven day stills measured), the shader and the changed game code. Read with git show.

1. **By day the body and the wall now have almost the same brightness** (gap 1).
   - In `day_3m_dry.jpg` I measure the body at 84 and the wall at 79. The old wall was 41.
   - At 15 m he is hard to find (`day_15m_dry.jpg`).
   - The report says this. The phone sheet does not.
2. **The phone sheet has no cons at all.** The report has eight. The missing ones include the body fading, the lift being on this wall only, and the blizzard looking like the white day.
3. **"Compile clean" and "part R: all ok" have no log or gate line** (lines 83 and 84). I cannot confirm either.
4. **Two gates were not run on changed wall code** (line 84). `GridWall` and `GridBuild` changed. The wall-damage and raid gates were not run again. The report says so.
5. **Raising the sky light may touch a decision** (line 58).
   - `dark-world-light-is-the-tool`: add or tune lights, never ambient light.
   - That rule was made about darkness. I am unsure whether it also covers the white day.
6. **The table's fixed snow value is not true for every row** (line 39: "the snow in front is 176").
   - It is 185 in the two "twice the sky light" rows and 200 in the "film curve off" row.
   - Those three walls are therefore compared with brighter snow.
7. **Wood and stone are not covered.** The test is on steel, the late tier. The wall he builds first is wood, and it stays at 41 in the game (line 24).

Matches: seven of the eight brightness rows come out within 1 of my own measurement. I did not measure Art's first plate (36). The post has its own texture, as he asked. Texture size and plate sizes agree with ART-MM-2. The new material fields are empty by default, so the shipped wall looks as before.

Not checked: frame times, the 224 KB, and the life gate counts in section 7.
