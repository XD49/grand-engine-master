# CHAR-COAT-1 (Lead 12-15): Body B v03 = coat back closed for real + two shoulder strap runs for the small pack.
# v02 had a separate fitted panel sunk under a ragged coat hole (stepped edge over the hip, smooth slab). v03:
#  1. the outer coat hole (the big boundary loop with no panel verts) is capped, welded to the coat rim, the cap rides
#     on the old panel + OFF and is relaxed with the rim fixed; the old panel stays under it (it still covers the dark under-vest outside the hole).
#  2. cap weights = nearest old-panel/coat verts (panel had Hips..Neck height bands); cap UVs = the quilted patch of BodyB_Color.png.
#  3. two strap runs (pack top -> over the shoulder -> down the chest to the chest rig) as their own skinned
#     mesh Straps_B (goes on and off with the pack), 4.5 cm wide, 6 mm thick, 5 mm proud of the coat.
# usage: blender -b --python build_v03.py
import bpy, bmesh, math, os
from mathutils import Vector
from mathutils.bvhtree import BVHTree
from mathutils.kdtree import KDTree
D = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB"
OFF, RELAX = 0.026, 40
bpy.ops.wm.open_mainfile(filepath=D + "/BodyB_v02.blend")
ARM = bpy.data.objects["Armature"]; BODY = bpy.data.objects["Body_B"]; me = BODY.data
N0, N1, M0, M1 = 0.5009765625 + 2 / 2048, 0.5517578125 - 2 / 2048, 0.7216796875 + 2 / 2048, 0.7724609375 - 2 / 2048   # quilted patch (v02)
bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table(); bm.faces.ensure_lookup_table()
uvl = bm.loops.layers.uv.active; dl = bm.verts.layers.deform.active
def in_patch(l): u, v = l[uvl].uv; return N0 - 0.002 < u < N1 + 0.002 and M0 - 0.002 < v < M1 + 0.002
panel_f = [f for f in bm.faces if all(in_patch(l) for l in f.loops)]
panel_v = {v for f in panel_f for v in f.verts}
pbm = bmesh.new()                                                     # panel copy for ray hits + weights
pmap = {}
for v in panel_v: nv = pbm.verts.new(v.co); pmap[v] = nv
for f in panel_f: pbm.faces.new([pmap[v] for v in f.verts])
pbm.verts.ensure_lookup_table(); PBVH = BVHTree.FromBMesh(pbm)
orig = list(bm.verts); kd = KDTree(len(orig))
for i, v in enumerate(orig): kd.insert(v.co, i)
kd.balance(); WT = [dict(v[dl].items()) for v in orig]
# ---- boundary loops; the outer coat hole = biggest loop with no panel verts
seen, loops = set(), []
for e in [e for e in bm.edges if e.is_boundary]:
    if e in seen: continue
    st, L = [e], []
    while st:
        x = st.pop()
        if x in seen: continue
        seen.add(x); L.append(x)
        for v in x.verts: st += [y for y in v.link_edges if y.is_boundary and y not in seen]
    loops.append(L)
hole = max([L for L in loops if not ({v for e in L for v in e.verts} & panel_v)], key=len)
rim = {v for e in hole for v in e.verts}; print("HOLE edges", len(hole), "panel faces", len(panel_f))
old = set(bm.faces)
bmesh.ops.holes_fill(bm, edges=hole, sides=0)
newf = lambda: [f for f in bm.faces if f not in old]
bmesh.ops.triangulate(bm, faces=newf(), quad_method="BEAUTY", ngon_method="BEAUTY")
for _ in range(2):                                                   # even triangles inside the cap
    nfs = set(newf()); es = list({e for f in nfs for e in f.edges if all(lf in nfs for lf in e.link_faces) and len(e.link_faces) == 2})
    if not es: break
    bmesh.ops.subdivide_edges(bm, edges=es, cuts=1, use_grid_fill=False); bmesh.ops.triangulate(bm, faces=newf())
    nfs = set(newf()); inner = [e for f in nfs for e in f.edges if all(lf in nfs for lf in e.link_faces)]   # never rotate an edge on the coat rim
    bmesh.ops.beautify_fill(bm, faces=list(nfs), edges=list(set(inner)))
