"""Art pass v02 for Codex images (v01 kept: it made the shared Knocker design explore pictures): grade to our palette + PS2 pass. 2D only (Pillow), no GPU.

Run: python tools/art2d/codex_artpass_v02.py <in.png> <out.png> [shrink=3]
- Shrinks by `shrink` with a box filter (one texel = shrink screen pixels),
- maps every pixel to the fixed 16-colour Knocker/night palette below (no dither = hard flat planes),
- v02: texels off the flat background never take the background colour (solid outline),
- v02: a 3x3 mode filter after the palette map (clean flat planes, no speckle),
- v02: light colours are held, not graded: danger red slit #FF3B2E, its wind-up flare #FF8A70, amber lantern #FFB04A,
  tell orange #FF7040, violet firebox #A86CFF (only strong glows; dull rust no longer counts as the slit),
- keeps the glowing lights (any texel they touch),
- darkens texels on strong value edges to the line colour (chunky 1-texel lines),
- point-scales back up to the input size, so the pixels stay hard.
Exits if the output exists (keep every version).
"""
import os
import sys

import numpy as np
from PIL import Image, ImageFilter

# 16 colours: line, the Master's yellow, night blues + cold rim, greys, rust family (raider body #6A2E28, Knocker #7A3A2E),
# v02: dark raider shadow #2A1A1C (was grey #8A8580), so shadowed rust no longer falls into the night blue;
# slit danger red (the only light), loot sack cloth (#6E5A44 as on the v03 model, + its light side)
PAL = ["0A0A0E", "F2B226", "1B2236", "2C3650", "46536E", "7C8CA8",
       "383838", "2A1A1C",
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
    # mode filter on the palette indices (one band), so it never makes new colours
    qp = small.quantize(palette=palette_image(), dither=Image.Dither.NONE).filter(ImageFilter.ModeFilter(3))
    # keep the outline solid: a texel that is not the flat background may never take the background colour
    sa = np.array(small, dtype=np.int16)
    corners = np.array([sa[2, 2], sa[2, -3], sa[-3, 2], sa[-3, -3]])
    bgc = np.median(corners, axis=0)
    fg = np.abs(sa - bgc).sum(-1) > 36
    qa = np.array(qp)
    bgi = int(np.abs(np.array([[int(h[i:i + 2], 16) for i in (0, 2, 4)] for h in PAL]) - bgc).sum(-1).argmin())
    qa[fg & (qa == bgi)] = PAL.index("2A1A1C")
    qp.putdata(qa.flatten().tolist())
    q = qp.convert("RGB")
    # lights are held at their exact colour: any texel a strong glow touches keeps it, even if the box filter thinned it
    r, g, b = [np.array(c, dtype=np.int16) for c in im.split()]
    LIGHTS = [((0xFF, 0x3B, 0x2E), (r > 215) & (g < 80) & (b < 80)),                          # slit, danger red
              ((0xFF, 0x8A, 0x70), (r > 230) & (g > 110) & (g < 175) & (b > 80) & (b < 150)),  # slit wind-up flare
              ((0xFF, 0xB0, 0x4A), (r > 235) & (g > 150) & (g < 205) & (b < 110)),             # amber lantern
              ((0xFF, 0x70, 0x40), (r > 235) & (g > 85) & (g <= 150) & (b < 90)),              # tell orange
              ((0xA8, 0x6C, 0xFF), (b > 210) & (r > 130) & (g < 140) & (b - g > 90))]          # violet firebox
    lights = []
    for col, m in LIGHTS:
        mm = Image.fromarray(m.astype(np.uint8) * 255).resize(small.size, Image.BOX).point(lambda v: 255 if v > 50 else 0)
        lights.append((col, mm))
    # chunky lines: strong value edges (taken from the graded image) -> the line colour
    edges = q.convert("L").filter(ImageFilter.FIND_EDGES).point(lambda v: 255 if v > 110 else 0)
    line = Image.new("RGB", q.size, tuple(int(PAL[0][i:i + 2], 16) for i in (0, 2, 4)))
    lum = q.convert("L").point(lambda v: 255 if v < 200 else 0)  # keep the slit flare and light marks clean
    mask = Image.composite(edges, Image.new("L", q.size, 0), lum)
    q = Image.composite(line, q, mask)
    for col, mm in lights:
        q.paste(col, (0, 0), mm)
    return q.resize((w, h), Image.NEAREST)


if __name__ == "__main__":
    src, out = sys.argv[1], sys.argv[2]
    shrink = int(sys.argv[3]) if len(sys.argv) > 3 else 3
    if os.path.exists(out):
        sys.exit("exists: " + out)
    res = art_pass(Image.open(src), shrink)
    res.save(out)
    print("wrote", out, res.size, len(res.getcolors(1 << 16)), "colours")
