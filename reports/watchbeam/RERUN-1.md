# RERUN-1: were the three new red lines flips, or real?

Coder 2, 2026-12-24, on this laptop, in the editor. Old = 14ab78a70 (Swarm) and 38cf2adab (axe). New = ec9ca0f22, the game code of WB-11 (ea8d7330b). Every line: rerun_lines.txt.

## Weak points first
- Five runs a side cannot rule out a small difference in the rifle line: 2 of 5 fail on the old code, 3 of 5 on the new.
- The shot that passed through (2c) did not come back, so I do not know its cause. It is 1 in 6 runs on the new code, 0 in 6 on 14ab78a70.
- The axe check fails when the laptop is slow at the wrong moment. It will keep failing now and then on any code until the check or the swing changes.
- No check was fixed here.
- Corrected after the Checker read it: the first page left out Swarm F, and did not count the earlier axe runs.

## Result
| Line | Old, failed | New, failed | Verdict |
|---|---|---|---|
| Swarm 2, the rifle: at least one killed | 2 of 5 | 3 of 5 | a flip; it was red before WB-11 |
| Swarm 2c, a far shot passes through | 0 of 5 | 0 of 5 | not repeated; cause unknown |
| Swarm 5, the wall row | 5 of 5 | 5 of 5 | red as before; the corrected check is on survival/one-1 |
| Swarm F, three breaker deaths in a row, all clean | 2 of 5 | 1 of 5 | a flip, each time 2 of 3 clean; cause not looked for |
| Loop, axe on a thin dead tree | 1 of 3 | 0 of 3 | a flip; the cause is timing |

No line fails clearly more often on the new code.

## The rifle
Always 14 shots. Hits 26-40 on the old code and 26-34 on the new, killed 0-2 and 0-3. More hits do not mean a kill: the run with 40 hits killed none. So the line asks for something that 14 shots give only about half the time.
With the earlier single runs counted: 14ab78a70 failed 4 of 8 (three of those runs were earlier: one of mine, two of Coder 4's), the new code 4 of 6.

## The axe: timing, proven
- 24 blows logged, 12 on each code. The angle at the contact follows how late the contact frame lands after the hit moment, on both codes alike:

| Late by | Angle |
|---|---|
| 2-11 ms | -25.0 to -25.4 |
| 19-23 ms | -26.2 to -26.7 |
| 27.5 ms | -27.4 |
| 37.9 ms | -29.4 (new code; a blow the check does not count) |
| 45.5 ms | -31.1 (old code; this one failed the check) |

- With the earlier single runs counted: 38cf2adab failed 1 of 4, 14ab78a70 0 of 1, the new code 1 of 4 (gates.txt, a blow at -30 degrees). That earlier blow has no frame time, so there the same cause is likely, not shown.
- Past the hit moment the swing already moves on into its follow-through (Loop/LoopSwing.cs). The check allows 3 degrees, to -28, which is about 30 ms late.
- So any contact frame that lands more than about 30 ms late fails, on any code. WB-11 did not change the swing.
- A way out, not built: let the check judge the angle against how late the frame was. The swing itself is right.
