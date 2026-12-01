# Art - handover (2026-12-01)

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
