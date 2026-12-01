# Art - Universe first look plan (work list #18)

Art Director and Grand Mechanist, 2026-12-01. Lore source: `reports/Mechanist - Lore whole picture v0.md` (the map and timeline are in `reports/board/img/`). Board card: **art-first-look**.
The director asked for a ComfyUI workflow and 1–2 test pictures of the universe. The look must stay low poly, with realistic but low-resolution textures, like a PlayStation game.

## 1. Two scenes (GM's pick)
One near scene and one far scene; together they tell the whole story.
1. **Home: "The Waking Engine at dusk".** The heart of the game: the warm machine you tend in a cold, dead world.
2. **Wilds: "The bore-temple circle".** The past: what the Ancients built, what broke, and the threat on the horizon.

## 2. Must be true in both
- **Cold world, rare warmth.** Blue-grey dusk and frost-pale ground. The only warm light is engine fire (mouths, flames, glowing nests), because the god stalled.
- **The Last Exhaust:** a low, dense wall of grey-brown smoke on the horizon, not a storm.
- **Shape language:**
  - circles and plus signs are holy and old;
  - boxes and bolted plates are the player's builds;
  - spikes and lopsided shapes are enemies.
- **Materials:** forged steel and pale stone, never near-black. The Ancients' work does not rust.
- **Style C** on all Ancient work: rows of 4 carved dots and notch rings like dial faces.
- **Avoid:**
  - Latin text, skulls and Gothic candles (40k);
  - chrome and hot rods (Mad Max);
  - Greek columns, sci-fi panels, readable words.

## 3. Scene briefs
**Home** (3/4 view from about 10 m up):
- The Waking Engine: a plus of four engine blocks with vertical cylinders, spoked flywheels, exhaust towers with flame lips, and a light beam rising from the centre pit. It stays generic until the director picks the relic.
- Small, crude player builds beside it, new and dented: box furnaces, a drill, a belt and a chest.
- Two or three small domed shrines with a dot row over the door.
- A shallow crater, the smoke wall far off, and one small figure at the lever box for scale.

**Wilds** (wide, eye level):
- A circle of 8 bore towers (round, domed like piston crowns) around a dead, cold small engine. One tower is broken in half.
- Dot rows over the doors, with one row faintly lit (the god stirring).
- A crater with a dark meltwater pool, and a Siphon nest of heaped scrap with an orange glow inside on its rim.
- 2–3 small Siphons. Art kept the committed #12 silhouette (four thin legs, rust-red body, small lantern) and gave them scrap bundles on their backs.
- The lantern holds stolen fire, their one small light (GM). This sets up the Blowlamp, which raises its flame to call a wave. Keep it dimmer and smaller than the nest glow, so the engine and the nests stay the big warm lights.
- The smoke wall close on the horizon.

## 4. How the pictures are made (the workflow)
1. **Grey box in Blender** (`tools/blender/make_firstlook.py`): our real shapes, already lit to the cold-dusk rule with warm point lights at the fires. This takes about an hour per new scene.
2. **ComfyUI paint-over** (`tools/comfy/comfy_paint.py`):
   - The grey box is encoded and partly re-noised, then painted to the prompt.
   - Settings: shift 2, strength 0.5–0.65, 30 steps, 18–38 s per picture on this PC.
   - Lower strength keeps our shapes; higher strength adds detail but drifts.
   - Several seeds are run and the best one is picked.
3. **Console look** (`tools/blender/make_console_look.py`): the same picture shown two ways with sharp pixels.
   - **PS2:** 500 × 282, full colour, shown ×2.
   - **PS1:** 250 × 141, 15-bit colour with ordered dither, shown ×4. PS1 texture warp and vertex wobble can't show in a still; they would be in-engine effects.
4. Every picture is saved with its prompt and settings (the `.json` beside each output in `ArtSource/Concept/FirstLook/comfy/`). Nothing is overwritten.

**Prompts** (full text in `ArtSource/Concept/FirstLook/comfy/*.txt`):
- They start with: "A screenshot from a PlayStation 2 era 3D video game from 2003…".
- Then comes the scene from section 3.
- They end with: "Low poly models with hard edges, small low-resolution realistic textures… the only warm light is the orange engine fire; everything else is cold blue-grey."
- Negative prompt: the GM's avoid list, plus "high poly, photoreal 4k, glossy modern render, rust".

