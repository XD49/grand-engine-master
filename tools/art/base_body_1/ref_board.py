# BASE-BODY-REF-1 board: 1920 wide, big title, large pictures in rows, one "take" line.
# python -I ref_board.py <out.jpg> "<title>" "<take line>" "<credit line>" row1img1,row1img2 row2img1,row2img2,...
import sys
from PIL import Image, ImageDraw, ImageFont
OUT, TITLE, TAKE, CRED = sys.argv[1:5]; rows = [r.split(",") for r in sys.argv[5:]]
W, G = 1920, 16; B = lambda s: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", s); R = lambda s: ImageFont.truetype("C:/Windows/Fonts/arial.ttf", s)
built = []
for r in rows:
    ims = [Image.open(p).convert("RGB") for p in r]; H = 700
    ws = [im.width * H / im.height for im in ims]; k = (W - G * (len(ims) + 1)) / sum(ws); h = int(H * k)
    line = Image.new("RGB", (W, h), (20, 20, 22)); x = G
    for im, w in zip(ims, ws):
        w2 = int(w * k); line.paste(im.resize((w2, h), Image.LANCZOS), (x, 0)); x += w2 + G
    built.append(line)
def wrap(t, f, maxw, d):
    out, cur = [], ""
    for w in t.split():
        if d.textlength(cur + " " + w, font=f) > maxw and cur: out.append(cur); cur = w
        else: cur = (cur + " " + w).strip()
    return out + [cur]
tmp = ImageDraw.Draw(Image.new("RGB", (1, 1))); tl = wrap(TAKE, B(44), W - 80, tmp)
cl = wrap(CRED, R(24), W - 80, tmp)
top = 150; bot = 40 + 58 * len(tl) + 30 * len(cl) + 40
out = Image.new("RGB", (W, top + sum(b.height + G for b in built) + bot), (20, 20, 22)); d = ImageDraw.Draw(out)
d.text((40, 75), TITLE, font=B(84), fill=(245, 245, 245), anchor="lm"); y = top
for b in built: out.paste(b, (0, y)); y += b.height + G
y += 20
for l in tl: d.text((40, y), l, font=B(44), fill=(255, 196, 120)); y += 58
y += 14
for l in cl: d.text((40, y), l, font=R(24), fill=(150, 150, 150)); y += 30
out.save(OUT, quality=88); print(out.size)
