---
name: code-health-check-12-10
description: 12-10 read-only health check of the trunk (829eb769): numbers, how tied the survival core is to factory code, verdict = carve a clean Survival assembly in the same repo
metadata:
  type: project
---

Read-only check by a subagent, Thu 10 Dec 2026, trunk 829eb769 (not compiled, no frame rate measured; line groups +/-10%).

- 300 C# files, 56k lines: runtime 39k, tests 13k, editor 3.7k. One assembly, no asmdef.
- 2,026 knobs, 511 ring1_; 1,320 runtime read sites, nearly all by string; 126+ inside Update/Tick bodies.
- Survival core (player, camera, warmth, fire, weather, sack, gather, save) = ~9,250 lines, of which ~2,500 are real rules and the rest factory plumbing. Liftable as ideas and numbers, not as files: Engineer references 43 classes; the campfire is a Building in the Grid; weather is ticked from Fight.Update; the save is a factory save; EngineCore.I has 333 refs in 63 files, Fight 603 refs in 69 files.
- Dead weight for a survival game: ~30k of 39k runtime lines (fight/raids 8.5k, Engine loop 7.2k, factory 6.9k, HUD windows 2.8k, bots 2k, benches 1.9k).
- Smells: 130 static classes, ~584 mutable statics (cause of the Play-statics bugs); four overlapping heat systems; ~357 hand-written y=0 vectors; tests set knobs 367 times.
- Verdict: (b) same repo, new asmdef-bounded Survival assembly, port system by system, old code tagged and out of the build: 6-9 days. (a) strip in place 8-12 days and the knob web stays. (c) new project 8-12 days, a week with nothing playable.

**How to apply:** Lead recommended (b) to the director, done alongside the fire-only build (ZERO-1 by knob is the quick way to play; the carve follows what he keeps). Awaiting his decision. Related: [[need-loop-automation-late]].
