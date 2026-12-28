# python count_mast.py <render folder>      how much of a 1920 x 1080 still the marker changes, against the same still without it. A pixel counts when it is 3 or more grey steps off (of 255)
import sys, numpy as np; from PIL import Image; R = sys.argv[1]; g = lambda n: np.asarray(Image.open(f"{R}/{n}.png").convert("RGB")).astype(float).mean(2)
def tell(n, a, low=False):
    d = g(a+"_none")-g(n); hz = 560; d = d[hz:] if low else d[:hz]; m = np.abs(d) >= 3; y, x = np.nonzero(m)
    if not len(y): return print(f"{n:12s} nothing")
    print(f"{n:12s} {'below the skyline' if low else 'mast'}: tall {y.max()-y.min()+1} wide {x.max()-x.min()+1} pixels, {m.sum()} pixels changed, on average {d[m].mean():.0f} steps darker, darkest {d.max():.0f}, all together {d[m].sum():.0f}")
for a in ("d300", "d400", "h346"):
    for k in ("B", "T", "C", "TC")+(("lamp", "trail") if a[0] == "d" else ()): tell(f"{a}_{k}", a)
    if a[0] == "d": tell(f"{a}_trail", a, True)
