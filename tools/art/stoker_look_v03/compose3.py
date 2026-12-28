# MOB-LOOK-3 board images: each scene as a grid of all options, turnarounds, fog reads.
# usage: python compose3.py <graded dir> <board dir>
import sys, os
from PIL import Image, ImageDraw, ImageFont
IN, OUT = sys.argv[1], sys.argv[2]
os.makedirs(OUT, exist_ok=True)
L = [k for k in ("F", "FE", "A", "B", "C", "D", "E", "E2") if os.path.exists(f"{IN}/{k}_turn.png")]
NAME = {"F": "F director's sketch", "FE": "F + fabric (E on F)", "A": "A box stove", "B": "B boiler", "C": "C kettle on bird legs", "D": "D lantern", "E": "E wrapped boiler", "E2": "E2 wrapped kettle"}
try: F = ImageFont.truetype("arial.ttf", 24)
except Exception: F = ImageFont.load_default()

def label(im, t):
    d = ImageDraw.Draw(im); w = d.textlength(t, font=F)
    d.rectangle((0, 0, w + 16, 36), fill=(20, 20, 22)); d.text((8, 5), t, fill=(235, 235, 235), font=F); return im

for sh in ("edge", "night", "frozen"):
    W, Hh = 960, 600; cols = 4 if len(L) > 6 else 3; rows = (len(L) + cols - 1) // cols
    s = Image.new("RGB", (cols * W, rows * Hh), (27, 28, 31))
    for i, k in enumerate(L):
        im = Image.open(f"{IN}/{k}_{sh}.png").convert("RGB")
        im.save(f"{OUT}/{k}_{sh}.jpg", quality=90)
        s.paste(label(im.resize((W, Hh)), NAME[k]), ((i % cols) * W, (i // cols) * Hh))
    s.save(f"{OUT}/scene_{sh}.jpg", quality=86)
for k in L:
    label(Image.open(f"{IN}/{k}_turn.png").convert("RGB"), NAME[k]).save(f"{OUT}/{k}_turn.jpg", quality=90)
for D in (25, 38):
    p = f"{IN}/fog_{D}m.png"
    if not os.path.exists(p): continue
    im = Image.open(p).convert("RGB"); im.save(f"{OUT}/fog_{D}m.jpg", quality=90)
    w, h = im.size; c = im.crop((w // 2 - 400, h // 2 - 130, w // 2 + 400, h // 2 + 70)).resize((1600, 400), Image.LANCZOS)
    c.save(f"{OUT}/fog_{D}m_zoom.jpg", quality=90)
if os.path.exists(f"{IN}/F_core.png"):
    label(Image.open(f"{IN}/F_core.png").convert("RGB"), "F core out: empty socket, core alone, core on the player's pack").save(f"{OUT}/F_core.jpg", quality=90)
print("composed", L)
