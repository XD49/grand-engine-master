# Compose the MOB-LOOK-1 board images from the graded renders.
# usage: python compose.py <post_dir> <board_dir>
import sys, os, shutil
from PIL import Image, ImageDraw, ImageFont
P, B = sys.argv[1], sys.argv[2]
os.makedirs(B, exist_ok=True)
F = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 22); FS = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 17)
BG = (58, 60, 64); INK = (226, 226, 222)

def label(im, text, xy=(12, 10)):
    d = ImageDraw.Draw(im); d.text(xy, text, font=F, fill=INK, stroke_width=3, stroke_fill=(40, 42, 46))

for st in ("friendly", "diesel", "tragic"):
    tiles = [("front + 1.8 m human", f"{st}_front.png"), ("side", f"{st}_side.png"), ("carrying sticks", f"{st}_carry.png"),
             ("by the camp fire", f"{st}_sit.png"), ("frozen dead, firebox dark", f"{st}_frozen.png")]
    H = 540; ims = []
    for t, fn in tiles:
        im = Image.open(os.path.join(P, fn)).convert("RGB"); im = im.resize((round(im.width * H / im.height), H), Image.LANCZOS)
        label(im, t); ims.append(im)
    W = sum(i.width for i in ims) + 8 * (len(ims) - 1)
    sh = Image.new("RGB", (W, H), BG); x = 0
    for im in ims: sh.paste(im, (x, 0)); x += im.width + 8
    sh.save(os.path.join(B, f"{st}_sheet.png"))
    for kind in ("main", "kin"):
        im = Image.open(os.path.join(P, f"{st}_{kind}.png")).convert("RGB"); im.save(os.path.join(B, f"{st}_{kind}.png"))
for kind in ("main", "kin"):
    Image.open(os.path.join(P, f"mix_{kind}.png")).convert("RGB").save(os.path.join(B, f"mix_{kind}.png"))
lu = Image.open(os.path.join(P, "lineup.png")).convert("RGB")
for x, t in zip((170, 480, 780, 1095, 1420), ("1 family friendly", "2 diesel punk", "3 tragic", "Lead's mix (3 + 2)", "human 1.8 m")):
    ImageDraw.Draw(lu).text((x, 600), t, font=F, fill=INK, stroke_width=3, stroke_fill=(40, 42, 46), anchor="mm")
lu.save(os.path.join(B, "lineup.png"))
# fog: full frames + 3x nearest crops round the four Stokers
for D in (25, 38):
    im = Image.open(os.path.join(P, f"fog_{D}m.png")).convert("RGB"); im.save(os.path.join(B, f"fog_{D}m.png"))
    box = {25: (440, 300, 840, 400), 38: (500, 320, 780, 390)}[D]
    cr = im.crop(box); cr = cr.resize((cr.width * 3 if D == 25 else cr.width * 4, cr.height * 3 if D == 25 else cr.height * 4), Image.NEAREST)
    cr.save(os.path.join(B, f"fog_{D}m_zoom.png"))
print("composed")
