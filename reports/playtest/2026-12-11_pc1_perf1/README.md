# PC1 laptop re-measure after PERF-1, 11 Dec 2026

Build: explore/frontier-ring1 0d196f59. Compile: 0 errors (25 warnings). Same machine, editor view (1920x888 maximised, vSync off) and
walk/scoop script as 2026-12-11_pc1_perf: 180 s per weather, 20 scoops per weather, window focused throughout.

## Cons first

1. **Hauling the trunk kept stalling** (scripted run, Survival_Fire). From 355 kg the script cut rounds and dragged straight toward the fire:
   "stuck: too heavy here" at 305, 288, 254, 238, 221 and 204 kg; at 271 kg it moved 10.5 m in 150 s (0.07 m/s). It never got the trunk home
   (31 m left at the end, trunk 3.4 m, 11 rounds cut). One later tap F did not grab the end (script stood 1.83 m away: its own positioning).
   One straight route, not hand play: I cannot say whether a person finds a way.
2. **Popping or stepping of the snow surface: not judged.** I did not watch it by eye. The still pairs below compare one frozen moment only.
3. **Not a player build** (editor), and scripted walking, not hand play. The trunk also differs from the old run in other merges, not only PERF-1.
4. The repo's felling test tool leaves "Assertion failed" in the editor log when it leaves Play (2 times, 2 runs). The measurement runs ran before it.

## Frame times (old = 79aace5c, new = 0d196f59). 1% low = fps over the slowest 1% of frames, computed the same way for both.

| Scene | Weather | avg fps old -> new | 1% low old -> new | worst ms old -> new | p99 ms new | frames >33 ms old -> new |
|---|---|---|---|---|---|---|
| One | calm | 123.0 -> 138.7 | 33.8 -> 51.2 | 41.5 -> 40.0 | 17.1 | 20 -> 1 |
| One | snowfall | 45.1 -> 127.4 | 28.2 -> 44.8 | 44.1 -> 40.1 | 19.5 | 67 -> 3 |
| One | blizzard | 42.6 -> 107.4 | 26.8 -> 40.7 | 67.2 -> 33.8 | 21.8 | 126 -> 1 |
| One | clear | 132.1 -> 125.0 | 35.2 -> 43.2 | 39.1 -> 42.0 | 19.0 | 23 -> 12 |
| Fire | calm | 49.2 -> 142.5 | 28.4 -> 56.3 | 42.3 -> 28.2 | 15.8 | 64 -> 0 |
| Fire | snowfall | 42.6 -> 135.1 | 27.0 -> 50.0 | 67.5 -> 39.6 | 17.1 | 113 -> 1 |
| Fire | blizzard | 40.7 -> 98.4 | 26.7 -> 34.0 | 48.2 -> 37.8 | 27.2 | 184 -> 8 |
| Fire | clear | 41.9 -> 122.0 | 26.0 -> 40.8 | 91.7 -> 43.8 | 19.4 | 150 -> 24 |

No frame over 50 ms in any of the eight runs. Fire blizzard is still the heaviest. One clear's average is 5% lower than before (cause not traced).
I did not repeat the profiler passes, so per-method costs of what is left are not measured.

## Felling and fire (the repo's TrunkVideo.RunFell and RunRound: simulated real keys, calm, Survival_Fire)

Worked: hold F fells the dead tree (6 blows, 7.0 m, 355 kg); hold F cuts rounds (about 17 kg of trunk each); tap F grabs an end; tap F picks a
round up; carried 45 m at 1.16 m/s; X puts it on a Big fire (caught in 4 s of the tool's time-lapse). 0 errors counted by the tool.
Not tried: splitting a round into logs, and any of it in a blizzard or at night by hand.

## Fall-through / floating (the repo's PerfCheckTools.Check on this laptop, Survival_One): PASSED

19.2 m walks with no jumps (feet 0.00-0.05 m above support); a body teleported onto a fresh pit and a fresh 0.6 m drift, firm and drawn
collider, never sank through or floated. Blizzard stills, PERF-1 drawing vs full redraw: identical (0 pixels differ), 54 of 56 chunks coarse.

Raw frames: one_frames.csv, fire_frames.csv (weather, ms, focused, scoop held). Test lines: trunk_and_collider_test_log.txt.
