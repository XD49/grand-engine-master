# Check: TURN-AIM-1, the hole in the gate closed

**PASS.** The gate now goes red if there is no rifle, no turn step, or less than 0.2 s in one. All my page notes are in.

Checked at `f217a6bc5` on `survival/turn-aim-1`: only what changed since `6ef939f11`. I ran no Unity.

- The new run: rifle there, 1 turn step of 0.77 s each way, at most 8 and 10 degrees off, 6 while walking. The gate passes with 0 errors.
- Both bench lists are in the repo. They have the same 21 red lines, all about climbing. One differs by 0.01 s.

**Not proved:** the new check was not seen going red. Crouching, slopes, other angles and slow frames were not run.

## Older check

# Check: TURN-AIM-1, the rifle stays on the view through a turn step

**PASS WITH NOTES.** The cause and the fix hold, and the red line is green in the crash world. The new check has a hole that should be closed (note 1).

Checked at `6ef939f11` on `survival/turn-aim-1`: the page, both logs, the one changed line in `MixBody.cs` and the new check. I ran no Unity. Newest park note: add 216.

1. **The new check would pass if he never took a turn step.** It only looks at the rifle while he is in one, so with no step the worst angle is 0 and the line is green. It would also be green if the rifle were missing. The log prints "1 turn step(s)", so this run is real. But the old test passed for this very reason: he never turned.
2. **"Before" and "now" are not the same build.** The "before" log still has the old HUDs on screen, and the "now" log does not. The page does not say on which commit "before" ran. The angles are still convincing: the first 0.7 s and the walk after the first reading are the same in both.
3. **The bench gate's 21 red lines are not in the repo.** "The same with and without the change" rests on the page's word. The page says that the second run did not quit by itself.
4. **The same line also changes the crouched turn step, which was never run.** The page says crouching is not tested, but not that the new code runs there.
5. **The gate runs at a forced 30 frames a second.** The page does not say so.
6. **"What the director saw" has no source.** This came from a red gate line. I found no word from the director about it.

**Holds up:**
- The cause. In the "before" log the chest is turned back by 0 degrees in the step, and the rifle goes 18 and 19 degrees off. Now the chest is turned back by up to 18, and the rifle stays within 8 and 10.
- Walking and aiming: 16 degrees before, 6 now, limit 12 unchanged. The older logs on the play branch say 18.
- The old green runs had no turn before the walk. `SLEEPER-FIX-1.md:9` says the same.
- One line of game code changed, and no number.
- It merges without a clash into `survival/sleeper-1` at `5db476ec6` and with `survival/foot-prints-1` at `da9698d7e`.

**Not proved:** other angles, a slow mouse sweep, crouching, a slope, and all gates other than this one.
