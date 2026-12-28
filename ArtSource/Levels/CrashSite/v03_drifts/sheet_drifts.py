# python sheet_drifts.py <renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(n, s):
    global y; t(s, 40); p = Image.open(f"{R}/{n}.png").convert("RGB"); p = p.resize((W, round(p.height*W/p.width)), Image.LANCZOS); S.paste(p, (0, y)); y += p.height+14
t("ART-BANK-1: snow drifts at the crash", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Blender, not the game. The coder must give them the snow material.", "The hulls and the black scar are still the grey box.", "A bare hull floor deeper inside still shows.", "On flat grey days a drift is hard to see from far."): t("-  "+s, 36)
y += 14
for n, s in (("hold", "The hold: drift on one wall, a low sill he walks over"), ("hold_night", "The same by firelight"), ("nose_new", "The nose bank, 1.9 m: long side, crest, steep side"), ("nose_night", "The nose by firelight"), ("tailmouth", "The tail's open end"), ("holdfront", "The hold's far end"), ("nosetip", "The nose dug in, no gap under it")): pic(n, s)
S.crop((0, 0, W, y)).save(O); print(W, y)
