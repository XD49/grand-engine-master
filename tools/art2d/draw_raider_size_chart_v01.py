"""Art - Raider size chart v01. Office Art Director, 2026-12-02. Pillow only, no GPU.
Three rows on ONE metre scale: today's build / option A (Systems' pick for M1) / option B (+ the Seizer giant rung).
Each row: Master 1.8 m, Siphon, Glowplug, Knocker (A/B: armoured front), [Seizer], a 4 m wall, a machine, the engine face.
Our own shapes only (ch 5 sheet v02 + GM 05b). Flat silhouettes in the family colour, each with its one light.
Run: python tools/art2d/draw_raider_size_chart_v01.py
"""
import os, sys, random
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Raider size chart v01.png")
if os.path.exists(OUT): sys.exit("exists, bump the version")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
ORANGE, WHITE, GREY, BLUE = (242, 166, 70), (236, 236, 236), (160, 160, 160), (120, 200, 255)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
RUST, RUSTW, RUSTD, BLUED = hx("#6A2E28"), hx("#8A4A3A"), hx("#4A2620"), hx("#4E5A6E")
LANT, TELL, DANGER, YOURS, STEEL = hx("#FFB04A"), hx("#FF7040"), hx("#FF3B2E"), hx("#F2B226"), hx("#6B6E78")
FIREBOX = hx("#A86CFF")              # PROPOSED Seizer light: violet, the one free hue (not amber/orange/red/yellow/green/field blue)
STONE, IRON = hx("#8A8070"), hx("#5C5852")
FLAT = {"Siphon": hx("#7A3A30"), "Glowplug": hx("#7A3A30"), "Knocker": hx("#7A3A2E"), "Seizer": hx("#6A4A40"), "Master": STEEL}
B = 100  # base px/m for the source drawings

# ---- source drawings at B px/m, feet at (x, y), facing +x (toward the right) ----
def d_master(dr, x, y, s):
    dr.rectangle((x - .18 * s, y - .9 * s, x - .04 * s, y), fill=STEEL); dr.rectangle((x + .04 * s, y - .9 * s, x + .18 * s, y), fill=STEEL)
    dr.rounded_rectangle((x - .26 * s, y - 1.5 * s, x + .26 * s, y - .85 * s), radius=.08 * s, fill=STEEL)
    dr.rectangle((x - .26 * s, y - 1.12 * s, x + .26 * s, y - 1.04 * s), fill=YOURS)
    dr.ellipse((x - .15 * s, y - 1.8 * s, x + .15 * s, y - 1.5 * s), fill=STEEL); dr.rectangle((x + .04 * s, y - 1.72 * s, x + .16 * s, y - 1.62 * s), fill=YOURS)
    dr.rectangle((x + .22 * s, y - 1.3 * s, x + .7 * s, y - 1.2 * s), fill=STEEL)
def d_siphon(dr, x, y, s):
    c = FLAT["Siphon"]
    for lx in (-.12, .1): dr.line((x + lx * s, y, x + (lx + .06) * s, y - .3 * s, x + lx * s, y - .55 * s), fill=c, width=int(.07 * s))
    dr.polygon([(x - .25 * s, y - .5 * s), (x - .3 * s, y - 1.0 * s), (x - .1 * s, y - 1.3 * s), (x + .2 * s, y - 1.25 * s), (x + .32 * s, y - 1.0 * s), (x + .22 * s, y - .5 * s)], fill=c)
    dr.ellipse((x - .5 * s, y - 1.2 * s, x - .15 * s, y - .7 * s), fill=c)
    dr.line((x + .25 * s, y - 1.05 * s, x + .55 * s, y - .9 * s, x + .62 * s, y - .6 * s), fill=c, width=int(.08 * s))
    dr.line((x - .05 * s, y - 1.28 * s, x, y - 1.43 * s, x + .18 * s, y - 1.5 * s), fill=c, width=int(.04 * s))
    dr.ellipse((x + .12 * s, y - 1.56 * s, x + .26 * s, y - 1.38 * s), fill=LANT)
