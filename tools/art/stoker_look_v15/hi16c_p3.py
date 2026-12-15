# BAKE-1 step 1, pass 3 = pass 2 + the director's draw-over (head band lines + insets, chimney slot, shoulder boss groove,
# arm drum inset + ring, chest side groove, waist strap with ticks, hip louvres), light insets on small plain faces, dent on the visible panel.
# pass 2 notes: the high model must pass the squint test (read differently from the low when blurred / thumbnail).
# Pass 1 (hi16c.py) only added surface detail (1 mm bevels, rivets, bolts). Pass 2 adds MEDIUM forms (1-2 cm on this ~0.95 m mob) that change light and shadow:
#   recessed panels in raised frames, stepped raised plates, ribs on long limb faces, a hub housing at every limb joint, knuckle blocks,
#   grille door hinge + latch + channelled bars/rim step, a pipe run with clamps down the chest back, chimney collar + band, sole step + toe ribs.
# Hand-placed (unique-UV parts only): one dent (back plate), one repair plate (back plate), one bent corner (chest top).
# Changes from pass 1: fewer rivets (big plates only, none on upper arm / hip), rough uneven weld beads, bevel only on corners over 50 deg
# (12- and 8-sided drums and the head collar stay faceted), the stick is a rough branch (bent, knobbly, two cut twigs).
# Everything sits on or in the low surface, so it bakes onto the v16c low; the low mesh, bones, UV and silhouette are not changed.
# usage: blender -b stoker_G_v16ctex_rig.blend --python hi16c_p3.py -- <decals.json> <out.blend>
import bpy, bmesh, sys, json, math, random, zlib
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree
A = sys.argv[sys.argv.index("--") + 1:]; DEC = json.load(open(A[0])); OUT = A[1]
OB = bpy.data.objects; sc = bpy.context.scene; RNG = random.Random(16)
PARTS = [o for o in OB if o.type == "MESH" and o.name != "embers"]
REP = {"bolts": 0, "panels_recessed": 0, "panels_raised": 0, "ribs": 0, "hubs": 0, "knuckles": 0, "rivets": 0, "weld_m": 0.0}
NO_RIVET = {"upper_arm_L", "upper_arm_R", "hip_L", "hip_R", "grille_door", "stick"}
SHARED = ("ankle", "foot", "forearm", "hand", "heel_spring", "hip", "shin", "thigh")


def link(name, bm, parent):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    o.parent = parent; o.matrix_parent_inverse = Matrix.Identity(4); o.matrix_basis = Matrix.Identity(4)
    me.materials.append(parent.data.materials[0])
    for p in me.polygons: p.use_smooth = True
    return o


def frame(ax, up=None):
    z = Vector(ax).normalized(); x = Vector(up) if up is not None else (Vector((1, 0, 0)) if abs(z.x) < 0.9 else Vector((0, 1, 0)))
    x = (x - z * x.dot(z)).normalized(); return Matrix((x, z.cross(x), z)).transposed()


def box(bm, c, M3, sx, sy, sz):                                    # a box centred at c, axes = columns of M3
    bmesh.ops.create_cube(bm, size=1.0, matrix=Matrix.Translation(c) @ M3.to_4x4() @ Matrix.Diagonal((sx, sy, sz, 1)))


def bevel_obj(o, w, angle=50, seg=3):
    m = o.modifiers.new("bv", "BEVEL"); m.width = w; m.segments = seg; m.limit_method = "ANGLE"; m.angle_limit = math.radians(angle); m.use_clamp_overlap = True
    with bpy.context.temp_override(object=o, active_object=o): bpy.ops.object.modifier_apply(modifier="bv")


def bvh(o):
    bm = bmesh.new(); bm.from_mesh(o.data); t = BVHTree.FromBMesh(bm); bm.free(); return t


# ---------- rough weld beads along every open seam (pass 2: uneven size, jitter, gaps, odd big blobs)
def weld(o):
    bm = bmesh.new(); bm.from_mesh(o.data); E = [(e.verts[0].co.copy(), e.verts[1].co.copy()) for e in bm.edges if e.is_boundary]; bm.free()
    if not E: return
    r0 = max(0.0009, min(0.0018, min(o.dimensions) * 0.025)); out = bmesh.new(); L = 0.0
    for a, b in E:
        d = b - a; ln = d.length
        if ln < 1e-5: continue
        L += ln; M = frame(d); t = 0.0
        while t <= ln:
            if RNG.random() > 0.04:
                q = r0 * RNG.uniform(0.65, 1.45) * (1.6 if RNG.random() < 0.05 else 1.0)
                off = M @ Vector((RNG.uniform(-0.4, 0.4) * r0, RNG.uniform(-0.4, 0.4) * r0, 0))
                bmesh.ops.create_uvsphere(out, u_segments=6, v_segments=4, radius=q,
                                          matrix=Matrix.Translation(a + d * (t / ln) + off) @ M.to_4x4() @ Matrix.Rotation(RNG.uniform(0, 6.3), 4, "Z") @ Matrix.Diagonal((1.0, RNG.uniform(0.7, 1.0), RNG.uniform(0.6, 0.9), 1)))
            t += r0 * RNG.uniform(0.5, 1.0)
    REP["weld_m"] += L
    link(o.name + "_weld", out, o)


