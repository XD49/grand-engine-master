# ART-CLIFF-2b: shelves as broken ledges with an open top, and two more tops for the uppermost row. The same rock and the same ends as v02. blender -b --factory-startup -P ledge.py -- [all | shape <blend>]
import sys, os; H2 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H2+"/../v02"]
import cliff2 as C, face as F, numpy as np; from cliff2 import *; C.H0 = H2
def ledge(x, z, s):
    """a thick bed sticks out and has broken off above: floor about 3 m deep, uneven back, the rock over it leans out again to the row above. Runs out thin to one side"""
    y = C.steep(x, z, s); h, c, l, r, lip, bite, tilt, Q = (s[k] for k in ("floor", "mid", "left", "right", "lip", "bite", "tilt", "seed")); u = x-c; fl = h+tilt*u+.07*np.sin(2.3*x+Q)
    ends = sm(-l-.25, -l+s["thin"][0], u+.12*np.sin(2.9*z+Q))*sm(r+.25, r-s["thin"][1], u+.10*np.sin(3.7*z+Q)); face = h*SET/8
    jag = np.interp(u, [-3.4, -1.9, -1.8, -.4, -.25, 1.2, 1.35, 3.4], np.array([.25, .05, -.55, -.35, .3, .1, -.45, -.15])*(1 if Q % 2 else -1))       # the back is broken in steps
    nose = lip+.22*np.interp(u, [-3.2, -1.1, -1.0, .9, 1.0, 3.2], [.6, -.2, .7, .1, -.8, .2]); t = s["taper"]; under = np.clip((z-(fl-t))/t, 0, 1)**1.15
    out = np.where(z <= fl, np.minimum(y, y+(face-nose-y)*ends*under), y); top = 8+wave(x); k = np.clip((z-fl)/np.maximum(top-fl, .1), 0, 1); back = (face+bite+jag)*(1-k**1.6)+(SET-.1)*k**1.6
    return np.where(z > fl, y+(np.maximum(y, back)-y)*ends*np.clip((z-fl)/.22, 0, 1), out)
TOPS = {"D": [(-4, 0), (-3.1, .15), (-2.9, -.55), (-1.2, -.35), (-1.0, .25), (.9, .55), (1.1, -.1), (2.6, .1), (2.8, -.35), (4, 0)],
        "E": [(-4, 0), (-3.2, .3), (-2.2, .75), (-.7, .95), (-.5, .45), (1.4, .2), (1.6, -.5), (2.9, -.7), (3.1, -.15), (4, 0)]}
def grid(s, old=C.grid):
    if "top" not in s: return old(s)
    x = np.linspace(-4, 4, C.NX)[:, None]*np.ones((1, C.NZ)); T = np.array(TOPS[s["top"]]); z0, z1 = wave(x), 8+np.interp(x, T[:, 0], T[:, 1]); z = z0+(z1-z0)*np.linspace(0, 1, C.NZ)[None, :]     # nothing stands on this piece, so its top line is free; only its ends are shared
    zz = np.linspace(0, 8, C.NZ)[None, :]+z0; xb, yb, _ = old({**s, "top": None} if False else {k: v for k, v in s.items() if k != "top"}); y = np.empty_like(z)
    for i in range(C.NX): y[i] = np.where(z[i] <= zz[i, -1], np.interp(z[i], zz[i], yb[i]), yb[i, -1]+(z[i]-zz[i, -1])*.25)
    return x, y, z
C.grid = grid
P = "Cliff_Steep_"; L = dict(f=ledge, cracks=[], broad=[], back=5.2)
KIT = {
 P+"Ledge_6": dict(L, seed=41, floor=5.75, taper=5.2, mid=-.3, left=2.9, right=3.0, thin=(.35, 1.5), lip=1.55, bite=1.5, tilt=.11),
 P+"Ledge_4": dict(L, seed=44, floor=3.9, taper=3.5, mid=.5, left=2.5, right=2.3, thin=(1.3, .3), lip=1.35, bite=1.65, tilt=.09),
 P+"Ledge_2": dict(L, seed=47, floor=2.05, taper=1.9, mid=-.6, left=2.1, right=3.1, thin=(.4, 1.9), lip=1.15, bite=1.8, tilt=.13),
 P+"Top_D": dict(f=C.steep, seed=83, top="D", cracks=[([(1, .6), (4, .2), (4.4, .8), (7, .5)], .45)], broad=[(-1.0, 1.4, .8), (2.8, 1.0, -.6)]),
 P+"Top_E": dict(f=C.steep, seed=89, top="E", cracks=[([(1, -.2), (6, -.7)], .4)], broad=[(.9, 1.5, -.8), (-1.9, .9, .6)])}
if __name__ == "__main__":
    C.PRE, C.BLEND, C.TRIS, C.DRAPE = "CliffLedge", "CliffLedge_v04.blend", 640, .22; C.KIT, C.SHEETS = KIT, [("Ledges", ["Ledge_6", "Ledge_4", "Ledge_2", "Top_D", "Top_E"])]
    C.main()
