# python count_kinds.py <stills folder> [distance]      can two kinds be mixed up? For each pair, the closest of 4 x 4 turns: colour difference (Lab, 2-3 = just seen side by side) and how much the outlines overlap when both are drawn at the same height
import sys, os, json, numpy as np; from PIL import Image; from scipy import ndimage
O = sys.argv[1]; d = sys.argv[2] if len(sys.argv) > 2 else "80"; J = json.load(open(os.path.dirname(os.path.abspath(__file__))+"/kinds.json")); px = lambda n: np.asarray(Image.open(f"{O}/{n}.png").convert("RGB")).astype(float)
def lab(c):
    c = np.asarray(c)/255; c = np.where(c <= .04045, c/12.92, ((c+.055)/1.055)**2.4); x = c @ np.array([[.4124, .3576, .1805], [.2126, .7152, .0722], [.0193, .1192, .9505]]).T/np.array([.9505, 1, 1.089]); f = np.where(x > .008856, np.cbrt(x), 7.787*x+16/116); return np.array([116*f[1]-16, 500*(f[0]-f[1]), 200*(f[1]-f[2])])
a = px(f"None_{d}_0"); M, C = {}, {}
for k in J:
    for t in (0, 30, 60, 90):
        b = px(f"{k}_{d}_{t}"); m = np.abs(a-b).max(2) >= 8; l, n = ndimage.label(m)
        if not n: print("NOT SEEN", k, t); continue
        m = l == 1+np.argmax(ndimage.sum(m, l, range(1, n+1))); y, x = np.nonzero(m); c = m[y.min():y.max()+1, x.min():x.max()+1]; e = ndimage.binary_erosion(m); e = e if e.sum() > 15 else m; C[k, t] = lab(np.median(b[e], 0)); h, w = c.shape; z = np.zeros((48, 144), bool); q = np.asarray(Image.fromarray(c).resize((max(1, min(144, round(w*48/h))), 48))); i = (144-q.shape[1])//2; z[:, i:i+q.shape[1]] = q; M[k, t] = z
        if t == 0: print("KIND", k, J[k]["shape"], "pixels tall", h, "wide", w, "| colour against the snow behind", round(float(np.linalg.norm(C[k, t]-lab(np.median(a[e], 0))))))
P = []
for i, k in enumerate(J):
    for q in list(J)[i+1:]:
        T = [(np.linalg.norm(C[k, t]-C[q, u]), (M[k, t] & M[q, u]).sum()/(M[k, t] | M[q, u]).sum()) for t in (0, 30, 60, 90) for u in (0, 30, 60, 90) if (k, t) in C and (q, u) in C]; P.append((min(x[0] for x in T), max(x[1] for x in T), k, q))
print("CLOSEST COLOURS", *[f"{k} {q} {c:.0f} (outline {100*o:.0f}%)" for c, o, k, q in sorted(P)[:12]], sep="\n  "); print("CLOSEST OUTLINES", *[f"{k} {q} {100*o:.0f}% (colour {c:.0f})" for c, o, k, q in sorted(P, key=lambda p: -p[1])[:12]], sep="\n  ")
