# MASK-1 (2 Jan 2027, director: "I think i want to go mask route now"): three covered-head options on the current body.
# A = under-suit hood + goggles + mouth panel (suit fabric, takes the suit tint); B = makeshift wrap + scarf + welding-glass strip;
# C = 1950s pilot hard helmet + visor + oxygen mask + hose (over a thin leather under-hood).
# Built the ART-PILOT-1 way: garment meshes with their own volume, smooth shaded, modelled seams/edges, baked (AO + our paint) at 256.
# Skull = the current head at the approved x0.92 (by Head weight, pivot = Head bone head). Collar + neck untouched.
# The bottom of every cover goes INTO (A, C) or OVER (B) the collar and copies the collar's bone weights there, so a head turn opens no gap.
# Run: blender -b us7/UnderSuit_v07_uv.blend -P make_mask1.py -- <work dir>
import bpy, bmesh, sys, os, math
import numpy as np
from mathutils import Vector as V, Matrix
from mathutils.bvhtree import BVHTree
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT + "/tex", exist_ok=True)
TS = 256
sc = bpy.context.scene; ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE")
HO = bpy.data.objects["PL_UnderHead"]; SU = bpy.data.objects["PL_UnderSuit"]
# ---------------- head x0.92 (approved), by Head weight
PIV = ARM.matrix_world @ ARM.data.bones["mixamorig:Head"].head_local
g = HO.vertex_groups["mixamorig:Head"].index; mw = HO.matrix_world; mi = mw.inverted()
HW = np.array([max([e.weight for e in v.groups if e.group == g] or [0]) for v in HO.data.vertices])
for kb in HO.data.shape_keys.key_blocks:
    for i, d in enumerate(kb.data):
        if HW[i] > 0: p = mw @ d.co; d.co = mi @ p.lerp(PIV + .92 * (p - PIV), HW[i])
    kb.value = 0 if kb.name != "Basis" else kb.value
dg = bpy.context.evaluated_depsgraph_get(); dg.update()
def bvh(o):
    me = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); me.transform(o.matrix_world)
    t = BVHTree.FromPolygons([v.co.copy() for v in me.vertices], [p.vertices[:] for p in me.polygons]); return t, me
HB, HME = bvh(HO); SB, SME = bvh(SU)
SUP = np.array([v.co[:] for v in SME.vertices])
# suit weights per vertex (for the collar copy)
sgn = {vg.index: vg.name for vg in SU.vertex_groups}
SUW = [{sgn[e.group]: e.weight for e in v.groups if e.weight > .001} for v in SU.data.vertices]
from mathutils.kdtree import KDTree
KD = KDTree(len(SUP))
for i, p in enumerate(SUP): KD.insert(p, i)
KD.balance()
C = V((0, -.052, 1.700))                                  # head centre (after x0.92)
def dirn(th, el):
    return V((math.cos(el) * math.sin(th), -math.cos(el) * math.cos(th), math.sin(el)))
def hd(th): return V((math.sin(th), -math.cos(th), 0))
def neck_axis(z):
    s = np.array([v.co[:] for v in HME.vertices]); s = s[np.abs(s[:, 2] - z) < .006]
    return V((0, float((s[:, 1].min() + s[:, 1].max()) / 2), z))
def hit_in(B, org, d, far=.35):
    h = B.ray_cast(org + d * far, -d, far); return h
def sstep(x, a, b): x = min(max((x - a) / (b - a), 0), 1); return x * x * (3 - 2 * x)
RAD = math.radians
# ---------------- generic shell on a (row x column) grid around the head
def shell(rows, NU, thick, th0=None, th1=None, smooth=4, over_collar=False, collar_gap=.002, pole=True):
    """rows: list of ('el', deg) or ('z', value). thick(k, j, th, el_or_z) -> metres off the smoothed skin.
    Returns P (K x N x 3), param arrays."""
    closed = th0 is None; N = NU if closed else NU + 1
    TH = [2 * math.pi * j / NU for j in range(NU)] if closed else [th0 + (th1 - th0) * j / NU for j in range(N)]
    K = len(rows); R = np.zeros((K, N)); ORG = [[None] * N for _ in range(K)]; D = [[None] * N for _ in range(K)]
    for k, (kind, val) in enumerate(rows):
        for j, th in enumerate(TH):
            if kind == "el": o = C; d = dirn(th, RAD(val))
            else: o = neck_axis(val); d = hd(th)
            h = hit_in(HB, o, d); r = (h[0] - o).length if h[0] is not None else (R[k - 1, j] if k else .09)
            R[k, j] = r; ORG[k][j] = o; D[k][j] = d
    R0 = R.copy()
    for _ in range(smooth):
        Rn = R.copy()
        if closed: Rn = .5 * R + .25 * (np.roll(R, 1, 1) + np.roll(R, -1, 1))
        else: Rn[:, 1:-1] = .5 * R[:, 1:-1] + .25 * (R[:, :-2] + R[:, 2:])
        Rn[1:-1] = .6 * Rn[1:-1] + .2 * (Rn[:-2] + Rn[2:]); R = np.maximum(Rn, R0 - .002)
    P = np.zeros((K, N, 3))
    for k, (kind, val) in enumerate(rows):
        for j, th in enumerate(TH):
            t = thick(k, j, th, val); r = R[k, j] + t
            if kind == "z":
                o, d = ORG[k][j], D[k][j]
                if over_collar:                                  # scarf: just over the collar's outer wall
                    ho_ = hit_in(SB, o, d); ro = (ho_[0] - o).length if ho_[0] is not None else 0
                    r = max(r, ro + .004 + .4 * t)
            P[k, j] = np.array(ORG[k][j] + D[k][j] * r)
    return P, TH
