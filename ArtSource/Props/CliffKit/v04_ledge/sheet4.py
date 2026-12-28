# python sheet4.py <renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
t("ART-CLIFF-2b: broken ledges and new tops", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game.", "The lowest ledge still looks like a dark slot from below.", "The hand way here is the old one. ART-CLIFF-1c replaces it.", "From 150 m in fog, the hand way is weak.", "Nothing may stand on Top_D or Top_E.", "Snow is painted on."): t("-  "+s, 36)
y += 14; t("48 m line from 150 m in day fog, 60 degree view, edges cut off", 44); y += pic(im("far150_eye").crop((350, 250, 1250, 625)))+16
t("The same from 150 m, zoomed in", 44); y += pic(im("far150").crop((300, 200, 1300, 700)))+16
t("The line from 46 m: end, hand way, walls and ledges, end", 44); y += pic(im("line").crop((330, 180, 1210, 690)))+16
t("Under the lowest ledge (about 5.6 m up)", 44); y += pic(im("near"))+16; t("By firelight", 44); y += pic(im("night"))+16
t("The five new pieces, with a 1.8 m man", 44)
for i, (n, s) in enumerate((("Ledge_6", "Ledge_6, row 1"), ("Ledge_4", "Ledge_4, row 2"), ("Ledge_2", "Ledge_2, row 3"), ("Top_D", "Top_D, row 3"), ("Top_E", "Top_E, row 3"))):
    if i == 3: y += h+12
    h = pic(im(n), (i%3)*484, 472); d.rectangle(((i%3)*484, y, (i%3)*484+250, y+44), (24, 26, 29)); d.text(((i%3)*484+12, y), s, (255, 214, 150), f(32))
y += h; S.crop((0, 0, W, y+10)).save(O); print(W, y)
