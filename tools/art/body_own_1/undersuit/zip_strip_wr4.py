# SUIT ZIP-JOIN-2 (director 2 Jan: "I like the old zipper more. So it should be continue what we have below to the upper section."):
# zip_strip_wr3.py's ONE strip (bottom stop -> slider, on the cloth, no step at the collar base), but with the OLD chest zip's look:
#   * old width and depth: 11 mm across, 3.5 mm high (the old tube was 11 x 7 mm, half of it sunk in the cloth), smooth shaded;
#   * old material: every strip face uses one texel from the old tube's own UV island, the one closest to that island's mean
#     colour and metal/smoothness (at 256 the old painted teeth averaged into that plain dark metal); no checker, no painted tape
#     (paint_undersuit11.py), the same all the way up the collar;
#   * sections: 20 mm on the body, 7 mm on the collar (a smoother bend on a head turn);
#   * weights: blended from the nearest suit face's corners (wr3 took the one nearest vertex: stepped bend on a turn).
# Run: blender -b <Suit_wr2_lo.blend> -P zip_strip_wr4.py -- <suit tex dir> <out .blend>
import bpy, bmesh, sys, math, json
import numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree
TEXD, OUT = sys.argv[sys.argv.index("--") + 1:][:2]
PITCH, PITCH_C, ZC, HALF, RISE, TUCK = .020, .007, 1.43, .0055, .0035, .0005
su = bpy.data.objects["PL_UnderSuit"]; me = su.data; mw = su.matrix_world
me.calc_loop_triangles(); t0 = len(me.loop_triangles)
# ---- 1. delete the old chest tube
P = np.array([mw @ v.co for v in me.vertices]); kd = KDTree(len(P))
for i, p in enumerate(P): kd.insert(V(p), i)
kd.balance()
A = np.load("D:/Game Dev/art-out/body-own-1/us6/PL_UnderSuit.npz"); PARTS = json.load(open("D:/Game Dev/art-out/body-own-1/us6/info.json"))["parts"]
tube = set()
for t_ in np.nonzero(A["part"] == PARTS.index("zipper"))[0]:
    for c in A["pos"][t_]:
        _, j, d = kd.find(V(c.tolist()))
        if d < 1e-4: tube.add(j)
uvo = me.uv_layers.active.data; TUV = [tuple(uvo[l].uv) for p in me.polygons if all(v in tube for v in p.vertices) for l in p.loop_indices]
bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table()
bmesh.ops.delete(bm, geom=[bm.verts[j] for j in tube], context="VERTS"); bm.to_mesh(me); bm.free(); me.update()
me.calc_loop_triangles(); print("OLD TUBE verts", len(tube), "tris", t0 - len(me.loop_triangles))
# ---- 2. the path on the cloth
bm0 = bmesh.new(); bm0.from_mesh(me); bm0.transform(mw); bvh = BVHTree.FromBMesh(bm0)
P = np.array([mw @ v.co for v in me.vertices])
fr = (np.abs(P[:, 0]) < .02) & (P[:, 1] < -.05) & (P[:, 2] > 1.50); ztop = P[fr, 2].max()
def surf(z):
    hit = bvh.ray_cast(V((0, -.5, z)), V((0, 1, 0))); return hit[0], hit[1]