def grid_mesh(P, closed=True, pole_top=None, cap_bottom=False):
    K, N = P.shape[:2]; verts = [tuple(p) for p in P.reshape(-1, 3)]; faces = []
    def vi(k, j): return k * N + (j % N if closed else j)
    jn = N if closed else N - 1
    for k in range(K - 1):
        for j in range(jn): faces.append((vi(k, j), vi(k + 1, j), vi(k + 1, j + 1), vi(k, j + 1)))
    if pole_top is not None:
        verts.append(tuple(pole_top)); pi_ = len(verts) - 1
        for j in range(jn): faces.append((pi_, vi(0, j), vi(0, j + 1)))
    return verts, faces
# ---------------- parts collect: (verts, faces, pid, prm per vert (u, v))
class Build:
    def __init__(s): s.V = []; s.F = []; s.PID = []; s.UVP = []
    def add(s, verts, faces, pid, uvp=None):
        b = len(s.V); s.V += [tuple(v) for v in verts]; s.F += [tuple(i + b for i in f) for f in faces]; s.PID += [pid] * len(verts)
        s.UVP += list(uvp) if uvp is not None else [(0, 0)] * len(verts)
    def obj(s, name):
        me = bpy.data.meshes.new(name); me.from_pydata(s.V, [], s.F); me.update()
        bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(me); bm.free()
        o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
        a = me.attributes.new("pid", "FLOAT", "POINT"); a.data.foreach_set("value", [float(p) for p in s.PID])
        c = me.attributes.new("prm", "FLOAT_COLOR", "POINT")
        for i, (u, v) in enumerate(s.UVP): c.data[i].color = (u, v, s.PID[i] / 10., 1)
        me.polygons.foreach_set("use_smooth", [True] * len(me.polygons))
        return o
def uvgrid(K, N, closed=True):
    return [((j / (N if closed else N - 1)), k / max(K - 1, 1)) for k in range(K) for j in range(N)]
def ring_pts(cen, n, up, a, b, n_seg):
    side = up.cross(n).normalized(); upv = n.cross(side).normalized()
    return [cen + side * (a * math.cos(2 * math.pi * i / n_seg)) + upv * (b * math.sin(2 * math.pi * i / n_seg)) for i in range(n_seg)]
def onto(B, p, n, back=.05):
    h = B.ray_cast(p + n * back, -n, back * 2); return h[0] if h[0] is not None else p
def loft(rings, closed_ring=True, cap=None):
    K = len(rings); N = len(rings[0]); verts = [tuple(p) for r in rings for p in r]; faces = []
    for k in range(K - 1):
        for j in range(N if closed_ring else N - 1): j2 = (j + 1) % N; faces.append((k * N + j, k * N + j2, (k + 1) * N + j2, (k + 1) * N + j))
    if cap is not None:
        verts.append(tuple(cap)); ci = len(verts) - 1
        for j in range(N): faces.append(((K - 1) * N + j, (K - 1) * N + (j + 1) % N, ci))
    return verts, faces
def tube(path, r, n=6):
    rings = []
    for i, p in enumerate(path):
        t = (path[min(i + 1, len(path) - 1)] - path[max(i - 1, 0)]).normalized(); a = t.cross(V((0, 0, 1))) if abs(t.z) < .9 else t.cross(V((1, 0, 0)))
        a.normalize(); b = t.cross(a)
        rings.append([p + (a * math.cos(2 * math.pi * q / n) + b * math.sin(2 * math.pi * q / n)) * r for q in range(n)])
    return loft(rings)
