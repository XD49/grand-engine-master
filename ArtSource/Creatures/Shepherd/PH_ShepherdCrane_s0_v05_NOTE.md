# PH_ShepherdCrane_s0_v05_mecha and _v05_knight: note

**Two trial models, not a delivery.** The director picks one (or neither) first. Do not put them in the game yet.

Both are v04 with new ARMOUR only: the same body, object names, tree, pivots, materials and the same clip frame table and impact frames as `PH_ShepherdCrane_s0_v04_NOTE.md` (half-speed motion). Nothing in the Coder's frame numbers changes.

| | v04 | v05_mecha (A) | v05_knight (B, a trial) |
|---|---|---|---|
| Triangles | 6,368 | 7,780 | 8,394 |
| Armour triangles (7 plates) | 824 | 2,236 | 2,850 |
| Armour | one slab a plate, detail painted | 6 to 13 stepped blocks a plate on a dark back layer, chamfers, real gaps, vent ribs, cups, hinge blocks, a cowl with a crest fin | keeled breastplate and backplate, fauld lames, flutes, rolled edges, rivets, layered pauldron, a three-lame tasset, a helm |
| Armour atlas | `T_Crane_Armour.png` | `textures/T_Crane_Armour_5A_F<K,R,P,S,T>.png` | `textures/T_Crane_Armour_5K_F<K,R,P,S,T>.png` |

- The atlas layout is NOT v03's: each style has its own 512 px atlas (128 px a metre). A v03 or v04 armour texture does not fit a v05 model.
- The files are saved with paint K (knight steel) and the drive tile `T_Crane_Yellow_FK.png`. F letters: K knight steel, R reliquary gold, P poured gold, S shroud, T tempered.
- The wall of every armour block uses the frame steel material (`M_Crane_Frame`), so a plate now has two materials.
- The plates stand further out than v03's: up to 0.28 m on the chest, 0.20 m on the hip guard. The right flank door and the shoulder guard were kept flat because the arm drive and the arm pass just outside them.
- The rags hang 0.08 m further forward, in front of the thicker breastplate.
- **Known fault, mecha:** the forearm passes through `Plate_6_ShoulderGuard` on 47 frames of the clips (v04 and the knight: 6). Not cured yet.
- A raised foot meets the rags sooner: shin fold 38 degrees (was 46); foot tilt on a 1 m step 52 and 14 degrees (were 60 and 26). All other ranges as v04 (`reports/art/enemy-concept-1/work/range13_*.json`).
- FBX read back: 32 objects; every object on the checked frames is where v04 has it.
- No eighth plate was built for v05 (the switch `EIGHT=1` still works).

Made by `reports/art/enemy-concept-1/tools/crane_rig5.py` (env `STYLE=A` or `K`) from the plate data in `tools/armour5.py`; paint by `tools/tex13.py`. Own work, no AI, no downloaded model. General styles only: no existing design, emblem or marking set was copied.
