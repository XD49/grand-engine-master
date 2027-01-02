# HEADLAMP-1 + SHOULDER-CAP sheets (phone-sized jpgs). Run: python -I sheet_headlamp1.py <art-out body-own-1 dir>
import sys, json
from PIL import Image, ImageDraw, ImageFont
R = sys.argv[1]; W1 = R + "/wr1"
try: F = ImageFont.truetype("arialbd.ttf", 22); f2 = ImageFont.truetype("arial.ttf", 18)
except OSError: F = f2 = ImageFont.load_default()
def tile(p, s):
    im = Image.open(p).convert("RGB")
    if "_game" in p: w, h = im.size; im = im.crop((w // 2 - 260, int(h * .22), w // 2 + 260, int(h * .22) + 520))   # game view: crop round him
    im.thumbnail((s, s)); return im
def sheet(title, lines, rows, cols, cell, out):
    top = 40 + 24 * len(lines); o = Image.new("RGB", (cols * cell, top + len(rows) * (cell + 26)), (22, 23, 25)); d = ImageDraw.Draw(o)
    d.text((10, 8), title, fill=(235, 235, 235), font=F)
    for i, l in enumerate(lines): d.text((10, 38 + 24 * i), l, fill=(200, 200, 200), font=f2)
    for r, row in enumerate(rows):
        for c, (lab, p) in enumerate(row):
            y = top + r * (cell + 26); o.paste(tile(p, cell), (c * cell, y + 24)); d.text((c * cell + 6, y + 2), lab, fill=(230, 210, 120), font=f2)
    o.save(out, quality=90); print("SHEET", out, o.size)
fx = json.load(open(R + "/lamp1/HEADLAMP_facts.json"))
V = [("front", "hl_front"), ("3/4", "hl_q"), ("side", "hl_side"), ("back", "hl_back"), ("back 3/4 high", "hl_qb"),
     ("top", "hl_top"), ("head turned", "hl_turn"), ("head turned 2", "hl_turnq"), ("looking down", "hl_down"), ("lens lit", "hl_on")]
p = lambda s: f"{W1}/hl1/w2_256_{s}.png"
sheet("HEADLAMP-1  PL_HeadLamp_01  (HEAD.LAMP.BAND_01)  over knit + M goggles",
      [f"{fx['tris']} tris, 128 px set, 2 materials (lens own), 100 % Head bone; lamp 13 mm clear of the goggles",
       "own webbing band above the goggle strap + crown strap + curved battery pack at the back"],
      [[(l, p(s)) for l, s in V[:5]], [(l, p(s)) for l, s in V[5:]], [("game view, run", p("game_or")), ("game view, idle", p("gameq_or"))]],
      5, 360, R + "/lamp1/HEADLAMP1_phone.jpg")
C = [("idle L", "sh_idleL"), ("idle R", "sh_idleR"), ("idle L back", "sh_idleLb"), ("idle R back", "sh_idleRb"), ("aim L", "sh_aimL"),
     ("aim R", "sh_aimR"), ("run L", "sh_runL"), ("run R", "sh_runR"), ("arms up L", "sh_upL"), ("arms up R", "sh_upR")]
q = lambda d, s: f"{W1}/{d}/w2_256_{s}.png"
sheet("SHOULDER CAP  before (ch5, top of each pair) / after (sc3, below)",
      ["cause: rigid leather cap shells bridged the shoulder bend: lift 8-10 mm hanging, sink into the cloth arms up; weights cannot fix it",
       "fix: cap look painted into the cloth texture under it, shells deleted (-146 verts); the patch now bends with the cloth"],
      [[(l + " before", q("s0", s)) for l, s in C[:5]], [(l + " after", q("s3", s)) for l, s in C[:5]],
       [(l + " before", q("s0", s)) for l, s in C[5:]], [(l + " after", q("s3", s)) for l, s in C[5:]]],
      5, 300, R + "/wr2/SHOULDERCAP_phone.jpg")
