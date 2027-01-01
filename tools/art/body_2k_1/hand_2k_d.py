# BODY-2K-1 hand, pass D: ONE connected, closed surface.
# Palm = three 12-point rings (wrist, mid palm, knuckle row). The knuckle ring is split into the four finger roots:
# top/bottom points T0..T4 / B0..B4 sit between the fingers and are shared by both neighbours; a webbing point W1..W3
# between each pair sits a little forward, on the palm side, and is shared too (the web between the finger roots).
# Each finger is a 6-point tube grown from its root (knuckle -> middle joint -> last joint -> tip -> blunt pad).
# The thumb grows out of a hole cut in the palm's thumb-side mound (no separate stick), with a bent tip segment.
# The wrist ring is bridged onto the v03 forearm's 4-point end ring and merged, so hand and forearm are one surface.
# All four fingers ride the Index bones (frozen Mixamo "2 Chain Fingers", no bones added).
import bpy, bmesh, math
from mathutils import Vector

FINGERS = [("index", 0.027, 0.081, 0.0185, 0.0150), ("middle", 0.008, 0.092, 0.0190, 0.0155),
           ("ring", -0.011, 0.085, 0.0180, 0.0145), ("pinky", -0.029, 0.062, 0.0155, 0.0125)]   # name, across, length, width, height
TX = [0.0365, 0.0175, -0.0015, -0.0200, -0.0370]          # knuckle-row split points across (thumb side +)

def arc(s):
    return -0.003 + 12.0 * (s - 0.008) ** 2 + (0.004 if s < -0.024 else 0.0)   # knuckle arc; pinky sits lower

def hexa(c, a1, a2, w, h, bump=0.0):
    return [c + a1 * (w / 2), c + a1 * (w * .38) + a2 * (h / 2 + bump), c - a1 * (w * .38) + a2 * (h / 2 + bump),
            c - a1 * (w / 2), c - a1 * (w * .38) - a2 * (h / 2), c + a1 * (w * .38) - a2 * (h / 2)]

def ring12(c, a1, a2, scale, top, bot, side=0.0, u=None, knuckle=False):
    """T0..T4 (top, thumb -> pinky), Spk, B4..B0 (bottom), Sidx. Across positions follow the finger split."""
    xs = [x * scale for x in TX]
    off = (lambda s: -u * arc(s)) if knuckle else (lambda s: Vector())
    T = [c + a1 * x + a2 * top + off(x) for x in xs]
    B = [c + a1 * x - a2 * bot + off(x) for x in xs]
    spk = c + a1 * (xs[-1] - 0.004 * scale) + a2 * side + off(xs[-1])
    sid = c + a1 * (xs[0] + 0.004 * scale) + a2 * side + off(xs[0])
    return T + [spk] + list(reversed(B)) + [sid]

