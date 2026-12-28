# Check: AXE-MIX-1, the padcarry gate (Coder 5)

**PASS WITH NOTES.** The gate now tests the chop at both log ends, and the five runs back it. The bug it names is wider than the page says.

Checked at `9192834c0` (`survival/axe-mix-1-r3`; the gate change is `d10a55f80`), 26 Dec, park read to add 397: the code change, page points 11, 15 and 16, the five new runs and the eight older ones. I ran no Unity and opened no stills.

1. **The guide shows on a log the axe cannot reach.** The Lead's ruling of 25 Dec says that just outside the reach "the prompt is not there".
   - `LoopWood.cs` 201 to 205 falls back to the log under the crosshair and never asks how far it is. So the split line and "strike the end: SPLIT" can show while the press is silent.
   - Run pc6 fits this: end aimed True, far-wood rule True, 0 swings, held back 58 frames.
   - The page names the silent press but not the guide. The gate has no line that would go red on it.
   - In the scene files the wood rules that add this guide are on in the playgrounds, not in `Survival_Loop`. So I do not expect it in the first play. This is read from the code, not seen on screen.
2. **Run pc6 is cited for the wrong thing.** Point 16 gives it for "he does swing, and the game says the axe bites only wood". In pc6 he does not swing. The run that shows it is pc7: 2 swings, and those words.
3. **At log end B the aim never settles.** The page says so. All three runs there stop at the 70 degree limit after 300 frames. The strikes land, but a small change of camera or ground could turn it red with nothing wrong in the axe.
4. **The run file does not name its commit,** and the runs are numbered from 2. The page tells of one red wind-switch run that was not kept, but its lines are not on the branch.

**Holds up:**
- Five of five runs say GATE PASSED: three at end B, two at end A. Each has 3 strikes and 16 sticks.
- Chest to bark is 1.17 and 1.18 m, with a reach of 1.30 m.
- The lines can still go red: the end aimed, the strikes and the sticks are all read from the game.
- Only the gate's file changed under `GrandEngine` since `9dbfaa929`. It merges into `survival/sleeper-1` (`3c907c0f7`) without a clash.
- Point 11 now tells of the thrown stick.
- The 0.87 m is a sum, and the page says so. My own sum gives the same.

**Not proved:** the distance where the silence starts, measured in the game. The other gates were not run on this change, and the page says so.

**For the Lead:** two of your rulings disagree on the silent press.
- 25 Dec, and park add 380: far wood under the crosshair means no swing, in silence.
- 26 Dec, and park add 322: a swing that reaches nothing must still answer, and silence is a bug to name.
- The silent press is in the crash world too. Which one holds?

---

## Older check

### Check: AXE-MIX-1 round 4, the owed logs and the Loop gate (Coder 5)

**PASS.** All five notes are answered and the logs back them.

Checked at `0f1b95144` (`survival/axe-mix-1-r3`), 26 Dec, park read to add 318: the page's points 11 to 14, the gate's change, the seven log files. I ran no Unity.

- The sleeper gate has the same nine reds on the bare tip and on round 4. The two padcarry split lines are the same too. So this change did not cause them.
- With the mend taken out, step 5d is red: 0 swings, held back in 90 frames. The bench's four other reds are on the bare tip as well.
- The Loop gate's axe line is green: he stands 1.16 m from the tree, 4 contacts, 3 of 3 at the hit pose. Only the gate changed. The gate as a whole is still red.
- The page now gives both results at the fire, 0.40 m and 0.00 m.

**One small point:** "the gate's other reds are as before" is not exact. The older file also had the thrown stick red, and this one does not.

**`survival/sleeper-1` has round 3, not this round** (`13658d52a`). Round 3 slides him back up to 0.7 m without looking for an edge or a fire behind him. Round 4 looks. It passed on 26 December, so nothing of mine holds it back.

**Not proved (the page says so):** a real cut with an edge or a fire behind him. The "up to 1.9 m" is read from the code, not measured.

---

## Older check

### Check: AXE-MIX-1 round 4 (Coder 5)

**PASS WITH NOTES.** The far-tree bug I found is mended on the gun bench, and the slide now looks behind him. Two claims about other gates have no log.

