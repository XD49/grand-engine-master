"""World Book ch 2 (History and the Ancients), Art sheet v02 (v01: gear ring overflowed panel B). Office Art Director, 2026-12-02. Pillow only, no GPU.
Row 1: the five ages from the same hill. Row 2: styles A / B / C with their engine root behind. Row 3: tally wall + service plate.
Run: python tools/art2d/draw_ch2_history_v01.py
"""
import os, sys, math, random
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Ch2 history and the Ancients v02.png")
if os.path.exists(OUT): sys.exit("exists, bump the version")
W, H = 2000, 1640
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY, BLUE = (242, 166, 70), (236, 236, 236), (160, 160, 160), (120, 200, 255)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
mix = lambda a, b, t: tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
STONE, IRON, BRONZE, BDARK, VERD = hx("#8A8070"), hx("#5C5852"), hx("#A57A3E"), hx("#7A5A30"), hx("#6F8A72")
FIRE, SMOKE, FROST = hx("#FF7A2E"), hx("#6B5A4A"), hx("#D8DCE0")

def cap(x, y, t, sub=None):
    d.text((x, y), t, font=F(20, True), fill=ORANGE)
    if sub: d.text((x, y + 26), sub, font=F(15), fill=GREY)

d.text((24, 14), "World Book ch 2: History and the Ancients, Art sheet v02 (2D)", font=F(32, True), fill=ORANGE)
d.text((24, 54), "Age names, story carriers and 'no figures' are PROPOSED (GM P2-1..3). Styles A/B/C LOCKED (art-culture). Old pictures 'lore timeline' and 'region map' are not used.",
       font=F(16), fill=GREY)

