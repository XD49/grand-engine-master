# BAKE-1 step 2a: the v16d low = v16c + the real-geometry shapes the Lead approved on 15 Dec (high pass 2 board):
# joint hubs, grille door hinge knuckles + latch, chest pipe, chimney collar + band + cap lip, sole step, branch stick.
# Lowest tris that carry each form, merged into the part that moves with it, flat shaded like the rest.
# UV: only the new faces get new islands, at the v16c density (577.6 px/m at 1024), dropped into the free atlas space; no old island moves.
# Shared left/right parts: the right shape is the mirror copy of the left one and shares its islands (as in v16c).
# usage: blender -b <v16c data/rig_uv.blend> --python lowd.py -- <out.blend> <info.json>
import bpy, bmesh, sys, os, json, math, random
import numpy as np
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import uv16c
A = sys.argv[sys.argv.index("--") + 1:]; OUT, INFO = A[0], A[1]
OB = bpy.data.objects; sc = bpy.context.scene; sc.frame_set(1); RNG = random.Random(16)
G, S = 1024, 577.6
PARTS = [o for o in OB if o.type == "MESH" and o.name != "embers"]
def tris(objs): return sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in objs)
T0 = tris(PARTS); REP = {"tris_v16c": T0, "added": {}}
TEMPS = []                                                         # (temp object, part, twin_of or None)


def frame(ax, up=None):
    z = Vector(ax).normalized(); x = Vector(up) if up is not None else (Vector((1, 0, 0)) if abs(z.x) < 0.9 else Vector((0, 1, 0)))
    x = (x - z * x.dot(z)).normalized(); return Matrix((x, z.cross(x), z)).transposed()


def box(bm, c, M3, sx, sy, sz):
    bmesh.ops.create_cube(bm, size=1.0, matrix=Matrix.Translation(c) @ M3.to_4x4() @ Matrix.Diagonal((sx, sy, sz, 1)))


def bvh(o):
    bm = bmesh.new(); bm.from_mesh(o.data); t = BVHTree.FromBMesh(bm); bm.free(); return t


def mainmat(o):
    c = {}
    for p in o.data.polygons: c[p.material_index] = c.get(p.material_index, 0) + p.area
    return max(c, key=c.get) if c else 0


def temp(tag, bm, part, mat=None):
    me = bpy.data.meshes.new(f"{part.name}_{tag}"); bm.normal_update(); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(me.name, me); sc.collection.objects.link(o); o.matrix_world = part.matrix_world.copy()
    for m in part.data.materials: me.materials.append(m)
    mi = mainmat(part) if mat is None else mat
    for p in me.polygons: p.material_index = mi; p.use_smooth = False
    uv = me.uv_layers.new(name="atlas"); me.uv_layers.active = uv; uv.active_render = True
    REP["added"][o.name] = sum(len(p.vertices) - 2 for p in me.polygons); return o


def mirror_twin(lo, rpart, tag):
    """Right shape = the left shape mirrored in local X (the right twin's mesh is the local-X mirror of the left one), UVs carried along."""
    bm = bmesh.new(); bm.from_mesh(lo.data)
    for v in bm.verts: v.co.x = -v.co.x
    bmesh.ops.reverse_faces(bm, faces=bm.faces[:]); me = bpy.data.meshes.new(f"{rpart.name}_{tag}"); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(me.name, me); sc.collection.objects.link(o); o.matrix_world = rpart.matrix_world.copy()
    for m in rpart.data.materials: me.materials.append(m)
    for p in me.polygons: p.use_smooth = False
    REP["added"][o.name] = sum(len(p.vertices) - 2 for p in me.polygons); return o


def drop_facing(bm, nrm, lim=-0.9):                                # remove the face that sits on the part (hidden, saves tris)
    bm.normal_update(); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.normal.dot(nrm) < lim], context="FACES")


