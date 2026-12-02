"""World Book ch 4 (Places), Art sheet v01. Office Art Director, 2026-12-02. Pillow only, no GPU.
Row 1: region strip Home -> Cold Smoke (same camera height). Row 2: the court from above at heat stage 0 and stage 2.
Row 3: Gasket footing | Blow-by at a port | barrier options (chasm / frozen sea / cliff).
Run: python tools/art2d/draw_ch4_places_v01.py
"""
import os, sys, math, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Ch4 places v02.png")
if os.path.exists(OUT): sys.exit("exists, bump the version")
W, H = 2000, 2000
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY, BLUE = (242, 166, 70), (236, 236, 236), (160, 160, 160), (120, 200, 255)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
mix = lambda a, b, t: tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
STONE, BRONZE, FIRE, SMOKE, FROST, LANT = hx("#8A8070"), hx("#A57A3E"), hx("#FF7A2E"), hx("#6B5A4A"), hx("#D8DCE0"), hx("#FFB04A")
COOL, SALT, STEEL, YOURS = hx("#9FC2A0"), hx("#ECE8DC"), hx("#6B6E78"), hx("#F2B226")
random.seed(7)

d.text((24, 14), "World Book ch 4: Places, Art sheet v02 (2D)", font=F(32, True), fill=ORANGE)
d.text((24, 54), "Map, court, Gasket, rings, heat rule, frost look, Blow-by = rolling bank: LOCKED. Region looks, footing look, barrier options: DRAFT/PROPOSED. M1 = Home only (Systems).",
       font=F(16), fill=GREY)

# ---------- row 1: regions ----------
FW, FH, Y1 = 380, 300, 96
REG = [  # name, sky top, sky horizon, band(h, colour), ground, ground far, extras
    ("Home", "#8FA6C2", "#D8DDE0", None, "#9A8F80", "#8E8678"),
    ("Outskirts", "#8A9AB4", "#C9C2B6", (14, "#7A6656"), "#8C8270", "#A49A88"),
    ("Wilds", "#7E8AA0", "#B8AEA4", (30, "#6E5A4C"), "#5A5450", "#7A4E3E"),
    ("Deep", "#5E667A", "#8E8890", (60, "#5A4C44"), "#2E2E32", "#45464C"),
    ("The Cold Smoke", "#2E2A2A", "#4E4440", (150, "#3E3634"), "#7C7A78", "#5E5A58")]
