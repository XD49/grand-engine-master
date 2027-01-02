# SUIT ZIP-JOIN sheet: before (WRINKLE-2 as gated, weave fix) | after (one zip strip), zipper rows only.
# Run: python -I phone_zip3.py <wr1 dir> <before sub> <after sub> <out.jpg>
import sys
from PIL import Image, ImageDraw, ImageFont
D, B0, B1, OUT = sys.argv[1:5]
F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 22); f2 = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 19); W = 1600; rows = []
def lab(s, font=F, h=34):
    im = Image.new("RGB", (W, h), (24, 24, 26)); ImageDraw.Draw(im).text((10, 6), s, fill=(230, 230, 230), font=font); return im
def load(sub, s, crop=None):
    im = Image.open(f"{D}/{sub}/w2_256_{s}.png").convert("RGB"); return im.crop(crop) if crop else im
def pair(s, h, crop=None):
    o = Image.new("RGB", (W, h))
    for i, sub in enumerate((B0, B1)):
        im = load(sub, s, crop); k = min(800 / im.width, h / im.height); im = im.resize((int(im.width * k), int(im.height * k)), Image.LANCZOS)
        o.paste(im, (i * 800 + (800 - im.width) // 2, (h - im.height) // 2))
    return o
rows.append(lab("ZIP-JOIN   left: before (3 pieces)  |  right: after (one zipper strip, bottom stop to slider)"))
for s, t, h, c in (("f", "full front, chin to crotch (bottom stop at the crotch end)", 900, (170, 90, 390, 560)),
                   ("zipq", "3/4", 800, None),
                   ("zbase", "old break 1: collar base", 600, None),
                   ("zlow", "old break 2: where the painted teeth met the old chest tube", 600, None),
                   ("collarq", "collar front 3/4, slider + pull tab", 600, None),
                   ("turn", "head turn + nod (collar weights fix kept)", 560, None), ("turnq", "head turn + nod, side", 560, None),
                   ("up", "look up", 560, None)):
    rows.append(lab(t, f2, 28)); rows.append(pair(s, h, c))
H = sum(r.height for r in rows); o = Image.new("RGB", (W, H)); y = 0
for r in rows: o.paste(r, (0, y)); y += r.height
o.save(OUT, quality=86); print("SHEET", o.size, OUT)
