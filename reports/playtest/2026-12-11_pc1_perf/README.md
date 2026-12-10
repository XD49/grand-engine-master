# PC1 laptop performance, 11 Dec 2026

Build: explore/frontier-ring1 79aace5c. Compile: 0 errors (8 warnings).
Machine: Ryzen 5 5600H, RTX 3060 Laptop, Legion Balance power mode. Unity 6000.6.10f1 EDITOR, Game view maximised 1920x888, vSync off, quality "PC".
Method: scripted (walk_scoop_driver.cs.txt, run by eval, no project change): walks a turning loop at walk speed, one shovel scoop about every 9 s,
180 s per weather, 20 scoops per weather, window focused throughout.

## Causes, worst first (main thread, PlayerLoop time, deep profile off)

| # | Owner | Typical cost per frame when active | Editor-only? |
|---|---|---|---|
| 1 | GroundChunks.LateUpdate (chunk mesh rebuild, own time) | 7-10 ms | no |
| 2 | Physics.BakePhysXCollisionMeshData under GroundChunks (MeshCollider.sharedMesh set after each rebuild) | 4-5 ms (one frame 92 ms, one 52 ms) | no |
| 3 | GC: GroundChunks.LateUpdate allocates 850-880 KB per frame -> GC.Collect / CollectIncremental | about 6 ms in the screenshot frame | no |
| 4 | SnowRig.Update (drift/snowfall); allocates about 62 KB per frame | 1.7-1.8 ms | no |
| 5 | One-off stalls: PostLateUpdate.MemoryFrameMaintenance 91 ms (once, Fire); D3D12 CreateCommittedResource 30-44 ms (rare) | rare | not known |

Also: a scoop frame costs about 10 ms in Dig2Rig.Update (incl. its collider bake). Walker.Update allocates 24 KB per frame.
Editor-only: EditorLoop (about 3 ms per frame in a short first test; not measured cleanly) and Profiler.FlushCounters (0.4 ms, profiler only).
CPU bound: in the screenshot frame CPU active 41.8 ms, GPU 11.8 ms.

When causes 1-3 run:
- Survival_One: during snowfall and blizzard (and the first minute after start in the profiled run). In calm and clear the unprofiled median is 6.7 ms.
- Survival_Fire: in ALL four weathers (median 21-24 ms). I did not trace what keeps marking chunks dirty there (possibly the fire/melt; a guess).

## Frame times (not profiled)

| Scene | Weather | avg fps | p50 ms | p99 ms | worst ms | >50 ms | >100 ms |
|---|---|---|---|---|---|---|---|
| One | calm | 123.0 | 6.7 | 25.4 | 41.5 | 0 | 0 |
| One | snowfall | 45.1 | 21.6 | 32.9 | 44.1 | 0 | 0 |
| One | blizzard | 42.6 | 22.8 | 34.4 | 67.2 | 1 | 0 |
| One | clear | 132.1 | 6.6 | 24.7 | 39.1 | 0 | 0 |
| Fire | calm | 49.2 | 21.1 | 32.5 | 42.3 | 0 | 0 |
| Fire | snowfall | 42.6 | 22.7 | 34.4 | 67.5 | 1 | 0 |
| Fire | blizzard | 40.7 | 23.7 | 35.5 | 48.2 | 0 | 0 |
| Fire | clear | 41.9 | 23.0 | 35.0 | 91.7 | 1 | 0 |

## Against the director's session (Survival_One, c39ff6b1, hand played)

| Weather | then avg / worst / >100 ms | now avg / worst / >100 ms |
|---|---|---|
| calm | 67 / 127 / 5 | 123 / 42 / 0 |
| snowfall | 44 / 823 / 78 | 45 / 44 / 0 |
| blizzard | 44 / 190 / 22 | 43 / 67 / 0 |
| clear | 48 / 138 / 12 | 132 / 39 / 0 |

Not like for like: a person played then (tool changes, time keys, focus changes), a script now, and the game view size differed.
So the missing 100+ ms spikes are not proof that they are fixed. Averages in snowfall and blizzard have not improved.

## Not done
- Standalone development build: not made. The scripted walk/scoop runs through the editor's eval and cannot run inside a player without adding code,
  so the editor's own cost is not separated.
- Profiled runs were 60 s per weather (20-26 scoops per scene). Their timings include profiler overhead; use the table above for fps.