def d_glowplug(dr, x, y, s):
    c = FLAT["Glowplug"]
    for lx in (-.6, -.35, .25, .5): dr.line((x + lx * s, y - .45 * s, x + (lx - .08) * s, y - .2 * s, x + (lx + .02) * s, y), fill=c, width=int(.07 * s))
    dr.polygon([(x - .9 * s, y - .45 * s), (x - .5 * s, y - .75 * s), (x + .1 * s, y - .9 * s), (x + .55 * s, y - .7 * s), (x + .6 * s, y - .45 * s), (x - .4 * s, y - .35 * s)], fill=c)
    for fx in (-.45, -.2, .05): dr.polygon([(x + fx * s, y - .8 * s), (x + (fx + .1) * s, y - .9 * s - .04 * s), (x + (fx + .18) * s, y - .83 * s)], fill=c)
    dr.line((x - .9 * s, y - .45 * s, x - 1.2 * s, y - .3 * s), fill=c, width=int(.04 * s))
    dr.polygon([(x + .55 * s, y - .72 * s), (x + .82 * s, y - .62 * s), (x + .82 * s, y - .5 * s), (x + .58 * s, y - .45 * s)], fill=c)
    dr.polygon([(x + .82 * s, y - .6 * s), (x + .9 * s, y - .56 * s), (x + .82 * s, y - .52 * s)], fill=TELL)
def d_knocker(dr, x, y, s, armour=False):
    c = FLAT["Knocker"]
    for lx in (-.45, .2): dr.rectangle((x + lx * s, y - .6 * s, x + (lx + .28) * s, y), fill=c)
    dr.rectangle((x - .7 * s, y - 2.0 * s, x + .7 * s, y - .55 * s), fill=c)
    dr.rectangle((x - .95 * s, y - 1.85 * s, x - .65 * s, y - .9 * s), fill=c)
    dr.rectangle((x + .7 * s, y - 1.3 * s, x + .95 * s, y - .95 * s), fill=c); dr.rectangle((x + .95 * s, y - 1.2 * s, x + 1.1 * s, y - 1.05 * s), fill=c)
    dr.rectangle((x + 1.1 * s, y - 1.32 * s, x + 1.25 * s, y - .92 * s), fill=c)
    if armour:   # a thick front slab, slit left open above it; flank to hit the body
        dr.polygon([(x + .62 * s, y - 2.08 * s), (x + .86 * s, y - 2.0 * s), (x + .86 * s, y - .62 * s), (x + .62 * s, y - .5 * s)], fill=hx("#5A3A34"))
        for ry in (1.85, 1.4, .95): dr.ellipse((x + .7 * s, y - ry * s - 4, x + .78 * s, y - ry * s + 4), fill=hx("#8A6A5A"))
    dr.rectangle((x + .05 * s, y - 1.62 * s, x + .6 * s, y - 1.52 * s), fill=DANGER)
def d_seizer(dr, x, y, s):
    """Walking dead engine block: block body on 4 bolted scrap legs, hump of dead cylinder heads, hooked grab arms, firebox in the chest.
    Unit drawing: 1.0 long x 1.0 tall (then resized)."""
    c = FLAT["Seizer"]; u = s
    for lx in (-.38, -.18, .14, .32): dr.polygon([(x + lx * u, y - .42 * u), (x + (lx + .1) * u, y - .42 * u), (x + (lx + .07) * u, y), (x + (lx - .02) * u, y)], fill=c)
    dr.rectangle((x - .5 * u, y - .72 * u, x + .44 * u, y - .38 * u), fill=c)                           # the block (crankcase)
    for i, hx_ in enumerate((-.4, -.24, -.08, .08, .24)):                                               # hump: dead cylinder heads
        h = (.18, .26, .28, .24, .16)[i]
        dr.rectangle((x + hx_ * u, y - (.72 + h) * u, x + (hx_ + .14) * u, y - .72 * u), fill=c)
        dr.rectangle((x + (hx_ - .01) * u, y - (.75 + h) * u, x + (hx_ + .15) * u, y - (.71 + h) * u), fill=c)
    dr.line((x + .44 * u, y - .62 * u, x + .62 * u, y - .55 * u, x + .66 * u, y - .32 * u), fill=c, width=int(.05 * u))   # grab arm + hook
    dr.arc((x + .58 * u, y - .36 * u, x + .74 * u, y - .2 * u), 200, 80, fill=c, width=int(.035 * u))
    dr.line((x + .4 * u, y - .45 * u, x + .58 * u, y - .3 * u, x + .56 * u, y - .12 * u), fill=c, width=int(.04 * u))
    dr.rectangle((x + .12 * u, y - .64 * u, x + .34 * u, y - .46 * u), fill=FIREBOX)                     # open firebox door
    dr.rectangle((x + .34 * u, y - .64 * u, x + .38 * u, y - .46 * u), fill=hx("#3A2A28"))
    for (lx, ly) in ((-.3, .82), (-.05, .95), (.18, .9), (.36, .6)): dr.ellipse((x + lx * u - 5, y - ly * u - 5, x + lx * u + 5, y - ly * u + 5), fill=LANT)  # Siphons climbing to feed it

