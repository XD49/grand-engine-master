# HEADLAMP-2 handover (HELD until the Lead releases it)

Two sizes, same layout as lamp1/handover and the same gear id `HEAD.LAMP.BAND_01`:
- `D:/Game Dev/art-out/body-own-1/lamp2/handover_L1.5/`: lens 39.8 mm, housing 51 mm.
- `D:/Game Dev/art-out/body-own-1/lamp2/handover_L2/`: lens 53 mm, housing 68 mm.

Each folder holds `PL_HeadLamp_01.fbx` (506 tris / 330 verts, skinned to mixamorig:Head), `tex/` (128 px A/M/N/R/T) and `HEADLAMP_facts.json` (beam origin and direction in head-bone space).
- Sheet: `lamp2/HEADLAMP2_phone.jpg`.

What changed
- One joined band: 22 mm dark webbing sits directly on the goggle strap's top edge, tucked 1.5 mm behind it, all the way round. It starts from the goggle face at the front and slopes onto the knit higher up, so goggle and lamp read as one black band.
- The housing grows out of the band above the goggle bridge. Its lower rim stays above the goggle frame and clear of the lenses.
- The crown strap is kept, because it holds the bigger housing. The battery is kept on the back of the band, inside its height.

Weak points
- From directly behind, the lamp cannot be seen at any size: the head hides it. Only the beam at night gives it away.
- By day, the lit lens does not stand out at game distance.
- From beside (115 degrees), the 2x housing reads; 1.5x is marginal.
- The housing texture looks speckled at 2x: it is the v1 128 px map stretched over a bigger part.

## v03 (2 Jan, director's correction: "not directly on. Directly above. So its edge overlap a bit")
- The lamp band now sits directly ABOVE the goggle band. Its lower edge laps 6 mm over the goggle's top edge, on the outside and 0.8 mm proud, so the overlap shows as a lip. Set the overlap with env `OVL` (mm).
- The housing is unchanged and its lower rim stays above the lenses. Crown strap, battery, counts and gear id are unchanged.
- Handovers: `lamp2/handover_v03_L1.5/` and `lamp2/handover_v03_L2/`. Sheet: `lamp2/HEADLAMP2_v03_phone.jpg`. The v02 folders stay on disk for comparison.
- The weak points above still stand: the lamp is hidden from directly behind, and the lit lens doesn't show by day at game distance.

## 2x approved; clean housing map (2 Jan)
- The director approved v03 at 2x with the 6 mm overlap. The 1.5x folders stay on disk, unused.
- `handover_v03_L2/tex/` now holds fresh 128 px maps. The housing, plate and lens rime are repainted from smooth noise, so there is no per-texel speckle (at 2x a texel covers about 3 mm, and white noise read as salt and pepper).
- The look is the same: olive drab, chips, cooling ribs, the lip worn to steel, rime on top.
- The FBX, UVs, tris and gear id are unchanged.
- The old maps are kept in `lamp2/tex_v03_L2_speckled_backup/`. Before/after: `lamp2/HEADLAMP2_v03_L2_housing_before_after.jpg`.
- Build: `HOUS_CLEAN=1 LENS=2 blender -b lamp1/HeadLamp_v01.blend -P make_headlamp2.py -- <lamp2>` writes `tex_v04_L2` and `HeadLamp_v04_L2.blend` (v03 geometry + the clean map).

## v05: modelled mount, 2x only (2 Jan, director: "some kind of detail hard surface that shows the lamp attached to the strap")
- Handover: `lamp2/handover_v05_L2/` (same layout and gear id). 622 tris / 411 verts, +116 over v03. Sheet: `lamp2/HEADLAMP2_v05_mount_phone.jpg`.
- Base plate: covers the band front at full height, 1.8 mm proud of it, with a bottom rim onto the goggle lip.
- Slot bars: one each side, with a 4.8 mm slot between bar and plate, so the webbing shows running through the mount.
- Yoke arm: one from the plate out to each housing lug, with a steel hex pivot bolt through it, so the lamp could tilt.
- Crown strap: tucks under the plate top, held by 2 steel rivets.
- Plate height: the plate now stops just above the housing centre. In v02-v04 it reached the housing top, which at 2x is above the brow, so its top ran up the crown as a floating strip; that is fixed. With the pivots holding the lamp, a small gap behind the upper housing is correct.
- Maps: the clean style, plus a bare-steel patch (atlas 66-94 x 76-104) for the bolts and rivets, and fewer chips on the plate. Build with `MOUNT=1 LENS=2`; it writes `tex_v05_L2` and `HeadLamp_v05_L2.blend`.
- `export_headlamp2.py` now copies the versioned map folder (`tex{tag}_L{size}`) when it exists.

## v06: mount size options (2 Jan, director: "keep the mount but make it smaller")
- There are two options beside v05, both 622 tris (the same parts, only smaller). Handovers: `lamp2/handover_v06a_L2/` (mount x0.75) and `lamp2/handover_v06b_L2/` (mount x0.6). Sheet: `lamp2/HEADLAMP2_v06_mount_size_phone.jpg`.
- What scales: the plate width, the plate height above the band, the standoff, the slot bars, the yoke arms and the housing lugs.
- What stays full size: the bolt heads and rivets. The lamp stays 2x, the band stays above the goggle band with the 6 mm overlap, and the strap stays under the plate.
- Build: `MOUNT=1 MOUNT_SCALE=.75 VER=v06a LENS=2`, or `.6` with `v06b`. With MOUNT_SCALE=1 it rebuilds v05 exactly.
