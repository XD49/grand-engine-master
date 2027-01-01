# UNDER-6 (2027-01-01): trapezius raised to v03's shoulder line by the neck (it sat 3-4 cm low: the neck read long), turtle-neck collar up to under the jaw, 1.563 front to 1.603 nape.
# BODY-OWN-1 / UNDER-5: UNDER-4 with the Lead's small suit fixes: no folded triangles at the navel / lower back / nape (a relax pass after the
#   reduction), the neck tube kept 4 mm inside the collar (the throat poked through the collar front = the white tick), shoulder caps
#   as a teardrop that narrows and tucks in towards the neck (no boxy inner end, no flap).
# UNDER-4 was: UNDER-3 with a new head (the CC0 hm08 head reduced whole, ears welded, one face UV island).
# UNDER-3 was: UNDER-2 plus: modelled leather shoulder caps, lower clean collar over a longer neck, MakeHuman-shaped ears,
#   finer feet voxels (toe grooves painted from the guide). Hair is not on the base any more (see make_hair.py for the pieces).
#   blender -b --factory-startup -P make_undersuit3.py -- <work folder>       then paint_undersuit3.py, then fit_undersuit3.py
# Suit: UNDER-1's lofted shells (torso, sleeves, shoulder caps, legs; sizes from v03's NUMBER table) fused by a voxel remesh into one
#   closed skin, so the hip, crotch and sleeve heads are one surface, then reduced (symmetric collapse) to the budget. Collar, ankle
#   cuffs, zip and hip plug stay separate sewn-on pieces.
# Head: head C (our loop layout on the CC0 MakeHuman hm08 head) whole, with ears; the CC0 MakeHuman skin photo is carried onto it by
#   the painter through a guide (the fitted hm08 head with its own UVs, saved as guide_<family>.npz). Optional hair cap = PL_HairCap.
# Feet: the CC0 hm08 feet placed on our joints (body_mh.fit_body), cut at the ankle cuff, reduced; skin photo through the same guide.
# Hands: the CC0 hm08 hand on our wrist with its CC0 weights mapped to the Mixamo bones (hand_mh.mh_full), reduced, made 2.5 mm
#   fatter (the glove), mirrored for the right; knit cuffs. No v03 geometry is loaded; the skeleton is read for joints only.
import os, sys, json
HP = os.path.dirname(os.path.abspath(__file__)); ROOT = os.path.abspath(HP + "/../../../.."); sys.path[:0] = [ROOT + "/tools/art/body_2k_1"]
SRC = ROOT + "/ArtSource/Props/CrashField/v02_stage1/make_crashfield_s1.py"; SRC_L = open(SRC, encoding="utf8").read().split("\n"); ix = lambda k: next(i for i, q in enumerate(SRC_L) if q.startswith(k))
ADDP = '"door", "doorin", "rail", "lid", "under", "pad", "rib", "plug", "zipper", "hair", "ear"]'
exec("\n".join(SRC_L[:ix("def crew_slumped")]).replace('"door", "doorin", "rail", "lid"]', ADDP))
import numpy as np
import head_2k_c, mh_base, body_mh, hand_mh
from mathutils.bvhtree import BVHTree
WORK = sys.argv[sys.argv.index("--") + 1]; os.makedirs(WORK, exist_ok=True)
N = json.load(open(ROOT + "/tools/art/body_own_1/v03_numbers.json")); ST, J = N["st"], {k: V(v) for k, v in N["joints"].items()}
with bpy.data.libraries.load(ROOT + "/ArtSource/Characters/BaseMesh/v03_zones/Mannequin_v03_zoned.blend") as (a, b): b.objects = [n for n in a.objects]
for o in b.objects:
    if o and o.type == "ARMATURE": sc.collection.objects.link(o); ARM = o
for o in b.objects:
    if o and o.type != "ARMATURE": bpy.data.objects.remove(o)   # only the skeleton comes in
PAD = .006
def keep(s, *a, **k):
    z = min(v.co.z for q in s.shells for v in q.verts); o = s.mesh(*a, **k); o.data.transform(M.Translation((0, 0, z))); return o
def se(c, e): return math.copysign(abs(c) ** (2.0 / e), c)
def sring(z, a, yf, yb, n=12, e=2.5, cx=0., zf=None):
    yc = (yf + yb) / 2; out = []
    for j in range(n):
        t = 2 * pi * (j + .5) / n; x = cx + a * se(cos(t), e); s_ = se(sin(t), e); y = yc + (s_ * (yb - yc) if s_ > 0 else -s_ * (yf - yc))
        out.append((x, y, zf(x, y) if zf else z))
    return out
def sta(k, pad=PAD): s = ST[k]; return (s["xmax"] - s["xmin"]) / 2 + pad, s["ymin"] - pad, s["ymax"] + pad
def SLz(x):
    L = N["st"]["shoulder_line"]; x = min(max(abs(x), L[0][0]), L[-1][0])
    for (x0, z0, *_), (x1, z1, *_) in zip(L, L[1:]):
        if x0 <= x <= x1: return z0 + (z1 - z0) * (x - x0) / (x1 - x0)
