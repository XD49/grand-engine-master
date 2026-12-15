# ART-1: labelled grid sheet. python art_set_sheet.py <out.jpg> <title> <caption lines sep by |> <cols> <img::label> ...
import sys
from PIL import Image, ImageDraw, ImageFont
out, title, cap, cols, items = sys.argv[1], sys.argv[2], sys.argv[3].split("|"), int(sys.argv[4]), [x.split("::") for x in sys.argv[5:]]
T = 420; rows = -(-len(items) // cols)
f1 = ImageFont.truetype("arialbd.ttf", 28); f2 = ImageFont.truetype("arial.ttf", 19); f3 = ImageFont.truetype("arialbd.ttf", 20)
H = 56 + rows * T + 28 * len(cap) + 16
S = Image.new("RGB", (cols * T, H), (30, 30, 32)); d = ImageDraw.Draw(S)
d.text((14, 12), title, fill=(255, 255, 255), font=f1)
for k, (p, lab) in enumerate(items):
    x, y = (k % cols) * T, 56 + (k // cols) * T
    S.paste(Image.open(p).convert("RGB").resize((T, T)), (x, y))
    d.rectangle((x, y + T - 32, x + T, y + T), fill=(20, 20, 22)); d.text((x + 10, y + T - 28), lab, fill=(235, 200, 110), font=f3)
for k, line in enumerate(cap):
    d.text((14, 64 + rows * T + 28 * k), line, fill=(220, 220, 220), font=f2)
S.save(out, quality=90); print(out, S.size)
