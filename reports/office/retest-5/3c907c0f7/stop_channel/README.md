# The channel north of the cw30 stop (23, 37.6), seed 1: the second run

- Game: survival/sleeper-1 @ 3c907c0f7.
- Test: `Stop71` @ 3e8bd7fdc (office/retest-5). 0 errors.
- Lines: `runlines/stop_ch.txt`, scrubbed; the test's own log `channel.txt` holds the water map.
- Frame files: `tryN_frames.csv`, one row per frame: place, the walker's Move, focus, KeysDead, timeScale, held, speed factor, water, ice, wet, the body's shares, slope, refused, hands, sliding, the speed asked and got.
- FORCED:
  - placed 12 m north of the stop at each try
  - the rifle in his hands
  - warmth held at 70 or more and health at 85 or more
  - midday
  - fixed 1/60 s frames
  - no core
- A miss in my test: the `keyW` column and the "W was down in 0 of 60 frames" lines read the real keyboard, not the test's keyboard, so they are always 0. **Use `walkerMoveY` instead**: it is what the game took from W.

## 1. The Stop70 try 4 hang: most likely a lost key, not the game

- In 16 tries from the same start and line, **0 hangs in the channel.** The 16 tries are one line repeated, not 16 different ways.
  - The start is 0.12 m east of Stop70's, because the sleeper's place was taken from the game this time.
- Try 4 here shows how a key is lost, at the stop (23.07, 36.02):
  - frame 1677: the focused editor window changes from none to GameView;
  - from frame 1678 on, the walker's Move.y is 0 while the test still holds W, and he stands;
  - KeysDead False, timeScale 1, held False, nothing refused.
  - In tries 1 to 16 apart from try 4, Move.y is 1 the whole walk except the first frame. This does not hold for try 20 (see section 2).
- Stop70 did not log the walker's Move, so its hang cannot be proved the same. It looks the same: 0.00 m in 10 s with nothing ahead. A Space and then W pressed anew got him going.
- What changed the focus is not known. No one touched the screen.

## 2. A real hang, by the game: the lake's west bank (try 20, line −8 m)

- **Correction (Checker, 12-26):** try 20's first "hang", at (15.3, 48.7), is a lost key too: focus none at frame 8, GameView at frame 191, Move.y 0 from frame 192 to 461. So the first Space row below did not start from a refusal.
- The real hangs are at (15.7–17.1, 44.99–46.86), in 1.43–1.53 m of water.
- The game took W (Move.y 1, GameView, KeysDead False, timeScale 1).
- **The body refused the step**: MoveBody refused True, speed share 0.00, slope ahead 32–36°, fall 41–47°, Rock or FrozenSoil. He asked 0.00 m/s and got 0.00 m/s.
  - Before that he was on his hands at 0.07 m/s, then refused.
  - The line: MoveBody.Step, `MoveRules.Slope(...)` sets Refused (MoveBody.cs:93); then "no way up: keep only the part of the move across the slope" (MoveBody.cs:115).
- One way off from each fresh hang:

| way | moved by the key | then with W, up to 15 s | ended? |
|---|---|---|---|
| Space | 0.30 m | 1.69 m | no, and he stood again 2 m on |
| A 1.5 s | 1.20 m | 1.78 m | no, stood again |
| D 1.5 s | 0.31 m | 0.24 m | no |
| S 2 s | 1.48 m | 1.50 m | no, stood again |
| W let go 1 s, pressed again | 0.09 m | 0.09 m | no |
| the mouse 45° right, W held | 0.05 m | 0.00 m | no |
| Space (second time) | 0.85 m | 3.03 m in 3.5 s | yes, went on |

- Try 21, the same line: hung at (15.30, 48.74) and went on by W alone, 1.11 m in 5 s. Then hung at (15.74, 46.86) and went on after one Space (0.70 m, then 3.02 m in 2.0 s).
- By the 1 m rule no way off counts as free. From a hold where the game refused him, Space ended it 2 of 2 (try 20's second Space, and try 21). The first Space row started from the lost key, not from a refusal.
- The cause of the lost key: GateInput.cs line 38 (the game's file, Assets/_Survival/Loop/Editor) sends keys only when a key changes or the mouse moves, so after a focus change a held key is not sent again while the mouse is still. From Lake73 on, my tests send the held keys again on every update.
- The east line (+8 m) is on ice: 2 of 2 went through with no hang.

## 3. The stop at (23, 37.6) is a slow wade, not a block

- In 16 of 16 tries he slows there under the test's stop rule (under 0.3 m in 1.5 s).
- Water 0.72 m, snow ×0.37, wade ×0.38, so a speed factor of 0.14 (top 0.35 m/s, got 0.18 m/s). Slope 21°, not refused.
- W alone went on 7–8 m in 10 s in 13 of 14. The one exception is try 4, the lost key above.
- **S held at once backs him out**: 1.69 m back in 2 s, twice; then W took him 4 m on.

## 4. The water: how deep, and cw30's way

- The water is the south tip of a lake (still `try1_channel_from_above.png`). The map in `channel.txt` reads, every 0.5 m:
  - z 52–46: 1.5 to 4.8 m deep;
  - z 44: 1.35–3.4 m;
  - z 42: 1.2–2.1 m;
  - z 40: about 1.0 m;
  - z 38: about 0.8 m;
  - z 36: about 0.5 m.
  - East of the water is ice (water 0, ice 0.05–0.2 m).
- **The 12 m walk-in is on the bottom under 2.8 m of water** at the start, wet 1.0. The walker has no swim: the wade slows him only down to ×0.35 from 0.8 m deep.
- **Both readings are right, in different places:**
  - At the stop the water is 0.72 m deep, and the drawn water stands 0.66 m over his feet, so "waist deep" holds.
  - cw30's 0.03 m is the deepest water on the walk OUT only; its run home logs no water.
- **cw30's own way home did run through the water.** All its stops lie in it on this map:
  - A (22.7–23.3, 37.6–37.8): about 0.8 m deep;
  - B (22.0–22.2, 42.0–42.1): about 1.2 m;
  - C (23.9, 41.3): about 1.1 m.
  - Its walker steers off water deeper than 0.08 m only as a cost (CwProbeWalk.cs:56), not as a wall.

## Stills

- `try1_channel_from_above.png`: the lake's south tip from above the north; he stands at its end.
- `try1_end_side.png`: his end place after try 1.
- `try20_channel_from_above.png`; `try20_end_side.png`: dark, the camera sits under the water's surface. A machine stands beside him.
