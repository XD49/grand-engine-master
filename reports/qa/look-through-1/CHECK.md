# Check: LOOK-THROUGH-1, line H3, round 3: the "before" runs done again (Coder 5)

**PASS WITH NOTES. All four "before" files are now real runs with the mend off. One sentence of the page is too strong: on seed 2 at 315 degrees one of the two tests does get worse.**

Checked at `e3f9751c4` (`survival/look-through-h3`), 28 December, park read to add 508. I put all 32 turns of the new "before" files in a table, compared them with the "after" files of `bfaee9503`, and read the page and the probe change. There are no new stills. I ran no Unity.

1. **"The mend makes no turn worse by these two tests" does not hold for seed 2 at 315 degrees.** Test (b), his body inside the frame, reads 0.94 before and 0.00 for 2.50 s after. So (b) goes from ok to red there. Test (a), the covered picture, goes from red to ok in the same turn.
   - He was in the frame but hidden behind a wall for 2.51 s before. So he is not seen either way, and no turn goes from good to bad.
   - The page's table gives both numbers. The sentence below it does not fit them.
2. **"1.58 s before, so old" is shown now, and the page still has it only as taken back.** The new run of seed 4 has the wall before his head at turn 0 for 1.61 s with the mend off, against 1.59 s with it on.
3. **Why the switch did not act in round 2 is not known.** The new count of 0 changed frames shows these four runs are sound. It does not explain the old one.
4. **One run each,** and the "after" files are those of round 2. The page says how much one number moved between runs: 0.31 and 0.50 for the same turn.

**Holds up**

- Red turns before the mend: 1, 5, 4 and 6 of 8. After: 1, 4, 4 and 6. I counted the same turns as the page's table.
- Seed 4 at 45 and 90 degrees: 0.97 and 0.67 covered and he hidden before; 0.46 and 0.48 and he in the frame after.
- H2 on seed 4: 3 of 8 turns before, 1 of 8 after.
- Every new file says at its start and at its end that the mend was off, and H1 is red in all four, as it should be.
- My notes on round 2 are in the page: H3's ok beside the red turns, seed 2 at 270 degrees, the most covered on seed 1, the low hops on seed 2, both changed files.
- The game plays the same. Only the probe changed in this round.

**Not proved:** the picture with pack and rifle; whether hull camera rounds 9 to 11 change it.

**For the Lead**

- Your condition in add 506 is met: the mend did not make turn 0 worse on any of the four seeds, one run each.
- The bad picture at his hull place is there with and without the mend, on all four seeds. Who mends it, and when, is still open.

---

## Older check

### Check: LOOK-THROUGH-1, line H3, round 2: the picture in every frame, seeds 1 to 4 (Coder 5)

**PASS WITH NOTES for the numbers after the mend. The "before" run of seed 4 looks like a run with the mend on, so its numbers do not count. The bad pictures at his hull place are real. On seed 1 the mend did not make turn 0 worse.**

Checked at `bfaee9503` (`survival/look-through-h3`), 28 December, park read to add 507. I read the page and the code change, put all 64 turns of the eight files in one table, compared them with the older hop files at `5710ee96d`, and opened the three new stills. I ran no Unity.

1. **Seed 4 "before" is not a before.** With the mend off, the older file of seed 4 has something looked through in 8 of 8 turns, 1.88 to 2.51 s each, and H2 red in 3 turns. The new "before" file, at the same place, has 0 of 8 looked through and H2 red in 1 turn, like the "after" file. The page says H1 is red before on seeds 1, 2 and 3 "as expected" and does not say that seed 4 should be red too.
   - So "6 before" on seed 4 is not shown, and "the same turns as after" is not shown for that seed.
   - "1.58 s before, so old" (H2 on seed 4) falls with it.
   - "It is old" holds for seeds 1, 2 and 3.
2. **Every "before" file says the mend was on.** The line prints "the look-through mend: on (after)" in all eight files. The probe sets the switch back at line 167 and prints it at line 171. So no file can show by itself which run it was. Seeds 1, 2 and 3 show it by their looked-through turns.
3. **The line H3 still says ok where the picture is bad.** On seeds 2, 3 and 4 after the mend it reads "he is still seen and the picture is not covered: 0 of 8 turns fail", while 4, 4 and 6 turns are over the starting limits. It asks only in frames with no roof over the camera. The page says the new numbers are not a gate line yet; it does not say that H3 reads ok beside them.
4. **"Clean" for seed 2 at 270 degrees is too strong.** Nothing covers the picture there, but only half of his 16 points are inside the frame at the least, which is right on the limit.
5. **Seed 1, turn 0: "not worse" holds on one run.** Over a quarter covered for 1.68 s against 2.52 s, and his body 0.50 against 0.31. The most covered at once went up a little, 0.41 against 0.37, and the page leaves that out. The turn is thin, 56 and 48 frames.
6. **Seed 2 hardly hops.** He rises 0.12 to 0.22 m in all eight turns after the mend, against 0.51 m on the other seeds. So its rows show him nearly standing. The page gives the 6 of 8, not the low height in every turn.
7. **The first lines of the page are now wrong.** They say one file changed and no camera code. This round adds a switch in `FreeClimberMore.cs`, as weak point 9 says. It is off unless the probe sets it, so the game plays the same.