EYES = [V((.0304, -.1188, 1.6948)), V((-.0304, -.1188, 1.6948))]
def objBVH(o): return BVHTree.FromPolygons([v.co.copy() for v in o.data.vertices], [p.vertices[:] for p in o.data.polygons])
# ================= A: under-suit hood + goggles + mouth panel
def build_A(under=False, tk=.0055, quilt=True):
    rows = [("el", e) for e in (80, 64, 48, 32, 16, 0, -16, -30)] + [("z", z) for z in (1.640, 1.615, 1.590, 1.560)]
    NU = 20
    def th_(k, j, th, val):
        t = tk
        face = (abs(((th + math.pi) % (2 * math.pi)) - math.pi) < RAD(48)) and rows[k][0] == "el" and -40 < val < 24
        if quilt and j % 2 == 0 and not face and rows[k][0] == "el" and val < 76: t -= .0012       # modelled quilt seams (channels between)
        if rows[k][0] == "z": t = tk * .7
        return t
    P, TH = shell(rows, NU, th_)
    top = C + V((0, .004, 1)) * ((hit_in(HB, C, V((0, 0, 1)))[0] - C).length + tk)
    verts, faces = grid_mesh(P, True, pole_top=top)
    b = Build(); uvp = uvgrid(len(rows), NU) + [(0, 0)]; b.add(verts, faces, 1, uvp)
    return b, P, TH, rows
def add_goggles(b, hood_obj):
    HBo = objBVH(hood_obj)
    for E in EYES:
        d = (E - C).normalized(); d = (d + V((0, -.6, 0))).normalized()
        p0 = onto(HBo, C + d * .2, d, .2) if False else HBo.ray_cast(C + d * .25, -d, .25)[0]
        n = V((E.x * 2.2, -1, .05)).normalized()
        r0 = [onto(HBo, q, n, .04) for q in ring_pts(p0, n, V((0, 0, 1)), .0215, .0175, 10)]
        cen1 = p0 + n * .014; r1 = ring_pts(cen1, n, V((0, 0, 1)), .0195, .0160, 10)
        r2 = ring_pts(cen1 - n * .002, n, V((0, 0, 1)), .0150, .0122, 10)
        v, f = loft([r0, r1]); b.add(v, f, 2)                     # rubber cup
        v, f = loft([r1, r2]); b.add(v, f, 3)                     # metal rim
        v, f = loft([r2], cap=cen1 - n * .004); b.add(v, f, 4)    # lens
    # strap round the back, modelled (3 rows: on hood, raised, on hood)
    NS = 14; rowsS = []
    for dz, off in ((-.011, 0), (0, .0032), (.011, 0)):
        ring = []
        for q in range(NS + 1):
            th = RAD(62 + (360 - 124) * q / NS); d = dirn(th, math.asin(((EYES[0].z + dz) - C.z) / .11))
            h = HBo.ray_cast(C + d * .25, -d, .25); ring.append(h[0] + d * (off + .0008))
        rowsS.append(ring)
    v, f = loft(rowsS, closed_ring=False); b.add(v, f, 5)
def add_mouth(b, hood_obj):
    HBo = objBVH(hood_obj); d = dirn(0, RAD(-27)); p0 = HBo.ray_cast(C + d * .25, -d, .25)[0]; n = V((0, -1, -.25)).normalized()
    r0 = [onto(HBo, q, n, .05) for q in ring_pts(p0, n, V((0, .2, 1)).normalized(), .040, .034, 10)]
    r1 = [q + n * .008 for q in ring_pts(p0, n, V((0, .2, 1)).normalized(), .030, .025, 10)]
    v, f = loft([r0, r1], cap=p0 + n * .011); b.add(v, f, 6)
    cf = p0 + n * .011; r2 = ring_pts(cf, n, V((0, 0, 1)), .011, .011, 8); r3 = [q + n * .008 for q in r2]
    v, f = loft([r2, r3], cap=cf + n * .008); b.add(v, f, 7)       # filter disc
# ================= B: makeshift wrap + scarf + welding glass
def build_B():
    rows = [("el", e) for e in (80, 64, 48, 32, 16, 0, -16, -30)] + [("z", z) for z in (1.640, 1.612, 1.586, 1.566)]
    NU = 20; rng = np.random.default_rng(7); LUMP = rng.random((len(rows), NU)) * .005
    def th_(k, j, th, val):
        if rows[k][0] == "z": return [.010, .014, .008, .002][k - 8] + LUMP[k, j] * (k < 11)            # scarf: bulky, over the collar
        band = (val + 11 * math.sin(th + .6)) / 16.; fr = band - math.floor(band)
        return .008 + .0055 * fr ** 2 + LUMP[k, j]                                   # layered wrap bands (each band's lower edge stands proud)
    P, TH = shell(rows, NU, th_, over_collar=True)
    top = C + V((0, .0, 1)) * ((hit_in(HB, C, V((0, 0, 1)))[0] - C).length + .010)
    verts, faces = grid_mesh(P, True, pole_top=top); b = Build(); b.add(verts, faces, 1, uvgrid(len(rows), NU) + [(0, 0)])
    return b, P
