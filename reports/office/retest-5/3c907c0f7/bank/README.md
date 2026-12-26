# OFFICE-RETEST-5 on 3c907c0f7: the seed 1 snow bank, walked down, 6 walks

Game: survival/sleeper-1 @ 3c907c0f7. Test: office/retest-5 @ 876091a80 (`Bank65.cs`, built on Coder 6's LegRiver). Windowed Unity 6000.6.10f1, 60 frames a second.

**He TAKES HOLD of the bank on 6 of 6 walks** (3 empty-handed, 3 with the rifle). **No leg goes up:** no toe comes within 0.20 m of his hips on any walk, and the highest toe is always the right toe, behind his hips.

- The way (Coder 6's places): start (6.6, −129.2), to (18.7, −121.3), then on toward (37.8, −111.8). The foot of the bank is near (22.6, −120.0).
- Input: W alone through the test keyboard, no Shift, no Space, no climbing gear. The view is turned by the test mouse's delta, the walker's own look. One left click locks the cursor before walk 1.
- Each walk moves the start and the bend 0, +0.6 or −0.6 m sideways.
- FORCED:
  - He is placed at each walk's start, standing.
  - Warmth is held at 70 or more and health at 85 or more, every frame.
  - The clock is set to midday.
  - In walks 4–6, the rifle is in his hands from the start (`ProbeRifleInHand`), as the played build always has it.
  - The machines are NOT removed.
- A walk counts only if he met the 47° face. All 6 did: the steepest snow under him was 51° every time, and he passed within 0.7 m of (19.7, −121.0).

| walk | in his hands | line moved | take-hold | where, when | nearest to (19.7, −121.0) | highest toe against his hips | toe within 0.20 m of hips |
|---|---|---|---|---|---|---|---|
| 1 | nothing | 0.0 m | **YES**, free climb, face 47° | (19.68, 15.80, −120.93), 8.23 s after W | 0.1 m | −0.42 m, right toe, 0.53 m behind | 0 |
| 2 | nothing | +0.6 m | **YES**, face 52° | (19.68, 15.79, −120.35), 8.37 s | 0.6 m | −0.39 m, right toe, 0.53 m behind | 0 |
| 3 | nothing | −0.6 m | **YES**, face 47° | (19.67, 15.84, −121.55), 8.05 s | 0.5 m | −0.46 m, right toe, 0.52 m behind | 0 |
| 4 | rifle | 0.0 m | **YES**, face 47° | (19.68, 15.80, −120.93), 8.23 s | 0.1 m | −0.43 m, right toe, 0.53 m behind | 0 |
| 5 | rifle | +0.6 m | **YES**, face 52° | (19.68, 15.79, −120.34), 8.37 s | 0.6 m | −0.39 m, right toe, 0.53 m behind | 0 |
| 6 | rifle | −0.6 m | **YES**, face 47° | (19.69, 15.83, −121.54), 8.07 s | 0.5 m | −0.46 m, right toe, 0.52 m behind | 0 |

- The highest toe comes after the hold, at about (22.4, −119.8), on 12–17° snow, 0.07–0.08 m over the ground. That is a step behind him as he walks on, not a leg up.
- With the rifle, he puts it on his back as he takes hold, then grips the bank with both hands (`rifle/01_walk1_takehold.png`).
- Empty-handed, he turns and grips the bank face with both hands, legs below him (`bare/01_walk1_takehold.png`).
- The take-hold comes at the same spot and time with or without the rifle. The two kinds of walk differ by 0.01 m at most.
- Errors logged: 0 in both runs.

## Limits (from the Checker)

- **Three lines, not six.** The rifle walks repeat the bare ones almost frame for frame (within 0.01 m), so the 6 walks are 3 different lines, each walked twice.
- **The strips end 1 s after the take-hold.** The hold lasts 2.1 to 3.4 s, and on the played build two of the four leg lifts came later than 1 s into the hold. For that part of the hold **only the frame files (`walkN_frames.csv`) are proof**; they cover every frame, and no toe came within 0.20 m of his hips there.
- **Knees are not logged.** The highest-toe stills show one knee near hip height. The same knee shows in the strides before the hold, so it reads as the ordinary walking stride, not a leg up.
- **Only W, never Shift.** One bank, one seed.

## Files

- `bare/`, `rifle/`:
  - `NN_walkN_takehold.png`: a side view about 1 s before to 1 s after the take-hold, a picture every 5 frames, read left to right and top to bottom.
  - `walkN_highest_toe.png`: the side view at the highest toe.
  - `walkN_frames.csv`: every frame's place, state, slope, the ground under him, each toe over the ground and against his hips, and how far ahead of his hips (+) or behind them (−) each toe is.
  - `bank.txt`: the test's own lines.
- `runlines/bank_bare.txt`, `runlines/bank_rifle.txt`: the run's lines, scrubbed.