def bare(o):
    me = o.data
    if "cp" in me.attributes: me.attributes.remove(me.attributes["cp"])
    while me.uv_layers: me.uv_layers.remove(me.uv_layers[0])
    return o
def join(obs, name):
    bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in obs]; bpy.context.view_layer.objects.active = obs[0]; bpy.ops.object.join(); o = obs[0]; o.name = o.data.name = name; return o
def setpart(o, part):
    me = o.data; me.materials.clear(); [me.materials.append(m) for m in dummy]; me.polygons.foreach_set("material_index", [PI[part]] * len(me.polygons)); return o
def adopt(ob, smooth):
    me = ob.data; ob.modifiers.clear()
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces, quad_method="BEAUTY", ngon_method="BEAUTY"); bm.to_mesh(me); bm.free()
    at = me.attributes.new("cp", "FLOAT_VECTOR", "POINT"); at.data.foreach_set("vector", [c for v in me.vertices for c in v.co])
    me.uv_layers.new(name="UVMap"); bpy.ops.object.select_all(action="DESELECT"); ob.select_set(True); bpy.context.view_layer.objects.active = ob
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.smart_project(angle_limit=radians(62), island_margin=.004, area_weight=0., correct_aspect=True, scale_to_bounds=False); bpy.ops.object.mode_set(mode="OBJECT")
    me.polygons.foreach_set("use_smooth", [True] * len(me.polygons)); me.set_sharp_from_angle(angle=radians(smooth)); return ob
def apply_mod(o, m):
    with bpy.context.temp_override(object=o, active_object=o): bpy.ops.object.modifier_apply(modifier=m.name)

# ---------------------------------------------------------------- MakeHuman UVs for a guide (hm08 base.obj, group "body", same face order as mh_base.load)
def mh_uv_faces():
    vt, fu, grp = [], [], None
    for ln in open(mh_base.SRC + "base.obj", encoding="utf8"):
        if ln.startswith("vt "): vt.append([float(c) for c in ln.split()[1:3]])
        elif ln.startswith("g "): grp = ln.split()[1]
        elif ln.startswith("f ") and grp == "body": fu.append([int(p.split("/")[1]) - 1 for p in ln.split()[1:]])
    return vt, fu
VT, FU = mh_uv_faces()
def save_guide(ob, fam, keep_tri, only=None):
    me = ob.data; P, U = [], []
    for i, p in enumerate(me.polygons):
        if only is not None and (i in only) != only_in: continue
        vs = list(p.vertices); us = FU[i]
        for k in range(1, len(vs) - 1):
            t = [vs[0], vs[k], vs[k + 1]]; tu = [us[0], us[k], us[k + 1]]; pts = [me.vertices[j].co for j in t]
            if keep_tri(sum(pts, V()) / 3): P.append([tuple(c) for c in pts]); U.append([VT[j] for j in tu])
    np.savez(f"{WORK}/guide_{fam}.npz", pos=np.array(P, np.float32), uv=np.array(U, np.float32)); print("GUIDE", fam, len(P))