Checked at `f72687bc9` (`survival/axe-mix-1-r3`, on `fbb1c412a`), 26 Dec: the page's round 4, the code change, both axe gate files, the gun bench and Loop gate files. No Unity run. No stills or films of this round.

1. **"Padcarry and the sleeper gate are red on the bare tip, the same lines" has no log on the branch.** The padcarry and sleeper files there are from older rounds. This claim takes the blame off this change, so it needs its lines.
2. **"With the mend taken out the same step is red (0 swings, held back in 90 frames)" has no log.** The green 5d line is in the file. The same goes for "the same four reds on the bare tip" of the gun bench.
3. **The page gives one of two results at the fire.** At a flame 1.0 m behind him the usual run left 0.40 m free, and the near-stand run left 0.00 m. Both stop before the fire, so both are safe. The page names only 0.40.
4. **In the crash world the case still ends in silence.** The gate's own fact line: an enemy 1.10 m from him, the crosshair on a tree out of reach: 0 swings, the press held back in 75 frames. The page says why: the axe hurts no enemy there at all.
5. **The Loop gate's axe line is still red** ("0 of 0 contacts at the hit pose", line 166). The page lists it as "the old swing line". The Lead gave this red to Coder 5 in add 317. This round does not mend it.

**Holds up:**
- 5d: tree 2.30 m off (reach 1.50), enemy 1.36 m off, 1 swing started, taken by the enemy, held back in 0 frames.
- Both axe gate files end GATE PASSED. From the nearest stand the head is at most 7 cm from the wood.
- The slide's three checks read as the page says: 0.70 m, 0.30 m (an edge), 0.40 m (a fire).
- With no gun rig the new question is empty, so the quiet rule works as in round 3.

**Not proved (the page says so):** a real cut with an edge or a fire behind him; a drop off a rock, a wreck or a built floor.

**For the Lead:** should the axe hurt enemies in the crash world. The code says no today, and I find no decision on it.

---

### Older check

### Check: AXE-MIX-1 round 3 (Coder 5)

**PASS WITH NOTES.** The three rulings are built and the logs back the table. One real bug is open: an enemy in reach can be safe from the axe because of a tree far behind him.

Checked at `13658d52a` (`survival/axe-mix-1-squashed`), 25 Dec: the page's round 3, the whole code change, both log files. No Unity run. No stills or films of this round exist.

1. **Point C on the page is a real bug, by the code.** `Dig2Rig.cs:406` asks "is the crosshair on wood out of reach" before anything else. `WoodAxe.WoodTooFar` looks 30 m far. The enemy test (`LoopGun.cs`, `AxeTarget` and `Melee`) comes only later. So with an enemy inside the axe's 2.6 m and 70 degree arc, and the crosshair past him on a tree up to 30 m away, the press does nothing: no swing, no word, no sound. Not run. It needs an owner before the merge.
2. **The slide has no look at the ground behind him.** `LoopSwing.cs` moves him back up to 0.7 m through his collision. That stops him at walls. Nothing in it looks for an edge or a fire behind him. The gate ran on one flat spot. The page does not say this.
3. **With something solid behind him the slide stops short and the head should miss again.** The blow still counts. That is my reading of the code, not a run. The page does not say it.
4. **The cap is 0.7 m, the ruling said about 0.4 m.** The page says so and the log shows why: with 0.4 m the first blow is 34 cm off.
5. **Point B holds and is not mended.** On the 40 cm tree the head is inside the drawn trunk in 51 to 57 frames of 24 blows. The page's cause is a guess, and it says so.
6. **Small: one number has no line in the file.** The page says "1 to 3 frames while he slides" on the 20 cm tree. The two sliding runs in the file show 0 and 2.

**Holds up:**
- The table matches the logs in all seven rows. With the 0.7 m cap the head is within 8 cm in every measured blow.
- Outside the reach: 0 swings, no new line, no refusal sound, on the tree and on the log, in all seven runs. The gate now reads the game's own line and the refusal sound.
- The trunk line now uses the drawn radius (my old note 5).
- The blow count and the tree's fall are unchanged: 6 of 6 and 24 of 24.

**Not proved (the page says so):** the old Loop gate, padcarry and the sleeper gate on this code; how the slide looks.

