# Art - Building grey boxes, stage 0 (work list #14)

Art Director, 2026-12-01. These are the first-side buildings players look at most. Same method as the enemies (#12, `reports/Art - Enemy grey boxes s0.md`). Nothing is in the game's `Assets/` yet.

## Files
| Asset | Folder `ArtSource/Buildings/…` | Verts / tris | Sized to today's code |
|---|---|---|---|
| **PH_Drill** (2×2) | `Drill/PH_Drill_s0_v01.{blend,fbx}` | 112 / 176 | `Drill.Place`, s = 2: frame 1.8 × 0.4, tower 0.9 → top 1.8 m, head Ø 0.6 |
| **PH_BigDrill** (3×3) | `BigDrill/PH_BigDrill_s0_v01.{blend,fbx}` | 112 / 176 | the same parts at s = 3 (today the code scales by size) |
| **PH_Wall** | `Wall/PH_Wall_s0_v01.{blend,fbx}` | 40 / 60 | `Wall.Make`: 1 × 1 tile, block 1.4 m + cap to 1.52 m |
| **PH_Smelter** | `Smelter/PH_Smelter_s0_v01.{blend,fbx}` | 76 / 120 | `Machine.Body`: 0.94 m square, 1.1 m body, spout at the front, glow window at the back |

Each folder also has `renders/` (a hero view with today's size as a white wire and the Driver for scale, plus x-ray front and side views with pivots and sockets) and a `log.md`.
`ArtSource/Buildings/renders/Buildings_s0_v01_factory.png` shows them all together at the game's factory zoom.

Generator: `tools/blender/make_buildings_s0.py`. It never overwrites.

## How it plugs in (for the Coder)
- **Axes and origin:** exported like the creatures and the relic. The front (the code's local +Z from `Grid.Rot(dir)`) is +Z in Unity; tick **Bake Axis Conversion**. The origin matches today's root:
  - **Wall and Smelter:** the tile centre on the ground.
  - **Drill:** the deposit centre, 0.5 m up, standing on the deposit's 0.5 m base, as `Drill.Place` does today.
- **Wrecks still work.** `Wreck()` squashes the root to 35 % height and swaps every renderer's material. Every origin is at the bottom, so the models squash onto the ground like today's boxes.

| Part | Pivot | Code hook |
|---|---|---|
| Drill `Head` | top of the tower, centre | spins about Y (`head.Rotate`); a tooth on its rim shows the spin; `M_PH_OreTint` takes `Ore.Color(type)` |
| Drill `Frame` → `Tower` → `Band` | origin | static |
| Drill `Shaft` | the plate | the bit going into the deposit (it could bob later) |
| Drill `Hopper` → `Socket_Buffer` | the front edge | where buffered ore could show (Siphons rob drill buffers) |
| Drill `Lamp` | the plate corner | the working lamp (`M_PH_StatusLamp`) |
| Drill `Socket_Charge` | 0.6 + 0.7 s + 0.6 m | today's charge-orb spot |
| Smelter `Window` | the back face | `Glow()` drives the `M_PH_FurnaceGlow` emission (same as today's window) |
| Smelter `Out` + `Socket_Out` | the front face, low | the output side; processed ore leaves here |
| Smelter `Stack`, `Hood`, `Lamp` | own bases | static; the stack could smoke later |
| Wall `Block` → `Cap`, `Band` | the ground | static, no rotation (`CanRotate` is false) |

- **Materials are named by job and use draft colours**, so the colour plan can be swapped without touching the meshes:

| Material | Job |
|---|---|
| `M_PH_Steel`, `M_PH_SteelDark` | machine body, frames |
| `M_PH_Brick` | furnace body |
| `M_PH_WallBody`, `M_PH_WallCap` | wall |
| `M_PH_OwnerBand` | yellow "yours" band (draft plan) |
| `M_PH_OreTint` | drill head, set by code |
| `M_PH_StatusLamp` | working lamp |
| `M_PH_FurnaceGlow` | set by code |
| `M_PH_OutMarker` | output chute |

- **Output marker colour:** today the output marker is orange. In the draft colour plan orange means enemy light, so the stage-0 chute is pale steel and the shape shows the side. If the director keeps today's colours, set `M_PH_OutMarker` back to orange.

## Stage 0 numbers
- Cylinders have 6–8 sides, with flat shading and flat colours, and no UVs.
- Density √(verts ÷ area): Drill 2.3, Big drill 1.6, Wall 1.7, Smelter 2.8. These are near the stage-0 guide of 1.5; the small parts (lamp, head tooth) push them over, which the guide allows.
- They are far below any budget. They become LOD2 later.

## Open
- The Forge, assemblers, labs and belts are not done yet. Next, if you want them: belt and inserter, because they cover the most screen.
- Today the smelter's glow window faces backwards, away from the default camera. Moving it to a side would make "working" readable from the factory view. That needs a one-line code change; it's the Coder's call.