def region(k, x):
    name, top, hor, band, g1, g2 = REG[k]
    sub = Image.new("RGB", (FW, FH)); s = ImageDraw.Draw(sub); hz = 170
    top, hor, g1, g2 = hx(top), hx(hor), hx(g1), hx(g2)
    for y in range(hz): s.line((0, y, FW, y), fill=mix(top, hor, y / hz))
    if band: s.rectangle((0, hz - band[0], FW, hz), fill=mix(hx(band[1]), hor, 0.25))
    for y in range(hz, FH): s.line((0, y, FW, y), fill=mix(g2, g1, (y - hz) / (FH - hz)))
    if k == 0:                       # engine, warm patch, script-dot paving
        for i, (w, h) in enumerate(((120, 18), (90, 16), (60, 14), (30, 12))):
            b = hz + 20 - sum(v for _, v in ((120, 18), (90, 16), (60, 14), (30, 12))[:i]); s.rectangle((190 - w, b - h, 190 + w, b), fill=mix(STONE, hor, 0.15 + i * 0.05))
        for mx in (-40, 0, 40): s.rectangle((190 + mx - 5, hz + 8, 190 + mx + 5, hz + 16), fill=FIRE)
        s.ellipse((60, hz + 60, 320, hz + 150), fill=mix(g1, hx("#7A8A5A"), 0.35))            # last living patch on warm ground
        for i in range(30): px, py = random.randint(20, 360), random.randint(hz + 30, FH - 10); s.ellipse((px, py, px + 3, py + 3), fill=mix(g1, (60, 56, 50), 0.6))
    if k == 1:                       # dead orchards in rows, cobbles, cart ruts
        for r in range(3):
            for i in range(9):
                tx, ty = 30 + i * 40 + r * 10, hz + 20 + r * 30; s.line((tx, ty, tx, ty - 22 + r * 2), fill=(80, 70, 62), width=2)
                s.line((tx, ty - 14, tx - 6, ty - 22), fill=(80, 70, 62)); s.line((tx, ty - 12, tx + 6, ty - 20), fill=(80, 70, 62))
        s.line((0, FH - 40, FW, FH - 90), fill=mix(g1, FROST, 0.4), width=3); s.line((0, FH - 30, FW, FH - 80), fill=mix(g1, FROST, 0.4), width=3)
        s.ellipse((240, hz - 30, 300, hz + 10), outline=BRONZE, width=3)                                # B: a flywheel plaza far off
    if k == 2:                       # red scree, salt pan, a bore shrine (A), first crater
        s.ellipse((40, hz + 70, 220, hz + 110), fill=SALT, outline=COOL, width=3)
        s.polygon([(250, FH), (300, hz + 40), (380, hz + 60), (380, FH)], fill=hx("#7A4E3E"))
        s.rectangle((300, hz - 46, 322, hz + 4), fill=STONE); s.pieslice((300, hz - 58, 322, hz - 34), 180, 360, fill=STONE)
        for i in range(12): px = random.randint(0, 380); s.polygon([(px, FH - 4), (px + 10, FH - 18), (px + 22, FH - 4)], fill=mix(FROST, (120, 120, 124), 0.4))
    if k == 3:                       # machined black rock, open shafts with rime fog, grand temples
        for tx, h in ((80, 110), (180, 150), (290, 90)):
            s.rectangle((tx - 22, hz - h, tx + 22, hz), fill=mix(STONE, (40, 40, 44), 0.35)); s.pieslice((tx - 22, hz - h - 22, tx + 22, hz - h + 22), 180, 360, fill=mix(STONE, (40, 40, 44), 0.35))
        for sx in (110, 260):
            s.ellipse((sx - 40, hz + 60, sx + 40, hz + 84), fill=(10, 10, 12)); s.ellipse((sx - 60, hz + 40, sx + 60, hz + 80), outline=mix(FROST, g1, 0.5), width=6)
    if k == 4:                       # grey soot-snow, half-buried script wall + giant part, lanterns
        s.rectangle((40, hz + 30, 200, hz + 60), fill=mix(STONE, g1, 0.5))
        for i in range(14): s.ellipse((48 + i * 11, hz + 40, 54 + i * 11, hz + 46), fill=(60, 56, 54))
        s.pieslice((220, hz - 40, 360, hz + 100), 180, 360, fill=mix(STONE, g1, 0.55))
        for (lx, ly) in ((110, hz + 4), (300, hz + 20)): s.ellipse((lx - 4, ly - 4, lx + 4, ly + 4), fill=LANT)
        for i in range(160): px, py = random.randint(0, FW), random.randint(0, FH); s.point((px, py), fill=(150, 146, 144))
    if k in (1, 2): s.text((6, FH - 18), "", fill=WHITE)
    img.paste(sub, (x, Y1)); d.rectangle((x, Y1, x + FW, Y1 + FH), outline=(18, 18, 18), width=2)
NOTES = ["C on the engine, small A shrines. Tan-grey dust,\nnot red. Still air. Last living patch.",
         "B + C. Frozen dirt, dead orchards in rows,\ncart ruts. Brown band low on the horizon.",
         "A + C. Iron rock, red scree, salt pans\n(coolant green rim), first craters.",
         "A + B + C, grandest. Black machined rock,\nopen shafts in rime fog. Smoke wall.",
         "C only, half buried. Grey soot-snow always\nfalling; lanterns the only warm light."]
