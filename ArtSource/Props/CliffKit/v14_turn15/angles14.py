# ART-CLIFF-7: which turns does the cliff line need? The Level Designer's own line and laying rule (cliff8.py, cliff_kit4.py), with other sets of angles. Run in tools/level/ld_gen8:
# LDGEN2_DATA=<dump folder> python angles14.py m 1 2 3
import sys, os; H = os.path.dirname(os.path.abspath(__file__)); T = H+"/../../../../tools/level"; sys.path[:0] = [T+"/ld_gen8", T+"/ld_gen2"]; a_ = sys.argv; sys.argv = a_[:1]
from cliff8 import *; from scipy.spatial import cKDTree; from itertools import product; sys.argv = a_
def lay(q, turns, look, pen=6.):
    s = np.r_[0, np.cumsum(np.hypot(*np.diff(q, axis=0).T))]; f = np.arange(0, s[-1], 1.); L = np.c_[np.interp(f, s, q[:, 0]), np.interp(f, s, q[:, 1])]; K = cKDTree(L); v = L[min(16, len(L)-1)]-L[0]; h = np.arctan2(v[1], v[0]); p = L[0].copy(); k = 0; opts = np.radians(np.array(list(product(turns, repeat=look)), float)); out = [p]; used = []
    while k < len(L)-8*look-2 and len(out) < 3*len(q):
        a = h+np.cumsum(opts, 1); P = p+np.cumsum(np.stack([np.cos(a), np.sin(a)], 2)*8, 1); tg = L[np.minimum(k+8*np.arange(1, look+1), len(L)-1)]; c = np.hypot(*(P-tg).transpose(2, 0, 1)).sum(1)+pen*(opts != 0).sum(1); i = c.argmin(); t = opts[i, 0]; h += t; used.append(np.degrees(t)); p = P[i, 0]; out.append(p); w = slice(max(0, k), min(len(L), k+24)); k += int(np.hypot(*(L[w]-p).T).argmin())
    o = np.array(out); return o, np.r_[K.query(o)[0], K.query((o[1:]+o[:-1])/2)[0]], used
SETS = [("45 (today)", (45,)), ("15 and 45", (15, 45)), ("15 alone", (15,)), ("15, 30 and 45", (15, 30, 45)), ("30 and 45", (30, 45)), ("10 and 45", (10, 45)), ("7.5, 15 and 45", (7.5, 15, 45)), ("15, 45 and 90", (15, 45, 90))]
D = {s: world8(a_[1], s) for s in a_[2:]}; PS = {s: line8(d) for s, d in D.items()}
for look in (4,):
    for nm, t in SETS:
        R = []
        for s, d in D.items():
            c = d["cell"]; off, F, U, n = [], [], [], 0
            for p in PS[s]: o, e, u = lay(p*c, sorted({0, *t, *(-q for q in t)}), look); off += list(e); U += u; n += len(o)-1; F += list(np.abs(np.diff(at(np.maximum(d["H"], d["ice"]), o/c))))
            U = np.abs(U); R.append((np.median(off), np.percentile(off, 95), (U > .1).mean()*100, (np.array(F) > .5).mean()*100, *[(np.abs(U-q) < .1).mean()*100 for q in t]))
        print(f"{nm:16s}", "| off the line, middle", [round(float(r[0]), 1) for r in R], "| worst twentieth", [round(float(r[1]), 1) for r in R], "| turning pieces %", [round(float(r[2])) for r in R], "| ground steps over 0.5 m %", [round(float(r[3])) for r in R], "| each angle %", [[round(float(v)) for v in r[4:]] for r in R], flush=True)
