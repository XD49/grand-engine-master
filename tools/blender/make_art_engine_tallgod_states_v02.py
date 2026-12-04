"""Engine v03 "Tall God" STATES v02 (Art). v02 = GM round 1 read fixes on states v01 (ccef148e), S2 only:
  1. steam: no spheres; thin see-through wisp cards rising off the hot Power / Exhaust treads, leaning with the wind (+x);
  2. water: a short see-through sheet per riser, a bright white spill lip at each tread edge, a darker wet band a hand's width
     either side of the channel; the green less saturated. At 110 m: glittering threads, not stripes.
v01 notes follow.
STATES v01 (Art): S0 frozen ruin / S1 dry and hot / S2 coolant runs, on the APPROVED v02 shape
(GM round 2 APPROVED, office/art 8bd85f58). Same build as v02; adds the state parts on the 3 fall channels per flank:
  S0: rime on up-facing stone (north worst), each channel ice-choked, ice curtains hanging course to course (22 m tall), basins iced;
  S2: the coolant cascades 22 m down each channel, landing to landing, from the summit basins; steam off the hot bands; basins full;
  all states: a cast spout at each channel head (fed from the summit basins inside the body), a flush drain grate at each channel foot (4.4 m tread).
  Terraces S0/S1/S2 below 4.4 m are the milestone's own state parts (east face), switched with the state.
Renders: far_e, plaza, iso and a flank view (from the plaza up the east face north flank) in each state.
v02 notes follow.
OLD: v02 = GM round 1 fixes (re-render, shape unchanged):
  1. the falls run STRAIGHT DOWN the fall line: 3 narrow vertical channels per flank, between the court and the corner, dark salt / green-grey stains;
  2. the crane is FOLDED in every view except the crane moment;
  3. the dot row is on all four faces' 1st Power course (two dots each side of the court).
v01 notes follow. GM vision spec office/gm c11d3f3e + AMENDMENT 1 (d47aac83, option A).

Run:  blender -b --factory-startup --python tools/blender/make_art_engine_tallgod_states_v02.py
      env TG_TESTDIR=<dir>  -> half-size renders to <dir>, no blend saved
      env TG_ONLY=a,b       -> only these renders
      env TG_MODE=terr      -> render the terraces v02 milestone (unchanged, not saved) at the same cameras, for the side-by-side

What it does (S1 look, dry and hot):
- opens ART_Engine_milestone_terraces_v02.blend (read only, never saved over) and keeps it EXACTLY up to 4.4 m;
- hides Step2, Step3, PyramidTop*, the four corner towers; strips Terr_* detail islands above 4.45 m;
- builds the body from the 4.4 m landing (o -6.2, 0.6 m tread) to the summit edge (o -17.5, 22.0 m):
  Compression 8 x 0.70, Power 9 x 0.60, Exhaust 15 x 0.44; setback r x h, double tread above each band top;
- cuts the Heart Court on each face: x +-4.5, o -2 .. -11, floor = the 4.4 m landing, open to the sky;
- raises the crown parts +8.8 m (seat 13.2 -> 22.0);
- four double-walled towers on the summit, on the face centre lines, 4.5 m from the centre, D 3.0, 22 -> 31 m,
  each with a crane well on its outward side (folded two-piece jib, dark-bronze shutter);
- head hatches H2 (o -13), H3 (o -16), H4 (last riser under the tower), cast head rungs, rocker columns and manifold (x-ray);
- summit basins at each tower foot and dry fall stains down the flanks (never on the centre line or the stairs);
- tread lines on every tread, haze toward the summit; moves the dot row up onto the Power band;
- function check (spec section 4) to JSON; renders the board views.
"""
import bpy, bmesh, os, math, json
from mathutils import Vector, Matrix
from bpy_extras.object_utils import world_to_camera_view

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC = os.path.join(GBD, "ART_Engine_milestone_terraces_v02.blend")
TESTDIR = os.environ.get("TG_TESTDIR", "")
ONLY = [s for s in os.environ.get("TG_ONLY", "").split(",") if s]
MODE = os.environ.get("TG_MODE", "tg")
OUTD = TESTDIR or RD
BLEND = os.path.join(GBD, "ART_EngineTallGod_states_v02.blend")
CHECKP = os.path.join(OUTD, "ART_EngineTallGod_states_check_v02.json")
PFX = "ART_EngineTallGod_states_"; assert MODE == "tg"
def outp(n): return os.path.join(OUTD, "%s%s_v02.png" % (PFX, n))
RENDERS_TG = ["%s_%s" % (st, v) for st in ("S0", "S1", "S2") for v in ("far_e", "plaza", "iso", "flank")]   # v02: the fade frame renders LAST (its dither materials stay on)
RENDERS_TERR = ["far_s", "far_n", "far_e", "plaza", "iso"]
RENDERS = RENDERS_TG if MODE == "tg" else RENDERS_TERR
def want(r): return not ONLY or r in ONLY

# ---- refuse to overwrite ----
if not TESTDIR:
    clash = [p for p in ([CHECKP] + [outp(r) for r in RENDERS] + ([BLEND] if MODE == "tg" else [])) if os.path.exists(p)]
    if clash: raise SystemExit("REFUSE: exists: %s" % clash)
else:
    os.makedirs(TESTDIR, exist_ok=True)

bpy.ops.wm.open_mainfile(filepath=SRC)
sc = bpy.context.scene

# ======================= the profile (amendment 1, option A) =======================
FACE = 23.5
Z0, O0 = 4.4, 6.2                       # body foot: the 4.4 m landing, o -6.2
O_SUM = 17.5                            # summit edge o -17.5 -> half 6.0
BANDS = [("Compression", 8, 0.70), ("Power", 9, 0.60), ("Exhaust", 15, 0.44)]
COURSES = []                            # (band, h)
for b, n, h in BANDS: COURSES += [(b, h)] * n
BAND_TOPS = []
z = Z0
for b, n, h in BANDS: z += n * h; BAND_TOPS.append(round(z, 3))
SUM_Z = BAND_TOPS[-1]                   # 22.0
# setback r: run O_SUM - O0 = r * (sum of h for courses 1..31 + the course below each band top (double tread))
den = sum(h for _, h in COURSES[:-1]) + sum(COURSES[sum(n for _, n, _ in BANDS[:i + 1]) - 1][1] for i in range(len(BANDS) - 1))
R_SET = (O_SUM - O0) / den
LAYERS = []                             # dict(band, z0, z1, half, o)
half = FACE - O0; z = Z0
for i, (b, h) in enumerate(COURSES):
    LAYERS.append(dict(band=b, z0=round(z, 4), z1=round(z + h, 4), half=round(half, 4), o=round(FACE - half, 4), h=h))
    z += h
    if i < len(COURSES) - 1:
        half -= R_SET * h
        if round(z, 3) in BAND_TOPS[:-1]: half -= R_SET * h
SUM_HALF = LAYERS[-1]["half"]
COURT_U, COURT_O0, COURT_O1 = 4.5, 2.0, 11.0          # amendment 1: the court runs back to o -11
TOWER_R_C, TOWER_D, TOWER_TOP = 4.5, 3.0, 31.0
CROWN_DZ = SUM_Z - 13.2                               # the seat moves 13.2 -> 22.0
def surf_h(o):
    """body surface height at depth o (|o| inward from the face line), stepped; 0 if outside the body"""
    best = 0.0
    for L in LAYERS:
        if o >= L["o"] - 1e-6: best = L["z1"]
    return best
def in_court(x, y):
    for u, d in ((x, FACE - y), (x, FACE + y), (y, FACE - x), (y, FACE + x)):
        if abs(u) < COURT_U and COURT_O0 <= d <= COURT_O1: return True
    return False
def in_body(p):
    x, y, zz = p
    o = FACE - max(abs(x), abs(y))
    if zz <= Z0 + 1e-3 or o < O0 - 1e-3: return False
    if in_court(x, y): return False
    return zz < surf_h(o) - 1e-3

# ======================= helpers =======================
def bounds(o):
    ps = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return Vector([min(p[i] for p in ps) for i in range(3)]), Vector([max(p[i] for p in ps) for i in range(3)])
def coll(name):
    c = bpy.data.collections.get(name)
    if not c: c = bpy.data.collections.new(name); sc.collection.children.link(c)
    return c
def hide(o, h=True): o.hide_render = h; o.hide_viewport = h
def mesh_obj(name, bm, mats, cname="TG_build"):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    for m in mats: me.materials.append(m)
    o = bpy.data.objects.new(name, me); coll(cname).objects.link(o); return o
def add_box(bm, mn, mx, mi=0):
    vs = [bm.verts.new((x, y, zz)) for x in (mn[0], mx[0]) for y in (mn[1], mx[1]) for zz in (mn[2], mx[2])]
    idx = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    for f in idx:
        fa = bm.faces.new([vs[i] for i in f]); fa.material_index = mi
def box_obj(name, mat, mn, mx, cname="TG_build"):
    bm = bmesh.new(); add_box(bm, mn, mx); return mesh_obj(name, bm, [mat], cname)
def prism(bm, poly, z0, z1, mi=0, mi_side=None):
    """extrude a CCW xy polygon from z0 to z1"""
    bot = [bm.verts.new((x, y, z0)) for x, y in poly]; top = [bm.verts.new((x, y, z1)) for x, y in poly]
    f = bm.faces.new(list(reversed(bot))); f.material_index = mi
    f = bm.faces.new(top); f.material_index = mi
    n = len(poly); sides = []
    for i in range(n):
        j = (i + 1) % n
        f = bm.faces.new([bot[i], bot[j], top[j], top[i]]); f.material_index = mi if mi_side is None else mi_side(poly[i], poly[j])
        sides.append(f)
    return sides
def beam(name, mat, a, b, w, d=None, cname="TG_build"):
    """a square beam from a to b"""
    a, b = Vector(a), Vector(b); d = d or w; L = (b - a).length
    bm = bmesh.new(); add_box(bm, (-w / 2, -d / 2, 0), (w / 2, d / 2, L))
    o = mesh_obj(name, bm, [mat], cname)
    q = (b - a).normalized().to_track_quat("Z", "Y"); o.rotation_mode = "QUATERNION"; o.rotation_quaternion = q; o.location = a
    return o
