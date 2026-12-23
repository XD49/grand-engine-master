# ART-CLIFF-1b: hand-way pieces, the same rock as the steep ones (v02), broken into uneven steps a bare hand can take. blender -b --factory-startup -P hand.py -- [all | shape <blend>]
# Same border on all four sides as v02, so they stand anywhere in a steep line. Hand_1, Hand_2, Hand_3 are the first, second and third row of one hand way.
import sys, os; H1 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H1+"/../v02"]
import cliff2 as C; from cliff2 import *; C.H0 = H1
def step(y, x, z, c, w, h, lip, bite, tilt, turn=0.):
    """one broken-out block: a floor at height h, lip in front of the face, the rock behind it standing upright until the face has leaned back to it"""
    e = w-np.abs(x-c-.10*np.sin(3.1*z+h)); side = sm(0, .22, e); fl = h+tilt*(x-c); f0 = np.take_along_axis(y, np.clip(np.argmin(np.abs(z-fl), axis=1), 0, z.shape[1]-1)[:, None], 1); f0 = np.where(np.abs(x-c) < w, f0, 0); ok = side[:, :1] > 0; base = float(np.median(f0[:, 0][np.abs(x[:, 0]-c) < w*.8]))+0*x+turn*(x-c)
    t = 1.5; under = np.clip((z-(fl-t))/t, 0, 1); out = np.where((z <= fl) & (z > fl-t), np.minimum(y, y+(base-lip-y)*side*under**.8), y); back = np.where(z > fl, base+bite, -9.); up = np.clip((z-fl)/.16, 0, 1); return np.where(z > fl, np.maximum(out, out+(back-out)*side*up), out)
def hand(x, z, s):
    y = (C.shelf if "floor" in s else C.steep)(x, z, s)
    for q in s["steps"]: y = step(y, x, z, *q)
    return y
P = "Cliff_Hand_"
KIT = {
 #        middle, half width, height, lip, bite, tilt, turn
 P+"1": dict(f=hand, seed=71, floor=5.75, taper=2.0, mid=.1, cracks=[], broad=[], back=5.0, steps=[(-2.1, 1.05, 1.45, .75, .75, .10, .05), (-.1, 1.0, 2.35, .6, .75, .17, -.06), (1.9, 1.35, 3.35, .65, .75, .09, .06), (-1.6, .8, 4.1, .5, .6, .15, .05)]),
 P+"2": dict(f=hand, seed=73, floor=3.9, taper=1.5, mid=-.2, cracks=[], broad=[], back=5.0, steps=[(1.5, 1.5, .4, .55, .8, .13, -.05), (-.7, .85, 1.5, .50, .75, .08, .05), (-2.2, 1.0, 2.55, .60, .7, .16, .05), (1.9, .8, 2.3, .45, .6, .12, 0), (-1.3, 1.5, 5.75, .55, .75, .10, .05), (1.4, 1.1, 6.95, .55, .65, .12, -.05)]),
 P+"3": dict(f=hand, seed=79, floor=1.65, taper=1.2, mid=.2, cracks=[], broad=[], back=5.0, steps=[(2.3, .75, 1.0, .45, .6, .12, 0), (1.3, 1.4, 4.45, .65, .8, .14, -.05), (-.9, .9, 5.2, .55, .7, .08, .05), (-1.9, 1.3, 6.4, .55, .55, .15, .05)])}
if __name__ == "__main__":
    C.PRE, C.BLEND, C.TRIS, C.DRAPE = "CliffHand", "CliffHand_v03.blend", 900, .38; C.KIT, C.SHEETS = KIT, [("Hand", ["Hand_1", "Hand_2", "Hand_3"])]
    C.main()
