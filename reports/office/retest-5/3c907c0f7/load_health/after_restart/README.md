# Load after a restart, after a walk, and in the air: seed 1

Game build: **3c907c0f7** (survival/sleeper-1). Test code: Load75, part `restart`, at office/retest-5 1cacdcdbb/6b6d0987f (run 1) and e14a6b2b6 (run 2, which adds the burn columns). Keys go through GateInput. Seconds are game seconds.

**Health is not held.** Two values are FORCED:
- each jump try sets health and warmth to 100 at its start;
- Alt+R sets its own values (100 / 100).

## The result

**The load itself never takes health.** In all 9 tries, health in the 5 s after Alt+F9 never fell below its value just before the load. Every try shows:
- Falls 0 → 0, LastDropM 0.00, LastFallHurt 0.00.
- Teleports +1 per load.
- He is back on the save spot (0.00 m off).
- He is grounded on the first frame after the load.
- No errors logged.

| Try | What happened | Health just before the load → 5 s after (lowest) | Notes |
|---|---|---|---|
| R1 ×3 | Alt+R; Alt+F5 as soon as he can be moved; Alt+F9 at once | 100 → 100 (100) | He could be moved 7.9 to 8.2 real s after the new scene. He was already grounded then. |
| R2 ×3 | Alt+R; Alt+F5 when he stands; W for about 3.15 m; Alt+F9 | 91.1 → 94.1 (90.9), run 1. 91.2 → 94.2 (90.9), run 2. | **The health loss happens during the walk, before the load. It is the fire (see below).** |
| R3 ×3 | Alt+F5 standing; Space; Alt+F9 while not grounded (y 0.05 to 0.11 m up) | 100 → 100 (100) | The load puts him back on the ground from the air: grounded on frame +1, y 17.589. No fall is counted. |

## Try 2: what took the health

The restart spot is (6.97, 17.59, −130.06). W from there walks him into the camp fire, which is about 3 m ahead.

Run 2 logs NightHealth every frame. Every one of the 210 health drops in try 2 has these values:
- `in fire True`
- 17.4 to 18.5 kW near the feet
- `burn 10.00/s`
- `on embers False`

The drops start about 1.1 m into the walk, at about (6.60, −127.95). They stop when the load moves him out. After that, health climbs again.

This is the fire's burn rule working as written. It is not a load or fall fault. He walked into the fire because the test held W from the restart facing.

**One fact, noted only:** the load does not put back the saved health. The save was made at 100. After the load he kept the 91 he had before it. Warmth behaves the same way; this was noted earlier on the first load page.

## The first frames after each placing

`load.txt` holds these lines for each try:
- R1: the first 10 frames after he can be moved;
- all tries: the first 15 frames after the F9 release.

Each line has: grounded, y, the ground's top under him (and the born height), y over the top, ccVelY, falls, LastDropM and health.

At the restart and load spot, the values were the same on every frame:
- grounded True;
- y 17.589;
- top 17.747 (the loose snow's top; he stands 0.158 m into it);
- born 17.397.

The per-frame CSVs are in `run1/` (all 9 tries) and `run2_try2_burn/` (try 2 again, with the inFire, underKw, burnPerS and onEmbers columns).
