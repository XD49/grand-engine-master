# HEADLAMP-2 v05 mount sheet (phone jpg): v03 (approved 2x) against v05 (modelled mount), close front, 3/4, side, top and two tight mount views.
# Run: python -I sheet_headlamp2_mount.py <art-out body-own-1 dir>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R = sys.argv[1]; W1 = R + "/wr1"
try: F = ImageFont.truetype("arialbd.ttf", 22); f2 = ImageFont.truetype("arial.ttf", 18)
except OSError: F = f2 = ImageFont.load_default()
a = json.load(open(R + "/lamp2/HEADLAMP_facts_v03_L2.json")); b = json.load(open(R + "/lamp2/HEADLAMP_facts_v05_L2.json"))
C = [("front", "hl_front", 1), ("3/4", "hl_q", 1), ("side", "hl_ms", 0), ("top", "hl_top", 1), ("mount 3/4", "hl_mq", 0), ("mount high", "hl_mqh", 0)]
V = [("v03 (approved)", "hl3c_L2"), ("v05 MOUNT", "hl5_L2")]
cell = 300; top = 40 + 24 * 3; o = Image.new("RGB", (len(C) * cell, top + 2 * (cell + 26)), (22, 23, 25)); d = ImageDraw.Draw(o)
d.text((10, 8), "HEAD LAMP 2x v05: modelled mount - how the lamp is fixed to the band", fill=(235, 235, 235), font=F)
for i, l in enumerate([f"base plate over the band (1.8 mm proud) + slot bar each side: the webbing shows running through; yoke arm to each lug, hex pivot bolt (tilt)",
                       f"crown strap tucks under the plate top, 2 steel rivets; plate stops above the housing centre (the old one ran up the crown: fixed)",
                       f"tris {a['tris']} -> {b['tris']} (+{b['tris'] - a['tris']}); 6 mm overlap, lenses clear, same gear id; maps repainted clean + a bare-steel patch for bolts/rivets"]):
    d.text((10, 38 + 24 * i), l, fill=(200, 200, 200), font=f2)
for r, (vn, vd) in enumerate(V):
    for c, (lab, s, crop) in enumerate(C):
        im = Image.open(f"{W1}/{vd}/w2_256_{s}.png").convert("RGB")
        if crop: im = im.crop((75, 40, 525, 490))
        im.thumbnail((cell, cell)); y = top + r * (cell + 26); o.paste(im, (c * cell, y + 24)); d.text((c * cell + 6, y + 2), f"{lab} - {vn}", fill=(230, 210, 120), font=f2)
out = R + "/lamp2/HEADLAMP2_v05_mount_phone.jpg"; o.save(out, quality=90); print("SHEET", out, o.size)