def add_glass(b, wrap_obj):
    WB = objBVH(wrap_obj); NS = 6; ez = EYES[0].z; rings = {}
    for nm, dz in (("lo", -.0125), ("hi", .0125)):
        for side, off in (("out", .006), ("in", .0015)):
            ring = []
            for q in range(NS + 1):
                th = RAD(-50 + 100 * q / NS); d = dirn(th, math.asin((ez + dz - C.z) / .11)); h = WB.ray_cast(C + d * .25, -d, .25)
                ring.append(h[0] + d * off)
            rings[(nm, side)] = ring
    v, f = loft([rings[("lo", "out")], rings[("hi", "out")]], closed_ring=False); b.add(v, f, 4)           # glass face
    v, f = loft([rings[("hi", "in")], rings[("hi", "out")]], closed_ring=False); b.add(v, f, 3)             # frame top edge
    v, f = loft([rings[("lo", "out")], rings[("lo", "in")]], closed_ring=False); b.add(v, f, 3)             # frame bottom edge
    for q in (0, NS):                                                                                         # side caps
        vs = [rings[("lo", "in")][q], rings[("lo", "out")][q], rings[("hi", "out")][q], rings[("hi", "in")][q]]; b.add(vs, [(0, 1, 2, 3)], 3)
def add_tails(b, wrap_obj):
    WB = objBVH(wrap_obj)
    def hang(th0, z0, length, width, thick, nseg, bend):
        d = dirn(RAD(th0), math.asin((z0 - C.z) / .11)); top = WB.ray_cast(C + d * .25, -d, .25)[0] or (C + d * .1)
        sidev = V((0, 0, 1)).cross(d).normalized(); fr, bk = [], []
        for s in range(nseg + 1):
            t = s / nseg; c = top + V((0, 0, -length * t)) + d * (bend * t * t + .004)
            hs = SB.ray_cast(c + d * .3, -d, .3)
            if hs[0] is not None and (hs[0] - c).dot(d) > -.012: c = hs[0] + d * .012             # lies on the back, does not pierce the suit
            w = width * (1 - .25 * t)
            fr.append([c - sidev * w / 2 + d * thick / 2, c + sidev * w / 2 + d * thick / 2]); bk.append([c - sidev * w / 2 - d * thick / 2, c + sidev * w / 2 - d * thick / 2])
        verts = []; faces = []
        for s in range(nseg + 1): verts += [fr[s][0], fr[s][1], bk[s][1], bk[s][0]]
        for s in range(nseg):
            a, c_ = 4 * s, 4 * (s + 1)
            for q in range(4): faces.append((a + q, a + (q + 1) % 4, c_ + (q + 1) % 4, c_ + q))
        faces.append((4 * nseg, 4 * nseg + 1, 4 * nseg + 2, 4 * nseg + 3))
        return verts, faces
    v, f = hang(160, 1.612, .30, .075, .009, 4, .02); b.add(v, f, 8)        # scarf tail down the back (reads from behind)
    v, f = hang(178, 1.705, .075, .028, .007, 2, .012); b.add(v, f, 9)      # wrap knot ends at the back of the head
    v, f = hang(193, 1.700, .060, .024, .007, 2, .010); b.add(v, f, 9)
