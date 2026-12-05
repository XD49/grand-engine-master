---
name: check-locks-before-presenting
description: "Before any mockup or card goes to the director, check it against reports/Studio - Locked.md; the revving camera is the locked REV section view, not a look at the lever box"
metadata:
  type: feedback
---

On 2026-12-06 the director got angry ("how many times do I have to tell you to check what is the revving camera angle"): the Lead put UI mockups on the Approval Board whose "at the lever" frames used an invented camera looking down at the lever box, and even a card for "rev gauge drawn on the lever box".

The locked facts (reports/Studio - Locked.md, 2026-12-02; code RevGauge.cs, IsoCamera.RelicCamera):
- Revving ALWAYS moves the camera to the REV section view (R1 v2): square to the engine's section cut (x-ray), 12 mm, pitch +5 deg, lens shift 0.08, the Master in frame at the far right edge.
- The lever box dial cannot be seen in that view. The rev gauge is a big on-screen HUD gauge near the player. The lever box needle is HEAT. Picture-in-picture of the 3D dial was turned down.

**Why:** the director has locked these and repeated them; a department drew from imagination and the Lead passed it on unchecked. He also wrote the correction on a board card minutes before, and the Lead had not read the board yet.

**How to apply:** before presenting any department picture, (1) grep Studio - Locked.md for the screen/camera/feature it shows and compare; (2) require real game captures as the base of UI mockups, never a drawn camera; (3) have the department write "checked against locks: ..." in its report; (4) read the board for new notes BEFORE seeding a new card. Related: [[cards-need-visuals]], [[engine-camera-cutaway]], [[approval-board]].
