# Art - handover (2026-12-01, updated late on the same day)

The Art Director chat is near its context limit. This is everything a fresh Art chat needs.

## Rules (from the Lead)
- Don't commit or switch branches; the Lead commits.
- The Coder's C# is read-only. Never touch `ArtSource/_RelicReference/` or `Resources/Relic/RelicArm_S.fbx`.
- Never overwrite: bump the version instead. Delete only your own just-made files, by explicit name.
- Report to the Lead (session local_02a763ff-6e6d-45ad-a30e-983ccab19d7e) in under 10 lines, only when a card is ready or you're blocked.
- Keep turns lean on tokens.
- Cards about looks need 1000 px pictures in `reports/board/img/`, listed in `images[]`.
- Update the art line in `reports/board/status.json` every turn.
- Ask the director in chat before any download.
- AI pictures are references only.
- Player text uses engine and world words only.

## Done (uncommitted at handover, the Lead to commit)
- **#19 round 2**, card art-ps2-calib. Game textures start from real photos and are made the PS2 way.
  - Steps: photo -> graded to the palette -> AO and top light baked in -> painted detail -> 128 px with 16 colours.
  - Script: `tools/blender/make_ps2_tex.py` (`-- render`, then `-- cards`). It imports `make_style_calib.py` (round 1: levels A, B, C, D).
  - Photos: `ArtSource/_PhotoSource/ambientCG/` (CC0; see the README). Output: `ArtSource/Concept/T19_Calib/` (tex/v05 is current).
  - Report: `reports/Art - PS2 style calibration v0.md`.
