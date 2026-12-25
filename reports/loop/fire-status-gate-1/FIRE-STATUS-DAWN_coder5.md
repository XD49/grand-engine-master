# FIRE-STATUS-1: a fire that says "Lasts the night", left alone until dawn

Coder 5, 12-25. Branch survival/fire-status-gate-1. Only the gate file changed (Loop/Editor/FireStatusGate.cs); no game code.

## Result first: the promise is not safe at the edge

A fire that said "Lasts the night" was left alone behind walls until dawn, three times.

| run | the count past dawn when left | left for | flame at dawn | last flame | the count was |
|---|---|---|---|---|---|
| 1 | 26 s | 5.5 min | NO | 170 s before dawn | 55% too long |
| 2 | 26 s | 8.3 min | NO | 3 s before dawn | 6% too long |
| 3 | 84 s | 7.2 min | yes | 43 s after dawn | 8% too long |

- The words turn to yes when the count is 15 s past dawn. The count ran 6 to 8% long in two runs and 55% long in one. So 15 s is too thin: a "Lasts" near the edge can be false.
- In all three the fire still gave 5 to 10 kW at dawn with no flame: glowing wood. Whether glow counts as "lasting" is a design question, not mine.
- Run 1's 55% is not explained. In that run the gate had let the fire burn down only 10 minutes; in runs 2 and 3, 40 minutes.

## What is forced, and what this does not prove

- The gate set the clock each time, so dawn fell where the test needed it. Written on the stills' captions and in the lines.
- The walls are the test's two boxes, not built pieces. The wind is held at 6 m/s by the gate. The gate laid the logs.
- The fire burned at 8 times speed while left. The earlier count check ran the same way.
- The stills do not show the words: they sit on a screen layer the picture function does not draw. The words are proved by the gate's lines only.
- A comfortable "Lasts" (many minutes past dawn) was not left to dawn. The wood here holds longer than a whole night, so the gate burns it down first.
- Not in the crash world, not with a running clock from dusk.
- The normal gate (without FS_DAWN_S) was not run again after this change. The new step sits behind that switch and is skipped without it.

## Not done from the Checker's list

- The repair of the rule for a fire he walks away from.
- The wall change taking 2 to 3 s where Systems asks for one.

## Files

- fire_status_dawn_lines_30s_red.txt, fire_status_dawn_lines_30s_second_run_red.txt, fire_status_dawn_lines_120s.txt
- dawn_30s_4_left_alone.png, dawn_30s_5_at_dawn_no_flame.png (run 1); dawn_120s_4_left_alone.png, dawn_120s_5_at_dawn_flame.png (run 3)
- Run: FS_DAWN_S=30 (or 120) with the firestatus gate.
