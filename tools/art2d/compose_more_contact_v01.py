"""'More like this' contact sheet: per concept one row, the original concept | new view a | new view b. 2D only (Pillow), no GPU.

Run: python tools/art2d/compose_more_contact_v01.py <tag> <num> [<num> ...]     e.g. job1 5 6 7 9 10
Inputs: reports/art/codex/concepts/codex_concept_NN_*_v01.png (the original, Art-passed) and
        reports/art/codex/more/codex_more_NN_{a,b}_v01.png (Codex base + Art pass).
Output: reports/art/codex/more/codex_more_contact_<tag>_v01.png (exits if it exists: keep every version).
"""
import glob
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
CON = os.path.join(ROOT, "reports", "art", "codex", "concepts")
MORE = os.path.join(ROOT, "reports", "art", "codex", "more")
tag, nums = sys.argv[1], [int(n) for n in sys.argv[2:]]
OUT = os.path.join(MORE, "codex_more_contact_%s_v01.png" % tag)
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
AMBER, TXT, SUB, BG = (242, 166, 70), (236, 236, 236), (160, 160, 160), (34, 34, 36)
TW, TH, PAD, LAB, TOP = 576, 384, 16, 30, 70

rows = []
for n in nums:
    orig = glob.glob(os.path.join(CON, "codex_concept_%02d_*_v01.png" % n))[0]
    slug = os.path.basename(orig)[len("codex_concept_00_"):-len("_v01.png")].replace("_", " ")
    rows.append((n, slug, [orig] + [os.path.join(MORE, "codex_more_%02d_%s_v01.png" % (n, k)) for k in "ab"]))
W = PAD + 3 * (TW + PAD)
H = TOP + len(rows) * (TH + LAB + PAD) + 40
img = Image.new("RGB", (W, H), BG)
d = ImageDraw.Draw(img)
d.text((PAD, 16), "More like this, %s: the original concept, then two new views" % tag, font=F(30, True), fill=AMBER)
for r, (n, slug, files) in enumerate(rows):
    y = TOP + r * (TH + LAB + PAD)
    for c, (f, lab) in enumerate(zip(files, ["%02d %s (original)" % (n, slug), "%02d a" % n, "%02d b" % n])):
        x = PAD + c * (TW + PAD)
        d.text((x, y), lab, font=F(20, c == 0), fill=TXT if c == 0 else AMBER)
        img.paste(Image.open(f).convert("RGB").resize((TW, TH), Image.NEAREST), (x, y + LAB))
d.text((PAD, H - 32), "Codex base + Art pass. Ideas only, PROPOSED.", font=F(18), fill=SUB)
img.save(OUT)
print("wrote", OUT, img.size)
