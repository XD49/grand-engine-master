"""Art pass v01 for Codex images: grade to our palette + PS2 pass. 2D only (Pillow), no GPU.

Run: python tools/art2d/codex_artpass_v01.py <in.png> <out.png> [shrink=3]
- Shrinks by `shrink` with a box filter (one texel = shrink screen pixels),
- maps every pixel to the fixed 16-colour Knocker/night palette below (no dither = hard flat planes),
- keeps the glowing slit danger red #FF3B2E (any texel it touches),
- darkens texels on strong value edges to the line colour (chunky 1-texel lines),
- point-scales back up to the input size, so the pixels stay hard.
Exits if the output exists (keep every version).
"""
import os
import sys

import numpy as np
from PIL import Image, ImageFilter

# 16 colours: line, the Master's yellow, night blues + cold rim, greys, rust family (raider body #6A2E28, Knocker #7A3A2E),
# slit danger red (the only light), loot sack cloth (#6E5A44 as on the v03 model, + its light side)
PAL = ["0A0A0E", "F2B226", "1B2236", "2C3650", "46536E", "7C8CA8",
       "383838", "8A8580",
       "4A2620", "6A2E28", "7A3A2E", "8A4A3A", "A45A3C",
       "FF3B2E", "6E5A44", "8C7656"]


def palette_image():
    p = Image.new("P", (1, 1))
    flat = []
    for h in PAL:
        flat += [int(h[i:i + 2], 16) for i in (0, 2, 4)]
    p.putpalette(flat + flat[:3] * (256 - len(PAL)))
    return p


def art_pass(im, shrink=3):
    im = im.convert("RGB")
    w, h = im.size
    small = im.resize((max(1, w // shrink), max(1, h // shrink)), Image.BOX)
    q = small.quantize(palette=palette_image(), dither=Image.Dither.NONE).convert("RGB")
    # the slit is the one light: any texel holding glowing red stays danger red, even if the box filter thinned it
    r, g, b = [np.array(c, dtype=np.int16) for c in im.split()]
    hot = Image.fromarray(((r > 190) & (g < 110) & (b < 110)).astype(np.uint8) * 255)
    hot = hot.resize(small.size, Image.BOX).point(lambda v: 255 if v > 40 else 0)
    # chunky lines: strong value edges (taken from the graded image) -> the line colour
    edges = q.convert("L").filter(ImageFilter.FIND_EDGES).point(lambda v: 255 if v > 90 else 0)
    line = Image.new("RGB", q.size, tuple(int(PAL[0][i:i + 2], 16) for i in (0, 2, 4)))
    lum = q.convert("L").point(lambda v: 255 if v < 200 else 0)  # keep the slit flare and light marks clean
    mask = Image.composite(edges, Image.new("L", q.size, 0), lum)
    q = Image.composite(line, q, mask)
    q.paste((0xFF, 0x3B, 0x2E), (0, 0), hot)
    return q.resize((w, h), Image.NEAREST)


if __name__ == "__main__":
    src, out = sys.argv[1], sys.argv[2]
    shrink = int(sys.argv[3]) if len(sys.argv) > 3 else 3
    if os.path.exists(out):
        sys.exit("exists: " + out)
    res = art_pass(Image.open(src), shrink)
    res.save(out)
    print("wrote", out, res.size, len(res.getcolors(1 << 16)), "colours")
