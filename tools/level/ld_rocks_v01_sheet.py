# LD-ROCK-1 sheets: captions on the Blender renders of tools/blender/make_ld_rocks_v01.py (run that first).
# Out: ArtSource/Levels/TraversePlayground/Rocks_v01/Rock_*_still.png, Rocks_v01_profiles.png
import os, json
from PIL import Image, ImageDraw, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OD = os.path.join(ROOT, "ArtSource", "Levels", "TraversePlayground", "Rocks_v01")
INK, GREY, BG = (30, 30, 32), (95, 95, 100), (246, 246, 244)


def F(sz, bold=False):
    return ImageFont.truetype("arialbd.ttf" if bold else "arial.ttf", sz)


R = {r["name"]: r for r in json.load(open(os.path.join(OD, "rocks.json")))}
ASK = {"Rock_Waist": "asked: ~0.9 m high, 1.5 m wide, standable top tilted 10-20 deg",
       "Rock_Mid": "asked: ~1.6 m high, 2 m wide, near-vertical face, rough crest, top ~20 deg",
       "Rock_Tall": "asked: 2.5-3 m high, 3 m wide, near-vertical face, ~45 deg face, top part standable / part steep"}
TOP = {"Rock_Waist": "top falls 15 deg to the left (0.7 m low edge, 1.1 m high edge)",
       "Rock_Mid": "crest at the front 1.4-1.68 m (hand holds at different heights), top falls 20 deg to the back",
       "Rock_Tall": "top: left half about 8 deg (stand), right half about 42 deg (too steep); back face 45 deg to the ground"}

for n, r in R.items():
    im = Image.open(os.path.join(OD, "_raw_%s.png" % n)).convert("RGB")
    W, H = im.size
    S = Image.new("RGB", (W, H + 240), BG); S.paste(im, (0, 90)); d = ImageDraw.Draw(S)
    d.text((16, 14), "%s  (LD-ROCK-1 v01)" % n, font=F(28, True), fill=INK)
    d.text((16, 52), "figure = 1.8 m.  Grid = 1 m.  Near-vertical face is the front (-Y in Blender, -Z in Unity).", font=F(18), fill=INK)
    y = H + 102
    d.text((16, y), ASK[n], font=F(18), fill=GREY)
    d.text((16, y + 28), "built: %.2f m high, %.2f m wide, %.2f m deep, %d tris, closed mesh: %s" %
           (r["height"], r["width_x"], r["depth_y"], r["tris"], "yes" if r["closed"] else "NO"), font=F(19, True), fill=INK)
    sl = r["side_slope_deg"]
    d.text((16, y + 58), "face angles (from flat ground): front %.0f, left %.0f, right %.0f, back %.0f deg" %
           (sl["front (-Y)"], sl["left (-X)"], sl["right (+X)"], r["back_slope_deg"] if n == "Rock_Tall" else sl["back (+Y)"]), font=F(18), fill=INK)
    t = r["top_area_m2"]
    d.text((16, y + 86), TOP[n], font=F(18), fill=INK)
    d.text((16, y + 112), "top area: %.1f m2 under 30 deg, %.1f m2 at 30-45 deg, %.1f m2 at 45-50 deg" %
           (t["up_to_30"], t["d30_45"], t["d45_50"]), font=F(18), fill=GREY)
    S.save(os.path.join(OD, "%s_still.png" % n))

# profiles: front lineup + side of the tall rock
a = Image.open(os.path.join(OD, "_raw_lineup.png")).convert("RGB")
b = Image.open(os.path.join(OD, "_raw_tall_side.png")).convert("RGB")
W = max(a.width, b.width)
S = Image.new("RGB", (W, a.height + b.height + 150), BG); d = ImageDraw.Draw(S)
d.text((16, 12), "LD-ROCK-1 v01  profiles (orthographic, figure 1.8 m)", font=F(26, True), fill=INK)
S.paste(a, (0, 50))
for x, t in ((40, "1.8 m"), (420, "Waist %.2f m" % R["Rock_Waist"]["height"]), (790, "Mid %.2f m" % R["Rock_Mid"]["height"]),
             (1240, "Tall %.2f m" % R["Rock_Tall"]["height"])):
    d.text((x, 50 + a.height - 40), t, font=F(18, True), fill=(250, 250, 250))
d.text((16, 50 + a.height + 8), "Front view (looking at the near-vertical faces).", font=F(18), fill=INK)
oy = 50 + a.height + 40
S.paste(b, (0, oy))
d.text((300, oy + 30), "front face %.0f deg (near-vertical)" % R["Rock_Tall"]["side_slope_deg"]["front (-Y)"], font=F(18, True), fill=(250, 250, 250))
d.text((690, oy + 250), "back face %.0f deg: hands-on-ground slope" % R["Rock_Tall"]["back_slope_deg"], font=F(18, True), fill=(250, 250, 250))
d.text((16, oy + b.height + 8), "Rock_Tall from the side: front on the left, the 45 deg slope on the right.", font=F(18), fill=INK)
S.save(os.path.join(OD, "Rocks_v01_profiles.png"))
print("ok")
