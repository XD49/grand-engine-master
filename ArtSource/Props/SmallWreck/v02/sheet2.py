# python sheet2.py <out.jpg> <columns> <picture=label> ...      labelled contact sheet
import sys; from PIL import Image, ImageDraw, ImageFont; O, c = sys.argv[1], int(sys.argv[2]); T = [a.rsplit("=", 1) for a in sys.argv[3:]]; w, h = 960, 540; F = ImageFont.truetype("arial.ttf", 22); o = Image.new("RGB", (w*c, h*-(-len(T)//c))); d = ImageDraw.Draw(o)
for i, (p, t) in enumerate(T): x, y = i % c*w, i//c*h; o.paste(Image.open(p).convert("RGB").resize((w, h), Image.LANCZOS), (x, y)); d.rectangle((x, y, x+14+d.textlength(t, F), y+32), fill=(20, 20, 20)); d.text((x+7, y+4), t, (235, 235, 235), F)
o.save(O, quality=88)
