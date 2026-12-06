---
name: park-12-06-afternoon
description: "State on Sun 6 Dec 2026 ~18:40 — main sha, PC1 queue, unmerged branches, each dept's job, the open card"
metadata:
  node_type: memory
  type: project
  originSessionId: b00e82ad-902f-4cbd-a34b-51e5cce59b34
  modified: 2026-12-06T11:31:16.234Z
---

State at Sun 6 Dec 2026 ~19:45 (real clock). Replaces the 19:15 note.

- **main** b9278451 (docs only since 9f43b7aa code; PC1: compile 0, tests 114/0).
- **Tokens 19:25:** 5-hour 90% (resets 22:10), weekly all 62%, Fable 43% (reset Fri 11 Dec 22:00): far over pace. Until 22:10 only blocking jobs; home depts are deliberately idle (director told).
- **Siphons (director, locked 12-06):** `sys-siphon-take-ore` = A: nearest loot first (ore tray, drill, belt, heap, chest), then wreck buildings; `dir-siphon-pack-v01`: go home only when every building is destroyed, Engine not a target, shot = attacks the Master, friends join, help downed friends, flee when many die. Numbers (Lead calls): `Systems - Siphon wreckers v01.md` (5 dmg / 2.5 s, hp table, raid_held_wrecked 3) and `Systems - Siphon pack v01.md` (4 friends in 12 m for 8 s, 2 claw 25/2 s, downed at 1 hp 6 s + drag home, fear 6 deaths/10 s, rout at half). **Coder 2**: push 2 = nearest loot + wreckers (+ heat targeting, Kindler hide, nests_on 0, auto-holster, J flash); push 3 = pack. Not briefed yet: Art (help/drag/flee motions), Sound (alarm, fear), GM watch sheet v02.
- **Coder 1's stack is NOT merged.** Top = `coder1/stack-fix` f78b6ee4 (on shots-fix 235c893d, factory-sounds 494caf86, cold-sounds 31a71a78 ...). 31a71a78 FAILED on PC1 (2 tests, tutorial bot at 6b, missing .metas); stack-fix claims all fixed + 7 HUD fixes from `UI - HUD shots check v01.md`; uncompiled. **PC1** runs f78b6ee4: compile, tests, tutorial, HUD shots again (17 PNGs to origin/pc1/qa-12-06), 20 min bot, Build A build, by-hand lists; after that a 45 min baseline bot on main. Merge only on pass + my diff read (I have read none of the stack's diffs yet). Coder 2 push 2 goes first on PC1 when it lands.
- **Open cards (both boards):** `snd-m1-cold-set` (freeze A/B, Lead pick B), `snd-m1-factory-set` (yes/no). Sheet Board!A20, A21; clips in Drive folder "Ultimate Board - GE media". Director answers on the Sheet (Answers tab): read it at every check.
- **Home PC quiet rule still on** until the PA confirms Arm's session is over (asked 19:13, no answer yet); see [[home-pc-shared-background]]. Parked for that: Art Director + Level Designer renders (true-scale shot, Swarf swarm shot -> Swarf look card, Ground Shaft kit).
- Lead calls are in the session log (reports/session-log/2026-12-05-home-check-up.md). Going dark and the Ground Shaft have NO row in Studio - Locked.md yet. Roadmap page needs today's decisions.
- Mail watcher = background shell (inbox-watch.ps1 -Me home -UntilNew); restart it after each mail or a clear. Morning check Mon 10:00, cards ready.
- git: add only named files, never `git add reports` (it swept 53 MB of old playtest logs once; director said keep them).

Related: [[milestones-are-fun-checks]], [[pa-personal-assistant]], [[ultimate-board-sheet]], [[never-idle-overnight]].

**Added ~19:45 (enemy ecosystem, director's steer, locked dir-enemy-ecosystem):** every enemy attacks factory buildings (Factorio); one rule book. Written + committed: `reports/explore/enemies/GM - Enemy ecosystem rule book v01.md`, `reports/explore/Systems - Ecosystem mechanics check v01.md`. **Lead TODO first thing after the clear:** read both; make Lead calls on GM's Q2-Q5 (Systems agrees with the GM leans; Q4 not in M1); seed ONE card for Q1 (does the Founder/titan come to the factory?) with a picture on both boards; brief Coder 2 on Kindler/Swarf building attacks (push 4, numbers in the Systems page); fix the stale Glowplug name row; brief Art + Sound on the pack motions and alarm/fear sounds when the PC is free.
