# Distance to the nearest hard edge of the real model, as a picture in the prop's own UV: white on the edge, black 2.5 cm away.
#   python bake_edges.py <work folder of make_crashfield_s1.py>
import sys, os, numpy as np
from PIL import Image
W = sys.argv[1]; HERE = os.path.dirname(os.path.abspath(__file__)); os.makedirs(HERE+"/edges", exist_ok=True); n = 512
for fam in ("CF_AmmoCase", "CF_Locker_Standing"):
    A = np.load(f"{W}/{fam}.npz"); out = np.zeros((n, n))
    for t in range(len(A["uv"])):
        q = A["uv"][t]*n; lo = np.floor(q.min(0)-2).astype(int).clip(0, n-1); hi = np.ceil(q.max(0)+2).astype(int).clip(0, n-1)
        X, Y = np.meshgrid(np.arange(lo[0], hi[0]+1)+.5, np.arange(lo[1], hi[1]+1)+.5); a, b, c = q; d = (b[0]-a[0])*(c[1]-a[1])-(b[1]-a[1])*(c[0]-a[0])
        if abs(d) < 1e-9: continue
        w1 = ((X-a[0])*(c[1]-a[1])-(Y-a[1])*(c[0]-a[0]))/d; w2 = ((b[0]-a[0])*(Y-a[1])-(b[1]-a[1])*(X-a[0]))/d; w0 = 1-w1-w2; m = (w0 > -.02) & (w1 > -.02) & (w2 > -.02)
        B = np.stack([w0[m], w1[m], w2[m]], 1); e = np.full(len(B), 9.); p = A["pos"][t]; area = np.linalg.norm(np.cross(p[1]-p[0], p[2]-p[0]))
        for k in range(3):
            if A["sharp"][t, k]: e = np.minimum(e, B[:, (k+2) % 3]*area/np.linalg.norm(p[(k+1) % 3]-p[k]))
        out[Y[m].astype(int), X[m].astype(int)] = np.maximum(out[Y[m].astype(int), X[m].astype(int)], np.clip(1-e/.025, 0, 1))
    Image.fromarray((out[::-1]*255).astype(np.uint8)).save(f"{HERE}/edges/{fam}_edges.png")