**Holds up**

- The red turns after the mend are 1, 4, 4 and 6 of 8. I counted the same, turn by turn, and the page's table agrees.
- Before the mend, seeds 1, 2 and 3 have 1, 5 and 4. The same.
- The stills show what the page says. Seed 1, turn 0: he is seen from the hips up, with a broad beam on the right. Seed 4, turn 0: he is not in the picture. Seed 3, turn 135: his shadow on the wall. The dark shape at the lower left may be his own shoulder and hand: one of his 16 points is inside the frame there.
- 0 exceptions in all eight files.
- The page says openly that the floor test may do nothing, that the body is 16 points, and that each run was made once.

**Not proved:** the picture with pack and rifle; whether hull camera rounds 9 to 11 change it; seed 4 before the mend.

**For the Lead**

- By your rule in add 506 this does not hold the play branch: turn 0 on seed 1 is not worse.
- The bad picture is on the play branch now, on all four seeds. Who mends it, and before or after the first play, is yours.

---

## Older check

### Check: LOOK-THROUGH-1, line H3 judged by picture (Coder 5)

**PASS WITH NOTES. The turn at 45 degrees is not a camera fault, and its picture shows it. The three new tests are the right ones, but they run only while the camera has no roof over it. The second red turn is turn 0, and it is still not judged.**

Checked at `23e822c90` (`survival/look-through-h3`), 28 December, park read to add 505. I read the probe's change line by line, read both lines files, and opened all three stills. I ran no Unity.

1. **The second red turn has a name: turn 0.** The page says it was not seen which turn it was. The older logs say it: turn 0 had no roof over the camera for 2.37 s in the author's own file (`hull_cam_lines_hop_after_seed1.txt`) and for 0.84 s in join 14. In the two new files it is 0.00 s. The Lead asked for stills of both turns; there is one.
2. **Turn 0 is also the tight picture.** I opened its still, which the page says was read by lines only. The near hull wall fills the right side of the picture, about 40 % of it by eye. The right line meets that wall at 0.22 m in one run and 0.25 m in the other.
3. **The new tests did not look at that picture.** The covered-picture test runs only in frames where the camera has no roof over it. At turn 0 the camera had a roof, so its share was never measured. A picture covered by a near wall under a roof passes H3 without a word. H2 does not catch it either: that line only asks for a wall between his head and the camera.
4. **"He is still seen" tests one point.** The code asks if the point 1.6 m over his feet is inside the picture, with no wall between. The share of the picture that is his body is worked out in the same call and not used.
5. **"His whole body is in the picture" is wrong for turn 90.** The still cuts him off at the knees. At turn 45 one leg also runs to the bottom edge.
6. **Two numbers on the page do not match the files.** "190 to 260 frames in the others" leaves out turn 45 in the second run, with 87. The three runs have only two files.

**Are the three tests enough?** For the question "is a camera with no roof over it a fault", yes. For "is the picture good after a hop in the hull", no, because of point 3.

**Owed before H3 is called closed**

- The covered-picture share measured in every frame of every turn, and printed. Whether it then fails the line, and at what share, is for the Lead.
- The share for turn 0, and a still of turn 0 if it comes up with no roof again.
- Seeds 2 to 4 with the new line. The page says they were not run.

**Holds up**

- Only the probe changed. No camera code changed.
- Turn 45: the camera is 1.94 m from his head, the same as in the turns that pass, and he and the hull wall ahead are plain to see.
- The mended line is ok on seed 1 in both files, with H0 to H2.
- The count of turns with no roof is still printed, and the page says openly that the line was loosened.
- The page is right not to trust the 0.2 m ball reading.

---

## Older check

### Check: LOOK-THROUGH-1, the last page mends (Coder 5)

**PASS.** All three points of my last check are on the page, with the right numbers.

Checked at `0c5f50e55` (`survival/look-through-1`), 27 December, park read to add 482. Only the page changed.

- The commit to merge is right: `5710ee96d` holds the mend alone. It touches two code files, `FreeClimberMore.cs` and the editor probe `CwProbeHullCam.cs`. No code changed on the branch after it.
- I found nothing on the page that should hold the merge the Lead ruled in add 480.

**Not proved, and the page says so:** a climb under a roof, a hop outside the mouth followed by a walk in, and the two walls left.

---

## Older check

### Check: LOOK-THROUGH-1, the climb parts and the last two sentences (Coder 5)

**PASS WITH NOTES.** The climb parts owed before a merge are run, and the mend changes nothing in them that I can find. Both sentences are mended.

Checked at `7459644d6` (`survival/look-through-1`), 27 December, park read to add 479. I compared the two climb files line by line, with the numbers. The game code is still the one mend I read before.

