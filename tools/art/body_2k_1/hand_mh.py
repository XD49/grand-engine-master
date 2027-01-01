# BODY-2K-1 HAND-FROM-MH: start from the CC0 MakeHuman hm08 left hand (base.obj + male targets, official weights
# default_weights.mhw, CC0) and take detail away. Three builders, all on the frozen Mixamo bones of the v03 blend:
#   mh_full(...)   the MakeHuman hand itself (the target), cut 35 mm up the forearm, aligned to v03's wrist + knuckle
#   reduce_tool()  (a) Blender decimate (collapse) down to a tri count, cleaned (degenerates, loose, normals)
#   loops_on_mh()  (b) our own loop layout (palm 12-rings, 6-side finger rings, shared knuckle row, webbing, thumb
#                  from its mound) rebuilt from the MH joint landmarks and ray-snapped onto the MH surface
# Skin: MH bone weights mapped onto Mixamo (wrist/metacarpals -> Hand, finger N-1/2/3 -> HandIndex2/3/4 for all four
# fingers, thumb finger1-1/2/3 -> HandThumb1/2/3, lower arm -> ForeArm). No bones added.
import bpy, bmesh, math, json, os, sys
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import mh_base
WTS = "D:/Game Dev/art-out/body-2k-1/src/mh_rigs/default_weights.mhw"
MAP = {"wrist.L": "Hand", "metacarpal1.L": "Hand", "metacarpal2.L": "Hand", "metacarpal3.L": "Hand", "metacarpal4.L": "Hand",
       "lowerarm01.L": "ForeArm", "lowerarm02.L": "ForeArm", "finger1-1.L": "HandThumb1", "finger1-2.L": "HandThumb2", "finger1-3.L": "HandThumb3"}
for f in (2, 3, 4, 5):
    MAP["finger%d-1.L" % f], MAP["finger%d-2.L" % f], MAP["finger%d-3.L" % f] = "HandIndex2", "HandIndex3", "HandIndex4"
HANDB = [k for k in MAP if not k.startswith("lowerarm")]
CUT = 0.035                                          # metres of forearm kept above the wrist

def _weights(remap):
    d = json.load(open(WTS, encoding="utf8"))["weights"]; W = {}
    for b, lst in d.items():
        for i, w in lst:
            if i in remap: W.setdefault(b, {})[remap[i]] = w
    return W

def _joint(W, a, b, co):
    s, t = Vector(), 0.0
    for i, wa in W.get(a, {}).items():
        wb = W.get(b, {}).get(i, 0.0)
        if wa > 0.15 and wb > 0.15: s += co[i] * (wa * wb); t += wa * wb
    return s / t

