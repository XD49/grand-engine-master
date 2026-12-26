# python -B sheet_slope.py <dir with slope_poured.png and slope_bolted.png> <out.jpg>: one labelled picture of both
import sys; from PIL import Image, ImageDraw, ImageFont
D, O = sys.argv[1:]; W = 2000; f, g = [ImageFont.truetype(n, z) for n, z in (("arialbd.ttf", 34), ("arial.ttf", 26))]; im = Image.new("RGB", (W, 1500), (170, 172, 176)); d = ImageDraw.Draw(im)
for i, n in enumerate(("poured", "bolted")): p = Image.open(f"{D}/slope_{n}.png").convert("RGB"); p = p.resize((W, round(p.height*W/p.width))); im.paste(p, (0, 70+i*710))
for i, (a, b) in enumerate((("Machines: poured", "post = thick concrete pier"), ("Rebels: bolted", "post = steel section with foot plate"))): y = 100+i*710; d.text((40, y), a, font=f, fill=(25, 27, 30)); d.text((40, y+44), b, font=g, fill=(45, 47, 50))
for x, a, b in ((60, "Flat ground", ""), (680, "15 degrees: POSTS", "floor stays level"), (1230, "30 degrees: STEPS", "floor climbs one block at a time")): d.text((x, 18), a, font=f, fill=(25, 27, 30)); d.text((x+d.textlength(a, font=f)+18, 25), b, font=g, fill=(45, 47, 50))
im.save(O, quality=90)
