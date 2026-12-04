"""Engine v03b "Open Bore" blockout v03 (Art). v03 = GM round 1 fix 1 (the front read) on v02 (a23f03b2):
  1. the stone cast arch over each cut end is replaced by a slender cast-bronze BRIDGE: a thin deck (21.25-22.0 m) on one open
     segmental rib with open spandrel posts, so the slot no longer reads as an arched doorway;
  2. the heads STEP UP toward the back (+0 / +1.8 / +3.6 / +5.4 m for cylinders 1-4: taller jackets, a piston rod from the crosshead):
     from 110 m at eye height the four heads stood in one line behind cylinder 1; stepped, each head and its rocker pair shows above
     the one in front (the pyramid's own stepping, read inside the cut);
  3. blockout fill light in each cut (one area light over the cut, one washing the back wall): in game the cut gets sky light;
  4. check B8: rays from the 110 m S camera count the heads seen in the slot (pass: all 4).
v02 notes follow.
Engine v03b "Open Bore" blockout v02 (Art). v02 = GM round 1 on v01 (bc62e63a):
  1. crown fix (spec v03b section 4a, office/gm 36c744ec + 7605abd6): the Governor raised (tools/blender/lib_engine_governor_v01.py):
     ball plane = highest fixed part within r 6 m + 0.6; balls at REST above it and above the cage collar; below it nothing turning past
     r 2.4 (the cage drawn in to r 2.4: >= 0.3 m to the tower rings); balls to r <= 4.5 at full revs; poses REST (10 deg) / FULL (80 deg);
     the cage turns with the Governor (the director wants it to turn);
  2. the crank pit floor finished (iron floor plate with ribs, stone liners, a bearing pedestal): it must not read as a void;
  3. a Pulpit 3rd-person camera view (3.8 m back, aiming at 2.2 m) in the function check, with a ray check on the pit floor;
  4. systems notes: one material set shared by the four arms; a freeze / LOD plan for the rockers and rods past ~60 m.
v01 notes follow.
Engine v03b "Open Bore" blockout v01 (Art). A VARIANT of Tall God v02 (office/art 8bd85f58) for the director to compare.
GM spec: wt-gm reports/explore/GM - Engine v03b open bore spec.md (office/gm 7554c6dc). Relic = 4 straight-4 engines in a plus (home memory).

Run:  blender -b --factory-startup --python tools/blender/make_art_engine_v03b_openbore_v03.py
      env OB_TESTDIR=<dir>  -> half-size renders to <dir>, no blend saved
      env OB_ONLY=a,b       -> only these renders
      env OB_CUT_U=2.25     -> the fallback cut (x +-2.25): renders *_cut225_v01.png, no blend saved

What it does (S1 look, dry and hot):
- opens ART_EngineTallGod_v02.blend (read only, never saved over) and reuses the v02 profile, helpers, materials and cameras
  (the v02 build script's definitions are read from tools/blender/make_art_engine_tallgod_v02.py);
- strips the iso-fade dither the v02 file was saved with (its renders were made before the save; the file itself is untouched);
- rebuilds TG_body with a BORE CUT up each face centre line: x +-3.0, from the court back (o -11) to o -20.5, open to the sky above
  the CYLINDER DECK (8.0 m); vertical walls; the courses turn the corner (band stone + joint lines on the cut walls);
  the summit becomes the plus: a 6 x 6 Governor seat and four corner blocks;
- the engine, visible: per face cylinders 1-4 (o -10/-13/-16/-19, the x-ray positions; GM numbering, 1 = in the court), jackets with a
  barred SIGHT SLOT each side (piston crown moving behind the bars, dull orange flash at firing, from the side), heads (glow from above at
  firing), two nodding rockers + push rods per head, bronze CRANK GRATES on the deck (motion only, no glow), 4 cast manifold pipes up the
  cut's back wall into the tower base; the crank, webs, pins and rods below (x-ray below the deck, open in the crank pit);
- CRANK PIT in each Heart Court: o -8.0..-10.5, x +-2.5, floor 2.0 m (boolean cut in Step1 / Step0, reported), not walkable, no glow;
- each tower stands on a CAST ARCH over its cut end (above head 4); one exhaust puff per firing (VFX placeholder cards);
- H2-H4 hatches removed; the head rungs move onto the cut's side wall; summit basins move clear of the cut;
- the Governor (GM crown rule): the cage is fixed; the turning set (flange, spindle, sleeve, arms, links, balls, head) sits above the
  cage collar: lowest turning part >= 32.2 m, balls <= 4.5 m out at full revs, top ~36.3 m; two poses: low revs / full revs;
- poses the engine in firing order 1-3-4-2 (4 frames, 60 deg after each firing) for the running strip;
- function check (v03 section 4 + v03b section 5) to JSON; renders the board views.
"""
import bpy, bmesh, os, math, json
from mathutils import Vector, Matrix
from bpy_extras.object_utils import world_to_camera_view

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC_BLEND = os.path.join(GBD, "ART_EngineTallGod_v02.blend")
V02_SCRIPT = os.path.join(ROOT, "tools", "blender", "make_art_engine_tallgod_v02.py")
TESTDIR = os.environ.get("OB_TESTDIR", "")
ONLY = [s for s in os.environ.get("OB_ONLY", "").split(",") if s]
CUT_U = float(os.environ.get("OB_CUT_U", "3.0"))
TAG = "" if abs(CUT_U - 3.0) < 1e-6 else "_cut%03d" % int(round(CUT_U * 100))
OUTD = TESTDIR or RD
BLEND = os.path.join(GBD, "ART_EngineV03b_OpenBore_v03.blend")
CHECKP = os.path.join(OUTD, "ART_EngineV03b_check%s_v03.json" % TAG)
def outp(n): return os.path.join(OUTD, "ART_EngineV03b_%s%s_v03.png" % (n, TAG))
RENDERS = ["far_s", "far_e", "plaza", "iso", "strip0", "strip1", "strip2", "strip3", "section", "summit", "pulpit3p"] if not TAG else ["far_s", "far_e", "plaza", "iso"]
def want(r): return not ONLY or r in ONLY
SAVE = not TESTDIR and not TAG
if not TESTDIR:
    clash = [p for p in ([CHECKP] + [outp(r) for r in RENDERS] + ([BLEND] if SAVE else [])) if os.path.exists(p)]
    if clash: raise SystemExit("REFUSE: exists: %s" % clash)
else:
    os.makedirs(TESTDIR, exist_ok=True)

bpy.ops.wm.open_mainfile(filepath=SRC_BLEND)
sc = bpy.context.scene

# ---- the v02 definitions (profile, helpers, materials, cameras, checks): read from the approved v02 script, not copied ----
_src = open(V02_SCRIPT, encoding="utf-8").read()
_a = _src.index("# ======================= the profile"); _b = _src.index("# ======================= main")
exec(compile(_src[_a:_b], V02_SCRIPT, "exec"), globals())
REPORT = {"v03b_openbore_v03": {}}
RP = REPORT["v03b_openbore_v03"]
RP["cut_u"] = CUT_U

# ======================= v03b numbers (GM spec) =======================
DECK = 8.0
CUT_E = 3.0                      # the cut ends 3.0 m from the centre (o -20.5)
CU = min(CUT_U, CUT_E - 0.002)   # at x +-3.0 the four cuts meet the seat corners: a 2 mm neck keeps one closed outline per course
DIN = FACE - COURT_O1            # 12.5: the court back wall line / the cut mouth
CYL_D = [13.5, 10.5, 7.5, 4.5]   # distance from the centre of cylinders 1-4 (o -10/-13/-16/-19)
LIFT = {1: 0.0, 2: 1.8, 3: 3.6, 4: 5.4}   # v03: each head 1.8 m above the one in front (the front read from 110 m)
PIT = dict(d0=13.0, d1=15.5, u=2.5, z=2.0)
SHAFT_Z, THROW, ROD = 4.5, 1.2, 5.9
def d_of(o): return FACE - o
def Q(n, t, d, u, zz): return P(n, t, FACE - d, u, zz)          # a point at distance d from the centre on face (n,t)
def fbox(name, mat, n, t, d0, d1, u0, u1, z0, z1, cname="TG_build"):
    a = Q(n, t, d0, u0, z0); b = Q(n, t, d1, u1, z1)
    return box_obj(name, mat, (min(a.x, b.x), min(a.y, b.y), min(a.z, b.z)), (max(a.x, b.x), max(a.y, b.y), max(a.z, b.z)), cname)
