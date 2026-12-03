# Hoist + Gantry production models v01 (Art 3D, office)

Brief: Art Director, 12-04. Hand-built in Blender 5.1 (Eevee). No credits, no AI 3D, no GPU jobs.
Numbers: Systems 23d6092a + belt-levels-v02 (option D, director's pick). Look: GM belt-levels names v01 + belt pieces v02.

## What is in this folder
| file | what |
|---|---|
| `hoist_gantry_v01.py` | builds every piece, the 3-tile scene, renders, FBX export, meta (refuses to overwrite) |
| `compose_v01.py` | sheet, side elevation with dimension lines, GIFs/mp4s (refuses to overwrite) |
| `hoist_gantry_v01_sheet.png` | **the review sheet** |
| `side_dims_v01.png` | side elevation with 2.2 / 1.8 / 0.4 / 1.5 / 2.42 / 2.66 / 2.94 lines |
| `scene_hero_v01.png`, `scene_iso_v01.png`, `scene_side_v01.png` | 3-tile span, belt on the deck, Wall underneath |
| `scene_loop_v01.gif/.mp4` | 8 s loop: ore up the Hoist, along the deck, down the far Hoist, out on the ground belt |
| `hoist_cycle_v01.gif/.mp4` | 8 s Hoist bucket cycle (front panels cut away) |
| `spin_{span,endcap,hoist}_v01.gif` | piece spins |
| `stripes_{hopper,mouth}_{off,on}_v01.png` | hazard stripes: OPTION ONLY |
| `export_v01/*.fbx` + `tex_stripe_v01.png` | Gantry_Span, Gantry_EndCap, Hoist (body, wheel, bucket, bucket ore, hopper, chute, stripe options as separate objects) |
| `meta_v01.json` | every measured number + tri counts |

Not in git: `PH_HoistGantry_v01.blend`, frame folders, render log.

## Pieces
- **Gantry span** (1 tile, tiles in a row for spans 1-5): light Warren truss, one module per tile, half joint plates at each end so two spans bolt into one full plate. Crossbeams, deck plate 2.28-2.30, plan brace strap.
- **Gantry end cap**: end posts, end joint plate, knee + shoe down onto the Hoist head. The knee goes below 2.2 only inside the Hoist tile (local x -0.08..0), so the walk-under tiles stay clear.
- **Hoist**: steel lattice tower, closed head box (hood top 2.94), bucket chain visible through the lattice. Up version: ground-side hopper at the tile centre (top 0.95, lip 0.92-0.95), ore leaves the head through the +x mouth onto the deck belt. Down version: same tower turned 180, buckets mounted reversed so they fill on the falling leg; boot chute out to the ground belt.
- The -x girt at 0.92-1.34 and the -x braces in bays 1-2 are left out: the Turntable tong window and the hopper stay open.

## Measured (meta_v01.json)
- Deck underside **2.20** (PASS) - Master 1.8 - **headroom 0.40**. Slat top 2.42, truss top 2.66, Hoist top 2.94. Wall 1.5 fits under.
- Chain: 16 buckets, pitch 0.323 m, 0.647 m/s, 2 buckets/s (same throughput as the v02 blockout), 8 s = 1 chain turn. Bucket peak 2.82 (under the 2.84 roof).
- Up transit (pick in the boot -> dump at the head, along the chain incl. both arcs) **4.09 s**. Systems quoted ~3.77 s; the difference is the boot arc + the dump point at 3/4 of the top arc. **Systems to check** whether 4.09 is fine or the chain should run faster.
- Tris: span 552, end cap 256, 3-tile Gantry 2,168; Hoist up full 3,912; Hoist down full 3,832 (body 2,056, wheel 156 x2, bucket 84 x16, hopper 200 / chute 120).

## Rules kept
Names on screen: Hoist / Gantry only. Gantry + Hoist on the Wall layer (custom prop `layer=Wall`). Ore solid, no emission. No bronze, no carvings, no glow. Stripes are an option, pinch points only. Nothing written into GrandEngine/Assets.

## Status
**PARKED 12-04** (AD hold: the office moved onto the M1 road map). Not sent to GM. Resume only on the AD's go.

## Review
- GM round 1: not sent (parked)
