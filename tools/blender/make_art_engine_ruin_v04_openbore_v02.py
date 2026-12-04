"""Engine RUIN v04 on v03b "Open Bore" (Art), v02 of this build (GM round 1 fixes). Blockout, S0 cold look, Eevee.
v02 changes (GM round 1, NOT APPROVED -> 4 look fixes): the Choke is a packed wedge of big course-size blocks wall to wall (head 2 top and the
bent rocker poke out), the spill is 3-6 big blocks at the cut lips, the summit scatter fewer and bigger; the stairs carry rubble ON the flights
with worn dips and broken treads, stone-toned nosings; the wake frame is half cleared (upper cut clear, head 3 shows, lower Choke in place, one
big block in the air on a taut chain); the Heart view frames 1-2 use the build-view angle (iso 35 / 45) with the Master behind stone, a darker
fill and a heavier bronze section line, the outline only in frame 4. Tagging: TG_bronze is cast (rungs, valves, grates use it); only the
tower shafts get an object-linked stone copy (RV_tower_stone).
GM spec: reports/explore/GM - Engine ruin v04 spec.md (office/gm); Heart view look: GM - Heart view fade look v01.md + AMENDMENT 1 (9508563c).
The older draft make_art_engine_ruin_v04.py (on terraces v02) is parked and kept; this is a new build with its own names.

Run:  blender -b --factory-startup --python tools/blender/make_art_engine_ruin_v04_openbore_v02.py
      env RV_TESTDIR=<dir>  -> half-size renders to <dir>, no blend saved
      env RV_ONLY=a,b       -> only these renders

What it does:
- opens ART_EngineV03b_OpenBore_v03.blend (read only, never saved over) and reuses the v02 + v03b definitions (read from their scripts);
- builds the ruin as one set per face (Ruin_S / Ruin_E / Ruin_N / Ruin_W) plus Ruin_common (seat, Governor pieces, terraces, stairs);
  each face set also records the woken parts it hides (collection property "hides"), so a wake swaps one face at a time, in any order;
- S: the frozen engine (ice on the jackets, frost on the rockers, snow on the deck and heads, dark slots, no glow), the whole S tower cracked
  with a missing cap block, unlit;
- N / E / W: the Choke (rubble from the cut back at ~21 m sloping to head 2, head 1 clear, nothing in front of o -11 or below 4.4 m, a spill
  over the cut lips), a bent rocker on head 2, the tower broken to a jagged stub at 25-26.5 m with the cast rungs and lining standing above
  the break and the folded crane tip showing, the shutter gone;
- all four bridges sooted with burn rays; the body: 3 missing blocks per face, chipped tread edges, burn scars by the cut lips,
  the dot row dark, chipped summit corners;
- the Governor seat bare: the Turn carved, the 1-3-4-2 dots, burn rays; the 4 fallen Governor pieces at the NE / NW plaza corners,
  sunk, with impact craters, >= 1.5 m from the lanes, trays, shelf and stairs (art only, no collider: Systems 8a);
- terraces S0 (frozen, salt crust, pale-green coolant stains at the drains, the north frostiest); stairs A worn, broken treads, a rubble slope;
- every stone material is tagged section="stone" (Section-compatible), cast parts section="cast";
- function check (spec section 6, 1-7, and 8a) to JSON; board renders (spec section 7, 1-7);
- the HEART VIEW mock-up frames 1-4 (stone cut by a clean box along the camera -> Master line, dark rough cut-face fill, a thin
  dark-bronze section line, cast parts stay, the Master's builds never cut) + the stone / cast tag list (frame 5) in the JSON.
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
TESTDIR = os.environ.get("RV_TESTDIR", "")
ONLY = [s for s in os.environ.get("RV_ONLY", "").split(",") if s]
OUTD = TESTDIR or RD
BLEND = os.path.join(GBD, "ART_EngineRuinV04_OpenBore_v02.blend")
CHECKP = os.path.join(OUTD, "ART_EngineRuinV04_OpenBore_check_v02.json")
def outp(n): return os.path.join(OUTD, "ART_EngineRuinV04_OpenBore_%s_v02.png" % n)
RENDERS = ["far_s", "far_e", "plaza", "iso", "close_s", "close_e", "north_foot", "summit", "stairs_tp", "stairs_iso", "wake_e",
           "heart1", "heart2", "heart3", "heart4", "heart4_mask"]
def want(r): return not ONLY or r in ONLY
SAVE = not TESTDIR
if not TESTDIR:
    clash = [p for p in ([CHECKP, BLEND] + [outp(r) for r in RENDERS]) if os.path.exists(p)]
    if clash: raise SystemExit("REFUSE: exists: %s" % clash)
else:
    os.makedirs(TESTDIR, exist_ok=True)

bpy.ops.wm.open_mainfile(filepath=SRC_BLEND)
sc = bpy.context.scene
CUT_U = 3.0
_src = open(V02_SCRIPT, encoding="utf-8").read()
exec(compile(_src[_src.index("# ======================= the profile"):_src.index("# ======================= main")], V02_SCRIPT, "exec"), globals())
_src = open(V03B_SCRIPT, encoding="utf-8").read()
_a = _src.index("# ======================= v03b numbers"); _b = _src.index("# ======================= main", _a)
exec(compile(_src[_a:_b], V03B_SCRIPT, "exec"), globals())
build_mats(); mats_ob()
random.seed(404)
REPORT = {"ruin_v04_openbore_v02": {}}; RP = REPORT["ruin_v04_openbore_v02"]
S0 = snap()
FACES = {fn: (n, t) for fn, n, t in faces()}

# ======================= materials =======================
def mat(name, rgb, rough=0.9, metal=0.0, tag=None):
    m = principled(name, rgb, rough, metal)
    if tag: m["section"] = tag
    return m
def noisy(name, rgb_a, rgb_b, scale=3.0, rough=0.95, tag=None):
    m = bpy.data.materials.get(name)
    if not m:
        m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
        nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = scale; nz.inputs["Detail"].default_value = 6.0
        rp = N.new("ShaderNodeValToRGB"); rp.color_ramp.elements[0].color = (*rgb_a, 1); rp.color_ramp.elements[1].color = (*rgb_b, 1)
        L.new(nz.outputs["Fac"], rp.inputs["Fac"]); L.new(rp.outputs["Color"], b.inputs["Base Color"]); b.inputs["Roughness"].default_value = rough
        bp = N.new("ShaderNodeBump"); bp.inputs["Strength"].default_value = 0.35; L.new(nz.outputs["Fac"], bp.inputs["Height"]); L.new(bp.outputs["Normal"], b.inputs["Normal"])
    if tag: m["section"] = tag
    return m
R = {
    "rubble": noisy("RV_rubble_stone", (0.20, 0.19, 0.175), (0.36, 0.34, 0.31), 2.5, tag="stone"),
    "rubble_b": noisy("RV_rubble_block", (0.26, 0.245, 0.225), (0.40, 0.375, 0.345), 1.2, tag="stone"),
    "snow": mat("RV_snow", (0.86, 0.88, 0.91), 0.75, tag="decal"),
    "frost": mat("RV_frost", (0.70, 0.76, 0.82), 0.55, tag="decal"),
    "ice": mat("RV_ice", (0.52, 0.66, 0.76), 0.12, tag="cast_coat"),
    "soot": mat("RV_soot", (0.028, 0.025, 0.023), 1.0, tag="decal"),
    "hole": mat("RV_missing_block", (0.012, 0.011, 0.010), 1.0, tag="stone"),
    "bridge": mat("RV_bridge_soot", (0.13, 0.095, 0.06), 0.72, 0.6, tag="cast"),
    "wreck": noisy("RV_gov_wreck", (0.06, 0.048, 0.036), (0.16, 0.12, 0.08), 4.0, rough=0.6, tag="cast"),
    "carve": mat("RV_carve", (0.035, 0.03, 0.028), 1.0, tag="decal"),
    "green": mat("RV_coolant_stain", (0.47, 0.62, 0.50), 0.85, tag="decal"),
    "dotdark": mat("RV_dot_dark", (0.05, 0.045, 0.04), 0.9, tag="decal"),
    "fill": noisy("RV_heart_cutfill", (0.018, 0.016, 0.015), (0.045, 0.040, 0.036), 6.0, rough=1.0, tag="fill"),   # v02: clearly darker than the stone
    "worn": mat("RV_stair_worn_dip", (0.17, 0.155, 0.14), 0.98, tag="decal"),
    "secline": mat("RV_heart_secline", (0.42, 0.26, 0.10), 0.45, 0.8, tag="ui"),   # v02: a visible bronze
    "cursor": mat("RV_heart_cursor", (0.95, 0.80, 0.25), 0.6, tag="ui"),
    "lane": mat("RV_overlay_lane", (0.95, 0.80, 0.25), 1.0, tag="ui"),
    "tray": mat("RV_overlay_tray", (0.30, 0.75, 1.0), 1.0, tag="ui"),
    "stair": mat("RV_overlay_stair", (0.40, 0.95, 0.45), 1.0, tag="ui"),
    "keep": mat("RV_overlay_keepout", (0.95, 0.35, 0.30), 1.0, tag="ui"),
}
STONE_MATS = ("TG_comp", "TG_pow", "TG_exh", "TG_tread", "TG_courtwall", "OB_deck_stone", "OB_cut_joint", "TR_stone", "TR_stairstone", "TR_fin", "TR_finroot",
              "TR_nosing", "TR_cut", "TG_step")   # v02: TG_bronze is NOT here (rungs, valves, grates use it); the tower shafts get RV_tower_stone
for m in bpy.data.materials:
    if m.name.startswith(STONE_MATS) and not m.name.startswith("TG_bronze_dark"): m["section"] = "stone"
    elif m.name.startswith("SA_worn"): m["section"] = "decal"   # worn marks painted on the stone stairs
    elif "section" not in m.keys(): m["section"] = "cast"
TOWER_STONE = bpy.data.materials["TG_bronze"].copy(); TOWER_STONE.name = "RV_tower_stone"; TOWER_STONE["section"] = "stone"
def tower_stone(o):
    for s_ in o.material_slots:
        if s_.material and s_.material.name == "TG_bronze": s_.link = "OBJECT"; s_.material = TOWER_STONE
for o in bpy.data.objects:
    if o.type == "MESH" and re.match(r"TG_tower_[SENW]_half[AB]$", o.name): tower_stone(o)
# stairs: the nosings in a stone tone (GM: no steel look)
_n = bpy.data.materials.get("TR_nosing")
if _n and _n.use_nodes:
    _b = _n.node_tree.nodes.get("Principled BSDF"); _b.inputs["Base Color"].default_value = (0.42, 0.39, 0.35, 1); _b.inputs["Metallic"].default_value = 0.0; _b.inputs["Roughness"].default_value = 0.93
RP["section_tags"] = {k: sorted(m.name for m in bpy.data.materials if m.get("section") == k and m.users)
                      for k in ("stone", "cast", "cast_coat", "decal", "fill", "ui")}

# ======================= helpers =======================
def rcoll(name):
    c = bpy.data.collections.get(name)
    if not c: c = bpy.data.collections.new(name); sc.collection.children.link(c)
    return c
for k in ("Ruin_S", "Ruin_E", "Ruin_N", "Ruin_W", "Ruin_common", "Wake_E", "Heart_view", "Board_overlay"): rcoll(k)
HIDES = {k: [] for k in ("Ruin_S", "Ruin_E", "Ruin_N", "Ruin_W", "Ruin_common")}
def ruin_hide(o, setname):
    if o is None or o.hide_render: return
    hide(o); HIDES[setname].append(o.name)
def rbox(bm, c, s, R3=None):
    """a box into bm: centre c, size s, optional 3x3 rotation"""
    R3 = R3 or Matrix.Identity(3); c = Vector(c); hx, hy, hz = s[0] / 2, s[1] / 2, s[2] / 2
    vs = [bm.verts.new(c + R3 @ Vector((x, y, zz))) for x in (-hx, hx) for y in (-hy, hy) for zz in (-hz, hz)]
    for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in f])
def jit(a=0.35): return Matrix.Rotation(random.uniform(-a, a), 3, "X") @ Matrix.Rotation(random.uniform(-a, a), 3, "Y") @ Matrix.Rotation(random.uniform(-math.pi, math.pi), 3, "Z")
def mk(name, bm, m, cname): return mesh_obj(name, bm, [m], cname)
def obj_box(name, m, c, s, cname, R3=None):
    bm = bmesh.new(); rbox(bm, c, s, R3); return mk(name, bm, m, cname)
def V3(v2, zz): return Vector((v2.x, v2.y, zz))
def ray_down(x, y, z_from=60.0, skip=("RV_", "Master", "Scale")):
    dg = bpy.context.evaluated_depsgraph_get(); org = Vector((x, y, z_from))
    for _ in range(12):
        ok, loc, nrm, idx, ob, mw = sc.ray_cast(dg, org, Vector((0, 0, -1)), distance=200)
        if not ok: return None
        if ob.hide_render or ob.name.startswith(skip): org = loc - Vector((0, 0, 0.01)); continue
        return loc.z
    return None
def mesh_world_pts(o):
    return [o.matrix_world @ v.co for v in o.data.vertices]
def bb(o):
    mn, mx = bounds(o); return mn, mx

# ======================= 0. the whole state off: no glow, no puffs, no Governor =======================
GLOW = re.compile(r"_(headglow|flash)\d|_puff\d")
for o in bpy.data.objects:
    if o.type == "MESH" and o.name.startswith("TG_ob_") and GLOW.search(o.name):
        fn = o.name[6]; ruin_hide(o, "Ruin_%s" % fn if fn in "SENW" else "Ruin_common")
for o in bpy.data.objects:
    if o.type == "LIGHT" and o.name.startswith("CrownLight"): ruin_hide(o, "Ruin_common")
GOV = [o for o in bpy.data.objects if (o.users_collection and o.users_collection[0].name in ("TG_gov_full", "TG_gov_rest", "Crown_E")) or
       (o.name.startswith("Crown_") and o.type == "MESH")]
for o in GOV: ruin_hide(o, "Ruin_common")
RP["governor_parts_hidden"] = len(GOV)
for nm in ("Beam_core", "Beam_halo"): ruin_hide(bpy.data.objects.get(nm), "Ruin_common")   # the engine is dead: no beam

# ======================= 1. the Choke (N / E / W) =======================
CH = dict(d_back=3.0, z_back=21.0, d_h2=10.5, z_h2=15.0, d_toe=11.8, u=2.95)
def choke_z(d):
    if d <= CH["d_h2"]: return CH["z_back"] - (d - CH["d_back"]) * (CH["z_back"] - CH["z_h2"]) / (CH["d_h2"] - CH["d_back"])
    return CH["z_h2"] - (d - CH["d_h2"]) * (CH["z_h2"] - DECK) / (CH["d_toe"] - CH["d_h2"])
def head_bb(fn, k):
    o = bpy.data.objects.get("TG_ob_%s_head%d" % (fn, k)); return bounds(o) if o else None
FRONT_D = 11.9                                         # the Choke's front face: just behind head 1 (head 1 back at d 12.05 stays clear)
def build_choke(fn, n, t, cname, d_from=None, tag=""):
    """v02: a packed wedge of big course-size blocks, wall to wall, on a closed core: from the cut back (~21 m) down to head 2, which is buried
       to its top (the head top and the bent rocker poke out); a stacked front face just behind head 1 (head 1 clear); every block rests on the
       core or on the blocks below; d_from > d_back keeps only the lower part (the wake frame)"""
    d0 = CH["d_back"] if d_from is None else d_from
    h2 = head_bb(fn, 2); h2top = h2[1].z if h2 else CH["z_h2"]; zflat = h2top - 0.4
    def surf(d):                                        # the heap top: the slope from the cut back, flat at head 2's shoulders
        return max(zflat, choke_z(d)) if d < CH["d_h2"] - 0.6 else zflat
    prof = [(d0, DECK), (d0, surf(d0) - 0.35)] + ([(CH["d_h2"] - 0.6, zflat - 0.35)] if d0 < CH["d_h2"] - 0.6 else []) + [(FRONT_D - 0.1, zflat - 0.35), (FRONT_D - 0.1, DECK)]
    bm = bmesh.new(); vs = []
    for sg in (-1, 1):
        for d, zz in prof: vs.append(bm.verts.new(V3(Q(n, t, d, sg * (CH["u"] - 0.05), 0), zz)))
    k = len(prof)
    bm.faces.new(vs[:k]); bm.faces.new(list(reversed(vs[k:])))
    for i in range(k):
        j = (i + 1) % k; bm.faces.new([vs[i], vs[k + i], vs[k + j], vs[j]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    core = mk("RV_%s_choke_core%s" % (fn, tag), bm, R["rubble"], cname)
    Rz = Matrix.Rotation(math.atan2(n.y, n.x), 3, "Z"); slope = math.atan2(CH["z_back"] - CH["z_h2"], CH["d_h2"] - CH["d_back"])
    # the tilt that lays a block along the slope (its top falls toward the face): about the face's t axis
    def tilt(a): return Matrix.Rotation(a, 3, V3(t, 0).normalized())
    sgn = 1.0 if (tilt(0.3) @ V3(n, 0)).z < 0 else -1.0     # pick the sign that tips the outward (+n) end down
    bm = bmesh.new(); nb = 0; d = d0 + 0.75
    while d < FRONT_D - 0.75:
        for uu0 in (-2.12, -0.71, 0.71, 2.12):
            sd = random.uniform(1.45, 1.7); su = random.uniform(1.38, 1.46); sh = random.uniform(0.85, 1.05)
            dd = min(d + random.uniform(-0.08, 0.08), FRONT_D - 0.8); uu = uu0 + random.uniform(-0.05, 0.05)
            c = V3(Q(n, t, dd, uu, 0), 0.0); onslope = dd < CH["d_h2"] - 0.9
            a_ = sgn * slope * random.uniform(0.55, 0.75) if onslope else sgn * random.uniform(-0.06, 0.06)
            zz = surf(dd) - 0.3 + random.uniform(-0.08, 0.08)
            rot = Rz @ tilt(a_) @ Matrix.Rotation(random.uniform(-0.1, 0.1), 3, "Z") @ Matrix.Rotation(random.uniform(-0.06, 0.06), 3, "X")
            rbox(bm, Vector((c.x, c.y, zz)), (sd, su, sh), rot); nb += 1
        d += 1.15
    zz = DECK + 0.5                                     # the front face: blocks stacked from the deck up to the heap top, resting on each other
    while zz < zflat - 0.3:
        for uu0 in (-2.12, -0.71, 0.71, 2.12):
            sh = random.uniform(0.9, 1.0); c = V3(Q(n, t, FRONT_D - 0.62 + random.uniform(-0.05, 0.05), uu0 + random.uniform(-0.05, 0.05), 0), 0.0)
            rbox(bm, Vector((c.x, c.y, zz)), (1.2, 1.4, sh), Rz @ Matrix.Rotation(random.uniform(-0.08, 0.08), 3, "Z")); nb += 1
        zz += 0.95
    rub = mk("RV_%s_choke_rubble%s" % (fn, tag), bm, R["rubble_b"], cname)
    bm = bmesh.new()                                  # a second course of big blocks tumbled on the first, resting on it
    for dd, uu in ((d0 + 1.5, -1.2), (d0 + 2.8, 1.1), (d0 + 4.1, -0.4), (d0 + 5.4, 1.4)):
        if dd > CH["d_h2"] - 1.4 or dd + 1.1 > DIN - 0.15: continue
        sh = random.uniform(0.85, 1.0); c = V3(Q(n, t, dd, uu, 0), 0.0)
        rbox(bm, Vector((c.x, c.y, surf(dd) + 0.45)), (1.9, 1.3, sh), Rz @ tilt(sgn * slope * 0.5) @ Matrix.Rotation(random.uniform(-0.3, 0.3), 3, "Z"))
    blk = mk("RV_%s_choke_blocks%s" % (fn, tag), bm, R["rubble_b"], cname)
    return [core, rub, blk], nb
def build_spill(fn, n, t, cname):
    """v02: 3-6 big blocks right at the cut lips (or the court edge, where the court notch opens the cut), resting on treads, 12 .. 21 m"""
    bm = bmesh.new(); placed = 0; Rz = Matrix.Rotation(math.atan2(n.y, n.x), 3, "Z")
    for k, (zt, sg) in enumerate(((20.4, 1), (18.6, -1), (16.4, 1), (14.4, -1), (12.6, 1))):
        i = min(range(len(LAYERS) - 1), key=lambda i: abs(LAYERS[i]["z1"] - zt)); L, L2 = LAYERS[i], LAYERS[i + 1]
        tread = L["half"] - L2["half"]; sd = max(0.6, min(1.15, tread - 0.05)); su = random.uniform(1.2, 1.6); sh = random.uniform(0.65, 0.85)
        lip = (COURT_U if L["half"] > FACE - COURT_O1 - 0.05 else CU) + 0.2 + su / 2 + random.uniform(0.0, 0.3)
        dd = L2["half"] + sd / 2 + 0.03; p = V3(Q(n, t, dd, sg * lip, 0), L["z1"] + sh / 2)
        foot = [V3(Q(n, t, dd + a_ * sd / 2, sg * lip + b_ * su / 2, 0), 0) for a_ in (-1, 1) for b_ in (-1, 1)]
        if any(in_court(q.x, q.y) or in_cut(q.x, q.y) for q in foot) or L["z1"] < 11.6: continue
        rbox(bm, p, (sd, su, sh), Rz @ Matrix.Rotation(random.uniform(-0.15, 0.15), 3, "Z")); placed += 1
    return mk("RV_%s_choke_spill" % fn, bm, R["rubble_b"], cname), placed
RP["choke"] = {}
for fn in "NEW":
    n, t = FACES[fn]; cn = "Ruin_%s" % fn
    parts, nb = build_choke(fn, n, t, cn); sp, ns = build_spill(fn, n, t, cn)
    RP["choke"][fn] = {"rubble_pieces": nb, "spill": ns, "objects": [o.name for o in parts + [sp]]}
    # a bent rocker on head 2
    rk = sorted((o for o in bpy.data.objects if o.name.startswith("TG_ob_%s_rocker2_" % fn) and o.type == "MESH"), key=lambda o: o.name)
    if rk:
        o = rk[0]; mn, mx = bounds(o); c = (mn + mx) / 2
        bent = o.copy(); bent.data = o.data.copy(); bent.name = "RV_%s_rocker2_bent" % fn
        for cc in bent.users_collection: cc.objects.unlink(bent)
        rcoll(cn).objects.link(bent)
        bent.matrix_world = Matrix.Translation(c) @ Matrix.Rotation(0.55, 4, V3(t, 0)) @ Matrix.Rotation(0.3, 4, "Z") @ Matrix.Translation(-c) @ o.matrix_world
        ruin_hide(o, cn)
    # shutter gone
    ruin_hide(bpy.data.objects.get("TG_shutter_%s" % fn), cn)

# ======================= 2. the stubs (N / E / W) and the S tower =======================
BREAK = {"N": 25.3, "E": 26.4, "W": 25.8}
def cut_copy(o, name, co, nrm, cname, keep_below=True, fill_mat=None):
    me = o.data.copy(); bm = bmesh.new(); bm.from_mesh(me); bm.transform(o.matrix_world)
    geom = bm.verts[:] + bm.edges[:] + bm.faces[:]
    res = bmesh.ops.bisect_plane(bm, geom=geom, plane_co=co, plane_no=nrm, clear_outer=keep_below, clear_inner=not keep_below)
    cut_edges = [e for e in res["geom_cut"] if isinstance(e, bmesh.types.BMEdge)]
    if cut_edges and fill_mat is not None:
        try: bmesh.ops.holes_fill(bm, edges=cut_edges, sides=0)
        except Exception: pass
    out = bpy.data.meshes.new(name); bm.to_mesh(out); bm.free()
    for s_ in o.material_slots: out.materials.append(s_.material)
    ob = bpy.data.objects.new(name, out); rcoll(cname).objects.link(ob); bpy.data.meshes.remove(me); return ob
RP["stubs"] = {}
for fn in "NEW":
    n, t = FACES[fn]; cn = "Ruin_%s" % fn; zb = BREAK[fn]; c = V3(n * TOWER_R_C, zb)
    nrm = (Vector((0, 0, 1)) + V3(n, 0) * 0.22 + V3(t, 0) * random.choice((-0.15, 0.15))).normalized()
    made = []
    for part in ("halfA", "halfB", "rings"):
        o = bpy.data.objects.get("TG_tower_%s_%s" % (fn, part))
        if not o: continue
        cc_ = cut_copy(o, "RV_%s_stub_%s" % (fn, part), c, nrm, cn, fill_mat=True); made.append(cc_.name); ruin_hide(o, cn)
        if part != "rings": tower_stone(cc_)
    for part in ("folded_a", "folded_b"):        # the folded crane, cut 0.6 m above the break: its tip just shows
        o = bpy.data.objects.get("TG_crane_%s_%s" % (fn, part))
        if not o: continue
        made.append(cut_copy(o, "RV_%s_crane_%s" % (fn, part), c + Vector((0, 0, 0.6 + (0.25 if part.endswith("a") else 0.0))), Vector((0, 0, 1)), cn).name); ruin_hide(o, cn)
    bm = bmesh.new()                              # jagged teeth on the rim
    for k in range(7):
        a = k * 2 * math.pi / 7 + random.uniform(-0.2, 0.2); r = random.uniform(1.2, 1.4); h = random.uniform(0.35, 1.0)
        p = V3(n * TOWER_R_C, 0) + Vector((math.cos(a) * r, math.sin(a) * r, 0))
        zz = zb + (p - c).dot(Vector((nrm.x, nrm.y, 0))) * -1.0 / max(nrm.z, 0.5)
        rbox(bm, Vector((p.x, p.y, zz + h / 2 - 0.15)), (0.42, 0.34, h), Matrix.Rotation(a, 3, "Z") @ Matrix.Rotation(random.uniform(-0.25, 0.25), 3, "X"))
    made.append(mk("RV_%s_stub_teeth" % fn, bm, TOWER_STONE, cn).name)
    bm = bmesh.new()                              # broken shaft stones fallen on the summit plates next to the stub
    for k, sg in enumerate((-1, 1)):              # v02: two big shaft blocks, settled flat on the plates
        sh = random.uniform(0.6, 0.75); p = V3(Q(n, t, random.uniform(4.0, 5.4), sg * random.uniform(4.0, 5.2), 0), SUM_Z + sh / 2)
        rbox(bm, p, (random.uniform(1.2, 1.5), random.uniform(0.75, 0.9), sh), Matrix.Rotation(random.uniform(-0.5, 0.5), 3, "Z") @ Matrix.Rotation(random.uniform(-0.04, 0.04), 3, "X"))
    made.append(mk("RV_%s_stub_fallen" % fn, bm, TOWER_STONE, cn).name)
    RP["stubs"][fn] = {"break_m": zb, "objects": made, "kept_above_break": ["TG_tower_%s_flue (lining)" % fn, "TG_tower_%s_rung_00..08 (cast rungs)" % fn]}
# the S tower: whole to 31 m, a long crack, a missing cap block, unlit
n, t = FACES["S"]
bm = bmesh.new(); zz = 22.6; uu = 0.25
while zz < 30.6:
    h = random.uniform(0.6, 1.2); du = random.uniform(-0.18, 0.18)
    rbox(bm, V3(n * (TOWER_R_C + 1.36) + t * (uu + du / 2), zz + h / 2), (0.06, 0.07 + abs(du), h), Matrix.Rotation(math.atan2(n.y, n.x), 3, "Z")); zz += h; uu += du
crack = mk("RV_S_tower_crack", bm, R["soot"], "Ruin_S")
capgap = obj_box("RV_S_tower_capgap", R["hole"], V3(n * (TOWER_R_C + 1.2) + t * -0.9, 31.05), (0.9, 0.9, 0.5), "Ruin_S", Matrix.Rotation(math.atan2(n.y, n.x), 3, "Z"))
capfall = obj_box("RV_S_tower_capblock_fallen", TOWER_STONE, V3(Q(n, t, 6.2, -4.2, 0), SUM_Z + 0.3), (1.1, 0.9, 0.6), "Ruin_S", Matrix.Rotation(0.4, 3, "Z"))
RP["s_tower"] = {"crack_segments": len(crack.data.polygons) // 6, "cap": "one cap block missing (dark gap) and fallen on the summit", "lit": False}

# ======================= 3. the frozen S engine =======================
ice = bmesh.new(); frost = bmesh.new(); snow = bmesh.new(); icicles = bmesh.new()
for o in bpy.data.objects:
    if o.type != "MESH" or o.hide_render or not o.name.startswith("TG_ob_S_"): continue
    mn, mx = bounds(o); c = (mn + mx) / 2; sz = mx - mn
    if re.search(r"_jacket\d$", o.name):
        h = sz.z * 0.72; rbox(ice, Vector((c.x, c.y, mn.z + h / 2)), (sz.x + 0.12, sz.y + 0.12, h))
    elif re.search(r"_head\d$", o.name):
        rbox(snow, Vector((c.x, c.y, mx.z + 0.05)), (sz.x + 0.06, sz.y + 0.06, 0.12))
        for k in range(7):
            a = k * 2 * math.pi / 7; r = min(sz.x, sz.y) / 2 + 0.02; L = random.uniform(0.35, 0.9)
            bmesh.ops.create_cone(icicles, cap_ends=True, segments=5, radius1=0.0, radius2=0.07, depth=L,
                                  matrix=Matrix.Translation((c.x + math.cos(a) * r, c.y + math.sin(a) * r, mn.z - L / 2 + 0.05)))
    elif "_rocker" in o.name or "_pushrod" in o.name or "_valve" in o.name:
        rbox(frost, Vector((c.x, c.y, mx.z + 0.02)), (sz.x + 0.04, sz.y + 0.04, 0.05))
    elif re.search(r"_grate(bar|frame)", o.name):
        rbox(frost, Vector((c.x, c.y, mx.z + 0.015)), (sz.x + 0.02, sz.y + 0.02, 0.03))
mk("RV_S_ice_jackets", ice, R["ice"], "Ruin_S"); mk("RV_S_frost_rockers", frost, R["frost"], "Ruin_S")
mk("RV_S_icicles", icicles, R["ice"], "Ruin_S")
rbox(snow, V3(Q(n, t, (CUT_E + DIN) / 2, 0, 0), DECK + 0.07), (2 * CU - 0.04, DIN - CUT_E - 0.06, 0.14), Matrix.Rotation(math.atan2(n.y, n.x) - math.pi / 2, 3, "Z"))
for fn in "SENW":                                 # snow on the bridge decks
    o = bpy.data.objects.get("TG_arch_%s" % fn)
    if o:
        mn, mx = bounds(o); rbox(snow, Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, mx.z + 0.04)), (mx.x - mn.x - 0.1, mx.y - mn.y - 0.1, 0.08))
mk("RV_S_snow", snow, R["snow"], "Ruin_S")
RP["frozen_s"] = "ice on the 4 jackets (lower 72%), icicles under the heads, frost on rockers / push rods / valves / grates, snow on the deck, heads and bridge decks, slots dark (flash off), no glow"

# ======================= 4. bridges sooted, burn rays; the bare seat =======================
def soot_slot(o, m):
    for s_ in o.material_slots:
        if s_.material and s_.material.name.startswith("OB_bridge_cast"): s_.link = "OBJECT"; s_.material = m
nsoot = 0
for o in bpy.data.objects:
    if o.type == "MESH" and o.name.startswith("TG_arch_"): soot_slot(o, R["bridge"]); nsoot += 1
RP["bridges_sooted_objects"] = nsoot
def ray_quad(bm, c, a, r0, r1, w0, w1, zz):
    d = Vector((math.cos(a), math.sin(a), 0)); p = Vector((-d.y, d.x, 0))
    vs = [bm.verts.new(c + d * r0 + p * w0 / 2 + Vector((0, 0, zz))), bm.verts.new(c + d * r1 + p * w1 / 2 + Vector((0, 0, zz))),
          bm.verts.new(c + d * r1 - p * w1 / 2 + Vector((0, 0, zz))), bm.verts.new(c + d * r0 - p * w0 / 2 + Vector((0, 0, zz)))]
    bm.faces.new(vs)
SEAT_Z = ray_down(0.0, 1.6) or SUM_Z
burn = bmesh.new(); nr = 0
for k in range(22):                               # from the seat out over the summit plates (not over the cuts)
    a = k * 2 * math.pi / 22 + random.uniform(-0.06, 0.06); r1 = random.uniform(6.0, 8.2)
    mid = Vector((math.cos(a), math.sin(a), 0)) * (3.2 + r1) / 2
    if in_cut(mid.x, mid.y): continue
    ray_quad(burn, Vector((0, 0, 0)), a, 3.2, r1, 0.5, 0.12, SUM_Z + 0.012); nr += 1
for fn in "SENW":                                 # around each bridge, on the plates beside it
    n, t = FACES[fn]; c = V3(n * TOWER_R_C, 0)
    for s in (-1, 1):
        for k in range(3):
            a = math.atan2(t.y * s, t.x * s) + random.uniform(-0.5, 0.5); ray_quad(burn, c + V3(t * s * 3.2, 0), a, 0.0, random.uniform(1.4, 2.6), 0.35, 0.08, SUM_Z + 0.014); nr += 1
mk("RV_burn_rays", burn, R["soot"], "Ruin_common")
# the Turn (G4) carved in the seat, scaled to the 6 x 6 seat; the 1-3-4-2 dots
carve = bmesh.new(); TS = 0.64; zc_ = SEAT_Z + 0.004
bmesh.ops.create_circle(carve, cap_ends=True, segments=24, radius=0.75 * TS, matrix=Matrix.Translation((0, 0, zc_ + 0.006)))
for q in range(4):
    a = q * math.pi / 2; dv = Vector((math.cos(a), math.sin(a), 0))
    rbox(carve, dv * 2.6 * TS + Vector((0, 0, zc_)), ((abs(dv.x) * 1.4 + 0.5) * 2 * TS, (abs(dv.y) * 1.4 + 0.5) * 2 * TS, 0.012))
    a0, a1 = q * math.pi / 2 + 0.5, (q + 1) * math.pi / 2 - 0.5; nseg = 8
    for i in range(nseg):
        b0 = a0 + (a1 - a0) * i / nseg; b1 = a0 + (a1 - a0) * (i + 1) / nseg; r0, r1 = 2.78 * TS, 3.1 * TS
        vs = [carve.verts.new((r0 * math.cos(b0), r0 * math.sin(b0), zc_ + 0.006)), carve.verts.new((r1 * math.cos(b0), r1 * math.sin(b0), zc_ + 0.006)),
              carve.verts.new((r1 * math.cos(b1), r1 * math.sin(b1), zc_ + 0.006)), carve.verts.new((r0 * math.cos(b1), r0 * math.sin(b1), zc_ + 0.006))]
        carve.faces.new(vs)
for i, k in enumerate((1, 3, 4, 2)):              # four dots on the south edge of the seat, sized by firing position
    bmesh.ops.create_circle(carve, cap_ends=True, segments=12, radius=0.10 + 0.03 * k, matrix=Matrix.Translation((1.0 + i * 0.5, 2.55, zc_ + 0.008)))
mk("RV_seat_turn_carving", carve, R["carve"], "Ruin_common")
RP["seat"] = {"seat_top_z": round(SEAT_Z, 3), "turn_scale": TS, "burn_rays": nr, "governor": "gone (hidden): the seat is bare"}

# ======================= 5. the fallen Governor pieces (NE / NW plaza corners) =======================
GP = bmesh.new(); GOLD = bmesh.new(); FR = bmesh.new(); CR = bmesh.new(); CRR = bmesh.new()
def crater(c, r0, r1):
    bmesh.ops.create_circle(CR, cap_ends=True, segments=28, radius=r1, matrix=Matrix.Translation((c[0], c[1], 0.012)))
    for k in range(14):
        a = k * 2 * math.pi / 14 + random.uniform(-0.1, 0.1); r = random.uniform(r1 - 0.2, r1 + 0.15); s = random.uniform(0.25, 0.5)
        rbox(CRR, Vector((c[0] + math.cos(a) * r, c[1] + math.sin(a) * r, s * 0.2)), (s, s * 0.7, s * 0.5), jit(0.5))
PIECES = {}
# NE (east = -x, north = -y): the head with two bent arms; the ball, half-buried
c = Vector((-19.8, -36.0, 0.0)); crater(c, 0.0, 2.3)
bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=16, radius1=0.95, radius2=0.7, depth=1.2, matrix=Matrix.Translation((0, 0, 0)))
bm.transform(Matrix.Translation(c + Vector((0, 0, 0.35))) @ Matrix.Rotation(0.9, 4, "X")); GP_head = bm
for s, ang in ((1, 0.5), (-1, -0.9)):
    a = c + Vector((s * 0.6, 0.2, 0.3)); b = a + Vector((s * 1.7, 0.9 * s, -0.25)); e = b + Vector((s * 0.4, 1.6, -0.15))
    for p, q in ((a, b), (b, e)):
        L = (q - p).length; Rm = (q - p).normalized().to_track_quat("Z", "Y").to_matrix()
        rbox(GP, (p + q) / 2, (0.22, 0.22, L), Rm)
        rbox(GOLD, (p + q) / 2 + Vector((0, 0, 0.1)), (0.1, 0.1, L * 0.5), Rm)
bmesh.ops.create_icosphere(GP_head, subdivisions=2, radius=0.45, matrix=Matrix.Translation(c + Vector((0.35, 1.9, 0.2))))
PIECES["head_two_bent_arms"] = c
c2 = Vector((-24.6, -36.2, 0.0)); crater(c2, 0.0, 2.1)
bmesh.ops.create_icosphere(GP_head, subdivisions=3, radius=1.05, matrix=Matrix.Translation(c2 + Vector((0, 0, 0.12))))
rbox(FR, c2 + Vector((0, 0, 1.12)), (0.9, 0.9, 0.06))
PIECES["ball_half_buried"] = c2
# NW (+x): a crushed cage piece; a length of the spindle
c3 = Vector((19.8, -35.2, 0.0)); crater(c3, 0.0, 2.2)
for k in range(9):
    a0 = k * 0.42; a1 = a0 + 0.42; r = 2.0
    p = c3 + Vector((math.cos(a0) * r, math.sin(a0) * r * 0.45, 0.25 + 0.25 * math.sin(a0 * 1.7)))
    q = c3 + Vector((math.cos(a1) * r, math.sin(a1) * r * 0.45, 0.25 + 0.25 * math.sin(a1 * 1.7)))
    L = (q - p).length; rbox(GP, (p + q) / 2, (0.24, 0.24, L + 0.05), (q - p).normalized().to_track_quat("Z", "Y").to_matrix())
for k in range(4):
    p = c3 + Vector((-1.6 + k * 1.05, random.uniform(-0.5, 0.5), 0.15)); q = p + Vector((random.uniform(-0.4, 0.4), random.uniform(0.6, 1.0), random.uniform(0.5, 0.9)))
    L = (q - p).length; rbox(GP, (p + q) / 2, (0.18, 0.18, L), (q - p).normalized().to_track_quat("Z", "Y").to_matrix())
PIECES["crushed_cage_piece"] = c3
c4 = Vector((23.6, -37.0, 0.0)); crater(c4, 0.0, 1.7)
bmesh.ops.create_cone(GP, cap_ends=True, segments=14, radius1=0.34, radius2=0.34, depth=5.6,
                      matrix=Matrix.Translation(c4 + Vector((0, 0, 0.18))) @ Matrix.Rotation(0.35, 4, "Z") @ Matrix.Rotation(math.pi / 2, 4, "Y") @ Matrix.Rotation(0.06, 4, "X"))
rbox(GOLD, c4 + Vector((0.6, 0.2, 0.5)), (1.2, 0.12, 0.06), Matrix.Rotation(0.35, 3, "Z"))
rbox(FR, c4 + Vector((0, 0, 0.53)), (4.0, 0.3, 0.03), Matrix.Rotation(0.35, 3, "Z"))
PIECES["spindle_length"] = c4
gp_objs = [mk("RV_gov_piece_parts", GP, R["wreck"], "Ruin_common"), mk("RV_gov_piece_heads", GP_head, R["wreck"], "Ruin_common"),
           mk("RV_gov_piece_goldwear", GOLD, M["gold"], "Ruin_common"), mk("RV_gov_piece_frost", FR, R["frost"], "Ruin_common"),
           mk("RV_gov_crater_scorch", CR, R["soot"], "Ruin_common"), mk("RV_gov_crater_rims", CRR, R["rubble"], "Ruin_common")]
for o in gp_objs[:2]:                             # sink the pieces partly into the ground
    o.location.z -= 0.18

# ======================= 6. body damage (all four faces), the dot row dark, summit corners =======================
dmg = {fn: {"holes": 0, "chips": 0, "scars": 0} for fn in "SENW"}
for fn in "SENW":
    n, t = FACES[fn]; cn = "Ruin_%s" % fn
    holes = bmesh.new(); chips = bmesh.new(); scars = bmesh.new(); fallen = bmesh.new()
    cand = [i for i, L in enumerate(LAYERS) if 9.0 <= L["z0"] <= 20.0]
    random.shuffle(cand); k = 0
    for i in cand:
        L = LAYERS[i]; uu = random.choice((-1, 1)) * random.uniform(5.0, max(5.5, L["half"] - 1.5)); w = random.uniform(1.0, 1.6)
        p = V3(Q(n, t, L["half"] - 0.12, uu, 0), (L["z0"] + L["z1"]) / 2)
        if in_court(p.x, p.y) or in_cut(p.x, p.y) or abs(uu) - w / 2 < 4.8: continue
        rbox(holes, p, (0.3, w, L["h"] * 0.92), Matrix.Rotation(math.atan2(n.y, n.x), 3, "Z"))
        if i > 0:
            Lb = LAYERS[i - 1]; rbox(fallen, V3(Q(n, t, (Lb["half"] + L["half"]) / 2 + 0.1, uu + random.uniform(-0.4, 0.4), 0), Lb["z1"] + 0.18), (w * 0.6, 0.45, 0.34), jit(0.3))
        k += 1
        if k >= (3 if fn != "S" else 2): break
    dmg[fn]["holes"] = k
    for i in range(0, len(LAYERS) - 1, 2):        # chipped tread edges
        L, L2 = LAYERS[i], LAYERS[i + 1]
        if L["z1"] < Z0 + 0.5: continue
        for _ in range(2):
            uu = random.uniform(-L["half"] + 1.0, L["half"] - 1.0); p = V3(Q(n, t, L["half"] - 0.06, uu, 0), L["z1"] - 0.06)
            if in_cut(p.x, p.y) or in_court(p.x, p.y) or abs(uu) < 4.8 and L["z1"] < 8.5: continue
            rbox(chips, p, (0.22, random.uniform(0.4, 0.9), 0.16), Matrix.Rotation(math.atan2(n.y, n.x), 3, "Z")); dmg[fn]["chips"] += 1
    if fn != "S":                                 # burn scars down the cut lips (the burn came out of the cut)
        for i, L in enumerate(LAYERS):
            if not (DECK + 4.0 <= L["z0"] <= SUM_Z): continue
            for s in (-1, 1):
                w = 0.4 + 0.9 * (L["z0"] - DECK - 4.0) / (SUM_Z - DECK - 4.0)
                p = V3(Q(n, t, L["half"] + 0.012, s * (CU + 0.1 + w / 2), 0), (L["z0"] + L["z1"]) / 2)
                if in_court(p.x, p.y): continue
                rbox(scars, p, (0.02, w, L["h"]), Matrix.Rotation(math.atan2(n.y, n.x), 3, "Z")); dmg[fn]["scars"] += 1
    mk("RV_%s_missing_blocks" % fn, holes, R["hole"], cn); mk("RV_%s_fallen_blocks" % fn, fallen, R["rubble_b"], cn)
    mk("RV_%s_chipped_edges" % fn, chips, R["hole"], cn); mk("RV_%s_burn_scars" % fn, scars, R["soot"], cn)
RP["body_damage"] = dmg
for o in bpy.data.objects:
    if o.type == "MESH" and (o.name == "Terr_dots" or o.name.startswith("TG_dots_")):
        for s_ in o.material_slots: s_.link = "OBJECT"; s_.material = R["dotdark"]
corner = bmesh.new()
for sx in (-1, 1):
    for sy in (-1, 1):
        c = Vector((sx * (SUM_HALF - 0.35), sy * (SUM_HALF - 0.35), SUM_Z - 0.15))
        rbox(corner, c, (0.8, 0.8, 0.36), Matrix.Rotation(math.pi / 4, 3, "Z"))
mk("RV_summit_chipped_corners", corner, R["hole"], "Ruin_common")
RP["dots_dark"] = True

# ======================= 7. terraces S0, coolant stains, north frost; stairs A worn =======================
for o in bpy.data.objects:
    if o.name in ("Terr_ice_S0", "Terr_stain_S0"):
        hide(o, False); o["_ruin_shown"] = 1; RP.setdefault("terraces_shown_S0", []).append(o.name)
        for s_ in o.material_slots:   # dead ice: an object-linked copy with no emission
            m = s_.material; b = m.node_tree.nodes.get("Principled BSDF") if m and m.use_nodes else None
            if b and b.inputs["Emission Strength"].default_value > 0.05:
                m2 = m.copy(); m2.name = "RV_dead_" + m.name; m2.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = 0.0
                s_.link = "OBJECT"; s_.material = m2; RP.setdefault("emission_off", []).append(m.name)
    if o.name in ("Terr_stain_S1", "Terr_shim_S1"): ruin_hide(o, "Ruin_common")
dr = bpy.data.objects.get("Terr_drain"); st = bmesh.new()
if dr:
    mn, mx = bounds(dr)
    for y in (-15.5, -9.0, -2.5, 4.0, 10.5, 16.0):
        rbox(st, Vector((mn.x + 0.9, y + random.uniform(-0.6, 0.6), 0.015)), (random.uniform(1.0, 1.8), random.uniform(0.7, 1.3), 0.012), Matrix.Rotation(random.uniform(0, 1), 3, "Z"))
mk("RV_terr_coolant_stains", st, R["green"], "Ruin_common")
fr = bmesh.new()
for x0 in range(-21, 21, 3):                      # the north foot frostiest: frost drifts against the N base
    rbox(fr, Vector((x0 + 1.5, -FACE - 0.45 - random.uniform(0, 0.3), 0.04)), (2.9, random.uniform(0.6, 1.1), 0.08))
mk("RV_N_frost_drifts", fr, R["frost"], "Ruin_N")
stairs = bpy.data.objects.get("StairA_stone"); sw = bmesh.new(); sd_ = bmesh.new(); sr = bmesh.new(); ntr = {"worn": 0, "broken": 0, "rubble": 0}
if stairs:
    mw = stairs.matrix_world; tops = []
    sbm = bmesh.new(); sbm.from_mesh(stairs.data)
    for f in sbm.faces:
        nz = (mw.to_3x3() @ f.normal).normalized().z
        if nz > 0.95:
            vs = [mw @ v.co for v in f.verts]; mn = Vector([min(v[i] for v in vs) for i in range(3)]); mx = Vector([max(v[i] for v in vs) for i in range(3)])
            if mn.y > 20.5 and mx.y < 24.4 and (mx.y - mn.y) > 0.9: tops.append((mn, mx))
    sbm.free()
    zmax = max(mx.z for mn, mx in tops) if tops else 1.0
    for mn, mx in tops:
        zz = mx.z; c = (mn + mx) / 2; dx = mx.x - mn.x; wy = mx.y - mn.y
        same = [((m2 + x2) / 2, x2.z) for m2, x2 in tops if (m2.x + x2.x) * c.x > 0 and x2.z < zz - 0.05]
        lower = min(same, key=lambda q: (q[0] - c).length)[0] if same else None
        fx = (1 if lower.x > c.x else -1) if lower is not None else (1 if c.x > 0 else -1)      # the front (nosing) side of this tread
        # the worn dip: every tread, a dark hollow down the walking line
        rbox(sd_, Vector((c.x, c.y - wy * 0.12, zz + 0.004)), (dx * 0.62, wy * 0.42, 0.008)); ntr["worn"] += 1
        # broken treads: a dark notch out of the nosing and the broken piece on the tread below
        if random.random() < 0.38:
            w = random.uniform(0.45, 0.9); yy = random.uniform(mn.y + 0.4, mx.y - 0.4 - w)
            rbox(sw, Vector((c.x + fx * (dx / 2 - 0.09), yy + w / 2, zz - 0.06)), (0.2, w, 0.14)); ntr["broken"] += 1
            if lower is not None: rbox(sr, Vector((lower.x, yy + w / 2 + 0.1, lower.z + 0.09)), (0.32, w * 0.6, 0.18), jit(0.25))
        # rubble ON the flights: a slope of stones on the outer side, thicker toward the top (the Pulpit); the inner treads stay readable
        nst = int(0.6 + 2.2 * zz / max(zmax, 0.5))
        for k in range(nst):
            sz = random.uniform(0.28, 0.5); yy = mx.y - 0.2 - random.uniform(0, wy * 0.28)
            rbox(sr, Vector((c.x + random.uniform(-0.1, 0.1), yy, zz + sz * 0.3)), (sz, sz * 0.85, sz * 0.62), jit(0.35)); ntr["rubble"] += 1
        if random.random() < 0.3:                 # a few stones lying across the walking line too
            sz = random.uniform(0.25, 0.4); rbox(sr, Vector((c.x, random.uniform(mn.y + 0.5, c.y), zz + sz * 0.3)), (sz, sz * 0.8, sz * 0.6), jit(0.4)); ntr["rubble"] += 1
    RP["stairs"] = {"treads_found": len(tops), "marks": ntr, "nosing": "TR_nosing recoloured to a stone tone (no steel look)",
                    "colliders": "unchanged (the stair mesh is untouched; marks and stones are visual only)"}
mk("RV_stairs_worn", sw, R["hole"], "Ruin_common"); mk("RV_stairs_worn_dips", sd_, R["worn"], "Ruin_common"); mk("RV_stairs_rubble", sr, R["rubble_b"], "Ruin_common")

# ======================= 8. the ruin sets (one per face) =======================
for k, v in HIDES.items():
    c = rcoll(k); c["hides"] = json.dumps(sorted(set(v)))
RP["sets"] = {k: {"new_objects": len(rcoll(k).objects), "hides_woken_parts": len(set(v))} for k, v in HIDES.items()}

# ======================= function check (spec 6, 1-7 + 8a) =======================
bpy.context.view_layer.update()
F = {}
S1 = snap()
moved = [nm for nm, (mw, nv) in S0.items() if family(nm) == "play" and nm in S1 and ((S1[nm][0].translation - mw.translation).length > 1e-4 or S1[nm][1] != nv)]
gone = [nm for nm in S0 if family(nm) == "play" and nm not in S1]
F["1_play_floor_unchanged"] = {"PASS": not moved and not gone, "moved": moved, "gone": gone,
                               "note": "trays, shelf, bar mouths, stairs, the Pulpit and its back wall, the Heart Court and the crank pit keep their transforms and meshes; the ruin is visual only"}
bad = []; ch_bounds = {}
for fn in "NEW":
    for nm in RP["choke"][fn]["objects"]:
        o = bpy.data.objects[nm]; spill = nm.endswith("_spill")
        for p in mesh_world_pts(o):
            d = p.dot(V3(FACES[fn][0], 0))
            if (not spill and d > DIN - 0.1 + 1e-3) or p.z < (11.5 if spill else Z0) or in_court(p.x, p.y): bad.append(nm); break
        mn, mx = bounds(o); ch_bounds[nm] = [round(mn.z, 2), round(mx.z, 2)]
F["2_choke_behind_o11_above_landing"] = {"PASS": not bad, "outside": bad, "z_range": ch_bounds,
                                         "note": "every Choke vertex in the cut at d <= 12.4 (behind o -11), above 4.4 m, not over the court, pit or Pulpit; head 1 clear; the spill sits on the courses beside the cut lips, above 11.5 m"}
xr = [nm for nm in S0 if family(nm) == "xray" and nm in S1 and (S1[nm][0].translation - S0[nm][0].translation).length > 1e-4]
ch_mats = sorted({s_.material.name for fn in "NEW" for nm in RP["choke"][fn]["objects"] for s_ in bpy.data.objects[nm].material_slots})
F["3_rev_xray_sees_through"] = {"PASS": not xr and all(bpy.data.materials[m].get("section") == "stone" for m in ch_mats), "xray_parts_moved": xr, "choke_materials": ch_mats,
                                "note": "the relic x-ray parts are untouched; the Choke uses section-tagged stone only (Systems 8a.3: FCamCut can hide or cut it during REV)"}
glow = []
for o in bpy.data.objects:
    if o.type != "MESH" or o.hide_render: continue
    for s_ in o.material_slots:
        m = s_.material
        if not m or not m.use_nodes: continue
        b = m.node_tree.nodes.get("Principled BSDF")
        if b and b.inputs["Emission Strength"].default_value > 0.05 and any(c_ > 0.01 for c_ in b.inputs["Emission Color"].default_value[:3]): glow.append(o.name)
lights_on = [o.name for o in bpy.data.objects if o.type == "LIGHT" and not o.hide_render and o.name.startswith("CrownLight")]
F["4_no_glow"] = {"PASS": not glow and not lights_on, "emissive_visible": sorted(set(glow))[:20], "crown_lights_on": lights_on,
                  "note": "head glow, slot flash, puffs and the crown lights are off; the cut fill lights are blockout sky light, not glow"}
LANES = {"N_walk_row5": ((-29.5, -29.5), (29.5, -28.5)), "N_bot_feed_rows6_7": ((-31.5, -31.5), (31.5, -29.5)),
         "E_walk_row5": ((-29.5, -29.5), (-28.5, 29.5)), "W_walk_row5": ((28.5, -29.5), (29.5, 29.5))}
def rect_dist(a0, a1, b0, b1):
    dx = max(b0[0] - a1[0], a0[0] - b1[0], 0); dy = max(b0[1] - a1[1], a0[1] - b1[1], 0); return math.hypot(dx, dy)
PLAYB = [(o.name, bounds(o)) for o in bpy.data.objects if o.type == "MESH" and family(o.name) == "play" and not o.hide_render and
         not o.name.startswith(("Step", "Ground", "Master", "Scale", "Terr", "Drive_", "CastWheel", "RV_"))]
gpd = {}
for nm in ("RV_gov_piece_parts", "RV_gov_piece_heads"):
    o = bpy.data.objects[nm]; pts = mesh_world_pts(o)
    for key, c in PIECES.items():
        near = [p for p in pts if (p.xy - c.xy).length < 4.0]
        if not near: continue
        a0 = (min(p.x for p in near), min(p.y for p in near)); a1 = (max(p.x for p in near), max(p.y for p in near))
        prev = gpd.get(key)
        if prev: a0 = (min(a0[0], prev["bb"][0][0]), min(a0[1], prev["bb"][0][1])); a1 = (max(a1[0], prev["bb"][1][0]), max(a1[1], prev["bb"][1][1]))
        gpd[key] = {"bb": [a0, a1]}
for key, v in gpd.items():
    a0, a1 = v["bb"]; v["bb"] = [[round(a0[0], 2), round(a0[1], 2)], [round(a1[0], 2), round(a1[1], 2)]]
    v["lanes_m"] = {ln: round(rect_dist(a0, a1, b0, b1), 2) for ln, (b0, b1) in LANES.items()}
    near_play = sorted(((round(rect_dist(a0, a1, (mn.x, mn.y), (mx.x, mx.y)), 2), nm) for nm, (mn, mx) in PLAYB))[:2]
    v["nearest_play_parts_m"] = near_play
    v["min_m"] = min(list(v["lanes_m"].values()) + [d for d, _ in near_play])
F["5_governor_pieces_clear"] = {"PASS": all(v["min_m"] >= 1.5 for v in gpd.values()), "pieces": gpd,
                                "note": "art only, no collider (Systems 8a.2); sunk 0.18 m; >= 1.5 m from the walk lanes (row 5), the bot feed rows 6-7, the trays, shelf and stairs; craters are flat scorch decals plus small rim stones"}
F["7_one_set_per_face"] = {"PASS": all(rcoll("Ruin_%s" % fn).objects for fn in "SENW") and
                           not [o.name for o in bpy.data.objects if o.name.startswith("RV_") and len([c for c in o.users_collection if c.name.startswith("Ruin_")]) > 1],
                           "sets": RP["sets"], "note": "Ruin_S / E / N / W each hold that face's ruin and list the woken parts they hide (collection property 'hides'); "
                                                      "Ruin_common is the shared state (seat, Governor pieces, terraces, stairs) that goes at the last wake. South first, the rest in any order"}

# ======================= cameras =======================
cams = make_cams()
def iso_cam(name, target, yaw, pitch, ortho): return newcam(name, tuple(Vector(target) + iso_dir(yaw, pitch) * 200), tuple(target), ortho=ortho)
cams["close_s"] = newcam("Cam_rv_close_S", (9.0, 44.0, 17.0), (0.0, 8.0, 17.5), 32)
cams["close_e"] = newcam("Cam_rv_close_E", (-36.0, 12.0, 27.0), (-8.0, 0.0, 17.5), 34)
cams["north_foot"] = iso_cam("Cam_rv_north_foot", (0.0, -31.0, 0.0), 180, 52, 66)
cams["summit"] = newcam("Cam_rv_summit_plan", (0, 0, 200), (0, 0, 0), ortho=34)
cams["summit"].rotation_mode = "XYZ"; cams["summit"].rotation_euler = (0, 0, math.pi)
cams["stairs_tp"] = newcam("Cam_rv_stairs_tp", (13.8, 29.5, 3.3), (6.2, 22.4, 1.9), 22)
cams["stairs_iso"] = iso_cam("Cam_rv_stairs_iso", (6.4, 22.6, 1.6), 45, 35, 15)
cams["wake_e"] = newcam("Cam_rv_wake_E", (-38.0, 16.0, 30.0), (-9.0, 0.0, 19.0), 32)

# ======================= board overlays (north foot only) =======================
OV = []
def ov(name, m, mn, mx): o = box_obj(name, m, mn, mx, "Board_overlay"); hide(o); OV.append(o); return o
ov("RV_ov_lane_N", R["lane"], (-29.5, -29.5, 0.02), (29.5, -28.5, 0.05))
ov("RV_ov_feed_N", R["keep"], (-31.5, -31.5, 0.02), (31.5, -29.5, 0.035))
ov("RV_ov_lane_E", R["lane"], (-29.5, -29.5, 0.02), (-28.5, -20.0, 0.05)); ov("RV_ov_lane_W", R["lane"], (28.5, -29.5, 0.02), (29.5, -20.0, 0.05))
for nm, (mn, mx) in PLAYB:
    if nm.startswith("Hopper") and mn.y < -20: ov("RV_ov_tray_%s" % nm, R["tray"], (mn.x, mn.y, mx.z + 0.02), (mx.x, mx.y, mx.z + 0.06))
    if nm.startswith("Plate_shelf") and mn.y < -20: ov("RV_ov_shelf", R["tray"], (mn.x, mn.y, mx.z + 0.02), (mx.x, mx.y, mx.z + 0.06))
for s in (-1, 1): ov("RV_ov_stairfeet_%d" % (s > 0), R["stair"], (min(s * 7.5, s * 8.5), -FACE - 5.0, 0.03), (max(s * 7.5, s * 8.5), -FACE, 0.06))
for key, v in gpd.items():
    (a0, a1) = v["bb"]; ov("RV_ov_keepout_%s" % key, R["keep"], (a0[0] - 1.5, a0[1] - 1.5, 0.005), (a1[0] + 1.5, a1[1] + 1.5, 0.012))
def overlays(on):
    for o in OV: hide(o, not on)

# ======================= the wake frame (E, halfway) =======================
WAKE = []
def build_wake():
    """v02: halfway: the upper cut cleared (head 3 shows), the lower Choke still in place over head 2, one big block in the air on a taut chain"""
    n, t = FACES["E"]
    parts, _ = build_choke("E", n, t, "Wake_E", d_from=9.0, tag="_wake")
    WAKE.extend(parts)
    zb = BREAK["E"]; base = V3(n * TOWER_R_C, zb + 0.3); Rz = Matrix.Rotation(math.atan2(n.y, n.x), 3, "Z")
    top = base + Vector((0, 0, 5.0)); tip = V3(Q(n, t, 8.4, 0.0, 0), zb + 5.8)
    mast = beam("RV_wake_E_crane_mast", M["bronze_dk"], base, top, 0.34, cname="Wake_E")
    jib = beam("RV_wake_E_crane_jib", M["bronze_dk"], top, tip, 0.28, cname="Wake_E")
    blk_c = V3(Q(n, t, 8.4, 0.0, 0), 25.6)            # in the air over the cut (the cut top is about 21-22 m), out from the stubs
    chain = beam("RV_wake_E_crane_chain", M["flue"], tip, blk_c + Vector((0, 0, 0.95)), 0.14, cname="Wake_E")   # vertical: taut
    blk = obj_box("RV_wake_E_block_lifted", R["rubble"], blk_c, (2.0, 1.5, 1.1), "Wake_E", Rz @ Matrix.Rotation(0.12, 3, "Z"))
    tongs = obj_box("RV_wake_E_tongs", M["bronze_dk"], blk_c + Vector((0, 0, 0.72)), (1.3, 0.2, 0.45), "Wake_E", Rz @ Matrix.Rotation(0.12, 3, "Z"))
    WAKE.extend([mast, jib, chain, blk, tongs])
    for o in WAKE: hide(o)
    RP["wake_E"] = {"cleared_to_d": 9.0, "block_air_z": 25.6, "chain": "vertical (taut)", "head3": "shows", "lower_choke": "in place over head 2"}
build_wake()
def wake_on(on):
    for o in WAKE: hide(o, not on)
    for nm in RP["choke"]["E"]["objects"]: hide(bpy.data.objects[nm], on)

# ======================= the HEART VIEW (mock-up) =======================
HV = {}
def master_copy(tag, at):
    objs = []
    for part in ("body", "head"):
        src = bpy.data.objects["Master_ground_%s" % part]; o = src.copy(); o.data = src.data; o.name = "RV_HV_master_%s_%s" % (tag, part)
        for c in o.users_collection: c.objects.unlink(o)
        rcoll("Heart_view").objects.link(o)
        mn, mx = bounds(src); foot = Vector(((mn.x + mx.x) / 2, (mn.y + mx.y) / 2, 0.0))
        o.matrix_world = Matrix.Translation(Vector(at) - foot) @ src.matrix_world; objs.append(o)
    bm = bmesh.new()
    bmesh.ops.create_circle(bm, cap_ends=False, segments=32, radius=0.75)
    ring = bmesh.new();
    for r0, r1 in ((0.62, 0.78),):
        for k in range(32):
            a0, a1 = k * 2 * math.pi / 32, (k + 1) * 2 * math.pi / 32
            vs = [ring.verts.new((r * math.cos(a), r * math.sin(a), 0.03)) for r, a in ((r0, a0), (r1, a0), (r1, a1), (r0, a1))]
            ring.faces.new(vs)
    bm.free()
    cur = mk("RV_HV_cursor_%s" % tag, ring, R["cursor"], "Heart_view"); cur.location = Vector(at); objs.append(cur)
    for o in objs: hide(o)
    return objs
def cut_box(cam, target, w, h, near):
    """the Heart view cut volume: a box along the camera -> Master line (view axis for the ortho camera), from 'near' metres in front
       of the Master's mid-height back toward the camera; width w (camera right) x height h (camera up)"""
    R3 = cam.matrix_world.to_3x3(); right = R3 @ Vector((1, 0, 0)); up = R3 @ Vector((0, 1, 0)); back = R3 @ Vector((0, 0, 1))
    c0 = Vector(target) + back * near; L = 400.0
    bm = bmesh.new(); vs = []
    for a in (0, L):
        for sx, sy in ((-1, -1), (1, -1), (1, 1), (-1, 1)): vs.append(bm.verts.new(c0 + back * a + right * sx * w / 2 + up * sy * h / 2))
    bm.faces.new(vs[:4][::-1]); bm.faces.new(vs[4:])
    for i in range(4):
        j = (i + 1) % 4; bm.faces.new([vs[i], vs[j], vs[4 + j], vs[4 + i]])
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    o = mk("RV_HV_cutbox", bm, R["fill"], "Heart_view"); hide(o); o.display_type = "WIRE"
    return o, (c0, right, up, back, w, h, L)
