# GM names card: the nest's name (ch11 G1). Picture = Art's ch5 v02 nest row + three name panels.
from PIL import Image, ImageDraw, ImageFont
ROOT = "D:/Game Dev/Grand Engine Master"
SRC = ROOT + "/wt-art/reports/board/img/Art - Ch5 creatures v02.png"
OUT = ROOT + "/wt-gm/reports/board/img/Mechanist - Nest name card v01.png"
F = "C:/Windows/Fonts/"
def font(n, s): return ImageFont.truetype(F + n, s)
H1, H2, B, S = font("bahnschrift.ttf", 46), font("arialbd.ttf", 34), font("arial.ttf", 22), font("arialbd.ttf", 22)
BG, PANEL, INK, DIM, AMBER, OK = (28, 28, 30), (44, 44, 48), (232, 228, 220), (160, 156, 150), (255, 176, 74), (120, 200, 140)
W = 1800
src = Image.open(SRC).convert("RGB")
w, h = src.size
top = src.crop((0, int(0.725 * h), w, int(0.97 * h)))
top = top.resize((W - 80, int(top.height * (W - 80) / top.width)))
OPTS = [
    ("A  Sump", "GM pick", [
        ("Lore", "A sump is where an engine's drained oil pools. The Siphons drain your fuel, and it all runs down to the sump: their camp round a fire kept for generations."),
        ("Game", "The nest: the fight you choose from tier 1. Clear the sump; the warm ground stays (the Warm Crater)."),
        ("Art", "A sunken scrap bowl, black and oil-wet, lanterns round a low fire. Crooked scrap line, never a ring."),
        ("Screen", "\"Sump\" (4) · codex \"The Sump\" (8) · \"Sump cleared\""),
    ]),
    ("B  Ash pit", "", [
        ("Lore", "The pit under a boiler's grate where the ash falls. Generations of stolen fire left ash so deep the ground still holds the heat."),
        ("Game", "Same nest. The name points at the Warm Crater twist."),
        ("Art", "Low heaps of ash and clinker, embers under the grey, a crooked scrap line."),
        ("Screen", "\"Ash pit\" (7) · codex \"The Ash Pit\" (11)"),
    ]),
    ("C  Crankcase", "", [
        ("Lore", "The case that holds an engine's crank. The Siphons squat inside a broken one: a dead Ancient housing."),
        ("Game", "Same nest. Risk: ties the nest to the Ancients, which D4 has not answered."),
        ("Art", "A cracked stone and dark bronze shell with scrap tents inside."),
        ("Screen", "\"Crankcase\" (9) · codex \"The Crankcase\" (13)"),
    ]),
]
def wrap(d, text, f, maxw):
    lines, cur = [], ""
    for word in text.split():
        t = (cur + " " + word).strip()
        if d.textlength(t, font=f) <= maxw: cur = t
        else: lines.append(cur); cur = word
    lines.append(cur); return lines
PH = 520
img = Image.new("RGB", (W, 150 + top.height + 40 + PH + 110), BG)
d = ImageDraw.Draw(img)
d.text((40, 36), "The nest's name (ch11 G1)  ·  PROPOSED", font=H1, fill=INK)
d.text((40, 96), "One engine word. Not \"burrow\", not \"firebox\" (the Seizer's door). Building names 11 characters max, codex headings 22.", font=B, fill=DIM)
img.paste(top, (40, 150))
y0 = 150 + top.height + 40
pw = (W - 80 - 2 * 30) // 3
for i, (name, tag, rows) in enumerate(OPTS):
    x = 40 + i * (pw + 30)
    d.rectangle((x, y0, x + pw, y0 + PH), fill=PANEL, outline=AMBER if tag else PANEL, width=4)
    d.text((x + 24, y0 + 20), name, font=H2, fill=AMBER if tag else INK)
    if tag: d.text((x + pw - 24 - d.textlength(tag, font=S), y0 + 30), tag, font=S, fill=OK)
    y = y0 + 80
    for k, v in rows:
        d.text((x + 24, y), k, font=S, fill=DIM)
        for ln in wrap(d, v, B, pw - 140):
            d.text((x + 116, y), ln, font=B, fill=INK); y += 29
        y += 12
d.text((40, y0 + PH + 30), "Why A: the family rule. A siphon drains; what it drains runs down to the sump. Plain engine word, short on every screen, no clash.", font=B, fill=INK)
d.text((40, y0 + PH + 64), "Grand Mechanist, 2026-12-03. Picture: Art's ch5 sheet v02. Director picks. Locked fight and Warm Crater twist unchanged (sys-nest).", font=B, fill=DIM)
img.save(OUT); print(OUT, img.size)
