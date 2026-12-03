"""Plainwork UI test sheet v02 (director GO via the Office Lead, 2026-12-03). PROPOSED look test, not a pick card.
Lays out the 4 Codex images (codex_plainwork_jobs_v02.py; Codex base + UI pass) and a hand-drawn strip that shows the
locked items on Plainwork keys: the rite icons v02 (unchanged pixels), R1 steel rivets, and the hour-3 seal line in the
hint slot. 2D only, no GPU. Output (exits if it exists): reports/board/img/UI Designer - Plainwork test sheet v02.png
"""
import os
import random
import sys

from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from wbps2 import PAL, font  # noqa: E402
from rite_icons_v02 import GLYPHS  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
RAW = os.path.join(ROOT, "_codex")
IMG = os.path.join(ROOT, "reports", "board", "img")
ICONS = os.path.join(IMG, "rite-icons-final-v02")
OUT = os.path.join(IMG, "UI Designer - Plainwork test sheet v02.png")
H = lambda s: tuple(int(s[i:i + 2], 16) for i in (1, 3, 5))  # noqa: E731
YEL = H("#F2B226")
ENAMEL, ENAMEL_HI, IRON = H("#B8B2A6"), H("#CFCABF"), H("#22252A")   # v02: light warm-grey Rams keys
STEEL, STEEL_LIT, STEEL_SH = H("#8E9199"), H("#B4B7BE"), H("#4C4F57")


def fit(im, w, h):
    s = min(w / im.width, h / im.height)
    return im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)


def rivet(d, x, y, k=2):
    """R1 steel rivet, 5 x 5 grid px drawn at k screen px per grid px."""
    def p(gx, gy, c):
        d.rectangle([x + gx * k, y + gy * k, x + gx * k + k - 1, y + gy * k + k - 1], fill=c)
    for gx in range(5):
        for gy in range(5):
            p(gx, gy, PAL["ink"])
    for gx in range(1, 4):
        for gy in range(1, 4):
            p(gx, gy, STEEL)
    p(1, 1, STEEL_LIT)
    for g in ((3, 3), (2, 3), (3, 2)):
        p(*g, STEEL_SH)


