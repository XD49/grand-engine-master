# OFFICE-GATES-1: survival/sleeper-1 gates on seeds 2, 3, 7, 13

Office PC, 24 Dec 2026. Tested commit: `b3becce2ba8bfec43aa37ea00be70fa6a91c0116` (origin/survival/sleeper-1, detached). Unity 6000.6.10f1, the same as ProjectVersion. knobs.csv as committed. No code changed.

All gate runs: `-batchmode -nographics -executeMethod GE.Survival.CrashWatch.EditorTools.CwProbe.RunAndQuit <flags> -cwSeed N`. One Unity at a time.

## Red lines

| Gate | Seed | Time | Red |
|---|---|---|---|
| cw24 | 2 | 176 s | 1 FAILED: "after the blind time it waited on the lost spot, searched and locked again in the open (19.5 s after the flash; Systems: 18); a flash inside the 20 s rest was refused" |
| cw24 | 7 | 305 s | 5 FAILED: "4 s into the wait on the lost spot the pool is still drawn (strength 0.00) and the dimming is off (its share 0.00)"; "he stood in the open: locked again 45.0 s after it lost him; wanted 71.7 -> 0.0 (a new lock adds 10)"; "the second lock lands 1203.23 m from his feet"; "a flash: blind for 0.3 s, the lock broken, wanted fell by 0.0; a second flash at once was refused"; "after the blind time it waited on the lost spot, searched and locked again in the open (40.3 s after the flash; Systems: 18); a flash inside the 20 s rest was refused" |
| cw24 | 13 | 230 s | 5 FAILED: the same five lines as seed 7 (wanted 62.6 -> 0.0; second lock 1114.11 m from his feet; blind 0.2 s; 40.2 s after the flash) |

Caution, NOT TRACED: every cw24 run logged `RenderTexture.Create failed` (no graphics device), including the seed 3 pass. These reds may come from the headless run and not from the code. Running cw24 once with graphics would settle it.

## Passes

| Gate | Seed 2 | Seed 3 | Seed 7 | Seed 13 |
|---|---|---|---|---|
| EditMode GE.Survival.Core.Tests | 80/80 pass, 0 fail, 0 skip (90 s, incl. compile) | | | |
| cw22 (with -cw19, the wreck search) | PASS 336 s | PASS 412 s | PASS 376 s | PASS 412 s |
| cw23 (soldiers' ground) | PASS 117 s | PASS 151 s | PASS 145 s | PASS 168 s |
| cw24 (gaze step 1) | red | PASS 180 s | red | red |
| cw26 (siege field; no seed option, run once) | PASS 114 s | | | |

## Not run, and why

- **cw25, cw27, cw28, cw29:** need the GPU. On seed 2 each crashed Unity under -nographics (exit -1073741819) right after `RenderTexture.Create failed`: cw25 at 37 s, cw27 at 43 s, cw28 at 267 s, cw29 at 123 s. Before its crash, cw29 seed 2 logged ok for the ground rays, the swarm rig, the sleeper seated with its fire laid, and 12 fellable trees (nearest 38 m). Seeds 3, 7 and 13 were not tried.
- **SleeperWorldGate:** windowed by its own header ("Windowed, by real keys") and has no seed option.
- **cw23 old camp (-cwOldCamp):** not in the brief's list; not run.

## Files

- `runlogs/summary.txt`: one line per run (exit, seconds, result).
- `runlogs/*.trimmed.txt`: the CWPROBE lines plus crash and error lines from each Unity log. Full logs (up to 20 MB) are kept on the office PC. Licence lines and the user path have been removed.
- `runlogs/core_tests.xml`: the EditMode result.
- `facts/`: the facts files these runs wrote into reports/world/crash-watcher/. They were copied here and the worktree was restored.