# ---------- joint hubs (same placement rule as the high: raycast the parent along the joint axis from the child's pivot)
def hubs():
    done = {}
    for ch in sorted(PARTS, key=lambda o: o.name):
        p = ch.parent
        if not p or p.type != "MESH" or not any(ch.name.startswith(s) for s in ("thigh", "shin", "ankle", "forearm", "hand", "foot")): continue
        base = p.name[:-2]; shared = base in uv16c.SHARE and p.name.endswith("_R")
        if shared: continue                                        # built as the mirror of the left one below
        piv = p.matrix_world.inverted() @ ch.matrix_world.translation; T = bvh(p); bm = bmesh.new(); s = sorted(p.dimensions)[1]
        r = max(0.010, min(0.022, s * 0.28)); n = 0
        for sgn in (1, -1):
            hit = T.ray_cast(piv + Vector((sgn * 0.5, 0, 0)), Vector((-sgn, 0, 0)))
            if hit[0] is None or hit[1].x * sgn < 0.5: continue
            M = Matrix.Translation(hit[0]) @ frame(hit[1]).to_4x4(); b2 = bmesh.new()
            bmesh.ops.create_cone(b2, cap_ends=True, segments=8, radius1=r, radius2=r * 0.92, depth=0.010, matrix=M @ Matrix.Translation((0, 0, 0.001)))
            drop_facing(b2, hit[1]); me = bpy.data.meshes.new("t"); b2.to_mesh(me); b2.free(); bm.from_mesh(me); bpy.data.meshes.remove(me); n += 1
        if not n: bm.free(); continue
        lo = temp("hub_" + ch.name, bm, p); TEMPS.append((lo, p, None))
        if base in uv16c.SHARE and p.name.endswith("_L"):
            rp = OB[base + "_R"]; ro = mirror_twin(lo, rp, "hub_" + ch.name[:-2] + "_R"); TEMPS.append((ro, rp, lo))


def door():
    g = OB["grille_door"]; T = bvh(g); bm = bmesh.new()
    for z in (-0.095, 0.0, 0.095):                                 # 3 hinge knuckles, 8 sides
        bmesh.ops.create_cone(bm, cap_ends=True, segments=8, radius1=0.009, radius2=0.009, depth=0.032, matrix=Matrix.Translation((0.004, -0.012, z)))
    hit = T.ray_cast(Vector((-0.285, -0.5, 0.0)), Vector((0, 1, 0))); y = hit[0].y if hit[0] else -0.06
    box(bm, Vector((-0.287, y - 0.006, 0.0)), Matrix.Identity(3), 0.022, 0.012, 0.046)
    box(bm, Vector((-0.287, y - 0.016, -0.018)), Matrix.Rotation(0.25, 3, "Y"), 0.010, 0.008, 0.060)
    TEMPS.append((temp("hinge_latch", bm, g, mat=mainmat(g)), g, None))


def chimney():
    ch = OB["chest"]; c = json.load(open("D:/Game Dev/Dopamine Factory/tools/art/proc_models/stoker_v16c.json"))["anchors"]["chimney"]
    cc = ch.matrix_world.inverted() @ Vector(c["c"]); r = c["r"]; bm = bmesh.new(); zt = cc.z
    def rings(prof):                                               # a closed-profile ring round the chimney: prof = [(radius, z), ...], no hidden caps
        rows = [[bm.verts.new((cc.x + rr * math.cos(2 * math.pi * k / 8 + math.pi / 8), cc.y + rr * math.sin(2 * math.pi * k / 8 + math.pi / 8), z)) for k in range(8)] for rr, z in prof]
        for a in range(len(rows) - 1):
            for k in range(8): bm.faces.new((rows[a][k], rows[a][(k + 1) % 8], rows[a + 1][(k + 1) % 8], rows[a + 1][k]))
    rings([(r + 0.008, 0.272), (r + 0.004, 0.294), (r - 0.001, 0.294)])                                   # base collar: wall + top ring
    rings([(r - 0.001, 0.330), (r + 0.004, 0.330), (r + 0.004, 0.340), (r - 0.001, 0.340)])               # mid band
    rings([(r + 0.007, zt - 0.012), (r + 0.007, zt), (r + 0.001, zt), (r + 0.001, zt - 0.012)])            # cap lip
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    TEMPS.append((temp("chimney_collar", bm, ch), ch, None))


