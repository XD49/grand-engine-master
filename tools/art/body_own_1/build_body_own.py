# BODY-OWN-1: our own base body, built from nothing to v03's NUMBERS (v03_numbers.json / V03_MEASURE_TABLE.md).
# Nothing of v03's geometry is used: the script deletes every v03 mesh object before it builds, keeps only the Mixamo
# armature (the game's skeleton, whose joint positions are numbers) and reads station widths/depths from the json.
# Parts:   torso, arms, legs, feet = built here from rings (this script, new)
#          head  = route C (head_2k_c: our own loop layout snapped onto the CC0 MakeHuman hm08 head)
#          hands = D2 (hand_2k_d: our own box-built hand on the Mixamo joints)
# Look: flat shaded, one welded closed mesh, joint loops at shoulder, elbow, hip, knee.
# run: blender -b ArtSource/Characters/BaseMesh/v03_zones/Mannequin_v03_zoned.blend --python build_body_own.py -- <out.blend>
import bpy, bmesh, sys, os, json, math
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(os.path.join(HERE, "..", "..", ".."))
OUT = sys.argv[sys.argv.index("--") + 1]
sys.path.insert(0, os.path.join(ROOT, "tools", "art", "body_2k_1")); import head_2k_c, hand_2k_d
sc = bpy.context.scene
for o in [o for o in sc.objects if o.type != "ARMATURE"]: bpy.data.objects.remove(o, do_unlink=True)   # v03 geometry gone
arm = [o for o in sc.objects if o.type == "ARMATURE"][0]
N = json.load(open(os.path.join(HERE, "v03_numbers.json"))); ST = N["st"]
def st(name):  # station -> (width, front y, back y, centre x) in metres
    s = ST[name]; return s["xmax"] - s["xmin"], s["ymin"], s["ymax"], (s["xmax"] + s["xmin"]) / 2
def lerp(a, b, t): return a + (b - a) * t
def se(c, e=2.6):  # superellipse shaping of a unit cos/sin
    return math.copysign(abs(c) ** (2.0 / e), c)

bm = bmesh.new(); V = {}
def vert(key, co):
    if key not in V: V[key] = bm.verts.new(Vector(co))
    return V[key]
def quad(a, b, c, d):
    try: bm.faces.new((a, b, c, d))
    except ValueError: pass

# ---------------- TORSO: 16-point rings. Left-half columns (centre F0/B0 shared); angles from the front toward +x.
COLS = ["F0", "f1", "f2", "s1", "sm", "s2", "b2", "b1", "B0"]
ANG = [0, 30, 60, 80, 92, 104, 124, 152, 180]
def ring_pts(z, w, yf, yb, e=4.2, zf=None):
    yc = (yf + yb) / 2; out = {}
    for c, a in zip(COLS, ANG):
        t = math.radians(a); ca, sa = math.cos(t), math.sin(t)
        x = (w / 2) * se(sa, e); y = yc + ((yc - yf) if ca > 0 else (yb - yc)) * -se(ca, e)
        out[c] = [x, y, z]
    return out
T = {}
w, yf, yb, _ = st("hip");         T[1] = ring_pts(1.00, w, yf, yb)
w, yf, yb, _ = st("waist");       T[2] = ring_pts(1.10, w, yf, yb)
w, yf, yb, _ = st("lower_chest"); T[3] = ring_pts(1.22, w, yf, yb)
w, yf, yb, _ = st("chest");       T[4] = ring_pts(1.32, w, yf, yb, e=4.6)
for c, d in (("F0", -0.004), ("f1", -0.008)): T[4][c][1] += d          # pectoral plane forward ...
for c, d in (("F0", 0.006), ("f1", 0.006)): T[3][c][1] += d            # ... and a crease under it
# groin ring T0 (leg tops), hand placed to the crotch / thigh_top numbers: front of the pelvis is v03's deep belly line
w, yf, yb, _ = st("crotch")
T[0] = {"F0": [0, -0.128, 0.905], "f1": [0.058, -0.134, 0.918], "f2": [0.118, -0.130, 0.938], "s1": [0.164, -0.080, 0.952],
        "sm": [w / 2 - 0.003, -0.012, 0.958], "s2": [0.168, 0.045, 0.952], "b2": [0.128, yb - 0.004, 0.915],
        "b1": [0.062, yb, 0.898], "B0": [0, 0.072, 0.905]}