# ================= C: pilot hard helmet
def build_C():
    b, P0, TH0, rows0 = build_A(under=True, tk=.0030, quilt=False)       # thin leather under-hood (only its lower part shows)
    hood = b.obj("tmpC"); HBo = objBVH(hood)
    def rim_el(th):
        a = abs(((th + math.pi) % (2 * math.pi)) - math.pi); return 22 - 48 * sstep(a, RAD(32), RAD(85)) - 6 * sstep(a, RAD(120), RAD(170))
    NU = 22; TT = [.12, .30, .48, .66, .84, 1.0]; K = len(TT)
    R = np.zeros((K, NU)); DIRS = [[None] * NU for _ in range(K)]
    for k, t in enumerate(TT):
        for j in range(NU):
            th = 2 * math.pi * j / NU; el = RAD(90 - (90 - rim_el(th)) * t); d = dirn(th, el)
            h = HBo.ray_cast(C + d * .3, -d, .3); R[k, j] = (h[0] - C).length if h[0] else .1; DIRS[k][j] = d
    for _ in range(10):                                                                           # hard shell: a smooth dome, not the skull's bumps
        R = .5 * R + .25 * (np.roll(R, 1, 1) + np.roll(R, -1, 1)); R[1:-1] = .6 * R[1:-1] + .2 * (R[:-2] + R[2:])
    P = np.zeros((K, NU, 3))
    for k in range(K):
        for j in range(NU):
            th = 2 * math.pi * j / NU; a = abs(((th + math.pi) % (2 * math.pi)) - math.pi)
            ridge = .0065 * (1 - sstep(a, RAD(30), RAD(50))) * (1 if k in (1, 2) else (.45 if k == 3 else 0))     # visor housing ridge
            back = .004 * sstep(a, RAD(120), RAD(170)) * (k >= 4)                                                  # neck guard flares
            P[k, j] = np.array(C + DIRS[k][j] * (R[k, j] + .021 + ridge + back))
    inner = np.array([P[-1, j] + (np.array(C) - P[-1, j]) * .085 + np.array([0, 0, .006]) for j in range(NU)])   # rim turned in: shell thickness
    PP = np.concatenate([P, inner[None]], 0)
    topv = C + V((0, 0, 1)) * (R[0].mean() * 1.0 + .021)
    verts, faces = grid_mesh(PP, True, pole_top=topv)
    bC = Build(); bC.add(verts, faces, 1, uvgrid(K + 1, NU) + [(0, 0)])
    shell_o = bC.obj("tmpS"); SBo = objBVH(shell_o)
    # visor (smoked), hangs from under the ridge down over the face
    NUv = 10; rowsv = []
    RV = []
    for el in (19, 8, -3, -12):
        row = []
        for q in range(NUv + 1):
            th = RAD(-70 + 140 * q / NUv); d = dirn(th, RAD(el)); h = HBo.ray_cast(C + d * .3, -d, .3); row.append(((h[0] - C).length if h[0] else .1))
        RV.append(row)
    RV = np.array(RV)
    for _ in range(6): RV[:, 1:-1] = .5 * RV[:, 1:-1] + .25 * (RV[:, :-2] + RV[:, 2:]); RV[1:-1] = .6 * RV[1:-1] + .2 * (RV[:-2] + RV[2:])
    for i, el in enumerate((19, 8, -3, -12)):
        rowsv.append([C + dirn(RAD(-70 + 140 * q / NUv), RAD(el)) * (RV[i, q] + .022) for q in range(NUv + 1)])
    v, f = loft(rowsv, closed_ring=False); bC.add(v, f, 4)
    # oxygen mask on the under-hood + hose to the chest
    d = dirn(0, RAD(-27)); p0 = HBo.ray_cast(C + d * .3, -d, .3)[0]; n = V((0, -1, -.45)).normalized()
    r0 = [onto(HBo, q, n, .05) for q in ring_pts(p0, n, V((0, .3, 1)).normalized(), .036, .042, 10)]
    r1 = [q + n * .014 for q in ring_pts(p0, n, V((0, .3, 1)).normalized(), .027, .030, 10)]
    tip = p0 + n * .024; r2 = ring_pts(tip, n, V((0, 0, 1)), .011, .011, 10)
    v, f = loft([r0, r1, r2], cap=tip + n * .004); bC.add(v, f, 6)
    path = [tip + n * .004, tip + V((.010, -.004, -.030))]
    for z_, x_ in ((1.545, .045), (1.490, .070), (1.440, .085)):
        hs = SB.ray_cast(V((x_, -.4, z_)), V((0, 1, 0)), .6); path.append((hs[0] if hs[0] is not None else V((x_, -.15, z_))) + V((0, -.012, 0)))   # lies on the chest
    v, f = tube(path, .0085, 6); bC.add(v, f, 7)
    # ear domes on the shell
    for sx in (1, -1):
        d = V((sx, .05, -.08)).normalized(); p = SBo.ray_cast(C + d * .3, -d, .3)[0]
        rr = ring_pts(p - d * .004, d, V((0, 0, 1)), .030, .034, 10); r2_ = ring_pts(p + d * .008, d, V((0, 0, 1)), .022, .026, 10)
        v, f = loft([rr, r2_], cap=p + d * .011); bC.add(v, f, 5)
    # under-hood: keep only its lower rows (hidden above under the shell)
    K0 = len(rows0); N0 = 20; keep_from = 5                                                        # rows from el 0 down
    Pu = P0[keep_from:]; vu, fu = grid_mesh(Pu, True); bC.add(vu, fu, 2, uvgrid(K0 - keep_from, N0))
    for o in (hood, shell_o): bpy.data.objects.remove(o)
    return bC
