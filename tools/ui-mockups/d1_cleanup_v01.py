"""D1 clean-up v01: before/after of the D1 Cast plate brass clean-up, for the director's card (Office Lead, 2026-12-03).
D1 Cast plate is final (director, of-ui-codex-mix). D1 painted brass where the look rule keeps brass for the Ancients. After:
  rivets            -> R1 steel (DECIDED): #4C4F57 / #8E9199 / #B4B7BE
  caps, inlays, border, divider -> dark bronze #5A4230 / #6E5236, wear #8E7352 (Art)
  field labels      -> bone dim #B0A896
  Log red corner    -> dropped (frame iron); red is danger only
  kept in #F2B226   -> bars, gauge arc, selected tab / tile / list frame, icon accents (the Master's HUD accent)
Recolour by pixel colour inside hand-set boxes on the D1 images (Codex base + UI pass). True 1080p size, no scaling.
2D only, no GPU, no Codex. Output (exits if it exists): reports/board/img/UI Designer - D1 clean-up v01.png
"""
import math
import os
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wbps2 import PAL, font  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
IMG = os.path.join(ROOT, "reports", "board", "img")
OUT = os.path.join(IMG, "UI Designer - D1 clean-up v01.png")
H = lambda s: tuple(int(s[i:i + 2], 16) for i in (1, 3, 5))  # noqa: E731
RAMP = {
    "steel": [H("#4C4F57"), H("#8E9199"), H("#B4B7BE")],
    "bronze": [H("#5A4230"), H("#6E5236"), H("#8E7352")],
    "bone": [H("#6E685C"), H("#8F887A"), H("#B0A896")],
    "iron": [H("#22252A"), H("#2E3136"), H("#3E434A")],
}


def lum(c):
    return 0.3 * c[0] + 0.59 * c[1] + 0.11 * c[2]


def gold(c):
    r, g, b = c
    return r > 60 and r >= g > b + 12 and r - b > 0.45 * r      # saturated gold, incl. the dark edge pixels; bone text is not


def red(c):
    return c[0] > 90 and c[1] < 0.6 * c[0] and c[0] > c[2] + 45   # red incl. dark edge pixels; gold (g >= 0.6 r) is not


def to(ramp, c, cuts=(95, 150)):
    l = lum(c)
    return RAMP[ramp][0 if l < cuts[0] else 1 if l < cuts[1] else 2]


def inside(x, y, b):
    return b[0] <= x < b[2] and b[1] <= y < b[3]


def clean(im, rule):
    """rule(x, y, c) -> ramp name, 'keep' or None (not gold); x, y in full-image coords."""
    im = im.copy()
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            c = px[x, y]
            if red(c):
                r = rule(x, y, c, "red")
            elif gold(c):
                r = rule(x, y, c, "gold")
            else:
                continue
            if r and r != "keep":
                px[x, y] = to(r, c)
    return im


def hud_rule(x, y, c, kind):
    if kind == "red":
        return "keep"                                    # the gauge redline is real danger
    if inside(x, y, (1420, 50, 1565, 115)):              # fuel / ore bars
        return "keep"
    if 52 <= math.hypot(x - 1790, y - 120) <= 86:        # the gauge's heat arc
        return "keep"
    return "steel"                                       # what's left is rivets


def log_rule(x, y, c, kind):
    if inside(x, y, (1820, 25, 1900, 75)):               # the top-right corner D1 painted red and brass
        return "iron"
    if kind == "red":
        return "keep"                                    # the Knocker portrait keeps its colours
    if inside(x, y, (70, 55, 230, 125)) or inside(x, y, (80, 285, 495, 355)):
        return "keep"                                    # selected tab, selected list entry
    if inside(x, y, (1225, 280, 1330, 550)):             # WANTS / TELL / BREAKS / COMES
        return "bone"
    if inside(x, y, (540, 150, 1180, 820)):              # the portrait
        return "keep"
    return "bronze"                                      # edge inlays, divider rule


def build_rule(x, y, c, kind):
    if kind == "red":
        return "keep"
    if inside(x, y, (688, 245, 792, 298)) or inside(x, y, (925, 315, 1028, 415)):
        return "keep"                                    # selected tab MAKE, selected tile Smelter
    if inside(x, y, (390, 315, 1030, 560)):              # icon accents stay
        return "keep"
    if inside(x, y, (1050, 430, 1135, 560)):             # COST / SIZE / HEAT
        return "bone"
    return "bronze"                                      # border, corner caps, divider, key-cap edges


def main():
    if os.path.exists(OUT):
        sys.exit("exists: " + OUT)
    shots = [
        ("HUD: panel + gauge", "UI Designer - Codex UI cast hud v01.png", hud_rule, (1320, 20, 1900, 225),
         "rivets brass -> steel (R1); bars and the heat arc stay #F2B226; the redline stays"),
        ("Log: top edge, labels, corner", "UI Designer - Codex UI cast log v01.png", log_rule, (1180, 20, 1900, 590),
         "inlays + divider -> dark bronze; labels -> bone dim; red corner dropped"),
        ("Build menu", "UI Designer - Codex UI cast build v01.png", build_rule, (355, 210, 1565, 810),
         "border, corner caps, divider -> dark bronze; labels -> bone dim; selection and icon accents stay #F2B226"),
    ]
    pad, top, gap = 24, 110, 70
    W = pad + 2 * 1210 + 3 * pad
    rows = [(s[3][3] - s[3][1]) for s in shots]
    Hh = top + sum(r + gap for r in rows) + 40
    sheet = Image.new("RGB", (W, Hh), PAL["ink"])
    d = ImageDraw.Draw(sheet)
    fb, fs = font("bc", 34), font("bcs", 22)
    d.text((pad, 18), "D1 Cast plate clean-up: before | after (PROPOSED; rivets DECIDED R1 steel)", font=fb, fill=PAL["bone"])
    d.text((pad, 62), "True 1080p size. Brass is the Ancients' only; the HUD yellow #F2B226 stays on bars and selection; red only for danger. "
           "Codex base + UI pass, recoloured by hand-set rules.", font=fs, fill=PAL["bone_d"])
    y = top
    for (lab, f, rule, box, note), h in zip(shots, rows):
        src = Image.open(os.path.join(IMG, f)).convert("RGB")
        after = clean(src, rule)
        d.text((pad, y), lab + "  ·  " + note, font=fs, fill=PAL["bone"])
        sheet.paste(src.crop(box), (pad, y + 34))
        sheet.paste(after.crop(box), (2 * pad + 1210, y + 34))
        d.text((pad + 4, y + 34 + h + 4), "before (D1 as painted)", font=fs, fill=PAL["bone_d"])
        d.text((2 * pad + 1214, y + 34 + h + 4), "after", font=fs, fill=PAL["brass"])
        y += h + gap
    sheet.save(OUT)
    print("wrote", OUT, sheet.size)


if __name__ == "__main__":
    main()
