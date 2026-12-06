# Coder 2 - Player build hang v01

**Cause:** the build is started the wrong way, not broken by the project.
- `BuildPipeline.BuildPlayer` called straight from `unity command script eval` hangs at BuildPlayerDataGenerator / TypeDb-All.json, with bee_backend and dotnet idle at 0 CPU. That's what happened on this laptop (twice) and on PC1.
- The eval holds the editor's main thread for the whole build, and the build's Bee step waits on the editor: a deadlock.
- **Fix:** queue the build with `EditorApplication.delayCall`, so the eval returns at once and the build runs on the editor's own tick. New script: `tools/unity/build_player.sh [out_dir]` waits for a result file.

**No build settings, project settings or packages changed.** The only new file is the script (plus this report).

## Evidence (Coder 2 laptop, 2026-12-06, Unity 6000.6.10f1)
1. **The tool alone is fine.** I ran BuildPlayerDataGenerator's exact command line from the Bee graph (`Library/Bee/1900b0aP.dag.json`) by hand, outside Unity. It finished in under 2 min and wrote TypeDb-All.json (983 KB) and RuntimeInitializeOnLoads.json.
2. **The same project, the same open editor and the same build options, queued with `delayCall` from `script eval`:**
   - Succeeded in 3 min 29 s, 0 errors;
   - TypeDb-All.json written (985 KB).
   Before this, the blocking form hung twice here (at the same step, I killed the processes), and on PC1 for 30 min with a clean build folder.
3. **The built player works.** `GrandEngine.exe -horde -hordeOut ...` ran all 9 phases and quit by itself.
4. `build_player.sh` itself: `./tools/unity/build_player.sh Builds/ScriptTest` printed "Succeeded 00:00:29 errors 0" (an incremental build after the first one) and wrote GrandEngine.exe. Its first test run failed: it passed a Git Bash path (/d/...) to C#. Fixed with `cygpath -m`.

Not done: I didn't run a third, blocking build to catch the deadlock in the act (it needs killing processes again). The hand-run tool plus the queued build make the cause clear enough.

## First player numbers (horde stress test, this laptop: RTX 3060 Laptop, Ryzen 5 5600H, 1600×900, vSync off)
| Phase | Mean ms | p95 | fps |
|---|---|---|---|
| A factory only (1000 belts, 200 machines) | 10.17 | 13.02 | 98 |
| D full art budget (+400 swarm, 40 raiders, 3 giants) | 10.83 | 13.02 | 92 |
| F full, no bones | 10.01 | 12.30 | 100 |
| G swarm as 400 GameObjects | 11.19 | 13.57 | 89 |
| I real sim (400 Swarm + 40 raiders) | 13.18 | 17.30 | 76 |

- The full art budget costs +0.7 ms over the factory in the player (the editor said +1.8 ms).
- The real sim costs +3 ms (the editor said +8 ms).
- The factory still makes ~11,700 draw calls.
- The advice from the stress report stands: keep the art budgets; the speed work is the sim/AI and instanced belts.
- Raw output: `reports/playtest/horde_player_run1.txt`.

## Also seen
Two `dotnet` processes from 5 Dec (PIDs 40412 and 48140) are still alive on this laptop, probably left over from the killed builds. I left them alone.