def build_hand(col, arm, side="Left", name=None, forearm=None):
    mw = arm.matrix_world
    B_ = lambda n: arm.data.bones["mixamorig:%s%s" % (side, n)]
    H = lambda n: mw @ B_(n).head_local
    sx = 1 if side == "Left" else -1
    wrist, k_mid, pip_mid = H("Hand"), H("HandIndex2"), H("HandIndex3")
    u = (pip_mid - k_mid).normalized(); uh = (k_mid - wrist).normalized()
    v0 = Vector((0, -1, 0)); v = (v0 - u * v0.dot(u)).normalized()
    back = (u.cross(v) * -1 * sx).normalized()
    vh = (v0 - uh * v0.dot(uh)).normalized(); backh = (uh.cross(vh) * -1 * sx).normalized()
    bm = bmesh.new(); dl = bm.verts.layers.deform.verify(); groups = []; RINGS = {}
    def g(nm):
        if nm not in groups: groups.append(nm)
        return groups.index(nm)
    def mk(p, wts):
        vv = bm.verts.new(p)
        for nm, wt in wts: vv[dl][g("mixamorig:%s%s" % (side, nm))] = wt
        return vv
    def ring(pts, wts): return [mk(p, wts) for p in pts]
    def bridge(r1, r2):
        n = len(r1)
        for j in range(n): bm.faces.new((r1[j], r1[(j + 1) % n], r2[(j + 1) % n], r2[j]))
    L = (k_mid - wrist).length
    KN = [("HandIndex1", .5), ("HandIndex2", .5)]                  # knuckle row bends with the fingers
    wr = ring(ring12(wrist - uh * 0.004, vh, backh, 0.66, 0.019, 0.019), [("Hand", 1)])
    md = ring(ring12(wrist + uh * (L * 0.5), vh, backh, 0.96, 0.013, 0.019, -0.002), [("Hand", 1)])
    kn = ring(ring12(k_mid, v, back, 1.0, 0.0085, 0.0095, 0.0, u, knuckle=True), KN)
    for j in (7, 8, 9): md[j].co += backh * 0.007                  # palm cup: the middle of the palm sinks between the pads
    for j in (1, 2, 3): kn[j].co += back * 0.0015                  # knuckles stand up on the back of the hand
    bridge(wr, md); bridge(md, kn)
    # webbing points between finger roots: forward of the knuckle, below mid height
    W = [None] + [mk(k_mid + v * TX[i] - u * arc(TX[i]) + u * 0.011 - back * 0.002, KN) for i in (1, 2, 3)] + [None]
    T, Bt = kn[0:5], [kn[10], kn[9], kn[8], kn[7], kn[6]]          # B0..B4
    S_idx, S_pk = kn[11], kn[5]
    for fi, (nm, off, ln, w, h) in enumerate(FINGERS):
        left = S_idx if fi == 0 else W[fi]; right = S_pk if fi == 3 else W[fi + 1]
        root = [left, T[fi], T[fi + 1], right, Bt[fi + 1], Bt[fi]]           # hexa order: +side, +top, -top, -side, -bottom, +bottom
        sp = {"index": 2, "middle": 0, "ring": -2, "pinky": -5}[nm]
        uu = (u + v * math.tan(math.radians(sp))).normalized()
        pre = {"index": 0, "middle": 0, "ring": 8, "pinky": 18}[nm]          # relaxed cascade
        uu = (uu * math.cos(math.radians(pre)) - back * math.sin(math.radians(pre))).normalized()
        k = sum((p.co for p in root), Vector()) / 6
        pip = k + uu * (ln * 0.50); dip = pip + uu * (ln * 0.29)
        ud = (uu * math.cos(math.radians(40)) - back * math.sin(math.radians(40))).normalized()   # tip bend built in (3rd bend)
        tip = dip + ud * (ln * 0.17); end = tip + ud * 0.0035
        fr = [root, ring(hexa(pip, v, back, w * .93, h * .93, 0.001), [("HandIndex2", .5), ("HandIndex3", .5)]),
              ring(hexa(dip, v, back, w * .86, h * .86, 0.0005), [("HandIndex3", 1)]),
              ring(hexa(tip, v, back, w * .80, h * .80), [("HandIndex3", 1)])]
        RINGS[nm] = fr
        for a, b in zip(fr, fr[1:]): bridge(a, b)
        cap = mk(end, [("HandIndex3", 1)])
        for j in range(6): bm.faces.new((fr[-1][j], fr[-1][(j + 1) % 6], cap))
    # thumb: cut the two palm quads on the thumb-side pad (B1-B0, B0-Sidx between wrist and mid rings) and grow from the hole
    t1, t2, t3, t4 = H("HandThumb1"), H("HandThumb2"), H("HandThumb3"), H("HandThumb4")
    bm.faces.ensure_lookup_table()
    hole_q = [f for f in bm.faces if set(f.verts) in ({wr[9], wr[10], md[10], md[9]}, {wr[10], wr[11], md[11], md[10]})]
    for p_ in (wr[10], md[10], md[11]): p_.co += -backh * 0.004 + vh * 0.004     # the mound swells out of the palm
    bmesh.ops.delete(bm, geom=hole_q, context="FACES_ONLY")
    tu = (t4 - t2).normalized(); a1 = tu.cross(back).normalized(); a2 = a1.cross(tu).normalized() * -1
    tr = [ring(hexa(t1 + tu * 0.010, a1, a2, 0.026, 0.021), [("Hand", .5), ("HandThumb1", .5)]),
          ring(hexa(t2, a1, a2, 0.022, 0.019, 0.001), [("HandThumb1", .5), ("HandThumb2", .5)]),
          ring(hexa(t3, a1, a2, 0.020, 0.017), [("HandThumb2", .5), ("HandThumb3", .5)])]
    td = ((t4 - t3).normalized() * math.cos(math.radians(25)) - a2 * math.sin(math.radians(25))).normalized()   # bent tip segment
    tr.append(ring(hexa(t3 + td * 0.020, a1, a2, 0.019, 0.015), [("HandThumb3", 1)]))
    bm.edges.ensure_lookup_table()
    hv = [wr[9], wr[10], wr[11], md[11], md[10], md[9]]               # the hole's rim, in order
    hole_e = [bm.edges.get((hv[k], hv[(k + 1) % 6])) for k in range(6)]
    wire = bm.edges.get((wr[10], md[10]))
    if wire is not None and not wire.link_faces: bm.edges.remove(wire)
    r0e = [bm.edges.new((tr[0][j], tr[0][(j + 1) % 6])) for j in range(6)]
    bmesh.ops.bridge_loops(bm, edges=hole_e + r0e)
    for a, b in zip(tr, tr[1:]): bridge(a, b)
    cap = mk(t3 + td * 0.026 - a2 * 0.001, [("HandThumb3", 1)])     # blunt pad
    for j in range(6): bm.faces.new((tr[-1][j], tr[-1][(j + 1) % 6], cap))
    bm.edges.ensure_lookup_table()
    for e in [e for e in bm.edges if not e.link_faces]: bm.edges.remove(e)   # the wire edge left inside the thumb hole
    # wrist: copy the v03 forearm into this mesh, open its end, and stitch the 12-point wrist ring to its 4-point end
    if forearm is not None:
        fme = forearm.data; fmw = forearm.matrix_world; gn = {vg.index: vg.name for vg in forearm.vertex_groups}
        fvs = []
        for fv in fme.vertices:
            nv = bm.verts.new(fmw @ fv.co)
            for ge in fv.groups:
                if ge.weight > 0: nv[dl][g(gn[ge.group])] = ge.weight
            fvs.append(nv)
        for p in fme.polygons: bm.faces.new([fvs[k] for k in p.vertices])
        bmesh.ops.remove_doubles(bm, verts=fvs, dist=1e-5); fvs = [x for x in fvs if x.is_valid]   # the v03 part has split verts
        wx = lambda vv: (vv.co - wrist).dot(uh)
        ring4 = sorted(fvs, key=wx)[-4:]                               # the v03 forearm is an open tube: its last ring of 4
        ang = lambda vv: math.atan2((vv.co - wrist).dot(backh), (vv.co - wrist).dot(vh))
        aw = [ang(x) for x in wr]; dirn = 1 if math.sin(aw[1] - aw[0]) > 0 else -1   # wrist ring's turning direction
        rel = lambda a_: ((a_ - aw[0]) * dirn) % (2 * math.pi)
        ring4.sort(key=lambda x: rel(ang(x)))
        A = [rel(a_) for a_ in aw] + [2 * math.pi]; Bq = [rel(ang(x)) for x in ring4] + [rel(ang(ring4[0])) + 2 * math.pi]
        i_, j_ = 0, 0
        while i_ < 12 or j_ < 4:                                   # stitch the two rings in order of angle
            if j_ >= 4 or (i_ < 12 and A[i_ + 1] <= Bq[j_ + 1]):
                bm.faces.new((wr[i_], wr[(i_ + 1) % 12], ring4[j_ % 4])); i_ += 1
            else:
                bm.faces.new((wr[i_ % 12], ring4[(j_ + 1) % 4], ring4[j_])); j_ += 1
    else:
        bm.faces.new(list(reversed(wr)))
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.verts.index_update()
    RIDX = {k_: [[x.index for x in r] for r in rs] for k_, rs in RINGS.items()}
    me = bpy.data.meshes.new(name or "Hand2kD_" + side); bm.to_mesh(me); bm.free()
    ob = bpy.data.objects.new(me.name, me); col.objects.link(ob)
    for nm in groups: ob.vertex_groups.new(name=nm)
    m = ob.modifiers.new("arm", "ARMATURE"); m.object = arm
    return ob, dict(u=u, v=v, back=back, knuckle=k_mid, rings=RIDX)

