"""World Book phone-page samples (GM plan for ch 1 + ch 5), Art pictures v01. 2D only (Pillow), no GPU.

Makes four pictures from GM's missing list (items 1, 3, 4, 7):
  1  Art - WB ch5 size ladder B v01.png   option B only, numbers on the picture (lead picture, ch 5)
  3  Art - WB ch1 three materials v01.png  Ancient / the Master's / theirs, real PS2 tiles, yes/no row (ch 1 truth 3)
  4  Art - WB ch5 four lights v01.png      amber / tell orange / danger red / violet (PROPOSED) (ch 5 family rule)
  7  Art - WB ch1 Great Burnout v01.png    single Burnout frame from the ch 2 five-age strip, redrawn larger (ch 1 card 2)
Pixel look (director 12-02): shapes are drawn at low resolution and point-scaled up; text is drawn sharp on top.
Run: python tools/art2d/draw_wb_samples_v01.py   (skips any picture that already exists)
"""
import math
import os
import random

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
IMG = os.path.join(ROOT, "reports", "board", "img")
TEX = os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib", "tex", "v11")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
mix = lambda a, b, t: tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
BG, WHITE, GREY, ORANGE, BLUE = (34, 34, 36), (236, 236, 236), (160, 160, 160), (242, 166, 70), (120, 200, 255)
GOOD, BAD = (94, 209, 106), (230, 90, 70)


def out(name):
    p = os.path.join(IMG, name)
    if os.path.exists(p):
        print("exists, skipped:", name)
        return None
    return p


def chip(d, x, y, text, col):
    w = d.textlength(text, font=F(18, True)) + 20
    d.rounded_rectangle((x, y, x + w, y + 30), radius=6, fill=col)
    d.text((x + 10, y + 5), text, font=F(18, True), fill=(24, 24, 26))
    return x + w + 10


