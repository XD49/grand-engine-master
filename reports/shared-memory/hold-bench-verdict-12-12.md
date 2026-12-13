---
name: hold-bench-verdict-12-12
description: "Director's verdict on the carry bench (Sat 12 Dec): rules hold for small wood, physics hold for big dragged logs, camera motion sickness, wheel rotate, stick as poker, co-op carry question"
metadata:
  node_type: memory
  type: feedback
  originSessionId: 2da17efd-1013-4c13-8481-c8bcf09d0b83
  modified: 2026-12-12T05:02:54.532Z
---

Director played Survival_Hold on the laptop, Sat 12 Dec 2026 (trunk edd6e2f0). His verdict:

- **Small things (the cut log and smaller): mover B** (slide hold by rules, rest (b) physics until asleep then a rule pose). He likes that he can control placing.
- **Big things held by one end with the weight hanging down (the big log/trunk): mover A, physics.** "The feeling of the weight is so much more realistic."
- **Camera:** likes the zoom toward the ground, but the pitch window where it starts is too small; he gets motion sick / nauseous just looking up and down. Wants less zoom and a smoother transition. He LIKES the sideways movement of the camera and said keep it (the Lead had guessed it caused the sickness; wrong).
- **Placing small wood:** add mouse-wheel rotation; snap window smaller (it always snaps to 90 now).
- **Optional idea:** a held stick points its end at the crosshair so it can push things around in the fire, as an organising tool.
- **Asked:** can the physics hold work in multiplayer, a second player lifting the other end, looking like two people carrying a log? Lead answered: yes in principle (host simulates the log, two grips), the hard part is lag for the non-host; keep physics hold only for the few big pieces.

**Why:** realism of weight matters to him for heavy things; control and tidiness for small things; motion sickness is a hard fault.
**How to apply:** hybrid hold by weight, no Tab for the player. Any camera that moves with pitch must be slow and wide-ranged (the sideways slide stays); check clips for sickness before showing him. Hide bench debug lines (he asked what "shrink resting" was). Related: [[coop-plan]], [[wood-stack-and-cutting-proposal]], [[fire-snow-decisions-12-12]].

**Second play, same day (hold-feel 2846c34a):**
- Stick poke: must be physics; pulled toward where it wants to be, pushed back when blocked; nothing flung.
- Pile dug under stayed floating: approved rule = support changes -> pieces wake, fall, settle, freeze; wood never breaks.
- Set-down: placing only flat felt unnatural; he wants F to be a very gentle physics drop from the ghost position ("softly toss"), may lean diagonally on a big piece or roll off, and the simulation stops where it comes to rest (no snap to a rule pose).
- His pattern (Lead's reading): rules for carrying, physics for everything that touches the world.
- One key (approved 12-12): F is the only let-go key; gentle physics drop when the crosshair point is within reach, a toss sized to land on it when farther; G retired. His idea was look-up = throw, look-down = drop; Lead proposed distance instead and he said yes.
- Camera verdict on the new bench camera (12-12): sickness is GONE; he wants it to zoom a bit more toward the ground. Coder 4 asked for about two thirds of the old travel, same calm range and damping.

**Sun 13 Dec 2026 ~01:30 real, CARRY BENCH ACCEPTED (fire-stepcap 669c3021, HOLD-FEEL 10):** after five rejected rounds of servo / lock / nudge maths, the director's verdict on the first-pass pointing: "picking up from below and pointing mode work, and it stays in my hand. The rest looks okay now." Recipe that worked: held stick kinematic with no physics and no conditions, turns to the crosshair; take and right-click release = 1.5 s pass-through; hit wood speed-capped by weight clamp(6/kg, 0.3, 3). One bug open: pass-through survives a quick set-down (collision must be back the moment the piece leaves the hand). Lesson: the simplest version was the right one; stop adding maths when feel feedback goes the wrong way twice.

**Sun 13 Dec 2026 ~01:50 real, PICKUP PRESENTATION AGREED ("agree all"):** he likes the pickup mechanic and does not want it changed; the 1.4 m reach stays. When the mannequin goes into the carry bench: lean and arm reach by IK with one foot sliding forward, player position does not move; the piece travels the last part to the hand in about 0.2 s; the lean scales with distance. Never walk the character to the piece. Later idea, also agreed: a pickaroon (logger's hook on a handle) as an earned longer-reach tool. Not briefed to a coder yet; brief with the one-night scene's single rig.

**13 Dec night, director (for the Night1 combined build):** "the camera move was approved already, use that one. It was the bench holding camera." So the hold BENCH's final camera behaviour comes into Night1 with the hold; the Lead's "keep night1's camera because of motion sickness" was wrong and withdrawn. Also: the "small log I can't cut" = the thin trunk of the thin dead tree near the start (the snags), after felling. Armful (kindling + sticks, many at once) approved as part of the hold.
