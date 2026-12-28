# python -B label.py <picture.png>: the names on a type sheet (for the reader; nothing in the world carries words)
import sys, json; from PIL import Image, ImageDraw, ImageFont
for p in sys.argv[1:]:
    im = Image.open(p).convert("RGB"); d = ImageDraw.Draw(im); f = ImageFont.truetype("arial.ttf", 25)
    for t, x, y in json.load(open(p[:-4]+".json")): w = d.textlength(t, font=f); d.text((x-w/2, y+16), t, font=f, **(dict(fill=(245, 245, 245), stroke_width=3, stroke_fill=(30, 32, 36)) if "plan" in p or "mods" in p else dict(fill=(38, 40, 44))))
    im.save(p)
