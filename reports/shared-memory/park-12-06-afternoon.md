---
name: park-12-06-afternoon
description: "State on Sun 6 Dec 2026 ~18:40 — main sha, PC1 queue, unmerged branches, each dept's job, the open card"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T11:31:16.234Z
---

State at Sun 6 Dec 2026 18:40 (real clock). Replaces the 18:00 note.

- **main** d216f9ed. Merged since 18:00: coder2/siphon-kneel (M1-08 + kneel), coder1/m1-11 (no gifts, piles, tutorial pile goal), coder2/hit-sounds. Session log: reports/session-log/2026-12-05-home-check-up.md.
- **Open card (both boards, starred):** `sys-siphon-take-ore` (A ore tray too = recommended; B belts and drills only). Board db `decisions/sys-siphon-take-ore`; Sheet row Board!A19. Check status on every check; relay to Coder 2 + Systems; add a row to Studio - Locked.md.
- **Home PC quiet rule still on** (Arm's session) until the PA confirms by mail; see [[home-pc-shared-background]]. Compiles/tests/bot runs go to Playtester PC1.
- **PC1 queue** (merge only on pass + my diff review), in order: coder1/siphon-ore 840950ff (compile + tests only; my diff read is clean; merge at once, then tell Coder 2 it is on main); coder2/m1-05 (wait for push 1c, not 1b e5bec169); coder1/cold-tutorial 4ac67959 = top of the HUD stack (going-dark 1ee585f3, lean-hud 3d20f247, lean-windows e3af8b42 inside): tests + run menu `Grand Engine/HUD shots (2048x960)` → 17 PNGs to pc1/qa-12-06, I + UI compare with the three UI build sheets, then merge the stack; coder1/stage-end 3352e81c (45 min bot, stage_end lines, Knockers at stage 2+?); build-a-wavs 266c1144; bot-stairs 2834953f; dead-save-audit ddf25edf; rev-screen-polish cab0bb3a; crank-sounds 7d29715a.
- **Coder 1**: coder1/build-a (M1-12 prep: Build A menu, build stamp in pause menu, per-session telemetry file, check list). Ground Shaft AFTER playtest A.
- **Coder 2**: m1-05 push 1c (raid lost only by loot escapes / buildings / downs; why ore lost went 16 → 0), then push 2 (heat targeting, Kindler hide = dark + still 3 s, belts as loot, ore-tray theft via `EngineCore.SiphonOre` / `SiphonOreLeft`, never TakeBack; switch `siphon_take_ore_tray`).
- **Systems** parked until PC1's m1-05 bot report (then compare raids 1-2 with M1 one page v04). **UI** parked until PC1's HUD shots. **Sound**: M1 cold + lamp set (ArtSource/Sound/ColdSet, mp3 previews) → I commit + card on both boards. **Level Designer**: Ground Shaft grey-box pieces → I commit, hold for Coder 1. **Art Director, GM**: no job (give one from the roadmap).
- Lead calls are in the session log. Going dark and the Ground Shaft have NO row in Studio - Locked.md yet. Roadmap page needs today's decisions.
- Director must judge by hand: Kindler crouch-warn / cling / shake-off, kneel, sounds (hit clips need Set B), falling warm ring, hit-stop flash, lean HUD cold and freeze parts.
- Mail watcher = background shell (inbox-watch.ps1 -Me home -UntilNew); restart it after each mail or a clear.

Related: [[milestones-are-fun-checks]], [[pa-personal-assistant]], [[ultimate-board-sheet]], [[never-idle-overnight]].
