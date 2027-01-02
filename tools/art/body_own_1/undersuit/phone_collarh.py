# SUIT COLLAR-HEIGHT sheet: before (zj2) | after, collar views + the measured visible heights (collar_height.py json).
# Run: python -I phone_collarh.py <wr1 dir> <before sub> <after sub> <before height json> <after height json> <out.jpg>
import sys, json
from PIL import Image, ImageDraw, ImageFont
D, B0, B1, J0, J1, OUT = sys.argv[1:7]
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
h0, h1 = json.load(open(J0)), json.load(open(J1))
rows.append(lab("COLLAR-HEIGHT   left: before (zj2)   |   right: after (back + sides lowered to the front's visible height, width as before)"))
tb = Image.new("RGB", (W, 40 + 30 * 6), (235, 236, 238)); g = ImageDraw.Draw(tb)
g.text((10, 8), "visible collar height (where it leaves the shoulders up to the lip), mm:      before  ->  after", fill=(0, 0, 0), font=F)
for j, (a, nm) in enumerate((("30", "front (beside the zip)"), ("60", "front corner"), ("90", "side"), ("120", "back corner"), ("150", "back, off centre"), ("180", "back centre"))):
    g.text((30, 44 + 30 * j), f"{nm:<26} {h0[a][2]:5.0f}  ->  {h1[a][2]:5.0f}      (top z {h0[a][1]:.3f} -> {h1[a][1]:.3f} m)", fill=(0, 0, 0), font=f2)
rows.append(tb)
for s, t, h, c in (("cback", "collar from the back", 600, None), ("cbackq", "collar back 3/4", 600, None), ("cside", "collar side", 600, None),
                   ("cfront", "collar front (unchanged)", 600, None), ("chigh", "from behind and above: balaclava fills the collar, no gap", 600, None),
                   ("gameq_or", "game camera, behind", 560, (660, 240, 1260, 640)), ("turn", "head turn + nod", 560, None),
                   ("turnq", "head turn + nod, side", 560, None), ("up", "look up", 560, None), ("down", "look down, from behind", 560, None),
                   ("downs", "look down, side (lower back edge against the balaclava)", 560, None)):
    rows.append(lab(t, f2, 28)); rows.append(pair(s, h, c))
H = sum(r.height for r in rows); o = Image.new("RGB", (W, H)); y = 0
for r in rows: o.paste(r, (0, y)); y += r.height
o.save(OUT, quality=86); print("SHEET", o.size, OUT)
