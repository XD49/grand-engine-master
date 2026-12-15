# BAKE-1 step 1: hard-surface HIGH model of the Stoker, built on top of the v16c low object rig (same parts, same pivots, same parents).
# Never exported to the game; it is the bake source only. Hard-surface modelling only (no sculpt):
#   1. rounded bevels   : 3-segment bevel on every corner sharper than 30 deg (also rounds the low's one-face chamfers)
#   2. weld beads       : a bumpy bead along every seam where two pieces of one part meet (the open edges left after the low's buried-face cut)
#   3. bolts and nuts   : the 30 painted nuts / pins of v16b as real geometry (hex nut + washer + bolt tip, or domed pin)
#   4. panel gaps       : a V groove 3 mm wide, 1.5 mm deep, inset from the edge of every large flat plate
#   5. rivets           : domed rivets along those panel borders
# usage: blender -b stoker_G_v16ctex_rig.blend --python hi16c.py -- <decals.json> <out.blend>
import bpy, bmesh, sys, json, math
from mathutils import Vector, Matrix
A = sys.argv[sys.argv.index("--") + 1:]; DEC = json.load(open(A[0])); OUT = A[1]
OB = bpy.data.objects; sc = bpy.context.scene
clay = bpy.data.materials.new("hi_clay")
PARTS = [o for o in OB if o.type == "MESH" and o.name != "embers"]
REPORT = {"bevel_edges": 0, "weld_m": 0.0, "bolts": 0, "panels": 0, "rivets": 0}
SKIP_PANEL = {"stick", "grille_door"}
import random; RNG = random.Random(16)


def link(name, bm, parent, mat=None):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    o.parent = parent; o.matrix_parent_inverse = Matrix.Identity(4); o.matrix_basis = Matrix.Identity(4)
    me.materials.append(parent.data.materials[0] if mat is None else mat)
    for p in me.polygons: p.use_smooth = True
    return o


def frame(ax):
    z = Vector(ax).normalized(); x = Vector((1, 0, 0)) if abs(z.x) < 0.9 else Vector((0, 1, 0))
    x = (x - z * x.dot(z)).normalized(); return Matrix((x, z.cross(x), z)).transposed()


# ---------- 2. weld beads (before the bevel changes the open edges)
def weld(o):
    bm = bmesh.new(); bm.from_mesh(o.data)
    open_e = [e for e in bm.edges if e.is_boundary]
    if not open_e: bm.free(); return
    size = min(o.dimensions); r = max(0.0010, min(0.0022, size * 0.03))
    out = bmesh.new(); seg = 6; L = 0.0
    for e in open_e:
        a, b = e.verts[0].co.copy(), e.verts[1].co.copy(); d = b - a; ln = d.length
        if ln < 1e-5: continue
        L += ln; M = frame(d); n = max(1, int(ln / (r * 0.7)))
        # one bead "ripple" per step: small squashed spheres in a row, overlapping
        for k in range(n + 1):
            c = a + d * (k / n)
            q = r * RNG.uniform(0.85, 1.15)                       # uneven, overlapping puddles: a bead, not a chain of pearls
            bmesh.ops.create_uvsphere(out, u_segments=seg, v_segments=4, radius=q,
                                      matrix=Matrix.Translation(c) @ M.to_4x4() @ Matrix.Diagonal((1.0, 1.0, 0.75, 1.0)))
    REPORT["weld_m"] += L; bm.free()
    if len(out.verts): link(o.name + "_weld", out, o)
    else: out.free()


# ---------- 1. bevels
def bevel(o):
    size = min(o.dimensions); w = max(0.0006, min(0.004, size * 0.06))
    m = o.modifiers.new("hiBevel", "BEVEL"); m.width = w; m.segments = 3; m.limit_method = "ANGLE"
    m.angle_limit = math.radians(30); m.use_clamp_overlap = True; m.harden_normals = False; m.profile = 0.5
    bpy.context.view_layer.objects.active = o
    with bpy.context.temp_override(object=o, active_object=o): bpy.ops.object.modifier_apply(modifier=m.name)


