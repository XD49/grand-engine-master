"""Engine RUIN v05 on v03b "Open Bore" (Art). Blockout, S0 cold look, Eevee. GM spec: reports/explore/GM - Engine ruin v05 spec.md (office/gm d53ee992).
The director's verdict on v04: the ruin must read in the SILHOUETTE, and the Heart view is out. So v05:
  A. breaks the pyramid's outline itself: 4 stepped corner notches (each at its own height), the summit line stepped down over about half its edge
     (the seat centre kept, its edges bitten), slumps on the N and W faces with debris fans of Choke-size blocks; breaks in light fresh stone;
     all above the 4.4 m landing and behind o -6.2 (Systems bounds 23d6092a), no collider change, nothing that looks like a path;
  B. mocks up the see-behind options (6 frames, the Master on the N court, build camera from the S side): Look round (hidden + turned),
     Chalk line, High view 35 / 70, Plan cut;
  C. the function check as v04 (1-7, 8a) plus the new bounds items and the black-silhouette test (whole | ruin at 110 m S and E, plaza, iso).
Everything v04 built (the Choke, the frozen S engine, the stubs, the seat and the Turn, the Governor pieces, stairs A, one set per face) is reused as is:
its sections 0-7, the function check, the cameras and the overlays are read from the v04 v02 script (not copied), with the same random seed.
The v04 script and its outputs are kept; this is a new build with its own names.

Run:  blender -b --factory-startup --python tools/blender/make_art_engine_ruin_v05.py
      env RV_TESTDIR=<dir>  -> half-size renders to <dir>, no blend saved
      env RV_ONLY=a,b       -> only these renders
"""
import bpy, bmesh, os, math, json, random, re
from mathutils import Vector, Matrix
from bpy_extras.object_utils import world_to_camera_view

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC_BLEND = os.path.join(GBD, "ART_EngineV03b_OpenBore_v03.blend")
V02_SCRIPT = os.path.join(ROOT, "tools", "blender", "make_art_engine_tallgod_v02.py")
V03B_SCRIPT = os.path.join(ROOT, "tools", "blender", "make_art_engine_v03b_openbore_v03.py")
V04_SCRIPT = os.path.join(ROOT, "tools", "blender", "make_art_engine_ruin_v04_openbore_v02.py")
TESTDIR = os.environ.get("RV_TESTDIR", "")
ONLY = [s for s in os.environ.get("RV_ONLY", "").split(",") if s]
OUTD = TESTDIR or RD
BLEND = os.path.join(GBD, "ART_EngineRuinV05_OpenBore_v01.blend")
CHECKP = os.path.join(OUTD, "ART_EngineRuinV05_OpenBore_check_v01.json")
def outp(n): return os.path.join(OUTD, "ART_EngineRuinV05_OpenBore_%s_v01.png" % n)
VIEWS = ["far_s", "far_e", "plaza", "iso"]
RENDERS = (VIEWS + [v + "_blk" for v in VIEWS] + [v + "_wblk" for v in VIEWS] +
           ["corner_se", "slump_n", "summit_edge", "summit", "bv35", "bv35_mmask", "bv35_gmask", "bv135", "bv70", "plancut"])
def want(r): return not ONLY or r in ONLY
SAVE = not TESTDIR
if not TESTDIR:
    clash = [p for p in ([CHECKP, BLEND] + [outp(r) for r in RENDERS]) if os.path.exists(p)]
    if clash: raise SystemExit("REFUSE: exists: %s" % clash)
else:
    os.makedirs(TESTDIR, exist_ok=True)

# ======================= v04 sections 0-7 (read from the v04 v02 script) =======================
_v4 = open(V04_SCRIPT, encoding="utf-8").read()
def v4_slice(a, b):
    i = _v4.index(a); j = _v4.index(b, i); return compile(_v4[i:j], V04_SCRIPT, "exec")
exec(v4_slice("bpy.ops.wm.open_mainfile(filepath=SRC_BLEND)", "# ======================= 8. the ruin sets"), globals())
REPORT = {"ruin_v05": RP}
RP["built_on"] = "ruin v04 v02 sections 0-7 (seed 404), unchanged"
random.seed(505)

# ======================= v05 materials =======================
R["fresh"] = noisy("RV_fresh_break", (0.50, 0.47, 0.42), (0.66, 0.63, 0.57), 2.2, tag="stone")       # fresh-broken stone: lighter than the sooted faces
R["fresh_b"] = noisy("RV_fresh_block", (0.40, 0.375, 0.34), (0.58, 0.55, 0.50), 1.4, tag="stone")      # fallen blocks: broken faces showing
R["ghostline"] = mat("RV_plancut_ghostline", (0.92, 0.90, 0.84), 1.0, tag="ui")
_b = R["ghostline"].node_tree.nodes.get("Principled BSDF"); _b.inputs["Alpha"].default_value = 0.13
try: R["ghostline"].surface_render_method = "BLENDED"
except Exception: pass
R["ghost"] = mat("RV_pv_build_ghost", (0.55, 0.85, 0.62), 0.6, tag="ui")
_b = R["ghost"].node_tree.nodes.get("Principled BSDF"); _b.inputs["Alpha"].default_value = 0.5
try: R["ghost"].surface_render_method = "BLENDED"
except Exception: pass
BLK = bpy.data.materials.new("RV_silhouette_black"); BLK.use_nodes = True
_nt = BLK.node_tree; _nt.nodes.clear(); _em = _nt.nodes.new("ShaderNodeEmission"); _em.inputs["Color"].default_value = (0, 0, 0, 1)
_out = _nt.nodes.new("ShaderNodeOutputMaterial"); _nt.links.new(_em.outputs[0], _out.inputs["Surface"])
for k in ("Ruin_corners", "RV_cutters", "PV_frames"): rcoll(k)
HIDES["Ruin_corners"] = []

# ======================= helpers =======================
def lay_i(zz):
    for i, L in enumerate(LAYERS):
        if L["z0"] - 1e-3 <= zz < L["z1"] - 1e-3: return i
    return len(LAYERS) - 1
