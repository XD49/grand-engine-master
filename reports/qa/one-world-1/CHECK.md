# Check: ONE-WORLD-1 join 17, HANG-PORT-1 on the play branch (Coder 3)

**PASS WITH NOTES. On seed 1 the hang at the hull's mouth is gone on the play branch, 13 before and 0 after on the same walks, and the night gate is green. No climb has been run on the merged code, and the page does not say so.**

Checked at `108674581` (`survival/sleeper-1`, merge `a8cb3b053`), 28 December, park read to add 512. I read the merge, the probe's code, the page and all the logs. I counted every walk and matched seven gate logs with join 16's. I ran no Unity.

1. **No climb was run on the merged code, and the page leaves that out.** The merge changes the climber's own two files. None of the gates in this round tries a climb. The author's climbs were run on a branch cut before the ice and core F joins. `Walker.cs`, `MoveAct.cs`, `MixClimberWorld.cs` and `FreeClimberMore.cs` differ between that branch and this one. My HANG-PORT-1 check also found three climbs that end 8 to 17 cm lower with the mend.
2. **The run without the rifle has no run before the mend.** The 13 hangs are from the run with the rifle only. So "0 hangs without the rifle" shows that he gets in, not that the mend did it.
3. **"No rifle" means not drawn.** That log says "the rifle handed to him, not out", and the patrol lines say "rifle out False". Its line at 20:01 still says "the rifle in his hands", which is the gate's old text and is wrong there.
4. **"Each over 8 s, freed only after the probe pressed D" is true for 12 of the 13.** The first walk's hang got the night gate's own side step after 2.5 s.
5. **The page's reason for the stamina is wrong.** It says walks 8 to 10 start at 100, 100 and 91 "only because the walk before ended there". The walks before them ended at 100, 92 and 78. He gets stamina back between the walks.

**Holds up**

- The two climber files on the play branch are the author's, byte for byte. The other changes are the probe and a count in the night gate. Check 7's rule is the same.
- 20 walks with the mend: 0 hangs, 0 stands, 20 arrived. Sprint 21 to 22 s, walk 30 s.
- Before the mend: 13 hangs in 9 of 10 walks, at the places the page names, and he still arrived 10 of 10. So the probe can go red.
- Night gate 7 ok. Check 7: 41.8 to 42.9 m on his own feet, stuck 0 times. It is the only check that differs from join 16, and it went from red to green.
- cw41 9 ok, first black 4, death to raid 78, rifle 20, sound 20, gaps 4, axe 22. The six gates that ran on join 16 too have the same checks, all green.
- No exception in any log I opened.
- The two lines I asked for on join 16 are on the page.

**Not proved:** any seed but 1; a second run; a window; a sprint in from the side, where STAND-1's jam is. The page says all of these. The band on the screen was not drawn in batch.

**For the Lead**

- Coder 6's full climb gate is on the list already. If it is run on `108674581` and not on the older branch, it closes point 1.

---

## Older check

### Check: ONE-WORLD-1, join 16: the core's F hold (CORE-F-1) on the play branch (Coder 3)

**PASS WITH NOTES. The merge is clean and the hold gate is green on it. The night gate is red once, at the known place at the hull's mouth. The page says so.**

Checked at `743659fa7` (merge `7cbfda8d7`), 28 December, park read to add 511. I compared the merge with both of its parents, recounted the eight logs, compared the hold log with the author's, and read `CrashWatchPatrol.cs` on both sides. I ran no Unity.

1. **The night gate is red: check 7, stuck once on the first walk into the hull.** He stops at (-21.2, -153.5). Joins 9 and 11 stopped at the same point, so this join did not bring it. He was in the hull after 25 s.
2. **The merge changes building and the sledge, and the round has no gate of its own for them.** The hold gate does ask both, but on things it puts there itself (FORCED). In that gate the building frame's keys are switched on by the gate; the game has them off in this world.
3. **Setting down a new bench is still not run,** here or by the author. Neither is digging the buried box out, or a frame he is still setting down. The author's page now says so. This page does not.
4. **One run, seed 1, in batch.** Nobody has held F by hand on this commit. The page says so.
5. **Coder 4's three new hold cases are still to run on this commit.** The page says so.

**Holds up**

- The merge changes the same 22 files as the CORE-F-1 branch. In 21 of them the changed lines are the same, `CrashWatchPatrol.cs` among them.
- The other is `CwProbe.cs`, a gate file. It keeps the play branch's gates beside the hold gate's switch. The switch stands 8 times, as on the author's branch, and no clash marks are left.
- `650f915cf` differs from the commit I passed (`b94de069a`) only in lines of the author's page. They answer my points on the bench, the box and the refused piece.
- The hold gate has the author's 106 checks, all ok. The words are the same; only measured numbers may differ.
- Case 4 had 3 burning pieces at the fire, so the false red the author warned of did not come.
- The play branch got no new use of F from the other joins since CORE-F-1 was cut, so nothing there is outside the rule for that reason.
- Checks marked ok: first black 4, death to raid 78, night 6 and one FAIL, rifle 20, sound 20, gaps 4, axe 22. All as the page says. 0 exceptions in the page's own count; I did not see the full logs.
- The line on the ice's stand-in creak is in.

**For the Lead**

- I found nothing in this join that must hold the play branch. The night red is the fault that HANG-PORT-1 `a5667cf8a` is for.
- By hand in your own gate, setting down a new bench is the one F case that no run covers.

---

## Older check

### Check: ONE-WORLD-1, join 15: thin ice (ICE-CRACK-1) on the play branch (Coder 3)

**PASS WITH NOTES. The merge brings the ice's code and nothing else, and every gate that was run is green. The notes are about what was not run.**

Checked at `3190dd97d` (merge `cf19e4511`), 28 December, park read to add 510. I compared the merge with both of its parents, recounted the eleven logs, and compared the ice and swim logs with the author's. I ran no Unity.

1. **The ice has had no window run and nobody has heard it.** The page says so. The creak is a stand-in made from a wood sound (my check of ICE-CRACK-1, point 4); this page does not repeat that.
2. **Turning back at the crack is still one try at one place on each seed,** in the very frame of the crack. The runs here repeat the author's tries; they add no new place.
3. **Two things of the ice's author are still not run:** saving and loading a hole, and the long walk gate's new last line. The page says so.
4. **Night gate green, stuck 0 times: one run.** The hang at the hull's mouth is not mended on this commit. HANG-PORT-1 comes later. The page says so.

**Holds up**

- The merge changes the same 11 game files as the ice branch. In 10 of them the changed lines are the same.
- The eleventh is `CwProbe.cs`, a gate file. The only differences there are the play branch's own words kept beside the ice switch. The switch stands 7 times, as on the ice branch, and no clash marks are left.
- Checks marked ok: ice 26 and 26, swim 91 and 42, first black 4, death to raid 78, night 7, rifle 20, sound 20, gaps 4, axe 22. No red line. All as the page says.
- Every ok line of the four ice and swim logs is the same, word for word and number for number, as in the author's logs. The files are not copies: the new ones also hold the play branch's start lines.
- 0 exceptions in the page's own count of the eleven logs. I did not see the full logs.
- The two lines I asked for on join 14 are in.

**Not proved:** the ice played by a person, its sounds, a hole after loading, and the ice in the same walk as the rest of the round.

**For the Lead**

- Nothing here holds the play branch. CORE-F-1 `650f915cf` can follow.

---

## Older check

### Check: ONE-WORLD-1, join 14, LOOK-THROUGH-1 on the play branch (Coder 3)

**PASS WITH NOTES. The merge is clean: the code that came in is the checked mend and nothing else. Two gates are red, both named on the page. The hang at the hull's mouth cost him about 9 seconds in this run.**

Checked at `fe0738cc4` (`survival/sleeper-1`; the merge is `f2772354a`), 28 December, park read to add 504. I compared the merged code with `5710ee96d`, and read the page part, the results of the eight logs, and the author's hop files from before and after the mend. I ran no Unity.

1. **The hang is on the play branch and it shows.** He stuck 3 times on the first walk into the hull, within 1.5 m of ground. The walk took 31 s, against 22 s in join 13 with no stick, over the same 42 m. The page gives the three places but not the time.
2. **The red hop line H3 is "the same as the author's own", but not the same as before the mend.** On seed 1 the author has 1 of 8 turns before it and 2 of 8 after it. The new one is turn 0: the camera stands with no roof over it for 0.00 s before, 2.37 s after, and 0.84 s in join 14.
   - Nothing was looked through at that turn before the mend either. So the mend may not be the cause. No run settles it.
   - On seeds 2, 4 and 5 the same line got better with the mend: 3, 3 and 3 turns before, 1, 0 and 0 after.
   - The page should give the number from before the mend beside it.
3. **No still of H3 by anyone.** "The camera stands in the open mouth" is the author's reading. The page says so.
4. **One run of each gate, seed 1, in batch, not a quiet round.** The page says so.

**Holds up**

- The merged game code is line for line the code change of `5710ee96d`: `FreeClimberMore.cs` and the editor probe. Nothing but reports changed after the merge.
- What the mend is for works on the merge: after a hop in the hull nothing is looked through, 0 of 8 turns. Before the mend it was 6 of 8 on seed 1.
- The ok lines match the page: 3, 4, 78, 6, 20, 20, 4 and 22. The count file has 0 exceptions for all eight logs.
- The merge gives no reason to blame it for the three sticks: it changes only `Behind()`, which the camera asks. The page is right not to claim either way from one run.
- The 150 m line is mended.

**For the Lead:** walks into the hull still stick on some runs with the play branch as it is. HANG-PORT-1 stays on hold as you ruled.

---

## Older check

### Check: ONE-WORLD-1, join 13, mend 9b on the play branch (Coder 3)

**PASS WITH NOTES. The merge is clean and the seven seed 1 gates are green in their logs. The fault at the hull's mouth is not mended; it did not show in this one run.**

Checked at `301394861` (`survival/sleeper-1`; the merge is `18c44119d`), 28 December, park read to add 502. I read the merge, the page part, and the results, ok counts and exception counts of the seven logs. I ran no Unity.

1. **The green check 7 proves nothing about the hang.** He stuck 0 times in one walk; in join 11 he stuck once. The page says this itself.
2. **The page still has the 150 m way out as an open question to the Lead.** The Lead has ruled since: it stays, and patrol and raid machines leave by one rule. The line should say so.
3. **One run of each gate, seed 1 only, in batch.** The page says it was not a quiet round. The one quiet load run is still owed.

**Holds up**

- `CrashWatchPatrol.cs` and `CwProbe.cs` are the same as in the checked mend (`9084a5095`). The band's files are the same as in join 12. Nothing but reports changed after the merge.
- The ok lines match the page: 4, 78, 7, 20, 20, 4 and 22, with no red line. The count file has 0 exceptions for all seven logs.
- The walk-off on the merge: 3 of 3 gone, the last 24 s after they turned away, each farther off than when it turned, none standing, kills counted 0.
- My four notes on mend 9b are on the page as weak points.

**Not proved:** a clear night or day, where he could see one walk away; the band on a screen; any seed but 1.

---

## Older check

### Check: ONE-WORLD-1, mend 9b (walked-off machines, 40 m and out of his picture), and joins 11 and 12 (Coder 3)

**Mend 9b: PASS WITH NOTES. On seed 1 no machine went nearer than 40 m or in his picture. The code has one more way out, at 150 m, that also counts in his picture.**
**Joins 11 and 12: PASS WITH NOTES. Both are clean. The night gate is red on the known sticking at the hull's mouth.**

Checked at `9084a5095` (`survival/sleeper-1-mend9b`) and `bdc570eb2` (`survival/sleeper-1`), 27 December, park read to add 497. I read the game code change, both page parts, the walk-off lines of the three `mend9b` runs, the result and band lines of the joins, and the raid's own rule `SwarmLeave.cs`. There are no pictures. I ran no Unity.

**Mend 9b**

1. **A machine 150 m off is taken out even if it is in his picture.** The page says so in the rule.
   - The Lead's words were "out of his picture AND at least 40 m away". The 150 m comes from the raid's rule, which does the same.
   - In fog he cannot see it. On a clear day he could see it vanish. No run shows this case.
2. **The rule stood the test in one kind of night only.** The fog in the run was 100 % from 30 m. So no run shows a machine he could really see walk away and stay.
3. **Two parts of the raid's rule are not copied.** The page names the first and not the second.
   - It asks one player only.
   - The raid's rule does not take out or steer a machine that is not simply walking, such as one that carries a stick. 9b asks nothing about that. By reading only, and I know of no case where it happens after midnight.
4. **Only the axe gate ran on it, on top of join 11.** The rest of the seed 1 round is owed on the merge. A trial merge with `bdc570eb2` clashes only in the page.
5. **Not run, as the page says:** rock in the way, marks dropped at a raid's start, the map's move near a sleeper.

**My point on `SeesAt` is closed for 9b.** The new rule reads no fog and no far plane, and nothing in the game calls `SeesAt` any more. The log I asked for is not needed.

**Holds up**

- The 40 m limit was tested. The machines were 28 to 32 m off with his camera turned away for the first 2 s, and none was taken.
- The picture limit was tested. His camera was on them for the next 22 s while they walked out past 40 m, and none was taken.
- They went 24.0 s after the walk-off, when the camera turned away, 69.3, 72.7 and 73.5 m off.
- None stood still, each was farther than at the start, and no kill was counted.
- With the mend off, all three are still in the world after 90 s and one stood for 45.7 s.
- The swarm's own role code leaves a machine alone once it is marked as leaving, so nothing else steers it.
- When the marks are dropped, the leaving state is taken back too.
- The red first try is kept, and its cause is right: they began 45 to 48 m off and out of his picture.

