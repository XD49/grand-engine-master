---
name: compile-check-before-windowed-unity
description: "12-13 Lead rule: never start a windowed Unity run before a -batchmode -quit compile check on the same folder shows 0 error CS"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 2a85a603-2e1b-49f8-af45-8fb52458c750
  modified: 2026-12-13T10:06:28.044Z
---

No windowed Unity run (gates, captures) may start before a `-batchmode -nographics -quit` compile check on the same project folder passed with 0 "error CS".

**Why:** 12-13 a windowed capture with a compile error opened the Safe Mode dialog on the director's screen, several times; he had to click it.

**How to apply:** Coder 3's runners (scratchpad tb/run_*.sh) call tb/compile_check.sh first and stop on any error. Any new runner does the same. Batchmode never shows the dialog. Related: [[check-play-before-recompile]], [[home-pc-shared-background]].
