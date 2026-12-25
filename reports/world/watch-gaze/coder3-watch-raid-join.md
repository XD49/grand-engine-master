# WATCH-PLAY-1: the gaze joined to the raid clock, and the Checker's notes on step 2

## Gaps first
1. Not played by a person. Bot only, at night.
2. One run of the siege field found him 8.8 s after the beat, not 5. The gaze sat 3.8 s in "turning" for a turn of 1 degree. The next run took 3 frames. CORRECTED (Checker): it was NOT one long frame. The game caps a frame at 0.33 s, so 3.8 s of turning is at least 12 frames. The cause is not known. Three later runs turned 1.0 degree in 3 to 4 frames. The log now prints the angle and the frame. Lead 12-24: no hunt now, note it if it comes again.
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
| A flash | next wave moved from 14.0 s to 23.8 s off (last run; an earlier run of this page read 14.4 to 24.2 s) |
| Free | clock stopped, living machines stay |
| Dimming 4 s into the wait on the lost spot | pool strength 1.00, dimming 0.00 (seeds 1, 2) |
| Crash world, seeds 1 to 3 | pass, 0 exceptions |
| Step 1 check, seeds 1, 2 | pass |

## The seed 3 line that failed twice
The cause is found, and it was my bot. The wait for "turned away" had slipped behind a comment mark. The line was then read 0.3 s after the fire went out, in the middle of the turn back. The game was right each time. Fixed; seeds 1 to 3 pass.

## Added after the Checker's notes on 1cf7b34f5
1. Gap 2 above is WRONG as written. The game caps one frame at 0.33 s, so 3.8 s in "turning" was at least 12 frames, not one long frame. The cause is open. The log now prints the angle at the start of each turn and the frame. Three runs since then all turned 1.0 degree in 3 to 4 frames.
2. Seed 3 after the bot fix: the run gave the same fact file as the one in 96fa37a13, so git shows no change.
3. New line: the wave after the flash really came late. Wave 4 was 14.0 s off at the flash and came 24.0 s after it. He was still found.
4. New line: free, then found again by the same sleeper. The clock ran on from wave 4, not from wave 1. Wave 5 came 15.0 s after found, 10 machines.
5. True as you read it: the Insert key gives no sleeper, so a raid started that way begins at wave 1 each time. It is a test key only.
6. The flash numbers in the table came from an earlier run. The fact file is right: 14.0 to 23.8 s.
7. Still 5 again shows no pool. Coder 2's light goes out whole while something hides him from the eye, so there is no pool to show while he is behind cover. The caption was wrong, not the camera. The still now shows him hidden with the light out.
8. The stills' captions are in `reports/world/crash-watcher/stills_gaze_hull.txt`. Stills 2 to 6 say FORCED.

## Added after the Checker's notes on 9a3eaa482

1. "Found" comes 5.0 s after the beat on the siege field. The bot's line still says "Systems: about 10 s". The 5 s is the turn (about 1 degree there) plus the 5 s settle. Systems' 10 s is not met when the eye already looks near him. I did not report this gap before. It needs a ruling: is 5 s right when the eye is already near, or must the hold be longer.
2. FORCED was only in the captions file. It goes onto stills 2 to 6 themselves in the next push.