def in_box(p, B):
    c0, right, up, back, w, h, L = B; d = p - c0
    return abs(d.dot(right)) <= w / 2 and abs(d.dot(up)) <= h / 2 and 0 <= d.dot(back) <= L
def bbox_hits_box(o, B):
    mn, mx = bounds(o); pts = [Vector((x, y, zz)) for x in (mn.x, mx.x) for y in (mn.y, mx.y) for zz in (mn.z, mx.z)]
    c0, right, up, back, w, h, L = B
    for ax, lim, lo in ((right, w / 2, -w / 2), (up, h / 2, -h / 2), (back, L, 0.0)):
        vals = [(p - c0).dot(ax) for p in pts]
        if max(vals) < lo or min(vals) > lim: return False
    return True
def is_stone_obj(o):
    ms = [s_.material for s_ in o.material_slots if s_.material]
    return bool(ms) and any(m.get("section") == "stone" for m in ms)
NEVER = ("RV_HV_", "Master", "Scale", "RV_ov", "Cam_")
HV_STATE = {}
def heart_on(cam, target, w=8.0, h=8.0, near=1.6, extra_targets=()):
    """stone in the box: closed shapes get a clean boolean cut (fill on the cut faces); open stone decals in the box are hidden; cast stays"""
    bpy.context.view_layer.update()
    box, B = cut_box(cam, target, w, h, near)
    body = bpy.data.objects["TG_body"]; secb = sec_body()
    for o in secb:
        for c in o.users_collection: c.objects.unlink(o)
        rcoll("Heart_view").objects.link(o)
    hide(body); cutobjs, hidden = [], []
    closed = set(o.name for o in secb) | {o.name for o in bpy.data.objects if o.name.startswith(("RV_N_choke", "RV_E_choke", "RV_W_choke", "RV_N_stub_half", "RV_E_stub_half",
                                                                                             "RV_W_stub_half", "TG_tower_S_half"))} | set(extra_targets)
    for o in list(bpy.data.objects):
        if o.type != "MESH" or o.hide_render or o.name.startswith(NEVER) or o == box: continue
        if not bbox_hits_box(o, B): continue
        if o.name in closed:
            md = o.modifiers.new("HV_cut", "BOOLEAN"); md.operation = "DIFFERENCE"; md.object = box; md.solver = "EXACT"
            try: md.material_mode = "TRANSFER"
            except Exception: pass
            if "rubble" in o.name or "Stair" in o.name or "blocks" in o.name:
                try: md.use_self = True
                except Exception: pass
            cutobjs.append(o)
        elif is_stone_obj(o) or any(s_.material and s_.material.get("section") == "decal" for s_ in o.material_slots):
            mn, mx = bounds(o)
            if in_box((mn + mx) / 2, B):
                hide(o); hidden.append(o.name)
    bpy.context.view_layer.update()
    lines = section_lines(cutobjs)
    HV_STATE.update(box=box, secb=secb, cut=cutobjs, hidden=hidden, lines=lines)
    return {"cut_closed_stone": sorted(o.name for o in cutobjs)[:40], "n_cut": len(cutobjs), "hidden_open_stone_decals": len(hidden), "section_line_segments": lines["segments"]}
