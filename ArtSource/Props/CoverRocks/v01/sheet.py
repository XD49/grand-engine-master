# python sheet.py <renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
t("ART-ROCK-1: rocks to hide behind", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game. Not in Unity yet.", "Rock E (3.0 m) hides a standing man only close behind its tall part.", "Seen from the narrow end, C, D and E hide little or nothing. Turn them.", "The low rocks are 1.9 m, taller than you may expect. Lower did not hide him.", "Snow is painted on. It does not grow, melt or take footprints."): t("-  "+s, 36)
y += 14; t("From the Watcher's angle: five men are hiding here", 44); y += pic(im("proof_watcher").crop((0, 150, 1920, 500)))+12; t("The same five men, from behind", 44); y += pic(im("proof_behind").crop((0, 130, 1920, 620)))+16
I = dict(A=("A  Overhang pile, 3.9 m", "best: 7.5 m² hidden"), B=("B  Layered stack, 3.8 m", "good from every side"), C=("C  Leaning slabs, 3.5 m", "7.5 m² hidden"), D=("D  Broken wall, 3.4 m", "widest: 4.8 m"), E=("E  Split boulder, 3.0 m", "weak: 1.7 m² hidden"), Low_A=("Low A, 1.9 m", "crouching only"), Low_B=("Low B, 1.9 m", "crouching only"))
for n, (a, b) in I.items():
    t(f"{a}:  {b}", 44); h = 0
    for i, v in enumerate(("front_day", "back_day")): h = pic(im(f"{n}_{v}").crop((0, 80, 1200, 780)), i*726, 714); d.text((i*726+14, y+8), ("snowy, windward side", "bare, lee side")[i], (40, 42, 46), f(28))
    y += h+14
t("By firelight", 44)
for i, n in enumerate(("A", "D")): h = pic(im(f"{n}_front_night").crop((0, 80, 1200, 780)), i*726, 714)
y += h+14; S.crop((0, 0, W, y)).save(O); print(W, y)
