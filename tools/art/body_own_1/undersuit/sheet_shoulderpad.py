# SHOULDER-PAD sheet (phone jpg): old leather caps (ch5) / painted patch now in the game (sc3) / restored pads (pd4), in the old
# SHOULDERCAP sheet's poses plus the game's own exported stand / aim / jog poses and arms raised 60.
# Run: python -I sheet_shoulderpad.py <art-out body-own-1 dir>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R = sys.argv[1]; W1 = R + "/wr1"
try: F = ImageFont.truetype("arialbd.ttf", 22); f2 = ImageFont.truetype("arial.ttf", 18)
except OSError: F = f2 = ImageFont.load_default()
def tile(p, s): im = Image.open(p).convert("RGB"); im.thumbnail((s, s)); return im
def sheet(title, lines, rows, cols, cell, out):
    top = 40 + 24 * len(lines); o = Image.new("RGB", (cols * cell, top + len(rows) * (cell + 26)), (22, 23, 25)); d = ImageDraw.Draw(o)
    d.text((10, 8), title, fill=(235, 235, 235), font=F)
    for i, l in enumerate(lines): d.text((10, 38 + 24 * i), l, fill=(200, 200, 200), font=f2)
    for r, row in enumerate(rows):
        for c, (lab, p) in enumerate(row):
            y = top + r * (cell + 26); o.paste(tile(p, cell), (c * cell, y + 24)); d.text((c * cell + 6, y + 2), lab, fill=(230, 210, 120), font=f2)
    o.save(out, quality=90); print("SHEET", out, o.size)
fx = json.load(open(R + "/wr2/p17/handover/SHOULDERPAD_facts.json"))
q = lambda d, s: f"{W1}/{d}/w2_256_{s}.png"
A = [("idle L", "sh_idleL"), ("idle R", "sh_idleR"), ("idle L back", "sh_idleLb"), ("aim L", "sh_aimL"), ("run L", "sh_runL")]
G = [("GAME stand L", "sh_gstandL"), ("GAME stand R", "sh_gstandR"), ("GAME aim L", "sh_gaimL"), ("GAME jog L", "sh_gjogL")]
V = [("old caps", "s0g"), ("in game now", "s3g"), ("NEW pad", "pd4")]
sheet("SHOULDER PAD back: old caps / painted patch in the game now / NEW pad",
      [f"new pad: raised leather (2.4 mm rim, 9 mm dome), stitched rim, smooth oval outline, own 128 px set; suit {fx['export_suit_tris']} tris (+{fx['pad_tris_both']} for both pads)",
       "skinned to ride on the cloth (weights fitted over 30 poses incl. the game's own): no gap or sinking in idle, aim, run, jog; a 3 mm skirt hides any lift",
       "cloth: shoulder verts that poked out in poses (worst 25 mm, front of the left shoulder, game idle + jog) re-weighted: worst now 15 mm"],
      [[(f"{l} - {vn}", q(vd, s)) for l, s in A] for vn, vd in V] + [[(f"{l} - {vn}", q(vd, s)) for l, s in G] + ([(f"arms up 60 - {vn}", q({"s0g": "u0", "pd4": "pd4u"}[vd], "up60_Lf"))] if vd != "s3g" else []) for vn, vd in V],
      5, 300, R + "/wr2/p17/SHOULDERPAD_phone.jpg")
