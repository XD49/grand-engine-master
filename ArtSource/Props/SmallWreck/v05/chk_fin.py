# blender -b --factory-startup -P chk_fin.py      the low fin's tip and the four outside pieces of wood over the snow, 40 real places
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from check5 import *
import tail4; R = []; WD = []; AW = []
for k in sorted(Z.files, key=int):
    g, sl0, h = real(k); sl = FILE(sl0); s, w, *_ = SH[sl, 1]; G = rise(sl); base = G(3.7); up = seat(lambda x, y: g(x, y)+base, sl); hi = lambda x, y: g(x, y)+base-up; T = BVHTree.FromPolygons(w.v, w.F)
    sn = lambda x, y: max(hi(x, y), (lambda q: q[0].z if q[0] else -99)(T.ray_cast(V((x, y, 9)), DN))); tip = min(map(V, s.v), key=lambda p: p.z if p.y > 6 and abs(p.x) > 1.5 else 99); R.append(tip.z-sn(tip.x, tip.y))
    flat = lambda x, y: max(G(y), (lambda q: q[0].z if q[0] else -99)(T.ray_cast(V((x, y, 9)), DN))); WD.append([sn(x, y)-flat(x, y) for x, y, t in tail3.WOOD_OUT]); AW.append(abs(sl-sl0))
print("FIN tip", tuple(round(q, 2) for q in tip), "over the snow: %.2f to %.2f, clear by over 5 cm in %d" % (min(R), max(R), sum(r > .05 for r in R)), "seeds 1-3", [round(r, 2) for r in R[:3]]); WD = np.array(WD); print("WOOD snow against the mark %.2f to %.2f" % (WD.min(), WD.max()), "slope against the file, worst %.1f" % max(AW))
