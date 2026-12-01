# Build reference (not a board card) for the LOCKED heat = build area: Systems B, R = 50 + 15 a stage (Lead 7a8bbc4 / ae90f99 / 95bb659: base 50,
#   director "make sure it reach some ore in the begining too"). Stages 0-4 from the top against the square Gasket wall, two
#   player-eye renders (Blender: outline v11 + Gasket v07 + trays), and v04's first fire + east-face front kept as they were.
#   Art, 2026-12-02. Usage: python make_heat_build_ref_v05.py
import os, sys, subprocess
import numpy as np
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(__file__))
import heat_frost_lib as L
ROOT, IMG = L.ROOT, L.IMG
REN = os.path.join(ROOT, "ArtSource", "Environment", "FrostCrust", "renders")
OUTD = os.path.join(REN, "heat_build_ref_v05"); os.makedirs(OUTD, exist_ok=True)
OUT = os.path.join(IMG, "Art - Heat build reference v05.png")
assert not os.path.exists(OUT), "refusing to overwrite " + OUT
BLENDER = r"C:\Program Files\Blender Foundation\Blender 5.1\blender.exe"
EYE_PY = os.path.join(ROOT, "tools", "blender", "render_heat_eye.py")
WALL_OUT = 73.5
GREEN = (120, 220, 120)
STAGES = [(0, "all of ring 0 warm from the first fire"), (1, "ring 1 on the axis"), (2, "past the wall; ring 1 flanks; ring 2 edge"),
          (3, "most of ring 2 outside the wall"), (4, "the court corners (104)")]


def Rs(s): return 50 + 15 * s


def top(s, note, TW):
    R = Rs(s); v = L.View(0, -10, 96, TW); im = L.draw(v, {0: float(R)}, labels=False, shade_out=False).convert("RGBA")
    d = ImageDraw.Draw(im)
    for k in range(4):                                                         # footing: walls always allowed
        for s0, s1 in ((-69.5, -12.5), (12.5, 69.5)):
            for t in np.arange(s0, s1, 4.0):
                p0, p1 = L.rot(t, -WALL_OUT - 1.2, k), L.rot(min(t + 2.2, s1), -WALL_OUT - 1.2, k)
                d.line([v.px(*p0), v.px(*p1)], fill=GREEN, width=2)
    for cx, cy in ((-WALL_OUT + 6, -WALL_OUT + 6), (WALL_OUT - 6, -WALL_OUT + 6)):
        X, Y = v.px(cx, cy); warm = np.hypot(cx, cy) <= R
        d.text((X - 16, Y - 6), "warm" if warm else "cold", font=L.F(11), fill=(250, 200, 120) if warm else (40, 70, 110))
    L.cap(d, (6, 6), "stage %d  R %d" % (s, R), 13, L.ORANGE)
    L.cap(d, (6, TW - 24), note, 11, L.TXT)
    return im.convert("RGB")


def eye(s):
    R = Rs(s); v = L.View(0, 0, 100, 1400); g = L.draw(v, {0: float(R)}, labels=False, shade_out=False)
    gp = os.path.join(OUTD, "ground_s%d.png" % s); g.save(gp); out = os.path.join(OUTD, "eye_s%d.png" % s)
    subprocess.run([BLENDER, "-b", "--factory-startup", "--python", EYE_PY, "--", gp, "100", out, "v11", "0,26,24,0,80,0,30"], check=True,
                   stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
    return Image.open(out).convert("RGB")


TW, PW = 300, 372
tops = []
for s, note in STAGES:
    im = top(s, note, TW); im.save(os.path.join(OUTD, "top_s%d.png" % s)); tops.append(im)
row2 = [(eye(0), "player's eye, stage 0 (R 50)"), (eye(2), "player's eye, stage 2 (R 80): past the wall"),
        (Image.open(os.path.join(REN, "frostheat_moment1_v04.png")).convert("RGB"), "v04 kept: first fire, ~5 s roll-out (look only)"),
        (Image.open(os.path.join(REN, "frostheat_moment4_v04.png")).convert("RGB"), "v04 kept: east face opens, 2 m/s front (look; old radii)")]
row2 = [(im.resize((PW, int(PW * im.height / im.width)), Image.LANCZOS), t) for im, t in row2]
H2 = max(im.height for im, _ in row2)
W = 8 + 5 * (TW + 6) + 8
H = 44 + 22 + TW + 20 + H2 + 20 + 8 * 22 + 20
card = Image.new("RGB", (W, H), L.BG); d = ImageDraw.Draw(card)
d.text((14, 10), "Heat = build area, LOCKED (Systems B): R = 50 + 15 a stage, measured from the engine centre. Build reference v05",
       font=L.F(19), fill=L.ORANGE)
y = 44; d.text((14, y), "Stages 0-4, the south fan from the top (R 50 / 65 / 80 / 95 / 110)", font=L.F(15), fill=L.CY)
for i, im in enumerate(tops): card.paste(im, (8 + i * (TW + 6), y + 22))
y += 22 + TW + 20
for i, (im, t) in enumerate(row2):
    x = 8 + i * (PW + 10); card.paste(im, (x, y)); L.cap(d, (x + 6, y + 6), t, 12, L.ORANGE)
y += H2 + 20
notes = ["Frost starts exactly at R (the orange line). The damp ring is R-3..R; the noise only pushes the frost INWARD, never past R.",
         "Frost = no power and no building. Every building needs heat (belts and chests too), EXCEPT walls on the Gasket footing (green dashes): always allowed.",
         "Ring 0 is all warm from the first fire (base 50, raised from 46 so the +-30 deg iron and copper patches fit; director note). Placement keeps ring 0 inside R0 - 1.",
         "Ring 1 warms on the axis at stage 1 (65 >= 55.5) and its +-45 deg flanks (65.2) at stage 2. Ring 2's near edge (79.5) just at stage 2, most of it at stage 3.",
         "The Gasket is a square: R passes the wall mid (73.5) at stage 2 (R 80), but the court corners (104) only at stage 4 (R 110). Corners labelled warm/cold.",
         "Only open faces give heat; the edge into a sealed quarter is the straight diagonal with a 3 m look blend (unchanged from v04).",
         "First fire rolls out over ~5 s; a newly opened face rolls out at 2 m/s; a blackout lets frost creep back over 25 s (all as v04).",
         "Warmth only tints the inside of R; it never moves the line. Numbers: Systems - Radial heat (frost) mechanic.md, 'LOCKED 2026-12-02'."]
for j, s in enumerate(notes): d.text((14, y + j * 22), s, font=L.F(13, False), fill=L.TXT)
card.save(OUT); print("WROTE", OUT, card.size)
