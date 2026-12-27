# Check: LEG-RIVER-2, the stair, floor and log walk (Coder 6)

**PASS WITH NOTES. The page matches its run files, and nothing in this walk stops `3fa10cf8a` from joining after the director's play.**

Checked at `2a03f4911`, 27 December, park read to add 554. Page and run files only; no code changed since `3fa10cf8a`. I ran no Unity.

**What holds**

- All ten rows of the table match the runs, before and after.
- Off a floor's edge the largest hip jump falls from 35 to 13 cm, and from 34 to 13 with Shift.
- On the stair no knee comes over his hips with the mend. The hip jump is the same as before.
- Flat snow is the same in both. No errors in any run.

**Notes**

1. Over logs it is a little worse: his hips rise about 12 cm, and the hip jump goes from 1 to 3 cm. The page says so.
2. Off the edge at a plain walk a knee is still over his hips, 5 frames for 3 before. The page says so.
3. At a plain walk he climbs the foot of the stair with his hands, in both builds. It is an old fault with no owner.
4. The run also counts 49 frames "not standing" on each stair walk at a plain walk. The hands explain 21. The page does not name the other 28. They are the same before.
5. Part 4 is one seed, one flat place, and a build grid the test added. No picture or window look.

---

## Older check

### Check: LEG-RIVER-2, the knee on a bank and the body jump on a slide (Coder 6)

**PASS WITH NOTES, for after the first play. The knee and body jump counts match the logs. How the walk looks is not judged by anyone.**

Checked at `3fa10cf8a`, 27 December, park read to add 551. I read the page, the code change and the logs. I ran no Unity. The change is one file, `MixBody.cs`. It merges into today's play branch (`3e24f034a`) without a clash.

**Faults**

1. **The hips also rise away from banks, and the page names only a bank.** The code asks for a foot 12 cm or more higher while he is walked (`Feet` in `MixBody.cs`). A stair, a log or a step can do that too. The page shows no walk up a built stair or hut floor.
2. **The slower drop also covers a plain walk off an edge.** Any time he is off the ground without a jump or a climb, the leftover height now goes at 2 m/s. The page names only the slide.
3. **The legs and seed 3 edge "before" runs had a window and the "after" runs had none.** The page says so. The legs gate walked the same places in both, so I do not think it changes the result.

**What holds**

- Knee frames over his hips: seed 3, 114 and 68 before, 0 after. Seed 2, 29 and 30 before, 0 after. The highest knee values match too.
- Walks where his hips move over 20 cm in a frame: seed 2, 9 before and 5 after, the most 42 to 25 cm. Seed 1, 2 before and 1 after.
- No new climb hold on the slide walks of seeds 1 and 2.
- Toe counts match. On seed 3 with Shift, both toes over 6 cm rose from 910 to 1164 frames.
- Climb gate: 577 red lines both ways. By place, four went and four came, as the page says. One run each, so chance is not ruled out.
- Edge gate: the same red lines before and after. On seed 3 it found 0 places, so it proves nothing there.
- Seed 1's fall between walks: health is 38 after it in the "before" log, and there is no loss in the "after" log. So this log does not blame the mend. The cause is open.

**Not proved**

- The look of the walk, and whether he bounces going up. No stills, as the Lead ordered (add 549).
- Stairs, hut floors, playing speed and frame rate.

**The mended LEG-CLIMB-1 page**

- The points I sent back are mended: 38 to 42 cm, the seed 2 heights, no catch while W is held, and sheet 2.
- The river walks are added. The director's own route stopped part way by the test's fault. Shift and Space on it were not walked.
- My finding on Space was wrong. It is corrected in `reports/qa/leg-climb-1/CHECK.md`.
