# python -B sheet_card.py <render dir> <out dir>: names and triangles under the pieces, then the pictures for the page
import sys, json; from PIL import Image, ImageDraw, ImageFont
S, R = sys.argv[1:3]; F = lambda n, b=0: ImageFont.truetype("C:/Windows/Fonts/"+("segoeuib.ttf" if b else "segoeui.ttf"), n); INK = (28, 31, 35)
T = dict(mass="Poured set 1 of 2: masses, slopes, mouths, pipes, stair", metal="Poured set 2 of 2: runners, grates, moulds", bolted="Bolted set, rubble, and the far pieces")
for n, t in T.items():
    im = Image.open(f"{S}/k_sheet_{n}.png").convert("RGB"); w, h = im.size; out = Image.new("RGB", (w, h+120), (226, 228, 231)); out.paste(im, (0, 120)); d = ImageDraw.Draw(out)
    d.text((40, 18), t, INK, F(46, 1)); d.text((40, 76), "The name of the piece, and its triangles. The man is 1.79 m.", INK, F(26))
    for s, x, y in json.load(open(f"{S}/k_sheet_{n}.json")): a, b = s.split("|"); d.text((x*w, 120+y*h), a, INK, F(18), anchor="ma"); d.text((x*w, 120+y*h+21), b, INK, F(20, 1), anchor="ma")
    out.save(f"{R}/sheet_{n}.jpg", quality=88)
for n in ("Aair_day", "wall_night", "post_day"): Image.open(f"{S}/k_{n}.png").convert("RGB").save(f"{R}/built_{n}.jpg", quality=90)
a, b = (Image.open(f"{S}/k_{n}post_day.png").convert("RGB").resize((1440, 810)) for n in ("", "far")); o = Image.new("RGB", (1440, 1720), (226, 228, 231)); d = ImageDraw.Draw(o)
for i, (m, t) in enumerate(((a, "Near pieces"), (b, "Far pieces, drawn close up to show the loss"))): d.text((20, i*860+6), t, INK, F(28, 1)); o.paste(m, (0, i*860+50))
o.save(f"{R}/near_and_far.jpg", quality=88)