# ---------------------------------------------------------------- suit: one garment
def suit():
    s = B()
    a, yf, yb = sta("crotch"); T = [sring(.885, .080, -.100, .040), sring(.945, .150, yf + .012, yb - .010)]
    for z, k in ((1.00, "hip"), (1.10, "waist"), (1.22, "lower_chest"), (1.32, "chest")): a, yf, yb = sta(k); T.append(sring(z, a, yf, yb, e=2.6))
    T.append(sring(1.385, .176, -.142, .121, e=2.6)); T.append(sring(1.44, .166, -.118, .101, e=2.4))
    T.append(sring(0, .150, -.098, .086, e=2.2, zf=lambda x, y: min(SLz(x) - .004, 1.49 + .10 * (abs(x) / .11) ** 1.5 + .015 * (y > 0))))   # UNDER-6: trapezius up to v03's line (it sat 3-4 cm low by the neck)
    T.append(sring(0, .104, -.084, .072, e=2.2, zf=lambda x, y: min(SLz(x) - .004, 1.515 + .02 * (y > 0))))
    T.append(sring(1.535, .066, -.072, .058, e=2.2))
    s.rings(T, "under", seam=3)
    for q in (-1, 1):
        SA = [(.12, -.004, 1.440, .060, .056)]
        for k in ("arm_root", "upper_arm_mid", "above_elbow", "elbow", "below_elbow", "forearm"):
            s_ = ST[k]; SA.append((s_["xmin"], (s_["ymin"] + s_["ymax"]) / 2, (s_["zmin"] + s_["zmax"]) / 2, (s_["ymax"] - s_["ymin"]) / 2 + PAD, (s_["zmax"] - s_["zmin"]) / 2 + PAD))
        w = ST["wrist"]; SA.append((.725, (w["ymin"] + w["ymax"]) / 2 + .002, (w["zmin"] + w["zmax"]) / 2 + .001, (w["ymax"] - w["ymin"]) / 2 + PAD + .003, (w["zmax"] - w["zmin"]) / 2 + PAD + .002))
        s.tube([(q * x, y, z) for x, y, z, *_ in SA], [(a_, c_) for *_, a_, c_ in SA], "under", (0, 0, 1), n=8)
        cap = []                                                       # padded shoulder cap: a thick crescent over the sleeve head (fused into it below)
        for x, lift, grow in ((.135, .006, .002), (.170, .012, .008), (.215, .014, .010), (.262, .010, .007), (.292, .004, .002)):
            y0, z0 = -.002, 1.441 + (1.436 - 1.441) * (x - .135) / .16; ra, rc = .063 + grow, .057 + grow
            out = [(q * x, y0 + cos(t) * ra, z0 + sin(t) * rc + lift * sin(t)) for t in (radians(a_) for a_ in (-15, 25, 65, 90, 115, 155, 195))]
            inn = [(q * x, y0 + cos(t) * (ra - .016), z0 + sin(t) * (rc - .016)) for t in (radians(a_) for a_ in (170, 90, 10))]
            cap.append(out + inn)
        pass                                                           # (UNDER-3: no cloth crescent under the cap; caps() builds the leather)
        SL_ = [(.975, .090, -.032, .104, .076)]
        for k in ("thigh_top", "thigh_mid", "above_knee", "knee", "below_knee", "calf", "shin_low", "ankle"):
            s_ = ST[k]; SL_.append((s_["zmin"], (s_["xmin"] + s_["xmax"]) / 2, (s_["ymin"] + s_["ymax"]) / 2, (s_["ymax"] - s_["ymin"]) / 2 + PAD, (s_["xmax"] - s_["xmin"]) / 2 + PAD))
        SL_[-1] = (.135, *SL_[-1][1:3], SL_[-1][3] + .004, SL_[-1][4] + .006)
        s.tube([(q * cx, cy, z) for z, cx, cy, *_ in SL_], [(a_, c_) for *_, a_, c_ in SL_], "under", (1, 0, 0), n=8)
        suit.ankle = SL_[-1]
    raw = keep(s, "suitraw", False, 60); rme = raw.data; rpart = [p.material_index for p in rme.polygons]
    bvh = BVHTree.FromPolygons([v.co.copy() for v in rme.vertices], [list(p.vertices) for p in rme.polygons])
    bare(raw); m = raw.modifiers.new("r", "REMESH"); m.mode = "VOXEL"; m.voxel_size = .0045; apply_mod(raw, m)
    m = raw.modifiers.new("s", "SMOOTH"); m.factor = .6; m.iterations = 4; apply_mod(raw, m)
    body = body_mh.decimate(sc.collection, raw, SUIT_T, "suitbody"); bpy.data.objects.remove(raw)
    m = body.modifiers.new("s", "SMOOTH"); m.factor = .35; m.iterations = 2; apply_mod(body, m)             # takes the collapse's slivers and spikes out
    unfold(body)                                                        # UNDER-5: folded triangles (navel, lower back, nape) relaxed flat
    me = body.data; me.materials.clear(); [me.materials.append(m_) for m_ in dummy]
    me.polygons.foreach_set("material_index", [rpart[bvh.find_nearest(p.center)[2]] for p in me.polygons])
    # sewn-on pieces
    s = B()
    ZT6 = ((-.090, 1.564), (-.079, 1.575), (-.057, 1.598), (-.035, 1.620), (.070, 1.625))      # UNDER-6 collar top: 8 mm under the jaw all round (rays up from the ring onto the head), 1.625 at the nape
    def ztop(y):
        y = min(max(y, ZT6[0][0]), ZT6[-1][0])
        for (y0, z0), (y1, z1) in zip(ZT6, ZT6[1:]):
            if y <= y1: return z0 + (z1 - z0) * (y - y0) / (y1 - y0)
    zt = lambda o: (lambda x, y: ztop(y) + o)
    s.rings([sring(1.475, .092, -.094, .078, 16, 2.2), sring(1.512, .081, -.088, .070, 16, 2.1), sring(1.540, .076, -.089, .066, 16, 2.0), sring(0, .073, -.090, .062, 16, 2.0, zf=lambda x, y: (1.540 + ztop(y)) / 2),
             sring(0, .071, -.088, .058, 16, 2.0, zf=zt(-.012)), sring(0, .074, -.092, .061, 16, 2.0, zf=zt(0)), sring(0, .062, -.081, .051, 16, 2.0, zf=zt(-.008))], "rib", seam=4, open1=True)
    z, cx, cy, ay, ax = suit.ankle
    for q in (-1, 1):
        s.tube([(q * cx, cy, .118), (q * cx, cy, .128), (q * cx, cy, .160), (q * cx, cy, .168)], [(ay + .004, ax + .004), (ay + .011, ax + .011), (ay + .010, ax + .010), (ay + .002, ax + .002)], "rib", (1, 0, 0), n=8)
    ZF = [(1.44, -.118), (1.385, -.142)] + [(z_, sta(k)[1]) for z_, k in ((1.32, "chest"), (1.22, "lower_chest"), (1.10, "waist"), (1.00, "hip"))]
    s.tube([(0, yf_ - .001, z_) for z_, yf_ in ZF], [(.0055, .0035)] * len(ZF), "zipper", (1, 0, 0), n=4)
    s.box((-.168, -.010, .985), (.020, .046, .056), "plug")
    s.tube([(-.176, -.010, .960), (-.172, -.012, .900), (-.158, -.020, .800), (-.150, -.024, .700)], [.0055] * 4, "plug", (0, 1, 0), n=4)
    ex = bare(keep(s, "suitextra", False, 60))
    return adopt(join([body, ex, caps(body)], "PL_UnderSuit"), 88)