def grip(arm, side="Left", curl=(0, 40, 80), thumb=(70, 40, 40)):
    """Curl the Index chain (all fingers); the thumb drops onto the bar's near side and lies along it."""
    mw = arm.matrix_world; inv = mw.inverted().to_3x3()
    from mathutils import Matrix
    def rot(bn, axis_w, deg):
        pb = arm.pose.bones["mixamorig:%s%s" % (side, bn)]; bpy.context.view_layer.update()
        h = pb.head.copy(); ax = (inv @ axis_w).normalized()
        pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(deg), 4, ax) @ Matrix.Translation(-h) @ pb.matrix
        bpy.context.view_layer.update()
    B = lambda n: mw @ arm.data.bones["mixamorig:%s%s" % (side, n)].head_local
    u = (B("HandIndex3") - B("HandIndex2")).normalized(); v0 = Vector((0, -1, 0)); v = (v0 - u * v0.dot(u)).normalized()
    sx = 1 if side == "Left" else -1
    for bn, d in zip(("HandIndex1", "HandIndex2", "HandIndex3"), curl): rot(bn, v * -sx, d)
    rot("HandThumb1", u * sx, thumb[0])
    for bn, d in zip(("HandThumb2", "HandThumb3"), thumb[1:]): rot(bn, v * sx, d)