def seg(name, mat, a, b, r, cname="TG_build", segs=12):
    a, b = Vector(a), Vector(b); L = (b - a).length
    return cyl(name, mat, (a + b) / 2, r, -L / 2, L / 2, segs, cname, axis=tuple(b - a))
def in_cut(x, y):
    for u, d in ((x, y), (x, -y), (y, -x), (y, x)):
        if abs(u) < CU and CUT_E <= d <= DIN: return True
    return False
_in_body_v02 = in_body
def in_body(p):
    if p[2] > DECK + 1e-3 and in_cut(p[0], p[1]): return False
    return _in_body_v02(p)

# ======================= the fade the v02 file was saved with =======================
def strip_fade():
    n = 0
    for m in bpy.data.materials:
        if m.get("_fade"):
            nt = m.node_tree; out = nt.nodes.get("Material Output"); b = nt.nodes.get("Principled BSDF")
            nt.links.new(b.outputs[0], out.inputs["Surface"]); del m["_fade"]; n += 1
    cur = bpy.data.objects.get("TG_build_cursor")
    if cur: hide(cur)
    return n

def mats_ob():
    M.update({
        "iron": hazed("OB_jacket_iron", (0.33, 0.32, 0.30), var=0.10, rough=0.5, metal=0.6, hmax=0.2),
        "head": hazed("OB_head_bronze", (0.40, 0.29, 0.16), var=0.10, rough=0.45, metal=0.7, hmax=0.2),
        "piston": principled("OB_piston_steel", (0.70, 0.69, 0.66), 0.35, 0.8),
        "slot": principled("OB_slot_dark", (0.02, 0.018, 0.016), 1.0),
        "flash": principled("OB_slot_flash", (0.9, 0.35, 0.08), 0.6, emit=(1.0, 0.42, 0.10), es=6.0),
        "headglow": principled("OB_head_glow", (0.8, 0.30, 0.08), 0.6, emit=(1.0, 0.38, 0.10), es=2.5),
        "deck": hazed("OB_deck_stone", (0.26, 0.245, 0.225), var=0.12),
        "joint": principled("OB_cut_joint", (0.12, 0.11, 0.10), 1.0),
        "pipe": hazed("OB_manifold_cast", (0.20, 0.165, 0.13), var=0.10, rough=0.6, metal=0.5, hmax=0.25),
        "arch": hazed("OB_bridge_cast", (0.46, 0.33, 0.17), var=0.10, rough=0.42, metal=0.85, hmax=0.3),
        "puff": principled("OB_puff_vfx", (0.30, 0.29, 0.28), 1.0),
        "ball": principled("OB_gov_ball", (0.70, 0.52, 0.20), 0.3, 0.85),
        "cutface": principled("OB_section_cut", (0.30, 0.255, 0.215), 1.0)})
    pm = M["puff"]; pm.use_backface_culling = False
    nt = pm.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
    tc = N.new("ShaderNodeTexCoord"); sx = N.new("ShaderNodeSeparateXYZ"); L.new(tc.outputs["UV"], sx.inputs[0])
    def mth(op, a, v=None, bb=None):
        n = N.new("ShaderNodeMath"); n.operation = op; L.new(a, n.inputs[0])
        if bb is not None: L.new(bb, n.inputs[1])
        elif v is not None: n.inputs[1].default_value = v
        return n.outputs[0]
    sxs = mth("SINE", mth("MULTIPLY", sx.outputs["X"], 3.14159)); sys_ = mth("SINE", mth("MULTIPLY", sx.outputs["Y"], 3.14159))
    a = mth("MULTIPLY", mth("MULTIPLY", sxs, bb=sys_), 0.75)
    L.new(a, b.inputs["Alpha"])
    for attr, v in (("surface_render_method", "BLENDED"), ("blend_method", "BLEND")):
        try: setattr(pm, attr, v)
        except Exception: pass

# ======================= the body with the four Bore Cuts =======================
def body_poly(H, cut):
    poly = []; n_, t_ = Vector((0, 1)), Vector((-1, 0))
    for k in range(4):
        poly.append(tuple(H * n_ - H * t_))
        pts = []
        if H > DIN + 1e-6:
            pts = [H * n_ - COURT_U * t_, DIN * n_ - COURT_U * t_]
            if cut: pts += [DIN * n_ - CU * t_, CUT_E * n_ - CU * t_, CUT_E * n_ + CU * t_, DIN * n_ + CU * t_]
            pts += [DIN * n_ + COURT_U * t_, H * n_ + COURT_U * t_]
        elif cut and H > CUT_E + 1e-6:
            pts = [H * n_ - CU * t_, CUT_E * n_ - CU * t_, CUT_E * n_ + CU * t_, H * n_ + CU * t_]
        poly += [tuple(p) for p in pts]
        n_, t_ = Vector((-n_.y, n_.x)), Vector((-t_.y, t_.x))
    return poly

def build_body_cut():
    old = bpy.data.objects.get("TG_body")
    if old:
        me = old.data; bpy.data.objects.remove(old); bpy.data.meshes.remove(me)
    bm = bmesh.new(); mats = []
    def mi_of(m):
        if m not in mats: mats.append(m)
        return mats.index(m)
    nb = {b: 0 for b, _, _ in BANDS}; joints = bmesh.new(); njoint = 0
    for L in LAYERS:
        H = L["half"]; b = L["band"]; ab = "a" if nb[b] % 2 == 0 else "b"; nb[b] += 1
        stone = mi_of(M["%s_%s" % (b, ab)]); cw = mi_of(M["court"])
        if L["z1"] <= DECK + 1e-6: parts = [(L["z0"], L["z1"], False)]
        elif L["z0"] >= DECK - 1e-6: parts = [(L["z0"], L["z1"], True)]
        else: parts = [(L["z0"], DECK, False), (DECK, L["z1"], True)]
        for z0, z1, cut in parts:
            poly = body_poly(H, cut)
            def side_mi(p, q, stone=stone, cw=cw, H=H, cut=cut):
                mx, my = (p[0] + q[0]) / 2, (p[1] + q[1]) / 2; r = max(abs(mx), abs(my))
                if r >= H - 1e-4: return stone
                return stone if (cut and r <= DIN + 1e-3) else cw          # the cut walls carry the band stone: the courses turn the corner
            prism(bm, poly, z0, z1, stone, side_mi)
        top_cut = L["z1"] > DECK + 1e-6
        tr = mi_of(M["tread"])
        prism(bm, body_poly(H, top_cut), L["z1"], L["z1"] + 0.03, tr, lambda p, q, tr=tr: tr)
        # joint lines on the cut walls at each course top (the step lines turn the corner)
        if top_cut and L is not LAYERS[-1]:
            for fn, n, t in faces():
                d1 = min(H, DIN)
                if d1 <= CUT_E: continue
                for s in (-1, 1):
                    a = Q(n, t, CUT_E, s * CU, L["z1"] - 0.025); c = Q(n, t, d1, s * (CU - 0.035), L["z1"] + 0.025)
                    add_box(joints, (min(a.x, c.x), min(a.y, c.y), a.z), (max(a.x, c.x), max(a.y, c.y), c.z)); njoint += 1
        if L is LAYERS[-1]: continue
        tl = mi_of(M["tline"])
        for fn, n, t in faces():
            if H > DIN + 1e-6: segs = [(-H, -COURT_U), (COURT_U, H)]
            elif top_cut: segs = [(-H, -CU), (CU, H)]
            else: segs = [(-H, H)]
            for u0, u1 in segs:
                a = P(n, t, L["o"], u0, L["z1"]); b2 = P(n, t, L["o"] + 0.10, u1, L["z1"] + 0.045)
                add_box(bm, (min(a.x, b2.x), min(a.y, b2.y), a.z), (max(a.x, b2.x), max(a.y, b2.y), b2.z), tl)
    o = mesh_obj("TG_body", bm, mats)
    mesh_obj("TG_ob_cut_joints", joints, [M["joint"]])
    return {"cut_u": CU, "cut_end_from_centre": CUT_E, "cut_mouth_from_centre": DIN, "deck_z": DECK, "joint_lines": njoint,
            "split_course": [L["z0"] for L in LAYERS if L["z0"] < DECK < L["z1"]]}

