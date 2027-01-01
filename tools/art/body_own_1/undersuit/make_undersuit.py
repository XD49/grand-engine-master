# BODY-OWN-1 / UNDER-1: the A1 heated under-suit, built the way PL_FlightSuit was (ArtSource/Props/CrashPilot/v01/make_pilot.py):
# closed shells lofted from rings of 8-16 sides, smooth shaded, strip UVs, AO bake, then the crash field's numpy paint (albedo + normal + metal/smooth).
#   blender -b --factory-startup -P make_undersuit.py -- <work folder>        then paint_undersuit.py, then fit_undersuit.py
# Every size comes from v03's NUMBER table (tools/art/body_own_1/v03_numbers.json); no v03 geometry is loaded.
# Pieces: suit (body, sleeves, legs, collar, shoulder pads, zip, hip plug), hood (knit, real eye opening) over head C's face,
# glove liners = hand D2 (ours) + knit cuffs, inner sock-boots with a rubber sole. Metres, +Z up, front -Y, figure's left = +X, T pose.
import os, sys, json
HP = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HP + "/../../../.."); sys.path[:0] = [ROOT + "/tools/art/body_2k_1"]
SRC = ROOT + "/ArtSource/Props/CrashField/v02_stage1/make_crashfield_s1.py"; SRC_L = open(SRC, encoding="utf8").read().split("\n"); ix = lambda k: next(i for i, q in enumerate(SRC_L) if q.startswith(k))
ADDP = '"door", "doorin", "rail", "lid", "under", "pad", "rib", "hood", "face", "sole", "felt", "plug", "zipper", "liner"]'
exec("\n".join(SRC_L[:ix("def crew_slumped")]).replace('"door", "doorin", "rail", "lid"]', ADDP))
import head_2k_c, hand_2k_d
from mathutils.bvhtree import BVHTree
N = json.load(open(ROOT + "/tools/art/body_own_1/v03_numbers.json")); ST, J = N["st"], {k: V(v) for k, v in N["joints"].items()}
with bpy.data.libraries.load(ROOT + "/ArtSource/Characters/BaseMesh/v03_zones/Mannequin_v03_zoned.blend") as (a, b): b.objects = [n for n in a.objects if n == "Armature" or n.startswith("mixamo") or n == "Mannequin_v03"]
for o in b.objects:
    if o and o.type == "ARMATURE": sc.collection.objects.link(o); ARM = o
for o in b.objects:
    if o and o.type != "ARMATURE": bpy.data.objects.remove(o)   # only the skeleton comes in
PAD = .006                                                           # the under-suit stands 6 mm off the body
def keep(s, *a, **k):
    z = min(v.co.z for q in s.shells for v in q.verts); o = s.mesh(*a, **k); o.data.transform(M.Translation((0, 0, z))); return o
def se(c, e): return math.copysign(abs(c) ** (2.0 / e), c)
def sring(z, a, yf, yb, n=12, e=2.5, cx=0., zf=None):
    """superellipse ring: half width a, front y yf, back y yb (world); zf(x, y) may bend the ring out of level"""
    yc = (yf + yb) / 2; out = []
    for j in range(n):
        t = 2 * pi * (j + .5) / n; x = cx + a * se(cos(t), e); s_ = se(sin(t), e); y = yc + (s_ * (yb - yc) if s_ > 0 else -s_ * (yf - yc))
        out.append((x, y, zf(x, y) if zf else z))
    return out
def sta(k, pad=PAD): s = ST[k]; return (s["xmax"] - s["xmin"]) / 2 + pad, s["ymin"] - pad, s["ymax"] + pad
def SLz(x):                                                          # v03's shoulder top line
    L = N["st"]["shoulder_line"]; x = min(max(abs(x), L[0][0]), L[-1][0])
    for (x0, z0, *_), (x1, z1, *_) in zip(L, L[1:]):
        if x0 <= x <= x1: return z0 + (z1 - z0) * (x - x0) / (x1 - x0)

