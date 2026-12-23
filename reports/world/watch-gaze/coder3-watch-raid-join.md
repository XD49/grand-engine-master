# WATCH-PLAY-1: the gaze joined to the raid clock, and the Checker's notes on step 2

## Gaps first
1. Not played by a person. Bot only, at night.
2. One run of the siege field found him 8.8 s after the beat, not 5. The gaze sat 3.8 s in "turning" for a turn of 1 degree. The next run took 3 frames. I believe it was one long frame right after the first beat, but that run had no frame count. The log now prints the frame, so the next one will show it.
3. The raid clock is OFF in the crash world (switch `raidInCrash`). Lead's ruling: nothing beats at the crash site. `Begin(null, place)` is not tried.
4. The last blast does not blind the eye yet. `SwarmSleeper.Blasted` is not hooked.
5. His death does not end the clock. Only "free" does.
6. A carried or dropped core being silent is in the code and is NOT tested (silent 0 in every run).
7. The pale blind light does nothing on the siege field. The field has no wide search light to make pale.
8. A real core's beat was checked only on the siege field. Hiding and escape were checked only in the crash world. No run has both, because the siege field has no cover from the eye that I know of.
9. Stills 2 to 6 of step 2 were FORCED: the beat was given by hand. Their captions say so from the next set. Still 5 is aimed at the lost spot from the next set. The new set comes with the hull swap.

## For Coder 2 (I edited WatchBeam/ on the Lead's ruling of 12-24)
`WatchBeamRig.Set(eye, landing, widthM, colour, strength, found = false, dim = true)`.
- `dim` is new and last. The default is the old behaviour, so no caller changes.
- `dim = false`: the pool, shaft and shadows are drawn, the view is not dimmed.
- Four small edits in `WatchBeamRig.cs`: the argument, a field `dims`, line 74 (`found && dims`), and `Release()` sets it back.
- The gaze passes `dim` only while it is locked on him. During the 5 s on the lost spot the pool stays and the dimming goes.

## What is built
- `WatchGazeSettings.raidOnField` (on) and `raidInCrash` (off).
- While the gaze runs on a field with sleepers it sets `SwarmSleeper.WatcherRaid` each frame. A beat then makes no machines.
- Found: `RaidClock.Begin(sleeper, its place)`. Free: `End()`. A flash: `Hold(10 s)`.
- The gaze now hears `SwarmSleeper.Beat` and no longer reads the beat counter.
- The gaze writes each change of state to the log, with time and frame.

## Measured (bot)
| What | Result |
|---|---|
| Siege field, switch on, the first beat | 0 machines, clock stands |
| Found | wave 1 (2 machines) 0.0 s after found |
| Fire out after found | raid goes on, wave 2 (3 machines) 22.0 s after wave 1 |
| A flash | next wave moved from 14.4 s to 24.2 s off |
| Free | clock stopped, living machines stay |
| Dimming 4 s into the wait on the lost spot | pool strength 1.00, dimming 0.00 (seeds 1, 2) |
| Crash world, seeds 1 to 3 | pass, 0 exceptions |
| Step 1 check, seeds 1, 2 | pass |

## The seed 3 line that failed twice
The cause is found, and it was my bot. The wait for "turned away" had slipped behind a comment mark. The line was then read 0.3 s after the fire went out, in the middle of the turn back. The game was right each time. Fixed; seeds 1 to 3 pass.