# ---------- pass 3: the director's draw-over (15 Dec) - grooves and insets cut into plain faces seen from the front
# A mark = a rectangle on the surface (centre c, axes u/v, half sizes hu/hv, world space) cut in by `dep`.
# "flat": faces facing w = u x v; "radial": faces round an axis (drums, chimney), pushed in toward the axis; ring=True: all the way round.
CLAIM = {}


def _loc(o, c, u, v, ax_p=None, ax_d=None, fdir=None):
    Mi = o.matrix_world.inverted(); R = Mi.to_3x3()
    nz = lambda d: (R @ Vector(d)).normalized() if d is not None else None
    return Mi @ Vector(c), nz(u), nz(v), (Mi @ Vector(ax_p) if ax_p is not None else None), nz(ax_d), nz(fdir)


def _inside(m, fc, fn, mg):
    d = fc - m["c"]
    if abs(d.dot(m["u"])) > m["hu"] + mg: return False
    if not m["ring"] and abs(d.dot(m["v"])) > m["hv"] + mg: return False
    if m["ax_p"] is None:
        w = m["w"]; return fn.dot(w) > 0.7 and abs(d.dot(w)) < 0.006 + mg * 0.5
    q = fc - m["ax_p"]; rd = q - m["ax_d"] * q.dot(m["ax_d"]); r = rd.length
    if r < 1e-6: return False
    rd /= r
    if not (m["rmin"] <= r <= m["rmax"]) or fn.dot(rd) < 0.6: return False
    return m["fdir"] is None or rd.dot(m["fdir"]) > 0.25


def carve(on, c, u, v, hu, hv, dep, ax_p=None, ax_d=None, fdir=None, ring=False, rr=(0.0, 1.0), mgb=0.012):
    o = OB[on]; cl, ul, vl, ap, ad, fd = _loc(o, c, u, v, ax_p, ax_d, fdir)
    m = dict(c=cl, u=ul, v=vl, w=ul.cross(vl).normalized(), hu=hu, hv=hv, ax_p=ap, ax_d=ad, fdir=fd, ring=ring, rmin=rr[0], rmax=rr[1])
    if ap is None and m["w"].dot(fd if fd is not None else m["w"]) < 0: m["w"] = -m["w"]
    bm = bmesh.new(); bm.from_mesh(o.data)
    sel = lambda mg: [f for f in bm.faces if _inside(m, f.calc_center_median(), f.normal, mg)]
    planes = [(cl + ul * hu, ul), (cl - ul * hu, ul)] + ([] if ring else [(cl + vl * hv, vl), (cl - vl * hv, vl)])
    for pc, pn in planes:
        F = sel(mgb)                                               # faces near enough to be cut (tall facets need a wider reach)
        if not F: continue
        g = set(F); [g.update(f.edges) or g.update(f.verts) for f in F]
        bmesh.ops.bisect_plane(bm, geom=list(g), plane_co=pc, plane_no=pn)
    ins = sel(-0.0002)
    if ins:
        ret = bmesh.ops.extrude_face_region(bm, geom=ins); bmesh.ops.delete(bm, geom=ins, context="FACES")
        for x in [e for e in ret["geom"] if isinstance(e, bmesh.types.BMVert)]:
            if ap is None: x.co -= m["w"] * dep
            else:
                q = x.co - ap; rd = (q - ad * q.dot(ad)).normalized(); x.co -= rd * dep
    bm.to_mesh(o.data); bm.free()
    if max(o.dimensions) > 1.5: raise RuntimeError(f"BROKEN {on} by carve at {[round(x, 4) for x in c]} hu {hu} hv {hv}")
    CLAIM.setdefault(on, []).append(m); REP["marks"] = REP.get("marks", 0) + 1; REP["mark_faces"] = REP.get("mark_faces", 0) + len(ins)
    return len(ins)


def claimed(on, fc, fn):
    return any(_inside(m, fc, fn, 0.02) for m in CLAIM.get(on, []))


def surf(on, o_w, d_w):                                             # the point on part `on` hit from o_w along d_w (world)
    o = OB[on]; Mi = o.matrix_world.inverted(); T = bvh(o); h = T.ray_cast(Mi @ Vector(o_w), (Mi.to_3x3() @ Vector(d_w)).normalized())
    return (o.matrix_world @ h[0], (o.matrix_world.to_3x3() @ h[1]).normalized()) if h[0] is not None else (None, None)


