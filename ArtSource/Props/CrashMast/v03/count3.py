# python count3.py <render folder>      same rule as ../v02/count_mast.py: a pixel counts when it is 3 or more grey steps off the same still without a mast
import sys, numpy as np; from PIL import Image; R = sys.argv[1]; g = lambda n: np.asarray(Image.open(f"{R}/{n}.png").convert("RGB")).astype(float).mean(2)
for a in ("d300", "d400"):
    n = g(a+"_none")[:560]
    for k in ("TC", "X", "W"):
        for y in (0, 45, 90, 135): d = n-g(f"{a}_{k}_{y}")[:560]; m = np.abs(d) >= 3; Y, X = np.nonzero(m); print(f"{a} {k:2s} turned {y:3d}: tall {Y.max()-Y.min()+1} wide {X.max()-X.min()+1}, {m.sum()} pixels, on average {d[m].mean():.0f} darker, together {d[m].sum():.0f}")