def section_lines(objs):
    """the thin dark-bronze section line: the edges where the fill (cut face) meets the stone surface"""
    dg = bpy.context.evaluated_depsgraph_get(); bm = bmesh.new(); nseg = 0
    for o in objs:
        oe = o.evaluated_get(dg); me = oe.to_mesh()
        mats = [m.name if m else "" for m in me.materials]
        isfill = [mats[p.material_index] == R["fill"].name if p.material_index < len(mats) else False for p in me.polygons]
        if not any(isfill): oe.to_mesh_clear(); continue
        ef = {}
        for p in me.polygons:
            for ek in p.edge_keys: ef.setdefault(ek, []).append(p.index)
        mw = o.matrix_world
        for (a, b), ps in ef.items():
            if len(ps) < 2: continue
            fl = [isfill[i] for i in ps]
            if any(fl) and not all(fl):
                pa = mw @ me.vertices[a].co; pb = mw @ me.vertices[b].co; L = (pb - pa).length
                if L < 0.05: continue
                rbox(bm, (pa + pb) / 2, (0.16, 0.16, L + 0.06), (pb - pa).normalized().to_track_quat("Z", "Y").to_matrix()); nseg += 1
        oe.to_mesh_clear()
    o = mk("RV_HV_section_line", bm, R["secline"], "Heart_view")
    return {"obj": o, "segments": nseg}