def locked_strip(w, h):
    """Hand-drawn Plainwork key row with the six rite icons v02 (unchanged), one key in use, R1 rivets, seal line."""
    t = Image.new("RGB", (w, h), IRON)
    d = ImageDraw.Draw(t)
    rnd = random.Random(7)
    d.rectangle([0, 0, w - 1, h - 1], fill=H("#2E3136"), outline=PAL["ink"], width=2)
    for x, y in ((8, 8), (w - 18, 8), (8, h - 18), (w - 18, h - 18)):
        rivet(d, x, y)
    fs, fl = font("bcs", 20), font("bc", 22)
    d.text((30, 20), "LOCKED ITEMS ON PLAINWORK KEYS (drawn, not Codex)", font=fl, fill=PAL["bone"])
    key, gap = 104, 20
    x0, y0 = (w - (6 * key + 5 * gap)) // 2, 70
    for i, (k, name, _fn, _acc) in enumerate(GLYPHS):
        x = x0 + i * (key + gap)
        d.rectangle([x, y0, x + key - 1, y0 + key - 1], fill=ENAMEL, outline=PAL["ink"], width=2)
        d.line([(x + 2, y0 + 2), (x + key - 3, y0 + 2)], fill=ENAMEL_HI, width=2)      # top bevel
        d.line([(x + 2, y0 + 3), (x + key - 3, y0 + 3)], fill=H("#B8C4CC"))           # frost on the top edge
        for _ in range(5):                                                             # chipped enamel, iron below
            cx, cy = x + rnd.randrange(4, key - 8), y0 + rnd.choice([4, key - 8, rnd.randrange(4, key - 8)])
            d.rectangle([cx, cy, cx + 3, cy + 1], fill=IRON)
        d.rectangle([x + key - 14, y0 + key - 8, x + key - 4, y0 + key - 4], fill=H("#1B1D20"))  # soot corner
        ic = Image.open(os.path.join(ICONS, "rite_%s_64_v02.png" % k)).convert("RGB")
        t.paste(ic, (x + (key - 64) // 2, y0 + 14))
        d.ellipse([x + key // 2 - 4, y0 - 14, x + key // 2 + 3, y0 - 7], fill=YEL if k == "feed" else H("#4C4F57"))  # LED dot
        if k == "feed":                                                                # the one control in use
            d.rectangle([x - 4, y0 - 4, x + key + 3, y0 + key + 3], outline=YEL, width=3)
        lab = name.upper()
        d.text((x + (key - d.textlength(lab, font=fs)) / 2, y0 + key + 8), lab, font=fs,
               fill=PAL["bone"] if k == "feed" else PAL["bone_d"])
    y = y0 + key + 50
    d.rectangle([30, y, w - 31, y + 44], fill=H("#15171A"))
    d.text((44, y + 9), "A second pry bar. The north seal will give.", font=font("bcs", 24), fill=PAL["bone"])
    d.text((30, y + 56), "Hour-3 seal rule kept: this line in the hint slot only; seals marked on the big map;",
           font=fs, fill=PAL["bone_d"])
    d.text((30, y + 80), "the compass stays Blow-by only; nothing new on the HUD.", font=fs, fill=PAL["bone_d"])
    d.text((30, y + 104), "Rite icons = v02 masters, pixels unchanged. Rivets = R1 steel.", font=fs, fill=PAL["bone_d"])
    return t


def ui_pass_build(im):
    """UI pass: the old build hotbar under the menu kept yellow icon accents from the layout frame.
    Yellow goes only on the control in use (the selected Smelter key), so the hotbar yellows become bone dim."""
    im = im.copy()
    px = im.load()
    for y in range(int(im.height * 0.80), im.height):
        for x in range(int(im.width * 0.35), int(im.width * 0.75)):
            r, g, b = px[x, y]
            if r > 150 and g > 110 and r - b > 60:
                lv = (r + g + b) // 3
                px[x, y] = PAL["bone_d"] if lv > 150 else H("#8F887A")
    return im


def main():
    if os.path.exists(OUT):
        sys.exit("exists: " + OUT)
    pad, top = 24, 120
    W = 2400
    cw = (W - 3 * pad) // 2                       # 1164
    big_h, small_h = 656, 520
    sw = (W - 4 * pad) // 3                       # 768
    Hh = top + 40 + big_h + 70 + 40 + small_h + 70
    s = Image.new("RGB", (W, Hh), PAL["ink"])
    d = ImageDraw.Draw(s)
    fb, fs, fl = font("bc", 36), font("bcs", 22), font("bc", 26)
    d.text((pad, 16), "Plainwork UI test v02 (closer to Rams): what the Master builds (PROPOSED look test)", font=fb, fill=PAL["bone"])
    d.text((pad, 62), "Light warm-grey modules, pin-hole grilles, thin scale lines, rounded keys, LED dots, light wear. The ONLY colour is #F2B226 "
           "(the control in use, lit LEDs, the heat dial's overheat band). No orange, red or blue. Steel rivets R1.", font=fs, fill=PAL["bone_d"])
    d.text((pad, 88), "Codex base + UI pass (4 images); the locked-items strip is hand-drawn. Style refs: the wall unit and the panels board.",
           font=fs, fill=PAL["bone_d"])
    cells = [
        ("1  HUD, third person, the Master from behind: key row, heat dial, meters", "plainwork_hud_v02.png", pad, top, cw, big_h),
        ("2  Build menu (iso build mode)", "plainwork_build_v02.png", 2 * pad + cw, top, cw, big_h),
        ("3  D1 cast plate as nameplate strips", "plainwork_plate_v02.png", pad, top + 40 + big_h + 70, sw, small_h),
        ("4  Contrast: the Ancients' Old Plainwork (stone, ceramic, dark bronze; glyphs, no words)",
         "plainwork_ancient_v02.png", 2 * pad + sw, top + 40 + big_h + 70, sw, small_h),
    ]
    for lab, f, x, y, w, h in cells:
        d.text((x, y), lab, font=fl if len(lab) < 70 else fs, fill=PAL["bone"])
        im = Image.open(os.path.join(RAW, f)).convert("RGB")
        if f == "plainwork_build_v02.png" and False:   # v02: the hotbar is removed in the prompt; pass off unless needed
            im = ui_pass_build(im)
        im = fit(im, w, h)
        s.paste(im, (x + (w - im.width) // 2, y + 40))
    y2 = top + 40 + big_h + 70
    d.text((3 * pad + 2 * sw, y2), "5  Locked items kept readable", font=fl, fill=PAL["bone"])
    s.paste(locked_strip(sw, small_h), (3 * pad + 2 * sw, y2 + 40))
    s.save(OUT)
    print("wrote", OUT, s.size)


if __name__ == "__main__":
    main()