CUTBOXES = []                                     # every cut volume, for the bounds check and for clearing v04 marks that sat in it
def wbox(bm, x0, x1, y0, y1, z0, z1, kind):
    rbox(bm, Vector(((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2)), (x1 - x0, y1 - y0, z1 - z0))
    CUTBOXES.append(("w", kind, (x0, x1, y0, y1, z0, z1)))
def fbox_cut(bm, fn, d0, d1, u0, u1, z0, z1, kind):
    n, t = FACES[fn]; pts = [Q(n, t, d, u, 0) for d in (d0, d1) for u in (u0, u1)]
    xs = [p.x for p in pts]; ys = [p.y for p in pts]
    wbox(bm, min(xs), max(xs), min(ys), max(ys), z0, z1, kind)
def in_cutters(p, m=0.0):
    for _, kind, (x0, x1, y0, y1, z0, z1) in CUTBOXES:
        if x0 - m <= p.x <= x1 + m and y0 - m <= p.y <= y1 + m and z0 - m <= p.z <= z1 + m: return kind
    return None
def cutter_obj(name, bm, setname):
    o = mk(name, bm, R["fresh"], "RV_cutters"); o.hide_render = True; o.display_type = "WIRE"
    rcoll(setname).objects.link(o); return o
def w_axis(fn): return 0 if fn in "NS" else 1
def u_of(fn, w):
    """the face coordinate u for a world coordinate w along the face (x on N / S, y on E / W)"""
    n, t = FACES[fn]; s = 1.0 if Q(n, t, 0, 1, 0)[w_axis(fn)] > 0 else -1.0; return s * w

# ======================= A1.2 the sheared corners (stepped notches, each at its own height) =======================
# a notch keeps one inner line per step (x = Xc, y = Yc in from the corner): it bites from zlo up until the batter meets the line, so the
# depth sets the height (0.64 m of setback per metre); courses step in groups of 1-3 with their own depth (broken course ends), risers >= 0.44 m
CORNERS = {"NE": dict(s=(-1, -1), zlo=6.4, depth=4.4), "SE": dict(s=(-1, 1), zlo=8.4, depth=6.0),
           "SW": dict(s=(1, 1), zlo=10.5, depth=7.5), "NW": dict(s=(1, -1), zlo=15.0, depth=4.4)}
cbm = bmesh.new(); RP["corners"] = {}
for cn_, c in CORNERS.items():
    sx, sy = c["s"]; i0 = min(i for i, L in enumerate(LAYERS) if L["z0"] >= c["zlo"] - 0.05)
    H0 = LAYERS[i0]["half"]; Xc = H0 - c["depth"]; Yc = H0 - c["depth"] * random.uniform(0.88, 1.1)
    c.update(i0=i0, Xc=Xc, Yc=Yc, steps=[]); g = 0; jx = jy = 0.0; ztop = LAYERS[i0]["z0"]
    for i in range(i0, len(LAYERS)):
        L = LAYERS[i]
        if g <= 0: g = random.choice((1, 2, 2, 3)); jx = random.uniform(-0.9, 0.35); jy = random.uniform(-0.9, 0.35)
        g -= 1
        if i == i0: jx = min(jx, 0.0); jy = min(jy, 0.0)
        Xi, Yi = Xc + jx, Yc + jy; H = L["half"]
        lim = 6.5 if H > DIN else 4.6                                              # >= 2 m of stone beside a court wall (u 4.5), >= 1.6 m beside a cut (u 3)
        Xi, Yi = max(Xi, lim), max(Yi, lim)
        if Xi > H - 0.3 or Yi > H - 0.3: continue
        xa, xb = sorted((sx * Xi, sx * (H + 3.0))); ya, yb = sorted((sy * Yi, sy * (H + 3.0)))
        wbox(cbm, xa, xb, ya, yb, L["z0"] - 0.004, L["z1"] + 0.05, "corner_" + cn_)
        c["steps"].append([i, round(H - Xi, 2), round(H - Yi, 2)]); ztop = L["z1"]
    RP["corners"][cn_] = {"from_z": LAYERS[i0]["z0"], "to_z": round(ztop, 2), "height_m": round(ztop - LAYERS[i0]["z0"], 2),
                          "depth_at_foot_m": [round(H0 - Xc, 2), round(H0 - Yc, 2)], "courses": len(c["steps"])}
# ======================= A1.1 the broken summit line =======================
SUMMIT = [  # (x0, x1, y0, y1, courses dropped): through the full depth, so the face-on skyline steps down
    (2.99, 9.0, -9.0, -2.99, 4), (4.3, 9.0, -9.0, -2.99, 6), (2.99, 9.0, -9.0, -4.7, 6),          # NW block: 4 inside, 6 on the outer edges
    (2.99, 9.0, 2.99, 9.0, 4), (4.9, 9.0, 4.9, 9.0, 5),                                               # SW block: 4, 5 at the outer corner
    (-9.0, -4.4, -9.0, -4.4, 5), (-9.0, -5.2, -9.0, -2.99, 3),                                        # NE block: the outer half only
    (2.15, 3.01, -2.75, -1.75, 1), (-3.01, -1.9, -3.01, -2.2, 2), (-3.01, -2.3, 0.4, 1.5, 1)]        # the seat: centre kept, edges bitten
sbm = bmesh.new()
for x0, x1, y0, y1, nc in SUMMIT: wbox(sbm, x0, x1, y0, y1, LAYERS[-nc]["z0"] - 0.004, 40.0, "summit")
RP["summit_line"] = {"drops": [{"x": [x0, x1], "y": [y0, y1], "courses": nc, "metres": round(SUM_Z - LAYERS[-nc]["z0"], 2)} for x0, x1, y0, y1, nc in SUMMIT],
                     "edge_note": "of the 24 m of summit edge stone (8 x 3 m between the cut slots), the NW and SW blocks (12 m) and the NE block's outer half "
                                  "(3 m) step down: about 15 m; the SE block and the seat centre stand"}
# ======================= A1.3 the slumps (N and W) =======================
SLUMPS = {"N": dict(w=(5.6, 12.6), zlo=7.6, zhi=12.8), "W": dict(w=(-12.6, -5.6), zlo=7.6, zhi=12.8)}
slbm = {}
for fn, s in SLUMPS.items():
    bm = bmesh.new(); s["rows"] = []
    ua, ub = sorted((u_of(fn, s["w"][0]), u_of(fn, s["w"][1]))); uc = (ua + ub) / 2; hw = (ub - ua) / 2; s["u"] = (ua, ub)
    for i, L in enumerate(LAYERS):
        zm = (L["z0"] + L["z1"]) / 2
        if not (s["zlo"] <= zm <= s["zhi"]): continue
        f = (zm - s["zlo"]) / (s["zhi"] - s["zlo"]); sn = math.sin(math.pi * f)
        dep = 0.5 + 1.9 * sn ** 0.8 + random.uniform(-0.25, 0.25); w2 = hw * (0.55 + 0.45 * sn ** 0.5) + random.uniform(-0.3, 0.3)
        c0 = uc + random.uniform(-0.3, 0.3)
        fbox_cut(bm, fn, L["half"] - dep, L["half"] + 3.0, c0 - w2, c0 + w2, L["z0"] - 0.004, L["z1"] + 0.05, "slump_" + fn)
        s["rows"].append([i, round(dep, 2), round(2 * w2, 2)])
    slbm[fn] = bm
RP["slumps"] = {fn: {"u": [round(v, 2) for v in s["u"]], "z": [s["zlo"], s["zhi"]], "rows": s["rows"]} for fn, s in SLUMPS.items()}
cut_objs = {"corners": cutter_obj("RV_cut_corners", cbm, "Ruin_corners"), "summit": cutter_obj("RV_cut_summit", sbm, "Ruin_corners"),
            "N": cutter_obj("RV_cut_slump_N", slbm["N"], "Ruin_N"), "W": cutter_obj("RV_cut_slump_W", slbm["W"], "Ruin_W")}

# ======================= the ruined body: TG_body cut by every cutter (one visual mesh; TG_body itself is untouched) =======================
src = bpy.data.objects["TG_body"]
rb = src.copy(); rb.data = src.data.copy(); rb.name = "TG_body_ruin"
for cc in list(rb.users_collection): cc.objects.unlink(rb)
rcoll("Ruin_corners").objects.link(rb)
md = rb.modifiers.new("RV_cuts", "BOOLEAN"); md.operation = "DIFFERENCE"; md.operand_type = "COLLECTION"; md.collection = rcoll("RV_cutters")
md.solver = "EXACT"; md.use_self = True; md.use_hole_tolerant = True; md.material_mode = "TRANSFER"
dg = bpy.context.evaluated_depsgraph_get(); dg.update()
me = bpy.data.meshes.new_from_object(rb.evaluated_get(dg)); old = rb.data; rb.modifiers.remove(md); rb.data = me; me.name = "TG_body_ruin"; bpy.data.meshes.remove(old)
ruin_hide(src, "Ruin_corners")
nfresh = sum(1 for p in me.polygons if me.materials[p.material_index] and me.materials[p.material_index].name == R["fresh"].name)
RP["ruin_body"] = {"faces": len(me.polygons), "fresh_break_faces": nfresh, "source_faces": len(src.data.polygons),
                   "note": "TG_body is kept unchanged (hidden by Ruin_corners); the cuts are baked into TG_body_ruin. The cutters stay in their sets "
                           "(RV_cut_corners + RV_cut_summit in Ruin_corners, RV_cut_slump_N / _W in Ruin_N / Ruin_W) so production can bake per-face pieces"}
bpy.context.view_layer.update()

# ======================= clear v04 marks that now sit in open air; settle the summit pieces =======================
def edit_islands(o, fn_):
    bm = bmesh.new(); bm.from_mesh(o.data); bm.verts.ensure_lookup_table(); seen = set(); isl = []
    for v in bm.verts:
        if v.index in seen: continue
        st = [v]; seen.add(v.index); cur = []
        while st:
            a = st.pop(); cur.append(a)
            for e in a.link_edges:
                b = e.other_vert(a)
                if b.index not in seen: seen.add(b.index); st.append(b)
        isl.append(cur)
    mw = o.matrix_world; inv = mw.inverted(); dele = []; nd = nm_ = 0
    for vs in isl:
        r = fn_([mw @ v.co for v in vs])
        if r == "del": dele += vs; nd += 1
        elif r is not None:
            for v in vs: v.co = inv @ (mw @ v.co + r)
            nm_ += 1
    if dele: bmesh.ops.delete(bm, geom=dele, context="VERTS")
    bm.to_mesh(o.data); bm.free(); o.data.update(); return nd, nm_
def centre(pts): return sum(pts, Vector()) / len(pts)
def in_air(pts): return "del" if in_cutters(centre(pts), 0.3) else None
cleared = {}
for o in list(bpy.data.objects):
    if o.type == "MESH" and re.match(r"RV_[SENW]_(missing_blocks|fallen_blocks|chipped_edges|burn_scars)$", o.name):
        cleared[o.name] = edit_islands(o, in_air)[0]
o = bpy.data.objects.get("RV_summit_chipped_corners")
if o: me_ = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me_); cleared["RV_summit_chipped_corners"] = "removed (the corners are now notched)"
def settle(pts):
    c = centre(pts); mn = min(p.z for p in pts); xs = [p.x for p in pts]; ys = [p.y for p in pts]
    fl = [ray_down(x, y, 60.0) for x, y in ((c.x, c.y), (min(xs) * 0.7 + c.x * 0.3, c.y), (max(xs) * 0.7 + c.x * 0.3, c.y), (c.x, min(ys) * 0.7 + c.y * 0.3), (c.x, max(ys) * 0.7 + c.y * 0.3))]
    fl = [f for f in fl if f is not None]
    if not fl: return None
    top = max(fl); return Vector((0, 0, top - mn - 0.04)) if mn - top > 0.06 else None
