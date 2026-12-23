# python sheet.py <renders> <out png>      one phone-wide sheet, cons first
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); G = 12
im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB"); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20
def t(s, z, c=(225, 228, 232)): 
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, w=W, x=0): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
def tags(L, h):
    for x, s in L: b = d.textbbox((0, 0), s, f(38)); x -= b[2]/2; d.rectangle((x-12, y+h-66, x+b[2]+12, y+h-10), (24, 26, 29)); d.text((x, y+h-66), s, (255, 214, 150), f(38))
t("ART-KINDLING-1: crumpled kindling heap", 58); t("Cons first", 42, (255, 190, 120))
for s in ("Not in Unity yet. The old one is rebuilt here from the game's code.", "When it burns, the game still draws one thin rod: the heap will jump.", "More triangles: heap 266, old bundle 216.", "The heap looks wider than the old bundle, but weighs the same."): t("-  "+s, 36)
y += 14
for n, h, L in (("row_3", "3 m", ((300, "OLD"), (575, "NEW"), (845, "STICK"), (1190, "LOG"))), ("row_10", "10 m (enlarged)", ((235, "OLD"), (495, "NEW"), (735, "STICK"), (1130, "LOG")))):
    for l, q in (("day", "day"), ("night", "firelight")): t(f"{h}, {q}", 44, (240, 240, 240)); a = pic(im(f"{n}_{l}")); tags(L, a); y += a+G
for l, q in (("day", "day"), ("night", "firelight")): t(f"Eight items dropped together, {q}", 44, (240, 240, 240)); a = pic(im(f"many_{l}").crop((0, 100, 1000, 500))); tags(((370, "OLD"), (980, "NEW")), a); y += a+G
for l, q in (("day", "day"), ("night", "firelight")): t(f"Dead twigs found under trees, 3 m (closer crop), {q}", 44, (240, 240, 240)); a = pic(im(f"wild_{l}")); tags(((430, "OLD"), (1010, "NEW")), a); y += a+G
w = (W-G)//2
for n, h in (("close", "On the ground, close: 266 triangles"), ("hand", "In the hand: 180 triangles")): t(h, 44, (240, 240, 240)); a = pic(im(n+"_day"), w); pic(im(n+"_night"), w, w+G); y += a+G
S.crop((0, 0, W, y)).save(O); print(W, y)
