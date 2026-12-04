"""World Book ch1 picture 3 v03: "Old and new never mix" (three materials). 2D only (Pillow), no GPU.

v03 (v01 and v02 kept): the Master's yellow/black band as in v01 (director 12-03: the stripe stays), and the Ancients'
metal is stone and dark bronze, not brass (the metal order: stone and iron, then dark bronze, brass only where hands wear it).
Output: reports/board/img/Art - WB ch1 three materials v03.png (skips if it exists).
"""
import math
import os
import random

from PIL import Image, ImageDraw, ImageFilter, ImageFont

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
IMG = os.path.join(ROOT, "reports", "board", "img")
TEX = os.path.join(ROOT, "ArtSource", "Concept", "T19_Calib", "tex", "v11")
F = lambda s, b=False: ImageFont.truetype("arialbd.ttf" if b else "arial.ttf", s)
hx = lambda h: tuple(int(h.lstrip("#")[i:i + 2], 16) for i in (0, 2, 4))
mix = lambda a, b, t: tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
BG, WHITE, GREY, ORANGE, BLUE = (34, 34, 36), (236, 236, 236), (160, 160, 160), (242, 166, 70), (120, 200, 255)
GOOD, BAD = (94, 209, 106), (230, 90, 70)


def out(name):
    p = os.path.join(IMG, name)
    if os.path.exists(p):
        print("exists, skipped:", name)
        return None
    return p


def chip(d, x, y, text, col):
    w = d.textlength(text, font=F(18, True)) + 20
    d.rounded_rectangle((x, y, x + w, y + 30), radius=6, fill=col)
    d.text((x + 10, y + 5), text, font=F(18, True), fill=(24, 24, 26))
    return x + w + 10

# ---------------------------------------------------------------- 3. three materials (yes / no)
def tile(name, size):
    t = Image.open(os.path.join(TEX, name)).convert("RGB")
    t = t.crop((0, 0, min(t.width, 128), min(t.height, 128)))
    return t.resize((size, size), Image.NEAREST)


def tint(im, col, a):
    return Image.blend(im, Image.new("RGB", im.size, col), a)


