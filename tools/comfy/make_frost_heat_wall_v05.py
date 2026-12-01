# Board card v05 for the heat = build area note (director, 2026-12-02): "Maybe i think the build area also should be the same as heat
#   area too. It should be abit bigger that the wall right ?"  Shows the heat against the square Gasket wall, from the top and from
#   the player's eye (Blender, real outline v11 + Gasket v07 + trays), with ring 0/1, the cold court corners and the footing that
#   always allows walls. Art, 2026-12-02.
# Usage: python make_frost_heat_wall_v05.py [options|locked]
#   options = Systems' A / B / C (reports/engine-brief/Systems - Radial heat (frost) mechanic.md, "Update 2026-12-02")
#   locked  = the Lead's lock 5d9a19e: R 46 + 10 a stage, past the wall at stage 3
import os, sys, subprocess
import numpy as np
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(__file__))
import heat_frost_lib as L
MODE = sys.argv[1] if len(sys.argv) > 1 else "options"
ROOT = L.ROOT; IMG = L.IMG; VER = "v05"
OUTD = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust", "renders", "heat_wall_v05"); os.makedirs(OUTD, exist_ok=True)
BLENDER = r"C:\Program Files\Blender Foundation\Blender 5.1\blender.exe"
EYE_PY = os.path.join(ROOT, "tools", "blender", "render_heat_eye.py")
WALL_OUT, CORNER = 73.5, 73.5 * 2 ** 0.5
GREEN = (120, 220, 120)

if MODE == "options":
    ROWS = [("A. Warm court from minute 1", [("stage 0", 76), ("stage 2", 96), ("stage 4", 116)], "stage 0",
             "R 76/86/96/106/116. Past the wall from minute 1; ring 1 is all warm at once (no distance gating)."),
            ("B. Grow to the wall by stage 2 (Systems' pick)", [("stage 0", 46), ("stage 2", 76), ("stage 4", 106)], "stage 2",
             "R 46/61/76/91/106 (+15 a stage). Starts small; a bit past the wall at stage 2; corners warm at stage 4."),
            ("C. The court is the bubble", [("stage 0", 46), ("stage 2", 76), ("stage 4: capped", 76)], "stage 2",
             "R 46/61/76, then capped. The corners and ring 2 stay frozen; outposts would need their own heat post.")]
    TITLE = "Heat = build area against the Gasket wall: 3 ways (Systems' numbers). Top: the south fan. Right: from the player's eye"
else:
    ROWS = [("Locked: start small, past the wall at stage 3", [("stage 0", 46), ("stage 2", 66), ("stage 3", 76)], "stage 3",
             "R 46 + 10 a stage: 22.5 m out of the face at the start; reaches 2.5 m past the wall mid at stage 3."),
            ("... and it keeps growing outside", [("stage 4", 86), ("stage 5", 96), ("stage 6", 106)], "stage 6",
             "The court corners (104 from the centre) warm at stage 6; ring 2 outside the wall from stage 4.")]
    TITLE = "Heat = build area (locked): start small, grow 10 m a stage, past the Gasket wall at stage 3"


def top(R, label):
    v = L.View(0, -10, 96, 360); im = L.draw(v, {0: float(R)}, labels=False, shade_out=False).convert("RGBA")
    d = ImageDraw.Draw(im)
    for k in range(4):                                                         # footing: walls always allowed (green dashes on the wall)
        for s0, s1 in ((-69.5, -12.5), (12.5, 69.5)):
            for t in np.arange(s0, s1, 4.0):
                p0, p1 = L.rot(t, -WALL_OUT - 1.2, k), L.rot(min(t + 2.2, s1), -WALL_OUT - 1.2, k)
                d.line([v.px(*p0), v.px(*p1)], fill=GREEN, width=2)
    for cx, cy in ((-WALL_OUT + 6, -WALL_OUT + 6), (WALL_OUT - 6, -WALL_OUT + 6)):  # the south court corners
        X, Y = v.px(cx, cy); warm = np.hypot(cx, cy) <= R
        d.text((X - 16, Y - 6), "warm" if warm else "cold", font=L.F(11), fill=(250, 200, 120) if warm else (40, 70, 110))
    L.cap(d, (6, 6), "%s  R %d" % (label, R), 12, L.ORANGE)
    return im.convert("RGB")


def eye(R, tag):
    v = L.View(0, 0, 100, 1400); g = L.draw(v, {0: float(R)}, labels=False, shade_out=False)
    gp = os.path.join(OUTD, "ground_%s.png" % tag); g.save(gp); out = os.path.join(OUTD, "eye_%s.png" % tag)
    subprocess.run([BLENDER, "-b", "--factory-startup", "--python", EYE_PY, "--", gp, "100", out, "v11", "0,26,24,0,80,0,30"], check=True,
                   stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    return Image.open(out).convert("RGB")


TW, EW = 360, 450
H = 44 + len(ROWS) * (TW + 40) + 150
card = Image.new("RGB", (8 + 3 * (TW + 6) + EW + 8, H), L.BG); d = ImageDraw.Draw(card)
d.text((14, 10), TITLE, font=L.F(19), fill=L.ORANGE)
for r, (name, stages, eye_at, line) in enumerate(ROWS):
    y = 44 + r * (TW + 40)
    d.text((14, y), name, font=L.F(16), fill=L.CY if "pick" in name or MODE == "locked" else L.TXT)
    d.text((14 + d.textlength(name, font=L.F(16)) + 14, y + 2), line, font=L.F(13, False), fill=L.TXT)
    for i, (lab, R) in enumerate(stages):
        im = top(R, lab); im.save(os.path.join(OUTD, "top_%s_%d_%d.png" % (MODE, r, i))); card.paste(im, (8 + i * (TW + 6), y + 24))
    Re = dict(stages)[eye_at]; e = eye(Re, "%s_%d" % (MODE, r)).resize((EW, int(EW * 700 / 1200)), Image.LANCZOS)
    ex = 8 + 3 * (TW + 6); card.paste(e, (ex, y + 24)); L.cap(d, (ex + 6, y + 30), "player's eye, %s (R %d): looking south at the wall" % (eye_at, Re), 12, L.ORANGE)
    d.text((ex, y + 24 + e.height + 8), "Brown = warm: you can build. Blue-white = frost: you can't", font=L.F(12, False), fill=L.GREY)
    d.text((ex, y + 24 + e.height + 26), "(except walls on the Gasket footing).", font=L.F(12, False), fill=L.GREY)
y = 44 + len(ROWS) * (TW + 40) + 6
notes = ("The Gasket is a square (73.5 m from the centre). A circle passes the middle of a wall side at R 76, but the court's corners only at R 104, so the corners stay cold for a while (labelled warm/cold).",
         "Green dashes = the Gasket footing: walls can always be built there, so sealing is never gated. Every other building needs heat (belts and chests too). Ring 0 and ring 1 (+-45 deg) are the ore patches shown.",
         "Only open faces give heat: the south fan here. The edge into a sealed quarter stays the straight diagonal. Frost starts exactly at the heat edge (the orange line).")
for j, s in enumerate(notes): d.text((14, y + j * 24), s, font=L.F(14, False), fill=L.TXT)
p = os.path.join(IMG, "Art - Heat and the wall %s%s.png" % (VER, "" if MODE == "options" else "_locked")); card.save(p); print("WROTE", p)
