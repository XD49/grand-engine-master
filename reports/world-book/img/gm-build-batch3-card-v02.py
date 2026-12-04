# GM card v02 (Systems' answers 12-03): names batch 3, tiers 0-2 (ch11 G2 / U6). Three rename panels + kept list + flags.
import os
from PIL import Image, ImageDraw, ImageFont
OUT = "D:/Game Dev/Grand Engine Master/wt-gm/reports/board/img/Mechanist - Names batch 3 card v02.png"
F = "C:/Windows/Fonts/"
def font(n, s): return ImageFont.truetype(F + n, s)
H1, H2, B, S = font("bahnschrift.ttf", 46), font("arialbd.ttf", 30), font("arial.ttf", 21), font("arialbd.ttf", 21)
BG, PANEL, INK, DIM, AMBER, OK, WARN = (28,28,30), (44,44,48), (232,228,220), (160,156,150), (255,176,74), (120,200,140), (220,190,120)
W = 1800
OPTS = [
    ("Lab  →  Test bench", [
        ("Lore", "The Master's people learn the god's parts by running copies on a bench and reading the needle."),
        ("Game", "Same building: eats goods, makes keys. Techs: Test benches, Bench speed I."),
        ("Art", "Long iron bench, a small test engine clamped on, a rev needle."),
        ("Screen", "\"Test bench\" (10)  ·  other option: keep Lab"),
    ]),
    ("Circuit  →  Coil", [
        ("Lore", "The spark comes from wound copper. They wind coils; they do not etch circuits."),
        ("Game", "Same item, same recipe. Pairs with the Magneto and the spark."),
        ("Art", "A copper coil on an iron spool."),
        ("Screen", "\"Coil\" (4)  ·  other option: keep Circuit"),
    ]),
    ("Electronics  →  Coil winding", [
        ("Lore", "Learning to wind coils by the hundred."),
        ("Game", "Same tech: unlocks coils."),
        ("Art", "Tech icon: a coil on a spool."),
        ("Screen", "\"Coil winding\" (12)  ·  other option: keep Electronics"),
    ]),
]
KEPT = [
    ("Buildings", "Belt, Inserter, Drill, Chest, Wall, Assembler, Splitter, Big drill, Forge, the Grand Engine"),
    ("Items", "Iron, Copper, Coal, Iron bar, Copper bar, Gear, Lens, Aurite, Cut aurite (the one invented ore word)"),
    ("Techs", "Better belts / inserters / drills, Engine capacity I-III, Automation, Logistics, Refining I-III, Fast smelting I, Fast belts, Deep drilling, Engine tolerance I-III, Fast hands, Optics, Charge forge, Hot casting"),
]
FLAGS = [
    "Batch queue I  →  Deeper tray (11): the tray holds a 3rd batch in line, not 2. No numeral (no II). Other: Tray queue.",
    "Charge sockets II / III  →  Charge sockets I / II on screen: the 2 sockets you start with are unnamed. Other: keep II / III.",
    "GAP Rack (stoking rack): its text says \"cards in your hand\", but ore cards are gone. Job first, then a name. Never \"cards\".",
    "Combo arm (off): \"arm\" is lore only; renamed if it ever returns.",
]
def wrap(d, text, f, maxw):
    lines, cur = [], ""
    for word in text.split():
        t = (cur + " " + word).strip()
        if d.textlength(t, font=f) <= maxw: cur = t
        else: lines.append(cur); cur = word
    lines.append(cur); return lines
PH, KH, FH = 420, 260, 200
img = Image.new("RGB", (W, 150 + PH + 30 + KH + 30 + FH + 100), BG)
d = ImageDraw.Draw(img)
d.text((40, 36), "Names batch 3: tiers 0-2  ·  PROPOSED", font=H1, fill=INK)
d.text((40, 96), "Systems' live list (12-03): 9 buildings, 10 items, 26 techs + Hot casting. Most stay. Five renames, GM picks shown.", font=B, fill=DIM)
y0 = 150
pw = (W - 80 - 2 * 30) // 3
for i, (name, rows) in enumerate(OPTS):
    x = 40 + i * (pw + 30)
    d.rectangle((x, y0, x + pw, y0 + PH), fill=PANEL, outline=AMBER, width=3)
    d.text((x + 24, y0 + 20), name, font=H2, fill=AMBER)
    y = y0 + 80
    for k, v in rows:
        d.text((x + 24, y), k, font=S, fill=DIM)
        for ln in wrap(d, v, B, pw - 130):
            d.text((x + 110, y), ln, font=B, fill=INK); y += 28
        y += 12
y0 += PH + 30
d.rectangle((40, y0, W - 40, y0 + KH), fill=PANEL)
d.text((64, y0 + 18), "Checked and kept", font=H2, fill=OK)
y = y0 + 70
for k, v in KEPT:
    d.text((64, y), k, font=S, fill=DIM)
    for ln in wrap(d, v, B, W - 80 - 240):
        d.text((220, y), ln, font=B, fill=INK); y += 28
    y += 12
y0 += KH + 30
d.rectangle((40, y0, W - 40, y0 + FH), fill=PANEL)
d.text((64, y0 + 18), "Systems' answers (12-03): two more renames, one GAP", font=H2, fill=WARN)
y = y0 + 70
for f_ in FLAGS:
    d.text((64, y), "·  " + f_, font=B, fill=INK); y += 30
d.text((40, y0 + FH + 26), "Why: R7 bars modern electronics words unless the tree needs them; \"Lab\" has no engine in it. UI checked: all fit (Test bench 45 of 54 px).", font=B, fill=INK)
d.text((40, y0 + FH + 58), "Grand Mechanist, 2026-12-03. Screen text only; code names stay. Director picks.", font=B, fill=DIM)
assert not os.path.exists(OUT), OUT
img.save(OUT); print(OUT, img.size)
