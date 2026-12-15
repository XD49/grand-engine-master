# LIFE-BAR v02: director's combine of V1 + V2. The bar is a recessed METAL SLOT in a small steel housing; red life fill,
# left anchor. Cold frosts the slot's bare metal back (opaque where life is gone) and continues as translucent frost over the
# red (two opacities shown). V2's rime line with spikes runs along the housing's TOP edge for the full cold length, needle
# tip = cold front. Cold hurts at 100 % (ice cap on the right end cap). 2D paint mock-up at true 1080p.
# Run (repo root): python -I -X utf8 tools/art/life_bar_board_v02.py
import random
from PIL import Image, ImageDraw, ImageFont
src = open("tools/art/back_readout_board_v03.py", encoding="utf-8").read().split("IW, IH, CW")[0]
g = {}; exec(src, g); blizzard = g["blizzard"]; random.seed(7)
D = "ArtSource/Board/Cold/life_bar_v02"
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
PAD, GP, W = 30, 14, 2336
sheet = Image.new("RGB", (W, 6000), (24, 26, 30)); d = ImageDraw.Draw(sheet)
def lab(x, y, t): d.rectangle([x, y, x + 10 + 10 * len(t), y + 24], fill=(0, 0, 0)); d.text((x + 5, y + 2), t, fill=(210, 210, 210), font=fK)
def txt(x, y, t, c=(222, 224, 228), f=fS): d.text((x, y), t, fill=c, font=f)
def save(im, nm): im.save(f"{D}/{nm}", quality=88); return nm
base = blizzard(Image.open("ArtSource/Board/Cold/back_heater_v03/renders/bare_game_night.png").convert("RGB")).resize((1920, 1080), Image.LANCZOS)
RED = (138, 40, 34); ICE = (222, 232, 242)
X0, YC, L, T, S = 52, 1024, 340, 12, 4          # slot 340 x 12 px inside a housing 6 px larger all round
def bar(im, life, cold, food=0.0, melt=False, op=0.45, rimeline=True):
    rnd = random.Random(int(life * 1000) * 3 + int(cold * 777) + (5 if melt else 0) + int(op * 100))
    cw, ch = 480, 110; oy = YC - ch // 2
    ov = Image.new("RGBA", (cw * S, ch * S), (0, 0, 0, 0)); dd = ImageDraw.Draw(ov)
    sx = lambda v: int(round(v * S)); x0, yc = X0, ch // 2; t2 = T / 2; xe = x0 + L * life; xc = x0 + L * cold; xend = x0 + L
    hx0, hx1, hy0, hy1 = x0 - 9, xend + 9, yc - t2 - 6, yc + t2 + 6
    # steel housing: dull forged steel, light top bevel, dark bottom bevel, rounded end caps with a rivet each
    dd.rounded_rectangle([sx(hx0), sx(hy0), sx(hx1), sx(hy1)], radius=sx(5), fill=(96, 100, 106, 235))
    dd.line([sx(hx0 + 4), sx(hy0 + 0.6), sx(hx1 - 4), sx(hy0 + 0.6)], fill=(150, 156, 164, 230), width=S)
    dd.line([sx(hx0 + 4), sx(hy1 - 0.6), sx(hx1 - 4), sx(hy1 - 0.6)], fill=(50, 52, 56, 230), width=S)
    for _ in range(70):   # faint forging marks
        cx = rnd.uniform(hx0 + 3, hx1 - 3); cy = rnd.choice((rnd.uniform(hy0 + 1, yc - t2 - 1), rnd.uniform(yc + t2 + 1, hy1 - 1)))
        dd.line([sx(cx), sx(cy), sx(cx + rnd.uniform(2, 6)), sx(cy)], fill=(80, 84, 90, 160), width=S // 2)
    for rx in (hx0 + 4.5, hx1 - 4.5):
        dd.ellipse([sx(rx - 2), sx(yc - 2), sx(rx + 2), sx(yc + 2)], fill=(130, 136, 142, 255), outline=(48, 50, 54, 255), width=S // 2)
    # recessed slot: bare metal back with an inner shadow along the top
    dd.rectangle([sx(x0), sx(yc - t2), sx(xend), sx(yc + t2)], fill=(66, 70, 76, 255))
    for _ in range(40):
        cy = rnd.uniform(yc - t2 + 2, yc + t2 - 1); cx = rnd.uniform(x0, xend - 8)
        dd.line([sx(cx), sx(cy), sx(cx + rnd.uniform(6, 20)), sx(cy)], fill=(78, 82, 88, 200), width=S // 2)
    for q in (0.25, 0.5, 0.75): dd.line([sx(x0 + L * q), sx(yc + t2 - 3), sx(x0 + L * q), sx(yc + t2)], fill=(44, 46, 50, 255), width=S)   # quarter notches in the slot floor
    if food > 0: dd.rectangle([sx(xe), sx(yc - t2), sx(x0 + L * min(1, life + food)), sx(yc + t2)], fill=(190, 128, 118, 150))
    dd.rectangle([sx(x0), sx(yc - t2), sx(xe), sx(yc + t2)], fill=(*RED, 255))
    dd.line([sx(x0), sx(yc - t2 + 0.8), sx(xend), sx(yc - t2 + 0.8)], fill=(20, 20, 22, 190), width=S * 2)        # inner shadow (slot lip)
    # frost on the slot: opaque over bare metal, translucent (op) over the red, same grain carried across
    if cold > 0:
        xr = min(xe, xc)
        fr = Image.new("RGBA", ov.size, (0, 0, 0, 0)); fd = ImageDraw.Draw(fr)
        if xr > x0: fd.rectangle([sx(x0), sx(yc - t2), sx(xr), sx(yc + t2)], fill=(*ICE, int(255 * op)))
        if xc > xe: fd.rectangle([sx(xe), sx(yc - t2), sx(xc), sx(yc + t2)], fill=(*ICE, 232))
        for _ in range(int(260 * (xc - x0) / L) + 4):
            cx = rnd.uniform(x0, xc); cy = rnd.uniform(yc - t2, yc + t2); ln = rnd.uniform(1.5, 4)
            a = 120 if cx < xe else 150
            fd.line([sx(cx), sx(cy), sx(cx + ln), sx(cy + rnd.uniform(-1.5, 1.5))], fill=(172, 190, 212, a), width=S // 2)
        if xc < xend:   # ragged frost front inside the slot
            for _ in range(7):
                cy = rnd.uniform(yc - t2, yc + t2); ln = rnd.uniform(2, 7)
                fd.polygon([(sx(xc), sx(cy - 1.2)), (sx(xc), sx(cy + 1.2)), (sx(xc + ln), sx(cy + rnd.uniform(-1.5, 1.5)))], fill=(*ICE, 200 if xc > xe else int(255 * op) + 40))
        ov.alpha_composite(fr)
        if rimeline:    # V2's crisp marker: rime line + spikes along the housing's top edge, full cold length, needle tip
            dd.rectangle([sx(hx0 + 4), sx(hy0 - 1.5), sx(xc), sx(hy0 + 1)], fill=(*ICE, 240))
            for _ in range(int(70 * (xc - x0) / L) + 3):
                cx = rnd.uniform(hx0 + 4, xc); h = rnd.uniform(1.5, 7 if cold >= 1 else 5); w = rnd.uniform(0.6, 1.8)
                dd.polygon([(sx(cx - w), sx(hy0 - 1)), (sx(cx + w), sx(hy0 - 1)), (sx(cx + rnd.uniform(-1.2, 1.2)), sx(hy0 - 1 - h))], fill=(*ICE, 210))
            if cold < 1:
                for k in range(3): dd.polygon([(sx(xc), sx(hy0 - 1.6 + k)), (sx(xc), sx(hy0 + 0.4 + k * 0.3)), (sx(xc + 6 + 3 * (k == 1)), sx(hy0 - 0.3 + (k - 1) * 1.6))], fill=(*ICE, 235))
    if cold >= 1:       # frozen through: ice cap over the right end cap (in game: slow white pulse)
        dd.rounded_rectangle([sx(hx1 - 9), sx(hy0 - 3), sx(hx1 + 2), sx(hy1 + 3)], radius=sx(3), fill=(*ICE, 245))
        for _ in range(6):
            cy = rnd.uniform(hy0, hy1); ln = rnd.uniform(3, 7)
            dd.polygon([(sx(hx1 + 2), sx(cy - 1.3)), (sx(hx1 + 2), sx(cy + 1.3)), (sx(hx1 + 2 + ln), sx(cy + rnd.uniform(-2, 2)))], fill=(*ICE, 220))
    if melt:
        for _ in range(5):
            cx = rnd.uniform(xc - 14, xc); dd.line([sx(cx), sx(hy1), sx(cx), sx(hy1 + rnd.uniform(3, 8))], fill=(*ICE, 160), width=S)
    ov = ov.resize((cw, ch), Image.LANCZOS)
    out = im.convert("RGBA"); out.alpha_composite(ov, (0, oy)); return out.convert("RGB")
ROWS = [("life 100 %, cold rising", [("cold 0", 1.0, 0.0, 0, 0), ("cold 30", 1.0, 0.3, 0, 0), ("cold 70", 1.0, 0.7, 0, 0), ("cold 100 (frozen)", 1.0, 1.0, 0, 0)]),
        ("life 40 % (wounded), cold rising: THE CASE THAT FAILED", [("cold 0", 0.4, 0.0, 0, 0), ("cold 30", 0.4, 0.3, 0, 0), ("cold 70", 0.4, 0.7, 0, 0), ("cold 100 (frozen)", 0.4, 1.0, 0, 0)]),
        ("frozen, cold hurts: life drops; then warming and eating", [("cold 100, life 70", 0.7, 1.0, 0, 0), ("cold 100, life 40", 0.4, 1.0, 0, 0), ("cold 100, life 15", 0.15, 1.0, 0, 0),
                                                                    ("warming: cold 60, life 40", 0.4, 0.6, 0, 1), ("eating: life 40 + food, cold 0", 0.4, 0.0, 0.25, 0)])]
TW, TH = 440, 100; crop = (10, 974, 450, 1074); PG = {"main": [], "op": [], "alt": []}
y = 24
txt(PAD, y, "LIFE-BAR v02: the bar as a metal slot; cold frosts the slot (V1 base + V2's rime line)", (240, 240, 240), fT); y += 58
txt(PAD, y, "Life = red fill in a recessed slot in a small steel housing, left anchor, shrinks from the right.  Where life is gone you see the slot's bare metal back.", (222, 224, 228)); y += 30
txt(PAD, y, "Cold frosts that metal from the left along the FULL slot: opaque frost on bare metal, translucent frost (45 % here) over the red, like frost on glass over the fill.", (222, 224, 228)); y += 30
txt(PAD, y, "A rime line with spikes on the housing's TOP edge runs the full cold length; its needle tip is the cold front at any life value.  Frozen through (100 %): ice cap on the right end, in game a slow pulse.", (222, 224, 228)); y += 34
txt(PAD, y, "Tiles: 1:1 pixels of a 1080p screen, bottom-left corner, over the bare pack in a night blizzard.  Housing 358 x 24 px, slot 340 x 12 px.  2D paint mock-up, not a shader.", (130, 136, 146), fK); y += 40
for rt, cells in ROWS:
    txt(PAD, y, rt, (236, 190, 120) if "FAILED" in rt else (200, 204, 210)); y += 30
    for c, (lb, lf, cd, fd, ml) in enumerate(cells):
        im = bar(base, lf, cd, fd, ml).crop(crop); x = PAD + c * (TW + GP); sheet.paste(im, (x, y)); txt(x, y + TH + 4, lb, (190, 194, 200), fK); PG["main"].append((rt, save(im, f"m_{len(PG['main'])}.jpg"), lb))
    y += TH + 34
txt(PAD, y, "x3 (for reading only): life 40 % with cold 30 / 70 / 100", (240, 240, 240), fH); y += 42
x3 = []
for k, cd in enumerate((0.3, 0.7, 1.0)):
    im = bar(base, 0.4, cd).crop((30, 996, 420, 1052)).resize((740, 106), Image.LANCZOS); sheet.paste(im, (PAD + k * (740 + GP), y)); x3.append(save(im, f"x3_{k}.jpg"))
y += 106 + 30
txt(PAD, y, "Frost opacity over the red: 35 % vs 50 % (life 100 and life 40, both at cold 70)", (240, 240, 240), fH); y += 42
for c, (lb, lf, op) in enumerate([("35 %, life 100", 1.0, 0.35), ("50 %, life 100", 1.0, 0.5), ("35 %, life 40", 0.4, 0.35), ("50 %, life 40", 0.4, 0.5)]):
    im = bar(base, lf, 0.7, op=op).crop(crop); x = PAD + c * (TW + GP); sheet.paste(im, (x, y)); txt(x, y + TH + 4, lb, (190, 194, 200), fK); PG["op"].append((save(im, f"op_{c}.jpg"), lb))
x = PAD + 4 * (TW + GP); txt(x, y + 6, "35 %: red stays red, frost is a haze."); txt(x, y + 36, "50 %: red turns pink-grey; cold reads"); txt(x, y + 66, "stronger, life weaker.  My lean: 40 %.")
y += TH + 50
txt(PAD, y, "Another reading of his sentence (small): no rime line; the frost on the slot alone tells cold", (200, 204, 210), fH); y += 42
for c, (lb, lf, cd) in enumerate([("life 40, cold 30", 0.4, 0.3), ("life 40, cold 70", 0.4, 0.7), ("life 100, cold 70", 1.0, 0.7), ("life 40, cold 100", 0.4, 1.0)]):
    im = bar(base, lf, cd, rimeline=False).crop(crop); x = PAD + c * (TW + GP); sheet.paste(im, (x, y)); txt(x, y + TH + 4, lb, (190, 194, 200), fK); PG["alt"].append((save(im, f"alt_{c}.jpg"), lb))
x = PAD + 4 * (TW + GP); txt(x, y + 6, "Cleaner housing, but the cold front over"); txt(x, y + 36, "red is only a translucent edge: life 100 /"); txt(x, y + 66, "cold 70 is the weak case.  I'd keep the line.", (150, 156, 166))
y += TH + 50
txt(PAD, y, "Game frame (1080p scaled down): life 40, cold 70", (240, 240, 240), fH); y += 42
fr = bar(base, 0.4, 0.7).resize((740, 416), Image.LANCZOS); sheet.paste(fr, (PAD, y)); fn = save(fr, "frame.jpg")
cr = bar(base, 0.4, 0.7).crop((0, 880, 560, 1080)); sheet.paste(cr, (PAD + 740 + GP, y)); lab(PAD + 740 + GP, y, "1:1 corner"); cn = save(cr, "frame_1to1.jpg")
x = PAD + 740 + GP + 560 + GP
txt(x, y + 10, "Cons:", (236, 150, 44))
for i, l in enumerate(["The housing makes the bar a bigger, heavier object (24 px tall);",
                       "it should fade out with the bar when full and warm.",
                       "Steel is drawn flat (screen UI, not lit by the scene); in game it",
                       "could take the scene's light, which needs a UI shader.",
                       "Frost over red at 1:1 is subtle at any opacity: the rime line",
                       "carries the cold front over the red; the slot frost carries it",
                       "over the empty part.  Wound = red shrinks, slot stays bare."]):
    txt(x, y + 44 + i * 30, l, (150, 156, 166) if i < 6 else (222, 224, 228))
y += 416 + 40
sheet = sheet.crop((0, 0, W, y)); sheet.save(f"{D}/life_bar_v02.png"); sheet.save(f"{D}/life_bar_v02.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>LIFE-BAR v02</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.c{color:#9aa0aa}.g{color:#ecbe78}.t{display:inline-block;margin:0 6px 10px 0;font-size:13px;color:#bbb}.t img{display:block;width:440px;max-width:100%}.w img{width:100%;max-width:740px;display:block;margin-bottom:6px}</style>",
     "<h1>LIFE-BAR v02: the bar as a metal slot; cold frosts the slot</h1>",
     "<p>Life = red fill in a recessed steel slot, left anchor, shrinks from the right. Where life is gone you see the slot's bare metal back. Cold frosts that metal from the left along the full slot: opaque on bare metal, translucent (45 %) over the red. A rime line on the housing's top edge runs the full cold length; its needle tip is the cold front. Frozen (100 %): ice cap on the right end, slow pulse in game.</p><p class=c>Tiles are 1:1 pixels of a 1080p screen. 2D paint mock-up.</p>"]
last = None
for rt, n, lb in PG["main"]:
    if rt != last: h.append(f"<p class={'g' if 'FAILED' in rt else 'c'}>{rt}</p>"); last = rt
    h.append(f"<span class=t><img src='life_bar_v02/{n}'>{lb}</span>")
h.append("<h2>x3: life 40 % with cold 30 / 70 / 100</h2><div class=w>" + "".join(f"<img src='life_bar_v02/{n}'>" for n in x3) + "</div>")
h.append("<h2>Frost opacity over the red: 35 % vs 50 %</h2><p class=c>My lean: about 40 %.</p>" + "".join(f"<span class=t><img src='life_bar_v02/{n}'>{lb}</span>" for n, lb in PG["op"]))
h.append("<h2>Another reading: no rime line, slot frost only</h2><p class=c>Cleaner, but life 100 / cold 70 becomes a weak read. I'd keep the line.</p>" + "".join(f"<span class=t><img src='life_bar_v02/{n}'>{lb}</span>" for n, lb in PG["alt"]))
h.append(f"<h2>Game frame: life 40, cold 70</h2><div class=w><img src='life_bar_v02/{fn}'><img src='life_bar_v02/{cn}'></div>")
open("ArtSource/Board/Cold/life_bar_v02.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok", sheet.size)