**For the Lead:**
- Is a slide of up to 0.7 m accepted?
- Your ruling makes a press at far wood fully silent. The director's rule of 18 Dec (memory `every-action-answers`) wants every action answered by sight or sound, "including refused actions". Which one holds here?

---

### Older check
### Check: AXE-MIX-1, the reach ruling (Coder 5)

**PASS WITH NOTES.** The far miss is mended: outside the new reach no blow counts. The near miss is still open, and on the thicker trees in the game it should cover more ground than the page shows. That one needs the Lead.

Checked at `eb1073323` (`survival/axe-mix-1`) and `840285b61` (the squashed commit on `498873ce1`), 25 Dec, park read to add 243. Read: the page, the code change, the twelve reach runs, the gate files, 4 of the 20 blow stills and both strips. No Unity run.

**Update, 25 Dec, `47bdb1d9a` (squashed branch `18079f1c6`, page and one lines file only):** notes 2 to 8 are closed on the page. Note 1 is on the page as my sum and waits for the Lead. The axe gate has now its own file for the squashed commit, and it passed. The overhead feet box differs from run to run (squashed run: left moved in a box 31 x 10 cm, right 28 x 9 cm); Coder 5 has not found why it grew.

1. **Too near, the blow counts and the head misses, and the test tree hides how often.** The page says this for a 20 cm tree: 18 cm off at 1.04 m from its middle. The night scene's dead trees are 24 to 40 cm (`NightSettings.asset`), and wood is drawn twice as thick as its number (`sizeCWood: 2`). Counted from the drawn bark, the head lands from about 0.9 to 1.3 m. On a 40 cm tree that starts about 1.3 m from the middle, and the reach ends at 1.5 m. So most places where he can stand at a thick tree would miss. This is my sum from the page's table, not a run.
2. **Outside the reach the game tells him something wrong.** He aims at a tree from 1.5 to 4 m and swings. By the code the words are "the axe bites only wood: aim at a tree, a trunk or a round", with the refusal sound (`Dig2Rig.cs:433`, `LoopRig.cs:57`, `LoopSfx.cs`). The red padcarry run printed these words. The page says only that he swings in the air. The gate's "no prompt" reads the axe's label, not these words.
3. **Coder 3's probe will be out of reach, not "if".** On level floor the piece at 0.8 m is about 1.39 m from his chest, and the pieces at 1.0 m about 1.56 m. The limit is 1.3 m. Both places are in cw16 and cw17 and only print facts, so they will not go red. They will quietly report uncut wood. The lines are now `CwProbe.cs` 796 and 882.
4. **A third call in that probe is not on the page:** `CwProbe.cs:1248` (cw19) fells a stand tree from 1.3 m. That is inside the new reach, so it should still work.
5. **The trunk line tests half of the drawn trunk.** It uses a 10 cm radius (`AxeWorldGate.cs`, `ButtCm * 0.005`). The test tree is drawn with 20 cm. So "0 frames inside the trunk" does not cover the outer half.
6. **Three numbers on the page do not match the new gate file.** Overhead feet: the page says left 15 x 7 and right 27 x 9 cm, the file says 32 x 32 and 34 x 31. Overhead hips from blow to blow: the page says 0.0 cm, the file 1.0. The sideways clip's end: the page says 1.00 s, the file 0.58.
7. **No file shows the gate on the squashed commit.** The message says that it compiled and that the axe gate was green there. The gate file in it is the same file as on `eb1073323`.
8. **Small:** the two commits are not the "same tree", because they stand on different bases. The change itself is the same: I compared all 50 files, and the two that differ (`WoodAxe.cs`, `MixBody.cs`) carry the same edit.

Holds up:
- The table matches the twelve runs in all the numbers I compared. At 1.46 m the head is on the tree. At 1.28 m chest to bark it is 3 cm off the log.
- All the ways to count a blow in `WoodAxe.Hit` now test the reach, except the two that name the tree themselves (`LoopHaul.cs:122`, `LoopRig.cs:328`). Those two finish a tree already won, so they are right.
- From just outside: 0 blows counted, on the tree and on the log. The main gate passed.
- The squashed commit holds no film.
- The page's own weak points on the old Loop gate, padcarry and the sleeper gate match their files. The sleeper file is now this round's.
- My four earlier page notes are done. So are my eight notes on HULL-CAM-1 (`163594ac9`, points 10 to 17).