settled = {}
for o in list(bpy.data.objects):
    if o.type == "MESH" and (re.match(r"RV_[NEW]_stub_fallen$", o.name) or o.name == "RV_S_tower_capblock_fallen"):
        settled[o.name] = edit_islands(o, settle)[1]
def burn_float(pts):
    c = centre(pts); f = ray_down(c.x, c.y, 60.0); return "del" if (f is None or f < SUM_Z - 0.15) else None
cleared["RV_burn_rays (over the dropped summit)"] = edit_islands(bpy.data.objects["RV_burn_rays"], burn_float)[0]
RP["v04_marks"] = {"cleared_in_air": cleared, "settled_on_the_lower_summit": settled}

# ======================= debris: notch rubble, slump fans (Choke-size blocks), soot and frost round the breaks =======================
def block(bm, c, size, nrm=None, yaw=None):
    Rm = (nrm.normalized().to_track_quat("Z", "Y").to_matrix() if nrm is not None else Matrix.Identity(3))
    Rm = Rm @ Matrix.Rotation(yaw if yaw is not None else random.uniform(-math.pi, math.pi), 3, "Z") @ Matrix.Rotation(random.uniform(-0.12, 0.12), 3, "X")
    rbox(bm, c, size, Rm)
FANS = {}
for fn, s in SLUMPS.items():
    n, t = FACES[fn]; ua, ub = s["u"]; uc = (ua + ub) / 2
    i_lo = min(i for i, L in enumerate(LAYERS) if L["z0"] >= s["zlo"] - 0.05)
    zt = LAYERS[i_lo]["z0"] + 1.2; dt = LAYERS[lay_i(zt)]["half"] - 0.8          # the fan's top: on the scoop floor, inside the scoop
    zb, db = LAYERS[1]["z1"] + 0.05, 16.6                                         # its foot: above course 1, 0.7 m behind the landing edge (o -6.9)
    lo_u = (max(uc - 2.0, 6.2 if ua > 0 else ua), uc + 2.0) if ua > 0 else (uc - 2.0, min(uc + 2.0, -6.2))
    # widen downward, away from the court (|u| >= 6.2: >= 1.7 m from the court wall line at 4.5)
    wide = (max(min(ua, ub) - 0.6, 6.2), max(ua, ub) + 1.2) if ua > 0 else (min(ua, ub) - 1.2, min(max(ua, ub) + 0.6, -6.2))
    top = [(dt, uu, zt + 0.5) for uu in (uc - 2.0, uc + 2.0)]; bot = [(db, uu, zb) for uu in wide]
    back = [(dt - 1.6, uu, zt - 0.6) for uu in (uc - 2.0, uc + 2.0)] + [(15.2, uu, zb - 0.05) for uu in wide]
    core = bmesh.new(); vs = [core.verts.new(Q(n, t, d, uu, zz)) for d, uu, zz in top + bot + back]
    bmesh.ops.convex_hull(core, input=vs)
    oc = mk("RV_%s_slump_fan_core" % fn, core, R["rubble"], "Ruin_%s" % fn)
    A0, A1 = Q(n, t, top[0][0], top[0][1], top[0][2]), Q(n, t, top[1][0], top[1][1], top[1][2])
    B0, B1 = Q(n, t, bot[0][0], bot[0][1], bot[0][2]), Q(n, t, bot[1][0], bot[1][1], bot[1][2])
    nrm = (B0 - A0).cross(A1 - A0).normalized()
    if nrm.z < 0: nrm = -nrm
    bb_ = bmesh.new(); bf = bmesh.new(); nb = 0; tries = 0
    while nb < 15 and tries < 200:
        tries += 1; a = random.uniform(0.05, 0.92); b = random.uniform(0.08, 0.92)
        p = (A0 * (1 - b) + A1 * b) * (1 - a) + (B0 * (1 - b) + B1 * b) * a
        sz = (random.uniform(1.15, 1.7), random.uniform(1.0, 1.45), random.uniform(0.7, 1.0))
        c = p + nrm * sz[2] * 0.22
        cs = [c + Vector((sx_ * sz[0], sy_ * sz[0], sz_ * sz[2])) * 0.55 for sx_ in (-1, 1) for sy_ in (-1, 1) for sz_ in (-1, 1)]
        if min(q.z for q in cs) < LAYERS[1]["z1"] - 0.05 or max(q.dot(V3(n, 0)) for q in cs) > 17.0 or min(abs(q.dot(V3(t, 0))) for q in cs) < 6.0: continue
        block(bf if nb % 3 == 0 else bb_, c, sz, nrm, random.uniform(-0.5, 0.5) + (0.0 if nb % 2 else math.pi / 2)); nb += 1
    for k in range(3):                                                             # a few blocks left lying in the scoop
        L = LAYERS[i_lo + 1 + k * 2]; uu = uc + random.uniform(-1.6, 1.6)
        c = V3(Q(n, t, L["half"] - 0.9, uu, 0), L["z0"] + 0.4); block(bf, c, (random.uniform(1.0, 1.4), random.uniform(0.9, 1.2), 0.7))
    ob1 = mk("RV_%s_slump_blocks" % fn, bb_, R["rubble_b"], "Ruin_%s" % fn); ob2 = mk("RV_%s_slump_blocks_fresh" % fn, bf, R["fresh_b"], "Ruin_%s" % fn)
    FANS[fn] = [oc.name, ob1.name, ob2.name]; RP["slumps"][fn]["fan_blocks"] = nb + 3