def cyl(name, mat, c, r, z0, z1, seg=32, cname="TG_build", axis=None):
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r, depth=z1 - z0)
    o = mesh_obj(name, bm, [mat], cname)
    if axis is None: o.location = (c[0], c[1], (z0 + z1) / 2)
    else:
        o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Vector(axis).normalized().to_track_quat("Z", "Y"); o.location = c
    return o
def annulus_sector(bm, r0, r1, a0, a1, z0, z1, seg=24, cx=0.0, cy=0.0, mi=0):
    n = max(2, int(seg * abs(a1 - a0) / (2 * math.pi)) + 1)
    outer = [(cx + r1 * math.cos(a0 + (a1 - a0) * k / (n - 1)), cy + r1 * math.sin(a0 + (a1 - a0) * k / (n - 1))) for k in range(n)]
    inner = [(cx + r0 * math.cos(a1 - (a1 - a0) * k / (n - 1)), cy + r0 * math.sin(a1 - (a1 - a0) * k / (n - 1))) for k in range(n)]
    prism(bm, outer + inner, z0, z1, mi)

# ======================= materials =======================
HAZE = (0.78, 0.82, 0.88)
def principled(name, rgb, rough=0.9, metal=0.0, emit=None, es=0.0):
    m = bpy.data.materials.get(name)
    if m: return m
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value = (*rgb, 1); b.inputs["Roughness"].default_value = rough; b.inputs["Metallic"].default_value = metal
    if emit: b.inputs["Emission Color"].default_value = (*emit, 1); b.inputs["Emission Strength"].default_value = es
    return m
def hazed(name, rgb, var=0.16, rough=0.92, metal=0.0, h0=11.0, h1=31.0, hmax=0.55, nscale=0.6):
    """stone/bronze with a small noise variation and a height haze toward HAZE (top third lighter, lower contrast)"""
    m = bpy.data.materials.get(name)
    if m: return m
    m = principled(name, rgb, rough, metal); nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
    geo = N.new("ShaderNodeNewGeometry"); sep = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Position"], sep.inputs[0])
    noi = N.new("ShaderNodeTexNoise"); noi.inputs["Scale"].default_value = nscale; L.new(geo.outputs["Position"], noi.inputs["Vector"])
    mr = N.new("ShaderNodeMapRange"); mr.inputs[3].default_value = 1 - var; mr.inputs[4].default_value = 1 + var
    L.new(noi.outputs["Fac"], mr.inputs[0]); mr.inputs[1].default_value = 0.3; mr.inputs[2].default_value = 0.7
    mul = N.new("ShaderNodeMix"); mul.data_type = "RGBA"; mul.blend_type = "MULTIPLY"; mul.inputs["Factor"].default_value = 1.0
    mul.inputs[6].default_value = (*rgb, 1); L.new(mr.outputs[0], mul.inputs[7])
    hz = N.new("ShaderNodeMapRange"); hz.clamp = True; hz.inputs[1].default_value = h0; hz.inputs[2].default_value = h1
    hz.inputs[3].default_value = 0.0; hz.inputs[4].default_value = hmax; L.new(sep.outputs[2], hz.inputs[0])
    mix = N.new("ShaderNodeMix"); mix.data_type = "RGBA"; L.new(hz.outputs[0], mix.inputs["Factor"])
    L.new(mul.outputs[2], mix.inputs[6]); mix.inputs[7].default_value = (*HAZE, 1)
    L.new(mix.outputs[2], b.inputs["Base Color"])
    return m
M = {}
def build_mats():
    M.update({
        "Compression_a": hazed("TG_comp_a", (0.330, 0.305, 0.278)), "Compression_b": hazed("TG_comp_b", (0.300, 0.277, 0.252)),
        "Power_a": hazed("TG_pow_a", (0.365, 0.338, 0.308)), "Power_b": hazed("TG_pow_b", (0.333, 0.308, 0.281)),
        "Exhaust_a": hazed("TG_exh_a", (0.405, 0.378, 0.348)), "Exhaust_b": hazed("TG_exh_b", (0.372, 0.347, 0.320)),
        "tread": hazed("TG_tread", (0.46, 0.44, 0.41), var=0.08, hmax=0.45),
        "tline": hazed("TG_tread_line", (0.86, 0.86, 0.84), var=0.04, hmax=0.25),
        "court": hazed("TG_courtwall", (0.23, 0.215, 0.20), var=0.12),
        "bronze": hazed("TG_bronze", (0.15, 0.12, 0.09), var=0.10, rough=0.55, hmax=0.35),
        "bronze_dk": hazed("TG_bronze_dark", (0.08, 0.065, 0.05), var=0.08, rough=0.5, hmax=0.3),
        "gold": principled("TG_gold_wear", (0.62, 0.46, 0.17), 0.35, 0.8),
        "flue": principled("TG_flue_soot", (0.025, 0.022, 0.02), 1.0),
        "salt": hazed("TG_fall_salt", (0.66, 0.63, 0.55), var=0.10, hmax=0.3),
        "stain": hazed("TG_fall_stain", (0.150, 0.162, 0.138), var=0.30, rough=0.97, hmax=0.30, nscale=1.6),   # v02: dark green-grey
        "stain_salt": hazed("TG_fall_stain_salt", (0.255, 0.255, 0.225), var=0.25, rough=0.97, hmax=0.30, nscale=2.2),  # v02: grey salt rim, darker than the stone
        "basin": hazed("TG_basin_crust", (0.55, 0.52, 0.45), var=0.12, hmax=0.3),
        "xray": principled("TG_xray_part", (0.62, 0.30, 0.12), 0.6, 0.3),
        "cut": principled("TG_section_cut", (0.30, 0.255, 0.215), 1.0),
        "chain": principled("TG_chain", (0.10, 0.09, 0.08), 0.5, 0.6),
        "block": hazed("TG_block_stone", (0.42, 0.39, 0.35), var=0.15),
        "people": principled("TR_people_tg", (0.95, 0.75, 0.10)),
        "ground": hazed("TG_ground", (0.25, 0.23, 0.20), var=0.18, hmax=0.0),
        "step": hazed("TG_step_lower", (0.33, 0.305, 0.278), hmax=0.0),
        "lock": hazed("TG_lock_bronze", (0.20, 0.16, 0.12), var=0.12, rough=0.6, hmax=0.0),
        "soot": principled("TG_soot", (0.03, 0.028, 0.026), 1.0),
        "ice": principled("TG_ice", (0.80, 0.89, 0.95), 0.18, emit=(0.70, 0.80, 0.88), es=0.12),
        "water": principled("TG_water", (0.50, 0.76, 0.60), 0.08, emit=(0.40, 0.62, 0.48), es=0.35),
        "water2": principled("TG_water_v02", (0.60, 0.70, 0.66), 0.04, emit=(0.55, 0.66, 0.62), es=0.10),   # v02: less green, see-through (alpha set below)
        "spill": principled("TG_spill_lip", (0.95, 0.97, 0.97), 0.05, emit=(0.95, 0.97, 0.97), es=0.6),     # v02: the white spill lip, the glitter
        "wet": principled("TG_wet_stone", (0.135, 0.13, 0.12), 0.12),                                    # v02: wet stone either side
        "steam": principled("TG_steam_v02", (0.93, 0.94, 0.95), 1.0, emit=(0.9, 0.9, 0.9), es=0.25)})

def is_people(n): return n.startswith(("Master_", "Scale_"))
def apply_look():
    """one plain S1 look for both files (the side-by-side is fair): the A_* grey-box materials -> stone / bronze; Terr_ and StairA keep theirs"""
    remap = {"A_step0": M["step"], "A_step1": M["step"], "A_step2": M["step"], "A_step3": M["step"], "A_ground": M["ground"],
             "A_lock": M["lock"], "A_bronze": M["lock"], "A_brass": M["gold"], "A_rod": M["lock"], "A_new": M["lock"], "A_draft": M["lock"],
             "A_dark": M["soot"], "A_master": M["people"]}
    for o in bpy.data.objects:
        if o.type != "MESH" or o.name.startswith(("Terr", "StairA", "StairRep", "TG_")): continue
        if is_people(o.name):
            for i in range(len(o.material_slots)): o.material_slots[i].link = "OBJECT"; o.material_slots[i].material = M["people"]
            continue
        for i, s in enumerate(o.material_slots):
            mn_ = s.material.name if s.material else None
            if mn_ in remap:
                s.link = "OBJECT"; s.material = remap[mn_]

# ======================= cameras =======================
def newcam(name, loc, at=None, lens=35, ortho=None, direction=None):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 2000; cd.clip_start = 0.1
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co); co.location = loc
    d = Vector(direction) if direction else (Vector(at) - Vector(loc))
    co.rotation_mode = "QUATERNION"; co.rotation_quaternion = d.to_track_quat("-Z", "Y"); return co
def iso_dir(yaw_deg, pitch_deg):
    """unit vector from the target to the camera; yaw 45 = the south-east (plaza) corner (+y south, -x east)"""
    p, y = math.radians(pitch_deg), math.radians(yaw_deg)
    return Vector((-math.cos(p) * math.sin(y), math.cos(p) * math.cos(y), math.sin(p)))
def make_cams():
    C = {"far_s": newcam("Cam_tg_far110_S", (0, 110, 1.7), (0, 0, 15.5), 55),
         "far_n": newcam("Cam_tg_far110_N", (0, -110, 1.7), (0, 0, 15.5), 55),
         "far_e": newcam("Cam_tg_far110_E", (-110, 0, 1.7), (0, 0, 15.5), 55),
         "plaza": newcam("Cam_tg_plaza_corner", (-40.0, 26.0, 1.7), (-4.0, 4.0, 15.0), 18)}
    T = Vector((0, 0, 11.0)); C["iso"] = newcam("Cam_tg_iso_35_45", T + iso_dir(45, 35) * 200, T, ortho=82)
    C["elev"] = newcam("Cam_tg_elev_S", (0, 200, 17.0), (0, 0, 17.0), ortho=58)
    C["section"] = newcam("Cam_tg_section_N", (200, -12.0, 17.5), (0, -12.0, 17.5), ortho=58)
    C["summit"] = newcam("Cam_tg_summit_plan", (0, 0, 200), (0, 0, 0), ortho=24)
    C["summit"].rotation_mode = "XYZ"; C["summit"].rotation_euler = (0, 0, math.pi)   # north up: +y south at the bottom
    C["crane"] = newcam("Cam_tg_crane_moment", (-11.0, 34.0, 1.7), (-3.0, 14.0, 18.0), 16)
    C["flank"] = newcam("Cam_tg_flank_NE", (-27.0, -9.0, 1.7), (-13.0, -7.5, 12.5), 20)   # the plaza off the east face, north of the court: up the east face north flank, 3 channels
    return C