Not proved (the page says so): trees of another thickness, the log's edge between 1.28 and 1.33 m, cutting while he walks, slopes, slow frames, the rifle in his hands. The films and stills are from before the reach change.

For the Lead: what should happen when he stands too near? Your ruling, "a blow counts only where the head lands within 10 cm of the wood", is met at the far end and not at the near end.

### Older check

### Check: AXE-MIX-1, after the seven notes

**PASS WITH NOTES for the page and the change. One real bug is open and needs the Lead's word: from about 1.5 m on, the axe misses the wood and the tree still falls.**

Checked at `83c3bf61c` on `survival/axe-mix-1`, 25 Dec: the page, the code change, the main gate log and the three from further away, 4 of the 20 stills, and both sideways films around blow 2, frame by frame. I ran no Unity. Newest park note: add 231.

1. **The axe misses wood that the game lets him cut.** This is the page's own finding, and the logs prove it. The game counts a blow up to 2.6 m from a tree and 2.4 m from a log.

   | he stands | sideways, head to the wood | overhead, head to the wood |
   |---|---|---|
   | 1.34 m / 1.04 m | 0 cm | 0 to 5 cm |
   | 1.58 m | 6 to 10 cm | 21 to 22 cm |
   | 2.07 m | 56 to 58 cm | 67 to 71 cm |
   | 2.55 m | 100 cm | 103 cm |

   At every distance the tree fell in 6 blows and the log was cut in 4. The gate is red at all three further distances.
2. **The sleeper gate's lines in git are not from this round.** Coder 5 says that they are. Git shows the file last changed in `ff6c51d4b` at 06:58, in the one-handed round. The two-handed commit is from 13:37 and does not touch the file. So the page's "red with the same number" still has no log for the two-handed axe.
3. **One number on the page is old.** It says twice that the arms carry the hands 29 to 34 cm in the sideways cut (point 1 and the table). The new main log says 35 to 36.
4. **The new hips line proves less than its words.** It measures which way the whole body faces, and the code turns the body to the wood in every chop. It does not measure the hip bones inside the clip.
5. **The new trunk line looks at the middle of the axe head only,** and it leaves out the strike and the 0.15 s after it. The page says that it did not test the line on the old swing. The film is the better proof here, see below.
6. **Not run again after the last change:** padcarry, the sleeper gate and the old Loop gate. Coder 5 says so in the message. The page does not.

Closed from the last check:

- The test from further away is done.
- The second touch on the trunk is gone. In both films after blow 2 the head goes up beside the trunk and in front of it, not through it.
- The three "Not proved" lines are back, and the wording on the overhead hit is right.
- The four stills I opened carry the text of what the test placed.
- The wrists have a number now: at most 18 cm apart sideways and 25 cm overhead.

Holds up: the main gate passed. The code change in the game is one number, and the blows still come every 1.50 s. It merges without a clash with `survival/sleeper-1` at `16c32a84f`.

Not proved: cutting while he walks, slow frames, a slope, the rifle in his hands, a thicker tree, and any distance between 1.34 and 1.58 m.

For the Lead: note 1 is a ruling, because the reach is a rule of the game and Coder 5 has left it alone. The four old films are still in this branch's history, so how it is merged is also still your call.

### Older check

### Check: AXE-MIX-1, the two-handed round

**PASS WITH NOTES.** The numbers on the page match the gate's lines, and both hands are on the handle in the pictures. What happens at wood further away is not tested, and one blow hints at a limit.

Checked at `8b62c6712` on `survival/axe-mix-1`: the page, the code change, the gate's lines, all 20 stills, and parts of the four films in Coder 5's folder, some of it frame by frame. I ran no Unity. Newest park note read: add 229.

## Findings

1. **Both cuts were tested at one distance only, and blow 4 already falls short.** In overhead blow 4 the wood is 4 cm further from his shoulder (0.67 m, not 0.63). The head stops 5 cm short and the handle turns 6 degrees, so the hands did not both get where they were sent.
   - The game lets him cut a tree up to 2.6 m and a log up to 2.4 m from his chest (`WoodAxe.cs:32`). The test stood him 1.34 m from the tree and sent him to 1.0 m from the log.
   - `LoopGrip.cs` says it itself: an arm at its full length stops short. So from further away the axe may hit the air while the wood takes the damage. That is read from the code, not seen.
   - Asked for: the same gate line with him at about 1.5, 2.0 and 2.5 m.
