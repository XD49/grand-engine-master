# World Book 7b: How Art makes pictures (Blender + ComfyUI workflow)
**Lead:** Art (Office Art Director). Draft, 2026-12-02. Written so any Art seat (or a human artist later) can make the next picture the same way.
Tags: **Locked** / **PROPOSED** / **DRAFT** / **GAP**.

**Picture:** `reports/board/img/Art - Ch7b how Art makes pictures v01.png`. It shows the real ch 1 key image job, step by step. Script: `tools/art2d/draw_ch7b_workflow_v01.py`.

## 1. Rules that never bend (Locked)
- **Concept art method** (art-concept): quick pictures for mood; once a shape matters, **grey box first, then paint over it**. A human artist later for key art.
- **AI pictures are references only.** They never become a game asset, and they never invent a shape the grey box doesn't have.
- **Renders:** Eevee with ray tracing. Workbench is fine for a grey box check. **Never Cycles**, except to bake textures.
- **Visual decisions are shown, never only told:** every card has a picture or mockup.
- **Keep every version:** v01, v02, … A fix is a new version; nothing is overwritten.
- **Never write into `GrandEngine/Assets`; never drive the Unity editor.** The Coder imports.
- **Ask the director before any download** (models, fonts, photos, tools).

## 2. Which route for which picture
| Picture | Route | GPU |
|---|---|---|
| Rules, plans, diagrams, line-ups, swatches, silhouettes | **2D only**: a Pillow script in `tools/art2d/` | no |
| Shape check, grey box review | Blender **Workbench** | yes, short |
| A real look (materials, light, a stage 1+ model for a card) | Blender **Eevee + ray tracing** | yes |
| Mood or key art over our shapes | **Eevee base + depth → ComfyUI** (SDXL + depth ControlNet) | yes, one job |
| Baking a dirt or light map | Blender **Cycles bake only** | yes |
| A texture tile | photo → grade → paint → 128 px → 16 colours | no |

Default to 2D. Go to the GPU only when the picture needs real light or real material, and only with a clearance.

## 3. The paint-over route, step by step (the ch 1 key image)
1. **Grey box.** Open LD's or Art's own `.blend` (here `ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v08.blend`). Never save over it: the script saves a copy under `ArtSource/KeyArt/<chN>_<subject>/`.
2. **Eevee base render** (`tools/blender/make_keyimage_<chN>_vNN.py`).
   - Hide helper collections (Volumes); add only palette lights (fire `#FF7A2E` point lights in the mouths) and the palette sky ramp (dusk top `#48556E`, horizon `#A97B63`).
   - `scene.render.engine = "BLENDER_EEVEE"`, `scene.eevee.use_raytracing = True`, 64 samples, view transform AgX.
   - Headless: `blender.exe -b --factory-startup --python <script>`.
   - Out: `KA_<chN>_<subject>_base_vNN.png` + the `.blend` copy.
3. **Depth pass**, same camera (`make_keyimage_<chN>_depth_vNN.py`): an emission material from View Z, mapped near → white, far → dark (15–260 m for the ch 1 shot). Out: `KA_..._depth_vNN.png`.
4. **Close Blender. Then** start ComfyUI (never both open).
   - Script: `tools/comfy/comfy_sdxl_cn_v02.py` (API calls to the local server at 127.0.0.1:8188).
   - Inputs: the base as the init image, the depth as the ControlNet image, the prompt from `prompt_<chN>_<subject>_vNN.txt`.
   - Settings that worked (ch 1 v02): **RealVisXL V5.0 fp16 + controlnet-depth-sdxl-1.0 fp16, strength 0.6, end 0.7, denoise 0.78, cfg 5.5, 30 steps, 2 seeds (11, 23)**. SDXL base at denoise 0.62 came out too flat (v01, kept).
   - Prompt rules: say "PlayStation 2 era, low poly, painted low resolution textures", name our palette (pale stone, cast iron, bronze, orange furnace glow, brown smoke band) and our shapes. The negative list keeps out skulls, gothic, letters, chrome, sci-fi, neon, photoreal, black robes.
   - Out: `paint/KA_..._paint_vNN_s<seed>.png`, each with a `.json` holding every setting.
5. **Close ComfyUI.** Send "GPU free" with the file list.
6. **Compose and mark up** (2D, no GPU; `tools/art2d/compose_<thing>_vNN.py`). Put the pick beside the base and write what still breaks in plain words. Breaks go back to step 1 or 2 (move a light, fix a shape), **never into more AI rolls**.

