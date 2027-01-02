# SUIT COLLAR-BACK sheet: before | after, collar views + the top-down slice panel.
# Run: python -I phone_collarb.py <wr1 dir> <before sub> <after sub> <slice png> <out.jpg>
import sys
from PIL import Image, ImageDraw, ImageFont
D, B0, B1, SL, OUT = sys.argv[1:6]
F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 22); f2 = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 19); W = 1600; rows = []
def lab(s, font=F, h=34):
    im = Image.new("RGB", (W, h), (24, 24, 26)); ImageDraw.Draw(im).text((10, 6), s, fill=(230, 230, 230), font=font); return im
def pair(s, h, crop=None):
    o = Image.new("RGB", (W, h))
    for i, sub in enumerate((B0, B1)):
        im = Image.open(f"{D}/{sub}/w2_256_{s}.png").convert("RGB"); im = im.crop(crop) if crop else im
        k = min(800 / im.width, h / im.height); im = im.resize((int(im.width * k), int(im.height * k)), Image.LANCZOS)
        o.paste(im, (i * 800 + (800 - im.width) // 2, (h - im.height) // 2))
    return o
rows.append(lab("COLLAR-BACK   left: before   |   right: after (back and sides pulled in to the front's gap to the neck)"))
for s, t, h, c in (("cback", "collar from the back", 600, None), ("cbackq", "collar back 3/4", 600, None), ("cside", "collar side", 600, None),
                   ("cfront", "collar front (unchanged)", 600, None), ("gameq_or", "game camera, behind", 560, (660, 240, 1260, 640)),
                   ("turn", "head turn + nod", 560, None), ("turnq", "head turn + nod, side", 560, None), ("up", "look up", 560, None)):
    rows.append(lab(t, f2, 28)); rows.append(pair(s, h, c))
rows.append(lab("top-down ring cross view: black = collar, grey = neck + balaclava; gap collar-to-neck in mm", f2, 28))
sl = Image.open(SL).convert("RGB"); k = W / sl.width; rows.append(sl.resize((W, int(sl.height * k)), Image.LANCZOS))
H = sum(r.height for r in rows); o = Image.new("RGB", (W, H)); y = 0
for r in rows: o.paste(r, (0, y)); y += r.height
o.save(OUT, quality=86); print("SHEET", o.size, OUT)
