# BODY-2K-1 BODY-FROM-MH: the whole CC0 MakeHuman hm08 male (base.obj + official macro targets, lean soldier) moved
# onto the v03 Mixamo joints in T-pose. Each MH bone follows one body segment (hips->neck, neck->head, clavicle, upper
# arm, forearm, hand, thigh, shin, foot); a segment maps its two MH joints onto the two v03 joints (rotation + stretch
# along the segment, thickness by one body-wide factor); vertices blend the segments by MH's own CC0 weights.
# Nothing is bound to the rig here.
import bpy, bmesh, json, os, sys, math
from mathutils import Vector, Matrix
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
import mh_base
SRC = "D:/Game Dev/art-out/body-2k-1/src/"
BODY_TARGETS = [("caucasian-male-young.target", 1.0), ("universal-male-young-maxmuscle-minweight.target", 0.6)]   # lean, trained
SEG_OF = {"root": "spine", "spine01": "spine", "spine02": "spine", "spine03": "spine", "spine04": "spine", "spine05": "spine",
          "breast": "spine", "pelvis": "spine", "neck01": "neck", "neck02": "neck", "neck03": "neck", "head": "head",
          "clavicle": "clav", "shoulder01": "clav", "upperarm01": "uarm", "upperarm02": "uarm", "lowerarm01": "farm",
          "lowerarm02": "farm", "wrist": "hand", "upperleg01": "thigh", "upperleg02": "thigh", "lowerleg01": "shin",
          "lowerleg02": "shin", "foot": "foot"}

def fit_body(col, arm, name="MH_body"):
    old = mh_base.TARGETS; mh_base.TARGETS = BODY_TARGETS
    ob = mh_base.load(col, name); mh_base.TARGETS = old
    remap, vs = mh_base.load.remap, mh_base.load.vs
    sk = json.load(open(SRC + "mh_rigs/default.mhskel", encoding="utf8")); J, BN = sk["joints"], sk["bones"]
    def JT(n):
        ix = J[n]; p = [sum(vs[i][k] for i in ix) / len(ix) for k in range(3)]; return Vector((p[0], -p[2], p[1]))
    mw = arm.matrix_world; H = lambda n: mw @ arm.data.bones["mixamorig:" + n].head_local
    # which side is MH .L?  (v03 Left = +x)
    flip = JT("upperarm01.L____head").x < 0
    sideMH = {"L": ".R" if flip else ".L", "R": ".L" if flip else ".R"}
    hipMH = (JT("upperleg01.L____head") + JT("upperleg01.R____head")) / 2; hipV = (H("LeftUpLeg") + H("RightUpLeg")) / 2
    segs = {"spine": (hipMH, JT("neck01____head"), hipV, H("Neck"), False),
            "neck": (JT("neck01____head"), JT("head____head"), H("Neck"), H("Head"), False),
            "head": (JT("head____head"), JT("head____tail"), H("Head"), H("HeadTop_End"), True)}
    for s, vside in (("L", "Left"), ("R", "Right")):
        m = sideMH[s]
        segs["clav" + s] = (JT("clavicle%s____head" % m), JT("upperarm01%s____head" % m), H(vside + "Shoulder"), H(vside + "Arm"), False)
        segs["uarm" + s] = (JT("upperarm01%s____head" % m), JT("lowerarm01%s____head" % m), H(vside + "Arm"), H(vside + "ForeArm"), False)
        segs["farm" + s] = (JT("lowerarm01%s____head" % m), JT("wrist%s____head" % m), H(vside + "ForeArm"), H(vside + "Hand"), False)
        segs["hand" + s] = (JT("wrist%s____head" % m), JT("finger2-1%s____head" % m), H(vside + "Hand"), H(vside + "HandIndex2"), True)
        segs["thigh" + s] = (JT("upperleg01%s____head" % m), JT("lowerleg01%s____head" % m), H(vside + "UpLeg"), H(vside + "Leg"), False)
        segs["shin" + s] = (JT("lowerleg01%s____head" % m), JT("foot%s____head" % m), H(vside + "Leg"), H(vside + "Foot"), False)
        segs["foot" + s] = (JT("foot%s____head" % m), JT("toe1-1%s____head" % m), H(vside + "Foot"), H(vside + "ToeBase"), True)
    # body-wide thickness factor: leg + torso height ratio
    g = (H("Neck").z - H("LeftFoot").z) / (JT("neck01____head").z - JT("foot%s____head" % sideMH["L"]).z)
    M = {}
    for k, (A, B, A2, B2, uni) in segs.items():
        d, d2 = (B - A).normalized(), (B2 - A2).normalized(); s = (B2 - A2).length / (B - A).length
        R = d.rotation_difference(d2).to_matrix()
        S = Matrix.Identity(3) * s if uni else (Matrix.Identity(3) * g + (s - g) * Matrix([[d[i] * d[j] for j in range(3)] for i in range(3)]))
        M[k] = (A, A2, R @ S)
    def seg_for(bn):
        b = bn
        while b:
            base = b.split(".")[0]; side = b.split(".")[1] if "." in b else None
            key = next((v for k, v in SEG_OF.items() if base == k or base.startswith(k) and k in ("breast", "pelvis")), None)
            if base.startswith(("finger", "metacarpal")): key = "hand"
            if base.startswith("toe"): key = "foot"
            if key:
                if key in ("spine", "neck", "head"): return key
                sd = "L" if ("." + side) == sideMH["L"] else "R"
                return key + sd
            b = BN[b]["parent"]
        return "head"
    W = json.load(open(SRC + "mh_rigs/default_weights.mhw", encoding="utf8"))["weights"]
    acc = {}; toe = {}
    for bn, lst in W.items():
        if bn not in BN: continue
        k = seg_for(bn)
        for i, w in lst:
            if i in remap:
                acc.setdefault(remap[i], {}); acc[remap[i]][k] = acc[remap[i]].get(k, 0) + w
                if bn.startswith("toe"): toe[remap[i]] = toe.get(remap[i], 0) + w
    for v in ob.data.vertices:
        ws = acc.get(v.index, {"spine": 1.0}); t = sum(ws.values()); p = Vector()
        for k, w in ws.items():
            A, A2, L = M[k]; p += (A2 + L @ (v.co - A)) * (w / t)
        v.co = p
    ob.data.update()
    fit_body.seg_for, fit_body.M = seg_for, M
    fit_body.dom = {i: max(ws, key=ws.get) for i, ws in acc.items()}
    fit_body.toe_w = {i: min(1.0, w / sum(acc[i].values())) for i, w in toe.items()}
    return ob