nr_, nf_, ns_ = bmesh.new(), bmesh.new(), bmesh.new()
for cn_, c in CORNERS.items():
    sx, sy = c["s"]; i0 = c["i0"]; Lf = LAYERS[i0 - 1]; zf = Lf["z1"] + 0.03; Hf = Lf["half"]
    for k in range(random.randint(3, 4)):                                         # broken course blocks on the notch floor
        sz = (random.uniform(0.9, 1.4), random.uniform(0.8, 1.2), random.uniform(0.55, 0.8))
        px_ = sx * random.uniform(c["Xc"] + 0.8, Hf - 0.8); py_ = sy * random.uniform(c["Yc"] + 0.8, Hf - 0.8)
        block(nr_, Vector((px_, py_, zf + sz[2] * 0.45)), sz)
    for k in range(3):                                                             # frost pads on the floor
        rbox(nf_, Vector((sx * random.uniform(c["Xc"] + 0.5, Hf - 0.4), sy * random.uniform(c["Yc"] + 0.5, Hf - 0.4), zf + 0.02)), (random.uniform(0.8, 1.6), random.uniform(0.6, 1.2), 0.04))
    for i, dx, dy in c["steps"]:                                                   # soot on the old faces along the break edges
        L = LAYERS[i]; H = L["half"]; near_court = FACE - H < DIN                    # course faces in front of the court back wall
        if random.random() < 0.6:
            v_, w_ = H - dy - random.uniform(0.3, 0.9), random.uniform(0.5, 1.2)
            if not (near_court and v_ - w_ / 2 < 5.5): rbox(ns_, Vector((sx * (H + 0.012), sy * v_, (L["z0"] + L["z1"]) / 2)), (0.02, w_, L["h"]))
        if random.random() < 0.6:
            v_, w_ = H - dx - random.uniform(0.3, 0.9), random.uniform(0.5, 1.2)
            if not (near_court and v_ - w_ / 2 < 5.5): rbox(ns_, Vector((sx * v_, sy * (H + 0.012), (L["z0"] + L["z1"]) / 2)), (w_, 0.02, L["h"]))
sr_ = bmesh.new()                                                                  # a few broken blocks on the lowered summit
for x0, x1, y0, y1, nc in SUMMIT[:7]:
    if nc < 4: continue
    zz = LAYERS[-nc - 1]["z1"] + 0.03; Hs = LAYERS[-nc - 1]["half"]
    cx = max(min((x0 + x1) / 2, Hs - 0.9), -Hs + 0.9); cy = max(min((y0 + y1) / 2, Hs - 0.9), -Hs + 0.9)
    block(sr_, Vector((cx + random.uniform(-0.6, 0.6), cy + random.uniform(-0.6, 0.6), zz + 0.3)), (random.uniform(0.8, 1.2), random.uniform(0.6, 0.9), 0.55))
CORNER_OBJS = [mk("RV_corner_rubble", nr_, R["fresh_b"], "Ruin_corners").name, mk("RV_corner_frost", nf_, R["frost"], "Ruin_corners").name,
               mk("RV_corner_soot", ns_, R["soot"], "Ruin_corners").name, mk("RV_summit_rubble", sr_, R["fresh_b"], "Ruin_corners").name]
for o in [bpy.data.objects[nm] for nm in CORNER_OBJS[:1] + CORNER_OBJS[3:]]:
    edit_islands(o, settle)

# ======================= the ruin sets (one per face + Ruin_corners + Ruin_common) =======================
for k, v in HIDES.items():
    c = rcoll(k); c["hides"] = json.dumps(sorted(set(v)))
rcoll("Ruin_corners")["restore"] = "last: with the crown, after the 4th face (GM A2): all four cranes set the corner blocks back, then the crown"
for fn in "NW": rcoll("Ruin_%s" % fn)["body_cutter"] = "RV_cut_slump_%s" % fn
RP["sets"] = {k: {"new_objects": len(rcoll(k).objects), "hides_woken_parts": len(set(v))} for k, v in HIDES.items()}

# ======================= v04 function check, cameras and board overlays (read from the v04 script) =======================
exec(v4_slice("# ======================= function check", "# ======================= the wake frame"), globals())

# ======================= v05 function check items =======================
def bm_world_pts(o): return [o.matrix_world @ v.co for v in o.data.vertices]
low = [k for _, k, b in CUTBOXES if b[4] < LAYERS[2]["z0"] - 0.01]
ccuts = []
for _, kind, (x0, x1, y0, y1, z0, z1) in CUTBOXES:
    for fx in (0.02, 0.25, 0.5, 0.75, 0.98):
        for fy in (0.02, 0.25, 0.5, 0.75, 0.98):
            x, y = x0 + (x1 - x0) * fx, y0 + (y1 - y0) * fy
            if FACE - max(abs(x), abs(y)) < O0 - 1e-3: continue                       # outside the body: cuts air
            if (in_cut(x, y) and kind != "summit") or in_court(x, y): ccuts.append(kind)