def heart_off():
    for o in HV_STATE.get("cut", []):
        md = o.modifiers.get("HV_cut")
        if md: o.modifiers.remove(md)
    for o in HV_STATE.get("secb", []): me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    for nm in HV_STATE.get("hidden", []): hide(bpy.data.objects[nm], False)
    for k in ("box",):
        o = HV_STATE.get(k)
        if o: me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
    ln = HV_STATE.get("lines")
    if ln: me = ln["obj"].data; bpy.data.objects.remove(ln["obj"]); bpy.data.meshes.remove(me)
    hide(bpy.data.objects["TG_body"], False); HV_STATE.clear()
def master_seen(cam, objs):
    dg = bpy.context.evaluated_depsgraph_get(); org_dir = (cam.matrix_world.to_3x3() @ Vector((0, 0, -1))).normalized(); seen = 0; tot = 0; by = {}
    for o in objs[:2]:
        mn, mx = bounds(o)
        for fx in (0.25, 0.5, 0.75):
            for fz in (0.2, 0.5, 0.8):
                p = Vector((mn.x + (mx.x - mn.x) * fx, (mn.y + mx.y) / 2, mn.z + (mx.z - mn.z) * fz)); org = p - org_dir * 300; tot += 1
                ok, loc, nrm, idx, ob, mw = sc.ray_cast(dg, org, org_dir, distance=310)
                if ok and ob.name.startswith("RV_HV_master"): seen += 1
                elif ok: by[ob.name] = by.get(ob.name, 0) + 1
    return {"rays": tot, "seen": seen, "blocked_by": dict(sorted(by.items(), key=lambda kv: -kv[1])[:4])}
