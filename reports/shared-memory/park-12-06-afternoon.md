---
name: park-12-06-afternoon
description: "State on Sun 6 Dec 2026 ~18:40 — main sha, PC1 queue, unmerged branches, each dept's job, the open card"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T11:31:16.234Z
---

State at Sun 6 Dec 2026 19:15 (real clock). Replaces the 18:40 note.

- **main** b1353437 (+ the 19:15 log commit). On main: coder1/siphon-ore, playtest-a-audit (report), stage-end, coder2/m1-05 push 1c. stage-end + m1-05 together not yet compiled (PC1 asked).
- **Decided 19:04 (Sheet): sys-siphon-take-ore = A + note.** Locked: nearest loot first (ore tray, drill, belt, heap, chest); nothing left = Siphons attack the nearest factory buildings (Factorio feeling). Replaces 'idle 12 s then leave'. Open with the director: is the Engine itself a target (Lead reading: no). Coder 2 builds it in push 2 (`siphon_wreck_when_empty`), Systems writes `Systems - Siphon wreckers v01.md` (numbers).
- **Open cards (both boards):** `snd-m1-cold-set` (freeze A/B, Lead pick B), `snd-m1-factory-set` (yes/no). Sheet rows Board!A20, A21.
- **Home PC quiet rule still on** (Arm's session) until the PA confirms by mail; see [[home-pc-shared-background]]. Compiles/tests/bot runs go to Playtester PC1.
- **PC1 queue**: HUD stack coder1/cold-tutorial 6a04fa82 (tests, tutorial, 17 HUD shots, I + UI compare with the UI build sheets); quick compile + tests of main; then coder1/cold-sounds 31a71a78 = ONE run for Coder 1's whole stack (build-a-wavs, crank-sounds, bot-stairs, dead-save-audit, rev-screen-polish, build-a 0cd0f2cc, playtest-a-fixes fa135902, fixes-2 c85a4f55, cold-sounds): 20 min bot, Build A trial build, by-hand lists. Merge only on pass + my diff review (fixes and cold-sounds diffs not read yet).
- **Coder 1**: coder1/factory-sounds (knob `snd_factory_set 1`), then parked until PC1 reports. **Coder 2**: push 2 (loot via SiphonOre, belts as loot, nearest-loot, wreckers, heat targeting, Kindler hide, `nests_on 0`, auto-holster 3 s, J flash).
- **Parked**: GM (watch sheet v02 after the push 2 bot report), UI (until HUD shots), Art Director + Level Designer (until the PC is free for renders: true-scale shot, Swarf swarm shot -> Swarf look card; Ground Shaft kit renders), Sound (no job).
- Lead calls are in the session log (reports/session-log/2026-12-05-home-check-up.md). Going dark and the Ground Shaft have NO row in Studio - Locked.md yet. Roadmap page needs today's decisions.
- Mail watcher = background shell (inbox-watch.ps1 -Me home -UntilNew); restart it after each mail or a clear. Morning check Mon 10:00, cards ready.
- git: add only named files, never `git add reports` (it swept 53 MB of old playtest logs once; director said keep them).

Related: [[milestones-are-fun-checks]], [[pa-personal-assistant]], [[ultimate-board-sheet]], [[never-idle-overnight]].
