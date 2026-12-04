"""World Book ch 5 (Creatures and raiders), Art sheet v01. Office Art Director, 2026-12-02. Pillow only, no GPU.
Row 1: line-up at one scale (colour + black silhouettes + the iso-camera read) and the GAP 1 clash test.
Row 2: the swarm at night in the Blow-by | the Knocker's piston arm, 3 frames.
Row 3: the nest by day, by night, and the Warm Crater after it is cleared.
Run: python tools/art2d/draw_ch5_creatures_v01.py
"""
import os, sys, math, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Ch5 creatures v01.png")
if os.path.exists(OUT): sys.exit("exists, bump the version")
W, H = 2000, 2100
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY = (242, 166, 70), (236, 236, 236), (160, 160, 160)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
mix = lambda a, b, t: tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
RUST, RUSTW, RUSTD = hx("#6A2E28"), hx("#8A4A3A"), hx("#4A2620")
LANT, TELL, DANGER, EMBER = hx("#FFB04A"), hx("#FF7040"), hx("#FF3B2E"), hx("#B8452E")
STEEL, STEELH, YOURS, BLUED = hx("#6B6E78"), hx("#8E9199"), hx("#F2B226"), hx("#4E5A6E")
STONE, FROST, SMOKE = hx("#8A8070"), hx("#D8DCE0"), hx("#3A3230")
random.seed(5)

d.text((24, 14), "World Book ch 5: Creatures and raiders, Art sheet v01 (2D)", font=F(32, True), fill=ORANGE)
d.text((24, 54), "Names, numbers, rust-red family, danger red = Knocker only, Blow-by carrier: LOCKED. Shapes: DRAFT. Answers GM GAP 1 (silhouettes).",
       font=F(16), fill=GREY)

# ---------- figure painters (side view, feet at (x, y), s = px per m, sil = one flat colour) ----------
def master(dr, x, y, s, sil=None):
    c = lambda col: sil or col
    h = 1.8 * s
    dr.rectangle((x - 0.18 * s, y - 0.9 * s, x - 0.04 * s, y), fill=c((60, 62, 68)))
    dr.rectangle((x + 0.04 * s, y - 0.9 * s, x + 0.18 * s, y), fill=c((60, 62, 68)))
    dr.rounded_rectangle((x - 0.26 * s, y - 1.5 * s, x + 0.26 * s, y - 0.85 * s), radius=0.08 * s, fill=c(STEEL))
    dr.rectangle((x - 0.26 * s, y - 1.12 * s, x + 0.26 * s, y - 1.04 * s), fill=c(YOURS))
    dr.rectangle((x - 0.42 * s, y - 1.35 * s, x - 0.26 * s, y - 1.22 * s), fill=c(STEELH))          # pack lip
    dr.ellipse((x - 0.15 * s, y - h, x + 0.15 * s, y - 1.5 * s), fill=c(STEELH))
    dr.rectangle((x + 0.04 * s, y - 1.72 * s, x + 0.16 * s, y - 1.62 * s), fill=c(YOURS))           # visor
    dr.rectangle((x + 0.22 * s, y - 1.3 * s, x + 0.7 * s, y - 1.2 * s), fill=c((50, 50, 54)))         # tool / gun

def siphon(dr, x, y, s, sil=None):
    """Tall hunch: 1.3 m body leaning forward, lantern stalk to 1.43 m, hose snout, sack, two bent legs."""
    c = lambda col: sil or col
    for lx in (-0.12, 0.1):
        dr.line((x + lx * s, y, x + (lx + 0.06) * s, y - 0.3 * s, x + lx * s, y - 0.55 * s), fill=c(BLUED), width=max(2, int(0.07 * s)))
    body = [(x - 0.25 * s, y - 0.5 * s), (x - 0.3 * s, y - 1.0 * s), (x - 0.1 * s, y - 1.3 * s), (x + 0.2 * s, y - 1.25 * s),
            (x + 0.32 * s, y - 1.0 * s), (x + 0.22 * s, y - 0.5 * s)]
    dr.polygon(body, fill=c(RUST))
    dr.ellipse((x - 0.5 * s, y - 1.2 * s, x - 0.15 * s, y - 0.7 * s), fill=c(mix(RUSTD, (90, 80, 60), 0.4)))  # sack
    dr.line((x + 0.25 * s, y - 1.05 * s, x + 0.55 * s, y - 0.9 * s, x + 0.62 * s, y - 0.6 * s), fill=c((60, 56, 56)), width=max(2, int(0.08 * s)))  # hose snout
    dr.line((x - 0.05 * s, y - 1.28 * s, x + 0.0 * s, y - 1.43 * s, x + 0.18 * s, y - 1.5 * s), fill=c((70, 60, 54)), width=max(2, int(0.04 * s)))
    dr.ellipse((x + 0.12 * s, y - 1.56 * s, x + 0.26 * s, y - 1.38 * s), fill=c(LANT))
    if not sil:
        for i in range(3): dr.line((x - 0.2 * s + i * 0.12 * s, y - 0.6 * s, x - 0.15 * s + i * 0.12 * s, y - 1.1 * s), fill=RUSTW, width=1)
        dr.ellipse((x + 0.18 * s, y - 1.15 * s, x + 0.25 * s, y - 1.08 * s), fill=EMBER)

