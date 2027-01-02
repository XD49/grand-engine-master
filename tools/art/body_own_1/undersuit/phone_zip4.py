# SUIT ZIP-JOIN-2 sheet: OLD (WRINKLE-2) | ZIP-JOIN (checker strip) | ZIP-JOIN-2 (one strip, old look), zipper rows only.
# Run: python -I phone_zip4.py <wr1 dir> <old sub> <zj sub> <zj2 sub> <out.jpg>
import sys
from PIL import Image, ImageDraw, ImageFont
D, OUT = sys.argv[1], sys.argv[5]; SUBS = sys.argv[2:5]
F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 22); f2 = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 19); W = 1620; CW = W // 3; rows = []
def lab(s, font=F, h=34):
    im = Image.new("RGB", (W, h), (24, 24, 26)); ImageDraw.Draw(im).text((10, 6), s, fill=(230, 230, 230), font=font); return im
def row(s, h, crop=None):
    o = Image.new("RGB", (W, h))
    for i, sub in enumerate(SUBS):
        im = Image.open(f"{D}/{sub}/w2_256_{s}.png").convert("RGB"); im = im.crop(crop) if crop else im
        k = min(CW / im.width, h / im.height); im = im.resize((int(im.width * k), int(im.height * k)), Image.LANCZOS)
        o.paste(im, (i * CW + (CW - im.width) // 2, (h - im.height) // 2))
    return o
rows.append(lab("ZIPPER   OLD (gated WRINKLE-2)   |   ZIP-JOIN (checker)   |   ZIP-JOIN-2 (one strip, old look)"))
for s, t, h, c in (("f", "full front, chin to crotch", 760, (170, 90, 390, 560)), ("zipf", "front, chest", 800, None), ("zipq", "3/4", 800, None),
                   ("zbase", "collar base, close", 540, None), ("zlow", "low end (old paint / tube join)", 540, None),
                   ("collarq", "collar with slider", 540, None), ("turn", "head turn + nod", 540, None), ("turnq", "head turn + nod, side", 540, None)):
    rows.append(lab(t, f2, 28)); rows.append(row(s, h, c))
H = sum(r.height for r in rows); o = Image.new("RGB", (W, H)); y = 0
for r in rows: o.paste(r, (0, y)); y += r.height
o.save(OUT, quality=86); print("SHEET", o.size, OUT)
