"""Rite icons v02 (dark bronze, Art ch7 §3 values: the Ancients' metal; brass only on the lever grip and rubbed edges).
Rite icons v01 for world-book ch3 card 8: Feed, Climb, Rev, Shift, Ship, Stop in time. 2D only (Pillow), no GPU, no Codex.
Each glyph is drawn on a 32 x 32 pixel grid (no anti-aliasing), from engine-part shapes only (no figures, no faces).
Two styles: A line on steel (the hotbar family), B carved boss (cast iron + brass, the D1 look).
Outputs (exit if they exist):
  reports/board/img/UI Designer - Rite icons options v02.png   (both styles, x4 / hotbar x2 / x1 check)
  reports/board/img/UI Designer - Rite icons page v02.png       (16:9 card picture, style B, for GM's ch3 card 8)
  reports/board/img/rite-icons/rite_<name>_<A|B>_32.png         (the 32 px masters)
"""
import math
import os
import sys

from PIL import Image, ImageDraw, ImageFilter

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wbps2 import PAL, font  # noqa: E402
PAL = dict(PAL, bronze=(0x6E, 0x52, 0x36), bronze_d=(0x5A, 0x42, 0x30), worn=(0x86, 0x67, 0x3F), rubbed=(0xB0, 0x8A, 0x48))

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "reports", "board", "img")
N = 32


def blank():
    return Image.new("L", (N, N), 0), Image.new("L", (N, N), 0)


def g_feed():
    m, a = blank()
    d, e = ImageDraw.Draw(m), ImageDraw.Draw(a)
    d.polygon([(5, 15), (26, 15), (20, 24), (11, 24)], fill=255)      # the tray / hopper mouth
    d.rectangle([12, 24, 19, 27], fill=255)                            # its throat
    d.rectangle([4, 14, 27, 15], fill=255)                             # rim
    e.rectangle([13, 5, 18, 10], fill=255)                             # a lump of fuel dropping in
    d.rectangle([15, 11, 16, 12], fill=255)                            # drop mark
    return m, a


def g_climb():
    m, a = blank()
    d, e = ImageDraw.Draw(m), ImageDraw.Draw(a)
    for i in range(4):                                                 # four steps = four strokes
        x0, y0 = 4 + i * 6, 24 - i * 5
        d.rectangle([x0, y0, 27, 27], fill=255)
        d.rectangle([x0 + 1, y0 + 2, x0 + 2, y0 + 2], fill=0)          # tick-ring mark cut on each step edge
    e.rectangle([24, 6, 27, 8], fill=255)                              # the top: the Pulpit's lit edge
    return m, a


def dial(d, c=(16, 22), r=11, w=3):
    d.arc([c[0] - r, c[1] - r, c[0] + r, c[1] + r], 180, 360, fill=255, width=w)
    d.rectangle([3, 22, 28, 24], fill=255)                             # the base bar of the gauge


def needle(e, ang, c=(16, 22), ln=10):
    x = c[0] + ln * math.cos(math.radians(ang)); y = c[1] - ln * math.sin(math.radians(ang))
    e.line([c, (round(x), round(y))], fill=255, width=2)
    e.rectangle([c[0] - 2, c[1] - 2, c[0] + 1, c[1] + 1], fill=255)


def g_rev():
    m, a = blank()
    d, e = ImageDraw.Draw(m), ImageDraw.Draw(a)
    dial(d)
    needle(e, 95)
    for x, y in [(21, 9), (24, 12)]:                                   # swing marks: the needle is climbing
        d.rectangle([x, y, x + 1, y + 1], fill=255)
    d.rectangle([5, 26, 26, 27], fill=0)
    return m, a


def cog(d, cx, cy, r, teeth, w=2):
    for k in range(teeth):
        t = 2 * math.pi * k / teeth
        x, y = cx + (r + 1) * math.cos(t), cy + (r + 1) * math.sin(t)
        d.rectangle([round(x) - 1, round(y) - 1, round(x) + 1, round(y) + 1], fill=255)
    d.ellipse([cx - r, cy - r, cx + r, cy + r], fill=255)
    d.ellipse([cx - 1, cy - 1, cx + 1, cy + 1], fill=0)


