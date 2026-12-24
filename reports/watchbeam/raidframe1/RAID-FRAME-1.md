# RAID-FRAME-1: where a raid frame goes

Coder 2, 24 Dec 2026. To the Checker and the Lead together. Code measured: 4a89f59e5 (survival/sleeper-1, the build the director plays). Branch survival/raidframe-1 adds a probe and this page only. No game code or settings file is changed; the cuts were set in memory for the test.

**Short answer:** at 40 machines a frame takes 22 ms, not 30. It is 14 ms before the raid. Of the 8 ms the raid adds, about 5.5 ms is trodden snow: the ground redraw and the footprints (wave 6, from the profiler). The machines' own code is under 1 ms.

## Weak points first

1. **Nobody shoots and nobody dies.** No guns, no wrecks, no blood in these frames. A real fight will differ.
2. **Forced:** his warmth and health, 80 C at the sleeper's face, the thaw held at 0.3 to 0.5 so the raid does not end itself, and he stands still by the fire.
3. **Three waves are empty.** By wave 6 the limit of 40 is full, so waves 7 to 9 made no machine (2 3 5 8 10 12 0 0 0). The breaker came.
4. **Noon only, seed 1, sleeper 1.** Night and a blizzard were not measured. My older 30 ms was another case: 80 machines standing close.
5. **In the editor, not a build.** The editor's own work is about 2.6 ms of the frame.
6. **The split comes from Unity's profiler, which makes the frame longer** (25.6 ms against 22.3 in the same wave). Read it as shares. The frame times and the cuts are from launches without it.
7. **The machines' legs have no number of their own.** They are worked out inside "swarm walk and draw lists" and drawn with the bodies.
8. **Both cuts change something he could see. Nobody has looked at them.**
9. **Single long frames stay with every cut.** The worst in a raid: 103.5 ms as it is (wave 1), 67.4 with fewer footprints (wave 9), 62.1 with both cuts (wave 6). Their causes vary: ground redraw with colliders, the fire's update (up to 10 ms), memory clean-up (3 to 5 ms).
10. **The cuts were run in two sets**, each taking turns with "as it is": fewer footprints and one ground piece in the first, the snow drift and both together in the second.

## The frame through the raid (average ms, 6 launches, lowest to highest)

| | Alive | Average | 95 of 100 frames under | Graphics card |
|---|---|---|---|---|
| Before the raid | 0 | 14.0 (13.6-14.9) | 20.5 | 3.8 |
| Wave 3 | 10 | 16.7 (16.4-17.1) | 24.6 | 4.9 |
| Wave 5 | 28 | 20.1 (19.2-20.9) | 30.3 | 5.6 |
| **Wave 6** | **40** | **22.3 (21.5-23.5)** | **33.4** | **6.1** |
| Wave 7 | 40 | 22.3 (21.1-23.5) | 33.4 | 6.4 |
| Wave 9 | 40 | 19.2 (18.3-20.1) | 29.1 | 5.6 |

The graphics card is not the limit. The main thread is.

## Top five costs at 40 alive (main thread, profiler on, 3 launches)

| | Before the raid | Wave 6 | The raid adds |
|---|---|---|---|
| 1. Ground redraw, with its colliders | 0.6 | **4.6** (3.2-5.3) | 4.0 |
| 2. Drawing (preparing the picture) | 3.1 | **3.9** (3.8-4.1) | 0.8 |
| 3. Snow drift | 1.7 | **1.8** | 0.1 |
| 4. The fires (update and physics step) | 1.1 | **1.5** (1.3-1.8) | 0.4 |
| 5. Footprints | 0 | **1.5** (1.2-1.7) | 1.5 |

The rest you asked about: machines walking, legs and draw lists 0.5; the swarm's life code about 0.1; physics 0.5; the player's body 0.9; the on-screen text 1.0.

Left out after wave 9, not at the peak (3 turns, one launch): whole machines: 3.2 to 4.9 ms less. Without footprints only: 0.9 to 3.6 less. So the snow they tread is a large part of what the machines cost, from about a quarter to three quarters in the three turns (0.9 of 3.2, 2.8 of 4.1, 3.6 of 4.9 ms).

## The two cuts I would try

Average ms, 3 launches each ("as it is": 6).

| | Wave 5 | Wave 6 | Wave 7 | Frames over 33 ms, waves 6-8 |
|---|---|---|---|---|
| As it is | 20.1 | 22.3 | 22.3 | 4.5% |
| **1. A machine's footprint every 1.4 m, not 0.7** | 17.5 | 19.3 | 18.7 | 1.5% |
| **2. Snow drift at most 0.75 ms a frame, not 1.5** | 18.8 | 20.9 | 20.6 | 2.7% |
| Both | 16.7 | 18.7 | 18.5 | 1.7% |
| Tried and dropped: 1 ground piece a frame, not 2 | 19.7 | 22.3 | 22.1 | 4.3% |

- **Cut 1 saves about 3 ms at 40 alive.** One number in the swarm's settings (`stampEveryM`). Price: half as many prints in a machine's trail. It needs the director's eye.
- **Cut 2 saves about 1.5 ms at 40 alive**, and about 0.6 ms in wave 1 with 2 machines. Quiet play was not measured: the probe sets the cut after the "before the raid" frames. One number in the snow settings (`sliceBudgetMs`). Price: the drift moves in larger steps, 2.6 a second in place of 4.5 in wave 6 (3.7 in place of 5.7 in wave 1). By the code each step covers the time that passed, so the amount of snow moved should be the same; I did not measure that.
- **The two savings do not add up.** On top of cut 1, cut 2 gives only about 0.6 ms more in wave 6 (19.3 to 18.7) and 0.2 ms in wave 7.
- **The dropped one does nothing** because ground pieces hardly ever wait: 0 to 0.1 on average, 4 at most.
- Both settings are Coder 4's side, not mine. I changed neither.

A third idea, not tried, needs code: the colliders of redrawn ground cost 1.0 to 1.9 ms of cost 1 and are made on the main thread. They could be prepared on another thread.

## To repeat

`-executeMethod GE.Survival.WatchBeam.RaidFrame.RaidFrameTools.RunAndQuit -rfOut <file>`, windowed. `-rfProfile` for the split, `-rfShort` to stop after wave 9, `-rfEvery 2`, `-rfDrift 0.75`, `-rfChunks 1` for the cuts. Every line: `frames.txt` and `split.txt`.
