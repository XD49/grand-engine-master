"""Rivet colour check v01 (GM flag: D1 Cast plate paints brass rivets, but world brass is the Ancients' only).
Left: D1's real top-right corner (Codex base + UI pass), true size. Right: the same plate corner redrawn in three rivet colours.
Rivet = 5 x 5 grid px (as D1 paints it), shown x2 (true 1080p size) and x6 for reading. 2D only, no GPU, no Codex.
Output (exits if it exists): reports/board/img/UI Designer - D1 rivet colour check v01.png
"""
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wbps2 import PAL, font  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
IMG = os.path.join(ROOT, "reports", "board", "img")
OUT = os.path.join(IMG, "UI Designer - D1 rivet colour check v01.png")
H = lambda s: tuple(int(s[i:i + 2], 16) for i in (1, 3, 5))  # noqa: E731
OPTS = [  # (label, head, lit, shade)
    ("R1 Steel", H("#8E9199"), H("#B4B7BE"), H("#4C4F57")),
    ("R2 Dark bronze (pick)", H("#6E5236"), H("#86673F"), H("#5A4230")),
    ("R3 Copper", H("#7A4A2A"), H("#94603A"), H("#4E2E1A")),
]


def corner(head, lit, shade):
    """A 40 x 24 grid-px plate corner: ink outline, steel bevel, one 5 x 5 rivet with a lit pixel and a shade pixel."""
    t = Image.new("RGB", (40, 24), PAL["paint"])
    d = ImageDraw.Draw(t)
    d.rectangle([0, 0, 39, 23], outline=PAL["ink"])
    d.line([(1, 1), (38, 1)], fill=PAL["edge_l"]); d.line([(1, 1), (1, 22)], fill=PAL["edge_l"])
    d.text((11, 7), "FUEL", font=font("bcs", 12), fill=PAL["bone"])
    x, y = 3, 3                                    # 5 x 5 rivet as D1 paints it: ink ring, 3 x 3 head, lit and shade pixels
    d.rectangle([x, y, x + 4, y + 4], fill=PAL["ink"])
    d.rectangle([x + 1, y + 1, x + 3, y + 3], fill=head)
    d.point((x + 1, y + 1), fill=lit)
    d.point([(x + 3, y + 3), (x + 2, y + 3), (x + 3, y + 2)], fill=shade)
    return t


def main():
    if os.path.exists(OUT):
        sys.exit("exists: " + OUT)
    W, Hh, pad = 1180, 420, 20
    s = Image.new("RGB", (W, Hh), PAL["ink"]); d = ImageDraw.Draw(s)
    fb, fs = font("bc", 26), font("bcs", 18)
    d.text((pad, 12), "D1 rivets: brass breaks the look rule, so recolour them (PROPOSED)", font=fb, fill=PAL["bone"])
    d.text((pad, 46), "Top: x2 = true size at 1080p. Bottom: x6 to read the pixels. World brass stays the Ancients'; the HUD's yellow stays bars and selection.",
           font=fs, fill=PAL["bone_d"])
    d1 = Image.open(os.path.join(IMG, "UI Designer - Codex UI cast hud v01.png")).convert("RGB").crop((1324, 30, 1404, 78))
    s.paste(d1, (pad, 100)); s.paste(d1.resize((240, 144), Image.NEAREST), (pad, 160))
    d.text((pad, 320), "D1 as painted", font=fs, fill=PAL["bone_d"]); d.text((pad, 344), "brass rivets (out)", font=fs, fill=PAL["bone_d"])
    for i, (lab, head, lit, shade) in enumerate(OPTS):
        x = 300 + i * 290
        c = corner(head, lit, shade)
        s.paste(c.resize((80, 48), Image.NEAREST), (x, 100))
        s.paste(c.resize((240, 144), Image.NEAREST), (x, 160))
        d.text((x, 320), lab, font=fs, fill=PAL["brass"] if "pick" in lab else PAL["bone"])
        d.text((x, 344), "%s  %s  %s" % tuple("#%02X%02X%02X" % v for v in (head, lit, shade)), font=fs, fill=PAL["bone_d"])
    d.text((pad, 384), "D1 is final (director 12-03). R2 = the rivet already DECIDED on the rite icons. Inlays and corner caps go dark bronze too. D1 crop = Codex base + UI pass; corners hand-drawn.",
           font=fs, fill=PAL["bone_d"])
    s.save(OUT)
    print("wrote", OUT)


if __name__ == "__main__":
    main()
