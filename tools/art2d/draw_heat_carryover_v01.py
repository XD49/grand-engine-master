"""Heat carry-over explore sheet v01 (2D only, no GPU).

Row 1: the engine face in five heat states (hot fading, base, cooling, cold,
overheat warning), each with a heat gauge under it.
Row 2: the two options for the cold frost, seen from above.
Output: reports/board/img/Art - Heat carry-over v01.png (exits if it exists).
"""
import math
import os
import random
import sys

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Heat carry-over v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)

W, H = 2000, 1220
BG = (34, 34, 36)
WHITE = (236, 236, 236)
GREY = (150, 150, 150)
ORANGE = (242, 166, 70)
GREEN = (94, 209, 106)
BLUE = (120, 170, 230)
RED = (230, 90, 70)

FIRE = (255, 122, 46)        # #FF7A2E
WHITEHEAT = (255, 217, 138)  # #FFD98A
STONE = (138, 128, 112)      # #8A8070
IRON = (92, 88, 82)          # #5C5852
BRONZE = (165, 122, 62)      # #A57A3E
FROST = (216, 220, 224)      # #D8DCE0
DUST = (122, 108, 90)        # #7A6C5A
YOURS = (242, 178, 38)       # #F2B226
EMBER = (150, 48, 30)
DEAD = (52, 48, 46)
OVER = (255, 246, 222)       # overheat core, whiter than white heat

F = "C:/Windows/Fonts/"
def font(sz, bold=False):
    return ImageFont.truetype(F + ("arialbd.ttf" if bold else "arial.ttf"), sz)

T_TITLE, T_H, T_B, T_S = font(40, True), font(26, True), font(19), font(16)

img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((40, 26), "Heat carry-over: how heat looks after the ship  (explore, v01, 2D sketch)", font=T_TITLE, fill=WHITE)
d.text((40, 78), "Option A (recommended): the engine's own light and pistons are the gauge; frost creeps in only as a look until power is back.",
       font=T_B, fill=GREY)

# ---------------------------------------------------------------- states
STATES = [
    dict(key="hot", name="1  Hot, fading", mouth=WHITEHEAT, rim=FIRE, glow=0.7, pist=4, smoke=3,
         shimmer=True, lamps=True, frost=0.0, gauge=0.72, sky=((40, 46, 66), (110, 80, 70)),
         notes=["Mouths white-hot, big glow", "Pistons fast, long blur", "Heat shimmer over the mouths",
                "Glow shrinks a little each beat"]),
    dict(key="base", name="2  Base", mouth=FIRE, rim=(200, 80, 30), glow=0.6, pist=2, smoke=2,
         shimmer=False, lamps=True, frost=0.0, gauge=0.42, sky=((40, 46, 66), (110, 80, 70)),
         notes=["Steady orange mouths", "Pistons at normal beat", "Lamps on, no bonus look",
                "This is the 'resting' picture"]),
    dict(key="cool", name="3  Cooling", mouth=EMBER, rim=(110, 40, 26), glow=0.25, pist=1, smoke=1,
         shimmer=False, lamps="flicker", frost=0.35, gauge=0.2, sky=((34, 40, 58), (80, 70, 74)),
         notes=["Mouths dull red embers", "Pistons slow, short blur", "Lamps flicker, rime starts",
                "at the far edge (look only)"]),
    dict(key="cold", name="4  Cold", mouth=DEAD, rim=(40, 38, 36), glow=0.0, pist=0, smoke=0,
         shimmer=False, lamps=False, frost=0.85, gauge=0.03, sky=((26, 30, 44), (58, 62, 74)),
         notes=["Mouths dark, pistons stopped", "Frost caps the piston heads", "Factory lamps off",
                "Ring 0 stays a warm spark"]),
    dict(key="over", name="5  Overheat warning", mouth=OVER, rim=WHITEHEAT, glow=0.85, pist=5, smoke=4,
         shimmer=True, lamps=True, frost=0.0, gauge=0.96, sky=((40, 46, 66), (110, 80, 70)),
         notes=["Mouths past white, pulse 2x/s", "Vents hiss steam jets", "Soot rays start round the",
                "tower tops (burn-scar preview)"]),
]

