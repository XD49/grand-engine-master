# python sheet5.py <renders> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont
R, OUT = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 12000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
def tag(x, s): b = d.textbbox((x+12, y), s, font=f(32)); d.rectangle((x, y, b[2]+12, y+44), (24, 26, 29)); d.text((x+12, y), s, (255, 214, 150), f(32))
t("ART-CLIFF-1c: two hand ways he can see from far", 56); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game. My fog is a copy of the day fog.", "At 150 m it is a pale line and a notch. He cannot see the steps yet.", "The notch needs the ground behind it to dip about 2 m.", "No rest place is 3 m deep. Way B has 1.7 m at most, and it slopes.", "Nothing may stand on A3 or B3.", "Snow on the rock is painted on."): t("-  "+s, 36)
y += 14
for k, n in (("A", "Way A, broken blocks"), ("B", "Way B, slanting ramps")):
    t(n+": 150 m, day fog, true 60 degrees, whole view", 42); y += pic(im(k+"_far150_eye"))+16
t("75 m, day fog, true 60 degrees, whole view", 44)
for i, k in enumerate("AB"): h = pic(im(k+"_far75_eye"), i*724, 716); tag(i*724, "Way "+k)
y += h+16; t("From close, man 1.8 m", 44)
for i, k in enumerate("AB"): h = pic(im(k+"_near"), i*724, 716); tag(i*724, "Way "+k)
y += h+16; t("The foot, with the snow and rubble cone", 44)
for i, k in enumerate("AB"): h = pic(im(k+"_foot"), i*724, 716); tag(i*724, "Way "+k)
y += h+16; t("By firelight", 44)
for i, k in enumerate("AB"): h = pic(im(k+"_night"), i*724, 716); tag(i*724, "Way "+k)
y += h+16; t("The six rock pieces", 44)
for i, n in enumerate(("A1", "A2", "A3", "B1", "B2", "B3")):
    if i == 3: y += h+12
    h = pic(im("Hand_"+n), (i%3)*484, 472); tag((i%3)*484, f"{n}, row {n[1]}")
y += h; S.crop((0, 0, W, y+10)).save(OUT+"/ART-CLIFF-1c_sheet.png"); print(W, y)
for k in "AB": im(k+"_far150_eye").save(f"{OUT}/far150_way{k}_60deg.png")
