---
name: player-character-first-draft
description: "12-09 director wants a real first-draft player character with animation: made with Tripo, masked/faceless; Lead builds it; also wants a long coder queue"
metadata:
  type: project
---

Director, Wed 9 Dec 2026: asked if the player character can be a real first draft with animation; then: **use Tripo 3D, and yes, masked**. Player is a human in a suit, so normal skinning and ready-made clips are fine here (the rigid-parts rule is for iron enemies only, see [[art-method-rigid-machines]]).

Lead's route: `tripo generate text-to-image` (seedream_v5, 5 credits) -> `image-to-model` (tripo-v3.1, smart_low_poly, quad) -> `tripo anim rig` (biped) -> `tripo anim retarget --animation preset:walk ...`. Concepts A/B/C in `ArtSource/Creatures/Master/v02_concept/` (sheet `master_v02_sheet.jpg`); Lead call = A (steel mask with amber slit, heater unit on the back: reads from behind in third person). The director has not judged the look yet. Model work in `ArtSource/Creatures/Master/tripo_v02/`. Unity bench = job CHAR-1 for Coder 2. The old 12-06 Master (`tripo_v01`, hood + lantern) is from the dropped vintage direction.

Same message: he believes the coders will be free soon and wants **a lot of work queued**: `reports/Lead - Work queue 9-11 Dec.md` (freeze Thu 10 Dec 20:00 for the Friday play). See [[make-it-hard]].

**State 12-09 (later):** look A built: `tripo_v02/tripo-out/master2-48a46352/model.fbx` (45 credits); rigged with `tripo anim rig --spec unity` (25) and five clips via `tripo anim retarget` (50): `tripo_v02/anim/.../model.fbx`, 8,346 tris, 67 bones with Unity humanoid names. Idle/walk/run usable; preset `shoot` is a kneeling shot and `hurt` a fall to sitting (wrong kind). Check script `tools/art/master_anim_check.py`, sheet `tripo_v02/check/master_v02_anim_sheet.jpg`. CHAR-1 brief written (`reports/Lead - CHAR-1 brief (player character bench).md`). Tripo balance about 1,095 after this.
