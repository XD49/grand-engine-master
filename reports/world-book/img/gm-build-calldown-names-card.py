# GM card: call-down names (ch11 G2 / S4). Systems' roster with GM draft names; two renames for clashes.
import os
from PIL import Image, ImageDraw, ImageFont
OUT = "D:/Game Dev/Grand Engine Master/wt-gm/reports/board/img/Mechanist - Call-down names card v01.png"
F = "C:/Windows/Fonts/"
def font(n, s): return ImageFont.truetype(F + n, s)
H1, H2, B, S = font("bahnschrift.ttf", 46), font("arialbd.ttf", 28), font("arial.ttf", 21), font("arialbd.ttf", 21)
BG, PANEL, INK, DIM, AMBER, OK, WARN = (28,28,30), (44,44,48), (232,228,220), (160,156,150), (255,176,74), (120,200,140), (220,190,120)
W = 1800
# (no., name, status, lore, game, art)
ROWS = [
    ("1", "Power Stroke", "Locked", "The engine's own blow, thrown from the sky.", "Aim, rev, shift. Charges from ships.", "Already built (M1)."),
    ("2", "Service Crate", "Keep", "The Master's spares, packed the way the Service Book says.", "Driver health, a fast-mend kit, 1 stroke charge.", "Bolted iron crate, dark bronze corner plates."),
    ("3", "Magneto", "Keep", "A magneto makes its own spark, no fuel line. It fires until its spring runs down.", "Sentry: fires 45 s, then runs dry.", "Squat drum, horseshoe magnet, spark-gap muzzle."),
    ("4", "Piston Ring", "Rename", "Rings seal a piston in its bore. This one seals a spot in scrap.", "A ring of scrap walls lands round a spot.", "Split iron ring of wall plates, gap at the joint."),
    ("5", "Full Cycle", "Rename", "One whole cycle: every cylinder fires once, in order.", "4 strokes along a line, 1-3-4-2.", "Four strike marks with the 1-3-4-2 dots."),
    ("6", "Long Stroke", "Keep", "A long-stroke engine hits deeper on every turn.", "Deep strike: stack nests, armour.", "A tall, narrow stroke column."),
    ("7", "The Waking Stroke", "Keep", "The god's full blow, felt only at an Awakening burn.", "Whole front, one per Awakening burn.", "Full-width wave of heat, crown light."),
]
def wrap(d, text, f, maxw):
    lines, cur = [], ""
    for word in text.split():
        t = (cur + " " + word).strip()
        if d.textlength(t, font=f) <= maxw: cur = t
        else: lines.append(cur); cur = word
    lines.append(cur); return lines
COLS = [(40, 60), (100, 300), (400, 120), (520, 470), (990, 400), (1390, 370)]
RH, PH = 96, 300
img = Image.new("RGB", (W, 150 + 50 + RH * len(ROWS) + 40 + PH + 110), BG)
d = ImageDraw.Draw(img)
d.text((40, 36), "Call-down names (ch11 G2)  ·  PROPOSED", font=H1, fill=INK)
d.text((40, 96), "Systems' roster (sys-calldowns). The names were GM drafts; this card checks them. Every call-down is revved.", font=B, fill=DIM)
y = 160
for (x, w), h in zip(COLS, ["#", "Name", "", "Lore", "Game", "Art"]):
    d.text((x + 10, y), h, font=S, fill=DIM)
y += 40
for i, (n, name, st, lore, game, art) in enumerate(ROWS):
    hot = st == "Rename"
    d.rectangle((40, y, W - 40, y + RH - 8), fill=PANEL, outline=AMBER if hot else PANEL, width=3)
    d.text((COLS[0][0] + 14, y + 12), n, font=H2, fill=DIM)
    d.text((COLS[1][0] + 10, y + 12), name, font=H2, fill=AMBER if hot else INK)
    d.text((COLS[2][0] + 10, y + 18), st, font=S, fill={"Locked": DIM, "Keep": OK, "Rename": WARN}[st])
    for (x, w), v in zip(COLS[3:], (lore, game, art)):
        yy = y + 12
        for ln in wrap(d, v, B, w - 20)[:3]:
            d.text((x + 10, yy), ln, font=B, fill=INK); yy += 26
    y += RH
y += 30
pw = (W - 80 - 30) // 2
PANELS = [
    ("4  was \"Gasket Ring\"", [
        ("Why", "The Gasket is the locked wall round the engine. A call-down with its name reads as the wall itself."),
        ("Pick", "Piston Ring (11): it seals, it is a ring, it is a part every engine has."),
        ("Other", "Collar (6): a clamp ring on a shaft. Plainer, less known."),
    ]),
    ("5  was \"Firing Order\"", [
        ("Why", "The firing order 1-3-4-2 is already the play order and the Lectern's Verse. Two meanings on one screen."),
        ("Pick", "Full Cycle (10): the strike still lands 1-3-4-2, the name says it is all four."),
        ("Other", "Keep Firing Order: clear, but clashes as above."),
    ]),
]
for i, (title, rows) in enumerate(PANELS):
    x = 40 + i * (pw + 30)
    d.rectangle((x, y, x + pw, y + PH), fill=PANEL, outline=AMBER, width=3)
    d.text((x + 24, y + 18), title, font=H2, fill=AMBER)
    yy = y + 70
    for k, v in rows:
        d.text((x + 24, yy), k, font=S, fill=OK if k == "Pick" else DIM)
        for ln in wrap(d, v, B, pw - 140):
            d.text((x + 110, yy), ln, font=B, fill=INK); yy += 28
        yy += 12
y += PH
d.text((40, y + 30), "Lengths fit UI's limits (tech 24, codex 22). No gun or casino words. Service Crate and the Service Book are one family, not a clash.", font=B, fill=INK)
d.text((40, y + 64), "Grand Mechanist, 2026-12-03. Unlock times on Systems' roster are older pacing; Systems owns them. Director picks.", font=B, fill=DIM)
assert not os.path.exists(OUT), OUT
img.save(OUT); print(OUT, img.size)
