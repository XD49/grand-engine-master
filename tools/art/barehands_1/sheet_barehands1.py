# BAREHANDS-1 sheet (phone-sized jpg). Run: python -I sheet_barehands1.py <art-out body-own-1/hands1 dir>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R = sys.argv[1]; P = lambda s: f"{R}/r1/{s}.png"
try: F = ImageFont.truetype("arialbd.ttf", 22); f2 = ImageFont.truetype("arial.ttf", 18)
except OSError: F = f2 = ImageFont.load_default()
def tile(p, s):
    im = Image.open(p).convert("RGB"); w, h = im.size
    if w > h: im = im.crop(((w - h) // 2, 0, (w + h) // 2, h))                                   # wide shots: centre square
    im.thumbnail((s, s)); return im
fx = json.load(open(R + "/BAREHANDS_facts.json"))
rows = [[("open back L", P("open_Left_back")), ("open palm L", P("open_Left_palm")), ("open side L", P("open_Left_front")), ("open back R", P("open_Right_back")), ("open palm R", P("open_Right_palm"))],
        [("loose fist back", P("fist_Left_back")), ("loose fist palm", P("fist_Left_palm")), ("loose fist side", P("fist_Left_front")), ("fist R back", P("fist_Right_back")), ("fist R side", P("fist_Right_front"))],
        [("game cam, aiming", P("rifle_game")), ("game cam, close", P("rifle_game_close")), ("game cam, right hand", P("rifle_Right_game")), ("game cam, left hand", P("rifle_Left_game")), ("rifle, front", P("rifle_front"))],
        [("wrist L rest top", P("wrist_rest_Left_0")), ("wrist L rest side", P("wrist_rest_Left_1")), ("wrist R rest top", P("wrist_rest_Right_0")), ("wrist R rest side", P("wrist_rest_Right_3")), ("wrist R rest under", P("wrist_rest_Right_2"))],
        [("wrist L aiming", P("wrist_aim_Left_0")), ("wrist L aiming 2", P("wrist_aim_Left_2")), ("wrist R aiming", P("wrist_aim_Right_0")), ("gloves worn (PL_Gloves_01)", P("gloves_Left_back")), ("gloves worn, side", P("gloves_Left_front"))]]
lines = [f"PL_BareHands: {fx['tris']} tris / {fx['verts']} verts both hands, one 256 px set (mirrored UVs), same skin photo + tone as PL_BareFeet, cold-red knuckles + tips",
         "bones as the gloves (Hand, Index2-4, Thumb2-4, ForeArm); forearm runs 24-34 mm up inside the sleeve; gloves kept: PL_Gloves_01 = HANDS.GLOVES.KNIT_01",
         "WEAK: all four fingers ride ONE Index chain -> only a loose fist; a tight fist folds the outer fingers at wrong joints (needs per-finger bones)",
         "WEAK: 'idle aiming' leaves the left hand palm-up off the rifle (229 mm off the grip line) - bare skin makes this far more visible than black gloves"]
cell = 300; top = 40 + 24 * len(lines); o = Image.new("RGB", (5 * cell, top + len(rows) * (cell + 26)), (22, 23, 25)); d = ImageDraw.Draw(o)
d.text((10, 8), "BAREHANDS-1  bare hands for the player body (start bare-handed; gloves = first hand-slot item)", fill=(235, 235, 235), font=F)
for i, l in enumerate(lines): d.text((10, 38 + 24 * i), l, fill=(240, 150, 120) if l.startswith("WEAK") else (200, 200, 200), font=f2)
for r, row in enumerate(rows):
    for c, (lab, p) in enumerate(row):
        y = top + r * (cell + 26); o.paste(tile(p, cell), (c * cell, y + 24)); d.text((c * cell + 6, y + 2), lab, fill=(230, 210, 120), font=f2)
o.save(R + "/BAREHANDS1_phone.jpg", quality=90); print("SHEET", o.size)
