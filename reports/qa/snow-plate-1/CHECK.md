# Check: SNOW-PLATE-1, Coder 2's five fixes

**PASS.** The page fixes are in at `55c40dc05`. In code only one comment changed, so the earlier runs still count.

Checked 25 Dec, park read to add 240: the page, the new fact files, both new stills. The note numbers below are those of the older check.

- Note 1, closed: both raised limits are on the page with the reason. The page also says that a new plate under 12 cm would pass this line.
- Note 2, closed: `facts_after.txt` has the edge lines, most 0.03 apart, 288 points at place b.
- Note 4, closed: the page calls 50 degrees the move rules' limit.
- Note 5, closed: the panel is gone in both stills of the first commit alone. That run is red only on the old 0.02 edge limit (0.02 and 0.05).
- Note 6, closed: the trail gate passed and the unit tests are 147 of 147, both in the folder.
- Note 7, closed: the page says that night was not looked at.

Still open:
1. **Note 3, for the Lead:** should the print limit follow his climbing limit when bare hands go to 60 degrees? Coder 2 would let it follow.
2. **The office's plate.** The page says 0.47 m was measured to the firm ground and 2.21 m was the height of the sheet's box. I have not seen that from the office itself. It measures again over the drawn snow.
3. **Small:** the check's comment calls up to 9 cm beside packed snow "the old, approved look". I know of no decision that names that height.

## Older check

# Check: SNOW-PLATE-1, the pale plate at the foot of a steep face (Coder 2)

**PASS WITH NOTES.** The pale panel is gone in the day stills at both places, and the cause fits the code and the numbers. The office's plate "in the air" (0.47 and 2.21 m) was not found again, so that part is not closed.

Checked at `779f7e210` (`survival/snow-plate-1`, on `0e64df285`), 25 Dec, park read to add 240: the page, the code change, both fact files, all five stills. No Unity run.

1. **The check's height limit is 12 cm now, and the page does not say so.** The run before the mend failed on "the trodden snow lies on the ground as it was", with 9 cm (`facts_before.txt`). The committed check allows up to 12 cm (`PlateGate.cs`, `most < 0.12f`), while its first comment still says red over 3 cm. The run after has 223 points over 3 cm, most 6 cm (before: 213, most 9 cm). So the pass does not show that the height got better. The page gives the 6 and 9 cm, but not the raised limit.
2. **The number that proves the mend is not in the fact file.** The page says at most 0.03 of the bend is left at the sheet's edge, and the check allows 0.08. `facts_after.txt` has no line for that check. It only shows 0.21 to 0.24 for the largest difference anywhere, which the page puts down to the prints. The edge lines should be added.
3. **The print limit stops 10 degrees under the decided climbing limit.** DECISIONS: "Bare hands climb to 60 degrees." The code still has his hands stop at 50 (`MoveSettings.asset`, `handsToDeg: 50`), so nothing differs today. When that goes to 60, or climbing gear raises it, he will leave no prints on snow from 50 to 60 degrees. `SteepDeg` is a fixed 50 and does not follow it.
4. **"His controller's limit, 50 deg" is not exact.** 50 is where the move rules stop him. The controller itself is set 5 degrees higher (`MoveBody.cs:95`).
5. **"Gone with the first commit alone" has no still or fact file.** The after pictures show both commits.
6. **TrailWorldGate and "147 of 147" have no log in the folder.**
7. **All stills are by day.** The page does not say that night was not looked at.

Holds up:
- The new number uses the same formula as the ground's own mesh (`GroundChunks.Fill`). Before, the sheet had 0 where the ground has 0.74 at place a and 0.27 to 0.33 at place b.
- `a_before.png` shows the pale panel with straight sides. `a_before_sheets_off.png` and `a_after.png` do not. Weaker pale panels at place b are gone too in `b_after.png`.
- The deepest press on ground over 50 degrees goes from 15 cm to 0 at place b. The sheet at place a goes from 4.33 m tall to 2.38 m.
- Both off switches are in the code as the page says.
- It merges with `4596b995b` without a clash. The merge also brings in all of SNOW-EDGE-1 (`e383e694a` and before).

Not proved (the page says so): the office's two heights, the crash world on `survival/sleeper-1`, other seeds, the frame cost, flat snow picture by picture.

SNOW-EDGE-2's first numbers came in the same message. They are one run and not pushed, so I have not checked them.

For the Lead:
- Can the office repeat its own measurement on this branch? Only that closes the plate in the air.
- Should the print limit follow his climbing limit?
