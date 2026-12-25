# Check: CLIMB-SNOW-1, he climbed on plain snow (Coder 6)

**PASS WITH NOTES.** With bare hands, W down over a slope no longer takes hold, on all five seeds. The bug that blocked play is gone in the logs. Point 1 needs a look before he plays.

Checked at `28856d1f6` (`survival/hud-sleeper-1`) and `04a49c3b9` (page, logs, climb gate). I ran no Unity. Newest park note: add 232.

1. **Space may do nothing at the edge of a slope. Read from the code, not run.** `FreeClimberSlope.cs`, `AtSlope()`: a 42 to 60 degree slope within 0.9 m ahead still blocks the jump (`NoJump`), also when he goes down it. Before, W took hold there. Now nothing does, so W + Space gives no jump and no hold. The decision is "Space at an edge jumps" (`climb-play-verdict-12-22`, 23 December). No log presses Space there.
2. **"Never takes hold" is shown for bare hands only.** Every walk log says "gear False". In `FreeClimberMore.cs`, `FromTop()`, the line `bool slope = !Gear && ...` keeps the old way with the gear on: he turns round and holds on the edge "as on any face". The new switch does not reach that line. The page does not say this.
3. **The drops are deeper than the page says.** "2.5 to 5 m" is the height 5 m in from the foot. The walks go on down. On seed 2 he went down 7.3 to 9.5 m each time. The two hurts by a fall came on 11.7 m (seed 1, five falls) and 8.5 m (seed 2), not on 2.5 to 5 m.
4. **The death at the 12.8 m drop has no log.** "12 m down in 1.5 s, dead" is in no file in `reports/climb/runs/`. "With the old rule he died in the same run too" rests on an exception at the end of `snow_walk8_seed1_old_rule.txt`; no line there says he died. The page also does not say that this old-rule run ended with an exception.
5. **One of the four red lines is on a slope this change does touch.** The page says "on faces this change does not touch". `lane 55 rock: does not climb` is a 55 degree slope, inside 42 to 60. The code acts only on a key that points down, and that lane goes up, so the lost key is still the likely cause.
6. **The climb gate and ANIM-2 did not run on the play branch's climb code.** They ran on the climb branch, which has more in it: `FreeClimberTopKey.cs`, and changes in `FreeClimberKeys.cs` and `FreeClimber.cs`. The page names the build for the crash world gates only.
7. **Taking `28856d1f6` also brings CLIMB-SPEED-1.** The message calls it "`16c32a84f` plus the fix". That part passed its own check.

**Holds up:**
- Old rule on seed 1: 4 of 9 ways and 6 of 6 drops took hold. New rule: 0 of 9 and 0 of 6; seeds 2, 3, 7 and 13: 0 of 36 ways; seed 2: 0 of 10 drops.
- All climbs left in the walks go up, on faces of 43 to 56 degrees. S moved him within 0.6 s each time he stood still.
- The feet table matches the logs: 25, 8 and 32 cm at the most.
- ANIM-2: 66 red lines, word for word the same as before the change.
- Climb gate, second run: PASSED, 0 errors, keys lost three times. W over the top of five slopes: 0 holds.
- The HUD gate with the new Alt+R lines and the legs gate: PASSED, 0 errors.
- The switch is off in the code, and the settings file does not turn it on. The branch merges with `survival/sleeper-1` without a clash.
- The two notes on the CLIMB-SPEED-1 page are mended. That job is closed.

**Real bug left open, and the page says so:** on seed 2, W held up the snow bank at (41.9, -2.8, -111.9) stops him in the climb. It came back in all 7 tries, with both rules. S frees him.

**Not proved:** points 1 and 2 in a run; a hand play; the night and walk gates of the crash world on this build; that S or a sideways key still takes hold on a slope (no log shows it).

**For the Lead:** the page says this takes back a wish of the director for slopes. His words of 23 December are about "the ledge", and ledges are unchanged. But on 22 December he also said "at a certain degree it is all climbing". Going down a 42 to 60 degree slope is now a walk or a slide. He should be told.
