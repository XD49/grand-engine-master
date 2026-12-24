# ART-CLIFF-1d: the two hand ways of v05 with a stronger snow strip, and two flat rests in way B. blender -b --factory-startup -P way7.py -- [all | shape <blend>]
# Way A: the same rock as v05, new paint. Way B: ramps and rests. The strip in A is a straight wide gully; in B it turns from side to side with the ramps.
import sys, os; H7 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H7+"/../v05_way"]
import way as W; from way import *; C.H0 = H7
def rest(y, x, z, h, c, l, r, lip, bite, Q):
    """a flat floor about 3 m deep across most of the piece; the rock behind it stands nearly upright and closes again under the next row"""
    u = x-c; fl = h+.04*np.sin(2.1*x+Q); ends = sm(-l-.2, -l+.35, u+.10*np.sin(2.9*z+Q))*sm(r+.2, r-.35, u+.10*np.sin(3.7*z+Q)); face = h*SET/8; t = min(h+.1, 1.7)
    nose = lip+.12*np.interp(u, [-3.2, -1.1, -1.0, .9, 1.0, 3.2], [.6, -.3, .7, .1, -.8, .2]); jag = np.interp(u, [-3.4, -1.6, -1.5, .3, .45, 3.4], [.1, 0, -.22, -.12, .16, .02]); under = np.clip((z-(fl-t))/t, 0, 1)**.9
    out = np.where(z <= fl, np.minimum(y, y+(face-nose-y)*ends*under), y); k = np.clip((z-fl)/np.maximum(8+wave(x)-fl, .1), 0, 1)**(4 if h > 4 else 1.6); back = (face+bite+jag)*(1-k)+(SET-.1)*k
    return np.where(z > fl, y+(np.maximum(y, back)-y)*ends*np.clip((z-fl)/.2, 0, 1), out)
def wayb(x, z, s):
    y = C.steep(x, z, s)
    for q in s.get("rests", ()): y = rest(y, x, z, *q, s["seed"])
    for q in s["steps"]: y = HD.step(y, x, z, *q)
    return y
KIT = dict(W.KIT); B = dict(A, f=wayb)
KIT.update({
 P+"B1": dict(B, seed=97, steps=[(-.3, 2.6, 2.2, .8, .9, .34, .03), (.5, 2.5, 5.45, .8, .9, -.32, -.03)]),
 P+"B2": dict(B, seed=101, rests=[(2.8, -.1, 2.9, 2.9, 1.35, 1.75)], steps=[(-.5, 1.9, .55, .7, .85, .27, .03), (-1.5, 2.1, 5.85, .95, .85, -.22, -.03)]),
 P+"B3": dict(B, seed=103, top="NB", crisp=1, rests=[(.75, .7, 2.2, 2.7, 1.35, 1.75)], steps=[(.6, 1.9, 3.5, .7, .8, .24, .04)])})
NOW = [""]
def strip(p, mid, fine, big):
    """snow packed into the broken gully. A: straight. B: it swings with the ramps, whole height counted so the rows join"""
    n = NOW[0]; z = p[:, 2]+8*(int(n[-1])-1); c = -.35*np.sin(z*.9) if n[-2] == "A" else np.interp(z, [0, 2.6, 5.6, 8.8, 11, 13.6, 17, 19.6, 24], [-.8, 1.3, -1.3, 1.2, 0, -1.3, 0, 1.2, .8]); w = float(os.environ.get("WIDE", 1.0))
    e = 1-sm(1.9+w, 3.1+w, np.abs(p[:, 0]-c)); rib = np.abs(np.mod(p[:, 0]*.9+.35*np.sin(z*.8)+.5*(big-.5), 1)-.5); return .24+float(os.environ.get("MORE", .38))+1.0*(big-.5)+2.0*(mid-.5)+.8*(fine-.5)-.55*sm(.30, .5, rib)-1.1*(1-e)
old = C.paint
def paint(o, *a): NOW[0] = o.name; old(o, *a)
if __name__ == "__main__":
    C.paint = paint; C.PRE, C.BLEND, C.TRIS, C.DRAPE, C.STRIP, C.BAND, C.LOOK = "CliffRead", "CliffRead_v07.blend", 760, .5, strip, .9, 1.6; C.KIT = KIT; C.SHEETS = [("A", ["Hand_A1", "Hand_A2", "Hand_A3"]), ("B", ["Hand_B1", "Hand_B2", "Hand_B3"])]
    C.EXTRA = ("Cones", {P+"Cone_A": lambda n: cone(n, "A"), P+"Cone_B": lambda n: cone(n, "B")}, paint_cone); C.main()