def three_materials():
    p = out("Art - WB ch1 three materials v03.png")
    if not p:
        return
    W, H = 1200, 1000
    img = Image.new("RGB", (W, H), BG)
    d = ImageDraw.Draw(img)
    d.text((24, 18), "Old and new never mix", font=F(34, True), fill=WHITE)
    d.text((24, 60), "Real game tiles (128 px per metre, 16 colours, hard pixels). Each family keeps to its own parts.", font=F(18), fill=GREY)
    chip(d, W - 140, 22, "Locked", (200, 200, 200))
    cols = [("ANCIENT", "stone + dark bronze", "huge and plain"), ("THE MASTER'S (yours)", "bolted steel", "small and busy"),
            ("THEIRS (raiders)", "scrap + rust", "spikes, lopsided")]
    CW, SZ, Y = 370, 300, 110
    stone = tile("P_stone_albedo.png", SZ)
    steel = tile("P_steel_albedo.png", SZ)
    scrap = tile("P_scrap_albedo.png", SZ)
    for i, (t, m, sub) in enumerate(cols):
        x = 24 + i * (CW + 21)
        d.text((x, Y), t, font=F(22, True), fill=ORANGE if i != 1 else hx("#F2B226"))
        d.text((x, Y + 30), m + ": " + sub, font=F(17), fill=GREY)
        y = Y + 64
        if i == 0:
            img.paste(stone.crop((0, 0, SZ, 200)), (x, y))
            # dark bronze band (flat, in a 16-colour dither: no bronze tile yet)
            band = Image.new("RGB", (SZ // 4, 100 // 4), hx("#6E5236"))
            bd = ImageDraw.Draw(band)
            rnd = random.Random(3)
            for _ in range(160):
                bd.point((rnd.randrange(band.width), rnd.randrange(band.height)), fill=rnd.choice([hx("#5A4230"), hx("#86673F"), hx("#4A3626")]))
            img.paste(band.resize((SZ, 100), Image.NEAREST), (x, y + 200))
            d.text((x + 8, y + 206), "dark bronze (flat, tile not made yet)", font=F(14), fill=(225, 210, 190))
        elif i == 1:
            img.paste(steel, (x, y))
            # the Master's yellow/black band (the stripe stays, director 12-03), as v01
            for k in range(0, SZ, 30):
                d.polygon([(x + k, y + 230), (x + k + 15, y + 230), (x + k + 30, y + 250), (x + k + 15, y + 250)], fill=(24, 24, 24))
            d.rectangle((x, y + 230, x + SZ, y + 250), outline=hx("#F2B226"))
            for k in range(0, SZ, 30):
                d.rectangle((x + k + 15, y + 230, x + k + 30, y + 250), fill=hx("#F2B226"))
            for bx in range(20, SZ, 70):
                for by in (20, 200):
                    d.rectangle((x + bx, y + by, x + bx + 8, y + by + 8), fill=hx("#8E9199"))
        else:
            img.paste(tint(scrap, hx("#6A2E28"), 0.35), (x, y))
            for k in range(5):
                sx = x + 20 + k * 58
                d.polygon([(sx, y + 34), (sx + 16, y + 6), (sx + 30, y + 34)], fill=hx("#4A2620"))
            d.polygon([(x + SZ - 70, y + 40), (x + SZ, y + 20), (x + SZ, y + 110), (x + SZ - 60, y + 90)], fill=hx("#4E5A6E"))
        d.rectangle((x, y, x + SZ, y + SZ), outline=(18, 18, 18), width=2)
        d.text((x, y + SZ + 10), "YES", font=F(22, True), fill=GOOD)
    # the NO row
    Y2 = 560
    d.line((24, Y2 - 14, W - 24, Y2 - 14), fill=(70, 70, 74), width=2)
    d.text((24, Y2), "NO: never mixed on one part", font=F(26, True), fill=BAD)
    nos = [("steel carved into stone", "steel is bolted onto stone,\nwith a yellow/black band at the join"),
           ("bronze on the Master's builds", "the Master never uses\nthe Ancients' bronze"),
           ("clean steel on a raider", "raiders use only scrap\nand stolen parts")]
    SS = 200
    for i, (t, why) in enumerate(nos):
        x = 24 + i * (CW + 21)
        y = Y2 + 46
        if i == 0:
            img.paste(stone.resize((SS, SS), Image.NEAREST), (x, y))
            img.paste(steel.crop((0, 0, 120, 80)), (x + 50, y + 70))       # inlaid, no band, no bolts
        elif i == 1:
            img.paste(steel.resize((SS, SS), Image.NEAREST), (x, y))
            d.rectangle((x, y + 150, x + SS, y + 180), fill=hx("#6E5236"))
        else:
            img.paste(tint(scrap, hx("#6A2E28"), 0.35).resize((SS, SS), Image.NEAREST), (x, y))
            img.paste(steel.crop((0, 0, 110, 110)), (x + 60, y + 60))
        d.line((x + 10, y + 10, x + SS - 10, y + SS - 10), fill=BAD, width=8)
        d.line((x + SS - 10, y + 10, x + 10, y + SS - 10), fill=BAD, width=8)
        d.text((x, y + SS + 10), t, font=F(20, True), fill=WHITE)
        d.multiline_text((x, y + SS + 38), why, font=F(16), fill=GREY, spacing=3)
    d.text((24, H - 40), "Tiles: PS2 calibration v11 (stone, forged steel, scrap). Bronze and blued steel tiles are still 'new' on the material set. v03: the Ancients' metal is dark bronze, not brass.",
           font=F(15), fill=GREY)
    img.save(p)
    print("wrote", p, img.size)



three_materials()
