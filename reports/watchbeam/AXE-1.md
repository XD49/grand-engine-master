# AXE-1: the axe's blow lands at the same angle on a fast and a slow frame

Coder 2, 24 Dec 2026. To the Checker and the Lead together. Commit 5fb45019b on survival/watch-beam-1, one file: `Loop/LoopSwing.cs`. The check and its -28 limit are unchanged. All runs line by line: `axe_lines.txt`.

## Weak points first

1. **My first version of this fix was wrong and failed 10 of 10.** Commit 423851b45, never pushed. It counted the same blow again on every frame of the follow-through (22 to 60 contacts, where there are 3). The gate caught it.
2. **One launch never reached the game.** Plain run 5: the editor hung while starting and my 30-minute limit closed it. It is neither a pass nor a fail. Run 6 is its replacement. Why it hung: not known.
3. **The check can no longer fail because of a late frame.** The fix puts the pose at -25 in the contact frame, so the angle there is -25 by construction. The check still catches a missing blow, a blow counted twice, or a wrong hit pose.
4. **After a late frame the arm jumped 27 to 30 degrees in the next frame.** Filmed and seen on stills (below). Mended by the second step, 6adb2b769: now 15 degrees at most. The price is on the way back, where the arm now makes up the lost time: steps up to 16 degrees there, against 11 before.
5. **One case is not handled:** a frame longer than the rest of the swing would skip the blow's contact. The longest contact frame here was 114 ms. Old code has the same gap.
6. **The slow frames were forced** by a sleep of 15, 35 or 55 ms on top of the frame's own time, just before the hit.
7. **Only the sideways cut into a standing tree is run by this check.** The overhead cut into lying wood uses the same lines but was not run.
8. **The full gates are not all green**, but no line is red that was not red before the axe work (table at the end). In the Loop gate the editor did not have the focus: the held mouse was not counted, the gate held the strike itself. So holding the mouse to chop is not proven by this run.

## The cause

The hit lands in the first frame after the hit moment. A slow frame comes late, and the old code showed the angle of that late time, already in the follow-through. 45 ms late gave about -31 degrees instead of -25.

## The fix

The frame that lands the hit shows the hit pose itself. The swing's own clock is untouched, so the swing takes the same time and the next frame goes on as before.

## Results

| Code | Frames | Passed | Angle at the blow | How late the frame came |
|---|---|---|---|---|
| Before (2c3a48e94) | forced slow | 0 of 2 | -25.0 to -39.6 | 0 to 77 ms |
| First version (423851b45) | plain | 0 of 5 | 56 to 60 contacts counted for 3 blows | |
| First version (423851b45) | forced slow | 0 of 5 | 22 to 24 contacts counted for 3 blows | |
| **This fix (5fb45019b)** | plain | **5 of 5** | -25.0 every time | 1 to 29 ms |
| **This fix (5fb45019b)** | forced slow | **6 of 6** | -25.0 every time | 32 to 84 ms |

On plain runs the swing's old code failed now and then: 1 of 4 on 38cf2adab, 0 of 1 on 14ab78a70, 1 of 4 on ec9ca0f22 (RERUN-1).
Six forced slow runs because the first was a trial before the ten. A pass is the gate's own line: 3 of 3 contacts at the hit pose.

To repeat the test: `axe_watch/` holds the code that forces the slow frames and prints the "AXEW blow" lines, as text so the game does not compile it. Copy both files to `Assets/_TmpC2/Editor/` without the `.txt`, then start the editor windowed with `-executeMethod AxeWatch.Run`; `AXE_SLOW=1` in the environment forces the slow frames.

## The arm by eye (24 Dec, 22:10)

Weak points first.
- With the fix the late step has moved, not gone: the arm stands at the hit pose (-25) in the late frame, and the NEXT frame takes 27 to 30 degrees at once (-25 to -52 .. -55). In normal play that step is 8 to 13 degrees, in the old code after a late frame 1 to 18.
- From the side it reads as the axe settling into the cut: the head moves little there. That is one person's eye on stills. Nobody has seen it move.
- From the game's camera his body and the trunk hide the axe head from just before the hit until several frames after, in the old code and the new. I saw no skip there.
- In the fourth blow the body stands up straight in the very frame of the hit. It does so in the old code and with nothing forced too: an old fault, not from this fix. The Lead: note it, do not chase it now.
- Thin dead tree and sideways blows only; not the overhead blow, not other trees.
- The two extra pictures a frame make every frame slower (most 25 to 52 ms, one of 82 ms with nothing forced), so the swing is shown in fewer steps than in the game.

What was filmed: the Loop gate's own axe part, four blows a run, four frames before the hit, the hit, six after. FORCED: the frame of the hit held back 15, 35, 55 ms and as long as the frame needs.
- New code, forced: arm at -25 at the hit in 4 of 4 blows; the gate's line passes, 3 of 3. `axe_watch/arm_new_forced_side.png`, `arm_new_forced_game.png`
- Old code, forced: -32, -36, -54, -31; the gate's line fails, 0 of 3. `axe_watch/arm_old_forced_side.png`, `arm_old_forced_game.png`
- New code, nothing forced: 4 of 4. `axe_watch/arm_new_plain_side.png`


## The second step (6adb2b769, 25 Dec)

The Lead's order: spread the step after a late hit over 2 to 3 frames, the hit frame and the damage as they are.

After the hit the follow-through starts from the hit pose, whatever the clock says, and takes two frames at least. The time lost is made up on the way back, so the swing ends when the rig's does. With no late frame and none longer than 79 ms the swing is drawn by the clock, as before.

| Code | Frames | The first three steps after the hit, degrees, blow by blow |
|---|---|---|
| Before any fix (2c3a48e94) | hit forced late | 18 5 4 back / 17 3 4 back / 1 6 6 back / 11 7 6 |
| First step (5fb45019b) | hit forced late | **27** 3 3 back / **29** 1 back / **30** 4 back / **30** 1 back |
| **Second step (6adb2b769)** | hit forced late | 15 9 6 / 9 12 7 / 15 11 4 / 15 12 3 |
| **Second step (6adb2b769)** | nothing forced | 4 13 8 / 6 12 8 / 6 7 7 / 3 6 10 |

"Back" = the arm is already on its way back. The check: plain 1 of 1 (two more were planned and not run), forced slow 3 of 3. Lines in `axe_lines.txt`.

Moving clips, not in git, on this laptop: `axe_new_forced_side_slow4x.gif`, `axe_old_forced_side_slow4x.gif` (before any fix), `axe_new_plain_game.gif` (the game's camera, real speed). They hold four frames before each hit to six after, not whole swings. Nobody but me has looked at them.

## The full gates on 6adb2b769

Compared line by line with the last full run before the axe work (ea8d7330b). Nothing new is red.

| Gate | Before | Now | Red lines now |
|---|---|---|---|
| Compile | ok | ok | 0 |
| Free climb | red | red | the same 8 |
| Move, Snow, Grid play | green | green | 0 |
| One world | red | red | the same 2 (clear midday sky; the drift window's cost, 3.12 before and 3.37 ms now) |
| Climb and body (Anim) | red | red | the same 11 |
| Loop | red | red | one fewer: the axe line, 2 of 3 before, passes now. The rest are the same, and it still runs into its time limit |
| Swarm | 3 red | 2 red | the rifle line and the wall row, both known. The far shot (2c) passed this time |
| Tests | 130 of 130 | 130 of 130 | 0 |
