# OFFICE-RETEST-5 on 3c907c0f7: cw30 ×3 and cw39 ×3, seed 1

- Game: survival/sleeper-1 @ 3c907c0f7. The play copy was at office test commit 685fd9fce, whose game files are the same as 3c907c0f7's.
- Windowed Unity 6000.6.10f1, one Unity at a time. 0 compile errors.

## cw30: to the sleeper, the core, and home

FORCED (all three runs):
- the clock set to 12:00 (the first night is not in this gate)
- warmth and health held
- the rifle in his hands from the start

| run | result | walked | STUCK lines |
|---|---|---|---|
| 1 | HOME with the core, 0 FAILED | 898 m | 1 |
| 2 | HOME with the core, 0 FAILED | 914 m | 2 |
| 3 | HOME with the core, 0 FAILED | 891 m | 4 |

### The stops: three places, all on the run home

How the gate counts and frees (CwProbeWalk.cs on 3c907c0f7):
- A STUCK line means W held and under 0.3 m moved in 3 s, so each line is about 3 s standing.
- After each line the gate taps Space once and turns him 60° for 1.2 s: right after the 1st line at a spot, left after the 2nd. Then it goes back to its line.
- So the jump and the turn come together, and **W alone is not shown to free him in cw30**. The window run below answers that for (23, 37.6).
- "Touching" in the gate means any collider within 0.75 m of him, not a real touch.
- The "Hold (hosted) body keep-out" in every list is his own capsule (HoldRig.cs 170–175), so it is not a cause. **The commit title of 554f95e1f, "every stop at the Hold's keep-out", is wrong**; the commit is not rewritten.

| place | run, line | standing | what got him on |
|---|---|---|---|
| A (23.3, 37.8) → (22.7, 37.6) | run 2, lines 1–2 | about 6 s | the 1st Space and 60° right moved him 0.6 m, and he stood again; the 2nd Space and 60° left got him on |
| A (23.3, 37.8) → (22.7, 37.6) | run 3, lines 3–4 | about 6 s | the same: the 2nd Space and 60° left |
| B (22.2, 42.1) → (22.0, 42.0) | run 3, lines 1–2 | about 6 s | the 2nd Space and 60° left |
| C (23.9, 41.3) | run 1, line 1 | about 3 s | the 1st Space and 60° right |

- At C the ground is nearly flat: it rises 0.07 / 0.16 / 0.30 m at 0.5 / 1 / 2 m. A "wall breaker", a live raid machine, was within 0.75 m of him. That it blocked him is not shown.
- The rise ahead was 0.40–0.44 / 0.77–0.81 / 0.86–0.94 m at 0.5 / 1 / 2 m at A, and 0.24–0.27 / 1.28–1.29 / 1.47–1.48 m at B.
- He always got free. No stop needed more than two tries.
- **Place A is old**: in 5 of 6 runs over two builds. On fbb1c412a: (23.0, 37.3) in run 1, and (23.3, 37.9) → (22.7, 37.6) in runs 2 and 3, with the same rise ahead. B is near fbb1c412a's (20.4, 43.3) and (18.8, 43.4) in run 1. C is new. Part 1's lines: `../../runlines/cw30_r1-3.txt`.

### The window run at A (test Stop70 @ b435ee23f, `../stop_23_37/`)

- W alone, held on after the stop with the mouse still, got him on in 4 of 4 stops at (22.7–22.8, 37.5–37.6): 7–8 m toward home in the next 10 s, with and without the core.
- The stills show him waist deep in a blue channel of water at its south end, before a 0.5 m snow lip.
- One hang came 9 m before A, in the same channel: W 10 s moved him 0.00 m, and Space moved him on.

### The 9.7–9.8 m/s reading

- In all three runs, the "walk 180 s" line of the walk out says speed 9.8 / 9.7 / 9.7 m/s.
- That figure is the walker's flat speed in one frame (`Walker.Speed`, the controller's velocity).
- From 150 s to 180 s he moved only from 286 to 299 m from the crash: 13 m in 30 s, with stamina 12 → 6. So he did not run or slide 9.8 m/s for any length.
- It is one frame. A jump (the gate taps Space when he stands), a push out of the ground, or a short frame can each give it. **The log has no frame data to tell which**, so it stays open.
- The three runs give the same lines to the decimal here, so they are one case three times.

## cw39: the raid's sounds

PASS in all 3 runs.

FORCED (the gate's own):
- the rifle in his hands at the start
- set down 2.3 m from the core, kept alive and warm
- the face held at 80 C
- the thaw set by the gate
- the fire put out and lit again
- one forced death
- the take is the gate's held F
- fixed steps of 1/30 s

**The three runs are one case repeated**: their numbers match to the hundredth of a second, so they are not three different tries.

`runlines/cw30_rN.txt` and `runlines/cw39_rN.txt` hold each run's lines, scrubbed.

## Note (12-26, the lake run)

cw30's way home on seed 1 went **58 s through the lake, up to 4.73 m deep, on its bed**, from (27.7, 53.5) to (22.6, 35.6) (`../lake/cw30_way_trace.csv`). Its places A, B and C are where it comes out of that water. cw30 reaching HOME there does not show that a player gets home that way.
