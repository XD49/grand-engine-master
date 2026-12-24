# blender -b --factory-startup -P check.py      walks both paths and looks under every rock.
# Path: every 0.5 m, over 1.2 m of width, is there rock within 2.2 m over the snow, how steep is the step, how wide is the flat floor?   Rock: does the open lower edge of any rock show over the snow?
import bpy, os, json, math, numpy as np; from mathutils import Vector as V, Matrix; from mathutils.bvhtree import BVHTree
H = os.path.dirname(os.path.abspath(__file__)); h = np.load(H+"/../../../../reports/level/ld-cliff-patch-1/patch_height.npy")+np.load(H+"/heap.npy"); B = json.load(open(H+"/band.json")); P = np.load(H+"/paths.npy"); RI = json.load(open(H+"/../v02/rims.json")); RI.update(json.load(open(H+"/rims_path.json")))
with bpy.data.libraries.load(H+"/../v02/Lumps_v02.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("Rock_") and not n.endswith("_Far")]
LO_ = list(b.objects)
with bpy.data.libraries.load(H+"/PathRocks.blend") as (a, b): b.objects = [n for n in a.objects if n.startswith("Rock_") and not n.endswith("_Far")]
D = {o.name: ([v.co.copy() for v in o.data.vertices], [p.vertices[:] for p in o.data.polygons]) for o in LO_+list(b.objects)}
def hh(x, y): u, v = x/.5, y/.5; i, j = min(max(int(v), 0), 799), min(max(int(u), 0), 799); p, q = u-j, v-i; return float((h[i, j]*(1-p)+h[i, j+1]*p)*(1-q)+(h[i+1, j]*(1-p)+h[i+1, j+1]*p)*q)
vs, fs, bad = [], [], []
for o in B:
    M = Matrix.Translation((o["x"], o["y"], o["z"])) @ Matrix.Rotation(o["turn"], 4, "Z") @ Matrix.Scale(o["size"], 4)
    for e in ("", "_Snow"): v, f = D["Rock_"+o["lump"]+e+o["mesh"]]; n = len(vs); vs += [M @ q for q in v]; fs += [[i+n for i in p] for p in f]
    g = max((M @ V(q)).z-hh(*(M @ V(q)).xy) for q in RI[o["lump"]]["rim"])
    if g > 0: bad.append((round(g, 2), o["lump"], o["size"], o["x"], o["y"]))
T = BVHTree.FromPolygons(vs, fs); print("ROCKS", len(B), "with an open lower edge over the snow:", len(bad), sorted(bad, reverse=True)[:6])
for k in (0, 1):
    L = P[P[:, 2] == k][:, :2]; blocked = []; wide = []; z = [hh(*p) for p in L]
    for i in range(1, len(L)-1):
        d = L[i+1]-L[i-1]; d /= np.hypot(*d); n = np.array([-d[1], d[0]]); hit = 0
        for a in (-.6, -.3, 0, .3, .6):
            q = L[i]+n*a; r = T.ray_cast(V((*q, hh(*q)-.4)), V((0, 0, 1)), 2.6); hit |= r[0] is not None
        if hit: blocked.append(i*.5)
        w = [0, 0]
        for s in (0, 1):
            for m in range(1, 30):
                q = L[i]+n*(m*.1)*(1-2*s)
                if abs(hh(*q)-z[i]) > .25*max(1, m*.1) or T.ray_cast(V((*q, hh(*q)-.3)), V((0, 0, 1)), 2.4)[0]: break
                w[s] = m*.1
        wide.append(sum(w))
    print("PATH", k+1, "%.0f m, climbs %.0f m," % (len(L)*.5, z[-1]-z[0]), "rock in the way at", blocked, "steepest over 1 m %.0f deg" % max(math.degrees(math.atan(abs(z[i+2]-z[i]))) for i in range(len(z)-2)), "floor narrowest %.1f, half %.1f m wide" % (min(wide), np.median(wide)), "rocks within 4 m:", sum(o["kind"] in ("path", "wall") and min(np.hypot(*(L-[o["x"], o["y"]]).T)) < 6 for o in B))