# ---------------- weights: Head on top; near the collar, the collar's own weights (no gap on a turn)
hgn = {vg.index: vg.name for vg in HO.vertex_groups}
HWS = [{hgn[e.group]: e.weight for e in v.groups if e.weight > .001} for v in HO.data.vertices]
HKD = KDTree(len(HME.vertices))
for i, v in enumerate(HME.vertices): HKD.insert(v.co, i)
HKD.balance()
def skin(o, hose_pid=None, over_collar_w=False):
    me = o.data; pid = [a.value for a in me.attributes["pid"].data]
    groups = {}
    for i, v in enumerate(me.vertices):
        p = o.matrix_world @ v.co; z = p.z
        if hose_pid is not None and pid[i] == hose_pid and z < 1.60:
            t = sstep(z, 1.44, 1.60); w = {"mixamorig:Head": .0 * t, "mixamorig:Neck": .5 * t, "mixamorig:Spine2": 1 - .5 * t}
        else:
            _, si, _ = HKD.find(p); cw = HWS[si]; tot = sum(cw.values()) or 1
            if over_collar_w and z < 1.66:                                           # scarf over the collar: follows the collar
                _, si2, _ = KD.find(p); cw2 = SUW[si2]; t2 = sum(cw2.values()) or 1; h = sstep(z, 1.60, 1.66)
                w = {k: (1 - h) * x / t2 for k, x in cw2.items()}
                for k_, x_ in cw.items(): w[k_] = w.get(k_, 0) + h * x_ / tot
            else: w = {k: x / tot for k, x in cw.items()}
        for k, x in w.items():
            if x > .001: groups.setdefault(k, []).append((i, x))
    for k, lst in groups.items():
        vg = o.vertex_groups.get(k) or o.vertex_groups.new(name=k)
        for i, x in lst: vg.add([i], x, "REPLACE")
    o.parent = ARM; o.matrix_parent_inverse = ARM.matrix_world.inverted(); o.modifiers.new("arm", "ARMATURE").object = ARM
# ---------------- UV + bake maps + paint
def uv_and_maps(o):
    bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
    bpy.ops.uv.smart_project(angle_limit=RAD(55), island_margin=.03, scale_to_bounds=True); bpy.ops.object.mode_set(mode="OBJECT")
    m = bpy.data.materials.new(o.name + "_bk"); m.use_nodes = True; nt = m.node_tree; o.data.materials.clear(); o.data.materials.append(m)
    out = nt.nodes["Material Output"]; em = nt.nodes.new("ShaderNodeEmission"); nt.links.new(em.outputs[0], out.inputs[0])
    tx = nt.nodes.new("ShaderNodeTexImage"); nt.nodes.active = tx
    sc.render.engine = "CYCLES"; sc.cycles.samples = 1; sc.cycles.device = "CPU"; sc.render.bake.use_selected_to_active = False
    res = {}
    for key in ("prm", "pos", "nrm"):
        img = bpy.data.images.new(key, TS, TS, float_buffer=True); tx.image = img
        for l in list(nt.links):
            if l.to_node == em: nt.links.remove(l)
        if key == "prm": at = nt.nodes.new("ShaderNodeAttribute"); at.attribute_name = "prm"; nt.links.new(at.outputs["Color"], em.inputs[0])
        else:
            ge = nt.nodes.new("ShaderNodeNewGeometry"); sock = ge.outputs["Position" if key == "pos" else "Normal"]
            if key == "pos": nt.links.new(sock, em.inputs[0])
            else:
                vm = nt.nodes.new("ShaderNodeVectorMath"); vm.operation = "MULTIPLY_ADD"; vm.inputs[1].default_value = (.5, .5, .5); vm.inputs[2].default_value = (.5, .5, .5)
                nt.links.new(sock, vm.inputs[0]); nt.links.new(vm.outputs[0], em.inputs[0])
        bpy.ops.object.bake(type="EMIT", margin=4, margin_type="EXTEND")
        res[key] = np.array(img.pixels[:], np.float32).reshape(TS, TS, 4)[..., :3]
    cov = bpy.data.images.new("cov", TS, TS, float_buffer=True); tx.image = cov
    for l in list(nt.links):
        if l.to_node == em: nt.links.remove(l)
    em.inputs[0].default_value = (1, 1, 1, 1); bpy.ops.object.bake(type="EMIT", margin=0)
    res["cov"] = np.array(cov.pixels[:], np.float32).reshape(TS, TS, 4)[..., 0] > .5
    sc.cycles.samples = 64; sc.world.light_settings.distance = .05
    ao = bpy.data.images.new("ao", TS, TS, float_buffer=True); tx.image = ao
    bpy.ops.object.bake(type="AO", margin=4, margin_type="EXTEND"); res["ao"] = np.array(ao.pixels[:], np.float32).reshape(TS, TS, 4)[..., 0]
    res["nrm"] = res["nrm"] * 2 - 1
    return res
def noise(p, f, seed):
    r = np.random.default_rng(seed); out = np.zeros(p.shape[:-1])
    for i in range(5):
        a = r.normal(size=3); a /= np.linalg.norm(a); ph = r.random() * 6.3
        out += np.sin((p @ a) * f * (1 + .6 * i) + ph) / (1 + i)
    return out / 2.3
def blur(a, s):
    from numpy.fft import fft2, ifft2
    y, x = np.mgrid[:TS, :TS]; k = np.exp(-(np.minimum(x, TS - x) ** 2 + np.minimum(y, TS - y) ** 2) / (2 * s * s)); k /= k.sum()
    if a.ndim == 2: return np.real(ifft2(fft2(a) * fft2(k)))
    return np.stack([np.real(ifft2(fft2(a[..., c]) * fft2(k))) for c in range(a.shape[-1])], -1)