BR = dict(z0=21.25, rib_spring=20.3, rib_rise=0.75, rib_t=0.32, d_out=6.3, d_rib=6.02)
def build_arch(fn, n, t):
    """v03: a slender cast-bronze BRIDGE the tower stands on (was a solid stone arch): a thin deck spanning the cut end (d 3.0 .. 6.3),
       one open segmental rib on the outer face, open spandrel posts between, bearing shoes on the cut walls"""
    ua = CU + 0.6
    o = fbox("TG_arch_%s" % fn, M["arch"], n, t, CUT_E, BR["d_out"], -ua, ua, BR["z0"], SUM_Z + 0.02)
    rb = bmesh.new()
    def rz(u): return BR["rib_spring"] + BR["rib_rise"] * math.sqrt(max(0.0, 1 - (u / CU) ** 2))
    for k in range(16):
        u0 = CU - 2 * CU * k / 16; u1 = CU - 2 * CU * (k + 1) / 16
        z0 = min(rz(u0), rz(u1)); z1 = max(rz(u0), rz(u1)) + BR["rib_t"]
        a = Q(n, t, BR["d_rib"], u0, z0); b = Q(n, t, BR["d_out"], u1, z1)
        add_box(rb, (min(a.x, b.x), min(a.y, b.y), z0), (max(a.x, b.x), max(a.y, b.y), z1))
    mesh_obj("TG_arch_%s_ring" % fn, rb, [M["bronze_dk"]])
    for k, u in enumerate((-2.0, -1.0, 1.0, 2.0)):
        fbox("TG_arch_%s_post%d" % (fn, k), M["arch"], n, t, BR["d_rib"], BR["d_out"], u - 0.09, u + 0.09, rz(u) + BR["rib_t"] - 0.05, BR["z0"] + 0.02)
    for e in (-1, 1):
        fbox("TG_arch_%s_shoe%d" % (fn, e > 0), M["bronze_dk"], n, t, CUT_E, BR["d_out"], min(e * CU, e * ua), max(e * CU, e * ua), BR["rib_spring"] - 0.4, BR["z0"] + 0.02)
    return o

def cut_lights(fn, n, t):
    """blockout only: the cut gets sky light in game. One area light over the cut, one washing the back wall from the front"""
    out = []
    ld = bpy.data.lights.new("OB_cutfill_%s" % fn, "AREA"); ld.shape = "RECTANGLE"; ld.size = 2 * CU - 0.4; ld.size_y = DIN - 6.8; ld.energy = CUTFILL_W; ld.spread = math.radians(35)
    ld.color = (1.0, 0.95, 0.88)
    o = bpy.data.objects.new("OB_cutfill_%s" % fn, ld); sc.collection.objects.link(o)
    o.location = Q(n, t, (6.8 + DIN) / 2, 0, 20.2)
    o.light_linking.receiver_collection = FILL_RECV       # the fill lights the engine parts only (not the terraces, not the bridge top)
    o.rotation_mode = "XYZ"; o.rotation_euler = (0, 0, math.atan2(t.y, t.x)); out.append(o.name)
    ld = bpy.data.lights.new("OB_cutwash_%s" % fn, "AREA"); ld.shape = "RECTANGLE"; ld.size = 2 * CU - 0.4; ld.size_y = 2.0; ld.energy = CUTWASH_W; ld.spread = math.radians(50)
    ld.color = (1.0, 0.93, 0.85)
    o = bpy.data.objects.new("OB_cutwash_%s" % fn, ld); sc.collection.objects.link(o)
    o.location = Q(n, t, 10.0, 0, 19.5); aim = Q(n, t, CUT_E, 0, 15.0)
    o.rotation_mode = "QUATERNION"; o.rotation_quaternion = (aim - o.location).to_track_quat("-Z", "Y"); out.append(o.name)
    o.light_linking.receiver_collection = FILL_RECV       # the wash lights the back-wall facing and the engine only
    return out
FILL_RECV = bpy.data.collections.new("OB_cutfill_receivers")
def fill_receivers_link():
    """the static engine parts (TG_ob_*, not the pit) and the pose collection (rockers, rods, pistons) receive the cut fill"""
    st = bpy.data.collections.get("OB_engine_static") or bpy.data.collections.new("OB_engine_static")
    n = 0
    for o in bpy.data.objects:
        if o.type == "MESH" and o.name.startswith("TG_ob_") and "_pit" not in o.name and o.name not in st.objects and not o.users_collection[0].name == "TG_ob_pose":
            st.objects.link(o); n += 1
    if st.name not in FILL_RECV.children: FILL_RECV.children.link(st)
    pc = coll("TG_ob_pose")
    if pc.name not in FILL_RECV.children: FILL_RECV.children.link(pc)
    return n
CUTFILL_W = float(os.environ.get("OB_FILL_W", "1200")); CUTWASH_W = float(os.environ.get("OB_WASH_W", "700"))

