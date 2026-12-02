"""World Book ch 3 (The Grand Engine), Art sheet v02 (v01: tint spilled on the background; wear map overlapped its notes). Office Art Director, 2026-12-02. Pillow only, no GPU:
paints over LD's existing grey box renders (PRES_v07_engine_iso / PRES_v07_south_iso, Workbench-era, untouched).
Rows: 1 stage strip (ruin, first fire, two sides, whole); 2 one face labelled + material rules; 3 burn and wear map.
Run: python tools/art2d/draw_ch3_engine_v01.py
"""
import os, sys, math, random
from PIL import Image, ImageDraw, ImageFont, ImageChops, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Ch3 the Grand Engine v02.png")
if os.path.exists(OUT): sys.exit("exists, bump the version")
W, H = 2000, 2200
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY, BLUE = (242, 166, 70), (236, 236, 236), (160, 160, 160), (120, 200, 255)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
mix = lambda a, b, t: tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
FROST, FIRE, BRONZE, BRASS, STEEL = hx("#D8DCE0"), hx("#FF7A2E"), hx("#A57A3E"), hx("#B08A48"), hx("#6B6E78")

d.text((24, 14), "World Book ch 3: The Grand Engine, Art sheet v02 (2D over LD grey box renders)", font=F(32, True), fill=ORANGE)
d.text((24, 54), "Layout, parts, bars (3 openings), stairs, Pulpit, Lectern, Inspection Port LOCKED. Towers, crown (Governor), step bands, stages and wear are DRAFT/PROPOSED.",
       font=F(16), fill=GREY)

# ---------- row 1: stage strip ----------
base = Image.open(os.path.join(RD, "PRES_v07_engine_iso.png")).convert("RGB")
BW, BH = base.size; C = (800, 555)
CORN = {"bottom": (800, 975), "right": (1485, 545), "top": (800, 140), "left": (115, 545)}
far = lambda p: (C[0] + (p[0] - C[0]) * 2.4, C[1] + (p[1] - C[1]) * 2.4)
QUAD = {"S": ("bottom", "right"), "E": ("right", "top"), "N": ("top", "left"), "W": ("left", "bottom")}   # camera from SW: S front-right
BG = base.getpixel((5, 5))
fg = base.point(lambda v: v).convert("RGB")
import numpy as np
_a = np.asarray(base).astype(int); _bg = np.array(BG)
FG = Image.fromarray(((np.abs(_a - _bg).sum(axis=2) > 18) * 255).astype("uint8"), "L").filter(ImageFilter.MaxFilter(3))
def qmask(q):
    m = Image.new("L", (BW, BH), 0); a, b = QUAD[q]
    ImageDraw.Draw(m).polygon([C, far(CORN[a]), far(CORN[b])], fill=255); return ImageChops.multiply(m, FG)
random.seed(5)
ruin = base.copy(); ruin.paste(Image.blend(base, Image.new("RGB", base.size, FROST), 0.42), (0, 0), FG)
rd = ImageDraw.Draw(ruin)
for _ in range(260):                                                   # rubble and cracks
    x, y = random.randint(150, 1450), random.randint(170, 950)
    if base.getpixel((x, y))[0] > 200 and base.getpixel((x, y))[2] > 165: continue   # skip background
    if random.random() < 0.5: rd.rectangle((x, y, x + random.randint(6, 18), y + random.randint(4, 10)), fill=(92, 90, 94))
    else: rd.line((x, y, x + random.randint(-30, 30), y + random.randint(10, 30)), fill=(70, 70, 74), width=2)
warm = Image.blend(base, Image.new("RGB", base.size, hx("#FFB070")), 0.12)
TOW = {"S": (1150, 760), "E": (1150, 340), "N": (450, 340), "W": (450, 760)}     # corner tower spots (one per side quarter)
def tower(dr, p, lit, broken, sc=1.0):
    x, y = p
    if broken:
        dr.polygon([(x - 26, y), (x + 26, y), (x + 20, y - 40), (x + 4, y - 30), (x - 10, y - 46), (x - 22, y - 34)], fill=(112, 110, 112), outline=(60, 60, 64))
        return
    dr.rectangle((x - 24, y - 150, x + 24, y), fill=(128, 126, 128), outline=(60, 60, 64), width=2)
    for k in range(4): dr.line((x - 24, y - 30 - k * 32, x + 24, y - 30 - k * 32), fill=(70, 70, 74), width=4)      # iron liner bands
    dr.pieslice((x - 24, y - 176, x + 24, y - 126), 180, 360, fill=(128, 126, 128))
    dr.rectangle((x - 14, y - 128, x + 14, y - 116), fill=FIRE if lit else (50, 50, 54))                              # louvre vent
    if lit: dr.ellipse((x - 10, y - 190, x + 10, y - 170), fill=hx("#FFD98A"))