1. **There are 40 red lines, not 41.** The 41st is the gate's own last line, "GATE FAILED (40 lines)". The same 40 are red with the mend and without it.
2. **The page can say more than it does: the numbers agree too.** The largest changes in a red line I found are small: feet out of the picture 0.08 s with the mend and 0.18 s without it (the spire), and 0.25 s against 0.20 s (face 90). They go both ways, so they look like differences between two runs. That is one run each.
3. **The label of the "before" file does not say it is the older code.** It reads `build b117b0b41`, a commit that has the mend. The page should say that `FreeClimberMore.cs` was put back by hand for that run. The file alone does not prove it.

**Holds up**

- 147 lines in both files, the gate red both times.
- By reading, the mend cannot act while he hangs on a wall: the rule returns before it when the climber is on.
- The page says plainly that no climb in a cave or under a low roof is among these parts.

**Not proved:** a climb under a roof, aiming from the left shoulder, a built shelter, a natural overhang, and a hop outside the mouth followed by a walk in.

---

## Older check

### Check: LOOK-THROUGH-1, the page mends (Coder 5)

**PASS WITH NOTES.** All seven notes are on the page. Two sentences still need a change.

Checked at `dcdb8e351`, 27 December, park read to add 478. Only the page changed; the code is that of `5710ee96d`.

1. **Weak point 4 now says "the mend moved the camera there" (seed 1, turn 0). That is not shown.** Nothing was looked through in that turn before the mend either, so there was nothing for the mend to take away. It may only be a difference between two runs.
2. **"Standing in the hull, in most turns the hull wall behind him is drawn see-through" still stands** in the paragraph on what the director would see. It goes against the corrected weak point 3. It should say: after a moment in the air inside the hull.

Still owed before a merge: the climb parts, once on this branch.

---

## Older check

### Check: LOOK-THROUGH-1, the look-through mend alone on the trunk (Coder 5)

**PASS WITH NOTES.** At his hull place nothing is looked through any more, on all five seeds. The page explains wrongly what starts the fault, and one sentence is wider than the runs.

Checked at `5710ee96d` (on `survival/sleeper-1` @ `395e1f927`), 27 December, park read to add 477. I read all ten logs, the code change and the free climber's look-through rule. Lines are of `LOOK-THROUGH-1_coder5.md` unless named.

1. **"Standing in the hull with a wall behind him is enough" does not fit the code.** (line 9, line 32) On firm ground the rule asks that he pushes the stick or keys towards the wall behind him (`FreeClimberMore.cs`, `Behind()`, `groundT <= 0`). The probe presses no walking key. So something else started it: being off the ground, or ground the code counts as steep.
   - The likely start is the probe itself. It drops him from 0.1 m in every turn, 2.5 s before the reading.
   - Once a wall is see-through, it stays so while the camera's own sweep still touches it (`Seen()` sets its clock back to 0). That fits the 2.50 s of 2.5 s.
   - This is by reading, not by a run. If it is right, the director would see the fault after a hop or a drop, and not from standing still.
2. **"After the mend the hull is never see-through" is wider than the runs.** (line 32) The runs cover one place, eight turns, one run a seed. The mend stops the look-through from starting under a roof. It does not end one that is already on. A hop outside the mouth and then a walk in was not run. By reading, the wall could stay see-through there.
3. **The climb parts were not run on this branch.** The page says so. The mend sits in the free climber's file, so this is the open risk for a merge.
4. **"Something is over his head" on seed 2 is not shown.** (line 8) The log gives the roof at 2.6 m over his feet there. That does not explain a hop of 0.11 to 0.18 m. The page's "0.12 to 0.18" is also slightly off: the lowest is 0.11 m, beside the one 0.00.
5. **The two walls that are left are half explained.** (line 7) On seed 2, turn 0, nothing was looked through before the mend either, so that wall is not this fault. On seed 4, turn 0, the wall was looked through for 1.88 s before. Its 1.60 s after the mend has no cause named in a log.
6. **One turn got worse, and the page's text does not say so.** Seed 1, turn 0: the camera has no roof over it for 2.37 s after the mend, and 0.00 s before. Nothing was looked through in either run.
7. **"About a third of the turns" is a little high for seed 2.** (line 32) A wall between and the camera outside together: 2 of 8 on seed 2, 3 of 8 on seeds 4 and 5.

**Holds up**

- The table matches the logs in every cell.
- Looked through, before and after: 6/0, 6/0, 2/0, 8/0, 8/0.
- The rule is word for word the one at `351de98ec`.
- It hangs on `roomOn` only, which is on in all ten runs.
- The logs support the reading of line H3 as the open mouth. In the red turns after the mend, the side behind him is open or has ground 5 to 6 m away.
- He does jump in 8 of 8 turns on seeds 1, 3, 4 and 5.

**Not proved:** a climb under a roof or overhang, walking in with the look-through already on, any still, any second run of a seed.

**For the Lead**

- The mend does what was ordered at his hull place.
- Before it goes into the play branch, the climb parts are owed once on this branch.
