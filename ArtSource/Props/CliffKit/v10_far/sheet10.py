# python sheet10.py <render folder> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont; R, O = sys.argv[1:]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s)
def cut(n, w, h, s, cx=960, cy=470): i = Image.open(f"{R}/{n}.png").convert("RGB"); q = int(w*s), int(h*s); return i.crop((cx-q[0]//2, cy-q[1]//2, cx+q[0]//2, cy+q[1]//2)).resize((w, h), Image.LANCZOS)
rows = [("At the swap, 120 m away, in the game's own day fog, enlarged 2 times: near pieces, far pieces", [cut(f"game_120_{t}", 990, 360, .5) for t in ("near", "far")]),
 ("The same place with no fog at all (the game has no such day): near, far", [cut(f"clear_120_{t}", 990, 360, .5) for t in ("near", "far")]),
 ("Too close on purpose, 45 m, no fog: near, far. The outline holds, the ledges go flat", [cut(f"clear_45_{t}", 990, 460, 1.05) for t in ("near", "far")]),
 ("48 m of wall at 180 m, no fog, enlarged 2.5 times: near pieces, far pieces, the one 48 m block", [cut(f"b_clear_180_{t}", 658, 330, .40, 1010, 500) for t in ("near", "far", "block")])]
W = Image.new("RGB", (2000, 60+sum(r[1][0].height+44 for r in rows)), (24, 26, 30)); d = ImageDraw.Draw(W); d.text((8, 12), "ART-CLIFF-5: the far version of the cliff kit. About 205 triangles a column, near is about 2,700", font=F(28), fill=(235, 235, 235)); y = 60
for t, L in rows:
    d.text((8, y+4), t, font=F(24), fill=(215, 215, 215)); y += 40; x = 0
    for i in L: W.paste(i, (x, y)); x += i.width+13
    y += L[0].height+4
W.save(O)