def director_marks():
    X, Y, Z = Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, 1)); out = {}
    # 1 head collar (the 12-sided drum on the chest under the hood, apothem 0.0676, z 0.843-0.893): a groove along the top and the bottom,
    #   a small inset on the viewer-left front facet, a wide one on the viewer-right front facet; the two side facets get a light inset too
    HA = Vector((0, 0, 0))
    for z in (0.8875, 0.8485):                                     # flat cut per front facet (a radial ring on this drum threw a vertex away)
        out["head_line_%.3f" % z] = 0
        for ang in (-135, -105, -75, -45):
            a = math.radians(ang); nd = Vector((math.cos(a), math.sin(a), 0)); t = Z.cross(nd)
            out["head_line_%.3f" % z] += carve("chest", nd * 0.0676 + Z * z, t, Z, 0.0182, 0.0022, 0.0028, fdir=nd, mgb=0.03)
    for nm, ang, hu, hv in (("head_rect_s", -105, 0.0075, 0.0085), ("head_rect_w", -75, 0.0135, 0.0085), ("head_rect_l", -135, 0.0105, 0.007), ("head_rect_r", -45, 0.0105, 0.007)):
        a = math.radians(ang); nd = Vector((math.cos(a), math.sin(a), 0)); t = Z.cross(nd)
        out[nm] = carve("chest", nd * 0.0676 + Z * 0.868, t, Z, hu, hv, 0.0035, fdir=nd)
    # 2 chimney (8-sided column, apothem 0.0194, axis (0.075, 0.05)): one vertical slot on the facet that faces the camera
    ax = Vector((0.075, 0.05, 0.0)); a = math.radians(-68); fd = Vector((math.cos(a), math.sin(a), 0)); t = Z.cross(fd)
    out["chimney"] = carve("chest", ax + fd * 0.0194 + Z * 0.872, t, Z, 0.0022, 0.03, 0.003, fdir=fd)
    for s in (1, -1):
        sx = Vector((s, 1, 1)); ua = "upper_arm_" + ("L" if s > 0 else "R")
        A = Vector((s * 0.19, -0.011, 0.803))
        # 3/4 shoulders: groove round the chest's 10-sided shoulder boss, a rounded inset on the arm drum front, a ring near the drum's outer end
        out["boss_" + ua] = carve("chest", Vector((s * 0.1605, -0.011, 0.803)), X, Z, 0.0024, 1, 0.003, ax_p=A, ax_d=X, ring=True, rr=(0.035, 0.09))
        out["drum_rect_" + ua] = carve(ua, A + Vector((s * -0.001, -0.04, 0)), X, Z, 0.0095, 0.021, 0.004, ax_p=A, ax_d=X, fdir=-Y, rr=(0.025, 0.06))
        out["drum_ring_" + ua] = carve(ua, A + Vector((s * 0.0155, 0, 0)), X, Z, 0.002, 1, 0.0025, ax_p=A, ax_d=X, ring=True, rr=(0.025, 0.06))
        # 5 chest side wall behind the door hinge: one long vertical groove
        out["side_" + ua] = carve("chest", Vector((s * 0.153, -0.042, 0.675)), Y, Z, 0.0024, 0.052, 0.003, fdir=Vector((s, 0, 0)))
        # 7 hip block upper corner: two short slanted louvres
        for k, z in enumerate((0.489, 0.477)):
            uu = Vector((0, math.cos(0.35), math.sin(0.35))) if s > 0 else Vector((0, math.cos(0.35), math.sin(0.35)))
            out[f"louvre{k}_{s}"] = carve("torso", Vector((s * 0.083, -0.045, z)), uu, uu.cross(Vector((s, 0, 0))).normalized(), 0.011, 0.0022, 0.003, fdir=Vector((s, 0, 0)))
    # 6 waist drum: a strap groove round it with short cross ticks
    TA = Vector((0, 0.004, 0)); nt = 0
    for k in range(16):                                            # ticks at the facet centres (16 facets), flat cut into each facet
        a = 2 * math.pi * k / 16 - math.pi / 2; rd = Vector((math.cos(a), math.sin(a), 0)); hc, hn = surf("torso", TA + rd * 0.3 + Z * 0.518, -rd)
        if hc is None or abs(hn.z) > 0.3: continue
        hn = Vector((hn.x, hn.y, 0)).normalized(); nt += carve("torso", hc, Z.cross(hn), Z, 0.0018, 0.010, 0.0025, fdir=hn)
    out["waist_ticks_faces"] = nt
    out["waist_band"] = carve("torso", TA + Z * 0.518, Z, X, 0.0028, 1, 0.003, ax_p=TA, ax_d=Z, ring=True, rr=(0.07, 0.095))
    print("MARKS", json.dumps(out))