- **#21**: SDXL base and ControlNet-Union SDXL promax are in `Documents/ComfyUI/models`.
  - Client: `tools/comfy/comfy_sdxl_cn.py`, about 20 s a picture.
  - Server: start it headless with the command in `reports/Art - Universe first look plan.md` section 5 (the desktop app's arguments). Stop it after use.
  - First test: `ArtSource/Concept/T19_Calib/sdxl/`. Small creatures drifted (Siphons came out as dogs).

## Next, in order
1. **First look v02** at level B with the GM's 8 fixes (plan section 8).
   - Build the fixes into `tools/blender/make_firstlook.py`: VER v02, the Home engine as straight blocks with 4 heads per top, round domed shrines, the smoke wall, spoked flywheels; the Wilds camera raised 3–5 m, a dead engine in the centre, flat piston-crown domes, the nest on the crater rim.
   - Render a depth pass from Blender and run `comfy_sdxl_cn.py --cn depth`. Use short prompts (SDXL reads about 75 words).
   - Talk to the GM (local_da4827fa-d4bb-4367-b7aa-0c4c1fc1ffd1) directly. The GM also owns environment world-building (#22); Art paints its pictures.
2. **#23 palette v2**: the sky follows a day and night cycle (dawn, day, dusk, night states).
3. When Systems asks: shapes and mockups for the wall redesign (#20).
4. On hold: the splitter and crossing grey boxes. Culture detail waits for lore #15.

## GM brief for #22 environment paintings (arrived at handover; not started)
Draft: `reports/Mechanist - World environment v0.md`. Diagram: `reports/board/img/Mechanist - world cross-section.png`. Card: gm-environment (the GM loads the pictures; send the GM the file names).

The GM's pick is a **cold desert**: dry because the god's coolant rivers stopped, cold because its fire went out.
- Near Home: tan-grey dust. It turns to grey (sooty) snow toward the edge.
- Salt pans with a pale green stain, and frozen pale-green lakes.
- Steam from warm craters.
- A warm ring around the running engine holds the frost back.

Paint, after first look v02 works (SDXL + depth):
1. The same Wilds view three times: A cold desert, B snow tundra, C hot desert.
2. One painting per region in A, from Home to the edge, at the same camera height, so they make a strip.
3. Home at night with the engine stalled, and frost creeping in at the edge of the ring.

Notes:
- Home ground is tan-grey, not red, so the rust-red enemies stay visible.
- Keep the green ice dull so it doesn't clash with the mend glow.
- In the Wilds, the snow is sooty grey with rock showing.
- The only warm lights are the engine fire and the Siphon lanterns.

## Lead notes (72f9fd5, everything above is committed)
- The photos are in LFS. ambientCG usdc, mtlx and tres extras are git-ignored; keep only the maps we use.
- Board card dept ids must be one of mechanist, systems, art, sound, coder or lead.
- **Rename** (pending the director's answer): the base machine is now the **Grand Engine**; the gods are **God Engines**. Use these in captions.
- Go ahead: first look v02 (depth renders), then the GM's environment set, then #23.

## First look v02: where it stopped (handover point)
**Done:**
- `tools/blender/make_firstlook_v02.py` (`-- wilds|home|night|all`) builds all 8 GM fixes.
  - Home: a new `engine()`, which is 4 straight blocks with 4 heads each, glowing mouths, spoked flywheels with barring holes, 4 stacks, and the pit.
  - Wilds: the camera is raised to z 10, the dead engine sits in the centre, the crowns are flat (`tower()`), and the nest is on the rim over a burst cylinder.
  - One large lit dot row per scene, tan-grey Home ground, no mounds.
- Each scene also renders a **depth** pass (mist, inverted).
- Outputs in `ArtSource/Concept/FirstLook/`: `FL_{wilds,home,home_stalled}_{grey,depth}_v02.png` and `.blend`.
- The Home grey box now reads as an engine. The smoke wall still reads as a flat-topped ridge, so make it puffier or leave it to the paint.
- `tools/comfy/comfy_sdxl_cn.py` has a new `--init-image` option: depth control plus a start from the grey render.
- Prompts are in `ArtSource/Concept/FirstLook/sdxl/*.txt`: Wilds A cold desert, B tundra, C hot desert; Home dusk; Home stalled at night.

**SDXL first results** (`sdxl/FL_wilds_A_depth_s1.png`, `FL_wilds_A_depthinit_s1.png`):
- The depth control holds the layout well: the ring, the empty centre and four-legged creatures, no more dogs.
- The colours are wrong: a green sky, blue plastic-looking blobs, and a ball in the centre.
- Try next:
  - depth strength 0.7 with end 0.6–0.7, cfg 7;
  - name the colours in the prompt (pale stone towers, dark steel caps, grey-blue overcast sky);
  - negatives: toy, plastic, cartoon, blue;
  - init-image denoise 0.95 or not at all.
- If it still looks toy-like, try a PS2-style LoRA or a better SDXL fine-tune. That is a download, so ask the director first.

**Still to do:**
1. Tune the settings, then run Wilds A, B and C, Home dusk and Home stalled, 2–3 seeds each.
2. PS2-size versions via `tools/blender/make_console_look.py` (PS2 only).
3. The region strip: needs a grey box per region from `reports/Mechanist - World environment v0.md` at one camera height.
4. Send the file names to the GM (card gm-environment) and the Lead (card art-first-look v02).
5. Then #23.


---
## UPDATE (latest; read this first)
Everything above "UPDATE" is history. Uncommitted at this point; the Lead commits.

**Done this session:**
- **First look v02/v03 (#21, #22):** colours fixed (muted "matte painting" prompts, `--neg-add`, init from the grey render). Painted Wilds A/B/C, Home dusk and stalled, and a 5-region strip, then the GM's lore notes in v03.
  - Scripts: `tools/blender/make_regionstrip.py`, `make_firstlook_v03.py`.
  - Picks are in `reports/Art - First look v02 and palette v2.md`, sections 2 and 4.
  - Board sheets: `tools/comfy/make_board_sheets_v02.py`.
  - Director: **A (cold desert) is the pick.** The GM leads on points of interest; Art paints them when the GM has a list.
- **#23 palette v2:** four sky states with hex values. The director liked them and asked for a 5th, darker night with a flashlight.
  - Done as a Blender lighting mockup: `tools/blender/make_night_mockup.py`, giving `FL_wilds_deepnight_*_v01`. It has a player flashlight spot and a lantern point light on each Siphon, and the towers are never lit.
  - The SDXL paint-over of it lost the beam, so it isn't used.
  - The Coder tests lit swarms (#28); don't test that yourself.
- **#19 round 3:** wear, grime and decals, via `tools/blender/make_ps2_tex_wear.py` (current is v10).
  - Wear in the texture; grime on the model like vertex colours (not on Hide); soot-drip decals aimed by screen pixel and ray cast.
  - Gotchas: blended alpha doesn't show inside the haze volume, so use the dithered default; ground decals lie edge-on from the calib camera.
- Cards updated: art-first-look (v03), art-palette (+ deep night), art-ps2-calib (round 3).

**#26 Throne surround grey boxes: DONE (2026-12-01).**
- Script `tools/blender/make_throne_surround.py -- <A|B|C|D|AB> [overwrite]` opens the v02 throne blend (never saved over), adds the option in a `Surround_<X>` collection, saves a copy, renders the 6 v02 cameras.
- Blends: `ArtSource/Relic/Options/Surround/PH_RelicOpt2_Surround{A,B,C,D,AB}_s0_v01.blend`. Renders: `ArtSource/Relic/Options/renders/PH_RelicOpt2_Surround<X>_s0_v01_<1_top..6_centre>.png`.
- A: hopper (top z 4.9, under the headers) + chute to the block + belt stub from the SE ground (kept behind the station camera) + sunken ash pit with grate at the outer corner. B: brass dial on the centre pit floor, 4 quadrant sectors 1-3-4-2, sector 1 (SE) lit ember. C: moat 15.5–17.5 m out, 1 m deep, coolant on S+E and ice on N+W (split at the SW corner, so the iso shows both), 4 bridges with low curbs. D: L-shaped grate per quadrant over a 6 m shaft, dull orange glow plane at the bottom; the towers stand on cross beams.
- Next: GM builds the card. Then the points of interest (World environment v0 3b): stage-0 shapes only while idle; paintings wait for the director's answer on environment v2.

**#29 God Engine look and reveal: pictures DONE (2026-12-01), GM builds the card.**
- Blender: `tools/blender/make_godengine.py -- looks|ge|horizon|home` (Eevee, a custom fog shader: distance fog plus a mist layer that lifts top-down; `set_fog(k, H, mist, col)`). `home` runs on the Surround D blend. Blends: `ArtSource/Concept/GodEngine/GE_GodEngine_{horizon,home}_s0_v01.blend`; renders in `ArtSource/Concept/GodEngine/renders/`.
- Sheets: `tools/comfy/make_godengine_sheets.py` -> `reports/board/img/Art - God Engine {three looks, size strip, R1 horizon strip, R2 under Home, R3 temples, extra lightning}.png`.
- Gotchas: `R.cam` clips at 400 m (the wrapper sets 80 km). Fog colour must match the sky at the horizon, or the fogged god shows as a hard flat shape. Don't scale the Surround D ground (it covers the shafts); use a ring. Grate bars hide the glow at low angles, so use a steep camera.

**#29 v2 (GM final picks, doc section 7): DONE.** Modes `v2 | lineup | home2` in `make_godengine.py` (~40x: Ring, Cathedral, Sleeper; Home on a 60 m plateau, cliff, then a frozen sea as the barrier, god 3.5 km out). Sheets: `Art - God Engine v2 {silhouettes in fog, reveal strip, size line-up, under Home}.png`. The v1 sheets (x100, L1/L2/L3) are kept but superseded. Open: the Sleeper is very faint in fog (only ~200 m high); give it more height if the director likes it.

**Director answers (2026-12-01):**
- Palette v2 is approved (4 skies plus a 5th deep night).
- PS2 calib r3 is "floating", so round 4 is done.
- Throne surround: the director wants a pyramid-like end silhouette, maybe 4 corner towers; the glow from below doesn't work. GM writes the brief, then Art grey-boxes it.

**#19 round 4: DONE.** `tools/blender/make_ps2_tex_grime4.py -- render|cards` (v11):
- Joins each tower (and all the rocks) into one model and gives it a "Dirt" UV.
- Bakes a dirt map in Cycles, emission from the DirtMask group: AO (cavity, ground contact), a ground band with noise, vertical soot streaks on walls, and lighter edges from bevel vs face normal.
- The map is 16 grey levels, point-filtered, multiplied over the albedo with a x1.3 lift. Decals are gone.
- Sheets: `Art - PS2 calib v4 {grime baked in-game, floating vs baked, how grime is put on}.png` (the last from `tools/comfy/make_ps2_calib_v4_sheet.py`).
- Gotcha: tower parts have their origin at 0, so group them by bounding-box centre.

**#26 v1 Throne pyramid (GM brief, Throne surround v0 section 5): DONE.**
- Script: `tools/blender/make_throne_pyramid.py -- <P1|P2|P3> [overwrite]`, run on the v02 blend (never saved over).
- Blends: `ArtSource/Relic/Options/Pyramid/PH_RelicOpt2_Pyramid{P1,P2,P3}_s0_v01.blend`.
- Renders: `renders/PH_RelicOpt2_Pyramid<P>_s0_v01_{1_iso,2_top,3_side_awake,4_side_asleep}` (Workbench, sky background). P1 also has `5_grow_0, 6_grow_2, 7_grow_4, 8_growside_0, 9_growside_2`.
- P1 shape:
  - Steps are 4 quadrant blocks per tier (tops 4.0 / 6.6 / 9.2 / 11.8 m) with 2 m channels where the arms lie.
  - Corner towers are 10 m; their caps are ember when awake, dark when asleep.
  - Above the steps: an open post gallery, then a stone cap to 24 m with an ember tip, and the beam out of the top.
  - Hoppers sit on step 1; the dial plates 1-3-4-2 are on the top floor.
- Growth: `set_state(awake, low)`; asleep quadrants drop to step 1.
- P2: corner towers 9 m, leaning legs to an iron crown at 27 m, lattice ties and X braces between the legs.
- P3: stone frustum to 9.8 m with the arm channels cut by boolean; corner towers 8.5 m.
- The PitGlow is hidden in all renders (no glow from below).
- Sheets: `Art - Throne pyramid {P1 P2 P3, P1 growth}.png`.
- Known: the arms' exhaust towers (15.7 m) still break the P1 and P3 slope lines.

**Playtest 1 pictures (GM brief: Mechanist - Playtest 1 engine and rewards v0 §4): DONE.**
- Script: `tools/blender/make_playtest1.py -- scale|wheel|burst`.
  - `scale` and `wheel` run on the PyramidP2 blend; `burst` runs with `--factory-startup`.
  - Renders go to `ArtSource/Concept/Playtest1/renders/PT1_*_v01.png`; blends to `PT1_casting_wheel_s0_v01.blend` and `PT1_tank_burst_s0_v01.blend`.
- Sheets: `tools/comfy/make_playtest1_sheets.py` -> `Art - P1 {scale, casting wheel, tank burst}.png`.
- Scale: the engine is parented to an empty and scaled.
  - Factory cam = IsoCamera (ortho, pitch 35, yaw 45), ortho 150 for all three.
  - The game-zoom shot is 20 m tall; the 3rd-person cam is vfov 60, 3.8 m behind.
- Wheel: a 7 m wheel at (8, -20.5) with 10 moulds, spout, arc dots, ramp and tray, then the auto frame with chute, inserter and belt. M2 and M3 are at x 80 and x 130.
- Burst: Siphon/Knocker from `make_creatures_s0` (sack removed), ico-ball fire, stacked pillar, gem nuggets in 4 ore colours.
- Gotcha: big bash heredocs fail here. Write the snippet to the scratchpad and insert it with python.

**#32 (2026-12-01): PS2 r4 look on other models: done, card sent.** r4 was APPROVED ("I like this look now... try this on other models or places too, before we commit?").
- Script `tools/blender/make_ps2_tex_try.py` (v12; run `-b --factory-startup`). It adds the P1 pyramid engine at (45,30) and a drill, 2 smelters and walls at (63,9) to the calib scene, gives every PH_ material a photo tile (PHOTOKEY map) and the emissives a glow, renders clean, joins per model (engine per quadrant plus the centre), bakes with the grime4 `mask_group`/`bake`, then renders dirt. Outputs: ArtSource/Concept/T19_Calib/try/T32_*_v12.png and T32_try_scene_v12.blend.
- Gotcha: the engine quadrants are linked copies. Give each object its own mesh (`o.data = o.data.copy()`) before joining, or all 4 dirt maps stack on one mesh and the engine goes black.
- Sheet: `tools/comfy/make_ps2_try_sheet.py` -> reports/board/img/"Art - PS2 look on other models.png".
- Note on the card: big flat walls at 1.5x want one more dirt step (larger streaks).

**#31 (2026-12-01): Grand Engine v1 grey box: done, sent to the GM.** Brief: reports/Mechanist - Grand Engine design v1.md section 5.
- Script `tools/blender/make_engine_v1.py`. Run it on the P1 blend with `--factory-startup`; it saves the new file ArtSource/Relic/EngineV1/PH_GrandEngine_v1_s0_v01.blend and renders EV1_*.png.
- Build:
  - Steps are 4 side wedges per tier (k 0 S, 1 E, 2 N, 3 W), cut with the arm channel, the flywheel bay (±4.2 at 1x, back to y -11.6) and a gearbox alcove.
  - Ruin copies are bitten by random boxes, with frost on treads 1-2 and rubble.
  - Each corner tower carries an Exhaust stack, with a stub version and a cracked south version.
  - Pit floor, plus a pulley at the bay mouth. The fallen apex pieces lie at the north foot.
  - Old arm Tower/Stack/Flame parts are deleted.
  - A Temple empty scales the temple. `build_props(s)` rebuilds the human parts at real size (hopper, lever box, Driver, the 7 m Casting Wheel, ramp, tray) and the Ground2 with the pits cut in.
  - `set_stage(n)` for n in 0, 1, 2, 4.
- Sheets: `tools/comfy/make_engine_v1_sheets.py` writes "Art - Engine v1 stages.png", "Art - Engine v1 side layout.png" and "Art - Engine v1 2x check.png". Dimension pixel points are hard-coded from the PIX log, so re-read them if the cameras change.
- GM CONFIRMED all 3 (card eng-design-v1 built; waiting for the director):
  - At stage 1 the south quarter is fully clean (section 5), not only free of frost (table).
  - The Casting Wheel keeps its 7 m at 2x.
  - The fallen cap pieces don't show from the SE iso.

**Round 7 (2026-12-01):**
- art-ps2-try was answered "Revise", so I made a plan and 2 cards: reports/Art - PS2 materials plan.md, "Art - PS2 big-object texture test.png" and "Art - PS2 material set.png".
- `tools/blender/make_ps2_bigtex.py` (v13) appends the engine v1 SE corner and bakes the dirt. It renders A (1 m tiles), then swaps the albedo image to 4 m sheets (painted in numpy by the `Sheet` class: raised, sunk, rivet, glyph) and renders B.
- Gotcha: call `view_layer.update()` before reading matrix_world after changing the appended Temple empty.
- eng-design-v1 was answered "Change some" (inserter openings blocked, return tray near the middle, the top needs detail). A joint brainstorm runs on it; step 1 is done: reports/engine-brief/Art - engine objectives.md. Wait for the Lead's merge.

- **Glowplug v0 (GM hunter brief, reports/Mechanist - Hunter name v0.md):** grey box done. Script `tools/blender/make_glowplug.py` builds `glowplug(name, loc, yaw, pitch, pose, hot)` with poses stand, crouch, leap and stuck (+X is forward; pitch > 0 is nose down). Body is a lofted dart (`hull`), with swept fins, a hex+thread+tip plug head, coiled-piston legs and a cut-cable tail. Renders go to ArtSource/Creatures/Glowplug/renders/GP_*_v01.png and the blend to PH_Glowplug_s0_v01.blend. Sheet: `tools/comfy/make_glowplug_sheet.py` makes reports/board/img/Art - Glowplug v0.png. The GM builds the name card from it.

- **art-ps2-try round 2 (board round 8 Revise):** `tools/blender/make_ps2_bigtex_r2.py` (v15) gives the `Sheet2` painter: a height map per element (bevel light, cavity AO, cast shadow), and grime emitted by elements (`drip` stops on the next ledge top, `rise` for soot going up, `pool`; kinds burn/water/damp/coolant/salt/rust/soot). `masonry()` cuts courses at keep-out rects so joints line up with doors and plates. There is one step sheet per stroke and a tower sheet with the round seal-door + order mark + burn rays. The dirt bake's global noise streaks are off (`mask_group_r2`). A door test wall sits at (80,8), because the tower foot is hidden behind the steps. Script strips are hidden. Card: `tools/comfy/make_ps2_bigtex_r2_sheet.py` makes reports/board/img/Art - PS2 texture test round 2.png. Gotcha: `T.save` never overwrites, so delete the file first.
- GM detail list agreed: reports/engine-brief/GM - Engine details lore list.md. North frost, impact marks and restored-state soot/oil are not tested yet (only the SE corner). GM agreed (2026-12-02): the north wear waits for a north view in the shape step. Governor crown: short arms, balls low on the collar, a tall spindle that carries the point and the beam.

- **art-ps2-try round 3 (director: "I like it a lot more now. Please make more grime (follow the same method)"):** `tools/blender/make_ps2_bigtex_r3.py` (v16) raises the grime knobs in r2 (`GAIN, DENS, LEN, OPAC, JOINT` = 1.55, 0.2, 1.35, 0.95, 0.4) and darkens the rust. Every course lip now sheds water. The r2 main is now `run()`. Card: `tools/comfy/make_ps2_bigtex_r3_sheet.py` makes reports/board/img/Art - PS2 texture test round 3.png.
- Queued from the Level Designer: a stage-0 forecourt wall (97 x 97 m square, 8 pieces, 0.6 m high, 1 m thick, 1 m tiles, gates 8 m, corner gaps 6 m). Later: a frozen crust on ore for sealed sides, and the R3 fog fronts.

**Open / next:**
- **Lead order (after 884cd74):** engine objectives approved. First comes a play test (mouth positions, ore distance, 1.5x outline); then Art + GM do the shape (step 3), then the Art direction pass (step 4). Hold all engine shape work until then. Wait for the art-ps2-try round 2 answer.
0. Coming: #36, a second raid enemy that hunts the player (Helldivers-style), next to the Siphon. Systems will ask for its stage-0 look. Engine work (#31) comes first.
1. Wait for the GM/director on #31 (engine v1) and #32, the pyramid card and the 3 Playtest 1 cards.
2. **#26 (GM leads):** the engine is option 2, the **Flywheel Throne**. Art helps with grey-box options for the empty area around the 4 towers once the GM asks.
3. **#27 (after the GM's environment v2):** art direction for the land's change, before (cold, dead) and after (lush trees, water, an engine-driven utopia).
4. Paint the points of interest when the GM sends a list.
5. Small: the Wilds bore towers must never glow. The v02/v03 Wilds grey box still has `lit=(i == 2)` and `big_dots`; reuse the night-mockup monkeypatch, which turns both off.
6. Hand paint-over later: green ice tint, lake steam, a sharp frost ring edge.

**ComfyUI:** start it headless with the desktop app's arguments; the `--front-end-root` and `--database-url` arguments are needed (exact command in this chat's history; also in AppData/Roaming/ComfyUI/logs, swap port 8000 for 8188 and add `--disable-auto-launch`). Stop it after use.

## 2026-12-02: forecourt wall v0 (LD request), done
- Stage-0 grey box of the old forecourt wall: tools/blender/make_forecourt_s0.py (Workbench), out in ArtSource/Environment/Forecourt/ (renders FC_*_v01.png, PH_Forecourt_s0_v01.blend).
- Sheet: tools/comfy/make_forecourt_sheet.py -> reports/board/img/Art - Forecourt wall v0.png.
- Numbers: walls at +-48.5 m (97 m square), 8 m gates, 6 m corner gaps, 8 pieces of 41.5 m, 1 m x 0.6 m blocks per 1 m tile on a 0.1 m footing. ~25% broken sloped tops, ~10% low stubs (no new gaps), fallen blocks outside only.
- Not committed (the Lead commits). Next from the LD: frozen crust on sealed-side ore, R3 smoke fronts. Grime pass on the wall comes with the PS2 method later.

## 2026-12-02: R3 smoke front looks v0 (Lead order: smoke fronts before the frozen crust)
- Script tools/blender/make_smokefront_s0.py (Eevee; imports make_forecourt_s0 for the court). Fog = low-poly icosphere puffs, a soft alpha edge via Layer Weight facing, surface_render_method BLENDED. Pale Cold Smoke ring at the map edge (±112 m); front at radius 104 m, -105 deg, 40 m wide, 13 m deep. `-- A B C` picks the looks.
- Out: ArtSource/Environment/SmokeFront/renders/SF_{A,B,C}_{iso,pulpit}_v01.png + PH_SmokeFront_{A,B,C}_s0_v01.blend.
- Card: tools/comfy/make_smokefront_sheet.py -> reports/board/img/Art - Smoke front looks v0.png. A rolling bank / B ground crawl + end stacks (my pick) / C stack curtain.
- Known: Cold Smoke puffs show disc rims in BLENDED; soften (higher facing power) in the next pass. Next: the frozen crust waits on the director's court card.
- Lead (2026-12-02): frost crust AND Gasket ports wait on director card ld-court-r3; hold the gates (LD triple-port idea: 10 m gate -5..+5, 4 m ore slit -13..-9, 4 m fuel slit +7..+11; corners stay 6 m).
- LD backs Blow-by look B. Next pass, if B is picked: the stacks stay standing while the fog moves in (width still reads after the bank thins at the warm ring); on big raids each of the two fronts gets its own pair of stacks.

## 2026-12-02: frost crust looks v0 (Lead go; LD start area v2 sealed-side ore)
- Script tools/blender/make_frostcrust_s0.py (Eevee; reuses make_smokefront_s0 fog_mat/puffs/nodeify/shot; renders moved to ArtSource/Environment/FrostCrust/renders/crust_*_v01.png; PH_FrostCrust_s0_v01.blend).
- One ring-0 pair (two 2x2 flush copper veins). Rows: A ice sheet, B hoarfrost (my pick), C Cold Smoke cap; frozen left, thawed right (wet ring + puddles). Close-ups use yaw 0 so frozen/thawed sit side by side; one game-zoom iso.
- Card: tools/comfy/make_frostcrust_sheet.py -> reports/board/img/Art - Frost crust looks v0.png.
- Heads-up from the Lead: UI duty (instruments, icons) may move to a new UI Designer; Art would keep the Style Guide. No action until the director decides.
- LD backs frost crust B. Limit: the rime creep onto the ground stays within ~1 m of the slot (ring-0 slots sit near the mouth and tray lanes; frost there would read as a blocker). The v0 frost plate is already ±1.0 m in x and ±0.9 m in y past the veins; keep it so.

## 2026-12-02: director answers (Lead relay), work order
1. art-ps2-try: grime BETWEEN round 2 and round 3; make the full set that way.
2. art-blowby-look: A, the rolling bank (not B); it's the base for the Coder and Sound.
3. art-frost-crust: REVISE, "Nothing looks nice right now... maybe it needs textures"; try textured versions and make a new card.
4. Gasket = port B: one wide 24 m port per face. Make the gate geometry.
5. UI Designer: style check of HUD v1 mockups (reports/board/img/UI Designer - *.png) + the FULL stamp and frost ring as world decals.
Order: ps2 set -> frost crust -> gate -> UI style check.
- DONE ps2 full set: tools/blender/make_ps2_bigtex_r4.py (v17, knobs 1.27/0.1/1.17/0.9/0.2, rust halfway; adds tower_E/N/W sheets) -> tex/v17, bigtex/*_v17. Card tools/comfy/make_ps2_set_sheet.py -> reports/board/img/Art - PS2 texture full set.png.
- DONE frost crust round 2 textured: tools/blender/make_frostcrust_tex.py (v02; numpy textures from Rock064/Snow015, reduce16, Closest; blob_poly ragged decals; per-slot cams ortho 9 yaw 20 at 640x360) -> ArtSource/Environment/FrostCrust/tex + renders/*_tex_v02. Card tools/comfy/make_frostcrust_tex_sheet.py -> Art - Frost crust round 2 textured.png.
- NEXT: Gasket port B (one 24 m port per face) gate geometry, then the UI style check + FULL stamp / frost ring decals.
- DONE Gasket port B: tools/blender/make_gasket_portb_s0.py (imports make_forecourt_s0, GATE 12.5, VER v02): port = tiles -12..+12 (25 m, per LD doc, not 24), flush worn sill (0.06 m) in the port, two ruined piers per port (1.6 m sq, 2.4-3.4 m, at +-13.3), south demo with basin-lane belts and a player funnel. Card: tools/comfy/make_gasket_portb_sheet.py -> Art - Gasket port B v0.png.
- NEXT: UI style check (reports/board/img/UI Designer - *.png) + the FULL stamp and frost ring as world decals.

## 2026-12-02: UI style check + world decals (Lead's order, item 5) DONE
- Note: reports/Art - HUD v1 style check.md. Verdict: passes. Fixes: dial and slot fills too dark (#2D2F35, lift them to haze); diamond used for both ammo and enemy markers (spikes for enemies, bars for ammo); stroke lights as a 1-3-4-2 row; no red discs in game; FULL tag and frost ellipse become decals.
- Font pick: Barlow Condensed (text and numbers) + Big Shoulders Display (L0 moment words), both OFL. Not downloaded. Bahnschrift can't ship.
- Decals: ArtSource/UI/Decals/DECAL_full_stamp_v01.png (2x1 m), DECAL_frost_ring_v01.png (3x3 m); card "Art - World decals FULL stamp and frost ring.png"; script tools/comfy/make_ui_world_decals.py.
- NEXT: waiting on the director's answers (PS2 set, frost round 2, port B, decals); Blow-by A when the Coder or Sound asks.

## 2026-12-02: Gasket port B v03 at 24 m (Lead + LD: Z2 basins moved in, 24 m stays)
- make_gasket_portb_s0.py now has a PORT knob (`-- --port 12.5 --ver vXX` for 25 m); default 12 = 24 m; pieces 33.5 m x 8 = 268 m. Belts on lanes +-10.5/11.5.
- GM detail: brass stroke dots 1-3-4-2 on each pier's port face (first one bigger). New close-up shot "dots".
- Outputs: FC_*_v03.png, PH_Gasket_portB_s0_v03.blend; card "Art - Gasket port B v1.png" (v0 card and v02 kept). Sheet script takes the VER argument.
- v04 (LD grid fix): game tiles are centred on whole metres (Grid.ToWorld). Belts at ±10 (fuel) and ±11 (ore), spanning ±9.5..11.5. Sill and demo walls snapped to the grid (wall tiles 3..9 each side). Piers were already outside the port (±12..13.6). Card v1 re-rendered from v04.

## 2026-12-02: director answers + frost crust round 3 (B only)
- art-ps2-fullset: YES, locked (v17 "between" set is the engine's PS2 look). Trays locked as Z2 twin basins (for the engine-face model later).
- art-frost-crust-tex: B (hoarfrost), "the looks still need fixing". Round 3: tools/blender/make_frostcrust_r3.py (v03). It paints one UV frost decal per slot (960x528 px = 7.5x4.1 m): numpy ferns with lit and shadow edges, blue shadows, brighter copper ore_r3, a ragged damp halo under the fern tips, and 6-sided leaning shards. Blender's Python has no PIL, so the script uses its own numpy line drawing + k-means quant16.
- Variants: B1 crystal crust (my pick), B2 fern lace, B3 frost crown. Renders crust_r3_{B1,B2,B3}[_close]_v03, thawed, game; card "Art - Frost crust round 3 hoarfrost.png" (tools/comfy/make_frostcrust_r3_sheet.py).
- Gasket v04 committed in 8bf8a19; the LD's next yard card carries it.

## 2026-12-02 — Frost crust round 4 (v04, not committed yet; the Lead commits)
- Director on r3: build on B1, add a bit of frost crown, and "the ore patch is a square... cheap" → 3 natural outlines, using the rule agreed with the LD (drills stay on the 2x2 vein squares; outline holds every vein whole with >= 0.25 m margin; spill <= 1 m; nuggets up to 0.3 m outside as decor).
- tools/blender/make_frostcrust_r4.py (imports r3 helpers): signed-distance outlines O1 blob (superellipse n=3 + lobes, pad 1.0, LD + my pick), O2 pebble pools + bridge (pad 1.0), O3 cluster (one mound per vein, pad 0.7); B1 plates/ferns follow the outline; crown = two arcs of 14 tall shards. Writes crust_r4_tiles_v04.txt (vein boxes per option).
- Card: tools/comfy/make_frostcrust_r4_sheet.py → reports/board/img/Art - Frost crust round 4 ore outlines.png; it carries the seam option as a separate Systems question (would change the drill rule).
- Rerun clean after the PC restart (exit 0, all files 02:03).

## 2026-12-02 — Gasket game model (stage 0 FBX for Unity; not committed)
- Director rule (via the Lead): the Coder makes no layout geometry; LD + Art model it. Exported Gasket v04 to GrandEngine/Assets/_Game/Art/Layout/PH_Gasket_s0_v04.fbx with tools/blender/make_gasket_export_s0.py. Notes: reports/Art - Gasket game model s0.md.
- Format proposed to the Coder (no reply yet): pivot at the engine centre, world-aligned (Unity X/Z = world x/y; the build is turned 180 deg because exports map Blender -Y to Unity +Z), Gasket > Face_S/E/N/W > Wall_<face>_<end>, Sill, Piers, PierDots, Fallen, COL_* boxes. Re-import check: all nodes in place (south at Z -48.5).
- Fixed: foundation blocks now sit on tile edges (x.5) and the old 34-block overrun into the port and corners is gone.
- Open for LD: the 48.5 m line straddles tile rows 48 and 49; the ±12 port edge is mid-tile. Joins with the Z2 trays were asked of the LD (queued); I offered to run Blender for its trays and stairs.
- LD reply: axes (a) per-face modules is fine with the LD (trays = a south-face module the Coder rotates with Grid.Rot); waiting on the Coder. Recess: the outline pyramid model is mine if the Lead says go; the relic face is the director's.
- LD grid proposal sent to the Lead (changes locked numbers, HOLD re-export until the Lead answers): wall = tile row 49 (48.5..49.5), port = tiles -12..+12 (±12.5, 25 m), wall tiles ±13..±45 = 8 pieces of 33 tiles, corners tiles ±46..49, court 99 m. If approved: re-export the Gasket with these (piers move onto tiles ±13..14).
- Engine outline game model DONE (Lead go, rule 17): GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v01.fbx by tools/blender/make_engine_outline_s0.py; notes reports/Art - Engine outline game model s0.md. Recess x ±11.5, 1.6 deep, 1.9 high on all 4 faces; the LD's trays fit it; no Pulpit slot needed in the outline (deck is above step 0 and clear of step 1). Exported world-aligned (no Coder answer yet). Relic untouched.
- Systems asked for a visual read on a tray fix (basins sunk: rim +0.1, floor -0.45; plates top 0.5; both fully in a ~2 m recess so belts reach). My read: readable at pitch 35 on camera-facing faces, if (1) a 0.1 m lit brass lip on basin rims and plate fronts and (2) no lintel: the recess becomes an open notch in step 0. When the LD re-exports, update PH_EngineOutline recess depth (1.6 -> ~2 m) and drop the lintel (new version v02).
- Outline v02 DONE: PH_EngineOutline_s0_v02.fbx, recess 2.0 m deep, open notch (no lintel), per Systems + LD v02 trays. GM mouth arch on the notch back wall not modelled (needs the GM's shape). v01 kept. Re-check with the LD's v02 trays when they export.
- Gasket v05 DONE (director locked 25 m port): PH_Gasket_s0_v05.fbx, wall row 49, port tiles -12..12, 8 x 33 tiles, piers on tiles 13-14, court 99 m. v04 kept. Systems: the GM will send the mouth arch (limits: one per basin at x ±10.5, ~2 m wide, in the back wall only, sill >= 0.1 m, visual only) -> add to engine outline v03 when it comes.
- Engine outline v03 DONE (GM intake arch): PH_EngineOutline_s0_v03.fbx. 8 arches at x ±10.5 in the recess back walls: a 1.6x1.8 opening with an r 0.8 head and a dark chute, a band with 16 ticks and a brass open-valve keystone, and Valve_* as its own node. No collider. Ruin and restored states are not modelled. v02 kept. Notes in reports/Art - Engine outline game model s0.md. Still waiting on the Coder's axis choice; re-check against the LD's v02 trays when they export.
- Lead (2026-12-02): the director approved a full WORKING grey box of the engine: all working parts of one face plus clearance volumes, mirrored x4. Systems writes the parts list and the LD models it. My job is the visual review before it goes to the Lead: the lever and dial are visible in all 3 cameras, the recess is lit, nothing hides a mouth. My outline (v03) and Gasket (v05) are its frame. Waiting for the LD's model.
- Re-checked outline v03 against the LD's trays v02 (renders FC_EO_trays_v02_{arch_close,game}_v03.png). Everything fits except the mouth arches, which doubled up: the LD's flat MouthArch/MouthValve panels hid my carved arch. I proposed the outline owns the arches and the LD drops those 4 nodes; waiting for the LD's OK. Flagged to the Lead for the Coder: the game ground needs holes under the basin pits. Gasket v06 is on hold until the director picks the new wall distance (about 2x farther).
- Outline v04 (GM fixes): PH_EngineOutline_s0_v04.fbx, 4,068 verts / 6,796 tris, 35 nodes. v03 kept.
  - A 0.5 m lip at the 0.6 m mark, then the chute floor slopes to -0.9. Step0 now runs from -1.0 m.
  - Deep faces get M_PH_IntakeDeep #34302D.
  - Valve is 0.56 m across at z 1.68.
  - FIXED: the light walls were a real bug: the FBX had no colours (node Base Color unset). Both scripts fixed; outline v04 re-exported with colours; Gasket v04/v05 still grey until v06.
  - Sent to the GM and the Lead; v04 section added to the outline notes.
- Sent Systems the flywheel numbers for parts list A8.
  - Ø 6.8 (relic 4.5 × 1.516), 0.8 thick, centre (0, o -7.5, y 4.5), 6 spokes, hub Ø 1.0, crank at y 4.5.
  - Corrected the reserve to a bay slot x ±3.5, o -7.0..-8.0, y 1.0..8.0.
  - The quarter-turn belt to the Casting Wheel needs the GM's pick.
  - My next outline version cuts the flywheel bay and the Casting Wheel slot once A7/A8 are final.
- Coder picked (b), world-aligned.
  - I told them the v05 wall is 48.5..49.5, and the Coder wrote 49..50; they must confirm.
  - Node names are face-qualified.
  - Seal_<face> + COL_Seal_<face> come in Gasket v06.
- Outline v05 DONE: Casting Wheel slot (x ±1.2, o -2..-7.1) and flywheel bay (x ±3.5, o -7..-8), both from y 1.0 up through step 1. The FBX colours are now sRGB, so the stone is no longer near-black. Checked with the LD's trays v03 (world-aligned; the LD dropped its mouth panels, so the outline owns the arches).
  - The GM picked a bevel shaft at 2:1 for the drive; the LD models it.
  - The Gasket export script got the same sRGB fix, ready for v06.
- Gasket v06 DONE (READING 1): PH_Gasket_s0_v06.fbx. Wall on row 73 (72.5..73.5), 8 × 57 tiles, port 25 m, court 147 m, colours, and Seal_<face> (rubble + COL_Seal) per face. v05 kept.
- Director locked frost O1 Blob. The next frost step uses the LD's blob rule.
- GM picked the drive: a brass ring gear on the flywheel's FRONT face near the rim, a pinion at (o -7.0, y 1.1) starting the shaft, and bevel at the Casting Wheel; the Casting Wheel turns slower overall. Relayed to Systems and the LD (grey box parts).
- GM changed the drive: it starts at the flywheel HUB (pinion bevel at (0, o -7.0, y 4.5)), the shaft runs to (+0.6, o -4.2, y 3.0), and a larger bevel sits on the Casting Wheel axle. The rim ring gear is detail only. Outline v05 slot clears it (checked); no change needed. Systems is sending the exact band.
- Coder confirmed: row 49 = 48.5..49.5 matches, the corner-gap knob is 4, COL_* is prefix-matched into hidden MeshColliders, the outline loader takes the highest version (v05). The Gasket stays pinned at v05 (knob gasket_model_ver) until v06 is committed. I told them to switch to 6 then.
- Frost step 5 DONE (Lead OK, builds the locked O1): PH_OrePatch_{Iron,Coal,Copper}_s0_v07.fbx + decal PNGs in GrandEngine/Assets/_Game/Art/Ore/. One per frozen ore type; frozen ore is only ever the ring-0 pair.
  - Pivot at the 5x2 foot centre, Frost empty to toggle on thaw, no colliders. 924 verts / 1,548 tris each; the ice is dense (flagged).
  - Card: reports/board/img/Art - Frost crust step 5 ore patches.png. Notes: reports/Art - Ore patch game model s0.md.
  - v05/v06 in Art/Ore are superseded (colours, PNG placement). My removal of them was blocked, so the Lead deletes them.
- Reviewed the LD's engine working grey box s0 v01: OK.
  - The reserve clash in Step0/Step1 does not reproduce on v05 (I re-ran their tri test). The only real hit is my COL_Engine box, which ignores the slots.
  - The ±12 ore mouth back tile really is in Step0. The LD picks widening the recess to ±12.5; Systems decides.
  - NEXT (needs the go): outline v06 = cut the slots (+ recesses) out of COL_Engine, plus the ±12.5 recess if Systems picks it. The lever/dial camera read waits for the lever part.
- LD final blob rule addition: nuggets stay inside the 1 m pad too. The decal's loose bits and scuff halo reached 1.18 m, so they are clipped. Ore patches are now v08 (same shape); the card is redone at v08. v05/v06/v07 in Art/Ore are superseded (the Lead deletes them).
- Outline v06: COL_Engine cut round the Casting Wheel slot + flywheel bay (checked with the LD's tri test, all 4 faces). The recess is NOT widened: the Lead and LD say hold until the trays card (trays move out of the outline).
- Gasket v07: the footing stops at ±12.5 at the port end (it overhung 5 cm into the port). v06 is kept.
- Reviewed the LD's drive parts (grey box v02): OK for stage 0. Notes: thicken the shaft (≥ 0.2 m, a bearing block midway) and give the bevels chunky teeth (8-12) so they read as gears from the factory view.
- Building state icons v01 for the UI Designer: GrandEngine/Assets/_Game/Art/UI/StateIcons/ICO_State_*_v01.png. Card: reports/board/img/Art - Building state icons v01.png. Script: tools/comfy/make_state_icons.py.
- HELD: the Pulpit lever box model (UI Designer's layout) until the tray redo is picked; the ring/shader for the dial shift window comes with it.
- Lead: outline go for collider cuts only (slots + mouth openings), no recess. Outline v07 = v06 + the 8 intake mouths cut out of COL_Engine (checked). The Lead keeps all versions (ore v05/v06 stay on disk, uncommitted). Lead committed ore v07; v08 (pad clip) is the one to use.
- Systems: tray redo A "the Lips" would make the face behind the trays solid, with arches and a hood (engine-brief/Systems - Intake trays out of the outline.md); only the plate bay x ±5 stays recessed. Outline work waits for the director's tray pick.
- Lead committed and pushed everything (ed96866). The frost card shows v08 (board v86). The icons went to the UI Designer. Old ore versions are kept on disk, out of the game. HOLD the lever box + recess until the director picks a tray shape.

## 2026-12-02 (late): coal v09, frozen-ground options, outline v08 (intake A)
- **Coal v09:** `PH_OrePatch_{Iron,Coal,Copper}_s0_v09.fbx`. Only the coal bed and rim are darker; the frost card was rebuilt with v09. The ore notes doc is updated.
- **Frozen ground (director's note on art-frost-s5):** options A/B/C, with B as my lean. Doc: `reports/Art - Frozen ground options v01.md`; card: `reports/board/img/Art - Frozen ground options v01.png`. Systems and the LD were asked; their reads are pending and go into the doc.
- **Outline v08:**
  - The recess is now only the plate bay (±5).
  - The Lips mouths are at ±11.5/±13.5 in the outer face, with a hood brow per side.
  - COL_Engine is solid behind the trays, with 16 mouth cuts.
  - Section v08 in the outline doc.
  - The LD needs to re-run the grey box clash with v08 and its new trays.
- **Pulpit lever box (UI ask 2):** still held. Ask the Lead whether the trays-out pick moves the Pulpit.
- Nothing committed (the Lead commits).
- **Lead (late):** outline v07 committed (28fbaa1); Coder and LD use v07 for now; v08 waits for the new trays. UI OK'd the state icons. For a later icon v02 only: NoInput has about 330 px of #343A44, a bit darker than the plate fill #3A3F46. It's barely visible, so leave it for now.
- **Frost options v02:** Systems + LD reads folded in (B = the power field; melts from the face). The card is `Art - Frozen ground options v02.png`, and the doc has a Reads section. Open for the GM/Systems: ring 1's spread vs B.
- **Outline v09:** the hood is ≤ 1.80 (LD rule); it otherwise equals v08, so use v09. The LD trays v04 (2 m out pits) are in. The LD should clash-check v09 + trays v04; then the Coder can switch.
- **Pulpit lever box v01 (Lead: "Start the lever box"):** `PH_LeverBox_s0_v01.fbx` (2,060 verts / 3,512 tris, 43 nodes) as a 45° lectern with the UI layout on the face. Every moving part is its own node with a pivot. The lever is a floor throw in a brass quadrant (not a side arm, to avoid the slot-machine look). Doc: `reports/Art - Lever box game model s0.md`; card: `reports/board/img/Art - Pulpit lever box v01.png`. **Placement is HELD** until Systems confirms the stairs; the Pulpit stays at x ±2, top 3.9. Old drafts are in $TMP and were never shared.
- **NEXT:** when the LD's v06 layout (P2 shelf) lands, build outline v10 with the plate bay (x ±5) filled solid. The slot and flywheel bay stay, and so do the COL cuts. An LD hood-flush answer is still open (`--hoodpj 0` would mean a new version).
- **LD (2026-12-02):** outline v09 + trays v04 + Gasket v07 give 0 clashes (grey box v05c). The hood brow stays at o 0..0.3 (no flush version needed). The Coder can switch to v09. The hood question is closed.
- **Systems (2026-12-02):** (1) Ring-1 patches in a sealed quarter's frost: "call them a reward; no clamp". This conflicts with the Lead's settled ring-1 ±45° clamp, so I asked the Lead; the frost card v02 stays as it is until the Lead answers. (2) P2: fill the plate bay in the next outline (shelf x ±4.5, o 0..2). The stair slot in steps 0/1 (x ±2..8.5, o −1.55..0, open to the sky) is HELD until the Lead locks the deck and Systems sends the final numbers. Outline v10 = the bay filled, after the LD's v06 layout.
- **Lead (2026-12-02):** lever box v01 is committed; the UI Designer is reviewing it and the Coder knows. Outline v10 heads-up:
  - The team recommends deck D-in (the director hasn't answered). If it's picked, the deck goes into the face with the GM's bronze "Inspection Port" grate in its centre.
  - Either way, COL_Engine (solid to 3.0 m) gets cut under the whole stair flight, the landing and the deck. The stair slot is x ±4.6..8.5, from the ground to 2.2 m.
  - v10 = the plate bay filled + these cuts. WAIT for the LD's v06 and the deck pick. The ring-1 clamp question to the Lead is still open.
- **Systems (final v10 numbers, 2026-12-02):** the ring-1 ±45° clamp stands (frost v02 is final; the "no clamp" note is withdrawn).
  - Slot: x ±4.6..8.5, o −1.55..0, from the ground to 2.2 m (the top of step 0), open to the sky.
  - COL_Engine cut: x ±2..8.5, o −1.55..0, up to 3.0.
  - If D-in: the deck at x ±2, o −2.25..0, top 3.9; the COL cut goes to o −2.25 there; bronze Inspection Port grate at x ±1.2.
  - If D-balcony: no extra cut.
  - Systems says the slot can be cut now, but the Lead said wait for the LD's v06 + the deck pick, so I'm HOLDING v10 (the Lead's call wins).
- **Lead (2026-12-02):**
  - **Deck D-in is LOCKED:** the deck goes into the face with the bronze Inspection Port grate, and the lever moves 1.65 m in. The lever box model stays; only its placement moves.
  - **Outline v10:** stair slot + deck in the face + plate bay filled + COL cuts, built from the LD's v06 (not in yet).
  - **Frozen ground = Revise (radial heat from the south face).** Frost v03 card: `Art - Frozen ground heat v03.png`; script `tools/comfy/make_frost_heat_radial.py`; doc section v03. Asked Systems + LD: does the build area follow the circles, and what grows the radius? Their reads go into the doc.
- **Lead:** frost v02 is superseded by the radial redo (heat v03). Ring placement is Systems' call, and Systems' latest is the ±45° clamp (the "no clamp" note was withdrawn). I told the Lead the messages crossed. Either way, ring-1 patches show frosted until the heat reaches them. The Coder has the go for outline v09 + trays v04. v10 starts when the LD's v06 lands.
- **Outline v10 built (the Lead said go without waiting for the LD's v06):** `PH_EngineOutline_s0_v10.fbx`, with the plate bay filled, stair slots x ±4.6..8.5 / o −1.55 from the ground through 2.2, and a COL roof cut x ±8.5 / o −2.25, 2.2..3.0. The ray point test passed on all 4 faces. The doc has a v10 section. The question about the grate over the Casting Wheel (the slot starts at o 2.0) is with the LD and Systems. The LD's clash run confirms next.
- **UI notes on lever box v01 (for v02, not urgent):** (1) Dial_Red is fixed, but the game's red zone moves (e.RedStart/RedEnd), so the Dial_Ring shader should draw the red from a red-start input, and Dial_Red goes away or becomes a full arc the shader trims. (2) Glyphs: the box glyph is the brass plus on the front; the lever glyph goes on the quadrant; 4 plates go by the fuel glass, the ratio drum, the bars drum and under the dial. Do both in the decal pass. The UI OK'd v01.
- **Outline v11 (Lead: the deck is 2.0 deep):** `PH_EngineOutline_s0_v11.fbx` = v10 with the COL roof cut at o −2.0. The point test passed. v10 is kept. Use v11.
- **Frost heat v04, the FINAL sheet:** `Art - Frozen ground heat v04.png`. It uses Systems' mechanic (centre circle, R 46 + 10/stage, cut to the open quarters, 2 m/s roll-out) and the LD's rules (soft look inside R). The doc has a v04 section. Sent to the Lead to post.
- **Director approved lever box v01** (art-leverbox-v01, locked 7f65ed1). The v02 decal pass is still planned: the red zone driven by the shader, and the glyph plates. Placement waits on the LD's re-place.
- **Heat vs wall v05 (director: "build area = heat area, a bit bigger than the wall"):** two cards. `Art - Heat and the wall v05.png` has Systems' A/B/C; `..._v05_locked.png` has the Lead's lock (46 + 10). I asked the Lead which one goes to the board, because the lock and Systems' pick (B, +15) differ. New tools: heat_frost_lib.py, render_heat_eye.py, make_frost_heat_wall_v05.py.
- **Lead:** no wall-option sheet is needed (the director said "Agree. Start small"; the heat passes the wall at stage 3, matching v04). The v05 cards are made but not for the board; they're kept on disk as reference, and the helper tools stay. The v04 sheet is on the board as art-frozen-ground.
- **Lead + Systems:** heat look approved (art-frozen-ground yes; director: "make sure it reach some ore in the begining too"). The lock is Systems B with **base 50**: R = 50 + 15 a stage = 50/65/80/95/110 (Lead 95bb659). Frost = no power and no building, except walls on the Gasket footing.
- **Lever box placement (the LD's v06b):** Art read OK, sent to the LD. The root is at a 0, o −1.45, z 3.9, turned 180°, so the boss comes out at o −1.55, z 4.06, matching fd95b0a. The full grey box v07 review is still to do when it lands in git.
- **Heat build reference v05 (not a card):** `reports/board/img/Art - Heat build reference v05.png`, made by `tools/comfy/make_heat_build_ref_v05.py`; renders are in `ArtSource/Environment/FrostCrust/renders/heat_build_ref_v05/`. It shows stages 0–4 at R 50..110 from the top, eye views at stages 0 and 2, and v04's first fire + east-face front. The older v05 cards (+10 / A/B/C) are kept.
- **Frost mask shader plan v01:** `reports/Art - Frost mask shader plan v01.md`. It's an HLSL ground shader plus a shared Heat.hlsl, driven by per-face R globals from the Coder's Heat.cs (not Power.Covers). The 3 m blend and the noise sit inside R only; warmth tints the inside. It's waiting on the Lead's OK, with 2 questions: keep the build grid, and the Resources/Frost path.
- **Grey box v07 (85b0005):** Art OK sent to the LD and the Lead, with one nit: panel 3 is a front view, not a plan.
- **v05 _locked (+10) sheet:** marked SUPERSEDED in the frozen-ground doc, which now points to the build reference (R 50..110).
- **Outline v12:** the Casting Wheel notch (x ±1.2, o −2.0..0, z 1.3..2.2+), cut in both Step0 and COL. The point test passed on all 4 faces. `PH_EngineOutline_s0_v12.fbx`, with a doc section. The Coder can switch from v11.
- **Next:** the frost-mask shader, once the Lead OKs the plan v01.
- **Frost-ground shader v01 is BUILT** in `Assets/_Game/Art/Shaders/Frost/` (Heat.hlsl, FrostGround.shader, M_FrostGround_v01.mat, 3 textures at 128 px). The Lead OK'd it with one heat source: the Coder's radial Power field sets `_HeatR/_HeatCentre/_HeatWarmth/_HeatBuild`.
  - It compiles clean in the running editor, and the mask shape is verified in an off-screen render. Colour is not judged yet (the scene was dark).
  - The FrostPreview.cs slider driver is parked in tools/unity (the editor was in Play Mode).
  - Waiting on the Coder: the interface OK and the wiring. See the "Built v01" section of the plan doc.
- **LD:** the outline v12 clash check is 0 (grey box v07b) and the notch opens cleanly under the grate (render: ArtSource/Environment/EngineGreyBox/renders/LB_place_iso_SW_v07b.png). Panel 3 was in fact a plan view, and the LD relabelled it.
- **Coder:** OK on the global names. The material is now Resources/Frost/M_FrostGround.mat (moved, same GUID), and FrostPreview.cs is in Art/Shaders/Frost. It compiled clean, and Resources.Load works. The radial field is the Coder's next job after P2; then judge the colour in the lit game.
- **Lead rule (2026-12-02):** Art doesn't put files into GrandEngine/Assets and doesn't drive the Unity editor; that's the Coder's workspace. Checks go to the Coder as scripts, or the Lead schedules a slot. Shader v01 is committed. Next: judge colour once the Coder wires the radial field.
- **Lever box v02 built (2026-12-02):** the FBX + blend are in ArtSource/Props/LeverBox; the textures + LB_DialBand.shader are in tools/unity/LeverBox; the sheet is reports/board/img/Art - Lever box v02 glyphs and red zone.png. Doc section "v02" is in reports/Art - Lever box game model s0.md. The glyph preview went to the Lead for the UI Designer's line-style check; if it asks for changes, make T_LB_Glyphs_v03 (never overwrite). Still open: the frost colour check from the Coder's Play captures (ArtSource/Environment/FrostCrust/renders/frost_shader_v01/ingame/).
- **Frost in-game check (2026-12-02):** the Coder's 7 captures read well. Sent material numbers: _GridDark 0.28, _LineWidth 0.5, _WarmTintAmt 0.35, _FrostTile 7, _FrostGloss 0.2. Asked about a white or pale-yellow ring on the heat edge that shows even with build mode off. My shader line is orange and build-only, so the ring is probably an old LineRenderer of the Coder's; asked it to hide the ring if so.
- **Lever box glyphs v03:** the UI check found that 3 glyphs broke the GM Lexicon. Redrawn as T_LB_Glyphs_v03 (tools/comfy/make_leverbox_decals_v03.py):
  - fuel → the open-valve mark;
  - bars → the plus in a ring;
  - lever → the four-stroke glyph with the power panel filled.
  The cells are the same, so the v02 FBX UVs still fit. Sent to the GM to check. After the GM's OK: the v03 renders + sheet (the v02 sheet is superseded; don't put it on the board).
- **Glyphs v04 = final for the card:** the GM's OK, with the four-stroke read clockwise (power bottom right); the gears are the Reckoner's mark. Sheet: reports/board/img/Art - Lever box glyphs v04 and red zone.png. make_board_visuals.sym_glyph is fixed to the clockwise order (old board images were not regenerated). v03 is superseded.
- **Inspection Port v01 (2026-12-02, the Lead's go):** ArtSource/Props/InspectionPort/PH_InspectionPort_s0_v01.fbx + blend + 3 renders; doc: reports/Art - Inspection Port game model s0.md. It has a solid pad under the lever box (back metre) and the clockwise four-stroke glyph in a 16-tick ring in the front metre, with slats round it. Sent to the Lead, the LD (it replaces PulpitGrate) and the GM (look check).
- **The GM OK'd Inspection Port v01.** The power panel stays solid. If the gate is hidden in the iso, widen the other 3 panels and never pierce power. Still waiting on the LD's clash answer.

- 2026-12-02: Inspection Port card prep. make_inspection_port_s0.py got a `--renders-only` card mode (no export or blend save, no normal shots). It wrote IP_card_master_v01.png and IP_card_iso_v01.png; both checked and both read well (glyph clockwise from the Master's spot, lever box on the pad). The sheet script tools/comfy/make_inspection_port_sheet_v01.py is written but NOT run. Per the Lead, run it only after the LD's OK (no clashes); then send `reports/board/img/Art - Inspection Port v01.png` to the Lead with the commit list. The LD's answer is still pending.
- **The LD OK'd Inspection Port v01:** 0 clashes; it is placed at InspectionPort_root; keep the outer 6 cm rim solid (rail posts stand on it). The card sheet is built (reports/board/img/Art - Inspection Port v01.png) and sent to the Lead to post.
- Inspection Port sheet committed as 64c93e6; on the board as card art-inspection-port-v01. Waiting for the director's answer (via the Lead).
- Coder: the frost material values are set and the white ring is gone (it was the heat-field lines; knob heat_lines_on_frost 0). Lever box v02 + glyphs v04 import clean (Point-filter digits, the drums read right). Inspection Port v01 is on all 4 deck roots. Frost loop closed; no new captures to check.
- **Frost ground v02 (Lead: heat = build area):** tools/unity/Frost/Heat.hlsl + FrostGround.shader. FrostFromS = 0 inside the line; the crust fades in OUTSIDE over _FrostBlend 0.6 m plus an outward wobble of 0.8 m. Sent to the Coder to place and set; waiting for the captures (build mode on and off).
- Frost v02 is in the game (Coder): warm to the orange line; the crust fringe sits outside. Captures 3_ and 3b_ in reports/playtest/morning-2026-12-02/ checked and sent to the Lead. Frost item closed.
- **Rule 9 (director, via the Lead):** no cross-department talk or reviews unless the director asks or it is engine-level gameplay design. Report to the Lead only.
- **Frost edge v03 (director: edge too sharp):** tools/unity/Frost/v03/Heat.hlsl + FrostGround.shader. Still 0 frost inside the line. Outside: blob wobble 1.5 m, then a linear fade over _FrostBlend 8 m, dissolved by a finer noise (_EdgeNoise 0.45, _EdgeNoiseTile 3, the same noise texture turned 30°); the fringe stays wet-dark (damp = 1 outside). Tried a smoothstep (hard patch edges) and fringe damp 0.5 (a step at the line); both rejected. Before/after: reports/board/img/Art - Frost edge v02 vs v03.png (script tools/comfy/make_frost_edge_preview_v03.py; FROST_PREVIEW_OUT env redirects the output for try-outs). Sent to the Lead, who passes it to the Coder; waiting for in-game captures.
- **2026-12-15 PAUSED (director: tokens to code until his valley walk):** fire maker texture = v16cs ACCEPTED (G/tex_v16cs, v16cs/stoker_G_v16cs.fbx); sheen rule (grade_proc 'sheen' block: every light area explains itself, matte forge scale, crisp wear, ash on ledges only) holds for every later model. BAKE-1 stopped; bake files kept (G/tex_v16cb, v16cb, stoker_G_v16c_high3.blend; tools bake16cb.py, combine16cb.py, hi16c_p3.py; lowd.py = unused v16d low). On resume: bring back the pale worn edge on the grille spokes only (v16cs); then PACK-V15b with the sheen rule. Do not start before the Lead says.
