# HEADLAMP-2 sheet (phone jpg): lamp v1 / 1.5x lens / 2x lens close-ups, then the game camera (3.9 m, 70 deg) behind, behind-beside
# and beside, unlit and lit by day, and lit at night, cropped round the head + shoulders at the size the game shows them (no zoom).
# Run: python -I sheet_headlamp2.py <art-out body-own-1 dir>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R = sys.argv[1]; W1 = R + "/wr1"
try: F = ImageFont.truetype("arialbd.ttf", 22); f2 = ImageFont.truetype("arial.ttf", 18)
except OSError: F = f2 = ImageFont.load_default()
def tile(p, s, crop=False):
    im = Image.open(p).convert("RGB")
    if crop: w, h = im.size; im = im.crop((w // 2 - 250, int(h * .2), w // 2 + 250, int(h * .2) + 500))
    im.thumbnail((s, s)); return im
def sheet(title, lines, rows, cols, cell, out):
    top = 40 + 24 * len(lines); o = Image.new("RGB", (cols * cell, top + len(rows) * (cell + 26)), (22, 23, 25)); d = ImageDraw.Draw(o)
    d.text((10, 8), title, fill=(235, 235, 235), font=F)
    for i, l in enumerate(lines): d.text((10, 38 + 24 * i), l, fill=(200, 200, 200), font=f2)
    for r, row in enumerate(rows):
        for c, (lab, p, cr) in enumerate(row):
            y = top + r * (cell + 26); o.paste(tile(p, cell, cr), (c * cell, y + 24)); d.text((c * cell + 6, y + 2), lab, fill=(230, 210, 120), font=f2)
    o.save(out, quality=90); print("SHEET", out, o.size)
fa = json.load(open(R + "/lamp2/HEADLAMP_facts_L1.5.json")); fb = json.load(open(R + "/lamp2/HEADLAMP_facts_L2.json"))
q = lambda d, s: f"{W1}/{d}/w2_256_{s}.png"
CL = [("front", "hl_front"), ("3/4", "hl_q"), ("side", "hl_side"), ("back", "hl_back"), ("lit", "hl_on")]
V = [("v1", "hl1"), ("1.5x", "hl2_L1.5"), ("2x", "hl2_L2")]
GR = [("behind off", "gidle180_off"), ("behind lit", "gidle180_on"), ("beside off", "gidle115_off"), ("beside lit", "gidle115_on"), ("night lit", "gnight150_on")]
sheet("HEAD LAMP 2: one joined band over the goggle strap, bigger lamp - two sizes",
      ["band: 22 mm webbing sits flush on the goggle strap's top edge (tucked 1.5 mm behind it), so goggle + lamp read as one black band",
       f"1.5x: lens {fa['lens_diameter_mm']} mm, housing {fa['housing_diameter_mm']} mm   2x: lens {fb['lens_diameter_mm']} mm, housing {fb['housing_diameter_mm']} mm   (both {fa['tris']} tris, same gear id)",
       "game camera rows are crops of the real 1920x1080 frame, not zoomed: this is the size he sees; night = spot light from the lens"],
      [[(f"{l} - {vn}", q(vd, s), False) for l, s in CL] for vn, vd in V] + [[(f"GAME {l} - {vn}", q(vd, s), True) for l, s in GR] for vn, vd in V[1:]],
      5, 300, R + "/lamp2/HEADLAMP2_phone.jpg")