def glowplug(dr, x, y, s, sil=None, tell=0.0):
    """Flat arrow: 1.8 m long, 0.9 m high; nose (plug) forward = +x."""
    c = lambda col: sil or col
    for lx in (-0.6, -0.35, 0.25, 0.5):
        dr.line((x + lx * s, y - 0.45 * s, x + (lx - 0.08) * s, y - 0.2 * s, x + (lx + 0.02) * s, y), fill=c(BLUED), width=max(2, int(0.06 * s)))
    dr.polygon([(x - 0.9 * s, y - 0.45 * s), (x - 0.5 * s, y - 0.75 * s), (x + 0.1 * s, y - 0.9 * s), (x + 0.55 * s, y - 0.7 * s),
                (x + 0.6 * s, y - 0.45 * s), (x - 0.4 * s, y - 0.35 * s)], fill=c(RUST))
    for fx in (-0.45, -0.2, 0.05): dr.polygon([(x + fx * s, y - 0.8 * s), (x + (fx + 0.1) * s, y - 1.0 * s + 0.1 * s), (x + (fx + 0.18) * s, y - 0.83 * s)], fill=c(RUSTW))
    dr.line((x - 0.9 * s, y - 0.45 * s, x - 1.2 * s, y - 0.3 * s), fill=c((74, 70, 70)), width=max(2, int(0.04 * s)))  # cable tail
    dr.polygon([(x + 0.55 * s, y - 0.72 * s), (x + 0.82 * s, y - 0.62 * s), (x + 0.82 * s, y - 0.5 * s), (x + 0.58 * s, y - 0.45 * s)], fill=c(hx("#5C5852")))
    dr.polygon([(x + 0.82 * s, y - 0.6 * s), (x + 0.9 * s, y - 0.56 * s), (x + 0.82 * s, y - 0.52 * s)], fill=c(mix(TELL, hx("#FFD98A"), tell) if tell else hx("#7E7A72")))

def knocker(dr, x, y, s, sil=None, arm=0.0):
    """Block: 1.6 w x 2.0 h x 1.4 d; two thick legs; piston arm (ram) on the right, arm 0..1 = retracted..hit."""
    c = lambda col: sil or col
    for lx in (-0.45, 0.2):
        dr.rectangle((x + lx * s, y - 0.6 * s, x + (lx + 0.28) * s, y), fill=c(mix(RUSTD, BLUED, 0.4)))
    dr.rectangle((x - 0.7 * s, y - 2.0 * s, x + 0.7 * s, y - 0.55 * s), fill=c(RUST))
    dr.rectangle((x - 0.95 * s, y - 1.85 * s, x - 0.65 * s, y - 0.9 * s), fill=c(mix(RUSTD, (90, 80, 60), 0.4)))  # sack
    if not sil:
        dr.rectangle((x - 0.7 * s, y - 2.0 * s, x + 0.7 * s, y - 1.9 * s), fill=RUSTW)
        for rx in (-0.55, -0.1, 0.35):
            for ry in (1.8, 0.7): dr.ellipse((x + rx * s - 3, y - ry * s - 3, x + rx * s + 3, y - ry * s + 3), fill=RUSTW)
        dr.rectangle((x + 0.05 * s, y - 1.62 * s, x + 0.6 * s, y - 1.52 * s), fill=DANGER)            # glowing slit
    ext = 0.15 + 0.75 * arm
    dr.rectangle((x + 0.7 * s, y - 1.3 * s, x + (0.95) * s, y - 0.95 * s), fill=c(BLUED))               # cylinder
    dr.rectangle((x + 0.95 * s, y - 1.2 * s, x + (0.95 + ext) * s, y - 1.05 * s), fill=c(hx("#A39784")))  # rod
    dr.rectangle((x + (0.95 + ext) * s, y - 1.32 * s, x + (1.1 + ext) * s, y - 0.92 * s), fill=c((70, 66, 64)))  # ram head

