# BODY-2K-1 HAND-FROM-MH: start from the CC0 MakeHuman hm08 left hand (base.obj + male targets, official weights
# default_weights.mhw, CC0) and take detail away. Three builders, all on the frozen Mixamo bones of the v03 blend:
#   mh_full(...)   the MakeHuman hand itself (the target), cut 35 mm up the forearm, aligned to v03's wrist + knuckle
#   reduce_tool()  (a) Blender decimate (collapse) down to a tri count, cleaned (degenerates, loose, normals)
#   loops_on_mh()  (b) our own loop layout (palm 12-rings, 6-side finger rings, shared knuckle row, webbing, thumb
#                  from its mound) rebuilt from the MH joint landmarks and ray-snapped onto the MH surface
# Skin: MH bone weights mapped onto Mixamo (wrist/metacarpals -> Hand, finger N-1/2/3 -> HandIndex2/3/4 for all four
# fingers, thumb finger1-1/2/3 -> HandThumb2/3/4, lower arm -> ForeArm). No bones added.
import bpy, bmesh, math, json, os, sys
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import mh_base
WTS = "D:/Game Dev/art-out/body-2k-1/src/mh_rigs/default_weights.mhw"
SKEL = "D:/Game Dev/art-out/body-2k-1/src/mh_rigs/default.mhskel"   # CC0, makehuman master
MAP = {"wrist.L": "Hand", "metacarpal1.L": "Hand", "metacarpal2.L": "Hand", "metacarpal3.L": "Hand", "metacarpal4.L": "Hand",
       "lowerarm01.L": "ForeArm", "lowerarm02.L": "ForeArm", "finger1-1.L": "HandThumb2", "finger1-2.L": "HandThumb3", "finger1-3.L": "HandThumb4"}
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
    sk = json.load(open(SKEL, encoding="utf8"))["joints"]; vs = mh_base.load.vs
    def JT(n):
        ix = sk[n]; p = [sum(vs[i][k] for i in ix) / len(ix) for k in range(3)]; return Vector((p[0], -p[2], p[1]))
    L = {"W": JT("wrist.L____head")}
    for f in (2, 3, 4, 5):
        L["K%d" % f], L["P%d" % f], L["D%d" % f], L["T%d" % f] = (JT("finger%d-%d.L____head" % (f, 1)), JT("finger%d-%d.L____head" % (f, 2)),
                                                                  JT("finger%d-%d.L____head" % (f, 3)), JT("finger%d-%d.L____tail" % (f, 3)))
    L["t1"], L["t2"], L["t3"], L["t4"] = JT("finger1-1.L____head"), JT("finger1-2.L____head"), JT("finger1-3.L____head"), JT("finger1-3.L____tail")
    # frames: MH index knuckle -> Mixamo Index2 head (the index knuckle), across the knuckle row -> forward (-y)
    mw = arm.matrix_world; H = lambda n: mw @ arm.data.bones["mixamorig:%s%s" % (side, n)].head_local
    wrist, kidx = H("Hand"), H("HandIndex2")
    a = (L["K2"] - L["W"]).normalized(); b = (L["K2"] - L["K5"]); b = (b - a * b.dot(a)).normalized(); c = a.cross(b)
    a2 = (kidx - wrist).normalized(); v0 = Vector((0, -1, 0)); b2 = (v0 - a2 * v0.dot(a2)).normalized(); c2 = a2.cross(b2)
    R = Matrix((a2, b2, c2)).transposed() @ Matrix((a, b, c))
    s = (kidx - wrist).length / (L["K2"] - L["W"]).length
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
    print("MH scale", round(s, 5))
    for k in ("W", "K2", "P2", "D2", "T2", "K3", "T3", "K5", "T5", "t1", "t2", "t3", "t4"):
        near = min(("Hand", "HandIndex1", "HandIndex2", "HandIndex3", "HandIndex4", "HandThumb1", "HandThumb2", "HandThumb3", "HandThumb4"), key=lambda n: (L[k] - H(n)).length)
        print("  LM", k, tuple(round(x, 3) for x in L[k]), "nearest bone", near, round((L[k] - H(near)).length * 1000, 1), "mm")
    return ob, L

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
    ends = [ks[0] + (ks[0] - mids[0]) * 0.5, ks[3] + (ks[3] - mids[2]) * 0.2]
    split = [ends[0]] + mids + [ends[1]]                        # T0..T4 positions (thumb side -> pinky)
    def cast(c, tgt):
        d = tgt - c; hit = bvh.ray_cast(c, d.normalized(), 0.2)
        return hit[0] if hit[0] is not None else bvh.find_nearest(tgt)[0]
    def ring12(pts, side_pts, wts, c0=None):
        """T0..T4 up, Spk, B4..B0 down, Sidx: rays from one centre inside the palm toward targets above/below each split"""
        c0 = c0 if c0 is not None else centre(sum(pts, Vector()) / len(pts)); cs = [centre(p) for p in pts]
        def V_(p): 
            x = bm.verts.new(p)
            for nm, wt in wts: x[dl][g("mixamorig:%s%s" % (side, nm))] = wt
            return x
        os_ = [c0 + v * (p - c0).dot(v) for p in pts]             # straight up / down from under each split point
        T = [V_(cast(o, o + bk * 0.1)) for o in os_]
        B = [V_(cast(o, o - bk * 0.1)) for o in os_]
        Sp = V_(cast(c0, c0 - v * 0.2)); Si = V_(cast(c0, c0 + v * 0.2))
        return T + [Sp] + list(reversed(B)) + [Si], cs
    # wrist ring and mid-palm ring: same across layout, scaled toward the centre line
    Km = sum(K.values(), Vector()) / 4; ua = (Km - W0).normalized()
    def row(c, k):                                           # the split points moved to the section at c, spread scaled by k
        return [c + (p - Km - ua * (p - Km).dot(ua)) * k for p in split]
    fa_c = W0 - ua * (CUT - 0.006); mp_c = W0 + (Km - W0) * 0.3
    rF, _ = ring12(row(fa_c, 0.62), None, [("ForeArm", 1)], fa_c)
    rW, _ = ring12(row(W0, 0.70), None, [("Hand", .6), ("ForeArm", .4)], W0)
    rM, _ = ring12(row(mp_c, 0.96), None, [("Hand", 1)], mp_c)
    rK, kc = ring12(split, None, [("Hand", .5), ("HandIndex2", .5)], Km - ua * 0.004)
    bridge(rF, rW); bridge(rW, rM); bridge(rM, rK)
    if os.environ.get("DBG"):
        rel = lambda p: tuple(round(x * 1000) for x in ((p - W0).dot(ua), (p - W0).dot(v), (p - W0).dot(bk)))
        for nm, r in (("F", rF), ("W", rW), ("M", rM), ("K", rK)): print("DBG ring", nm, [rel(x.co) for x in r])
        print("DBG split", [rel(p) for p in split], "kc", [rel(p) for p in kc])
        for k in ("t1", "t2", "t3", "t4", "K2", "K5", "P2"): print("DBG", k, rel(L[k]))
    T, Bt, S_idx, S_pk = rK[0:5], [rK[10], rK[9], rK[8], rK[7], rK[6]], rK[11], rK[5]
    Wb = [None] + [mk(kc[i] + u * 0.010 - bk * 0.05, kc[i] + u * 0.010, [("Hand", .5), ("HandIndex2", .5)]) for i in (1, 2, 3)] + [None]
    for fi, f in enumerate((2, 3, 4, 5)):
        left = S_idx if fi == 0 else Wb[fi]; right = S_pk if fi == 3 else Wb[fi + 1]
        root = [left, T[fi], T[fi + 1], right, Bt[fi + 1], Bt[fi]]
        P, D, Tp = L["P%d" % f], L["D%d" % f], L["T%d" % f]
        rings = [root]
        for c_, dirv, wts in ((P, (D - P), [("HandIndex2", .5), ("HandIndex3", .5)]), (D, (Tp - D), [("HandIndex3", .5), ("HandIndex4", .5)]),
                              (D + (Tp - D) * 0.7, (Tp - D), [("HandIndex4", 1)])):
            dn = dirv.normalized(); a1 = (v - dn * v.dot(dn)).normalized(); a2 = dn.cross(a1)
            if a2.dot(bk) < 0: a2 = -a2
            hx = [a1, a1 * .6 + a2, -a1 * .6 + a2, -a1, -a1 * .6 - a2, a1 * .6 - a2]
            rings.append([mk(c_ + h.normalized() * 0.03, c_, wts) for h in hx])
        for r1, r2 in zip(rings, rings[1:]): bridge(r1, r2)
        cap = mk(cast(D + (Tp - D) * 0.7, Tp + (Tp - D) * 0.5), None, [("HandIndex4", 1)])
        for j in range(6): bm.faces.new((rings[-1][j], rings[-1][(j + 1) % 6], cap))
    # thumb from a hole in the thumb-side pad (B1, B0, Sidx between the wrist and mid rings)
    hv = [rM[9], rM[10], rM[11], rK[11], rK[10], rK[9]]          # thumb leaves the palm between the low palm ring and the knuckle row
    bm.faces.ensure_lookup_table()
    hole = [f for f in bm.faces if set(f.verts) in ({rM[9], rM[10], rK[10], rK[9]}, {rM[10], rM[11], rK[11], rK[10]})]
    bmesh.ops.delete(bm, geom=hole, context="FACES_ONLY")
    bm.edges.ensure_lookup_table(); wire = bm.edges.get((rM[10], rK[10]))
    if wire is not None and not wire.link_faces: bm.edges.remove(wire)
    t1, t2, t3, t4 = L["t1"], L["t2"], L["t3"], L["t4"]
    tr = []
    for c_, dirv, wts in ((t2, t3 - t2, [("HandThumb2", .5), ("HandThumb3", .5)]),
                          (t3, t4 - t3, [("HandThumb3", .5), ("HandThumb4", .5)]), (t3 + (t4 - t3) * 0.6, t4 - t3, [("HandThumb4", 1)])):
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
    cap = mk(cast(t3 + (t4 - t3) * 0.6, t4 + (t4 - t3) * 0.5), None, [("HandThumb4", 1)])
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
    rot("HandThumb2", u * sx, thumb[0])
    for bn, d in zip(("HandThumb3", "HandThumb4"), thumb[1:]): rot(bn, v * sx, d)

