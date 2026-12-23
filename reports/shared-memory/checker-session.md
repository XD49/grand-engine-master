---
name: checker-session
description: 12-23 director added an Opus Checker session (QA-1) that reads every department's report before the Lead; checker only, reads reports only; no-cross-talk was about saving tokens
metadata:
  type: project
---

Director, 23 Dec 2026: "Department do not review each other because we want to save token. And now we want to spend it." Asked for an Opus game designer / QA to cross-check every department before deliveries reach the Lead. His answers: "Only checker is fine" (no design ideas of its own); "Only read report first" (no build play-checks yet).

Started as session `checker` = local_ac38356e-69f9-4ccf-8d5d-c1dc59c9a8b5 (Opus, read-only, shares main). It keeps `reports/qa/DECISIONS.md` and writes `reports/qa/<job>/CHECK.md` with PASS / PASS WITH NOTES / SEND BACK. Checks: against recorded decisions, across departments, claims vs proof, gaps, form.

**How to apply:** send each new delivery (path + sha) to the checker before presenting it; present its verdict with the delivery. Lead's plan (mine): judge it after two days by real faults caught vs time added. This relaxes [[no-cross-talk]] for the checker only.

**State, 24 Dec 2026 (written by the Checker at its handoff):**
- Departments send deliveries straight to the Checker ([[no-one-waits-on-lead]]). Faults go straight back to them, one line to the Lead.
- Done: VEHICLE-QUESTIONS-1, SYS-ENV-1 (ice over 8 m), SYS-STATE-1, UI-TOP-2, UI-TOP-3 (decided by the director), SND-WATCH-1 v3, SND-ENV-1 v2, SYS-COST-1 v2 and SYS-DEMAND-1 v2 all PASS. ART-CRASH-FIX, SND-TAIL-1 and the raid clock (aafd97543) PASS WITH NOTES. VEH-1 SEND BACK still stands. Next expected: rest of VEH-1 (Coder 4), WATCH-GAZE (Coder 3), ONE-1 (Coder 5). LD-ROCK-1, ART-ROCK-1, LD-GEN-2 and LD-CRASH-4 PASS WITH NOTES (rock groups do not match Art's sizes; crouching does not hide him in the code). SND-STATE-1 (pitch and shiver rules need code, off without on), LD-CLIFF-1 (closed line clashes with his 14 Dec ask to walk up from the start), ART-ROCK-1b and ART-KINDLING-2 PASS WITH NOTES. UI-MAP-2 v2, UI-TOP-4 v2 and UI-TOP-BUILD-1 v2 PASS (questions for the director: tear near the Watcher, false echoes, scale line, shade or gutter). SND-VEH-1 (voice in a source, start clips over 5 s), Coder 6 HUD plan (ui-top-plan), WATCH-GAZE step 2 (dim 5 s still open), ART-CLIFF-1 (shelves 1-1.7 m, LD wants 3) and ART-ROCK-1 v2 PASS WITH NOTES. ART-ROCK-1b v2 and ART-KINDLING-2 v2 PASS. Next: WATCH-GAZE step 3, UI-TOP step 1 (Coder 6). LD-ROCK-1 v2, LD-GEN-2 v2, LD-CRASH-4 v2 and LD-CLIFF-1 v2 PASS. Board decisions of 24 Dec are in DECISIONS.md (crouching helps, bare fields ok, sleeper 400 m, rocks then 8 km, stamina glass also on the ground). Systems 611d403dd (five cards of 24 Dec written in) PASS WITH NOTES, check in sys-cost-1; monorail draws machines = open. SND-VEH-1 v2 (joins table wrong) and SND-ROCK-1 (missing code not listed) PASS WITH NOTES, SND-STATE-2 PASS; board cards snd-veh-1 and snd-state-1 need the new demos (Lead). Then: Coder 2 066c5b099 (joined snow, shadow picture 1024) PASS WITH NOTES (watch-beam-1); SYS-COAL-1 SEND BACK (7 min log = 7x hotter, forest fires 34x faster); SYS-CLIMB-1 SEND BACK (over 500 no stamina comes back). DECISIONS.md now holds that no-stamina-back rule.
- Waiting for a re-delivery: VEH-1 (SEND BACK, Coder 4), WATCH-GAZE (Coder 3) and ONE-1 (Coder 5), ENV-1 (raider coder), all PASS WITH NOTES. VEH-1: part of the proof is in and holds; vehicle gate, climb gate, crash walk and report still missing.
- In the shared folder: `git fetch`, then `git merge --ff-only`, then commit by path. Never autostash: it took Systems' unsaved edits on 24 Dec.
- Resume line: "Read reports/qa/DECISIONS.md and memory checker-session, continue as Checker."