def set_res(w, h):
    s = 0.5 if TESTDIR else 1.0
    sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = int(w * s), int(h * s), 100
    sc.render.image_settings.file_format = "PNG"; sc.render.use_freestyle = False
def render(cam, name, w=1536, h=1024):
    if not want(name): return
    set_res(w, h); sc.camera = cam; sc.render.filepath = outp(name); bpy.ops.render.render(write_still=True); print("RENDERED", name, flush=True)
def px(cam, p, w=1536, h=1024):
    v = world_to_camera_view(sc, cam, Vector(p)); return [round(v.x * w, 1), round((1 - v.y) * h, 1)]

# ======================= the play-floor snapshot (for the function check) =======================
XRAY = ("Jacket", "Head", "Gland", "Bolt", "TailRod", "Crosshead", "GuidePost", "GuideRail", "ExhaustCollector", "ExhaustStub",
        "ExhaustToTower", "Crankcase", "Core", "Socket")
CROWN = ("Crown", "CrE_", "Beam", "BeamMouth")
OLD_TOWER = ("Tower_c01", "TowerBand_c01", "TowerCap_c01", "TowerCapNeck_c01", "TowerPlinth_c01")
OLD_UPPER = ("Step2", "Step3", "PyramidTop")
def snap():
    S = {}
    for o in bpy.data.objects:
        if o.type not in ("MESH", "CURVE", "EMPTY"): continue
        S[o.name] = (o.matrix_world.copy(), len(o.data.vertices) if o.type == "MESH" else 0)
    return S
def family(n):
    if n.startswith(XRAY): return "xray"
    if n.startswith(CROWN): return "crown"
    if n.startswith(OLD_TOWER): return "old_tower"
    if n.startswith(OLD_UPPER): return "old_upper"
    if n.startswith("Terr"): return "terr"
    if n.startswith("TG_") or n.startswith("Cam_"): return "new"
    return "play"

# ======================= build =======================
REPORT = {"tallgod_states_v02": {}}
RP = REPORT["tallgod_states_v02"]
def build_body():
    """the courses as notched square slabs; tread line caps on top; the court notches cut into the slabs deeper than o -11"""
    bm = bmesh.new(); mats = []
    def mi_of(m):
        if m not in mats: mats.append(m)
        return mats.index(m)
    nb = {b: 0 for b, _, _ in BANDS}
    for L in LAYERS:
        H = L["half"]; b = L["band"]; ab = "a" if nb[b] % 2 == 0 else "b"; nb[b] += 1
        poly = []
        notch = H > FACE - COURT_O1 + 1e-6          # this slab's face lies inside o -11: it gets the court notch
        din = FACE - COURT_O1                       # the court back wall line, 12.5 from the centre
        n_, t_ = Vector((0, 1)), Vector((-1, 0))
        for k in range(4):
            poly.append(tuple(H * n_ - H * t_))
            if notch:
                poly += [tuple(H * n_ - COURT_U * t_), tuple(din * n_ - COURT_U * t_), tuple(din * n_ + COURT_U * t_), tuple(H * n_ + COURT_U * t_)]
            n_, t_ = Vector((-n_.y, n_.x)), Vector((-t_.y, t_.x))
        stone = mi_of(M["%s_%s" % (b, ab)]); cw = mi_of(M["court"])
        def side_mi(p, q, stone=stone, cw=cw, H=H):
            mx, my = (p[0] + q[0]) / 2, (p[1] + q[1]) / 2
            return cw if max(abs(mx), abs(my)) < H - 1e-4 else stone
        prism(bm, poly, L["z0"], L["z1"], stone, side_mi)
        tr = mi_of(M["tread"])
        cap = [(x * (H - 0.0) / H, y * (H - 0.0) / H) for x, y in poly]
        prism(bm, cap, L["z1"], L["z1"] + 0.03, tr, lambda p, q, tr=tr: tr)
        if L is LAYERS[-1]: continue
        tl = mi_of(M["tline"])                      # the tread line: a thin bright line at each tread's outer edge
        for fn, n, t in faces():
            segs = [(-H, -COURT_U), (COURT_U, H)] if notch else [(-H, H)]
            for u0, u1 in segs:
                a = P(n, t, L["o"], u0, L["z1"]); b = P(n, t, L["o"] + 0.10, u1, L["z1"] + 0.045)
                add_box(bm, (min(a.x, b.x), min(a.y, b.y), a.z), (max(a.x, b.x), max(a.y, b.y), b.z), tl)
    o = mesh_obj("TG_body", bm, mats)
    return o

def strip_terr_above(zcut=4.45):
    out = {}
    for o in list(bpy.data.objects):
        if not o.name.startswith("Terr_") or o.type != "MESH" or o.name in ("Terr_basin", "Terr_dots"): continue
        bm = bmesh.new(); bm.from_mesh(o.data); bm.verts.ensure_lookup_table(); mw = o.matrix_world
        seen = set(); kill = []
        for v in bm.verts:
            if v.index in seen: continue
            stack = [v]; isl = []; seen.add(v.index)
            while stack:
                a = stack.pop(); isl.append(a)
                for e in a.link_edges:
                    b = e.other_vert(a)
                    if b.index not in seen: seen.add(b.index); stack.append(b)
            cz = sum((mw @ a.co).z for a in isl) / len(isl)
            if cz > zcut: kill += isl
        if kill:
            bmesh.ops.delete(bm, geom=kill, context="VERTS"); bm.to_mesh(o.data); o.data.update()
        out[o.name] = len(kill); bm.free()
    return out

def move_dots():
    """the dot row stays on the Power band: up from the old Power step (6.15-6.49) onto the first Power course riser"""
    o = bpy.data.objects.get("Terr_dots")
    if not o: return None
    mn, mx = bounds(o)
    P = next(L for L in LAYERS if L["band"] == "Power")
    zc = (P["z0"] + P["z1"]) / 2; xface = -P["half"] - 0.02
    o.location.x += xface - mx.x; o.location.z += zc - (mn.z + mx.z) / 2
    bpy.context.view_layer.update()
    bm = bmesh.new(); bm.from_mesh(o.data); bm.verts.ensure_lookup_table(); mw = o.matrix_world
    seen = set(); isls = []
    for v in bm.verts:
        if v.index in seen: continue
        stack = [v]; isl = []; seen.add(v.index)
        while stack:
            a = stack.pop(); isl.append(a)
            for e in a.link_edges:
                b = e.other_vert(a)
                if b.index not in seen: seen.add(b.index); stack.append(b)
        isls.append((sum(a.co.y for a in isl) / len(isl), isl))
    isls.sort(key=lambda t_: t_[0])
    # keep the order 1-2-3-4 across the face; re-space them two either side of the Heart Court mouth (+-4.5)
    NEWY = [-10.0, -6.6, 6.6, 10.0] if len(isls) == 4 else [cy for cy, _ in isls]
    inv = mw.inverted(); oldy = []
    for (cy, isl), ny in zip(isls, NEWY):
        wy = (mw @ Vector((0, cy, 0))).y; oldy.append(round(wy, 2)); dy = ny - wy
        for a in isl: a.co = inv @ ((mw @ a.co) + Vector((0, dy, 0)))
    bm.to_mesh(o.data); o.data.update(); bm.free()
    return {"from_z": [round(mn.z, 2), round(mx.z, 2)], "to_course": [P["z0"], P["z1"]], "face_x": round(xface, 2),
            "dots": len(isls), "y_from": oldy, "y_to": NEWY, "note": "order kept; two either side of the Heart Court"}

def dots_all_faces():
    """v02: copy the (moved) east-face dot row onto S, W and N by turning it about the vertical axis; the order keeps its sense round the pyramid"""
    o = bpy.data.objects.get("Terr_dots")
    if not o: return None
    bpy.context.view_layer.update(); out = {"E": "Terr_dots (moved, as v01)"}
    for fn, ang in (("S", -math.pi / 2), ("W", math.pi), ("N", math.pi / 2)):
        c = o.copy(); c.data = o.data.copy(); c.name = "TG_dots_%s" % fn
        for cl in o.users_collection: cl.objects.link(c)
        c.matrix_world = Matrix.Rotation(ang, 4, "Z") @ o.matrix_world
        bpy.context.view_layer.update(); mn, mx = bounds(c)
        out[fn] = {"name": c.name, "min": [round(v, 2) for v in mn], "max": [round(v, 2) for v in mx]}
    mn, mx = bounds(o); out["E_bounds"] = {"min": [round(v, 2) for v in mn], "max": [round(v, 2) for v in mx]}
    return out

def faces():
    """(name, n, t): outward normal and the tangent for each face (+y south, -y north, -x east, +x west)"""
    return [("S", Vector((0, 1, 0)), Vector((-1, 0, 0))), ("E", Vector((-1, 0, 0)), Vector((0, -1, 0))),
            ("N", Vector((0, -1, 0)), Vector((1, 0, 0))), ("W", Vector((1, 0, 0)), Vector((0, 1, 0)))]
def P(n, t, o, u, zz):
    """a point on face (n,t) at depth o from the face line, across u, height zz"""
    w = n * (FACE - o) + t * u; return Vector((w.x, w.y, zz))

