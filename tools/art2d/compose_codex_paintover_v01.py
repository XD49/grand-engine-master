"""Codex paint-over test v01: input render | Codex paint-over, side by side. 2D only.

Run: python tools/art2d/compose_codex_paintover_v01.py <a|b>
  a = Glowplug v06 hero render (Glowplug final look v03), b = Knocker v04 hero render (Knocker final look v03)
Inputs from _codex/ (in_<k>.png, codex_paintover_<k>_v01.png); output to reports/board/img/ (exits if it exists).
"""
import os
import sys

from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
K = sys.argv[1]
WHO = {"a": "Glowplug", "b": "Knocker"}[K]
SRC = {"a": "Eevee render: Glowplug v06 hero (final look v03)", "b": "Eevee render: Knocker v04 hero (final look v03)"}[K]
OUT = os.path.join(ROOT, "reports", "board", "img", "Art - %s codex paint-over test v01.png" % WHO)
if os.path.exists(OUT):
    sys.exit("exists: " + OUT)
inp = Image.open(os.path.join(ROOT, "_codex", "in_%s.png" % K)).convert("RGB")
paint = Image.open(os.path.join(ROOT, "_codex", "codex_paintover_%s_v01.png" % K)).convert("RGB")
note = paint.size
if paint.size != inp.size:
    paint = paint.resize(inp.size, Image.LANCZOS)
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
PW, PH = 960, int(960 * inp.height / inp.width)
W, H = 2 * PW + 120, PH + 190
img = Image.new("RGB", (W, H), (34, 34, 36))
d = ImageDraw.Draw(img)
d.text((40, 20), "Codex paint-over test v01: %s" % WHO, font=F(34, True), fill=(242, 166, 70))
d.text((40, 64), "Codex base, no Art pass yet. Reference only, not for the game. No GPU used.", font=F(18), fill=(160, 160, 160))
for i, (pic, t) in enumerate(((inp, SRC), (paint, "Codex paint-over (raw output %d x %d)" % note))):
    x = 40 + i * (PW + 40)
    img.paste(pic.resize((PW, PH), Image.LANCZOS), (x, 104))
    d.rectangle((x, 104, x + PW, 104 + PH), outline=(70, 70, 74), width=2)
    d.text((x, 104 + PH + 12), t, font=F(20, True), fill=(236, 236, 236))
img.save(OUT)
print("wrote", OUT, img.size, "raw paint size", note)
