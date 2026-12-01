# Art - Logistics grey boxes, stage 0 (work list #17)

Art Director, 2026-12-01. These are the belt and the inserter, the parts that cover the most screen in a factory. Same method as the buildings (#14, `reports/Art - Building grey boxes s0.md`). Nothing is in the game's `Assets/` yet.

## Files
| Asset | Folder `ArtSource/Buildings/…` | Verts / tris | Sized to today's code |
|---|---|---|---|
| **PH_Belt** | `Belt/PH_Belt_s0_v01.{blend,fbx}` | 76 / 120 | `BeltTile.Make` (`Deposit.cs`): track 0.92 × 0.12 × 1 tile, corner filler 0.5 × 0.13 × 0.4, items ride at 0.28 m |
| **PH_Inserter** | `Inserter/PH_Inserter_s0_v01.{blend,fbx}` | 70 / 112 | `Inserter.Make` (`Machines2.cs`): base 0.6 × 0.2 × 0.6, boom at 0.3 m, arm reaches 0.65 m, hand item at (0, 0.12, 0.6) |

Each folder has `renders/` (a hero view with today's size as a white wire, plus x-ray front and side views with pivots) and a `log.md`.
`ArtSource/Buildings/renders/Logistics_s0_v01_factory.png` shows a drill → inserter → belts with a corner → inserter → smelter line at the game's factory zoom.

Generator: `tools/blender/make_logistics_s0.py` (uses the #14 helpers). It never overwrites.

## How it plugs in (for the Coder)
- **Axes and origin:** exported like the buildings: the front (code local +Z) is +Z in Unity; tick **Bake Axis Conversion**. The origin is the tile centre on the ground.

| Part | Pivot | Code hook |
|---|---|---|
| Belt `Track` | origin | static frame: rails and floor |
| Belt `Surface` (child of Track) | top of the surface, 0.12 m | the moving surface; stage 1 can scroll its UVs |
| Belt `Roller_F / Roller_B` | roller axis, y ±0.44 | can spin about X with belt speed |
| Belt `Chevron` | the surface | one pale-steel arrow pointing to the front; replaces today's two yellow 45° bars |
| Belt `Corner` | its own centre on the ground | same as today: code moves it to x ±0.3 and shows or hides it |
| Belt `Socket_ItemLine` | 0.28 m up | where item centres ride today |
| Inserter `Base` → `BaseArrow` | origin | static; the arrow points to the front, where the hand drops |
| Inserter `Socket_Filter` | top of the base, 0.2 m | the filter tag spot |
| Inserter `Boom` (child of Base) | 0.3 m up, centre | swings about Y like today's boom (0 = front, 180 = back) |
| Inserter `Band` (child of Boom) | on the hub | yellow "yours" band (draft plan) |
| Inserter `Claw` (child of Boom) | the arm tip | can open and close later |
| Inserter `Socket_Hand` (child of Boom) | (0, 0.42, 0.6) in Unity | today's hand item spot |

- **Materials are named by job, in draft colours:**

| Material | Job |
|---|---|
| `M_PH_BeltFrame`, `M_PH_BeltSurface` | belt frame and the moving surface (neutral so the items carry the colour) |
| `M_PH_Roller` | rollers and the inserter claw |
| `M_PH_FlowArrow` | the belt chevron and the inserter base arrow, pale steel like the smelter's Out chute |
| `M_PH_InserterArm`, `M_PH_SteelDark` | inserter arm and base |
| `M_PH_OwnerBand` | yellow "yours" band |

- **Colour changes from today, both one material each:**
  - Today's belt chevrons and inserter arm are yellow. In the draft colour plan yellow is kept for thin "yours" bands, so the arm is steel with a yellow band, and the chevron is pale steel (flow direction).
  - If the director keeps today's colours, set `M_PH_InserterArm` and `M_PH_FlowArrow` to yellow.

## Stage 0 numbers
- Cylinders have 6–8 sides, with flat shading and flat colours, and no UVs.
- Density √(verts ÷ area): Belt 3.6, Inserter 6.3. Above the stage-0 guide of 1.5 because these are small parts made of thin pieces; the guide allows it.
- They are far below any budget. They become LOD2 later.

## Open
- Splitter and crossing are not done; they can reuse the belt parts.
- Not tested in Unity; checked by re-importing the FBX in Blender (hierarchy and material names).