def crown(dr, lit, broken):
    x, y = 800, 470
    if broken:                                                          # in pieces at the north foot
        for (px, py) in ((600, 170), (640, 190), (700, 160)): dr.ellipse((px - 12, py - 12, px + 12, py + 12), fill=BRASS, outline=(60, 50, 30))
        dr.line((560, 200, 640, 150), fill=BRASS, width=8); return
    dr.rectangle((x - 6, y - 170, x + 6, y), fill=BRASS)
    for sgn in (-1, 1):
        for dy in (0, 26):
            dr.line((x, y - 150, x + sgn * (60 - dy), y - 90 + dy), fill=BRASS, width=5)
            dr.ellipse((x + sgn * (60 - dy) - 16, y - 106 + dy, x + sgn * (60 - dy) + 16, y - 74 + dy), fill=hx("#D8A24A") if lit else BRASS, outline=(80, 60, 30))
    if lit: dr.ellipse((x - 14, y - 190, x + 14, y - 162), fill=hx("#FFD98A"))
STAGES = [("0 Ruin (start)", set()), ("1 First fire: south", {"S"}), ("2 Two sides: south + east", {"S", "E"}), ("3 Whole: crown back on", {"S", "E", "N", "W"})]
FW = 482; FH = round(BH * FW / BW); Y1 = 96
for k, (title, live) in enumerate(STAGES):
    im = ruin.copy()
    for q in live: im.paste(warm, (0, 0), qmask(q))
    dr = ImageDraw.Draw(im)
    for q, p in TOW.items():
        tower(dr, p, q in live, q not in live and not (q == "S" and k == 0))
        if q == "S" and k == 0:                                                     # the south one only cracked
            dr.rectangle((p[0] - 24, p[1] - 110, p[0] + 24, p[1]), fill=(120, 120, 124), outline=(60, 60, 64), width=2)
            dr.line((p[0] - 6, p[1] - 110, p[0] + 8, p[1] - 50, p[0] - 4, p[1]), fill=(40, 40, 44), width=3)
    crown(dr, k == 3, k < 3)
    for q in live:                                                               # step-3 dot row lit in firing order (1-3-4-2 dots)
        a, b = QUAD[q]; pa, pb = CORN[a], CORN[b]
        for i in range(10):
            t = 0.2 + i * 0.06; mx = pa[0] + (pb[0] - pa[0]) * t; my = pa[1] + (pb[1] - pa[1]) * t
            px, py = C[0] + (mx - C[0]) * 0.55, C[1] + (my - C[1]) * 0.55
            dr.ellipse((px - 6, py - 6, px + 6, py + 6), fill=FIRE)
    x = 24 + k * (FW + 10); img.paste(im.resize((FW, FH), Image.LANCZOS), (x, Y1))
    d.rectangle((x, Y1, x + FW, Y1 + FH), outline=(18, 18, 18), width=2)
    d.text((x + 6, Y1 + FH + 6), title, font=F(19, True), fill=ORANGE)
y = Y1 + FH + 36
for t in ["View from the south-west: south = front-right face, west = front-left. Side numbers S1, E3, N4, W2, so waking in play order follows 1-3-4-2.",
          "Rule: a quarter rebuilds in one short reward moment (stones lift, tower lights, its dot row glows). Ruin = frost-washed, rubble, towers as stubs, crown in pieces at the north foot.",
          "Light only from heat and from the top: tower vents and caps, the step-3 dot row, the crown. Nothing glows from below."]:
    d.text((24, y), t, font=F(16), fill=WHITE); y += 24