HVF = {
    "heart1": dict(desc="frame 1 (build view, iso 35 / 45): the Master in the N Heart Court, behind the court wall and the NE body: the cut opens the stone to them",
                   target=(0.0, -20.5, Z0 + 0.9), at=(0.0, -20.5, Z0), yaw=45, pitch=35, ortho=36, look=(-5.0, -14.0, Z0 + 4.0)),
    "heart2": dict(desc="frame 2 (build view, iso 35 / 45, choked face): the Master in the W Heart Court, behind the court wall and the SW body: the cut opens the stone",
                   target=(20.5, 0.0, Z0 + 0.9), at=(20.5, 0.0, Z0), yaw=45, pitch=35, ortho=36, look=(14.0, 5.0, Z0 + 4.0)),
    "heart3": dict(desc="frame 3 (edge close-up): the box slices stairs A (stone) next to the Master; cut faces filled, the section line on the edge",
                   target=(-6.4, 30.4, 0.9), at=(-6.4, 30.4, 0.0), yaw=180, pitch=35, ortho=16, extra=("StairA_stone", "Step0_v03", "Step1")),
    "heart4": dict(desc="frame 4: the Master in the S Heart Court behind the S flywheel (cast, never cut): the silhouette outline shows them",
                   target=(0.0, 18.4, 5.3), at=(0.0, 18.4, Z0), yaw=180, pitch=35, ortho=30),
}

