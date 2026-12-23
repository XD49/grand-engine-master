# Phone-readable pages, mood picture beside the render.  python sheet_frontier.py <renders> <out folder>
import sys, os
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; F = lambda s, b=0: ImageFont.truetype("C:/Windows/Fonts/"+("arialbd.ttf" if b else "arial.ttf"), s); w = 540; W = w*2+12
MOOD = os.path.dirname(os.path.abspath(__file__))+"/../../../../reports/explore/world/frontier_v01/"
def pic(p):                                                            # a render name, or (mood picture, crop box)
    return (Image.open(MOOD+p[0]+".jpg").crop(p[1]) if isinstance(p, tuple) else Image.open(f"{R}/{p}.png")).convert("RGB")
def page(name, title, rows):
    ims = [(t, [(l, pic(p)) for l, p in cells]) for t, cells in rows]; hs = [80+int((W if len(c) == 1 else w)*c[0][1].height/c[0][1].width)+18 for _, c in ims]
    S = Image.new("RGB", (W, 100+sum(hs)), (24, 26, 29)); d = ImageDraw.Draw(S); d.text((16, 24), title, font=F(42, 1), fill=(240, 240, 240)); y = 100
    for (t, c), h in zip(ims, hs):
        d.text((16, y+4), t, font=F(30, 1), fill=(255, 205, 130)); cw = W if len(c) == 1 else w
        for i, (l, im) in enumerate(c): d.text((i*(w+12)+16, y+44), l, font=F(24), fill=(215, 218, 222)); S.paste(im.resize((cw, h-98), Image.LANCZOS), (i*(w+12), y+80))
        y += h
    S.save(f"{O}/{name}.png")
FIRE = ("02_outpost", (700, 480, 1100, 880)); SNOW = ("04_blizzard", (150, 330, 510, 690)); WALL = ("03_siren_board", (830, 60, 1100, 330)); BOX = ("03_siren_board", (430, 580, 750, 900))
page("ART-MM-1b_1_Wall", "Old industrial plate on a wall", [
    ("Night, one fire", [("Target: mood picture 02", ("02_outpost", (680, 500, 1100, 762)))]), ("Dry plate, 128 px, one fire", [("Material Maker, wall 6.4 x 3.2 m, 5 m away", "wall_Dry_night")]), ("Frosted plate, 128 px, one fire", [("Material Maker", "wall_Frosted_night")]),
    ("Cold day fog", [("Target: mood picture 04", ("04_blizzard", (0, 380, 640, 780)))]), ("Dry plate, day fog", [("Material Maker", "wall_Dry_day")]), ("Frosted plate, day fog", [("Material Maker", "wall_Frosted_day")])])
for i, prop, title in ((2, "CF_Locker_Standing", "Locker"), (3, "CF_AmmoCase_Closed", "Ammo case")):
    p = lambda t, v: f"{prop}_{t}_{v}"
    page(f"ART-MM-1b_{i}_{title.replace(' ', '')}", f"{title}: Frontier look", [
        ("Night, one fire", [("Target: mood picture 02", FIRE), ("Material Maker, frosted", p("frost", "close_night"))]), ("Night, one fire", [("Now (our paint script)", p("cur", "close_night")), ("Material Maker, dry", p("dry", "close_night"))]),
        ("Cold day fog", [("Target: mood picture 04", SNOW), ("Material Maker, frosted", p("frost", "close_day"))]), ("Cold day fog", [("Now (our paint script)", p("cur", "close_day")), ("Material Maker, dry", p("dry", "close_day"))]),
        ("Metal close up", [("Target: mood picture 03", BOX), ("Material Maker, dry, 128 px", p("dry", "near_day"))]),
        ("Game distance, 15 m, night (enlarged 2.3x)", [("Now", p("cur", "far_night")), ("Material Maker, frosted", p("frost", "far_night"))]), ("Game distance, 15 m, day fog (enlarged 2.3x)", [("Now", p("cur", "far_day")), ("Material Maker, frosted", p("frost", "far_day"))]),
        ("Same graph, two sizes", [("Frosted, 128 px", p("frost", "near_day")), ("Frosted, 512 px (only to compare)", p("frost512", "near_day"))]), ("Scraped edges", [("Tile only", p("dryflat", "close_day")), ("Plus one edge picture per prop", p("dry", "close_day"))])])