# ---------------------------------------------------------------- suit
def suit():
    s = B()
    a, yf, yb = sta("crotch"); T = [sring(.885, .080, -.100, .040), sring(.945, .150, yf + .012, yb - .010)]
    for z, k in ((1.00, "hip"), (1.10, "waist"), (1.22, "lower_chest"), (1.32, "chest")): a, yf, yb = sta(k); T.append(sring(z, a, yf, yb, e=2.6))
    T.append(sring(1.385, .176, -.142, .121, e=2.6))
    T.append(sring(1.44, .166, -.118, .101, e=2.4))
    T.append(sring(0, .150, -.098, .086, e=2.2, zf=lambda x, y: min(SLz(x) - .004, 1.47 + .07 * (abs(x) / .15) ** 1.6 + .012 * (y > 0))))   # yoke on the shoulder line
    T.append(sring(1.500, .066, -.072, .058, e=2.2))
    s.rings(T, "under", seam=3)
    s.rings([sring(1.475, .092, -.094, .078, 16, 2.2), sring(1.515, .079, -.086, .068, 16, 2.1), sring(1.565, .071, -.088, .064, 16, 2.0), sring(1.592, .075, -.094, .068, 16, 2.0), sring(1.580, .060, -.080, .056, 16, 2.0)], "rib", seam=4, open1=True)   # knit collar, rolled top
    for q in (-1, 1):
        # sleeve: arm stations (x, y centre, z centre, half depth, half height)
        SA = [(.12, -.004, 1.440, .060, .056)]
        for k in ("arm_root", "upper_arm_mid", "above_elbow", "elbow", "below_elbow", "forearm"):
            s_ = ST[k]; SA.append((s_["xmin"], (s_["ymin"] + s_["ymax"]) / 2, (s_["zmin"] + s_["zmax"]) / 2, (s_["ymax"] - s_["ymin"]) / 2 + PAD, (s_["zmax"] - s_["zmin"]) / 2 + PAD))
        w = ST["wrist"]; SA.append((.725, (w["ymin"] + w["ymax"]) / 2 + .002, (w["zmin"] + w["zmax"]) / 2 + .001, (w["ymax"] - w["ymin"]) / 2 + PAD + .003, (w["zmax"] - w["zmin"]) / 2 + PAD + .002))
        s.tube([(q * x, y, z) for x, y, z, *_ in SA], [(a_, c_) for *_, a_, c_ in SA], "under", (0, 0, 1), n=8)
        # padded leather shoulder cap: a crescent section riding over the top of the arm root
        cap = []
        for x, lift, grow in ((.135, .010, .004), (.170, .016, .013), (.215, .018, .016), (.262, .014, .012), (.292, .008, .004)):
            y0, z0 = -.002, 1.441 + (1.436 - 1.441) * (x - .135) / .16; ra, rc = .063 + grow, .057 + grow
            out = [(q * x, y0 + cos(t) * ra, z0 + sin(t) * rc + lift * sin(t)) for t in (radians(a_) for a_ in (-15, 25, 65, 90, 115, 155, 195))]
            inn = [(q * x, y0 + cos(t) * (ra - .009), z0 + sin(t) * (rc - .009)) for t in (radians(a_) for a_ in (170, 90, 10))]
            cap.append(out + inn)
        s.rings(cap, "pad")
        # leg: stations (z, centre x, centre y, half depth y, half width x)
        SL_ = [(.975, .090, -.032, .104, .076)]
        for k in ("thigh_top", "thigh_mid", "above_knee", "knee", "below_knee", "calf", "shin_low", "ankle"):
            s_ = ST[k]; SL_.append((s_["zmin"], (s_["xmin"] + s_["xmax"]) / 2, (s_["ymin"] + s_["ymax"]) / 2, (s_["ymax"] - s_["ymin"]) / 2 + PAD, (s_["xmax"] - s_["xmin"]) / 2 + PAD))
        SL_[-1] = (.125, *SL_[-1][1:3], SL_[-1][3] + .004, SL_[-1][4] + .006)
        s.tube([(q * cx, cy, z) for z, cx, cy, *_ in SL_], [(a_, c_) for *_, a_, c_ in SL_], "under", (1, 0, 0), n=8)
    ZF = [(1.44, -.118), (1.385, -.142)] + [(z, sta(k)[1]) for z, k in ((1.32, "chest"), (1.22, "lower_chest"), (1.10, "waist"), (1.00, "hip"))]
    s.tube([(0, yf - .002, z) for z, yf in ZF], [(.006, .004)] * len(ZF), "zipper", (1, 0, 0), n=4)   # zip down the front, riding the torso's own front line
    s.box((-.168, -.010, .985), (.020, .046, .056), "plug")                                                          # heater plug on his right hip
    s.tube([(-.176, -.010, .960), (-.172, -.012, .900), (-.158, -.020, .800), (-.150, -.024, .700)], [.0055] * 4, "plug", (0, 1, 0), n=4)   # its lead, sewn down the thigh
    return keep(s, "PL_UnderSuit", False, 60)

