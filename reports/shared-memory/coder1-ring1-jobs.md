---
name: coder1-ring1-jobs
description: "Coder 1 job queue in GE-c5 (9-11 Dec): HARD-1, SAVE-1, STORM-1 merged; CAM-SCROLL 614b4bb9; PLAY-0 pushed e781c938 (380/0/1); rules and gotchas"
metadata:
  node_type: memory
  type: project
  originSessionId: 88643092-8c3a-4dbf-9cb9-0a04ae3d8da6
  modified: 2026-12-08T21:42:47.953Z
---

Coder 1 is a side session of the Lead (local_02a763ff). It works in D:/Game Dev/GE-c5/GrandEngine on the Coder 1 queue in reports/Lead - Work queue 9-11 Dec.md.

**Rules:**
- Check that playMode is stopped before any recompile or test.
- Never touch main.
- One branch per job, cut from the ring 1 tip (origin/explore/frontier-ring1).
- After a push, message the Lead the tip, the suite counts, your context %, one still per visual change and a "could not check" line. Then go on without waiting for the merge.
- Don't edit Scripts/Explore, Scripts/MasterBody or Scripts/Feel (Coder 3's folders). Change knob values in csv instead.
- No deletes or force-pushes.
- Changes only add danger. Every number is a knob.
- Freeze: Thu 10 Dec 20:00.

**State on 2026-12-09:**
- HARD-1, SAVE-1 and STORM-1 are merged. Storms ship off.
- CAM-SCROLL is pushed on coder1/cam-scroll at 614b4bb9, with the tip 532af846 merged in. Suite 376 passed, 0 failed, 1 skipped.
  - It holds: the CAM-1/C camera (cam_framing_v2), SCROLL-1, master_run_v 4.5, the dusk sky shader, snow fade, ore glint, and the SAVE-1 version check.
- The FEEL-1 Play check is done. Its notes are in the hand-over reports/session-log/2026-12-09 Coder 1 - CAM-SCROLL.md.
- **Next:** RAID-4 (raiders target the burner, then mid-belt, then nearest; armour plates fall first), then HEAVY-1.

**Gotchas:**
- reports/ is a sparse checkout. Run `mkdir -p reports/session-log` first, then `git add --sparse`.
- Many files are CRLF. Use the scratchpad ed.py helper.
- After Play, touch or edit a script so the domain reloads (Play statics break the Turret and Replay tests).
- A SAVE-1 Play check writes a real save in LocalLow. Delete it afterwards.
- To drive Play: In.FakeMove for movement; InputSystem.QueueStateEvent(Mouse.current, MouseState{scroll/buttons}) for the wheel and right mouse (AgentScripts/Scroll1Inject.cs). Feel and MasterBody types are namespaced (GrandEngine.Feel.Feel, GrandEngine.MasterBody.MasterBody).
- The ring 1 tip moves often (Coder 3 merges). Fetch and merge it before the final suite.

**How to apply:** after a clear, read the latest Coder 1 hand-over, then cut RAID-4 from the ring 1 tip (or from coder1/cam-scroll if it is not merged yet). Related: [[ring-1-slice-approved]], [[check-play-before-recompile]], [[make-it-hard]].

**PLAY-0 (12-09 05:30):** handed in coder1/play-0 e781c938 (380/0/1). It fixed a stale Hud.ClosedByE across Play sessions and added the raider turn brake (ring1_enemy_turn_brake). The director page is reports/playtest/2026-12-09 Play 1 - what to try.md. Gotcha: Play starts without a domain reload, so statics need a SubsystemRegistration reset. The AgentScripts/Play0.cs driver is untracked and reusable for bot plays.