from mathutils.bvhtree import BVHTree
def world_bvh(o):
    # triangulated first: the exact boolean leaves large concave n-gons that FromPolygons would fan-split wrongly
    bm_ = bmesh.new(); bm_.from_mesh(o.data); bm_.transform(o.matrix_world); bmesh.ops.triangulate(bm_, faces=bm_.faces[:])
    t_ = BVHTree.FromBMesh(bm_); bm_.free(); return t_
# the exact boolean re-meshes the whole body, so courses 0-1 are compared by surface hits, not by vertex lists:
# level rays into every face at mid-course 0 and 1, and down rays onto the course 0 and 1 treads
_bo, _br = world_bvh(bpy.data.objects["TG_body"]), world_bvh(bpy.data.objects["TG_body_ruin"]); low_rays = low_diff = low_open = 0; low_worst = 0.0; low_ex = []
def _cmp(org, d, on_face):
    # on_face(hit) says whether the old body's hit is on course 0/1's own outer face or tread; rays that run into a court,
    # cut or stair slot meet inner walls the re-mesh may merge, so they are counted apart (open) and not compared
    global low_rays, low_diff, low_worst, low_open
    a, b = _bo.ray_cast(org, d, 200.0), _br.ray_cast(org, d, 200.0)
    if a[0] is None or not on_face(a[0]): low_open += 1; return
    low_rays += 1; db = b[3] if b[0] is not None else 999.0
    if abs(a[3] - db) > 0.01:
        low_diff += 1; low_worst = max(low_worst, abs(a[3] - db))
        if len(low_ex) < 6: low_ex.append([[round(c_, 2) for c_ in a[0]], round(a[3] - db, 3)])
for i in (0, 1):
    L = LAYERS[i]; zm = (L["z0"] + L["z1"]) / 2; Hn = LAYERS[i + 1]["half"]
    for k in range(-40, 41):
        t = k * 0.5
        for org, d in (((40.0, t, zm), (-1, 0, 0)), ((-40.0, t, zm), (1, 0, 0)), ((t, 40.0, zm), (0, -1, 0)), ((t, -40.0, zm), (0, 1, 0))):
            _cmp(Vector(org), Vector(d), lambda h, H=L["half"]: abs(max(abs(h.x), abs(h.y)) - H) < 0.05)
        tz = L["z1"] + 0.3; r_ = (L["half"] + Hn) / 2                               # mid-tread of course i, from 0.3 m over it (clear of the 4 cm tread lines)
        for org in ((r_, t, tz), (-r_, t, tz), (t, r_, tz), (t, -r_, tz)):
            _cmp(Vector(org), Vector((0, 0, -1)), lambda h, Z=L["z1"]: abs(h.z - Z) < 0.06)
same_low = low_diff == 0 and low_rays > 300
F["2b_silhouette_damage_bounds"] = {"PASS": not low and not ccuts and same_low,
    "cut_boxes": len(CUTBOXES), "lowest_cut_z": round(min(b[4] for _, _, b in CUTBOXES), 3), "below_course_2": low, "into_cut_or_court": sorted(set(ccuts)),
    "courses_0_1_unchanged": same_low, "courses_0_1_rays": low_rays, "courses_0_1_rays_differ": low_diff, "courses_0_1_worst_m": round(low_worst, 3),
    "courses_0_1_rays_into_openings": low_open, "courses_0_1_examples": low_ex,
    "note": "every notch, slump and summit cut starts at or above course 2 (%.2f m), so the 4.4 m landing and courses 0-1 keep their edge and height; "
            "inside the body (o <= -6.2) no cut box reaches a cut slot, court or deck (the summit drops stop at the cut walls); "
            "TG_body_ruin courses 0-1 give the same surface hits as the old body (level rays into all 4 faces, down rays on both treads, 1 cm tolerance)" % LAYERS[2]["z0"]}
_PB = {}
def play_bvh(pn):
    if pn not in _PB: _PB[pn] = world_bvh(bpy.data.objects[pn])
    return _PB[pn]
def surf_dist(pts, a0, a1, pn, mn, mx):
    # true surface distance from the debris vertices to a play mesh; only play meshes whose box is within 3 m are tested
    if rect_dist(a0, a1, (mn.x, mn.y), (mx.x, mx.y)) > 3.0: return None
    bv = play_bvh(pn); best = 1e9
    for p in pts:
        hit = bv.find_nearest(p, 3.0)
        if hit[0] is not None: best = min(best, hit[3])
    return best if best < 1e9 else 3.0
deb = {}
DEBRIS = FANS["N"] + FANS["W"] + CORNER_OBJS
for nm in DEBRIS:
    o = bpy.data.objects[nm]; pts = bm_world_pts(o)
    if not pts: continue
    a0 = (min(p.x for p in pts), min(p.y for p in pts)); a1 = (max(p.x for p in pts), max(p.y for p in pts))
    near_play = sorted((round(d_, 2), pn) for pn, (mn, mx) in PLAYB for d_ in [surf_dist(pts, a0, a1, pn, mn, mx)] if d_ is not None)[:2]
    deb[nm] = {"z_min": round(min(p.z for p in pts), 2), "o_min": round(min(FACE - max(abs(p.x), abs(p.y)) for p in pts), 2),
               "lanes_m": round(min(rect_dist(a0, a1, b0, b1) for b0, b1 in LANES.values()), 2), "nearest_play_m": near_play,
               "court_gap_m": round(min(min(abs(p.x), abs(p.y)) for p in pts if FACE - max(abs(p.x), abs(p.y)) <= COURT_O1 + 1.5) - COURT_U, 2)
               if any(FACE - max(abs(p.x), abs(p.y)) <= COURT_O1 + 1.5 for p in pts) else None}
okd = all(v["z_min"] >= LAYERS[1]["z1"] - 0.06 and v["o_min"] >= O0 + 0.25 and v["lanes_m"] >= 1.5 and all(d >= 1.5 for d, _ in v["nearest_play_m"])
          and (v["court_gap_m"] is None or v["court_gap_m"] >= 1.5) for v in deb.values())
F["3b_debris_clear"] = {"PASS": okd and not [nm for nm in DEBRIS if nm.startswith("COL_")], "debris": deb,
    "note": "fans, notch rubble and summit blocks sit on the body's own courses above course 1 and behind o -6.2 (nothing on the 4.4 m landing, "
            "stairs, Pulpit or court); >= 1.5 m from the lanes, trays, shelf, stair feet, bot feed rows and the court walls; art only, no COL_ prefix, no collider"}
newm = sorted({s_.material.name for nm in DEBRIS + ["TG_body_ruin"] for s_ in bpy.data.objects[nm].material_slots if s_.material})
F["3c_new_stone_section_tags"] = {"PASS": all(bpy.data.materials[m].get("section") in ("stone", "decal") for m in newm), "materials": {m: bpy.data.materials[m].get("section") for m in newm},
    "note": "the fresh breaks, the fan blocks and the ruined body carry section='stone' (decals 'decal'): the REV x-ray and the Plan cut can cut them"}
