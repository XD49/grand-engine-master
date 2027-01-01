# BODY-2K-1 head, route C: rebuild B's hand-made loop layout (head_2k_b) SNAPPED onto the surface of the CC0
# MakeHuman hm08 male head (mh_base.py). Our topology and tri count, a real head's form.
# Steps: fit MH (uniform scale: top + chin), put its ear where ours goes; warp our face rows in height so eye,
# nose tip, lip line and chin meet MH's; snap every vertex along its normal to the MH surface (ears cut out of it);
# keep the cap line (1.744) and neck ring (1.548) level; rebuild ears as bowl + rim at MH's ear.
import bpy, bmesh, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
import head_2k_b as HB, mh_base
SRC = mh_base.SRC
CAPZ, NECKZ = 1.744, 1.548

def ear_idx(side):
    fn = ("l" if side > 0 else "r") + "-ear-scale-decr.target"
    return {int(l.split()[0]) for l in open(SRC + fn) if l.strip() and not l.startswith("#")}

def landmarks(me, ears):
    V = [v.co.copy() for v in me.vertices]
    cen = lambda pts: sum(pts, Vector()) / len(pts)
    eye = mh_base.load.helpers["joint-l-eye"].copy()
    yf = min(c.y for c in V if c.z > 1.60)                       # front-most point of the face
    mid = [c for c in V if abs(c.x) < 0.004 and c.y < yf + 0.05 and c.z > 1.50]
    nose = min([c for c in mid if eye.z - 0.06 < c.z < eye.z - 0.005], key=lambda c: c.y)
    lip = max([c for c in mid if nose.z - 0.045 < c.z < nose.z - 0.012], key=lambda c: c.y)
    chinf = min([c for c in mid if lip.z - 0.06 < c.z < lip.z - 0.012], key=lambda c: c.y)
    chinb = min([c for c in V if abs(c.x) < 0.004 and c.y < chinf.y + 0.025 and 1.55 < c.z < chinf.z], key=lambda c: c.z)   # menton: bottom of the bony chin
    ear = cen([V[i] for i in ears]); ez = [V[i].z for i in ears]; ey = [V[i].y for i in ears]
    return dict(eye=eye, nose=nose, lip=lip, chinf=chinf, chinb=chinb, ear=ear, ear_h=max(ez) - min(ez), ear_d=max(ey) - min(ey))

def zwarp(z, pairs):
    pairs = sorted(pairs)
    if z <= pairs[0][0]: return z + pairs[0][1] - pairs[0][0]
    for (a, a2), (b, b2) in zip(pairs, pairs[1:]):
        if a <= z <= b: t = (z - a) / (b - a); return a2 + (b2 - a2) * t
    return z + pairs[-1][1] - pairs[-1][0]

def retopo_crown():
    """Replace B's crown fan (Cs ring -> TOP pole) with a quad cap: centre spine Ca-Cb-Cc + two side points D1, D2.
    Also turn the cheek quad (T, C3, L1, C2) so the cheekbone runs C2 -> C3 as a real edge."""
    P, F = HB.P, HB.F
    if "Ca" in P: return
    cs = [Vector(P["Cs%d" % j]) for j in range(9)]
    cen = Vector((0, sum(c.y for c in cs) / 9, 1.811))
    lerp = lambda a, t: a.lerp(cen, t)
    P["Ca"] = tuple(lerp(cs[0], .5)); P["Cc"] = tuple(lerp(cs[8], .5)); P["Cb"] = tuple(cen)
    P["D1"] = tuple(lerp((cs[2] + cs[3]) / 2, .5)); P["D2"] = tuple(lerp(cs[5], .5))
    for a in ("Ca", "Cb", "Cc"): P[a] = (0.0, P[a][1], P[a][2])
    F[:] = [f for f in F if "TOP" not in f and tuple(f) != ("T", "C3", "L1", "C2")]
    F += [("Cs0", "Cs1", "D1", "Ca"), ("Cs1", "Cs2", "Cs3", "D1"), ("Ca", "D1", "D2", "Cb"), ("D1", "Cs3", "Cs4", "D2"),
          ("D2", "Cs4", "Cs5", "Cs6"), ("Cb", "D2", "Cs6", "Cc"), ("Cc", "Cs6", "Cs7", "Cs8"),
          ("T", "C3", "C2"), ("C2", "C3", "L1")]