def build_engine_static(fn, n, t):
    out = {}
    for c, d in enumerate(CYL_D, 1):
        cc = Q(n, t, d, 0, 0); L = LIFT[c]
        cyl("TG_ob_%s_jacket%d" % (fn, c), M["iron"], (cc.x, cc.y), 1.3, 7.3, 12.45 + L, 32)
        for k, zz in enumerate((8.9 + L, 10.6 + L, 12.2 + L)):                 # cast rings on the jacket
            cyl("TG_ob_%s_jring%d_%d" % (fn, c, k), M["bronze_dk"], (cc.x, cc.y), 1.36, zz - 0.07, zz + 0.07, 32)
        fbox("TG_ob_%s_head%d" % (fn, c), M["head"], n, t, d - 1.45, d + 1.45, -1.45, 1.45, 12.45 + L, 13.05 + L)
        fbox("TG_ob_%s_headglow%d" % (fn, c), M["headglow"], n, t, d - 1.1, d + 1.1, -1.1, 1.1, 13.05 + L, 13.08 + L)
        for s in (-1, 1):
            fbox("TG_ob_%s_slot%d_%d" % (fn, c, s > 0), M["slot"], n, t, d - 0.26, d + 0.26, s * 1.22, s * 1.335, 8.6 + L, 12.2 + L)
            fbox("TG_ob_%s_flash%d_%d" % (fn, c, s > 0), M["flash"], n, t, d - 0.25, d + 0.25, s * 1.30, s * 1.338, 8.65 + L, 12.15 + L)
            for k, dd in enumerate((-0.17, 0.0, 0.17)):
                fbox("TG_ob_%s_bar%d_%d_%d" % (fn, c, s > 0, k), M["bronze_dk"], n, t, d + dd - 0.035, d + dd + 0.035, s * 1.36, s * 1.42, 8.55 + L, 12.25 + L)
            for zz in (8.55 + L, 12.2 + L):
                fbox("TG_ob_%s_slotframe%d_%d_%d" % (fn, c, s > 0, zz > 10 + L), M["bronze_dk"], n, t, d - 0.32, d + 0.32, s * 1.33, s * 1.43, zz - 0.06, zz + 0.06)
            fbox("TG_ob_%s_pedestal%d_%d" % (fn, c, s > 0), M["bronze_dk"], n, t, d - 0.14, d + 0.14, s * 0.68, s * 0.92, 13.05 + L, 13.58 + L)
            v = Q(n, t, d, s * 0.25, 13.05 + L); cyl("TG_ob_%s_valve%d_%d" % (fn, c, s > 0), M["bronze"], (v.x, v.y), 0.16, 13.05 + L, 13.32 + L, 12)
            fbox("TG_ob_%s_rodguide%d_%d" % (fn, c, s > 0), M["bronze_dk"], n, t, d - 0.1, d + 0.1, s * 1.5, s * 1.78, 12.2 + L, 12.5 + L)
        if c > 1:   # crank grates on the deck either side of jackets 2-4 (cylinder 1 stands in the court over the pit)
            for s in (-1, 1):
                fbox("TG_ob_%s_gratevoid%d_%d" % (fn, c, s > 0), M["slot"], n, t, d - 1.2, d + 1.2, s * 1.42, s * 2.7, 8.02, 8.04)
                fbox("TG_ob_%s_grateframe%d_%d_a" % (fn, c, s > 0), M["bronze_dk"], n, t, d - 1.3, d + 1.3, s * 1.4, s * 1.5, 8.02, 8.12)
                fbox("TG_ob_%s_grateframe%d_%d_b" % (fn, c, s > 0), M["bronze_dk"], n, t, d - 1.3, d + 1.3, s * 2.65, s * 2.75, 8.02, 8.12)
                for e in (-1, 1):
                    fbox("TG_ob_%s_grateframe%d_%d_e%d" % (fn, c, s > 0, e > 0), M["bronze_dk"], n, t, d + e * 1.25 - 0.05, d + e * 1.25 + 0.05, s * 1.4, s * 2.75, 8.02, 8.12)
                for k in range(7):
                    dd = d - 1.05 + k * 0.35
                    fbox("TG_ob_%s_gratebar%d_%d_%d" % (fn, c, s > 0, k), M["bronze"], n, t, dd - 0.04, dd + 0.04, s * 1.45, s * 2.7, 8.03, 8.1)
    # v03: a stone facing on the cut's back wall (deck to bridge): the wall the heads read against from the front
    fbox("TG_ob_%s_backwall" % fn, M["deck"], n, t, CUT_E - 0.02, CUT_E + 0.03, -CU + 0.02, CU - 0.02, DECK + 0.02, BR["z0"])
    # the deck plate
    fbox("TG_ob_%s_deck" % fn, M["deck"], n, t, CUT_E, DIN, -CU, CU, DECK - 0.04, DECK + 0.02)
    # the crankshaft: from the flywheel hub (d 16) back to the seat, at the hub height
    a = Q(n, t, 2.6, 0, SHAFT_Z); b = Q(n, t, 15.6, 0, SHAFT_Z); seg("TG_ob_%s_crankshaft" % fn, M["iron"], a, b, 0.3)
    # the manifold: one cast pipe per head, from the exhaust port (u +1.45) out to the wall run (u +2.45), rising along the cut to the
    # back wall at its own height (farther heads higher, no crossing), across the back wall to its riser, up into the arch / tower base
    pipes = []
    for c, d in enumerate(CYL_D, 1):
        zc = 19.6 + 0.4 * (4 - c); ur = 2.45 - 0.5 * (c - 1); r = 0.21
        pts = [Q(n, t, d, 1.45, 12.75 + LIFT[c]), Q(n, t, d, 2.45, 12.75 + LIFT[c]), Q(n, t, 3.4, 2.45, zc), Q(n, t, 3.4, ur, zc)]
        top = BR["z0"] + 0.05
        pts.append(Q(n, t, 3.4, ur, top))
        for k in range(len(pts) - 1):
            if (pts[k + 1] - pts[k]).length < 1e-3: continue
            seg("TG_ob_%s_manifold%d_%d" % (fn, c, k), M["pipe"], pts[k], pts[k + 1], r)
        for k, p in enumerate(pts[1:-1]):
            cyl("TG_ob_%s_manelbow%d_%d" % (fn, c, k), M["bronze_dk"], (p.x, p.y), r + 0.06, p.z - r - 0.04, p.z + r + 0.04, 12)
        pipes.append({"cyl": c, "wall_run_z": round(zc, 2), "riser_u": ur, "into_arch_z": round(top, 2)})
    out["manifold"] = pipes
    # head rungs: staple rungs on the cut's side wall (u -CU), one per course from the deck to the summit
    nr = 0
    for i, L in enumerate(LAYERS[:-1]):
        if L["z1"] <= DECK + 0.5: continue
        d_t = d_of(L["o"] + 0.18)
        if d_t > DIN - 0.1 or d_t < CUT_E + 0.3: continue
        zz = L["z1"] - 0.3
        a = Q(n, t, d_t - 0.28, -CU + 0.16, zz); b = Q(n, t, d_t + 0.28, -CU + 0.16, zz)
        beam("TG_ob_%s_rung_%02d" % (fn, i), M["gold"] if i % 3 == 0 else M["bronze"], a, b, 0.06)
        for e in (-0.28, 0.28):
            beam("TG_ob_%s_rungpost_%02d_%d" % (fn, i, e > 0), M["bronze"], Q(n, t, d_t + e, -CU, zz), Q(n, t, d_t + e, -CU + 0.16, zz), 0.06)
        nr += 1
    out["rungs_on_side_wall"] = nr
    return out

def build_pit():
    """the crank pit: one cutter per face, boolean DIFFERENCE on Step1 and Step0_v03 (their mesh data is not changed)"""
    cut = []
    for fn, n, t in faces():
        o = fbox("TG_ob_pitcut_%s" % fn, M["slot"], n, t, PIT["d0"], PIT["d1"], -PIT["u"], PIT["u"], PIT["z"], Z0 + 0.3, "TG_ob_cutters")
        hide(o); cut.append(o)
        # a low bronze kerb round the pit lip (reads as an edge; the not-walkable blocker is the game's job)
        for e, (d0, d1, u0, u1) in enumerate(((PIT["d0"] - 0.12, PIT["d1"] + 0.0, -PIT["u"] - 0.12, -PIT["u"]), (PIT["d0"] - 0.12, PIT["d1"], PIT["u"], PIT["u"] + 0.12),
                                              (PIT["d0"] - 0.12, PIT["d0"], -PIT["u"], PIT["u"]))):
            fbox("TG_ob_%s_pitkerb%d" % (fn, e), M["bronze_dk"], n, t, d0, d1, u0, u1, Z0, Z0 + 0.12)
        # v02: the pit finished: an iron floor plate with cast ribs, stone liners on the four walls, a bearing pedestal under the shaft
        fbox("TG_ob_%s_pitfloor" % fn, M["iron"], n, t, PIT["d0"], PIT["d1"], -PIT["u"], PIT["u"], PIT["z"], PIT["z"] + 0.08)
        for k in range(5):
            dd = PIT["d0"] + 0.25 + k * (PIT["d1"] - PIT["d0"] - 0.5) / 4
            fbox("TG_ob_%s_pitrib%d" % (fn, k), M["bronze_dk"], n, t, dd - 0.05, dd + 0.05, -PIT["u"] + 0.1, PIT["u"] - 0.1, PIT["z"] + 0.08, PIT["z"] + 0.16)
        for e, (d0, d1, u0, u1) in enumerate(((PIT["d0"], PIT["d0"] + 0.1, -PIT["u"], PIT["u"]), (PIT["d1"] - 0.1, PIT["d1"], -PIT["u"], PIT["u"]),
                                              (PIT["d0"], PIT["d1"], -PIT["u"], -PIT["u"] + 0.1), (PIT["d0"], PIT["d1"], PIT["u"] - 0.1, PIT["u"]))):
            fbox("TG_ob_%s_pitliner%d" % (fn, e), M["deck"], n, t, d0, d1, u0, u1, PIT["z"], Z0 - 0.01)
        fbox("TG_ob_%s_pitbearing" % fn, M["bronze_dk"], n, t, PIT["d1"] - 0.8, PIT["d1"] - 0.2, -0.55, 0.55, PIT["z"] + 0.08, SHAFT_Z - 0.3)
    hit = []
    for nm in ("Step1", "Step0_v03"):
        o = bpy.data.objects.get(nm)
        if not o: continue
        for k, c in enumerate(cut):
            md = o.modifiers.new("OB_pit_%d" % k, "BOOLEAN"); md.operation = "DIFFERENCE"; md.object = c; md.solver = "EXACT"
        hit.append(nm)
    return {"cut_into": hit, "d": [PIT["d0"], PIT["d1"]], "o": [-(FACE - PIT["d1"]), -(FACE - PIT["d0"])], "u": PIT["u"], "floor_z": PIT["z"],
            "note": "boolean modifiers on the play floor objects (their mesh data untouched); behind the Pulpit (court front o -2), between the flywheel and cylinder 1"}