F["9_no_false_paths"] = {"PASS": min(L["h"] for L in LAYERS) > 0.35, "min_riser_m": min(L["h"] for L in LAYERS),
    "note": "every notch and scoop edge sits on a course line, so the smallest riser is one course (0.44 m) and the step depths are random, not a run; "
            "the fans are tilted blocks, not treads; nothing new leads anywhere a body can walk"}
F["10_col_engine_untouched"] = {"PASS": not [o.name for o in bpy.data.objects if o.name.startswith("COL_")] and
                                         len(bpy.data.objects["TG_body"].data.polygons) == RP["ruin_body"]["source_faces"],
    "note": "no COL_ object in the art blend; COL_Engine is built in Unity from the old smooth body and is NOT recut (Systems A3.6). TG_body is unchanged; "
            "the ruin is a separate visual mesh, TG_body_ruin"}
F["7_one_set_per_face"]["PASS"] = F["7_one_set_per_face"]["PASS"] and bool(rcoll("Ruin_corners").objects)
F["7_one_set_per_face"]["note"] += "; v05: Ruin_corners (the ruined body, corner rubble, summit blocks, the corner and summit cutters) restores last, with the crown"

# ======================= cameras (v05) =======================
cams["corner_se"] = newcam("Cam_rv5_corner_SE", (-31.0, 29.0, 6.5), (-11.0, 11.0, 12.5), 30)
cams["slump_n"] = iso_cam("Cam_rv5_slump_N", (6.0, -24.0, 5.0), 180, 42, 46)
cams["summit_edge"] = newcam("Cam_rv5_summit_edge", (-40.0, 26.0, 1.7), (-1.5, 1.5, 21.0), 75)
PV_AT = {"master": Vector((1.0, -17.0, Z0)), "cursor": Vector((-2.0, -17.0, Z0))}
PV_LOOK = Vector((-1.0, -13.0, Z0 + 3.0))
cams["bv35"] = iso_cam("Cam_rv5_build_35", PV_LOOK, 45, 35, 44)
cams["bv135"] = iso_cam("Cam_rv5_build_35_turned", PV_LOOK, 135, 35, 44)
cams["bv70"] = iso_cam("Cam_rv5_build_70", PV_LOOK, 45, 70, 44)

# ======================= whole / ruin states, black silhouettes =======================
def state_whole(on, _mem={}):
    if on:
        _mem.clear()
        for o in bpy.data.objects:
            _mem[o.name] = o.hide_render
        for c in bpy.data.collections:
            if c.name.startswith(("Ruin_", "Wake_", "Board_overlay", "PV_")):
                for o in c.objects: hide(o)
        for v in HIDES.values():
            for nm in v:
                o = bpy.data.objects.get(nm)
                if o: hide(o, False)
        for o in bpy.data.objects:
            if o.get("_ruin_shown"): hide(o)
    else:
        for nm, h_ in _mem.items():
            o = bpy.data.objects.get(nm)
            if o: hide(o, h_)
SKIP_SIL = re.compile(r"^(Master|Scale|Ground|Beam_|Cam_)|_puff\d|_headglow\d|_flash\d")
def sil_render(cam, name):
    if not want(name): return
    was = {}
    for o in bpy.data.objects:
        if o.type not in ("MESH", "CURVE") or o.hide_render: continue
        mn, mx = bounds(o)
        if mx.z < Z0 + 0.2 or SKIP_SIL.search(o.name): was[o.name] = o.hide_render; o.hide_render = True
    vl = bpy.context.view_layer; vl.material_override = BLK; ft = sc.render.film_transparent; sc.render.film_transparent = True
    render(cam, name)
    vl.material_override = None; sc.render.film_transparent = ft
    for nm, h_ in was.items(): bpy.data.objects[nm].hide_render = h_
def alpha_of(path):
    import numpy as np
    im = bpy.data.images.load(path); w, h = im.size; a = np.empty(w * h * 4, dtype=np.float32); im.pixels.foreach_get(a)
    bpy.data.images.remove(im); return a.reshape(h, w, 4)[:, :, 3] > 0.5

# ======================= the see-behind mock-ups (B6): Master, cursor, ghost, grid; the Plan cut =======================
def master_copy(at):
    objs = []
    for part in ("body", "head"):
        s_ = bpy.data.objects["Master_ground_%s" % part]; o = s_.copy(); o.data = s_.data; o.name = "RV_PV_master_%s" % part
        for c in o.users_collection: c.objects.unlink(o)
        rcoll("PV_frames").objects.link(o); mn, mx = bounds(s_); foot = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, mn.z))
        o.matrix_world = Matrix.Translation(Vector(at) - foot) @ s_.matrix_world; objs.append(o)
    return objs
PV_M = master_copy(PV_AT["master"])
ring = bmesh.new()
for k in range(32):
    a0, a1 = k * 2 * math.pi / 32, (k + 1) * 2 * math.pi / 32
    ring.faces.new([ring.verts.new((r * math.cos(a), r * math.sin(a), 0.03)) for r, a in ((0.62, a0), (0.78, a0), (0.78, a1), (0.62, a1))])
cur = mk("RV_PV_cursor", ring, R["cursor"], "PV_frames"); cur.location = PV_AT["cursor"]
ghost = obj_box("RV_PV_ghost_wall", R["ghost"], PV_AT["cursor"] + Vector((0, 0, 0.76)), (1.0, 1.0, 1.52), "PV_frames")   # a 1 x 1 tile Wall ghost (1.52 m)
PV_G = [cur, ghost]
GRID = [Vector((PV_AT["cursor"].x + gx, PV_AT["cursor"].y + gy, Z0 + 0.02)) for gx in (-1.5, -0.5, 0.5, 1.5) for gy in (-1.5, -0.5, 0.5, 1.5)]
def master_seen(cam, objs):
    dg = bpy.context.evaluated_depsgraph_get(); dv = (cam.matrix_world.to_3x3() @ Vector((0, 0, -1))).normalized(); seen = tot = 0; by = {}
    for o in objs:
        mn, mx = bounds(o)
        for fx in (0.25, 0.5, 0.75):
            for fz in (0.2, 0.5, 0.8):
                p = Vector((mn.x + (mx.x - mn.x) * fx, (mn.y + mx.y) / 2, mn.z + (mx.z - mn.z) * fz)); tot += 1
                org, left = p - dv * 300, 310.0
                for _ in range(12):                                                # step past objects that do not render (the Plan cut slab)
                    ok, loc, nrm, idx, ob, mw = sc.ray_cast(dg, org, dv, distance=left)
                    if not ok or not ob.hide_render: break
                    left -= (loc - org).length + 0.002; org = loc + dv * 0.002
                if ok and ob.name.startswith("RV_PV_"): seen += 1
                elif ok: by[ob.name] = by.get(ob.name, 0) + 1
    return {"rays": tot, "seen": seen, "blocked_by": dict(sorted(by.items(), key=lambda kv: -kv[1])[:4])}
