# Check: AXE-MIX-1, the two-handed round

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

## Older check

# Check: AXE-MIX-1, the three notes

**PASS WITH NOTES, as a stand-in.** The three things I asked for are done. The new measure shows one thing nobody has explained yet.

Checked at `bc17a9cc3` on `survival/axe-mix-1`: the code change, the page, the gate lines, all 22 stills. I ran no Unity. Newest park note: add 222 (one-handed clips are not for the director).

1. **The fourth overhead blow turns the hand 116 degrees; the first three turn it 84.** Everything else the log prints is the same in all four, but for 2 degrees of bend. It is the blow that cuts the log through. The page gives "84 to 116" and does not say that it is one blow. In the stills blow 3 and blow 4 look alike. The cause is not known.
2. **No gate line judges the hand's turn or bend.** They are printed only. The line "he stands the same in every blow" reads the hips and the chest, so it stays green over the jump in note 1.
3. **"Nearly all of it is twist" is worked out, not measured.** The log has the hand's bend after the step, but not the bend in the clip before it.
4. **The films are from the run before.** The page says so. They carry no text, only their file names say stand-in.

**Closed:** the hand's turn is measured after the new step; palm and handle are taken again after it (0.9 cm in ten of ten); all 22 stills carry the stand-in text and what the test placed.

**Holds up:** the head is 0 cm from the wood in ten of ten; the gate passed with 0 errors. The new code only measures; the swing itself is not changed.

**Still open from the check below:** the four films in the branch's history (the Lead's call at the merge), the old Loop gate's 11 red lines, the unsteady wind line, both hands on the handle, no foot step.

## Older check

# Check: AXE-MIX-1, after the send back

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

## Older check

# Check: AXE-MIX-1, the axe cuts on Mixamo clips (stand-in)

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