capf = newf(); cs = set(capf)
rim = {v for f in capf for v in f.verts if any(lf not in cs for lf in v.link_faces)}   # recomputed: python refs from before the ops go stale
capv = [v for v in {v for f in capf for v in f.verts} if v not in rim]
def ride():
    n = 0
    for v in capv:
        h = PBVH.ray_cast(Vector((v.co.x, v.co.y + 0.4, v.co.z)), Vector((0, -1, 0)), 0.8)
        if h[0] is not None: v.co.y = h[0].y + OFF; n += 1
    return n
for _ in range(RELAX):
    bmesh.ops.smooth_vert(bm, verts=capv, factor=0.5, use_axis_x=True, use_axis_y=False, use_axis_z=True)
    ride()
moved = ride()
for _ in range(6): bmesh.ops.smooth_vert(bm, verts=capv, factor=0.4, use_axis_x=False, use_axis_y=True, use_axis_z=False)   # soften the step into the rim
bm.normal_update(); flip = [f for f in capf if f.normal.y < 0]             # holes_fill + beautify leave some faces inward: the back faces +y
for f in flip: f.normal_flip()
bm.normal_update(); print("CAP flipped", len(flip), "of", len(capf))
# weights: nearest original verts (panel band weights under the cap, coat weights at the rim)
for v in capv:
    acc, tot = {}, 0.0
    for (co, i, d) in kd.find_n(v.co, 6):
        w = 1.0 / (d + 0.004); tot += w
        for g, x in WT[i].items(): acc[g] = acc.get(g, 0) + x * w
    for g in list(v[dl].keys()): del v[dl][g]
    s = sum(acc.values())
    for g, x in acc.items():
        if x / s > 0.01: v[dl][g] = x / s
# UVs: planar x/z of the cap into the quilted patch
P = [v.co for f in capf for v in f.verts]; x0, x1 = min(p.x for p in P), max(p.x for p in P); z0, z1 = min(p.z for p in P), max(p.z for p in P)
for f in capf:
    f.material_index = 0; f.smooth = True
    for l in f.loops:
        t = (l.vert.co.x - x0) / (x1 - x0); z = (l.vert.co.z - z0) / (z1 - z0); l[uvl].uv = (N0 + (N1 - N0) * t, M0 + (M1 - M0) * z)
# the old panel: delete only the faces fully behind the cap (outside the hole it still covers the dark under-vest)
nb = len(bm.verts); capset = set(capf)
cbm = bmesh.new(); cmap = {}
for f in capf:
    for v in f.verts:
        if v not in cmap: cmap[v] = cbm.verts.new(v.co)
    cbm.faces.new([cmap[v] for v in f.verts])
CBVH = BVHTree.FromBMesh(cbm)
def behind(f):
    return all(CBVH.ray_cast(v.co + Vector((0, 0.001, 0)), Vector((0, 1, 0)), 0.2)[0] is not None for v in f.verts)
gone = [f for f in panel_f if behind(f)]
print("PANEL faces behind the cap", len(gone), "kept", len(panel_f) - len(gone))
# kept whole: deleting even the faces behind the cap opened cracks where the ragged coat rim folds inward (v03 test 2)
# bmesh.ops.delete(bm, geom=gone, context="FACES")
bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
print("CAP faces", len(capf), "inner verts", len(capv), "on panel", moved, "verts", nb, "->", len(bm.verts),
      "boundary edges left", sum(1 for e in bm.edges if e.is_boundary))
bm.to_mesh(me); bm.free(); me.update()
# ---- straps: guide points (right side, +x; the back is +y), mirrored; projected onto the coat surface
dg = bpy.context.evaluated_depsgraph_get(); BV = BVHTree.FromObject(BODY, dg)
GUIDE = [(0.085, 0.20, 1.33), (0.095, 0.20, 1.42), (0.11, 0.16, 1.52), (0.125, 0.06, 1.62), (0.13, -0.06, 1.60),
         (0.13, -0.17, 1.50), (0.135, -0.26, 1.38), (0.14, -0.30, 1.24)]   # ends at the chest rig; the low return is the pack's own belt (under-arm runs blobbed on the ragged armpit)
