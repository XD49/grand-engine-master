---
name: batch-compile-before-windowed
description: Coders: no windowed Unity run before a -batchmode -quit compile check passes on the same folder (0 error CS)
metadata:
  type: feedback
---
Before any windowed (non-batch) Unity gate run, run `-batchmode -nographics -quit` on the same project folder and require 0 "error CS".

**Why:** 12-13 a windowed gate run hit compile errors and put the Safe Mode dialog on the director's screen (Lead standing rule, both coders).

**How to apply:** every chain script: batch compile step first, stop on any error CS, only then launch windowed gates. See [[check-play-before-recompile]].

Also: never edit scripts in a project folder while a gate chain is running there. 12-13 Coder 4 edited mid-chain; the next windowed gate compiled the half-edit and hit error CS.

Runners: Coder 3 scratchpad tb/run_*.sh call tb/compile_check.sh first; any new runner does the same. Batchmode never shows the Safe Mode dialog (it reached the director several times; he had to click it). Related: [[home-pc-shared-background]].
