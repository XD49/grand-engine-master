# BODY-OWN-1 body-shape sliders sheet: each slider at both tested ends, T pose and run pose, from slider_test.py's renders.
#   python sheet_sliders.py <slider render folder> <out folder>
import sys
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1], sys.argv[2]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s); L = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
S = [("HEIGHT", "spine + neck + legs, length", ".92 - 1.08", ".92 - 1.08"), ("SHOULDERS", "collar bones, length", ".80 - 1.25", ".85 - 1.20"),
     ("CHEST + WAIST", "spine girth, waist 80% of chest", ".85 - 1.18", ".88 - 1.15"), ("ARMS", "upper + lower arm girth", ".82 - 1.25", ".85 - 1.15"), ("LEGS", "thigh + shin girth", ".85 - 1.22", ".88 - 1.15")]
tw, th = 300, 457; H = 200 + len(S) * (th + 70); im = Image.new("RGB", (1920, H), (26, 27, 30)); d = ImageDraw.Draw(im)
d.text((30, 18), "BODY SHAPE: five bone-scale sliders on the under-suit (looks only)", font=F(50), fill=(240, 240, 240))
d.text((30, 88), "columns: low end T | base T | high end T | low end run | high end run.  Only Mixamo bones are scaled; no helper bones.", font=F(28), fill=(190, 190, 190))
d.text((30, 128), "yellow = tested ends; green = range I would allow before it looks broken", font=F(28), fill=(190, 190, 190))
y = 200
for i, (n, how, tested, allow) in enumerate(S):
    tiles = [L(f"s{i}_0_t"), L("base_t"), L(f"s{i}_1_t"), L(f"s{i}_0_run"), L(f"s{i}_1_run")]
    for k, t in enumerate(tiles): im.paste(t.resize((tw, th)), (420 + k * tw, y))
    d.text((20, y + 20), n, font=F(40), fill=(240, 240, 240)); d.text((20, y + 80), how, font=F(24), fill=(190, 190, 190))
    d.text((20, y + 140), "tested " + tested, font=F(30), fill=(255, 210, 120)); d.text((20, y + 190), "allow  " + allow, font=F(30), fill=(140, 230, 140))
    y += th + 70
im.save(f"{O}/BODY_SHAPE_sliders.jpg", quality=88); print("SHEET", im.size)
