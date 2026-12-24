# blender -b --factory-startup -P ring3.py -- <out folder> <looks> [distances]      the far twin from eight sides, the eye exactly D metres from the MAST (not from the cliff's foot), 45 degrees apart; day fog
import sys, os; H4 = os.path.dirname(os.path.abspath(__file__)); A4 = sys.argv[sys.argv.index("--")+1:]; sys.path[:0] = [H4]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A4[0], "none"]
from render_mast3 import *; DS = [int(q) for q in (A4[2:] or ["210"])]; R(1920, 1080)
for k in A4[1].split(","):
    W = {}
    for y in range(0, 360, 45):
        for f in (0, 1):
            stand3(k, y, bool(f)); day()
            for d in DS: cy = AT.y-d; aim((AT.x, cy, float(low(np.array(AT.x), np.array(cy))[0])+UP+1.7), (AT.x, AT.y, UP+20), 70); shoot(f"{OUT}/r{d}_{k}_{y}_{f}.png")
        for d in DS: W.setdefault(d, []).append(change(f"{OUT}/r{d}_{k}_{y}_0.png", f"{OUT}/r{d}_{k}_{y}_1.png")[2])
    for d in DS: print("RING", k, d, "m from the mast:", " ".join("%.1f" % q for q in W[d]), "worst %.1f" % max(W[d]))