SUITBASE = None
def suit_base():
    A = bpy.data.images.load("D:/Game Dev/art-out/body-own-1/us6/tex/PL_UnderSuit_A.png"); T = bpy.data.images.load("D:/Game Dev/art-out/body-own-1/us6/tex/PL_UnderSuit_T.png")
    a = np.array(A.pixels[:]).reshape(A.size[1], A.size[0], 4)[..., :3]; t = np.array(T.pixels[:]).reshape(T.size[1], T.size[0], 4)[..., 0]
    return np.median(a[t > .5], 0)
def paint(opt, M):
    pid = np.round(M["prm"][..., 2] * 10).astype(int); u, v = M["prm"][..., 0], M["prm"][..., 1]; p = M["pos"]; n = M["nrm"]; ao = np.clip(M["ao"], 0, 1)
    n1 = noise(p, 90, 1); n2 = noise(p, 260, 2); n3 = noise(p, 40, 3)
    col = np.zeros((TS, TS, 3)); T = np.zeros((TS, TS)); rough = np.full((TS, TS), .8); metal = np.zeros((TS, TS))
    def put(m, c, r=.8, mt=0., t=0.):
        col[m] = c if np.ndim(c) == 1 else c[m]; rough[m] = r; metal[m] = mt; T[m] = t
    top = np.clip(n[..., 2], 0, 1)
    if opt == "A":
        fab = SUITBASE * (1 + .06 * n1 + .04 * n2)[..., None]
        seam = np.abs(((u * 20) % 2) - 1) ; seam = np.clip((.16 - np.abs(((u * 40 + 1) % 2) - 1)) / .16, 0, 1)   # dark line on each modelled quilt seam
        fab = fab * (1 - .22 * seam[..., None])
        stitch = (seam > .5) & (np.sin(v * 260) > .6); fab[stitch] *= 1.25
        put(pid == 1, fab, .85, 0, 1.)
        put(pid == 2, np.array([.045, .043, .040]) * (1 + .15 * n1)[..., None], .6)
        put(pid == 3, np.array([.30, .29, .27]) * (1 + .2 * n2)[..., None], .45, .8)
        put(pid == 4, np.array([.020, .030, .028]) + .02 * n2[..., None], .12, 0)
        put(pid == 5, np.array([.09, .085, .08]) * (1 + .2 * n1)[..., None], .7)
        put(pid == 6, np.array([.075, .072, .068]) * (1 + .15 * n1)[..., None], .6)
        put(pid == 7, np.array([.22, .21, .20]) * (1 + .25 * n2)[..., None], .5, .7)
    elif opt == "B":
        cloths = [np.array([.30, .27, .22]), np.array([.24, .25, .20]), np.array([.34, .31, .27])]
        band = np.floor((np.degrees(np.arcsin(np.clip((p[..., 2] - C.z) / .11, -1, 1))) + 11 * np.sin(np.arctan2(p[..., 0], -(p[..., 1] - C.y)) + .6)) / 16.).astype(int) % 3
        cw = np.stack([cloths[b] for b in range(3)])[band]
        weave = 1 + .05 * np.sin(p[..., 0] * 900) * np.sin(p[..., 2] * 900) + .08 * n2
        wrap = cw * weave[..., None] * (1 + .12 * n1)[..., None]
        scarf = np.array([.30, .09, .07]) * (1 + .12 * n1 + .05 * np.sin(p[..., 2] * 700))[..., None]      # faded red scarf
        isscarf = (pid == 1) & (p[..., 2] < 1.655)
        put((pid == 1) & ~isscarf, wrap, .9); put(isscarf, scarf, .9)
        put(pid == 3, np.array([.16, .15, .14]) * (1 + .3 * n2)[..., None], .5, .7)
        put(pid == 4, np.array([.018, .045, .030]) + .015 * n2[..., None], .1)
        put(pid == 8, scarf, .9); put(pid == 9, cloths[0] * (1 + .12 * n1)[..., None], .9)
    else:
        white = np.array([.60, .60, .56]) * (1 + .05 * n1)[..., None]
        chip = (n2 + .6 * n1) > 1.05; white[chip] = np.array([.16, .16, .15])                # worn paint chips
        put(pid == 1, white, .45, 0)
        put(pid == 2, np.array([.16, .10, .06]) * (1 + .2 * n1)[..., None], .65)          # leather under-hood
        put(pid == 4, np.array([.055, .045, .025]) + .02 * n2[..., None], .06, .5)        # smoked gold visor
        put(pid == 5, np.array([.50, .50, .47]) * (1 + .05 * n1)[..., None], .45)
        put(pid == 6, np.array([.16, .18, .14]) * (1 + .12 * n1)[..., None], .6)           # olive rubber mask
        hose = np.array([.07, .07, .068]) * (1 + .25 * (np.sin(v * 160) > 0))[..., None]; put(pid == 7, hose, .55)
    # nothing clean: grime in the low places, frost on the upper surfaces, rubbed edges
    grime = np.clip(1 - ao, 0, 1) * .55 + .12 * np.clip(n3, 0, 1)
    col = col * (1 - .45 * grime)[..., None] * (.55 + .45 * ao)[..., None]
    n4 = noise(p, 700, 4); frost = np.clip((top - .45) * 2.0, 0, 1) * np.clip(.25 + .9 * n4 + .3 * n2, 0, 1) * .8 * (pid != 4)
    fcol = np.array([.78, .82, .88]); col = col * (1 - .55 * frost)[..., None] + fcol * (.55 * frost)[..., None]
    rough = rough * (1 - frost) + .7 * frost
    cov = M["cov"]; idx = None
    from numpy import where
    col = np.clip(col, 0, 1)
    def save(a, name, ch3=True):
        im = bpy.data.images.new(name, TS, TS); px = np.ones((TS, TS, 4), np.float32)
        if ch3: px[..., :3] = a
        else: px[..., :3] = a[..., None]
        im.pixels[:] = px.ravel(); im.filepath_raw = f"{OUT}/tex/{name}.png"; im.file_format = "PNG"; im.save(); return im
    A_ = save(col, f"PL_Mask{opt}_A"); T_ = save(T, f"PL_Mask{opt}_T", False); R_ = save(rough, f"PL_Mask{opt}_R", False); M_ = save(metal, f"PL_Mask{opt}_M", False)
    return A_, T_, R_, M_
