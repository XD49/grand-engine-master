# GM card v03 DRAFT: names batch 3, the Factorio check (director sent v02 back 12-03:
# "should we change the name that is the same as factorio"). Exact matches get an engine name; near matches listed.
import os
from PIL import Image, ImageDraw, ImageFont
OUT = "D:/Game Dev/Grand Engine Master/wt-gm/reports/board/img/Mechanist - Names batch 3 card v03.png"
F = "C:/Windows/Fonts/"
def font(n, s): return ImageFont.truetype(F + n, s)
H1, H2, B, S = font("bahnschrift.ttf", 46), font("arialbd.ttf", 26), font("arial.ttf", 20), font("arialbd.ttf", 20)
BG, PANEL, INK, DIM, AMBER, OK, WARN = (28,28,30), (44,44,48), (232,228,220), (160,156,150), (255,176,74), (120,200,140), (220,190,120)
W = 1900
# (now, kind, GM pick, other option, lore, game, art)
ROWS = [
    ("Inserter", "building", "Rocker", "Lifter",
     "A rocker arm tips on its pin to open a valve. The Master's rockers tip a part from belt to machine.",
     "Same building. Tech \"Better inserters\" becomes \"Better rockers\".",
     "A short iron beam on a pivot post, a hook at one end."),
    ("Splitter", "building", "Manifold", "Tee",
     "A manifold splits one flow into every cylinder. This one splits a belt in two.",
     "Same building. Risk: Steam lines (tier 3) may want the word later.",
     "A ribbed iron box: one way in, two ways out."),
    ("Lab", "building", "Test bench", "keep Lab",
     "They learn the god's parts by running copies on a bench and reading the needle.",
     "Same as v02: Test benches, Bench speed I.",
     "A long iron bench, a small test engine clamped on it."),
    ("Automation", "tech", "Machine shop", "Fitting shop",
     "The first shop where machines make the parts, not hands.",
     "Same tech, same unlocks.",
     "Tech icon: a machine on a shop floor."),
    ("Logistics", "tech", "Belt drives", "Running gear",
     "An engine passes its turn along by belts. They learn to pass goods the same way.",
     "Same tech, same unlocks. No clash with tier 4 shafts.",
     "Tech icon: two pulleys and a belt."),
    ("Electronics", "tech", "Coil winding", "keep Electronics",
     "Learning to wind coils by the hundred.",
     "Same as v02: unlocks the Coil (was Circuit).",
     "Tech icon: a coil on a spool."),
    ("Optics", "tech", "Lens grinding", "Glasswork",
     "Lenses are ground by hand, one at a time.",
     "Same tech: unlocks the Lens. \"Sight glass\" is out: it clashes with the Thirst Glass.",
     "Tech icon: a lens on a grinding wheel."),
]
NEAR = [
    ("Belt", "Transport belt", "keep", "Drive belt"),
    ("Assembler", "Assembling machine", "keep", "Fitter"),
    ("Chest", "Iron chest", "keep", "Crate"),
    ("Drill, Big drill", "Mining drill, Big mining drill", "keep", "Auger (Bore clashes)"),
    ("Gear", "Iron gear wheel", "keep", "Cog"),
    ("Circuit", "Electronic circuit", "Coil (v02)", "keep"),
    ("Wall, Iron, Copper, Coal", "Stone wall, ores", "keep", "plain things"),
]
def wrap(d, text, f, maxw):
    lines, cur = [], ""
    for word in text.split():
        t = (cur + " " + word).strip()
        if d.textlength(t, font=f) <= maxw: cur = t
        else: lines.append(cur); cur = word
    lines.append(cur); return lines
COLS = [(40, 180), (220, 210), (430, 200), (630, 420), (1050, 430), (1480, 380)]
RH, NH = 92, 40
img = Image.new("RGB", (W, 150 + 44 + RH * len(ROWS) + 60 + 44 + NH * len(NEAR) + 70), BG)
d = ImageDraw.Draw(img)
d.text((40, 36), "Names batch 3 v03: the Factorio check  ·  DRAFT, PROPOSED", font=H1, fill=INK)
d.text((40, 96), "Director 12-03: \"should we change the name that is the same as factorio\". Top: names Factorio uses word for word (\"Now\"), each with an engine name. Bottom: near matches.", font=B, fill=DIM)
y = 160
for (x, w), h in zip(COLS, ["Now", "GM pick", "Other option", "Lore", "Game", "Art"]):
    d.text((x + 10, y), h, font=S, fill=DIM)
y += 34
for now, kind, pick, other, lore, game, art in ROWS:
    d.rectangle((40, y, W - 40, y + RH - 8), fill=PANEL, outline=AMBER, width=2)
    d.text((COLS[0][0] + 12, y + 10), now, font=H2, fill=INK)
    d.text((COLS[0][0] + 12, y + 44), kind, font=B, fill=DIM)
    d.text((COLS[1][0] + 10, y + 10), pick, font=H2, fill=AMBER)
    d.text((COLS[1][0] + 10, y + 44), f"length {len(pick)}", font=B, fill=OK)
    d.text((COLS[2][0] + 10, y + 14), other, font=B, fill=INK)
    for (x, w), v in zip(COLS[3:], (lore, game, art)):
        yy = y + 10
        for ln in wrap(d, v, B, w - 20)[:3]:
            d.text((x + 10, yy), ln, font=B, fill=INK); yy += 24
    y += RH
y += 30
d.text((40, y), "Near matches: Factorio uses a longer name; the short word is common to every factory game.", font=S, fill=DIM)
y += 44
NC = [(40, 330), (370, 520), (890, 220), (1110, 400)]
for (x, w), h in zip(NC, ["Ours", "Factorio", "GM pick", "Other option"]):
    d.text((x + 10, y - 6), h, font=S, fill=DIM)
y += 26
for row in NEAR:
    for (x, w), v in zip(NC, row):
        d.text((x + 10, y), v, font=B, fill=AMBER if v.startswith("Coil") else INK)
    y += NH - 8
y += 20
d.text((40, y), "Why keep the near matches: plain words read at a glance (hm-style A). Every name fits UI's limits (building 11, tech 24). No casino words.", font=B, fill=INK)
d.text((40, y + 34), "Grand Mechanist, 2026-12-03. Factorio names from GM's knowledge, not checked against its wiki. Deeper tray and Charge sockets I/II stand as in v02. Director picks.", font=B, fill=DIM)
assert not os.path.exists(OUT), OUT
img.save(OUT); print(OUT, img.size)
