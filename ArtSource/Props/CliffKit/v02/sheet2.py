# python sheet2.py <renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
t("ART-CLIFF-2: steep cliff pieces", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Blender pictures, not the game. Nobody has tried to climb it there.", "The same saw-tooth top comes back every 8 m. Ground must hide it.", "The rows still show a little, as faint dark lines.", "Shelves placed straight above each other look like cut windows.", "The old hand-way pieces (ART-CLIFF-1) do not fit these. New ones follow.", "Never use Shelf_2 in the bottom row: bare hands can take it there.", "Snow is painted on."): t("-  "+s, 36)
y += 14; t("Three rows, 24 m, with shelves, both corners and both ends", 44); y += pic(im("cliff_day").crop((20, 90, 1860, 980)))+16
t("Close, with a man on the first shelf (about 5.6 m up)", 44); y += pic(im("near_day"))+16; t("By firelight", 44); y += pic(im("cliff_night"))+16
t("My test looked for a place for bare hands: none found", 44); t("It does not count the snow lying in the game, or his jump.", 34); y += 8
N = (("A", "Wall A"), ("B", "Wall B"), ("C", "Wall C"), ("Shelf_6", "Shelf, row 1"), ("Shelf_4", "Shelf, row 2"), ("Shelf_2", "Shelf, row 3 only"), ("Out_Row1", "Outer corner, 45°"), ("In_Row1", "Inner corner, 45°"), ("End_L", "Left end"), ("End_R", "Right end"))
t("The pieces, with a 1.8 m man", 44)
for i, (n, s) in enumerate(N): h = pic(im(n), (i % 2)*726, 714); b = d.textbbox(((i % 2)*726+14, y+8), s, f(34)); d.rectangle((b[0]-14, y, b[2]+12, b[3]+8), (24, 26, 29)); d.text(((i % 2)*726+14, y+8), s, (255, 214, 150), f(34)); y += (h+12)*(i % 2)
S.crop((0, 0, W, y+10)).save(O); print(W, y)