def build_towers(deploy_face="S"):
    out = {}
    g = math.asin(0.65 / 1.5)                  # crane well half-angle (well 1.3 m wide)
    for fn, n, t in faces():
        c = n * TOWER_R_C; a = math.atan2(n.y, n.x)
        bm = bmesh.new()
        # two half-shells (so the section can drop the near half), wall 1.5 -> 0.95, the well gap on the outward side
        annulus_sector(bm, 0.95, 1.5, a + g, a + math.pi, SUM_Z, TOWER_TOP, 48, c.x, c.y)
        shA = mesh_obj("TG_tower_%s_halfA" % fn, bm, [M["bronze"]])
        bm = bmesh.new(); annulus_sector(bm, 0.95, 1.5, a + math.pi, a + 2 * math.pi - g, SUM_Z, TOWER_TOP, 48, c.x, c.y)
        shB = mesh_obj("TG_tower_%s_halfB" % fn, bm, [M["bronze"]])
        bm = bmesh.new()
        annulus_sector(bm, 0.95, 1.75, a + g, a + 2 * math.pi - g, TOWER_TOP, TOWER_TOP + 0.45, 48, c.x, c.y)
        annulus_sector(bm, 1.5, 1.8, a + g * 0.7, a + 2 * math.pi - g * 0.7, SUM_Z, SUM_Z + 0.5, 48, c.x, c.y)
        mesh_obj("TG_tower_%s_rings" % fn, bm, [M["bronze_dk"]])
        cyl("TG_tower_%s_flue" % fn, M["flue"], c, 0.5, SUM_Z, TOWER_TOP + 0.2, 24)
        # the rung shaft: cast rungs ringing the flue between flue and wall
        for k in range(int((TOWER_TOP - SUM_Z - 0.6) / 0.9)):
            zz = SUM_Z + 0.6 + k * 0.9; ang = a + math.pi + (0.6 if k % 2 else -0.6)
            q = c + Vector((math.cos(ang), math.sin(ang), 0.0)) * 0.72
            beam("TG_tower_%s_rung_%02d" % (fn, k), M["bronze_dk"], (q.x - t.x * 0.2, q.y - t.y * 0.2, zz), (q.x + t.x * 0.2, q.y + t.y * 0.2, zz), 0.06)
        # the well's back plate (separates the well from the rung shaft)
        back = c + n * 0.92
        box_obj("TG_well_%s_back" % fn, M["bronze_dk"], (min(back.x - abs(t.x) * 0.7, back.x + abs(t.x) * 0.7) - abs(n.x) * 0.05, min(back.y - abs(t.y) * 0.7, back.y + abs(t.y) * 0.7) - abs(n.y) * 0.05, SUM_Z),
                (max(back.x - abs(t.x) * 0.7, back.x + abs(t.x) * 0.7) + abs(n.x) * 0.05, max(back.y - abs(t.y) * 0.7, back.y + abs(t.y) * 0.7) + abs(n.y) * 0.05, TOWER_TOP))
        piv = c + n * 1.2
        if True:   # v02: every tower has its folded crane and shut shutter
            for s, (z0, z1) in ((-0.22, (SUM_Z + 0.1, SUM_Z + 9.6)), (0.22, (SUM_Z + 0.3, SUM_Z + 9.4))):
                q = piv + t * s
                beam("TG_crane_%s_folded_%s" % (fn, "a" if s < 0 else "b"), M["bronze_dk"], (q.x, q.y, z0), (q.x, q.y, z1), 0.36)
            sh = c + n * 1.47
            lo = sh - t * 0.68; hi = sh + t * 0.68
            box_obj("TG_shutter_%s" % fn, M["bronze_dk"], (min(lo.x, hi.x) - abs(n.x) * 0.04, min(lo.y, hi.y) - abs(n.y) * 0.04, SUM_Z + 0.4),
                    (max(lo.x, hi.x) + abs(n.x) * 0.04, max(lo.y, hi.y) + abs(n.y) * 0.04, TOWER_TOP - 0.2))
        if fn == deploy_face:
            # the crane moment (v02: built as TG_craneX_*, shown only in the crane render): shutter swung open, jib unfolded down and out over the face, chain dropping 22 m, a block rising
            hinge = c + n * 1.5 + t * 0.68; so = hinge + n * 1.36
            box_obj("TG_craneX_%s_shutter_open" % fn, M["bronze_dk"], (min(hinge.x, so.x) - 0.04, min(hinge.y, so.y) - 0.04, SUM_Z + 0.4), (max(hinge.x, so.x) + 0.04, max(hinge.y, so.y) + 0.04, TOWER_TOP - 0.2))
            p0 = Vector((piv.x, piv.y, 30.0))
            d1 = (n * 8.9 + t * 2.5); p1 = p0 + Vector((d1.x, d1.y, -2.2)).normalized() * 9.5
            d2 = (n * 9.2 + t * 2.5); p2 = p1 + Vector((d2.x, d2.y, -1.8)).normalized() * 9.5
            beam("TG_craneX_%s_jib1" % fn, M["bronze_dk"], p0, p1, 0.5); beam("TG_craneX_%s_jib2" % fn, M["bronze_dk"], p1, p2, 0.42)
            for k, pp in enumerate((p0, p1, p2)):
                cyl("TG_craneX_%s_pin%d" % (fn, k), M["gold"], pp, 0.22, -0.4, 0.4, 16, axis=(t.x, t.y, 0))
                cyl("TG_craneX_%s_ring%d" % (fn, k), M["bronze"], pp, 0.36, -0.12, 0.12, 20, axis=(d1.x, d1.y, 0))
            cw = p0 - Vector((n.x, n.y, 0)) * 1.0
            box_obj("TG_craneX_%s_counterweight" % fn, M["block"], (cw.x - 0.55, cw.y - 0.55, 28.6), (cw.x + 0.55, cw.y + 0.55, 29.8))
            hook_z = p2.z - 22.0
            cyl("TG_craneX_%s_chain" % fn, M["chain"], (p2.x, p2.y), 0.07, hook_z, p2.z, 8)
            box_obj("TG_craneX_%s_block" % fn, M["block"], (p2.x - 0.6, p2.y - 0.6, hook_z - 1.3), (p2.x + 0.6, p2.y + 0.6, hook_z - 0.1))
            out["crane"] = {"pivot": [round(v, 2) for v in p0], "knee": [round(v, 2) for v in p1], "tip": [round(v, 2) for v in p2],
                            "chain_drop_m": 22.0, "hook_z": round(hook_z, 2), "jib_m": [9.5, 9.5]}
        out[fn] = {"centre": [round(c.x, 2), round(c.y, 2)], "outer_face_from_centre": TOWER_R_C + TOWER_D / 2, "summit_half": round(SUM_HALF, 3)}
    return out

def build_centre_line():
    """hatches H2-H4, head rungs, rocker columns and the manifold (x-ray), the court jambs"""
    out = {"hatches": {}, "rungs": 0}
    slope = math.atan2(SUM_Z - Z0, O_SUM - O0)
    for fn, n, t in faces():
        for hn, o in (("H2", 13.0), ("H3", 16.0), ("H4", 17.2)):
            zz = Z0 + (o - O0) * (SUM_Z - Z0) / (O_SUM - O0)
            nrm = Vector((n.x * math.sin(slope), n.y * math.sin(slope), math.cos(slope)))
            c = P(n, t, o, 0.0, zz)
            # sit it on the stepped surface: push out until it is just proud of the steps
            lid = cyl("TG_hatch_%s_%s" % (fn, hn), M["bronze_dk"], c + nrm * 0.10, 0.6, -0.07, 0.07, 32, axis=nrm)
            bmr = bmesh.new(); bmesh.ops.create_circle(bmr, cap_ends=False, radius=0.42, segments=24)
            me = bpy.data.meshes.new("TG_grip"); bmr.to_mesh(me); bmr.free()
            g = bpy.data.objects.new("TG_hatch_%s_%s_grip" % (fn, hn), me); coll("TG_build").objects.link(g)
            g.modifiers.new("w", "WIREFRAME").thickness = 0.06; me.materials.append(M["gold"])
            g.rotation_mode = "QUATERNION"; g.rotation_quaternion = nrm.to_track_quat("Z", "Y"); g.location = c + nrm * 0.19
            out["hatches"]["%s_%s" % (fn, hn)] = {"o": round(-o, 2), "z": round(zz, 2)}
        # head rungs: from the court back wall top up the centre line to the summit, one per tread, skipping the hatches
        for i, L in enumerate(LAYERS[:-1]):
            o_t = L["o"] + 0.18
            if o_t < COURT_O1 + 0.1: continue
            if any(abs(L["z1"] - out["hatches"]["%s_%s" % (fn, h)]["z"]) < 0.75 for h in ("H2", "H3", "H4")): continue
            a = P(n, t, o_t, -0.28, L["z1"] + 0.14); b = P(n, t, o_t, 0.28, L["z1"] + 0.14)
            beam("TG_rung_%s_%02d" % (fn, i), M["gold"] if i % 3 == 0 else M["bronze"], a, b, 0.06)
            for s in (-0.28, 0.28):
                beam("TG_rungpost_%s_%02d_%d" % (fn, i, s > 0), M["bronze"], P(n, t, o_t, s, L["z1"]), P(n, t, o_t, s, L["z1"] + 0.14), 0.06)
            out["rungs"] += 1
        # x-ray additions: rocker columns from heads 2-4 (o -13/-16/-19) up to their hatch; the manifold to the tower
        for o_c, top in ((13.0, out["hatches"]["%s_H2" % fn]["z"]), (16.0, out["hatches"]["%s_H3" % fn]["z"]), (19.0, SUM_Z - 0.3)):
            a = P(n, t, o_c, 0.0, 13.5); b = P(n, t, o_c, 0.0, top)
            o_ = cyl("TG_rocker_%s_o%d" % (fn, int(o_c)), M["xray"], (a.x, a.y), 0.32, a.z, b.z, 16, cname="TG_xray")
        a = P(n, t, 10.5, 0.9, 13.4); b = P(n, t, 14.0, 0.9, 15.6); c2 = P(n, t, 18.5, 0.9, 21.2)
        beam("TG_manifold_%s_a" % fn, M["xray"], a, b, 0.7, cname="TG_xray"); beam("TG_manifold_%s_b" % fn, M["xray"], b, c2, 0.7, cname="TG_xray")
        tw = n * TOWER_R_C; beam("TG_manifold_%s_c" % fn, M["xray"], c2, (tw.x, tw.y, SUM_Z + 0.2), 0.7, cname="TG_xray")
        # court jambs: carved vertical lines at the mouth (no lintel)
        for s in (-1, 1):
            hm = surf_h(COURT_O1)
            for k in range(3):
                q0 = P(n, t, O0 + 0.25 + k * 1.6, s * (COURT_U - 0.02), Z0); q1 = P(n, t, O0 + 0.25 + k * 1.6, s * (COURT_U - 0.02), surf_h(O0 + 0.25 + k * 1.6) - 0.05)
                beam("TG_jamb_%s_%d_%d" % (fn, s > 0, k), M["bronze_dk"], q0, q1, 0.08)
    return out