# ---------- plates: recessed panel in a raised frame, or a stepped raised plate; ribs on long narrow plates; rivets only on big plates
def plates(o):
    bm = bmesh.new(); bm.from_mesh(o.data); bm.faces.ensure_lookup_table(); rv = bmesh.new(); ribs = bmesh.new()
    door = o.name == "grille_door"; cand = []; T0 = BVHTree.FromBMesh(bm)
    for f in bm.faces:
        if len(f.verts) < 4: continue
        if door and f.material_index != 0: continue
        if claimed(o.name, f.calc_center_median(), f.normal): continue
        n = f.normal; c = f.calc_center_median()
        if max(abs((v.co - c).dot(n)) for v in f.verts) > 2e-4: continue
        cv = [((f.loops[i].vert.co - f.loops[i - 1].vert.co).cross(f.loops[(i + 1) % len(f.loops)].vert.co - f.loops[i].vert.co)).dot(n) for i in range(len(f.loops))]
        if min(cv) < -1e-9: continue
        if (min(e.calc_length() for e in f.edges) < 0.0015 or f.calc_area() < 4e-5) and o.name == "chest":
            continue                                               # slivers left by the pass-3 head-line cuts on the chest: an inset on one explodes
        # in-plane extent along the longest edge direction
        le = max(f.edges, key=lambda e: e.calc_length()); u = (le.verts[1].co - le.verts[0].co).normalized(); v_ = n.cross(u)
        pu = [(x.co - c).dot(u) for x in f.verts]; pv = [(x.co - c).dot(v_) for x in f.verts]
        w, h = max(pu) - min(pu), max(pv) - min(pv)
        cand.append((f, c.copy(), n.copy(), u, v_, w, h))
    for f, c, n, u, v_, w, h in cand:
        s = min(w, h); lng = max(w, h)
        if door:                                                   # grille: channel in every bar / rim face = a real section with a rim step
            if n.y < -0.9 and s > 0.012:
                bmesh.ops.inset_region(bm, faces=[f], thickness=0.0025, depth=0, use_even_offset=True)
                bmesh.ops.inset_region(bm, faces=[f], thickness=0.0008, depth=-0.0025, use_even_offset=True)
                REP["panels_recessed"] += 1
            continue
        if s >= 0.05:
            hit = T0.ray_cast(c - n * 0.0003, -n, 0.012)               # thin plate: a recess would break through its back face -> raise instead
            thin = hit[0] is not None
            fw = max(0.006, min(0.012, s * 0.12)); dep = max(0.003, min(0.008, s * 0.08))
            raised = (zlib.crc32(f"{o.name[:-2] if o.name.endswith(('_L', '_R')) else o.name}{abs(round(c.x, 2))}{round(c.z, 2)}".encode()) % 10) < 3 and s < 0.12
            if thin and not raised:
                if T0.ray_cast(c + n * 0.0003, n, 0.06)[0] is not None: continue   # faces into the body = the hidden back side of a thin plate: leave it alone
                dep = min(dep, max(0.0, hit[2] - 0.0015))
            bmesh.ops.inset_region(bm, faces=[f], thickness=fw, depth=0, use_even_offset=True)
            bmesh.ops.inset_region(bm, faces=[f], thickness=0.0015, depth=(0.003 if raised else -dep), use_even_offset=True)
            REP["panels_raised" if raised else "panels_recessed"] += 1
            if s >= 0.10 and o.name not in NO_RIVET:                # rivets only on big plates, every 4.5 cm on the frame mid line
                ring = [x.co.copy() for x in f.verts]; cc = f.calc_center_median(); N = len(ring); sd = fw * 0.5 + 0.0015
                loop = []
                for i in range(N):
                    p0, p1, p2 = ring[i - 1], ring[i], ring[(i + 1) % N]
                    n1 = (p1 - p0).cross(n).normalized(); n2 = (p2 - p1).cross(n).normalized()
                    if n1.dot(p1 - cc) < 0: n1, n2 = -n1, -n2
                    loop.append(p1 + (n1 + n2) * (sd / max(0.3, 1 + n1.dot(n2))) - n * (0 if True else 0))
                for i in range(N):
                    a, b = loop[i], loop[(i + 1) % N]; k = max(1, int((b - a).length / 0.045))
                    for j in range(k):
                        bmesh.ops.create_uvsphere(rv, u_segments=8, v_segments=4, radius=0.0032, matrix=Matrix.Translation(a + (b - a) * (j / k)) @ frame(n).to_4x4() @ Matrix.Diagonal((1, 1, 0.55, 1)))
                        REP["rivets"] += 1
        elif s >= 0.025 and lng >= 0.08 and lng / max(s, 1e-4) > 2.2 and o.name not in ("stick",):   # long narrow limb plate: one raised rib along it
            M3 = Matrix((u, v_, n)).transposed(); box(ribs, c + n * 0.0015, M3, lng * 0.7, min(0.008, s * 0.3), 0.007); REP["ribs"] += 1
        elif s >= 0.02 and lng >= 0.035 and o.name != "stick":     # pass 3: light inset on the small plain faces the director's note covers ("every plain surface")
            hit = T0.ray_cast(c - n * 0.0003, -n, 0.006)
            if hit[0] is not None and T0.ray_cast(c + n * 0.0003, n, 0.06)[0] is not None: continue
            bmesh.ops.inset_region(bm, faces=[f], thickness=max(0.003, min(0.006, s * 0.16)), depth=0, use_even_offset=True)
            bmesh.ops.inset_region(bm, faces=[f], thickness=0.0008, depth=-0.0015, use_even_offset=True); REP["panels_small"] = REP.get("panels_small", 0) + 1
    bm.to_mesh(o.data); bm.free()
    if len(rv.verts): link(o.name + "_rivets", rv, o)
    else: rv.free()
    if len(ribs.verts): r = link(o.name + "_ribs", ribs, o); bevel_obj(r, 0.0015, 30, 2)
    else: ribs.free()


