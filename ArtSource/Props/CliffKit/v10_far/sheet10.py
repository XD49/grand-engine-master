# python sheet10.py <render10 folder> <height10 folder> <out png>
import sys; from PIL import Image, ImageDraw, ImageFont; R, G, O = sys.argv[1:]; F = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s)
def cut(p, w, h, s, cx=960, cy=470): i = Image.open(p+".png").convert("RGB"); q = int(w*s), int(h*s); return i.crop((cx-q[0]//2, cy-q[1]//2, cx+q[0]//2, cy+q[1]//2)).resize((w, h), Image.LANCZOS)
g = lambda n, s, y: [cut(f"{G}/{n}_{t}", 990, 330, s, 960, y) for t in ("near", "far")]
rows = [("At the swap, 210 m away, cliff foot 30 m over the crash, the game's day fog, whole width: near pieces, far pieces", g("front_210_30", 1920/990, 500)),
 ("The same, enlarged 2.5 times", g("front_210_30", .4, 500)), ("210 m, from the side at 20 degrees, enlarged 2.5 times", g("side20_210_30", .4, 500)), ("210 m, from the side at 45 degrees, enlarged 2.5 times", g("side45_210_30", .4, 500)),
 ("The old 120 m, foot 30 m up: here the swap can be seen, enlarged 2 times", g("side20_120_30", .5, 520)), ("Too close on purpose, 45 m, no fog. The outline holds, the ledges go flat", [cut(f"{R}/clear_45_{t}", 990, 460, 1.05) for t in ("near", "far")])]
W = Image.new("RGB", (1993, 60+sum(r[1][0].height+44 for r in rows)), (24, 26, 30)); d = ImageDraw.Draw(W); d.text((8, 12), "ART-CLIFF-5: the far version of the cliff kit, swap at 210 m. Blender, not the game", font=F(28), fill=(235, 235, 235)); y = 60
for t, L in rows: d.text((8, y+4), t, font=F(24), fill=(215, 215, 215)); y += 40; [W.paste(i, (1003*j, y)) for j, i in enumerate(L)]; y += L[0].height+4
W.save(O)
