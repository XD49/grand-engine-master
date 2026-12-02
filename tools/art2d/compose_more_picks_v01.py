"""'More like this' picks: Art's strongest new views from jobs 1-3 on one sheet (4 x 3). 2D only (Pillow), no GPU.

Run: python tools/art2d/compose_more_picks_v01.py
Inputs: reports/art/codex/more/codex_more_NN_{a,b}_v01.png (Codex base + Art pass).
Output: reports/board/img/Art - More like this picks v01.png (exits if it exists: keep every version).
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
MORE = os.path.join(ROOT, "reports", "art", "codex", "more")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - More like this picks v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)
PICKS = [
    ("05_b", "05b: the Master at a crater edge, fog"),
    ("06_b", "06b: the broken sluice gate"),
    ("09_a", "09a: under the frozen crane"),
    ("10_a", "10a: the Casting Wheel pouring"),
    ("01_a", "01a: the Sleeper's breath, close"),
    ("04_b", "04b: three bore temples in a row"),
    ("14_a", "14a: inside the lantern makers' tent"),
    ("15_a", "15a: the Slagback charging"),
    ("17_a", "17a: the Master hot / normal / cold"),
    ("33_a", "33a: first ignition, hand on the lever"),
    ("34_b", "34b: the Master on the wall, lanterns in the fog"),
    ("13_b", "13b: the Seizer waking, firebox between the arms"),
]
TW, TH, PAD, LAB, TOP, COLS = 576, 384, 16, 30, 70, 4
rows = (len(PICKS) + COLS - 1) // COLS
W = PAD + COLS * (TW + PAD)
H = TOP + rows * (TH + LAB + PAD) + 40
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((PAD, 16), "More like this: Art's 12 strongest new views (jobs 1-3, 30 made)", font=F(30, True), fill=AMBER)
for i, (key, lab) in enumerate(PICKS):
    x = PAD + (i % COLS) * (TW + PAD)
    y = TOP + (i // COLS) * (TH + LAB + PAD)
    d.text((x, y), lab, font=F(20), fill=TXT)
    img.paste(Image.open(os.path.join(MORE, "codex_more_%s_v01.png" % key)).convert("RGB").resize((TW, TH), Image.NEAREST), (x, y + LAB))
d.text((PAD, H - 32), "Codex base + Art pass. Ideas only, PROPOSED. All 30 on the three contact sheets in reports/art/codex/more/.", font=F(18), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size)