# ---------- a hub housing on both outer sides of every limb joint (raycast along the joint axis = parent local X)
def hubs():
    for ch in PARTS:
        p = ch.parent
        if not p or p.type != "MESH" or not any(ch.name.startswith(s) for s in ("thigh", "shin", "ankle", "forearm", "hand", "foot")): continue
        piv = p.matrix_world.inverted() @ ch.matrix_world.translation; T = bvh(p); bm = bmesh.new(); s = sorted(p.dimensions)[1]
        r = max(0.010, min(0.022, s * 0.28))
        for sgn in (1, -1):
            hit = T.ray_cast(piv + Vector((sgn * 0.5, 0, 0)), Vector((-sgn, 0, 0)))
            if hit[0] is None: continue
            loc, nrm = hit[0], hit[1]
            if nrm.x * sgn < 0.5: continue
            M = Matrix.Translation(loc) @ frame(nrm).to_4x4()
            bmesh.ops.create_cone(bm, cap_ends=True, segments=12, radius1=r, radius2=r * 0.92, depth=0.010, matrix=M @ Matrix.Translation((0, 0, 0.001)))          # housing
            bmesh.ops.create_cone(bm, cap_ends=True, segments=6, radius1=r * 0.45, radius2=r * 0.45, depth=0.006, matrix=M @ Matrix.Translation((0, 0, 0.008)))     # pin nut
            REP["hubs"] += 1
        if len(bm.verts): h = link(f"{p.name}_hub_{ch.name}", bm, p); bevel_obj(h, 0.0012, 30, 2)
        else: bm.free()


def knuckles():
    for hand in ("hand_L", "hand_R"):
        h = OB[hand]; bm = bmesh.new()
        for ch in [c for c in PARTS if c.parent == h and c.name.startswith(("finger", "thumb"))]:
            piv = h.matrix_world.inverted() @ ch.matrix_world.translation
            box(bm, piv + Vector((0, 0, -0.004)), Matrix.Identity(3), 0.020, 0.013, 0.013); REP["knuckles"] += 1
        k = link(hand + "_knuckles", bm, h); bevel_obj(k, 0.0015, 30, 2)


def door_parts():
    g = OB["grille_door"]; T = bvh(g); bm = bmesh.new()
    for z in (-0.095, 0.0, 0.095):                                 # hinge: 3 knuckles on the hinge axis (local Z through the origin) + leaves
        bmesh.ops.create_cone(bm, cap_ends=True, segments=12, radius1=0.009, radius2=0.009, depth=0.032, matrix=Matrix.Translation((0.004, -0.012, z)))
        box(bm, Vector((-0.018, -0.006 - 0.012, z)), Matrix.Identity(3), 0.036, 0.004, 0.028)
    hit = T.ray_cast(Vector((-0.285, -0.5, 0.0)), Vector((0, 1, 0)))
    y = hit[0].y if hit[0] else -0.06
    box(bm, Vector((-0.287, y - 0.006, 0.0)), Matrix.Identity(3), 0.022, 0.012, 0.046)        # latch block
    box(bm, Vector((-0.287, y - 0.016, -0.018)), Matrix.Rotation(0.25, 3, "Y"), 0.010, 0.008, 0.060)   # latch lever
    d = link("grille_door_hinge_latch", bm, g); bevel_obj(d, 0.0015, 30, 2)