# ---------- 4 + 5. panel grooves + rivets on big flat plates
def panels(o):
    bm = bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table()
    cand = []
    for f in bm.faces:
        if f.calc_area() < 0.006 or len(f.verts) < 4: continue
        n = f.normal; c = f.calc_center_median()
        if max(abs((v.co - c).dot(n)) for v in f.verts) > 2e-4: continue
        ed = [e.calc_length() for e in f.edges]
        # short side of the plate's bounding box in its own plane
        M = frame(n).transposed(); pts = [(M @ (v.co - c)).to_2d() for v in f.verts]
        w = max(p.x for p in pts) - min(p.x for p in pts); h = max(p.y for p in pts) - min(p.y for p in pts)
        if min(w, h) < 0.07: continue
        if any(l.calc_angle() > math.radians(175) for l in f.loops if False): continue
        cv = [((f.loops[i].vert.co - f.loops[i - 1].vert.co).cross(f.loops[(i + 1) % len(f.loops)].vert.co - f.loops[i].vert.co)).dot(n) for i in range(len(f.loops))]
        if min(cv) < -1e-9: continue                                 # concave plates would spike when inset
        cand.append(f)
    rv = bmesh.new(); nr = 0
    for f in cand:
        t = 0.010; g = 0.0015; d = 0.0015
        r1 = bmesh.ops.inset_region(bm, faces=[f], thickness=t, depth=0, use_even_offset=True)
        r2 = bmesh.ops.inset_region(bm, faces=[f], thickness=g, depth=-d, use_even_offset=True)
        r3 = bmesh.ops.inset_region(bm, faces=[f], thickness=g, depth=+d, use_even_offset=True)
        REPORT["panels"] += 1
        # rivets: along the border band (mid of the first inset), every 35 mm
        ring = [v.co.copy() for v in f.verts]; c = f.calc_center_median(); n = f.normal.copy()
        loop = []; s_ = t * 0.5 + g * 2; N = len(ring)               # border mid line: half way between the outer edge and the groove (mitred corners)
        for i in range(N):
            p0, p1, p2 = ring[i - 1], ring[i], ring[(i + 1) % N]
            n1 = (p1 - p0).cross(n).normalized(); n2 = (p2 - p1).cross(n).normalized()
            if n1.dot(p1 - c) < 0: n1, n2 = -n1, -n2
            loop.append(p1 + (n1 + n2) * (s_ / max(0.3, 1 + n1.dot(n2))))
        for i in range(len(loop)):
            a, b = loop[i], loop[(i + 1) % len(loop)]; ln = (b - a).length; k = max(1, int(ln / 0.035))
            for j in range(k):
                p = a + (b - a) * (j / k)
                bmesh.ops.create_uvsphere(rv, u_segments=8, v_segments=4, radius=0.0032,
                                          matrix=Matrix.Translation(p) @ frame(n).to_4x4() @ Matrix.Diagonal((1, 1, 0.55, 1)))
                nr += 1
    bm.to_mesh(o.data); bm.free(); REPORT["rivets"] += nr
    if nr: link(o.name + "_rivets", rv, o)
    else: rv.free()


# ---------- 3. bolts and nuts
def bolts():
    for d in DEC:
        o = OB[d["part"]]; r = d["r"]; M = Matrix.Translation(Vector(d["c"])) @ frame(d["ax"]).to_4x4(); bm = bmesh.new()
        if d["kind"] == "nut":
            bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=r * 1.35, radius2=r * 1.35, depth=r * 0.12, matrix=M @ Matrix.Translation((0, 0, r * 0.06)))  # washer
            nut = bmesh.ops.create_cone(bm, cap_ends=True, segments=6, radius1=r, radius2=r, depth=r * 0.7, matrix=M @ Matrix.Translation((0, 0, r * 0.12 + r * 0.35)))
            bmesh.ops.create_cone(bm, cap_ends=True, segments=10, radius1=r * 0.45, radius2=r * 0.38, depth=r * 0.35, matrix=M @ Matrix.Translation((0, 0, r * 0.82 + r * 0.17)))  # bolt tip
        else:
            bmesh.ops.create_cone(bm, cap_ends=True, segments=12, radius1=r, radius2=r, depth=r * 0.5, matrix=M @ Matrix.Translation((0, 0, r * 0.25)))
            bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=6, radius=r * 0.8, matrix=M @ Matrix.Translation((0, 0, r * 0.5)) @ Matrix.Diagonal((1, 1, 0.5, 1)))
        b = link(f"{o.name}_bolt{REPORT['bolts']:02d}", bm, o)
        m = b.modifiers.new("b", "BEVEL"); m.width = r * 0.08; m.segments = 2; m.limit_method = "ANGLE"; m.angle_limit = math.radians(30)
        with bpy.context.temp_override(object=b, active_object=b): bpy.ops.object.modifier_apply(modifier="b")
        REPORT["bolts"] += 1


def pole(o):                                                   # the stick: a real round pole (16 sides) along the low box's long axis (PCA, the box sits slanted in its local frame)
    import numpy as np
    P = np.array([v.co[:] for v in o.data.vertices]); m = P.mean(0); w, V = np.linalg.eigh(np.cov((P - m).T)); ax = V[:, -1]
    t = (P - m) @ ax; rad = np.linalg.norm((P - m) - np.outer(t, ax), axis=1).mean() * 0.92
    L = t.max() - t.min(); c = Vector(m + ax * (t.max() + t.min()) / 2)
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=rad, radius2=rad, depth=L)
    bmesh.ops.transform(bm, matrix=Matrix.Translation(c) @ Vector(ax).to_track_quat("Z", "Y").to_matrix().to_4x4(), verts=bm.verts)
    bmesh.ops.bevel(bm, geom=[e for e in bm.edges if e.calc_face_angle(0) > 0.9], offset=min(0.002, rad * 0.2), segments=2, affect="EDGES", profile=0.5)
    bm.to_mesh(o.data); bm.free(); print("POLE r", round(rad, 4), "L", round(L, 3))


low_tris = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in PARTS)
for o in PARTS:
    if o.data.users > 1: o.data = o.data.copy()
    if o.name == "stick": pole(o); continue
    weld(o)
    bevel(o)
    if o.name not in SKIP_PANEL: panels(o)
bolts()
for o in [x for x in OB if x.type == "MESH"]:
    for p in o.data.polygons: p.use_smooth = True
    if not any(m.type == "WEIGHTED_NORMAL" for m in o.modifiers):
        wn = o.modifiers.new("wn", "WEIGHTED_NORMAL"); wn.keep_sharp = True
    o["bake_high"] = 1
hi_tris = 0
dg = bpy.context.evaluated_depsgraph_get()
for o in [x for x in OB if x.type == "MESH"]:
    hi_tris += sum(len(p.vertices) - 2 for p in o.evaluated_get(dg).data.polygons)
REPORT.update(low_tris=low_tris, high_tris=hi_tris, weld_m=round(REPORT["weld_m"], 2))
print("HI16C", json.dumps(REPORT))
json.dump(REPORT, open(OUT.replace(".blend", ".json"), "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUT, compress=True)