# ---------- row 2: one face labelled + material rules ----------
Y2 = y + 18
face = Image.open(os.path.join(RD, "PRES_v07_south_iso.png")).convert("RGB")
fw = 1180; fh = round(face.height * fw / face.width); s = fw / face.width
img.paste(face.resize((fw, fh), Image.LANCZOS), (24, Y2))
d.text((24, Y2 - 2), "", font=F(10))
LBL = [("Flywheel: 16 ticks + TDC notch", (520, 210), (40, 60)), ("Casting Wheel (bars, plus-stamped moulds)", (610, 350), (40, 150)),
       ("Lectern (lever box v02)", (705, 350), (820, 40)), ("Pulpit deck + Inspection Port (bronze)", (740, 395), (820, 90)),
       ("Stairs: two flights cut into the face", (540, 560), (40, 520)), ("Bar shelf 9x2, brass (iron / any / copper)", (780, 560), (700, 760)),
       ("3 bar openings x -3 / 0 / +3 (centre = wheel notch)", (790, 470), (980, 610)), ("Hopper tray: fuel in, ore out", (1170, 330), (1180, 190)),
       ("Hopper tray", (390, 790), (40, 880)), ("Steps 1-4 = four strokes; step 3 carries the dot row", (200, 330), (40, 260))]
for t, (px, py), (tx, ty) in LBL:
    P = (24 + px * s, Y2 + py * s); T = (24 + tx * s, Y2 + ty * s)
    b = d.textbbox(T, t, font=F(16, True)); d.rectangle((b[0] - 4, b[1] - 3, b[2] + 4, b[3] + 3), fill=(20, 20, 22))
    d.line((P, ((b[0] + b[2]) / 2, b[3] + 3) if T[1] < P[1] else ((b[0] + b[2]) / 2, b[1] - 3)), fill=ORANGE, width=2)
    d.ellipse((P[0] - 4, P[1] - 4, P[0] + 4, P[1] + 4), fill=ORANGE); d.text(T, t, font=F(16, True), fill=WHITE)
d.text((24, Y2 + fh + 6), "One face, labelled on LD grey box v07 (south). All four faces the same. Cylinders sit inside (4 per face), seen in the REV x-ray only.", font=F(16), fill=GREY)
# material rules
mx0 = 1230
d.text((mx0, Y2), "Material rules (PROPOSED)", font=F(22, True), fill=ORANGE)
MAT = [("Structure: stone + cast iron", [("#8A8070", "stone"), ("#5C5852", "cast iron"), ("#6E6862", "stone shade")],
        "Steps, walls, towers, pillars. Big plain blocks; iron clamps and liner bands."),
       ("Holy + working: bronze / brass", [("#A57A3E", "bronze"), ("#7A5A30", "bronze dark"), ("#B08A48", "Lectern brass"), ("#D8A24A", "worn bright")],
        "Casting Wheel, Port grate, shelf top, flywheel spokes, crown. Bronze is darker than the Lectern's brass."),
       ("The Master's: bolted steel", [("#6B6E78", "steel"), ("#8E9199", "steel hi"), ("#F2B226", "yours"), ("#1E1E1E", "stencil")],
        "Belts, inserters, all player builds: plates, bolts, rough welds, hazard stripes, no script. Never on Ancient parts.")]
yy = Y2 + 40
for title, sw, note in MAT:
    d.text((mx0, yy), title, font=F(18, True), fill=WHITE); yy += 28
    for i, (c, lab) in enumerate(sw):
        d.rectangle((mx0 + i * 180, yy, mx0 + i * 180 + 170, yy + 46), fill=hx(c), outline=(18, 18, 18))
        d.text((mx0 + i * 180, yy + 50), lab + " " + c, font=F(13), fill=GREY)
    yy += 72
    words = note.split(" "); line = ""
    for w_ in words:
        if d.textlength(line + w_, font=F(15)) > 740: d.text((mx0, yy), line, font=F(15), fill=WHITE); yy += 21; line = ""
        line += w_ + " "
    d.text((mx0, yy), line, font=F(15), fill=WHITE); yy += 34
d.text((mx0, yy), "Never mix two families on one part. The join is the story:", font=F(15, True), fill=BLUE); yy += 22
d.text((mx0, yy), "steel bolted ONTO old stone, never carved into it.", font=F(15, True), fill=BLUE)

