# python sheet9.py <render9 folder> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); W = 1440; S = Image.new("RGB", (W, 6000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pair(a, b, crop=None):
    global y
    for i, (n, s) in enumerate(((a, "Before"), (b, "Now"))):
        p = Image.open(f"{R}/{n}.png").convert("RGB"); p = p.crop(crop) if crop else p; p = p.resize((716, round(p.height*716/p.width)), Image.LANCZOS); S.paste(p, (i*724, y)); d.rectangle((i*724, y, i*724+130, y+44), (24, 26, 29)); d.text((i*724+12, y), s, (255, 214, 150), f(32))
    y += p.height+16
t("ART-CLIFF-4b: a third rest, calmer paint", 56); t("Cons first", 42, (230, 190, 130))
for s in ("Blender, not the game.", "From 150 m the way is only half as visible as before. Only shape can fix that.", "Close up, light patches of snow still sit on the upright rock."): t("-  "+s, 36)
y += 12; t("Way B: the lowest crossing is now a level rest at 5.3 m", 42); pair("B_old_near", "B_new_near"); t("Way B, halfway up", 42); pair("B_old_mid", "B_new_mid"); t("Way A: the same rock, new paint", 42); pair("A_old_mid", "A_new_mid"); t("By firelight, way B", 42); pair("B_old_night", "B_new_night"); t("Way B from 75 m, day fog (cut out)", 42); pair("B_old_75", "B_new_75", (400, 200, 1200, 650))
S.crop((0, 0, W, y)).save(O); print(W, y)
