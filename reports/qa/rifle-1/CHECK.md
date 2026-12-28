# Check: RIFLE-1, corrected page

**PASS, closed.** Checked at `7e739e605` on `survival/watch-beam-1`. I ran no Unity.

- My notes are in: the fix is dropped, and the two wrong numbers are corrected.
- Line F matches `f_lines.txt`: 18 logs, 14 passed and 4 failed. The failed ones have 6, 1, 8 and 5 crashes into bare ground, all in round 3 and all under 1 m. No passed one has any.
- Both lines are mended on `survival/sleeper-1` by `37a1c3e91`.
- Not proved: no new F run. The page says so.

## Older check

# Check: RIFLE-1, why the swarm gate's rifle line flips

**PASS WITH NOTES for the cause. The proposed fix is not needed: the play branch already has one.**

Checked at `0d77a4826` on `survival/watch-beam-1`, against `SwarmGate.cs` there and on `survival/sleeper-1`. I recounted every hit in `rifle_lines.txt`. I ran no Unity. Newest park note: add 215.

1. **The same line was already mended on 23 Dec.** Commit `37a1c3e91` is in `survival/sleeper-1` and not in `survival/watch-beam-1`. There the 14 shots at the running group are only logged ("not judged: luck decides the kills"). The judged line is a new one: two machines standing in line, no spread, done twice with the same result.
2. **That new line passes in the logs on the play branch.** Examples: `reports/env/env-1/gates/life_run1.txt:9`, `life_run2.txt:9`, `reports/loop/swarm-faults/gates.txt:60`, `reports/loop/watch-raid-clock/gates.txt:93`. In `life_run2` the group shots killed 0 and the judged line still passed.
3. **A second fix in check 2 would clash with it.** The page does not say it looked at the play branch.
4. **"10 should land" is too high.** Only 1 to 4 shots hit nothing, but other shots hit a different machine. A direct hit on the logged machine came 10, 13, 10, 9, 9 and 6 times of 14.
5. **"Machines aimed at" is not what was logged.** The logger notes the nearest machine when the shot leaves. The gate picks its target up to 40 frames earlier. In runs 4, 5 and 6, shot 5 hit the machine that had been nearest before.

**Holds up:** 40 health and 8 a direct hit, so 5 direct hits. The table's results, kills and damage match the lines. Run 1 failed with more damage than runs 3, 4 and 6. The health was doubled in `2f5817e87`. Slow frames do not explain it. The gun is not at fault in these runs.

**For the Lead:** nothing to order from Coder 4 here. On `survival/watch-beam-1` the old line stays red now and then until that branch takes in the play branch.

**Not proved:** I did not run either version of the check.