**Joins 11 and 12**

6. **The night gate is red on seed 1, check 7:** he stuck once at (-21.2, -153.5). This is the hull's mouth fault, which the Lead wants mended before first play. The other six checks are ok.
7. **The band is still not proved on a screen.** That look is the Lead's.
8. **Only the loader's gate ran on join 12.** The game code change since `487ea075c` is `CrashWatchSheet.cs` alone, and it is the same file I passed at `053e49364`. So I ask for no more runs for it.
9. **The good file's result line says "join10".** The words of the band line are the new ones, so the run is on join 12 as its count file says. Only the tag is old.

The band's lines are right in all four runs, and the one with the band off is red as wanted.

**Not proved:** 9b on a clear day; 9b in the other gates; any seed but 1; a quiet PC.

**For the Lead**

- 9b may go on the play branch, with the seed 1 round on the merge.
- Is the 150 m way out, also in his picture, right for the patrol as it is for the raid? If not, it is one condition to take out.

---

## Older check

### Check: ONE-WORLD-1, join 10: mend 9 and the red band on the play branch (Coder 3)

**PASS WITH NOTES. The join is clean and the page tells what the ten files say. The band is still unproved on a screen, and one cause named for the open note on mend 9 does not fit the drawing code.**

Checked at `487ea075c` (`survival/sleeper-1`), 27 December, park read to add 495. I read the page's two new sections, the ten `join10_*` files' result lines, the red death run round the moment of death, and the merge against both parents. There are no pictures. I ran no Unity.

1. **Open note on mend 9: "beyond the far plane" is not likely the cause, and there is a third one to test.** By reading, not run.
   - The picture is drawn with a far plane of at least 7,000 m: `CrashWatchRig.OnCam` sets it just before each camera draws (`farClipM: 7000`). The machines were 89 to 166 m off.
   - But `SnowRig.LateBody` and `SnowIntensity` set the far plane short again each frame, to the fog's end plus 5 m. Both also write the fog's distances. The clear air of the gate is written in another place (`CrashWatchRig.cs:1434`).
   - `SeesAt` reads the far plane and the fog when the patrol code runs, not when the picture is drawn. So it may read other values than the picture has.
   - This matters for mend 9b, because "out of his picture" rests on the same `SeesAt`. One log line with the fog share, the far plane and the fog mode at that moment would settle it.
2. **The band is not proved on a screen, and its gate is red on this commit.** The page says so first. The batch check at `053e49364` has my pass since then (`6147bca7d`). It is owed on the play branch.
3. **The thrown body: the log supports the cause.** The breaker's hit is 0.04 s before "keys: dead" in the red run. In the green rerun a hit came 0.33 s before the death, and he lay 0.31 m off. So the red comes only when the hit falls right on the death, and it can come again in any later round.
4. **The exception counts have no file.** "0 in all ten" is Coder 3's own count of the full Unity logs.

**Holds up**

- Against `fea139ab8` the join changes four code files, and they are the band branch's four. `CrashWatchSheet.cs` is the only game file. Nothing of mend 9 is touched.
- The counts on the page are right: 4, 6, 20, 20, 4 and 23 ok, 77 and 1 red, then 78 of 78. cw41 with today's file has 9 ok and 101 numbers. With the broken file it has 1 ok and 1 red.
- The red line of cw41 is the band's draw count only. The file itself is refused, and the log says why.
- All three lines on what the red death file can and cannot say are right. The restart after it is ready and nothing in it is red.
- The night walk was stuck 0 times.
- My notes 1, 3, 4 and 5 on mend 9 are on the page as I gave them.
- The page says two other Unity were working. So its times are not proof for the load.

**Not proved:** mend 9 on a truly clear day; the band on a screen; the thrown body's rest and the death camera; the hull-mouth hang, whose mend is not in; any seed but 1.

**For the Lead**

- The commit is fine as the base for check 7 and mend 9b.
- Known and still owed on this branch before first play: the hang mend, the general F rule, LOOK-THROUGH-1, and one quiet-PC load run.

---

## Older check

### Check: ONE-WORLD-1 mend 9, the patrol machines left after midnight (Coder 3)

**PASS WITH NOTES. On seed 1 the machines left after midnight are taken out, none while he sees it, and none counts as a kill. One can go very close behind his back; the page does not say how close.**

Checked at `fea139ab8` (`survival/sleeper-1-mend9`, on `6b1f8b485`), 27 December, park read to its last add. I read the page, all of the game and gate change, and the results in the eleven files. I ran no Unity.

1. **A machine can vanish 8 m from his camera.** In the gate he turns his camera away, and the machine that stood 9.4 m from him is gone in the same moment. The fog there hid 47 %.
   - The rule has no least distance and no wait. If he looks away and back, it is not there any more.
   - Raid machines that leave have another rule in the same game: out of his picture and at least 40 m from him (`SwarmLeave.cs`, `goneM`).
   - The page says "gone 0.0 s after he looks away" and leaves out the distance and the other rule.
   - It should be rare. In the night's fog the others went at 39.7 m and more, unseen. This one stood there only because the gate held the rule off.
2. **Clear air is worse than "not run".** The first try forced clear air, and its red line says 3 of 3 went while in the picture. The page blames the gate's "seen", which did not ask the fog. That does not say why the rule took them in clear air. Please name the cause, or put this on the page as open.
3. **The map moving is not on the page.** Within 90 m of a sleeper the swarm's map moves there (`PatrolTick`). By the code a marked machine is then off the map and goes if unseen, and one still there gets the sleeper's fire as its goal. Not run.
4. **The full round is not run on this commit.** Only cw19, the death gate and five restarts are. Coder 3 says the round with the red band on top is running.
5. **Case 1 on the old code had no machine standing.** All three had left the map and walked on. The standing one is from case 2. The page's "two of the three" is case 2 only.

**Holds up**

- Old code: 3 of 3 still in the world after 60 s. With the mend: none left, 3 taken out by the rule, kills 0.
- "One he can see stays": the rule read "seen" in 1,223 of 1,223 frames. The gate's own reading, which asks the picture and the fog by itself, agrees for 13 s. Staged, and the page says so.
- `SwarmRig.Remove` leaves no body and no scrap and adds no kill. `SwarmRig.cs` is not changed.
- Only patrol machines alive at the walk-off are marked, never raid machines. A place given to a new body loses its mark.
- It fits the decided rule that nothing attacks after midnight.
- The new switches are off outside the gates.
- The older midnight line in cw19 now also passes when machines were taken out, but only if the rule's own count explains every missing one.
- My note 6 is closed: old miss words no longer count. The axe gate's midnight race is closed by a forced clock, and the line says so.
- The fail-loud run is red as wanted: the error is there once, 2 FAILED, and the restart, the thaw and the raid after it pass.
- Five restart runs: 0 of 252 cells in all ten lines, 0.3 cm at most.
- My notes on the join are on the page and right.

**Not proved:** any seed but 1; a raid that begins while marked machines live; clear air. "0 exceptions" has no line in the files.

**For the Lead**

- It can go to the play branch when the running round is green: the seven seed 1 gates, and cw41 on a good and a broken file.
- Your call, before or after first play: is "out of his picture" enough at 8 m, or should the 40 m of the raid machines hold here too?

---

## Older check

### Check: ONE-WORLD-1, the join of SHEET-LOAD-1 and WATER-1 step A (Coder 3)

**PASS WITH NOTES. The join lost nothing from either side and all seven gates are green on seed 1. The loader's own gate, cw41, was not run on it, and the page does not say so.**

Checked at `6b1f8b485` (code `343d49fe9`, `survival/sleeper-1-join9`), 27 December, park read to add 487. I read the page's new sections, all nine files and every changed code file against its source. I ran no Unity.

1. **cw41 is missing.** It is the gate that shows the game uses the sheet's numbers. The nine files of the join hold no line at all from the loader, so nothing here shows that `numbers.csv` was read on this build.
   - The loader's code is the same as where cw41 passed, so I expect no fault.
   - Please run cw41 (today's file) with the ten walks of add 487, and put its absence on the page now.
2. **The first blacks on the page are not those in the files.** The page says "8.7 to 16.0 s by the game's own line".
   - That line gives 28.3 to 35.1 s for the first start in seven runs (four nights, rifle, sound, death), and 40.9 s in timed run 6. Only the gap run has a short first start, 11.1 s.
   - The other times, 11.5 to 16.0 s, are restarts or counted from a later moment ("16.0 real s more").
   - I find 8.7 s in no file.
3. **The sticks at the hull's mouth point a little more to the loader than "cleared" says.** I counted all first walks on seed 1 that Coder 3 and the loader's author name.
   - With the loader's code in the build: stuck in 10 of 12 walks (the join 4 of 4, the loader's own build 6 of 8).
   - Without it: 2 of 6.
   - These are few walks, on different builds, so this is a hint and not proof. The fault itself is the climb: Coder 6 has it on a build without the loader too.
   - The Lead's ten walks with the climb mend (add 487) are the right test for this.
4. **The night gate on the join still passes on a night with sticks.** Check 7 of the loader's author (`f8db1673c`) is not in it. It should come in with the next join.
5. **One seed.** The page says so. Seeds 2, 3, 7 and 13 have not been run with the loader at all; seed 3 has the timed death gate.

**Holds up**

- **The merge.** Of the 36 changed files, 34 are the same as in the loader's or the water's own branch. The other two are `CrashWatchPatrol.cs` and `CwProbe.cs`. In the first, the lines added are the loader's own. In the second, only the two joined lines differ, and both sides are in them.
- The gates: 4, 78, 6, 20, 20, 4 and 20 lines ok, no red line, no exception.
- The walks: 1, 2, 1 and 3 sticks, all at the known bank.
- Timed run 6 is named as not quiet, and the other Unity's times are in the file.
- The section on the machines that stand after midnight agrees with my reading. Its mend is not in this join.
- My notes 3 and 4 on `4ec04a121` are on the page.

**Not proved:** a quiet load run; the way home with the core; any seed but 1 for these gates.

**For the Lead**

- By add 487 the join may go on after this pass, with the ten walks as proof. I would add one cw41 run to them.
- My question about the red cw30 is answered by add 487.

---

## Older check

### Check: ONE-WORLD-1, the machine that walks off at midnight (Coder 3)

**CORRECTION of my check of `4ec04a121` below: I wrote that the red axe run shows no fault in the game. It does show one.** Turning away at midnight is the rule. Standing still afterwards is a real fault, and he can meet it.

