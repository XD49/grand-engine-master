# Landmarks v1 (Level Designer, 2026-12-03): near set + world layer, judged from eye height

All numbers are **PROPOSED**. Test world: 4 km across (2 km radius), with the engine at the centre. v0 (the near set) is still on hold and is part of this.

Pictures:
- `reports/board/img/Level Designer - Landmarks v1 rings top-down.png`: one top-down panel per ring (`tools/level/ld_landmarks_v1.py`)
- `reports/board/img/Level Designer - Landmarks v1 sight lines.png`: 8 third-person shots (`tools/level/ld_landmarks_v1_sheet.py`)
- Grey box: `ArtSource/Environment/Landmarks/LD_Landmarks_s0_v1.blend`, renders in `ArtSource/Environment/Landmarks/renders/` (`tools/blender/make_ld_landmarks_v1.py`, Workbench, faked height smoke)

## Rings (PROPOSED)
These follow the GM rare-ore ring idea. From Valheim I took distance bands with noisy edges: the edges wobble about ±60 m (about one 64 m zone), so a ring never reads as a perfect circle.

| Ring | Distance | What it is | Smoke (sight range) |
|---|---|---|---|
| Home | 0–150 m | The locked court (Gasket row 73, map ±120). No wobble. | light (~1.5 km) |
| Outskirts | 150–600 m | Thin seams, first walks out. On foot. | ~900 m |
| Wilds | 600–1400 m | Rare-ore seams, outposts (warm halts). | ~500 m |
| Deep | 1400–2000 m | The best ore. Thick Cold Smoke. Train only. The world edge is a Cold Smoke wall. | ~260 m |

## Landmarks: one set per face wedge (S/E/N/W, in the face's colour)
| | What | Where | Job |
|---|---|---|---|
| Near A | Port masts, ~12 m, face-colour top | Row 73, a ±14.5 | Which face am I on, where is the way in |
| Near B | Corner ruins, ~6 m | 4 wall gaps | Which quarter am I in |
| Near C | **Home beacon**: engine plume/column **150 m tall, ~12 m wide, slight glow** | Engine centre | Which way is home, from anywhere |
| Outskirts | **Pylon** 25 m, face-colour lamp | 400 m out, 20 m beside the face's road | First "I'm out on the S/E/N/W side" read |
| Wilds | **Fallen Engine** wreck ~35 m | 1 km out, **150 m off the road** | Outpost site; the halfway mark |
| Deep | **Stack** 90 m, face-colour band | 1.7 km out, 150 m off the road (other side) | The goal you see from the Wilds, poking through the smoke |

Four pilgrim roads (one per face, in that face's colour) run from the ports to the edge.

## What the sight-line shots showed
1. **The beacon needs ~150 m height and some glow.** At 130 m × 8 m it faded out by 2 km. At 150 × 12 m with glow, it reads from every ring edge, though only as a thin sliver from the Deep edge. That's fine: in the Deep, the road and the Stack carry you home. **VFX/Art:** whatever the plume becomes, it needs that height and that brightness through the smoke.
2. **Big landmarks must sit ≥150 m off the roads.** When the Fallen Engine sat on the road line, it hid the beacon from the Wilds edge. Rule: the road always keeps its view home.
3. **Pylons and Stacks read by silhouette plus a coloured lamp, not by their mass.** In thick smoke, colour is the last thing to go, so the face colour goes on lamps and bands up high.
4. Home masts and ruins read well from the court. The wall hides the masts from beyond ~300 m, which is when the beacon takes over.

## Co-op (2–4 players): telling each other where you are
- **The callout grammar is face + ring + landmark:** "east Wilds, at the Fallen Engine." Every place in the world can be named that way, because each wedge has its colour and each ring has its own landmark type.
- Roads and lamps in the face colour, so "follow the copper road" works by voice.
- One landmark type per ring, so "at the Pylon" also tells the others how far out you are.
- Later (UI/Coder): player lanterns in each player's colour that show above the smoke, plus a ping on the landmark you look at. The beacon is always the shared "home" reference.

## Open / for the director
- Are the ring distances OK? Are three landmark types (Pylon / Fallen Engine / Stack) OK, one per wedge per ring?
- A 150 m beacon is tall. Is it OK for the look, or should it grow as the engine wakes (short at the start)?
- Not tested: terrain and hills (the ground is flat), and real fog in Unity. These need a re-check once the world generator exists.