def reset_pose(arm):
    for pb in arm.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()

def fit_bones(arm, L, side="Left"):
    """TEST ONLY (not the frozen rig): move the Index chain onto the mean of the four MH fingers' joints, and the thumb
    chain onto the MH thumb joints. Same bones, names and parents; only bind positions change. Call before skinning."""
    import bpy
    bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode="EDIT")
    inv = arm.matrix_world.inverted(); eb = arm.data.edit_bones; n = lambda b: "mixamorig:%s%s" % (side, b)
    mean = lambda k: sum((L["%s%d" % (k, f)] for f in (2, 3, 4, 5)), Vector()) / 4
    K, P, D, T = mean("K"), mean("P"), mean("D"), mean("T")
    # keep the across (v) position of the index finger: the axis runs across, so only the along/back position matters
    off = L["K2"] - K; K, P, D, T = K + off, P + off, D + off, T + off
    for b, h, t in (("HandIndex2", K, P), ("HandIndex3", P, D), ("HandIndex4", D, T)):
        eb[n(b)].head = inv @ h; eb[n(b)].tail = inv @ t
    eb[n("HandIndex1")].tail = inv @ K
    for b, h, t in (("HandThumb2", L["t1"], L["t2"]), ("HandThumb3", L["t2"], L["t3"]), ("HandThumb4", L["t3"], L["t4"])):
        eb[n(b)].head = inv @ h; eb[n(b)].tail = inv @ t
    eb[n("HandThumb1")].tail = inv @ L["t1"]
    bpy.ops.object.mode_set(mode="OBJECT")
