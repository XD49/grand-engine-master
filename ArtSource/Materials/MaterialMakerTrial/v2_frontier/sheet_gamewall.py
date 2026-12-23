# python sheet_gamewall.py <blender renders> <relit stills> <coder's stills> <out folder>   Phone pages for ART-MM-2.
import sys, os
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__)); G, L, C, O = sys.argv[1:5]; sys.argv = ["x", G, O]; __file__ = HERE+"/sheet_frontier.py"; exec(open(HERE+"/sheet_frontier.py").read().split('page("ART-MM-1b_1')[0])
_pic = pic
def pic(p):                                                            # also (full path, crop), or a ready picture
    if isinstance(p, Image.Image): return p
    return Image.open(p[0]).convert("RGB").crop(p[1]) if isinstance(p, tuple) and "/" in p[0] else _pic(p)
cr = (0, 130, 1280, 580); T4 = ("04_blizzard", (0, 270, 1100, 650)); T2 = ("02_outpost", (680, 500, 1100, 715)); g = lambda n, c=cr: (f"{G}/{n}.png", c); l = lambda n: (f"{L}/{n}.png", cr); u = lambda n: (f"{C}/{n}.jpg", cr); close = (0, 0, 860, 720)
page("ART-MM-2_1_Day", "Plate and post by day", [("Target", [("Mood picture 04", T4)]), ("First version, dry", [("Real picture from the game", u("day_3m_dry"))]), ("New, dry", [("Estimate in the game's light", l("Dry_day"))]), ("New, dry, twice the light on the wall", [("Estimate. My recommendation: needs a lighting change", l("Dry_day_x2"))]),
    ("First version, frosted", [("Real picture from the game", u("day_3m_frosted"))]), ("New, frosted", [("Estimate in the game's light", l("Frosted_day"))]), ("New, frosted, twice the light on the wall", [("Estimate. Needs a lighting change", l("Frosted_day_x2"))])])
page("ART-MM-2_2_Night", "Plate and post by one fire", [("Target", [("Mood picture 02", T2)]), ("First version, in the game", [("Real picture from the game", u("night_3m_dry"))]), ("First version, in Blender", [("To compare with the next ones", g("oldDry_3m_night"))]), ("New, dry", [("Blender", g("newDry_3m_night"))]), ("New, frosted", [("Blender", g("newFrosted_3m_night"))]),
    ("Close, by the fire, 1.9 m away", [("First version", g("oldDry_right_night", close)), ("New, dry", g("newDry_right_night", close))]), ("Close, by the fire", [("New, frosted", g("newFrosted_right_night", close)), ("New, dry, by day (Blender's light)", g("newDry_right_day", close))]), ("15 m away, night, enlarged", [("First version", g("oldDry_15m_night", (240, 260, 1040, 560))), ("New, dry", g("newDry_15m_night", (240, 260, 1040, 560)))])])
def scale(folder, plate, post):                                        # flat front view with a 1.8 m figure and a metre rule
    k = 1092/7.2; im = Image.new("RGB", (1092, 400), (150, 156, 164)); q = lambda n: Image.open(f"{G}/bake/{n}_colour.png").convert("RGB"); X = lambda m: int((m+3.6)*k); Y = lambda m: int(365-m*k)
    w = q(plate+"_wall"); im.paste(w.resize((int(5.6*k), int(1.875*k))), (X(-2.8), Y(1.875))); [im.paste(q(f"{plate}_post{i}").resize((int(.5*k), int(2*k))), (X(x-.25), Y(2))) for i, x in enumerate((-3, 3))]
    d = ImageDraw.Draw(im); f = (225, 150, 90); e = lambda x, y, w, h: d.ellipse((X(x-w/2), Y(y+h/2), X(x+w/2), Y(y-h/2)), fill=f); e(0, 1.67, .2, .26); e(0, 1.2, .40, .66); e(-.1, .46, .17, .92); e(.1, .46, .17, .92); e(-.25, 1.12, .12, .66); e(.25, 1.12, .12, .66)
    for i in range(-3, 4): d.line((X(i), 366, X(i), 380), fill=(20, 20, 20), width=3); d.text((X(i)+5, 372), f"{i+3} m", font=F(20), fill=(20, 20, 20))
    return im
tx = lambda n: Image.open(f"{HERE}/128/{n}.png").convert("RGB").resize((540, 540), 0)
page("ART-MM-2_3_Scale_Post", "Scale, and the post", [("First version: small plates", [("0.6 to 1.0 m plates, bolts 3.7 cm. Orange figure is 1.8 m", scale(G, "oldDry", 0))]), ("New: fewer, larger plates", [("Top plate 1.6 x 1.0 m, bolts 4.6 cm. Posts have their own picture", scale(G, "newDry", 1))]),
    ("Post: three faces in one 128 px picture", [("Dry, colour", tx("IndustrialPost_Dry_colour")), ("Bumps", tx("IndustrialPost_Dry_normal"))]), ("Plate, 128 px", [("Dry, colour", tx("IndustrialPlate_Dry_colour")), ("Bumps", tx("IndustrialPlate_Dry_normal"))]), ("Frosted, 128 px", [("Plate", tx("IndustrialPlate_Frosted_colour")), ("Post", tx("IndustrialPost_Frosted_colour"))])])
