# python sheet.py <renders> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; W = 1440; f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s); S = Image.new("RGB", (W, 9000), (24, 26, 29)); d = ImageDraw.Draw(S); y = 20; im = lambda n: Image.open(f"{R}/{n}.png").convert("RGB")
def t(s, z, c=(225, 228, 232)):
    global y; d.text((20, y), s, c, f(z)); y += round(z*1.4)
def pic(p, x=0, w=W): p = p.resize((w, round(p.height*w/p.width)), Image.LANCZOS); S.paste(p, (x, y)); return p.height
t("ART-CLIFF-1: cliff kit, 8 m high", 58); t("Cons first", 42, (230, 190, 130))
for s in ("Bare hands can climb it everywhere. LD-CLIFF-1 wants that only", "    at the hand ways. So use it there, not for the whole line.", "Blender pictures, not the game. Nobody has climbed it in the game yet.", "The two free ends of a line are flat cuts. They must run into the hill.", "The same narrow column stands at every join, each 8 m.", "Stacked three high it looks built, like laid blocks.", "Snow is painted on."): t(("-  " if s[0] != " " else "")+s, 36)
y += 14; t("Eight pieces in one line, with both corners", 44); y += pic(im("line_day").crop((180, 120, 1920, 760)))+16
t("By firelight", 44); y += pic(im("line_night"))+16; t("Close on a join: it runs down the middle of this picture", 44); y += pic(im("seam_day"))+16
N = (("Cliff_Wall_A", "Wall A: 2 ledge levels"), ("Cliff_Wall_B", "Wall B: 3 ledge levels"), ("Cliff_Wall_C", "Wall C: 2 ledge levels, a gully"), ("Cliff_Corner_Out", "Outer corner: 2 ledge levels"), ("Cliff_Corner_In", "Inner corner: 2 ledge levels"))
t("Three rows, 24 m. Shelves 1 to 1.7 m deep, not the 3 m asked for", 44); y += pic(im("stack_day"))+16
t("The five pieces, with a 1.8 m man", 44)
for i, (n, s) in enumerate(N): h = pic(im(n), (i % 2)*726, 714); b = d.textbbox(((i % 2)*726+14, y+8), s, f(32)); d.rectangle((b[0]-14, y, b[2]+12, b[3]+8), (24, 26, 29)); d.text(((i % 2)*726+14, y+8), s, (255, 214, 150), f(32)); y += (h+12)*(i % 2 or i == 4)
t("The flat dark sides are the ends that touch the next piece.", 34); S.crop((0, 0, W, y+10)).save(O); print(W, y)
