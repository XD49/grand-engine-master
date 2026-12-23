# python finish.py <render folder>  -> png/<piece>.png and @2x.  As v02, plus glass: there black means clear.
import sys, glob, os, numpy as np; from PIL import Image; from scipy import ndimage as ND
I = sys.argv[1]; os.makedirs("png", exist_ok=True); FLAT = ("liquid", "glass", "frost")
for f in sorted(glob.glob(I+"/*.png")):
    n = os.path.basename(f)[:-4]; a = np.asarray(Image.open(f).convert("RGBA"), float)/255; see = np.load(f"{I}/{n}_see.npy"); rgb = a[..., :3]
    if n.startswith("glass"): al = np.maximum(see, clip := np.clip(rgb.max(-1)*1.05-.03, 0, 1))*a[..., 3]; pre = rgb*a[..., 3:]*np.clip(al/np.maximum(see, .05), 0, 1)[..., None]; pre = np.minimum(pre, al[..., None])
    else: al = a[..., 3]*see; pre = rgb*al[..., None]
    def down(x, k): h, w = x.shape[:2]; return x.reshape(h//k, k, w//k, k, -1).mean((1, 3))
    for k, t in ((2, "@2x"), (4, "")):
        A = down(al[..., None], k); C = down(pre, k); q = 4//k; sh = 0 if n.startswith(FLAT) else ND.gaussian_filter(ND.shift(A[..., 0], (2*q, 1*q), order=0), 1.6*q)[..., None]*.42*(1-A)
        T = A+sh; out = Image.fromarray((np.clip(np.dstack([C/np.maximum(T, 1e-5), T]), 0, 1)*255+.5).astype("u1"), "RGBA")
        for _ in range(8):                                               # Windows sometimes refuses the first write
            try: out.save(f"png/{n}{t}.png", optimize=True); break
            except OSError: import time; time.sleep(1.5)
        else: raise SystemExit("could not write "+n)
print("exported", len(glob.glob(I+"/*.png")))