for k in range(5):
    x = 24 + k * (FW + 10); region(k, x)
    d.text((x, Y1 + FH + 6), "%d  %s" % (k + 1, REG[k][0]), font=F(19, True), fill=ORANGE)
    d.multiline_text((x, Y1 + FH + 32), NOTES[k], font=F(14), fill=GREY, spacing=3)
d.text((24, Y1 + FH + 80), "Same camera height in all five. Going out: the brown band climbs, light gets colder, wind and grey snow grow. Warm light only = engine fire and Siphon lanterns. Coolant green = the world's water.",
       font=F(16), fill=WHITE)

# ---------- row 2: court from above ----------
Y2 = Y1 + FH + 150; S = 3.4                       # px per m
def court(ox, stage, lit):
    cx, cy = ox + 420, Y2 + 420
    m = lambda v: v * S
    d.rectangle((cx - m(120), cy - m(120), cx + m(120), cy + m(120)), fill=mix(FROST, (120, 124, 130), 0.25))   # map 240 m
    R = {0: 50, 2: 80}[stage]
    heat = Image.new("L", (int(m(240)), int(m(240)))); hd = ImageDraw.Draw(heat); hc = m(120)
    qa = {"S": (45, 135), "E": (-45, 45), "N": (225, 315), "W": (135, 225)}
    for q in lit: hd.pieslice((hc - m(R), hc - m(R), hc + m(R), hc + m(R)), qa[q][0], qa[q][1], fill=255)
    hd.ellipse((hc - m(16.5), hc - m(16.5), hc + m(16.5), hc + m(16.5)), fill=255)                                # ring 0 always warm
    heat = heat.filter(ImageFilter.GaussianBlur(5))
    img.paste(Image.new("RGB", heat.size, hx("#8E8274")), (int(cx - hc), int(cy - hc)), heat)
    dd = ImageDraw.Draw(img)
    HF = 24.5                                                                                                     # rings are measured from the face (ch 4 §3)
    def rsq(dist, **kw):
        a = m(HF + dist); dd.rounded_rectangle((cx - a, cy - a, cx + a, cy + a), radius=m(dist), **kw)
    rsq(16.5, outline=hx("#C88A4A"), width=3)                                                                       # ring 0 always warm
    for r0, r1 in ((14.5, 16.5), (32, 38), (56, 66)):
        for r in (r0, r1): rsq(r, outline=hx("#4A4A4E"), width=1)
        rr = HF + (r0 + r1) / 2
        for side in range(4):
            for t in (-0.55, -0.15, 0.3, 0.7):
                if r0 > 50 and abs(t) < 0.3: continue                                                             # ring 2: keep the port lanes clear
                px, py = [(t * rr, rr), (rr, t * rr), (t * rr, -rr), (-rr, t * rr)][side]
                bx, by = cx + m(px), cy + m(py); w = random.randint(5, 9)
                dd.polygon([(bx - w, by - 2), (bx - 3, by - w + 1), (bx + w - 1, by - 3), (bx + w, by + 3), (bx + 1, by + w - 2), (bx - w + 2, by + 4)], fill=hx("#5A6878"), outline=hx("#D8DCE0"))
    g = 73.5                                                                                                      # Gasket 49 m out from a 24.5 m half face
    for side in range(4):
        for half in (-1, 1):
            if side in (0, 2):
                y = cy + (g if side == 0 else -g) * S; dd.line((cx + half * m(12.5), y, cx + half * m(g), y), fill=STONE, width=6)
            else:
                x = cx + (g if side == 1 else -g) * S; dd.line((x, cy + half * m(12.5), x, cy + half * m(g)), fill=STONE, width=6)
    dd.rectangle((cx - m(24.5), cy - m(24.5), cx + m(24.5), cy + m(24.5)), fill=hx("#6E6862"), outline=(30, 30, 30))
    dd.rectangle((cx - m(12), cy - m(12), cx + m(12), cy + m(12)), fill=hx("#7A7468"))
    dd.ellipse((cx - m(R), cy - m(R), cx + m(R), cy + m(R)), outline=YOURS, width=1)
    dd.text((cx - 30, cy + m(24.5) + 4), "S face", font=F(13, True), fill=WHITE)
    dd.text((ox + 4, Y2 - 30), "Stage %d: R %d m, open faces: %s" % (stage, R, " + ".join(sorted(lit, key="SENW".index))), font=F(19, True), fill=ORANGE)
