# python sheet7.py <renders> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont
R, OUT = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 12000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
def tag(x, s): b = d.textbbox((x+12, y), s, font=f(32)); d.rectangle((x, y, b[2]+12, y+44), (24, 26, 29)); d.text((x+12, y), s, (255, 214, 150), f(32))
t("ART-CLIFF-1d: hand ways that read from farther", 56); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game. My fog is a copy of the day fog.", "At 150 m it is still faint: a pale strip, no steps.", "Way B's lower rest is 3 m deep only on its right half.", "Below way B's first rest he climbs 8 m past sloping ramps only.", "Snow on the rock is painted on."): t("-  "+s, 36)
y += 14
for k in "AB":
    for d0 in (150, 75):
        t(f"Way {k} from {d0} m, the game's 70 degrees" + (", whole view" if d0 == 150 else ""), 42)
        for tg, n in (("old", "Before"), ("new", "Now")):
            if d0 == 150: h = pic(im(f"{k}_{tg}_150")); tag(0, n); y += h+10
            else: h = pic(im(f"{k}_{tg}_75"), 724*(tg == "new"), 716); tag(724*(tg == "new"), n)
        y += (h if d0 == 75 else 0)+16
t("From close, man 1.8 m", 44)
for i, k in enumerate("AB"): h = pic(im(k+"_near"), i*724, 716); tag(i*724, "Way "+k)
y += h+16; t("Way B by firelight, and its two flat rests from the side", 44)
h = pic(im("B_night"), 0, 716); pic(im("B_mid"), 724, 716); y += h+16; t("Way B, the three rows", 44)
for i, n in enumerate(("B1", "B2", "B3")): h = pic(im(n), i*484, 472); tag(i*484, f"{n}, row {n[1]}")
y += h; S.crop((0, 0, W, y+10)).save(OUT+"/ART-CLIFF-1d_sheet.png"); print(W, y)
for k in "AB":
    a, b = im(f"{k}_old_150"), im(f"{k}_new_150"); c = Image.new("RGB", (1600, 1810), (24, 26, 29)); c.paste(a, (0, 0)); c.paste(b, (0, 910)); e = ImageDraw.Draw(c)
    for yy, s in ((0, "Before"), (910, "Now")): e.rectangle((0, yy, 1130, yy+56), (24, 26, 29)); e.text((14, yy+4), f"{s}: way {k} from 150 m. Blender, not the game.", (255, 214, 150), f(38))
    c.save(f"{OUT}/far150_way{k}_before_now.png")
