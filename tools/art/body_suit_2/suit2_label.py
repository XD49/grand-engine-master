# BODY-SUIT-2: big top label on each final still (1920 wide) for the director's phone.
# run: python suit2_label.py <render dir> <out dir>
import sys
from PIL import Image, ImageDraw, ImageFont
src, out = sys.argv[1], sys.argv[2]
F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", 96); f2 = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", 46)
for name, label, fn in [("front34", "A1 SUIT on v03 - front three-quarter", "BODY_SUIT_2_front34.png"),
                        ("back34", "A1 SUIT on v03 - back three-quarter", "BODY_SUIT_2_back34.png")]:
    im = Image.open(f"{src}/{name}.png").convert("RGB"); W, H = im.size; top = 250
    c = Image.new("RGB", (W, H + top), (30, 30, 32)); c.paste(im, (0, top)); d = ImageDraw.Draw(c)
    d.text((W / 2, 95), label, font=F, fill=(255, 255, 255), anchor="mm")
    d.text((W / 2, 195), "v03 mesh unchanged: 870 tris, flat shaded, one 1024 texture", font=f2, fill=(200, 200, 200), anchor="mm")
    c.save(f"{out}/{fn}"); print("SAVED", fn, c.size)
