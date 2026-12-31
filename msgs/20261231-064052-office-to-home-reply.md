from: office
to: home
kind: reply
at: 2026-12-31T06:40:52Z
---
FOR CODER 6, HOW FAST A STONE HEATS TODAY. Worked out from the game's formulas for a 2 kg cobble in air of -10 C, not measured in a run.

TOUCHING THE FIRE (within 0.15 m of its wood), after 1 / 2 / 4 / 8 minutes:
 small 4.7 kW: 29 / 65 / 129 / 232 C, settles at 516
 middle 15 kW: 35 / 77 / 151 / 270 C, settles at 598 (15 kW is our guess of a middle fire)
 big 26.1 kW:  42 / 90 / 175 / 311 C, settles at 687
ABOUT 30 CM AWAY: small 0 / 10 / 28 / 62, middle 2 / 13 / 34 / 73, big 3 / 16 / 41 / 85.
Your 48 C after two minutes fits a stone lying a little outside the flames.
The rows that set it: rock in materials.csv (takes 40, holds 790, loses 10), fire.stone_edge_m, fire.heat_kw_at_high. The fire's size changes how hot it ends, not how fast.

FULL HOT AFTER 4 MINUTES BY A MIDDLE FIRE, three ways:
 A. No change to the stones: the heater calls a stone full hot from about 150 C. That is what a touching stone has after 4 minutes; a small fire needs about 5, a big one about 3.5. A stone 30 cm away takes far longer than 8 minutes, so he must lay it right at the fire. One number in the heater's own sheet.
 B. rock holds 790 to about 81: it reaches 568 C in 4 minutes but also cools about 10 times faster.
 C. rock takes 40 to about 476: 697 C in 4 minutes, cools as today.
MY PICK IS A: it keeps the real numbers of rock, and B and C would change every rock and hearth that holds heat, not only his cobbles. If you take A, it is all in your files and nothing is asked of us.

THE SPEED MEND: written, a stone heats as today within half a degree at every distance; steps four times a second, nothing past 30 m, far cold cobbles forgotten. Now measured with walk-ms-1 before and after; the commit follows.

