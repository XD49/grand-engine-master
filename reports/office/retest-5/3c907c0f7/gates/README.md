# OFFICE-RETEST-5 on 3c907c0f7: cw30 ×3 and cw39 ×3, seed 1

- Game: survival/sleeper-1 @ 3c907c0f7. The play copy was at office test commit 685fd9fce, whose game files are the same as 3c907c0f7's.
- Windowed Unity 6000.6.10f1, one Unity at a time. 0 compile errors.

## cw30: to the sleeper, the core, and home

FORCED: the clock set to 12:00 (the first night is not in this gate). His warmth and health are held.

| run | result | walked | stuck |
|---|---|---|---|
| 1 | HOME with the core, 0 FAILED | 898 m | 1 |
| 2 | HOME with the core, 0 FAILED | 914 m | 2 |
| 3 | HOME with the core, 0 FAILED | 891 m | 4 |

**Every stop is in one place, and it is an old one.** All are on the run home with the core, at about (22–24, 37.6–42.1), 168–172 m from the point, on the steep ground of Chunk 7,7.

How a stop is counted, and how the test gets him on (CwProbeWalk.cs, on 3c907c0f7):
- A STUCK line means W was held and he moved under 0.3 m in 3 s. So each line is about 3 s standing.
- After each line the test taps Space once and steers 60° to one side for 1.2 s: right after the 1st, 3rd, ... line at a spot, left after the 2nd, 4th. Then it goes back to its line.
- So the jump and the turn come together, and the run cannot say which one freed him.
- The touch lists name the "Hold (hosted) body keep-out" every time. That is a capsule that follows him, and only a held piece meets it (HoldRig.cs:128-129, CrashWatchRig.cs:81), so it is not a cause. What stops him is the steep ground of Chunk 7,7.

| run | spot | rise ahead at 0.5 / 1 / 2 m | lines there | standing, about | what got him on |
|---|---|---|---|---|---|
| 1 | (23.9, 41.3) | 0.07 / 0.16 / 0.30 m | 1 | 3 s | the first Space and a 60° turn right. He was also touching a "wall breaker", a live machine from the raid, standing in his way: so this stop is not the ground's fault |
| 2 | (23.3, 37.8), then (22.7, 37.6) | 0.40 / 0.81 / 0.87, then 0.44 / 0.77 / 0.94 m | 2 | 6 s | the first try moved him 0.6 m and he stuck again; the second (Space and 60° left) got him on |
| 3 | (22.2, 42.1), then (22.0, 42.0) | 0.27 / 1.28 / 1.47, then 0.24 / 1.29 / 1.48 m | 2 | 6 s | the second try (Space and 60° left) |
| 3 | (23.3, 37.8), then (22.7, 37.6) | 0.40 / 0.81 / 0.86, then 0.43 / 0.77 / 0.94 m | 2 | 6 s | the second try (Space and 60° left) |

**Against fbb1c412a, the same leg** (part 1, `../../runlines/cw30_r1-3.txt`):
- (23.0, 37.3) in run 1, and (23.3, 37.9) then (22.7, 37.6) in runs 2 and 3: the same spot, with the same rise ahead.
- (20.4, 43.3) and (18.8, 43.4) in run 1: the same ridge as this build's (22.2, 42.1), 2–3 m west.
- Then, as now, every stop got him on within two tries. **So the place is not new in 3c907c0f7.**
- One thing is new: the live wall breaker at (23.9, 41.3) in run 1.

**No still of the spot:** cw30 takes no stills, and no extra run was made for one.

## cw39: the raid's sounds

PASS in all 3 runs. FORCED (the gate's own):
- the rifle in his hands at the start
- set down 2.3 m from the core, kept alive and warm
- the face held at 80 C
- the take is the gate's held F

`runlines/cw30_rN.txt` and `runlines/cw39_rN.txt` hold each run's lines, scrubbed.
