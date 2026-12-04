# Art, 2026-12-03: "PLAINWORK AS RAMS WOULD DESIGN IT" trial sheet v01. Blender (Eevee) renders + the kit system;
# grid and datum lines drawn exactly over the two orthographic views (elevation, plan) from the camera numbers.
# Run after tools/blender/make_art_plainwork_rams_v01.py:   python tools/art2d/compose_plainwork_rams_v01.py
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Environment", "PlainworkRams", "renders")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Plainwork Rams v01.png")
if os.path.exists(OUT): raise SystemExit("EXISTS: " + OUT)
J = json.load(open(os.path.join(RD, "ART_PlainworkRams_cams_v01.json")))
F = lambda s, b=False: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
BG, TXT, AMB, DIM, GRID = (32, 32, 34), (225, 225, 225), (242, 178, 38), (175, 175, 178), (40, 120, 230)
def R(n): return Image.open(os.path.join(RD, "ART_PlainworkRams_%s_v01.png" % n)).convert("RGB")

# ---- elevation: the U grid and the datum lines over the front ortho ----
def elev_overlay():
    im = R("elev"); W, H = im.size; e = J["elev"]; k = W / e["scale"]; U = J["U"]
    px = lambda x: W / 2 + (x - e["cx"]) * k; pz = lambda z: H / 2 - (z - e["cz"]) * k
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(ov)
    i = 0
    while True:                                                    # vertical U lines
        x = e["cx"] - e["scale"] / 2 + i * U; i += 1
        if x > e["cx"] + e["scale"] / 2: break
        xx = round(x / U) * U; strong = abs(xx - round(xx)) < 1e-6
        d.line((px(xx), 0, px(xx), H), fill=(*GRID, 120 if strong else 45), width=2 if strong else 1)
    z = 0.0
    while pz(z) > 0:
        strong = abs(z - round(z)) < 1e-6
        d.line((0, pz(z), W, pz(z)), fill=(*GRID, 120 if strong else 45), width=2 if strong else 1); z += U
    DAT = [(0.0, "0  floor"), (0.25, "0.25  plinth top"), (0.5, "0.5  control line (knob centres)"), (0.75, "0.75  label line"),
           (1.0, "1.0  WORK LINE"), (1.5, "1.5  feeder top"), (2.0, "2.0  storage top"), (2.5, "2.5  lid gap"), (3.0, "3.0  smelter top"), (5.0, "5.0  pole + flue top")]
    for z, t in DAT:
        d.line((0, pz(z), W, pz(z)), fill=(*AMB, 230), width=3 if z == 1.0 else 2)
    out = Image.alpha_composite(im.convert("RGBA"), ov).convert("RGB")
    LB = 430                                                       # a label band on the left, so no label sits on a part
    full = Image.new("RGB", (W + LB, H), BG); full.paste(out, (LB, 0)); fd = ImageDraw.Draw(full)
    for z, t in DAT:
        fd.line((LB - 40, pz(z), LB, pz(z)), fill=AMB, width=3 if z == 1.0 else 2)
        fd.text((10, pz(z) - 14), t, font=F(23, True), fill=AMB)
    return full

# ---- plan: the 1 m grid and every part's grid cell over the top ortho ----
CELLS = [("feeder", -6, 0, 2, 1), ("belt", -4, 0, 2, 1), ("belt", -2, 0, 2, 1), ("belt", 0, 0, 2, 1), ("inserter", 2, 0, 1, 1),
         ("smelter", 3, -1, 3, 3), ("inserter", 6, 0, 1, 1), ("storage", 7, 0, 2, 2), ("pole", -1.25, 2.5, .5, .5), ("pole", 4.5, 3.0, .5, .5)]