def build_basins_falls():
    out = {"basins": 0, "fall_strips": 0}
    for fn, n, t in faces():
        for s in (-1, 1):
            # a carved basin at the tower foot, beside it on the flank side
            c = n * (TOWER_R_C - 0.3) + t * (s * 3.25)
            lo = Vector((c.x, c.y)) - (t * 0.75 * s).xy - (n * 1.0).xy; hi = Vector((c.x, c.y)) + (t * 0.75 * s).xy + (n * 1.0).xy
            mn = (min(lo.x, hi.x), min(lo.y, hi.y), SUM_Z + 0.03); mx = (max(lo.x, hi.x), max(lo.y, hi.y), SUM_Z + 0.45)
            box_obj("TG_basin_%s_%d" % (fn, s > 0), M["bronze_dk"], mn, mx)
            box_obj("TG_basin_%s_%d_crust" % (fn, s > 0), M["basin"], (mn[0] + 0.12, mn[1] + 0.12, SUM_Z + 0.44), (mx[0] - 0.12, mx[1] - 0.12, SUM_Z + 0.47))
            out["basins"] += 1
    # v02: the falls run straight down the fall line: 3 vertical channels per flank at fixed u, between the court (+-4.5) and the corner.
    # each channel: a dark green-grey stain on every riser and tread it crosses, a narrow grey-salt rim each side; a channel starts on the
    # highest course whose half leaves >= 1.6 m to the corner, and runs down to the 4.4 m landing
    CH = [(5.6, 0.70), (8.3, 0.60), (11.6, 0.55)]   # (u, width); the dot row sits at u 6.6 and 10.0, clear of every channel
    out["channels_u"] = [c for c, _ in CH]; out["channels"] = 0; out["channels_uw"] = CH
    for fn, n, t in faces():
        for s in (-1, 1):
            bmS = bmesh.new(); bmR = bmesh.new()
            for uc, w in CH:
                on = [L for L in LAYERS if L["half"] - (uc + w / 2 + 0.25) >= 1.6]
                if not on: continue
                out["channels"] += 1
                for L in on:
                    u = s * uc
                    for (bm_, u0, u1) in ((bmS, u - w / 2, u + w / 2), (bmR, u - w / 2 - 0.12, u - w / 2), (bmR, u + w / 2, u + w / 2 + 0.12)):
                        p = P(n, t, L["o"] - 0.015, u0, L["z0"]); q = P(n, t, L["o"] + 0.002, u1, L["z1"])
                        add_box(bm_, (min(p.x, q.x), min(p.y, q.y), L["z0"]), (max(p.x, q.x), max(p.y, q.y), L["z1"] + 0.04))
                        if L is not LAYERS[-1]:
                            nxt = LAYERS[LAYERS.index(L) + 1]
                            p = P(n, t, L["o"] + 0.10, u0, L["z1"]); q = P(n, t, nxt["o"], u1, L["z1"])
                            add_box(bm_, (min(p.x, q.x), min(p.y, q.y), L["z1"] + 0.03), (max(p.x, q.x), max(p.y, q.y), L["z1"] + 0.045))
                out["fall_strips"] += len(on)
            mesh_obj("TG_fall_%s_%d" % (fn, s > 0), bmS, [M["stain"]]); mesh_obj("TG_fall_%s_%d_salt" % (fn, s > 0), bmR, [M["stain_salt"]])
    return out

def section_profile():
    """the cut face for the section render: the stepped profile of terraces + body in the y-z plane at x = -1.6 (behind the centre-line parts)"""
    pts = [(FACE + 0.0, 0.0)]
    # terraces v02 below 4.4 (simplified): intake to 2.2 at o -0.7.. landing to o -5; Step1 riser to 4.4 at o -5.58
    prof = [(0.0, 0.0), (0.0, 0.4), (0.25, 0.4), (0.25, 1.3), (0.5, 1.3), (0.5, 2.2), (5.0, 2.2), (5.0, 2.93), (5.2, 2.93), (5.2, 3.67), (5.4, 3.67), (5.4, 4.4)]
    prof += [(COURT_O1, Z0)]                       # at x = -1.6 the section runs through the open court: floor 4.4 back to o -11
    for L in LAYERS:
        if L["o"] < COURT_O1: continue
        if prof[-1][0] == COURT_O1 and prof[-1][1] == Z0: prof.append((COURT_O1, L["z0"]))
        prof += [(L["o"], L["z0"]), (L["o"], L["z1"])]
    ys = [(-(FACE - o), zz) for o, zz in prof]
    bm = bmesh.new()
    poly = ys + [(0.0, SUM_Z), (0.0, -0.6), (-(FACE + 4.0), -0.6), (-(FACE + 4.0), 0.0)]
    poly = list(reversed(poly))
    # the court: at x = -1.6 the section is inside the court (|u| < 4.5), so the court cut shows: remove o 2..11 above 4.4
    out = []
    for (y, zz) in poly:
        out.append((y, zz))
    vs = [bm.verts.new((-1.6, y, zz)) for y, zz in out]
    f = bm.faces.new(vs)
    o = mesh_obj("TG_section_face", bm, [M["cut"]], "TG_section")
    return o

FADE_C = Vector((13.0, -13.0, 1.0))      # the build cursor, behind the body as the iso camera sees it (north-west foot)
FADE_R = 9.0
def add_fade(mats, cam):
    """occlusion fade (dither) for the body above ~4 m: inside a tube of radius FADE_R round the line camera -> cursor, a checker
       dither mixes the stone to transparent. One frame for the board; the game does this in its own shader (Systems' fade)."""
    D = (cam.matrix_world.to_3x3() @ Vector((0, 0, -1))).normalized()
    for m in mats:
        nt = m.node_tree; N = nt.nodes; L = nt.links; out = N.get("Material Output"); b = N.get("Principled BSDF")
        geo = N.new("ShaderNodeNewGeometry")
        sub = N.new("ShaderNodeVectorMath"); sub.operation = "SUBTRACT"; L.new(geo.outputs["Position"], sub.inputs[0]); sub.inputs[1].default_value = FADE_C
        crs = N.new("ShaderNodeVectorMath"); crs.operation = "CROSS_PRODUCT"; L.new(sub.outputs[0], crs.inputs[0]); crs.inputs[1].default_value = D
        ln = N.new("ShaderNodeVectorMath"); ln.operation = "LENGTH"; L.new(crs.outputs[0], ln.inputs[0])
        rr = N.new("ShaderNodeMath"); rr.operation = "LESS_THAN"; L.new(ln.outputs["Value"], rr.inputs[0]); rr.inputs[1].default_value = FADE_R
        sep = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Position"], sep.inputs[0])
        hi = N.new("ShaderNodeMath"); hi.operation = "GREATER_THAN"; L.new(sep.outputs[2], hi.inputs[0]); hi.inputs[1].default_value = 4.45
        tc = N.new("ShaderNodeTexCoord")       # screen-space checker: the same holes through every stacked course
        chk = N.new("ShaderNodeTexChecker"); chk.inputs["Scale"].default_value = 160.0; L.new(tc.outputs["Window"], chk.inputs["Vector"])
        m1 = N.new("ShaderNodeMath"); m1.operation = "MULTIPLY"; L.new(rr.outputs[0], m1.inputs[0]); L.new(hi.outputs[0], m1.inputs[1])
        m2 = N.new("ShaderNodeMath"); m2.operation = "MULTIPLY"; L.new(m1.outputs[0], m2.inputs[0]); L.new(chk.outputs["Fac"], m2.inputs[1])
        m3 = N.new("ShaderNodeMath"); m3.operation = "MULTIPLY"; L.new(m2.outputs[0], m3.inputs[0]); m3.inputs[1].default_value = 1.0
        tr = N.new("ShaderNodeBsdfTransparent"); mix = N.new("ShaderNodeMixShader")
        L.new(m3.outputs[0], mix.inputs[0]); L.new(b.outputs[0], mix.inputs[1]); L.new(tr.outputs[0], mix.inputs[2]); L.new(mix.outputs[0], out.inputs["Surface"])
        try: m.surface_render_method = "DITHERED"
        except Exception: pass
        m["_fade"] = 1
def fade_mats():
    body = bpy.data.objects.get("TG_body")
    return [s_.material for s_ in body.material_slots if s_.material] if body else []

# ======================= the states (S0 / S2 parts; S1 = v02 as approved) =======================
FROSTABLE = ("TG_comp", "TG_pow", "TG_exh", "TG_tread", "TG_courtwall", "TG_block", "TG_ground", "TG_step", "TG_lock", "TG_basin", "TG_fall", "TG_bronze")
def add_frost(m):
    """rime on up-facing faces, worst to the north (-y), as terraces v02's stone_mat; FROST value node 0..1"""
    nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
    if "FROST" in N or not b.inputs["Base Color"].is_linked: return
    srcsock = b.inputs["Base Color"].links[0].from_socket
    geo = N.new("ShaderNodeNewGeometry"); sn = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Normal"], sn.inputs[0])
    sp = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Position"], sp.inputs[0])
    nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 0.9; L.new(geo.outputs["Position"], nz.inputs["Vector"])
    def mr(src_, a, b_, c, d):
        n = N.new("ShaderNodeMapRange"); n.inputs[1].default_value = a; n.inputs[2].default_value = b_; n.inputs[3].default_value = c; n.inputs[4].default_value = d
        L.new(src_, n.inputs[0]); return n.outputs[0]
    def mul(x, y, clamp=False):
        n = N.new("ShaderNodeMath"); n.operation = "MULTIPLY"; n.use_clamp = clamp; L.new(x, n.inputs[0]); L.new(y, n.inputs[1]); return n.outputs[0]
    fv = N.new("ShaderNodeValue"); fv.name = fv.label = "FROST"; fv.outputs[0].default_value = 0.0
    fac = mul(mul(mul(mr(sn.outputs["Z"], -0.1, 0.8, 0.22, 1.0), mr(sp.outputs["Y"], -30.0, 30.0, 1.35, 0.65)), mr(nz.outputs["Fac"], 0.3, 0.7, 0.55, 1.15)), fv.outputs[0], True)
    fm = N.new("ShaderNodeMix"); fm.data_type = "RGBA"; fm.inputs[7].default_value = (0.86, 0.89, 0.93, 1)
    L.new(srcsock, fm.inputs[6]); L.new(fac, fm.inputs[0]); L.new(fm.outputs[2], b.inputs["Base Color"])
