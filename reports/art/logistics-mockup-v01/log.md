# Logistics 3D mock-up v01

Picked set: drag chain + Jib (GM `Logistics concepts v01.md`, Art sheets `reports/board/img/Art - Logistics *.png`). Script: `logistics_mockup_v01.py` (Blender 5.1, Eevee, blocky placeholders, no downloads).

- **Grid**: 1 tile = 1 m.
  - Drag chain: 0.92 m trough, items riding at 0.28 m, scraper bars every 0.5 m, moving 1 m/s.
  - Jib: post on a tile, reach 1 tile, 180° swing, 0.9 s round trip.
  - Machine: 2x2 tiles.
  - Master figure: 1.8 m tall.
- **Loop (5 s, seamless)**: ore moves along chain A. Jib 1 picks one ore every 1.25 s and drops it into the machine hopper. The machine presses one bar per two ore. Jib 2 places each bar on chain B, which carries it away.
- **Output**: `logistics_mockup_v01.gif` and `logistics_mockup_v01.png`, 640 wide, 15 fps.
  - Top half: the iso camera (yaw 45, pitch 35, ortho), which is now build mode only.
  - Bottom half: third person at eye height (1.7 m), behind and to the right of the Master, the main view under the new Locked rule.
- Not in git: `PH_Logistics_mockup_v01.blend` and `frames_v01/`.