def dec_keep(src, target, name, fac=1.):
    """body_mh.decimate with the 'keep' vertex group weighting the collapse (lips, lids); with a group the ratio is not the result, so search it"""
    base = src.copy(); base.data = src.data.copy(); sc.collection.objects.link(base)
    bm = bmesh.new(); bm.from_mesh(base.data); bmesh.ops.triangulate(bm, faces=bm.faces[:]); bm.to_mesh(base.data); bm.free()
    n0 = len(base.data.polygons); r = target / n0; ob = None
    for k in range(8):
        if ob: bpy.data.objects.remove(ob)
        ob = base.copy(); ob.data = base.data.copy(); ob.name = name; sc.collection.objects.link(ob)
        d = ob.modifiers.new("dec", "DECIMATE"); d.decimate_type = "COLLAPSE"; d.ratio = min(1., r)
        d.use_symmetry = True; d.symmetry_axis = "X"; d.use_collapse_triangulate = True; d.vertex_group = "keep"; d.vertex_group_factor = fac; d.invert_vertex_group = KEEP_INV
        with bpy.context.temp_override(object=ob, active_object=ob): bpy.ops.object.modifier_apply(modifier=d.name)
        n = len(ob.data.polygons); print("DEC_KEEP try", k, round(r, 4), n)
        if abs(n - target) < target * .02: break
        r *= target / max(n, 1)
    bpy.data.objects.remove(base); ob.vertex_groups.clear()                # the 'keep' group must not reach the skinning (it took a share of the Head weight: the face tore on a head turn)
    bm = bmesh.new(); bm.from_mesh(ob.data); bmesh.ops.dissolve_degenerate(bm, dist=3e-4, edges=bm.edges[:])   # kept lip/lid loops are fine: only true slivers go
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS"); bmesh.ops.recalc_face_normals(bm, faces=bm.faces[:])
    for f in bm.faces: f.smooth = False
    bm.to_mesh(ob.data); bm.free(); return ob
KEEP_W = float(os.environ.get("KEEP_W", ".003")); KEEP_INV = True                                                        # weight 1 = kept (the modifier's own sense is the reverse)

def unfold(ob, lim=100., rounds=12):
    """folded triangles (two faces back to back, a thin fin left by the reduction): collapse the fold edge, then relax its ring; until none is left"""
    bm = bmesh.new(); bm.from_mesh(ob.data)
    for k in range(rounds):
        bm.normal_update(); bad = [e for e in bm.edges if len(e.link_faces) == 2 and math.degrees(e.link_faces[0].normal.angle(e.link_faces[1].normal, 0)) > lim]
        print("UNFOLD round", k, "edges", len(bad))
        if not bad: break
        used, pick = set(), []
        for e in sorted(bad, key=lambda e: e.calc_length()):
            if used.isdisjoint(e.verts): pick.append(e); used |= {w for v in e.verts for l in v.link_edges for w in l.verts}
        ring = {w for e in pick for v in e.verts for l in v.link_edges for w in l.verts}
        bmesh.ops.collapse(bm, edges=pick, uvs=False); ring = [v for v in ring if v.is_valid]
        bmesh.ops.smooth_vert(bm, verts=ring, factor=.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)
    bm.to_mesh(ob.data); bm.free()