def pipe():
    ch = OB["chest"]; T = bvh(ch); pts = []
    for z in (0.26, 0.20, 0.12, 0.04, -0.03, -0.065):
        hit = T.ray_cast(Vector((-0.132, 0.6, z)), Vector((0, -1, 0)))
        if hit[0] is not None: pts.append(hit[0] + Vector((0, 0.009, 0)))
    if len(pts) < 3: print("PIPE skipped"); return
    cu = bpy.data.curves.new("pipe", "CURVE"); cu.dimensions = "3D"; cu.bevel_depth = 0.0065; cu.bevel_resolution = 0; cu.resolution_u = 3; cu.use_fill_caps = True
    sp = cu.splines.new("NURBS"); sp.points.add(len(pts) - 1); sp.use_endpoint_u = True; sp.order_u = 3
    for p_, q in zip(sp.points, pts): p_.co = (*q, 1)
    o = bpy.data.objects.new("pipe_c", cu); sc.collection.objects.link(o); o.matrix_world = ch.matrix_world.copy()
    dg = bpy.context.evaluated_depsgraph_get(); me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); bpy.data.objects.remove(o); bpy.data.curves.remove(cu)
    bm = bmesh.new(); bm.from_mesh(me); bpy.data.meshes.remove(me)
    bmesh.ops.remove_doubles(bm, verts=bm.verts[:], dist=1e-5)
    TEMPS.append((temp("pipe", bm, ch), ch, None)); REP["pipe_points"] = len(pts)


def feet():                                                        # sole step: the lower 1 cm of the foot plate 5 mm in (edits the foot, no new islands)
    n0 = tris(PARTS)
    for n in ("foot_L", "foot_R"):
        f = OB[n]; bm = bmesh.new(); bm.from_mesh(f.data)
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, -0.019), plane_no=(0, 0, 1))
        P = [v for v in bm.verts if v.co.z < -0.0195]
        if P:
            cx = sum(v.co.x for v in P) / len(P); cy = sum(v.co.y for v in P) / len(P)
            for v in P:
                d = Vector((v.co.x - cx, v.co.y - cy, 0)); L = d.length
                if L > 0.006: v.co -= d / L * 0.005
        bm.to_mesh(f.data); bm.free()
    REP["added"]["sole_step (both feet)"] = tris(PARTS) - n0


def branch():                                                      # the stick: a low rough branch (8 rings x 6 sides, bent, tapered, 2 twig stubs)
    o = OB["stick"]; P = np.array([v.co[:] for v in o.data.vertices]); m = P.mean(0); w, V = np.linalg.eigh(np.cov((P - m).T)); ax = Vector(V[:, -1])
    t = (P - m) @ np.array(ax); rad = np.linalg.norm((P - m) - np.outer(t, np.array(ax)), axis=1).mean() * 0.9; L = t.max() - t.min()
    c = Vector(m) + ax * (t.max() + t.min()) / 2; R3 = ax.to_track_quat("Z", "Y").to_matrix(); n0 = len(o.data.polygons) * 2
    bm = bmesh.new(); rings = 8; seg = 6; rows = []
    for i in range(rings + 1):
        z = -L / 2 + L * i / rings; bend = Vector((0.006 * math.sin(i / rings * math.pi), 0.003 * math.sin(i / rings * 6.0), 0))
        rr = rad * (1.06 - 0.12 * i / rings) * (1 + 0.05 * math.sin(i * 1.7))
        rows.append([bm.verts.new(c + R3 @ (Vector((rr * math.cos(2 * math.pi * j / seg), rr * math.sin(2 * math.pi * j / seg), z)) + bend)) for j in range(seg)])
    for i in range(rings):
        for j in range(seg): bm.faces.new((rows[i][j], rows[i][(j + 1) % seg], rows[i + 1][(j + 1) % seg], rows[i + 1][j]))
    bm.faces.new(rows[0][::-1]); bm.faces.new(rows[-1])
    for zf, a in ((0.22, 0.8), (-0.18, 3.6)):
        p = c + R3 @ Vector((rad * 0.8 * math.cos(a), rad * 0.8 * math.sin(a), zf * L)); d = R3 @ Vector((math.cos(a), math.sin(a), 0.5)).normalized()
        b2 = bmesh.new(); bmesh.ops.create_cone(b2, cap_ends=True, segments=5, radius1=rad * 0.45, radius2=rad * 0.35, depth=rad * 0.9, matrix=Matrix.Translation(p + d * rad * 0.35) @ frame(d).to_4x4())
        drop_facing(b2, d); me = bpy.data.meshes.new("t"); b2.to_mesh(me); b2.free(); bm.from_mesh(me); bpy.data.meshes.remove(me)
    old = o.data; me = bpy.data.meshes.new("stick"); bm.to_mesh(me); bm.free()
    for mt in old.materials: me.materials.append(mt)
    for p in me.polygons: p.use_smooth = True
    for nm in ("UVMap", "atlas"): me.uv_layers.new(name=nm)
    me.uv_layers.active = me.uv_layers["atlas"]; me.uv_layers["atlas"].active_render = True
    o.data = me; bpy.data.meshes.remove(old)
    REP["added"]["stick (branch, replaces a 12-tri box)"] = sum(len(p.vertices) - 2 for p in me.polygons) - n0
    TEMPS.append((o, o, None))


