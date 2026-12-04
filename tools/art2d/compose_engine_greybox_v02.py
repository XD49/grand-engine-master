# Art, 2026-12-03: the ENGINE GREY BOX v02 sheet (whole current engine, for the director's sign-off).
# Run after tools/blender/make_art_engine_greybox_v02.py (renders *_v02b.png, labels *_v02c.json):
#   python tools/art2d/compose_engine_greybox_v02.py
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "renders")
OUT = os.path.join(ROOT, "reports", "art", "engine_greybox", "engine_greybox_v02.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
LAB = json.load(open(os.path.join(RD, "ART_EngineGreyBox_labels_v02c.json")))
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
KC = {"lock": (150, 150, 152), "new": (205, 188, 160), "draft": (140, 165, 200)}   # the colour key
BG, TXT, AMB = (32, 32, 34), (225, 225, 225), (242, 178, 38)

def tile(name):
    return Image.open(os.path.join(RD, "ART_EngineGreyBox_%s_v02b.png" % name)).convert("RGB")

def labelled(im, key, w, h, fs, crop=(0, 0, 1, 1)):
    cx0, cy0, cx1, cy1 = crop
    im = im.crop((int(cx0 * im.width), int(cy0 * im.height), int(cx1 * im.width), int(cy1 * im.height))).resize((w, h), Image.LANCZOS); d = ImageDraw.Draw(im); f = F(fs, True); used = []
    pts = [dict(a, x=(a["x"] - cx0) / (cx1 - cx0), y=(a["y"] - cy0) / (cy1 - cy0)) for a in LAB[key] if a["vis"]]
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

def timeline(im, s):
    """the shift beat: throw at 0, the beam ~1.6 s later (L23)"""
    d = ImageDraw.Draw(im); x0, y0, L = int(30 * s), int(30 * s), int(520 * s)
    d.rectangle((x0 - 14 * s, y0 - 12 * s, x0 + L + 40 * s, y0 + 70 * s), fill=(20, 20, 22))
    d.line((x0, y0 + 28 * s, x0 + L, y0 + 28 * s), fill=TXT, width=max(2, int(3 * s)))
    for t, lab, c in ((0, "THROW (lever)", TXT), (1.6, "BEAM  +1.6 s (L23)", AMB)):
        x = x0 + L * t / 1.8; d.line((x, y0 + 14 * s, x, y0 + 42 * s), fill=c, width=max(3, int(5 * s)))
        d.text((x - (0 if t == 0 else 230 * s), y0 + 46 * s), lab, font=F(int(20 * s), True), fill=c)
    d.text((x0, y0 - 6 * s), "after the throw:", font=F(int(17 * s)), fill=TXT)
    return im

PAD = 24; HEAD = 170
LW, LH = 2400, 1500; SW, SH = (LW - PAD) // 2, int((LW - PAD) // 2 * 0.625)
FC = (0.06, 0.2, 0.94, 0.86); RW = 1700; RH = int(RW * (FC[3] - FC[1]) * 1000 / ((FC[2] - FC[0]) * 1600)); QW, QH = (RW - PAD) // 2, int((RW - PAD) // 2 * 0.625)
PW = 960
W = PAD + LW + PAD + RW + PAD + PW + PAD
H = HEAD + 44 + LH + PAD + 44 + SH + PAD + 60
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "ENGINE GREY BOX v02: the whole current engine, for the director's sign-off", font=F(54, True), fill=AMB)
d.text((PAD, 92), "Blender, Eevee, light from the top only (L14). Outline v13 + LD grey box v08 (4 faces) + GM cylinder crest + Art's proposals. "
       "Yellow figure = the Master, 1.8 m (D7). Built on grey box v01 (d0e2ef8). Art, 2026-12-03.", font=F(28), fill=TXT)
d.text((PAD, 128), "Colour key and every label:  grey = LOCKED (L-row)   warm grey = PROPOSAL (Art)   blue-grey = DRAFT.   "
       "Every state shows the pistons at 1-3-4-2 (1 and 4 up).", font=F(28, True), fill=TXT)

