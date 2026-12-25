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