CHEEK_F = [("E2_7", "T", "C2", "E2_6"), ("E2_5", "E2_6", "C2", "M3_2"), ("T", "C3", "C2"), ("C2", "C3", "L1"), ("C2", "L1", "M3_3", "M3_2")]
NOSE_F = [("N1", "E2_5", "M3_1", "M3_0"), ("E2_5", "M3_2", "M3_1"), ("M2_0", "M2_1", "M3_1", "M3_0"), ("M2_1", "M2_2", "M3_2", "M3_1")]

def add_loops(bm, NAME):
    """Grid-subdivide the cheekbone and nose-wing faces (both sides). Returns {frozenset(end names, side): mid vert}."""
    bm.verts.ensure_lookup_table()
    nm_of = {bm.verts[i]: n for i, n in NAME.items() if i < len(bm.verts)}
    want = set()
    for sd in (1, -1):
        for f_ in CHEEK_F + NOSE_F: want.add(frozenset((n, sd if n not in ("N1", "M3_0", "M2_0") else 1) for n in f_))
    def key(f):
        ks = set()
        for v in f.verts:
            n, s_ = nm_of.get(v, ("?", 0)); ks.add((n, s_ if abs(v.co.x) > 1e-6 else 1))
        return frozenset(ks)
    faces = [f for f in bm.faces if key(f) in want]
    edges = list({e for f in faces for e in f.edges})
    ends = {e: tuple(nm_of.get(v, ("?", 0)) for v in e.verts) for e in edges}
    sharp = {e: (not e.smooth) for e in edges}
    res = bmesh.ops.subdivide_edges(bm, edges=edges, cuts=1, use_grid_fill=True)
    MIDS = {}
    for v in [g for g in res["geom_inner"] if isinstance(g, bmesh.types.BMVert)]:
        nb = [nm_of.get(e.other_vert(v)) for e in v.link_edges]
        nb = [n for n in nb if n]
        if len(nb) >= 2: MIDS[frozenset(x[0] for x in nb[:2])] = v
    for e, ab in ends.items():                                  # split sharp edges stay sharp
        if sharp[e]:
            for ee in bm.edges:
                if ee.is_valid and not ee.smooth: pass
    for f in bm.faces: f.smooth = True
    bm.verts.index_update(); bm.verts.ensure_lookup_table()
    return MIDS

