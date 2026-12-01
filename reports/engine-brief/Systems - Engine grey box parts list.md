# Systems: engine grey box parts list (working grey box, step 1)

Systems Designer, 2026-12-02. **Director-approved goal:** a working grey box of the engine, so that when we test, nothing blocks anything.

**Trays:** LD v02 exported (all 8 fixes; checked against the basin render). The numbers below match it.

**Built on:**
- the code (checked 2026-12-02: `EngineCore`, `Layout`, `Machines2.Inserter`, `Engineer`, `IsoCamera`, `RelicBuild`, `Gasket`, `BotPlayer`);
- `Systems - Engine trays.md` (Z2 locked) and `Systems - Z2 trays grey box review.md`;
- the Level Designer's `LD_Trays_Z2_s0`;
- Art's `PH_EngineOutline_s0_v02` and `PH_Gasket_s0_v05`.

## Frame
- **Origin:** the engine centre, world-aligned, y up, metres.
- **The face drawn is south (−Z).** Mirror it ×4 by turning about the centre: E +90°, N 180°, W 270°.
- **Tiles are centred on whole metres** (`Grid.ToWorld`). Along the south face, **tile offset = x**.
- **The engine at `engine_scale` 1.5:** R = 23 (47 × 47 tiles). The face line is at z = −23.5 (`EngineCore.Half`).
- **o = metres out from the face line** (z = −23.5 − o). Negative o is inside the face.
- **The ring (row 0)** is the first tiles outside the face: z −24, o 0..1. Row n spans o n..n+1.