# ---------- row 3: burn and wear map (plan, north up) ----------
Y3 = Y2 + fh + 46
d.text((24, Y3), "Burn and wear story (plan view, north up; PROPOSED)", font=F(22, True), fill=ORANGE)
cx, cy, R = 400, Y3 + 400, 260
for i, f in enumerate((1.0, 0.78, 0.56, 0.34)):
    r = R * f; d.rectangle((cx - r, cy - r, cx + r, cy + r), fill=mix(hx("#8A8070"), (40, 40, 44), 0.1 + i * 0.08), outline=(30, 30, 30), width=2)
# frost thicker north: gradient overlay
fr = Image.new("L", (2 * R, 2 * R)); fd = ImageDraw.Draw(fr)
for yy in range(2 * R): fd.line((0, yy, 2 * R, yy), fill=int(150 * max(0, 1 - yy / (1.3 * R))))
img.paste(Image.new("RGB", (2 * R, 2 * R), FROST), (cx - R, cy - R), fr); d = ImageDraw.Draw(img)
for (tx, ty) in ((cx - R * 0.78, cy - R * 0.78), (cx + R * 0.78, cy - R * 0.78), (cx - R * 0.78, cy + R * 0.78), (cx + R * 0.78, cy + R * 0.78), (cx, cy)):
    rr = 18 if (tx, ty) != (cx, cy) else 34
    for i in range(14):
        a = i * math.pi / 7; d.line((tx + rr * math.cos(a), ty + rr * math.sin(a), tx + (rr + 34) * math.cos(a), ty + (rr + 34) * math.sin(a)), fill=(46, 40, 38), width=4)
    d.ellipse((tx - rr, ty - rr, tx + rr, ty + rr), fill=(90, 88, 90), outline=(40, 40, 40))
for i in range(9):                                                      # impact marks at the north foot
    px = cx - 200 + i * 50 + random.randint(-10, 10); py = cy - R - 30 + random.randint(-14, 14)
    d.ellipse((px - 12, py - 6, px + 12, py + 6), fill=(70, 66, 64), outline=(40, 40, 40))
for sgn in (-1, 1):                                                     # coolant drains east and west: pale green + salt
    x0 = cx + sgn * R; d.line((x0, cy - 60, x0 + sgn * 50, cy - 20, x0 + sgn * 80, cy + 30), fill=hx("#9FC2A0"), width=10)
    d.line((x0 + sgn * 80, cy + 30, x0 + sgn * 95, cy + 56), fill=hx("#ECE8DC"), width=14)
d.text((cx - 18, cy - R - 76), "N", font=F(22, True), fill=WHITE)
d.ellipse((cx - 110, cy + R + 10, cx + 110, cy + R + 70), outline=hx("#C4A882"), width=3); d.text((cx - 40, cy + R + 72), "south fan", font=F(14), fill=GREY)
WEAR = [("Over-rev burn scars", "dark rays round each tower top and the crown seat: the redline left its mark."),
        ("Impact marks, north foot", "where the crown was thrown down in the Burnout; its pieces lie there at stage 0."),
        ("Coolant drains", "east and west: pale-green stain runs ending in white salt crust (the dead rivers in small)."),
        ("Frost", "thicker on the north half; the south is first to thaw (south fan first, locked heat rule)."),
        ("Wear bright", "brass rubbed bright only where hands and wheels touch: lever, rails, flywheel rim, wheel axle."),
        ("Grime", "PS2 tex v17 'between' grime level (locked); soot rises up the step-4 vent slots once a side runs.")]
yy = Y3 + 70
for t, n in WEAR:
    d.text((900, yy), t, font=F(18, True), fill=WHITE); d.text((900, yy + 24), n, font=F(15), fill=GREY); yy += 64
d.text((900, yy + 6), "GAPS: two 'Governors' (crown vs guardians, ch 6); the crown spinning with revs and the beam through it is a shape + code question.", font=F(15), fill=BLUE)
d.text((900, yy + 30), "Flywheel keeps 16 ticks (all 16 fires of the whole engine), per GM GAP 7.", font=F(15), fill=BLUE)
img = img.crop((0, 0, W, cy + R + 110)); img.save(OUT); print("wrote", OUT, img.size)