def g_shift():
    m, a = blank()
    d, e = ImageDraw.Draw(m), ImageDraw.Draw(a)
    cog(d, 11, 18, 7, 8)                                               # the big gear
    cog(e, 22, 9, 4, 6)                                                # the next gear up (accent)
    d.ellipse([10, 17, 12, 19], fill=0)
    return m, a


def g_ship():
    m, a = blank()
    d, e = ImageDraw.Draw(m), ImageDraw.Draw(a)
    c = (8, 25)                                                        # the pivot, low left
    d.pieslice([c[0] - 17, c[1] - 17, c[0] + 17, c[1] + 17], 272, 340, fill=255)   # the toothed quadrant plate
    d.pieslice([c[0] - 11, c[1] - 11, c[0] + 11, c[1] + 11], 260, 350, fill=0)
    for k in range(5):                                                 # teeth cut in its outer edge
        t = math.radians(-84 + k * 13)
        x, y = c[0] + 17 * math.cos(t), c[1] + 17 * math.sin(t)
        d.rectangle([round(x) - 1, round(y) - 1, round(x), round(y)], fill=0)
    d.line([c, (25, 23)], fill=255, width=3)                           # the lever, pulled down past the last tooth
    d.ellipse([c[0] - 4, c[1] - 4, c[0] + 4, c[1] + 4], fill=255)
    d.rectangle([2, 27, 15, 29], fill=255)                             # its floor boss
    e.ellipse([23, 19, 29, 25], fill=255)                              # the grip (accent)
    return m, a


def g_stop():
    m, a = blank()
    d, e = ImageDraw.Draw(m), ImageDraw.Draw(a)
    dial(d)
    needle(d, 52)                                                      # stopped just short of the red
    red = Image.new("L", (N, N), 0)
    ImageDraw.Draw(red).arc([5, 11, 27, 33], 312, 360, fill=255, width=4)
    d.rectangle([22, 10, 23, 13], fill=255)                            # the stop peg
    return m, red


GLYPHS = [("feed", "Feed", g_feed, "white"), ("climb", "Climb", g_climb, "white"), ("rev", "Rev", g_rev, "white"),
          ("shift", "Shift", g_shift, "worn"), ("ship", "Ship", g_ship, "brass"), ("stop", "Stop in time", g_stop, "red")]


def style_a(m, a, acc):
    """Line on steel: the hotbar tile, bone outline of the shape, accent filled."""
    t = Image.new("RGB", (N, N), PAL["paint"])
    d = ImageDraw.Draw(t)
    d.rectangle([0, 0, N - 1, N - 1], outline=PAL["ink"])
    d.line([(1, 1), (N - 2, 1)], fill=PAL["edge_l"])
    er = m.filter(ImageFilter.MinFilter(5))
    line = Image.eval(Image.merge("L", [m]), lambda v: v)
    line = Image.composite(m, Image.new("L", (N, N), 0), Image.eval(er, lambda v: 255 - v))
    t.paste(PAL["ink"], (1, 1), line.crop((0, 0, N - 1, N - 1)))
    t.paste(PAL["bone"], (0, 0), line)
    t.paste(PAL["ink"], (1, 1), a.crop((0, 0, N - 1, N - 1)))
    t.paste(PAL[acc], (0, 0), a)
    return t


def style_b(m, a, acc):
    """Carved boss: a round cast-iron boss, the shape filled brass with a bone top edge and an ink cut below."""
    t = Image.new("RGB", (N, N), PAL["ink"])
    d = ImageDraw.Draw(t)
    d.ellipse([0, 0, N - 1, N - 1], fill=PAL["shadow"], outline=PAL["lo"])
    d.arc([1, 1, N - 2, N - 2], 200, 290, fill=PAL["edge_l"], width=1)
    for x, y in [(15, 1), (15, 29), (1, 15), (29, 15)]:
        d.rectangle([x, y, x + 1, y + 1], fill=PAL["bronze_d"])
    full = Image.eval(m, lambda v: v)
    sh = Image.new("L", (N, N), 0); sh.paste(full, (1, 1)); sh.paste(a, (1, 1), a)
    t.paste(PAL["ink"], (0, 0), sh)
    t.paste(PAL["bronze"], (0, 0), m)
    top = Image.new("L", (N, N), 0); top.paste(m, (0, 1))
    edge = Image.composite(m, Image.new("L", (N, N), 0), Image.eval(top, lambda v: 255 - v))
    t.paste(PAL["rubbed"], (0, 0), edge)                # the rubbed top edge: the only brass on the shape
    t.paste(PAL[acc], (0, 0), a)
    return t


