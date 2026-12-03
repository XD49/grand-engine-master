# Art - M1 building grey boxes, stage 0 (the 5 that were missing)

Office Art 3D, 2026-12-04 (road map M1, Art 3D NOW). **The M1 set is 10 kinds** (the director cut the Smelter, home brief 11 C9): Drill, Big drill, Belt, Inserter, Splitter, Chest, Forge, Assembler, Lab and Wall (v3). All 10 have a stage 0. Drill, Big drill, Belt and Inserter came from #14/#17, Wall v3 is in `reports/Art - Wall v3 grey box s0.md`, and the other five are below. The Smelter asset (#14) is kept as it is but is **not in M1**.
Same method as `reports/Art - Building grey boxes s0.md`. Nothing is in the game's `Assets/` yet. Not GM-reviewed (director order 12-04: results go to the Office Lead).

## Files
| Asset | Folder `ArtSource/Buildings/…` | Verts / tris | Sized to today's code |
|---|---|---|---|
| **PH_Forge** | `Forge/PH_Forge_s0_v01.{blend,fbx}` | 116 / 180 | `Forge.Make` → `Machine.Body` 0.94 × 1.3; charge orbs at 1.45 m |
| **PH_Assembler** | `Assembler/PH_Assembler_s0_v01.{blend,fbx}` | 100 / 156 | `Assembler.Make` → body 0.94 × 0.9; Recipe flag 0.4 × 0.12 on top |
| **PH_Lab** | `Lab/PH_Lab_s0_v01.{blend,fbx}` | 116 / 188 | `Lab.Make` → body 0.94 × 0.7 + dome |
| **PH_Splitter** | `Splitter/PH_Splitter_s0_v01.{blend,fbx}` | 96 / 148 | `Splitter.Make`: 2 tiles, track 1.9 × 0.12 × 1, body 1.9 × 0.5 × 0.35 |
| **PH_Chest** | `Chest/PH_Chest_s0_v01.{blend,fbx}` | 56 / 84 | `Chest.Make`: box 0.86 × 0.6, band at 0.45 m |

Each folder has `renders/` (hero with today's size as a white wire and the Driver for scale; x-ray front and side with pivots and sockets) and a `log.md`.
`ArtSource/Buildings/renders/M1_Buildings_s0_v01_factory.png`: all of them at the game's factory zoom (iso, build mode).

**Third-person eye-height views (brief 10 rule 7):** `ArtSource/Buildings/<Kind>/renders/<Kind>_s0_<ver>_eye.png` for all 10 M1 kinds, next to each one's iso `hero` render. Camera at 1.7 m, Driver beside for scale. Made by `tools/blender/make_m1_eye_views_s0.py`, which appends the existing .blend files (nothing rebuilt or re-exported).
- From eye height, the **Inserter (0.36 m) and Belt (0.16 m) read as small floor clutter**. That's fine in iso, but in third person they will be hard to spot among items. Stage 1 could lift the inserter's arm or add its lamp up high (a design call, so I'm flagging it, not changing it).
- Drill, Big drill, Forge and Wall read well against the Driver. The Chest and Lab are about knee to hip height, which is right for something you reach into.
Generator: `tools/blender/make_m1_buildings_s0.py` (reuses the #14/#17 helpers; never overwrites).

## How it plugs in (for the Coder)
Axes and origin as #14: the front (code local +Z) is +Z in Unity, tick **Bake Axis Conversion**. The origin is the code root: the tile centre on the ground; for the **Splitter** the middle of its two tiles (as `Splitter.Make` sets it), the left lane over the origin tile.

| Part | Pivot | Code hook |
|---|---|---|
| Forge/Assembler/Lab `Body` → `Window` | back face, h/2 | `Glow()` drives `M_PH_FurnaceGlow` (as today) |
| Forge/Assembler `Out` + `Socket_Out` | front, low | output side |
| `Lamp` (all machines) | top corner | working lamp `M_PH_StatusLamp` |
| Forge `ChargeRack` → `Socket_Charge1..3` | (-0.25 / 0 / 0.25, 1.45) | today's charge spheres (`Show()`) |
| Forge `Anvil`, `Intake_L/R`, `Hood`, `Stack` | own bases | static; shape tells it from the smelter |
| Assembler `Recipe` | top, 0.9 m | `Refresh()` sets its colour (`M_PH_CodeFlag`) |
| Assembler `Arm_L/R` | arm base | can swing about Y while working |
| Assembler `Socket_Work` | 1.08 m | where a part being made could show |
| Lab `Dome`, `Ring` | top, 0.7 m | today's `dome` transform (it can bob/spin) |
| Lab `PackSlot1..4`, `Socket_Packs` | the four sides | packs come in from any side; no Out (labs output nothing) |
| Splitter `Surface_L/R` + `Chevron_L/R` | lane centres x ∓0.5 | belt surfaces (stage 1 scrolls UVs) |
| Splitter `Filter` | over the left lane | `Refresh()` sets its colour; today at (-0.5, 0.5, 0) |
| Splitter `Socket_InL/InR`, `Socket_OutL/OutR` | back / front of each lane, 0.28 m | item line in and out |
| Chest `Lid` | back top edge (hinge) | can open later |
| Chest `Socket_Contents` | 0.62 m | top-up pile or count tag |

New materials (by job, draft colours): `M_PH_CodeFlag` (recipe/filter tag, code sets the colour), `M_PH_LabDome` (pale glass, not field blue), `M_PH_Crate` (chest body, low colour so ore carries the colour), `M_PH_Anvil`. The rest reuse #14/#17 materials.

## Found in code (Coder's call)
- **Lab dome is hidden today:** `Lab.Make` puts the dome's centre at 0.45 m with a 0.45 m height, so it sits inside the 0.7 m body. The stage 0 puts the dome on top (0.7–1.02 m).
- Machine glow windows face backwards (same note as #14).

## Stage 0 numbers
Flat shading and flat colours, no UVs, 6–8-sided cylinders. Density √(v/area) 2.7–3.7: above the 1.5 guide because of the small parts, as allowed. All are far under budget and become LOD2 later.

## Open
- The Forge uses the brick body colour the cut Smelter also had. With the Smelter out of M1 there is no clash in M1.

**World rules check:** rule 7 (eye-height views added), rule 2 (the Forge charge, Chest contents and Assembler work sockets must show counts, never real items), rule 1/3 (lamps, glows and chevrons are view-only; an 'asleep' look comes at stage 1).