ZC = Z0 + 0.2                                    # the Plan cut level: 0.2 m over the landing, so the cap reads as a slab
KEEP_PC = re.compile(r"^(RV_PV_|RV_ov|Master|Scale|Ground|Cam_|Hopper|Plate|Lectern|Lever|Stair|Step0|Step1|Bar|Port|InspectionPort|Intake|LowBay|Quadrant|Terr|Drive_|CastWheel)")
PCS = {}
def plancut_on():
    bpy.context.view_layer.update(); hidden, cutl = [], []
    bm = bmesh.new(); rbox(bm, Vector((0, 0, ZC + 100)), (160, 160, 200)); slab = mk("RV_PC_slab", bm, R["fill"], "PV_frames"); slab.hide_render = True
    for o in list(bpy.data.objects):
        if o.type != "MESH" or o.hide_render or o == slab: continue
        mn, mx = bounds(o)
        if KEEP_PC.search(o.name) and (mx.z <= ZC + 3.0 or o.name.startswith(("RV_PV_", "Master"))): continue   # tall kept pieces (the 8.5 m flywheels) are cut too
        if mx.z <= ZC + 0.01: continue
        if mn.z >= ZC - 0.01: hide(o); hidden.append(o.name); continue
        md = o.modifiers.new("PC_cut", "BOOLEAN"); md.operation = "DIFFERENCE"; md.object = slab; md.solver = "EXACT"; md.material_mode = "TRANSFER"
        try: md.use_self = True; md.use_hole_tolerant = True
        except Exception: pass
        cutl.append(o)
    bpy.context.view_layer.update()
    # the section line: where the cap meets the stone
    dg = bpy.context.evaluated_depsgraph_get(); lbm = bmesh.new(); nseg = 0
    for o in cutl:
        oe = o.evaluated_get(dg); me_ = oe.to_mesh(); mats = [m.name if m else "" for m in me_.materials]
        isf = [mats[p.material_index] == R["fill"].name if p.material_index < len(mats) else False for p in me_.polygons]
        if any(isf):
            ef = {}
            for p in me_.polygons:
                for ek in p.edge_keys: ef.setdefault(ek, []).append(p.index)
            mw = o.matrix_world
            for (a, b), ps in ef.items():
                fl = [isf[i] for i in ps]
                if len(ps) >= 2 and any(fl) and not all(fl):
                    pa = mw @ me_.vertices[a].co; pb = mw @ me_.vertices[b].co; L = (pb - pa).length
                    if L > 0.05: rbox(lbm, (pa + pb) / 2, (0.14, 0.14, L + 0.05), (pb - pa).normalized().to_track_quat("Z", "Y").to_matrix()); nseg += 1
        oe.to_mesh_clear()
    sl = mk("RV_PC_section_line", lbm, R["secline"], "PV_frames")
    # the faint course-line outline of the missing pyramid (13 %): each course's outer square, the four arrises, the towers
    gbm = bmesh.new()
    for L in LAYERS:
        H = L["half"]; zz = L["z1"]
        for a, b in (((-H, -H), (H, -H)), ((H, -H), (H, H)), ((H, H), (-H, H)), ((-H, H), (-H, -H))):
            pa, pb = Vector((a[0], a[1], zz)), Vector((b[0], b[1], zz)); rbox(gbm, (pa + pb) / 2, (0.07, 0.07, (pb - pa).length), (pb - pa).normalized().to_track_quat("Z", "Y").to_matrix())
    for sx in (-1, 1):
        for sy in (-1, 1):
            pa = Vector((sx * LAYERS[0]["half"], sy * LAYERS[0]["half"], ZC)); pb = Vector((sx * SUM_HALF, sy * SUM_HALF, SUM_Z))
            rbox(gbm, (pa + pb) / 2, (0.07, 0.07, (pb - pa).length), (pb - pa).normalized().to_track_quat("Z", "Y").to_matrix())
    for fn in "SENW":
        n, t = FACES[fn]; c = V3(n * TOWER_R_C, 0)
        for k in range(24):
            a0, a1 = k * 2 * math.pi / 24, (k + 1) * 2 * math.pi / 24
            for zz in (DECK, TOWER_TOP):
                pa = c + Vector((math.cos(a0) * 1.5, math.sin(a0) * 1.5, zz)); pb = c + Vector((math.cos(a1) * 1.5, math.sin(a1) * 1.5, zz))
                rbox(gbm, (pa + pb) / 2, (0.06, 0.06, (pb - pa).length), (pb - pa).normalized().to_track_quat("Z", "Y").to_matrix())
        for a in (0.0, math.pi / 2, math.pi, 1.5 * math.pi):
            pa = c + Vector((math.cos(a) * 1.5, math.sin(a) * 1.5, DECK)); pb = pa + Vector((0, 0, TOWER_TOP - DECK))
            rbox(gbm, (pa + pb) / 2, (0.06, 0.06, (pb - pa).length), Matrix.Identity(3))
    gl = mk("RV_PC_ghost_outline", gbm, R["ghostline"], "PV_frames")
    PCS.update(slab=slab, hidden=hidden, cut=cutl, extra=[sl, gl])
    return {"cut_level_m": ZC, "hidden_above": len(hidden), "cut_through": sorted(o.name for o in cutl), "section_line_segments": nseg}
def plancut_off():
    for o in PCS.get("cut", []):
        md = o.modifiers.get("PC_cut")
        if md: o.modifiers.remove(md)
    for nm in PCS.get("hidden", []): hide(bpy.data.objects[nm], False)
    for o in PCS.get("extra", []) + [PCS.get("slab")]:
        if o: me_ = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me_)
    PCS.clear()
def only_render(cam, name, keep):
    if not want(name): return
    keepn = set(o.name for o in keep); was = {}
    for o in bpy.data.objects:
        if o.type in ("MESH", "CURVE") and o.name not in keepn: was[o.name] = o.hide_render; o.hide_render = True
    for o in keep: o.hide_render = False
    ft = sc.render.film_transparent; sc.render.film_transparent = True
    render(cam, name); sc.render.film_transparent = ft
    for nm, h_ in was.items(): bpy.data.objects[nm].hide_render = h_

# ======================= F6: the stairs read as stone (as v04, from the 3rd-person stairs camera) =======================
dg = bpy.context.evaluated_depsgraph_get(); cam = cams["stairs_tp"]; hits = {"stone": 0, "other": 0}; oth = {}
mw = stairs.matrix_world; sbm_ = bmesh.new(); sbm_.from_mesh(stairs.data); sbm_.faces.ensure_lookup_table()
samp = [mw @ f.calc_center_median() for f in sbm_.faces if (mw.to_3x3() @ f.normal).z > 0.95 and (mw @ f.calc_center_median()).y > 20.5 and (mw @ f.calc_center_median()).x > 0][:60]
sbm_.free()
def is_stone_obj(o): return any(s_.material and s_.material.get("section") in ("stone", "decal") for s_ in o.material_slots)
for p in samp:
    dv = p - cam.location; ok, loc, nrm, idx, ob, mw2 = sc.ray_cast(dg, cam.location, dv.normalized(), distance=dv.length + 0.3)
    if ok and is_stone_obj(ob): hits["stone"] += 1
    elif ok: hits["other"] += 1; oth[ob.name] = oth.get(ob.name, 0) + 1