# ---------- row 1: five ages, one hill ----------
FW, FH, Y1 = 380, 270, 120
def frame(k, x):
    sub = Image.new("RGB", (FW, FH)); s = ImageDraw.Draw(sub)
    skies = [("#C98A5A", "#F2C48A"), ("#7A6A70", "#C9A487"), ("#6E7C96", "#E3C29A"), ("#5A2A22", "#E0603A"), ("#2E3546", "#6A6670")]
    top, hor = hx(skies[k][0]), hx(skies[k][1]); hz = 150
    for yy in range(hz): s.line((0, yy, FW, yy), fill=mix(top, hor, yy / hz))
    gnd = [hx("#8E7A5C"), hx("#857560"), hx("#8A7A62"), hx("#5E4436"), mix(hx("#4A4C5A"), FROST, 0.45)][k]
    for yy in range(hz, FH): s.line((0, yy, FW, yy), fill=mix(gnd, mix(gnd, (0, 0, 0), 0.25), (yy - hz) / (FH - hz)))
    # far God Engines on the horizon
    def god(cx, sc, col, glow=None):
        for i, (w, h) in enumerate(((60, 16), (44, 14), (28, 14), (12, 16))):
            b = hz - sum(v for _, v in ((60, 16), (44, 14), (28, 14), (12, 16))[:i]) * sc
            s.rectangle((cx - w * sc, b - h * sc, cx + w * sc, b), fill=col)
        if glow: s.ellipse((cx - 6 * sc, hz - 64 * sc, cx + 6 * sc, hz - 54 * sc), fill=glow)
    if k <= 2:
        for cx, sc in ((60, 0.8), (300, 1.0)): god(cx, sc, mix(STONE, hor, 0.45), FIRE)
    if k == 3:
        for cx, sc in ((60, 0.8), (300, 1.0)):
            god(cx, sc, mix(hx("#3A2A26"), hor, 0.3))
            s.polygon([(cx - 20 * sc, hz - 60 * sc), (cx - 50, 0), (cx + 50, 0), (cx + 20 * sc, hz - 60 * sc)], fill=mix(SMOKE, hor, 0.15))
    if k == 4:
        s.polygon([(0, hz), (0, hz - 26), (90, hz - 34), (200, hz - 24), (300, hz - 36), (FW, hz - 28), (FW, hz)], fill=mix(SMOKE, hx("#6A6670"), 0.4))
        god(300, 1.0, mix(SMOKE, (30, 30, 36), 0.3))                     # R1 shadow in the smoke
    # rivers (age 1 running, 2-3 tamed, 4 boiling, 5 salt / frozen)
    rc = [hx("#5C8EB0"), hx("#5C8EB0"), hx("#6A90A8"), hx("#B0502E"), hx("#E6E2D6")][k]
    pts = [(40 + i * 30, hz + 8 + int(14 * math.sin(i * 0.9)) + i * 9) for i in range(11)]
    s.line(pts, fill=rc, width=4 if k != 4 else 3)
    # the Grand Engine site, middle ground
    cx, base = 190, hz + 55
    if k == 1:                                                           # first shrine: small bore tower by a dead engine
        s.rectangle((cx - 10, base - 34, cx + 10, base), fill=STONE); s.pieslice((cx - 10, base - 44, cx + 10, base - 24), 180, 360, fill=STONE)
        s.rectangle((cx + 18, base - 10, cx + 34, base), fill=IRON)
    if k >= 2:
        whole = k == 2
        steps = ((90, 12), (68, 11), (46, 10), (24, 10)) if whole else ((90, 10), (66, 8), (40, 6))
        for i, (w, h) in enumerate(steps):
            b = base - sum(v for _, v in steps[:i])
            col = mix(STONE, gnd, 0.1 + 0.1 * i) if whole else mix(mix(STONE, (60, 60, 64), 0.35), gnd, 0.2)
            s.rectangle((cx - w, b - h, cx + w, b), fill=col)
        if whole:
            for tx in (-70, 70): s.rectangle((cx + tx - 5, base - 70, cx + tx + 5, base - 12), fill=mix(STONE, gnd, 0.2))   # towers stand
            s.rectangle((cx - 130, base + 14, cx + 130, base + 18), fill=mix(STONE, gnd, 0.3))                           # the Gasket wall up
            for px in (60, 320): s.ellipse((px - 22, base - 2, px + 22, base + 10), outline=BRONZE, width=2)           # flywheel plazas
        else:
            for tx in (-70, 70): s.polygon([(cx + tx - 6, base - 10), (cx + tx + 8, base - 10), (cx + tx + 14, base)], fill=mix(STONE, gnd, 0.4))  # fallen towers
            s.line((cx - 130, base + 16, cx + 130, base + 16), fill=mix(STONE, gnd, 0.5), width=2)                       # Gasket footing only
        mouth = FIRE if k in (2,) else ((70, 40, 30) if k == 3 else (255, 140, 60))
        for mx in (-28, 0, 28): s.rectangle((cx + mx - 4, base - 9, cx + mx + 4, base - 3), fill=mouth)
        if k == 4: s.ellipse((cx - 60, base + 24, cx + 60, base + 64), outline=hx("#C4A882"), width=2)              # small warm fan
    if k == 3:
        for (ex, ey, r) in ((70, hz + 70, 22), (320, hz + 90, 28)):        # craters
            s.ellipse((ex - r, ey - r * 0.35, ex + r, ey + r * 0.35), fill=(40, 26, 22), outline=FIRE)
    # the hill we stand on
    s.polygon([(0, FH), (0, FH - 40), (80, FH - 52), (170, FH - 44), (FW, FH - 18), (FW, FH)], fill=mix(gnd, (0, 0, 0), 0.45))
    img.paste(sub, (x, Y1)); d.rectangle((x, Y1, x + FW, Y1 + FH), outline=(18, 18, 18), width=2)
AGES = [("1 Intake: the gods run", "warm land, rivers, gods lit"), ("2 Compression: the Turning", "first bore shrine by a dead engine"),
        ("3 Power: the Temples", "Grand Engine whole, towers, Gasket up"), ("4 Exhaust: the Great Burnout", "craters, smoke from the gods"),
        ("5 The Stall: now", "frost, salt rivers, ruin, Cold Smoke + R1")]
for k, (t, sub) in enumerate(AGES):
    x = 24 + k * (FW + 10); frame(k, x); cap(x, Y1 + FH + 6, t, sub)
d.text((24, Y1 + FH + 60), "Same hill, same framing in all five: the player reads time by what stays (the site, the rivers' line, the far gods) and what changes (light, water, towers, smoke).",
       font=F(16), fill=WHITE)

# ---------- row 2: styles A / B / C ----------
Y2, SW, SH = 500, 640, 470
def panel(x, title, sub):
    d.rectangle((x, Y2, x + SW, Y2 + SH), fill=(52, 50, 50), outline=(18, 18, 18), width=2); cap(x + 12, Y2 + 10, title, sub)