# ---------------------------------------------------------------- 1. size ladder, option B only
def size_ladder():
    p = out("Art - WB ch5 size ladder B v01.png")
    if not p:
        return
    src = open(os.path.join(ROOT, "tools", "art2d", "draw_raider_size_chart_v01.py"), encoding="utf-8").read()
    ns = {"Image": Image, "ImageDraw": ImageDraw, "ImageFont": ImageFont}
    exec(src[src.index("F = lambda"):src.index("S = 40")], ns)       # the shape drawings only
    # DECIDED 12-02: raider bodies stay #6A2E28 (floor lowered); Knocker #7A3A2E as before
    ns["FLAT"].update({"Siphon": hx("#6A2E28"), "Glowplug": hx("#6A2E28")})
    W, H, PX = 1200, 900, 2                     # final size, pixel factor (shapes drawn at half size)
    S = 40                                      # px per metre at final size
    lo = Image.new("RGB", (W // PX, H // PX), (30, 32, 38))
    ld = ImageDraw.Draw(lo)
    gy = 760                                    # ground line at final size
    s = S / PX
    # sky to ground, grid of metres
    for yy in range(gy // PX):
        ld.line((0, yy, W, yy), fill=mix((40, 44, 58), (78, 70, 72), yy / (gy / PX)))
    ld.rectangle((0, gy // PX, W, H), fill=(58, 52, 46))
    for k in range(0, 15):
        y = gy // PX - k * s
        ld.line((0, y, W, y), fill=(56, 58, 68) if k % 5 else (74, 76, 86))
    # engine face at the far right, behind (goes on up)
    for i in range(5):
        ld.rectangle((W // PX - 70 + i * 6, gy // PX - (i + 1) * 2.4 * s, W // PX, gy // PX), fill=hx("#8A8070") if i % 2 == 0 else hx("#7E7466"))
    # 4 m wall piece
    wx = W // PX - 150
    ld.rectangle((wx, gy // PX - 4 * s, wx + 2 * s, gy // PX), fill=hx("#6B6E78"))
    ld.rectangle((wx, gy // PX - 0.6 * s, wx + 2 * s, gy // PX - 0.45 * s), fill=hx("#F2B226"))
    items = [("Master", ns["d_master"], 0.95, 1.8, {}, "1.8 m", "you"),
             ("Siphon", ns["d_siphon"], 1.0, 1.5, {}, "1.3 m", "the swarm"),
             ("Glowplug", ns["d_glowplug"], 3.0, 1.5, {}, "~3 m long", "the hunter"),
             ("Knocker", ns["d_knocker"], 5.3, 5.0, {"armour": True}, "~5 m tall", "flank it"),
             ("Seizer", ns["d_seizer"], 9.0, 9.0, {}, "8-10 m", "nest guard")]
    x = 40 / PX
    labels = []
    for name, fn, L, Hm, kw, size, role in items:
        spr, _ = ns["sprite"](fn, L, Hm, **kw)
        im = spr.resize((max(1, int(L * s)), max(1, int(Hm * s))), Image.NEAREST)
        lo.paste(im, (int(x), int(gy // PX - Hm * s)), im)
        labels.append((int(x * PX), name, size, role, Hm))
        lw = max(L * S, ImageDraw.Draw(lo).textlength(name, font=F(24, True)), ImageDraw.Draw(lo).textlength(size, font=F(22, True)))
        x += (lw + 22) / PX
    img = lo.resize((W, H), Image.NEAREST)
    d = ImageDraw.Draw(img)
    for lx, name, size, role, Hm in labels:
        d.text((lx, gy + 10), name, font=F(24, True), fill=WHITE)
        d.text((lx, gy + 40), size, font=F(22, True), fill=ORANGE)
        d.text((lx, gy + 68), role, font=F(16), fill=GREY)
    d.text((W - 300, gy + 10), "wall 4 m", font=F(20, True), fill=WHITE)
    d.text((W - 300, gy + 36), "engine face goes on up", font=F(16), fill=GREY)
    d.text((24, 18), "From small to giant", font=F(34, True), fill=WHITE)
    d.text((24, 60), "One metre scale; 1 line = 1 m. Each raider carries one light.", font=F(18), fill=GREY)
    xx = chip(d, W - 250, 22, "Locked: sizes B", (200, 200, 200))
    img.save(p)
    print("wrote", p, img.size)


# ---------------------------------------------------------------- 3. three materials (yes / no)
def tile(name, size):
    t = Image.open(os.path.join(TEX, name)).convert("RGB")
    t = t.crop((0, 0, min(t.width, 128), min(t.height, 128)))
    return t.resize((size, size), Image.NEAREST)


def tint(im, col, a):
    return Image.blend(im, Image.new("RGB", im.size, col), a)


def three_materials():
    p = out("Art - WB ch1 three materials v01.png")
    if not p:
        return
    W, H = 1200, 1000
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((24, 18), "Old and new never mix", font=F(34, True), fill=WHITE)
    d.text((24, 60), "Real game tiles (128 px per metre, 16 colours, hard pixels). Each family keeps to its own parts.", font=F(18), fill=GREY)
    chip(d, W - 140, 22, "Locked", (200, 200, 200))
    cols = [("ANCIENT", "stone + brass", "huge and plain"), ("THE MASTER'S (yours)", "bolted steel", "small and busy"),
            ("THEIRS (raiders)", "scrap + rust", "spikes, lopsided")]
    CW, SZ, Y = 370, 300, 110
    stone = tile("P_stone_albedo.png", SZ)
    steel = tile("P_steel_albedo.png", SZ)
    scrap = tile("P_scrap_albedo.png", SZ)
    for i, (t, m, sub) in enumerate(cols):
        x = 24 + i * (CW + 21)
        d.text((x, Y), t, font=F(22, True), fill=ORANGE if i != 1 else hx("#F2B226"))
        d.text((x, Y + 30), m + ": " + sub, font=F(17), fill=GREY)
        y = Y + 64
        if i == 0:
            img.paste(stone.crop((0, 0, SZ, 200)), (x, y))
            # brass band (flat brass in a 16-colour dither: no brass tile yet)
            band = Image.new("RGB", (SZ // 4, 100 // 4), hx("#B08A48"))
            bd = ImageDraw.Draw(band)
            rnd = random.Random(3)
            for _ in range(160):
                bd.point((rnd.randrange(band.width), rnd.randrange(band.height)), fill=rnd.choice([hx("#A57A3E"), hx("#D8A24A"), hx("#7A5A30")]))
            img.paste(band.resize((SZ, 100), Image.NEAREST), (x, y + 200))
            d.text((x + 8, y + 206), "brass (flat, tile not made yet)", font=F(14), fill=(40, 30, 20))
        elif i == 1:
            img.paste(steel, (x, y))
            # hazard band + bolts
            for k in range(0, SZ, 30):
                d.polygon([(x + k, y + 230), (x + k + 15, y + 230), (x + k + 30, y + 250), (x + k + 15, y + 250)], fill=(24, 24, 24))
            d.rectangle((x, y + 230, x + SZ, y + 250), outline=hx("#F2B226"))
            for k in range(0, SZ, 30):
                d.rectangle((x + k + 15, y + 230, x + k + 30, y + 250), fill=hx("#F2B226"))
            for bx in range(20, SZ, 70):
                for by in (20, 200):
                    d.rectangle((x + bx, y + by, x + bx + 8, y + by + 8), fill=hx("#8E9199"))
        else:
            img.paste(tint(scrap, hx("#6A2E28"), 0.35), (x, y))
            for k in range(5):
                sx = x + 20 + k * 58
                d.polygon([(sx, y + 34), (sx + 16, y + 6), (sx + 30, y + 34)], fill=hx("#4A2620"))
            d.polygon([(x + SZ - 70, y + 40), (x + SZ, y + 20), (x + SZ, y + 110), (x + SZ - 60, y + 90)], fill=hx("#4E5A6E"))
        d.rectangle((x, y, x + SZ, y + SZ), outline=(18, 18, 18), width=2)
        d.text((x, y + SZ + 10), "YES", font=F(22, True), fill=GOOD)
    # the NO row
    Y2 = 560
    d.line((24, Y2 - 14, W - 24, Y2 - 14), fill=(70, 70, 74), width=2)
    d.text((24, Y2), "NO: never mixed on one part", font=F(26, True), fill=BAD)
    nos = [("steel carved into stone", "steel is bolted onto stone,\nwith a yellow/black band at the join"),
           ("brass on the Master's builds", "the Master never uses brass"),
           ("clean steel on a raider", "raiders use only scrap\nand stolen parts")]
    SS = 200
    for i, (t, why) in enumerate(nos):
        x = 24 + i * (CW + 21)
        y = Y2 + 46
        if i == 0:
            img.paste(stone.resize((SS, SS), Image.NEAREST), (x, y))
            img.paste(steel.crop((0, 0, 120, 80)), (x + 50, y + 70))       # inlaid, no band, no bolts
        elif i == 1:
            img.paste(steel.resize((SS, SS), Image.NEAREST), (x, y))
            d.rectangle((x, y + 150, x + SS, y + 180), fill=hx("#B08A48"))
        else:
            img.paste(tint(scrap, hx("#6A2E28"), 0.35).resize((SS, SS), Image.NEAREST), (x, y))
            img.paste(steel.crop((0, 0, 110, 110)), (x + 60, y + 60))
        d.line((x + 10, y + 10, x + SS - 10, y + SS - 10), fill=BAD, width=8)
        d.line((x + SS - 10, y + 10, x + 10, y + SS - 10), fill=BAD, width=8)
        d.text((x, y + SS + 10), t, font=F(20, True), fill=WHITE)
        d.multiline_text((x, y + SS + 38), why, font=F(16), fill=GREY, spacing=3)
    d.text((24, H - 40), "Tiles: PS2 calibration v11 (stone, forged steel, scrap). Brass and blued steel tiles are still 'new' on the material set.",
           font=F(15), fill=GREY)
    img.save(p)
    print("wrote", p, img.size)


# ---------------------------------------------------------------- 4. four lights
def four_lights():
    p = out("Art - WB ch5 four lights v01.png")
    if not p:
        return
    W, H = 1200, 640
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((24, 18), "One light each", font=F(34, True), fill=WHITE)
    d.text((24, 60), "At night you read the raiders by their one light. No two share a colour.", font=F(18), fill=GREY)
    L = [("#FFB04A", "Siphon", "lantern on a stalk", "amber", "always on; a string at night", "DECIDED", (200, 200, 200)),
         ("#FF7040", "Glowplug", "nose tell", "tell orange", "0.5 s before a pounce", "Locked", (200, 200, 200)),
         ("#FF3B2E", "Knocker", "slit in the armour", "danger red", "the Knocker's alone", "Locked", (200, 200, 200)),
         ("#A86CFF", "Seizer", "firebox door, chest", "violet", "the weak spot: hit it", "PROPOSED", BLUE)]
    CW, Y = 270, 110
    for i, (h, who, where, cname, note, st, stc) in enumerate(L):
        x = 24 + i * (CW + 24)
        col = hx(h)
        # night swatch with a pixel glow
        lo = Image.new("RGB", (CW // 4, 280 // 4), (20, 22, 30))
        glow = Image.new("RGB", lo.size, (0, 0, 0))
        gd = ImageDraw.Draw(glow)
        cx, cy = lo.width // 2, lo.height // 2
        gd.ellipse((cx - 22, cy - 22, cx + 22, cy + 22), fill=tuple(int(c * 0.7) for c in col))
        glow = glow.filter(ImageFilter.GaussianBlur(9))
        from PIL import ImageChops
        lo = ImageChops.add(lo, glow)
        ImageDraw.Draw(lo).rectangle((cx - 4, cy - 4, cx + 4, cy + 4), fill=col)
        img.paste(lo.resize((CW, 280), Image.NEAREST), (x, Y))
        d.rectangle((x, Y, x + CW, Y + 280), outline=(18, 18, 18), width=2)
        d.rectangle((x, Y + 290, x + CW, Y + 330), fill=col)
        d.text((x + 10, Y + 298), h.upper(), font=F(20, True), fill=(24, 24, 26))
        d.text((x, Y + 342), who, font=F(26, True), fill=WHITE)
        d.text((x, Y + 376), cname + ": " + where, font=F(16), fill=GREY)
        d.text((x, Y + 400), note, font=F(16), fill=GREY)
        chip(d, x, Y + 432, st, stc)
    d.text((24, H - 36), "Not used by raiders: yours yellow #F2B226, working green #5ED16A, the engine's fire #FF7A2E.", font=F(15), fill=GREY)
    img.save(p)
    print("wrote", p, img.size)


# ---------------------------------------------------------------- 7. the Great Burnout, one frame
def burnout():
    p = out("Art - WB ch1 Great Burnout v01.png")
    if not p:
        return
    W, H, PX = 1200, 800, 3
    w, h = W // PX, H // PX
    lo = Image.new("RGB", (w, h))
    s = ImageDraw.Draw(lo)
    hz = 150
    for y in range(hz):
        s.line((0, y, w, y), fill=mix(hx("#2A1614"), hx("#E0603A"), (y / hz) ** 1.6))
    gnd = hx("#5E4436")
    for y in range(hz, h):
        s.line((0, y, w, y), fill=mix(gnd, (24, 18, 16), (y - hz) / (h - hz)))
    SMOKE = hx("#6B5A4A")
    rnd = random.Random(4)

    def god(cx, sc):
        steps = ((60, 16), (46, 14), (32, 14), (18, 16), (8, 14))
        b = hz
        for wd, ht in steps:
            s.rectangle((cx - wd * sc, b - ht * sc, cx + wd * sc, b), fill=mix(hx("#3A2A26"), hx("#E0603A"), 0.12))
            b -= ht * sc
        top = b
        # glowing cracks: the redline
        for _ in range(int(10 * sc)):
            x0 = cx + rnd.uniform(-40, 40) * sc
            y0 = hz - rnd.uniform(4, 60) * sc
            s.line((x0, y0, x0 + rnd.uniform(-6, 6) * sc, y0 - rnd.uniform(4, 12) * sc), fill=hx("#FF5A2E"), width=1)
        # over-rev burn scars: dark rays round the top
        for a in range(0, 180, 20):
            ca, sa = math.cos(math.radians(a + 180)), math.sin(math.radians(a + 180))
            s.line((cx + ca * 10 * sc, top + sa * 6 * sc, cx + ca * 26 * sc, top + sa * 18 * sc), fill=(26, 18, 16), width=2)
        # the last breath: a smoke column that spreads into a flat bank
        for k in range(26):
            yy = top - k * 5
            r = 8 * sc + k * 2.4
            s.ellipse((cx - r + k * 2, yy - 6, cx + r + k * 2, yy + 6), fill=mix(SMOKE, (40, 34, 34), k / 30))
        return top

    god(70, 1.0)
    god(320, 1.35)
    # the smoke bank meeting overhead
    s.rectangle((0, 0, w, 18), fill=(46, 38, 38))
    # boiling river
    pts = [(10 + i * 34, hz + 12 + int(10 * math.sin(i * 0.8)) + i * 8) for i in range(12)]
    s.line(pts, fill=hx("#B0502E"), width=5)
    for x0, y0 in pts[::2]:
        s.ellipse((x0 - 2, y0 - 6, x0 + 2, y0 - 2), fill=hx("#E8A070"))
    # the Grand Engine site: towers fallen, mouths dim
    cx, base = 200, hz + 62
    for i, (wd, ht) in enumerate(((90, 10), (66, 8), (40, 6))):
        b = base - sum(v for _, v in ((90, 10), (66, 8), (40, 6))[:i])
        s.rectangle((cx - wd, b - ht, cx + wd, b), fill=mix(hx("#8A8070"), gnd, 0.45 + 0.05 * i))
    for tx in (-70, 70):
        s.polygon([(cx + tx - 6, base - 10), (cx + tx + 8, base - 10), (cx + tx + 18, base)], fill=mix(hx("#8A8070"), gnd, 0.55))
    for mx in (-28, 0, 28):
        s.rectangle((cx + mx - 4, base - 9, cx + mx + 4, base - 3), fill=(90, 44, 30))
    # craters with fire rims
    for ex, ey, r in ((50, hz + 40, 22), (340, hz + 58, 30), (110, hz + 66, 14)):
        s.ellipse((ex - r, ey - r * 0.35, ex + r, ey + r * 0.35), fill=(40, 26, 22), outline=hx("#FF7A2E"))
    # foreground hill
    s.polygon([(0, h), (0, h - 40), (90, h - 54), (190, h - 44), (w, h - 18), (w, h)], fill=(30, 22, 20))
    img = lo.resize((W, H), Image.NEAREST)
    d = ImageDraw.Draw(img)
    d.rectangle((0, H - 92, W, H), fill=(20, 16, 16))
    d.text((24, H - 84), "The Great Burnout", font=F(30, True), fill=WHITE)
    d.text((24, H - 44), "Age 4 of 5 (Exhaust). The gods run past the redline, crack and stall; their last breath becomes the Cold Smoke.",
           font=F(17), fill=GREY)
    chip(d, W - 110, H - 80, "Locked", (200, 200, 200))
    img.save(p)
    print("wrote", p, img.size)


size_ladder()
three_materials()
four_lights()
burnout()
