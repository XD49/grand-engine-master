"""Rite icons v03 (director: REVISE (a), 12-02): "The icon works with a square layout more, but I like the colour scheme of carved boss".
Square plates, carved-boss colours: cast iron, dark bronze shapes, brass only on the rubbed top edge and the Ship grip, red only on Stop in time.
Two square options: S1 riveted square (pick), S2 chamfered square. Glyphs are the v02 ones (same 32 px masks).
2D only, no GPU, no Codex. Outputs (exit if they exist):
  reports/board/img/UI Designer - Rite icons square options v03.png
  reports/board/img/UI Designer - Rite icons page v03.png      (16:9, S1)
  reports/board/img/rite-icons-v03/rite_<name>_<S1|S2>_32.png
"""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from rite_icons_v02 import GLYPHS, PAL, N, up, font  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "reports", "board", "img")
GRIP = (0xD8, 0xA2, 0x4A)          # Art ch7 §3: hand-worn brass, lever grips only


def carve(t, m, a, acc):
    """The carved-boss fill (same as v02 style B): ink cut below, dark bronze shape, rubbed top edge, accent."""
    sh = Image.new("L", (N, N), 0); sh.paste(m, (1, 1)); sh.paste(a, (1, 1), a)
    t.paste(PAL["ink"], (0, 0), sh)
    t.paste(PAL["bronze"], (0, 0), m)
    top = Image.new("L", (N, N), 0); top.paste(m, (0, 1))
    edge = Image.composite(m, Image.new("L", (N, N), 0), Image.eval(top, lambda v: 255 - v))
    t.paste(PAL["rubbed"], (0, 0), edge)
    t.paste(GRIP if acc == "brass" else PAL[acc], (0, 0), a)   # the Ship grip is world brass, not the HUD's yellow
    return t


def s1(m, a, acc):
    """Riveted square: a cast-iron square plate, bevel, four corner rivets."""
    t = Image.new("RGB", (N, N), PAL["shadow"])
    d = ImageDraw.Draw(t)
    d.rectangle([0, 0, N - 1, N - 1], outline=PAL["ink"])
    d.line([(1, 1), (N - 2, 1)], fill=PAL["edge_l"]); d.line([(1, 1), (1, N - 2)], fill=PAL["edge_l"])
    d.line([(1, N - 2), (N - 2, N - 2)], fill=PAL["lo"]); d.line([(N - 2, 1), (N - 2, N - 2)], fill=PAL["lo"])
    for x, y in [(2, 2), (N - 4, 2), (2, N - 4), (N - 4, N - 4)]:
        d.rectangle([x, y, x + 1, y + 1], fill=PAL["bronze_d"])
    return carve(t, m, a, acc)


def s2(m, a, acc):
    """Chamfered square: corners cut at 45 degrees, no rivets, a thin bronze inner line."""
    t = Image.new("RGB", (N, N), PAL["ink"])
    d = ImageDraw.Draw(t)
    c = 5
    poly = [(c, 0), (N - 1 - c, 0), (N - 1, c), (N - 1, N - 1 - c), (N - 1 - c, N - 1), (c, N - 1), (0, N - 1 - c), (0, c)]
    d.polygon(poly, fill=PAL["shadow"], outline=PAL["lo"])
    d.line([(c, 1), (N - 1 - c, 1)], fill=PAL["edge_l"])
    return carve(t, m, a, acc)


def main():
    o1 = os.path.join(OUT, "UI Designer - Rite icons square options v03.png")
    o2 = os.path.join(OUT, "UI Designer - Rite icons page v03.png")
    if os.path.exists(o1) or os.path.exists(o2):
        sys.exit("exists")
    os.makedirs(os.path.join(OUT, "rite-icons-v03"), exist_ok=True)
    icons = {}
    for key, name, fn, acc in GLYPHS:
        m, a = fn()
        icons[key] = (s1(m, a, acc), s2(m, a, acc))
        icons[key][0].save(os.path.join(OUT, "rite-icons-v03", "rite_%s_S1_32.png" % key))
        icons[key][1].save(os.path.join(OUT, "rite-icons-v03", "rite_%s_S2_32.png" % key))
    fh, fb, fs = font("bc", 40), font("bc", 26), font("bcs", 20)
    W, H = 1920, 1080
    s = Image.new("RGB", (W, H), PAL["ink"]); d = ImageDraw.Draw(s)
    d.text((40, 26), "The rite in six icons, v03: square layout, carved-boss colours (PROPOSED)", font=fh, fill=PAL["bone"])
    d.text((40, 76), "Your note: square works better, keep the carved boss colours. Dark bronze shapes, brass only on rubbed edges and the Ship grip, red only on \"Stop in time\".",
           font=fs, fill=PAL["bone_d"])
    for r, (lab, sub) in enumerate([("S1  Riveted square (pick)", "a cast-iron square plate with four corner rivets; tiles cleanly in a row or a grid"),
                                    ("S2  Chamfered square", "corners cut at 45 degrees, no rivets; a little softer, closer to the old round boss")]):
        y = 130 + r * 450
        d.text((40, y), lab, font=fb, fill=PAL["brass"] if r == 0 else PAL["bone"]); d.text((40, y + 34), sub, font=fs, fill=PAL["bone_d"])
        for i, (key, name, _, _) in enumerate(GLYPHS):
            x = 40 + i * 300
            s.paste(up(icons[key][r], 6), (x, y + 74))
            d.text((x, y + 74 + 196), name, font=fb, fill=PAL["bone"])
        hy = y + 380
        d.text((40, hy + 8), "hotbar size (x2 = 64 px at 1080p)  ·  x1 check (32 px)", font=fs, fill=PAL["bone_d"])
        for i, (key, _, _, _) in enumerate(GLYPHS):
            s.paste(up(icons[key][r], 2), (560 + i * 72, hy - 12))
            s.paste(icons[key][r], (1370 + i * 40, hy + 4))
    s.save(o1)
    p = Image.new("RGB", (W, H), PAL["ink"]); d = ImageDraw.Draw(p)
    big = font("bc", 44)
    for i, (key, name, _, _) in enumerate(GLYPHS):
        x = 90 + i * 300
        p.paste(up(icons[key][0], 8), (x, 330))
        w = d.textlength(name + ".", font=big)
        d.text((x + 128 - w / 2, 610), name + ".", font=big, fill=PAL["bone"])
        if i < 5:
            d.rectangle([x + 268, 456, x + 282, 460], fill=PAL["bronze_d"])
    p.save(o2)
    print("wrote", o1, o2)


if __name__ == "__main__":
    main()