Z0, Z1 = .890, ztop - .014
zs = np.linspace(Z0, Z1, 600); H = [surf(z) for z in zs]
miss = [round(z, 3) for z, h in zip(zs, H) if h[0] is None]; assert not miss, miss
ys = np.array([h[0].y for h in H]); ns = np.array([tuple(h[1]) for h in H])
w = 5                                                                          # ~6 mm: a light smoothing only (a wider forward envelope
k = np.exp(-np.linspace(-2, 2, 2 * w + 1) ** 2); k /= k.sum()                 #  lifted it 15 mm over the under-chest hollow)
sm = np.convolve(np.pad(ys, w, mode="edge"), k, "valid"); sm = np.minimum(sm, ys)    # never under the cloth
nsm = np.stack([np.convolve(np.pad(ns[:, c], 3 * w, mode="edge"), np.ones(6 * w + 1) / (6 * w + 1), "valid") for c in range(3)], 1)
nsm[:, 0] = 0; nsm /= np.linalg.norm(nsm, axis=1, keepdims=True)
print("PATH lift over cloth mm: max", round((ys - sm).max() * 1000, 2), "mean", round((ys - sm).mean() * 1000, 2))
pts = np.stack([np.zeros_like(zs), sm, zs], 1); seg = np.linalg.norm(np.diff(pts, axis=0), axis=1); s = np.concatenate([[0], np.cumsum(seg)])
L = s[-1]; sc = float(np.interp(ZC, pts[:, 2], s)); n1 = max(1, round(sc / PITCH)); n2 = max(1, round((L - sc) / PITCH_C))
st = np.concatenate([np.linspace(0, sc, n1 + 1)[:-1], np.linspace(sc, L, n2 + 1)]); nsec = n1 + n2
C = np.stack([np.interp(st, s, pts[:, c]) for c in range(3)], 1); N_ = np.stack([np.interp(st, s, nsm[:, c]) for c in range(3)], 1)
def ysurf(x, z): return bvh.ray_cast(V((x, -.5, z)), V((0, 1, 0)))[0].y
lifted = 0.                                             # a section's chord must not pass under the cloth (the collar's bottom lip
for _ in range(4):                                      #  poked through between two stations at the collar base: a bow-tie)
    for i in range(nsec):
        for f in (.25, .5, .75):
            for x in (-HALF, 0., HALF):
                m = C[i] * (1 - f) + C[i + 1] * f; d = m[1] - ysurf(x, m[2]) + (.0012 if x == 0 else TUCK * .5)
                if d > 0: C[i, 1] -= d; C[i + 1, 1] -= d; lifted = max(lifted, d)
print("CHORD lift max mm", round(lifted * 1000, 2))
import os
if os.environ.get("ZS_DEBUG"):
    for c, n in zip(C, N_):
        if 1.40 < c[2] < 1.50: print("ST", np.round(c, 4), np.round(n, 3))
print("ZIP length", round(L, 3), "sections", nsec, "body", n1, "collar", n2)
# ---- 3. mesh
bm = bmesh.new(); X = V((1, 0, 0)); rows = []
for c, n in zip(C, N_):
    c = V(c); n = V(n).normalized()
    rows.append((bm.verts.new(c - X * HALF - n * TUCK), bm.verts.new(c + n * RISE), bm.verts.new(c + X * HALF - n * TUCK)))
metal, tape = [], []
for i in range(nsec):
    (l0, m0, r0), (l1, m1, r1) = rows[i], rows[i + 1]
    fl = bm.faces.new([l0, l1, m1, m0]); fr_ = bm.faces.new([m0, m1, r1, r0])
    tape.extend((fl, fr_))                                                     # 'tape' = the plain old-tube texel here
def box(c, side, up, nrm, w, h, d):
    vs = [bm.verts.new(c + side * (sx * w / 2) + up * (sy * h / 2) + nrm * (sz * d / 2)) for sx in (-1, 1) for sy in (-1, 1) for sz in (-1, 1)]
    fs = [bm.faces.new([vs[i] for i in f]) for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3))]
    metal.extend(fs); return fs
def frame(i, j):
    up = (V(C[j]) - V(C[i])).normalized(); n = V(N_[i]).normalized(); return up.cross(n).normalized(), up, n
