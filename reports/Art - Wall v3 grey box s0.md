# Art - Wall v3 grey box, stage 0

Office Art 3D, 2026-12-04 (road map M1: "Wall v3 on the Gasket footing; wreck and ruin looks"). Spec: `reports/Systems - Wall v3.md` option 1 (one breakable wall, 4.0 m, everything breaks in). Nothing is in the game's `Assets/` yet. Not GM-reviewed (grey boxes go straight to home's Coder via the Lead).

## Files
- `ArtSource/Buildings/Wall/PH_Wall_s0_v03.{blend,fbx}`: 352 verts / 528 tris with all four states (one state shows at a time, about 130 tris on screen). v01 (1.52 m) is kept.
- Renders, in `ArtSource/Buildings/Wall/renders/`:
  - `Wall_s0_v03_hero/front/side.png`: the white wire is today's 1.5 m code box; the hero view has the Driver for scale.
  - `Wall_s0_v03_states.png`: a 9-tile run showing whole, damaged, the wreck (break-in hole) and the ruin.
- Generator: `tools/blender/make_wall_v3_s0.py`. It never overwrites.

## Shape
1 × 1 tile. The origin is the tile centre on the ground, as `Wall.Make`. The total height is **4.0 m** (= `wall_h`).
- **`Plinth`, 0–0.6 m:** old stone in the Gasket's stone colour and at the Gasket's height, with a footing-slab lip.
  - **On the Gasket wall row, hide `Plinth`.** The Gasket stone is already there at 0.6 m, so the wall reads as steel stacked on the ancient footing.
  - Anywhere else the plinth gives it the same look.
- **`Whole`, 0.6–4.0 m:**
  - bolted steel plates, 0.8 m thick;
  - plate seams every 0.8 m;
  - half-ribs at both side edges, so two walls side by side make one full rib and a run reads as one wall;
  - a cap, and the yellow "yours" band at 3.45 m.

## States (siblings under the root; the code shows one)
| Group | When | Look |
|---|---|---|
| `Whole` | default | steel, yellow band |
| `Damaged` | under half hp | soot plates, a dent on the outer face, hot cracks `#FF5A2E` (colour plan "damaged"), a bent cap |
| `Wreck` | hp 0: **the break-in hole** | the plinth plus two bent slag stubs up to about 1.1 m, with rubble spilling both ways. Slag colour, never black. **Passable** |
| `Ruin` | map dressing, unowned | stone to 1.6 m and one leaning rusted plate, no band |

- **Colliders:** `COL_Whole` (1 × 1 × 4) and `COL_Wreck` (the plinth only, 0.6 m), both hidden.
  - On wreck, swap to `COL_Wreck` so raiders pour through the hole. Or keep today's code (squash to 35 % plus a charred material): the authored `Wreck` group is there if the Coder wants it.
- **Sockets:**
  - `Socket_BreakIn` (outer face, 1.0 m): the break-in marker and alarm spot.
  - `Socket_Mend` (inner face, 1.2 m): the mending sparks.
- **Code hooks kept:** `WallFade` and the Wall layer apply to every renderer, the same as today's Block and Cap.

## Materials (by job, draft colours)
`M_PH_GasketStone`, `M_PH_GasketFoot` (the same colours as the Gasket file), `M_PH_WallPlate`, `M_PH_WallRib`, `M_PH_OwnerBand`, `M_PH_Soot`, `M_PH_HotCrack`, `M_PH_Slag`, `M_PH_RuinStone`, `M_PH_RuinRust`.

**World rules check:** rule 4 (`COL_*` colliders exist near the player only), rule 2 (`Wreck` rubble is a static mesh, not physics), rule 7 (eye view: `Wall/renders/Wall_s0_v03_eye.png`).