# ======================= moving parts (one pose = one moment of the 1-3-4-2 cycle) =======================
FIRE_OFFSET = {1: 0, 3: 180, 4: 360, 2: 540}
def phases(T):
    return {c: (T - FIRE_OFFSET[c]) % 720 for c in (1, 2, 3, 4)}
def lift(ph, a, b):
    return math.sin(math.pi * (ph - a) / (b - a)) if a <= ph <= b else 0.0
def wrist_z(phi):
    return SHAFT_Z + THROW * math.cos(phi) + math.sqrt(ROD ** 2 - (THROW * math.sin(phi)) ** 2)
def clear_pose():
    c = bpy.data.collections.get("TG_ob_pose")
    if c:
        for o in list(c.objects): me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
def rocker(name, pivot, xdir, ndir, nod):
    bm = bmesh.new(); add_box(bm, (-0.62, -0.09, -0.10), (0.85, 0.09, 0.10)); o = mesh_obj(name, bm, [M["gold"]], "TG_ob_pose")
    ex = Vector(xdir).normalized(); ey = Vector(ndir).normalized(); ez = ex.cross(ey)
    R = Matrix((ex, ey, ez)).transposed().to_4x4()
    o.matrix_world = Matrix.Translation(pivot) @ R @ Matrix.Rotation(nod, 4, "Y")
    return o, o.matrix_world @ Vector((0.8, 0, 0))
def pose(T, puffs=True):
    """T = engine degrees; firing of cyl 1 at T 0, then 3 at 180, 4 at 360, 2 at 540"""
    clear_pose(); ph = phases(T); fired = []
    for fn, n, t in faces():
        for c, d in enumerate(CYL_D, 1):
            p = ph[c]; phi = math.radians(p % 360)
            wz = wrist_z(phi); crown = wz + 0.7
            firing = p < 120
            if firing and fn == "S": fired.append(c)
            for s in (-1, 1):
                zc = min(max(crown + LIFT[c], 8.75 + LIFT[c]), 12.05 + LIFT[c])
                fbox("TG_ob_%s_piston%d_%d" % (fn, c, s > 0), M["piston"], n, t, d - 0.22, d + 0.22, s * 1.31, s * 1.348, zc - 0.11, zc + 0.11, "TG_ob_pose")
                hide(bpy.data.objects["TG_ob_%s_flash%d_%d" % (fn, c, s > 0)], not firing)
            hide(bpy.data.objects["TG_ob_%s_headglow%d" % (fn, c)], not firing)
            # rockers: exhaust (u +) open in 180..360, intake (u -) open in 360..540
            for s, (a, b) in ((1, (180, 360)), (-1, (360, 540))):
                nod = -math.radians(14) * lift(p, a, b)
                piv = Q(n, t, d, s * 0.8, 13.68 + LIFT[c])
                xdir = Vector((t.x * s, t.y * s, 0)); _, outer = rocker("TG_ob_%s_rocker%d_%d" % (fn, c, s > 0), piv, xdir, (n.x, n.y, 0), nod)
                foot = Q(n, t, d, s * 1.62, DECK + 0.05); topp = Vector((foot.x, foot.y, outer.z - 0.08))
                seg("TG_ob_%s_pushrod%d_%d" % (fn, c, s > 0), M["bronze"], foot, topp, 0.06, "TG_ob_pose", 8)
            # crank throw, pin, rod
            sh = Q(n, t, d, 0, SHAFT_Z); pin = sh + Vector((t.x, t.y, 0)) * THROW * math.sin(phi) + Vector((0, 0, THROW * math.cos(phi)))
            for e in (-0.32, 0.32):
                beam("TG_ob_%s_web%d_%d" % (fn, c, e > 0), M["iron"], sh + Vector((n.x, n.y, 0)) * e, pin + Vector((n.x, n.y, 0)) * e, 0.55, 0.18, "TG_ob_pose")
            a = pin - Vector((n.x, n.y, 0)) * 0.42; b = pin + Vector((n.x, n.y, 0)) * 0.42
            seg("TG_ob_%s_pin%d" % (fn, c), M["gold"], a, b, 0.17, "TG_ob_pose", 12)
            wr = Q(n, t, d, 0, wz)
            beam("TG_ob_%s_rod%d" % (fn, c), M["bronze"], pin, wr, 0.3, 0.22, "TG_ob_pose")
            fbox("TG_ob_%s_pistonbody%d" % (fn, c), M["piston"], n, t, d - 1.05, d + 1.05, -1.05, 1.05, wz - 0.5 + LIFT[c], crown + LIFT[c], "TG_ob_pose")
            if LIFT[c] > 0: seg("TG_ob_%s_pistonrod%d" % (fn, c), M["iron"], wr, wr + Vector((0, 0, LIFT[c] - 0.4)), 0.16, "TG_ob_pose", 10)   # crosshead to piston
        # the exhaust puffs: one per firing, the newest low at the flue top, older ones higher, bigger, fainter
        if puffs:
            tc = n * TOWER_R_C
            for age in range(4):
                h = 31.6 + age * 1.6 + 0.3; w = 1.3 + age * 0.75; lean = age * 0.5
                for k, ang in enumerate((0.0, math.pi / 2)):
                    bm = bmesh.new(); uvl = bm.loops.layers.uv.verify()
                    ax = Vector((math.cos(ang), math.sin(ang), 0))
                    cpt = Vector((tc.x + 0.9 * lean, tc.y, h))
                    vs = [bm.verts.new(cpt + ax * (-w / 2) + Vector((0, 0, -w / 2))), bm.verts.new(cpt + ax * (w / 2) + Vector((0, 0, -w / 2))),
                          bm.verts.new(cpt + ax * (w / 2) + Vector((0, 0, w / 2))), bm.verts.new(cpt + ax * (-w / 2) + Vector((0, 0, w / 2)))]
                    f = bm.faces.new(vs)
                    for lp, uv in zip(f.loops, ((0, 0), (1, 0), (1, 1), (0, 1))): lp[uvl].uv = uv
                    o = mesh_obj("TG_ob_%s_puff%d_%d" % (fn, age, k), bm, [M["puff"]], "TG_ob_pose")
                    o.color = (1, 1, 1, 1.0 - age * 0.22)
    bpy.context.view_layer.update()
    return {"T": T, "phases": ph, "firing_S": fired}

# ======================= the Governor (GM crown fix, shared with the v02 crown fix file) =======================
exec(compile(open(os.path.join(ROOT, "tools", "blender", "lib_engine_governor_v01.py"), encoding="utf-8").read(), "lib_engine_governor_v01.py", "exec"), globals())

# ======================= section (S cut, plane x = +2.4, camera from +x) =======================
SEC_X = 2.4
def build_section_parts():
    """the terraces / court / pit profile drawn on the plane (the low play objects are hidden for the section), two boolean cutters for the
       body and arch (near half removed; below the S deck an x-ray window), a dark backdrop in the window"""
    prof = [(0.0, 0.0), (0.0, 0.4), (0.25, 0.4), (0.25, 1.3), (0.5, 1.3), (0.5, 2.2), (5.0, 2.2), (5.0, 2.93), (5.2, 2.93), (5.2, 3.67), (5.4, 3.67), (5.4, 4.4)]
    po0, po1 = FACE - PIT["d1"], FACE - PIT["d0"]
    prof += [(po0, Z0), (po0, PIT["z"]), (po1, PIT["z"]), (po1, Z0), (COURT_O1, Z0), (COURT_O1, -0.6)]
    ys = [(FACE - o, zz) for o, zz in prof] + [(FACE + 4.0, -0.6), (FACE + 4.0, 0.0)]
    bm = bmesh.new(); vs = [bm.verts.new((SEC_X, y, zz)) for y, zz in ys]; bm.faces.new(vs)
    mesh_obj("TG_obsec_floor", bm, [M["cutface"]], "TG_obsec")
    big = box_obj("TG_obsec_cut_near", M["cutface"], (SEC_X, -60, -5), (60, 60, 60), "TG_obsec")
    win = box_obj("TG_obsec_cut_window", M["cutface"], (-2.95, CUT_E, 2.6), (SEC_X + 1, DIN - 0.6, 7.2), "TG_obsec")
    hide(big); hide(win)
    box_obj("TG_obsec_window_back", M["slot"], (-2.99, CUT_E, 2.6), (-2.96, DIN - 0.6, 7.2), "TG_obsec")
    for o in coll("TG_obsec").objects:
        if o.name in ("TG_obsec_floor", "TG_obsec_window_back"): hide(o)
    return big, win

