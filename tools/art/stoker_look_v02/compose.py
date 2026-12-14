# MOB-LOOK-2 board images: scenes side by side, walk strips, turnarounds, fog reads.
# usage: python compose.py <graded dir> <board dir>
import sys, os
from PIL import Image, ImageDraw, ImageFont
IN, OUT = sys.argv[1], sys.argv[2]
os.makedirs(OUT, exist_ok=True)
L = ("friendly", "diesel", "tragic")
try: F = ImageFont.truetype("arial.ttf", 22)
except Exception: F = ImageFont.load_default()

def label(im, t):
    d = ImageDraw.Draw(im); d.rectangle((0, 0, 14 + 12 * len(t), 34), fill=(20, 20, 22)); d.text((8, 5), t, fill=(230, 230, 230), font=F)
    return im

for sh in ("edge", "night", "frozen"):
    s = Image.new("RGB", (3 * 960, 600))
    for i, lk in enumerate(L):
        s.paste(label(Image.open(f"{IN}/{lk}_{sh}.png").convert("RGB").resize((960, 600)), lk), (i * 960, 0))
    s.save(f"{OUT}/scene_{sh}.jpg", quality=88)
    for lk in L: Image.open(f"{IN}/{lk}_{sh}.png").convert("RGB").save(f"{OUT}/{lk}_{sh}.jpg", quality=90)
for lk in L:
    fr = [Image.open(f"{IN}/{lk}_walk{f}.png").convert("RGB") for f in range(4)]
    w, h = fr[0].size; s = Image.new("RGB", (4 * w, h))
    for f, im in enumerate(fr): s.paste(label(im, f"{lk} {f + 1}/4"), (f * w, 0))
    s.save(f"{OUT}/{lk}_walk_strip.jpg", quality=88)
    Image.open(f"{IN}/{lk}_turn.png").convert("RGB").save(f"{OUT}/{lk}_turn.jpg", quality=90)
for D in (25, 38):
    im = Image.open(f"{IN}/fog_{D}m.png").convert("RGB"); im.save(f"{OUT}/fog_{D}m.jpg", quality=90)
    w, h = im.size; c = im.crop((w // 2 - 240, h // 2 - 120, w // 2 + 240, h // 2 + 60)).resize((960, 360), Image.LANCZOS)
    c.save(f"{OUT}/fog_{D}m_zoom.jpg", quality=90)
print("composed")
