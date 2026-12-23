# One tall page per prop, readable on a phone.  python sheet_mm.py <renders> <out folder>
import sys
from PIL import Image, ImageDraw, ImageFont
R, O = sys.argv[1:3]; F = lambda s, b=0: ImageFont.truetype("C:/Windows/Fonts/"+("arialbd.ttf" if b else "arial.ttf"), s); w = 540
for prop, title, mat in (("CF_AmmoCase_Closed", "Ammo case", "forged steel"), ("CF_Locker_Standing", "Locker", "hull plate")):
    rows = [("Close, daylight", "cur", "mm128", "close", "Now (painted by our script)", f"Material Maker, {mat} tile, 128 px"), ("Very close", "cur", "mm128", "near", "Now", "Material Maker, 128 px"),
            ("Game distance, 15 m, night, one fire (enlarged 2.3 times)", "cur", "mm128", "night", "Now", "Material Maker, 128 px"), ("Game distance, 15 m, day (enlarged 2.3 times)", "cur", "mm128", "day15", "Now", "Material Maker, 128 px"),
            ("Same graph, two sizes", "mm128", "mm512", "near", "128 px", "512 px (not our style, only to compare)"), ("Wear on the model's real edges", "mm128", "mm128e", "close", "Tile only: wear ignores the shape", "Tile plus edge picture baked from the model")]
    H = 100+len(rows)*(w+94)+2*676; S = Image.new("RGB", (w*2+12, H), (24, 26, 29)); d = ImageDraw.Draw(S); d.text((16, 24), f"{title}: now against Material Maker", font=F(42, 1), fill=(240, 240, 240)); y = 100
    for t, a, b, v, la, lb in rows:
        d.text((16, y+4), t, font=F(30, 1), fill=(255, 205, 130))
        for i, (k, l) in enumerate(((a, la), (b, lb))): S.paste(Image.open(f"{R}/{prop}_{k}_{v}.png").convert("RGB").resize((w, w), Image.LANCZOS), (i*(w+12), y+76)); d.text((i*(w+12)+16, y+44), l, font=F(24), fill=(215, 218, 222))
        y += w+94
    for t, v in ((f"The same {mat} tile on a flat wall, 5 m, day (no current version)", "wall_day"), ("The same wall at night, one fire", "wall_night")):
        d.text((16, y+4), t, font=F(27, 1), fill=(255, 205, 130)); S.paste(Image.open(f"{R}/{prop}_{v}.png").convert("RGB").resize((1092, 627), Image.LANCZOS), (0, y+44)); y += 676
    S.save(f"{O}/ART-MM-1_{prop}.png")
