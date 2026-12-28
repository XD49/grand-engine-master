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

---

# ART-3 additions, Thu 10 Dec 2026 (smelter, axe, pistol)
Sheet: `ArtSource/Buildings/_field_batch/art3_d0_sheet.jpg` (lineup beside bench + field burner + 1.8 m figure). Lineup render alone: `art3_lineup.png`.

## Cons first
- **The smelter is 2.2 m tall.** It covers 1.62 x 1.72 m of the 2x2 tile. The grey box was 1.94 x 1.1 m tall. Fit the collider to the model.
- **The smelter's door plate is part of the body** (not a separate part) and covers most of the mouth. Glow put at `SMELT_Fire` shows above the door and through the gap. There is no emit texture; the glow is the Coder's. The rust straps are a little warm in colour; no recolour at D0.
- **The axe and pistol are simple hand-built boxes with procedural texels** (no Tripo). They read fine in the hand at 2 m but look plain up close. The axe poll looks a little like a hammer. No branding or text on either.

## SmelterA (stone smelter): `ArtSource/Buildings/Smelter/d0_512_A/SmelterA_d0_512.fbx`
- Texture: `SmelterA_d0_atlas_512.png` (512). Size 1.62 x 1.72 x 2.20 m. 2727 tris, about 108 texels/m.
- Source: one Tripo Nexus v2 text-to-model call (110 credits), task 01a25c04-231a-7132-8acd-0df3a5e9978c. Raw file: `Smelter/tripo_mcp_A_nexus/model.fbx`.
- Pivot: the **centre of the footprint box**, z=0 (new `pivot=bbox` option, so it sits centred on the 2x2 tile). Mouth faces -Y, the same front as the field burner's `BURN_Feed`.
- Nodes:
  - `SMELT_Fire` (0, -0.45, 0.40): fire, glow and light inside the mouth.
  - `SMELT_Feed` (0, -1.50, 0): where the player stands to load ore and coal.
  - `SMELT_Smoke` (0.31, 0.64, 2.20): chimney top, back-right corner. The smoke puff goes here, replacing `Height + 0.1`.
  - `SMELT_Out` (0.95, 0, 0.30): bars-out point on the right side. Move it if the logic wants the output elsewhere.
- States (Coder): running = glow at `SMELT_Fire` plus smoke at `SMELT_Smoke`; idle = neither.
- Replaces `SmelterView` (Views.cs: MachineView "Furnace" block + "Window"; the "Making" tile can stay above at about 2.4 m).

## AxeA: `ArtSource/Props/Axe/d0_256_A/AxeA_d0_256.fbx`
- Texture: `AxeA_d0_atlas_256.png` (256), 340 texels/m. Size 0.04 x 0.21 x 0.85 m (handle length 0.85 m). 144 tris.
- **Pivot at the grip** (hand centre, 0.10 m above the butt). Handle up +Z, blade edge toward -Y. These are the same axes as the Pick, so `BaseArt.MakePick` can hold it as is, with `AXE_Hit` in place of `PICK_Tip`.
- Parts (rigid):
  - `AXE_Handle`: wood, with a leather wrap at the grip.
  - `AXE_Head`: forged steel.
- Nodes:
  - `AXE_Hit` (0, -0.16, 0.66): blade edge centre, where a chop lands.
  - `AXE_Grip` (0, 0, 0): the hand.
  - `AXE_Tip` (0, 0, 0.74): top of the head.
- Replaces the in-hand grey box for the axe (sack item; the Lead says it is grey-boxed in the start check).

## PistolA (plain heavy service pistol): `ArtSource/Props/Pistol/d0_256_A/PistolA_d0_256.fbx`
- Texture: `PistolA_d0_atlas_256.png` (256), 340 texels/m. Size 0.03 x 0.23 x 0.18 m. 244 tris.
- **Pivot at the grip** (hand centre). Muzzle toward -Y (Unity +Z with the FBX settings), up +Z, and the grip rakes back 16°. These are the same axes as ART-1's pistol s1_v01b.
- Parts (rigid):
  - `PIS_Frame`: frame, grip panels, trigger guard, mag base.
  - `PIS_Slide`: moves back along +Y on a shot, about 0.02 m.
  - `PIS_Trigger`.
  - `PIS_Hammer`: tips back on X.
- Nodes:
  - `PIS_Muzzle` (0, -0.16, 0.09): muzzle flash and ray start.
  - `PIS_Grip` (0, 0, 0).
  - `PIS_MagOut`: below the grip, where a dropped magazine starts.
- Replaces the in-hand grey box for the pistol. Note: ART-1 already made a Tripo pistol (`ArtSource/Props/Pistol/s1_v01b`, 128 px). This hand-built one was made because the Lead asked for one; pick one for the game.

---

