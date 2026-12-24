# VEH-2, job 2: Sound's engine sets on the four vehicles and the sledge

Branch `coder4/veh-1`, code `98421ce5d`. Test: `sound.txt`, two Plays, passed on the second try (see the red run below).

## Not good, or not decided
- **Nobody has listened to it.** The test only shows that the right sound plays at the right moment and is not silent. The director has not heard the sets; they are easy to replace (same file names).
- **One red run on this same code, cause not proven.** In Play 2 the truck stood at 22 % of its top speed after 9 s of full gas, so its work sound was nearly off. That Play had 3 very long frames and other programs were loading the PC. The run after it had none and passed. The red run is kept: `sound_red_run.txt`.
- The sledge on ice and on rock has no sound of its own: it uses the firm-snow one, half as loud.
- It was measured on this PC's normal output, on flat ground, with one vehicle at a time. Not with wind, guns or a swarm.
- The recordings (about 3 MB each) are not in git. They are on this PC in `D:/Game Dev/GE-merge-12-13/reports/vehicle/veh2/`: `sound_scout.wav`, `sound_hauler.wav`, `sound_crawler.wav`, `sound_truck.wav`.

## How it works
- Start, idle, working hard and stop for each vehicle. Idle and work fade into each other as he gives gas.
- Pitch goes up with speed. Uphill or with the sledge it drops.

| Pitch | flat, full gas | up 15 degrees |
|---|---|---|
| light scout | 1.12 | 0.95 |
| sledge hauler | 1.12 | 0.94 |
| heavy crawler | 1.12 | 0.96 |
| wheeled truck | 1.14 | 0.97 |

The first version of this page had 1.12 for the crawler uphill. That was the test's mistake: it measured after the crawler was over the top. Now it measures on the slope.

- Tracks and the sledge have their own sounds; the sledge changes between firm and loose snow.
- He can get out and the engine runs on. T stops it.
- Loudness, how far it is heard and which set it uses are in the panel.

## Numbers (Play 1; Play 2 within 0.1 dB)
| | start | idle | flat, full gas | with the sledge | stop |
|---|---|---|---|---|---|
| light scout | -28.4 dB | -31.2 | -25.8 | -24.8 | -31.0 |
| sledge hauler | -30.2 | -33.6 | -26.7 | -25.6 | -31.5 |
| heavy crawler | -25.5 | -32.7 | -21.3 | -20.9 | -26.7 |
| wheeled truck | -24.7 | -28.5 | -21.5 | -21.2 | -26.4 |

The loudest moment is 0.37 of full, so nothing clips.

The first runs were red because the test's recorder gave silence. The vehicles' sounds were not changed for it; the test now records what the player's ear gets, in real time.
