# GM card: the west face (side 2), lore and resource. Flat diagram + three option panels.
from PIL import Image, ImageDraw, ImageFont
OUT = "D:/Game Dev/Grand Engine Master/wt-gm/reports/board/img/Mechanist - West face card v01.png"
F = "C:/Windows/Fonts/"
def font(n, s): return ImageFont.truetype(F + n, s)
H1, H2, B, S, BIG = font("bahnschrift.ttf", 46), font("arialbd.ttf", 32), font("arial.ttf", 22), font("arialbd.ttf", 22), font("bahnschrift.ttf", 40)
BG, PANEL, INK, DIM, AMBER, OK, STONE, FROST, BRONZE = (28,28,30), (44,44,48), (232,228,220), (160,156,150), (255,176,74), (120,200,140), (120,114,104), (70,78,90), (110,82,54)
W = 1800
OPTS = [
    ("A  The Drive End", "GM pick", [
        ("Lore", "The crank comes out on the west. The Ancients took power off it here to drive their works; the west face's shaft sockets are the deepest and still whole."),
        ("Gives", "No new resource. Old bronze bearing blocks buried along the old shaft lines: salvage that pays for tier 4 bearings."),
        ("Art", "A stone shaft trench running west from the face, dark bronze bearing blocks every few metres, half under frost."),
        ("Fit", "Why tier 4 is Line Shafts. Matches Systems: no new resource."),
    ]),
    ("B  The Coolant Side", "", [
        ("Lore", "The god's coolant came back through the west. Out past the wall the last coolant springs still move."),
        ("Gives", "Coolant, a new resource (springs past the Gasket) for later machines."),
        ("Art", "Pale-green pools in white ice, steam at the edge, salt crust."),
        ("Fit", "Sets up tier 5. Clashes with Systems' 'no new resource' in tier 4."),
    ]),
    ("C  The Exhaust Side", "", [
        ("Lore", "The Burnout blew out to the west. The ground there is scorched bare, and the ore lies open."),
        ("Gives", "No new resource. Richer copper in ring 2; the Cold Smoke is thickest, so west raids hit harder."),
        ("Art", "Soot-black ground, burn rays from the face, fused slag."),
        ("Fit", "A harder last side. Overlaps the north foot's impact marks (ch3)."),
    ]),
]
def wrap(d, text, f, maxw):
    lines, cur = [], ""
    for word in text.split():
        t = (cur + " " + word).strip()
        if d.textlength(t, font=f) <= maxw: cur = t
        else: lines.append(cur); cur = word
    lines.append(cur); return lines
DH, PH = 420, 520
img = Image.new("RGB", (W, 150 + DH + 40 + PH + 110), BG)
d = ImageDraw.Draw(img)
d.text((40, 36), "The west face: side 2, the last to wake  ·  PROPOSED", font=H1, fill=INK)
d.text((40, 96), "Fills the GAP: the west has no lore or resource of its own. Tier 4 row: \"Shafts and the west\" (Systems' card).", font=B, fill=DIM)
# diagram: top view, engine square, four faces with side numbers, play order
cx, cy, r = 360, 150 + DH // 2, 120
d.rectangle((40, 150, W - 40, 150 + DH), fill=(36, 36, 40))
d.rectangle((cx - r, cy - r, cx + r, cy + r), fill=STONE)
d.rectangle((cx - 40, cy - 40, cx + 40, cy + 40), fill=(90, 86, 80))
faces = {"S": (cx, cy + r + 50, "1"), "E": (cx + r + 50, cy, "3"), "N": (cx, cy - r - 50, "4"), "W": (cx - r - 50, cy, "2")}
for k, (x, y, n) in faces.items():
    col = AMBER if k == "W" else INK
    d.ellipse((x - 30, y - 30, x + 30, y + 30), outline=col, width=4)
    d.text((x - d.textlength(n, font=BIG) / 2, y - 24), n, font=BIG, fill=col)
# west shaft trench (option A idea)
d.rectangle((60, cy - 8, cx - r - 90, cy + 8), fill=BRONZE)
for x in range(70, cx - r - 90, 30): d.rectangle((x, cy - 14, x + 10, cy + 14), fill=(90, 66, 48))
tx = 680
lines = [
    ("Play order", "south 1, east 3, north 4, then west 2."),
    ("Firing order", "1-3-4-2. Waking the west lights the last dot."),
    ("Shared lore", "The west closes the cycle: for the first time since the Burnout"),
    ("", "all four cylinders fire in order. Any option below keeps this."),
    ("Tier 4", "opens on the west breach (~175 min). All four sides open."),
]
y = 190
for k, v in lines:
    if k: d.text((tx, y), k, font=S, fill=AMBER)
    d.text((tx + 170, y), v, font=B, fill=INK); y += 52
d.text((60, cy + 24), "west shaft line (A)", font=B, fill=DIM)
y0 = 150 + DH + 40
pw = (W - 80 - 2 * 30) // 3
for i, (name, tag, rows) in enumerate(OPTS):
    x = 40 + i * (pw + 30)
    d.rectangle((x, y0, x + pw, y0 + PH), fill=PANEL, outline=AMBER if tag else PANEL, width=4)
    d.text((x + 24, y0 + 20), name, font=H2, fill=AMBER if tag else INK)
    if tag: d.text((x + pw - 24 - d.textlength(tag, font=S), y0 + 70), tag, font=S, fill=OK)
    y = y0 + 100
    for k, v in rows:
        d.text((x + 24, y), k, font=S, fill=DIM)
        for ln in wrap(d, v, B, pw - 130):
            d.text((x + 106, y), ln, font=B, fill=INK); y += 29
        y += 12
d.text((40, y0 + PH + 30), "Why A: it explains why tier 4 is Line Shafts, adds no resource, and makes the west a find, not a new fight. Codex headings fit UI's 22.", font=B, fill=INK)
d.text((40, y0 + PH + 64), "Grand Mechanist, 2026-12-03. Flat diagram (top view, not to scale). Director picks.", font=B, fill=DIM)
img.save(OUT); print(OUT, img.size)
