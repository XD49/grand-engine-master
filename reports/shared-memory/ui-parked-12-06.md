---
name: ui-parked-12-06
description: UI Designer state at the 6 Dec 14:30 park; revving screen v02 card waits on the director; lean HUD approved
metadata:
  node_type: memory
  type: project
  originSessionId: 7f8600bd-7ed3-4c8a-9229-9e61b2b6fea9
  modified: 2026-12-06T11:04:28.836Z
---

UI Designer state at the 6 Dec 2026 14:30 park. All uncommitted (Lead commits), in reports/explore/ui/:
- Normal HUD after v01: approved by the director 12-06 (lead-hud-less-info). Ring colours added to the spec: normal yellow, bonus red, cold ice.
- Windows after v01; Raid captures needed v01.
- Revving screen v02 (the director's REVISE of lead-rev-gauge-place): rev quarter gauge bottom right, heat quarter bottom left; bottom band B1-B4, reaction X1-X3, perfect-shift reward P1-P3. Card JSON "UI - Revving screen v02 - card.json"; UI pick B1+X1+P1. Script: tools/ui-mockups/rev_screen_v02.py.

Update 12-06 ~16:00: v02 gauges/X1/P1 approved; v03 scope style approved (Map scope v01 approved as start); v04 done (one 124 px band, 3 scopes: wave+dots | map radar | T1 rev trace or T2 shift timing; camera pitch down ~8 deg = picture up 140 px). Card ui-rev-screen-v04 waits on the director's T1/T2. Script tools/ui-mockups/rev_screen_v04.py. Next after that: raid frames once Coder 1 captures R1-R12. Later 12-06: the director approved v04 + T1 (locked ui-rev-screen-v04). Build sheet v01 for Coder 1 done (reports/explore/ui/UI - Revving screen build sheet v01.md; textures in ArtSource/UI/RevScreen). v04 is in the game (main ec09fabe). Then Lean HUD build sheet v01 (M1-10) done: UI - Lean HUD build sheet v01.md, textures ArtSource/UI/HUD, script hud_build_v01.py; adds cold drain arc + full-freeze (frozen ring + coal8/crank/ship steps + edge frost), new parts for the director to see. Lean HUD sheet committed (8f1a7e20). Then M1 lean windows build sheet v01 done (UI - Windows build sheet v01.md, windows_build_v01.py, ArtSource/UI/Windows): engine window + integrity, TAB craft Fight/Clip, research, going-dark lamp mark proposal (committed; Lead change: lamp shows only while dark, grey, bottom-left). Then Tutorial lines build sheet v01 done (title = flash slot, objective slot, hint pill; tutorial_lines_v01.py). HUD shots check v01 done (981ee715). 7 Dec: UI seat PARKED for the new Milestone 1 (lean team; Coder 1 carries the HUD); UI returns for the feel pass after the loop is fun. Hand-over: reports/session-log/UI Designer - handover.md.

**Why:** the director wants the revving screen to feel like being the engine master: the screen is the dial, it may cover the Master, never the engine.
**How to apply:** on resume, wait for the Lead to relay the director's pick, then build the chosen revving screen frames (and the bonus-phase look) on real captures. See [[lead-judges-ui-information]], [[check-locks-before-presenting]].