# ======================= renders =======================
LAB = {}
def lab(view, cam, items): LAB[view] = {k: px(cam, p) for k, p in items.items()}
for r in RENDERS:
    if not want(r): continue
    if r in ("far_s", "far_e", "plaza", "iso"): render(cams[r], r)
    elif r == "close_s":
        lab(r, cams[r], {"ice on the jackets": (0, 13.5, 10.5), "snow on the deck": (1.5, 11.0, 8.2), "cracked S tower": (0, 6.0, 27.0), "frost on the rockers": (0, 10.5, 15.6),
                         "missing cap block": (-0.9, 5.7, 31.0), "sooted bridge": (0, 5.5, 21.6)})
        render(cams[r], r)
    elif r == "close_e":
        lab(r, cams[r], {"the Choke": (-6.0, 0, 18.5), "head 2 half-buried": (-10.5, 0, 15.0), "head 1 clear": (-13.5, 0, 13.0), "bent rocker": (-10.5, 0.8, 15.8),
                         "stub (broken 26.4 m)": (-4.5, 0, 26.6), "cast rungs above the break": (-3.9, 0, 28.0), "crane tip": (-5.7, 0, 27.2), "sooted bridge": (-5.0, 0, 21.6),
                         "spill at the cut lips": (-12.8, 5.6, 17.0)})
        render(cams[r], r)
    elif r == "north_foot":
        overlays(True)
        lab(r, cams[r], dict([(k.replace("_", " "), (c.x, c.y, 0.5)) for k, c in PIECES.items()] + [("walk lane (row 5)", (0, -29.0, 0.1)), ("bot feed rows 6-7", (12, -30.5, 0.1)),
                                                                                                   ("stair feet", (8.0, -26.0, 0.1))]))
        render(cams[r], r); overlays(False)
    elif r == "summit":
        lab(r, cams[r], {"bare seat: the Turn carved": (0, 0, SEAT_Z), "1-3-4-2 dots": (1.75, 2.55, SEAT_Z), "S tower (whole, cracked)": (0, 4.5, 31), "stub N": (0, -4.5, 26),
                         "stub E": (-4.5, 0, 26), "stub W": (4.5, 0, 26), "burn rays": (5.5, 5.5, 22.0), "chipped corner": (SUM_HALF, SUM_HALF, 22.0)})
        render(cams[r], r)
    elif r in ("stairs_tp", "stairs_iso"):
        if r == "stairs_tp":
            dg = bpy.context.evaluated_depsgraph_get(); cam = cams[r]; hits = {"stone": 0, "other": 0}; oth = {}
            mw = stairs.matrix_world; sbm = bmesh.new(); sbm.from_mesh(stairs.data); sbm.faces.ensure_lookup_table()
            samp = [mw @ f.calc_center_median() for f in sbm.faces if (mw.to_3x3() @ f.normal).z > 0.95 and (mw @ f.calc_center_median()).y > 20.5 and (mw @ f.calc_center_median()).x > 0][:60]
            sbm.free()
            for p in samp:
                dv = p - cam.location; ok, loc, nrm, idx, ob, mw2 = sc.ray_cast(dg, cam.location, dv.normalized(), distance=dv.length + 0.3)
                if ok and (is_stone_obj(ob) or any(s_.material and s_.material.get("section") == "decal" for s_ in ob.material_slots)): hits["stone"] += 1
                elif ok: hits["other"] += 1; oth[ob.name] = oth.get(ob.name, 0) + 1
            F["6_stairs_read_stone"] = {"PASS": hits["stone"] >= 0.9 * max(1, len(samp)), "samples": len(samp), "hits": hits, "other": oth,
                                        "note": "rays from the 3rd-person stairs camera to the S stair treads: they land on stone (stairs or the stone rubble); judged by eye on the board too"}
        render(cams[r], r)
    elif r == "wake_e":
        wake_on(True)
        lab(r, cams[r], {"block in the air (taut chain)": (-8.4, 0, 26.4), "head 3 showing": (-7.5, 0, 16.7), "upper cut cleared": (-5.0, 0, 19.0),
                         "lower Choke in place": (-11.0, 0, 13.0), "stub E": (-4.5, 0, 26.0)})
        render(cams[r], r); wake_on(False)
    elif r.startswith("heart"):
        key = r[:-5] if r.endswith("_mask") else r; cfg = HVF[key]
        cam = cams.get(key) or iso_cam("Cam_rv_%s" % key, cfg.get("look", cfg["target"]), cfg["yaw"], cfg["pitch"], cfg["ortho"]); cams[key] = cam
        mobj = master_copy(key, cfg["at"])
        if r.endswith("_mask"):
            keep = set(o.name for o in mobj); was = {}
            for o in bpy.data.objects:
                if o.type in ("MESH", "CURVE") and o.name not in keep: was[o.name] = o.hide_render; o.hide_render = True
            for o in mobj: o.hide_render = False
            ft = sc.render.film_transparent; sc.render.film_transparent = True
            render(cam, r)
            sc.render.film_transparent = ft
            for nm, h_ in was.items(): bpy.data.objects[nm].hide_render = h_
        else:
            for o in mobj: hide(o, False)
            info = heart_on(cam, cfg["target"], extra_targets=cfg.get("extra", ()))
            info["master_seen"] = master_seen(cam, mobj); info["desc"] = cfg["desc"]; HV[key] = info
            lab(r, cam, {"Master": cfg["at"]})
            render(cam, r); heart_off()
        for o in mobj: bpy.data.objects.remove(o)
