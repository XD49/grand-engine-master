# ART-2 import list, Wed 9 Dec 2026

17 models, all D0 (Tripo mesh + UVs + texture kept, texture downsized, lift x1.25, no recolour). For the Coder to import; Art does not touch GrandEngine/Assets.

## Read first (cons)
- **Sizes do not match every grey box.** The sledge is 0.89 m wide; the grey box bed is 1.3 m. The bench is a tall narrow table (0.68 x 1.70 x 1.10 m); the grey box is a 0.9 m block with an anvil. Fit colliders to the model or scale the model on purpose; don't stretch it.
- **The "texels_per_m" values in the export json are wrong** for Bench and Drill (NaN) and Sledge (huge numbers), because the parts split broke the area sum. The real values are in the table below.
- **The campfire flame is not a mesh.** `CAMP_Flame` is an empty that marks where the Coder's flame and light go. The same is true of `BURN_Fire` on the field burner.
- **Normals are flat-shaded.** Tripo quads are flat-shaded at D0. If the shading looks faceted, set normals to Calculate at 60° on import.
- Ore rocks A and B and dead tree B have no interaction node. Place the node from code (top centre).

## Common to all models
- Format: FBX, FBX_SCALE_ALL, forward -Z, up Y (the Raider4 settings). Unity scale factor 1.
- Hierarchy: the root is an empty named after the model, with `<Name>_Body` (the mesh) and the nodes as children.
- Pivot: foot centre, ground at z=0, unless a row below says otherwise.
- Node positions below are Blender metres: x right, y forward/back, z up (Unity Y = Blender z).
- Material: one material per mesh, albedo only, roughness about 0.95, no metal map. Use Bilinear filtering with mipmaps on.
- Each folder also has `<Name>_d0_export.json` (sizes, tris, source) and `VERSION.txt`.

## Gathering props (256 px)
Base path `ArtSource/Props/Pickups/`. Each texture is `<Name>_d0_atlas_256.png`, beside the FBX.

| Model | FBX | Size m (x, y, h) | Tris | Texels/m | Nodes | Replaces (play build `Ring1Gather.cs`) |
|---|---|---|---|---|---|---|
| CoalHeapA | CoalHeap/d0_256_A/CoalHeapA_d0_256.fbx | 1.77 x 1.76 x 0.50 | 1076 | 126 | `COAL_Take` (0,0,0.50): pick-up / hand-gather point | Kind.Coal grey sphere "Lump" |
| DeadTreeA (snag) | DeadTree/d0_256/DeadTreeA_d0_256.fbx | 1.29 x 1.24 x 3.00 | 712 | 65 | `TREE_Chop` (0,0,0.60): axe hit point | Kind.Snag cylinder "Trunk" + "Branch" |
| DeadTreeB (stump) | DeadTree/d0_256_B/DeadTreeB_d0_256.fbx | 2.52 x 2.28 x 2.60 | 1049 | 65 | none | Kind.Snag variant (or "Stump") |
| DeadTreeC (fallen trunk) | DeadTree/d0_256_C/DeadTreeC_d0_256.fbx | 2.63 x 2.37 x 0.70 | 858 | 76 | `TREE_Chop` (0,0,0.35): axe hit point | Kind.Snag variant |
| LogPileA | LogPile/d0_256_A/LogPileA_d0_256.fbx | 2.33 x 1.49 x 0.70 | 723 | 75 | `LOG_Take` (0,0,0.35): hand-gather, no axe | new node "log pile" (dead tree C, snow disc cut) |
| OreRockA | OreRock/d0_256_A/OreRockA_d0_256.fbx | 1.15 x 1.66 x 1.20 | 915 | 88 | none | ore outcrop grey box / pickaxe node |
| OreRockB | OreRock/d0_256_B/OreRockB_d0_256.fbx | 0.93 x 1.27 x 1.20 | 921 | 115 | none | second ore outcrop variant |
| RationA | Ration/d0_256_A/RationA_d0_256.fbx | 0.28 x 0.27 x 0.30 | 1013 | 303 | none | "Tinned ration" pickup (no grey box found) |
| ScrapChunkA | ScrapChunk/d0_256_A/ScrapChunkA_d0_256.fbx | 1.38 x 1.35 x 0.55 | 1100 | 108 | none | Kind.Scrap box "Chunk" |
| ScrapChunkB | ScrapChunk/d0_256_B/ScrapChunkB_d0_256.fbx | 1.11 x 1.16 x 0.40 | 985 | 161 | none | Kind.Scrap variant |
| ScrapChunkC | ScrapChunk/d0_256_C/ScrapChunkC_d0_256.fbx | 0.78 x 1.42 x 0.70 | 772 | 162 | none | Kind.Scrap variant |
| SupplyCrateA | SupplyCrate/d0_256_A/SupplyCrateA_d0_256.fbx | 0.93 x 1.60 x 0.80 | 846 | 73 | none | Kind.Crate boxes "Crate" + "Band" |

