---
name: park-12-06-afternoon
description: "State on Sun 6 Dec 2026 ~18:00 — main sha, PC1 queue, what each dept is building, open observations"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T10:56:18.377Z
---

State at Sun 6 Dec 2026 18:00 (real clock). Replaces the 14:30 / 15:40 park notes.

- **main** 7f734bc5 (merged today: stress-test, drill-fixes, m0-3, m1-warm-ring, hit files, build-hang, rev-screen v04). Approval Board: 0 open cards. Session log: reports/session-log/2026-12-05-home-check-up.md.
- **Home PC quiet rule still on** (Arm's session) until the PA confirms by mail; see [[home-pc-shared-background]]. Compiles/tests/bot runs go to Playtester PC1.
- **PC1 queue** (merge only on pass + my diff review): coder2/siphon-kneel d9025ea2 (contains m1-08; my diff read found no blocker) -> merge, then Coder 2 merges main into coder2/hit-sounds 736a1274 -> merge; coder1/m1-11 5da2ec20 step B; coder1/build-a-wavs 266c1144; coder1/bot-stairs 2834953f; coder1/dead-save-audit ddf25edf (+ pit walk-out); coder1/rev-screen-polish cab0bb3a (screenshots vs UI build sheet).
- **Coder 1** next: going dark player side (coder1/going-dark; expose IsDark/still/crouched read, send name to Coder 2), then lean windows after UI's sheet, crank/stall sounds. Ground Shaft AFTER playtest A.
- **Coder 2**: coder2/m1-05 push 1 (raid table 1-5, first raid min 10, 2 groups, mercy off, bounty hidden, Swarmling->Swarf text), push 2 heat targeting + Kindler hide.
- **UI**: Normal HUD build sheet (M1-10). **Level Designer**: Ground Shaft grey-box pieces. Systems / Art Director / GM / Sound: no job right now (give one from the roadmap).
- Lead calls today are in the session log (kneel rule, belts 14 + pinned starter coal, going dark to one page v03 s6, M1-05 build call). Going dark and the Ground Shaft have NO row in Studio - Locked.md yet.
- Open: roadmap page needs today's decisions; Systems to review Coder 2's PROPOSED kindler/siphon knobs; hit clips only play with Sound Set B on; director must judge by hand: Kindler crouch-warn, cling shake-off, sounds, falling warm ring, hit-stop.

Related: [[milestones-are-fun-checks]], [[pa-personal-assistant]], [[ultimate-board-sheet]], [[never-idle-overnight]].
