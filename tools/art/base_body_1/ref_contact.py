# contact sheet of a folder of reference pictures (to judge them before a board). python -I ref_contact.py <dir> <out.png>
import sys, os
from PIL import Image, ImageDraw, ImageFont
D, OUT = sys.argv[1], sys.argv[2]
fs = sorted(f for f in os.listdir(D) if f.lower().endswith((".jpg", ".png")))
W = 480; cols = 4; cells = []
for f in fs:
    im = Image.open(os.path.join(D, f)).convert("RGB"); im.thumbnail((W, W)); c = Image.new("RGB", (W, W + 30), (30, 30, 30)); c.paste(im, ((W - im.width) // 2, 0))
    ImageDraw.Draw(c).text((6, W + 6), f"{len(cells)}: {f[:60]}", fill=(255, 255, 255), font=ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 16)); cells.append(c)
rows = (len(cells) + cols - 1) // cols; sheet = Image.new("RGB", (W * cols, (W + 30) * rows))
for i, c in enumerate(cells): sheet.paste(c, ((i % cols) * W, (i // cols) * (W + 30)))
sheet.save(OUT); print(len(cells))