def material(o, opt, imgs):
    A_, T_, R_, M_ = imgs
    m = bpy.data.materials.new(f"PL_Mask{opt}"); m.use_nodes = True; nt = m.node_tree; bs = nt.nodes["Principled BSDF"]
    def tex(im, nc=False):
        t = nt.nodes.new("ShaderNodeTexImage"); t.image = im
        if nc: im.colorspace_settings.name = "Non-Color"
        return t
    ta, tt, tr, tm = tex(A_), tex(T_, True), tex(R_, True), tex(M_, True)
    mul = nt.nodes.new("ShaderNodeMix"); mul.data_type = "RGBA"; mul.blend_type = "MULTIPLY"; mul.inputs["Factor"].default_value = 1.
    mul.inputs["B"].default_value = (.86 * 2, .30 * 2, .05 * 2, 1)                  # suit tint rule: base = lerp(A, A*TINT*2, T.r)
    mix = nt.nodes.new("ShaderNodeMix"); mix.data_type = "RGBA"
    nt.links.new(ta.outputs[0], mul.inputs["A"]); nt.links.new(ta.outputs[0], mix.inputs["A"]); nt.links.new(mul.outputs["Result"], mix.inputs["B"]); nt.links.new(tt.outputs[0], mix.inputs["Factor"])
    nt.links.new(mix.outputs["Result"], bs.inputs["Base Color"]); nt.links.new(tr.outputs[0], bs.inputs["Roughness"]); nt.links.new(tm.outputs[0], bs.inputs["Metallic"])
    o.data.materials.clear(); o.data.materials.append(m)
# ---------------- build all three
SUITBASE = suit_base(); print("suit cloth base", SUITBASE.round(3))
OBJS = {}
bA, _, _, _ = build_A(); hood = bA.obj("tmpA"); add_goggles(bA, hood); add_mouth(bA, hood); bpy.data.objects.remove(hood); OBJS["A"] = bA.obj("PL_MaskA_Hood")
bB, _ = build_B(); wr = bB.obj("tmpB"); add_glass(bB, wr); add_tails(bB, wr); bpy.data.objects.remove(wr); OBJS["B"] = bB.obj("PL_MaskB_Wrap")
OBJS["C"] = build_C().obj("PL_MaskC_Helmet")
for k, o in OBJS.items():
    print("OPTION", k, o.name, "tris", sum(len(p.vertices) - 2 for p in o.data.polygons), "verts", len(o.data.vertices))
# maps need the rest pose and only this option visible (AO from body + this cover)
for k, o in OBJS.items():
    for o2 in OBJS.values(): o2.hide_render = o2 is not o; o2.hide_viewport = o2 is not o
    HO.hide_render = True
    M = uv_and_maps(o); imgs = paint(k, M); material(o, k, imgs)
    HO.hide_render = False
for k, o in OBJS.items():
    skin(o, hose_pid=7 if k == "C" else None, over_collar_w=(k == "B")); o.hide_render = False; o.hide_viewport = False
    col = bpy.data.collections.new(f"MASK_{k}"); sc.collection.children.link(col); sc.collection.objects.unlink(o); col.objects.link(o)
bpy.ops.wm.save_as_mainfile(filepath=OUT + "/Mask1_options.blend", copy=True)
print("MASK1 BUILT", OUT + "/Mask1_options.blend")