# ART-3b, Thu 10 Dec 2026: fire, sticks, far shapes (director: strip to fire, weather, sticks)
**DROPPED by the director:** SmelterA and PistolA above. Do not import them. The files stay on disk (the smelter's paid Nexus call was already made at 01:15). **KEPT:** AxeA.
Sheet: `ArtSource/Buildings/_field_batch/art3b_d0_sheet.jpg`. All hand-built in Blender (`tools/art/art_fire_sticks.py`); 0 paid calls.
FBX settings as before: forward -Z, up Y, FBX_SCALE_ALL, so Blender -Y = Unity +Z.

## Cons first
- **No flame mesh or light.** The flame and its light are the Coder's job, hung on `FIRE_Flame`; the sheet's flame light is render-only.
- **The half state is small at 10 m** (a collapsed pile about 0.7 m across).
- **The far shapes are flat grey boxes.** Shape only; they look plain inside about 30 m.
- **Two far shapes go below z=0 on purpose.** The pylon's lean sinks a base corner 0.7 m. The hull's nose is buried 1.1 m.
- **The sheet's fog is a test fog** (density 0.018/m, a renderer mix), not the game's fog. Shapes are clear at 80 m and faint at 150 m.

## FireA (dying camp fire, 3 states): `ArtSource/Buildings/Fire/d0_256_A/FireA_d0.fbx`
- Textures (all next to the FBX):
  - `FireA_bark_atlas_256.png`, a copy of CampfireA's dead-tree bark.
  - `FIRE_Coals_albedo_64.png`.
  - `FIRE_Coals_emit_64.png`: this is the emission map.
- Size: 0.91 m across. The full stack is 0.6 m tall. 514 tris in all.
- **Pivot:** fire centre on the ground, z=0.
- **Meshes (show one state at a time):**
  - `FIRE_Full`: 9-stick teepee meeting at about 0.5 m, plus 3 sticks across the foot. The tops are charred.
  - `FIRE_Half`: 6 short charred sticks fallen in.
  - `FIRE_Embers`: an empty holding `FIRE_Embers_Ash` (grey ash ring, 0.42 m radius) and `FIRE_Embers_Stubs` (3 burnt stubs).
  - `FIRE_Coals`: the ember bed. **Always on.** The Coder drives its emission strength.
- **Nodes:**
  - `FIRE_Flame` (0, 0, 0.25): flame and light point.
  - `FIRE_Feed` (0, -0.65, 0): where the player stands to add sticks.
- **States:**

  | State | Mesh shown | Coals emission | Flame |
  |---|---|---|---|
  | full | `FIRE_Full` | about 3 | big |
  | half | `FIRE_Half` | about 2 | small |
  | embers | `FIRE_Embers` | about 1 | none |
  | out | `FIRE_Embers` | 0 | none |

- Replaces CampfireA's lit/low/out states. CampfireA itself is the ART-2 log star, kept.

## SticksBundleA (bundle of sticks, carried / dropped): `ArtSource/Props/SticksBundle/d0_256_A/SticksBundleA_d0.fbx`
- Texture: `SticksBundleA_bark_atlas_256.png` (same bark). Size 1.10 x 0.17 x 0.17 m, 9 sticks, 2 cord bands, 212 tris.
- **Pivot:** lying on the ground, foot centre, z=0. Sticks run along X.
- **Node:** `STICKS_Carry` (0, 0, 0.09): bundle centre. Parent this to the hand or shoulder when carried; the Coder sets the carry turn (for example along the back, at a slant).
- States: dropped = as built. Carried = the same mesh on `STICKS_Carry`.

## Far silhouettes (for 80-150 m in fog): `ArtSource/Landmarks/FarSilhouettes/d0_A/`
- Texture: one flat grey 32 px, `Far_grey_32.png`, shared by all three.
- Each is its own FBX with a root empty and one `_Body` mesh.
- **Pivot:** foot centre, z=0.

| Model | FBX | Size (m) | Tris | Shape |
|---|---|---|---|---|
| HullWreckA | `HullWreckA_d0.fbx` | 3.8 x 7.9 x 3.65 | 108 | Tracked hull, nose dug in, tipped 10°; cab, turret ring knocked askew, snapped barrel, two bent ribs |
| PylonA | `PylonA_d0.fbx` | 6.0 x 6.5 x 14.1 | 564 | Lattice mast leaning 18° toward -Y; one cross-arm end snapped and hanging |
| WallStubA | `WallStubA_d0.fbx` | 5.1 x 2.1 x 4.1 | 120 | 0.6 m concrete wall, jagged top 1.4-3.8 m, window hole, 2 rebar spikes, fallen block at the foot |

- Turn them freely when placing; shape is the point, not facing.
- New, no grey box. Collider: a box around the base if the player can reach them.