def caps(body):
    """padded leather shoulder caps: an oval (seen from above) draped on the suit, domed, with a bevelled rim tucked into the cloth"""
    me = body.data; bvh = BVHTree.FromPolygons([v.co.copy() for v in me.vertices], [list(p.vertices) for p in me.polygons]); bm = bmesh.new(); SEG = 18
    RO = ((.45, .0095), (.85, .0060), (.96, .0032), (1.0, -.0028))                  # UNDER-5: a lower dome, the rim tucked deeper
    for q in (-1, 1):
        def at(r, t, off):
            ci = max(0., -cos(t)); x, y = q * (.222 + .080 * r * cos(t)), -.004 + .064 * r * sin(t) * (1 - .22 * max(0., cos(t)) - .50 * ci * ci); loc, nr, _, _ = bvh.ray_cast(V((x, y, 2.0)), V((0, 0, -1)))   # teardrop: narrows to the neck
            if loc is None: loc, nr, _, _ = bvh.find_nearest(V((x, y, 1.47)))
            return bm.verts.new(loc + nr * (off - .0012 * ci * r))           # inner end sits lower: tucked into the cloth, no flap
        c0 = at(0, 0, .0100); rings = [[at(r, 2 * pi * i / SEG, o) for i in range(SEG)] for r, o in RO]
        fl = (lambda f: f) if q > 0 else (lambda f: f[::-1])
        for i in range(SEG): bm.faces.new(fl((c0, rings[0][i], rings[0][(i + 1) % SEG])))
        for a, b in zip(rings, rings[1:]):
            for i in range(SEG): bm.faces.new(fl((a[i], b[i], b[(i + 1) % SEG], a[(i + 1) % SEG])))
        inner = [c0] + [v for r_ in rings[:2] for v in r_]
        for _ in range(4): bmesh.ops.smooth_vert(bm, verts=inner, factor=.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)   # one even dome, not the cloth's bumps
        for v in inner:                                                # UNDER-5: the smoothing sank the dome into a cloth bump (grey speck mid-cap): keep 6 mm clear
            loc, nr, _, _ = bvh.find_nearest(v.co)
            if (v.co - loc).dot(nr) < .006: v.co = loc + nr * .006
    cm = bpy.data.meshes.new("caps"); bm.to_mesh(cm); bm.free(); co = bpy.data.objects.new("caps", cm); sc.collection.objects.link(co); return setpart(co, "pad")

