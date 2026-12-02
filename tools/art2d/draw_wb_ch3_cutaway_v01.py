"""World Book ch3 picture: one face of the Grand Engine as a cutaway, with numbered callouts. 2D only (Pillow), no GPU.

Base: reports/art/codex/pages/codex_page_ch3_cutaway_v01.png (Codex base + Art pass; Codex repainted the grey box v07 face render).
Numbers sit on the picture; the key runs along the bottom in plain in-game words (tray, shelf, bars, lever), lore name second.
Output: reports/board/img/Art - WB ch3 cutaway v01.png (exits if it exists: keep every version).
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - WB ch3 cutaway v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
BASE = os.path.join(ROOT, "reports", "art", "codex", "pages", "codex_page_ch3_cutaway_v01.png")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG, INK = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36), (10, 10, 14)

# (number, x, y on the 1536 x 1024 base, key text)
CALLS = [
    (1, 450, 200, "Flywheel (16 ticks round the rim)"),
    (2, 580, 350, "Casting Wheel"),
    (3, 735, 395, "Pulpit deck + Lectern (the lever)"),
    (4, 540, 560, "Stairs cut into the face"),
    (5, 690, 640, "Bar shelf"),
    (6, 772, 525, "The 3 bar openings (in the wall above the shelf)"),
    (7, 905, 215, "Cylinders inside (4 per face, cut away)"),
    (8, 324, 800, "Tray (left)"),
    (9, 1204, 300, "Tray (right)"),
]

base = Image.open(BASE).convert("RGB")
W, H = base.size
KEY_H = 190
img = Image.new("RGB", (W, H + 70 + KEY_H), BG)
d = ImageDraw.Draw(img)
d.text((24, 16), "Ch3: one face of the Grand Engine, cut away", font=F(30, True), fill=AMBER)
img.paste(base, (0, 70))
R = 22
for n, x, y, _ in CALLS:
    cx, cy = x, y + 70
    d.ellipse((cx - R - 3, cy - R - 3, cx + R + 3, cy + R + 3), fill=INK)
    d.ellipse((cx - R, cy - R, cx + R, cy + R), fill=AMBER)
    t = str(n)
    w = d.textlength(t, font=F(26, True))
    d.text((cx - w / 2, cy - 15), t, font=F(26, True), fill=INK)
ky = H + 70 + 16
cols = 3
cw = (W - 48) // cols
for i, (n, _, _, txt) in enumerate(CALLS):
    x = 24 + (i % cols) * cw
    y = ky + (i // cols) * 42
    d.ellipse((x, y, x + 30, y + 30), fill=AMBER)
    t = str(n)
    w = d.textlength(t, font=F(20, True))
    d.text((x + 15 - w / 2, y + 4), t, font=F(20, True), fill=INK)
    d.text((x + 42, y + 3), txt, font=F(22), fill=TXT)
d.text((24, H + 70 + KEY_H - 36), "Codex base + Art pass (repaint of the grey box v07 face). Idea only: the build follows the grey box, not this picture.",
       font=F(18), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size)