def sprite(fn, length, height, **kw):
    """Draw fn at B px/m on a big canvas, crop to its box, resize to (length, height) metres at px/m S later."""
    cv = Image.new("RGBA", (1400, 1400), (0, 0, 0, 0)); dr = ImageDraw.Draw(cv)
    fn(dr, 700, 1300, B if fn is not d_seizer else 1000, **kw)
    return cv.crop(cv.getbbox()), (length, height)

S = 40                        # px per metre on the chart
ROWS = [("TODAY'S BUILD (for comparison)", 2.6,
         [("Siphon", d_siphon, 0.62, 0.8, {}), ("Glowplug", d_glowplug, 2.0, 0.8, {}), ("Knocker", d_knocker, 1.9 * 1.12, 1.9, {})], ""),
        ("OPTION A (Systems' pick for M1)", 4.6,
         [("Siphon", d_siphon, 1.0, 1.5, {}), ("Glowplug", d_glowplug, 2.5, 1.2, {}), ("Knocker", d_knocker, 4.4, 4.0, {"armour": True})], "Knocker 4 m = wall-top; armoured front, flank it"),
        ("OPTION B (much bigger + giant rung)", 10.4,
         [("Siphon", d_siphon, 1.0, 1.5, {}), ("Glowplug", d_glowplug, 3.0, 1.5, {}), ("Knocker", d_knocker, 5.3, 5.0, {"armour": True}), ("Seizer", d_seizer, 9.0, 9.0, {})], "Seizer: nest guard, 8-10 m (drawn 9 m)")]
SIZES = {("TODAY", "Siphon"): "~0.8 m tall", ("TODAY", "Glowplug"): "2 m long, 0.8 m", ("TODAY", "Knocker"): "~1.9 m tall",
         ("OPTION A", "Siphon"): "1.3 m (lantern 1.5)", ("OPTION A", "Glowplug"): "2.5 m long, 1.2 m", ("OPTION A", "Knocker"): "4 m tall, 2.5 m wide",
         ("OPTION B", "Siphon"): "1.3 m (lantern 1.5)", ("OPTION B", "Glowplug"): "3 m long, 1.5 m", ("OPTION B", "Knocker"): "5 m tall, 3 m wide", ("OPTION B", "Seizer"): "8-10 m, ~5 m wide"}
