# OFFICE-GATES-2: sleeper-1 gates, office PC

- Build: survival/sleeper-1 @ 4a89f59e590c14ac4645471ece7082cef33c526a (pinned for every run)
- Unity 6000.6.10f1, batchmode. Graphics device: **NVIDIA GeForce RTX 3070 (ID=0x2488)** ("Renderer:" line in every gfx log). The no-graphics cw24 runs show "Null Device".
- Seeds 2, 3, 7, 13. Compile: exit 0, 17 s, 0 `error CS`.
- No seed was refused. A case-sensitive search for `REFUSED` over every log finds nothing, so no run fell back to seed 1. The probe headers name the seed asked for ("WATCH-GAZE step 1, the crash world, seed 7 / seed 13").
- Another project's Unity (GE-clothes-office, clothes-cw-1) was running during the no-graphics cw24 runs, gfx cw24 and cw22 seed 2 ("others 2" in summary.txt). It was not running for any later run.
- No crashes, hangs or retries. Every run finished with a RESULT line.

## Red lines

| gate | seed | fails | the line |
|---|---|---|---|
| cw24 | 2 | 1 | after the blind time it waited on the lost spot, searched and locked again in the open (19.6 s after the flash; Systems: 18); a flash inside the 20 s rest was refused |
| cw24 | 7 | 5 | same five as GATES-1; second lock lands 1180.09 m from his feet (state Wandering, something solid came between) |
| cw24 | 13 | 3 | lost: the small light stayed 19.0 s on the spot, then opened / 4 s into the wait the pool is still drawn (strength 1.00) and the dimming is off (share 1.00) / locked again 19.0 s after it lost him; wanted 79.5 -> 79.5 (a new lock adds 10) |
| cw25 | 7 | 1 | **new**: "blind: the wide light went pale (1.00 -> 0.35 of its strength) and is back at 0.96 after" (the line is printed cut off like this) |
| cw28 | 3 | 1 | **new**: "CoverRock_Low_B, standing: called to him behind the rock it settles and does not lock (Locked; he moved 0.0 m from his place while he waited); 4 m out to the side it locks after 0.0 s" |

cw28 seed 3: in `facts/rock_seed3_CoverRock_Low_B_noon_behind.png` the standing body is at the left end of the low rock, and part of it sticks out past the stone. The rock is 2.1 m over the snow, with 8.3 m2 of hidden ground standing (facts28rocks_seed3.txt). The state printed is "Locked", so it did lock behind the rock.

## cw24: no graphics vs graphics (same build)

| seed | no-gfx | gfx | GATES-1 (b3becce2, no-gfx) |
|---|---|---|---|
| 2 | 1 FAILED, 171 s | 1 FAILED, 171 s | 1 FAILED, 176 s |
| 3 | PASS, 160 s | PASS, 162 s | PASS, 180 s |
| 7 | 5 FAILED, 235 s | 5 FAILED, 237 s | 5 FAILED, 305 s |
| 13 | 3 FAILED, 168 s | 3 FAILED, 168 s | 5 FAILED, 230 s |

The same lines fail with and without the GPU, so the missing device did not cause the reds. Seed 7's second lock: 1175.25 m without graphics, 1180.09 m with them. The light was at most 1360.35 / 1363.29 m off. Longest frame 18 / 13 ms.

## Seeds 7 and 13

- Refused? No. There is no REFUSED line, and both seeds are real seed results.
- Where the player and the second lock stand: positions are not printed. Only the distance is (seed 7: 1180.09 m from his feet). Per the brief, no logging was added.

## All gates with graphics

| gate | s2 | s3 | s7 | s13 | change from GATES-1 |
|---|---|---|---|---|---|
| cw22 (+cw19) | PASS 344 s | PASS 424 s | PASS 386 s | PASS 414 s | same (was 336/412/376/412) |
| cw23 | PASS 119 s | PASS 153 s | PASS 141 s | PASS 168 s | same (was 117/151/145/168) |
| cw24 | 1 F 171 s | PASS 162 s | 5 F 237 s | 3 F 168 s | s13 5 -> 3 fails |
| cw25 | PASS 125 s | PASS 72 s | **1 F 74 s** | PASS 75 s | was a crash (no GPU); now runs |
| cw27 | PASS 52 s | PASS 41 s | PASS 41 s | PASS 44 s | was a crash (no GPU); now passes |
| cw28 | PASS 191 s | **1 F 183 s** | PASS 183 s | PASS 203 s | was a crash (no GPU); now runs |
| cw29 (+cw19) | PASS 316 s | PASS 310 s | PASS 308 s | PASS 312 s | was a crash (no GPU); now passes |

## SleeperWorldGate (once, windowed, no seed option)

- **LOOPC GATE PASSED**, exit 0, 40 s, RTX 3070. 19 ok, 0 red, 0 fail, 0 errors logged.
- 21 "count waiting" lines, all "(waiting for sha 5)": 0 GameHud at the end, and HUDs/OnGUI drawn outside the one HUD.
- The PC had been idle 2.5 h before the run. The screen was not locked, and no other Unity was open. The editor window kept focus (3/3 checks).
- Not run this time: cw26 and the Core tests (not in the GATES-2 list).

## Files

- `runlogs/`: summary.txt, plus each log trimmed to CWPROBE/LOOPC/Renderer/exception lines. Scrubbed of user paths, licence and token lines, and checked for e-mail, key and password text.
- `facts/`: facts files for every gate and seed, plus the 3 Low_B stills for the cw28 red.