RP["heart_view"] = HV
RP["heart_view_tag_list"] = {"cut (stone)": "courses, terraces, court walls, summit, tower shafts, the Choke rubble (materials: %s)" % ", ".join(RP["section_tags"]["stone"]),
                             "stays (cast)": "the 4 engines (jackets, heads, pistons, rockers, rods, crank, grates, manifolds), flywheels, Casting Wheels, the Governor and its pieces, "
                                             "the bronze bridges, cranes, rungs, Port, Lectern and lever",
                             "never cut": "the Master, the cursor and the Master's builds", "decals": "snow, frost, soot, stains: hidden where they sit inside the cut",
                             "fill": "RV_heart_cutfill: near-black, rough, noise bump (never hollow), clearly darker than the stone; the section line RV_heart_secline: bronze, 0.16 m, no glow",
                             "outline": "the silhouette outline is the backup only: frame 4, where cast (the S flywheel) hides the Master",
                             "objects": {k: sorted(o.name for o in bpy.data.objects if o.type == "MESH" and not o.hide_render and family(o.name) != "xray" and
                                                   ((k == "stone") == is_stone_obj(o)))[:400] for k in ("stone", "cast")}}
REPORT["labels_px"] = LAB
REPORT["cams"] = {k: {"loc": [round(v, 2) for v in c.location], "lens": c.data.lens, "ortho": c.data.ortho_scale if c.data.type == "ORTHO" else None} for k, c in cams.items()}
F["8a_systems"] = {"PASS": F["5_governor_pieces_clear"]["PASS"] and F["3_rev_xray_sees_through"]["PASS"], "note": "pieces art only, sunk, lane-safe; Choke section-compatible; wake state woken[4] is a Coder task"}
F["ALL_PASS"] = all(v.get("PASS", True) is not False for k, v in F.items() if isinstance(v, dict))
REPORT["function_check"] = F
with open(CHECKP, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1, default=str)
print("CHECK", json.dumps(F, default=str)[:3500], flush=True)
if SAVE:
    bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND, flush=True)
print("DONE", flush=True)
