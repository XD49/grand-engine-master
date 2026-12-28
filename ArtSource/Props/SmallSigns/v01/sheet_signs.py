# python sheet_signs.py <stills folder> <report folder>      one sheet: a row for each sign: close, the find, 40 m in day fog, the middle of the 40 m still four times larger
import sys; from PIL import Image, ImageDraw, ImageFont; I, O = sys.argv[1:3]; F = ImageFont.truetype("arial.ttf", 20); w, h = 800, 450; o = Image.new("RGB", (4*w, 3*h)); d = ImageDraw.Draw(o)
for r, (k, n) in enumerate((("wing", "1 Torn wing"), ("chute", "2 Crate under a chute"), ("camp", "3 Dead soldier's camp"))):
    far = Image.open(f"{I}/{k}_40_0.png").convert("RGB"); c = far.crop((720, 390, 1200, 660)).resize((w, h), Image.LANCZOS)
    for i, (p, t) in enumerate(((Image.open(f"{I}/{k}_close.png"), n+". Blender, not the game"), (Image.open(f"{I}/{k}_find.png"), "What lies there"), (far, "40 m, day fog, whole screen"), (c, "The same, middle enlarged 4 times"))):
        o.paste(p.convert("RGB").resize((w, h), Image.LANCZOS), (i*w, r*h)); d.rectangle((i*w, r*h, i*w+12+d.textlength(t, F), r*h+28), fill=(20, 20, 20)); d.text((i*w+6, r*h+3), t, (235, 235, 235), F)
o.save(O+"/sheet.jpg", quality=90)
