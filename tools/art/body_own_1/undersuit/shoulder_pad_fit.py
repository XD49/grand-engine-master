# SHOULDER-PAD weight fit. Plain skinning cannot keep a point on bent cloth: a pad vertex with the cloth's blended weights drifts off the
# surface where the corners' bones disagree (measured: 8.5 mm lift, 11 mm sink with the arms up). So each pad vertex gets the bone weights
# (max 4, >= 0, sum 1) that best keep it at its own spot on the cloth - the point under it on the deformed cloth triangle, plus its rest
# height along the deformed cloth normal - over ~30 training poses; drift along the normal (lift/sink, what shows) counts PAD_NW (4) x sliding (Mixamo clips, arms up 30/60/90, the game's 18 exported poses).
# Run: blender -b Suit_pd1.blend -P shoulder_pad_fit.py -- <out .blend>
import bpy, os, sys, itertools, numpy as np
from mathutils import Vector as V, Matrix
from mathutils.bvhtree import BVHTree
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import shoulder_pad_poses as SP
OUT = sys.argv[sys.argv.index("--") + 1]; NW = float(os.environ.get("PAD_NW", "4"))
SU = bpy.data.objects["PL_UnderSuit"]; ARM = bpy.data.objects["Armature"]; me = SU.data
pid = sorted(set(i for p in me.polygons if p.material_index == 1 for i in p.vertices)); ps = set(pid)
cl = [p for p in me.polygons if not (set(p.vertices) & ps)]
TRI = [(p.vertices[0], p.vertices[k], p.vertices[k + 1]) for p in cl for k in range(1, len(p.vertices) - 1)]
SP.reset(ARM); P0 = [v.co.copy() for v in me.vertices]; T0 = BVHTree.FromPolygons(P0, TRI)
def bary(p, a, b, c):
    v0, v1, v2 = b - a, c - a, p - a; d00, d01, d11, d20, d21 = v0.dot(v0), v0.dot(v1), v1.dot(v1), v2.dot(v0), v2.dot(v1); dn = d00 * d11 - d01 * d01
    v = (d11 * d20 - d01 * d21) / dn; w = (d00 * d21 - d01 * d20) / dn; return np.array((1 - v - w, v, w))
# per pad vertex: rest triangle, barycentric, height over the cloth
ANC = {}
for i in pid:
    q, n, f, d = T0.find_nearest(P0[i]); t = TRI[f]; b = np.clip(bary(q, *[P0[j] for j in t]), 0, 1); b /= b.sum()
    nn = sum((me.vertices[j].normal * b[k] for k, j in enumerate(t)), V()).normalized(); ANC[i] = (t, b, (P0[i] - q).dot(nn))
BN = [b.name for b in ARM.data.bones if b.use_deform]; GI = {vg.name: vg.index for vg in SU.vertex_groups}
# candidate bones per vertex: the anchor corners' bones + their parents + children in the same chain
def cands(i):
    s = set()
    for j in ANC[i][0]:
        for g in me.vertices[j].groups:
            if g.weight > .01: s.add(SU.vertex_groups[g.group].name)
    ext = set(s)
    for n in s:
        b = ARM.data.bones.get(n)
        if b and b.parent: ext.add(b.parent.name)
        if b: ext |= {c.name for c in b.children}
    return sorted(x for x in ext if x in GI and x in BN)
C = {i: cands(i) for i in pid}
POS = SP.poses(ARM, train=True); rows = {i: [] for i in pid}; tgt = {i: [] for i in pid}
dg = bpy.context.evaluated_depsgraph_get()
for name, setp in POS:
    setp(); dg.update(); e = SU.evaluated_get(dg); m = e.to_mesh(); Pp = [v.co.copy() for v in m.vertices]; Np = [v.normal.copy() for v in m.vertices]; e.to_mesh_clear()
    M = {n: (SU.matrix_world.inverted() @ ARM.matrix_world @ ARM.pose.bones[n].matrix @ ARM.data.bones[n].matrix_local.inverted() @ ARM.matrix_world.inverted() @ SU.matrix_world) for n in BN}
    for i in pid:
        t, b, h = ANC[i]; q = sum((Pp[j] * b[k] for k, j in enumerate(t)), V()); n = sum((Np[j] * b[k] for k, j in enumerate(t)), V()).normalized()
        t1 = n.orthogonal().normalized(); t2 = n.cross(t1); B3 = np.array([list(n * NW), list(t1), list(t2)])          # lift/sink weighted NW x over sliding
        tgt[i].append(B3 @ np.array(q + n * h)); rows[i].append(B3 @ np.array([list(M[c] @ P0[i]) for c in C[i]]).T)
print("FIT poses", len(POS), "pad verts", len(pid))
def solve(A, y, idx):
    # min |A[:,idx] w - y|, sum w = 1 (KKT); reject negatives
    Ak = A[:, idx]; k = len(idx); K = np.zeros((k + 1, k + 1)); K[:k, :k] = Ak.T @ Ak; K[:k, k] = 1; K[k, :k] = 1
    r = np.zeros(k + 1); r[:k] = Ak.T @ y; r[k] = 1
    try: w = np.linalg.solve(K + np.eye(k + 1) * 1e-10 * np.r_[np.ones(k), 0], r)[:k]
    except np.linalg.LinAlgError: return None, 1e9
    if (w < -1e-6).any(): return None, 1e9
    return w, float(np.sum((Ak @ w - y) ** 2))
err0, err1 = [], []; newW = {}
for i in pid:
    A = np.vstack(rows[i]); y = np.concatenate(tgt[i]); cs = C[i]
    w0 = np.array([sum(g.weight for g in me.vertices[i].groups if SU.vertex_groups[g.group].name == c) for c in cs]); err0.append(np.sqrt(np.max(((A @ w0 - y).reshape(-1, 3) ** 2).sum(1))))
    best = (None, 1e18, None)
    for k in range(1, min(4, len(cs)) + 1):
        for idx in itertools.combinations(range(len(cs)), k):
            w, e = solve(A, y, list(idx))
            if w is not None and e < best[1]: best = (w, e, idx)
    w, e, idx = best; full = np.zeros(len(cs)); full[list(idx)] = w; newW[i] = {cs[j]: float(full[j]) for j in range(len(cs)) if full[j] > 1e-4}
    err1.append(np.sqrt(np.max(((A @ full - y).reshape(-1, 3) ** 2).sum(1))))
for i, w in newW.items():
    for g in list(me.vertices[i].groups): SU.vertex_groups[g.group].remove([i])
    s = sum(w.values())
    for n, x in w.items(): SU.vertex_groups[GI[n]].add([i], x / s, "REPLACE")
e0, e1 = np.array(err0) * 1000, np.array(err1) * 1000
print(f"FIT worst-pose weighted drift per vertex mm (normal x{NW:g}): before p50 {np.median(e0):.1f} p90 {np.percentile(e0, 90):.1f} max {e0.max():.1f} | after p50 {np.median(e1):.1f} p90 {np.percentile(e1, 90):.1f} max {e1.max():.1f}")
SP.reset(ARM); bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True); print("FIT SAVED", OUT)
