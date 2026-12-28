# Check: WIND-HEIGHT-1, corrected page

**PASS WITH NOTES.** The clothes table is right now, and the gate's lines are committed.

Checked at `fcf5df153` on `survival/one-1`. I read the changed page against the gate's own lines.

1. **The note about the pictures is on the page, not on the pictures.** He was set at 78 m by the gate, and the HUD shows 3 m/s where the rule used 4.7. Rule: anything forced is written on the still. It can wait for the next run.
2. **The gate is red on two lines, by 8 frames of 9,336 and 1 of 8,838.** The largest error at him is 0.03 m/s. The page names it.
3. **The false -14 m/s wind at nightfall still has no owner.** The page gives the cause and says that the Lead decides.

Holds up: at 2.8 to 2.9 m/s made clothes keep out 0.6 to 0.9 degrees, the suit all of it (6.4 to 6.6), the coat nothing. These are the numbers in the gate lines.

---

## Older check


**PASS WITH NOTES.** The curve and the clothes limits are the approved ones. One picture shows a wind that does not fit its own numbers, and I found the cause of the -14 m/s wind.

Checked at `1ef9681fd` and `17ad9f4b9` on `survival/one-1`. I read the code, the tests and the gate, and opened the two pictures. I did not run it.

1. **The -14 m/s wind comes every evening, not from this job.** When dusk turns to night, the weather changes from clear to blizzard over 6 seconds. `NightScene.cs:178` at once takes off the blizzard's whole 15 m/s, while the blend still starts at the old wind (`Felt.cs:78-83`). With a dusk wind of 0.5 that is 0.5 + 0.5 - 15 = -14, the number in the report. His own reading is held at zero. **The fire is not:** `WoodFireRig.cs:265` gives this wind to the burning wood, and I see no floor there. The same two lines are on `survival/sleeper-1`. This makes weather and fire less dependable. From the code, not from a run.
2. **The HUD in both pictures says 3 m/s, the rule used 4.7.** At 3 m/s the suit would keep out everything. The picture shows only +3 of 9 kept out. The HUD shows a mean over seconds, and the gate had just moved him. So the pictures look like a broken rule.
3. **The captions say "at the top of the walk".** The gate had set him on ground at 78 m by hand. Rule: anything forced is written on the still.
4. **The clothes table mixes two moments.** Its column says "at 2.8 m/s", and made clothes keep out "up to +4.7" there. By the rule they keep out only a fifth of 6.5 at that wind, so about +1.3. The +4.7 is from a moment with less wind.
5. **The red line has a likely reason, not a proved one.** 1 to 8 frames of about 9,000 are off by up to 0.09 m/s. The gate drops the frames after each move and the frames with wind under zero, and says so.
6. **He sees no change from the clothes yet.** No item sets them. Named (gap 3). The wind above 20 m does change at once, also for the enemies (gap 6).

**The walker list and the revert: PASS WITH NOTES.**

7. The list adds up: 54 lines with the free climb off, 66 with it on, and `walker_known.txt` has the same lines.
8. **The runs are not in the repo.** "0 red against 9" for Coder 6's commit rests on the page alone. The other new lines of that run are not sorted, and the page says so.
9. The commit has two names. `172cde3f3` is on Coder 6's branch. On `survival/one-1` it is `ecc4f789f`, taken out by `f2b3ae82a`.

Holds up: as today to 20 m, +0.05 m/s per metre to 50 m, then flat at +1.5. Made clothes 2 m/s, the suit 4 m/s, the coat nothing. The new test covers these numbers.

For the Lead: finding 1 needs an owner. It is older than this job, and it is also in tonight's play build.

Not proved: a walk by keys above 42 m, and the warmth numbers of the clothes.