## 4. The model route (a stage 1 creature or prop, e.g. the Glowplug s1)
1. Start from the stage 0 grey box (`PH_<Asset>_s0_vNN.blend`); keep its pivots and names.
2. Model up to stage 1 density (2 v/m on curves; creatures 4 v/m), UVs at 64 px/m.
3. Materials from the PS2 method (ch 7 §4): photo tile → graded → 16 colours → point filter; bake the dirt map (Cycles **bake** only).
4. A sheet script (`tools/blender/make_<asset>_sheet_s1_vNN.py`) renders fixed views with Eevee: ortho side on a 1 m grid next to the Master, the game iso camera, the third-person camera, and the palette states the card needs (deep night if it carries light).
5. Compose the card sheet in 2D (`tools/art2d/compose_<asset>_sheet_s1_vNN.py`) with swatches and a 64 px/m texture crop.

## 5. File and version names (Locked in Style Guide v0 §6; key art PROPOSED here)
```
ArtSource/<Category>/<Asset>/PH_<Asset>_s<stage>_v<NN>.blend
    renders/<Asset>_s<stage>_v<NN>_<view>.png
    tex/T_<Material>_<map>_<px>.png        maps: albedo normal rough emit mask
ArtSource/KeyArt/<chN>_<subject>/KA_<chN>_<subject>_v<NN>.blend     (PROPOSED)
    KA_..._base_v<NN>.png  KA_..._depth_v<NN>.png
    paint/KA_..._paint_v<NN>_s<seed>.png + .json
    prompt_<chN>_<subject>_v<NN>.txt
tools/blender/…_v<NN>.py   tools/comfy/…_v<NN>.py   tools/art2d/…_v<NN>.py
reports/board/img/Art - <Subject> v<NN>.png       (1000–2000 px; cards need ~1000 px)
```
- Categories: `Relic`, `Buildings`, `Characters`, `Creatures`, `Props`, `Culture`, `FX`, `UI`, `KeyArt` (new, PROPOSED), `Environment`.
- A fix = a new vNN; a new stage = a new sNN. After the director approves, `PH_` is dropped (`<Asset>_final_v01.blend`).
- The script that made a picture is kept next to it, so any picture can be made again.
- Each asset folder keeps a `log.md`: one line per version (date, stage, verts, tris, density, texel density, what changed).
- `.blend1` backups are not versions.

## 6. GPU rules (one 8 GB card, shared)
1. Only with a clearance from the XD49 lead, inside its window.
2. One GPU job at a time. **Never Blender and ComfyUI together.**
3. Eevee + ray tracing, or Workbench for grey box. Never Cycles to render.
4. ComfyUI uses only models already on `D:\ComfyUI-models` (checkpoints RealVisXL V5.0 fp16, SDXL base 1.0, flux1-schnell fp8; ControlNet depth SDXL fp16). No downloads.
5. Close Blender and ComfyUI after each job and send "GPU free" with the file list.
6. "PAUSE GPU" = stop at the next safe point and close both at once.
7. Never open or save anything under `D:\XD49\`.

### Starting ComfyUI headless (this PC)
The desktop app's server is started by hand so no package is installed:
```
<Documents>\ComfyUI\.venv\Scripts\python.exe <ComfyUI app>\resources\ComfyUI\main.py
  --listen 127.0.0.1 --port 8188
  --base-directory <Documents>\ComfyUI  --user-directory …\user
  --input-directory …\input  --output-directory …\output
  --front-end-root <ComfyUI app>\resources\ComfyUI\web_custom_versions\desktop_app
  --extra-model-paths-config <AppData>\Roaming\ComfyUI\extra_models_config.yaml
```
Run it in the background, wait for the port, send jobs with the script, then stop the process.

## 7. GAPS
1. **No union ControlNet** on D: (only depth). Line or edge locks would need a download: ask the director first.
2. **Paint-overs drift on small parts** (the ch 1 figure came out black, not yellow). Small story parts must be big in frame or added in the 2D compose step, marked as such.
3. **`tools/blender/art_audit.py`** (the density audit script) is still not written; the numbers in `log.md` are by hand until it is.
4. **The `KeyArt` category** is new here and needs the Lead's OK to join the Style Guide list.
