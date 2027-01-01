# BODY-OWN-1 outline check: v03's outline as a thin red line over our body (front, side), and the largest gap in mm
# (both ways: v03 line to our outline and our outline to v03's line). Also the largest gap without the hands and head.
# run: python -I compare_own.py <look dir> [out.png] [--label]
import sys, numpy as np
from PIL import Image, ImageDraw, ImageFont
from scipy import ndimage
D = sys.argv[1]; OUTP = sys.argv[2] if len(sys.argv) > 2 else None
Z = np.load(D + "/proj.npz"); ppm = float(Z["px_per_m"])
def mask(T, size):
    im = Image.new("L", size, 0); d = ImageDraw.Draw(im)
    for t in T: d.polygon([tuple(p) for p in t], fill=255)
    return np.array(im) > 0
def outline(m): return m & ~ndimage.binary_erosion(m, iterations=1)
res = {}; panels = []
for v in ("front", "side"):
    im = Image.open(f"{D}/{v}.png").convert("RGB"); W, H = im.size
    mo, mv = mask(Z[v + "_own"], (W, H)), mask(Z[v + "_v03"], (W, H))
    oo, ov = outline(mo), outline(mv)
    d_to_own = ndimage.distance_transform_edt(~oo); d_to_v03 = ndimage.distance_transform_edt(~ov)
    g1 = np.where(ov, d_to_own, 0); g2 = np.where(oo, d_to_v03, 0); G = np.maximum(g1, g2)
    yy, xx = np.mgrid[0:H, 0:W]; zc = 0.95 + (H / 2 - yy) / ppm; xw = (xx - W / 2) / ppm
    def peak(g):
        i = np.unravel_index(np.argmax(g), g.shape); return g[i] / ppm * 1000, zc[i], xw[i]
    # body only: drop triangles of the head (z > 1.5475) and, in the front view, the hands (|x| > 0.735); ignore 1 cm at the cuts
    keep = lambda Wc: (Wc[:, 2] < 1.5475) & ((np.abs(Wc[:, 0]) < 0.735) | (v == "side"))   # side: hands lie over the arm, keep them
    bo, bv = mask(Z[v + "_own"][keep(Z[v + "_own_w"])], (W, H)), mask(Z[v + "_v03"][keep(Z[v + "_v03_w"])], (W, H))
    ob_, vb_ = outline(bo), outline(bv)
    Gb = np.maximum(np.where(vb_, ndimage.distance_transform_edt(~ob_), 0), np.where(ob_, ndimage.distance_transform_edt(~vb_), 0))
    near_cut = (zc > 1.535) | ((v == "front") & (np.abs(np.abs(xw) - 0.735) < 0.012))
    res[v] = dict(all=peak(G), body=peak(np.where(near_cut, 0, Gb)))
    a = np.array(im); thick = ndimage.binary_dilation(ov, iterations=max(1, W // 900))
    a[thick] = (220, 20, 20); panels.append(Image.fromarray(a))
    print(v.upper(), "largest gap %.0f mm at z %.2f x %.2f" % res[v]["all"], "| without head+hands %.0f mm at z %.2f x %.2f" % res[v]["body"])
if OUTP:
    W, H = panels[0].size; top = int(W * 0.30)
    c = Image.new("RGB", (W * 2, H + top), (30, 30, 32)); d = ImageDraw.Draw(c)
    for i, p in enumerate(panels): c.paste(p, (i * W, top))
    F = ImageFont.truetype("C:/Windows/Fonts/arialbd.ttf", int(W * 0.085)); f2 = ImageFont.truetype("C:/Windows/Fonts/arial.ttf", int(W * 0.046))
    d.text((W, top * 0.24), "NEW BODY vs v03 outline (red line)", font=F, fill=(255, 255, 255), anchor="mm")
    def where(z, x, v):
        if v == "front" and abs(x) > 0.70: return "hand"
        for lim, n in ((1.55, "head"), (1.50, "neck"), (1.30, "shoulder"), (1.0, "waist"), (0.85, "hip"), (0.55, "thigh"), (0.40, "knee"), (0.12, "shin")):
            if z > lim: return n
        return "foot"
    for i, v in enumerate(("front", "side")):
        a_, b_ = res[v]["all"], res[v]["body"]
        d.text((i * W + W / 2, top * 0.62), "%s: largest gap %.0f mm (%s)" % (v.upper(), a_[0], where(a_[1], a_[2], v)), font=f2, fill=(255, 210, 120), anchor="mm")
        d.text((i * W + W / 2, top * 0.86), "without head + hands: %.0f mm (%s)" % (b_[0], where(b_[1], b_[2], v)), font=f2, fill=(200, 200, 200), anchor="mm")
    c = c.resize((1920, round(c.size[1] * 1920 / c.size[0])), Image.LANCZOS)
    c.save(OUTP); print("SAVED", OUTP, c.size)
