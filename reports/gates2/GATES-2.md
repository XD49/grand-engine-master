# GATES-2 and FOG-CLEAR-1 (Coder 4, 12-24)
Branch `coder4/gates-2`. Game code: one line in `Weather/Look/SnowIntensity.cs`. Gate code: three checks in `LoopGate.cs`, and a new dusk probe.
"Today" = 503da6119. All Loop runs: seed 1, in a window, on a PC at 75-100 % load. Times are clock times on that PC.

## Cons and gaps first
- The Loop gate still FAILS today, and the One gate still fails on its drift line. I changed only what you named.
- **Two more red lines stand in the same full run, and I had not named them:** the axe swing meets the hit pose in 1 of 3 contacts; and in 45 s of night at the fire 87 of 1435 frames take over 50 ms, the worst 207 ms. I have no cause for either (the PC was loaded). So repairing the stick, the rim and the catch may not turn the gate green.
- No Loop run was made after the fog fix. The dusk pictures are from before it.
- Two of the three "no cause" lines are faults of the gate, not of the game. I did not repair them: your order was three checks and nothing else.
- Each bisect run is one run. The catch and the rim change from run to run, so a "2 of 3" is not a fixed number.
- For the bisect I skipped the parts after the catch, and logged where walks stop. Those edits are not in the branch. The lines are in `loop_bisect_lines.txt`.
- The dusk "before" is today's code with the ladder's fog off. The commit before 2352dc6b6 has no Survival_Loop.
- The dusk stills are from the start fire, not from the crash.
- The fog fix reaches 11 more scenes with clear weather and no day fog. I took stills in One only.
- The CLEAR midday check in the One gate reads the fog at night, the last of its four moments. The log lines show midday.
- Two of my Unity runs hung (one on exit, one at start-up). I ended both by pid and repeated the one that mattered.

## 1. The three old checks (503da6119)
All three pass in a full run today: 3 matches at the start, no cobbles in the open (0), the haze closes at the far land's edge (98.7 % at 425 m, 100 % at 850 m).

## 2. The three lines with no cause
| Line | Commit | Cause | Whose fault |
|---|---|---|---|
| Stick 4 cm under the snow | 1575c8ac7 (new start site) | The new site slopes. The check compares the stick's LOW END with the snow under its MIDDLE. On 1575c8ac7 it read -4 cm while both ends lay within 0.3 cm of the snow, on snow that drops 7.6 cm along the stick. The old site is flatter and passes today. One run there (503da6119_c0_b1) passes with the ends 5.3 and 3.8 cm ABOVE the snow and the middle on it, so a check at the ends would read that twig differently: the repair needs its own limit for that case. | Gate |
| Soft rim | None: chance | The slope is 1 m wide on a 0.5 m grid. How the pit falls on the grid sets the biggest step. Same rim code: 74 % at 1575c8ac7, 84 % at 3afb2d90a, 76 % at 7abc8ed3c, 79 % at f42a4cd4e, 81 % at c885ae32b, 78-87 % today; limit 80 %. In a small model of the same slope the middle value is 81-83 %. | The limit |
| Catch 0 of 3 | 3eb619156 (F-TAKE-ONLY, 12-19) | F no longer lets go; the gate still lets go with F. 2 of 3 on its parent c885ae32b, 0 of 3 on it. | Gate |

Catch, step by step:
- Since 3eb619156 only Q lets go (the director's rule). The gate presses F, so he drags the tree on and never lets go.
- The first two bearings then end metres from the fire (3 and 16 m today), so nothing lights.
- The third fails as "F does not take it to drag". It is no grab fault: the tree has pulled him about 21 m off, and from there he cannot walk back. 3eb619156 has no rock bank and gives the same three lines.
- Today with Q for F and the bank off: 2 of 3 catch. The upwind bearing (-110) heats to 0.95 and does not light. That is the only part that is the game.
- The bearing that fails is not always the upwind one: it is -110 in three runs, but 0 in 3afb2d90a (heat 0.33, the camp fire down to 0.63 kW).
- Also 2 of 3: 3afb2d90a, f42a4cd4e, c885ae32b. 5a487ae8e gave 3 of 3.
- One run does not fit: 7abc8ed3c gave 0 of 3 before this change. There F missed the end once and did not let go once. I did not run it again.

## 3. The time limit
- The full gate needs 1710 s today, start-up included; the limit is 1500 s.
- About 450 s go to seven walks that stand against the start's rock bank until their time is out (the log names the bank's pieces). The gate walks in straight lines. The bank came with f42a4cd4e, where two walks were blocked; 891b52a12 made it a 6 m curve close to the fire. I did not run 891b52a12 itself.
- About 480 s more go to the catch part with the wrong key (726 s; 250 s when it works).
- So a working gate needs about 800-850 s, and about 1100 s if no bearing lights.
- Fair limit: 1500 s is right once the two gate faults are repaired. Until then it needs 2100 s. I left it at 1500.

## 4. FOG-CLEAR-1
- **Dusk in Survival_Loop: the far light IS seen, today and before.** The two pictures are the same at every moment from +3 s to +230 s (difference 0.00). The day fog, then the night look, write over the ladder's fog there. See `2_loop_dusk_today_before.png`, `dusk_probe.txt`.
- **Clear midday in Survival_Loop does not exist.** Three frames after Alt+8 the weather is snowfall again.
- **Scene One was wrong.** Clear midday had fog at 5-41 m; it is 80-650 m again. The last light and the clear night change too, from about 44 m to 650 m. See `1_one_clear_before_after.png`.
- **I found no sign that it was meant.** 2352dc6b6 says "Look only, untuned first pass" and names no clear sky. The day look gives a clear sky no day share, so the ladder read a clear noon as night. The One gate already asked for far fog on a clear midday (913568d07, 12-11).
- Fix (6547486e7): under a clear sky the ladder leaves the weather's own fog. The One gate's CLEAR midday line passes again.
- Scenes with the changed rule: One, Cold1, Fire, Fire2, Hold, Night1, SiegePlay, Swarm, GunPlay, BuildPlay, GridPlay, LoopC.

## 5. Drift time in One (no fix, as ordered)
- **Commit: bc15b655e (PERF-1 a, 12-11).**
- Cause: the redraw marks used to go out row by row, inside the 1.5 ms budget. Since then they are saved up and all sent in one frame when a step ends, outside the budget (`SendMarks()` in `Snow/SnowField.cs`).
- Measured in CPU cycles of the main thread, because clock time is noise on this PC. Two runs each:

| Commit | p99, ms | p99 without the marks | Frames at 2 ms or more | of them step ends |
|---|---|---|---|---|
| 8448382e2 (parent) | 2.06 / 2.06 | no marks | 53 / 46 | 0 / 1 |
| bc15b655e | 2.08 / 2.64 | 1.90 / 1.91 | 169 / 151 | 136 / 131 |
| 503da6119 (today) | 3.28 / 3.80 | 1.93 / 1.94 | 209 / 211 | 188 / 182 |

- The p99 on bc15b655e itself rises little; the frames over 2 ms triple there. Coder 2's 3.57 on the laptop is from 1be71ff85, a few commits later; I did not split that one.
- Without the marks today is under the limit of 2.
- The small step before it, 1.91 to 2.11, is 42363cd1f: the coarse valley drift has its own 0.3 ms budget.

## For you to decide
1. May I repair the gate: Q to let go, a walk round the bank, the stick measured at its own ends?
2. The rim: a limit of 90 % (the model never passes 88), or a wider slope, which changes the look? I would take the limit.
3. The drift marks: spread them over frames, inside the budget?