# ---------------------------------------------------------------- head: head C, bare, with ears; guide = the fitted hm08 head
def head():
    # UNDER-4: the fitted CC0 hm08 head itself, reduced whole (ears welded in, round chin, MH's eye openings); one face UV island,
    # seam down the back of the skull, ears their own islands; all smooth, no sharp edges (UNDER-3's cheek line was a smart-project
    # seam + head C's hand-set cheekbone sharp edge).
    mh = mh_base.load(sc.collection, "MHguide"); mh_base.fit(mh, 1.811, 1.578); rm = mh_base.load.remap; MV = mh.data.vertices; H = mh_base.load.helpers
    ears = {sd: {rm[i] for i in head_2k_c.ear_idx(sd) if i in rm} for sd in (1, -1)}; xm = max(abs(MV[i].co.x) for i in ears[1])
    for sd in (1, -1): ears[sd] = {i for i in ears[sd] if abs(MV[i].co.x) > xm - .013}
    L = head_2k_c.landmarks(mh.data, ears[1]); k = (1.811 - 1.578) / (1.811 - L["chinb"].z)
    f1 = lambda c: (c - V((0, 0, 1.811))) * k + V((0, 0, 1.811))
    for v in MV: v.co = f1(v.co)
    for g in H: H[g] = f1(H[g])
    neck = [v.co for v in MV if 1.55 < v.co.z < 1.565 and abs(v.co.x) < .06]; dy0 = -.0243 - sum(c.y for c in neck) / len(neck)
    for c in [v.co for v in MV] + list(H.values()): c.y += dy0; c.x *= 1.08
    E = ST["head_eye"]; top = ST["head"]["top"]
    ez = [v.co for v in MV if abs(v.co.z - E["zmin"]) < .008 and v.co.z > 1.5]; dy = E["ymin"] - min(c.y for c in ez); zt = max(v.co.z for v in MV); kz = (top - 1.55) / (zt - 1.55)
    def f2(c): c.y += dy; c.z = 1.55 + (c.z - 1.55) * kz if c.z > 1.55 else c.z
    for c in [v.co for v in MV] + list(H.values()): f2(c)
    EA = ears[1] | ears[-1]; EF = {p.index for p in mh.data.polygons if set(p.vertices) <= EA}
    eyez = H["joint-l-eye"].z
    # --- the head mesh: hm08 cut at the neck ring, cavities out, lips sealed
    bm = bmesh.new(); bm.from_mesh(mh.data); bm.faces.ensure_lookup_table()
    for f in bm.faces: f.material_index = 1 if f.index in EF else 0
    bmesh.ops.delete(bm, geom=[f for f in bm.faces if all(v.co.z < 1.50 for v in f.verts)], context="FACES")
    NP = V((0, -.30, 1)).normalized()                                  # tilted cut above hm08's trapezius flare: z 1.585 at the sides, lower under the chin, higher at the nape
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, 1.585), plane_no=NP, clear_inner=True)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    bm.normal_update(); bv = BVHTree.FromBMesh(bm)
    inner = [f for f in bm.faces if f.material_index == 0 and abs(f.calc_center_median().x) < .06 and 1.58 < f.calc_center_median().z < 1.74 and f.calc_center_median().y < -.03
             and bv.ray_cast(f.calc_center_median() + f.normal * .0008, f.normal, .03)[0] is not None]          # mouth + eye cavity walls: their normal ray hits flesh within 3 cm
    bmesh.ops.delete(bm, geom=inner, context="FACES"); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    # keep the biggest connected piece only (drops loose cavity scraps)
    seen, best = set(), []
    for f0 in bm.faces:
        if f0 in seen: continue
        comp, st = [], [f0]; seen.add(f0)
        while st:
            f = st.pop(); comp.append(f)
            for e in f.edges:
                for g in e.link_faces:
                    if g not in seen: seen.add(g); st.append(g)
        if len(comp) > len(best): best = comp
    bs = set(best); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f not in bs], context="FACES"); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
    mouth = [e for e in bm.edges if e.is_boundary and all(v.co.z < eyez - .035 and v.co.z > 1.56 and v.co.y < -.05 for v in e.verts)]
    mv_ = {v.co.copy().freeze() for e in mouth for v in e.verts}; MC = sum(mv_, V()) / len(mv_); MW = max(abs(c.x - MC.x) for c in mv_)   # UNDER-5: mouth centre + half width
    nf = bmesh.ops.holes_fill(bm, edges=mouth, sides=0)["faces"]; bmesh.ops.triangulate(bm, faces=nf, quad_method="BEAUTY", ngon_method="BEAUTY")
    for f in nf: f.material_index = 0
    print("HEAD4 mouth seal faces", len(nf), "eye holes", len([e for e in bm.edges if e.is_boundary and abs(e.verts[0].co.z - eyez) < .02]))
    # neck goes on down 5 cm, inside the collar (as UNDER-3)
    loop = [e for e in bm.edges if e.is_boundary and all(v.co.z < 1.62 for v in e.verts)]; lv = {v for e in loop for v in e.verts}; cz = sum((v.co for v in lv), V()) / len(lv); nv = {}
    for v in lv: nv[v] = bm.verts.new(V((cz.x + (v.co.x - cz.x) * .88, cz.y + (v.co.y - cz.y) * .88, 1.50)))   # UNDER-5: tapers in to 1.50 (.97 let the throat poke through the collar front)
    for e in loop:
        a_, b_ = e.verts; f = e.link_faces[0]; lp = [l for l in f.loops if l.vert == a_][0]
        nf_ = bm.faces.new((b_, a_, nv[a_], nv[b_]) if lp.link_loop_next.vert == b_ else (a_, b_, nv[b_], nv[a_])); nf_.material_index = 0
    hm = bpy.data.meshes.new("head4"); bm.to_mesh(hm); bm.free(); ho = bpy.data.objects.new("head4", hm); sc.collection.objects.link(ho)
    hm.materials.append(bpy.data.materials.new("hs")); hm.materials.append(bpy.data.materials.new("he"))
    ref = ho.copy(); ref.data = hm.copy(); ref.name = "MHref"; sc.collection.objects.link(ref)             # full hm08 head, for the comparison renders
    bpy.data.libraries.write(WORK + "/head_ref.blend", {ref}, fake_user=True); bpy.data.objects.remove(ref)
    vg = ho.vertex_groups.new(name="keep")                             # UNDER-5: lips and lids keep their loops through the reduction
    for v in hm.vertices:
        c = v.co; wl = 1 - ((c.x - MC.x) / (MW + .012)) ** 2 - ((c.z - MC.z) / .015) ** 2
        we = max(1 - ((c.x - H[g].x) / .024) ** 2 - ((c.z - H[g].z) / .016) ** 2 for g in ("joint-l-eye", "joint-r-eye"))
        w = max(wl, we) if c.y < MC.y + .03 else 0
        if w > 0: vg.add([v.index], KEEP_W * min(1., w * 1.6), "REPLACE")   # the modifier reads (inverted) weight as how much a vertex may be reduced
    hr = dec_keep(ho, HEAD_T, "PL_UnderHead"); bpy.data.objects.remove(ho); me = hr.data
    bm = bmesh.new(); bm.from_mesh(me); bm.normal_update()
    for g in ("joint-l-eye", "joint-r-eye"):                          # UNDER-5: lid margin: the eye opening's rim runs back onto the eyeball (no black cavity)
        ec = H[g]; rim = [e for e in bm.edges if e.is_boundary and all((v.co - ec).length < .03 for v in e.verts)]
        rv = {v for e in rim for v in e.verts}; nv = {}
        xm_ = max(abs(v.co.x - ec.x) for v in rv)
        for v in rv:                                                     # towards its spot on the eyeball: 2.2 mm along the lids (no shelf), all the way in the corners (no dark gap)
            t_ = ec + (v.co - ec).normalized() * (.0118 + .0004); d_ = t_ - v.co; lim_ = .0022 + .008 * (abs(v.co.x - ec.x) / xm_) ** 4
            nv[v] = bm.verts.new(v.co + d_ * min(1., lim_ / max(d_.length, 1e-6)))
        for e in rim:
            a_, b_ = e.verts; f = e.link_faces[0]; lp = [l for l in f.loops if l.vert == a_][0]
            bm.faces.new((b_, a_, nv[a_], nv[b_]) if lp.link_loop_next.vert == b_ else (a_, b_, nv[b_], nv[a_]))
        print("LID", g, len(rim))
    chin = [v for v in bm.verts if abs(v.co.x - MC.x) < MW + .008 and MC.z - .036 < v.co.z < MC.z - .009 and v.co.y < MC.y + .02 and not v.is_boundary]
    for _ in range(3): bmesh.ops.smooth_vert(bm, verts=chin, factor=.5, use_axis_x=True, use_axis_y=True, use_axis_z=True)   # the keep zone's edge left a V facet under the lip
    bm.normal_update()
    ecen = {sd: sum((MV[i].co for i in ears[sd]), V()) / len(ears[sd]) for sd in (1, -1)}
    bvE = BVHTree.FromPolygons([v.co.copy() for v in MV], [list(mh.data.polygons[i].vertices) for i in EF])
    isear = {f: (bvE.find_nearest(f.calc_center_median())[3] or 1) < .002 for f in bm.faces}
    for f in bm.faces: f.material_index = PI["ear"] if isear[f] else PI["skin"]
    ne = sum(len(f.verts) - 2 for f in bm.faces if isear[f]); print("HEAD4 tris", sum(len(f.verts) - 2 for f in bm.faces), "ears", ne)
    ym = (ecen[1].y + ecen[-1].y) / 2
    front = {f: f.calc_center_median().y < ym for f in bm.faces}
    for e in bm.edges:                                                  # seams: ear roots + the line over the crown through the ears (front half / back half)
        lf = e.link_faces; two = len(lf) == 2
        root = two and isear[lf[0]] != isear[lf[1]]
        half = two and not isear[lf[0]] and not isear[lf[1]] and front[lf[0]] != front[lf[1]]
        e.seam = root or half; e.smooth = True
    for f in bm.faces: f.smooth = True
    bm.to_mesh(me); bm.free()
    me.materials.clear(); [me.materials.append(m) for m in dummy]
    bm = bmesh.new(); bm.from_mesh(me)
    for f in bm.faces: f.material_index = PI["ear"] if (bvE.find_nearest(f.calc_center_median())[3] or 1) < .002 else PI["skin"]
    bm.to_mesh(me); bm.free()
    me.uv_layers.new(name="UVMap"); bpy.ops.object.select_all(action="DESELECT"); hr.select_set(True); bpy.context.view_layer.objects.active = hr
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.unwrap(method="CONFORMAL", margin=.004); bpy.ops.object.mode_set(mode="OBJECT")
    global only_in
    only_in = False; save_guide(mh, "PL_UnderHead", lambda c: c.z > 1.46, EF); only_in = True; save_guide(mh, "PL_UnderHead_ear", lambda c: True, EF)
    head.eyes = {g: tuple(H[g]) for g in H}; bpy.data.objects.remove(mh)
    eb = []                                                          # eyeballs behind the lids (painted white, iris, pupil)
    for g in ("joint-l-eye", "joint-r-eye"):
        bm = bmesh.new(); bmesh.ops.create_uvsphere(bm, u_segments=8, v_segments=5, radius=.0118); bmesh.ops.translate(bm, verts=bm.verts, vec=H[g])
        em = bpy.data.meshes.new("eye"); bm.to_mesh(em); bm.free(); eo = bpy.data.objects.new("eye", em); sc.collection.objects.link(eo); setpart(eo, "skin")
        em.uv_layers.new(name="UVMap"); bpy.ops.object.select_all(action="DESELECT"); eo.select_set(True); bpy.context.view_layer.objects.active = eo
        bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.smart_project(angle_limit=radians(62), island_margin=.004); bpy.ops.object.mode_set(mode="OBJECT")
        for p_ in em.polygons: p_.use_smooth = True
        eb.append(eo)
    hd_ = join([hr] + eb, "PL_UnderHead"); me = hd_.data
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.triangulate(bm, faces=bm.faces, quad_method="BEAUTY", ngon_method="BEAUTY"); bm.to_mesh(me); bm.free()
    at = me.attributes.new("cp", "FLOAT_VECTOR", "POINT"); at.data.foreach_set("vector", [c for v in me.vertices for c in v.co])
    bpy.ops.object.select_all(action="DESELECT"); hd_.select_set(True); bpy.context.view_layer.objects.active = hd_      # every island at its true size (UNDER-4 first pass: eyeballs ate the texture)
    bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT"); bpy.ops.uv.select_all(action="SELECT"); bpy.ops.uv.average_islands_scale(); bpy.ops.object.mode_set(mode="OBJECT")
    me.polygons.foreach_set("use_smooth", [True] * len(me.polygons))
    if "sharp_edge" in me.attributes: me.attributes.remove(me.attributes["sharp_edge"])
    return hd_