ghost = mix((52, 50, 50), (110, 104, 96), 0.45)
# A: bore temple
x = 24; panel(x, "A  Bore temples (LOCKED)", "root: the cylinder bore. Wilds, Deep; small shrines at Home")
cx, cy = x + SW // 2, Y2 + 290
d.ellipse((cx - 170, cy - 170, cx + 170, cy + 170), outline=ghost, width=10); d.ellipse((cx - 120, cy - 120, cx + 120, cy + 120), outline=ghost, width=3)
d.rectangle((cx - 60, cy - 60, cx + 60, cy + 120), fill=STONE); d.pieslice((cx - 60, cy - 120, cx + 60, cy), 180, 360, fill=mix(STONE, BRONZE, 0.25))
for i in range(5): d.line((cx - 60, cy - 40 + i * 32, cx + 60, cy - 40 + i * 32), fill=mix(STONE, (40, 40, 40), 0.3), width=2)
d.rectangle((cx - 18, cy + 60, cx + 18, cy + 120), fill=(30, 28, 28))                                           # door
d.rectangle((cx - 10, cy + 120, cx + 10, cy + 170), fill=(24, 22, 22))                                         # shaft down to a god
d.text((cx + 70, cy + 130), "shaft goes down to a god", font=F(14), fill=GREY)
d.text((x + 14, Y2 + SH - 28), "Round tower = bore, dome = piston crown. Stone + bronze ring bands.", font=F(15), fill=WHITE)
# B: gear liturgy
x = 24 + SW + 12; panel(x, "B  Gear liturgy (LOCKED)", "root: flywheel and gears. Outskirts, Deep")
cx, cy = x + SW // 2, Y2 + 290
for r in (168, 132): d.ellipse((cx - r, cy - r, cx + r, cy + r), outline=ghost, width=6)
for i in range(24):
    a = i * math.pi / 12; d.line((cx + 132 * math.cos(a), cy + 132 * math.sin(a), cx + 168 * math.cos(a), cy + 168 * math.sin(a)), fill=ghost, width=8)
d.ellipse((cx - 120, cy - 40, cx + 120, cy + 40), fill=mix(STONE, (60, 60, 60), 0.2), outline=BRONZE, width=4)    # plaza disc
for i in range(16):
    a = i * math.pi / 8; d.rectangle((cx + 128 * math.cos(a) - 5, cy + 44 * math.sin(a) - 5, cx + 128 * math.cos(a) + 5, cy + 44 * math.sin(a) + 5), fill=BRONZE)
d.ellipse((cx - 60, cy - 160, cx + 60, cy - 40), fill=BDARK, outline=BRONZE, width=6)                              # round seal-door
d.line((cx - 60, cy - 100, cx + 60, cy - 100), fill=BRONZE, width=3); d.line((cx, cy - 160, cx, cy - 40), fill=BRONZE, width=3)
d.text((x + 14, Y2 + SH - 28), "Toothed halos, flywheel plazas, round seal-doors (the plus cut in).", font=F(15), fill=WHITE)
# C: firing-order script
x = 24 + 2 * (SW + 12); panel(x, "C  Firing-order script (LOCKED)", "root: timing marks. Everywhere; densest at the edge")
cx, cy = x + SW // 2, Y2 + 270
d.ellipse((cx - 180, cy - 180, cx + 180, cy + 180), outline=ghost, width=4)
for i in range(72):
    a = i * math.pi / 36; L = 26 if i % 9 == 0 else 12
    d.line((cx + 180 * math.cos(a), cy + 180 * math.sin(a), cx + (180 - L) * math.cos(a), cy + (180 - L) * math.sin(a)), fill=ghost, width=3)
d.rectangle((cx - 150, cy - 70, cx + 150, cy + 110), fill=STONE)
for row in range(4):                                     # 1-3-4-2 written as dots per firing step, notches as strokes
    yy = cy - 50 + row * 42
    for j, n in enumerate((1, 3, 4, 2)):
        bx = cx - 130 + j * 70
        for q in range(n): d.ellipse((bx + q * 12, yy, bx + q * 12 + 8, yy + 8), fill=mix(STONE, (30, 28, 26), 0.6))
        d.line((bx + 52, yy - 4, bx + 52, yy + 14), fill=mix(STONE, (30, 28, 26), 0.6), width=3)
