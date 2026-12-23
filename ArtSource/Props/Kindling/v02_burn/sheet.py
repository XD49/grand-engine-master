# python sheet.py <renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
def tags(L, h):
    for x, s in L: b = d.textbbox((0, 0), s, f(32)); x -= b[2]/2; d.rectangle((x-10, y+h-54, x+b[2]+10, y+h-8), (24, 26, 29)); d.text((x, y+h-54), s, (255, 214, 150), f(32))
t("ART-KINDLING-2: the heap burns down", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game. Not in Unity yet.", "No flames are drawn here. The game adds its own flames on top.", "The stages still switch in steps. They do not melt into each other.", "The cold ash needs new code: today the game removes burnt-out kindling at once."): t("-  "+s, 36)
y += 14
for h in "AB":
    for l, q in (("day", "day"), ("night", "firelight")): t(f"Heap {h}, {q}", 44); p = im(f"row_{h}_{l}").crop((130, 40, 1690, 325)); a = pic(p); tags(tuple(((v-130)*W/1560, s) for v, s in ((275, "FRESH"), (585, "LIT"), (895, "HALF BURNT"), (1200, "EMBERS"), (1510, "COLD ASH"))), a); y += a+12
t("Close", 44)
for i, (g, s) in enumerate((("Lit", "LIT"), ("Half", "HALF BURNT"), ("Embers", "EMBERS"), ("Cold", "COLD ASH"))): a = pic(im(f"close_{g}_day"), (i % 2)*726, 714); d.text(((i % 2)*726+14, y+8), s, (40, 42, 46), f(30)); y += (a+12)*(i % 2)
t("Today's burning kindling (left) against the new half-burnt heap", 44); y += pic(im("rod_day").crop((0, 20, 1000, 330)))+14
S.crop((0, 0, W, y)).save(O); print(W, y)