# ---------------------------------------------------------------- bare feet: hm08 feet on our joints, reduced
def feet():
    mb = body_mh.fit_body(sc.collection, ARM, "MHfeet")
    save_guide(mb, "PL_BareFeet", lambda c: c.z < .24)
    bm = bmesh.new(); bm.from_mesh(mb.data)
    bmesh.ops.bisect_plane(bm, geom=bm.verts[:] + bm.edges[:] + bm.faces[:], plane_co=(0, 0, .150), plane_no=(0, 0, 1), clear_outer=True)
    bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z > .151 or abs(v.co.x) < .03], context="VERTS")
    bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0)                      # closed, so the remesh sees a solid
    fm = bpy.data.meshes.new("feet"); bm.to_mesh(fm); bm.free(); fo = bpy.data.objects.new("feet", fm); sc.collection.objects.link(fo); bpy.data.objects.remove(mb)
    m = fo.modifiers.new("r", "REMESH"); m.mode = "VOXEL"; m.voxel_size = .0030; apply_mod(fo, m)          # fine enough for the big toe; the small toes fuse and get grooves painted from the guide
    m = fo.modifiers.new("s", "SMOOTH"); m.factor = .5; m.iterations = 3; apply_mod(fo, m)
    bm = bmesh.new(); bm.from_mesh(fo.data); bmesh.ops.delete(bm, geom=[v for v in bm.verts if v.co.z > .150], context="VERTS"); bm.to_mesh(fo.data); bm.free()
    fr = body_mh.decimate(sc.collection, fo, FEET_T, "PL_BareFeet"); bpy.data.objects.remove(fo)
    return adopt(setpart(fr, "skin"), 60)