def cut_above(ob, z, r=0.10, cy=-0.01, dom=None, toe_w=None):
    """Open the neck: cut at z and remove only what is above it inside the neck (radius r round the neck axis), so the
    tops of the shoulders and trapezius stay whole; everything higher than z + 0.06 goes (head)."""
    bm = bmesh.new(); bm.from_mesh(ob.data); bm.verts.ensure_lookup_table()
    tl = bm.verts.layers.float.new("toe")
    for i, w in (toe_w or {}).items(): bm.verts[i][tl] = w
    if dom: bmesh.ops.delete(bm, geom=[bm.verts[i] for i, k in dom.items() if k == "head" and i < len(bm.verts)], context="VERTS")
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, z), plane_no=(0, 0, 1))
    kill = [v for v in bm.verts if v.co.z > z + 1e-5 and (math.hypot(v.co.x, v.co.y - cy) < r or v.co.z > z + 0.035)]
    bmesh.ops.delete(bm, geom=kill, context="VERTS")
    bnd = [e for e in bm.edges if e.is_boundary and all(abs(v.co.z - z) < 1e-4 for v in e.verts)]
    cap = bmesh.ops.holes_fill(bm, edges=bnd, sides=0)["faces"]          # temporary lid: keeps the neck edge a clean loop through decimation
    for f in cap: f.material_index = 1
    print("neck lid faces", len(cap), "boundary edges", len(bnd))
    bm.verts.index_update(); cut_above.toe_w = {v.index: v[tl] for v in bm.verts if v[tl] > 0}
    bm.to_mesh(ob.data); bm.free()

def tris(ob): return sum(len(p.vertices) - 2 for p in ob.data.polygons)

def decimate(col, src, target, name):
    ob = src.copy(); ob.data = src.data.copy(); ob.name = name; col.objects.link(ob)
    bm = bmesh.new(); bm.from_mesh(ob.data); bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.to_mesh(ob.data); bm.free()
    d = ob.modifiers.new("dec", "DECIMATE"); d.decimate_type = "COLLAPSE"; d.ratio = target / tris(ob)
    d.use_symmetry = True; d.symmetry_axis = "X"; d.use_collapse_triangulate = True
    with bpy.context.temp_override(object=ob, active_object=ob): bpy.ops.object.modifier_apply(modifier=d.name)
    bm = bmesh.new(); bm.from_mesh(ob.data)                           # clean: degenerate slivers, loose bits, normals
    bmesh.ops.dissolve_degenerate(bm, dist=1.5e-3, edges=bm.edges[:])
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    for f in bm.faces: f.smooth = False
    bm.to_mesh(ob.data); bm.free()
    return ob