# ---------------------------------------------------------------- inner sock-boots
def boots():
    s = B()
    for q in (-1, 1):
        ax, tx = ST["ankle"], J["LeftToe_End"].x; hx = (ax["xmin"] + ax["xmax"]) / 2
        cxf = lambda y: hx + (tx - hx) * (N["st"]["foot_heel_y"] - y) / (N["st"]["foot_heel_y"] - N["st"]["foot_toe_y"])
        def r(y, w, lo, hi): return [(q * (cxf(y) + x * w), y, z) for x, z in ((-1, lo), (1, lo), (1, lo + (hi - lo) * .35), (.82, lo + (hi - lo) * .8), (.35, hi), (-.35, hi), (-.82, lo + (hi - lo) * .8), (-1, lo + (hi - lo) * .35))]
        hy, ty = N["st"]["foot_heel_y"] + .008, N["st"]["foot_toe_y"] - .006
        s.rings([r(hy, .030, .012, .070), r(hy - .025, .040, .008, .105), r(.040, .046, .008, .118), r(-.040, .052, .008, .082), r(-.110, .049, .008, .060), r(ty + .012, .036, .010, .044), r(ty, .018, .016, .032)], "felt")
        sy = [hy - .004, hy - .025, .040, -.040, -.110, ty + .010]
        s.rings([[(q * (cxf(y) + x * w), y, z) for x, z in ((-1, 0), (1, 0), (1, .016), (-1, .016))] for y, w in zip(sy, (.026, .044, .050, .056, .053, .030))], "sole")   # rubber sole, proud of the felt
        s.tube([(q * hx, .050, .070), (q * hx, .048, .150), (q * (hx - .004), .042, .225), (q * (hx - .005), .040, .245)], [(.052, .042), (.046, .038), (.052, .045), (.046, .040)], "felt", (1, 0, 0), n=8, parts=["felt", "felt", "rib"])
    return s.mesh("PL_UnderBoots", False, 60)

# ---------------------------------------------------------------- object helpers for pieces that are not lofted by B
def adopt(ob, part_of, smooth):
    """give a mesh the B layout: PARTS materials, a 'cp' attribute (T-pose place) and a UVMap; triangulate, smooth with sharp angle"""
    me = ob.data; ob.modifiers.clear(); pp = [PI[part_of(p)] for p in me.polygons]; me.materials.clear(); [me.materials.append(m) for m in dummy]
    me.polygons.foreach_set("material_index", pp)
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces, quad_method="BEAUTY", ngon_method="BEAUTY"); bm.to_mesh(me); bm.free()
    at = me.attributes.new("cp", "FLOAT_VECTOR", "POINT"); at.data.foreach_set("vector", [c for v in me.vertices for c in v.co])
    me.uv_layers.new(name="UVMap"); bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.smart_project(angle_limit=radians(62), island_margin=.004, area_weight=0., correct_aspect=True, scale_to_bounds=False); bpy.ops.object.mode_set(mode="OBJECT")
    me.polygons.foreach_set("use_smooth", [True] * len(me.polygons)); me.set_sharp_from_angle(angle=radians(smooth)); return ob
def join(obs, name):
    bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in obs]; bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); o = obs[0]; o.name = o.data.name = name; return o