d.text((cx - 150, cy + 120), "1-3-4-2: dots = cylinder, notch = stroke", font=F(14), fill=GREY)
d.text((x + 14, Y2 + SH - 28), "No letters, no faces. Also on HUD dials (PROPOSED, ch 9 H2).", font=F(15), fill=WHITE)

# ---------- row 3: tally wall + service plate ----------
Y3 = Y2 + SH + 24
cap(24, Y3, "Tally wall (PROPOSED story carrier, texture study)", "rows of strokes; the last rows crowd together, then stop mid-row = the redline coming")
tw = Image.new("RGB", (1180, 330), STONE); t = ImageDraw.Draw(tw); random.seed(3)
for by in range(0, 330, 55):
    off = 0 if (by // 55) % 2 == 0 else 60
    for bx in range(-off, 1180, 120):
        c = mix(STONE, (110, 100, 88), random.random() * 0.5); t.rectangle((bx + 2, by + 2, bx + 118, by + 53), fill=c)
for r in range(9):
    yy = 20 + r * 34; gap = max(5, 26 - r * 2.6); n = int(1100 / gap) if r < 8 else int(560 / gap)
    for i in range(n):
        xx = 30 + i * gap; t.line((xx, yy, xx, yy + 22), fill=(52, 46, 40), width=3)
        if i % 4 == 3: t.line((xx - 3 * gap, yy + 11, xx, yy + 11), fill=(52, 46, 40), width=2)
tw = tw.resize((295, 82), Image.NEAREST).resize((1180, 330), Image.NEAREST)            # PS2-ish 64 px/m read
img.paste(tw, (24, Y3 + 50))
cap(1240, Y3, "Service plate (PROPOSED, texture study)", "bronze, stamped part marks; codex reads it")
pl = Image.new("RGB", (420, 260), BRONZE); p = ImageDraw.Draw(pl)
p.rectangle((6, 6, 413, 253), outline=BDARK, width=8)
for (rx, ry) in ((22, 22), (398, 22), (22, 238), (398, 238)): p.ellipse((rx - 9, ry - 9, rx + 9, ry + 9), fill=hx("#C99A52"), outline=BDARK)
p.ellipse((40, 50, 150, 160), outline=BDARK, width=7); p.line((95, 60, 95, 150), fill=BDARK, width=7); p.line((50, 105, 140, 105), fill=BDARK, width=7)
for j, n in enumerate((1, 3, 4, 2)):
    for q in range(n): p.ellipse((190 + j * 52 + (q % 2) * 16, 60 + (q // 2) * 16, 200 + j * 52 + (q % 2) * 16, 70 + (q // 2) * 16), fill=BDARK)
for i in range(12): p.line((190 + i * 17, 130, 190 + i * 17, 160 - (12 if i % 3 == 0 else 0)), fill=BDARK, width=4)
p.rectangle((40, 190, 380, 205), fill=mix(BRONZE, VERD, 0.6)); p.rectangle((40, 214, 300, 226), fill=mix(BRONZE, VERD, 0.4))
pl = pl.resize((105, 65), Image.NEAREST).resize((420, 260), Image.NEAREST)
img.paste(pl, (1240, Y3 + 50))
d.text((1680, Y3 + 60), "Codex shows the marks,", font=F(16), fill=WHITE); d.text((1680, Y3 + 84), "then the Master's plain", font=F(16), fill=WHITE)
d.text((1680, Y3 + 108), "reading under them:", font=F(16), fill=WHITE); d.text((1680, Y3 + 140), "\"Feed. Turn. Listen.", font=F(16, True), fill=BLUE)
d.text((1680, Y3 + 164), "Stop at the mark.\"", font=F(16, True), fill=BLUE); d.text((1680, Y3 + 200), "Never on the HUD.", font=F(16), fill=GREY)
d.text((24, Y3 + 400), "Both studies are shown at the PS2 read (64 px/m, nearest-neighbour): painted marks, no normal maps. Verdigris only in recesses.", font=F(16), fill=GREY)
img = img.crop((0, 0, W, Y3 + 432)); img.save(OUT); print("wrote", OUT, img.size)
