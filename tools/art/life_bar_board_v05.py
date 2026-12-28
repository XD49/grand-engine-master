# LIFE-BAR v05 (director on v02: frost told mostly by the OUTSIDE of the housing; heavy rime top+bottom; frost texture 10-20 % over the red,
# no veil; empty slot always the darkest part). v02 header: LIFE-BAR v02: director's combine of V1 + V2. The bar is a recessed METAL SLOT in a small steel housing; red life fill,
# left anchor. Cold frosts the slot's bare metal back (opaque where life is gone) and continues as translucent frost over the
# red (two opacities shown). V2's rime line with spikes runs along the housing's TOP edge for the full cold length, needle
# tip = cold front. Cold hurts at 100 % (ice cap on the right end cap). 2D paint mock-up at true 1080p.
# Run (repo root): python -I -X utf8 tools/art/life_bar_board_v02.py
import random
from PIL import Image, ImageDraw, ImageFont
src = open("tools/art/back_readout_board_v03.py", encoding="utf-8").read().split("IW, IH, CW")[0]
g = {}; exec(src, g); blizzard = g["blizzard"]; random.seed(7)
D = "ArtSource/Board/Cold/life_bar_v05"
fT = ImageFont.truetype("arialbd.ttf", 40); fH = ImageFont.truetype("arialbd.ttf", 30); fS = ImageFont.truetype("arial.ttf", 22); fK = ImageFont.truetype("arial.ttf", 18)
PAD, GP, W = 30, 14, 2336
sheet = Image.new("RGB", (W, 6000), (24, 26, 30)); d = ImageDraw.Draw(sheet)
def lab(x, y, t): d.rectangle([x, y, x + 10 + 10 * len(t), y + 24], fill=(0, 0, 0)); d.text((x + 5, y + 2), t, fill=(210, 210, 210), font=fK)
def txt(x, y, t, c=(222, 224, 228), f=fS): d.text((x, y), t, fill=c, font=f)
def save(im, nm): im.save(f"{D}/{nm}", quality=88); return nm
base = blizzard(Image.open("ArtSource/Board/Cold/back_heater_v03/renders/bare_game_night.png").convert("RGB")).resize((1920, 1080), Image.LANCZOS)
RED = (138, 40, 34); ICE = (222, 232, 242)
X0, YC, L, T, S = 52, 1024, 340, 12, 4          # slot 340 x 12 px inside a housing 6 px larger all round
def bar(im, life, cold, food=0.0, melt=False, op=0.15, rh=8, ob=0.40, cov=0.5):
    """op = frost texture strength over the red; rh = max rime spike height outside the housing (px at 1080p)."""
    rnd = random.Random(int(life * 1000) * 3 + int(cold * 777) + (5 if melt else 0) + int(op * 100) + rh)
    cw, ch = 480, 110; oy = YC - ch // 2
    ov = Image.new("RGBA", (cw * S, ch * S), (0, 0, 0, 0)); dd = ImageDraw.Draw(ov)
    sx = lambda v: int(round(v * S)); x0, yc = X0, ch // 2; t2 = T / 2; xe = x0 + L * life; xc = x0 + L * cold; xend = x0 + L
    hx0, hx1, hy0, hy1 = x0 - 9, xend + 9, yc - t2 - 6, yc + t2 + 6
    fx = hx0 + (hx1 - hx0) * cold                      # frost front on the housing (full housing length = full cold)
    # steel housing
    dd.rounded_rectangle([sx(hx0), sx(hy0), sx(hx1), sx(hy1)], radius=sx(5), fill=(100, 104, 110, 240))
    dd.line([sx(hx0 + 4), sx(hy0 + 0.6), sx(hx1 - 4), sx(hy0 + 0.6)], fill=(152, 158, 166, 230), width=S)
    dd.line([sx(hx0 + 4), sx(hy1 - 0.6), sx(hx1 - 4), sx(hy1 - 0.6)], fill=(52, 54, 58, 230), width=S)
    for _ in range(70):
        cx = rnd.uniform(hx0 + 3, hx1 - 3); cy = rnd.choice((rnd.uniform(hy0 + 1, yc - t2 - 1), rnd.uniform(yc + t2 + 1, hy1 - 1)))
        dd.line([sx(cx), sx(cy), sx(cx + rnd.uniform(2, 6)), sx(cy)], fill=(82, 86, 92, 160), width=S // 2)
    for rx in (hx0 + 4.5, hx1 - 4.5):
        dd.ellipse([sx(rx - 2), sx(yc - 2), sx(rx + 2), sx(yc + 2)], fill=(132, 138, 144, 255), outline=(48, 50, 54, 255), width=S // 2)
    # slot back wall: the DARKEST part of the bar, always
    dd.rectangle([sx(x0), sx(yc - t2), sx(xend), sx(yc + t2)], fill=(66, 70, 76, 255))          # v02's grey steel back wall
    for _ in range(40):
        cy = rnd.uniform(yc - t2 + 2, yc + t2 - 1); cx = rnd.uniform(x0, xend - 8)
        dd.line([sx(cx), sx(cy), sx(cx + rnd.uniform(6, 20)), sx(cy)], fill=(78, 82, 88, 200), width=S // 2)
    for q in (0.25, 0.5, 0.75): dd.line([sx(x0 + L * q), sx(yc + t2 - 3), sx(x0 + L * q), sx(yc + t2)], fill=(44, 46, 50, 255), width=S)
    if food > 0: dd.rectangle([sx(xe), sx(yc - t2), sx(x0 + L * min(1, life + food)), sx(yc + t2)], fill=(190, 128, 118, 150))
    dd.rectangle([sx(x0), sx(yc - t2), sx(xe), sx(yc + t2)], fill=(*RED, 255))
    dd.line([sx(x0), sx(yc - t2 + 0.8), sx(xend), sx(yc - t2 + 0.8)], fill=(20, 20, 22, 190), width=S * 2)
    if cold > 0:
        xr = min(xe, xc)
        # (2) frost TEXTURE over the red: fern sprigs + speckle, low strength, no veil
        A = int(255 * min(1, op * 3.2))
        for _ in range(int(26 * (xr - x0) / L)):
            px, py = rnd.uniform(x0, xr), rnd.uniform(yc - t2 + 1, yc + t2 - 1); ang = rnd.uniform(-0.6, 0.6); ln = rnd.uniform(3, 7)
            qx, qy = px + ln, py + ln * ang * 0.5
            dd.line([sx(px), sx(py), sx(qx), sx(qy)], fill=(*ICE, A), width=max(1, S // 3))
            for k in range(1, 4):
                bx, by = px + (qx - px) * k / 4, py + (qy - py) * k / 4; bl = ln * 0.35
                dd.line([sx(bx), sx(by), sx(bx + bl * 0.7), sx(by - bl * 0.7)], fill=(*ICE, int(A * 0.8)), width=max(1, S // 3))
                dd.line([sx(bx), sx(by), sx(bx + bl * 0.7), sx(by + bl * 0.7)], fill=(*ICE, int(A * 0.8)), width=max(1, S // 3))
        for _ in range(int(220 * (xr - x0) / L)):
            cx, cy = rnd.uniform(x0, xr), rnd.uniform(yc - t2, yc + t2); r = rnd.uniform(0.2, 0.6)
            dd.ellipse([sx(cx - r), sx(cy - r), sx(cx + r), sx(cy + r)], fill=(*ICE, int(A * 0.9)))
        # (3) over the empty slot: a TRANSLUCENT frost layer (ob) + the same texture, so it reads as frosted steel
        if xc > xe:
            fr = Image.new("RGBA", ov.size, (0, 0, 0, 0)); fd = ImageDraw.Draw(fr)
            fd.rectangle([sx(xe), sx(yc - t2), sx(xc), sx(yc + t2)], fill=(*ICE, int(255 * ob)))
            Ab = int(255 * min(1, ob * 1.6))
            for _ in range(int(30 * (xc - xe) / L) + 1):
                px, py = rnd.uniform(xe, xc), rnd.uniform(yc - t2 + 1, yc + t2 - 1); ang = rnd.uniform(-0.6, 0.6); ln = rnd.uniform(3, 7)
                qx, qy = px + ln, py + ln * ang * 0.5; fd.line([sx(px), sx(py), sx(qx), sx(qy)], fill=(*ICE, Ab), width=max(1, S // 3))
                for k in range(1, 4):
                    bx, by = px + (qx - px) * k / 4, py + (qy - py) * k / 4; bl = ln * 0.35
                    fd.line([sx(bx), sx(by), sx(bx + bl * 0.7), sx(by - bl * 0.7)], fill=(*ICE, int(Ab * 0.8)), width=max(1, S // 3))
                    fd.line([sx(bx), sx(by), sx(bx + bl * 0.7), sx(by + bl * 0.7)], fill=(*ICE, int(Ab * 0.8)), width=max(1, S // 3))
            for _ in range(int(240 * (xc - xe) / L)):
                cx, cy = rnd.uniform(xe, xc), rnd.uniform(yc - t2, yc + t2); r = rnd.uniform(0.2, 0.6)
                fd.ellipse([sx(cx - r), sx(cy - r), sx(cx + r), sx(cy + r)], fill=(*ICE, Ab))
            for _ in range(6):   # ragged frost front inside the slot
                cy = rnd.uniform(yc - t2, yc + t2); ln = rnd.uniform(2, 6)
                fd.polygon([(sx(xc), sx(cy - 1.1)), (sx(xc), sx(cy + 1.1)), (sx(xc + ln), sx(cy + rnd.uniform(-1.5, 1.5)))], fill=(*ICE, int(255 * min(1, ob + 0.3))))
            ov.alpha_composite(fr)
        # (1a) broken frost crust on the rim, under the spikes: about `cov` covered, densest at the outer edge, thinning inward
        for outer, inner in ((hy0, yc - t2 - 1), (hy1, yc + t2 + 1)):
            span = inner - outer
            for _ in range(int(cov * 3.6 * (fx - hx0))):
                cx = rnd.uniform(hx0 + 1, fx - 0.5); cy = outer + span * rnd.random() ** 2.4; r = rnd.uniform(0.45, 1.2)
                dd.ellipse([sx(cx - r * 1.4), sx(cy - r), sx(cx + r * 1.4), sx(cy + r)], fill=(*ICE, 225))
            dd.line([sx(hx0 + 2), sx(outer), sx(fx - 0.5), sx(outer)], fill=(*ICE, int(150 + 90 * cov)), width=S)   # frost hugging the outer edge
        # (1) main cold tell: a line of BIG spikes / crystals sitting on the housing's outer edges; the steel rim stays visible between them
        for edge, sg in ((hy0, -1), (hy1, 1)):
            n = int(46 * (fx - hx0) / L) + 2
            for _ in range(n):
                cx = rnd.uniform(hx0 + 2, fx - 1); h = rnd.uniform(2.5, rh); w = rnd.uniform(0.8, 2.0); lean = rnd.uniform(-1.8, 1.8)
                dd.polygon([(sx(cx - w), sx(edge + sg * -0.8)), (sx(cx + w), sx(edge + sg * -0.8)), (sx(cx + lean), sx(edge + sg * h))], fill=(*ICE, 228))
            for _ in range(int(40 * (fx - hx0) / L) + 2):   # small crystal grains on the rim edge itself (steel shows between)
                cx = rnd.uniform(hx0 + 2, fx - 1); cy = edge + sg * -rnd.uniform(0.3, 1.6); r = rnd.uniform(0.5, 1.1)
                dd.ellipse([sx(cx - r), sx(cy - r), sx(cx + r), sx(cy + r)], fill=(*ICE, 200))
        if cold < 1:     # crisp front: a small cluster of needles pointing right at the front, top and bottom
            for edge, sg in ((hy0, -1), (hy1, 1)):
                for _ in range(4):
                    cy = edge + sg * rnd.uniform(0, 3); ln = rnd.uniform(4, 9)
                    dd.polygon([(sx(fx - 1), sx(cy - 1.1)), (sx(fx - 1), sx(cy + 1.1)), (sx(fx + ln), sx(cy + rnd.uniform(-1.5, 1.5)))], fill=(*ICE, 240))
        if cold >= 1:    # frozen: spikes along the whole housing; ice cap closes the right end
            dd.rounded_rectangle([sx(hx1 - 9), sx(hy0 - 3), sx(hx1 + 2), sx(hy1 + 3)], radius=sx(3), fill=(*ICE, 248))
            for _ in range(7):
                cy = rnd.uniform(hy0, hy1); ln = rnd.uniform(3, 8)
                dd.polygon([(sx(hx1 + 2), sx(cy - 1.3)), (sx(hx1 + 2), sx(cy + 1.3)), (sx(hx1 + 2 + ln), sx(cy + rnd.uniform(-2, 2)))], fill=(*ICE, 225))
    if melt:
        for _ in range(6):
            cx = rnd.uniform(fx - 16, fx); dd.line([sx(cx), sx(hy1 + 1), sx(cx), sx(hy1 + rnd.uniform(4, 9))], fill=(*ICE, 170), width=S)
    ov = ov.resize((cw, ch), Image.LANCZOS)
    out = im.convert("RGBA"); out.alpha_composite(ov, (0, oy)); return out.convert("RGB")
ROWS = [("life 100 %, cold rising", [("cold 0", 1.0, 0.0, 0, 0), ("cold 30", 1.0, 0.3, 0, 0), ("cold 70", 1.0, 0.7, 0, 0), ("cold 100 (frozen)", 1.0, 1.0, 0, 0)]),
        ("life 40 % (wounded), cold rising: THE CASE THAT FAILED", [("cold 0", 0.4, 0.0, 0, 0), ("cold 30", 0.4, 0.3, 0, 0), ("cold 70", 0.4, 0.7, 0, 0), ("cold 100 (frozen)", 0.4, 1.0, 0, 0)]),
        ("frozen, cold hurts: life drops; then warming and eating", [("cold 100, life 70", 0.7, 1.0, 0, 0), ("cold 100, life 40", 0.4, 1.0, 0, 0), ("cold 100, life 15", 0.15, 1.0, 0, 0),
                                                                    ("warming: cold 60, life 40", 0.4, 0.6, 0, 1), ("eating: life 40 + food, cold 0", 0.4, 0.0, 0.25, 0)])]
TW, TH = 440, 100; crop = (10, 974, 450, 1074); PG = {"main": [], "op": [], "alt": []}
y = 24
txt(PAD, y, "LIFE-BAR v05: v04 + a broken frost crust on the rim (about half covered) under the spikes", (240, 240, 240), fT); y += 58
txt(PAD, y, "Life = red fill in a recessed steel slot, left anchor, shrinks from the right.  Where life is gone, v02's grey steel back wall shows.", (222, 224, 228)); y += 30
txt(PAD, y, "Cold = a broken frost crust on the housing rim (about 50 % covered, densest at the outer edge, thinning inward, steel showing in patches) + big spikes (8 px) on top, crisp needle front.", (222, 224, 228)); y += 30
txt(PAD, y, "Inside the slot the frost is see-through: a faint texture over the red (about 15 %), a translucent frost layer + texture over the bare back (40 % here).  Frozen: spikes full length + ice cap.", (222, 224, 228)); y += 34
txt(PAD, y, "Tiles: 1:1 pixels of a 1080p screen, bottom-left corner, over the bare pack in a night blizzard.  Housing 358 x 24 px, slot 340 x 12 px; with spikes about 40 px tall.  2D paint mock-up.", (130, 136, 146), fK); y += 40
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
txt(PAD, y, "Rim crust coverage: 40 / 50 (used) / 60 %  (life 40 + cold 70, and the weakest case life 100 + cold 30)", (240, 240, 240), fH); y += 42
cells = [("40 %, life 40 cold 70", 0.4, 0.7, 0.4), ("60 %, life 40 cold 70", 0.4, 0.7, 0.6), ("40 %, life 100 cold 30", 1.0, 0.3, 0.4), ("60 %, life 100 cold 30", 1.0, 0.3, 0.6)]
for c, (lb, lf, cd, cv) in enumerate(cells):
    im = bar(base, lf, cd, cov=cv).crop(crop); x = PAD + c * (TW + GP); sheet.paste(im, (x, y)); txt(x, y + TH + 4, lb, (190, 194, 200), fK); PG["op"].append((save(im, f"cov_{c}.jpg"), lb))
x = PAD + 4 * (TW + GP); txt(x, y + 6, "40 %: steel clearly dominant, frost"); txt(x, y + 36, "reads as a rough white edge.  60 %:"); txt(x, y + 66, "close to v03's band.  50 % used.", (150, 156, 166))
y += TH + 30
txt(PAD, y, "x3 of the coverage pair (life 40, cold 70): 40 % | 60 %", (200, 204, 210)); y += 30
for k, cv in enumerate((0.4, 0.6)):
    im = bar(base, 0.4, 0.7, cov=cv).crop((30, 996, 420, 1052)).resize((740, 106), Image.LANCZOS); sheet.paste(im, (PAD + k * (740 + GP), y)); PG["op"].append((save(im, f"cov_x3_{k}.jpg"), f"x3 {int(cv*100)} %"))
y += 106 + 40
txt(PAD, y, "Game frame (1080p scaled down): life 40, cold 70", (240, 240, 240), fH); y += 42
fr = bar(base, 0.4, 0.7).resize((740, 416), Image.LANCZOS); sheet.paste(fr, (PAD, y)); fn = save(fr, "frame.jpg")
cr = bar(base, 0.4, 0.7).crop((0, 880, 560, 1080)); sheet.paste(cr, (PAD + 740 + GP, y)); lab(PAD + 740 + GP, y, "1:1 corner"); cn = save(cr, "frame_1to1.jpg")
x = PAD + 740 + GP + 560 + GP
txt(x, y + 10, "Cons:", (236, 150, 44))
for i, l in enumerate(["With spikes the bar is about 40 px tall: the heaviest HUD item;",
                       "it should fade out with the bar when full and warm.",
                       "The crust is painted dots; a real texture would look less regular.",
                       "The fern texture reads as speckle at 1:1.",
                       "Steel drawn flat (screen UI).",
                       "Wound = red shrinks, bare grey back, no spikes."]):
    txt(x, y + 44 + i * 30, l, (150, 156, 166) if i < 5 else (222, 224, 228))
y += 416 + 40
sheet = sheet.crop((0, 0, W, y)); sheet.save(f"{D}/life_bar_v05.png"); sheet.save(f"{D}/life_bar_v05.jpg", quality=86)
h = ["<!doctype html><meta charset=utf-8><meta name=viewport content='width=device-width,initial-scale=1'><title>LIFE-BAR v05</title>",
     "<style>body{background:#181a1e;color:#e6e6e6;font:16px Arial,sans-serif;margin:16px}h1{font-size:22px}p{max-width:900px}.c{color:#9aa0aa}.g{color:#ecbe78}.t{display:inline-block;margin:0 6px 10px 0;font-size:13px;color:#bbb}.t img{display:block;width:440px;max-width:100%}.w img{width:100%;max-width:740px;display:block;margin-bottom:6px}</style>",
     "<h1>LIFE-BAR v05: v04 + a broken frost crust on the rim</h1>",
     "<p>Life = red fill in a recessed steel slot, left anchor, shrinks from the right; where life is gone the grey steel back wall shows. Cold = a broken frost crust on the housing rim (about 50 % covered, densest at the outer edge, steel showing in patches) with big spikes on top, crisp needle front. Inside the slot the frost is see-through: faint texture over the red (15 %), translucent frost + texture over the bare back (40 %). Frozen: spikes full length + ice cap, slow pulse in game.</p><p class=c>Tiles are 1:1 pixels of a 1080p screen. 2D paint mock-up.</p>"]
last = None
for rt, n, lb in PG["main"]:
    if rt != last: h.append(f"<p class={'g' if 'FAILED' in rt else 'c'}>{rt}</p>"); last = rt
    h.append(f"<span class=t><img src='life_bar_v05/{n}'>{lb}</span>")
h.append("<h2>x3: life 40 % with cold 30 / 70 / 100</h2><div class=w>" + "".join(f"<img src='life_bar_v05/{n}'>" for n in x3) + "</div>")
h.append("<h2>Rim crust coverage: 40 % vs 60 % (main rows use 50 %)</h2>" + "".join(f"<span class=t><img src='life_bar_v05/{n}'>{lb}</span>" for n, lb in PG["op"]))
h.append(f"<h2>Game frame: life 40, cold 70</h2><div class=w><img src='life_bar_v05/{fn}'><img src='life_bar_v05/{cn}'></div>")
open("ArtSource/Board/Cold/life_bar_v05.html", "w", encoding="utf-8", newline="\n").write("\n".join(h))
print("ok", sheet.size)
