# LIFE-BAR v01 (BACK-3 follow-up): cold measured on the FULL track, independent of life. Both reads share one track and a
# left anchor and follow one rule: longer = more (life grows right when healed / shrinks left when hurt; cold grows right
# as it sets in / pulls back left when warming). V1 = frost frame on the shared track; V2 = separate frost rail on top.
# 2D paint mock-up at true 1080p over the bare-pack night frame. Run (repo root): python -I -X utf8 tools/art/life_bar_board_v01.py
import random
from PIL import Image, ImageDraw, ImageFont
src = open("tools/art/back_readout_board_v03.py", encoding="utf-8").read().split("IW, IH, CW")[0]
g = {}; exec(src, g); blizzard = g["blizzard"]; random.seed(7)
D = "ArtSource/Board/Cold/life_bar_v01"
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
PAD, GP, W = 30, 14, 2336
sheet = Image.new("RGB", (W, 6000), (24, 26, 30)); d = ImageDraw.Draw(sheet)
def lab(x, y, t): d.rectangle([x, y, x + 10 + 10 * len(t), y + 24], fill=(0, 0, 0)); d.text((x + 5, y + 2), t, fill=(210, 210, 210), font=fK)
def txt(x, y, t, c=(222, 224, 228), f=fS): d.text((x, y), t, fill=c, font=f)
def save(im, nm): im.save(f"{D}/{nm}", quality=88); return nm
base = blizzard(Image.open("ArtSource/Board/Cold/back_heater_v03/renders/bare_game_night.png").convert("RGB")).resize((1920, 1080), Image.LANCZOS)
RED = (138, 40, 34); ICE = (222, 232, 242)
X0, YC, L, T, S = 48, 1024, 340, 14, 4
def bar(im, life, cold, var, food=0.0, melt=False):
    rnd = random.Random(int(life * 1000) * 3 + int(cold * 777) + ord(var) + (5 if melt else 0))
    cw, ch = 480, 110; oy = YC - ch // 2
    ov = Image.new("RGBA", (cw * S, ch * S), (0, 0, 0, 0)); dd = ImageDraw.Draw(ov)
    sx = lambda v: int(round(v * S)); x0, yc = X0, ch // 2; t2 = T / 2; xe = x0 + L * life; xc = x0 + L * cold; xend = x0 + L
    def needles(xf, ylo, yhi, n=8, mx=10):
        for _ in range(n):
            cy = rnd.uniform(ylo, yhi); ln = rnd.uniform(3, mx)
            dd.polygon([(sx(xf), sx(cy - 1.3)), (sx(xf), sx(cy + 1.3)), (sx(xf + ln), sx(cy + rnd.uniform(-2, 2)))], fill=(*ICE, 220))
    def rime(xa, xb, edge, sg, hmax, dens=55):
        for _ in range(int(dens * (xb - xa) / L) + 2):
            cx = rnd.uniform(xa, xb); h = rnd.uniform(1.5, hmax); w = rnd.uniform(0.6, 1.8)
            dd.polygon([(sx(cx - w), sx(edge)), (sx(cx + w), sx(edge)), (sx(cx + rnd.uniform(-1.2, 1.2)), sx(edge + sg * h))], fill=(*ICE, 205))
    def grain(xa, xb, ya, yb, n):
        for _ in range(n):
            cx = rnd.uniform(xa, xb); cy = rnd.uniform(ya, yb); ln = rnd.uniform(1.5, 4)
            dd.line([sx(cx), sx(cy), sx(cx + ln), sx(cy + rnd.uniform(-1.5, 1.5))], fill=(176, 194, 214, 150), width=S // 2)
    alarm = cold >= 1
    # shared track, food stretch, life (red)
    dd.rectangle([sx(x0), sx(yc - t2), sx(xend), sx(yc + t2)], fill=(255, 255, 255, 30))
    if food > 0: dd.rectangle([sx(xe), sx(yc - t2), sx(x0 + L * min(1, life + food)), sx(yc + t2)], fill=(205, 150, 140, 115))
    dd.rectangle([sx(x0), sx(yc - t2), sx(xe), sx(yc + t2)], fill=(*RED, 235))
    for q in (0.25, 0.5, 0.75): dd.line([sx(x0 + L * q), sx(yc - t2 - 4), sx(x0 + L * q), sx(yc - t2 - 2)], fill=(255, 255, 255, 60), width=S)
    if var == "1" and cold > 0:
        xr = min(xe, xc)
        if xr > x0:      # over the red: a frost FRAME (top + bottom bands), red still visible in the middle, light frost veil
            dd.rectangle([sx(x0), sx(yc - t2), sx(xr), sx(yc - t2 + 2)], fill=(*ICE, 235)); dd.rectangle([sx(x0), sx(yc + t2 - 2), sx(xr), sx(yc + t2)], fill=(*ICE, 235))
        if xc > xe:      # over the empty track: SOLID frost (the cold that has nothing left to cover)
            dd.rectangle([sx(xe), sx(yc - t2), sx(xc), sx(yc + t2)], fill=(*ICE, 205)); grain(xe, xc, yc - t2, yc + t2, int(160 * (xc - xe) / L) + 2)
            dd.line([sx(xe), sx(yc - t2 - 1), sx(xe), sx(yc + t2 + 1)], fill=(*RED, 255), width=S)   # red end stays crisp against the ice
        rime(x0, xc, yc - t2, -1, 7 if alarm else 5); rime(x0, xc, yc + t2, 1, 7 if alarm else 5)
        if not alarm: needles(xc, yc - t2, yc + t2)
    if var == "2":       # a separate frost RAIL hugging the bar's top edge; the red bar below is never covered
        ry0, ry1 = yc - t2 - 7, yc - t2 - 2
        dd.rectangle([sx(x0), sx(ry0), sx(xend), sx(ry1)], fill=(255, 255, 255, 26))
        if cold > 0:
            dd.rectangle([sx(x0), sx(ry0), sx(xc), sx(ry1)], fill=(*ICE, 232)); rime(x0, xc, ry0, -1, 7 if alarm else 5, 70)
            if not alarm: needles(xc, ry0, ry1, 5, 8)
        if alarm:        # frozen through: frost creeps down over the red's top edge as a thin crust
            dd.rectangle([sx(x0), sx(yc - t2), sx(xe), sx(yc - t2 + 2)], fill=(*ICE, 220)); rime(x0, xe, yc - t2 + 2, 1, 3, 40)
    if alarm:            # fully frozen alarm: ice end cap grows over the bar's right end (in game: a slow white pulse)
        dd.rectangle([sx(xend), sx(yc - t2 - (9 if var == "2" else 6)), sx(xend + 3), sx(yc + t2 + 6)], fill=(*ICE, 245))
        needles(xend + 3, yc - t2 - 4, yc + t2 + 4, 6, 7)
    if melt:             # warming: frost pulls back left; drips at its front
        for _ in range(5):
            cx = rnd.uniform(xc - 12, xc); dd.line([sx(cx), sx(yc + t2), sx(cx), sx(yc + t2 + rnd.uniform(3, 8))], fill=(*ICE, 160), width=S)
    ov = ov.resize((cw, ch), Image.LANCZOS)
    out = im.convert("RGBA"); out.alpha_composite(ov, (0, oy)); return out.convert("RGB")
ROWS = [("life 100 %, cold rising", [("cold 0", 1.0, 0.0, 0, 0), ("cold 30", 1.0, 0.3, 0, 0), ("cold 70", 1.0, 0.7, 0, 0), ("cold 100 (frozen)", 1.0, 1.0, 0, 0)]),
        ("life 40 % (wounded), cold rising: THE CASE THAT FAILED", [("cold 0", 0.4, 0.0, 0, 0), ("cold 30", 0.4, 0.3, 0, 0), ("cold 70", 0.4, 0.7, 0, 0), ("cold 100 (frozen)", 0.4, 1.0, 0, 0)]),
        ("frozen, cold hurts: life drops; then warming and eating", [("cold 100, life 70", 0.7, 1.0, 0, 0), ("cold 100, life 40", 0.4, 1.0, 0, 0), ("cold 100, life 15", 0.15, 1.0, 0, 0),
                                                                    ("warming: cold 60, life 40", 0.4, 0.6, 0, 1), ("eating: life 40 + food, cold 0", 0.4, 0.0, 0.25, 0)])]
VARS = [("1", "V1  Frost frame on the shared track (Lead's reading)",
         ["Over the red, the frost is a FRAME (2 px white top and bottom bands + outward rime), so the red length still reads inside it.",
          "Over the empty track, the frost is SOLID white, so the cold length reads on past the red.  Rime spikes run the full cold length.",
          "Fully frozen: the frost reaches the end, an ice cap grows over the bar's right end, spikes get longer (in game: slow white pulse)."],
         "Con: the frame shares the bar's 14 px with the red; at cold 30-70 over a full red bar the front of the frost is a pair of 2 px bands, read mostly by the needle tip."),
        ("2", "V2  Separate frost rail on the bar's top edge (my answer)",
         ["Cold = a 5 px frost rail directly above the red bar, on its own faint full-length track; it never covers the red.",
          "Two lines, one anchor, one rule (longer = more): the red says life, the white rail says cold, each readable at any value of the other.",
          "Fully frozen: the rail reaches the end, an ice cap closes the right end, and a thin crust creeps over the red's top edge (in game: slow white pulse)."],
         "Con: two lines are a bigger HUD element; the rail is thinner than the bar, so cold is the weaker read until it is frozen; the merged 'frozen bar' look of v02 is lost.")]
y = 24
txt(PAD, y, "LIFE-BAR v01: cold measured on the full track, life inside it; both 'longer = more', left anchor", (240, 240, 240), fT); y += 58
txt(PAD, y, "Life = red bar, left anchor, shrinks from the right when hurt (wound or cold).  Cold = frost, grows from the left along the FULL track, pulls back left when warming.  Cold hurts only at 100 %.", (170, 176, 186)); y += 32
txt(PAD, y, "Tiles: 1:1 pixels of a 1080p screen, bottom-left corner, over the bare pack in a night blizzard.  Bar 340 x 14 px, dull red (138, 40, 34).  2D paint mock-up, not a shader.", (130, 136, 146), fK); y += 44
TW, TH = 440, 100; crop = (10, 974, 450, 1074); PG = []
for v, title, how, con in VARS:
    txt(PAD, y, title, (236, 150, 44), fH); y += 42
    for ln in how: txt(PAD, y, ln); y += 28
    txt(PAD, y, con, (150, 156, 166)); y += 40
    vt = []
    for rt, cells in ROWS:
        txt(PAD, y, rt, (236, 190, 120) if "FAILED" in rt else (200, 204, 210), fS); y += 30
        for c, (lb, lf, cd, fd, ml) in enumerate(cells):
            im = bar(base, lf, cd, v, fd, ml).crop(crop); x = PAD + c * (TW + GP); sheet.paste(im, (x, y)); txt(x, y + TH + 4, lb, (190, 194, 200), fK)
            vt.append((rt, save(im, f"v{v}_{len(vt)}.jpg"), lb))
        y += TH + 34
    txt(PAD, y, "x3 (for reading only): life 40 % with cold 30 / 70 / 100", (200, 204, 210)); y += 30
    x3 = []
    for k, cd in enumerate((0.3, 0.7, 1.0)):
        im = bar(base, 0.4, cd, v).crop((30, 996, 420, 1052)).resize((740, 106), Image.LANCZOS); sheet.paste(im, (PAD + k * (740 + GP), y)); x3.append(save(im, f"v{v}_x3_{k}.jpg"))
    y += 106 + 20
    fr = bar(base, 0.4, 0.7, v).resize((740, 416), Image.LANCZOS); sheet.paste(fr, (PAD, y)); lab(PAD, y, "game frame: life 40, cold 70"); fn = save(fr, f"v{v}_frame.jpg")
    y += 416 + 50; PG.append((title, how, con, vt, x3, fn))
txt(PAD, y, "Wound vs cold, both versions: a wound shrinks the red with no frost; cold damage is the same shrink, but only ever inside a full-length frozen track.", (222, 224, 228)); y += 50
sheet = sheet.crop((0, 0, W, y)); sheet.save(f"{D}/life_bar_v01.png"); sheet.save(f"{D}/life_bar_v01.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>LIFE-BAR v01</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.c{color:#9aa0aa}.g{color:#ecbe78}.t{display:inline-block;margin:0 6px 10px 0;font-size:13px;color:#bbb}.t img{display:block;width:440px;max-width:100%}.w img{width:100%;max-width:740px;display:block;margin-bottom:6px}</style>",
     "<h1>LIFE-BAR v01: cold on the full track, life inside it</h1>",
     "<p>Life = red bar, left anchor, shrinks from the right. Cold = frost, grows from the left along the FULL track, pulls back left when warming. Both: longer = more. Cold hurts only at 100 %.</p><p class=c>Tiles are 1:1 pixels of a 1080p screen. 2D paint mock-up.</p>"]
for title, how, con, vt, x3, fn in PG:
    h.append(f"<h2>{title}</h2>" + "".join(f"<p>{l}</p>" for l in how) + f"<p class=c>{con}</p>")
    last = None
    for rt, n, lb in vt:
        if rt != last: h.append(f"<p class={'g' if 'FAILED' in rt else 'c'}>{rt}</p>"); last = rt
        h.append(f"<span class=t><img src='life_bar_v01/{n}'>{lb}</span>")
    h.append("<p class=c>x3: life 40 % with cold 30 / 70 / 100</p><div class=w>" + "".join(f"<img src='life_bar_v01/{n}'>" for n in x3) + f"<img src='life_bar_v01/{fn}'></div>")
open("ArtSource/Board/Cold/life_bar_v01.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok", sheet.size)