# ---------- row 1: line-up ----------
S = 150; Y1 = 92; GY = Y1 + 360
d.text((24, Y1), "1  The line-up, one scale (side view, 1 m grid)", font=F(20, True), fill=ORANGE)
box = (24, Y1 + 30, 1300, GY + 40)
d.rectangle(box, fill=(62, 62, 66))
for k in range(0, 9): d.line((24, GY - k * S / 2 * 0 - k * S, 1300, GY - k * S), fill=(78, 78, 82)) if GY - k * S > Y1 + 30 else None
for gx in range(24, 1300, S): d.line((gx, Y1 + 30, gx, GY), fill=(78, 78, 82))
d.line((24, GY, 1300, GY), fill=(120, 120, 124), width=2)
xs = [150, 420, 720, 1100]
master(d, xs[0], GY, S); siphon(d, xs[1], GY, S); glowplug(d, xs[2], GY, S); knocker(d, xs[3], GY, S)
for x, t, sub in zip(xs, ("Master", "Siphon", "Glowplug", "Knocker"), ("1.8 m, steel + yellow", "TALL HUNCH 1.3 m + lantern 1.5 m", "FLAT ARROW 1.8 x 0.9 m", "BLOCK 1.6 x 2.0 m")):
    d.text((x - 70, GY + 6), t, font=F(17, True), fill=WHITE); d.text((x - 70, GY + 26), sub, font=F(13), fill=GREY)
# black silhouettes
SX = 1330; d.text((SX, Y1), "Silhouette test (black)", font=F(20, True), fill=ORANGE)
d.rectangle((SX, Y1 + 30, 1976, Y1 + 230), fill=(210, 210, 206))
ss = 70; gy2 = Y1 + 215
for x, fn in zip((1390, 1530, 1690, 1880), (master, siphon, glowplug, knocker)): fn(d, x, gy2, ss, sil=(20, 20, 22))
d.text((SX, Y1 + 236), "Top line of each: round head / hump + light on a stalk /", font=F(14), fill=WHITE)
d.text((SX, Y1 + 254), "low wedge + fins / flat box + ram. No two share a top line.", font=F(14), fill=WHITE)
# iso camera read (from above, ~3 px per 0.1 m)
d.text((SX, Y1 + 284), "From the iso camera (high, ~20 px/m)", font=F(16, True), fill=ORANGE)
d.rectangle((SX, Y1 + 308, 1976, Y1 + 400), fill=hx("#8E8274"))
iy = Y1 + 360; k = 20
d.ellipse((1390 - 0.3 * k, iy - 0.3 * k, 1390 + 0.3 * k, iy + 0.3 * k), fill=STEEL); d.rectangle((1386, iy - 2, 1394, iy + 2), fill=YOURS)
d.ellipse((1530 - 0.3 * k, iy - 0.25 * k, 1530 + 0.3 * k, iy + 0.25 * k), fill=RUST); d.ellipse((1530 + 3, iy - 10, 1530 + 9, iy - 4), fill=LANT)
d.polygon([(1690 - 0.9 * k, iy - 0.3 * k), (1690 + 0.9 * k, iy), (1690 - 0.9 * k, iy + 0.3 * k)], fill=RUST); d.ellipse((1690 + 0.9 * k - 3, iy - 3, 1690 + 0.9 * k + 3, iy + 3), fill=hx("#7E7A72"))
d.rectangle((1880 - 0.8 * k, iy - 0.7 * k, 1880 + 0.8 * k, iy + 0.7 * k), fill=RUST); d.rectangle((1880 + 2, iy - 2, 1880 + 12, iy + 2), fill=DANGER)
d.text((SX, Y1 + 404), "dot + light / wedge / big square + red slit", font=F(14), fill=WHITE)