CROTCH = [0, -0.022, 0.890]
# shoulder block: arm hole = columns f2..b2 between T5 (armpit) and T7 (top of the shoulder); T6 holds only the hole's
# front/back edge. Arm root numbers: top z, bottom z, front y, depth.
ar = ST["arm_root"]; a_top, a_bot, a_f, a_b = ar["zmax"], ar["zmin"], ar["ymin"], ar["ymax"]
w4, yf4, yb4, _ = st("chest"); ws, yfs, ybs, _ = st("shoulder_top"); wn, yfn, ybn, _ = st("neck_base")
hx = w4 / 2 + 0.002                                             # torso side at the armpit
T[5] = {"F0": [0, yf4 + 0.010, 1.385], "f1": [0.095, yf4 + 0.018, 1.385], "f2": [hx - 0.004, a_f - 0.004, 1.387],
        "s1": [hx + 0.001, a_f * 0.5, a_bot + 0.002], "sm": [hx + 0.002, 0.0, a_bot], "s2": [hx + 0.001, a_b * 0.5, a_bot + 0.002],
        "b2": [hx - 0.004, a_b + 0.004, 1.387], "b1": [0.100, yb4 + 0.005, 1.385], "B0": [0, yb4 - 0.004, 1.385]}
T[6] = {"F0": [0, yfs - 0.012, 1.435], "f1": [0.100, yfs - 0.008, 1.440], "f2": [hx + 0.004, a_f - 0.006, 1.442],
        "b2": [hx + 0.004, a_b + 0.005, 1.442], "b1": [0.102, ybs + 0.002, 1.445], "B0": [0, ybs - 0.004, 1.445]}
T[7] = {"F0": [0, yfn - 0.008, 1.468], "f1": [0.092, yfn - 0.004, 1.482], "f2": [0.190, a_f + 0.002, a_top - 0.008],
        "s1": [0.195, a_f * 0.5, a_top - 0.001], "sm": [0.197, 0.0, a_top + 0.001], "s2": [0.195, a_b * 0.5, a_top - 0.001],
        "b2": [0.190, a_b - 0.003, a_top - 0.008], "b1": [0.096, ybn + 0.002, 1.495], "B0": [0, ybn - 0.002, 1.492]}
# trapezius ring T8 on v03's shoulder top line (x 10-13 cm: z 153.5-154.4)
SL = {round(c, 2): z for c, z, _, _ in ST["shoulder_line"]}
T[8] = {"F0": [0, -0.078, 1.505], "f1": [0.060, -0.068, SL[0.06] - 0.012], "f2": [0.100, -0.052, SL[0.1] - 0.006],
        "s1": [0.124, -0.022, SL[0.12] - 0.002], "sm": [0.128, 0.006, SL[0.12] - 0.001], "s2": [0.124, 0.032, SL[0.12] - 0.002],
        "b2": [0.100, 0.060, SL[0.1] - 0.006], "b1": [0.060, 0.062, SL[0.06] - 0.010], "B0": [0, 0.066, 1.525]}

def TV(l, c, side):
    p = T[l][c]
    if c in ("F0", "B0"): return vert(("T", l, c), p)
    return vert(("T", l, c, side), [p[0] if side == "L" else -p[0], p[1], p[2]])
HOLE = {(5, "f2"), (5, "s1"), (5, "sm"), (5, "s2"), (6, "f2"), (6, "b2"), (7, "f2"), (7, "s1"), (7, "sm"), (7, "s2")}
for side in ("L", "R"):
    for l in range(0, 8):
        for i in range(8):
            c0, c1 = COLS[i], COLS[i + 1]
            if l in (5, 6) and i in (2, 3, 4, 5): continue          # the arm hole
            lo = l; hi = l + 1
            if c0 not in T[lo] or c1 not in T[lo] or c0 not in T[hi] or c1 not in T[hi]: continue
            quad(TV(lo, c0, side), TV(lo, c1, side), TV(hi, c1, side), TV(hi, c0, side))
# T5-T6-T7 side strips where T6 has no s-columns: nothing else to fill (the hole takes them)

# ---------------- LEGS: 10-point rings, angles from the front toward the outside; last point = inner (crotch) side
LA = [-54 + 36 * k for k in range(10)]
LEGCOL = COLS + ["Cm"]
def leg_ring(z, w, yf, yb, cx, tilt=0.0, e=3.2):
    yc = (yf + yb) / 2; out = []
    for a in LA:
        t = math.radians(a); ca, sa = math.cos(t), math.sin(t)
        out.append([cx + (w / 2) * se(sa, e), yc + ((yc - yf) if ca > 0 else (yb - yc)) * -se(ca, e), z + tilt * sa])
    return out
