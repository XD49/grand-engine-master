"""Ch 1 key image sheet v01 (World Book ch 1, Art layer, sheet 1-A). Office Art Director, 2026-12-02. Pillow only.
Inputs: ArtSource/KeyArt/ch1_home_dusk/ (Eevee base v01-v04, depth v04, ComfyUI paint-overs v01/v02).
Run: python tools/art2d/compose_keyimage_ch1_v01.py
"""
import os, sys
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
K = os.path.join(ROOT, "ArtSource", "KeyArt", "ch1_home_dusk")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Ch1 key image v01.png")
if os.path.exists(OUT): sys.exit("exists, bump the version: " + OUT)
W, H = 2000, 1700
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY, BLUE, RED = (242, 166, 70), (236, 236, 236), (160, 160, 160), (120, 200, 255), (255, 120, 100)

def put(path, x, y, w, cap):
    im = Image.open(os.path.join(K, path)).convert("RGB"); h = round(im.height * w / im.width)
    img.paste(im.resize((w, h), Image.LANCZOS), (x, y))
    f = F(18, True); b = d.textbbox((x + 8, y + 6), cap, font=f)
    d.rectangle((b[0] - 6, b[1] - 4, b[2] + 6, b[3] + 4), fill=(20, 20, 22)); d.text((x + 8, y + 6), cap, font=f, fill=WHITE)
    return h

d.text((24, 14), "Ch 1 key image v01: Home at dusk (World Book ch 1, sheet 1-A). DRAFT, AI paint-over = reference only.", font=F(30, True), fill=ORANGE)
d.text((24, 52), "Method 2: Eevee (ray tracing) render of the grey box (LD v08 file = v07c + hoppers), depth ControlNet + img2img in ComfyUI (models already on D:, no downloads).",
       font=F(17), fill=GREY)
y = 86
h = put("paint/KA_ch1_home_dusk_paint_v02_s11.png", 24, y, 1300, "A  Pick: paint-over v02, seed 11 (RealVisXL + SDXL depth CN, denoise 0.78)")
notes = [("KEEPS", WHITE, ["One lone figure at the stair foot.", "Only the south face is warm.", "Cold Smoke low on the horizon,",
                           "the God Engine shadow (R1) in it.", "Dusk palette v2: warm low, slate high."]),
         ("BREAKS (fix in paint)", RED, ["Glow comes from the stair, not the", "two mouths: the rule is fire ONLY", "in the mouths.",
                                         "Flywheel and arches are lost.", "The figure is black: must be", "yours yellow #F2B226.",
                                         "Forecourt post blocks the face."]),
         ("NEXT (proposed)", BLUE, ["Move the camera past the post;", "hand paint-over on v02 s11 using", "base v04 for the shapes;",
                                    "add frost beyond the fan."])]
yy = y
for title, col, lines in notes:
    d.text((1350, yy), title, font=F(20, True), fill=col); yy += 30
    for t in lines: d.text((1350, yy), t, font=F(18), fill=WHITE); yy += 26
    yy += 12
y += h + 16
cw = 478
row = [("KA_ch1_home_dusk_base_v04.png", "B  Eevee base v04 (Home left, R1 right)"),
       ("KA_ch1_home_dusk_depth_v04.png", "C  Depth hint v04"),
       ("paint/KA_ch1_home_dusk_paint_v01_s11.png", "D  Paint v01 s11 (SDXL base, 0.62): too flat"),
       ("paint/KA_ch1_home_dusk_paint_v02_s23.png", "E  Paint v02 s23: glow too big")]
for i, (p, c) in enumerate(row):
    h2 = put(p, 24 + i * (cw + 10), y, cw, c)
y += h2 + 16
cw3 = 640
for i, (p, c) in enumerate([("KA_ch1_home_dusk_base_v01.png", "v01: sky ramp off, smoke as blobs"),
                            ("KA_ch1_home_dusk_base_v02.png", "v02: R1 merged with Home, post in front"),
                            ("KA_ch1_home_dusk_base_v03.png", "v03: R1 out of frame")]):
    h3 = put(p, 24 + i * (cw3 + 12), y, cw3, c)
y += h3 + 18
for t in ["Every version kept. Files: ArtSource/KeyArt/ch1_home_dusk/ (base v01-v04 + .blend each, depth v04, paint/*.png with a .json of prompt and settings).",
          "Scripts: tools/blender/make_keyimage_ch1_v01..v04.py, make_keyimage_ch1_depth_v04.py, tools/comfy/comfy_sdxl_cn_v02.py (plain depth ControlNet)."]:
    d.text((24, y), t, font=F(16), fill=GREY); y += 26
img = img.crop((0, 0, W, min(H, y + 14)))
img.save(OUT); print("wrote", OUT, img.size)