def mh_full(col, arm, side="Left"):
    """The MakeHuman left hand on our wrist. Returns (object, landmarks dict in world space, part vertex sets)."""
    body = mh_base.load(col, "MHbody"); remap = mh_base.load.remap; W = _weights(remap)
    co = [v.co.copy() for v in body.data.vertices]
    J = lambda a, b: _joint(W, a, b, co)
    L = {"W": J("lowerarm02.L", "wrist.L")}
    for f, m in ((2, 1), (3, 2), (4, 3), (5, 4)):
        L["K%d" % f] = J("metacarpal%d.L" % m, "finger%d-1.L" % f); L["P%d" % f] = J("finger%d-1.L" % f, "finger%d-2.L" % f)
        L["D%d" % f] = J("finger%d-2.L" % f, "finger%d-3.L" % f)
        d_ = (L["D%d" % f] - L["P%d" % f]).normalized()
        L["T%d" % f] = max((co[i] for i, w in W["finger%d-3.L" % f].items() if w > 0.5), key=lambda c: c.dot(d_))
    L["t1"] = J("wrist.L", "finger1-1.L"); L["t2"] = J("finger1-1.L", "finger1-2.L"); L["t3"] = J("finger1-2.L", "finger1-3.L")
    d_ = (L["t3"] - L["t2"]).normalized(); L["t4"] = max((co[i] for i, w in W["finger1-3.L"].items() if w > 0.5), key=lambda c: c.dot(d_))
    # frames: MH (a along hand, b across toward the index/thumb side) -> v03 (same, from the Mixamo bones)
    mw = arm.matrix_world; H = lambda n: mw @ arm.data.bones["mixamorig:%s%s" % (side, n)].head_local
    wrist, kmid = H("Hand"), H("HandIndex2")
    a = (L["K3"] - L["W"]).normalized(); b = (L["K2"] - L["K5"]); b = (b - a * b.dot(a)).normalized(); c = a.cross(b)
    a2 = (kmid - wrist).normalized(); v0 = Vector((0, -1, 0)); b2 = (v0 - a2 * v0.dot(a2)).normalized(); c2 = a2.cross(b2)
    R = Matrix((a2, b2, c2)).transposed() @ Matrix((a, b, c))
    s = (kmid - wrist).length / (L["K3"] - L["W"]).length
    T = lambda p: wrist + R @ ((p - L["W"]) * s)
    for v in body.data.vertices: v.co = T(v.co)
    L = {k: T(p) for k, p in L.items()}
    # cut: hand faces + forearm up to CUT above the wrist
    hb = {}
    for bn in HANDB:
        for i, w in W.get(bn, {}).items(): hb[i] = hb.get(i, 0) + w
    la = {}
    for bn in ("lowerarm01.L", "lowerarm02.L"):
        for i, w in W.get(bn, {}).items(): la[i] = la.get(i, 0) + w
    keep = {i for i in range(len(co)) if hb.get(i, 0) > 0.02 or (la.get(i, 0) > 0.3 and (body.data.vertices[i].co - wrist).dot(a2) > -CUT - 0.02)}
    bm = bmesh.new(); bm.from_mesh(body.data); bm.verts.ensure_lookup_table()
    bmesh.ops.delete(bm, geom=[bm.verts[i] for i in range(len(co)) if i not in keep], context="VERTS")
    r = bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=wrist - a2 * CUT, plane_no=a2, clear_inner=True)
    # keep only the largest connected piece (the hand)
    bm.verts.ensure_lookup_table(); seen = set(); best = []
    for v in bm.verts:
        if v in seen: continue
        st, comp = [v], []
        seen.add(v)
        while st:
            x = st.pop(); comp.append(x)
            for e in x.link_edges:
                y = e.other_vert(x)
                if y not in seen: seen.add(y); st.append(y)
        if len(comp) > len(best): best = comp
    bs = set(best); bmesh.ops.delete(bm, geom=[v for v in bm.verts if v not in bs], context="VERTS")
    # carry the MH index so the weights follow
    me = bpy.data.meshes.new("MH_hand");
    idx = bm.verts.layers.int.new("mh")
    bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new("MH_hand", me); col.objects.link(ob)
    # weights by nearest original vertex (bisect made new verts)
    kd_pts = [(i, body.data.vertices[i].co.copy()) for i in keep]
    from mathutils.kdtree import KDTree
    kd = KDTree(len(kd_pts))
    for n, (i, p) in enumerate(kd_pts): kd.insert(p, n)
    kd.balance()
    groups = {}
    for v in me.vertices:
        _, n, _ = kd.find(v.co); i = kd_pts[n][0]; acc = {}
        for bn, tgt in MAP.items():
            w = W.get(bn, {}).get(i, 0.0)
            if w > 0: acc[tgt] = acc.get(tgt, 0) + w
        tot = sum(acc.values()) or 1.0
        for tgt, w in acc.items():
            g = groups.get(tgt) or ob.vertex_groups.new(name="mixamorig:%s%s" % (side, tgt)); groups[tgt] = g
            g.add([v.index], w / tot, "REPLACE")
    m = ob.modifiers.new("arm", "ARMATURE"); m.object = arm
    bpy.data.objects.remove(body)
    for p in me.polygons: p.use_smooth = True
    frame = dict(u=a2, v=b2, back=-c2 if c2.z > 0 else c2, knuckle=kmid, wrist=wrist)
    frame["back"] = c2 * (1 if (L["K3"] - L["P3"]).length >= 0 else 1)
    return ob, L, frame

def tris(ob): return sum(len(p.vertices) - 2 for p in ob.data.polygons)

def reduce_tool(col, src, target=300, name="A_decimate"):
    """(a) copy, planar pass (flat areas), collapse to the target, then clean by hand: degenerate + loose + normals."""
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name; col.objects.link(ob)
    arm_mod = ob.modifiers[0]; ob.modifiers.remove(arm_mod)
    bm = bmesh.new(); bm.from_mesh(ob.data); bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.to_mesh(ob.data); bm.free()
    n0 = tris(ob)
    d = ob.modifiers.new("dec", "DECIMATE"); d.decimate_type = "COLLAPSE"; d.ratio = target / n0; d.use_collapse_triangulate = True
    bpy.context.view_layer.objects.active = ob
    with bpy.context.temp_override(object=ob, active_object=ob): bpy.ops.object.modifier_apply(modifier=d.name)
    bm = bmesh.new(); bm.from_mesh(ob.data)
    bmesh.ops.dissolve_degenerate(bm, dist=1e-5, edges=bm.edges[:])
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:]); bm.to_mesh(ob.data); bm.free()
    m = ob.modifiers.new("arm", "ARMATURE"); m.object = arm_mod.object if False else src.modifiers[0].object
    return ob