# ---------- pack the new islands into the free atlas space at the fixed density
def occupancy(skip):
    occ = np.zeros((G, G), bool); tl = []
    for o in PARTS:
        if o.name in skip or "atlas" not in o.data.uv_layers: continue
        uv = o.data.uv_layers["atlas"].data
        for p in o.data.polygons:
            L = list(p.loop_indices)
            for k in range(1, len(L) - 1): tl.append([uv[L[0]].uv[:], uv[L[k]].uv[:], uv[L[k + 1]].uv[:]])
    T = np.array(tl, np.float64) * G
    occ |= uv16c._raster(T, G, G); return uv16c._dil(occ, 1)


def pack_into(objs, occ, gap=2):
    """Each island goes to the lowest free spot (4 rotations). The atlas is ~82% full in scraps, so an island that finds no spot is
    split in two along its long side (a seam), and the halves try again; the density never changes."""
    Q_ = []
    for o in objs:
        for isl in uv16c.islands(o): Q_.append((o, isl))
    def geom(o, faces):
        me = o.data; uv = me.uv_layers["atlas"].data; lis = []; tr = []
        for pi in faces:
            L = list(me.polygons[pi].loop_indices); lis += L
            for k in range(1, len(L) - 1): tr.append((L[0], L[k], L[k + 1]))
        lis = sorted(set(lis)); idx = {li: k for k, li in enumerate(lis)}; P = np.array([uv[i].uv[:] for i in lis])
        return lis, P - P.min(0), np.array([[idx[a], idx[b], idx[c]] for a, b, c in tr])
    FO = np.fft.rfft2(occ.astype(np.float32)); placed = splits = 0
    Q_.sort(key=lambda t: -np.ptp(geom(*t)[1], 0).max())
    while Q_:
        o, faces = Q_.pop(0); lis, P, Tt = geom(o, faces); cand = None
        for rot in range(4):
            Q = P * S
            if rot == 1: Q = np.stack([Q[:, 1], Q[:, 0].max() - Q[:, 0]], 1)
            elif rot == 2: Q = np.stack([Q[:, 0].max() - Q[:, 0], Q[:, 1].max() - Q[:, 1]], 1)
            elif rot == 3: Q = np.stack([Q[:, 1].max() - Q[:, 1], Q[:, 0]], 1)
            Q = Q + 1 + gap; w = int(math.ceil(Q[:, 0].max())) + 1 + gap; h = int(math.ceil(Q[:, 1].max())) + 1 + gap
            foot = uv16c._dil(uv16c._raster(Q[Tt], h, w), 1); K = uv16c._dil(foot, gap); Kp = np.zeros((G, G), np.float32); Kp[:h, :w] = K
            corr = np.fft.irfft2(FO * np.conj(np.fft.rfft2(Kp)), s=(G, G))[:G - h + 1, :G - w + 1]; free = np.argwhere(corr < 0.5)
            if not len(free): continue
            y, x = free[np.argmin(free[:, 0] + h + free[:, 1] * 1e-4)]
            if cand is None or (y + h, x) < cand[0]: cand = ((y + h, x), y, x, Q, foot, h, w)
        if cand is None:
            if len(faces) < 2:
                np.save(os.path.splitext(INFO)[0] + "_occ_fail.npy", occ); raise RuntimeError(f"no free atlas space for one face of {o.name}")
            me = o.data; uv = me.uv_layers["atlas"].data; ax = int(np.argmax(np.ptp(P, 0)))
            cen = {pi: sum(uv[li].uv[ax] for li in me.polygons[pi].loop_indices) / len(me.polygons[pi].loop_indices) for pi in faces}
            fs = sorted(faces, key=cen.get); h2 = len(fs) // 2; Q_ = [(o, fs[:h2]), (o, fs[h2:])] + Q_; splits += 1; continue
        _, y, x, Q, foot, h, w = cand; occ[y:y + h, x:x + w] |= foot; FO = np.fft.rfft2(occ.astype(np.float32)); placed += 1
        uv = o.data.uv_layers["atlas"].data
        for k, li in enumerate(lis): uv[li].uv = ((Q[k, 0] + x) / G, (Q[k, 1] + y) / G)
    REP["island_splits"] = splits
    return placed, float(occ.mean())


