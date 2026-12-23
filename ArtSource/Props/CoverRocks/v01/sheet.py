# python sheet.py <renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
t("ART-ROCK-1: rocks to hide behind", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game. Not in Unity yet.", "Rock E (3.0 m) hides a standing man only close behind its tall part.", "Seen from the narrow end, C, D and E hide little or nothing. Turn them.", "Low A and Low B hide him only if crouching counts. Today it does not.", "Sunk 0.4 m into the snow, the low rocks hide almost nobody.", "Snow is painted on. It does not grow, melt or take footprints."): t("-  "+s, 36)
y += 14; t("From the Watcher's angle: five men are hiding here", 44); y += pic(im("proof_watcher").crop((0, 150, 1920, 500)))+12; t("The same five men, from behind", 44); y += pic(im("proof_behind").crop((0, 130, 1920, 620)))+16
t("Sunk 0.4 m into the snow: A, B and C still show 3 m or more", 44); p = im("sunk"); q = ImageDraw.Draw(p); L = round(420*.413)
for x in range(0, 1920, 28): q.line((x, L, x+15, L), (200, 60, 30), 4)
q.text((8, L-46), "3 m", (200, 60, 30), f(34))
for v, n in zip((.117, .312, .486, .701, .913), ("A 3.5 m", "B 3.4 m", "C 3.1 m", "D 2.97 m", "E 2.6 m")): b = q.textbbox((0, 0), n, f(40))[2]; q.text((1920*v-b/2, 34), n, (40, 42, 46), f(40))
y += pic(p)+16
I = dict(A=("A  Overhang pile, 3.9 m", "best: 7.5 m² hidden"), B=("B  Layered stack, 3.8 m", "good from every side"), C=("C  Leaning slabs, 3.5 m", "7.5 m² hidden"), D=("D  Broken wall, 3.4 m", "widest: 4.8 m"), E=("E  Split boulder, 3.0 m", "weak: 1.7 m² hidden"), Low_A=("Low A, 1.9 m", "hides him only if crouching counts"), Low_B=("Low B, 1.9 m", "hides him only if crouching counts"))
for n, (a, b) in I.items():
    t(f"{a}:  {b}", 44); h = 0
    for i, v in enumerate(("front_day", "back_day")): h = pic(im(f"{n}_{v}").crop((0, 80, 1200, 780)), i*726, 714); d.text((i*726+14, y+8), ("snowy, windward side", "bare, lee side")[i], (40, 42, 46), f(28))
    y += h+14
t("By firelight", 44)
for i, n in enumerate(("A", "D")): h = pic(im(f"{n}_front_night").crop((0, 80, 1200, 780)), i*726, 714)
y += h+14; S.crop((0, 0, W, y)).save(O); print(W, y)