2. **"Not proved" lost three lines from the last check.** Cutting while he walks, slow frames, and wood nearer or further. Walking matters more now: `MixBody.cs:633` turns his hips to the walker's facing in every chop, also when he walks.
3. **After each of the first five sideways hits the axe goes back to the trunk a second time.** In the side film, about 0.4 s after blow 2, the head rises and rests at the trunk at chest height for about 0.2 s, with the blade turned away from it (frames 76 to 80). No damage is counted. The page does not say it. I cannot tell from the film if it goes into the trunk.
4. **The stills lost their text.** The last round's stills said on the picture what the test had placed. These 20 say nothing. The page lists it (point 14), but the rule is on the still. The page says it for the films only (point 9).
5. **The page's words on the overhead hit do not fit the stills.** It says the arms look stretched far forward. In all four side stills the arms are folded and the end of the handle is at his neck.
6. **The two body changes have no gate line.** The hips were 57 degrees off the wood before; the page gives no number for after, and the gate prints none. The wrists were 0.66 m apart before; no number for after either.
7. **The sleeper gate's red line has no new log in git.** The lines file is the one from the last round. The page says red with the same number; I cannot check it for this commit.
8. **Lines that can no longer fail:** palm to handle, left palm, and the hand's turn. Coder 5 says so. They must not be read as proof of the grip.

**Closed from the last check:** both hands on the handle; the 29 cm foot step (now 15 x 7 cm left, 27 x 9 cm right in the overhead cut, and the page says so). The 116 degree turn is gone with the code that made it; its cause was never found, and the page says that.

**Holds up:** head to wood 0 cm in 6 of 6 and 0 to 5 cm in 4 of 4; carried 29 to 34 cm and 79 to 92 cm; 1.50 s from blow to blow; the tree falls at its own 6. Gate passed with 0 errors, padcarry green, the old Loop gate has the same 11 red lines. It merges without a clash with `survival/sleeper-1` at `16c32a84f`.

**Not proved:** a slope, the rifle in his hands, a thicker tree (the page says these three), and the three in note 2.

**For the Lead:** the four old films are still in this branch's history, so how it is merged is still your call. Films to watch: `films/axe_*_twohand.mp4` in Coder 5's folder.

### Older check

### Check: AXE-MIX-1, the three notes

**PASS WITH NOTES, as a stand-in.** The three things I asked for are done. The new measure shows one thing nobody has explained yet.

Checked at `bc17a9cc3` on `survival/axe-mix-1`: the code change, the page, the gate lines, all 22 stills. I ran no Unity. Newest park note: add 222 (one-handed clips are not for the director).

1. **The fourth overhead blow turns the hand 116 degrees; the first three turn it 84.** Everything else the log prints is the same in all four, but for 2 degrees of bend. It is the blow that cuts the log through. The page gives "84 to 116" and does not say that it is one blow. In the stills blow 3 and blow 4 look alike. The cause is not known.
2. **No gate line judges the hand's turn or bend.** They are printed only. The line "he stands the same in every blow" reads the hips and the chest, so it stays green over the jump in note 1.
3. **"Nearly all of it is twist" is worked out, not measured.** The log has the hand's bend after the step, but not the bend in the clip before it.
4. **The films are from the run before.** The page says so. They carry no text, only their file names say stand-in.

**Closed:** the hand's turn is measured after the new step; palm and handle are taken again after it (0.9 cm in ten of ten); all 22 stills carry the stand-in text and what the test placed.

**Holds up:** the head is 0 cm from the wood in ten of ten; the gate passed with 0 errors. The new code only measures; the swing itself is not changed.

**Still open from the check below:** the four films in the branch's history (the Lead's call at the merge), the old Loop gate's 11 red lines, the unsteady wind line, both hands on the handle, no foot step.

### Older check

### Check: AXE-MIX-1, after the send back

**PASS WITH NOTES, as a stand-in.** The axe head is on the wood in every blow now, and the test measures it. It is not for the director before the two-handed clips.

