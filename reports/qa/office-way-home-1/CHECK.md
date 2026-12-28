# Check: OFFICE-WAY-HOME-1, second pass (24 walks out and home, the holds, the face)

**Update, 26 Dec, page text at `a44560c18`:** the sentence that was too wide is corrected. Its six results match the page's own line tables. One word is off: it says "the line walks above", and they stand below it. The second stop at (35.6, -105.1) stays open.


**Update, 26 Dec, page text at `8009f86cf`:** notes 1, 2 and 3 are on the page as given. No new runs. One new sentence is wrong: "Got home was not tested for any hold on this page". It is true for the back-out runs only. The line walks did test it: seed 1 E, seed 2 SE, seed 3 NE and N got home after the stop, seed 1 NW and W did not. The Office found this first and will correct it. The second stop at (35.6, -105.1) stays open until it is walked on the new build.

**PASS WITH NOTES.** The numbers agree with the run lines, and no stop held him for good. But the walks are on an older game than the one now in test, and the page does not say so.

Checked at `office/way-home-1` `336a6adc3`, 26 Dec, park read to add 312: the page, the run lines, the test's code, six of the pictures. The Lead had already accepted this pass (add 312). I ran no Unity.

1. **The game is older than today's.** Every run is on `498873ce1`. Since then sleeper-1 has Art's new nose models (`778586049`), and struts on every closed hull cell and filled pockets (`fbb1c412a`). So the results at the nose and the hull do not count for `fbb1c412a`: seed 1 NW and W, seed 3 NE and N. The page names the build but does not give this limit.
2. **Seed 3 NE ended in a second stop, which was not tested.** After S he stood at (35.6, -105.1). Then W was held for up to 10 s and he moved nowhere (`wh_sample_s3.txt`). The page prints "came free, only just". What held him there was not measured.
   - The point he walked to, (31.5, -102.7), lies west. His hull place is at (39.3, -102.2), to the north-east. So this try did not walk him toward home.
   - In the line walk he did get home from the first stop, 3.6 m.
3. **"Came free" does not mean he can get home.** On seed 1 NW and W he backs out of the nose pinch. But both ways home, his own and the grid's, stopped there. The page says "NOT home" in the table; the summary of the holds leaves it out.
4. **Each place was tried once.** The page says so. The other nose stops of the 31 on seed 1 were not tried.

**Holds up:**
- 20 of 24 lines go out and come home. The other four are as the page says.
- All six back-outs, with their distances.
- The face: 13 of 19 rows "over". On the other six he is 5.3 to 6.5 m past the face; I read three of those six lines.
- Seed 1 E: both other ways got him home, 70.6 m and 128.6 m.
- The climb with the trunk at y -145: highest 3.32 m, not over.
- The first run's one exception is the only error or exception line in the run lines on the branch.
- Game code is unchanged; only test files differ.
- The forced parts are named on every line.

**Not checked:** the full Unity logs, which are not on the branch; the other pictures; the count of 81 open rows.