sd, up, n = frame(0, 1); stopf = box(V(C[0]) + n * .0015, sd, up, n, .012, .006, .004)               # bottom stop
for f in stopf: metal.remove(f); tape.append(f)
sd, up, n = frame(-2, -1); top = V(C[-1]) + n * .0030 + up * .004
box(top, sd, up, n, .010, .012, .004)                                                                  # slider
box(top - up * .017 + n * .0022, sd, up, n, .008, .020, .0016)                                         # pull tab hanging from it
bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
for f in tape: f.smooth = True
mids = set(f for f in metal); bm.faces.index_update(); metal_ids = {f.index for f in mids}
zm = bpy.data.meshes.new("zip_strip"); bm.to_mesh(zm); bm.free(); zo = bpy.data.objects.new("zip_strip", zm); bpy.context.scene.collection.objects.link(zo)
zo.matrix_world = mw.copy(); zm.transform(mw.inverted())
# UVs: one metal tooth texel, one dark tape texel (the same two for every section)
ms = bpy.data.images.load(TEXD + "/PL_UnderSuit_MS.png"); n_ = ms.size[0]; a = np.array(ms.pixels[:]).reshape(n_, n_, 4)[..., 0]
al = np.array(bpy.data.images.load(TEXD + "/PL_UnderSuit_A.png").pixels[:]).reshape(n_, n_, 4)[..., :3]
def pick(ok):
    ok3 = ok.copy()
    for dy in (-1, 0, 1):
        for dx in (-1, 0, 1): ok3 &= np.roll(ok, (dy, dx), (0, 1))
    ys_, xs_ = np.nonzero(ok3 if ok3.any() else ok); return ((xs_[0] + .5) / n_, (ys_[0] + .5) / n_), bool(ok3.any())
grey = np.abs(al[..., 0] - al[..., 2]) < .04
uvm = pick((a > .6) & grey & (al.mean(2) > .3))
sm_ = np.array(ms.pixels[:]).reshape(n_, n_, 4)[..., 3]
ix = np.array([(min(n_ - 1, int(u * n_)), min(n_ - 1, int(v * n_))) for u, v in TUV])
fa = np.stack([al[ix[:, 1], ix[:, 0]].mean(1), a[ix[:, 1], ix[:, 0]], sm_[ix[:, 1], ix[:, 0]]], 1); mu = fa.mean(0)
b_ = int(np.argmin(((fa - mu) ** 2).sum(1))); uvt = (((ix[b_, 0] + .5) / n_, (ix[b_, 1] + .5) / n_), True)
print("OLD TUBE texels", len(ix), "mean grey/metal/smooth", np.round(mu, 3), "picked", np.round(fa[b_], 3))
print("UV metal", uvm, "tape", uvt)
uvl = zm.uv_layers.new(name=me.uv_layers.active.name)
for p in zm.polygons:
    for l in p.loop_indices: uvl.data[l].uv = uvm[0] if p.index in metal_ids else uvt[0]
zm.materials.append(me.materials[0])
# weights: nearest suit vertex
kd = KDTree(len(me.vertices))
for i, v in enumerate(me.vertices): kd.insert(v.co, i)
kd.balance(); names = [g.name for g in su.vertex_groups]
for g in names: zo.vertex_groups.new(name=g)
bvl = BVHTree.FromPolygons([v.co for v in me.vertices], [p.vertices[:] for p in me.polygons])
for v in zm.vertices:
    _, _, fi, _ = bvl.find_nearest(v.co); ws = {}
    vids = me.polygons[fi].vertices; d = np.array([(me.vertices[j].co - v.co).length for j in vids]); k_ = 1 / (d + 1e-4); k_ /= k_.sum()
    for j, kk in zip(vids, k_):
        for ge in me.vertices[j].groups: ws[ge.group] = ws.get(ge.group, 0.) + ge.weight * kk
    for g, w_ in ws.items():
        if w_ > 1e-4: zo.vertex_groups[names[g]].add([v.index], w_, "REPLACE")
zm.calc_loop_triangles(); zt = len(zm.loop_triangles)
for o in bpy.context.selected_objects: o.select_set(False)
zo.select_set(True); su.select_set(True); bpy.context.view_layer.objects.active = su; bpy.ops.object.join()
me.calc_loop_triangles(); print("ZIP STRIP tris", zt, "SUIT TRIS", t0, "->", len(me.loop_triangles))
bpy.ops.wm.save_as_mainfile(filepath=OUT, copy=True); print("ZIP STRIP DONE", OUT)
