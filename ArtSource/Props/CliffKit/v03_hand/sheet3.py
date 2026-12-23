# python sheet3.py <renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
t("ART-CLIFF-1b: the way up with bare hands", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game. Nobody has climbed it there.", "From 150 m in fog, at the player's own view, it is small and weak.", "The white steps still look a bit even, like a ladder.", "The saw-tooth top still repeats here. New tops come in ART-CLIFF-2b.", "Snow is painted on."): t("-  "+s, 36)
y += 14; t("24 m line, three rows, from 20 m: steep, hand way, steep", 44); y += pic(im("near20").crop((100, 180, 1500, 1080)))+16
t("From 150 m in day fog, 60 degree view, edges cut off (a 72 m line)", 44); y += pic(im("far150_eye").crop((200, 200, 1400, 700)))+16
t("The same from 150 m, zoomed in", 44); y += pic(im("far150").crop((200, 220, 1400, 680)))+16
t("Close", 44); y += pic(im("close"))+16; t("By firelight", 44); y += pic(im("night20").crop((60, 40, 1460, 1060)))+16
t("My test: one way up, only in the white strip", 44); y += 8; t("The three pieces, with a 1.8 m man", 44)
for i, s in enumerate(("Hand_1, row 1", "Hand_2, row 2", "Hand_3, row 3")): h = pic(im(s.split(",")[0]), i*484, 472); d.rectangle((i*484, y, i*484+240, y+44), (24, 26, 29)); d.text((i*484+12, y), s, (255, 214, 150), f(32))
y += h; S.crop((0, 0, W, y+10)).save(O); print(W, y)
