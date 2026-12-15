# ART-1: 2x2 turntable sheet + a caption block. python art_sheet.py <out.jpg> <title> <caption lines sep by |> <img1> <img2> <img3> <img4> [img5]
import sys
from PIL import Image, ImageDraw, ImageFont
out, title, cap, ims = sys.argv[1], sys.argv[2], sys.argv[3].split("|"), sys.argv[4:]
T = 560; cols = 3 if len(ims) > 4 else 2; rows = -(-len(ims) // cols)
f1 = ImageFont.truetype("arialbd.ttf", 30); f2 = ImageFont.truetype("arial.ttf", 20)
H = 60 + rows * T + 30 * len(cap) + 20
S = Image.new("RGB", (cols * T, H), (30, 30, 32)); d = ImageDraw.Draw(S)
d.text((14, 12), title, fill=(255, 255, 255), font=f1)
for k, p in enumerate(ims):
    S.paste(Image.open(p).convert("RGB").resize((T, T)), ((k % cols) * T, 60 + (k // cols) * T))
for k, line in enumerate(cap):
    d.text((14, 70 + rows * T + 30 * k), line, fill=(235, 200, 110) if k == 0 else (220, 220, 220), font=f2)
S.save(out, quality=90); print(out, S.size)
