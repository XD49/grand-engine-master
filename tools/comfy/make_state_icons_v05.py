# Building state icons v05 (Art, 2026-12-03, UI check of v04): each icon quantises to its OWN state colour plus the neutrals,
# so no other state's colour (e.g. danger red on No power) can appear on its edges. Same shapes and colours as v04.
# Was v04 (Art, 2026-12-03, Lead ruling): the No power and No input frames and marks move from #D8A24A to the
# HUD yellow #F2B226 (they mark things the Master built; #D8A24A brass is for the Ancients only, ch9). Writes NoPower + NoInput v04.
# Was v03: NoInput lifted to a lighter steel (Lead: #343A44 too dark to read).
# v02 was never made as a file (UI's notes called v01 "v02"); this is the next free number.
# Changes from v01: the NoInput hopper is filled with light steel #6B6E78 (bone outline kept), the empty feed is a
# dashed light line #8E9199, and the icons quantise to a fixed palette (no dark #343A44 seams). Other icons: same shapes.
# Writes OUTSIDE GrandEngine/Assets (copying into Unity is the Lead's or Coder's job):
#   reports/art/ui/state_icons/ICO_State_NoInput_v03.png and reports/board/img/Art - Building state icons v03.png
# Was: Building state icons v01 (Art, 2026-12-02), from the UI Designer's drafts (reports/UI Designer - Hotbar icon set v1.md, section 3).
# Bolted square plates (they sit on the player's machines: boxes and bolts = the player's builds), 64 px, 4 px bone line like the
# hotbar set, a 4 px border in the state colour. Worst wins: 1 Damaged > 2 No power > 3 No fuel > 4 No input > 5 Output full.
# Damaged also changes the silhouette (a corner of the plate broken off), so the worst state reads before its colour.
# Drawn at 4x and reduced, then quantised to 16 colours (PS2 look). Writes:
#   GrandEngine/Assets/_Game/Art/UI/StateIcons/ICO_State_<Name>_v01.png  (64 x 64, alpha)
#   reports/board/img/Art - Building state icons v01.png                   (card: 64 / 44 / 32 px, over a building in the world)
import os, math
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "art", "ui", "state_icons"); os.makedirs(OUT, exist_ok=True)
IMG = os.path.join(ROOT, "reports", "board", "img"); VER = "v05"
import sys
for _p in (os.path.join(OUT, "ICO_State_NoInput_%s.png" % VER), os.path.join(OUT, "ICO_State_NoPower_%s.png" % VER), os.path.join(IMG, "Art - Building state icons %s.png" % VER)):
    if os.path.exists(_p): sys.exit("exists: " + _p)
STEEL, STEEL_HI = "#6B6E78", "#8E9199"
S = 4; N = 64 * S                                                    # supersample
BONE, PLATE, PLATE_HI, PLATE_LO, BOLT_LO = "#E6DDC8", "#3A3F46", "#555B64", "#2A2E34", "#8E9199"
STATES = [("Damaged", "#E8553C"), ("NoPower", "#F2B226"), ("NoFuel", "#9CC8F0"), ("NoInput", "#F2B226"), ("OutputFull", "#FFD98A")]
LABEL = {"Damaged": "1. Damaged", "NoPower": "2. No power", "NoFuel": "3. No fuel", "NoInput": "4. No input", "OutputFull": "5. Output full"}
def P(*xy): return [v * S for v in xy]
def W(w): return int(w * S)

def plate(d, col, broken=False):
    x0, y0, x1, y1 = 4, 4, 60, 60
    poly = [(x0, y0), (x1, y0), (x1, y1), (x0, y1)]
    if broken: poly = [(x0, y0), (44, y0), (49, 9), (54, 12), (x1, 20), (x1, y1), (x0, y1)]   # top-right corner snapped off
    d.polygon([(x * S, y * S) for x, y in poly], fill=PLATE)
    d.line([(x0 * S, y1 * S), (x0 * S, y0 * S), (poly[1][0] * S, y0 * S)], fill=PLATE_HI, width=W(5))          # lit top-left edge
    d.line([(x1 * S, (poly[-3][1] if broken else y0) * S), (x1 * S, y1 * S), (x0 * S, y1 * S)], fill=PLATE_LO, width=W(5))
    d.line([(x * S, y * S) for x, y in poly + [poly[0]]], fill=col, width=W(4), joint="curve")
    for bx, by in ((10, 10), (54, 54), (10, 54)) + (() if broken else ((54, 10),)):                         # bolts
        d.ellipse(P(bx - 3, by - 3, bx + 3, by + 3), fill=BOLT_LO); d.ellipse(P(bx - 3, by - 3, bx + 2, by + 2), fill=BONE)