def loops_on_mh(col, src, L, frame, arm, side="Left", name="B_loops"):
    """(b) our loop layout, rebuilt from the MH landmarks and ray-snapped onto the MH surface."""
    dg = bpy.context.evaluated_depsgraph_get()
    bm0 = bmesh.new(); bm0.from_mesh(src.data); bvh = BVHTree.FromBMesh(bm0); bm0.free()
    u, v, bk = frame["u"], frame["v"], frame["back"]
    # which way is the back of the hand? the knuckle side: test with a ray
    W0 = L["W"]; K = {f: L["K%d" % f] for f in (2, 3, 4, 5)}
    bm = bmesh.new(); dl = bm.verts.layers.deform.verify(); groups = []
    def g(nm):
        if nm not in groups: groups.append(nm)
        return groups.index(nm)
    def snap(p, o):
        d = p - o
        if d.length < 1e-6: return p
        hit = bvh.ray_cast(o, d.normalized(), 0.08)
        return hit[0] if hit[0] is not None else p
    def mk(p, o, wts):
        x = bm.verts.new(snap(p, o) if o is not None else p)
        for nm, wt in wts: x[dl][g("mixamorig:%s%s" % (side, nm))] = wt
        return x
    def bridge(r1, r2):
        n = len(r1)
        for j in range(n): bm.faces.new((r1[j], r1[(j + 1) % n], r2[(j + 1) % n], r2[j]))
    def centre(p):
        """palm mid-plane point under/over p: midway between the two surfaces along the back axis"""
        up = bvh.ray_cast(p - bk * 0.05, bk, 0.2); dn = bvh.ray_cast(p + bk * 0.05, -bk, 0.2)
        return (up[0] + dn[0]) / 2 if up[0] is not None and dn[0] is not None else p
    # across split points on the knuckle row: between the MH knuckles, ends half a gap beyond
    ks = [K[2], K[3], K[4], K[5]]
    mids = [(ks[i] + ks[i + 1]) / 2 for i in range(3)]
    ends = [ks[0] + (ks[0] - mids[0]), ks[3] + (ks[3] - mids[2])]
    split = [ends[0]] + mids + [ends[1]]                        # T0..T4 positions (thumb side -> pinky)
    def ring12(pts, side_pts, wts, push=0.0):
        """T0..T4 up, Spk, B4..B0 down, Sidx: rays from the palm mid-plane"""
        cs = [centre(p) for p in pts]
        T = [mk(c + bk * 0.05, c, wts) for c in cs]
        B = [mk(c - bk * 0.05, c, wts) for c in cs]
        sp = centre(side_pts[1]); si = centre(side_pts[0])
        Sp = mk(sp - v * 0.05, sp + v * 0.012, wts); Si = mk(si + v * 0.05, si - v * 0.012, wts)
        return T + [Sp] + list(reversed(B)) + [Si], cs
    # wrist ring and mid-palm ring: same across layout, scaled toward the centre line
    def row(at, k):
        c0 = W0 + u * (at - W0).dot(u)
        return [c0 + (p - (W0 + u * (p - W0).dot(u))) * k for p in split]
    fa = [W0 - u * (CUT - 0.004) + (p - (W0 + u * (p - W0).dot(u))) * 0.62 for p in split]
    rF, _ = ring12(fa, [fa[0], fa[-1]], [("ForeArm", 1)])
    rW, _ = ring12(row(W0, 0.66), [row(W0, 0.66)[0], row(W0, 0.66)[-1]], [("Hand", .6), ("ForeArm", .4)])
    mp = W0 + (K[3] - W0) * 0.5
    rM, _ = ring12(row(mp, 0.96), [row(mp, 0.96)[0], row(mp, 0.96)[-1]], [("Hand", 1)])
    rK, kc = ring12(split, [split[0], split[-1]], [("Hand", .5), ("HandIndex2", .5)])
    bridge(rF, rW); bridge(rW, rM); bridge(rM, rK)
    T, Bt, S_idx, S_pk = rK[0:5], [rK[10], rK[9], rK[8], rK[7], rK[6]], rK[11], rK[5]
    Wb = [None] + [mk(kc[i] + u * 0.010 - bk * 0.05, kc[i] + u * 0.010, [("Hand", .5), ("HandIndex2", .5)]) for i in (1, 2, 3)] + [None]
    for fi, f in enumerate((2, 3, 4, 5)):
        left = S_idx if fi == 0 else Wb[fi]; right = S_pk if fi == 3 else Wb[fi + 1]
        root = [left, T[fi], T[fi + 1], right, Bt[fi + 1], Bt[fi]]
        P, D, Tp = L["P%d" % f], L["D%d" % f], L["T%d" % f]
        rings = [root]
        for c_, dirv, wts in ((P, (D - P), [("HandIndex2", .5), ("HandIndex3", .5)]), (D, (Tp - D), [("HandIndex3", .5), ("HandIndex4", .5)]),
                              (D + (Tp - D) * 0.62, (Tp - D), [("HandIndex4", 1)])):
            dn = dirv.normalized(); a1 = (v - dn * v.dot(dn)).normalized(); a2 = dn.cross(a1)
            if a2.dot(bk) < 0: a2 = -a2
            hx = [a1, a1 * .6 + a2, -a1 * .6 + a2, -a1, -a1 * .6 - a2, a1 * .6 - a2]
            rings.append([mk(c_ + h.normalized() * 0.03, c_, wts) for h in hx])
        for r1, r2 in zip(rings, rings[1:]): bridge(r1, r2)
        cap = mk(Tp, None, [("HandIndex4", 1)])
        for j in range(6): bm.faces.new((rings[-1][j], rings[-1][(j + 1) % 6], cap))
    # thumb from a hole in the thumb-side pad (B1, B0, Sidx between the wrist and mid rings)
    hv = [rW[9], rW[10], rW[11], rM[11], rM[10], rM[9]]
    bm.faces.ensure_lookup_table()
    hole = [f for f in bm.faces if set(f.verts) in ({rW[9], rW[10], rM[10], rM[9]}, {rW[10], rW[11], rM[11], rM[10]})]
    bmesh.ops.delete(bm, geom=hole, context="FACES_ONLY")
    bm.edges.ensure_lookup_table(); wire = bm.edges.get((rW[10], rM[10]))
    if wire is not None and not wire.link_faces: bm.edges.remove(wire)
    t1, t2, t3, t4 = L["t1"], L["t2"], L["t3"], L["t4"]
    tr = []
    for c_, dirv, wts in ((t1 + (t2 - t1) * 0.45, t2 - t1, [("Hand", .4), ("HandThumb1", .6)]), (t2, t3 - t2, [("HandThumb1", .5), ("HandThumb2", .5)]),
                          (t3, t4 - t3, [("HandThumb2", .5), ("HandThumb3", .5)]), (t3 + (t4 - t3) * 0.6, t4 - t3, [("HandThumb3", 1)])):
        dn = dirv.normalized(); a1 = (bk - dn * bk.dot(dn)).normalized(); a2 = dn.cross(a1)
        hx = [a1, a1 * .6 + a2, -a1 * .6 + a2, -a1, -a1 * .6 - a2, a1 * .6 - a2]
        tr.append([mk(c_ + h.normalized() * 0.03, c_, wts) for h in hx])
    best = None
    for dr in (1, -1):
        for o in range(6):
            tt = [tr[0][(o + dr * k) % 6] for k in range(6)]
            cost = sum((hv[k].co - tt[k].co).length for k in range(6))
            if best is None or cost < best[0]: best = (cost, tt)
    tt = best[1]
    for k in range(6):
        try: bm.faces.new((hv[k], hv[(k + 1) % 6], tt[(k + 1) % 6], tt[k]))
        except ValueError: bm.faces.new((tt[k], tt[(k + 1) % 6], hv[(k + 1) % 6], hv[k]))
    for r1, r2 in zip(tr, tr[1:]): bridge(r1, r2)
    cap = mk(t4, None, [("HandThumb3", 1)])
    for j in range(6): bm.faces.new((tr[-1][j], tr[-1][(j + 1) % 6], cap))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    for f in bm.faces: f.smooth = True
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(name, me); col.objects.link(ob)
    for nm in groups: ob.vertex_groups.new(name=nm)
    m = ob.modifiers.new("arm", "ARMATURE"); m.object = arm
    return ob

