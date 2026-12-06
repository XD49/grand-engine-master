---
name: ui-parked-12-06
description: UI Designer state at the 6 Dec 14:30 park; revving screen v02 card waits on the director; lean HUD approved
metadata:
  node_type: memory
  type: project
  originSessionId: 7f8600bd-7ed3-4c8a-9229-9e61b2b6fea9
  modified: 2026-12-06T07:04:16.435Z
---

UI Designer state at the 6 Dec 2026 14:30 park. All uncommitted (Lead commits), in reports/explore/ui/:
- Normal HUD after v01: approved by the director 12-06 (lead-hud-less-info). Ring colours added to the spec: normal yellow, bonus red, cold ice.
- Windows after v01; Raid captures needed v01.
- Revving screen v02 (the director's REVISE of lead-rev-gauge-place): rev quarter gauge bottom right, heat quarter bottom left; bottom band B1-B4, reaction X1-X3, perfect-shift reward P1-P3. Card JSON "UI - Revving screen v02 - card.json"; UI pick B1+X1+P1. Script: tools/ui-mockups/rev_screen_v02.py.

**Why:** the director wants the revving screen to feel like being the engine master: the screen is the dial, it may cover the Master, never the engine.
**How to apply:** on resume, wait for the Lead to relay the director's pick, then build the chosen revving screen frames (and the bonus-phase look) on real captures. See [[lead-judges-ui-information]], [[check-locks-before-presenting]].
