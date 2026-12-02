"""World Book ch 7b (How Art makes pictures), sheet v01. Office Art Director, 2026-12-02. Pillow only, no GPU.
Row 1: the real ch 1 key image job, step by step (grey box -> Eevee base -> depth -> ComfyUI paint -> pick).
Row 2: which picture gets which route | file names | GPU rules.
Run: python tools/art2d/draw_ch7b_workflow_v01.py
"""
import os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
IMG = os.path.join(ROOT, "reports", "board", "img")
OUT = os.path.join(IMG, "Art - Ch7b how Art makes pictures v01.png")
if os.path.exists(OUT): sys.exit("exists, bump the version")
KA = os.path.join(ROOT, "ArtSource", "KeyArt", "ch1_home_dusk")
W, H = 2000, 1500
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY, BLUE, RED = (242, 166, 70), (236, 236, 236), (160, 160, 160), (120, 200, 255), (255, 110, 90)

d.text((24, 14), "World Book ch 7b: how Art makes pictures, sheet v01", font=F(32, True), fill=ORANGE)
d.text((24, 54), "Shown on the real ch 1 key image job (2026-12-02). AI paint-overs are references only; the grey box decides every shape.", font=F(16), fill=GREY)

# ---------- row 1: the five steps ----------
STEPS = [(os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders", "PRES_v07_south_iso.png"), "1  Grey box (LD / Art)", "Blender, our real shapes.\nWorkbench OK for a check.\nLD_EngineGB_..._v08.blend"),
         (os.path.join(KA, "KA_ch1_home_dusk_base_v04.png"), "2  Eevee base render", "Eevee + ray tracing, 64 samples,\nAgX. Palette lights + sky.\nKA_<subject>_base_v04.png"),
         (os.path.join(KA, "KA_ch1_home_dusk_depth_v04.png"), "3  Depth pass", "Same camera, emission depth\n(View Z, 15-260 m).\nKA_<subject>_depth_v04.png"),
         (os.path.join(KA, "paint", "KA_ch1_home_dusk_paint_v01_s11.png"), "4a  Paint v01 (too flat)", "SDXL base, denoise 0.62.\nKept, never overwritten.\n..._paint_v01_s11.png + .json"),
         (os.path.join(KA, "paint", "KA_ch1_home_dusk_paint_v02_s11.png"), "4b  Paint v02 (picked)", "RealVisXL + depth CN 0.6/0.7,\ndenoise 0.78, cfg 5.5, seed 11.\n..._paint_v02_s11.png + .json")]
tw, th = 372, 240
for i, (p, t, sub) in enumerate(STEPS):
    x = 24 + i * (tw + 14); y = 100
    d.rectangle((x, y, x + tw, y + th), fill=(20, 20, 22))
    if os.path.exists(p):
        im = Image.open(p).convert("RGB"); im.thumbnail((tw, th)); img.paste(im, (x + (tw - im.size[0]) // 2, y + (th - im.size[1]) // 2)); d = ImageDraw.Draw(img)
    else:
        d.text((x + 10, y + 10), "missing: " + os.path.basename(p), font=F(13), fill=RED)
    d.text((x, y + th + 8), t, font=F(18, True), fill=ORANGE)
    d.multiline_text((x, y + th + 34), sub, font=F(14), fill=WHITE, spacing=3)
    if i < 4: d.text((x + tw + 1, y + th // 2 - 14), ">", font=F(24, True), fill=ORANGE)
d.multiline_text((24, 452), "5  Compose + mark up (Pillow, no GPU): the pick goes on a board sheet with the base beside it and what still breaks, in plain words.\n    Here: the glow comes from the stair not the mouths, the figure is black not yellow, a post blocks the face. Those go back to step 1/2, never get fixed by more AI.",
                 font=F(15), fill=WHITE, spacing=4)

# ---------- row 2 left: routes ----------
Y2 = 530
d.text((24, Y2), "Which route for which picture", font=F(20, True), fill=ORANGE)
ROUTES = [("Rules, plans, diagrams, line-ups,\nswatches, silhouettes", "2D only (Pillow script)", "no GPU", "ch 2-7 sheets"),
          ("A shape check, a grey box review", "Blender Workbench", "GPU, short", "grey box v08"),
          ("A real look: materials, light, a model\nfor a card (stage 1+)", "Blender Eevee + ray tracing", "GPU", "Glowplug s1"),
          ("Mood / key art over OUR shapes", "Eevee base + depth -> ComfyUI\nSDXL + depth ControlNet", "GPU, 1 job", "ch 1 key image"),
          ("Baking a dirt or light map", "Blender Cycles BAKE only", "GPU", "PS2 round 4"),
          ("A texture tile", "photo -> grade -> paint -> 128 px\n-> 16 colours (Pillow/GIMP)", "no GPU", "PS2 full set")]
cols = [24, 420, 760, 880]
for k, h in enumerate(("Picture", "Route", "GPU", "Example")): d.text((cols[k], Y2 + 34), h, font=F(15, True), fill=GREY)
for r, row in enumerate(ROUTES):
    y = Y2 + 60 + r * 52
    d.rectangle((24, y - 4, 1010, y + 44), fill=(44, 44, 48) if r % 2 else (38, 38, 42))
    for k, cell in enumerate(row): d.multiline_text((cols[k] + 4, y), cell, font=F(14, k == 1), fill=WHITE, spacing=2)
d.text((24, Y2 + 60 + 6 * 52 + 4), "Never: Cycles for a render (bake only); AI for a shape the grey box doesn't have; an AI picture as a final asset.", font=F(15, True), fill=RED)

# ---------- row 2 right: names + GPU ----------
NX = 1050
d.text((NX, Y2), "File names (every version kept, never overwrite)", font=F(20, True), fill=ORANGE)
names = ["ArtSource/<Category>/<Asset>/PH_<Asset>_s<stage>_v<NN>.blend",
         "   renders/<Asset>_s<stage>_v<NN>_<view>.png",
         "   tex/T_<Material>_<map>_<px>.png   (albedo normal rough emit mask)",
         "ArtSource/KeyArt/<chN>_<subject>/KA_<chN>_<subject>_v<NN>.blend",
         "   KA_..._base_v<NN>.png   KA_..._depth_v<NN>.png",
         "   paint/KA_..._paint_v<NN>_s<seed>.png + .json (all settings)",
         "   prompt_<chN>_<subject>_v<NN>.txt",
         "tools/blender/make_<thing>_v<NN>.py   tools/comfy/...   tools/art2d/draw_<thing>_v<NN>.py",
         "reports/board/img/Art - <Subject> v<NN>.png   (~1000-2000 px, for cards)"]
for i, t in enumerate(names): d.text((NX, Y2 + 36 + i * 24), t, font=F(14), fill=WHITE if not t.startswith("   ") else GREY)
d.text((NX, Y2 + 36 + 9 * 24 + 6), "A fix = a new vNN; a new stage = a new sNN. The script that made a picture is kept beside it.", font=F(14, True), fill=BLUE)

GY = Y2 + 330
d.text((NX, GY), "GPU rules (one 8 GB card, shared)", font=F(20, True), fill=ORANGE)
gpu = ["1. Only with a clearance from the XD49 lead, inside its window.",
       "2. One GPU job at a time. Never Blender and ComfyUI together.",
       "3. Eevee + ray tracing, or Workbench for grey box. Never Cycles to render.",
       "4. ComfyUI: only models already on D:\\ComfyUI-models. No downloads.",
       "5. Close Blender and ComfyUI after each job; send 'GPU free' + file list.",
       "6. 'PAUSE GPU' = stop at the next safe point, close both at once.",
       "7. Never open or save anything under D:\\XD49\\.",
       "8. Blender runs headless: blender -b --factory-startup --python <script>."]
for i, t in enumerate(gpu): d.text((NX, GY + 34 + i * 24), t, font=F(14), fill=WHITE)
img = img.crop((0, 0, W, GY + 34 + 8 * 24 + 20)); img.save(OUT); print("wrote", OUT, img.size)
