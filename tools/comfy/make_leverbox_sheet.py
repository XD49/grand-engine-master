# Board card: the Pulpit lever box (the Lectern) stage-0 game model v01 beside the UI Designer's layout. Art, 2026-12-02.
import os
from PIL import Image, ImageDraw, ImageFont
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
RD = os.path.join(ROOT, "ArtSource", "Props", "LeverBox", "renders"); IMG = os.path.join(ROOT, "reports", "board", "img"); VER = "v01"
F = lambda s, b=True: ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf" if b else "C:/Windows/Fonts/arial.ttf", s)
ORANGE, TXT, BG, GREY, CY = (255, 176, 74), (240, 236, 228), (34, 32, 34), (160, 156, 150), (120, 210, 255)
def ld(p, w, h): return Image.open(p).convert("RGB").resize((w, h), Image.LANCZOS)
def cap(d, xy, t, s=14, fill=TXT):
    x, y = xy; d.rectangle([x - 5, y - 3, x + d.textlength(t, font=F(s)) + 5, y + s + 5], fill=(20, 18, 20)); d.text((x, y), t, font=F(s), fill=fill)
img = Image.new("RGB", (1600, 980), BG); d = ImageDraw.Draw(img)
d.text((16, 10), "Pulpit lever box (the Lectern), stage 0 v01: the UI Designer's layout as a game model", font=F(24), fill=ORANGE)
img.paste(ld(os.path.join(IMG, "UI Designer - Pulpit instruments.png"), 780, 411), (8, 50)); cap(d, (18, 58), "UI Designer's layout (the spec)", 14, CY)
img.paste(ld(os.path.join(RD, "LB_face_%s.png" % VER), 656, 410), (800, 50)); cap(d, (810, 58), "Model, face on: same parts, same order", 14, ORANGE)
img.paste(ld(os.path.join(RD, "LB_scale_%s.png" % VER), 780, 439), (8, 470)); cap(d, (18, 478), "Beside a 1.8 m Driver; the throw lever stands on the floor", 14, ORANGE)
img.paste(ld(os.path.join(RD, "LB_player_%s.png" % VER), 780, 439), (800, 470)); cap(d, (810, 478), "Where the player stands (face tilted 45 deg up toward them)", 14, ORANGE)
notes = ("Moving parts are their own nodes with pivots: Needle, Dial_Ring (UV u = 0..1 along the arc, for the moving shift-window shader), 7 shift lamps, firing row 1-3-4-2, 6 number wheels (UV v round the wheel), FuelFill (scale Z), Lever.",
         "The lever is a tall floor throw in a notched brass quadrant (engine room / signal box), pulled toward the player. Not a short side arm with a ball, which reads as a slot machine.",
         "Box 1.16 x 0.7 m, panel top 1.3 m, dial 0.66 m across, grip 1.25 m. 2,060 verts / 3,512 tris. Glyph plates are blank for now (decals later).")
for j, s in enumerate(notes): d.text((16, 918 + j * 20), s, font=F(14, False), fill=(TXT, TXT, GREY)[j])
p = os.path.join(IMG, "Art - Pulpit lever box %s.png" % VER); img.save(p); print("WROTE", p)