def plan_overlay():
    im = R("plan"); W, H = im.size; p = J["plan"]; k = W / p["scale"]
    px = lambda x: W / 2 + (x - p["cx"]) * k; py = lambda y: H / 2 - (y - p["cy"]) * k
    ov = Image.new("RGBA", im.size, (0, 0, 0, 0)); d = ImageDraw.Draw(ov)
    for x in range(-10, 14): d.line((px(x), 0, px(x), H), fill=(*GRID, 150), width=2)
    for y in range(-8, 10): d.line((0, py(y), W, py(y)), fill=(*GRID, 150), width=2)
    for x in range(-7, 11): d.text((px(x) + 4, 6), "%d" % x, font=F(20, True), fill=(*GRID, 255))
    for n, x, y, w, h in CELLS:
        d.rectangle((px(x), py(y + h), px(x + w), py(y)), outline=(*AMB, 255), width=4)
        tl = "%s %gx%g" % (n, w, h); tw = d.textlength(tl, font=F(20, True))
        d.rectangle((px(x) + 4, py(y) + 6, px(x) + 12 + tw, py(y) + 32), fill=(20, 20, 22, 220))
        d.text((px(x) + 8, py(y) + 7), tl, font=F(20, True), fill=(*AMB, 255))
    return Image.alpha_composite(im.convert("RGBA"), ov).convert("RGB")

PAD, HEAD, CW = 24, 170, 1600
W = PAD + CW + PAD + CW + PAD
EH = int((W - 2 * PAD) * 900 / (2460 + 430))
PH = int(CW * 1100 / 1700)
H = HEAD + (44 + 1000 + PAD) + (44 + EH + PAD) + (44 + 1000 + PAD) + (44 + PH + PAD) + 70
sheet = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(sheet)
d.text((PAD, 20), "PLAINWORK AS RAMS WOULD DESIGN IT: trial pass v01   (Blender, Eevee; no Codex)", font=F(56, True), fill=AMB)
d.multiline_text((PAD, 96), "Director: \"if Dieter Rams designed this factory part... a systematic scale where parts line up... same size or same corner rounding size\".\n"
                 "ONE-TIME EXCEPTION: the earlier art rules (worn look, materials, L13/L21, Plainwork v01/v02) are set aside for this pass. Not a lock.", font=F(26), fill=TXT, spacing=6)
def cap(x, y, t, s=30): d.text((x, y), t, font=F(s, True), fill=AMB)

y = HEAD
cap(PAD, y, "THE KIT: every part is built only from these numbers")
d.rectangle((PAD, y + 44, PAD + CW, y + 44 + 1000), fill=(42, 42, 45))
ROWS = [("GRID UNIT U", "0.25 m. Every size and height is a whole number of U. Floor grid 1 m = 4U."),
        ("CORNERS (2 only)", "R1 = 0.125 m (U/2): every body and plinth.   R2 = 0.03 m: plates, strips, bars."),
        ("GRILLE", "round holes 62.5 mm (U/4) at 125 mm (U/2) pitch; fields are whole U."),
        ("KNOB K1 / WHEEL K2", "K1 = 0.25 m (U).   K2 = 0.75 m (3U).   Both 0.125 m deep."),
        ("LABEL / TYPE", "one aluminium strip 62.5 mm (U/4) high; one type size, 40 mm, lower case."),
        ("PANEL GAP", "10 mm: between panels, doors, the lid, and parts side by side."),
        ("PLINTH", "U high, inset U/2, dark grey, under every part."),
        ("DATUM LINES", "0.5 controls   0.75 labels   1.0 WORK LINE   1.5   2.0   3.0   5.0"),
        ("COLOUR", "body light warm grey #E4E3DF; brushed aluminium; dark grey #3A3B3D;\nONE accent #F2B226 per part, on its one main control."),
        ("TEXTURES", "procedural: powder-coat grain, brushed aluminium, grille holes,\nribbed belt rubber, printed type, gridded concrete floor.")]
ty = y + 64
for k_, v in ROWS:
    d.text((PAD + 24, ty), k_, font=F(28, True), fill=AMB); d.multiline_text((PAD + 400, ty), v, font=F(26), fill=TXT, spacing=6)
    ty += 34 * (v.count("\n") + 1) + 30