def up(im, k):
    return im.resize((im.width * k, im.height * k), Image.NEAREST)


def main():
    o1 = os.path.join(OUT, "UI Designer - Rite icons options v02.png")
    o2 = os.path.join(OUT, "UI Designer - Rite icons page v02.png")
    if os.path.exists(o1) or os.path.exists(o2):
        sys.exit("exists")
    os.makedirs(os.path.join(OUT, "rite-icons-v02"), exist_ok=True)
    icons = {}
    for key, name, fn, acc in GLYPHS:
        m, a = fn()
        icons[key] = (style_a(m, a, acc), style_b(m, a, acc))
        icons[key][0].save(os.path.join(OUT, "rite-icons-v02", "rite_%s_A_32.png" % key))
        icons[key][1].save(os.path.join(OUT, "rite-icons-v02", "rite_%s_B_32.png" % key))
    fh, fb, fs = font("bc", 40), font("bc", 26), font("bcs", 20)

    # options sheet
    W, H = 1920, 1080
    s = Image.new("RGB", (W, H), PAL["ink"]); d = ImageDraw.Draw(s)
    d.text((40, 26), "The rite in six icons (world-book ch3, card 8): two styles, v02 dark bronze, PROPOSED", font=fh, fill=PAL["bone"])
    d.text((40, 76), "32 x 32 pixel grid, no anti-aliasing, HUD palette. Engine parts only: tray, steps, gauge, gears, lever, redline. Red only on \"Stop in time\" (the red zone is danger).",
           font=fs, fill=PAL["bone_d"])
    for r, (lab, sub) in enumerate([("A  Line on steel", "the hotbar family: bone outline on a flat steel tile"),
                                    ("B  Carved boss (pick)", "cast iron + dark bronze, brass only on rubbed edges and the lever grip (look rule 12-03)")]):
        y = 130 + r * 450
        d.text((40, y), lab, font=fb, fill=PAL["brass"]); d.text((40, y + 34), sub, font=fs, fill=PAL["bone_d"])
        for i, (key, name, _, _) in enumerate(GLYPHS):
            x = 40 + i * 300
            s.paste(up(icons[key][r], 6), (x, y + 74))
            d.text((x, y + 74 + 196), name, font=fb, fill=PAL["bone"])
        # hotbar size (x2 on the 960 grid = 64 px at 1080p) and the x1 check
        hx, hy = 1250, y + 380
        d.text((40, hy + 8), "hotbar size (x2 = 64 px at 1080p)  ·  x1 check (32 px)", font=fs, fill=PAL["bone_d"])
        for i, (key, _, _, _) in enumerate(GLYPHS):
            s.paste(up(icons[key][r], 2), (560 + i * 72, hy - 12))
            s.paste(icons[key][r], (hx + 120 + i * 40, hy + 4))
    s.save(o1)

    # page picture (16:9), style B
    p = Image.new("RGB", (W, H), PAL["ink"]); d = ImageDraw.Draw(p)
    big = font("bc", 44)
    for i, (key, name, _, _) in enumerate(GLYPHS):
        x = 90 + i * 300
        p.paste(up(icons[key][1], 8), (x, 330))
        w = d.textlength(name + ".", font=big)
        d.text((x + 128 - w / 2, 610), name + ".", font=big, fill=PAL["bone"])
        if i < 5:
            d.rectangle([x + 268, 456, x + 282, 460], fill=PAL["brass_d"])
    p.save(o2)
    print("wrote", o1, o2)


if __name__ == "__main__":
    main()
