# Head lamp handover (HEADLAMP-1, 2 Jan 2027)

Director: "model new head lamp. So it sit a bit higher and not overlap with the goggles".

Files sit on disk only (git holds no fbx/png): `D:/Game Dev/art-out/body-own-1/lamp1/handover/`

| File | What |
|---|---|
| `PL_HeadLamp_01.fbx` | the lamp, skinned 100 % to `mixamorig:Head` on the same armature as the suit, rest pose, 408 tris / 266 verts, metres, -Z forward, Y up |
| `tex/` | 128 px set: `PL_HeadLamp_01_A` (albedo, sRGB), `_N` (tangent normal), `_R` (roughness), `_M` (metal), `_T` (tint mask: the webbing only). Nearest filtering. |
| `HEADLAMP_facts.json` | ids, counts, beam origin and direction in Head-bone space, gap to the goggles |

- gear_id `HEAD.LAMP.BAND_01`, per player, a separate swappable part. Worn over `PL_Balaclava_01` + `PL_Goggles_01` (M).
- Two materials. `PL_HeadLamp_01` covers the webbing, the painted housing and the battery. `PL_HeadLamp_01_Lens` is the lens only: drive emission / the light here.
- It has its own webbing band above the goggle strap. The band sits at 1.741-1.763 m at the front; the goggle band tops out at 1.729. A crown strap runs over the top, and a curved battery pack sits on the back of the band (the cable runs inside the strap).
- The housing sits on a curved plate on the forehead, tilted 6 degrees down, and clears the goggles by 13 mm. Beam origin (Head-bone space): (0.0004, 0.1873, 0.1497); direction (0, -0.1045, 0.9945). World at rest: (0.0004, -0.174, 1.7575).
- The lamp is fitted to the knit at rest. It is rigid on the Head bone, like the goggles.
- The Coder's stand-in rows (`body.lamp_up_m`, `lamp_ahead_m`, `lamp_tilt_deg`) are not needed with this part.

Scripts: `tools/art/headlamp_1/` (make_headlamp1.py, render_headlamp1.py, sheet_headlamp1.py, export_headlamp1.py). Sheet: `lamp1/HEADLAMP1_phone.jpg`.

**Status:** HELD until the Lead releases it.