def toes_to_boot(ob, feet, toe_w, reach=1.6):
    """Toes -> the v03 boot toe: each toe vertex moves onto the nearest point of the v03 foot by its toe weight
    (x reach, capped at 1), so the split toes close into one sock/boot front; the ball of the foot fades in."""
    from mathutils.bvhtree import BVHTree
    bm = bmesh.new()
    for f in feet:
        t = bmesh.new(); t.from_mesh(f.data); t.transform(f.matrix_world); me = bpy.data.meshes.new("t"); t.to_mesh(me); t.free(); bm.from_mesh(me)
    bvh = BVHTree.FromBMesh(bm); bm.free()
    for i, w in toe_w.items():
        v = ob.data.vertices[i]; hit = bvh.find_nearest(v.co)
        if hit[0] is not None: v.co = v.co.lerp(hit[0], min(1.0, w * reach))
    ob.data.update()
    bm = bmesh.new(); bm.from_mesh(ob.data); bm.verts.ensure_lookup_table()          # split toes off, close the front as one boot toe
    bmesh.ops.delete(bm, geom=[bm.verts[i] for i in toe_w if toe_w[i] > 0.75], context="VERTS")
    bnd = [e for e in bm.edges if e.is_boundary and all(v.co.z < 0.12 for v in e.verts)]
    bmesh.ops.holes_fill(bm, edges=bnd, sides=0)
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    bm.to_mesh(ob.data); bm.free()
    print("toes moved", len(toe_w), "foot bvh bounds", [tuple(round(c, 2) for c in f.matrix_world @ Vector(f.bound_box[0])) for f in feet],
          "body min z", round(min(v.co.z for v in ob.data.vertices), 3), "max |y|", round(max(abs(v.co.y) for v in ob.data.vertices), 3))

def weld_neck(head, body, zcut):
    """Join the decimated body to the route C head: remove the head's neck cap (8-gon), keep its base level at 1.515,
    bridge it down to the body's cut edge at zcut. Head + bridge stay smooth shaded, the body flat."""
    bm = bmesh.new(); bm.from_mesh(head.data)
    capf = min((f for f in bm.faces if len(f.verts) == 8), key=lambda f: f.calc_center_median().z)
    for v in capf.verts: v.co.z = 1.515
    bmesh.ops.delete(bm, geom=[capf], context="FACES_ONLY")
    nh = len(bm.verts); nf = len(bm.faces); bm.from_mesh(body.data); bm.faces.ensure_lookup_table()
    bmesh.ops.delete(bm, geom=[f for f in bm.faces[nf:] if f.material_index == 1], context="FACES_ONLY")
    bm.verts.ensure_lookup_table(); bm.edges.ensure_lookup_table()
    hb = [e for e in bm.edges if e.is_boundary and all(v.index < nh and abs(v.co.z - 1.515) < 1e-3 for v in e.verts)]
    be = [e for e in bm.edges if e.is_boundary and e.verts[0].index >= nh]; loops = []; left = set(be)
    while left:                                                         # body boundary -> connected loops
        st = [left.pop()]; grp = set(st)
        while st:
            e = st.pop()
            for v in e.verts:
                for e2 in v.link_edges:
                    if e2 in left: left.discard(e2); grp.add(e2); st.append(e2)
        loops.append(grp)
    def cen(g):
        vs = {v for e in g for v in e.verts}; return sum((v.co for v in vs), Vector()) / len(vs)
    for g in loops: print("body boundary loop", len(g), tuple(round(c, 3) for c in cen(g)))
    bb = list(min(loops, key=lambda g: (cen(g) - Vector((0, -0.01, zcut))).length))
    print("weld loops: head", len(hb), "body", len(bb))
    r = bmesh.ops.bridge_loops(bm, edges=hb + bb)
    for f in r["faces"]: f.smooth = True
    rest = [e for e in bm.edges if e.is_boundary and all(v.co.z < 0.2 for v in e.verts)]   # any toe cap the decimation reopened
    if rest: bmesh.ops.holes_fill(bm, edges=rest, sides=0)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    bm.to_mesh(head.data); bm.free()
    bpy.data.objects.remove(body)
    return head, len(r["faces"])