# GAP 1 clash
CY = GY + 60
d.text((24, CY), "GAP 1: why the Siphon must NOT be low and four-legged", font=F(20, True), fill=ORANGE)
d.rectangle((24, CY + 30, 900, CY + 200), fill=(210, 210, 206))
def low_siphon(dr, x, y, s, sil):
    for lx in (-0.5, -0.25, 0.2, 0.45): dr.line((x + lx * s, y - 0.35 * s, x + lx * s, y), fill=sil, width=int(0.07 * s))
    dr.polygon([(x - 0.7 * s, y - 0.35 * s), (x - 0.5 * s, y - 0.7 * s), (x + 0.5 * s, y - 0.75 * s), (x + 0.75 * s, y - 0.45 * s), (x + 0.6 * s, y - 0.3 * s)], fill=sil)
    dr.line((x, y - 0.7 * s, x + 0.05 * s, y - 1.0 * s), fill=sil, width=3); dr.ellipse((x - 0.03 * s, y - 1.08 * s, x + 0.12 * s, y - 0.94 * s), fill=sil)
gc = CY + 185
low_siphon(d, 140, gc, 90, (20, 20, 22)); glowplug(d, 330, gc, 90, sil=(20, 20, 22))
d.text((60, CY + 36), "low four-legged Siphon   vs   Glowplug", font=F(14, True), fill=(30, 30, 30))
d.text((500, CY + 40), "Same height, same legs, same wedge:", font=F(15, True), fill=(30, 30, 30))
d.text((500, CY + 62), "at 20 px/m only the stalk differs.", font=F(15), fill=(30, 30, 30))
siphon(d, 600, gc, 90, sil=(20, 20, 22)); glowplug(d, 790, gc, 90, sil=(20, 20, 22))
d.text((500, CY + 84), "Tall hunch (right pair): reads apart.", font=F(15, True), fill=(30, 120, 40))
d.multiline_text((930, CY + 36), "Art confirms GM's proposal: Siphon = TALL HUNCH (grey box s0 capsule),\nGlowplug = FLAT ARROW, Knocker = BLOCK. Lore line 'a low four-legged\nscrap critter' (Loop names v2) is changed to 'a hunched scrap thing with\na lantern on a stalk'. Height ladder: Glowplug 0.9 < Siphon 1.3 < Master 1.8\n< Knocker 2.0. Each has one light: lantern (amber), plug tip (tell orange),\nslit (danger red). The Master's yellow is never on an enemy.",
                 font=F(15), fill=WHITE, spacing=5)

# ---------- row 2: swarm at night | Knocker frames ----------
Y2 = CY + 240
d.text((24, Y2), "2  The swarm at night in the Blow-by (palette v2 deep night)", font=F(20, True), fill=ORANGE)
sub = Image.new("RGB", (900, 380)); s = ImageDraw.Draw(sub)
for yy in range(380): s.line((0, yy, 900, yy), fill=mix(hx("#0E1018"), hx("#1C1E26"), yy / 380))
s.rectangle((0, 250, 900, 380), fill=hx("#2A2C34"))
fog = Image.new("L", (900, 380)); fd = ImageDraw.Draw(fog)
for i in range(60):
    px, py, r = random.randint(-50, 700), random.randint(80, 360), random.randint(50, 120)
    fd.ellipse((px - r, py - r * 0.5, px + r, py + r * 0.5), fill=max(0, 170 - int(px / 4.5)))
fog = fog.filter(ImageFilter.GaussianBlur(18))
sub.paste(Image.new("RGB", (900, 380), hx("#2E2826")), (0, 0), fog); s = ImageDraw.Draw(sub)
glow = Image.new("RGB", (900, 380)); g = ImageDraw.Draw(glow)
pts = []
for i in range(16):
    t = i / 15; px = 60 + t * 640 + random.randint(-15, 15); py = 300 - 60 * math.sin(t * 3.0) + random.randint(-12, 12); pts.append((px, py))
