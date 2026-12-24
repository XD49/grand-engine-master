# ART-CLIFF-6: step columns, where one level stretch of cliff meets the next one 2 m higher or lower. blender -b --factory-startup -P step.py -- [all | shape <blend> | push] (push = the painted level pieces again, only the last step)
# A step column = three rows, 8 m wide, the same sides as every other piece. Its low side joins the low stretch, its high side joins the stretch that stands LIFT m higher.
# Built and painted level, then pushed up along one crack: the rock beside the crack keeps its shape, only the crack itself is stretched. Up = higher to the right (seen from the front), Down = higher to the left (same rock).
import sys, os; H11 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H11+"/../v02", H11+"/../v04_ledge", H11+"/../v06_top"]
import cliff2 as C, face as F, ledge as LG, top as TP, numpy as np; from cliff2 import *; C.H0 = H11
LIFT = 2.0; ST = 131-1
LOOKS = {                                                                 # c: where the crack is, w: half its width, lift is done inside c -+ w
 "Gully": dict(c=.35, w=.75, seeds=(131, 137, 139), top="SG"),
 "Nose": dict(c=1.75, w=.55, seeds=(151, 157, 163), top="SN")}
# the piece's own top line, before the push: no notch (a notch is the sign of a hand way)
LG.TOPS.update(SG=[(-4, 0), (-3.0, .3), (-2.1, .1), (-1.9, .65), (-.6, .85), (-.4, .45), (.9, .15), (1.1, -.35), (2.6, -.5), (2.8, .1), (4, 0)],
               SN=[(-4, 0), (-3.1, -.3), (-2.0, -.1), (-1.8, .75), (-.7, 1.25), (.6, .95), (.8, .55), (1.6, .25), (2.4, -.45), (3.3, -.1), (4, 0)])
def lift(x, look, d, wide=0.):
    """how far a point is pushed up. d = 1: the right side is higher, d = -1: the left side. wide: metres added to the ramp's half width (the snow behind the top)"""
    q = LOOKS[look]; t = sm(q["c"]-q["w"]-wide, q["c"]+q["w"]+wide, np.asarray(x, float)); return LIFT*(t if d > 0 else 1-t)
def shape(x, z, look):
    """metres added to the plain face over the whole height, z from 0 to 24 (+ = back into the rock)"""
    q = LOOKS[look]
    if look == "Gully":                                                    # a deep crack along the fault, widest low down, closed by a wedged block near the top
        c = q["c"]+.16*np.sin(z*.42+1)+.07*np.sin(z*1.3); w = .95-.012*z; a = np.abs(x-c); deep = 2.3*sm(23.2, 20.6, z)*(1-.12*sm(9, 15, z)); y = deep*np.clip(1.42-a/w, 0, 1)**.8
        chock = np.clip(1.25-np.abs(z-13.2-.25*(x-c))/1.25, 0, 1)*np.clip(1.5-a/.9, 0, 1); return y-1.0*chock-.40*np.clip(1-np.abs(x+1.75)/.75, 0, 1)
    l, r = -1.95+.10*np.sin(z*.5), 1.35+.08*np.sin(z*.6+2); nose = sm(l-.35, l+.30, x)*sm(r+.32, r-.22, x); prow = np.clip(1-np.abs(x-(-.35+.12*np.sin(z*.35)))/1.7, 0, 1); y = -(1.15+.75*prow)*nose     # a thick pillar standing out of the wall, a crack on its high side
    return y+.9*np.clip(1.3-np.abs(x-q["c"]-.05*np.sin(z*.9))/.42, 0, 1)*sm(23.6, 21.5, z)