def glyph(d, name, col):
    L = dict(fill=BONE, width=W(4))
    if name == "Damaged":                                             # warning triangle in red, split by a bone crack
        d.polygon([(x * S, y * S) for x, y in ((32, 15), (49, 47), (15, 47))], outline=None, fill=None)
        d.line([(x * S, y * S) for x, y in ((32, 15), (49, 47), (15, 47), (32, 15))], fill=col, width=W(5), joint="curve")
        d.line([(x * S, y * S) for x, y in ((31, 23), (35, 31), (28, 36), (33, 44))], **L, joint="curve")
    elif name == "NoPower":                                           # amber spark, bone bar through it
        d.polygon([(x * S, y * S) for x, y in ((37, 11), (19, 36), (30, 36), (25, 54), (45, 27), (34, 27), (41, 11))], fill=col)
        d.line(P(15, 15, 49, 49), fill=PLATE, width=W(10)); d.line(P(15, 15, 49, 49), **L)     # the bar crosses the spark (other diagonal)
    elif name == "NoFuel":                                            # frost flake: 6 arms with forked tips (cold = starving)
        for i in range(6):
            a = math.radians(90 + 60 * i); ex, ey = 32 + 17 * math.cos(a), 32 - 17 * math.sin(a)
            d.line(P(32, 32, ex, ey), fill=col, width=W(4))
            mx, my = 32 + 11 * math.cos(a), 32 - 11 * math.sin(a)
            for s in (-1, 1):
                b = a + s * math.radians(45); d.line(P(mx, my, mx + 5 * math.cos(b), my - 5 * math.sin(b)), fill=col, width=W(3))
        d.ellipse(P(29, 29, 35, 35), fill=BONE)
    elif name == "NoInput":                                           # empty hopper (bone) + amber drop arrow with nothing in it
        hop = [(x * S, y * S) for x, y in ((15, 27), (49, 27), (41, 50), (23, 50))]
        d.polygon(hop, fill=STEEL)                                    # v03: light steel body, reads on the dark plate
        d.line(hop + [hop[0]], **L, joint="curve")
        for y in (32, 38, 44): d.line(P(32, y, 32, y + 3), fill=STEEL_HI, width=W(3))   # empty: a dashed light feed line
        for y in (11, 17): d.line(P(32, y, 32, y + 3), fill=col, width=W(4))
        d.polygon([(x * S, y * S) for x, y in ((26, 21), (38, 21), (32, 25))], fill=col)
    else:                                                             # stacked plates, the top one sliding off (full)
        for i, y in enumerate((44, 36, 28)):
            d.rectangle(P(16, y, 48, y + 5), fill=col)
        d.polygon([(x * S, y * S) for x, y in ((22, 17), (50, 13), (51, 18), (23, 22))], fill=col)
        d.line(P(16, 50, 48, 50), fill=PLATE_LO, width=W(2))

def icon(name, col):
    im = Image.new("RGBA", (N, N), (0, 0, 0, 0)); d = ImageDraw.Draw(im)
    plate(d, col, broken=(name == "Damaged")); glyph(d, name, col)
    sm = im.resize((64, 64), Image.LANCZOS)
    a = sm.getchannel("A").point(lambda v: 255 if v > 110 else 0)    # hard alpha edge (PS2 cut-out, no soft fringe)
    pal = sorted({col} | {BONE, PLATE, PLATE_HI, PLATE_LO, BOLT_LO, STEEL, STEEL_HI})   # v05: own colour + neutrals only
    pi = Image.new("P", (1, 1)); flat = []
    for c in pal: flat += [int(c[k:k + 2], 16) for k in (1, 3, 5)]
    pi.putpalette(flat + flat[:3] * (256 - len(pal)))
    rgb = sm.convert("RGB").quantize(palette=pi, dither=Image.Dither.NONE).convert("RGB")
    out = rgb.convert("RGBA"); out.putalpha(a); return out

