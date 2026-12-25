# FIRE-STATUS-1: a fire that says "Lasts the night", left alone until dawn

Coder 5, 12-25. Branch survival/fire-status-gate-1. Only the gate file changed (Loop/Editor/FireStatusGate.cs); no game code.
This page replaces the first one. The Checker sent that one back (reports/qa/fire-status-1/CHECK.md on main, 0b12c07c3).

## Weak points first

1. One run in seven made a false promise, and I do not know why. It said "Lasts the night" with the count 22 s past dawn. Its last flame went out 115 s before dawn. The count was 30% too long.
2. The count near the end of a fire is not steady. Over the seven runs it was off by 0, 0, 0, 1, 8, 19 and 30%. Systems' limit is 10%. Two of seven are over it. In the 8% and 19% runs the flame lasted longer than counted, so those words were true.
3. The first page's run 1 (count 2.2 times too long, 10 minutes of burning down after the second feeding) did not happen again. All seven new runs burned down 35 to 42 minutes before he left. So that run is still not explained.
4. Not the cause: the count's rough step. At the moment he left, the count at its own 1 s step and at the fire's 0.1 s step agreed within 0.07 min in three runs. None of those three was a bad run, so this rules the step out only for good runs.
5. What the trace shows, as far as it goes. The flame ends when the last logs drop from flame to glow, with 2 to 3 kg of wood still in each. In the bad run two of the four logs were already glowing when he left, and the other two dropped at 3.3 and 2.8 kg. In the good runs the logs flamed down to about 2.3 kg. The count jumped from 10.9 to 7.9 min in the 30 s before he left in the bad run.
5a. From the Checker's check of this page (all three are the Checker's readings of my lines):
   - A lead on fd32, not a proven cause. Each log has three parts. When he left, fd32's two flaming logs burned in only 1 and 2 of 3 parts. In all six good runs every flaming log burned in 3 of 3.
   - "Two of four logs were already glowing" in point 5 does not explain fd32: fd31 and fd41 had the same and both had a flame at dawn.
   - The count jumps during the whole burn, not only near the end, and it goes up with nobody feeding the fire. fd42: 31.1 to 40.6 min in 30 s. fd43: 22.1 to 27.3 min in 30 s. If dawn falls inside a jump, the words can change by themselves.
6. Still owed, not done: the rule for a fire he walks away from, and the wall change (1.3 to 4.3 s, Systems asks for one second).

## What I got wrong on the first page

- The gate added 5 s for each step. A step really burns about 5.17 s. So every time on that page was about 3% short.
- Run 2 of that page did have a flame at dawn, by the Checker's sum. "15 s is too thin" rested on that; it falls away on those runs.
- "55% too long" was the wrong way round. The count said 356 s and the flame lasted about 165 s: about 2.2 times too long.
- "In all three the fire still gave 5 to 10 kW at dawn with no flame" was wrong for run 3, which had a flame.
- Step 6 was 6% off by real time, not 3%.

## The mend

- The time since he left is now the game's own time (Time.time), in step 7 and in step 6.
- The flame is read as the clock passes dawn. The last stretch runs at plain speed. Read at 0.00 s from dawn in every run (the clock face shows 06:59 there; it turns to 07:00 a moment later).
- Every 30 s the gate writes the fire's heat and what each piece is doing.

## Seven runs on real time

| run | the count past dawn when left | flame at dawn | last flame against dawn | the count was off |
|---|---|---|---|---|
| fd31 | 26 s | yes | 69 s after | 8% (fire lasted longer) |
| fd32 | 22 s | NO | 115 s before | 30% too long |
| fd33 | 26 s | yes | 127 s after | 19% (fire lasted longer) |
| fd120 | 112 s | yes | 111 s after | 0% |
| fd41 | 26 s | yes | 27 s after | 0% |
| fd42 | 26 s | yes | 21 s after | 1% |
| fd43 | 22 s | yes | 21 s after | 0% |

The normal gate (no FS_DAWN_S) after the change: GATE PASSED. Step 6: the count said 13.9 min, the last flame went out after 13.8 min, 1% off.

## What is forced, and what this does not prove

- The gate set the clock each time, so dawn fell where the test needed it.
- The walls are the test's two boxes. The wind is held at 6 m/s by the gate. The gate laid the logs.
- The fire burned at 8 times speed while left, except the last second before dawn.
- The stills do not show the words; the gate's lines prove them.
- Not proved: why fd32 ended early; why the first page's run 1 burned so short; a "Lasts" with many minutes to spare (the longest tried is 112 s); the crash world; a running clock from dusk.
- I did not touch the 15 s margin or the count. Both are not my files to change, and the Checker asked that the margin is not raised on these runs.

## Files

- realtime_lines_fd31.txt ... fd43.txt, fd120: every line of each run, with the 30 s trace.
- fire_status_gate_lines.txt: the normal gate after the change.
- The older line files and stills are from the first page's runs, with the 5 s timing fault.
- Run: FS_DAWN_S=30 (or 120) with the firestatus gate.
