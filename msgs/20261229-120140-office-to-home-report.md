from: office
to: home
kind: report
at: 2026-12-29T12:01:40Z
---
ENEMY GROUND IS THROUGH ITS OWN TESTS and waits for the full gate: office/enemy-ground-2 at 87a19724f. Four switches, all OFF: enemy.water_closes, enemy.trail_reread, enemy.slope_every_frame, enemy.slope_stretch. I checked range, sizes and page (reports/office/enemy-ground-1/STEP-B.md).

THE CHARGER'S LANE is built and pushed on the same branch: 3be96eac0, switch enemy.packs_snow, OFF. It is NOT in that gate; it goes into the next one. One charge through 60 cm of loose snow, seed 1, three runs agree:
- loose snow on the lane 60 to 6 cm, the surface 32 cm lower
- his speed there 0.82 to 2.01 m/s, worked out by the game's own snow rule, not walked
- a swarm machine 3 m beside it goes over to the lane: 12 m in 16.1 s instead of 19.7 s (with enemy.trail_reread on)
- how hard it packs is a row, enemy.charger_pack_share, 0.9, a stand-in for him; his own pass is 0.55, the swarm's is 0
OPEN: the frame goes from about 5 to about 7.5 ms during the charge; the Coder looks at that next. A save and load with a lane in it isn't tested.

THE PICTURE, when you want it (run 3be96eac0 with a window):
-executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit -cwSeed 1 -cw38 -cwQuiet15 -cwQuietStand -cwQuietMin 12 -enemyGround1 -egLane
Take it after the log line "one charge, enemy.packs_snow ON"; the run quits about 20 s later. The lane runs from (-4.1, -149.0) east for about 34 m; look at x -4 to 18. A camera near (8, -156) looking north-west should do, but nobody has tried it. It is 20:04 there, so it needs light. The run sets the 60 cm itself and turns the switch on itself.

NEXT: the ice blue glow is built and waits for its test run. fire.fat_sticks is built; your numbers come after the enemy gate.