for px, py in pts: g.ellipse((px - 16, py - 16, px + 16, py + 16), fill=mix((0, 0, 0), LANT, 0.45))
glow = glow.filter(ImageFilter.GaussianBlur(10))
sub = Image.fromarray(__import__("numpy").clip(__import__("numpy").asarray(sub, dtype="int16") + __import__("numpy").asarray(glow, dtype="int16"), 0, 255).astype("uint8")); s = ImageDraw.Draw(sub)
for px, py in pts: s.ellipse((px - 3, py - 3, px + 3, py + 3), fill=LANT)
for px, py in pts[-5:]: s.polygon([(px - 6, py + 6), (px + 6, py + 6), (px + 4, py + 22), (px - 4, py + 22)], fill=(16, 14, 14))
s.line((720, 250, 720, 380), fill=mix(FROST, (40, 40, 44), 0.5), width=2)
s.rectangle((760, 220, 900, 380), fill=hx("#3E3A38")); s.rectangle((790, 300, 812, 314), fill=hx("#FF7A2E"))  # your base edge, a lit vent
img.paste(sub, (24, Y2 + 30)); d = ImageDraw.Draw(img)
d.multiline_text((24, Y2 + 418), "A moving string of amber dots, wobbling and bunching. Only the front ones show\nbodies (black on the thinned fog at the frost line). Glowplugs show only dim\nember eyes; a Knocker shows a red slit. Nothing else in the dark is amber.", font=F(15), fill=WHITE, spacing=4)

KX = 960
d.text((KX, Y2), "3  The Knocker's piston arm, three frames (0.45 s wind-up)", font=F(20, True), fill=ORANGE)
labels = ("a  wind-up 0.45 s: ram pulls back, slit flares", "b  knock: ram out, wall plate buckles", "c  recoil: dust, plate dented (5 dmg)")
for i in range(3):
    fx = KX + i * 340; sub = Image.new("RGB", (330, 380), hx("#8E8274")); s = ImageDraw.Draw(sub)
    s.rectangle((0, 0, 330, 250), fill=hx("#6E7484"))
    wx = 250; dent = (0, 10, 6)[i]
    s.rectangle((wx + dent, 120, 330, 330), fill=STEEL)                                               # the Master's wall
    s.rectangle((wx + dent, 300, 330, 316), fill=YOURS)
    if i >= 1: s.polygon([(wx + dent, 190), (wx + dent + 18, 215), (wx + dent, 240)], fill=hx("#4E5058"))
    knocker(s, 110 - (10 if i == 0 else 0), 330, 80, arm=(0.0, 1.0, 0.85)[i])
    if i == 0: s.rectangle((110 - 10 + 0.05 * 80, 330 - 1.62 * 80, 110 - 10 + 0.6 * 80, 330 - 1.52 * 80), fill=hx("#FF8A70"))
    if i == 1:
        for a in range(8): ang = a * math.pi / 4; s.line((wx + 6 + 20 * math.cos(ang), 215 + 20 * math.sin(ang), wx + 6 + 34 * math.cos(ang), 215 + 34 * math.sin(ang)), fill=WHITE, width=2)
    if i == 2:
        for k in range(14): px, py = random.randint(150, 260), random.randint(280, 330); s.ellipse((px - 7, py - 5, px + 7, py + 5), fill=hx("#A89C8A"))
    img.paste(sub, (fx, Y2 + 30)); d = ImageDraw.Draw(img)
    d.multiline_text((fx, Y2 + 418), labels[i].replace(": ", ":\n"), font=F(14), fill=WHITE, spacing=3)
d.text((KX, Y2 + 470), "Sound: every step a deep knock; the charge = knocks speeding up (3-knock tell ~0.6 s).", font=F(14), fill=GREY)