def grip(arm, side="Left", curl=(0, 75, 80, 45), thumb=(40, 20, 20)):
    """All four fingers on the Index chain: Index1 (palm), Index2 (knuckle), Index3 (middle joint), Index4 (last joint)."""
    mw = arm.matrix_world; inv = mw.inverted().to_3x3()
    def rot(bn, axis_w, deg):
        pb = arm.pose.bones["mixamorig:%s%s" % (side, bn)]; bpy.context.view_layer.update()
        h = pb.head.copy(); ax = (inv @ axis_w).normalized()
        pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, ax) @ Matrix.Translation(-h) @ pb.matrix
        bpy.context.view_layer.update()
    B = lambda n: mw @ arm.data.bones["mixamorig:%s%s" % (side, n)].head_local
    u = (B("HandIndex3") - B("HandIndex2")).normalized(); v0 = Vector((0, -1, 0)); v = (v0 - u * v0.dot(u)).normalized()
    sx = 1 if side == "Left" else -1
    for bn, d in zip(("HandIndex1", "HandIndex2", "HandIndex3", "HandIndex4"), curl): rot(bn, v * -sx, d)
    rot("HandThumb1", u * sx, thumb[0])
    for bn, d in zip(("HandThumb2", "HandThumb3"), thumb[1:]): rot(bn, v * sx, d)

def reset_pose(arm):
    for pb in arm.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()