def chimney():
    ch = OB["chest"]; c = json.load(open("D:/Game Dev/Dopamine Factory/tools/art/proc_models/stoker_v16c.json"))["anchors"]["chimney"]
    cc = ch.matrix_world.inverted() @ Vector(c["c"]); r = c["r"]; bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=8, radius1=r + 0.008, radius2=r + 0.004, depth=0.022, matrix=Matrix.Translation((cc.x, cc.y, 0.283)))     # base collar
    bmesh.ops.create_cone(bm, cap_ends=True, segments=8, radius1=r + 0.004, radius2=r + 0.004, depth=0.010, matrix=Matrix.Translation((cc.x, cc.y, 0.335)))     # mid band
    bmesh.ops.create_cone(bm, cap_ends=False, segments=8, radius1=r + 0.007, radius2=r + 0.007, depth=0.012, matrix=Matrix.Translation((cc.x, cc.y, cc.z - 0.006)))  # cap lip
    k = link("chest_chimney_collar", bm, ch); bevel_obj(k, 0.0012, 50, 2)


def pipe():                                                        # pipe run down the chest back corner into the waist, with clamps (chest UV is unique)
    ch = OB["chest"]; T = bvh(ch); pts = []
    for z in (0.26, 0.20, 0.12, 0.04, -0.03, -0.065):
        hit = T.ray_cast(Vector((-0.132, 0.6, z)), Vector((0, -1, 0)))
        if hit[0] is not None: pts.append(hit[0] + Vector((0, 0.009, 0)))
    if len(pts) < 3: print("PIPE skipped"); return
    cu = bpy.data.curves.new("pipe", "CURVE"); cu.dimensions = "3D"; cu.bevel_depth = 0.0065; cu.bevel_resolution = 3
    sp = cu.splines.new("NURBS"); sp.points.add(len(pts) - 1); sp.use_endpoint_u = True; sp.order_u = 3
    for p_, q in zip(sp.points, pts): p_.co = (*q, 1)
    o = bpy.data.objects.new("chest_pipe", cu); sc.collection.objects.link(o); o.parent = ch; o.matrix_parent_inverse = Matrix.Identity(4)
    bm = bmesh.new()
    for q in pts[1:-1]:
        bmesh.ops.create_cone(bm, cap_ends=True, segments=12, radius1=0.0095, radius2=0.0095, depth=0.007, matrix=Matrix.Translation(q))
        box(bm, q + Vector((0.012, -0.004, 0)), Matrix.Identity(3), 0.012, 0.004, 0.007)
    link("chest_pipe_clamps", bm, ch)
    with bpy.context.temp_override(selected_editable_objects=[o], active_object=o, object=o): bpy.ops.object.convert(target="MESH")
    REP["pipe_points"] = len(pts)


def feet():
    for n in ("foot_L", "foot_R"):
        f = OB[n]; bm = bmesh.new(); bm.from_mesh(f.data)
        bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, -0.019), plane_no=(0, 0, 1))
        P = [v for v in bm.verts if v.co.z < -0.0195]
        if P:
            cx = sum(v.co.x for v in P) / len(P); cy = sum(v.co.y for v in P) / len(P)
            for v in P:                                            # sole step: the lower 1 cm of the plate sits 5 mm in
                d = Vector((v.co.x - cx, v.co.y - cy, 0)); L = d.length
                if L > 0.006: v.co -= d / L * 0.005
        bm.to_mesh(f.data); bm.free()
        T = bvh(f); rb = bmesh.new()
        for y in (-0.158, -0.138, -0.118):                          # toe ribs (tread) across the front of the plate
            hit = T.ray_cast(Vector((0, y, 0.3)), Vector((0, 0, -1)))
            if hit[0] is not None: box(rb, hit[0] + Vector((0, 0, 0.002)), Matrix.Identity(3), 0.13, 0.006, 0.006)
        if len(rb.verts): k = link(n + "_tread", rb, f); bevel_obj(k, 0.0015, 30, 2)
        else: rb.free()