# ---------- row 3: the nest ----------
Y3 = Y2 + 520
d.text((24, Y3), "4  The nest: by day, by night, and the Warm Crater after it is cleared", font=F(20, True), fill=ORANGE)
def nest(state):
    sub = Image.new("RGB", (630, 360)); s = ImageDraw.Draw(sub)
    sky = {"day": ("#8A9AB4", "#C9C2B6"), "night": ("#0E1018", "#1C1E26"), "crater": ("#8A9AB4", "#C9C2B6")}[state]
    for yy in range(170): s.line((0, yy, 630, yy), fill=mix(hx(sky[0]), hx(sky[1]), yy / 170))
    ground = {"day": mix(FROST, (120, 120, 124), 0.35), "night": hx("#2A2C34"), "crater": mix(FROST, (120, 120, 124), 0.35)}[state]
    s.rectangle((0, 170, 630, 360), fill=ground)
    rim = hx("#5A4C44") if state != "night" else hx("#2A2422")
    s.ellipse((90, 190, 540, 330), fill=rim)
    if state == "crater":
        s.ellipse((130, 210, 500, 312), fill=hx("#8E8274"))                                           # thawed, warm ground
        s.ellipse((230, 240, 400, 290), fill=hx("#3E2A24")); s.ellipse((270, 252, 360, 280), fill=hx("#C8642E"))  # the hot core, low ember
        for i in range(6): px = 250 + i * 22; s.line((px, 236, px + 6, 150 + (i % 3) * 14), fill=mix(hx("#C9C2B6"), (255, 255, 255), 0.4), width=3)  # heat steam
        s.text((140, 318), "the ground still holds the heat: frost cannot cross the rim", fill=WHITE, font=F(13))
        return sub
    for tx, ty, w in ((170, 250, 90), (300, 225, 120), (420, 255, 80)):                              # patched tents on scrap
        col = mix(hx("#6E5A4C"), (0, 0, 0), 0.6 if state == "night" else 0)
        s.polygon([(tx - w / 2, ty + 30), (tx, ty - 30), (tx + w / 2, ty + 30)], fill=col)
        s.rectangle((tx - 12, ty, tx + 6, ty + 14), fill=mix(hx("#8A7A62"), (0, 0, 0), 0.6 if state == "night" else 0))   # patch
        s.line((tx, ty - 30, tx + 8, ty - 52), fill=mix(STEEL, (0, 0, 0), 0.5), width=3)              # scrap pole
    fire = (315, 285)
    if state == "night":
        gl = Image.new("RGB", (630, 360)); gd = ImageDraw.Draw(gl)
        gd.ellipse((fire[0] - 120, fire[1] - 70, fire[0] + 120, fire[1] + 50), fill=(120, 60, 20))
        for lx, ly in ((150, 210), (250, 190), (380, 200), (470, 225), (520, 270)): gd.ellipse((lx - 20, ly - 20, lx + 20, ly + 20), fill=(110, 70, 20))
        gl = gl.filter(ImageFilter.GaussianBlur(14))
        import numpy as np
        sub = Image.fromarray(np.clip(np.asarray(sub, dtype="int16") + np.asarray(gl, dtype="int16"), 0, 255).astype("uint8")); s = ImageDraw.Draw(sub)
        for lx, ly in ((150, 210), (250, 190), (380, 200), (470, 225), (520, 270)): s.ellipse((lx - 4, ly - 4, lx + 4, ly + 4), fill=LANT)
    s.ellipse((fire[0] - 18, fire[1] - 10, fire[0] + 18, fire[1] + 10), fill=hx("#FF7A2E"))
    s.polygon([(fire[0] - 10, fire[1]), (fire[0], fire[1] - 30), (fire[0] + 10, fire[1])], fill=hx("#FFB04A"))
    if state == "day":
        for i in range(5): s.ellipse((310 + i * 6 - 10 - i * 4, 210 - i * 26, 330 + i * 6 + 10 + i * 4, 240 - i * 26), fill=mix(hx("#6B5A4A"), hx("#C9C2B6"), i / 5))  # smoke column
        for lx, ly in ((150, 210), (250, 190), (380, 200)): s.line((lx, ly + 6, lx, ly + 40), fill=(60, 56, 54), width=2); s.ellipse((lx - 4, ly - 4, lx + 4, ly + 4), fill=hx("#9A8A70"))
    return sub
for i, (st, t) in enumerate((("day", "By day: a smoke column you can see from the court"), ("night", "By night: one fire + a ring of lanterns"), ("crater", "Cleared: the Warm Crater (later fuel)"))):
    img.paste(nest(st), (24 + i * 650, Y3 + 30)); d = ImageDraw.Draw(img)
    d.text((24 + i * 650, Y3 + 396), t, font=F(15, True), fill=WHITE)
d.multiline_text((24, Y3 + 424), "Nest = scrap tents on a crater rim round one stolen fire kept for generations (GM P5-2). Same rust and scrap kit as the creatures; no Ancient A/B/C shapes\n(ch 2 GAP 1). The Warm Crater shows its heat the same way the engine does: thawed ground, a soft frost edge at the rim, steam, a low ember core (no glow from below).",
                 font=F(15), fill=GREY, spacing=4)
img = img.crop((0, 0, W, Y3 + 480)); img.save(OUT); print("wrote", OUT, img.size)