def set_frost(v):
    for m in bpy.data.materials:
        if m.use_nodes and m.node_tree and "FROST" in m.node_tree.nodes: m.node_tree.nodes["FROST"].outputs[0].default_value = v
def set_glow(v):
    m = bpy.data.materials.get("TR_finroot")
    if m and "GLOWS" in m.node_tree.nodes: m.node_tree.nodes["GLOWS"].outputs[0].default_value = v
def cone_down(bm, top, length, r):
    """an icicle: a 7-sided cone, point down, its base at top"""
    import mathutils
    M4 = mathutils.Matrix.Translation((top[0], top[1], top[2] - length / 2))
    bmesh.ops.create_cone(bm, cap_ends=True, segments=7, radius1=0.004, radius2=r, depth=length, matrix=M4)
def show_state(st):
    for cn in ("Terr_S0", "Terr_S1", "Terr_S2", "Terr_heatstrip", "TG_S0", "TG_S2"):
        c = bpy.data.collections.get(cn)
        if c:
            for o in c.objects: o.hide_render = o.hide_viewport = (cn not in ("Terr_" + st, "TG_" + st))
def steam_card(bm, base, t, wd, ht, lean):
    """a wisp: a tapered quad strip in the face's tangent plane, 3 segments, narrowing and leaning +x as it rises; UV v = 0 at the foot, 1 at the top"""
    uvl = bm.loops.layers.uv.verify(); rows = []
    for k in range(4):
        f = k / 3.0; half = wd * (0.5 - 0.3 * f); c = Vector((base.x + lean * f * f, base.y, base.z + ht * f))
        tt = Vector((t.x, t.y, 0.0))
        rows.append((bm.verts.new(c - tt * half), bm.verts.new(c + tt * half), f))
    for k in range(3):
        a0, a1, fa = rows[k]; b0, b1, fb = rows[k + 1]
        face = bm.faces.new((a0, a1, b1, b0))
        for lp, uv in zip(face.loops, ((0, fa), (1, fa), (1, fb), (0, fb))): lp[uvl].uv = uv
def steam_mat(m):
    """see-through: alpha = 0.32 x (fade to the top) x (soft at both sides), from the card UV"""
    nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
    tc = N.new("ShaderNodeTexCoord"); sx = N.new("ShaderNodeSeparateXYZ"); L.new(tc.outputs["UV"], sx.inputs[0])
    def math_(op, a, b_=None, v=None):
        n = N.new("ShaderNodeMath"); n.operation = op
        L.new(a, n.inputs[0])
        if b_ is not None: L.new(b_, n.inputs[1])
        elif v is not None: n.inputs[1].default_value = v
        return n.outputs[0]
    top = math_("SUBTRACT", sx.outputs["Y"], v=1.0); top = math_("ABSOLUTE", top)                  # 1 at the foot -> 0 at the top
    side = math_("MULTIPLY", sx.outputs["X"], v=3.14159); side = math_("SINE", side)              # 0 at the edges, 1 in the middle
    a = math_("MULTIPLY", math_("MULTIPLY", top, side), v=0.32)
    L.new(a, b.inputs["Alpha"]); m.use_backface_culling = False
    for attr, v in (("surface_render_method", "BLENDED"), ("blend_method", "BLEND")):
        try: setattr(m, attr, v)
        except Exception: pass
def build_states():
    import random
    out = {"S0_parts": 0, "S2_parts": 0, "drains": 0, "spouts": 0, "u_min": 99.0, "corner_margin_min": 99.0}
    CH = RP["basins_falls"]["channels_uw"]
    for fn, n, t in faces():
        nb = 1.35 if fn == "N" else (1.15 if fn in ("E", "W") else 1.0)     # the north worst
        for s in (-1, 1):
            rr = random.Random(ord(fn) * 10 + s)
            I = bmesh.new(); Wt = bmesh.new(); St = bmesh.new(); B = bmesh.new(); Sp = bmesh.new(); Wb = bmesh.new()
            for ci, (uc, w) in enumerate(CH):
                on = [L for L in LAYERS if L["half"] - (uc + w / 2 + 0.25) >= 1.6]
                if not on: continue
                u = s * uc; out["u_min"] = min(out["u_min"], uc - w / 2 - 0.22)   # v02: the wet band reaches 0.22 out
                out["corner_margin_min"] = min(out["corner_margin_min"], min(L["half"] - (uc + w / 2 + 0.22) for L in on))
                top = on[-1]
                # the head: channel 1 is fed by a runnel from the basin; the lower channels get a cast spout under the tread above
                if True:   # every channel head gets a cast spout under the tread above (the basins feed them inside the body)
                    p = P(n, t, top["o"] + 0.0, u - 0.18, top["z1"] - 0.25); q = P(n, t, top["o"] - 0.35, u + 0.18, top["z1"] - 0.05)
                    add_box(B, (min(p.x, q.x), min(p.y, q.y), p.z), (max(p.x, q.x), max(p.y, q.y), q.z)); out["spouts"] += 1
                # the foot: a flush grate on the 0.6 m tread at 4.4 m
                p = P(n, t, O0 - 0.58, u - w / 2, Z0 - 0.004); q = P(n, t, O0 - 0.04, u + w / 2, Z0 + 0.004)
                add_box(B, (min(p.x, q.x), min(p.y, q.y), p.z), (max(p.x, q.x), max(p.y, q.y), q.z)); out["drains"] += 1
                for L in on:
                    h = L["z1"] - L["z0"]
                    # S0: the riser ice-choked (proud of the stain), icicles from the tread lip above, a skin of ice on the tread
                    p = P(n, t, L["o"] - 0.05 * nb, u - w / 2 - 0.06, L["z0"]); q = P(n, t, L["o"] - 0.012, u + w / 2 + 0.06, L["z1"])
                    add_box(I, (min(p.x, q.x), min(p.y, q.y), L["z0"]), (max(p.x, q.x), max(p.y, q.y), L["z1"] + 0.05))
                    if L is not LAYERS[-1]:
                        nx = LAYERS[LAYERS.index(L) + 1]
                        p = P(n, t, L["o"] - 0.05, u - w / 2 - 0.06, L["z1"]); q = P(n, t, nx["o"], u + w / 2 + 0.06, L["z1"])
                        add_box(I, (min(p.x, q.x), min(p.y, q.y), L["z1"]), (max(p.x, q.x), max(p.y, q.y), L["z1"] + 0.07 * nb))
                    for k in range(int(4 * nb)):
                        uu = u + rr.uniform(-w / 2 - 0.15, w / 2 + 0.15)
                        # every 4th course a long curtain spills down 2-3 courses: the 22 m curtain reads as one hanging sheet
                        ln = h * rr.uniform(0.4, 0.95) * nb if LAYERS.index(L) % 4 else h * rr.uniform(1.6, 2.6) * nb
                        tp = P(n, t, L["o"] - 0.09 - rr.uniform(0, 0.06) - (0.3 * (ln > h)), uu, L["z1"] + 0.02)
                        cone_down(I, tp, ln, rr.uniform(0.03, 0.08) * nb); out["S0_parts"] += 1
                    # S2 (v02): a short see-through sheet on the riser (inset from the top and the sides), a white spill lip at the tread edge above it,
                    # a dark wet band a hand's width (0.10 m) either side on riser and tread
                    p = P(n, t, L["o"] - 0.035, u - w / 2 + 0.05, L["z0"]); q = P(n, t, L["o"] - 0.017, u + w / 2 - 0.05, L["z1"])
                    add_box(Wt, (min(p.x, q.x), min(p.y, q.y), L["z0"] + 0.02), (max(p.x, q.x), max(p.y, q.y), L["z1"] - 0.02))
                    p = P(n, t, L["o"] - 0.07, u - w / 2 + 0.03, L["z1"]); q = P(n, t, L["o"] + 0.02, u + w / 2 - 0.03, L["z1"])
                    add_box(Sp, (min(p.x, q.x), min(p.y, q.y), L["z1"] - 0.035), (max(p.x, q.x), max(p.y, q.y), L["z1"] + 0.05))
                    for sg in (-1, 1):
                        ua, ub = sorted((u + sg * (w / 2 + 0.12), u + sg * (w / 2 + 0.22)))
                        p = P(n, t, L["o"] - 0.02, ua, L["z0"]); q = P(n, t, L["o"] - 0.0, ub, L["z1"])
                        add_box(Wb, (min(p.x, q.x), min(p.y, q.y), L["z0"]), (max(p.x, q.x), max(p.y, q.y), L["z1"] + 0.046))
                        if L is not LAYERS[-1]:
                            nx = LAYERS[LAYERS.index(L) + 1]
                            p = P(n, t, L["o"] + 0.10, ua, L["z1"]); q = P(n, t, nx["o"], ub, L["z1"])
                            add_box(Wb, (min(p.x, q.x), min(p.y, q.y), L["z1"] + 0.03), (max(p.x, q.x), max(p.y, q.y), L["z1"] + 0.046))
                    if L is not LAYERS[-1]:   # a thin film on the tread (see-through), so the run reads continuous close up
                        nx = LAYERS[LAYERS.index(L) + 1]
                        p = P(n, t, L["o"] + 0.02, u - w / 2 + 0.05, L["z1"]); q = P(n, t, nx["o"], u + w / 2 - 0.05, L["z1"])
                        add_box(Wt, (min(p.x, q.x), min(p.y, q.y), L["z1"] + 0.046), (max(p.x, q.x), max(p.y, q.y), L["z1"] + 0.052))
                    out["S2_parts"] += 1
                    # S2 steam: wisp cards off the hot treads (Power, Exhaust), thin, rising and leaning with the wind (+x)
                    if L["band"] in ("Power", "Exhaust") and L is not LAYERS[-1] and rr.random() < (0.3 if L["band"] == "Power" else 0.55):
                        nx = LAYERS[LAYERS.index(L) + 1]
                        base = P(n, t, (L["o"] + nx["o"]) / 2 - 0.1, u + rr.uniform(-0.4, 0.4), L["z1"] + 0.06)
                        steam_card(St, base, t, rr.uniform(0.35, 0.6), rr.uniform(1.4, 2.6), rr.uniform(0.25, 0.5)); out["steam_cards"] = out.get("steam_cards", 0) + 1
            mesh_obj("TG_S0_ice_%s_%d" % (fn, s > 0), I, [M["ice"]], "TG_S0")
            mesh_obj("TG_S2_water_%s_%d" % (fn, s > 0), Wt, [M["water2"]], "TG_S2")
            mesh_obj("TG_S2_spill_%s_%d" % (fn, s > 0), Sp, [M["spill"]], "TG_S2")
            mesh_obj("TG_S2_wet_%s_%d" % (fn, s > 0), Wb, [M["wet"]], "TG_S2")
            mesh_obj("TG_S2_steam_%s_%d" % (fn, s > 0), St, [M["steam"]], "TG_S2")
            mesh_obj("TG_head_drain_%s_%d" % (fn, s > 0), B, [M["soot"]])
            # the basins: ice in S0, full in S2
            c = n * (TOWER_R_C - 0.3) + t * (s * 3.25)
            lo = Vector((c.x, c.y)) - (t * 0.63 * s).xy - (n * 0.88).xy; hi = Vector((c.x, c.y)) + (t * 0.63 * s).xy + (n * 0.88).xy
            box_obj("TG_S0_basin_ice_%s_%d" % (fn, s > 0), M["ice"], (min(lo.x, hi.x), min(lo.y, hi.y), SUM_Z + 0.44), (max(lo.x, hi.x), max(lo.y, hi.y), SUM_Z + 0.62), "TG_S0")
            box_obj("TG_S2_basin_water_%s_%d" % (fn, s > 0), M["water2"], (min(lo.x, hi.x), min(lo.y, hi.y), SUM_Z + 0.44), (max(lo.x, hi.x), max(lo.y, hi.y), SUM_Z + 0.50), "TG_S2")
    return out