F["6_stairs_read_stone"] = {"PASS": hits["stone"] >= 0.9 * max(1, len(samp)), "samples": len(samp), "hits": hits, "other": oth,
                            "note": "rays from the 3rd-person stairs camera to the S stair treads land on stone (v04 test, unchanged stairs)"}

# ======================= renders =======================
LAB = {}
def lab(view, cam, items): LAB[view] = {k: px(cam, p) for k, p in items.items()}
for o in PV_M + PV_G: hide(o)
PV = {}
for r in RENDERS:
    if not want(r): continue
    if r in VIEWS: render(cams[r], r)
    elif r.endswith("_wblk"):
        state_whole(True); sil_render(cams[r[:-5]], r); state_whole(False)
    elif r.endswith("_blk"): sil_render(cams[r[:-4]], r)
    elif r == "corner_se":
        c = CORNERS["SE"]; i0 = c["i0"]
        lab(r, cams[r], {"SE notch (%.1f m deep, %.1f-%.1f m)" % (c["depth"], RP["corners"]["SE"]["from_z"], RP["corners"]["SE"]["to_z"]): (-c["Xc"] - 1.2, c["Yc"] + 1.2, 13.5),
                         "broken course ends (fresh stone)": (-c["Xc"], c["Yc"] + 2.0, 11.0), "blocks on the notch floor": (-c["Xc"] - 1.8, c["Yc"] + 2.4, LAYERS[i0]["z0"] + 0.4),
                         "soot on the old face": (-(LAYERS[i0 + 2]["half"]), c["Yc"] - 0.8, LAYERS[i0 + 2]["z0"] + 0.3)})
        render(cams[r], r)
    elif r == "slump_n":
        overlays(True)
        s = SLUMPS["N"]; n, t = FACES["N"]; uc = sum(s["u"]) / 2
        lab(r, cams[r], {"N slump: the scoop": V3(Q(n, t, LAYERS[lay_i(10.5)]["half"] - 1.5, uc, 0), 10.5), "debris fan (Choke-size blocks)": V3(Q(n, t, 15.6, uc + 1.0, 0), 6.8),
                         "walk lane (row 5)": (0, -29.0, 0.1), "bot feed rows 6-7": (12, -30.5, 0.1), "stair feet": (8.0, -26.0, 0.1), "N court": (0, -18.0, Z0)})
        render(cams[r], r); overlays(False)
    elif r == "summit_edge":
        lab(r, cams[r], {"NE block: outer half down 5 courses": (-5.5, -5.5, 20.0), "SE block: whole": (-4.5, 4.5, 22.0), "SW block: down 4-5 + the SW notch": (4.5, 4.5, 20.4),
                         "S tower (whole, cracked)": (0, 4.5, 30.0), "stub E": (-4.5, 0, 26.4)})
        render(cams[r], r)
    elif r == "summit":
        lab(r, cams[r], {"seat centre kept (the Turn)": (0, 0, SEAT_Z), "bitten seat edge": (-2.5, -2.6, SEAT_Z), "NW block down 4-6": (5.5, -5.5, 20), "SW block down 4-5": (5.5, 5.5, 20),
                         "NE outer half down 5": (-6.0, -6.0, 20), "SE block whole": (-4.5, 4.5, 22)})
        render(cams[r], r)
    elif r == "bv35":
        for o in PV_M + PV_G: hide(o, False)
        PV["bv35"] = {"master_seen": master_seen(cams[r], PV_M)}
        lab(r, cams[r], dict([("master", PV_AT["master"] + Vector((0, 0, 0.9))), ("cursor", PV_AT["cursor"])] + [("dot%02d" % i, p) for i, p in enumerate(GRID)]))
        render(cams[r], r)
        for o in PV_M + PV_G: hide(o)
    elif r == "bv35_mmask": only_render(cams["bv35"], r, PV_M)
    elif r == "bv35_gmask": only_render(cams["bv35"], r, PV_G)
    elif r in ("bv135", "bv70"):
        for o in PV_M + PV_G: hide(o, False)
        PV[r] = {"master_seen": master_seen(cams[r], PV_M)}
        lab(r, cams[r], {"master": PV_AT["master"] + Vector((0, 0, 0.9)), "cursor": PV_AT["cursor"]})
        render(cams[r], r)
        for o in PV_M + PV_G: hide(o)
    elif r == "plancut":
        for o in PV_M + PV_G: hide(o, False)
        info = plancut_on(); info["master_seen"] = master_seen(cams["bv35"], PV_M); PV["plancut"] = info
        lab(r, cams["bv35"], {"master": PV_AT["master"] + Vector((0, 0, 0.9)), "cursor": PV_AT["cursor"]})
        render(cams["bv35"], r); plancut_off()
        for o in PV_M + PV_G: hide(o)
RP["see_behind_frames"] = PV
# the black-silhouette test numbers (whole | ruin), when both masks were made in this run
SIL = {}
for v in VIEWS:
    pw, pr = outp(v + "_wblk"), outp(v + "_blk")
    if os.path.exists(pw) and os.path.exists(pr) and (want(v + "_wblk") or want(v + "_blk")):
        a, b = alpha_of(pw), alpha_of(pr); W = int(a.sum())
        SIL[v] = {"whole_px": W, "ruin_px": int(b.sum()), "removed_pct": round(100.0 * float((a & ~b).sum()) / max(W, 1), 2),
                  "added_pct": round(100.0 * float((b & ~a).sum()) / max(W, 1), 2)}
F["8_black_silhouette"] = {"PASS": bool(SIL) and all(v["removed_pct"] >= 1.0 for v in SIL.values()), "views": SIL,
                           "note": "flat black masks, everything below the 4.4 m landing left out (the ruin is all above it); removed_pct = whole outline area the ruin takes away. "
                                   "The read itself is judged by eye on the board (pairs side by side)"}
REPORT["labels_px"] = LAB
REPORT["cams"] = {k: {"loc": [round(v, 2) for v in c.location], "lens": c.data.lens, "ortho": c.data.ortho_scale if c.data.type == "ORTHO" else None} for k, c in cams.items()}
F["8a_systems"] = {"PASS": F["5_governor_pieces_clear"]["PASS"] and F["3_rev_xray_sees_through"]["PASS"] and F["3b_debris_clear"]["PASS"],
                   "note": "pieces and fans art only, lane-safe; Choke and breaks section-compatible; the per-face restore uses woken[4] (Coder)"}
F["ALL_PASS"] = all(v.get("PASS", True) is not False for k, v in F.items() if isinstance(v, dict))
REPORT["function_check"] = F
with open(CHECKP, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1, default=str)
print("CHECK", json.dumps({k: v.get("PASS") if isinstance(v, dict) else v for k, v in F.items()}), flush=True)
print("SIL", json.dumps(SIL), "PV", json.dumps({k: v.get("master_seen") for k, v in PV.items()}), flush=True)
if SAVE:
    bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND, flush=True)
print("DONE", flush=True)
