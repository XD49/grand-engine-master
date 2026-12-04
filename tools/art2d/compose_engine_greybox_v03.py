# Art, 2026-12-03: the ENGINE GREY BOX v03 sheet (after the director's notes on v02).
# Run after tools/blender/make_art_engine_greybox_v03.py (renders *_v03.png, labels *_v03.json):
#   python tools/art2d/compose_engine_greybox_v03.py
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "art", "engine_greybox", "engine_greybox_v03.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
LAB = json.load(open(os.path.join(RD, "ART_EngineGreyBox_labels_v03.json")))
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
KC = {"lock": (150, 150, 152), "new": (205, 188, 160), "draft": (140, 165, 200), "dim": (242, 178, 38)}   # the colour key
BG, TXT, AMB = (32, 32, 34), (225, 225, 225), (242, 178, 38)

def tile(name):
    return Image.open(os.path.join(RD, "ART_EngineGreyBox_%s_v03.png" % name)).convert("RGB")

def labelled(im, key, w, h, fs, crop=(0, 0, 1, 1), dims=True, labels=True):
    cx0, cy0, cx1, cy1 = crop
    im = im.crop((int(cx0 * im.width), int(cy0 * im.height), int(cx1 * im.width), int(cy1 * im.height))).resize((w, h), Image.LANCZOS); d = ImageDraw.Draw(im); f = F(fs, True); used = []
    sx = lambda v: (v - cx0) / (cx1 - cx0) * w; sy = lambda v: (v - cy0) / (cy1 - cy0) * h
    if dims:                                     # dimension lines first, in amber, text box at the middle
        for a in LAB[key]:
            if a["kind"] != "dim": continue
            x0, y0, x1, y1 = sx(a["x"]), sy(a["y"]), sx(a["x2"]), sy(a["y2"])
            d.line((x0, y0, x1, y1), fill=(20, 20, 20), width=7); d.line((x0, y0, x1, y1), fill=AMB, width=4)
            for px, py in ((x0, y0), (x1, y1)): d.ellipse((px - 7, py - 7, px + 7, py + 7), fill=AMB, outline=(20, 20, 20), width=2)
            tw = d.textlength(a["text"], font=f) + 14; mx, my = (x0 + x1) / 2, (y0 + y1) / 2
            rc = (mx - tw / 2, my - fs / 2 - 5, mx + tw / 2, my + fs / 2 + 5); used.append(rc)
            d.rectangle(rc, fill=AMB, outline=(20, 20, 20), width=2); d.text((rc[0] + 7, rc[1] + 3), a["text"], font=f, fill=(15, 15, 15))
    if not labels: return im
    pts = [dict(a, x=(a["x"] - cx0) / (cx1 - cx0), y=(a["y"] - cy0) / (cy1 - cy0)) for a in LAB[key] if a["vis"] and a["kind"] != "dim"]
    pts = [a for a in pts if 0 < a["x"] < 1 and 0 < a["y"] < 1]
    pts.sort(key=lambda a: a["y"])
    for a in pts:
        ax, ay = a["x"] * w, a["y"] * h
        tw = d.textlength(a["text"], font=f) + 12; th = fs + 8
        best = None
        for r in (70, 110, 150, 200, 260, 320):
            for dx, dy in ((1, -1), (-1, -1), (1, 1), (-1, 1), (1, 0), (-1, 0), (0, -1), (0, 1)):
                x0 = ax + dx * r - (tw if dx < 0 else 0 if dx > 0 else tw / 2); y0 = ay + dy * r * 0.6 - th / 2
                rc = (x0, y0, x0 + tw, y0 + th)
                if rc[0] < 4 or rc[1] < 4 or rc[2] > w - 4 or rc[3] > h - 4: continue
                if any(not (rc[2] + 6 < u[0] or rc[0] - 6 > u[2] or rc[3] + 4 < u[1] or rc[1] - 4 > u[3]) for u in used): continue
                best = rc; break
            if best: break
        if not best: print("NO ROOM", key, a["id"]); continue
        used.append(best); cx = best[0] if ax < best[0] else best[2] if ax > best[2] else (best[0] + best[2]) / 2
        cy = (best[1] + best[3]) / 2
        d.line((ax, ay, cx, cy), fill=(20, 20, 20), width=4); d.line((ax, ay, cx, cy), fill=KC[a["kind"]], width=2)
        d.ellipse((ax - 5, ay - 5, ax + 5, ay + 5), fill=KC[a["kind"]], outline=(20, 20, 20), width=2)
        d.rectangle(best, fill=KC[a["kind"]], outline=(20, 20, 20), width=2)
        d.text((best[0] + 6, best[1] + 3), a["text"], font=f, fill=(15, 15, 15))
    return im

PAD = 24; HEAD = 170
LW, LH = 2400, 1500                                   # main view
RW, RH = 1600, 1000                                   # stairs views
SW = (LW + PAD + RW - 3 * PAD) // 4; SH = int(SW * 0.625)
PW = 900
W = PAD + LW + PAD + RW + PAD + PW + PAD
H = HEAD + 44 + LH + PAD + 44 + SH + PAD + 60
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE GREY BOX v03: the director's notes on v02", font=F(54, True), fill=AMB)
d.text((PAD, 92), "Blender, Eevee, light from the top only (L14). Built on grey box v02 (6af62d3). Yellow figure = the Master, 1.8 m (D7). "
       "Crown shown = option A (ribs); all 4 options are on the crown options sheet. Art, 2026-12-03.", font=F(28), fill=TXT)