court(24, 0, {"S"}); court(890, 2, {"S", "E"})
d = ImageDraw.Draw(img)
lx = 1770 - 20
for i, t in enumerate(["map 240 m", "Gasket 49 m out,", "25 m port per face", "rings 0 / 1 / 2", "(frozen ore blobs,", "rings from the face)", "heat = build area", "yellow = heat edge, frost out", "orange = ring 0 always warm"]):
    d.text((1730, Y2 + 40 + i * 26), t, font=F(15), fill=WHITE if i % 2 == 0 else GREY)
d.text((1730, Y2 + 300), "North up. Stage 2", font=F(15), fill=GREY); d.text((1730, Y2 + 322), "shows E open as an", font=F(15), fill=GREY)
d.text((1730, Y2 + 344), "example: faces open on", font=F(15), fill=GREY); d.text((1730, Y2 + 366), "the pry-bar clock.", font=F(15), fill=GREY)

# ---------- row 3: footing | Blow-by | barrier ----------
Y3 = Y2 + 850
d.text((24, Y3), "Gasket footing (PROPOSED P4-2)", font=F(20, True), fill=ORANGE)
fx, fy = 24, Y3 + 34
d.rectangle((fx, fy, fx + 560, fy + 330), fill=hx("#9AA4B4"))
d.rectangle((fx, fy + 260, fx + 560, fy + 330), fill=mix(FROST, (120, 120, 124), 0.2))
for i in range(7):                                                           # old stone footing, broken top course with tick lines
    bx = fx + 10 + i * 78; d.rectangle((bx, fy + 190, bx + 74, fy + 262), fill=mix(STONE, (90, 86, 80), random.random() * 0.4), outline=(70, 66, 60))
    for t in range(6): d.line((bx + 6 + t * 12, fy + 196, bx + 6 + t * 12, fy + 206), fill=(60, 56, 50), width=2)
for i in range(7):                                                           # the Master's steel wall bolted on top, 4 m
    bx = fx + 10 + i * 78; d.rectangle((bx, fy + 70, bx + 76, fy + 190), fill=STEEL, outline=(50, 52, 58))
    for (rx, ry) in ((8, 8), (66, 8), (8, 108), (66, 108)): d.ellipse((bx + rx - 3, fy + 70 + ry - 3, bx + rx + 3, fy + 70 + ry + 3), fill=hx("#8E9199"))
    d.rectangle((bx, fy + 168, bx + 76, fy + 186), fill=YOURS)
    for st in range(4): d.polygon([(bx + st * 20, fy + 186), (bx + st * 20 + 10, fy + 186), (bx + st * 20 + 20, fy + 168), (bx + st * 20 + 10, fy + 168)], fill=(30, 30, 30))
d.text((fx + 8, fy + 300), "old below (stone, C ticks) / new above (bolted steel, 4 m). Never mixed.", font=F(14, True), fill=(30, 30, 30))
d.text((fx, fy + 340), "Walls on the footing are always buildable, even in frost:", font=F(15), fill=WHITE)
d.text((fx, fy + 362), "the Master reseals the Gasket (GM P4-1).", font=F(15), fill=WHITE)

