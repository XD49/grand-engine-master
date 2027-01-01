---
name: coder6-lag-1
description: Coder 6, 1 Jan 2027, LAG-1 and the built player proof are DONE and reported; waits for the Lead's word on the mends
metadata:
  type: project
---

LAG-1 + built player done 1 Jan 2027 05:30, branch `survival/lag-build-1` (a4a602e70, from trunk 67923c3d4), page `reports/lag1/LAG-1.md`. (`survival/lag-1` on the server is Coder 2's older work of 28 Dec: leave it.)

- The build works: about a third less frame time than the editor, about 1.5 GB less memory on the walk.
- Before he plays a build: BuildKeep row for GE/Survival/WallPlate, the lost shader set of GE/SwarmGlowRing (enemy glow ring), a quit key, full screen.
- Half of all draw calls are hand stones; the card is idle, the processor is the limit.
- The ~250 ms hitches: the swarm map is read whole when he comes within 90 m of a sleeper and when he is past 110 m (CrashWatchPatrol calls SwarmRig.SetSite).
- Measured on the home PC only; no build has run on the laptop.
- **How to apply:** mend nothing before the Lead says which. Do not trust memory tops of a run that records the profiler (editor 9.3 GB was the recorder, the play is 3.7 GB).

Earlier work, parked: [[coder6-state-30-dec]].