# ---------------------------------------------------------------- hood over head C's face
def hood():
    hc = head_2k_c.build_head(sc.collection); me = hc.data
    # head C onto the measured face line: front of the face at eye height and the top of the head from the table
    E = ST["head_eye"]; top = ST["head"]["top"]
    ez = [v.co for v in me.vertices if abs(v.co.z - E["zmin"]) < .008]; dy = E["ymin"] - min(c.y for c in ez); zt = max(v.co.z for v in me.vertices); k = (top - 1.55) / (zt - 1.55)
    for v in me.vertices: v.co.y += dy; v.co.z = 1.55 + (v.co.z - 1.55) * k if v.co.z > 1.55 else v.co.z
    print("HEADC moved forward", round(dy * 1000, 1), "mm, height x", round(k, 4))
    # knit hood rings (z, half width, front y, back y): from the head sections + 8 mm of knit; the eye opening is left open between H[3] and H[4]
    S = lambda k: ST[k]; K = .008
    H = [sring(1.548, .064, -.090, .062, 16, 2.2), sring(1.585, .066, S("head_jaw")["ymin"] + .040, .060, 16, 2.2), sring(1.612, S("head_jaw")["xmax"] + K, S("head_mouth")["ymin"] - K, S("head_mouth")["ymax"] + K + .012, 16, 2.3),
         sring(1.657, S("head_mouth")["xmax"] + K + .006, S("head_eye")["ymin"] - K + .004, S("head_eye")["ymax"] + K, 16, 2.4), sring(1.700, S("head_brow")["xmax"] + K, S("head_brow")["ymin"] - K - .004, S("head_brow")["ymax"] + K, 16, 2.4),
         sring(1.748, S("head_crown")["xmax"] + K, S("head_crown")["ymin"] - K, S("head_crown")["ymax"] + K + .004, 16, 2.3), sring(1.785, .058, -.128, .030, 16, 2.1), sring(top + K - .002, .026, -.094, -.010, 16, 2.0)]
    bm = bmesh.new(); R = [[bm.verts.new(p) for p in r] for r in H]; n = 16
    win = [j for j in range(n) if H[3][j][1] < -.08 and abs(H[3][j][0]) < .055]                     # the front points of the eye opening row
    hole = {(3, j) for j in range(n) if j in win and (j + 1) % n in win}
    for k in range(len(R) - 1):
        for j in range(n):
            if (k, j) in hole: continue
            bm.faces.new((R[k][j], R[k][(j + 1) % n], R[k + 1][(j + 1) % n], R[k + 1][j]))
    bm.faces.new(R[-1]); bm.faces.new(R[0][::-1]); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    # the knit edge round the opening: a lip turned in until it meets the face (rolled edge with thickness)
    hv = hc.data; bt = BVHTree.FromPolygons([v.co for v in hv.vertices], [p.vertices for p in hv.polygons])
    edge = [e for e in bm.edges if e.is_boundary]; lv = {v for e in edge for v in e.verts}; inn = {}
    for v in lv:
        q, nrm, *_ = bt.find_nearest(v.co); inn[v] = bm.verts.new(q + (v.co - q).normalized() * .0015)
    for e in edge:
        a_, b_ = e.verts; f = e.link_faces[0]; lp = [l for l in f.loops if l.vert == a_][0]
        if lp.link_loop_next.vert == b_: bm.faces.new((b_, a_, inn[a_], inn[b_]))
        else: bm.faces.new((a_, b_, inn[b_], inn[a_]))
    ho = bpy.data.meshes.new("hood"); bm.to_mesh(ho); bm.free(); ob = bpy.data.objects.new("hood", ho); sc.collection.objects.link(ob)
    [ho.materials.append(m) for m in dummy]; hv.materials.clear(); [hv.materials.append(m) for m in dummy]
    for p in ho.polygons: p.material_index = PI["rib"] if any(i >= len(H) * n for i in p.vertices) else PI["hood"]
    # head C: keep only the face seen through the opening (brow, sockets, nose bridge); the rest is under the knit
    zlo, zhi = H[3][0][2] - .006, H[4][0][2] + .010
    bm = bmesh.new(); bm.from_mesh(hv)
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if not any(zlo - .004 < v.co.z < zhi + .004 and abs(v.co.x) < .070 and v.co.y < -.070 for v in f.verts)], context="FACES")
    bm.to_mesh(hv); bm.free()
    for p in hv.polygons: p.material_index = PI["face"]
    o = join([ob, hc], "PL_UnderHead")
    return adopt(o, lambda p: PARTS[p.material_index], 70)

# ---------------------------------------------------------------- glove liners: hand D2 (our own build) + a knit cuff
def hands():
    obs = []
    for side in ("Left", "Right"):
        hd, _ = hand_2k_d.build_hand(sc.collection, ARM, side); hd.modifiers.clear()
        w = ST["wrist"]; q = 1 if side == "Left" else -1; c = V((q * .742, (w["ymin"] + w["ymax"]) / 2, (w["zmin"] + w["zmax"]) / 2)); d = (J[side + "Hand"] - J[side + "ForeArm"]).normalized()
        ry, rz = (w["ymax"] - w["ymin"]) / 2, (w["zmax"] - w["zmin"]) / 2
        s = B(); s.tube([c - d * .050, c - d * .030, c + d * .004, c + d * .014], [(ry + .014, rz + .012), (ry + .016, rz + .014), (ry + .013, rz + .011), (ry + .008, rz + .006)], "rib", (0, 0, 1), n=8)
        cf = keep(s, "cuff", False, 70); cm = cf.data; cm.attributes.remove(cm.attributes["cp"]); cm.uv_layers.remove(cm.uv_layers[0])
        hd.data.materials.clear(); [hd.data.materials.append(m) for m in dummy]; hd.data.polygons.foreach_set("material_index", [PI["liner"]] * len(hd.data.polygons))
        obs.append(join([hd, cf], "hand_" + side))
    o = join(obs, "PL_UnderHands")
    return adopt(o, lambda p: PARTS[p.material_index], 75)

FAM = {"PL_UnderSuit": ([suit()], 256), "PL_UnderHead": ([hood()], 128), "PL_UnderHands": ([hands()], 128), "PL_UnderBoots": ([boots()], 64)}; HD = {}
lift = {n: 0. for n in FAM}
for o in [o for o in sc.objects if o.type == "ARMATURE"]: bpy.data.objects.remove(o)
for n, (obs, r) in FAM.items():
    me = obs[0].data; me.calc_loop_triangles(); print("TRIS", n, len(me.loop_triangles))
exec("\n".join(SRC_L[ix("def pack"):]))