icons = {}
for name, col in STATES:
    icons[name] = icon(name, col)
    if name in ("NoInput", "NoPower"): p = os.path.join(OUT, "ICO_State_%s_%s.png" % (name, VER)); icons[name].save(p); print("WROTE", p)

# ---- card
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150)
card = Image.new("RGB", (1600, 900), BG); d = ImageDraw.Draw(card)
d.text((16, 10), "Building state icons v05 (each icon: its own colour only): bolted plates over the player's machines (worst wins, 1 beats 5)", font=F(24), fill=ORANGE)
for i, (name, col) in enumerate(STATES):
    x = 30 + i * 310; y = 70
    d.rectangle([x, y, x + 280, y + 300], fill=(48, 46, 50))
    big = icons[name].resize((192, 192), Image.NEAREST); card.paste(big, (x + 44, y + 14), big)
    for j, sz in enumerate((64, 44, 32)):
        sm = icons[name].resize((sz, sz), Image.LANCZOS) if sz != 64 else icons[name]
        card.paste(sm, (x + 30 + j * 82 + (64 - sz) // 2, y + 220 + (64 - sz) // 2), sm)
    d.text((x, y + 310), LABEL[name], font=F(20), fill=tuple(int(col[k:k + 2], 16) for k in (1, 3, 5)))
d.text((30, 410), "Top: 3x zoom (64 px, nearest).  Row: 64 / 44 / 32 px.", font=F(15, False), fill=GREY)
# in the world: a grey building at factory zoom (~54 px per m), icon 0.5 m across = ~27 px, and in third person (~250 px/m) = ~120 px
def scene(x, y, w, h, pxm, label, names):
    d.rectangle([x, y, x + w, y + h], fill=(122, 117, 108)); d.text((x + 8, y + 6), label, font=F(15), fill=(20, 18, 20))
    for k, nm in enumerate(names):
        bw = int(2 * pxm); bx = x + 40 + k * int(3.2 * pxm); by = y + h - 30 - bw
        d.rectangle([bx, by, bx + bw, by + bw], fill=(107, 107, 112), outline=(70, 70, 74), width=2)
        s = int(0.5 * pxm); ic = icons[nm].resize((s, s), Image.LANCZOS if s < 64 else Image.NEAREST)
        cx = bx + bw // 2 - s // 2; cy = by - int(1.2 * pxm * 0.5) - s; card.paste(ic, (cx, cy), ic)
scene(30, 450, 900, 300, 54, "Factory view, zoomed out (~54 px/m): icon 0.5 m = 27 px", [n for n, _ in STATES])
scene(960, 450, 610, 300, 80, "Factory view, zoomed in (~80 px/m): 40 px", ["Damaged", "NoFuel"])
for j, s in enumerate(("Same 4 px bone line and colours as the UI Designer's set; the shapes follow the drafts. Damaged alone has a snapped-off corner, so the worst state reads as a shape before its colour.",
                       "v05: as v04 (No power + No input in #F2B226), but each icon only uses its own state colour: no stray danger red. New: ICO_State_{NoPower,NoInput}_v05.png in reports/art/ui/state_icons/; others stay v01. Copy into Unity: Lead/Coder.",
                       "Script: tools/comfy/make_state_icons_v05.py (own-colour palette). The slow 1 s pulse, the 1.5 s grace delay and the billboard are the Coder's.")):
    d.text((16, 780 + j * 26), s, font=F(15, False), fill=(TXT, GREY, GREY)[j])
p = os.path.join(IMG, "Art - Building state icons %s.png" % VER); card.save(p); print("WROTE", p)
