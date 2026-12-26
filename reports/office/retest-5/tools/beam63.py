"""OFFICE-RETEST-5 C/D: the beam's brightness against the ground beside it, from the stills.
For every still line in stills.txt that has 'BEAMPX fx fy tx ty w h' (screen px from the probe, y from the bottom):
  along the beam's line (foot to top), each row: the most teal pixel within 4 px of the line = the beam;
  the same rows 20 to 40 px left and right of the line = the ground beside (its mean).
  A row counts as beam-seen when the pixel is teal (green and blue over red by 40+) .
Prints per still: rows on the line, rows teal, the beam's mean luminance on teal rows, the beside's mean, the ratio, and
  the brightest warm (fire glow) luminance in a 60 px box round the beam's foot.
python beam63.py <stills dir>
"""
import os, re, sys
import numpy as np
from PIL import Image


def lum(p):
    return 0.2126 * p[..., 0] + 0.7152 * p[..., 1] + 0.0722 * p[..., 2]


def one(path, fx, fy, tx, ty, w, h):
    im = np.asarray(Image.open(path).convert('RGB')).astype(np.float32)
    H, W = im.shape[:2]
    sx, sy = W / w, H / h
    fx, tx = fx * sx, tx * sx
    fy, ty = (h - fy) * sy, (h - ty) * sy          # to rows from the top
    y0, y1 = int(max(0, min(fy, ty))), int(min(H - 1, max(fy, ty)))
    beam, beside, teal = [], [], 0
    for y in range(y0, y1 + 1):
        t = 0 if fy == ty else (y - fy) / (ty - fy)
        x = int(round(fx + (tx - fx) * t))
        a, b = max(0, x - 4), min(W, x + 5)
        row = im[y, a:b]
        if row.size == 0:
            continue
        L = lum(row); tq = (row[:, 1] + row[:, 2]) / 2 - row[:, 0]; k = int(tq.argmax()); px = row[k]   # the most teal pixel, not the brightest (the fire beside it wins that)
        is_teal = px[1] - px[0] > 40 and px[2] - px[0] > 40
        side = np.concatenate([im[y, max(0, x - 40):max(0, x - 20)], im[y, min(W, x + 20):min(W, x + 40)]])
        if side.size == 0:
            continue
        if is_teal:
            teal += 1; beam.append(L[k]); beside.append(lum(side).mean())
    fyi, fxi = int(min(H - 1, max(0, fy))), int(min(W - 1, max(0, fx)))
    box = im[max(0, fyi - 60):fyi + 60, max(0, fxi - 60):fxi + 60]
    warm = box[(box[..., 0] - box[..., 2]) > 40]
    warm_l = float(lum(warm).max()) if warm.size else 0.0
    rows = y1 - y0 + 1
    if not beam:
        return f"rows on the line {rows}, teal rows 0: the beam NOT seen; the brightest warm glow near its foot {warm_l:.0f}"
    bm, sm = float(np.mean(beam)), float(np.mean(beside))
    return f"rows on the line {rows}, teal rows {teal}; the beam {bm:.0f}, the ground beside {sm:.0f} (x{bm / max(sm, 1):.1f}); the brightest warm glow within 60 px of its foot {warm_l:.0f}"


def main(d):
    txt = open(os.path.join(d, 'stills.txt'), encoding='utf-8').read().splitlines()
    for line in txt:
        m = re.search(r'BEAMPX (-?\d+) (-?\d+) (-?\d+) (-?\d+) (\d+) (\d+)', line)
        f = line.split(':')[0]
        if not m or not os.path.exists(os.path.join(d, f)):
            continue
        pu = re.search(r'the pulse now ([\d.]+)', line)
        v = [float(x) for x in m.groups()]
        print(f"{f}: pulse {pu.group(1) if pu else '?'}: {one(os.path.join(d, f), *v)}")


if __name__ == '__main__':
    main(sys.argv[1])
