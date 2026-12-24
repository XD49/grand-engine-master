# blender -b --factory-startup -P render14.py -- <out folder> [far]      walls that bend softly with the 15 degree pieces; "far" = near pieces against far pieces at the swap
import sys, os, math, numpy as np; H14 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H14+"/../v08_game", H14+"/../v10_far"]; A14 = sys.argv[sys.argv.index("--")+1:]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A14[0]]
import render8 as R8, bpy
for p in ("CliffTurn15_v14.blend", "CliffTurn15Far_v14.blend", *os.environ.get("MORE14", "").split()):      # MORE14: further pieces, they must be here before render10 gives every paint its fog
    with bpy.data.libraries.load(H14+"/"+p) as (s, d): names = [n for n in s.objects if not n.startswith("COL_")]; d.objects = names[:]
    for n, o in zip(names, d.objects):
        R8.D[n] = o; m = o.data.materials[0]
        if "Snow" in n: o.data.materials.clear(); o.data.materials.append(R8.MATS["snow"])
        elif m not in R8.seen: R8.seen.add(m); R8.fog(m, m.node_tree.nodes["Principled BSDF"])
from render10 import *; aim = look; from mathutils import Matrix, Vector as V
MID, TOP = ("ABC", "CAB"), "BDAECBADCE"
def path(seq, org=(0, 0), h0=None):
    """places of the columns: (middle, heading, turn), the wall centred on org"""
    h = -sum(seq)/2 if h0 is None else h0; p = V((0, 0, 0)); out = []; u = lambda q: V((math.cos(math.radians(q)), math.sin(math.radians(q)), 0))
    for a in seq: c = p+u(h)*4; out.append([c, h, a]); h += a; p = c+u(h)*4
    m = (out[0][0]+out[-1][0])/2; m = V((m.x, out[len(out)//2][0].y, 0))-V((*org, 0))
    for q in out: q[0] = q[0]-m
    return out
EYE = [None, 0]
def piece(n, c, h, y, z):
    q = math.radians(h); w = c+V((-math.sin(q), math.cos(q), 0))*y; far = EYE[0] and math.hypot(w.x-EYE[0][0], w.y-EYE[0][1]) >= EYE[1] and "Cliff_"+n+"_Far" in D; o = D["Cliff_"+n+("_Far" if far else "")].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (w.x, w.y, z); o.rotation_euler = (0, 0, q)
def wall(P):
    for i, (c, h, a) in enumerate(P):
        for r in range(3):
            t = {15: "Turn15_Out", -15: "Turn15_In", 45: "Out", -45: "In"}.get(a); n = f"Steep_{t}_Row{r+1}" if t else "Steep_"+(MID[r][i % 3] if r < 2 else "Top_"+TOP[i % 10]); piece(n, c, h, 2*r, 8*r)
        piece("Snow_Cap_"+(t or TOP[i % 10]), c, h, 4, 16)
def ground(P):
    """a level foot and a level top that follow the wall"""
    ln = [(c+V((math.cos(math.radians(h+b)), math.sin(math.radians(h+b)), 0))*s, h+b) for c, h, a in P for s, b in ((-4, 0), (-2, 0), (0, a/2), (2, a), (4, a))]; e0, e1 = ln[0], ln[-1]; far = lambda e, s: (e[0]+V((math.cos(math.radians(e[1])), math.sin(math.radians(e[1])), 0))*s*300, e[1]); ln = [far(e0, -1)]+ln+[far(e1, 1)]
    ln = ln[:1]+[q for o, q in zip(ln, ln[1:]) if (q[0]-o[0]).length > .01]
    A, B_ = np.array([p[:2] for p, _ in ln[:-1]]), np.array([p[:2] for p, _ in ln[1:]]); xs = np.unique(np.r_[np.arange(-300, -100, 10.), np.arange(-100, 100.1, 1.), np.arange(110, 301, 10.)]); ys = np.unique(np.r_[np.arange(-60, 60.1, 1.), np.arange(70, 301, 10.)]); X, Y = np.meshgrid(xs, ys, indexing="ij"); Q = np.stack([X, Y], 2)[:, :, None]; e = B_-A; t = np.clip(((Q-A)*e).sum(3)/(e*e).sum(1), 0, 1); r = Q-A-t[..., None]*e; dd = np.hypot(r[..., 0], r[..., 1]); k = dd.argmin(2)[..., None]; dist = np.take_along_axis(dd, k, 2)[..., 0]; sg = np.take_along_axis(e[:, 0]*r[..., 1]-e[:, 1]*r[..., 0], k, 2)[..., 0]; d = np.where(sg > 0, dist, -dist)      # metres behind the wall's line
    Z = 23.85+.06*np.maximum(d-10, 0)+.25*noise(X, Y)*ss(9, 13, d); n, m = X.shape; ok = d > 8.3; F_ = [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1) if ok[i:i+2, j:j+2].all()]
    for v, f in ((np.stack([X, Y, Z], 2).reshape(-1, 3).tolist(), F_), ([(-500, -500, .1), (500, -500, .1), (500, 300, .1), (-500, 300, .1)], [(0, 1, 2, 3)])):
        me = bpy.data.meshes.new("g"); me.from_pydata([tuple(q) for q in v], [], f); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("g", me); sc.collection.objects.link(o); OBJ.append(o)
SOFT = (0, 0, 15, 0, 15, 0, 0, -15, 0, -15, -15, 0, 0, 15, 0, 15, 0, 0); HARD = (0, 0, 0, 0, 45, 0, 0, 0, 0, -45, -45, 0, 0, 0, 45, 0, 0, 0)
def scene(seq, e=None, d=0): clear(); EYE[:] = [e, d]; P = path(seq); wall(P); ground(P); return P
if __name__ == "__main__" and "far" in A14:
    R(1920, 1080); D0 = 210.
    for v, an in (("front", 90), ("side45", 45), ("side20", 20)):
        a = math.radians(an); e = (-D0*math.cos(a), -D0*math.sin(a)-10, 3)
        for t, d in (("near", 1e9), ("far", D0-14)):
            scene(SOFT, e, d); air("game"); aim(e, (0, 0, 12), 70)
            for h in (30, 40): lift(h); shoot(f"{OUT}/far_{v}_{h}_{t}.png")
        for h in (30, 40): print("CHANGE", v, "foot", h, "worst patch %.2f" % change(f"{OUT}/far_{v}_{h}_near.png", f"{OUT}/far_{v}_{h}_far.png")[2])
    sys.exit()
if __name__ == "__main__":
    R(1600, 900); lift(0)
    for nm, seq in (("soft", SOFT), ("hard", HARD)):
        P = scene(seq); air("clear"); aim((6, -58, 5), (4, 0, 11), 85); shoot(f"{OUT}/{nm}_front.png"); aim((0, -48, 62), (0, 2, 8), 85); shoot(f"{OUT}/{nm}_above.png")
        if nm == "hard": continue
        air("game"); aim((6, -58, 3), (4, 0, 11), 85); shoot(f"{OUT}/soft_fog.png"); air("clear")
        for t, i in (("out", 4), ("in", 9)):
            c, h, a = P[i]; q = math.radians(h+a/2); n = V((-math.sin(q), math.cos(q), 0)); s = V((math.cos(q), math.sin(q), 0)); bd = body(*(c-n*4-s*3)[:2], 0); bd.location.z = .12
            aim(tuple(c-n*24-s*6+V((0, 0, 4))), tuple(c+V((0, 0, 11))), 70); shoot(f"{OUT}/{t}_front.png"); aim(tuple(c-n*3-s*13+V((0, 0, 1.8))), tuple(c+s*3+n*1+V((0, 0, 7))), 75); shoot(f"{OUT}/{t}_walk.png"); aim(tuple(c+n*15-s*9+V((0, 0, 29))), tuple(c+n*3+s*2+V((0, 0, 23.5))), 70); shoot(f"{OUT}/{t}_top.png")
