---
name: camera-clipping-research
description: 12-19 director dislikes the 3rd person camera clipping; Lead's findings in our FollowCamera + proposed fixes (awaiting his yes)
metadata:
  type: project
---

Director, 19 Dec 2026 (night of 12-18): "I don't like that camera keep clipping. Can you research on the way we could improve?"

Read of Core/FollowCamera.cs (125 lines, own code; Cinemachine 3.1.8 is installed but unused): one sphere cast head->pivot, one pivot->back; pulls in INSTANTLY and returns INSTANTLY (pop); every collider counts unless a scene names SeeThrough (thin trunks, sticks pop the view); min distance 0.2 m (inside the body, nothing fades the character); snow top is opt-in; nothing protects the near plane corners.

Lead's proposal (not ordered): 1 fade the character when the camera is closer than ~0.8 m; 2 pull in fast, ease back out slowly; 3 thin things (trunks under ~25 cm, loose wood, carried pieces) never move the camera, they fade/dither when between camera and player; 4 near-plane corner check + smaller near clip; 5 "whiskers" side rays to swing round big obstacles before they block; 6 snow top always on. Keep our own camera (calm boom, aim ray) over swapping to Cinemachine. Order 1-4 first as one job in the hold/camera bench (lab -> gym -> game).

**Why:** clipping breaks the mood he is rebuilding from Night1. **How to apply:** wait for his yes and for which clipping he sees most; see [[camera-reference-squad-shooter]], [[lab-gym-game-workflow]].

**DECIDED 19 Dec:** "Don't fade the character. But do the rest." Ordered to Coder 2 as CAM-CLIP (loop-g): fast in / slow out, thin things do not block and fade instead, lens corners, side feelers, snow top always on; the camera must never enter the body (min distance, rise + shoulder shift in tight spots). The character is never faded.
