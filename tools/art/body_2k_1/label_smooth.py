# BODY-2K-1: put a big label on top of each smooth-test render (1920 wide) for the director's phone.
# run: python label_smooth.py <render dir> <out dir>
import sys
from PIL import Image, ImageDraw, ImageFont
src, out = sys.argv[1], sys.argv[2]
JOBS = [("flat_q34", "1 TODAY flat", "BODY_2K_1_smooth_1_today_flat.png"),
        ("smooth_q34", "2 SMOOTH all", "BODY_2K_1_smooth_2_smooth_all.png"),
        ("crease_q34", "3 SMOOTH with kept creases", "BODY_2K_1_smooth_3_kept_creases.png"),
        ("crease_front", "3 SMOOTH with kept creases - front", "BODY_2K_1_smooth_3_kept_creases_front.png")]
font = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 110)
for name, label, fn in JOBS:
    im = Image.open(f"{src}/{name}.png").convert("RGB")
    W, H = im.size; top = 200
    c = Image.new("RGB", (W, H + top), (30, 30, 32)); c.paste(im, (0, top))
    d = ImageDraw.Draw(c); tw = d.textlength(label, font=font)
    if tw > W - 60: font2 = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", int(110 * (W - 60) / tw))
    else: font2 = font
    d.text((W / 2, top / 2), label, font=font2, fill=(255, 255, 255), anchor="mm")
    c.save(f"{out}/{fn}"); print("SAVED", fn, c.size)