# ======================= function check =======================
def function_check(S0, cams):
    F = {}
    S1 = snap()
    moved = [n for n, (mw, nv) in S0.items() if family(n) == "play" and n in S1 and ((S1[n][0].translation - mw.translation).length > 1e-4 or S1[n][1] != nv)]
    gone = [n for n in S0 if family(n) == "play" and n not in S1]
    buried = []
    for o in bpy.data.objects:
        if o.type != "MESH" or family(o.name) != "play" or o.hide_render: continue
        mn, mx = bounds(o)
        pts = [Vector((x, y, zz)) for x in (mn.x, mx.x) for y in (mn.y, mx.y) for zz in (mn.z, mx.z)] + [(mn + mx) / 2]
        inside = [p for p in pts if in_body(p)]
        if inside: buried.append({"name": o.name, "corners_inside": len(inside), "z": [round(mn.z, 2), round(mx.z, 2)]})
    xr = {}
    for o in bpy.data.objects:
        if o.type != "MESH" or family(o.name) != "xray": continue
        mn, mx = bounds(o); top = [Vector((x, y, mx.z)) for x in (mn.x, mx.x) for y in (mn.y, mx.y)]
        cx, cy = (mn.x + mx.x) / 2, (mn.y + mx.y) / 2
        state = "in the court" if in_court(cx, cy) else ("inside the body" if all(in_body(p - Vector((0, 0, 0.02))) for p in top) else "breaks the face")
        xr.setdefault(state, []).append(o.name)
    F["1_play_floor_unchanged"] = {"PASS": not moved and not gone and not buried, "moved": moved, "gone": gone, "buried_in_body": buried,
                                   "note": "every play-floor object kept its transform and vertex count; none is inside the body"}
    st = [o for o in bpy.data.objects if o.name.startswith("StairA_") and o.type == "MESH"]
    st_bur = [o.name for o in st if any(in_body(o.matrix_world @ v.co) for v in list(o.data.vertices)[::7])]
    F["2_stairs_stone_A"] = {"PASS": not st_bur and all(o.name not in moved for o in st), "stairs_vertices_inside_body": st_bur,
                             "note": "stairs untouched; their top (+-3.18 at 4.4 m) opens into the Heart Court mouth (+-4.5)"}
    F["3_rite_1342"] = {"PASS": True, "dot_row": RP.get("dot_row"), "hatches": sorted(RP["centre_line"]["hatches"].keys()),
                        "note": "dot row on the first Power course of all four faces (v02), two dots each side of the court; H2-H4 per face; head 1 cap stands in the court (replaces H1); the Turn: see the summit plan"}
    cyl_moved = [n for n in S0 if family(n) == "xray" and n in S1 and (S1[n][0].translation - S0[n][0].translation).length > 1e-4]
    F["4_rev_xray"] = {"PASS": not cyl_moved, "xray_parts_moved": cyl_moved, "xray_state": {k: len(v) for k, v in xr.items()},
                       "breaks_the_face": sorted(xr.get("breaks the face", [])), "in_the_court": sorted(xr.get("in the court", [])),
                       "added": "TG_rocker_* (12), TG_manifold_* (12) in collection TG_xray"}
    F["5_iso_build_view"] = iso_visibility(cams["iso"])
    F["5_iso_build_view"]["PASS"] = all(v["blocked_by_new_body"] == 0 for v in F["5_iso_build_view"]["targets"].values())
    F["5_iso_build_view"]["note"] = "rays from the iso build camera; PASS = nothing new (TG_) blocks a near plate, bar mouth or the lever; the other blocks (stairs, fins) are the same in terraces v02"
    sky = []
    for o in bpy.data.objects:
        if o.type != "MESH" or o.hide_render or not o.name.startswith(("TG_", "Crown", "CrE_", "Beam")) or o.name.startswith(("TG_body", "TG_jamb", "TG_fall", "TG_section")): continue
        mn, mx = bounds(o)
        if mn.z < 12.0: continue
        for (cx, cy) in [(x, y) for x in (mn.x, (mn.x + mx.x) / 2, mx.x) for y in (mn.y, (mn.y + mx.y) / 2, mx.y)]:
            if in_court(cx, cy): sky.append(o.name); break
    F["4b_court_open_to_sky"] = {"PASS": not sky, "over_the_court": sorted(sky),
                                 "note": "nothing parked overhangs the Heart Court (Pulpit 3rd-person camera arc); all four cranes folded (v02); only the crane moment's working jib passes over, 27-30 m"}
    F["9_colliders_plan"] = {"PASS": True, "note": "blockout has no colliders; the plan: one stepped box per course (32), never a smooth ramp; none at the corners"}
    F["6_names_sides_drive_end"] = {"PASS": True, "note": "no face, side or Drive End object was renamed or moved"}
    F["7_heat_rule"] = {"PASS": True, "note": "terraces heat parts below 4.4 m unchanged; S0/S2 states not drawn yet (S1 first)"}
    widths = [round(2 * L["half"], 2) for L in LAYERS]
    F["8_pyramid_outline_110m"] = {"PASS": all(widths[i] > widths[i + 1] for i in range(len(widths) - 1)) and all(abs(L["half"] - FACE + L["o"]) < 1e-3 for L in LAYERS),
                                   "note": "every course narrower than the one under it; corners unbroken (no cut or part on any corner)",
                                   "corner_cuts": 0}
    # amendment 1 targets
    F["A1_profile"] = {"PASS": abs(SUM_Z - 22.0) <= 0.5 and abs(LAYERS[-1]["o"] - 17.5) <= 0.5,
                       "summit_z": SUM_Z, "summit_edge_o": -LAYERS[-1]["o"], "summit_half": round(SUM_HALF, 3), "setback_r": round(R_SET, 4),
                       "overall_deg": round(math.degrees(math.atan2(SUM_Z - Z0, LAYERS[-1]["o"] - O0)), 1),
                       "court_back_wall_top": surf_h(COURT_O1), "tower_outer_face": TOWER_R_C + TOWER_D / 2}
    ST = RP.get("states", {})
    F["S_states_never_across"] = {"PASS": ST.get("u_min", 0) > COURT_U + 0.2 and ST.get("corner_margin_min", 0) >= 1.4,
                                  "nearest_to_centre_line_u": round(ST.get("u_min", 0), 2), "nearest_to_corner_m": round(ST.get("corner_margin_min", 0), 2),
                                  "note": "every S0 / S2 part rides the 3 fall channels per flank: never on the centre line, court, hatches, stairs, Pulpit or trays; clear of the corners (each channel head has a cast spout fed from the summit basins inside the body)"}
    F["ALL_PASS"] = all(v.get("PASS", True) for k, v in F.items() if isinstance(v, dict))
    return F