def build_head(col, name="Head2kC", report=None):
    # 1. MakeHuman guide
    mh = mh_base.load(col, "MHguide")
    s = mh_base.fit(mh, 1.811, 1.578)
    rm = mh_base.load.remap
    ears = {1: {rm[i] for i in ear_idx(1) if i in rm}, -1: {rm[i] for i in ear_idx(-1) if i in rm}}
    MV = mh.data.vertices
    for sd in (1, -1):                                           # the target also nudges the cheek: keep only the ear itself
        xm = max(abs(MV[i].co.x) for i in ears[sd]); ears[sd] = {i for i in ears[sd] if abs(MV[i].co.x) > xm - 0.013}
    L = landmarks(mh.data, ears[1])
    k = (1.811 - 1.578) / (1.811 - L["chinb"].z); s *= k              # true menton (bony chin) onto ours
    for v in mh.data.vertices: v.co = (v.co - Vector((0, 0, 1.811))) * k + Vector((0, 0, 1.811))
    for g in mh_base.load.helpers: mh_base.load.helpers[g] = (mh_base.load.helpers[g] - Vector((0, 0, 1.811))) * k + Vector((0, 0, 1.811))
    neck = [v.co for v in mh.data.vertices if 1.55 < v.co.z < 1.565 and abs(v.co.x) < 0.06]
    dy = -0.0243 - sum(c.y for c in neck) / len(neck)             # MH neck centre onto the Mixamo Head bone
    for v in mh.data.vertices: v.co.y += dy
    for g in mh_base.load.helpers: mh_base.load.helpers[g].y += dy
    for v in mh.data.vertices: v.co.x *= 1.08                    # a broader, sturdier skull than MH's average
    for g in mh_base.load.helpers: mh_base.load.helpers[g].x *= 1.08
    L = landmarks(mh.data, ears[1])
    back = max(v.co.y for v in mh.data.vertices if abs(v.co.x) < 0.004 and 1.66 < v.co.z < 1.76)
    # BVH of MH without ears, head + neck only
    bm = bmesh.new(); bm.from_mesh(mh.data); bm.verts.ensure_lookup_table()
    cut = ears[1] | ears[-1]
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if any(v.index in cut for v in f.verts) or all(v.co.z < 1.50 for v in f.verts)], context="FACES")
    bvh0 = BVHTree.FromBMesh(bm); bm.normal_update(); bm.faces.ensure_lookup_table()
    inner = [f for f in bm.faces if bvh0.ray_cast(f.calc_center_median() + f.normal * 0.0008, f.normal, 0.03)[0] is not None
             and f.calc_center_median().z > 1.58 and f.calc_center_median().y < -0.03]          # mouth + eye cavity walls: their normal ray hits flesh within 3 cm
    bmesh.ops.delete(bm, geom=inner, context="FACES")
    bvh = BVHTree.FromBMesh(bm); bm.free()
    # 2. our loop head without ears. Fix pass: quad crown cap (no pole, no dent); sharp only brow, cheekbone, jaw
    retopo_crown()
    HB.SHARP[:] = [("B1", "B2"), ("B2", "B3"), ("B3", "B4"),                  # brow ridge
                   ("E2_6", "C2"), ("C2", "C3"),                               # cheekbone: under the eye, out to the side
                   ("S5", "Q5"), ("Q5", "J2"), ("J2", "H1"), ("H1", "H0")]     # jaw line, ear to chin
    HB_ear = HB.ear; HB.ear = lambda bm_, sd: None
    ob = HB.build_head(col, name); HB.ear = HB_ear
    me = ob.data
    NAME = {}
    for nm, (x, y, z) in HB.P.items():
        for sd in (1, -1):
            for v in me.vertices:
                if (v.co - Vector((x * sd, y, z))).length < 1e-6: NAME[v.index] = (nm, sd)
    B = dict(eye=1.690, nose=1.661, lip=1.625, chinb=1.578)
    pairs = [(NECKZ, NECKZ), (B["chinb"], L["chinb"].z), (B["lip"], L["lip"].z), (B["nose"], L["nose"].z), (B["eye"], L["eye"].z), (CAPZ, CAPZ), (1.811, 1.811)]
    ex = L["eye"].x - 0.034
    bmh = bmesh.new(); bmh.from_mesh(me); bmh.normal_update()
    MIDS = add_loops(bmh, NAME)                                  # cheekbone + nose-wing loops: extra points that snap onto MH's real forms
    wid = max(h.x for h in (bvh.ray_cast(Vector((0, y_, 1.762)), Vector((1, 0, 0)), 0.2)[0] for y_ in (-0.06, -0.04, -0.02, 0.0)) if h is not None) / 0.985   # widest skull above the ears
    ay = (back - L["nose"].y) / (0.084 - (-0.145)); by = L["nose"].y - ay * (-0.145); ax = wid / 0.079
    for v in bmh.verts:                                          # our layout takes MH's depth and width
        v.co.y = ay * v.co.y + by; v.co.x *= ax
    for v in bmh.verts:
        c = v.co; front = max(0.0, min(1.0, (-c.y - 0.02) / 0.05))          # only the face warps
        if NECKZ < c.z < CAPZ: c.z = c.z + (zwarp(c.z, pairs) - c.z) * front
        if abs(c.x) > 0.012 and c.y < -0.06 and 1.66 < c.z < 1.72: c.x += math.copysign(ex, c.x) * front
    bmh.normal_update()
    # 3. snap along the normal (both ways), level rows stay level
    import os; DBG = os.environ.get('HDBG')
    for v in bmh.verts:
        if v.co.z < 1.585 and v.co.y > -0.06: continue              # our neck stays ours: it must meet the v03 collar
        c, n = v.co.copy(), v.normal.copy()
        level = abs(c.z - CAPZ) < 1e-4 or abs(c.z - NECKZ) < 1e-4
        if level: n = Vector((n.x, n.y, 0)).normalized() if Vector((n.x, n.y)).length > 1e-4 else n
        best = None
        for d in (n, -n):
            hit = bvh.ray_cast(c - d * 0.0005, d, 0.04)
            if hit[0] is not None and (best is None or (hit[0] - c).length < (best - c).length): best = hit[0]
        if best is None: best = bvh.find_nearest(c)[0]
        if level: best.z = c.z
        if DBG and abs(c.x) < 1e-4 and c.y < -0.05: print('MID', tuple(round(x, 3) for x in c), '->', tuple(round(x, 3) for x in best))
        v.co = best
    # PS2 accents: what a 128 px texture cannot carry, the silhouette must (lips, nose wings)
    bmh.normal_update(); bmh.verts.ensure_lookup_table()
    CHEEKMID = {v for k_, v in MIDS.items() if k_ in (frozenset(("C2", "C3")), frozenset(("E2_6", "C2")))}
    for v in bmh.verts:
        nm, sd = NAME.get(v.index, ("", 1))
        if nm in ("M1_0", "M1_1", "M1_2"): v.co += v.normal * 0.0030 + Vector((0, -0.0025, -0.0008))   # upper lip overhangs
        elif nm.startswith("M1_"): v.co += v.normal * 0.0015                   # lower lip volume, tucked under
        elif nm.startswith("M0_"): v.co -= v.normal * 0.0015                   # lip line cut in
        elif nm in ("C2", "C3", "E2_6") or v in CHEEKMID: v.co += Vector((math.copysign(0.0045, v.co.x), -0.0015, 0))   # cheekbone stands out
        elif nm in ("E0_1", "E0_2", "E0_3"): v.co.z += 0.0014                        # open the lid shelf: room for a painted eye
        elif nm in ("E0_5", "E0_6", "E0_7"): v.co.z -= 0.0008
        elif nm == "T": v.co -= Vector((sd * 0.004, 0, 0))                      # temple hollow: the front view is not an egg
        elif nm == "L1": v.co -= Vector((sd * 0.002, 0, 0))                     # hollow under the cheekbone
        elif nm == "M3_1": v.co += Vector((sd * 0.004, -0.002, 0))             # nose wing flares
        elif nm == "M3_0": v.co += Vector((0, -0.003, 0))                      # nose tip
    for v in bmh.verts:                                          # neck: narrower than the jaw where it leaves the head, widening to the collar
        nm, sd = NAME.get(v.index, ("", 1))
        if nm.startswith("NK"): v.co.x *= 0.84
        elif nm in ("U2", "U3"): v.co.x *= 0.93
    # sharp: brow, cheekbone (through its new mid point), jaw
    for e in bmh.edges: e.smooth = True
    byname = {}
    for i, (nm, sd) in NAME.items():
        if i < len(bmh.verts): byname[(nm, sd if abs(bmh.verts[i].co.x) > 1e-6 else 1)] = bmh.verts[i]
    def mark(a, b):
        if a is None or b is None: return
        e = bmh.edges.get((a, b))
        if e: e.smooth = False; return
        for m in set(x.other_vert(a) for x in a.link_edges) & set(x.other_vert(b) for x in b.link_edges):
            for x in (bmh.edges.get((a, m)), bmh.edges.get((m, b))):
                if x: x.smooth = False
    for a, b in HB.SHARP:
        for sd in (1, -1):
            mark(byname.get((a, sd)) or byname.get((a, 1)), byname.get((b, sd)) or byname.get((b, 1)))
    bmh.to_mesh(me); bmh.free()
    # 4. ears: B's bowl + rim, moved and scaled onto MH's ear
    bme = bmesh.new(); bme.from_mesh(me)
    k = L["ear_h"] / 0.042 * 0.85
    for sd in (1, -1):
        before = set(bme.verts); HB.ear(bme, sd); new = [v for v in bme.verts if v not in before]
        top, bot = L["eye"].z + 0.020, L["nose"].z - 0.012                    # brow height .. nose base
        k = (top - bot) / 0.042; ez = (top + bot) / 2
        for v in new:
            c = v.co; c.y = L["ear"].y + (c.y - 0.008) * k; c.z = ez + (c.z - 1.671) * k
            root = abs(abs(c.x) - 0.071) < 1e-4
            sk = bvh.ray_cast(Vector((0, c.y, c.z)), Vector((sd, 0, 0)), 0.2)[0]
            sx = abs(sk.x) if sk is not None else 0.071
            c.x = sd * (sx - 0.004 if root else sx + (abs(c.x) - 0.071) * 0.8)
    bmesh.ops.recalc_face_normals(bme, faces=bme.faces)
    bme.to_mesh(me); bme.free()
    for p in me.polygons: p.use_smooth = True
    bpy.data.objects.remove(mh)
    if report is not None: report.update(ay=round(ay, 3), ax=round(ax, 3), back=round(back, 4)); report.update({k_: tuple(round(x, 4) for x in v_) if hasattr(v_, "x") else round(v_, 4) for k_, v_ in L.items()}, scale=round(s, 5))
    return ob