W = 2000
H = 120 + sum(int(r[1] * S) + 110 for r in ROWS) + 230
img = Image.new("RGB", (W, H), (34, 34, 36)); d = ImageDraw.Draw(img)
d.text((24, 14), "Raider size chart v01: today / option A / option B, one metre scale", font=F(32, True), fill=ORANGE)
d.text((24, 54), "Flat silhouettes of OUR creatures (ch 5 shapes + GM 05b Seizer), each with its one light. 1 grid square = 1 m. Master = 1.8 m. Sizes from Systems' ladder v0 (via the Office Lead).", font=F(16), fill=GREY)
y0 = 96
master_spr = sprite(d_master, 0.95, 1.8)
for title, rowh, crs, note in ROWS:
    top = y0 + 30; gy = top + int(rowh * S)
    d.text((24, y0), title, font=F(20, True), fill=ORANGE)
    if note: d.text((24 + d.textlength(title, font=F(20, True)) + 20, y0 + 4), note, font=F(15), fill=BLUE)
    d.rectangle((24, top, W - 24, gy), fill=(58, 60, 66))
    for gx in range(24, W - 24, S): d.line((gx, top, gx, gy), fill=(68, 70, 76))
    for k in range(int(rowh) + 1): d.line((24, gy - k * S, W - 24, gy - k * S), fill=(68, 70, 76) if k % 5 else (90, 92, 98))
    for k in range(0, int(rowh) + 1, 1 if rowh < 5 else 2): d.text((28, gy - k * S - 14), "%d m" % k, font=F(11), fill=GREY)
    x = 70
    def put(spr_wh, x, label, sub):
        spr, (L, Hm) = spr_wh
        im = spr.resize((max(1, int(L * S)), max(1, int(Hm * S))), Image.NEAREST)
        img.paste(im, (int(x), int(gy - Hm * S)), im)
        dd = ImageDraw.Draw(img); dd.text((x, gy + 6), label, font=F(15, True), fill=WHITE); dd.text((x, gy + 26), sub, font=F(12), fill=GREY)
        return x + max(L * S, dd.textlength(sub, font=F(12)), dd.textlength(label, font=F(15, True))) + 26
    x = put(master_spr, x, "Master", "1.8 m")
    tag = title.split(" (")[0].replace("'S BUILD", "")
    for name, fn, L, Hm, kw in crs:
        x = put(sprite(fn, L, Hm, **kw), x, name, SIZES.get((tag, name), ""))
    # scale references at the right: 4 m wall, a 3 m machine, the engine face
    rx = W - 24 - 470
    d = ImageDraw.Draw(img)
    wtop = gy - min(4.0, rowh) * S
    d.rectangle((rx, wtop, rx + 2 * S, gy), fill=STEEL); d.rectangle((rx, gy - 0.6 * S, rx + 2 * S, gy - 0.45 * S), fill=YOURS)
    d.text((rx, gy + 6), "wall 4 m", font=F(15, True), fill=WHITE)
    if rowh < 4: d.text((rx + 4, top + 4), "(cut)", font=F(11), fill=WHITE)
    mx = rx + 2 * S + 24; mh = min(2.5, rowh)
    d.rectangle((mx, gy - mh * S, mx + 3 * S, gy), fill=hx("#55575C")); d.rectangle((mx + 10, gy - mh * S + 8, mx + 3 * S - 10, gy - mh * S + 16), fill=YOURS)
    d.text((mx, gy + 6), "machine 3 m", font=F(15, True), fill=WHITE)
    ex = mx + 3 * S + 24
    for i in range(6):   # engine face steps (Ancient stone), runs off the top of the row
        sx = ex + i * 0.9 * S; d.rectangle((sx, max(top, gy - (i + 1) * 2.2 * S), W - 24, gy), fill=STONE if i % 2 == 0 else hx("#7E7466"))
    d.text((ex, gy + 6), "engine face (goes on up)", font=F(15, True), fill=WHITE)
    y0 = gy + 56 + 20
d.multiline_text((24, y0), "Reading the chart:\n"
    "- A doubles the Knocker to wall-top height and lifts the Glowplug to a big hound (back at the Master's chest; side view includes ram and sack, so the Knocker reads longer than its 2.5 m front width). The Siphon stays small: it is the swarm.\n"
    "- B adds the Seizer, about 5 Masters tall: a giant you see over your walls. It must stay readable as a walking engine block with a hump, NOT a tall box (the Knocker).\n"
    "- Every creature keeps ONE light: Siphon lantern amber, Glowplug tip tell orange, Knocker slit danger red, Seizer firebox VIOLET #A86CFF (PROPOSED: the only free hue).\n"
    "Clash to settle (GM 05b vs Systems): GM says the Seizer is 'wider than tall'; Systems gives 8-10 m tall, ~5 m wide. Drawn side-on ~9 m long x 9 m tall, ~5 m wide from the front.",
    font=F(15), fill=WHITE, spacing=5)
img = img.crop((0, 0, W, y0 + 130)); img.save(OUT); print("wrote", OUT, img.size)