PX, PY, PW, PH = 40, 130, 372, 430
GAP = (W - 2 * PX - 5 * PW) // 4


def lerp(a, b, t):
    return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))


def panel(x0, st):
    y0 = PY
    rnd = random.Random(hash(st["key"]) & 0xFFFF)
    layer = Image.new("RGB", (PW, PH), BG)
    ld = ImageDraw.Draw(layer)
    top, hor = st["sky"]
    gy = 300
    for y in range(gy):
        ld.line([(0, y), (PW, y)], fill=lerp(top, hor, y / gy))
    # ground
    ld.rectangle([0, gy, PW, PH], fill=DUST)
    # frost creeping from the panel sides (look only)
    fr = st["frost"]
    if fr > 0:
        for side in (0, 1):
            reach = int(PW * 0.48 * fr)
            for i in range(90):
                yy = gy + rnd.randint(0, PH - gy)
                ln = int(reach * rnd.uniform(0.5, 1.0))
                xa = 0 if side == 0 else PW - ln
                ld.rectangle([xa, yy, xa + ln, yy + rnd.randint(3, 9)], fill=FROST)
        # rime on the sky edge (cold air)
        for i in range(int(40 * fr)):
            xx = rnd.choice([rnd.randint(0, 40), rnd.randint(PW - 40, PW)])
            yy = rnd.randint(0, gy)
            ld.point((xx, yy), fill=FROST)
    # engine block
    bx0, bx1, by0, by1 = 86, 286, 150, 300
    ld.polygon([(bx0, by1), (bx0 + 14, by0), (bx1 - 14, by0), (bx1, by1)], fill=STONE)
    ld.rectangle([bx0 + 10, by0 + 40, bx1 - 10, by0 + 54], fill=IRON)
    # Grand-engine tower tops (pistons)
    for i, px in enumerate((130, 242)):
        ld.rectangle([px - 14, by0 - 70, px + 14, by0], fill=IRON)
        bob = [0, 18, 10, 26, 4, 30][st["pist"]] * (1 if i == 0 else -1)
        head_y = by0 - 110 + bob // 2
        ld.rectangle([px - 20, head_y, px + 20, head_y + 22], fill=BRONZE)
        ld.rectangle([px - 6, head_y + 22, px + 6, by0 - 70], fill=(70, 66, 62))
        # speed blur marks
        for k in range(st["pist"]):
            yy = head_y - 8 - k * 9
            ld.line([(px - 18 + k * 2, yy), (px + 18 - k * 2, yy)], fill=(200, 190, 170), width=2)
        if st["key"] == "cold":
            ld.rectangle([px - 21, head_y - 6, px + 21, head_y + 2], fill=FROST)
        if st["key"] == "over":
            for a in range(0, 360, 30):
                r0, r1 = 26, 26 + rnd.randint(16, 30)
                ca, sa = math.cos(math.radians(a)), math.sin(math.radians(a))
                ld.line([(px + ca * r0, head_y + 11 + sa * r0), (px + ca * r1, head_y + 11 + sa * r1)],
                        fill=(36, 30, 28), width=3)
    if st["key"] == "cold":
        ld.line([(bx0 + 14, by0), (bx1 - 14, by0)], fill=FROST, width=5)
    # mouths
    mouths = [(116, 220), (176, 220), (236, 220)]
    for mx, my in mouths:
        ld.rounded_rectangle([mx - 22, my - 26, mx + 22, my + 30], radius=10, fill=st["rim"])
        ld.rounded_rectangle([mx - 15, my - 18, mx + 15, my + 24], radius=8, fill=st["mouth"])
    # factory lamps (yours yellow + working green) on the ground
    for lx in (34, 330):
        ld.rectangle([lx - 2, gy + 10, lx + 2, gy + 56], fill=IRON)
        on = st["lamps"]
        c = YOURS if on is True else ((150, 120, 50) if on == "flicker" else (70, 66, 60))
        ld.ellipse([lx - 8, gy + 2, lx + 8, gy + 18], fill=c)
        g = GREEN if on is True else ((70, 110, 74) if on == "flicker" else (60, 64, 60))
        ld.ellipse([lx - 4, gy + 24, lx + 4, gy + 32], fill=g)
    # ring 0 warm spark (always)
    ld.ellipse([176 - 26, gy + 70, 176 + 26, gy + 88], fill=(120, 80, 50))
    # glow halo (light only from heat)
    if st["glow"] > 0:
        halo = Image.new("RGB", (PW, PH), (0, 0, 0))
        hd = ImageDraw.Draw(halo)
        gcol = st["mouth"] if st["key"] != "cool" else (180, 60, 30)
        rr = int(70 * st["glow"])
        for mx, my in mouths:
            hd.ellipse([mx - rr, my - rr, mx + rr, my + rr], fill=tuple(int(c * min(1, st["glow"])) for c in gcol))
        hd.ellipse([176 - 140 * st["glow"], gy + 20, 176 + 140 * st["glow"], gy + 120],
                   fill=tuple(int(c * 0.6 * min(1, st["glow"])) for c in gcol))
        halo = halo.filter(ImageFilter.GaussianBlur(26))
        layer = Image.composite(layer, layer, Image.new("L", (PW, PH), 255))
        from PIL import ImageChops
        layer = ImageChops.add(layer, halo)
        ld = ImageDraw.Draw(layer)
        # redraw mouth cores on top so they stay crisp
        for mx, my in mouths:
            ld.rounded_rectangle([mx - 15, my - 18, mx + 15, my + 24], radius=8, fill=st["mouth"])
    # shimmer
    if st["shimmer"]:
        for mx, my in mouths:
            for k in range(3):
                pts = [(mx - 10 + k * 10 + 4 * math.sin(t / 4.0), my - 34 - t) for t in range(0, 40, 2)]
                ld.line(pts, fill=(250, 220, 180), width=1)
    # smoke
    for k in range(st["smoke"]):
        for px in (130, 242):
            r = 10 + k * 7
            cx, cy = px + k * 12, 34 - k * 4 + 10
            ld.ellipse([cx - r, cy - r // 2, cx + r, cy + r // 2], fill=(96, 92, 92))
    # steam jets for overheat
    if st["key"] == "over":
        for sx, dirn in ((bx0 + 4, -1), (bx1 - 4, 1)):
            for k in range(6):
                ld.line([(sx, 180 + k * 3), (sx + dirn * (40 + k * 8), 168 + k * 6)], fill=(235, 235, 240), width=2)
        # pulse rings round mouths
        for mx, my in mouths:
            ld.rounded_rectangle([mx - 30, my - 34, mx + 30, my + 38], radius=14, outline=OVER, width=2)
    img.paste(layer, (x0, y0))
    d.rectangle([x0, y0, x0 + PW, y0 + PH], outline=(70, 70, 74), width=2)
    tw = d.textlength(st["name"], font=T_H)
    d.rectangle([x0 + 4, y0 + 4, x0 + 16 + tw, y0 + 38], fill=(34, 34, 36))
    d.text((x0 + 10, y0 + 8), st["name"], font=T_H, fill=WHITE)
    # gauge
    gy0 = y0 + PH + 16
    bands = [(0.0, 0.12, (90, 110, 140), "cold"), (0.12, 0.3, (120, 70, 50), "cool"),
             (0.3, 0.55, (200, 110, 50), "base"), (0.55, 0.88, (250, 190, 110), "hot"),
             (0.88, 1.0, (250, 245, 230), "over")]
    for a, b, c, nm in bands:
        d.rectangle([x0 + int(PW * a), gy0, x0 + int(PW * b), gy0 + 16], fill=c)
        d.text((x0 + int(PW * a) + 3, gy0 + 19), nm, font=T_S, fill=GREY)
    mx = x0 + int(PW * st["gauge"])
    d.polygon([(mx - 9, gy0 - 12), (mx + 9, gy0 - 12), (mx, gy0 + 2)], fill=WHITE)
    ty = gy0 + 46
    for n in st["notes"]:
        d.text((x0 + 4, ty), n, font=T_B, fill=WHITE)
        ty += 24


for i, st in enumerate(STATES):
    panel(PX + i * (PW + GAP), st)

# arrows between panels: time passes after the ship
ay = PY + PH // 2
for i in range(3):
    xa = PX + (i + 1) * (PW + GAP) - GAP + 2
    d.polygon([(xa, ay - 10), (xa + GAP - 4, ay), (xa, ay + 10)], fill=ORANGE)
x5 = PX + 4 * (PW + GAP)
d.rectangle([x5 + 6, PY + 44, x5 + 252, PY + 68], fill=BG)
d.text((x5 + 12, PY + 46), "side branch: F again while hot", font=T_S, fill=ORANGE)

# ---------------------------------------------------------------- row 2: frost options from above
RY = 830
d.line([(40, RY - 20), (W - 40, RY - 20)], fill=(70, 70, 74), width=2)
d.text((40, RY - 6), "The cold frost, seen from above (one quarter open, stage 2, R 65)", font=T_H, fill=WHITE)


def topdown(x0, y0, size, frost_r, rime, label, lab_col):
    s = size
    d.rectangle([x0, y0, x0 + s, y0 + s], fill=FROST)
    cx, cy = x0 + s // 2, y0 + s // 2
    R = int(s * 0.42)
    # build area (lit only in the open quarter = south-east here)
    r = int(R * frost_r)
    d.pieslice([cx - r, cy - r, cx + r, cy + r], 0, 90, fill=DUST)
    d.ellipse([cx - 18, cy - 18, cx + 18, cy + 18], fill=(170, 110, 60))  # ring 0 warm
    # full-size dashed outline = today's R 65
    for a in range(0, 90, 6):
        a0, a1 = math.radians(a), math.radians(a + 3)
        d.line([(cx + R * math.cos(a0), cy + R * math.sin(a0)), (cx + R * math.cos(a1), cy + R * math.sin(a1))],
               fill=(60, 60, 64), width=3)
    if rime:
        rnd = random.Random(7)
        for i in range(260):
            a = math.radians(rnd.uniform(0, 90))
            rr = R * rnd.uniform(0.72, 1.0)
            px, py = cx + rr * math.cos(a), cy + rr * math.sin(a)
            d.ellipse([px - 3, py - 2, px + 3, py + 2], fill=(236, 240, 246))
    d.rectangle([x0, y0, x0 + s, y0 + s], outline=(70, 70, 74), width=2)
    d.text((x0, y0 + s + 6), label, font=T_S, fill=lab_col)


S = 210
ox = 40
d.text((ox, RY + 34), "A  Frost is a look (recommended)", font=T_H, fill=ORANGE)
topdown(ox, RY + 74, S, 1.0, False, "Base: frost line at R 65", WHITE)
topdown(ox + S + 30, RY + 74, S, 1.0, True, "Cold: rime grows over the edge", WHITE)
for i, n in enumerate([
    "Build area never changes; you can still build",
    "to the dashed line. Rime is thin white flecks on",
    "top of the ground, not snow, so the line stays",
    "readable. It melts in 3 s when you press F.",
]):
    d.text((ox + 2 * S + 70, RY + 90 + i * 26), n, font=T_B, fill=WHITE)

ox2 = 1020
d.text((ox2, RY + 34), "B  Frost line really moves", font=T_H, fill=BLUE)
topdown(ox2, RY + 74, S, 1.0, False, "Base: frost line at R 65", WHITE)
topdown(ox2 + S + 30, RY + 74, S, 0.68, False, "Cold: build area shrinks", WHITE)
for i, n in enumerate([
    "Only if Systems makes cold shrink the build area.",
    "The frost must then really move (the frost line",
    "always tells the truth). Breaks the locked",
    "'warm edge never shrinks'; buildings left out",
    "in the cold need a new look (frozen, dark).",
]):
    d.text((ox2 + 2 * S + 70, RY + 90 + i * 26), n, font=T_B, fill=WHITE)

d.text((40, H - 46),
       "Colours: fire #FF7A2E, white heat #FFD98A, overheat core #FFF6DE (new, needs a yes). Tell orange #FF7040 and danger red #FF3B2E are NOT used.",
       font=T_S, fill=GREY)
d.text((40, H - 24), "Sketch only, no GPU. Shapes are stand-ins for the Grand Engine face; the light and frost are what to judge.",
       font=T_S, fill=GREY)

img.save(OUT)
print("wrote", OUT)