bx0 = 620
d.text((bx0, Y3), "Blow-by at a Gasket port (LOCKED: rolling bank)", font=F(20, True), fill=ORANGE)
sub = Image.new("RGB", (600, 330), hx("#4A4C5A")); s = ImageDraw.Draw(sub)
for y in range(330): s.line((0, y, 600, y), fill=mix(hx("#3A3E4C"), mix(FROST, (120, 120, 124), 0.4), y / 330))
s.rectangle((0, 230, 600, 330), fill=mix(FROST, (110, 110, 116), 0.3))
s.rectangle((300, 230, 600, 330), fill=hx("#8E8274"))                                  # thawed side (our side, right)
s.rectangle((0, 150, 210, 240), fill=STONE); s.rectangle((390, 150, 600, 240), fill=STONE)  # Gasket port 25 m gap
fog = Image.new("L", (600, 330)); fd = ImageDraw.Draw(fog)
for i in range(40):
    px, py, r = random.randint(-40, 330), random.randint(60, 300), random.randint(40, 90)
    fd.ellipse((px - r, py - r * 0.6, px + r, py + r * 0.6), fill=210 - int(px / 2))
fog = fog.filter(ImageFilter.GaussianBlur(14))
sub.paste(Image.new("RGB", (600, 330), hx("#3A3230")), (0, 0), fog); s = ImageDraw.Draw(sub)
for (lx, ly) in ((120, 200), (190, 170), (250, 230), (90, 260)): s.ellipse((lx - 5, ly - 5, lx + 5, ly + 5), fill=LANT)
s.line((300, 230, 300, 330), fill=FROST, width=3); s.text((306, 300), "frost line", fill=WHITE, font=F(13))
img.paste(sub, (bx0, Y3 + 34)); d = ImageDraw.Draw(img)
d.text((bx0, Y3 + 374), "The bank rolls through the port and thins at the frost line;", font=F(15), fill=WHITE)
d.text((bx0, Y3 + 396), "lanterns show first, raiders step out near the base.", font=F(15), fill=WHITE)

cx0 = 1250
d.text((cx0, Y3), "The barrier: 3 options (PROPOSED P4-3)", font=F(20, True), fill=ORANGE)
for i, (t, kind) in enumerate((("A  Chasm", 0), ("B  Frozen sea", 1), ("C  Cliff wall", 2))):
    tw, th = 230, 150; x = cx0 + (i % 3) * 0 ; y = Y3 + 34 + i * 0
    sub = Image.new("RGB", (720, 110)); s = ImageDraw.Draw(sub)
    for yy in range(110): s.line((0, yy, 720, yy), fill=mix(hx("#4E4440"), hx("#6A6670"), yy / 110))
    s.rectangle((470, 10, 560, 60), fill=mix(SMOKE, hx("#6A6670"), 0.4)); s.rectangle((440, 40, 590, 60), fill=mix(SMOKE, hx("#6A6670"), 0.4))   # R1 god, pale
    if kind == 0: s.rectangle((0, 70, 720, 110), fill=hx("#7C7A78")); s.polygon([(200, 70), (520, 70), (470, 110), (250, 110)], fill=(14, 12, 12))
    if kind == 1: s.rectangle((0, 60, 720, 110), fill=mix(FROST, hx("#9FB0C0"), 0.5)); s.line((0, 62, 720, 62), fill=WHITE, width=2); s.rectangle((0, 90, 720, 110), fill=hx("#7C7A78"))
    if kind == 2: s.rectangle((0, 70, 720, 110), fill=hx("#7C7A78")); s.polygon([(330, 70), (720, 70), (720, 20), (380, 20)], fill=hx("#3E3634"))
    img.paste(sub, (cx0, Y3 + 34 + i * 128)); d = ImageDraw.Draw(img)
    d.text((cx0 + 6, Y3 + 38 + i * 128), t, font=F(16, True), fill=WHITE)
d.multiline_text((cx0, Y3 + 420), "A: a dark gap line under the gods (reads at every light).\nB: a white band (reads by day; may fight the frost look).\nC: a black wall (hides the gods' feet; strongest 'can't pass').\nArt leans A.", font=F(14), fill=GREY, spacing=4)
img = img.crop((0, 0, W, Y3 + 510)); img.save(OUT); print("wrote", OUT, img.size)