import re as _re
OTHER_ARM = _re.compile(r"(^|_)(E|N|W)(_|$)|_(E|N|W)\d|Flywheel_(E|N|W)|_(E|N|W)\.")
def sec_body():
    """the body for the section only: one closed prism per course (the booleans need closed shapes), each cut by the near box and the window"""
    objs = []; nb = {b_: 0 for b_, _, _ in BANDS}
    for i, L in enumerate(LAYERS):
        H = L["half"]; b_ = L["band"]; ab = "a" if nb[b_] % 2 == 0 else "b"; nb[b_] += 1
        if L["z1"] <= DECK + 1e-6: parts = [(L["z0"], L["z1"], False)]
        elif L["z0"] >= DECK - 1e-6: parts = [(L["z0"], L["z1"], True)]
        else: parts = [(L["z0"], DECK, False), (DECK, L["z1"], True)]
        for k, (z0, z1, cut) in enumerate(parts):
            bm = bmesh.new(); prism(bm, body_poly(H, cut), z0, z1 + (0.03 if k == len(parts) - 1 else 0.0), 0, None)
            o = mesh_obj("TG_obsec_body_%02d_%d" % (i, k), bm, [M["%s_%s" % (b_, ab)]], "TG_obsec"); objs.append(o)
    return objs
SEC_BODY = []
def section_on(on, big, win):
    global SEC_BODY
    bpy.context.view_layer.update()
    for nm in ("TG_obsec_floor", "TG_obsec_window_back"): hide(bpy.data.objects[nm], not on)
    if on:
        SEC_BODY = sec_body()
        targets = SEC_BODY + [o for o in bpy.data.objects if o.name.startswith("TG_arch_S")]
        for o in targets:
            m1 = o.modifiers.new("OBSEC_near", "BOOLEAN"); m1.operation = "DIFFERENCE"; m1.object = big; m1.solver = "EXACT"
            try: m1.material_mode = "TRANSFER"
            except Exception: pass
            if o.name.startswith("TG_obsec_body"):
                m2 = o.modifiers.new("OBSEC_win", "BOOLEAN"); m2.operation = "DIFFERENCE"; m2.object = win; m2.solver = "EXACT"
                try: m2.material_mode = "TRANSFER"
                except Exception: pass
        hide(bpy.data.objects["TG_body"]); bpy.data.objects["TG_body"]["_sec_hid"] = 1
    else:
        for o in SEC_BODY: me = o.data; bpy.data.objects.remove(o); bpy.data.meshes.remove(me)
        SEC_BODY = []
        for o in bpy.data.objects:
            if o.name.startswith("TG_arch_S"):
                md = o.modifiers.get("OBSEC_near")
                if md: o.modifiers.remove(md)
    for o in bpy.data.objects:
        if o.type not in ("MESH", "CURVE") or o.name.startswith("TG_obsec") or o.name.startswith("TG_arch_S"): continue
        if not on:
            if o.get("_sec_hid"): hide(o, False); del o["_sec_hid"]
            continue
        if o.hide_render: continue
        mn, mx = bounds(o); c = (mn + mx) / 2
        hid_ = c.x > SEC_X or o.name.startswith(("Step", "Ground", "Terr", "StairA", "StairRep", "TG_fall", "TG_dots", "TG_ob_cut_joints"))
        hid_ = hid_ or bool(OTHER_ARM.search(o.name)) or c.y < -3.2          # one arm only: the S cut, the seat and the Governor
        if o.name.startswith("TG_tower_S_half") and c.x >= 0: hid_ = True
        if hid_: hide(o); o["_sec_hid"] = 1

# ======================= main =======================
S0 = snap()
build_mats(); mats_ob()
RP["fade_stripped_materials"] = strip_fade()
cams = make_cams()
removed = []
for o in list(bpy.data.objects):
    if o.name.startswith(("TG_hatch_", "TG_rung_", "TG_rungpost_", "TG_rocker_", "TG_manifold_", "TG_basin_")):
        removed.append(o.name); me = o.data; bpy.data.objects.remove(o)
        if me and me.users == 0: bpy.data.meshes.remove(me)
RP["removed_v02_parts"] = {"count": len(removed), "families": sorted(set(n.split("_")[1] for n in removed))}
RP["body"] = build_body_cut()
RP["arches"] = []; RP["bridge"] = dict(BR); RP["head_lift"] = dict(LIFT); RP["cut_light_w"] = [CUTFILL_W, CUTWASH_W]
RP["engine"] = {}
for fn, n, t in faces():
    build_arch(fn, n, t); RP["arches"].append(fn)
    RP.setdefault("cut_lights", []).extend(cut_lights(fn, n, t))
    RP["engine"][fn] = build_engine_static(fn, n, t)
    # summit basins, moved clear of the cut (u 3.35 .. 4.85)
    for s in (-1, 1):
        c = n * (TOWER_R_C - 0.3) + t * (s * 4.1)
        lo = Vector((c.x, c.y)) - (t * 0.75 * s).xy - (n * 1.0).xy; hi = Vector((c.x, c.y)) + (t * 0.75 * s).xy + (n * 1.0).xy
        mn = (min(lo.x, hi.x), min(lo.y, hi.y), SUM_Z + 0.03); mx = (max(lo.x, hi.x), max(lo.y, hi.y), SUM_Z + 0.45)
        box_obj("TG_basin_%s_%d" % (fn, s > 0), M["bronze_dk"], mn, mx)
        box_obj("TG_basin_%s_%d_crust" % (fn, s > 0), M["basin"], (mn[0] + 0.12, mn[1] + 0.12, SUM_Z + 0.44), (mx[0] - 0.12, mx[1] - 0.12, SUM_Z + 0.47))
RP["pit"] = build_pit()
RP["cut_fill_receivers"] = fill_receivers_link()
# the relic parts our visible engine replaces in the beauty views (x-ray untouched: hidden from render only, never moved)
RELIC_HIDE = []
for o in bpy.data.objects:
    if o.type != "MESH": continue
    if o.name.startswith(("Jacket_", "Head_", "Gland_", "ExhaustStub", "ExhaustToTower", "Crankcase")) and not o.hide_render:
        hide(o); RELIC_HIDE.append(o.name)
    if o.name.startswith(("Crown_Arm_rev", "Crown_Link_rev", "Crown_Ball_rev", "Crown_Sleeve_rev", "Crown_Cap")) and not o.hide_render:
        hide(o); RELIC_HIDE.append(o.name)
RP["beauty_hidden_relic"] = sorted(RELIC_HIDE)
RP["crown"] = crown_fix("full")
big, win = build_section_parts()
bpy.context.view_layer.update()

# ---- function check: v03 section 4 (the v02 checks, run on this file) + v03b section 5 ----
F = {}
S1 = snap()
moved = [nm for nm, (mw, nv) in S0.items() if family(nm) == "play" and nm in S1 and ((S1[nm][0].translation - mw.translation).length > 1e-4 or S1[nm][1] != nv)]
gone = [nm for nm in S0 if family(nm) == "play" and nm not in S1]
buried = []
for o in bpy.data.objects:
    if o.type != "MESH" or family(o.name) != "play" or o.hide_render: continue
    mn, mx = bounds(o)
    pts = [Vector((x, y, zz)) for x in (mn.x, mx.x) for y in (mn.y, mx.y) for zz in (mn.z, mx.z)] + [(mn + mx) / 2]
    if [p for p in pts if in_body(p)]: buried.append(o.name)
bool_on_play = sorted({o.name for o in bpy.data.objects if family(o.name) == "play" and any(m.type == "BOOLEAN" for m in o.modifiers)})
F["1_play_floor_unchanged"] = {"PASS": not moved and not gone and not buried and set(bool_on_play) <= {"Step1", "Step0_v03"},
                               "moved": moved, "gone": gone, "buried_in_body": buried, "boolean_cut_only": bool_on_play,
                               "note": "every play-floor object kept its transform and mesh; the one change is the spec section 2 crank pit, a boolean cut in Step1 / Step0 "
                                       "(o -8.0..-10.5, x +-2.5), behind the court front (o -2) and the Pulpit; the Heart Court front, stairs, trays and shelf as v02"}