27 December, park read to add 479. No new commit yet. I read the whole log of the red run (`x_19_1.log`, in Coder 3's own folder, not committed) and the code at `4ec04a121`. I ran no Unity.

1. **Note 1 is closed.** The log says "1 still alive lose him and walk off at 00:00", between the trace lines of 46 s and 51 s.
2. **Note 2 is answered, and the numbers fit to the metre.**
   - The swarm finds its way on a map of 128 m by 128 m round the place where he wakes, (8.2, -129.5). So the map ends at x = -55.8 and z = -193.5.
   - The target at midnight is (-190.7, -221.0), outside the map. The code then uses the nearest cell of the map (`SwarmRig.cs:201`). Here that is the corner cell.
   - The machine stood at (-54.9, -192.6). That is inside that corner cell. It reached the map's west side at 71 s and followed it to the corner.
   - So it stands at a corner here, about 63 m west and 63 m south of him, not straight south.
   - No run was made to test this alone, but I see no other reading that gives this place.
3. **It happens to every patrol machine that is on the map at midnight.** The target lies 150 m beyond the route's start, so it is always outside.
4. **A machine that is already off the map at midnight does something else.** It walks straight at its target (`SwarmRig.cs:466`). Route B starts 81 m from him, so this can happen. A mend that only looks at the map's edge would not see it. By reading, not run.
5. **The gate passes this today.** Its line "they lose him and walk off" asks only that they no longer chase and get farther away. It was green in this same run.

**For the Lead:** add 479 says they stand at the window's edge. That is right for those on the map. The mend's gate line should also cover one that is off the map at midnight.

---

## Older check

### Check: ONE-WORLD-1, the follow-up to mend 8 (Coder 3)

**PASS WITH NOTES.** The clock now fails loudly instead of silently, and the death gate is green on seeds 1, 2 and 3. The red axe run has a cause, and by the log and the code it is no fault in the game.

Checked at `4ec04a121` (game `fbfdc6919`, gates `a166ea69c`), 27 December, park read to add 477. I read the whole code change, the new part of the page, all twelve `follow8_*` files and the older `join8_*` files where they are named here. I ran no Unity.

1. **Why the machine turned away: midnight came.** The page says "I do not know why it turned".
   - `CrashWatchPatrol.cs:405` says that at `patrolLeaveHour` (24, midnight) the living machines lose him and walk off. It gives them a far target.
   - The file reads 22:51 at 143 s after waking, and the clock runs about 1.2 game minutes a second. So midnight is at about 200 s.
   - The trace starts about 8 to 10 s after that reading. So midnight falls at about 48 to 50 s of the trace.
   - Between 46 s and 51 s the swarm's target jumps from 22 m to 219 m from him. The machine turns in the same step.
   - In the green walk (`join8_cw19`) the same reading was 22:29 at 125 s. The machine was 12 m from him 55 s into the trace, before midnight.
   - The gate itself has the race: a slow earlier part leaves the walk too little time before midnight. No log line of the rule is in the file, so one run that prints it would close this.
2. **Why it then stood still at 89 m is not explained.** Its target was still about 139 m further on. If he can see that in play, it is a machine that stops on its way off. I did not trace it.
3. **The page leaves out the longest first blacks of these runs.** (weak point 5) It names 135.2 s, from the older seed 1 run. The new files read 246.7 s (night, seed 2), 158.2 s (rifle, seed 2), 156.0 s (night, seed 3) and 128.7 s (death, seed 3). Other Unity ran in all of them. The quiet run is still owed and is the proof that counts (add 470).
4. **The old-prints red line has no file.** (weak point 3) 37 of 252 cells, 5.5 cm at most. The page says it honestly, but nobody can look at it now. Please keep the file of any red run. The six readings in the committed files are 0 cells.
5. **The "lies where he fell" line is now loose on a loaded PC.** It allowed 1.04 m on seed 1's first death. He lay 0.50 m off there. It still catches the old bug, where he lay 25 m away.
6. **NOT STAGED has a small hole.** It reads the dig rig's words "the swing misses", which stay up for 1.8 s. A miss from just before could be read as this one. In this run it was not: the words came at 0.54 s, when the strike was due.
7. **The error path is not run,** as the page says. By reading it is right: one error line, then the world stops at once.

**Holds up**

- Counts from the files: death 78 ok on each seed, night 6 and 6, rifle 20 and 20, sound 20 and 20, gaps 4 and 4. Axe: 17 ok, 2 red, 1 not staged.
- The world stops at 2.20 to 2.27 s, and no death is counted.
- The gate now goes red if the clock is not read.
- When the clock is found, the own count can no longer be used: he counts as dying only while that clock runs.
- No "Exception" line in the twelve files.
- The strike in the dive: the cause I called likely is now logged in the game's own words.
- My notes 1, 2, 3 and 5 on the seed 1 gates are answered.

**Not proved:** the swallow of a strike in a dive on this code, the axe on a machine on this code, a quiet load.

**For the Lead:** nothing here stops the next join. The axe gate must get its machine to him before midnight, or it will go red again by chance.

---

## Older check

### Check: ONE-WORLD-1, the seed 1 gates on mend 7 plus mend 8 (Coder 3)

**PASS WITH NOTES. Five of the six gates are green. The red axe line shows no fault in the game, but this run does not prove the swallow either.**

Checked at `395e1f927` (its files are the same as `48d3e66d0`, which I passed) and the local commit `5ae51bca0`, 27 Dec, park read to add 471. I read the six gate files and the page, and the axe and death code. I also read the uncommitted answers in Coder 3's folder. I ran no Unity.

1. **The red axe line: the cause fits the code, but it is not logged.** A strike with nothing in reach only says "the swing misses" and is not counted (`Dig2Rig.cs:433`). In the green runs the strike came due at 0.56 to 0.57 s. Here the dive began 0.23 s after the swing, so he could still be in the air then. No line in the file shows the miss, so this stays the likely cause.
2. **NOT STAGED instead of red is right, with two conditions.**
   - The RESULT line must count it. As written, the run would end in a plain PASS with the swallow unproved.
   - It must ask for the miss itself, for example the game's own words "the swing misses". Without that, a strike that never comes due because of a real bug would also read NOT STAGED.
3. **The page says four green runs of the dive line. I find three**, `mend7_cw19` on seeds 1, 2 and 3. Name the fourth or write three.
4. **The mend for the fallback is right by reading.** With no clock it writes one error and stops the world at once. The gate now asks for "the clock was read". The error path itself is not run. This is not committed, so it is not passed yet: I need the commit and its death gate run.
5. **These are single runs on seed 1.** Seeds 2 and 3 of the night, rifle, sound and gaps gates have not run on this code.
6. **The blacks were long here too:** 135.2 s at the first start of the night run, and 59.9 and 64.6 s at the two restarts of the first black gate. The quiet run is still owed (add 470).

## Holds up

- Counts from the files: first black 4 of 4, night 6 of 6, rifle 20 of 20, sound 20 of 20, gaps 4 of 4, axe 19 of 20.
- The control in the red run: standing, one strike came due and the wood rule counted it. Knocked down, one strike came due and was swallowed.
- My mend 8 notes 3 and 4 are answered on the page.

## Not checked

The two "Exception" lines of the night run: they are not in the shared file, so I have only Coder 3's word that they are Unity's.

---

## Older check

### Check: ONE-WORLD-1, the merge of mend 7 and mend 8 (Coder 3)

**PASS WITH NOTES. Mend 8 may merge into `survival/sleeper-1`. The bug is real, and the mend stops it in all six forced deaths.**

Checked at `48d3e66d0` (mend `992426945`, gate `882317b0d`) and `32ccca2fe`, 27 Dec, park read to add 469: the whole code change, `ColdBody.cs`, the three gate files, the five timed load files. I ran no Unity.

1. **The fallback is not early on long frames.** If the field `dieT` is ever renamed, the stop uses its own count plus 0.25 s. The page's own number for how late that count can begin is 0.67 s. The limit on long frames comes on only after that late start. So the stop could then come at up to about 2.6 to 2.7 s, after the old wake-up at 2.5. "Stop early rather than late" is not true there. Today the field is read, so this is no fault now.
2. **The gate would not notice a rename.** It prints "the clock was read: True" but does not ask for it. Make that a condition. Then reflection is safe enough by my reading, because a rename turns the gate red.
3. **The forced long frames begin 1.2 game s after the death.** A long frame in the first moment of the fall, before the limit is on, was not forced. By the code it is harmless: at most about 0.67 s can pass there, far from 2.2.
4. **The page mixes two clocks for the black.** Run 4, restart 1: the page says 146.2 s, the game's own line says 124.6 s. Run 1, restart 1: 34.0 against 28.6 s. The page counts to the moment the line was printed. Say which one is meant.
5. **Still open, as the page says:** the 619.9 s load, the 0.94 m, a quiet load run, and the night, rifle, sound and gaps gates after mend 7. The mend 8 gate is the death gate only.

**Holds up:**
- **The bug:** runs 3 and 4 stopped at 2.56 s; he lay 25.77 and 25.94 m away, pack 4 things to 1, one death counted.
- **The mend:** six deaths on seeds 1, 2 and 3 stopped at 2.20 to 2.23 s, no death counted, pack unchanged, he lies 0.07 to 0.28 m from the fall. The longest frame counted 0.100 s, and the engine's limit is back at 0.333. 78 ok and no FAIL in each file.
- **The engine-wide limit:** nothing else in the project's code sets it. It is put back at the stop, at a restart (Alt+R in the fall goes the same way) and when the object is destroyed.
- **The merge:** the join has the same game files as the mend 7 commit I passed. Only the page and log files came after it.
- Load runs: 78, 78, 75, 72 and 78 ok; 0, 0, 3, 6 and 0 red. Load times as in the table. The land takes most of each load. In run 4 the black lifted after the gate had stopped waiting, so three reds are the gate's.
- HANG-PORT-1 (`0c04e061f`) merges onto mend 8 without a clash. WATER-1 clashes in one gate file, `CwProbe.cs`.

**Not proved:** "0 exceptions" (the committed files hold chosen lines only); the real cursor lock in a window.

**For the Lead:** reflection or one read-only property in `ColdBody` is your call. With note 2 done, either is safe.

---

## Older check

### Check: ONE-WORLD-1, the follow-up mend 7, survival/sleeper-1-mend7 at 67556663d (Coder 3)

**PASS WITH NOTES. It may merge into `survival/sleeper-1`.** Both mends do what they say in code and in the gates. The real cursor lock is still not proved, and the 619.9 s load is still not explained.

Checked at `67556663d`, 27 Dec, park read to add 454: both mends, the gate code, all eight new log files, the page's three new sections, and the 24 older `rerun_*` files where the page quotes them. I ran no Unity.

1. **OPEN: the no-click lock is not proved.** The gate forces "the game has focus" and forces "locked". So 48.0 degrees shows only that the view turns when the lock is granted. The page says this. Every lift in the three logs ends with the cursor reading None. The Office has to prove it in a real window.
2. **OPEN: the 619.9 s load.** The page says so itself. One timed run did not show it.
3. **The timed run's file has no clock times.** The page says every log line has a timestamp, but `mend7_load_seed3_run1_loaded_pc.txt` has none, and no TERRAIN or BIOME line. So "one silent step of 32.6 to 47.1 s" and "the scene load is the land being made" cannot be checked from the branch. Please commit the timed lines for this run and the next ones.
4. **The page's lead on the 0.94 m line is wrong.** It says W was held 2.40 m into that fall "against 0.8 to 1.4 m elsewhere". Five other second deaths are outside that range: 2.85 (seed 1 run 4), 3.83, 0.14 and 3.73 (seed 2 runs 2, 3, 4), 4.36 (seed 3 run 3); seed 3 run 1 has 1.69. All of these passed the 0.5 m line. So the long walk before the fall does not explain 0.94 m. The rest of that note is right: the most in the other deaths read in time is 0.44 m.
5. **The seed 1 first-black file is from another version of the gate.** Its line reads "begun within 60.93 s of the key". The committed gate, and seeds 2 and 3, print "the frames of the key took". Its result agrees with the others. Say so on the page, or run seed 1 again.
6. **Long blacks in the first-black gate are not on the page.** On seeds 1 and 2 the first black passed 90 s before the restart took over. On seed 1 the second restart took 39.1 s to load and 64.7 s more black, past its 45 s mark. All lifted as ready. The page names only the 143.8 s of the timed run.
7. **The dive proof covers him lying, not the dive itself.** In all three seeds the strike came due while he was Prone. The code swallows it in every state but standing, so I expect the same in the air; no run shows it. The gate's own comment says the strike comes 1.05 s after the swing; the logs say 0.56 to 0.57 s.
8. **"0 exceptions" cannot be checked from the files.** They hold only the gate's and the crash world's own lines.
9. **The death gate's "2 s" now accepts the last reading, however early.** After one very long frame it could pass on a reading well under 2 s. In the timed run both readings were at 2.0 s, from 89 and 95 readings, so nothing is hidden there.

**Holds up:**
- Game code changed in two files only: `CrashWatchPatrol.cs` (one line) and `CrashWatchRestart.cs`. `ProbeFocus` is off by default, and only the gate sets it.
- First black, seeds 1 to 3: 4 checks each, all pass. One restart takes over, one scene load, one lift, as ready.
- Axe gate, seeds 1 to 3: 20 checks each, all pass. Standing, the strike lands once. Lying and knocked down, it is swallowed once. The strike on a machine still lands.
- Timed run: 78 checks pass, two lines say NOT CHECKED (empty hands; another gate covers it).
- My notes 2, 5 and 6 on `321f8f238` are answered rightly: 57 of 78, 50 blacks, exceptions counted in the full logs. Note 4 too: both axe walks match their files.

**Not proved / not run on this commit:** night, rifle, sound and gaps gates (the page does not say this; the delivery message does); four more timed runs and two under load.

---

## Older check

### Check: ONE-WORLD-1, the five reruns on the mends, survival/sleeper-1-read at 321f8f238 (Coder 3)

**PASS WITH NOTES. The ONE push may go.** The five gates ordered in add 402 are all rerun, and no log shows a game fault that is proved. The 619.9 s load stays open, and the Lead wants it proved before the director plays (add 449).

Checked at `321f8f238`, 26 Dec, park read to add 449: the code since `b9b50e217`, the page's two new sections, all 24 `rerun_*` files and the restart gate's own code. I ran no Unity.

1. **OPEN: the 619.9 s load (seed 3 run 4) could still be the game's fault.** The file gives no clock times inside the load. The same run was slow all through: 77.5 s for the first scene, 77.2 s for the first restart. That fits a loaded PC and does not prove it.
2. **In that run the second fresh start was not checked at all.** The gate gave up before the scene came in. 78 checks pass in every green run, 57 in this one. The page says the wait ran out, but not that the checks after it are missing.
3. **One of that run's two red lines is not explained on the page.** It came BEFORE the restart: "he lies 0.94 m from where he fell". The gate allows 0.5 m. The other 28 deaths that the gate read in time give 0.00 to 0.44 m. A long frame may explain it; nobody has shown that.
4. **The axe walk on the page is not the walk in the file.** The page says 50 m at 20 s, 25 m at 40 s and 7 m at 50 s. `rerun_cw19_seed3.txt` says 53.6, 32.0 and 19.8 m, and 5.3 m at 60 s. The page's numbers must come from another run, whose file I did not find on the branch. The conclusion holds in both: the old 60 s wait was too short.
5. **The page counts 61 blacks; the files hold 50.** That is 15 first and 29 restart blacks in the thaw-raid runs, and 6 first blacks in the night and sound runs. The four over 90 s and the range 9.0 to 57.2 s are right.
6. **The files are cut to the gate's and the crash world's own lines.** So they cannot show whether an exception was thrown. The page makes no claim about exceptions for this round.

**Holds up:**
- Since `b9b50e217` only `CwProbe.cs` in the Editor folder changed, besides the page and the result files. No game code differs.
- `survival/sleeper-1` is still `3c907c0f7`, and the push is a plain step forward from it.
- Thaw, raid, death, restart: 13 of 15 pass. The other 29 restarts took 13.2 to 77.2 s.
- Seed 1 run 2 is the gate's timing. The restart began 3.9 s after the line, and the new scene was in before the gate read "2 s after the fall". So its four red lines read the new world. All its later checks pass.
- Axe seed 3, cw22 and sound pass. cw16+17 ends with exit 0.
- Night: seeds 1, 2, 3 and 13 pass. Seed 7 has the one red line the page quotes, the accepted case at the hull wall.
- My six notes on `b9b50e217` are on the page and are told correctly.

**Not proved:** the cause of the 619.9 s load; the real cursor lock, mend 4 with far wood and mend 5 in a dive (Office's window). Notes 1 and 4 of the last check come in their own commit after this push.

---

## Older check

### Check: ONE-WORLD-1, the six mends, survival/sleeper-1-read at b9b50e217 (Coder 3)

**PASS WITH NOTES.** All six mends are in the code and do what the page says; one case of the cursor mend is missed. I found nothing in them that should stop the push. The Lead's own condition still stands: five gates to rerun on this commit first (add 402).

Checked at `b9b50e217`, 26 Dec, park read to add 402: the page's last section, the code since `3c907c0f7`, the gates' own code for the new lines, and the `mends_*` and `final_*` result files. I ran no Unity. Note 1 comes from reading the code, not from a run.

1. **BUG, small: after Alt+R in the FIRST start's black, the mouse does not turn the view until he clicks.**
   - `CrashWatchRestart.cs` reads "was it locked" only when the keys go dead, and not while the first black is up (`if (dead && !firstUp)`).
   - In the first black the keys are already dead, and they stay dead when the restart takes over. So it is never read and stays "no".
   - The lift then counts as a restart, not as the first start, so the lock is not asked for.
   - One left click cures it.
2. **Alt+R in the first start's black is not run by any gate.** Mend 1 has two halves. The gate presses the key in the restart's black only. No result file on the branch holds the line "a restart took the black over". The page does not list this as unproved.
3. **The lock after Alt+R while he plays with a locked mouse is not run either.** The gate runs a death with "locked", and Alt+R with the cursor free. The code for it reads right.
4. **A strike on WOOD that comes due in a dive still lands.** Mend 5 swallows it only when a machine is in the arc. `LoopGun.cs:861` swallows every strike, so "as the gun's script does" is true for machines only. The Lead's rule in add 380 says a strike while diving does nothing. New swings are already stopped in a dive (`LoopCraft.cs:192`); this is only the swing already under way.
5. **The axe gate on seed 3 is red, as the page says.** The machine never came near, so the two red lines say nothing for or against mends 4 and 5. It is also the first axe run on seed 3 in these files: the round on `3c907c0f7` has seed 1 only. So nobody can say yet if it is old or new.
6. **Long first blacks are more common than the page says.** It names one, 95.1 s. In the `mends_*` files five of the 15 first blacks that are logged stayed over 90 s: 95.4, 95.5, 106.1, 109.7 and 111.8 s. All lifted ready. In three of them the scene took 44 to 71 s to load; for 111.8 s it took 31 s, and for 109.7 s the file does not say. The cause is not known; other runs on the same seeds took 25 to 34 s.

**Holds up:**
- Restart gate: seeds 1, 2, 3 pass. Alt+R again in the restart's black gives one start-over and two scene loads each time.
- Alt+R is left alone while the scene is being taken out or loaded, so two loads cannot run at once.
- No hull spot: seeds 1 and 2 pass. Both blacks lift ready, the rifle is in his hands, he walks 5.1 m. The flag is cleared at each new lay.
- Seed 2's gaps: 236 cells closed, 0 left (was 235 and 1). Seeds 1, 3, 7 and 13 also 0 left, and he is never held.
- Rifle gate: seeds 1, 2, 3 pass.
- Mend 4's hook is set only while the rifle's script is off, and that script sets its own when it comes on.
- The first red runs were kept, and the reasons given fit the files.
- The full round's count is right: 37 runs, 2 red.

**Not proved, and the page says so:** the real cursor lock; mend 4 with far wood; mend 5 in a dive. These need the Office's window.

**Not rerun on this commit:** night (cw34), cw22, sound (cw39), cw16+17, thaw-raid with the restart.

**For the Lead:** shall notes 1 and 4 go in before the push, or after the first play? Note 1 costs him one click, and only if he presses Alt+R before the first picture.

---

## Older check

### Check: ONE-WORLD-1, survival/sleeper-1 at 3c907c0f7 (Coder 3)

**PASS WITH NOTES.** My six findings on `3427b01ba` are answered, one of them (the false take prompt) still without proof. The code has one new bug with the axe and one risk in the new black. I saw neither stop seeds 1, 2 and 3.

Checked at `3c907c0f7`, 26 Dec, park read to add 323: the page's last section, the code since `3427b01ba`, the result files for cw36 and cw38 on seeds 1 to 3, cw19 seed 1 and cw44 seed 7, and four stills. I ran no Unity. Notes 1 to 4 come from reading the code, not from a run.

1. **BUG: the axe can still refuse to swing at a machine.** The case is a machine in the axe's arc, with the crosshair on a tree or log out of reach.
   - `Dig2Rig.cs:406` stops the swing unless `AxeOtherTarget` says there is another target.
   - Only `LoopGun.cs:839` sets that, and `LoopGun.cs:247` clears it when the rifle's script goes off. With the axe in hand that script is off.
   - The new `AxeHook` (`CrashWatchPatrol.cs:217`) sets the hit and the target, not this one.
   - Axe round 4 mended this same fault for the rifle's script. In the crash world the mend does nothing.
   - The proof run had one machine and the camera turned to it, so it could not show this.
2. **RISK: the black can now stay for good.** It lifts only when the hull night is laid. If no spot in the hull has room for the fire, `CrashWatchRig.cs:1069` lays nothing and stops. The world is then never ready. Before, the black lifted after its limit. `CrashWatchPatrol.cs:194` still has the old answer to that case: the rifle in his hands. The hull night was laid on every seed I have logs for here (1, 2, 3, 7).
3. **"Alt+R stays live" is not true in the black after a restart.** `Go()` returns at once while a restart is running (`CrashWatchRestart.cs`, `if (driver) return true`). So Alt+R does nothing in the case the page names. In the first start's black it does start a restart, but the first start's own wait keeps running beside it. No gate presses Alt+R in a black.
4. **A strike that comes due while he dives or is knocked down now lands.** The rifle's script swallows it (`LoopGun.cs:861`). The new hook does not ask.
5. **What the two FORCED places leave open.** Not proved: the left mouse starting the swing at a machine, and the player's own aim. The reach, cone and damage are read from the gun's own fields, and the hit is the game's own. It is one machine, one swing, seed 1.
6. **The rifle gate lost a limit, and one long black is not on the page.** The 60 s limit on the first black is gone from cw38. Seed 3's first black then stayed 95.1 s and passed. The world's scene took 59.3 s of it to load. The log says "not ready after 90 s" once, as built.
7. **The page does not say on which code the axe run was made.** It lists only cw36 and cw38 as runs on this code. The axe files changed in the merge after the hook was written.

**The Lead's three points:**
- **The FORCED places:** note 5. The bug in note 1 sits just outside what they show.
- **Seed 2's "not ready" lift: explained and mended.** On `3427b01ba` the PC was so slow that only 0.4 s of game time had passed when the 45 s limit ran out. The hull night was laid by the next reading. Now the black waits. Seed 2's restart was ready after 15.8 s. That run was on a quieter PC. On seed 3 the new wait did its work: ready at 95.1 s, past the 90 s limit.
- **The six files overwrote nothing.** Coder 3 had no change of their own in any of them, before round 3 or after it. All are the same as Coder 5's `0f1b95144`.

**Holds up:**
- cw36 and cw38 pass on seeds 1, 2 and 3. Every black lifted ready.
- W and R were down before the fall: 0.91 to 1.32 m walked, then 0 frames read down, pack unchanged.
- R, F5 and F9 pass only with Alt.
- The hull camera merge is out. Its file is the same as before `809d9662a`.
- Seed 7: he pushes into `HULL_Nose`, 0.11 m ahead. The still shows the dark panel in front of him.

**Later, 26 Dec:** the false take prompt is proved by the Office's seed 2 stills on `3427b01ba`; the prompt code is the same here (`reports/qa/office-retest-5/CHECK.md`).

**Not proved:** cw34, cw22, cw39 and cw16+17, thaw-raid, and cw44 on seeds 1, 2, 3 and 13, on this commit. The missing F prompt at the rifle (add 323) is not mended here.

**For the Lead:** a new commit is coming for the F prompt. Shall note 1 go into the same one?

---

## Older check

### Check: ONE-WORLD-1, survival/sleeper-1 at 3427b01ba (Coder 3)

**SEND BACK.** The four blockers are mended, three of them with proof. But the page leaves out a restart that began in an unfinished world, and the merge brings in two known faults.

Checked at `3427b01ba`, 26 Dec, park read to add 318: the page's last section, the code changes, the six result files, the three beam stills beside the old ones. I ran no Unity. The full gate round is still running, so I judge only what is pushed.

1. **Seed 2: after his death the black lifted on an unfinished world, and the page does not say so.** `final_cw38_seed2.txt`:
   - The restart's black gave up after its longest wait, "NOT ready": hull night not laid, hull fire 0.00 kW, felt -1.8.
   - 7 gun parts were drawn on him, though he has no rifle.
   - The fires were in at the next reading, the rifle 1.4 s later.
   - The page tells only of the first start, where "every part read ready". Its rule "failed on time only" does not cover this one.
   - The wait was already raised from 20 to 45 s, and it was not enough.
2. **The hull camera went in with a fault.** `809d9662a` merges `6cdc88a51`, which passed on the old hull. On this hull it puts a wall over 31% of the picture where he feeds the hull fire. See `reports/qa/hull-cam-1/CHECK.md`.
3. **The axe went in without its last mend.** `27bf719d1` is round 3. It slides him back up to 0.7 m with no look for an edge or a fire behind him. Round 4 (`f72687bc9`) looks, and I passed it on 26 December. The page says no pass is known.
4. **A key held before he falls is not tested.** The gate presses all keys after the death begins. The code has its own step for keys already held (W down while he runs and dies). No log shows that step working. This is the common case in play.
5. **R alone stays live while he is dead.** The order was Alt+R. The filter lets R, F5 and F9 through without Alt. `LoopGun.cs:435` reloads on R without Alt. I did not test whether it does so while he lies there.
6. **The false take prompt has no log or still.** The one-line change in `WorldHud.cs` does what the order says. Nobody has shown it in a run.

**Holds up:**
- cw36 passes on seeds 1, 2 and 3. After a death and after Alt+R he stood 0.00 m and 0.00 degrees off, his pack was unchanged, and the game read a key down in 0 frames.
- The switch is at the input itself and covers the pack and gun keys. `WoodFireRig.KeysOff` is gone.
- The beam: seeds 1 and 3 now stand as tall teal columns. Seed 2 shows a teal stub at the top edge, as the page says. The Lead accepted it in add 318.
- My older notes 4, 5, 6 and 8 are answered. The page now says seed 7 got worse.

**Not proved (the page says so):** the mouse turn in a window; cw38 on seeds 2 and 3; cw44 and cw34 on seeds 2, 3, 7 and 13. cw44 seed 1 is called PASS, but its file is not in this push.

**The Lead's three points, looked at again:**
- **The unsafe key code stays inside its memory.** I compared it with the input package the game uses (1.20.1). Every loop stops at the event's own size, and the key and mouse places match the package. Its weak points are notes 4 and 5. For note 5 I read further: neither `Update` nor `StartReload` in `LoopGun.cs` asks if he is dead.
- **The rifle gate's failures are two different things.** Seed 3 is time only: the world was ready, and the gate's own 60 s limit was too short. Seed 2 shows the game's own fault. Both blacks lift when their time is up (90 s first start, 45 s restart), ready or not. An older log shows it on seed 1 too (`sound_cw39_seed1_failed_run_8fps.txt`: hull fire 0.00 kW after 96.3 s). A quiet PC hides this fault and does not mend it.
- **Seed 7 has no new run.** The gap and night files in this push are the old ones: 14 sticks, 1 help, FAILED. The page calls it worse and gives no cause.

**For the Lead:** which camera form goes into the build. The question is in the hull camera check.

---

### Older check

### Check: ONE-WORLD-1, survival/sleeper-1 at fbb1c412a (Coder 3)

**SEND BACK.** Most of the table "Runs on this build" was run before the last change to the gap rule, and on seed 7 the gate's own walk is stopped at the tightest place of the way in.

Checked at `fbb1c412a`, 26 Dec, park read to add 298: the page's last section, the code changes, all result files, Coder 3's local logs, 12 of the new stills. No Unity run. Add 298 already blocks on three things (keys after a death, the beam at night, the false kindling prompt). I repeat them only where I have a new fact.

1. **The runs table mixes two versions of the gap rule, and the page does not say so.**
   - The pushed rule fills pockets only at the life's last reading. `CrashWatchRig.cs` was last saved at 02:24.
   - These runs ended before 02:24 and show the old rule (pockets read at every reading): cw44 on seeds 1, 2, 3, 13; cw34 on seeds 1, 2, 3, 13; cw22; three of the four cw39 runs; the branch-carried cw44 with the new nose.
   - These ran on the pushed rule: cw44 seed 7, cw34 seed 7, cw38 on seeds 1, 2, 3, cw31+cw36, cw29+cw36, one cw39.
2. **The two rules lay different snow, so the old passes do not carry over.**
   - Seed 3: 19 cells in the cw44 log, 25 in the cw38 log.
   - Seed 2: 236 cells against 235, and the cw38 log ends with "1 gap cells left" where cw44 had 0.
   - Seeds 2 and 3 have no gap gate and no night run on the pushed rule. Seed 13 has no run at all on it.
   - "Seed 2: cw44 PASS" is therefore not proved for this push.
3. **Seed 7: W does not take him through the tightest place, and the page leaves it out.**
   - `gaps_cw44_seed7.txt`: set down 2.0 m before (45.7, -133.0), "W for 6 s took him 0.2 m (... he did not move)". Only one side could be tried.
   - The gate still passes, because "held" means only that S cannot free him. The line "his real body walks (a way: True)" is a search on a grid, not a walk.
   - It is on the same line where the night bot sticks 14 times. The page gives only "5 walks with W, held 0".
4. **Seed 7 became worse with this push's change to the way in.** On `55bfdd8e6`: 2 sticks, 0 helps, PASS, 8 cells left open. Now: 14 sticks (16 in the run before), 1 help, FAILED, 9 cells left open. The page says "not better than before". The logs say worse. They do not prove that the ninth cell is the cause.
5. **The seed 3 beam claim does not match its still.** The page says "Seeds 1 and 3 read as teal at once". In `rifle_seed3_0a_the_beam_from_the_wake_spot.png` only a small pale tip shows, inside the orange smoke, much like seed 2. Seed 1 is clear teal.
6. **The key lock covers less than the order.** Add 286 asked for one switch, live only for Alt+R, F5 and F9.
   - `KeysOff` is read in one place only, `WoodFireRig.cs` Keys().
   - Walking is locked only in the first start (`RunFirst`). The restart (`Run`) has no such lock. Add 298 has this.
   - The pack, throw, match and number keys (`LoopInventory.cs:91-109`) and the gun keys (`LoopGun.cs:412-435`) do not ask the switch either. I did not test whether they do harm.
   - The comment on `BlackUp` says "no move, no look" for restarts too. That is not what the code does.
7. **The cause given for the failed restart run is not in the log.** The page says the machines moved the body 1.15 m. The log gives the distance and 40 machines alive before the death, no cause. That run was on the old rule; the passing one is on the pushed rule. One pass does not show the fault is gone.
8. **The page contradicts itself on the word RIFLE.** Weak point 5 says no still shows it beside the beam. `rifle_seed1_9_mouth_a_day.png` does show it, on the right and clear of the beam. No F shows there.

**Holds up:**
- `HullPlugCells` is filled before Art's hook is called. My fault on ART-DRIFT-3 is mended in code.
- "Cells with a collider and no picture: 0" stands in all cw44 and cw38 logs. The count is made by the same code that draws the struts.
- cw38 check 0: he moved 0.00 m on seeds 1, 2, 3. W was down only the last 1.6 to 2.4 s of the black, as the page half says.
- The seed 2 cause (nose first) is now on the page. My notes 3, 4, 6, 7, 8 and 9 are answered.
- The page's result words and stuck counts match the logs. No film is in the commit.
- cw39 on a fixed step changes the test only. It was the Lead's ruling.

**Not proved (the page says so):** the black start scene in a window; the office's cw43, old nose against new.

**Not checked:** the struts by eye on every seed; the soot bands beyond one still; the `reports/hud1/legs_before` files, which the page does not mention.

**For the Lead:**
- After the three blocking mends, cw44 and cw34 are owed on all five seeds on the final code, in one round.
- Hull camera `6cdc88a51` and axe `13658d52a` are still out, as add 298 orders.

---

### Older check

### Check: ONE-WORLD-1, survival/sleeper-1 at 55bfdd8e6 (Coder 3)

**SEND BACK.** The page is open about most faults and its runs table matches the logs, but two of five seeds fail the gap gate, two ordered proofs are missing, and the hull camera and the axe taken in are older than the ones already checked.

Checked at `55bfdd8e6`, 25 Dec, park read to add 260: the page's last section, the code changes, the result files, Coder 3's local logs, 10 of the new stills. No Unity run.

1. **The hull camera and the axe are not the newest checked ones, and the page does not say so.**
   - Hull camera: `a880f94e0` is in. Round 2, `6cdc88a51` (the rule under any roof), was pushed at 22:52 and is not in.
   - Axe: `18079f1c6` is in. Round 3, `13658d52a` (no swing out of reach, feet slide back), was pushed at 22:47 and is not in.
   - The page was pushed at 23:49. Runs on this build do not cover those two changes.
2. **The cause of the seed 2 move is in the logs.** The page says "I did not find out why" (weak point 1).
   - `PickHullSpot` (CrashWatchRig.cs:918 and :988) tries the nose first, and takes another hull part only if the nose gives no good spot.
   - Old nose, seed 2: fire in `HULL_Mid`. The log's list of level floors has no nose entry at all (`old_44_2.log:1503`).
   - New nose, seed 2: the nose now gives a spot, so it wins (`g_44_2.log:1501`).
   - The new spot is less level: 43 cm against 33 cm. The fire lies 62 cm below his feet, before 35 cm.
3. **Three other effects of the seed 2 move are not on the page.**
   - From where he wakes to his hull place: 18.3 m before, 41.3 m now.
   - Snow cells laid by the gap rule: 50 before, 206 now.
   - Snow banks outside: 12 before, 36 now.
4. **The cw43 proof is missing, and the page does not name it.** Add 251 ordered it. Art's page asks for the office's cw43 on seed 1, the same way, old nose against new (ART-NOSE-2.md:57). The cw44 walks cannot replace it: they were held 0 times with the old nose too. The page is also silent on the same order's "no 89 degree limit".
5. **cw44 is red on seeds 2 and 7.** The page says so. Seed 7: 8.3 m2 behind a gap under 1.0 m, and that ground is his hull place. Seed 2: 1.8 m2 round (40.4, -113.9). Add 260 already orders both mended.
6. **The mend for seed 7 guards one way only.** `LayPlugs` tests the way from the pile to his hull place. It does not test the way from where he wakes to his hull place. cw34 walked that way on five seeds and passed, so no fault is shown; other seeds are open.
7. **The pulse numbers do not come from the file the table names.** The page says 746 frames, 414 under half. `sound_cw39_seed1.txt` says 1162 and 836. The 746 is an earlier run (`z_39a.log`). The result is the same: never louder than the world factor.
8. **cw30 stopped on an exception in the gate each time.** All five logs end the same way: the gate used a camera already destroyed (`CwProbeWalk.cs:165`, `Aim30`). The page gives only the cursor as the reason. It is test code, but the page should name it.
9. **The old-nose run on seed 3 also failed one check** (`old_44_3.log`), and the page does not say so. It is used as the "before" in the table.

**Holds up:** all other results in the runs table match their logs, and none of those logs has an exception line. The old and new places in the table match the files. First picture on the real path: hands empty, about 22 kW beside him. cw34 stuck counts are right (seed 7: 64 before, 2 after). Both words over the black now set their depth in every pass. The mp4 is out of the tree but stays in the history (add 260 settles it).

**Not proved (the page says so):** cw30, the full-white words, "No cameras rendering", Q let go. The two 20:00 plate stills are nearly black; seed 1 shows no white plate in either.

**Not checked:** SNOW-PLATE-1's last page commit `4ba53a4e1`; the gaps by my own walk; the beam, keys in the black and in-hull cells, which add 260 already rules on.

**For the Lead:**
- Should Coder 3 take in `6cdc88a51` and `13658d52a` before the next run round? Otherwise the gates run twice.
- Seed 2: is the nose to win even when its floor is worse than the middle's? That is what the rule does today.

---

### Older check

### Check: ONE-WORLD-1, the drift, the rifle look, the pulse and the test keys (Coder 3)

**PASS WITH NOTES.** The ordered items of adds 239, 240 and 242 are in the build. The page owns its two failed gates. One sound claim has no proof, and one restart took far longer than the page says.

Checked at `498873ce1` (`survival/sleeper-1`), 25 Dec, park read to add 243. Read: the page's last section, the code changes, the result files, Coder 3's local logs, all ten changed stills. No Unity run.

1. **The pulse over the ringing is mended in code, but cw39 does not prove it.** The page gives "the world is silent 1 s and 7.8 s after the blast" as the proof. The gate reads the world number itself (`RaidSound.World`, `CwProbeSound.cs`), not the pulse's own volume. The same line passed on `4596b995b`, when the pulse still played full over the ringing. The check must read the pulse source's volume.
2. **One restart took 57.7 s to load, and the page does not say so.** It is in `sound_cw39_seed1.txt`, the same run that failed the timing check. The page speaks of a frozen 10 to 15 s. Another run this evening took 19.9 s (local log `p_39`). The slow load fits "frame timing under load" as the cause of the failure, but it does not prove it.
3. **A code comment names a cause that the page has already ruled out.** `CrashWatchRig.cs:699` says loose wood stays a wall because leaving it out led him into the nose pinch, stuck 13 times. The committed run has loose wood as a wall and is also stuck 13 times at the same place. The Lead's new rule (add 243: loose wood is not a wall) must not be held back by this comment.
4. **The cw34 result is from the build one change earlier.** All 108 of its gate lines match the local log `q_34_1`, made on the build whose restart was broken. The page says "earlier build" for cw44 and cw22, but not for cw34. The change was only in the restart, so the finding itself stands.
5. **The gap numbers on the page are not in the file it names.** "1 gap cell differs" and "0.21 m at 27 cells" come from an older local run (`m_44_1`). The committed `gaps_cw44_seed1.txt` reads 0 gap cells and 0.15 m at 21 cells. The seed 2 numbers (121 cells, 14 walks, held 0) are only in a local log. `gaps_cw44_seed2.txt` in git is still the old run with 8 walks.
6. **On seed 2 gap cells are still open, and this page does not say so.** The local run behind the "held 0" claim lists 4 open cells near (19.0, -119.5). A later run, not finished, lists 7.
7. **The rifle's spot looks dark, not lit.** The log says "in the light of a crash fire 5.4 m off". In `rifle_seed1_0b` and `rifle_seed1_1` the plate and the rifle lie on the dark top of the bank while the slope beside it is orange. The rule only tests a clear line from the fire to 0.2 m above the spot. The Lead has accepted the beam and the name, so this is about the log's words.
8. **"The old words 'in the hull' are gone from the gates" is not true.** cw38 still prints "the rifle lies in the hull again" and "the rifle on the hull floor", and the still is still named `rifle_seed1_1_the_rifle_in_the_hull`.
9. **Small:** the new comment in `SwarmSleeper.cs` says the pulse now follows the world factor "like every other sound". The rise, the energy and the breath in the same class do not use it. The rise comes back 10 s after the blast, when the world is still at 0.22.

Holds up:
- My notes on `4596b995b`: the black now also waits for a fire within 8 m of him (22.7 kW at the first picture). The empty "no gun" check now prints NOT CHECKED. The words before the load, the I and F3 keys and the whole wait are answered.
- The gap walks now start 1.5 to 2.5 m from each place, on opposite sides. Seed 1: 14 walks, held 0.
- The camp is planted once per start in every result file with a restart.
- Test keys: I searched every file for bare keys. In the rigs that I traced to the crash world, I found no test key live with F12 off. U still switches the old hand light (`Expedition.cs:400-414`).
- The cause of the changing gap grid follows from the log: 60 cells by the patrol's machines (`k_44`), 121 by edge rocks on seed 2.
- The two earlier cw39 passes are real (0.245 and 0.243 to 0.249 s). No exception lines in the logs behind the result files that I counted.

Already ruled by the Lead (add 243), not repeated as findings: the struts and white wedge in the hull, the humps outside, the gap rule once per life, three runs of cw39, cw34 on five seeds, the first start's black, the empty hands on the real path.

Not proved (the page says so): "Starting again ..." on the screen through the freeze, a second sleeper's thaw, the other seeds and gates on this build.

For the Lead: should the rise also follow the world factor after the blast? Your order named only the pulse.

### Older check

### Check: ONE-WORLD-1, the office's first-ten-minutes bugs and the nose gap (Coder 3)

**PASS WITH NOTES.** The dark first picture after a death is mended in the runs shown. The rule behind it watches the wrong fire, and the first start of a Play is not covered.

Checked at `4596b995b` (`survival/sleeper-1`), 25 Dec, park read to add 240: the new page section, the code changes, both result files, Coder 3's local logs, the new first-picture still. I ran no Unity. I did not open the four gap stills.

1. **The readiness rule does not check the fire he sees.** `WorldReady` asks for the hull fire over 0.5 kW (`CrashWatchRestart.cs:70-79`). He wakes about 44 m from that fire (`restart_cw31_cw36_seed1.txt`: spawn (8.2, -129.5), hull fire (-24.1, -158.8)). The fire beside him is the start fire, about 23 kW. It burned in these runs, but nothing makes the black wait for it. So the old fault can come back on a slower machine and the log would still say "ready".
2. **The first start of a Play has no black screen.** The wait runs only after a restart. The gate reads the first start 8 s in. A comment in the same code says a pistol stood in his hand on the first picture, before the rifle is laid. Whether pressing Play shows the same dark picture or the pistol is not tested, and the page does not say so.
3. **One check says something false.** The log reads "ok ... no gun is drawn on him (7 renderers of a gun on his body)". The still shows the gun in his hand. The check passes whenever he has the rifle (`CwProbeRestart.cs:44`), and this gate forces that. So the empty-handed first picture after a restart, and the end of the pistol, are not proved. The page says the rifle is forced, but not that this check is empty.
4. **Ordered items are missing from the build, and the page does not list them.** Add 239 and 240 also ask for one continuous low bank per gap run, no heap inside the hull, the rifle's ground-drop look in the fire's light, the pulse through the world factor, and the camp's double planting. None is in this diff.
5. **The leave for I and F3 exists.** The page says no answer came. Add 240 gives leave for one-line edits in the Loop and FireScene files. Both keys are still live with F12 off (`LoopInventory.cs:103-104`, `WoodFireRig.cs:338-339`).
6. **The wait after a death is long.** The page gives 6.0 to 7.4 s more black. The log's whole time is 26.4 s from the death line to the world being ready: 3 s line, 15.1 s load, 7.4 s more black, and the rest. The page should give the whole number.
7. **Small:** the page says the clock reads 20:01 at the first picture. The result file in git reads 20:02. The 20:01 is from a run that is only in the local logs, as are two of the "4 restarts".

Holds up:
- After a death: hull fire 9.07 kW and felt 26.2 at the first picture. The still shows a burning fire and lit snow.
- cw31 + cw36 and cw44 on seed 1 read PASS. No exception and no compile error in the two local logs.
- The test caption is taken off with F12 off, and `NightScene.cs:116` is the only place that writes it.
- The search and the ammo case go quiet from the moment he falls, and a restart switches them on again.
- Both nose tries match the logs: 10 cells, then 41 closed in all and his way lost; 7 cells, then 7 new gap cells and 1.8 m2. Held 0 in 21 walks on, 13 off. The rule is off in the code.
- The mended Alt+R check now needs the reason to be Alt+R. The older cw36 results in git also read "why: Alt+R", so they stand.

Not proved (the page says so): the magazine picture in the pack, W at the first picture itself, the HUD's other prompts while dead, the other seeds and gates on this build.

For the Lead:
- The nose gap stays open. Is that accepted for the director's next play?
- This build is not the full list of add 240. Does the office's full run wait for the bank and the rifle look?

### Older check

### Check: ONE-WORLD-1, the Lead's five points and my send-backs (Coder 3)

**PASS WITH NOTES.** My send-backs on `044c93a59` and `819bd9abf` are answered. One claim is wider than its test: the walks into seed 2's late gaps mostly never reached them.

Checked at `db08a6aed` (`survival/sleeper-1`), 25 Dec, park read to add 239. Read: the page's last section, the changed code, all eleven logs, four of the stills. No Unity run.

1. **"The gate walks into the late gaps (held 0)" is not proved on seed 2.** Of the four late cells it tries, three were never reached. At (16.3, -127.0), (19.3, -119.5) and (19.0, -119.3) he was set down 11.0 to 11.6 m away and ended 6.8, 9.2 and 9.5 m from the gap (`gaps_cw44_seed2.txt`). Only (22.8, -135.3) was walked, from one side. Cause: he is set down on the way to the hull, at its point nearest the gap, not at the gap (`CwProbeGaps.cs`, the walk loop). So those late gaps may still hold him.
2. **"From both sides" is not true for every place.** On seed 2 the late gaps and both closed gaps were walked from one side only. On seed 1 (-25.5, -161.8) was walked from the pile side only. The gate skips a side without saying so.
3. **Seven late cells on seed 2 stay open.** The page says so. The order was to close the gaps.
4. **The gap grid cannot prove "no gaps".** On seed 3 it reads 0 open cells from the wake spot and 156 with him near the hull. The page says so, and the cause is not found.
5. **cw22 still tests the pack at 150 kg** (`CwProbeFind.cs:107-115`). When the pack limit becomes 500 kg (add 239), this gate must change with it.
6. **Old words.** Most gates still print "in the game it lies in the hull" about the rifle. cw38 prints "the rifle in the hull" and names a still that way, though the rifle now lies outside.
7. **Two sound mends are read in the code only.** No gate has a second sleeper thaw, and none fires the gun in the ringing. The page says the second, not the first.

Already ruled by the Lead (add 239), not repeated as findings: the snow stumps and the heaps in the hull, the rifle's look at night, the pulse through the world factor.

Holds up:
- The nose pinch, seeds 1 and 13: walked through from both sides, S always took him back out. Held 0 in 35 walks on five seeds.
- Every row of the gate table matches its log. Search spots are now counted (8 on every seed).
- Rocks: 70 in 30 groups with the same places code in every log that prints it. Burnt trees: 48 parts at the first start and after the restarts.
- The rifle lies at (-18.6, 17.8, -153.6), outside, and in the same place after a death.
- Night on seeds 1 and 2: stuck 0, 5 of 5 laths.
- The second sleeper's takeover is right in the code for his play, where the Watcher's raid is on.
- The page is honest about the forced thaw and the one red run of cw39.

Not proved: cw30; the night on seeds 3, 7 and 13; the windowed gates (the page says so).

For the Lead: nothing new to decide.

### Older check

### Check: ONE-WORLD-1, the narrow gaps round the hull (Coder 3)

**SEND BACK.** The gate says "0 gaps left" from a number taken too early: its own second reading finds new gaps on seed 2. The rule that keeps search spots free does nothing, because the spots are laid after the snow.

Checked at `819bd9abf` on `survival/sleeper-1` (parent `044c93a59`), 25 Dec, park read to add 227. Read: the page, the code, the five gate files, Coder 3's local logs, both stills. No Unity run.

## Findings

1. **The gate passes on an old number.** On seed 2 the rule left 2 gap cells (both guarded) when the snow was laid. The same function read again at the end of the gate finds 10 (`gaps_cw44_seed2.txt`, "read again now"). Seed 7 goes from 0 to 1, right at the wood pile. The PASS line tests `GapsLeft`, the number from the lay (`CwProbeGaps.cs`, first `Check22`), not the second reading. So 8 cells on seed 2 came after the rule ran. Why is not known. Some may lie in guarded spots; the gate does not say which. The page's table shows only "0 (2 guarded)".
2. **Search spots are not protected.** The page and the log say no snow is laid within 1.0 m of a search spot. `LayPlugs` runs before `HullNightLaid` is set (`CrashWatchRig.cs:920-921`), and `CrashWatchSearch` waits for that flag before it lays its spots (`CrashWatchSearch.cs:200`). So the list is empty. All five logs show the order: "CW gaps" first, "CW-18 search: 8 places" after. The ammo cases are laid earlier and are protected. Two of the spots are in the nose, by his place on seed 1: the radio operator (flare) and the pilot (tin, cloth). Whether snow shuts one off is not measured; cw22 (all finds reachable and taken) is not rerun and is not on the page's list.
3. **The spot this job was for is still open, on two seeds, not one.** The page names seed 1, (-23.2, -151.6). Seed 13 has the same 0.78 m reading at (30.8, -160.7). That is the same place on the wreck, turned with it, about 6 m from his place. The page does not name it. A player walking by hand can still be held there on both. Seed 2's way also has a 0.90 m place at (30.0, -126.4), and seed 3's 0.78 m at his own place.
4. **The gate's sentence is wider than its test.** It says "no gap between 0.5 and 1.0 m wide within 15 m". On seed 1 it passes with the spot of finding 3 open.
5. **Snow heaps stand inside the hull.** Still `gaps_seed1_2` shows white eggs on the dark hull floor, at (-25.5, -161.8), 4.6 m from his place. The page says only that they read as a wall and not as a drift. It does not say they are indoors.
6. **The night run behind "PASS, stuck 0 times" is not in git.** I found it in the local log `cw34_gap.log`, and it is right: 5 laths, stuck 0 times, 0.10 m. It proves the bot's way on seed 1 only.
7. **The two seeds that failed before are not proved.** Seed 2 now has a way on paper (20.6 m), but nobody has walked it. The page says so.

Holds up: the five rows of the table match the logs; his body is taken as 0.39 m and banks as walls; a way 1.0 m wide exists from the pile to his place on all five seeds; the weak points on the page are honest where they speak; the shelter of his place is still 0.91 on seed 1.

Not proved: any walk on seeds 2, 3, 7 and 13; restart, magazines and the raid on this build (the page says so); the rifle's place (it moves to the hull mouth by the Lead's order, add 227).

For the Lead: the order was to close the gaps. Closing the nose spot shut his only way in, so it is avoided by the bot only. Is that accepted for the play, or must the wreck model or the bank there change?

### Older check

### Check: ONE-WORLD-1, the rifle's mend and the raid sound

**SEND BACK. The rifle still has no line on the screen and no still that shows it as he sees it. The last-beat rule holds in the logs, but the new sound code has two faults.**

Checked at `044c93a59` (`survival/sleeper-1`), 25 Dec: the page's last section, the code changes, the logs cw38_l, cw39_b, cw29_snd and cw30 run 91, the three rifle stills. I did not open the clip and ran no Unity. Newest park note: add 226.

1. **The second sleeper's raid has no core energy sound.** The blast and the take set `enDone` (`SwarmSleeper.cs:621` and `:630`). Only a stop or a called-off blast clears it (`:614`, `:635`). The next sleeper then fails the test at `:644`. There are three sleepers in his world. From the code only; cw39 thaws one sleeper again after a stop, so it cannot see this.
2. **His held fire is silent while his ears ring; the page says a quarter (P5).** The burst loop sets its own volume (`LoopGun.cs:464` and `:472`), not through `Sfx.SetLoop`. So `Sfx` holds 0 for it, and `Apply` turns it to 0 and pauses it. The page says "the shot itself is covered". Check 9 of cw39 only calculates `rifle_shot_heavy` and fires nothing. From the code only.
3. **The new HUD still shows no line for the rifle.** It waits for Coder 6 (`WorldHud.cs:272`). cw38 still writes "the line 'a rifle: F to take' shows", but it tests only the distance. Say so in that line of the gate.
4. **The rifle's look is called "mended", but no still shows it from his view.** `rifle_seed1_0` shows no rifle, as the page says. `rifle_seed1_1_the_rifle_in_the_hull` shows only dark walls and no rifle; the page does not say that. Only `rifle_seed1_1b` shows it: a small thin shape, teal from the find light, not pale.
5. **"A real fire" is wrong for the whole thaw.** The page says it for cw29 + cw36. In the log the real fire thaws to 0.618; from there the warmth is FORCED at 80 C, and all the last beats and the blast come after that. So the last-beat rule has not yet run with a real fire.
6. **The cw29 + cw36 log and the unit test result are not in git.** The page gives no file for them. I read the first on this PC and it says PASS.

Holds up:
- The last beat: fixed 4.07 s after beat 4, came at 4.10 s, no beat between. In cw29: 4.09 s, as fixed. The take waits for the blast.
- Called off when the fire goes out before the thaw is full; lit again, the blast comes 4.0 s later.
- The silence, the way back, his death in the silence and the restart are in the log as the page says.
- At the defaults `Sfx` gives the old volume, by the code.
- The rifle after a death: the same spot, 0.000 m, hands and pack empty.
- The FORCED rifle line is the first gate line in cw39, cw29 and cw30.
- The bot's deaths in cw30 come from machines. Run 91 has no exception.
- The stun stays 2 s, as the director answered on 25 Dec.

Not proved: the sounds by ear; seeds other than 1; cw31, cw34, cw37 and the windowed gates on this build (the page says so).

For the Lead: the breaker's whine is at full volume in the silence; the mend is in `SwarmBreaker.cs`, outside Coder 3's grant. Sound's proposals P1 to P6 are ON by default, and he has not heard them.

### Older check

### Check: ONE-WORLD-1 step 2, death restarts by itself, the rifle in the hull, magazines in the pack

**SEND BACK, for the rifle in the hull only: in the director's play no line tells him that F takes it. The restart and the magazines pass with notes.**

Checked at `0b3b40d4e` (`survival/sleeper-1`), 25 Dec. From here on, a path without a folder is in `GrandEngine/Assets/_Survival/`.

1. **The rifle has no prompt in his play.** The page says: "Within 1.6 m the line 'a rifle: F to take' shows."
   - That line is drawn only in the old display (`CrashWatch/CrashWatchPatrol.cs:424` and `:426`), and it stops when `OldHud.Off` is true.
   - The one HUD sets `OldHud.Off = true` in every scene with his pack (`Hud/World/WorldHud.cs:47`).
   - The HUD's own prompt asks for an ammo case (`WorldHud.cs:272`) but never for the rifle.
   - F still takes the rifle. If wood lies in his aim beside it, the HUD names the wood while F takes the rifle.
   - Read from the code; I have no picture of the HUD at the rifle.
2. **cw38 is green on this and cannot see it.** Its line "in reach (the line 'a rifle: F to take' shows)" tests only the distance (`CrashWatch/Editor/CwProbeRifle.cs:32`).
3. **The rifle cannot be made out in `rifle_seed1_1_the_rifle_in_the_hull.png`.** The picture shows a teal ball of light on black. The side picture shows a small dark shape. The Lead has already sent the look back (add 225).
4. **The rifle after a restart is not tested, and the page does not say so.** Every cw36 run starts with the rifle in his hands. From the code it lies in the hull again after the scene loads. No log shows it.
5. **"Written FORCED in their logs" is not true for four of the logs.** `cw36_d`, `cw36_raid3` and `cw36_s7b` do not mention it. `cw34_r2` says "the rifle in his hands" without FORCED. `cw31_n` and `cw37_n3` do say it.
6. **Smaller, same file as 1:** with help (H) on and no rifle yet, the HUD can say "the same number key again: hands empty, the rifle out" (`WorldHud.cs:350`). The old line was given the check for the rifle; this one was not.

Holds up:
- Restart by itself: 3.0 real seconds after the line, no key, in all four deaths of the three cw36 logs. 15.0 to 17.2 s to a standing body.
- Prints: 0 of 252 cells differ by more than 2 cm. His walk had changed 117 (seed 1) and 90 (seed 7).
- The second death, after the thaw, the lock and the raid with 40 machines alive, wakes fresh: 0 machines, the gaze Wandering, the wreck moved 0.000 m.
- Magazines, seed 1: 1, then 6 at the box, then 11 with F held, in 2 places. Reload 39 to 45 rounds and pack 11 to 10. Empty pack: no reload. This matches the director's rulings (top-up 6, hold F for more, no fixed cap).
- cw34: 5 laths, stuck 0, helped 0, lowest warmth 85, morning 07:12. cw31 PASS. cw37 1 FAILED, and the page says so first.
- My notes on `69ea87f19` are answered: a used world, the measured time, the kept lays cleared at Play start, the cw34 log in the folder. The page says no two-Play editor run was made.

For the Lead:
- The office's stills of the first ten minutes on this commit will show no words at the rifle.

Not proved:
- The rifle on any seed but 1.
- The three windowed gates on this build (the page says so).
- Clothes, built things or an opened box before a death (the page says so).

### Older check

### Check: the restart on death, the seed 7 turn, the W walk (ONE-WORLD-1, Coder 3)

**PASS WITH NOTES.** The restart and the seed 7 fix match their logs and the code. The snow climb is a real open bug, and the leg fix does not cure it.

Checked at `69ea87f19` on `survival/sleeper-1`: the code, the last section of the page, the six logs in `reports/sleeper1/restart/`, and the coder's local logs. I ran no Unity. Newest park note: add 224.

1. **The leg fix is already in this build, and the climb on snow still starts.** `430eaab07` is an ancestor of `69ea87f19`. The page says only "the fix is Coder 6's" and does not name this. It answers the first question of park add 224: the leg fix is not the cure. `cw37_n2.txt` and `cw37_d2.txt`: the climb takes hold 14.2 m from the wake spot, his feet go 0.46 m under the snow, and he is off it about 3 s later.
2. **"Coder 2 reports a hang for good" is not proved by either side.** Coder 2's gate held W for 1 s, then S for 1 s, then used Left Ctrl. Coder 3's gate held W on, and he came off. The place is the same, near (21, 14, -123). A longer hold of W may be the whole difference; the builds also differ.
3. **The restart is not tested from a used world.** Before the death the gate moves him, turns the clock and cuts warmth and health. He has put on no clothes, built nothing, opened no box, woken no sleeper and met no raid. The raid runs only after the restart. So "exactly as at the first wake-up" is not shown for a death in a raid. The page does not say so.
4. **12.1 to 13.4 s is not the time until he can play.** The code stops its count when the scene is in, and the black screen goes then. The crash site and the rocks are laid after that. The wait he sees is not measured.
5. **"A new Play is a fresh first lay" is not true in the editor.** The project does not reload code between Plays (`EditorSettings.asset`, `m_EnterPlayModeOptions: 1`). The kept turn and places (`CrashWatchRig.cs:155` and `:158`) are cleared nowhere, so they last into the next Play until a recompile. The same seed then keeps the same wreck. But a changed ground setting would still get the old places.
6. **The seed 1 night (cw34) has no log in git.** The page sends the reader to `restart/`, and it is not there. The local `cw34_r.log` says what the page says: PASS, 5 laths, stuck 0, lowest warmth 86, 07:12.

**Holds up:** all five green runs say PASS and hold no exception. The world stops 2.21 to 2.22 s after the death, and the line names Alt+R. The wreck, hull place, hull fire, pile and nine fires move 0.000 m on seeds 1 and 7. On seed 7 the log shows the old fault being caught: the ground "would have picked 225", and it keeps 240. The restart follows the Lead's ruling (park add 170): same seed, the scene loaded again, Alt+R, one line. My four small lines on the page are in, and the cw29 facts files are now in git.

**For the Lead:** the snow climb still blocks play. It is Coder 6's, and it needs a new cause.

**Not proved:** a hand play; the windowed gates on this commit; a death by cold or by a machine (the gate kills him by a call); a restart in a build.

### Older check

### Check: the play branch page after the push (ONE-WORLD-1, Coder 3)

**PASS WITH NOTES.** All six notes of my last check are answered. Four small lines are left; none blocks the branch.

Checked at `0cbf7aabe` on `survival/sleeper-1`: the changed page, `gates_e355da9f3.txt`, and the local logs. No code changed since `e355da9f3`. I ran no Unity. Newest park note: add 223.

1. **Two bullets on the same bug disagree.** The second bullet says the loader's red "does not repeat on this branch in 5 full seed 1 nights". The third says it did happen on this branch, in 1 of 9. The second is out of date. The correction section also says "not seen since", without pointing to the open bug.
2. **The red cw29 and two of its three green runs have no record.** 45 of 53, 57 of 58 and 55 of 57 stand on the page only; I found them in no facts file or local log. The log of the newest run (55 of 55) is there. So "spread, not the maze" rests on the coder's word.
3. **The windowed gates have exception lines the page does not mention.** The gate file counts 4 (sleeper world), 46 (trail), 8 (HUD), 24 (legs) and 12 (walk). The page says only that the batch gates count 0. I read all five logs: every one of these lines is part of a stack trace through the UI drawing code, with no real exception among them.
4. **"The nearest boulder was 12 m off" names no file.** It fits the four boulders listed in `hull_creep_old_route_seed1.txt`. The maze has 14.

**Holds up:**
- The gate file matches the logs I read. Edit-mode: 598 passed, 1 failed, 9 skipped, of 608. My open point on that number is closed.
- Boulder sizes, places and frame 4 match the logs. Seed 2 reaches the hull in 12 s, stuck 0.
- The hull creep section is marked wrong and points to the correction.
- The walk gate's death is on the page and in the gate file.

**Open bugs on the page, causes unknown:** the stick by the hull nose on seed 1, and no way to the wood pile on seed 2.

**Not proved, and the page says so:** the boulders gone in a plain play, the thin tree's third F try, and the morning check (check 6), which comes with the restart.

### Older check

### Check: the pushed play branch, facts only (ONE-WORLD-1, Coder 3)

**PASS WITH NOTES for the claims in the message.** The page is not checked; it is not updated yet.

Checked at `e355da9f3` on `survival/sleeper-1`: the four new proof files, the code of the boulder fix, and the local logs in Coder 3's `GrandEngine/Logs`. I ran no Unity. Newest park note: add 223.

1. **The night bot stuck by the hull nose before the loader existed there.** `cw34_1e.log` (04:19, seed 1, no loader) sticks 11 times on the way back with a lath, from (-22.8, -151.7) toward (-22.6, -152.3). The loader branch's bot sticks at (-22.7, -151.8) and (-22.7, -151.9) toward (-22.7, -152.3), on the same leg.
   - So this fault is in the play branch too, and the loader did not create it.
   - It comes and goes: of 9 full seed 1 nights in the play branch's logs, 1 stuck there and 8 did not.
   - The loader branch stuck there in 2 of 2 nights. Whether the loader makes it more frequent is not known.
   - The cause is not known. It is an open bug, and neither the message nor the open list has it for the play branch.
2. **Seed 2's red is a different place.** He sticks 58 times at about (21.9, -131.6), 3.5 to 3.6 m short of the pile, on the way out. The message is right on helped 4, warmth 0 and health 6.
3. **The boulder fix has only bot runs behind it.** The code has a separate call for the director's own play (`LateUpdate`, when `PlayOn`). I found no log of a plain play that prints the "taken out" line.
4. **The gate results after the push are not in git.** Only cw31 and cw34 have new facts files there, and those are from `511666a63`, before the last merge. The rest are in the local logs only.
5. **I could not confirm "598 of 599".** The local log names the one red test, `CostOfABurningStand`. I found no result file for that run.
6. **`ONE-WORLD-1.md` still says the hull creep is "NOT a game bug".** That is now known to be wrong, and the page push must correct it.

**Holds up:**
- The boulders caused the hull creep. All 18 stuck points have a boulder at chest height. With the boulders out, the same old route takes 18 s, stuck 0. This closes notes 1 to 3 of the check below.
- The wrong route label in that file is corrected in the file.
- 14 boulders go on seed 1 and 12 on seed 2. The fix also takes them out of the snow's wall list.
- cw22, cw24, cw25, cw26, cw28, cw29, cw31 and cw34 end in PASS in the local logs, with 0 exception lines. The sleeper world, trail, HUD and Legs gates passed.
- F key: the file's own summary is wrong, as the message says. By its 12 lines: 4 went into the pack, 2 into his arms, 2 got the "out of reach" words, 1 got no new words on the trunk, and 3 aimed at nothing. The thin tree is the only one of those 3 where the crosshair was on the piece.

**Not proved:** any play by hand, any seed but 1 and 2, and a morning after 07:12.

### Older check

### Check: the hull creep, the first night gate cw34 and the relock merge (ONE-WORLD-1, Coder 3)

**PASS WITH NOTES.** cw34 passes and the relock merge is clean. The bot's route is the likely cause of the creep, but the page's proof covers only 3 of the 20 stuck points, so "NOT a game bug" is stronger than the proof.

Checked at `5db476ec6` on `survival/sleeper-1`: the page, the three proof files, the code change since `850446b76`, and the local play logs `cw34_1d` to `cw34_1h` and `cw24_1`. I ran no Unity. Newest park note: add 209.

1. **13 of the 20 stuck points show no rock.** The readout run (`cw34_1d.log`) printed 20 points. At 7 of them the ground reading 0.2 to 0.9 m ahead hits a boulder. At the other 13 it finds only his own body and open ground, and his speed is 0.00 to 0.03 m/s. The proof file keeps the first three points, and all three show the boulder. The page does not mention the other 17.
2. **The readout cannot clear those 13 points either way.**
   - "In his way: nothing", "at the ankle nothing" and "touching" leave out everything under the player's root object (`CwProbeNight.cs`, `IsChildOf(pl.root)`). The player and the world's items are built under the same object, so a boulder is always left out.
   - The ground reading starts 2.2 m above his feet, so it misses a boulder taller than that.
   - So a rock may have been there. The log does not show it.
3. **"He pushed against it for 80 s" is wrong.** He crept about 8 m, from (1.5, -135.7) to (-5.4, -139.8), and was stuck all along that way. One lone boulder at the first point does not explain that.
4. **A second red is not on the page.** The full run before the fix (`cw34_1e.log`) also failed check 4. On the way back with the first lath he was stuck 11 times, and after 45 s the probe put him at his place. It did not happen in the two later full runs. The cause is not named.
5. **Small:** the page says cw34 passed in one run. The logs hold two full passes (`cw34_1f`, `cw34_1h`) and one pass of the walk alone (`cw34_1g`), all on seed 1.

**What supports the route as the cause:** with the new route rule the same walk is 42.0 m in 17 s, stuck 0 times, in all three runs. Before it, he did not arrive in 90 s.

**What would settle it:** the positions and sizes of the boulders along the old route, set against the 20 points. Or the same readout with only his own body left out.

**Holds up:**
- cw34: 5 of 5 checks, woke 20:01, lowest warmth 84, health 100, 5 laths fed, 0 missed, helped 0. No exceptions in the log.
- The patrol shot by the probe is written as FORCED in the facts file and on the page.
- Only test code calls the route rule. No game rule or balance number changed.
- The relock test file is the same as the office's at `1ab6ccb21`. cw24 passes on seed 1, and a relock 1.59 s after the loss counts as the same lock.
- The three corrections from my last check are on the page.

**Not proved:** any other seed, and a player walking round the boulder by hand. The page says both.

### Older check

### Check: the walk gate series, corrections (ONE-WORLD-1, Coder 3)

**PASS WITH NOTES.** Points 3 to 8 of the last check are closed. The new log lines answer one question the page still calls open.

Checked at `850446b76` on `survival/sleeper-1` (reports only): the page, `log_lines.txt`, two of the ten play logs' headings. I ran no Unity. Newest park note: add 199.

1. **He was already dead when the game answered F, in 6 of the 10 runs.** After the tree is down, the log order is "the machines tore you down", then the answer to F.
   - e8fe272f2 runs 12 and 13 and 4488e786a run 22: dead, then "out of reach".
   - e8fe272f2 run 15 and 4488e786a run 24: dead, and F was never answered.
   - e8fe272f2 run 11: dead, then "took the thin tree".
   - So all five "F took no piece" runs are of a man who died in that step. They are no proof of a fault in the bot's aim or in the game. The page still lists it as "still open: bot aim or game".
2. **"He carries the tree with the rifle on his back" is true of 4 runs, not 10.** Those are e8fe272f2 run 14 and 4488e786a runs 21, 23 and 25. In the other six he died before he had the tree.
3. **The step's name misleads.** "Carrying wood to the fire" starts when the tree is down. Six of the ten deaths are at the felled tree with empty hands.
4. **Small:** the exception lines name where they come from, not what the error is.

**Holds up:** warmth 0 at 281 s in all ten (5 or 4 at 271 s). Compile errors 0 in all ten. The patrol is made at 12:30, 51 s after waking, in all ten. The bot change, the 6 of 6, the lost log and the Office's walks are on the page.

**Not proved:** the bot change as the cause (the run with the match search off is owed), cold against bites, the patrol's path.

### Older check

### Check: the walk gate series on the sleeper world (ONE-WORLD-1, Coder 3)

**PASS WITH NOTES.** Ten of ten died at the same step, and the logs show it. But the older runs point to a cause the page calls "not explained", and it is in the bot.

Checked at `697d05087` on `survival/sleeper-1`: the page, the ten logs in `reports/sleeper1/walk/series/`, the older runs as they stood at `aefe24ade`, and the test code. I ran no Unity. Newest park note: add 198.

1. **The number of fights while he fells the tree splits all 20 runs that have a log.** The patrol is three machines.
   - 2 fights: 6 runs (24 Dec, runs 1, 2, 3, 8, 9, 10). All 6 lit the fire and reached the raid.
   - 0 or 1 fight: 14 runs (24 Dec, runs 4, 6, 7, 11, and these ten). All 14 died in "carrying wood to the fire".
   - He shoots while he fells and not while he carries. So what decides the run is whether the patrol reaches him before or after the tree is down.
2. **The bot was changed between the two groups, and the page does not say so.** `CwProbeWalk.cs` was edited at `aefe24ade`. Since then the bot always searches the wreck for matches, 12 s more, 17 m from the wake spot. Before it did not, because he has 3 at the start.
   - Before that edit 6 of 9 runs that got as far as the tree passed this step. Since then 1 of 13 has.
   - This fits a changed meeting time with the patrol. It is not proved. Other game code changed too between 24 Dec and `4488e786a`.
   - One run of the same commit with the match search off would test it.
3. **The one run on `4488e786a` that passed cannot be compared.** Its full log is not pushed. `gates_hud_merge.txt` holds only its last lines.
4. **Three claims have no pushed proof.** They rest on "the play log", which is not in the folder:
   - his warmth is 0 from about 280 s
   - the patrol followed him the whole 360 m. The logs say only "3 alive" and 0 fights on arrival.
   - 0 compile errors in all ten
5. **"He does not shoot while it carries, so the gate does not prove a player dies" is right, and there is proof for the fire half.** The Office's five day walks on `eb6c80a9f` light the sleeper's fire first. All five got home with the core (OFFICE-COREHOME-1). The page does not name them.
6. **"Cold first, then the patrol" is not measured.** Coder 3 says so in the message, point 8. The page states it as fact. The page needs the same line.
7. **Small:** e8fe272f2 has 6 deaths of 6, not 5. The run of 02:31 died at the same step and is in `e8fe272f2_walk_runs.txt`.

**Holds up:**
- All ten: the step, the places, the causes (machines 9, froze 1), warmth 9 to 11 on arrival, the coat on.
- F took no piece in 5 of 10 (3 and 2).
- It is not the clothes merge. The commit before it dies the same way, 5 of 5.
- The bite is 8 health each 1.1 s (`CrashWatchSettings.cs:137`). The patrol was not changed by this series.
- The clock is marked FORCED in every log.
- My three notes from the clothes pass are on the page.

**The first night gate (cw34):** not checked for a pass, as asked. The page says red and names both forced parts. The start hour stays noon unless the menu is ticked.

**For the Lead:**
- Do not read "10 of 10 died" as the game getting harder. Point 2 comes first.
- The walk home is not reached here, so the snow fault does not touch this series.

**Not proved:** the cause in point 2, the split between cold and bites, F missing the felled tree (bot aim or game), the 12 to 36 exceptions a run (counted, not read), any seed but 1.

### Older check

### Check: ONE-WORLD-1 step 2, the clothes merged into the sleeper world (Coder 3)

**PASS WITH NOTES.** The merge is clean, all my page repairs are done, and the seed 1 results read as the page says. The notes are for the page and for the next runs.

Checked at `e8fe272f2` on `survival/sleeper-1`: the merge, the two lines on top, the page, `gates_clothes_merge.txt`, the new log lines file, the walk gate's facts, EditMode. I ran no Unity. Newest park note: add 184.

1. **Nobody has walked to the sleeper in the new clothes.** The clothes gate makes them and stops. The walk gate wears the coat only. In this run he left at 12:01 with warmth 100 and reached the sleeper at 14:33 with warmth 11. The page does not give that number. Put it on the page. Without a run that does both, nothing shows that the clothes and the walk work together.
2. **The rule for the fire's words is in the code, but no gate checks it.** With F12 off no words are made (`WoodFireLast.cs` 159). HudGate.Sleeper only writes down what the fire says; it does not fail if words are there. So "PASSED" does not prove this line.
3. **The burning-stand cost is now 0.292 ms, and the page gives no number.** On the HUD merge it was 0.230, the limit is 0.200. That is three reds on a busy machine, and the last is the highest. One run on a quiet machine is owed.

**Holds up:**
- I made the merge again with git: the same result, no hand work.
- Two lines of game code on top. Both hide test text behind F12. The cloth marks and the bench's ghost in the world stay.
- cw40, cw31, cw22, cw24, cw25, cw26, cw28 and cw29 read as on the page. HudGate.Sleeper passes. The rifle is still 18 degrees off.
- The walk gate: dead while carrying wood, check 5 failed, 33 m short, 3 machines alive. Run 11, before both merges, died in the same place. So the page is right not to blame the clothes.
- **The 410 m line is there now,** and the exception lines are only the editor's drawing lines, as the page said. Both of my open notes are closed.

**For the Lead:** `FireStatusGate.cs` must switch the test text on before FIRE-STATUS-1 can be run again. That is Coder 5's to know.

**Not proved, and the page says so:** the hull nights, other seeds, F12, plain Play and making the clothes by hand.

### Older check

### Check: ONE-WORLD-1 step 1, the HUD merged into the sleeper world (Coder 3)

**PASS WITH NOTES.** Both merges are clean and the seed 1 gates read as the page says. One thing that came in with the merge is not on the page.

Checked at `4488e786a` on `survival/sleeper-1`: the new section, `gates_hud_merge.txt`, `editmode_hud_merge.xml`, the cw31 facts, both merge commits. I ran no Unity. Newest park note: add 179.

1. **The fire's words are now in the build he will play, switched on, and the page does not say it.** `FireLastSettings.on` is true. "Lasts the night" and "Will not last the night" come from FIRE-STATUS-1, and that is still SEND BACK: no fire that says "Lasts the night" was ever left alone until dawn, and the count is up to 14 % short (limit 10 %). The same laid fire also gave two answers in different runs (`ui-build-1`). Add it to the weak points.
2. **"410 m from the wake spot (cw31 log)" is not in any pushed log.** I searched the gate output and `facts31fix1_seed1.txt`. Push the line, or name the file. No still was taken, and the page says so.
3. **The walk gate's noon is missing from the new section.** The log says FORCED: the clock set from 20:00 to 12:00, because at night he freezes on the way. Put it in the table row.
4. **The 28 "exceptions" are only counted in the log.** The page says that they are the editor's own drawing lines. The log has the numbers 4, 16 and 8 and no text, so I cannot confirm it.

**Settled:** the page says that I had not read `fad7346c7` when it was merged. I have read it since: PASS (`reports/qa/ui-build-1/CHECK.md`).

**Holds up:**
- Neither merge commit needed a change by hand, and after the second merge no game code was changed.
- cw31, cw22, cw24, cw25, cw26, cw28 and cw29 pass on seed 1. HudGate.Sleeper passes.
- EditMode: 595 of 605, 9 skipped, 1 failed. The failed one is the cost of a burning stand, 0.230 ms against 0.200.
- The rifle is 18 degrees off, limit 12. Coder 5 has it.
- The walk gate: dead on the run home with the core, 40 machines alive, 583 m walked, 0 checks failed.
- My three notes on `eb6c80a9f` are done: the fire alone reads 02:02, the two old files are marked void, the trace version is named.

**For the Lead:**
- Fire words on or off for his play is still your call. My pick stays off until FIRE-STATUS-1 passes. It is one switch.
- The cost test has now been red twice with other programs running. It needs one run on a quiet machine to say if it is real.

**Not proved, and the page says so:** the hull nights, cw32, cw33, other seeds than 1, cw28 in the sleeper start, F12 and plain Play by hand.

### Older check

### Check: ONE-WORLD-1 step a, the repairs

**PASS WITH NOTES.** The fire-alone night is explained and run again, and it now proves what it should. Two lines on the page still carry the old result.

Checked at `eb6c80a9f` (`survival/sleeper-1`), 25 Dec 2026. Newest park note: add 171. I ran no Unity.

1. **The page still says "DEAD 22:05" for the fire alone in two places.** The night table (line 41) names the void file, and so does the line below it about `night_bank_off_open.txt` (line 46). Weak point 4 says 02:02. Put the new time and the new file in the table, and "void" in the other line.
2. **The new run was made with other probe code than the commit.** Its warmth lines have a longer trace ("the wood's own felt heat ...") that the pushed probe cannot print. The page does not say so. It does not change the result.
3. **The repaired office gates ran on seed 1 only.** cw24, cw25, cw26 and cw28 read PASS there with 0 exceptions. I had asked for seeds 1, 2, 3, 7 and 13 for cw24, cw25 and cw28 (`office-gatefix-1`). The other four seeds are owed.

**The cause holds up:**
- `HearthTick` puts every piece of the hull fire back where it was laid, unless he holds it. The rule came on 23 Dec, after the good run of 22 Dec.
- With the rule off, the fire stays within 0.1 m of where it was laid, 1.3 m from him, and the heat is there.
- The switch is off in play. Only the probe sets it, and the facts file says FORCED.

**The three nights on seed 1:**

| Night | Result |
|---|---|
| Hull alone | dead 22:06 |
| Fire alone | dead 02:02 (22 Dec: 02:14) |
| Hull and a fed fire | alive at 07:12, lowest warmth 85 |

That is the decision of 12-20: either one alone freezes, both together live (`first-night-fire-and-shelter`).

**My other notes:**
- 73 or 70 rocks: explained on the page. cw28 has not been run in the sleeper start.
- Rocks that vanish: still not measured. The rule lays no group within 100 m of the start (`coverRockStartM`), so that group stood at least that far away.
- The name cw32: settled, the clothes gate is cw40.

**For the Lead:** what a restart does is decided (add 170), but it is not in this build. Alt+R still only sets the clock back here.

**Not proved:** no gate has run since this last commit. Other seeds, and plain Play by hand.

### Older check

### Check: ONE-WORLD-1 step a, the build the combined world is merged onto

**PASS WITH NOTES.** The black screen's source is found and cured. One of the three nights does not prove what the page says.

Checked at `64170fd93` (`survival/sleeper-1`), 25 Dec 2026, against `70c76666c`.

1. **The "fire alone" night is not a test of a fire.** In `night/night_nobank_open.txt` the fire burns at 9.0 kW and the file puts him 1.3 m from it. Yet "fire heat" is +0.0 on every line up to his death at 22:05. In the hull the same fire gives +33.0. On 22 Dec the same open test on seed 1 gave about +32 (`facts11open_seed1.txt`), and he lived until 02:14.
   - The heat rule uses only the distance along the ground (`WoodFire.cs`, `PoolFeltC`). A 9 kW fire warms out to about 4.6 m. So he was not beside that fire, or the game did not count it.
   - I could not find which without Unity. If it is the game, a burning fire gave no warmth, and that must be known before the merge.
   - `night_bank_off_open.txt` has the same fault.
2. **Weak point 4 draws the wrong lesson from it.** It says hull alone and fire alone die within one minute of each other, and calls that the rule of 12-20. The rule is that either one alone freezes before morning (`first-night-fire-and-shelter`). The 22 Dec runs show that for the fire. These runs do not.
3. **The rock gate measured 73 rocks, but the world now keeps 70.** `gates_one_world_1a.txt` line 134 counts at the lay, before the late look takes three away. So cw28 passed on rocks that are then removed.
4. **Rocks can vanish up to 15 s after the start.** The page says the group goes. It does not say whether he can see it happen.
5. **"Nothing in the game moved" is about the first night only.** The push does change the game: the crash world keeps its first start place, his hull place must be walkable, and three rocks go. The page lists all three, in other places.
6. **The weak hull night has no file.** Its numbers stand only on the page, which says so.

Holds up:
- The NaN: 20,606 of 88,733 rays, 363 of 400 asks, 6 of 696,972 plain places, as the page says. The new test is red on the old rule and green on the new one.
- Hull with a fed fire: alive at 07:12, lowest warmth 85, health 100, 5 trips, never stuck.
- Hull alone: dead at 22:06.
- cw31: 70 rocks for 70 after a new start, and the wake spot moved 0.00 m.
- cw22, 24, 25, 26, 28 and 29 read PASS. The three reds are named on the page.
- Outside Coder 3's folders only `ColdBody.cs`, `SnowRig.cs` and one new test changed, as listed.

For the Lead:
- Should the "fire alone" night be explained before the HUD merge? My pick: yes. It is one short run.
- What should a restart (Alt+R) do in the sleeper world? Today it only sets the clock back.

Not proved: any seed but 1, plain Play by hand, and notes 5 and 7 of SLEEPER-FIX-1, which are still owed.
