"""Rite icons FINAL: S1 riveted square, DECIDED by the director (of-ui-rite-icons-r2, 2026-12-03).
Same drawing as rite_icons_v03.s1 (no new art). Writes the 32 px masters and point-scaled x2 copies (64 px, hotbar/1080p size),
and checks that every pixel is in the allowed palette (no HUD yellow #F2B226; red only on Stop in time).
2D only, no GPU, no Codex. Output (exits if the folder has files): reports/board/img/rite-icons-final/rite_<name>_32.png and _64.png
"""
import os
import sys

from PIL import Image

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from rite_icons_v02 import GLYPHS, PAL  # noqa: E402
from rite_icons_v03 import s1  # noqa: E402

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, "reports", "board", "img", "rite-icons-final")
HUD_YELLOW = (0xF2, 0xB2, 0x26)


def main():
    if os.path.isdir(OUT) and os.listdir(OUT):
        sys.exit("exists: " + OUT)
    os.makedirs(OUT, exist_ok=True)
    red = tuple(PAL["red"]) if "red" in PAL else None
    for key, name, fn, acc in GLYPHS:
        m, a = fn()
        t = s1(m, a, acc)
        cols = {c for _, c in t.getcolors(4096)}
        assert HUD_YELLOW not in cols, key
        if red and key != "stop":
            assert red not in cols, key
        t.save(os.path.join(OUT, "rite_%s_32.png" % key))
        t.resize((64, 64), Image.NEAREST).save(os.path.join(OUT, "rite_%s_64.png" % key))
        print(key, name, len(cols), "colours")


if __name__ == "__main__":
    main()
