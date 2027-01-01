# SUIT-WRINKLE-2 (b): the few biggest folds go into the low suit's OUTLINE. Edge loops are cut (plane bisect, T-pose rest space) at
# the inner elbows, the knee pits, the waist roll and the stack above the ankle cuffs; then every vertex in those zones is pulled
# onto the cloth-run surface (SuitHi_rest) by a soft zone weight, so the bunches change the silhouette. Weights and UVs of the new
# vertices are interpolated by the cut; anything the cut leaves without weights takes its nearest old vertex's weights.
# One loop per zone at the fold centre (two per zone cost +714 tris: too many).
# Run: blender -b <mask3f blend> -P wrinkle2_loops.py -- <sim .blend with SuitHi_rest> <out .blend>
import bpy, bmesh, sys
import numpy as np
from mathutils import Vector as V
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree
SIM, OUTB = sys.argv[sys.argv.index("--") + 1:][:2]
sc = bpy.context.scene; su = bpy.data.objects["PL_UnderSuit"]; me = su.data; mw = su.matrix_world
with bpy.data.libraries.load(SIM) as (src, dst): dst.objects = ["SuitHi_rest"]
HR = dst.objects[0]; bmh = bmesh.new(); bmh.from_mesh(HR.data); bmh.transform(HR.matrix_world); bvh = BVHTree.FromBMesh(bmh)
me.calc_loop_triangles(); t0 = len(me.loop_triangles); nv0 = len(me.vertices)
old = np.array([mw @ v.co for v in me.vertices]); kd = KDTree(nv0)
for i, p in enumerate(old): kd.insert(V(p), i)
kd.balance()
import json
A = np.load("D:/Game Dev/art-out/body-own-1/us6/PL_UnderSuit.npz"); PARTS = json.load(open("D:/Game Dev/art-out/body-own-1/us6/info.json"))["parts"]
FIX = set()                                                              # zip tube + plug: not cloth, never cut or pulled
for t_ in np.nonzero(np.isin(A["part"], [PARTS.index("zipper"), PARTS.index("plug")]))[0]:
    for c in A["pos"][t_]:
        _, j, d = kd.find(V(c.tolist()))
        if d < 1e-4: FIX.add(j)
bm = bmesh.new(); bm.from_mesh(me); bm.transform(mw); bm.verts.ensure_lookup_table(); fixed = {bm.verts[j] for j in FIX}
dl = bm.verts.layers.deform.active
def cut(co, no, keep):
    ok = lambda v: keep(v.co) and v not in fixed
    geom = [e for e in bm.edges if ok(e.verts[0]) and ok(e.verts[1])] + [f for f in bm.faces if all(ok(v) for v in f.verts)]
    geom += list({v for e in geom if isinstance(e, bmesh.types.BMEdge) for v in e.verts})
    bmesh.ops.bisect_plane(bm, geom=geom, plane_co=co, plane_no=no)
ARM_ = lambda s: (lambda p: p.x * s > .30 and p.z > 1.25)
LEG_ = lambda s: (lambda p: p.x * s > -.02 and abs(p.x) < .30 and p.z < .88)
for s in (1, -1):
    for xc in (.458,): cut(V((xc * s, 0, 0)), V((1, 0, 0)), ARM_(s))                              # inner elbow
    for zc in (.493,): cut(V((0, 0, zc)), V((0, 0, 1)), LEG_(s))                                  # knee pit
    for zc in (.230,): cut(V((0, 0, zc)), V((0, 0, 1)), LEG_(s))                                  # stack above the ankle cuff
for zc in (1.042,): cut(V((0, 0, zc)), V((0, 0, 1)), lambda p: abs(p.x) < .25 and .95 < p.z < 1.15)   # waist roll
bm.verts.ensure_lookup_table()
# weights for cut vertices that came out empty
for v in bm.verts:
    if v.index >= nv0 and dl is not None and len(v[dl]) == 0:
        _, j, _ = kd.find(v.co)
        for g, w in bm.verts[j][dl].items(): v[dl][g] = w
# pull the zones onto the cloth surface (outward bunches only count half when they go inward)
def win(x, c, w): return np.exp(-((x - c) / w) ** 2)
moved = 0
for v in bm.verts:
    if v in fixed: continue
    p = v.co; ax = abs(p.x)
    w = 0.
    if p.z > 1.25 and ax > .30: w = max(w, win(ax, .458, .035))
    if p.z < .88 and ax < .30: w = max(w, win(p.z, .493, .04), win(p.z, .23, .035))
    if ax < .25: w = max(w, win(p.z, 1.042, .035) * (p.z > .95))
    if w < .05: continue
    q, n, _, d = bvh.find_nearest(p)
    if q is None or d > .04: continue
    off = q - p; inward = off.dot(v.normal) < 0
    v.co = p + off * w * (.5 if inward else 1.); moved += 1
bm.transform(mw.inverted()); bm.to_mesh(me); bm.free(); me.update()
me.calc_loop_triangles(); print("LOOPS tris %d -> %d (+%d), verts %d -> %d, moved %d" % (t0, len(me.loop_triangles), len(me.loop_triangles) - t0, nv0, len(me.vertices), moved))
nog = sum(1 for v in me.vertices if len(v.groups) == 0); print("verts without weights", nog)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True); print("LOOPS DONE", OUTB)