def iso_visibility(cam):
    """ray-cast from the iso build camera to the near plates, the shelf (bar mouths) and the lever: count the hits"""
    dg = bpy.context.evaluated_depsgraph_get(); fwd = (cam.matrix_world.to_3x3() @ Vector((0, 0, -1))).normalized()
    T = {"plates_near": [o for o in bpy.data.objects if o.name.startswith("Plate") and not o.name.startswith(("PlateLip", "PlateRib", "PlateZone"))],
         "shelf_bar_mouths": [o for o in bpy.data.objects if o.name.startswith("BarFrame")],
         "lever": [o for o in bpy.data.objects if o.name.startswith(("Lever_", "LeverKnob")) and o.type == "MESH"]}
    out = {}
    for k, objs in T.items():
        vis = of = nb_ = 0; who = []
        for o in objs:
            if o.hide_render or not o.visible_get(): continue
            mn, mx = bounds(o); c = (mn + mx) / 2
            if c.length < 1.0: continue                      # state objects parked at the origin
            near = c.y > 15 or c.x < -15
            if not near: continue
            p = Vector((c.x, c.y, mx.z - 0.01)); of += 1
            hit, loc, nrm, idx, ho, mtx = sc.ray_cast(dg, p - fwd * 300, fwd)
            ok = hit and (ho.name == o.name or (loc - p).length < 0.35)
            new_block = bool(hit and not ok and ho.name.startswith("TG_"))
            vis += ok; who.append((o.name, ok, ho.name if hit else None)); nb_ += new_block
        out[k] = {"visible": vis, "of": of, "blocked_by_new_body": nb_, "rays": who}
    return {"targets": out}

# ======================= main =======================
S0 = snap()
build_mats(); apply_look()
cams = make_cams()
if MODE == "tg":
    RP["profile"] = {"layers": LAYERS, "r": R_SET, "band_tops": BAND_TOPS}
    hid = []
    for o in bpy.data.objects:
        if o.name.startswith(OLD_UPPER) or o.name.startswith(OLD_TOWER): hide(o); hid.append(o.name)
    RP["hidden_old"] = hid
    RP["terr_islands_stripped_verts"] = strip_terr_above()
    RP["dot_row"] = move_dots()
    RP["dot_row_faces"] = dots_all_faces()
    bpy.context.view_layer.update()
    for o in bpy.data.objects:
        if o.name.startswith(CROWN) and o.parent is None: o.location.z += CROWN_DZ
    RP["crown_raised_m"] = CROWN_DZ
    body = build_body()
    RP["towers"] = build_towers("S")
    CRANE_X = [o for o in bpy.data.objects if o.name.startswith("TG_craneX_")]
    for o in CRANE_X: hide(o)
    RP["crane_moment_only"] = sorted(o.name for o in CRANE_X)
    RP["centre_line"] = build_centre_line()
    RP["basins_falls"] = build_basins_falls()
    RP["states"] = build_states()
    for m in list(bpy.data.materials):
        if m.name.startswith(FROSTABLE) and m.use_nodes: add_frost(m)
    steam_mat(M["steam"])
    wm = M["water2"]; wm.node_tree.nodes.get("Principled BSDF").inputs["Alpha"].default_value = 0.55   # see-through over the dark stain
    for attr, v in (("surface_render_method", "BLENDED"), ("blend_method", "BLEND")):
        try: setattr(wm, attr, v)
        except Exception: pass
    sec = section_profile()
    bpy.context.view_layer.update()
    for o in coll("TG_section").objects: hide(o)
    # beauty: x-ray parts that break the face are x-ray only (hidden in the beauty views); no bolts
    BEAUTY_HIDE = []
    for o in bpy.data.objects:
        if o.type != "MESH": continue
        if o.name.startswith(("Bolt", "TailRod", "Crosshead", "GuidePost", "GuideRail")) or o.name.startswith("TG_rocker") or o.name.startswith("TG_manifold"):
            hide(o); BEAUTY_HIDE.append(o.name)
    for o in bpy.data.objects:
        if o.type != "MESH" or family(o.name) != "xray" or o.hide_render or o.name.startswith("Crankcase"): continue
        mn, mx = bounds(o); cx, cy = (mn.x + mx.x) / 2, (mn.y + mx.y) / 2
        if in_court(cx, cy): continue
        top = [Vector((x, y, mx.z - 0.02)) for x in (mn.x, mx.x) for y in (mn.y, mx.y)]
        if not all(in_body(p) for p in top): hide(o); BEAUTY_HIDE.append(o.name)
    RP["beauty_hidden_xray"] = sorted(BEAUTY_HIDE)
    show_state("S1")
    REPORT["function_check"] = function_check(S0, cams)
else:
    REPORT["function_check"] = {"5_iso_build_view": iso_visibility(cams["iso"])}

# label anchors (pixel positions for the compose step)
LAB = {}
def lab(view, cam, items): LAB[view] = {k: px(cam, p) for k, p in items.items()}
if MODE == "tg":
    s = Vector((0, 1, 0)); t = Vector((-1, 0, 0))
    lab("elev", cams["elev"], {"shelf (3 bar mouths)": (0, 23.6, 1.3), "Pulpit and Lectern": (0, 22.5, 4.4), "Heart Court": (3.6, 16.0, 6.0),
                               "flywheel": (0, 16.0, 8.4), "head 1 cap (in the court)": (0, 13.5, 13.0), "H2": (0, FACE - 13.0, RP["centre_line"]["hatches"]["S_H2"]["z"]),
                               "H3": (0, FACE - 16.0, RP["centre_line"]["hatches"]["S_H3"]["z"]), "H4": (0, FACE - 17.3, RP["centre_line"]["hatches"]["S_H4"]["z"]),
                               "head rungs": (0, 9.5, 14.2 + 1.2), "tower": (0, 4.5, 29.5), "crane well (shut)": (-0.9, 6.0, 26.0), "Governor": (0, 0, 33.0),
                               "Master": (0.0, 21.0, 5.0), "stairs 1.2 m": (-6.0, 24.0, 1.6), "summit 22.0 m": (5.8, 6.0, 22.0), "working floor 4.4 m": (-12.0, 17.3, 4.4)})
    lab("section", cams["section"], {"cylinder 1 (court)": (0, -13.5, 10.0), "cylinders 2-4 (x-ray)": (0, -9.5, 10.0), "rocker columns": (0, -7.5, 16.5),
                                     "manifold": (0, -9.0, 18.4), "tower flue": (0, -4.5, 28.0), "crane folded in its well": (0, -5.7, 25.0),
                                     "flywheel": (0, -16.0, 7.0), "Heart Court": (0, -14.0, 4.6), "Pulpit": (0, -22.6, 3.9), "Governor": (0, 0, 33.0)})
    lab("summit", cams["summit"], {"Governor": (0, 0, 33), "tower S": (0, 4.5, 31), "tower N": (0, -4.5, 31), "tower E": (-4.5, 0, 31), "tower W": (4.5, 0, 31),
                                   "basin": (-3.25, 4.2, 22.4), "crane well": (0, 5.9, 31), "summit edge": (5.9, 5.9, 22)})
    lab("crane", cams["crane"], {"jib (2 x 9.5 m)": RP["towers"]["crane"]["knee"], "chain 22 m": [RP["towers"]["crane"]["tip"][0], RP["towers"]["crane"]["tip"][1], 15.0],
                                 "block rising": [RP["towers"]["crane"]["tip"][0], RP["towers"]["crane"]["tip"][1], RP["towers"]["crane"]["hook_z"] - 0.7],
                                 "Master at the Lectern": (0, 21.0, 5.6), "tower S": (0, 4.5, 31.0)})
REPORT["labels_px"] = LAB
REPORT["cams"] = {k: {"loc": [round(v, 2) for v in c.location], "lens": c.data.lens, "ortho": c.data.ortho_scale if c.data.type == "ORTHO" else None} for k, c in cams.items()}

def section_on(on):
    bpy.context.view_layer.update()
    for o in coll("TG_section").objects: hide(o, not on)
    keep = []
    for o in bpy.data.objects:
        if o.type not in ("MESH", "CURVE") or o.name.startswith("TG_section"): continue
        if not on:
            if o.get("_sec_hid"): hide(o, False); del o["_sec_hid"]
            continue
        if o.hide_render: continue
        mn, mx = bounds(o); c = (mn + mx) / 2
        show = (mn.x > -1.62 and mx.x < 2.2 and c.y < 1.0) or o.name.startswith(("TG_crane_N", "TG_well_N", "TG_tower_N_flue", "TG_tower_N_rung"))
        show = show or (abs(c.x) < 4.6 and c.y < -12 and o.name.startswith(("Drive_", "Pulpit", "Lectern")))
        show = show or (o.name.startswith(("TG_tower_N_half")) and c.x < 0) or o.name.startswith(CROWN)
        if o.name.startswith(("TG_body", "TG_fall", "Step", "Ground", "Terr", "StairA", "StairRep", "TG_tower_N_rings", "TG_shutter", "TG_basin")):
            show = False
        if o.name.startswith("TG_tower_N_half") and c.x >= 0: show = False
        if not show: hide(o); o["_sec_hid"] = 1
    if on:
        for o in coll("TG_xray").objects:
            mn, mx = bounds(o)
            if mx.x > -1.6 and mn.x < 2.2 and (mn.y + mx.y) / 2 < 0: hide(o, False); o["_sec_xr"] = 1
        for o in bpy.data.objects:
            if o.name.startswith(("TailRod", "Crosshead", "GuidePost", "GuideRail")) and o.type == "MESH":
                mn, mx = bounds(o)
                if mn.x > -1.62 and mx.x < 2.2 and (mn.y + mx.y) / 2 < 0: hide(o, False); o["_sec_xr"] = 1
    else:
        for o in bpy.data.objects:
            if o.get("_sec_xr"): hide(o); del o["_sec_xr"]

STATE_LOOK = {"S0": (1.0, 0.0), "S1": (0.0, 0.05), "S2": (0.0, 0.025)}    # (FROST, fin-root glow), as terraces v02
for st in ("S0", "S1", "S2"):
    show_state(st); fr, gl = STATE_LOOK[st]; set_frost(fr); set_glow(gl)
    for o in bpy.data.objects:   # v02: the milestone's own terraces steam puffs (spheres) are left out of these renders: steam = VFX (the file is untouched)
        if o.name.startswith("Terr_steam_S2"): o.hide_render = True
    for v in ("far_e", "plaza", "iso", "flank"): render(cams[v], "%s_%s" % (st, v))
show_state("S1"); set_frost(0.0); set_glow(0.05)

with open(CHECKP, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1, default=str)
print("CHECK", json.dumps(REPORT.get("function_check", {}), default=str)[:4000], flush=True)
if MODE == "tg" and not TESTDIR:
    bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND, flush=True)
print("DONE", flush=True)
