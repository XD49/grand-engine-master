# Mannequin_v03 (MANNEQUIN-3, 20 Dec 2026, Art) - the Mixamo upload body
- Upload `Mannequin_v03.fbx` to Mixamo (OBJ + .blend beside it). One closed mesh, 870 tris, 1.80 m, T-pose, facing -Y in Blender (+Z in Unity), flat grey, no rig. Base mesh: CGTrader, hikkigami890 (see ../source_cgtrader/SOURCE.md); built from v01/Mannequin_v02.blend by `tools/art/mannequin_v03/build_mannequin_v03.py`.
- Changes from v02:
  - Hands rebuilt as mittens that can make a fist: 8-sided palm (9.4 cm wide, 4.4 cm thick), finger block with knuckle / middle / tip loops (4.5 + 2.8 + 2.2 cm segments), thumb in 3 segments set apart from the palm (forward, out, a little down). No separate fingers.
  - Shoulder: loop at mid upper arm + a vertical loop down the chest and back near each armpit.
  - Hip: loop round the top of each thigh (z 0.83 m).
- Zone marks: 15 material slots `Zone_<name>` (+ same-named vertex groups in the .blend), same cut lines as v02. If Mixamo merges the slots, re-mark with the same rules (`zone()` in the build script).
- Stills in `review/`: front, side, back, three_quarter, zones_front, zones_34, hand_open_top/front/34, shoulder_hip_34, hand_fist_front/34/below (curl test, not in the file: finger block bent 70/90/50 deg round a 4 cm grip, thumb turned 30 deg).

## Rules for whoever makes clothes and armour
- Bind every garment to the Mixamo armature this body gets. Never rename, add, remove or re-proportion bones.
- A garment hides the zones it covers and must reach 1-2 cm past each cut it ends at. Shoulder cut = arm-to-torso seam (not a sleeve line). Hips is a narrow band: trousers cover Hips + both UpperLegs.
- Bare feet stay the size they are (director, 20 Dec). Boots are a garment: they replace the Foot zone (hide Foot_L/R) and must be clearly bigger than the bare foot, about 30 cm long and chunky, reaching 1-2 cm above the ankle cut.