## 5. What's on this PC (ComfyUI check)
- ComfyUI 0.21.1 (desktop install, `Documents/ComfyUI`), PyTorch 2.10 + CUDA 13. GPU: RTX 5060 Ti, 16 GB. RAM: 32 GB.
- The desktop app starts the server for you. Art can also start it headless on port 8188 with the desktop app's own launch arguments, which is what Art did here.
- **Models installed:**
  - Wan 2.2 TI2V 5B, a **video** model, used here as a single frame;
  - the umt5-xxl text encoder;
  - the Wan 2.2 VAE.
  There is no still-image model and no ControlNet model. No custom nodes.
- **Honest result:**
  - Wan 5B can do a paint-over, and the PS2-era flat look suits it.
  - But it holds small detail poorly: the dot rows are faint, the broken tower became a fallen top, and the crater pool is weak.
  - Above strength 0.6, it moves things.
- **What would make it much better** (needs a download, so the Lead asks the director first):
  - a still-image model such as SDXL (about 7 GB), Flux.1-dev fp8 (about 12 GB) or Qwen-Image;
  - plus a depth or line ControlNet (1–3 GB), so our grey box locks the shapes while the model paints at full strength.
  This is the standard "grey box → ControlNet" path; Art estimates a big gain in detail and shape hold.

## 6. PS1 or PS2?
- The locked style (memory and the Style Guide) is **PS2**: 128 px realistic textures, forged steel, not near-black. This time the director said "PlayStation 1".
- They look different (see the "PS2 vs PS1" pictures):
  - **PS1** is chunkier and noisier: 15-bit colour with dither, half the resolution, wobbly textures in motion. More retro and grungier, and harder to read in a big swarm fight.
  - **PS2** keeps the same low-poly shapes and low-res textures, but the picture is cleaner and readable at a distance.
- **Art's suggestion:** PS2 for the game (readability in swarms), with an optional PS1 filter later as a fun setting. The director decides.

## 7. Next steps (if approved)
1. The GM checks the pictures for lore truth (section 8).
2. With the download OK: add a still-image model and a ControlNet, then redo both scenes at full detail.
3. Then 1–2 more scenes per region from the map (Outskirts flywheel plaza, the Deep, the Last Exhaust), using the same grey box → paint-over → console-look steps.
4. These are concept pictures only. In-game assets stay hand-built to the PS2 (or PS1) style.

## 8. Lore truth (GM)
GM check of the v01 PS2 pictures, 2026-12-01.

**What holds:**
- Both pictures: the world is cold and the only warmth is engine fire.
- Wilds: the smoke wall reads as the Last Exhaust, and the nest is the brightest warm thing in the scene.
- Home: the exhaust towers' flame lips read as 4 per tower.
- The player figure and builds are small next to the Ancients' work.

**Fix in v02, Home:**
1. The engine reads as a fortress with a cannon. It must read as an ENGINE: long straight blocks, a row of 4 cylinder heads along each top, and glowing mouths along the sides. Nothing angled up like a barrel.
2. The shrines must be round with domed tops (style A), with a dot row over the door. Boxes mean player builds.
3. Add the low grey-brown smoke wall far off; today the horizon shows mountains.
4. Flywheels: spoked, with barring holes in the rim. Real iron, not carved discs.

**Fix in v02, Wilds:**
1. It reads as a row. Raise the camera 3–5 m, or show towers behind the far side, so the ring and its empty centre show.
2. Add the dead small engine in the centre.
3. No ball finials. Make the domes flatter, like a piston crown, and keep the 2–3 grooved bands (piston rings).
4. Put the nest on a crater rim with a dark pool: it sits over a burst cylinder.

**Small:**
- One large lit dot row over a door in each scene.
- The snow-white ground can stay (the world has cooled).

**Order:** v02 waits for the style calibration (#19, "how real is our PS2?"), and for a still-image model + ControlNet if the director OKs the download.