# ---------------------------------------------------------------- gloves: hm08 hand, reduced, fattened, mirrored; knit cuffs
def hands():
    src, _ = hand_mh.mh_full(sc.collection, ARM, "Left"); g = hand_mh.reduce_tool(sc.collection, src, HAND_T, "gloveL"); bpy.data.objects.remove(src); g.modifiers.clear()
    me = g.data; me.update()
    for v in me.vertices: v.co += v.normal * .0025
    r = g.copy(); r.data = me.copy(); sc.collection.objects.link(r)
    for v in r.data.vertices: v.co.x = -v.co.x
    bm = bmesh.new(); bm.from_mesh(r.data); bmesh.ops.reverse_faces(bm, faces=bm.faces[:]); bm.to_mesh(r.data); bm.free()
    for vg in r.vertex_groups: vg.name = vg.name.replace("Left", "Right")
    obs = [setpart(g, "glove"), setpart(r, "glove")]
    w = ST["wrist"]; s = B()
    for q, side in ((1, "Left"), (-1, "Right")):
        c = V((q * .742, (w["ymin"] + w["ymax"]) / 2, (w["zmin"] + w["zmax"]) / 2)); d = (J[side + "Hand"] - J[side + "ForeArm"]).normalized(); ry, rz = (w["ymax"] - w["ymin"]) / 2, (w["zmax"] - w["zmin"]) / 2
        s.tube([c - d * .050, c - d * .030, c + d * .004, c + d * .014], [(ry + .014, rz + .012), (ry + .016, rz + .014), (ry + .013, rz + .011), (ry + .008, rz + .006)], "rib", (0, 0, 1), n=8)
    obs.append(bare(keep(s, "cuffs", False, 70)))
    return adopt(join(obs, "PL_UnderHands"), 75)

SUIT_T, FEET_T, HAND_T, HEAD_T = 1500, 480, 320, 1400   # UNDER-5: the lid margins add ~120
hd = head()
FAM = {"PL_UnderSuit": ([suit()], 256), "PL_UnderHead": ([hd], 512), "PL_UnderHands": ([hands()], 128), "PL_BareFeet": ([feet()], 128)}; HD = {}
lift = {n: 0. for n in FAM}
json.dump({"eyes": head.eyes}, open(WORK + "/head_info.json", "w"))
for o in [o for o in sc.objects if o.type == "ARMATURE"]: bpy.data.objects.remove(o)
for o in [o for o in sc.objects if o.type == "MESH" and o.name not in FAM]: bpy.data.objects.remove(o)
for n, (obs, r) in FAM.items():
    me = obs[0].data; me.calc_loop_triangles(); print("TRIS", n, len(me.loop_triangles))
exec("\n".join(SRC_L[ix("def pack"):]))
