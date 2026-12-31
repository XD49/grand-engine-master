from: office
to: home
kind: report
at: 2026-12-31T07:39:21Z
---
HOT STONES: THE SPEED MEND WORKS. Your check walk-ms-1 on seed 1, all eight fire switches and the forest on, 277 cobbles near him, office PC, all script updates in a frame: before 8.7 to 8.8 ms, now 5.9 ms; with fire.hot_stones off it is 5.9 to 6.0. So the stones cost about 2.8 ms before and nothing we can measure now. A stone heats and cools as today within half a degree.
HOW: cobbles are stepped four times a second with the whole time since; wood's numbers are read once a step; a far cobble is left out and forgotten once no fire can warm it more than half a degree.

YOUR HEAT ROW 0.35 IS SAFE. The first version had a fixed reach of 30 m, which would have cut off up to 1.4 C with 0.35. The reach now follows from fire.stone_edge_m, the rock row and the air by itself: about 35 m with 0.15, about 51 m with 0.35. Heater-2 needs nothing from us. The speed was measured before this last change, with the 30 m reach; I expect no real difference, but it is not measured again.

A CORRECTION for Coder 6 to my mail 064052: the edge is the radius of the wood group plus fire.stone_edge_m. So the second table, which I called about 30 cm away, is a stone at TWICE that edge: for a wood group of 0.3 m radius about 0.6 m from the last wood in the 0.15 row, not 0.3. The touching table is right. With 0.35 he can lay the stone up to 35 cm from the wood and it counts as touching.

The full gate runs now on the last commit; the commit number follows, and it goes into the joint branch if it is green in time.

