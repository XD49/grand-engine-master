# OFFICE-RETEST-5 on 3c907c0f7: the seed 2 snow bank east of the hull, walked UP, 6 walks

- Game: survival/sleeper-1 @ 3c907c0f7. Test: office/retest-5 @ f88a62799 (`Bank68.cs`).
- Windowed Unity 6000.6.10f1, 60 frames a second. 0 errors logged.

**No hang in 6 of 6 walks, and no take-hold.**

- The way (Coder 6's places): start (38.4, −113.7), straight about 8 m.
  - Heading 63°, toward (45.5, −110.1): walks 1–3.
  - Heading 76°, toward (46.2, −111.8): walks 4–6.
  - Each walk moves the line 0, +0.3 or −0.3 m sideways.
- Input: W alone through the test keyboard; no Shift, no Space, no climbing gear, empty hands. The view is turned by the test mouse's delta (the walker's own look). One left click locks the cursor before walk 1.
- FORCED:
  - He is placed at each walk's start, standing, facing the heading.
  - Warmth is held at 70 or more and health at 85 or more, every frame.
  - The clock is set to midday.
  - The machines are NOT removed.
  - Frames are stepped at a fixed 1/60 s (captureFramerate 60).
- The fault looked for: hanging still, under 0.3 m of movement in 3 s with W held. On a hang, the test would try the five ways off (all keys let go 2 s, S 2 s, Space once, turn away and W, left Ctrl), each from a fresh hang. With no hang, none was needed.

| walk | heading | line moved | 8 m in | take-hold | hang | least movement in any 3 s | nearest to (42.0, −111.9) | steepest snow |
|---|---|---|---|---|---|---|---|---|
| 1 | 63° | 0.0 m | 7.4 s | no | no | 2.41 m | 0.6 m, 4.3 s after W | 39° |
| 2 | 63° | +0.3 m | 6.9 s | no | no | 2.77 m | 0.6 m, 3.8 s | 38° |
| 3 | 63° | −0.3 m | 7.7 s | no | no | 2.06 m | 0.6 m, 4.7 s | 41° |
| 4 | 76° | 0.0 m | 11.5 s | no | no | 1.35 m | 0.6 m, 7.1 s | 39° |
| 5 | 76° | +0.3 m | 10.3 s | no | no | 1.89 m | 0.6 m, 5.8 s | 37° |
| 6 | 76° | −0.3 m | 11.9 s | no | no | 1.19 m | 0.6 m, 7.7 s | 41° |

- Every walk passed (41.5, −111.5), 0.6 m from the expected place, walking on 31° snow.
- **Nobody walked the expected place (42.0, −111.9).** Every walk passed 0.6 m beside it. Whether that is near enough is Dopamine Factory's call.
- **The six walks are really two lines** (the Checker's reading, checked against the frame files):
  - past x = 41 m, walks 1–3 lie within 0.10 m of each other, and walks 4–6 within 0.16 m;
  - all six pass within about 1 cm of (41.50, −111.54).
  - So the ±0.3 m line shifts did not give six different ways up.
- **Walks 4 and 6 nearly stopped** at about (39.9, −113.1), with W held: 0.25 m and 0.21 m in one second (frames 213 and 246). Both went on with W alone. Walk 5's least second was 0.40 m; walks 1–3 never went under 0.5 m. This may be a smaller case of the channel hang; Checked against the channel run: its real hang is the body's slope refusal (MoveBody.cs:93/115) in deep water. Walks 4 and 6 were on 33–35° snow, slowing, in the walk state; this page's frame files do not record refused or the speed share, so whether the same line slowed them cannot be told from them.
- On heading 76° he is slower (10–12 s for the 8 m against 7–8 s), but he never came near the 0.3 m limit.
- The walks end about 1 m north of the aimed end, at (45.0–45.5, −109.2 to −109.8).
- Stills `walk1_near_spot.png` and `walk4_near_spot.png`: side views at the expected place. In both, a snow ridge between the camera and him hides his legs.

## Files

- `walkN_frames.csv`: every frame's place, state, slope, and the movement over the last 3 s.
- `walkN_near_spot.png`: a side view nearest to (42.0, −111.9).
- `bank.txt`: the test's lines.
- `runlines/bank_s2.txt`: the run's lines, scrubbed.
