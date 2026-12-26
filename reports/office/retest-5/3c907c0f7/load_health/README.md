# Health after an Alt+F9 load, seed 1: game 3c907c0f7

Test: Load75 (office/retest-5, test code only). It was run on 2026-12-26 in one Unity editor, with keys sent through GateInput. These are scripted input events, not a hand play.
Seconds are game seconds (Time.time). Unity ran at its own frame rate, with no fixed step.

## FORCED
- **Place:** he was moved to flat ground at (27.0, −130.1): slope 0.0°, 0.14 m of loose snow, dry, 20 m from where he woke, facing north. For the deep-snow tries he was moved to (−47.0, −168.1): 0.21 m of loose snow, the deepest flat loose snow within 80 m, slope 2.9°.
- **Health and warmth:** set to 100 at the start of each try, then not held.
- **Saves:** the batch runner restored the old test saves before and after the run.

## What was done in each try
1. Wait 1 game s.
2. Press Alt+F5 to save.
3. Either stand still for 2 s, or hold W and walk 20 m north (12–14 game s).
4. Press Alt+F9 to load.
5. Watch for 5 game s.

## Results

| Try | Health at Alt+F5 | Health just before Alt+F9 | Health 5 s after the load (lowest in those 5 s) | Moved by the load | Falls (before → after) | Health changes in the whole try |
|---|---|---|---|---|---|---|
| 1 still, flat | 100.00 | 100.00 | 100.00 (100.00) | 0.0 m | 0 → 0 | 0 |
| 2 still, flat | 100.00 | 100.00 | 100.00 (100.00) | 0.0 m | 0 → 0 | 0 |
| 3 still, flat | 100.00 | 100.00 | 100.00 (100.00) | 0.0 m | 0 → 0 | 0 |
| 1 walk 20 m, flat | 100.00 | 100.00 | 100.00 (100.00) | 20.2 m back to the save spot | 0 → 0 | 0 |
| 2 walk 20 m, flat | 100.00 | 100.00 | 100.00 (100.00) | 20.2 m | 0 → 0 | 0 |
| 3 walk 20 m, flat | 100.00 | 100.00 | 100.00 (100.00) | 20.2 m | 0 → 0 | 0 |
| still, deep loose snow | 100.00 | 100.00 | 100.00 (100.00) | 0.0 m | 0 → 0 | 0 |
| walk 20 m, deep loose snow | 100.00 | 100.00 | 100.00 (100.00) | 20.2 m | 0 → 0 | 0 |

Health did not change in any frame of any try (9,397 frames in all, health 100.00 in each one), so there is no frame of change to describe.

## What else was seen
- **After each load:**
  - His feet sit 0.10 m below the ground's top on flat ground, and 0.16 m below it on deep snow. The same 0.10 m shows before the save.
  - LastDropM is 0.00 and LastFallHurt is 0.00.
  - The game's teleport count goes up by 1 at each load.
- **Warmth was not held after the start of each try:**
  - It fell 98 → 95 over the 2 s still.
  - It fell 98 → 78 over the 12 s walk.
  - It fell a further 8–9 in the 5 s after each load.
  - The load does not set warmth back to the saved value. Seen and named here only; warmth is closed.
- **The game logged 0 errors.** Its lines during the run were:
  - the save and load lines;
  - "Reduced additional punctual light shadows resolution" at about 3 s and 13 s into each walk try;
  - one SWARM-SPIKE line of 1023 ms at the last load;
  - one CW-17 patrol line.
  All of them are in load.txt.

## Files
- **load.txt:** the full run's lines. The save path in it is scrubbed to `<user>`.
- **`*_frames.csv`:** one row per frame for each whole try, from before the save to 5 s after the load. The columns are:
  - health, warmth, wet, dying;
  - position;
  - the ground's top and its born height, and how far his feet are over the ground;
  - loose snow, grounded;
  - teleports, falls, LastDropM, LastFallHurt;
  - vertical speed;
  - the Alt, F5, F9 and W keys;
  - focus and timeScale.