## A. Solid parts
| # | Part | Size / shape | Position (south face) | Space it needs, and notes | Source |
|---|---|---|---|---|---|
| A1 | **Engine outline**, steps | 47 × 47 m footprint, about 8.8 m high | x, z ±23.5 | the face line at z −23.5. Nothing from the outline may come past o 0, except the stairs and the Pulpit | Art v02 |
| A2 | **Tray recess** (a notch in step 0) | **25 m wide** (clash fix 2026-12-02), 2.0 m deep, about 1.9 m high, **open top (no lintel)** | **x ±12.5**, o −2.0..0 | the sky lights the floor. The back wall at o −2.0 holds the gutter and the mouth arches | Art v02, review |
| A3 | **Twin basin inL / inR** | **3 × 2 m**: rim +0.10 m, floor −0.45 m; iron divider at x ±10.5 | inL x −12.5..−9.5, inR x 9.5..12.5; o −2.0..0 | fuel half = the inner column (x ±10, 1 m), **ore half = x ±11 and ±12 (2 m)**, so the ±12 ore mouth's inserter drops into the basin (clash fix). Matches the code: the outer column and the tile past it are ore. A 0.1 m lit brass lip | LD v02 list |
| A4 | **Mouth arch** (one per basin) | opening 1.6 × 1.8 m, round head r 0.8, sill 0.15 m, 0.6 m deep, then the floor slopes down into darkness. A 0.2 m carved band (outer width 2.0 m) with 16 ticks and an open-valve keystone | x ±10.5, in the back wall at o −2.0..−2.6 | visual only, no collider. Full text: `GM - Trays, forecourt and smoke fronts v0.md` §4. With Art. Art v04: the valve disc is 0.56 m, centred at y 1.68; the chute drops to −0.9 m (step 0 runs 1 m below ground there) | GM ✓ |
| A5 | **Bar plates** (brass dishes) | top 0.50 m, lip 5–10 cm | outL x −4.5..−2.5, out −1.5..+1.5, outR 2.5..4.5; o −2.0..0 | outL/outR are shut (a grate) until `side_out` | LD v02 list |
| A6 | **Gutter + rocking gate** (the bar path) | brass channel, about 0.2 m | x −4.5..+4.5 along the back wall (o −2.0..−1.8); 1.2 m at x 0, down to 0.6 m at the side plates' back edge | the gate sits at x 0 under the Casting Wheel ramp | GM, review |
| A7 | **Casting Wheel + ramp** (GM) | Ø 3.5 m, 0.8 m wide (a ring of moulds); **axle along x** (the wheel's plane at right angles to the face) at (0, o −4.2, y 3.0). A pour spout at the top-back; a short brass ramp from the top-front to the gate at (0, o −1.9, 1.2) | **reserve x ±0.8 (±1.2 with the spout), o −2.0..−6.2, y 1.2..4.8** | seen edge-on from the Pulpit and in profile from iso. **The open slot (x ±1.2) runs from o −2 all the way to the flywheel bay at o −7.1**, open to the sky from y 1.0 (Art outline v05 ✓), so the bevel shaft isn't buried. Art may scale it up if the iso view stays clear | GM ✓ |
| A8 | **Flywheel, crank, pistons** (Art ✓ exact) | relic parts ×1.516. **Flywheel:** plane parallel to the face, axle along o; centre (0, o −7.5, y 4.5); **Ø 6.8 m** (rim y 1.1..7.9), 0.8 m thick (o −7.1..−7.9), 6 spokes, hub Ø 1.0 × 1.0 m (o −7.0..−8.0), rim 0.45 m deep (inner Ø 5.9). **Crank** along the arm at y 4.5, inward. **Belt/shaft** to the Casting Wheel: the axles are at right angles, so **from the hub:** a pinion bevel on the flywheel hub (0, o −7.0, y 4.5) → a straight shaft from **(0, o −6.8, y 4.5)** (in front of the hub pinion, an ordinary 1:1 bevel; LD fix) down to (+0.6, o −4.2, y 3.0) → a larger bevel on the Casting Wheel's axle end: **2:1, the Casting Wheel slower** (GM final, 2026-12-02). Grey box sizes (Art): hub bevels Ø 0.5 : 0.5, shaft Ø 0.15, Casting Wheel bevels Ø 0.4 : 0.8. An optional non-driving crown ring on the front face (Ø 6.2–6.8, 0.12 m proud; starter lore) if cheap; reserve a **0.3 m band from (0, o −6.8, y 4.5) to (+0.6, o −4.2, y 3.0)**. Bores x-ray at y about 6.45 | **reserve: the bay slot x ±3.5, o −7.0..−8.0, y 1.0..8.0** (0.1 m clear all round), cut through steps 0–1 (y 1.1..4.4); above 4.4 it stands in the open 2.5 m in front of the step 2 face. 0.9 m gap to the Casting Wheel reserve ✓ | from the Pulpit (eye about 5.5 at o 0.5): the hub and top half show over step 1; the bottom half only through the Casting Wheel slot (x ±1.2). Pistons x-ray on F. Art cuts both slots in the next outline version | GM ✓, Art ✓ |
| A9 | **Stairs ×2** | 1.2 m wide; 20 risers of 0.195 m, treads 0.25 m (38°), thin 0.12 m side boards (LD v02) | foot at x ±8.5, climbing inward to x ±3.18; o 0.45..1.65 | the player's step offset is 0.35 m (≥ 0.195 ✓; Coder ✓). **2.0 m head room over every tread** | LD s0 |
| A10 | **Landings + Pulpit deck** | deck top 3.9 m (`pulpit_h`), 1 m rail | landings x ±3.18..±2.0; deck x ±2, o −0.6..1.65 | **at least 2.2 m clear** under the deck and the flights over rows 0–1 at x ±3..5 (side-plate inserters) | LD s0 |
| A11 | **Lever station** (held) | pivot | (0, o 0.9, 3.9 m) | the use radius is `lever_use_r` 1.5 on the deck. **Code mismatch, see C3** | knobs |
| A12 | **Gasket wall + port** | square on **tile row 73** (72.5..73.5; inner face 49 m out from the face; **LOCKED reading 1**, 2026-12-02), 8 pieces × 57 tiles (±13..±69), 1 m thick, 0.6 m high. The port is tiles −12..+12 (25 m), a flush sill. Piers at ±12..13.6. Corner gaps 6 m | z −73 (south) | sill: belts and walls only; footing: walls only (`Gasket.Says`) | `Gasket.cs`, Art v05 |

## B. Clearance volumes
Draw them see-through, one colour per type.

| # | Volume | Colour | Shape and position | Numbers from code |
|---|---|---|---|---|
| B1 | **Inserter reach** | yellow | per mouth tile: its own tile + the tile in front (back tile, inside the recess, o −1..0) + the tile behind; **0–1.0 m high** | `Inserter`: back → front, 1 tile; pivot 0.3 m, arm 0.7 m. **Nothing solid at 0.1–1.0 m over o −1..+2 at the mouth columns** except the basin lip and plate |
| B2 | **Mouth tiles** | orange | row 0 (z −24): fuel x ±10; ore x ±11 and ±12 (the basin's outer side); bars x −4, −3, −1, 0, 1, 3, 4 | `Layout.LoadTrays` (`mouths`), `InputAt` / `OutputAt` |
| B3 | **Belt lanes** | grey | 1 tile wide, **0.12 m high** (Coder ✓); belts have **no collider** (walkable): from each input mouth straight out (−Z) to the port; from the plate inserters out through the low bay | belt track 0.12 m; 6.5 items/s. The inserter base has a 0.2 m box collider, under the step height, so you walk over it |
| B4 | **Walk paths** | green | **capsule r 0.35, h 1.8**: a lane along the face at o 2–3 (row 2), x −15..+15; both stairs (1.2 m wide, 2.0 m head room) to the deck; the port sill | `Engineer.cc` 0.35 / 1.8; sprint 6.75 m/s |
| B5 | **Hand reach** | cyan | a 3 m radius cylinder (height doesn't count) around every open mouth tile's centre | `mouth_hand_reach_m` 3 (`HandFeedOk`, `NearMouth`) |
| B6 | **F (burn view) stand zone** | blue | **= B7, the lever ring on the Pulpit (LOCKED 2026-12-02, director yes on C3); the ring is now centred on the lever boss (+0.74, o −1.55, 4.06).** Code today is still B5 (within 3 m of any mouth) until the Coder changes it | `EngineCore.InReach` → `Layout.NearAnyMouth`. **Code mismatch, see C3** |
| B7 | **Lever stand spot** | blue, solid ring | 1.5 m radius around the lever boss (+0.74, o −1.55, 4.06): the lever box at the deck's back, face out (deck D-in, o −2.0..0; LD v06b, 2026-12-02). The player stands at about o −0.4 | `lever_use_r` 1.5 |
| B8 | **Iso camera view** | white | ortho, **pitch 35°, yaw 45°** (90° steps), size 10. **Rules:** nothing over 0.5 m in the low bay (x ±5, o 0..4); nothing over 4.9 m within **7 m of the face** (4.9 / tan 35°) at x ±5, so the plates, the gate and the lever stay visible | `IsoCamera` |
| B9 | **3rd-person camera** | white | a 4.4 m sphere around the head (pivot +1.6 m; distance 3.8, aiming 2.2; pitch −15..60) on the stairs and the deck. Solids here make the camera pull in | `IsoCamera` line 53–56 |
| B10 | **F x-ray view** | white | a frustum from the relic camera to the lever and dial (horizontal FOV 104°) | `RelicView.CamPos` (−9.86, 2.19, −15.12), forward (0.88, 0.28, 0.38). **R = 15 numbers, see C3** |
| B11 | **No-build zones** | red hatch | stair feet x ±5.5..8.5, rows 0–2 (LD v02 apron; `stair_apron_along` 3); low bay x ±5, rows 0–3 (low parts only); the port sill (belts and walls only) | `Layout.ZoneSays`, `Gasket.Says` |
| B12 | **Bot stand spots** | purple | **(superseded by the tray redo: fuel (±9, o 2.5), ore (±16, o 2.5), bars (±2, o 2.5); see `Systems - Intake trays out of the outline.md`)** feed: (±9.0, o 2.5) (between the stair foot at ±8.5 and the ±10 belt lane; within 3 m of the ±10 and ±11 mouths); **bars: (±2, o 2.5)** (tile ±2 has no mouth or belt; 2.2 m from the ±1 plate mouths). Clash fix 2026-12-02; the old spots stood on belt lanes | today `BotPlayer.FeedSpots` / `EngineSpot` are at about 1.2 m out. **Move them to 2.5–3.0 m** (review item 5) |

## C. Rules: what may overlap what
| Volume | May overlap | Must not overlap |
|---|---|---|
| B1 inserter reach | belts (B3) on its front tile; the basin lip and plate (its pick and drop point) | any solid between 0.1 and 1.0 m (the gutter, arches, rails, stair stringers) |
| B3 belt lanes | the walk path B4 (belts are walkable); the port sill; the low bay | basins, plates, the stair feet (B11), Gasket footing pieces |
| B4 walk path | belt lanes; the hand reach; the camera volumes | any collider under 2.0 m over a lane or tread; inserters on the row-2 lane (keep rows 2–3 at x ±6..8 open) |
| B5/B6 hand and F zones | everything (they're areas, not things) | — |
| B7 lever spot | the deck only | the stair head (landing) footprint: the top step must not end inside the 1.5 m ring |
| B8 iso view | parts under the height limits | the Pulpit roof, any canopy over the plates, the Casting Wheel hidden behind a lintel |
| B9 3rd-person | the face behind the player | rails or posts within 1 m of the stair centreline above head height |
| B10 F x-ray | the relic parts it cuts | the stairs, deck or rails crossing the frustum to the lever and dial |
| B11 no-build | walk paths | any building except what the zone allows |
| B12 bot spots | walk paths | belt lanes at the bot's feet (the bot stands, so pick tiles in row 3, not on lanes x ±10 / ±11) |

**C3: three places where the code still uses R = 15 numbers, for the Coder:**
1. **`LeverBox.Spot`** (`RelicBuild.cs:147`, inside `class LeverBox` at :140; the player stands at z −16.2) (1.5, 0, −15.0) is in unscaled arm coordinates, and the box isn't scaled with the arm. At 1.5× it stands about 8.5 m inside the face. The Pulpit lever is held; until it lands, the grey box marks it at (0, o 0.9, 3.9).
2. **`RelicView.CamPos`** (`RelicBuild.cs:208`, `static class RelicView` at :205; used by `IsoCamera.cs:79–80` via `RelicView.Pos(side)` / `Rot(side)`) (the F view) is also at R = 15 and sits inside the 1.5× footprint. It must be re-placed per side, so it sees the lever and dial from in front of the face.
3. **F (burn view) opens near any mouth** (B6), not at the lever. The design (lesson 3, the Pulpit) is to work the engine at the lever. **Systems + GM agree:** F works **on the Pulpit only** once the lever station lands; until then, "near a mouth" stays. Hand feeding (E) stays at the trays, so tier 0 reads: feed below, climb, burn. **GM lore:** the tray is the people's, the lever the Master's; the climb is the rite. **LOCKED 2026-12-02: the director said yes.**

## Import names (proposal; the Coder confirms)
- `GB_<Part>_S` for solids: `GB_Basin_inL_S`, `GB_Plate_out_S`, `GB_Gutter_S`, `GB_CastWheel_S`, `GB_Stair_L_S`, `GB_Pulpit_S`, `GB_LeverPivot_S`.
- `VOL_<Type>_<id>_S` for volumes: `VOL_Insert_m-10_S`, `VOL_Belt_m-10_S`, `VOL_Walk_face_S`, `VOL_Hand_S`, `VOL_Lever_S`, `VOL_IsoLimit_S`, `VOL_NoBuild_stairL_S`, `VOL_Bot_bars_S`.
- Volumes are trigger-only, with no collider.
- `COL_<part>` for hidden collider meshes (as Art and the LD already do), e.g. `COL_Stair_L_S`, `COL_Pulpit_S`.
- **Build on the south face, world-aligned:** pivot at the engine centre, −Z = south, 1 unit = 1 m, Y up. The Coder rotates it for the other faces. (Coder ✓ 2026-12-02)
- Each face is a root `GB_Face_S` turned with `Grid.Rot`; that's the Level Designer's and Art's per-face module rule.

## Pass check (the working grey box)
- **The bot** feeds both basins of every open face from B12 and takes bars from all three plates, with no stuck walk (a log line per spot).
- **Inserters:** one into each basin half and one from each plate. Every one moves items (Telemetry `ins_in`, plus bar pickups).
- **The player** walks up both stairs to the lever ring without jumping, and the 3rd-person camera never pulls in closer than 1.5 m on the flight. (On the deck, with your back to the lever box, it pulls in to 1.35 m; accepted, LD v06b ray test.)
- **Iso screenshot at each of the 4 yaws:** the plates, the gate and the lever are visible on the camera-facing faces.
