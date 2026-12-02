# Grey box v08 FBX for the Coder (Level Designer, 2026-12-02)

v08 = v07c with the intake trays as **hoppers** (trays v06b, director yes 2026-12-02) and the 3 **bar mouths** (director lock, Systems' spec). v07c files are untouched.

**File:** `ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v08.fbx` (85 objects). Move it into `GrandEngine/Assets/_Game/Art/Layout/` yourself (team rule: ArtSource first).
Same frame as v07c: one south-face module, pivot = engine centre, Y up, south = -Z, east = +X, 1 unit = 1 m, root `EngineGB_S`. Turn it 90° per face with `LayoutModels.FaceRot(s)`, as before.

## What changed vs v07c
- `Basin_*`, `BasinDivider_*`, `BasinLip_*`, `BasinFuel_*`, `BasinOre_*` and `COL_Basin_*` are **gone**.
- New per side (`inL` = west, `inR` = east), per cell (`fuel` inner ±10.5..12.5, `ore` outer ±12.5..14.5, o 0..2):
  - `Hopper_<kind>_<side>`: rim (+0.10) → 45° slopes → 0.7 m throat at −0.45 → black shaft to −2.4.
  - `COL_Hopper_<kind>_<side>`: the slopes plus a floor at the throat (−0.45), so nothing falls down the shaft. It's concave, so use a static MeshCollider.
  - `HopperCollar_*` and `HopperTag_*` (a coloured band on the back rim) are visual only.
  - Empties `HopperMouth_<kind>_<side>` (rim centre, +0.10) and `HopperThroat_<kind>_<side>` (throat centre, −0.45). These are the start and end points for the drop-in particles: items enter at the mouth, slide or fall to the throat, and vanish there.
- Per side: `HopperRidge_<side>` (the fuel | ore split) and `HopperLip_<side>` (the lit lip on the 3 open sides; same as the old BasinLip).
- **Ground holes:** the same 4×2 footprints as v07c (x ±10.5..14.5, o 0..2). The shaft goes 2.4 m below the ground, so the terrain must not cover that hole.
- **Feeds and tray logic:** unchanged. The tiles, belts (front row 2), inserters (columns ±10/±15 and row 2) and fuel/ore split are as before. Only the drop visuals are new.

## Bar mouths (final v08; Systems' spec, top of `reports/Systems - Bar shoot-out landing options.md`)
- Empties (o −0.3, inside each opening): `BarMouth_Iron` (x −3, y 1.3), `BarMouth_Any` (x 0, y 1.5, on the Casting Wheel notch sill), `BarMouth_Copper` (x +3, y 1.3). `BarSpout` (x 0, o −1, y 7) is where the sparks-only fountain comes from.
- Side mouths (x ±3): `BarHole_Iron|Copper` (a black plate just proud of the face that reads as the 0.6 × 0.4 opening, sill 1.1), `BarFrame_*` (brass), and `BarLip_*` (brass, out to o +0.3, tipping down 0.1). All visual, no colliders (the bar drop is scripted).
- The Any mouth is the Casting Wheel notch in Art's outline; there's no extra part for it.
- **Removed:** `Gutter_L/R` and `GutterSpout_*`. They were the old bar route, and they sat right in the bar drop path under each mouth.
- The empties now exist, so you can drop the `bar_mouth_*` and `fountain_o/_y` knob fallbacks or keep them as backups.

## Volumes
- `ArtSource/Environment/EngineGreyBox/LD_EngineGB_Volumes_s0_v08.fbx`: the same volumes as v07c (the tray drop area `VOL_Mouth_tray*` is still −0.45..0.05).
- New volumes `VOL_BarDrop_<zone>_in/_out` (the opening, then the fall to the shelf). Clash check on all 4 faces: **0 clashes** (`reports/Level Designer - Engine grey box clash report.md`).
