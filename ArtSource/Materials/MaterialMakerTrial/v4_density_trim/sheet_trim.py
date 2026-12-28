# pages for ART-MM-4.  python sheet_trim.py <density renders> <trim renders> <out folder> <render_64 renders>
import sys, os
from PIL import Image, ImageDraw, ImageFont
D, T, O, X = sys.argv[1:5]; G = 10; ME = os.path.dirname(os.path.abspath(__file__))
f = lambda s: ImageFont.truetype("C:/Windows/Fonts/segoeui.ttf", s)
def page(name, title, rows, w):                                        # rows = [(heading, [(caption, picture)...])], every picture w wide
    done = []; h = 90
    for t, ps in rows: ps = [(c, p.resize((w, round(p.height*w/p.width)), Image.LANCZOS if p.width > w else 0) if p.width != w else p) for c, p in ps]; done.append((t, ps)); h += 52+36+max(p.height for c, p in ps)+18
    n = max(len(p) for t, p in done); W = Image.new("RGB", (n*(w+G)+G, h), (24, 26, 29)); d = ImageDraw.Draw(W); d.text((G+4, 18), title, (240, 240, 240), f(40)); y = 90
    for t, ps in done:
        d.text((G+4, y), t, (230, 190, 130), f(30)); y += 52
        for i, (c, p) in enumerate(ps): d.text((G+i*(w+G)+4, y), c, (200, 204, 210), f(22)); W.paste(p, (G+i*(w+G), y+36))
        y += 36+max(p.height for c, p in ps)+18
    W.save(f"{O}/{name}.png"); print(name, W.size)
d = lambda n: Image.open(f"{D}/{n}.png").convert("RGB"); t = lambda n: Image.open(f"{T}/{n}.png").convert("RGB")
for i, (k, n) in enumerate((("Steel", "Steel plate"), ("Wood", "Wood wall"), ("Stone", "Stone wall"))):
    L = lambda s: [(f"{r} px per metre"+(" (today)" if r == 80 else ""), d(f"{k}_{r}_{s}")) for r in (40, 80, 160)]
    page(f"ART-MM-4_{i+1}_Density_{k}", n+": 40, 80, 160 pixels per metre", [("3 m away, day", L("3_day")), ("3 m, night, firelight", L("3_night")), ("10 m, day", L("10_day")), ("10 m, night", L("10_night")), ("25 m, day (shown at 2x)", L("25_day")), ("25 m, night (shown at 2x)", L("25_night")),
        ("3 m, day, hard square pixels (point-sampled)", [(f"{r} px per metre", d(f"{k}_{r}pt_3_day")) for r in (40, 80, 160)])], 640)
K = ("Steel", "Wood", "Stone")
page("ART-MM-4_4_Edges_Before_After", "Wall edges: today, new texture only, texture + trim models", [(f"{k}, {l}", [(c, t(f"{k}_{h}_front_{l}")) for c, h in (("Today", "before"), ("New texture only", "texture"), ("New texture + trim models", "after"))]) for k in K for l in ("day", "night")], 800)
page("ART-MM-4_5_Ends_Corners_Snow_Heights", "Ends, corners, snow and 1, 2, 3 m walls", [(h, [(k, t(f"{k}_{n}")) for k in K]) for h, n in (("End, today", "before_end_day"), ("End, with trim", "after_end_day"), ("End, with snow", "snow_end_day"), ("Snow, night", "snow_front_night"), ("Corner, day", "corner_day"), ("Corner, night", "corner_night"), ("1, 2 and 3 m high", "heights_day"))], 640)
tx = lambda n: Image.open(f"{ME}/tex/{n}_colour.png").convert("RGB")
page("ART-MM-4_6_Textures", "The new textures, 128 px for 2 x 2 m, dry", [(k, [(c, tx(n+"_Dry")) for c, n in zip(("Wall", "Post", "Trim"), v)]) for k, v in (("Steel", ("PlateGrid", "PostGrid", "TrimSteel")), ("Wood", ("WoodGrid", "BarkGrid", "TrimWood")), ("Stone", ("StoneGrid", "ColumnGrid", "TrimStone")))], 512)
x = lambda n: Image.open(f"{X}/{n}.png").convert("RGB")
for i, (k, n, c) in enumerate((("Steel", "Steel plate", "plates"), ("Wood", "Wood wall", "sticks"), ("Stone", "Stone wall", "blocks"))):
    L = lambda s: [(q, x(f"{k}_{r}_{s}")) for q, r in (("80 px per metre (today)", "80"), ("64, today's layout: only density changes", "64"), (f"ART'S PICK: 64, {c} fitted to the 1 m grid", "pick"))]
    page(f"ART-MM-4_{i+7}_Pick_64_{k}", n+": 64 beside 80. Art's pick is 64 px per metre", [("3 m away, day", L("3_day")), ("3 m, night, firelight", L("3_night")), ("10 m, day", L("10_day")), ("10 m, night", L("10_night")), ("25 m, day (shown at 2x)", L("25_day")), ("25 m, night (shown at 2x)", L("25_night"))], 640)
page("ART-MM-4_10_Rope_And_Long_Stone_Wall", "Fixes: rope by day, stone seam piece on a 12 m wall", [("Rope, close", [("Day", x("rope_close_day")), ("Night, firelight", x("rope_close_night"))]), ("Rope, 3 m", [("Day", x("rope_3m_day")), ("Night, firelight", x("rope_3m_night"))])]+
    [(h, [("Day", x(f"seam_{n}_front_day")), ("Night, firelight", x(f"seam_{n}_front_night"))]) for h, n in (("Stone, seam piece every 4 m (Art's pick)", "4m"), ("Stone, no seam piece", "none"), ("Stone, seam piece at every 1 m joint: too busy", "1m"))]+[("Along the wall, day", [("Every 4 m", x("seam_4m_along_day")), ("Every 1 m", x("seam_1m_along_day"))])], 960)