def catmull(pts, n):
    out = []
    P_ = [pts[0]] + pts + [pts[-1]]
    for i in range(1, len(P_) - 2):
        p0, p1, p2, p3 = (Vector(P_[k]) for k in (i - 1, i, i + 1, i + 2))
        for s in range(n):
            t = s / n
            out.append(0.5 * ((2 * p1) + (-p0 + p2) * t + (2 * p0 - 5 * p1 + 4 * p2 - p3) * t * t + (-p0 + 3 * p1 - 3 * p2 + p3) * t ** 3))
    out.append(Vector(pts[-1])); return out
def strap(side):
    pts = [(side * x, y, z) for x, y, z in GUIDE]
    S = catmull(pts, 10); C, Nn = [], []
    for p in S:
        loc, nrm, _, _ = BV.find_nearest(p)
        C.append(loc + nrm * 0.005); Nn.append(nrm)
    for _ in range(3):                                              # smooth the projected run, re-project
        C = [C[0]] + [(C[i - 1] + C[i] * 2 + C[i + 1]) / 4 for i in range(1, len(C) - 1)] + [C[-1]]
        R = [BV.find_nearest(c) for c in C]; C = [r[0] + r[1] * 0.005 for r in R]; Nn = [r[1] for r in R]
    return C, Nn
sbm = bmesh.new(); W2, TH = 0.0225, 0.006
for side in (1, -1):
    C, Nn = strap(side); rows = []
    for i, c in enumerate(C):
        t = (C[min(i + 1, len(C) - 1)] - C[max(i - 1, 0)]).normalized(); n = Nn[i]; w = n.cross(t).normalized()
        rows.append([sbm.verts.new(c + w * W2), sbm.verts.new(c - w * W2), sbm.verts.new(c - w * W2 + n * TH), sbm.verts.new(c + w * W2 + n * TH)])
    for a, b in zip(rows, rows[1:]):
        for k in range(4): sbm.faces.new([a[k], b[k], b[(k + 1) % 4], a[(k + 1) % 4]])
    sbm.faces.new(list(reversed(rows[0]))); sbm.faces.new(rows[-1])
sm_ = bpy.data.meshes.new("Straps_B"); sbm.normal_update(); bmesh.ops.recalc_face_normals(sbm, faces=sbm.faces); sbm.to_mesh(sm_); sbm.free()
for p in sm_.polygons: p.use_smooth = False
SO = bpy.data.objects.new("Straps_B", sm_); bpy.context.scene.collection.objects.link(SO)
SO.parent = ARM; SO.matrix_parent_inverse = BODY.matrix_parent_inverse.copy()
md = SO.modifiers.new("Armature", "ARMATURE"); md.object = ARM
bkd = KDTree(len(me.vertices))
for v in me.vertices: bkd.insert(v.co, v.index)
bkd.balance(); gname = {g.index: g.name for g in BODY.vertex_groups}
for g in BODY.vertex_groups: SO.vertex_groups.new(name=g.name)
for v in sm_.vertices:
    acc, tot = {}, 0.0
    for (co, i, d) in bkd.find_n(v.co, 5):
        w = 1.0 / (d + 0.003)
        for ge in me.vertices[i].groups: acc[gname[ge.group]] = acc.get(gname[ge.group], 0) + ge.weight * w
    s = sum(acc.values())
    for g, x in acc.items():
        if x / s > 0.01: SO.vertex_groups[g].add([v.index], x / s, "REPLACE")
smat = bpy.data.materials.new("Strap_B"); smat.use_nodes = True; bs = smat.node_tree.nodes["Principled BSDF"]
bs.inputs["Base Color"].default_value = (0.045, 0.042, 0.038, 1); bs.inputs["Roughness"].default_value = 0.85
sm_.materials.append(smat)
print("STRAPS verts", len(sm_.vertices), "faces", len(sm_.polygons))
bpy.ops.wm.save_as_mainfile(filepath=D + "/BodyB_v03.blend")
print("SAVED BodyB_v03.blend body verts", len(me.vertices))