# ---------- hand-placed, unique-UV parts only
def dent_and_repair():
    ch = OB["chest"]; bm = bmesh.new(); bm.from_mesh(ch.data); bm.faces.ensure_lookup_table()
    bm.faces.ensure_lookup_table(); hit = BVHTree.FromBMesh(bm).ray_cast(Vector((0.06, 0.4, 0.175)), Vector((0, -1, 0)))   # pass 3: the face you SEE (pass 2 dented the hidden wall behind the plate)
    f = bm.faces[hit[2]]; n = f.normal.copy(); dc = Vector((0.06, hit[0].y, 0.175))
    print("DENT face", [round(x, 3) for x in f.calc_center_median()], round(f.calc_area(), 4), len(f.verts))
    pk = bmesh.ops.poke(bm, faces=[f])["faces"]
    reg = set(pk)
    for _ in range(4):                                             # split every triangle in 4, four times: ~7 mm triangles to push the dent into
        es = list({e for q in reg for e in q.edges}); r_ = bmesh.ops.subdivide_edges(bm, edges=es, cuts=1, use_grid_fill=True)
        reg = {q for v in bm.verts if abs((v.co - dc).dot(n)) < 0.002 for q in v.link_faces if abs(q.normal.dot(n)) > 0.99}
    print("DENT verts", sum(1 for v in bm.verts if abs((v.co - dc).dot(n)) < 0.002 and ((v.co - dc) - n * (v.co - dc).dot(n)).length < 0.036))
    for v in bm.verts:                                             # dent: 4.5 cm wide, 6 mm deep, lower right of the back plate
        if abs((v.co - dc).dot(n)) > 0.002: continue
        r = ((v.co - dc) - n * (v.co - dc).dot(n)).length
        if r < 0.036: v.co -= n * 0.007 * (1 - r / 0.036) ** 1.3   # dent: 8 cm wide, 9 mm deep, a crisp bowl
    # bent corner: front-left top corner of the chest pushed down 7 mm, fading over 4 cm
    top = max(v.co.z for v in bm.verts if v.co.z < 0.28 and abs(v.co.x) > 0.15)
    cn = Vector((0.168, -0.104, top))
    for v in bm.verts:
        d = (v.co - cn).length
        if d < 0.04 and v.co.z > top - 0.03: v.co.z -= 0.007 * (1 - d / 0.04) ** 1.5
    bm.to_mesh(ch.data); bm.free()
    # repair plate: 7 x 5 cm, 2.5 mm, skewed 8 deg, four bolts, rough weld round it (upper left of the back plate)
    yb = max(v.co.y for v in ch.data.vertices if abs(v.co.x + 0.045) < 0.03 and abs(v.co.z - 0.085) < 0.02)   # top of the recessed back panel there
    loc, nrm = Vector((-0.045, yb, 0.085)), Vector((0, 1, 0)); print("REPAIR at", [round(x, 3) for x in loc], [round(x, 2) for x in nrm]); M3 = frame(nrm, up=(1, 0, 0)) @ Matrix.Rotation(math.radians(8), 3, "Z"); bm = bmesh.new()
    box(bm, loc + nrm * 0.00125, M3, 0.07, 0.05, 0.0025)
    for sx in (-1, 1):
        for sy in (-1, 1):
            p = loc + M3 @ Vector((sx * 0.028, sy * 0.018, 0.0035))
            bmesh.ops.create_cone(bm, cap_ends=True, segments=6, radius1=0.004, radius2=0.004, depth=0.003, matrix=Matrix.Translation(p) @ M3.to_4x4())
    rp = link("chest_repair_plate", bm, ch); bevel_obj(rp, 0.0008, 30, 2)
    wb = bmesh.new(); corners = [loc + M3 @ Vector((sx * 0.035, sy * 0.025, 0.0)) for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1))]
    for i in range(4):
        a, b = corners[i], corners[(i + 1) % 4]; L = (b - a).length; t = 0.0
        while t < L:
            if RNG.random() > 0.08:
                bmesh.ops.create_uvsphere(wb, u_segments=6, v_segments=4, radius=0.0018 * RNG.uniform(0.7, 1.4), matrix=Matrix.Translation(a + (b - a) * (t / L)) @ M3.to_4x4() @ Matrix.Diagonal((1, 1, 0.6, 1)))
            t += 0.0012 * RNG.uniform(0.8, 1.6)
    link("chest_repair_weld", wb, ch)