hubs(); door(); chimney(); pipe(); feet(); branch()
own = [t for t, p, tw in TEMPS if tw is None]
for o in own:                                                      # charts + one density (1 uv unit = 1 m), as v16c
    uv16c.unwrap_part(o); uv16c.stretch_fix(o)
uv16c.even_density(own)
for t, p, tw in TEMPS:                                             # right twins: the left shape's islands, vertex for vertex
    if tw is None: continue
    lu = tw.data.uv_layers["atlas"].data; ru = (t.data.uv_layers.get("atlas") or t.data.uv_layers.new(name="atlas")).data
    for lp, rp in zip(tw.data.polygons, t.data.polygons):
        lm = {vi: li for li, vi in zip(lp.loop_indices, lp.vertices)}
        for li, vi in zip(rp.loop_indices, rp.vertices): ru[li].uv = lu[lm[vi]].uv
    for le, re_ in zip(tw.data.edges, t.data.edges): re_.use_seam = le.use_seam
# the v16c atlas is 82% full in scraps: the new islands do not fit beside it at 577.6 px/m (tried: even split in halves, one face would not fit).
# So the whole atlas is repacked (every island keeps its shape and size), aiming at the same density; it only drops if nothing fits.
for o in PARTS:
    if o.name == "stick": continue
    uv = o.data.uv_layers["atlas"].data
    for l in uv: l.uv = l.uv * (G / S)                              # back to metres
for t, p, tw in TEMPS:
    if t is p: continue
    with bpy.context.temp_override(active_object=p, object=p, selected_editable_objects=[p, t], selected_objects=[p, t]): bpy.ops.object.join()
MAPS = {}
for b in uv16c.SHARE:
    l, r = OB.get(b + "_L"), OB.get(b + "_R")
    if l and r:
        m = uv16c.lr_map(l, r)
        if m: MAPS[r.name] = (l, m)
        else: print("TWIN MAP FAILED", b)
BAKE = [o for o in PARTS if o.name not in MAPS]
A3 = 0.0
for o in BAKE:
    me = o.data; uv = me.uv_layers["atlas"].data
    for p in me.polygons:
        L = list(p.loop_indices)
        for k in range(1, len(L) - 1):
            a, b = uv[L[k]].uv - uv[L[0]].uv, uv[L[k + 1]].uv - uv[L[0]].uv; A3 += abs(a.x * b.y - a.y * b.x) / 2
fill = S * S * A3 / (G * G); REP["uv_area_m2"] = round(A3, 4); REP["fill_needed_at_577.6"] = round(fill, 4)
Sg, NI, occ = uv16c.raster_pack(BAKE, G=G, gap=2, fill_start=fill)
for rn, (l, m) in MAPS.items():
    r = OB[rn]; luv = l.data.uv_layers["atlas"].data; ruv = r.data.uv_layers["atlas"].data
    for rli, lli in m.items(): ruv[rli].uv = luv[lli].uv
REP.update(pack_px_per_m=Sg, islands=NI, footprint=round(occ, 3), twins=sorted(MAPS))
stk = OB["stick"]; a = stk.data.uv_layers["atlas"].data; b = stk.data.uv_layers["UVMap"].data
for i in range(len(a)): b[i].uv = a[i].uv
# check: the density of the new faces and of everything else
per = {}
for o in PARTS:
    me = o.data; M = o.matrix_world; uv = me.uv_layers["atlas"].data; a3 = au = 0.0
    for p in me.polygons:
        vs = [M @ me.vertices[i].co for i in p.vertices]; us = [uv[li].uv for li in p.loop_indices]
        for k in range(1, len(vs) - 1):
            a3 += ((vs[k] - vs[0]).cross(vs[k + 1] - vs[0])).length / 2; x_, y_ = us[k] - us[0], us[k + 1] - us[0]; au += abs(x_.x * y_.y - x_.y * y_.x) / 2
    per[o.name] = round(math.sqrt(au / max(a3, 1e-12)) * G, 1)
REP.update(tris_v16d=tris(PARTS), per_part_texels_per_m_at_1024=per)
REP["tris_added"] = REP["tris_v16d"] - T0
print("LOWD", json.dumps({k: v for k, v in REP.items() if k != "per_part_texels_per_m_at_1024"}))
json.dump(REP, open(INFO, "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUT, compress=True)
