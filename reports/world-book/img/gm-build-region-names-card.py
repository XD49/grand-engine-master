# GM card: region names (ch11 G8). Flat ring diagram + three option panels.
from PIL import Image, ImageDraw, ImageFont
OUT = "D:/Game Dev/Grand Engine Master/wt-gm/reports/board/img/Mechanist - Region names card v01.png"
F = "C:/Windows/Fonts/"
def font(n, s): return ImageFont.truetype(F + n, s)
H1, H2, B, S, L = font("bahnschrift.ttf", 46), font("arialbd.ttf", 32), font("arial.ttf", 22), font("arialbd.ttf", 22), font("bahnschrift.ttf", 24)
BG, PANEL, INK, DIM, AMBER, OK = (28,28,30), (44,44,48), (232,228,220), (160,156,150), (255,176,74), (120,200,140)
W = 1800
OPTS = [
    ("A  Plain places", "GM pick", ["Home", "the Outskirts", "the Wilds", "the Deep"], [
        ("Lore", "The ground you walk, named the way the Master's people name it. Plain, like court and gate."),
        ("Rule", "Recorded as a plain-register exception to R1: places you see, not things you make."),
        ("Risk", "None. Already used in every chapter, Art's region sheet and Sound's beds."),
    ]),
    ("B  The heat gauge", "", ["the Warm", "the Cooling", "the Cold", "the Deep Cold"], [
        ("Lore", "Named as the Master reads a gauge: how far the god's heat once reached."),
        ("Rule", "Engine words; ties to truth 2, heat is life."),
        ("Risk", "Clashes: the engine \"goes cold\" on screen, \"until cold\" on the dial, and the Warm Crater."),
    ]),
    ("C  The crank's travel", "", ["the Bore", "the Stroke", "the Throw", "the Overrun"], [
        ("Lore", "The Ancients measured the land like a crank's travel out from the god."),
        ("Rule", "Engine words, mythic register (the Ancients' names)."),
        ("Risk", "\"Bore\" clashes with bore temples (style A); hard to read as places."),
    ]),
]
def wrap(d, text, f, maxw):
    lines, cur = [], ""
    for word in text.split():
        t = (cur + " " + word).strip()
        if d.textlength(t, font=f) <= maxw: cur = t
        else: lines.append(cur); cur = word
    lines.append(cur); return lines
DH, PH = 440, 380
img = Image.new("RGB", (W, 150 + DH + 40 + PH + 110), BG)
d = ImageDraw.Draw(img)
d.text((40, 36), "Region names (ch11 G8)  ·  PROPOSED", font=H1, fill=INK)
d.text((40, 96), "Four bands from the engine to the Cold Smoke (Locked edge). Not on screen in M1 (UI); codex and map later.", font=B, fill=DIM)
d.rectangle((40, 150, W - 40, 150 + DH), fill=(36, 36, 40))
# rings: half-disc diagram, engine on the left edge
cx, cy = 90, 150 + DH // 2
cols = [(70,66,72), (92,74,64), (70,84,66), (98,104,90), (128,122,112)]
radii = [1500, 1200, 900, 600, 300]
names = ["the Cold Smoke", "Deep", "Wilds", "Outskirts", "Home"]
lay = Image.new("RGB", (W - 80, DH), (36, 36, 40)); ld = ImageDraw.Draw(lay)
for r, c in zip(radii, cols):
    ld.ellipse((cx - 40 - r, DH // 2 - r, cx - 40 + r, DH // 2 + r), fill=c)
img.paste(lay, (40, 150))
d.rectangle((cx - 18, 150 + 30, cx + 18, 150 + 66), fill=AMBER)
d.text((cx + 26, 150 + 36), "engine", font=S, fill=BG)
mids = [150, 450, 750, 1050, 1380]
d.text((cx + mids[4], cy - 140), "the Cold Smoke", font=L, fill=INK)
for i, (_, _, nm, _) in enumerate(OPTS):
    y = cy - 60 + i * 60
    col = AMBER if i == 0 else INK
    d.text((50, y), "ABC"[i], font=S, fill=col)
    for m, n in zip(mids[:4], nm):
        d.text((cx + m, y), n, font=B, fill=col)
d.text((cx + mids[4], cy - 60), "(Locked, all options)", font=B, fill=DIM)
y0 = 150 + DH + 40
pw = (W - 80 - 2 * 30) // 3
for i, (name, tag, nm, rows) in enumerate(OPTS):
    x = 40 + i * (pw + 30)
    d.rectangle((x, y0, x + pw, y0 + PH), fill=PANEL, outline=AMBER if tag else PANEL, width=4)
    d.text((x + 24, y0 + 20), name, font=H2, fill=AMBER if tag else INK)
    if tag: d.text((x + pw - 24 - d.textlength(tag, font=S), y0 + 30), tag, font=S, fill=OK)
    y = y0 + 80
    for k, v in rows:
        d.text((x + 24, y), k, font=S, fill=DIM)
        for ln in wrap(d, v, B, pw - 120):
            d.text((x + 96, y), ln, font=B, fill=INK); y += 29
        y += 14
d.text((40, y0 + PH + 30), "Why A: B and C each clash with words already on screen or locked. A is plain, already in use, and fits UI's 22 for codex headings.", font=B, fill=INK)
d.text((40, y0 + PH + 64), "Grand Mechanist, 2026-12-03. Flat diagram, not to scale. Director picks.", font=B, fill=DIM)
img.save(OUT); print(OUT, img.size)
