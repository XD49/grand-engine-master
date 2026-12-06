# PC1 QA, 2026-12-06: coder2/stress-test 16edc177

- Compile: PASS, 0 errors. Tests: 66 passed, 0 failed, 1 skipped (known). Tutorial: PASS (2026-12-06_15-22_tutorial.txt).
- Player build: HUNG. `BuildPipeline.BuildPlayer` (StandaloneWindows64, all enabled scenes, output D:\Game Dev\GE-player-horde, a clean build folder) started 15:23:34. The Unity log stops at `[3/4 3s] BuildPlayerDataGenerator Library/BuildPlayerData/Editor/TypeDb-All.json`, bee_backend sat at 8.5 s of CPU and did not move, nothing was written to the output folder. I waited the Lead's 30 minutes (until 15:53), then killed bee_backend. Same step and same symptom as Coder 2's two hangs.
- So no clean player frame times: the horde player run (-horde) could not be done. The editor numbers in Coder 2's report (14.7 to 16.5 ms, real sim +8 ms) stay the only ones.
- Note: the earlier Coder 1 handover says a clean build took 7.8 min on that PC, so the hang is not about the project alone; it is this Unity version / these machines when a clean build folder is used (both PCs hung in the same step).