d.text((PAD, 128), "Colour key:  grey = LOCKED   warm grey = PROPOSAL / new in v03   blue-grey = DRAFT   amber = a measured width (m).",
       font=F(28, True), fill=TXT)
def cap(x, y, t, c=TXT, s=30): d.text((x, y), t, font=F(s, True), fill=c)
x, y = PAD, HEAD
cap(x, y, "MAIN VIEW, third person at eye height: FULL REV, every part labelled", AMB)
sheet.paste(labelled(tile("rev_thirdp"), "rev_thirdp", LW, LH, 26, dims=False), (x, y + 44))
x2 = PAD + LW + PAD
cap(x2, y, "STAIRS + PULPIT, third person: one 3.0 m walk, no corner where they meet", AMB)
sheet.paste(labelled(tile("rev_stairs_tp"), "rev_stairs_tp", RW, RH, 22, dims=False), (x2, y + 44))
yb = y + 44 + RH + PAD
cap(x2, yb, "PLAN (top down), south face: the widths for LD", AMB)
PH = LH - RH - PAD - 44
sheet.paste(labelled(tile("rev_stairs_top"), "rev_stairs_top", RW, PH, 22, crop=(0, (1 - PH / RH) / 2, 1, 1 - (1 - PH / RH) / 2), labels=False), (x2, yb + 44))
y2 = y + 44 + LH + PAD
for i, (key, t, crop) in enumerate((("idle_thirdp", "a) IDLE: balls low, no beam", (0, 0, 1, 1)),
                                    ("shift_thirdp", "c) SHIFT: beam up, light inside the crown", (0, 0, 1, 1)),
                                    ("rev_front", "FRONT, full rev", (0.06, 0.12, 0.94, 0.67)),
                                    ("rev_iso", "Iso (build mode only): towers now on step 2", (0.12, 0.12, 0.88, 0.88)))):
    xx = PAD + i * (SW + PAD); cap(xx, y2, t, s=26)
    im = tile(key); im = im.crop((int(crop[0] * im.width), int(crop[1] * im.height), int(crop[2] * im.width), int(crop[3] * im.height)))
    sheet.paste(im.resize((SW, SH), Image.LANCZOS), (xx, y2 + 40))
# side panel
x = PAD + LW + PAD + RW + PAD; y = HEAD
d.rectangle((x - 10, y - 6, x + PW, H - 40), fill=(42, 42, 45))
cap(x, y, "WHAT CHANGED IN v03", AMB, 32); y += 50
CH = [("draft", "1. Crown post (D3): now see-through, light\n   from inside it. 4 options on their own sheet:\n   A ribs, B window slots, C tapered louvres,\n   D lattice. Shown here: A."),
      ("draft", "2. Corner towers carried down past the top\n   step to step 2 (6.6 m), on a plinth. They no\n   longer sit half off the edge. The 4 cylinder\n   arms already run down into the crankcase."),
      ("lock", "3. Tray intake: NO opening in the wall now.\n   The arched throats are gone; the wall face is\n   plain. The trays sit in the ground in front\n   and feed down, under the wall."),
      ("new", "4. Stairs and Pulpit: the SAME width, 3.0 m,\n   joined at full width with no landing, so there\n   is no corner to get stuck in. Pulpit 7.0 x 3.0 m\n   (was 4.0 x 2.0). Stairs were 1.2 m.")]
for k, t in CH:
    d.rectangle((x, y + 4, x + 20, y + 24), fill=KC[k], outline=(15, 15, 15))
    d.multiline_text((x + 32, y), t, font=F(23), fill=TXT, spacing=5); y += 31 * (t.count("\n") + 1) + 16
y += 10; cap(x, y, "WIDTHS FOR HOME LD (m)", AMB, 32); y += 50
WD = [("Stairs, clear width", "3.0"), ("Pulpit deck, width (out from the wall)", "3.0"), ("Pulpit deck, length", "7.0"),
      ("Deck top", "3.9"), ("Stair rise x treads", "20 x 0.195"), ("Tread depth", "0.28"), ("Stair run, deck to foot", "5.6"),
      ("Deck edge out past the wall face", "0.6"), ("Rail height", "1.0"), ("Back of deck from the Wheel", "0.05 clear")]
for t, v in WD:
    d.text((x, y), t, font=F(23), fill=TXT); d.text((x + PW - 30 - d.textlength(v, font=F(23, True)), y), v, font=F(23, True), fill=AMB); y += 34
y += 6
d.multiline_text((x, y), "3.0 m: two big Masters pass on the stairs and\nthe camera has room behind them (third person).\n"
                 "The deck had to grow outward: the Casting Wheel\nsits right behind it (edge at 21.05 m).", font=F(21), fill=(190, 190, 190), spacing=5)
y += 4 * 27 + 26
cap(x, y, "OK IN PRINCIPLE (director)", AMB, 28); y += 42
d.multiline_text((x, y), "Piston shafts, pyramid top to 13.2 m,\nthe hollow crown idea.", font=F(23), fill=TXT, spacing=5); y += 2 * 30 + 24
cap(x, y, "STILL OPEN", AMB, 28); y += 42
for k, t in (("draft", "Pick a crown option (A-D)"), ("new", "Guide rail ~17 m"), ("draft", "Corner towers, exhaust"),
             ("lock", "Shelf top brass (L13)"), ("lock", "Drive End crank exit (L28), not drawn"), ("lock", "Lectern, Inspection Port: proxies")):
    d.rectangle((x, y + 4, x + 20, y + 24), fill=KC[k], outline=(15, 15, 15)); d.text((x + 32, y), t, font=F(23), fill=TXT); y += 34
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
