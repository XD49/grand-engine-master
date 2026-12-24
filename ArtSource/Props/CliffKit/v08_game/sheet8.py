# python sheet8.py <renders> <out folder>
import sys; from PIL import Image, ImageDraw, ImageFont
R, OUT = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 12000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
def tag(x, s): b = d.textbbox((x+12, y), s, font=f(32)); d.rectangle((x, y, b[2]+12, y+44), (24, 26, 29)); d.text((x+12, y), s, (255, 214, 150), f(32))
def pair(a, b):
    global y
    for i, (n, s) in enumerate((a, b)): h = pic(im(n), i*724, 716); tag(i*724, s)
    y += h+16
t("ART-CLIFF-4: the cliff kit, ready for the game", 56); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game.", "The hill is my mock-up. Only the rock and the new snow pieces are delivered.", "Snow pieces are drawn here in plain white, not with the game's snow shader.", "The end drifts are still soft shapes. The game's shader must roughen them.", "No far version yet."): t("-  "+s, 36)
y += 14
for k in "AB": t(f"64 m of cliff with way {k}, from 52 m, the game's 70 degrees", 42); y += pic(im(k+"_day"))+16
t("By firelight", 42); y += pic(im("night"))+16
t("New: a drift against each end", 42); pair(("end_L", "Left end"), ("end_R", "Right end"))
t("New: a snow cap along the top edge", 42); y += pic(im("top"))+16
t("The top of each hand way, from below", 42); pair(("A_lip", "Way A"), ("B_lip", "Way B"))
t("The same notch from behind, where he comes up", 42); pair(("A_notch", "Way A"), ("B_notch", "Way B"))
t("From 150 m, day fog, whole view", 42); y += pic(im("far150"))
S.crop((0, 0, W, y+10)).save(OUT+"/ART-CLIFF-4_sheet.png"); print(W, y)
for n in ("A_day", "B_day", "night"):
    c = im(n); e = ImageDraw.Draw(c); e.rectangle((0, 0, 640, 56), (24, 26, 29)); e.text((14, 4), "Blender mock-up, not the game", (255, 214, 150), f(38)); c.save(f"{OUT}/cliff_{n}_70deg.png")