def mix(a, b, t): return tuple(lerp(x, y, t) for x, y in zip(a, b))
tt, tm = st("thigh_top"), st("thigh_mid")
LEG = [leg_ring(0.815, *mix(tt, tm, 0.40), tilt=0.020)]
LEG.append(leg_ring(0.700, *st("thigh_mid")))
LEG.append(leg_ring(0.565, *st("above_knee")))
LEG.append(leg_ring(ST["knee"]["zmin"], *st("knee")))
LEG.append(leg_ring(0.430, *st("below_knee")))
LEG.append(leg_ring(0.360, *st("calf")))
LEG.append(leg_ring(0.115, *st("ankle"), e=2.6))
def mx(p, side): return [p[0] if side == "L" else -p[0], p[1], p[2]]
for side in ("L", "R"):
    top = [TV(0, c, side) for c in COLS] + [vert(("crotch",), CROTCH)]
    rings = [top] + [[vert(("Lg", k, i, side), mx(p, side)) for i, p in enumerate(r)] for k, r in enumerate(LEG)]
    for a, b in zip(rings, rings[1:]):
        for i in range(10): quad(a[i], a[(i + 1) % 10], b[(i + 1) % 10], b[i])
    # FOOT: ankle ring -> foot-top ring -> sole ring -> sole. Foot axis heel -> toe (v03 numbers + Mixamo toe joints)
    J = N["joints"]; heel_y, toe_y = ST["foot_heel_y"], ST["foot_toe_y"]
    hx_, tx_ = (ST["ankle"]["xmin"] + ST["ankle"]["xmax"]) / 2 + 0.002, J["LeftToe_End"][0]
    heel = Vector((hx_, heel_y, 0.0)); toe = Vector((tx_, toe_y, 0.0)); u = (toe - heel).normalized(); vo = Vector((-u.y, u.x, 0))
    if vo.x < 0: vo = -vo
    Lf = (toe - heel).length
    def outline(z, shrink, zfront=None):
        pts = []
        for a in LA:
            t = math.radians(a); ca, sa = math.cos(t), math.sin(t)
            along = (Lf / 2 - shrink) * se(ca, 2.8); half = (0.056 if ca > 0 else 0.037) - shrink * 0.6
            if sa < 0: half *= 0.80                                   # inner side a touch straighter
            c = heel + u * (Lf / 2 + along) + vo * (half * se(sa, 2.8) + 0.016 * (1 - shrink * 20))   # v03 foot sits outward of the ankle
            zz = z if (zfront is None or ca <= 0.2) else lerp(z, zfront, (ca - 0.2) / 0.8)
            pts.append([c.x, c.y, zz])
        return pts
    ftop = outline(0.058, 0.012, zfront=0.034); sole = outline(0.0, 0.0)
    fr = [[vert(("Ft", k, i, side), mx(p, side)) for i, p in enumerate(r)] for k, r in enumerate((ftop, sole))]
    for a, b in zip([rings[-1]] + fr, fr):
        for i in range(10): quad(a[i], a[(i + 1) % 10], b[(i + 1) % 10], b[i])
    bm.faces.new(fr[-1])

# ---------------- ARMS: 12-point rings along x; root = the hole ring in the torso
AP = [k * 30 for k in range(12)]
def arm_ring(x, top, bot, yf, yb, e=2.9):
    zc, yc, h, d = (top + bot) / 2, (yf + yb) / 2, top - bot, yb - yf
    return [[x, yc + (d / 2) * se(math.cos(math.radians(a)), e), zc + (h / 2) * se(math.sin(math.radians(a)), e)] for a in AP]
def ast(n):
    s = ST[n]; return s["zmax"], s["zmin"], s["ymin"], s["ymax"]
wr = ST["wrist"]; fo = ST["forearm"]
lowfa = tuple(lerp(a, b, 0.55) for a, b in zip(ast("forearm"), ast("wrist")))
ARMS = [arm_ring(0.238, a_top + 0.006, a_bot - 0.002, a_f - 0.006, a_b + 0.006),
        arm_ring(0.420, *ast("above_elbow")), arm_ring(N["joints"]["LeftForeArm"][0], *ast("elbow")),
        arm_ring(0.500, *ast("below_elbow")), arm_ring(0.575, *ast("forearm"))]
def zip_equal(A, B):
    """quads between two rings of equal count: pick the rotation/direction with the least total length."""
    n = len(A); best = None
    ca = sum((v.co for v in A), Vector()) / n; cb = sum((v.co for v in B), Vector()) / n
    for d in (1, -1):
        for o in range(n):
            s = sum(((A[i].co - ca) - (B[(o + d * i) % n].co - cb)).length for i in range(n))
            if best is None or s < best[0]: best = (s, d, o)
    _, d, o = best
    for i in range(n): quad(A[i], A[(i + 1) % n], B[(o + d * (i + 1)) % n], B[(o + d * i) % n])
for side in ("L", "R"):
    hole = [TV(5, c, side) for c in ("f2", "s1", "sm", "s2", "b2")] + [TV(6, "b2", side)] + \
           [TV(7, c, side) for c in ("b2", "s2", "sm", "s1", "f2")] + [TV(6, "f2", side)]
    rings = [[vert(("A", k, i, side), mx(p, side)) for i, p in enumerate(r)] for k, r in enumerate(ARMS)]
    zip_equal(hole, rings[0])
    for a, b in zip(rings, rings[1:]):
        for i in range(12): quad(a[i], a[(i + 1) % 12], b[(i + 1) % 12], b[i])
    V[("armend", side)] = rings[-1]

