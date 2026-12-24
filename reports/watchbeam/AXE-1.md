# AXE-1: the axe's blow lands at the same angle on a fast and a slow frame

Coder 2, 24 Dec 2026. To the Checker and the Lead together. Commit 5fb45019b on survival/watch-beam-1, one file: `Loop/LoopSwing.cs`. The check and its -28 limit are unchanged. All runs line by line: `axe_lines.txt`.

## Weak points first

1. **My first version of this fix was wrong and failed 10 of 10.** Commit 423851b45, never pushed. It counted the same blow again on every frame of the follow-through (22 to 60 contacts, where there are 3). The gate caught it.
2. **One launch never reached the game.** Plain run 5: the editor hung while starting and my 30-minute limit closed it. It is neither a pass nor a fail. Run 6 is its replacement. Why it hung: not known.
3. **The check can no longer fail because of a late frame.** The fix puts the pose at -25 in the contact frame, so the angle there is -25 by construction. The check still catches a missing blow, a blow counted twice, or a wrong hit pose.
4. **After a late frame the arm jumps.** The next frame goes on by the clock, so the follow-through starts part-way in. Nobody has looked at this by eye.
5. **One case is not handled:** a frame longer than the rest of the swing would skip the blow's contact. The longest contact frame here was 114 ms. Old code has the same gap.
6. **The slow frames were forced** by a sleep of 15, 35 or 55 ms on top of the frame's own time, just before the hit.
7. **Only the sideways cut into a standing tree is run by this check.** The overhead cut into lying wood uses the same lines but was not run.
8. **Not run yet:** the whole Loop gate to its end and the other gates on this commit. They come with the two snow fixes.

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