COL_ = {}
def column(look):
    """the whole 24 m as one height picture, so nothing can become a hold where two rows meet; then cut into rows"""
    if look in COL_: return COL_[look]
    x0 = np.linspace(-4, 4, C.NX)[:, None]; Y = []
    for r, sd in enumerate(LOOKS[look]["seeds"]):
        x, y, z = old({"f": C.steep, "seed": sd, "cracks": [], "broad": []}); Y.append(y[:, (1 if r else 0):]+SET*r)
    n = int(1.4/(8/ST)); Y = np.concatenate(Y+[Y[-1][:, -1:]+.25*8/ST*np.arange(1, n+1)[None, :]], 1); Z = np.arange(Y.shape[1])[None, :]*8/ST+wave(x0); X = x0*np.ones((1, Y.shape[1])); m = F.sm(0, .5, 4-np.abs(X)); Q = F.noledge(Y+m*shape(X, Z-wave(x0), look), Z)
    e = np.abs(Q-Y)[[0, -1]].max(); print("COLUMN", look, "sides changed by %.4f m" % e, "| deepest %.2f, furthest out %.2f m" % ((Q-Y).max(), (Q-Y).min())); COL_[look] = (X, Q, Z); return COL_[look]
old = C.grid
def grid(s):
    if "look" not in s: return old(s)
    X, Q, Z = column(s["look"]); r = s["row"]; k = slice(r*ST, (r+1)*ST+1)
    if r < 2: return X[:, k], Q[:, k]-SET*r, Z[:, k]-8*r
    T = np.array(LG.TOPS[s["top"]]); z0, z1 = Z[:, 2*ST:2*ST+1]-16, 8+np.interp(X[:, :1], T[:, 0], T[:, 1]); z = z0+(z1-z0)*np.linspace(0, 1, C.NZ)[None, :]
    return X[:, k], np.stack([np.interp(z[i], Z[i]-16, Q[i]-4) for i in range(C.NX)]), z
C.grid = grid
KIT = {f"Cliff_Steep_Step_{L}{r+1}": dict(look=L, row=r, seed=LOOKS[L]["seeds"][r], cracks=[], broad=[], back=6.2, **(dict(top=LOOKS[L]["top"], crisp=1) if r == 2 else {})) for L in LOOKS for r in range(3)}
HALFW = 2.15                                                              # behind the top edge the 2 m are climbed over 4.3 m, HALFW on each side of the crack; the snow and the ground do the same
def wide(look, t): return (HALFW-LOOKS[look]["w"])*sm(.3, 3.0, np.asarray(t, float))
def push(me, s, d):
    k = s["look"]; W = lambda c: 0.
    if s["row"] == 2: X, Q, Z = grid(s); W = lambda c: float(wide(k, c.y-np.interp(c.x, X[:, -1], Q[:, -1]))*sm(-1.2, -.2, c.z-np.interp(c.x, X[:, -1], Z[:, -1])))      # only the flat top behind the edge
    for v in me.vertices: v.co.z += float(lift(v.co.x, k, d, W(v.co)))
    me.update()
def twins(o, s):
    """the painted level piece -> its Up and its Down piece"""
    out = []
    for tag, d in (("Up", 1), ("Down", -1)):
        q = bpy.data.objects.new(f"Cliff_Step_{s['look']}_{tag}{s['row']+1}", o.data.copy()); bpy.context.scene.collection.objects.link(q); q.data.name = q.name; push(q.data, s, d); out.append(q)
    return out
if __name__ == "__main__":
    ALL = C.MODE == "all"; C.PRE, C.BLEND, C.TRIS, C.DRAPE = "CliffStep", "CliffStep_level.blend", 760, .22; C.KIT, C.SHEETS = KIT, [("All", ["Step_"+L+str(r) for L in LOOKS for r in (1, 2, 3)])]
    if C.MODE == "push":
        ALL = True; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete()
        with bpy.data.libraries.load(H11+"/CliffStep_level.blend") as (s, t): t.objects = [n for n in s.objects if n in KIT]
        [bpy.context.scene.collection.objects.link(o) for o in t.objects]
    else: C.main()
    lev = [bpy.data.objects[n] for n in KIT]; new = [q for o in lev for q in twins(o, KIT[o.name])]                # the kit's own main builds and paints the level pieces; the push comes after it
    [os.remove(f"{H11}/{n}.fbx") for n in KIT if os.path.exists(f"{H11}/{n}.fbx")]      # only the pushed pieces go to the game, written by game11.py
    [bpy.data.objects.remove(o) for o in lev]; bpy.ops.wm.save_as_mainfile(filepath=H11+"/CliffStep_v11.blend" if ALL else sys.argv[-1])
