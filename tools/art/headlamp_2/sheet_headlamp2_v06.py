# HEADLAMP-2 v06 sheet (phone jpg): the director picks the mount size. Columns v05 | v06a (mount x0.75) | v06b (mount x0.6);
# rows = the v05 sheet's views (front, 3/4, side-front, top, mount 3/4, mount high) + one game-distance view (beside, lit by day).
# Run: python -I sheet_headlamp2_v06.py <art-out body-own-1 dir>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R = sys.argv[1]; W1 = R + "/wr1"
try: F = ImageFont.truetype("arialbd.ttf", 22); f2 = ImageFont.truetype("arial.ttf", 18)
except OSError: F = f2 = ImageFont.load_default()
COLS = [("v05 (mount x1)", "hl5_L2", "v05"), ("a: mount x0.75", "hl6a_L2", "v06a"), ("b: mount x0.6", "hl6b_L2", "v06b")]
ROWS = [("front", "hl_front", "c"), ("3/4", "hl_q", "c"), ("side-front", "hl_ms", ""), ("top", "hl_top", "c"), ("mount 3/4", "hl_mq", ""), ("mount high", "hl_mqh", ""), ("GAME beside", "gidle115_off", "g")]
fx = {v: json.load(open(f"{R}/lamp2/HEADLAMP_facts_{v}_L2.json")) for _, _, v in COLS}
cell = 340; top = 40 + 24 * 3; o = Image.new("RGB", (len(COLS) * cell, top + len(ROWS) * (cell + 26)), (22, 23, 25)); d = ImageDraw.Draw(o)
d.text((10, 8), "HEAD LAMP 2x v06: mount size - pick a or b", fill=(235, 235, 235), font=F)
for i, l in enumerate(["plate width + height above the band, standoff, slot bars, yoke arms, lugs: all x0.75 (a) / x0.6 (b)",
                       "kept: lamp 2x, band above the goggle band, 6 mm overlap, strap under the plate; bolt heads + rivets FULL size",
                       "tris: " + "  ".join(f"{v} {fx[v]['tris']}" for _, _, v in COLS) + "  (smaller, not fewer parts)"]):
    d.text((10, 38 + 24 * i), l, fill=(200, 200, 200), font=f2)
for r, (lab, s, cr) in enumerate(ROWS):
    for c, (cn, dd, _) in enumerate(COLS):
        im = Image.open(f"{W1}/{dd}/w2_256_{s}.png").convert("RGB"); w, h = im.size
        if cr == "c": im = im.crop((75, 40, 525, 490))
        if cr == "g": im = im.crop((w // 2 - 250, int(h * .2), w // 2 + 250, int(h * .2) + 500))
        im.thumbnail((cell, cell)); y = top + r * (cell + 26); o.paste(im, (c * cell, y + 24)); d.text((c * cell + 6, y + 2), f"{lab} - {cn}", fill=(230, 210, 120), font=f2)
out = R + "/lamp2/HEADLAMP2_v06_mount_size_phone.jpg"; o.save(out, quality=90); print("SHEET", out, o.size)
