"""Rite icons FINAL v02: S1 riveted square with STEEL rivets (director picked R1 steel on the D1 rivets card, 2026-12-03;
the Lead applied it to the rite icons). It's the same drawing as rite_icons_final (v01). Only the four 2 x 2 corner rivets change,
from dark bronze to steel #8E9199, with the top-left pixel lit #B4B7BE. The v01 masters are left as they are.
2D only, no GPU, no Codex. Output (exits if the folder has files):
reports/board/img/rite-icons-final-v02/rite_<name>_32_v02.png and _64_v02.png
"""
import os
import sys

from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from rite_icons_v02 import GLYPHS, PAL, N  # noqa: E402
from rite_icons_v03 import s1  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "reports", "board", "img", "rite-icons-final-v02")
HUD_YELLOW = (0xF2, 0xB2, 0x26)
STEEL, STEEL_LIT = (0x8E, 0x91, 0x99), (0xB4, 0xB7, 0xBE)
RIVETS = [(2, 2), (N - 4, 2), (2, N - 4), (N - 4, N - 4)]


def main():
    if os.path.isdir(OUT) and os.listdir(OUT):
        sys.exit("exists: " + OUT)
    os.makedirs(OUT, exist_ok=True)
    bronze_d = tuple(PAL["bronze_d"])
    red = tuple(PAL["red"]) if "red" in PAL else None
    for key, name, fn, acc in GLYPHS:
        m, a = fn()
        t = s1(m, a, acc)
        px = t.load()
        for x, y in RIVETS:
            for dx in (0, 1):
                for dy in (0, 1):
                    if px[x + dx, y + dy] == bronze_d:          # only the rivet pixels, never a glyph pixel
                        px[x + dx, y + dy] = STEEL_LIT if (dx, dy) == (0, 0) else STEEL
            assert all(px[x + dx, y + dy] != bronze_d for dx in (0, 1) for dy in (0, 1)), (key, x, y)   # where the glyph covers a rivet (Climb), it stays covered, as in v01
        cols = {c for _, c in t.getcolors(4096)}
        assert HUD_YELLOW not in cols, key
        if red and key != "stop":
            assert red not in cols, key
        t.save(os.path.join(OUT, "rite_%s_32_v02.png" % key))
        t.resize((64, 64), Image.NEAREST).save(os.path.join(OUT, "rite_%s_64_v02.png" % key))
        print(key, name, len(cols), "colours", "bronze_d left" if bronze_d in cols else "")


if __name__ == "__main__":
    main()