PARTS = ["THE 6 PARTS (footprint, top, accent)",
         "belt 1 x 2 m, top on the work line, stop knob K1",
         "inserter 1 x 1 m base, turret 2U, arm U/2, knob K1",
         "tray feeder 2 x 1 m, top 1.5, hopper, push button K1",
         "smelter 3 x 3 m, top 3.0, door 6U, hand-wheel K2",
         "storage 2 x 2 m, top 2.0, two doors, latch K1",
         "power pole on 2 x 2U, 5 m, cross arm 8U, band U/2"]
ty += 10
for i, t in enumerate(PARTS):
    d.text((PAD + 24, ty), t, font=F(28 if i == 0 else 26, i == 0), fill=AMB if i == 0 else TXT); ty += 40
cap(PAD + CW + PAD, y, "1  THE PARTS LINED UP ON THE GRID (shared plinth, work line, label line, control line)")
sheet.paste(R("lineup"), (PAD + CW + PAD, y + 44))
y += 44 + 1000 + PAD
cap(PAD, y, "2  ELEVATION: front view with the U grid (blue; 1 m lines stronger) and the datum lines (amber). Edges land on the grid.")
sheet.paste(elev_overlay().resize((W - 2 * PAD, EH), Image.LANCZOS), (PAD, y + 44))
y += 44 + EH + PAD
cap(PAD, y, "3  A SMALL FACTORY in iso build view: feeder > belts > inserter > smelter > inserter > storage, 2 poles")
sheet.paste(R("iso"), (PAD, y + 44))
cap(PAD + CW + PAD, y, "4  THIRD PERSON: behind the 1.8 m hooded Master (stand-in), co-op mate by the storage")
sheet.paste(R("thirdp"), (PAD + CW + PAD, y + 44))
y += 44 + 1000 + PAD
cap(PAD, y, "5  PLAN: the 1 m grid (blue) and each part's grid cell (amber)")
sheet.paste(plan_overlay().resize((CW, PH), Image.LANCZOS), (PAD, y + 44))
x = PAD + CW + PAD
d.rectangle((x, y + 44, W - PAD, y + 44 + PH), fill=(42, 42, 45))
NOTES = [("WHAT TO JUDGE", AMB, True),
         ("Does the Rams/Braun grammar hold at factory size, with the\nkit numbers making the parts read as one family?", TXT, False),
         ("HOW IT LINES UP", AMB, True),
         ("Every part stands on the same plinth (top 0.25). Every belt,\ninserter base, feeder slot and storage slot meets the 1.0 work\n"
          "line. Labels share one line (0.75), knobs share one line (0.5).\nThe smelter door runs from the work line to the lid gap (1.0-2.5).", TXT, False),
         ("HONEST LIMITS", AMB, True),
         ("Clean and new on purpose (this pass only). The 40 mm type is\ntrue to size, so it is too small to read at iso distance; a game\n"
          "would print it bigger. The Master is a simple stand-in.\nThe inserter on the right is turned to show its arm.", TXT, False),
         ("IF IT DOES NOT WORK", AMB, True),
         ("We go back to the earlier Plainwork concepts (v01/v02).", TXT, False)]
ty = y + 64
for t, c, b in NOTES:
    d.multiline_text((x + 24, ty), t, font=F(30 if b else 26, b), fill=c, spacing=6); ty += (t.count("\n") + 1) * 34 + (8 if b else 24)
d.text((PAD, H - 50), "Art, 2026-12-03. Shapes: tools/blender/make_art_plainwork_rams_v01.py. System: reports/explore/Art - Plainwork Rams system v01.md. "
       "Renders: ArtSource/Environment/PlainworkRams/renders/.", font=F(24), fill=DIM)
os.makedirs(os.path.dirname(OUT), exist_ok=True); sheet.save(OUT); print("SHEET", OUT, sheet.size)
