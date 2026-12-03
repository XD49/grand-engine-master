# Engine ruin v04 + Heart view mock-up: round 2 (v02 outputs)

Script: tools/blender/make_art_engine_ruin_v04_openbore_v02.py (made from v01; v01 and its outputs are kept). Blockout, Eevee. Built on ART_EngineV03b_OpenBore_v03.blend (read only). The milestone, engine-terraces-v02 and ruin v03 are untouched.

## GM round 1 fixes
1. **The Choke and the spill**
   - The Choke is now a packed wedge of big course-size blocks, 4 across, wall to wall, on a closed core. It runs from the cut back down to head 2.
   - Head 2 is buried to its top; the head top and the bent rocker poke out. A stacked front face sits just behind head 1, which stays clear.
   - The spill is 4 big blocks per face, resting on treads at the cut lips (none on the court or in the cut).
   - The summit scatter is fewer, bigger fallen blocks (2 per stub).
2. **The stairs**
   - Every tread has a worn dip, and about 38% have a broken nosing, with the broken piece lying on the step below.
   - Rubble stones lie on the flights, more toward the top.
   - The nosings are now matte stone (no metal look), and the colliders are unchanged.
3. **The wake frame (E)**
   - The upper cut is cleared, the lower Choke is still in place, and head 3 shows.
   - A block hangs in the air above the cut on a taut, heavier chain. It is out from the stubs, against the sky.
4. **The Heart view**
   - Frames 1 and 2 use the build view (iso 35/45), with the Master on the N and W courts: 18/18 and 16/18 rays seen through the cut.
   - The silhouette outline is only in frame 4, where cast hides the Master.
   - The cut fill is darker and rough (noisy, near-black), and the section line is a visible bronze (0.16 m segments).
   - A 2x crop of the frame-3 cut edge has been added: heart3_crop2x_v02.png, and on the sheet.
   - The towers no longer share the bronze material: they get their own stone copy (RV_tower_stone), so they are cut as stone.

Function check: ALL PASS (1-8a), unchanged; see renders/ART_EngineRuinV04_OpenBore_check_v02.json.

## Files
- **Sheet and compose:** ruin_v04_openbore_v02_sheet.png (compose_v02.py), heart4_outline_v02.png, heart3_crop2x_v02.png.
- **Renders:** ArtSource/Environment/EngineGreyBox/renders/ART_EngineRuinV04_OpenBore_*_v02.png (16 frames plus the heart4 mask) and the check json.
- **Blend:** ArtSource/Environment/EngineGreyBox/ART_EngineRuinV04_OpenBore_v02.blend.