Checked at `8199af810` on `survival/axe-mix-1` (the fix is `85d39b9a9`): the code change, the page, all the gate lines, both swing sheets, and the hit stills of blow 1 (both cuts) and blow 3 (overhead). I ran no Unity. Newest park note: add 221.

1. **A plain merge brings four films into the play branch's history.** They went in by mistake in `ff6c51d4b`, 13 MB, and came out again in `8199af810`. Coder 5 says so. The rule is no mp4 in git. One squashed commit would leave them out; how it is merged is the Lead's call.
2. **The mend goes past the wrist's own limit, and nothing measures it.** `LoopGrip` bends the wrist at most 70 degrees (`wristMax`). The new step turns the hand after that, with no limit. The recorded wrist angle is taken before the new step, so it does not show the real bend. The gate does not read it.
3. **The recorded distance from palm to handle is wrong on the clips.** `PalmCm` (`LoopGrip.cs:237`) still uses the handle's direction and the palm from before the new step. Only tests read it, but the grip gate judges by it.
4. **The old Loop gate is red: 11 lines, and a timeout.** None is about the swing. It was not run on the branch's start, so nobody knows which lines are old. The page says so.
5. **The wind line in padcarry is unsteady.** Red once with 1.2, 7.2, 1.2 metres a second, green once with 0, 6, 0, on the same code. In the red run a wind of 1.2 was there before the switch. No axe code is in that line.
6. **The stills still say nothing on themselves.** The page now lists what the test placed and that all of it is the stand-in.

**Holds up:** head to wood 0 cm in 6 of 6 and 4 of 4 (before: 44 and 57 cm), and the stills agree. The blade's edge is 9 cm further, so it is in the wood. The tree still falls at its own 6 blows. The gate passed with 0 errors. It merges without a clash with `survival/sleeper-1` at `1f88dd04e`.

**Still owed in the final clips:** both hands on the handle, and no 29 cm foot step.

**Not proved:** cutting while he walks, on a slope, with slow frames, or at wood nearer or further than the test's 1.05 and 1.13 m from his shoulder.

### Older check

### Check: AXE-MIX-1, the axe cuts on Mixamo clips (stand-in)

**SEND BACK, for one fault: in the overhead cut the axe misses the log, and the test does not see it.** The rest holds, with notes.

Checked at `46bea9e7d` on `survival/axe-mix-1`: the page, the code, the gate and its lines, all ten stills, and two of the four films frame by frame (parts of both overhead films and of the sideways side film). I ran no Unity. Newest park note: add 219.

1. **At the overhead hit the axe head is in the air, past the log and beside the cut mark.** See `overhead_blow_1_play.jpg`, `overhead_blow_4_play.jpg` and the same two from the side. These are the gate's own pictures of the hit frame. The yellow ring is where the wood is cut. The head is roughly half a metre from it. The page does not say so.
2. **The gate does not test where the head is.** The number exists already: `LoopGrip` records it at every hit (`HeadAimCm`, `LoopGrip.cs:223`). The older probe has a limit for it, 10 cm (`LoopGripProbe.cs:238`). The new gate reads neither. "The hit frame shows the clip's hit" says nothing about the wood.
3. **The two red gates have no lines in the repo.** Sleeper and padcarry are only on the page. The wind line in padcarry may be older or new; the page says that is not known. Run it once on the branch's start.
4. **The old Loop gate was changed but not run.** The page says so.
5. **"Shin height" does not match the stills.** At the sideways hit the handle meets the trunk above his knee, and the log gives his hand 72 cm up.
6. **Nothing is written on the stills.** The tree and the log were placed by the test, the axe was given, and the clips are a stand-in. Only the film names say the last one.

**Known and named on the page:** one hand on the handle, and the left foot steps 29 cm. The order (park add 214) wants both hands and planted feet, so this cannot be the final cut.

**Holds up:** the table matches the log. The tree fell at its own 6 blows, and the swing's clock and damage are not in the change. Blow to blow is 1.53 s. All blows show the same pose. It merges without a clash with `survival/sleeper-1` (`1f88dd04e`), `survival/turn-aim-1` and `survival/foot-prints-1`.

**Not proved:** cutting while he walks, on a slope, or with slow frames. The gate ran at a forced 30 pictures a second on flat ground.