The ScrapPile building (ART-1, Ring1.cs "ScrapPile") is not on this list and not touched.

## Field buildings (512 px; campfire 256)
Base path `ArtSource/Buildings/`.

### BenchA: `Bench/d0_512_A/BenchA_d0_512.fbx`
- Texture: `BenchA_d0_atlas_512.png` (512). Size 0.68 x 1.70 x 1.10 m (1.10 = height). 2173 tris, about 175 texels/m.
- Node `BENCH_Use` (-0.60, 0, 0): where the player stands to use the bench (the front side).
- Replaces the grey box in `Inv1Bench.cs`: "Block", "AnvilFoot", "AnvilTop", "AnvilHorn".
- The open space under the shelf has been cut out. The glowing ember in the concept was left off on purpose.

### SledgeA (wood): `Sledge/d0_512_A/SledgeA_d0_512.fbx`
- Texture: `SledgeA_d0_atlas_512.png` (512). Size 0.89 x 2.05 x 0.43 m. 2766 tris, about 176 texels/m.
- Parts (rigid meshes, children of the root):
  - `SledgeA_Body`: deck and runners.
  - `SLED_Load`: the heap on the deck, origin (0,0,0.33), size 0.64 x 0.94 x 0.30. Scale it by the load fraction (0 = hidden), or swap its material per ore.
  - `SLED_TowBar`: rigid, pivot at the hitch (0, 1.00, 0.35). Rotate it on x to raise or drop the bar.
- Node `SLED_Hitch` (0, 1.00, 0.35): where the player or rope attaches.
- Replaces the grey box in `Sledge.cs`: "Bed", "RunnerL", "RunnerR", and the "Load" sphere becomes `SLED_Load`.

### FieldBurnerA: `FieldBurner/d0_512_A/FieldBurnerA_d0_512.fbx`
- Texture: `FieldBurnerA_d0_atlas_512.png` (512). Size 0.73 x 0.65 x 0.90 m. 2657 tris, 214 texels/m.
- Nodes:
  - `BURN_Fire` (0, 0, 0.30): the fire, glow and light point inside the box.
  - `BURN_Feed` (0, -0.50, 0.30): where the player stands to feed coal (front door side).
- States (Coder): lit = light plus orange glow at `BURN_Fire`; out = no light. There is no emit texture yet; the glow is the Coder's.
- Replaces the grey box in `FieldBurner.cs`: "Drum", 4 "Leg", "Ember".

### DrillA (simplified burner drill): `Drill/d0_512_A/DrillA_d0_512.fbx`
- Texture: `DrillA_d0_atlas_512.png` (512). Size 2.43 x 2.54 x 2.60 m. 2401 tris, about 71 texels/m (low, but OK at 10 m).
- Nodes:
  - `Socket_Buffer` (0, -0.92, 0.80): ore out / buffer side.
  - `Socket_Charge` (0, 0, 2.60): coal in, on top.
- The extra chimney was deleted. The drill head is visible.
- Replaces the drill grey box (`BurnerDrill.cs`; old ArtSource/Buildings/Drill/PH_Drill_s0_v01).

### CampfireA (hand-built, v2): `Campfire/d0_256_A/CampfireA_d0_256.fbx`
- Textures:
  - `CampfireA_d0_atlas_256.png` (256): log bark, end grain, charred inner ends.
  - `CAMP_Ember_albedo_64.png` (64) and `CAMP_Ember_emit_64.png` (64): the ember bed only.
- Size 1.41 x 1.24 x 0.36 m. Logs 120 tris, ember 30 tris.
- Parts:
  - `CampfireA_Logs`: 5 six-sided logs in one mesh. The outer ends rest on the ground and the inner ends meet over the embers.
  - `CAMP_Ember`: a flat 10-sided mound, R 0.34. It has its own material with the emit map, so its emission can be driven alone.
- Nodes:
  - `CAMP_Flame` (0, 0, 0.22): flame, light and sparks point.
  - `CAMP_Feed` (0, -0.60, 0.10): where the player stands to add fuel.
- States:
  - **lit**: flame on at `CAMP_Flame`, ember emission about 3.
  - **low**: flame off, ember emission about 1.
  - **out**: flame off, ember emission 0. The inner ends stay charred.
- Replaces the grey box in `Campfire.cs`: "Ash" disc, "Stone" ring, "Log" boxes, "Flame" box. No stones in the model; keep the code's stone ring or drop it.

## Not models (no art needed)
- Axe and pickaxe are sack items only, per the Lead. An older pick model exists at ArtSource/Props/Pick (ART-1), not part of this hand-over.

## Sheets
- ArtSource/Props/Pickups/pickups_d0_256_part1_sheet.jpg: all gathering props.
- ArtSource/Buildings/_field_batch/field_d0_five_sheet.jpg: the field five.
- ArtSource/Buildings/Campfire/d0_256_A/CampfireA_d0_v2_sheet.jpg: campfire 2 m / 10 m, lit and out.
- Each folder also has `turntable/*_2m.png, *_10m.png`.
