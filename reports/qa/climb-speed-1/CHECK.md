# Check: CLIMB-SPEED-1, the false climb speed (Coder 6)

**PASS WITH NOTES.** The repair does what the page says. `4f8944bd6` may go to Coder 3, with point 1 known.

Checked at `744c4779e` (page), `452a004c5` and `4f8944bd6` (the same `Walker.cs` change in both), and the logs in `reports/climb/runs/`. I ran no Unity. Newest park note: add 224.

1. **The Alt+R lines of the HUD gate do not fit the newest play branch.** They passed on `e355da9f3`: "the clock goes from 201 s after the start to 1 s", and "15 s after Alt+R nobody else writes". On `69ea87f19` Alt+R loads the whole scene again. So this gate has to be run again after the merge, and its Alt+R lines will probably need changing. A red there is not proof of a fault in the speed repair.
2. **One reader is missing from the page's list.** `Loop/WorldFeet.cs:71` also reads the walker's speed, in the crash world, to decide when a foot presses its print. It takes no prints while he climbs, so I see no harm in the code. The page should name it.
3. **"On ledge climbs it says his real speed now" has no measurement.** All eight climbs in `speed_after.txt` are free climbs on slopes of 45 to 46 degrees. On a ledge climb the number was 0 before, so this is new behaviour there: the body and the cold now hear a moving man. The new red line (15.3 cm, limit 15) is on such a climb.

**Holds up:**
- Speed: a real 1.05 to 1.08 m/s was called 14.0 to 14.2, and is now called 1.05 to 1.07. Walking and running are unchanged.
- No game code reads the controller's own speed any more, apart from the walker itself. Three test files still do.
- Animation gate: 66 red against 65. I compared the two lists line by line: one new line, four with other numbers, and one that names the toe for the hand, as the page says.
- The other three gates say PASSED with 0 errors.
- The sticking table: I counted all five rows from the log, and they are right. The page says plainly that the sticking is not repaired.
- `4f8944bd6` merges with `69ea87f19` without a clash.

**Still open, not part of this job:** the climb that starts on plain snow, 14.2 m from the wake spot (`cw37_n2.txt` on `69ea87f19`). The speed repair does not touch what starts a climb.

**Not proved:** the merged build; the pictures of the body before and after (the page says so); sticking away from the crag (the page says so).