def cap(x, y, t, c=TXT, s=30): d.text((x, y), t, font=F(s, True), fill=c)
# left: the main view, third person
x, y = PAD, HEAD
cap(x, y, "MAIN VIEW, third person at eye height, 2 players.  b) FULL REV: balls swung out wide, sleeve up, pistons 1-3-4-2", AMB)
sheet.paste(labelled(tile("rev_thirdp"), "rev_thirdp", LW, LH, 26), (x, y + 44))
y2 = y + 44 + LH + PAD
cap(x, y2, "a) IDLE (third person): balls hang low, no beam")
sheet.paste(tile("idle_thirdp").resize((SW, SH), Image.LANCZOS), (x, y2 + 44))
cap(x + SW + PAD, y2, "c) SHIFT (third person): lever thrown, the beam fires straight up")
sheet.paste(timeline(tile("shift_thirdp").resize((SW, SH), Image.LANCZOS), 1.0), (x + SW + PAD, y2 + 44))
# middle: front views
x = PAD + LW + PAD
cap(x, y, "FRONT (south face), b) FULL REV: every part labelled")
sheet.paste(labelled(tile("rev_front"), "rev_front", RW, RH, 19, FC), (x, y + 44))
y3 = y + 44 + RH + PAD
cap(x, y3, "a) IDLE (front)", s=26); sheet.paste(tile("idle_front").resize((QW, QH), Image.LANCZOS), (x, y3 + 40))
cap(x + QW + PAD, y3, "c) SHIFT (front)", s=26)
sheet.paste(timeline(tile("shift_front").resize((QW, QH), Image.LANCZOS), 0.62), (x + QW + PAD, y3 + 40))
y4 = y3 + 40 + QH + PAD
cap(x, y4, "Iso, small extra (build mode only): the hollow post from above", s=26)
iso = tile("rev_iso"); iw = QW; ih = int(iw * iso.height / iso.width)
sheet.paste(iso.resize((iw, ih), Image.LANCZOS), (x, y4 + 40))
nx = x + QW + PAD; ny = y4 + 40
notes = ("The crown (D3) is a HOLLOW post.\nThe beam (D4) comes out of the beam\nmouth on the 13.2 m top and goes\nstraight up its middle. The 4 balls\n"
         "swing round the outside on arms\nhinged at the top collar, so they\nnever cross the beam. The sleeve\nrides up as they swing out, like a\nreal governor.\n\n"
         "No glow from below: one high sun\nand the sky; the beam is the only\nlight source and it points up.")
d.multiline_text((nx, ny), notes, font=F(22), fill=TXT, spacing=6)
# right: the side panel
x = PAD + LW + PAD + RW + PAD; y = HEAD
d.rectangle((x - 10, y - 6, x + PW, H - 40), fill=(42, 42, 45))
cap(x, y, "LOCKED ENGINE ROWS", AMB, 32); y += 48
ROWS = [("L01", "Stepped pyramid, ruin restored", "drawn"), ("L02", "Every face the same", "drawn (x4)"),
        ("L03", "Ch3 face layout", "drawn (v08)"), ("L04", "Trays, fuel in / ore out", "drawn"),
        ("L05", "Casting Wheel, one per face", "drawn"), ("L06", "Bar shelf out front", "drawn"),
        ("L07", "3 bar openings over the shelf", "drawn"), ("L08", "Stairs + Pulpit deck", "drawn"),
        ("L09", "Lectern v02 + throw lever", "proxy box"), ("L10", "Inspection Port, bronze grate", "proxy grate"),
        ("L11", "Cylinders, 4 per face", "drawn"), ("L12", "Flywheel, half-round", "drawn"),
        ("L13", "Metal order (stone/iron, bronze)", "rule"), ("L14", "No glow from below", "rule, kept"),
        ("L15", "No Frostpunk look", "rule"), ("L16", "PS2 look, sharp", "rule"),
        ("L17", "The Gasket wall ~49 m out", "not in model"), ("L18", "Heat ring, south first", "not in model"),
        ("L19", "Earned ground never lost", "rule"), ("L21", "The Master's builds", "rule"),
        ("L22", "Raider looks", "not here"), ("L23", "The rite: beam ~1.6 s after throw", "state c"),
        ("L25", "Rite icons (UI only)", "not drawn"), ("L26", "Deadblock look v1", "not here"),
        ("L27", "Engine mark: the stripe", "not in grey"), ("L28", "Drive End = west face", "labelled"),
        ("L29", "Size ladder B", "Master shown")]
for rid, t, s in ROWS:
    d.text((x, y), rid, font=F(22, True), fill=KC["lock"]); d.text((x + 62, y), t, font=F(22), fill=TXT)
    d.text((x + PW - 20 - d.textlength(s, font=F(20)), y + 1), s, font=F(20), fill=(170, 170, 170)); y += 31
d.text((x, y), "(L20 and L24 moved to D7 and D8.)", font=F(20), fill=(170, 170, 170)); y += 46
cap(x, y, "STILL OPEN, for your sign-off", AMB, 32); y += 48
OPEN = [("new", "Piston shafts: tail rods, crossheads, guide rail ~17 m"), ("new", "Pyramid top: 2 more 2.2 m steps to 13.2 m"),
        ("new", "Beam mouth on the top"), ("draft", "Crown / Governor (D3): hollow post, 4 balls"),
        ("draft", "The beam up through it (D4)"), ("draft", "Corner towers"), ("draft", "Exhaust collectors to the towers"),
        ("lock", "Shelf top brass (L13): director to confirm"), ("lock", "Drive End crank exit (L28): not drawn yet,\n   must clear the Pulpit")]
for k, t in OPEN:
    d.rectangle((x, y + 4, x + 20, y + 24), fill=KC[k], outline=(15, 15, 15))
    d.multiline_text((x + 32, y), t, font=F(22), fill=TXT, spacing=4); y += 34 * (t.count("\n") + 1)
y += 20
cap(x, y, "NOTES", AMB, 28); y += 40
d.multiline_text((x, y), "Lectern and Inspection Port are plain proxies\n(LD v08 has the deck, not these two).\n"
                 "Sources: engine concepts locked v02 (rows),\nGM crest A (cylinders), WB ch3 (D3, D4).\n"
                 "Third person is the main view; iso is build mode.", font=F(21), fill=(190, 190, 190), spacing=5)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
