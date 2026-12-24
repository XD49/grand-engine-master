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
