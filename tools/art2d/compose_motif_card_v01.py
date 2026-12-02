"""Master's-mark motif card sheet: concepts 17 and 08 painted over with GM's top 3 motifs as extra marks beside the stripe. 2D only (Pillow).

Input: reports/art/codex/motifs/codex_motif_*_v0N.png (Codex base + scene Art pass, shrink 2, no mode filter).
Output: reports/board/img/Art - Master's mark motifs v01.png (exits if it exists).
Director 12-03: the black-and-yellow stripe STAYS; the motifs are extra marks alongside it, not replacements.
Layout: row 1 concept 17 (the Master): temper band on the arm, redline badge, bore row on the belt plate (v01).
        row 2 concept 08 (the Gasket wall): temper band plates, redline plates, bore row in the footing (v02; v01 replaced the stripe, kept).
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
IND = os.path.join(ROOT, "reports", "art", "codex", "motifs")
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - Master's mark motifs v01.png")
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)
ROWS = [
    ("The Master (concept 17: hot, normal, cold). The striped chest band stays", [
        ("17_temper_band_v01", "Temper band", "A small strip on the shoulder plate: straw, bronze, dull purple, dark blue."),
        ("17_redline_arc_v01", "Redline arc", "A shoulder badge (arm side): too small to read at this size."),
        ("17_bore_row_v01", "Bore row", "Four circles stamped into the belt plate."),
    ]),
    ("The Gasket wall (concept 08). The striped wall band stays", [
        ("08_temper_band_v02", "Temper band", "Plates on the gate posts; the Master wears it too."),
        ("08_redline_arc_v02", "Redline arc", "Warning plates by the gate and along the wall."),
        ("08_bore_row_v02", "Bore row", "Carved in the old footing stones: the Ancients' mark."),
    ]),
]
TW, TH, COLS, PAD = 760, 507, 3, 40
W = PAD * 2 + COLS * TW + (COLS - 1) * 20
H = 130 + len(ROWS) * (60 + TH + 80) + 60
img = Image.new("RGB", (W, H), BG); d = ImageDraw.Draw(img)
d.text((PAD, 22), "Master's mark: GM's top 3 motifs, painted over concepts 17 and 08 (Codex base + Art pass)", font=F(34, True), fill=AMBER)
d.text((PAD, 72), "Ideas only, PROPOSED. The stripe stays; each motif is an extra mark next to it. Each picture changes only the markings; everything else is the concept as it was.", font=F(19), fill=SUB)
y = 130
for title, items in ROWS:
    d.text((PAD, y), title, font=F(24, True), fill=TXT); y += 44
    for i, (key, name, line) in enumerate(items):
        x = PAD + i * (TW + 20)
        p = os.path.join(IND, "codex_motif_%s.png" % key)
        if os.path.exists(p):
            im = Image.open(p).convert("RGB"); im.thumbnail((TW, TH), Image.LANCZOS)
            img.paste(im, (x, y))
        else:
            d.rectangle([x, y, x + TW, y + TH], outline=(90, 90, 90)); d.text((x + 20, y + 20), "missing: " + key, font=F(18), fill=SUB)
        d.text((x, y + TH + 10), name, font=F(22, True), fill=AMBER)
        d.text((x, y + TH + 42), line, font=F(17), fill=TXT)
    y += TH + 96
d.text((PAD, H - 44), "Script: tools/art2d/compose_motif_card_v01.py. Prompts in reports/Art - source log.md (Prompt N08T ... N17B).", font=F(15), fill=SUB)
img.save(OUT); print("wrote", OUT, img.size)