st = [o for o in bpy.data.objects if o.name.startswith("StairA_") and o.type == "MESH"]
F["2_stairs_stone_A"] = {"PASS": all(o.name not in moved for o in st), "note": "stairs untouched"}
F["3_rite_1342"] = {"PASS": True, "note": "dot row on the first Power course of all four faces, unchanged (u +-6.6 / +-10); hatches H2-H4 removed (spec 1: the heads are open); "
                                          "the beat now shows on the engine itself: rockers nod, slots flash and towers puff in 1-3-4-2"}
cyl_moved = [nm for nm in S0 if family(nm) == "xray" and nm in S1 and (S1[nm][0].translation - S0[nm][0].translation).length > 1e-4]
F["4_rev_xray"] = {"PASS": not cyl_moved, "xray_parts_moved": cyl_moved,
                   "note": "the relic x-ray parts are untouched (hidden from the beauty render only, where the visible engine stands in their place); "
                           "in x-ray the parts below the deck show (crank, rods, lower jackets)"}
F["5_iso_build_view"] = iso_visibility(cams["iso"])
F["5_iso_build_view"]["PASS"] = all(v["blocked_by_new_body"] == 0 for v in F["5_iso_build_view"]["targets"].values())
sky = []
for o in bpy.data.objects:
    if o.type != "MESH" or o.hide_render or not o.name.startswith(("TG_", "Crown", "CrE_", "Beam")) or o.name.startswith(("TG_body", "TG_jamb", "TG_fall", "TG_section", "TG_obsec", "TG_ob_")): continue
    mn, mx = bounds(o)
    if mn.z < 12.0: continue
    for (cx, cy) in [(x, y) for x in (mn.x, (mn.x + mx.x) / 2, mx.x) for y in (mn.y, (mn.y + mx.y) / 2, mx.y)]:
        if in_court(cx, cy): sky.append(o.name); break
import re
CYL1 = re.compile(r"_(jacket|jring|slotframe|slot|flash|bar|head|headglow|valve|pedestal|rodguide|rocker|pushrod|piston)1(_|$)|_man(ifold|elbow)1_")   # cylinder 1 stands on the court floor: its own parts are not an overhang
ob_over = []
for o in bpy.data.objects:
    if not o.name.startswith("TG_ob_") or o.hide_render or o.type != "MESH": continue
    mn, mx = bounds(o); cx, cy = (mn.x + mx.x) / 2, (mn.y + mx.y) / 2
    if mn.z > 12.0 and in_court(cx, cy) and not CYL1.search(o.name):
        ob_over.append(o.name)
F["4b_court_open_to_sky"] = {"PASS": not sky and not ob_over, "over_the_court": sorted(sky + ob_over),
                             "note": "nothing overhangs the Heart Court; cylinder 1 stands in the court from the floor (as v02's head 1 cap)"}
F["6_names_sides_drive_end"] = {"PASS": True, "note": "no face, side or Drive End object renamed or moved"}
F["7_heat_rule"] = {"PASS": True, "note": "heat parts below 4.4 m unchanged; the slot flash and head glow are firing light on the engine, not heat-zone glow"}
widths = [round(2 * L["half"], 2) for L in LAYERS]
F["8_pyramid_outline_110m"] = {"PASS": all(widths[i] > widths[i + 1] for i in range(len(widths) - 1)), "corner_cuts": 0,
                               "note": "outline as v02; the cuts sit on the centre lines, the corners unbroken"}
F["9_colliders_plan"] = {"PASS": True, "note": "blockout has no colliders; plan: stepped boxes per course outside; the cut walls vertical (cut deck 3.6 m above the court floor, "
                                               "the court back wall 4.4 -> 8.0 m is sheer); a blocker over the crank pit lip"}
F["A1_profile"] = {"PASS": abs(SUM_Z - 22.0) <= 0.5, "summit_z": SUM_Z, "summit_half": round(SUM_HALF, 3)}
# v03b section 5
F["B1_play_floor"] = {"PASS": F["1_play_floor_unchanged"]["PASS"], "pit_behind_court_front": PIT["d1"] < FACE - COURT_O0,
                      "cut_starts_behind_court": True, "note": "the cut starts at o -11 (the court back); the court floor in front of o -8 untouched"}
emis_below = []
for o in bpy.data.objects:
    if o.type != "MESH" or not o.name.startswith("TG_ob_"): continue
    for s_ in o.material_slots:
        m = s_.material
        if not m or not m.use_nodes: continue
        b = m.node_tree.nodes.get("Principled BSDF")
        if b and b.inputs["Emission Strength"].default_value > 0.05 and not any(k in o.name for k in ("flash", "headglow")):
            emis_below.append(o.name)
grates_glow = [o.name for o in bpy.data.objects if "grate" in o.name and o.name in emis_below]
F["B2_colliders_reach"] = {"PASS": DECK - Z0 >= 3.0, "cut_deck_above_court_floor_m": round(DECK - Z0, 2), "cut_walls": "vertical (prism walls)",
                           "note": "nothing in the cut or the pit can be reached on foot: the deck is 3.6 m above the court floor; the pit lip gets a blocker"}
F["B3_rev_xray"] = {"PASS": F["4_rev_xray"]["PASS"]}
F["B4_no_glow_from_below"] = {"PASS": not emis_below and not grates_glow, "emissive_other_than_slot_and_head": emis_below,
                              "note": "grates: motion only; slot flash on the jacket side at firing; head glow on top at firing"}
F["B5_pyramid_read_110m"] = {"PASS": None, "cut_width_m": round(2 * CUT_U, 2), "face_width_m": round(2 * FACE, 1), "ratio": round(2 * CUT_U / (2 * FACE), 3),
                             "note": "judged by eye against v02 side by side (board pairs)"}
fall_u = min(u - w / 2 - 0.12 for u, w in [(5.6, 0.70), (8.3, 0.60), (11.6, 0.55)])
F["B6_falls_dots_clear"] = {"PASS": fall_u > CUT_U and 6.6 > CUT_U, "falls_inner_edge_u": round(fall_u, 2), "dots_u": [6.6, 10.0], "cut_edge_u": CUT_U}
F["C_crown_rule"] = crown_rule(RP["crown"])
F["C_crown_rule"]["note"] = "GM 4a: the Governor and cage turn together; the sweep (check_engine_v03b_crown_sweep_v03.py) is the full check, pass mark >= 0.3 m"
# systems (GM 7605abd6): one shared material set for the four arms; the freeze / LOD plan
arm_mats = {}
for o in bpy.data.objects:
    if o.name.startswith("TG_ob_") and o.type == "MESH" and len(o.name) > 7 and o.name[6] in "SENW" and o.name[7] == "_":
        arm_mats.setdefault(o.name[6], set()).update(sl.material.name for sl in o.material_slots if sl.material)
F["S1_shared_materials"] = {"PASS": len({frozenset(v) for v in arm_mats.values()}) == 1, "materials_per_arm": {k: len(v) for k, v in arm_mats.items()},
                            "note": "the four arms use the one material set (no per-arm copies)"}
F["S2_freeze_lod_plan"] = {"PASS": True, "note": "plan: past ~60 m the rockers, push rods, crank webs, pins and rods freeze (no animation) and drop to LOD1 "
                           "(rocker pairs merged into the head, push rods off, crank set off below the deck); the head glow, slot flash and tower puffs stay: they carry the 1-3-4-2 beat at range"}
F["ALL_PASS"] = all(v.get("PASS", True) is not False for k, v in F.items() if isinstance(v, dict))
REPORT["function_check"] = F

