# python sheet6.py <renders> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont
R, OUT = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 12000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
t("ART-CLIFF-3: the cliff set into a snow hillside", 56); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game.", "The hillside is a mock-up by me, not our real ground.", "Our ground must be cut like this in Unity, and that is not tried.", "Nothing may stand on a Top piece.", "Snow on the rock is painted on."): t("-  "+s, 36)
y += 14; t("48 m line in day fog, from 52 m, 60 degree view", 44); y += pic(im("hill_day"))+16
t("The same by firelight, from 36 m", 44); y += pic(im("hill_night"))+16
t("From 150 m, day fog, true 60 degrees, whole view", 44); y += pic(im("hill_far150_eye"))+16
t("The lowest ledge from below: open now", 44); y += pic(im("ledge"))+16; t("The six new pieces, with a 1.8 m man", 44)
for i, (n, s) in enumerate((("Top_A", "Top_A, row 3"), ("Top_B", "Top_B, row 3"), ("Top_C", "Top_C, row 3"), ("Top_End_L", "Top_End_L, row 3"), ("Top_End_R", "Top_End_R, row 3"), ("Ledge_4b", "Ledge_4b, row 1"))):
    if i == 3: y += h+12
    h = pic(im(n), (i%3)*484, 472); d.rectangle(((i%3)*484, y, (i%3)*484+270, y+44), (24, 26, 29)); d.text(((i%3)*484+12, y), s, (255, 214, 150), f(32))
y += h; S.crop((0, 0, W, y+10)).save(OUT+"/ART-CLIFF-3_sheet.png"); print(W, y)
for n in ("hill_day", "hill_night"): im(n).save(f"{OUT}/{n}_line48_60deg.png")
