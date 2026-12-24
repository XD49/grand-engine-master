# ART-CLIFF-1e, shape test only: a notch twice as wide and deep, a cone twice as big, seen from far in the game's own fog. blender -b --factory-startup -P sign.py -- <out folder> [day] [night]
# The finished top pieces, caps and cones are bent into the new shape. No new models for the game.
import sys, os, numpy as np; H12 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H12+"/../v10_far", H12+"/../v05_way"]; A12 = sys.argv[sys.argv.index("--")+1:]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A12[0]]
from render10 import *; aim = look; OUT = A12[0]
OLD = dict(A=[(-4, 0), (-3.3, .35), (-2.5, .15), (-2.1, -1.2), (-1.7, -1.9), (.7, -2.05), (1.1, -1.1), (2.0, -.5), (2.3, .3), (3.3, .2), (4, 0)], B=[(-4, 0), (-3.2, -.2), (-1.4, .25), (-.9, -.9), (-.5, -1.7), (1.9, -1.9), (2.6, -1.2), (2.9, .3), (3.4, .4), (4, 0)])
NEW = dict(A=[(-4, 0), (-3.5, .35), (-3.1, .15), (-2.8, -2.4), (-2.5, -3.9), (2.1, -4.1), (2.5, -2.3), (3.0, -1.0), (3.2, .3), (3.6, .2), (4, 0)], B=[(-4, 0), (-3.6, -.1), (-3.0, .25), (-2.7, -1.8), (-2.3, -3.8), (2.3, -4.0), (2.9, -2.4), (3.2, .3), (3.6, .4), (4, 0)])
def bend(k):
    """near pieces of way k -> _Big: the top line lowered to the new one, the rock under it squeezed; the cone twice as big, leaning with the wall"""
    d = lambda x: np.interp(x, *zip(*OLD[k]))-np.interp(x, *zip(*NEW[k])); top = lambda x: 8+np.interp(x, *zip(*OLD[k]))
    for n in (f"Cliff_Hand_{k}3", f"Cliff_Snow_Cap_Hand_{k}"):
        o = D[n].copy(); o.data = o.data.copy(); D[n+"_Big"] = o
        for v in o.data.vertices: w = 1. if "Cap" in n else float(np.clip((v.co.z-.6)/(top(v.co.x)-.6), 0, 1)); g = float(d(v.co.x))*w; v.co.z -= g; v.co.y -= .25*g
        o.data.update()
    o = D["Cliff_Hand_Cone_"+k].copy(); o.data = o.data.copy(); D["Cliff_Hand_Cone_"+k+"_Big"] = o
    for v in o.data.vertices: z = v.co.z*2; v.co = (v.co.x*2, .9+(v.co.y-.9)*2+.25*max(z, 0), z)
    o.data.update()
[bend(k) for k in "AB"]
def show(k, notch, cone, ground=True):
    """ground False: behind the big notch the hill stands at its old height after 8 m"""
    big = lambda n, *a, **q: near_put(n+"_Big" if ("Cone" in n and cone or "Cone" not in n and notch) and "Cliff_"+n+"_Big" in D else n, *a, **q)
    old = R8.ground; m = -8.5 if k == "A" else -7.2
    R8.DIP = (m, 2.2, 5.0) if k == "A" else (m, 2.5, 4.5)
    if notch:
        R8.DIP = (-8.2, 4.8, 6.4)
        def deep(x, y):
            f, t = old(x, y); w = 3.0; dip = 2.05*ss(w+.6, 2.2, np.abs(x+8.2)); t = t-dip*(1 if ground else ss(16, 10, y)); t = t-(2.05*ss(w+.6, 2.2, np.abs(x+8.2))*(1-ss(20, 12, y)) if ground else 0); return np.where(y > R8.cut(x), t, f), t
        R8.ground = deep
    clear(); R8.put = big; R8.scene(k); R8.put = near_put; R8.ground = old
def tone(p, box): a = px(p); h = a.shape[0]; x0, y0, x1, y1 = box; return a[h-y1:h-y0, x0:x1]
if __name__ == "__main__":
    R(1920, 1080); TODO = [("before", 0, 0), ("notch", 1, 0), ("cone", 0, 1), ("both", 1, 1)]
    for k in "AB":
        for t, n, c in TODO+[("hillbehind", 1, 1)]:
            if t == "hillbehind" and k == "B": continue
            show(k, n, c, t != "hillbehind")
            if "day" in A12:
                for d in (150, 120, 90): air("game"); aim((-14, -d, 3), (0, 0, 12), 70); shoot(f"{OUT}/{k}_{t}_day{d}.png")
                air("clear"); aim((-14, -60, 3), (-6, 0, 12), 70); shoot(f"{OUT}/{k}_{t}_clear60.png")
            if "night" in A12 and t in ("before", "both"):
                for d in (150, 50, 35, 25): air("night"); aim((-14, -d, 2), (-8, 0, 14), 70); shoot(f"{OUT}/{k}_{t}_night{d}.png")