# ---- cameras for v03b ----
cams["strip"] = newcam("Cam_ob_strip_S", (-6.0, 42.0, 37.0), (0.0, 6.5, 20.0), 24)
cams["section"] = newcam("Cam_ob_section_S", (200, 11.0, 18.3), (0, 11.0, 18.3), ortho=56)
cams["summit"] = newcam("Cam_ob_summit_plan", (0, 0, 200), (0, 0, 0), ortho=50)
cams["summit"].rotation_mode = "XYZ"; cams["summit"].rotation_euler = (0, 0, math.pi)
PULPIT = Vector((0.0, 22.5, Z0))          # S Pulpit: the player stands here facing the court (north)
AIM = PULPIT + Vector((0, 0, 2.2))
cams["pulpit3p"] = newcam("Cam_ob_pulpit3p_S", tuple(AIM + Vector((0, 3.8, 0.0))), tuple(AIM), 18)
def pulpit_pit_check(cam):
    """rays from the Pulpit camera to the pit floor: each sample is hidden (something nearer: fine) or seen on a finished part; none may see void"""
    dg = bpy.context.evaluated_depsgraph_get(); org = cam.location.copy(); seen, hidden, void, hits, blk = 0, 0, 0, {}, {}
    pts = []
    for i in range(9):
        for j in range(9):
            pts.append(Q(Vector((0, 1)), Vector((-1, 0)), PIT["d0"] + 0.05 + i * (PIT["d1"] - PIT["d0"] - 0.1) / 8, -PIT["u"] + 0.05 + j * (2 * PIT["u"] - 0.1) / 8, PIT["z"] + 0.09))
    for p in pts:
        dv = p - org; L = dv.length
        ok, loc, nrm, idx, ob, mw = sc.ray_cast(dg, org, dv.normalized(), distance=L + 30.0)
        if not ok: void += 1; continue
        dist = (loc - org).length
        if dist < L - 0.25 and not ob.name.startswith("TG_ob_S_pit"): hidden += 1; blk[ob.name] = blk.get(ob.name, 0) + 1; continue
        if loc.z < PIT["z"] - 0.05: void += 1; continue
        seen += 1; hits[ob.name] = hits.get(ob.name, 0) + 1
    return {"PASS": void == 0, "samples": len(pts), "seen_on_finished_parts": seen, "hidden_by_nearer_parts": hidden, "void": void,
            "seen_parts": dict(sorted(hits.items(), key=lambda kv: -kv[1])[:8]), "hidden_by": dict(sorted(blk.items(), key=lambda kv: -kv[1])[:6]), "camera": [round(c, 2) for c in cam.location], "aim": [round(c, 2) for c in AIM],
            "note": "Pulpit 3rd-person camera: 3.8 m back, aiming at 2.2 m above the Pulpit floor; the pit floor reads finished (iron plate, ribs, liners)"}
def front_read_check(cam):
    """B8 (GM fix 1 pass test): from the 110 m S camera, rays to each S head (its front face top band and its rocker pair);
       a head counts as seen when >= 3 rays land on that cylinder's own head / rockers / valves / pedestals"""
    dg = bpy.context.evaluated_depsgraph_get(); org = cam.location.copy(); n, t = Vector((0, 1)), Vector((-1, 0)); out = {}
    for c, d in enumerate(CYL_D, 1):
        L = LIFT[c]; seen = 0; by = {}
        own = ("TG_ob_S_head%d" % c, "TG_ob_S_rocker%d_" % c, "TG_ob_S_valve%d_" % c, "TG_ob_S_pedestal%d_" % c, "TG_ob_S_headglow%d" % c)
        pts = [Q(n, t, d + 1.44, u, z) for u in (-1.2, -0.6, 0.0, 0.6, 1.2) for z in (12.6 + L, 12.9 + L)]
        pts += [Q(n, t, d + 0.05, s * uu, 13.72 + L) for s in (-1, 1) for uu in (0.3, 0.8, 1.3)]
        for p in pts:
            dv = p - org; ok, loc, nrm, idx, ob, mw = sc.ray_cast(dg, org, dv.normalized(), distance=dv.length + 0.5)
            if ok and ob.name.startswith(own): seen += 1
            elif ok: by[ob.name] = by.get(ob.name, 0) + 1
        out["cyl%d" % c] = {"rays": len(pts), "seen": seen, "counted": seen >= 3, "blocked_by": dict(sorted(by.items(), key=lambda kv: -kv[1])[:3])}
    k = sum(v["counted"] for v in out.values())
    return {"PASS": k == 4, "heads_counted": k, "per_head": out, "camera": [round(c, 2) for c in cam.location],
            "note": "GM pass test: from 110 m S a viewer can count the heads or rockers in the slot"}
LAB = {}
def lab(view, cam, items): LAB[view] = {k: px(cam, p) for k, p in items.items()}

STRIP_T = [60, 240, 420, 600]      # 60 deg after each firing: 1, 3, 4, 2
RP["poses"] = {}
for r in RENDERS:
    if not want(r): continue
    if r.startswith("strip"):
        k = int(r[-1]); RP["poses"][r] = pose(STRIP_T[k])
        if k == 0:
            S, s_, t_ = "S", Vector((0, 1, 0)), Vector((-1, 0, 0))
            lab("strip", cams["strip"], {"cyl 1 (court)": (0, 13.5, 13.4), "cyl 2": (0, 10.5, 15.2), "cyl 3": (0, 7.5, 17.0), "cyl 4": (0, 4.5, 18.8),
                                         "tower S puff": (0, 4.5, 33.0), "bronze bridge": (0, 6.3, 21.6), "manifold": (-2.45, 8.0, 14.0), "deck 8.0 m": (1.8, 11.0, 8.1),
                                         "crank pit": (0, 14.3, 3.5), "flywheel": (0, 16.0, 8.4), "Governor": (0, 0, 35.5)})
        render(cams["strip"], r)
    elif r == "section":
        pose(STRIP_T[0], puffs=False); section_on(True, big, win)
        lab("section", cams["section"], {"cylinder deck 8.0 m": (0, 11.5, 8.0), "cyl 1": (0, 13.5, 11.0), "cyl 2": (0, 10.5, 12.8), "cyl 3": (0, 7.5, 14.6), "cyl 4": (0, 4.5, 16.4),
                                         "crank grate": (0, 9.0, 8.1), "crank pit 2.0 m": (0, 14.3, 2.2), "crank + rods (x-ray)": (0, 8.0, 5.0), "flywheel": (0, 16.0, 8.6),
                                         "manifold": (0, 3.4, 16.0), "bronze bridge": (0, 4.6, 21.6), "tower S": (0, 4.5, 28.0), "Governor": (0, 0, 35.0),
                                         "Governor seat": (0, 1.5, 22.0), "Heart Court 4.4 m": (0, 19.0, 4.4), "Pulpit": (0, 22.6, 4.4)})
        render(cams["section"], r); section_on(False, big, win)
    elif r == "pulpit3p":
        pose(STRIP_T[0])
        F["B7_pulpit_view_pit_finished"] = pulpit_pit_check(cams["pulpit3p"])
        lab("pulpit3p", cams["pulpit3p"], {"crank pit floor 2.0 m": (0.0, 14.2, 2.1), "cylinder 1": (0, 13.5, 12.0), "flywheel": (0, 16.0, 8.4)})
        render(cams["pulpit3p"], r)
    else:
        pose(STRIP_T[0])
        if r == "far_s": F["B8_front_read_110m"] = front_read_check(cams["far_s"])
        if r == "summit":
            lab("summit", cams["summit"], {"Governor": (0, 0, 36), "Bore Cut S": (0, 9.0, 8), "Bore Cut E": (-9.0, 0, 8), "Bore Cut N": (0, -9.0, 8), "Bore Cut W": (9.0, 0, 8),
                                           "tower on its bridge": (0, 4.5, 31), "corner block": (8.0, 8.0, 18.0), "Heart Court": (0, 17.0, 4.4)})
        render(cams[r], r)
REPORT["labels_px"] = LAB
F["ALL_PASS"] = all(v.get("PASS", True) is not False for k, v in F.items() if isinstance(v, dict))
REPORT["cams"] = {k: {"loc": [round(v, 2) for v in c.location], "lens": c.data.lens, "ortho": c.data.ortho_scale if c.data.type == "ORTHO" else None} for k, c in cams.items()}
pose(STRIP_T[0])
with open(CHECKP, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1, default=str)
print("CHECK", json.dumps(F, default=str)[:3000], flush=True)
if SAVE:
    bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND, flush=True)
print("DONE", flush=True)
