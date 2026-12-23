# python finish.py <render folder>  -> png/<piece>.png (1920 x 1080 size) and png/<piece>@2x.png, straight alpha. A soft contact shadow is part of each sprite. Writes nothing else.
import sys, glob, os, numpy as np; from PIL import Image; from scipy import ndimage as ND
I = sys.argv[1]; os.makedirs("png", exist_ok=True)
for f in sorted(glob.glob(I+"/*.png")):
    n = os.path.basename(f)[:-4]; a = np.asarray(Image.open(f).convert("RGBA"), float)/255; see = np.load(f"{I}/{n}_see.npy")
    al = a[..., 3]*see; rgb = a[..., :3]
    def down(x, k): h, w = x.shape[:2]; return x.reshape(h//k, k, w//k, k, -1).mean((1, 3))
    for k, t in ((2, "@2x"), (4, "")):
        A = down(al[..., None], k); C = down(rgb*al[..., None], k); q = 4//k; sh = 0 if n in ("life_ice",) or "slot_selected" in n else ND.gaussian_filter(ND.shift(A[..., 0], (2*q, 1*q), order=0), 1.6*q)[..., None]*.42*(1-A)
        T = A+sh; out = np.dstack([C/np.maximum(T, 1e-5), T]); Image.fromarray((np.clip(out, 0, 1)*255+.5).astype("u1"), "RGBA").save(f"png/{n}{t}.png", optimize=True)
    print(n, a.shape[1]//4, a.shape[0]//4)