# ---------- the stick: a rough branch, not a pole
def branch(o):
    import numpy as np
    P = np.array([v.co[:] for v in o.data.vertices]); m = P.mean(0); w, V = np.linalg.eigh(np.cov((P - m).T)); ax = Vector(V[:, -1])
    t = (P - m) @ np.array(ax); rad = np.linalg.norm((P - m) - np.outer(t, np.array(ax)), axis=1).mean() * 0.9; L = t.max() - t.min()
    c = Vector(m) + ax * (t.max() + t.min()) / 2; R3 = ax.to_track_quat("Z", "Y").to_matrix()
    bm = bmesh.new(); rings = 28; seg = 10; rows = []
    for i in range(rings + 1):
        z = -L / 2 + L * i / rings; row = []
        bend = Vector((0.006 * math.sin(i / rings * math.pi), 0.003 * math.sin(i / rings * 6.0), 0))
        rr = rad * (1.06 - 0.12 * i / rings) * (1 + 0.07 * math.sin(i * 1.7) + 0.05 * RNG.uniform(-1, 1))
        for j in range(seg):
            a = 2 * math.pi * j / seg; k = rr * (1 + 0.06 * math.sin(3 * a + i * 0.9) + 0.03 * RNG.uniform(-1, 1))
            row.append(bm.verts.new(c + R3 @ (Vector((k * math.cos(a), k * math.sin(a), z)) + bend)))
        rows.append(row)
    for i in range(rings):
        for j in range(seg): bm.faces.new((rows[i][j], rows[i][(j + 1) % seg], rows[i + 1][(j + 1) % seg], rows[i + 1][j]))
    bm.faces.new(rows[0][::-1]); bm.faces.new(rows[-1])
    for zf, a in ((0.22, 0.8), (-0.18, 3.6)):                       # two cut twig stubs (knots)
        p = c + R3 @ Vector((rad * 0.8 * math.cos(a), rad * 0.8 * math.sin(a), zf * L)); d = R3 @ Vector((math.cos(a), math.sin(a), 0.5)).normalized()
        bmesh.ops.create_cone(bm, cap_ends=True, segments=7, radius1=rad * 0.45, radius2=rad * 0.35, depth=rad * 0.9, matrix=Matrix.Translation(p + d * rad * 0.35) @ frame(d).to_4x4())
    bm.to_mesh(o.data); bm.free()
    for p in o.data.polygons: p.use_smooth = True


low_tris = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in PARTS)
for o in PARTS:
    if o.data.users > 1: o.data = o.data.copy()
for o in PARTS:
    if o.name == "stick": branch(o); continue
    weld(o)
for o in PARTS:
    if o.name == "stick": continue
    s = min(o.dimensions); bevel_obj(o, max(0.0006, min(0.003, s * 0.05)), 50, 3)   # 50 deg: boxes rounded, 8/12-sided drums + head collar stay faceted
def _chk(tag):
    d = max(OB["chest"].dimensions)
    if d > 1.5: raise RuntimeError(f"BROKEN chest after {tag}: {d:.1f} m")
_chk("bevel")
director_marks()                                                   # pass 3: before the plates, which then leave the marked faces alone
for o in PARTS:
    if o.name == "stick": continue
    plates(o)
_chk("plates")
dent_and_repair()
_chk("dent")                                                  # after the plates: the dent goes into the recessed back panel
hubs(); knuckles(); door_parts(); chimney(); pipe(); feet()
for d in DEC:                                                      # the 30 bolts / nuts, as in pass 1
    o = OB[d["part"]]; r = d["r"]; M = Matrix.Translation(Vector(d["c"])) @ frame(d["ax"]).to_4x4(); bm = bmesh.new()
    if d["kind"] == "nut":
        bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=r * 1.35, radius2=r * 1.35, depth=r * 0.12, matrix=M @ Matrix.Translation((0, 0, r * 0.06)))
        bmesh.ops.create_cone(bm, cap_ends=True, segments=6, radius1=r, radius2=r, depth=r * 0.7, matrix=M @ Matrix.Translation((0, 0, r * 0.47)))
        bmesh.ops.create_cone(bm, cap_ends=True, segments=10, radius1=r * 0.45, radius2=r * 0.38, depth=r * 0.35, matrix=M @ Matrix.Translation((0, 0, r * 0.99)))
    else:
        bmesh.ops.create_cone(bm, cap_ends=True, segments=12, radius1=r, radius2=r, depth=r * 0.5, matrix=M @ Matrix.Translation((0, 0, r * 0.25)))
        bmesh.ops.create_uvsphere(bm, u_segments=12, v_segments=6, radius=r * 0.8, matrix=M @ Matrix.Translation((0, 0, r * 0.5)) @ Matrix.Diagonal((1, 1, 0.5, 1)))
    b = link(f"{o.name}_bolt{REP['bolts']:02d}", bm, o); bevel_obj(b, r * 0.08, 30, 2); REP["bolts"] += 1
for o in [x for x in OB if x.type == "MESH"]:
    for p in o.data.polygons: p.use_smooth = True
    if not any(m.type == "WEIGHTED_NORMAL" for m in o.modifiers): wn = o.modifiers.new("wn", "WEIGHTED_NORMAL"); wn.keep_sharp = True
dg = bpy.context.evaluated_depsgraph_get()
REP.update(low_tris=low_tris, high_tris=sum(sum(len(p.vertices) - 2 for p in o.evaluated_get(dg).data.polygons) for o in OB if o.type == "MESH"), weld_m=round(REP["weld_m"], 2))
_big = [o.name for o in OB if o.type == "MESH" and max(o.dimensions) > 1.5]
if _big: raise RuntimeError(f"BROKEN geometry, part too big: {_big}")
print("HI16C_P3", json.dumps(REP)); json.dump(REP, open(OUT.replace(".blend", ".json"), "w"), indent=1)
bpy.ops.wm.save_as_mainfile(filepath=OUT, compress=True)