# ---------------- HEAD C and HANDS D2: copied in as geometry, then welded by bridging rings
def add_object(ob, drop_face=None):
    M = ob.matrix_world; me = ob.data; vs = [bm.verts.new(M @ v.co) for v in me.vertices]; fs = []
    for p in me.polygons:
        if drop_face and drop_face(p, M, me): continue
        try: fs.append(bm.faces.new([vs[i] for i in p.vertices]))
        except ValueError: pass
    for v in vs:
        if not v.link_faces: bm.verts.remove(v)
    return [v for v in vs if v.is_valid]
head = head_2k_c.build_head(sc.collection)
for v in head.data.vertices:                                    # thicker neck to v03's neck width (12.9 cm at z 1.56)
    if v.co.z < 1.60 and v.co.y > -0.062:
        k = 1.0 + 0.16 * max(0.0, min(1.0, (1.60 - v.co.z) / (1.60 - 1.5475))); v.co.x *= k; v.co.y = -0.005 + (v.co.y + 0.005) * (1 + (k - 1) * 0.6)
NECK_CUT = 1.5475
hv = add_object(head, lambda p, M, me: all((M @ me.vertices[i].co).z < NECK_CUT for i in p.vertices))
bpy.data.objects.remove(head, do_unlink=True)
def boundary_loops(verts):
    S = set(verts); edges = [e for e in bm.edges if e.is_boundary and e.verts[0] in S and e.verts[1] in S]
    loops = []; left = set(edges)
    while left:
        e = left.pop(); loop = [e.verts[0], e.verts[1]]
        while True:
            nxt = [x for x in loop[-1].link_edges if x in left]
            if not nxt: break
            x = nxt[0]; left.discard(x); w_ = x.other_vert(loop[-1])
            if w_ is loop[0]: break
            loop.append(w_)
        loops.append(loop)
    return loops
hl = boundary_loops(hv); neck = min(hl, key=lambda L: sum(v.co.z for v in L) / len(L))
for L in hl:
    if L is not neck: bm.faces.new(L)                              # close the ear bowls
# torso T8 (16) -> head neck ring (8): triangles by angle around the neck axis
t8 = [TV(8, "F0", "L")] + [TV(8, c, "L") for c in COLS[1:8]] + [TV(8, "B0", "L")] + [TV(8, c, "R") for c in reversed(COLS[1:8])]
def ang(v, c): return math.atan2(v.co.x - c.x, -(v.co.y - c.y))
def zip_any(A, B):
    ca = sum((v.co for v in A), Vector()) / len(A); cb = sum((v.co for v in B), Vector()) / len(B)
    A = sorted(A, key=lambda v: ang(v, ca)); B = sorted(B, key=lambda v: ang(v, cb))
    na, nb = len(A), len(B); i = j = 0
    aa = [ang(v, ca) for v in A] + [ang(A[0], ca) + 2 * math.pi]; bb = [ang(v, cb) for v in B] + [ang(B[0], cb) + 2 * math.pi]
    while i < na or j < nb:
        if j >= nb or (i < na and aa[i + 1] <= bb[j + 1]):
            bm.faces.new((A[i], A[(i + 1) % na], B[j % nb])); i += 1
        else:
            bm.faces.new((A[i % na], B[(j + 1) % nb], B[j])); j += 1
zip_any(t8, neck)
for side in ("Left", "Right"):
    hd, _ = hand_2k_d.build_hand(sc.collection, arm, side)
    big = max(hd.data.polygons, key=lambda p: len(p.vertices)).index
    hv = add_object(hd, lambda p, M, me: p.index == big)
    bpy.data.objects.remove(hd, do_unlink=True)
    wrist = boundary_loops(hv)[0]
    zip_equal(V[("armend", side[0])], wrist)

bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
open_e = sum(1 for e in bm.edges if e.is_boundary); nonman = sum(1 for e in bm.edges if len(e.link_faces) > 2)
tris = sum(len(f.verts) - 2 for f in bm.faces)
me = bpy.data.meshes.new("BodyOwn_v01"); bm.to_mesh(me); bm.free()
for p in me.polygons: p.use_smooth = False
ob = bpy.data.objects.new("BodyOwn_v01", me); sc.collection.objects.link(ob)
mat = bpy.data.materials.new("Grey"); ob.data.materials.append(mat)
print("BODYOWN verts", len(me.vertices), "faces", len(me.polygons), "tris", tris, "open edges", open_e, "non-manifold", nonman)
bpy.ops.wm.save_as_mainfile(filepath=OUT)
