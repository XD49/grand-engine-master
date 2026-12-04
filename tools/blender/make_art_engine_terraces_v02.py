# Art, 2026-12-04: COOLING TERRACES v02 (GM round 1 notes on v01, 86b95741). Blender only (Eevee), no AI.
# v02 changes: (1) S1 at Base: the fin-root glow nearly off, and faded out with distance (from far only heat above Base shows:
#     orange only from Hot up, as the heat strip);
# (2) the courses win over the fins: a sun higher and to the side, a cut shadow groove at the foot of every course face,
#     stronger course tone banding, and the fins as ONE shorter slot row centred on each course (plain stone above and below,
#     the slot runs unbroken along the course, no posts); (3) a scale frame from the foot of the east face up the courses,
#     with the grey-box Master (1.8 m, Scale_step1) on the first landing, and its spot in the 110 m east frame for an arrow;
# (4) a lit stone nosing and a dark shadow line on every stone tread (the tick-ring line), so the flights read as steps from 110 m;
# (5) Meltdown split: before T5 a flash then dark; after T5 a burst then nothing for 25 s.
# The setback profile stays as v01 (GM decided: 0.35 / 0.29 / 0.21 / 0.17, one ~21 deg batter per band).
# Spec: GM "Cooling terraces spec v03" (office/gm bd58fc4), director SIGNED. Stone stairs A per the director (via the Lead).
# Starts from ART_Engine_milestone_2026-12-04_pre-ruin.blend (cd7c982), which is opened and NEVER saved over.
# Saves ART_Engine_milestone_terraces_v01.blend (new name). Ruin v03 is not touched.
#
# What it builds
#  - Four bands of low courses on the stepped tiers; every landing stays on its locked height:
#      Intake (Step0): a 0.4 footing course + 2 x 0.9 | Compression (Step1): 3 x 0.73 | Power (Step2): 4 x 0.55
#      Exhaust (Step3): 5 x 0.44, and course lines (no setback) on the two top tiers, 5 x 0.44 each: 25 courses in all.
#    Each course has a vertical face and steps back, cut out of the riser only (never added over a landing).
#    Corner buttress strips (2 m) stay uncut, so the corner ridges run unbroken up to the towers.
#    Where a locked part touches a riser (bar frames, mural plates, drive wheels, crankcase noses, tower plinths)
#    the riser is left vertical there: no locked part moves or loses its seat.
#  - Detail: fins in hand-span rows set flush in a recess on every course face, a fin-root plate (the glow),
#    staggered block joints (2-4 m), chisel ticks and course marks, the 1-3-4-2 dot row on its own Power course,
#    vent courses in the Exhaust band, B's stroke bands as carved trim on the top Compression course.
#  - The stone stairs A of make_art_engine_stairs_ab_v01.py (option A, run unchanged) replace the steel flights.
#  - East face only on this board: the cooling falls (a channel per band per flank, cascading course to course,
#    spout at the head, a covered drain at the foot, basins at the Intake foot, drains out), in three states:
#    S0 frozen ruin / S1 dry and hot / S2 coolant runs (T5, coolant_on). State parts sit in collections Terr_S0/S1/S2.
#  - FUNCTION CHECK (JSON): locked parts moved / lost seat or contact / newly buried, stair surfaces at old height,
#    stair + Pulpit + people + lever walk points, tower and crane zones, courses per band, landing edge change.
#  - Renders: before (the milestone) and after at the same cameras; S0/S1/S2 at east 110 m and the ground corner;
#    a riser close-up; a heat strip (Cold, Base, Hot, Near the red line, Meltdown; before and after T5); outline masks.
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_terraces_v01.py
# Test: set TR_TESTDIR (writes there, half size, no blend) and TR_ONLY (comma list of render names).
import bpy, bmesh, os, sys, math, random, json
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC = os.path.join(GBD, "ART_Engine_milestone_2026-12-04_pre-ruin.blend")
STAIRS_PY = os.path.join(ROOT, "tools", "blender", "make_art_engine_stairs_ab_v01.py")
TESTDIR = os.environ.get("TR_TESTDIR")
ONLY = set(filter(None, os.environ.get("TR_ONLY", "").split(",")))
OUTD = TESTDIR or RD
BLEND = os.path.join(GBD, "ART_Engine_milestone_terraces_v02.blend")
CHECKP = os.path.join(OUTD, "ART_EngineTerraces_function_check_v02.json")
def outp(n): return os.path.join(OUTD, "ART_EngineTerraces_%s_v02.png" % n)
HEATS = ("cold", "base", "hot", "nearred", "meltdown")
RENDERS = (["before_east110", "before_ground", "before_far", "before_close", "beforeblack_east110", "beforeblack_far"]
           + ["%s_%s" % (s, v) for s in ("S0", "S1", "S2") for v in ("east110", "ground", "close")]
           + ["S1_far", "afterblack_east110", "afterblack_far", "scale_foot"]
           + ["heat_%s_%s" % (h, t) for t in ("pre", "post") for h in HEATS] + ["heat_meltdown_pre_after", "heat_meltdown_post_after"])
if not TESTDIR:
    for p in [BLEND, CHECKP] + [outp(r) for r in RENDERS]:
        if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)
def want(r): return not ONLY or r in ONLY or any(r.startswith(o) for o in ONLY)

OLD = ("Tread_v03", "Stringer_v03", "StairRail_v03", "PulpitPost_v03", "PulpitRailPost_v03", "PulpitRail_v03", "Pulpit_v03")
FREE = ("Step", "PyramidTop", "Core", "Exhaust")
def is_people(n): return n.startswith(("Master_", "Scale_"))
def bounds(o):
    cs = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return [min(c[i] for c in cs) for i in range(3)], [max(c[i] for c in cs) for i in range(3)]

def open_ms():
    global sc, vl
    bpy.ops.wm.open_mainfile(filepath=SRC)
    sc = bpy.context.scene; vl = bpy.context.view_layer
    for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_rev")
    sun = bpy.data.objects.get("Sun")
    if sun: sun.rotation_euler = (math.radians(28.0), 0.0, math.radians(214.0)); sun.data.energy = 3.0
    if sc.world and sc.world.use_nodes:
        bg = sc.world.node_tree.nodes.get("Background")
        if bg: bg.inputs[1].default_value = 0.30
    sc.render.engine = "BLENDER_EEVEE"
    try: sc.eevee.taa_render_samples = 48
    except Exception: pass
    vl.update()

# ======================= materials =======================
def principled(name, rgb, rough=0.9, metal=0.0, emit=None, es=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value = (*rgb, 1); b.inputs["Roughness"].default_value = rough; b.inputs["Metallic"].default_value = metal
    if emit: b.inputs["Emission Color"].default_value = (*emit, 1); b.inputs["Emission Strength"].default_value = es
    return m
COURSE_Z = [0.0, 0.4, 1.3, 2.2, 2.9333, 3.6667, 4.4, 4.95, 5.5, 6.05, 6.6, 7.04, 7.48, 7.92, 8.36, 8.8, 9.24, 9.68, 10.12, 10.56, 11.0, 11.44, 11.88, 12.32, 12.76]
def stone_mat(name, rgb, var=0.22, frost=(0.86, 0.89, 0.93), rough=0.93, noise_scale=0.55, bands=False):
    """stone colour broken by world-space noise; a FROST value lays rime on up-facing faces, worst to the north (-y)"""
    m = principled(name, rgb, rough); nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
    geo = N.new("ShaderNodeNewGeometry")
    nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = noise_scale; nz.inputs["Detail"].default_value = 6.0
    L.new(geo.outputs["Position"], nz.inputs["Vector"])
    mx = N.new("ShaderNodeMix"); mx.data_type = "RGBA"
    mx.inputs[6].default_value = (*[c * (1 - var) for c in rgb], 1); mx.inputs[7].default_value = (*[min(1, c * (1 + var)) for c in rgb], 1)
    L.new(nz.outputs["Fac"], mx.inputs[0])
    sn = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Normal"], sn.inputs[0])
    sp = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Position"], sp.inputs[0])
    def mr(src, a, b_, c, d):
        n = N.new("ShaderNodeMapRange"); n.inputs[1].default_value = a; n.inputs[2].default_value = b_; n.inputs[3].default_value = c; n.inputs[4].default_value = d
        L.new(src, n.inputs[0]); return n.outputs[0]
    up = mr(sn.outputs["Z"], -0.1, 0.8, 0.22, 1.0)
    north = mr(sp.outputs["Y"], -30.0, 30.0, 1.35, 0.65)
    mott = mr(nz.outputs["Fac"], 0.3, 0.7, 0.55, 1.15)
    fv = N.new("ShaderNodeValue"); fv.name = fv.label = "FROST"; fv.outputs[0].default_value = 0.0
    def mul(x, y, clamp=False):
        n = N.new("ShaderNodeMath"); n.operation = "MULTIPLY"; n.use_clamp = clamp; L.new(x, n.inputs[0]); L.new(y, n.inputs[1]); return n.outputs[0]
    fac = mul(mul(mul(up, north), mott), fv.outputs[0], True)
    fm = N.new("ShaderNodeMix"); fm.data_type = "RGBA"; fm.inputs[7].default_value = (*frost, 1)
    col = mx.outputs[2]
    if bands:   # course tone: each course a slightly different stone, so the courses read from 110 m (a texture-pass proposal)
        zr = mr(sp.outputs["Z"], 0.0, 13.2, 0.0, 1.0); rp = N.new("ShaderNodeValToRGB"); cr = rp.color_ramp; cr.interpolation = "CONSTANT"
        rb = random.Random(5); vals = [(0.70 if i % 2 else 1.0) * rb.uniform(0.95, 1.05) for i in range(len(COURSE_Z))]
        cr.elements[0].position = 0.0; cr.elements[0].color = (vals[0],) * 3 + (1,)
        cr.elements[1].position = COURSE_Z[1] / 13.2; cr.elements[1].color = (vals[1],) * 3 + (1,)
        for i in range(2, len(COURSE_Z)):
            e = cr.elements.new(COURSE_Z[i] / 13.2); e.color = (vals[i],) * 3 + (1,)
        L.new(zr, rp.inputs[0]); mm = N.new("ShaderNodeMix"); mm.data_type = "RGBA"; mm.blend_type = "MULTIPLY"; mm.inputs[0].default_value = 1.0
        L.new(col, mm.inputs[6]); L.new(rp.outputs[0], mm.inputs[7]); col = mm.outputs[2]
    L.new(col, fm.inputs[6]); L.new(fac, fm.inputs[0]); L.new(fm.outputs[2], b.inputs["Base Color"])
    return m
def veil_mat(name, rgb, alpha, emit=None, es=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; nt = m.node_tree; N = nt.nodes; L = nt.links
    N.clear(); out = N.new("ShaderNodeOutputMaterial"); em = N.new("ShaderNodeEmission"); tr = N.new("ShaderNodeBsdfTransparent")
    df = N.new("ShaderNodeBsdfDiffuse"); df.inputs[0].default_value = (*rgb, 1)
    em.inputs[0].default_value = (*(emit or rgb), 1); em.inputs[1].default_value = es
    ad = N.new("ShaderNodeAddShader"); L.new(df.outputs[0], ad.inputs[0]); L.new(em.outputs[0], ad.inputs[1])
    # soft edge: more see-through where the surface turns away (layer weight facing)
    lw = N.new("ShaderNodeLayerWeight"); lw.inputs[0].default_value = 0.35
    inv = N.new("ShaderNodeMapRange"); inv.inputs[1].default_value = 0.0; inv.inputs[2].default_value = 1.0
    inv.inputs[3].default_value = 1.0 - alpha; inv.inputs[4].default_value = 1.0
    L.new(lw.outputs["Facing"], inv.inputs[0]); m.use_backface_culling = True
    mxs = N.new("ShaderNodeMixShader"); L.new(inv.outputs[0], mxs.inputs[0]); L.new(ad.outputs[0], mxs.inputs[1]); L.new(tr.outputs[0], mxs.inputs[2])
    L.new(mxs.outputs[0], out.inputs[0])
    for attr, v in (("surface_render_method", "BLENDED"), ("blend_method", "BLEND")):
        try: setattr(m, attr, v)
        except Exception: pass
    return m
def build_mats(bands=False):
    M = {"stone": stone_mat("TR_stone", (0.36, 0.33, 0.30), bands=bands), "stairstone": stone_mat("TR_stairstone", (0.36, 0.33, 0.30)),
         "fin": stone_mat("TR_fin", (0.33, 0.30, 0.27), var=0.12),
         "root": principled("TR_finroot", (0.05, 0.035, 0.03), 0.9, emit=(1.0, 0.32, 0.07), es=0.0),
         "cut": principled("TR_cut", (0.075, 0.068, 0.062), 1.0),
         "soot": principled("TR_soot", (0.03, 0.028, 0.026), 1.0),
         "dot": principled("TR_dot", (0.62, 0.44, 0.16), 0.35, 0.8),
         "water": principled("TR_water", (0.50, 0.76, 0.60), 0.08, emit=(0.40, 0.62, 0.48), es=0.35),
         "ice": principled("TR_ice", (0.80, 0.89, 0.95), 0.18, emit=(0.70, 0.80, 0.88), es=0.12),
         "salt": principled("TR_salt", (0.93, 0.92, 0.86), 1.0),
         "stain": principled("TR_stain", (0.40, 0.60, 0.44), 0.9),
         "steam": veil_mat("TR_steam", (0.95, 0.96, 0.97), 0.30, emit=(0.9, 0.9, 0.9), es=0.2),
         "shimmer": veil_mat("TR_shimmer", (1.0, 0.85, 0.65), 0.08, emit=(1.0, 0.6, 0.3), es=0.12),
         "nosing": stone_mat("TR_nosing", (0.66, 0.62, 0.56), var=0.10, rough=0.75)}
    root_fade(M["root"])
    return M
def root_fade(m):
    """the root glow is a heat read, not a lamp: full when near (under 12 m); from far (over 45 m) only what is above Base shows.
       out = G * fade + max(G - 0.3, 0) * (1 - fade), fade 1 -> 0 from 12 m to 45 m. G is the GLOWS value node."""
    nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
    g = N.new("ShaderNodeValue"); g.name = g.label = "GLOWS"; g.outputs[0].default_value = 0.0
    cam = N.new("ShaderNodeCameraData")
    fd = N.new("ShaderNodeMapRange"); fd.clamp = True
    fd.inputs[1].default_value = 12.0; fd.inputs[2].default_value = 45.0; fd.inputs[3].default_value = 1.0; fd.inputs[4].default_value = 0.0
    L.new(cam.outputs["View Distance"], fd.inputs[0])
    def op(o, x, y):
        n = N.new("ShaderNodeMath"); n.operation = o
        for i, v in enumerate((x, y)):
            if isinstance(v, float): n.inputs[i].default_value = v
            else: L.new(v, n.inputs[i])
        return n.outputs[0]
    near = op("MULTIPLY", g.outputs[0], fd.outputs[0])
    far = op("MULTIPLY", op("MAXIMUM", op("SUBTRACT", g.outputs[0], 0.3), 0.0), op("SUBTRACT", 1.0, fd.outputs[0]))
    L.new(op("ADD", near, far), b.inputs["Emission Strength"])

# ======================= cameras and render looks =======================
def newcam(name, loc, at=None, lens=35, direction=None):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000; cd.clip_start = 0.1
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co); co.location = loc
    d = Vector(direction) if direction else (Vector(at) - Vector(loc))
    co.rotation_mode = "QUATERNION"; co.rotation_quaternion = d.to_track_quat("-Z", "Y"); return co
def make_cams():
    f = bpy.data.objects["Cam_far110_v07"]; m = f.matrix_world; fwd = m.to_3x3() @ Vector((0, 0, -1)); loc = m.translation
    e = newcam("Cam_far110_east_tr01", (-loc.y, loc.x, loc.z), lens=f.data.lens, direction=(-fwd.y, fwd.x, fwd.z))   # the south 110 m camera turned 90 deg to the east
    e.data.sensor_width = f.data.sensor_width; e.data.sensor_fit = f.data.sensor_fit
    return {"east110": e, "far": f,
            "ground": newcam("Cam_tr_ground", (-40.0, 26.0, 1.7), (-13.0, 12.0, 9.5), 22),
            "close": newcam("Cam_tr_close", (-31.0, 12.6, 1.75), (-23.2, 17.9, 1.9), 26),
            "strip": newcam("Cam_tr_heatstrip", (-27.6, 17.5, 1.05), (-23.4, 17.5, 1.05), 30),
            "scale": newcam("Cam_tr_scalefoot", (-31.5, 16.8, 1.1), (-12.0, 20.6, 8.2), 20)}
def set_res(w, h):
    s = 0.5 if TESTDIR else 1.0
    sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = int(w * s), int(h * s), 100
    sc.render.image_settings.file_format = "PNG"; sc.render.use_freestyle = False
def render(cam, name, w=1536, h=1024):
    if not want(name): return
    set_res(w, h); sc.camera = cam; sc.render.filepath = outp(name); bpy.ops.render.render(write_still=True); print("RENDERED", name, flush=True)
LOOKM = {}
def apply_look(M, before=False):
    LOOKM.update({"bronze": stone_mat("TR_bronze", (0.20, 0.16, 0.12), var=0.15, rough=0.6),
                  "ground": stone_mat("TR_ground", (0.25, 0.23, 0.20), var=0.18, frost=(0.88, 0.90, 0.94), noise_scale=0.2),
                  "people": principled("TR_people", (0.95, 0.75, 0.10)), "draft": principled("TR_draft", (0.22, 0.18, 0.15), 0.7),
                  "steel": principled("TR_oldsteel", (0.50, 0.52, 0.55), 0.6, 0.3)})
    for o in bpy.data.objects:
        if o.type != "MESH": continue
        n = o.name
        if n.startswith(("Terr", "StairRep")): continue
        if n.startswith("StairA_"):
            k = n[7:]
            if k == "stone":
                o.data.materials.clear(); o.data.materials.append(M["stairstone"])
            continue
        if n.startswith("Ground"): m = LOOKM["ground"]
        elif is_people(n): m = LOOKM["people"]
        elif before and n.startswith(OLD): m = LOOKM["steel"]
        elif n.startswith("Exhaust"): m = LOOKM["draft"]
        elif n.startswith(FREE): m = M["stone"]
        else: m = LOOKM["bronze"]
        if o.data.users > 1: o.data = o.data.copy()
        o.data.materials.clear(); o.data.materials.append(m)
        for sl in o.material_slots: sl.link = "DATA"
def set_frost(v):
    for m in bpy.data.materials:
        if m.use_nodes and m.node_tree and "FROST" in m.node_tree.nodes: m.node_tree.nodes["FROST"].outputs[0].default_value = v
BLACK_SAVE = {}
def black_on():
    blk = bpy.data.materials.get("TR_black") or bpy.data.materials.new("TR_black"); blk.use_nodes = True
    nt = blk.node_tree; nt.nodes.clear(); em = nt.nodes.new("ShaderNodeEmission"); em.inputs[0].default_value = (0, 0, 0, 1)
    out = nt.nodes.new("ShaderNodeOutputMaterial"); nt.links.new(em.outputs[0], out.inputs[0])
    BLACK_SAVE.clear(); BLACK_SAVE["world"] = sc.world; BLACK_SAVE["vt"] = sc.view_settings.view_transform
    for o in bpy.data.objects:
        BLACK_SAVE[o.name] = (o.hide_render, [s.material for s in o.material_slots] if o.type == "MESH" else None)
        if o.name.startswith("Ground") or is_people(o.name) or o.type == "LIGHT" or o.name.startswith(("Terr_steam", "Terr_shim")): o.hide_render = True
        elif o.type == "MESH":
            for s in o.material_slots: s.material = blk
    w = bpy.data.worlds.new("TR_white"); w.use_nodes = True; bg = w.node_tree.nodes.get("Background")
    bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = 1.0; sc.world = w; sc.view_settings.view_transform = "Standard"
def black_off():
    for o in bpy.data.objects:
        if o.name in BLACK_SAVE:
            hr, mats = BLACK_SAVE[o.name]; o.hide_render = hr
            if mats is not None:
                for s, m in zip(o.material_slots, mats): s.material = m
    sc.world = BLACK_SAVE["world"]; sc.view_settings.view_transform = BLACK_SAVE["vt"]

# ======================= 1. BEFORE: the milestone as it is, same cameras =======================
open_ms()
M0 = build_mats(); apply_look(M0, before=True); set_frost(0.0); C0 = make_cams()
render(C0["east110"], "before_east110"); render(C0["ground"], "before_ground"); render(C0["far"], "before_far"); render(C0["close"], "before_close")
black_on(); render(C0["east110"], "beforeblack_east110"); render(C0["far"], "beforeblack_far"); black_off()

# ======================= 2. BUILD on a fresh open of the milestone =======================
open_ms()
STONEFREE = [o for o in bpy.data.objects if o.type == "MESH" and o.visible_get() and o.name.startswith(FREE)]
def bvh_of(objs):
    vs, fs = [], []
    for o in objs:
        dg = bpy.context.evaluated_depsgraph_get(); oe = o.evaluated_get(dg); me = oe.to_mesh()
        off = len(vs); mw = o.matrix_world
        vs += [mw @ v.co for v in me.vertices]; fs += [tuple(off + i for i in p.vertices) for p in me.polygons]
        oe.to_mesh_clear()
    return BVHTree.FromPolygons(vs, fs) if fs else None
def box_bvh(mn, mx, pad):
    a = [mn[i] - pad for i in range(3)]; b = [mx[i] + pad for i in range(3)]
    vs = [Vector((x, y, z)) for x in (a[0], b[0]) for y in (a[1], b[1]) for z in (a[2], b[2])]
    fs = [(0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)]
    return BVHTree.FromPolygons(vs, fs)
def seat_and_contact(parts, stone_bvh):
    """per locked part: bottom points with stone within 0.25 m below; and whether its box (+3 cm) touches stone"""
    seat, contact = {}, {}
    for n, mn, mx in parts:
        pts = []
        for a in (0.2, 0.5, 0.8):
            for c in (0.2, 0.5, 0.8):
                x = mn[0] + a * (mx[0] - mn[0]); y = mn[1] + c * (mx[1] - mn[1])
                hit = stone_bvh.ray_cast(Vector((x, y, mn[2] + 0.01)), Vector((0, 0, -1)), 0.26)
                if hit[0] is not None: pts.append((round(x, 2), round(y, 2)))
        seat[n] = pts
        contact[n] = bool(stone_bvh.overlap(box_bvh(mn, mx, 0.03)))
    return seat, contact
_meshes0 = [o for o in bpy.data.objects if o.type == "MESH" and o.visible_get()]
LOCK0 = [(o.name,) + tuple(bounds(o)) for o in _meshes0
         if not o.name.startswith(OLD + FREE) and not is_people(o.name) and not o.name.startswith("Ground")]
BVH0 = bvh_of(STONEFREE)
SEAT0, CONT0 = seat_and_contact(LOCK0, BVH0)
print("BASE locked", len(LOCK0), "seated", sum(1 for v in SEAT0.values() if v), "touching", sum(CONT0.values()), flush=True)

# ---- 2a. stone stairs A: the approved option-A code, run unchanged on the milestone ----
OPT = "A"; rnd = random.Random(7)
_src = open(STAIRS_PY, encoding="utf-8").read()
_a = _src.index("\nOLD = ("); _b = _src.index("\nvl.update()", _src.index("\nmade = []")) + len("\nvl.update()")
exec(compile(_src[_a:_b], STAIRS_PY + " [option A build, lines 41-238]", "exec"), globals())
STAIR_OBJS = list(made); STAIR_SHAPES = list(SHAPES)
print("STAIRS A built:", [o.name for o in STAIR_OBJS], "repairs", REPAIRS, flush=True)

# ---- 2b. terraces ----
M = build_mats(bands=True)
for o in STAIR_OBJS:
    if o.name == "StairA_stone": o.data.materials.clear(); o.data.materials.append(M["stairstone"])   # the stairs are cut from the same stone
rnd2 = random.Random(41)
LOCKALL = [(n, mn, mx) for n, mn, mx in LOCKED]   # every locked part, Intake and LowBay included
CELL = 4.0; LGRID = {}
for i, (n, mn, mx) in enumerate(LOCKALL):
    for gx in range(int(math.floor(mn[0] / CELL)), int(math.floor(mx[0] / CELL)) + 1):
        for gy in range(int(math.floor(mn[1] / CELL)), int(math.floor(mx[1] / CELL)) + 1): LGRID.setdefault((gx, gy), []).append(i)
BLOCKERS = {}
def clash_all(mn, mx, pad, why=None):
    cand = set()
    for gx in range(int(math.floor((mn[0] - pad) / CELL)), int(math.floor((mx[0] + pad) / CELL)) + 1):
        for gy in range(int(math.floor((mn[1] - pad) / CELL)), int(math.floor((mx[1] + pad) / CELL)) + 1): cand.update(LGRID.get((gx, gy), ()))
    hit = False
    for i in cand:
        n, a, b = LOCKALL[i]
        if all(mn[j] < b[j] + pad and mx[j] > a[j] - pad for j in range(3)):
            hit = True
            if why is None: return True
            BLOCKERS.setdefault(why, set()).add(n.split(".")[0])
    return hit
STAIRZ = [(mn[0] - 0.45, mn[1] - 0.45, mx[0] + 0.45, mx[1] + 0.45) for mn, mx in TREADS + DECKS + POSTS + PRAILS]
def in_stairz(mn, mx): return any(mn[0] < z[2] and mx[0] > z[0] and mn[1] < z[3] and mx[1] > z[1] for z in STAIRZ)

TB = {}       # name -> [bmesh, material key, collection]
REG = []      # new solids outside the old stone, for the exact inside test
def tb(name, mat, coll):
    if name not in TB: TB[name] = [bmesh.new(), mat, coll]
    return TB[name][0]
def tbox(name, mat, mn, mx, coll="Terr_build", reg=False, pad=None):
    if pad is not None and (clash_all(mn, mx, pad) or in_stairz(mn, mx)): return False
    if reg: REG.append(("box", list(mn), list(mx)))
    bm = tb(name, mat, coll); vs = [bm.verts.new((x, y, z)) for x in (mn[0], mx[0]) for y in (mn[1], mx[1]) for z in (mn[2], mx[2])]
    for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in f])
    return True
def tcone(name, mat, top, length, r, coll, reg=True):
    top = Vector(top); bot = top - Vector((0, 0, length))
    if reg: REG.append(("cyl", bot, top, r))
    bmesh.ops.create_cone(tb(name, mat, coll), cap_ends=True, segments=7, radius1=0.004, radius2=r, depth=length,
                          matrix=Matrix.Translation((top + bot) / 2))
def tball(name, mat, c, r, coll):
    bmesh.ops.create_icosphere(tb(name, mat, coll), subdivisions=3, radius=r, matrix=Matrix.Translation(Vector(c)))
def tcyl_x(name, mat, x0, x1, y, z, r, coll, reg=True):   # a disc / rod along x
    p0, p1 = Vector((x0, y, z)), Vector((x1, y, z))
    if reg: REG.append(("cyl", p0, p1, r))
    M4 = Matrix.Translation((p0 + p1) / 2) @ (p1 - p0).to_track_quat("Z", "Y").to_matrix().to_4x4()
    bmesh.ops.create_cone(tb(name, mat, coll), cap_ends=True, segments=16, radius1=r, radius2=r, depth=(p1 - p0).length, matrix=M4)

SIDES = [(0, -1, "E"), (0, 1, "W"), (1, -1, "N"), (1, 1, "S")]   # -x east, +x west, -y north, +y south
def fbox(half, a, sg, d0, d1, w0, w1, z0, z1):
    """box measured from a face: d inward from the face plane (d0 < d1), w along the face"""
    c0 = sg * (half - d0); c1 = sg * (half - d1); w = 1 - a
    mn = [0.0, 0.0, z0]; mx = [0.0, 0.0, z1]
    mn[a], mx[a] = min(c0, c1), max(c0, c1); mn[w], mx[w] = min(w0, w1), max(w0, w1)
    return mn, mx
BANDS = [("Intake", "Step0_v03", 23.5, [0.0, 0.4, 1.3, 2.2], 0.35),
         ("Compression", "Step1", 18.5, [2.2, 2.9333, 3.6667, 4.4], 0.29),
         ("Power", "Step2", 13.5, [4.4, 4.95, 5.5, 6.05, 6.6], 0.21),
         ("Exhaust", "Step3", 8.5, [6.6, 7.04, 7.48, 7.92, 8.36, 8.8], 0.17)]
TOPS = [("PyramidTop", 2.9, [8.8, 9.24, 9.68, 10.12, 10.56, 11.0]), ("PyramidTop.001", 1.9, [11.0, 11.44, 11.88, 12.32, 12.76, 13.2])]
BUT, SEG, RECESS = 2.0, 0.5, 0.07
# the cooling falls on the east face: one channel per band per flank, stepping out toward the corners going down
FALLS = {"Intake": 17.5, "Compression": 13.4, "Power": 9.6, "Exhaust": 4.3}
FW = 0.62                     # channel width
DOTC = ("Power", 3)           # the dot row's own course: the top Power course, under the landing edge, kept plain
TRIMC = ("Compression", 2)    # B's stroke bands as carved trim
VENTC = {("Exhaust", 1), ("Exhaust", 3)}
def is_fall(band, sname, w0, w1):
    if sname != "E": return None
    yc = FALLS[band]
    for fy in (-yc, yc):
        if w0 < fy + FW / 2 + 0.06 and w1 > fy - FW / 2 - 0.06: return fy
    return None

CUTTERS = {}; STATS = {}; LANDING_LOSS = {}; PIERS = {}
def cbox(tier, mn, mx):
    bm = CUTTERS.setdefault(tier, bmesh.new()); vs = [bm.verts.new((x, y, z)) for x in (mn[0], mx[0]) for y in (mn[1], mx[1]) for z in (mn[2], mx[2])]
    for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in f])
FACE_RUNS = []   # (band, k, side, half, a, sg, depth, w0, w1, z0, z1, kind) for the detail pass
for band, tier, half, zs, sb in BANDS:
    n = len(zs) - 1; ztop = zs[-1]; ncut = 0; nskip = 0
    for a, sg, sname in SIDES:
        segs = []; w = -(half - BUT)
        while w < (half - BUT) - 1e-6: segs.append((w, min(w + SEG, half - BUT))); w += SEG
        eff = [0.0] * len(segs)                 # current face depth of each segment, course by course
        blk = [False] * len(segs)
        for i, (w0, w1) in enumerate(segs):
            for k in range(1, n):
                mn, mx = fbox(half, a, sg, -0.6, k * sb, w0, w1, zs[k], ztop + 0.03)
                if clash_all(mn, mx, 0.06, why="%s riser" % band) or in_stairz(mn, mx): blk[i] = True
        pier = [blk[i] or (i > 0 and blk[i - 1]) or (i + 1 < len(segs) and blk[i + 1]) for i in range(len(segs))]
        for i, (w0, w1) in enumerate(segs):
            if pier[i] and not in_stairz(*fbox(half, a, sg, -0.6, 0.6, w0, w1, zs[0], ztop)): PIERS.setdefault(band, set()).add(sname)
        for k in range(n):
            z0, z1 = zs[k], zs[k + 1]
            for i, (w0, w1) in enumerate(segs):
                if k > 0:
                    s = k * sb
                    if not pier[i]:
                        mn, mx = fbox(half, a, sg, -0.6, s, w0, w1, z0, ztop + 0.03)
                        cbox(tier, mn, mx); eff[i] = s; ncut += 1
                    else: nskip += 1
                d = eff[i]
                if pier[i]:
                    FACE_RUNS.append((band, k, sname, half, a, sg, d, w0, w1, z0, z1, "pier", None)); continue
                fy = is_fall(band, sname, w0, w1)
                if fy is not None:
                    FACE_RUNS.append((band, k, sname, half, a, sg, d, w0, w1, z0, z1, "fall", fy)); continue
                if (band, k) == DOTC and sname == "E": kind = "dot"
                elif (band, k) == TRIMC: kind = "trim"
                elif (band, k) in VENTC: kind = "vent"
                else: kind = "fin"
                FACE_RUNS.append((band, k, sname, half, a, sg, d, w0, w1, z0, z1, kind, None))
        # the fall channels: cut 0.1 deep into every course face of the band, full course height
        if sname == "E":
            for fy in (-FALLS[band], FALLS[band]):
                for k in range(n):
                    z0, z1 = zs[k], zs[k + 1]
                    i_s = [i for i, (w0, w1) in enumerate(segs) if w0 < fy + FW / 2 and w1 > fy - FW / 2]
                    d = max(eff[i] for i in i_s) if i_s else k * sb
                    mn, mx = fbox(half, a, sg, d - 0.02, d + 0.10, fy - FW / 2, fy + FW / 2, z0 + 0.02, z1 if k < n - 1 else z1 - 0.06)
                    if not clash_all(mn, mx, 0.04) and not in_stairz(mn, mx): cbox(tier, mn, mx)
                # the spout: a dark mouth at the head of the channel, under the landing lip
                mn, mx = fbox(half, a, sg, (n - 1) * sb - 0.02, (n - 1) * sb + 0.32, fy - 0.22, fy + 0.22, ztop - 0.2, ztop - 0.07)
                if not clash_all(mn, mx, 0.04): cbox(tier, mn, mx)
    LANDING_LOSS[band] = round((n - 1) * sb, 2)
    STATS[band] = {"tier": tier, "courses": n, "course_heights_m": [round(zs[i + 1] - zs[i], 3) for i in range(n)],
                   "setback_per_course_m": sb, "band_setback_m": round((n - 1) * sb, 2),
                   "batter_deg": round(math.degrees(math.atan2((n - 1) * sb, ztop - zs[1] if n > 1 else 1)), 1),
                   "riser_stretches_cut": ncut, "riser_stretches_kept_as_full_height_piers": nskip}

# fin recesses (cut) and the fin / glow / joint / tick parts
FINN = 0; JN = 0; VN = 0; GROOVES = 0
FIN_START = {(r[0], r[1], r[2], round(r[7], 3)) for r in FACE_RUNS if r[11] == "fin"}
FIN_END = {(r[0], r[1], r[2], round(r[8], 3)) for r in FACE_RUNS if r[11] == "fin"}
for (band, k, sname, half, a, sg, d, w0, w1, z0, z1, kind, fy) in FACE_RUNS:
    h = z1 - z0; m_ = 0.10 if h < 0.5 else 0.14
    tier = [b for b in BANDS if b[0] == band][0][1]
    if kind == "fin":
        hs = min(0.34, 0.42 * h); zc = (z0 + z1) / 2; zl, zh = zc - hs / 2, zc + hs / 2      # the slot: centred, plain stone above and below
        ml = 0.0 if (band, k, sname, round(w0, 3)) in FIN_END else 0.12                      # open to a fin neighbour: no post between
        mr = 0.0 if (band, k, sname, round(w1, 3)) in FIN_START else 0.12
        mn, mx = fbox(half, a, sg, d - 0.01, d + RECESS, w0 + ml, w1 - mr, zl, zh)
        if not (clash_all(mn, mx, 0.05) or in_stairz(mn, mx)):
            cbox(tier, mn, mx)
            mn, mx = fbox(half, a, sg, d + RECESS - 0.012, d + RECESS, w0 + ml, w1 - mr, zl, zh)
            tbox("Terr_finroot", "root", mn, mx)
            lo = w0 + (ml + 0.035 if ml else 0.0); hi = w1 - (mr + 0.035 if mr else 0.0); t = math.ceil(lo / 0.16 - 1e-9) * 0.16
            while t < hi - 1e-6:
                mn, mx = fbox(half, a, sg, d, d + RECESS - 0.012, t - 0.035, t + 0.035, zl, zh); tbox("Terr_fins", "fin", mn, mx); FINN += 1; t += 0.16
    elif kind == "vent":   # vent course: a dark slot every ~1.5 m with two stone bars
        c = (w0 + w1) / 2
        if int(round(c / SEG)) % 3 == 0 and w1 - w0 > 0.45:
            mn, mx = fbox(half, a, sg, d - 0.01, d + 0.22, c - 0.22, c + 0.22, z0 + 0.1, z1 - 0.1)
            if not clash_all(mn, mx, 0.05) and not in_stairz(mn, mx):
                cbox(tier, mn, mx); VN += 1
                mn, mx = fbox(half, a, sg, d + 0.2, d + 0.22, c - 0.22, c + 0.22, z0 + 0.1, z1 - 0.1); tbox("Terr_ventback", "soot", mn, mx)
                for bw in (c - 0.08, c + 0.08):
                    mn, mx = fbox(half, a, sg, d + 0.01, d + 0.2, bw - 0.025, bw + 0.025, z0 + 0.1, z1 - 0.1); tbox("Terr_fins", "fin", mn, mx)
    elif kind == "trim":   # B's stroke bands: carved grooves, long-short, as trim
        for zz, ln in ((z0 + 0.22, 0.42), (z0 + 0.36, 0.2), (z0 + 0.50, 0.42)):
            mn, mx = fbox(half, a, sg, d - 0.004, d + 0.004, w0 + 0.04, w0 + 0.04 + ln, zz - 0.012, zz + 0.012)
            tbox("Terr_joints", "cut", mn, mx, pad=0.03)
    # block joints, staggered 2-4 m (a dark line 4 mm proud), and the course joint under every course
    gmn, gmx = fbox(half, a, sg, d - 0.01, d + 0.045, w0, w1, z0, z0 + 0.065)
    if kind != "fall" and not clash_all(gmn, gmx, 0.05) and not in_stairz(gmn, gmx):
        cbox(tier, gmn, gmx); GROOVES += 1
        mn, mx = fbox(half, a, sg, d + 0.04, d + 0.045, w0, w1, z0, z0 + 0.065); tbox("Terr_joints", "cut", mn, mx)
    else:
        mn, mx = fbox(half, a, sg, d - 0.004, d + 0.002, w0, w1, z0, z0 + 0.06)
        tbox("Terr_joints", "cut", mn, mx, pad=0.02)
    key = (band, k, sname)
    rr = random.Random("%s-%d-%s" % key)
    step = rr.uniform(2.0, 4.0); jw = -(half - BUT) + rr.uniform(0.3, step)
    while jw < half - BUT:
        if w0 <= jw < w1 and kind != "fall":
            mn, mx = fbox(half, a, sg, d - 0.004, d + 0.002, jw - 0.015, jw + 0.015, z0, z1)
            if tbox("Terr_joints", "cut", mn, mx, pad=0.02): JN += 1
            # chisel ticks by some joints: k+1 small ticks = the course mark
            if rr.random() < 0.35:
                for q in range(k + 1):
                    mn, mx = fbox(half, a, sg, d - 0.005, d + 0.002, jw + 0.06 + q * 0.05, jw + 0.08 + q * 0.05, z1 - 0.16, z1 - 0.06)
                    tbox("Terr_ticks", "cut", mn, mx, pad=0.02)
        jw += rr.uniform(2.0, 4.0)
# buttress faces: course joints and course marks only (they stay plain, so the corner ridges read)
for band, tier, half, zs, sb in BANDS:
    for a, sg, sname in SIDES:
        for k in range(len(zs) - 1):
            for w0, w1 in ((-half, -(half - BUT)), (half - BUT, half)):
                mn, mx = fbox(half, a, sg, -0.004, 0.002, w0, w1, zs[k], zs[k] + 0.065); tbox("Terr_joints", "cut", mn, mx, pad=0.02)
# the two top tiers: course lines only, no setback, so the crown seat shoulder and the Turn stay as they are
for tier, half, zs in TOPS:
    for a, sg, sname in SIDES:
        for z in zs[1:-1]:
            mn, mx = fbox(half, a, sg, -0.004, 0.002, -half, half, z - 0.025, z + 0.025); tbox("Terr_joints", "cut", mn, mx, pad=0.02)
# the 1-3-4-2 dot row on its own Power course, east face (plain course, landing edge kept clear)
DOTS = 0
band, tier, half, zs, sb = BANDS[2]; kd = DOTC[1]; zc = (zs[kd] + zs[kd + 1]) / 2; dd = kd * sb
for i, (yy, ticks) in enumerate(((-7.6, 1), (-4.4, 3), (3.6, 4), (6.8, 2))):
    x0 = -(half - dd)
    mn, mx = (x0 - 0.01, yy - 0.2, zc - 0.2), (x0 + 0.05, yy + 0.2, zc + 0.2)
    if clash_all(mn, mx, 0.03): continue
    tcyl_x("Terr_dots", "dot", x0 - 0.008, x0 + 0.05, yy, zc, 0.17, "Terr_build"); DOTS += 1
    for q in range(ticks):   # its number in the firing order, as cut ticks beside it
        tbox("Terr_ticks", "cut", (x0 - 0.006, yy + 0.3 + q * 0.07, zc - 0.08), (x0 + 0.002, yy + 0.33 + q * 0.07, zc + 0.08))

# apply the cuts: one exact boolean per tier, the result baked into the tier's mesh (the original file is never saved)
CUTV = {}
for band, tier, half, zs, sb in BANDS:
    if tier not in CUTTERS: continue
    o = bpy.data.objects[tier]; bm = CUTTERS[tier]; me = bpy.data.meshes.new(tier + "_tr01_cutter"); bm.to_mesh(me); bm.free()
    co = bpy.data.objects.new(tier + "_tr01_cutter", me); sc.collection.objects.link(co); co.hide_render = True
    v0 = len(o.data.vertices)
    md = o.modifiers.new("TR_courses", "BOOLEAN"); md.operation = "DIFFERENCE"; md.solver = "EXACT"; md.object = co
    md.use_self = True; md.use_hole_tolerant = True
    vl.update(); dg = bpy.context.evaluated_depsgraph_get()
    nm = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); old = o.data; o.data = nm; nm.name = old.name + "_tr01"
    bpy.data.objects.remove(co, do_unlink=True)
    CUTV[tier] = (v0, len(nm.vertices)); print("CUT", tier, CUTV[tier], flush=True)
vl.update()

# ---- 2c. the east-face cooling: basins, drains, and the three states ----
def coll(name):
    c = bpy.data.collections.get(name)
    if not c: c = bpy.data.collections.new(name); sc.collection.children.link(c)
    return c
CH = []   # every channel course on the east face: (band, k, fy, x_face, z0, z1, x_ledge_out)
for (band, k, sname, half, a, sg, d, w0, w1, z0, z1, kind, fy) in FACE_RUNS:
    if kind == "fall" and (band, k, fy) not in [(c[0], c[1], c[2]) for c in CH]:
        sb = [b for b in BANDS if b[0] == band][0][4]
        CH.append((band, k, fy, -(half - d), z0, z1, -(half - (k - 1) * sb) if k > 0 else None))
BAS = []
for fy in (-FALLS["Intake"], FALLS["Intake"]):
    x0, x1 = -26.1, -23.55; y0, y1 = fy - 1.15, fy + 1.15
    if clash_all((x0, y0, 0.0), (x1, y1, 0.4), 0.05): print("BASIN CLASH at", fy); continue
    BAS.append((fy, x0, x1, y0, y1))
    for mn, mx in (((x0, y0, 0.0), (x0 + 0.18, y1, 0.38)), ((x0, y0, 0.0), (x1, y0 + 0.18, 0.38)), ((x0, y1 - 0.18, 0.0), (x1, y1, 0.38)), ((x0, y0, 0.0), (x1, y1, 0.06))):
        tbox("Terr_basin", "stone", mn, mx, reg=True)
    # the drain: a cut mouth in the basin's outer wall, and a covered drain slot running out into the ground
    tbox("Terr_drain", "soot", (x0 - 0.01, fy - 0.2, 0.07), (x0 + 0.19, fy + 0.2, 0.2))
    tbox("Terr_drain", "soot", (x0 - 1.6, fy - 0.2, -0.004), (x0, fy + 0.2, 0.004))
    for q in range(6): tbox("Terr_drain", "stone", (x0 - 1.55 + q * 0.27, fy - 0.22, 0.0), (x0 - 1.47 + q * 0.27, fy + 0.22, 0.012))
# the landing drains: a flush grate at the foot of each upper band's channel (the water runs on under the landing)
for band, tier, half, zs, sb in BANDS[1:]:
    for fy in (-FALLS[band], FALLS[band]):
        x = -half
        tbox("Terr_drain", "soot", (x - 0.34, fy - FW / 2, zs[0] - 0.004), (x - 0.02, fy + FW / 2, zs[0] + 0.003))
        for q in range(4): tbox("Terr_drain", "stone", (x - 0.32 + q * 0.08, fy - FW / 2, zs[0]), (x - 0.29 + q * 0.08, fy + FW / 2, zs[0] + 0.006))

S0c, S1c, S2c = "Terr_S0", "Terr_S1", "Terr_S2"
north = lambda fy: fy < 0
for (band, k, fy, xf, z0, z1, xl) in CH:
    h = z1 - z0; xb = xf + 0.10   # channel back plane (fins stand in the channel, 3 cm back from the face)
    # fins inside the channel: the water runs over them
    t = fy - FW / 2 + 0.07
    while t < fy + FW / 2 - 0.04:
        tbox("Terr_fins", "fin", (xf + 0.03, t - 0.03, z0 + 0.04), (xb, t + 0.03, z1 - 0.04)); t += 0.15
    tbox("Terr_finroot", "root", (xb - 0.012, fy - FW / 2, z0 + 0.04), (xb, fy + FW / 2, z1 - 0.04))
    # S0: the channel ice-choked, an ice curtain hanging from the course above, the north worst
    nb = 1.35 if north(fy) else 1.0
    tbox("Terr_ice_S0", "ice", (xf - 0.03 * nb, fy - FW / 2 + 0.02, z0 + 0.01), (xb, fy + FW / 2 - 0.02, z1 - 0.01), S0c, reg=True)
    rr = random.Random(int(abs(fy) * 100 + k * 7 + (5 if north(fy) else 0)))
    for q in range(int(7 * nb)):
        yy = fy + rr.uniform(-FW / 2 - 0.08, FW / 2 + 0.08); ln = min(h * rr.uniform(0.35, 0.9) * nb, h - 0.04)
        tcone("Terr_ice_S0", "ice", (xf - 0.06 - rr.uniform(0, 0.05), yy, z1 - 0.01), ln, rr.uniform(0.03, 0.07) * nb, S0c)
    if xl is not None: tbox("Terr_ice_S0", "ice", (xl, fy - FW / 2 - 0.05, z0), (xf, fy + FW / 2 + 0.05, z0 + 0.05 * nb), S0c, reg=True)
    # S1: dry; salt lines where the water stood, green stains down from the spout
    for zz in (z0 + 0.12, z0 + h * 0.5, z1 - 0.12):
        tbox("Terr_salt_S1", "salt", (xf + 0.022, fy - FW / 2, zz - 0.008), (xf + 0.03, fy + FW / 2, zz + 0.008), S1c)
    for yy in (fy - 0.17, fy + 0.04, fy + 0.2):
        tbox("Terr_stain_S1", "stain", (xf + 0.022, yy - 0.035, z0 + 0.02), (xf + 0.03, yy + 0.035, z1 - rr.uniform(0.0, h * 0.4)), S1c)
    if xl is not None: tbox("Terr_salt_S1", "salt", (xl + 0.02, fy - FW / 2, z0), (xf, fy + FW / 2, z0 + 0.006), S1c)
    # S2: the coolant runs, a thin pale-green sheet over the fins, a lip of water on the ledge below
    tbox("Terr_water_S2", "water", (xf - 0.03, fy - FW / 2 + 0.03, z0), (xf + 0.0, fy + FW / 2 - 0.03, z1 - 0.005), S2c, reg=True)
    tbox("Terr_water_S2", "water", (xf - 0.07, fy - FW / 2 + 0.03, z1 - 0.06), (xf + 0.0, fy + FW / 2 - 0.03, z1 - 0.005), S2c)
    if xl is not None: tbox("Terr_water_S2", "water", (xl + 0.01, fy - FW / 2 + 0.02, z0), (xf, fy + FW / 2 - 0.02, z0 + 0.012), S2c, reg=True)
    # S2 steam where the water meets hot fins: more on the hot bands up top
    hot = {"Intake": 1, "Compression": 1, "Power": 2, "Exhaust": 2}[band]
    for q in range(hot):   # a wisp off each side of the sheet, where the water meets the hot fins beside it
        side = 1 if q % 2 else -1
        c = (xf - 0.12 - rr.uniform(0, 0.15), fy + side * rr.uniform(0.35, 0.55), z0 + h * rr.uniform(0.5, 1.0))
        tball("Terr_steam_S2", "steam", c, rr.uniform(0.12, 0.2) * (1 + 0.2 * hot), S2c)
for fy, x0, x1, y0, y1 in BAS:
    tbox("Terr_ice_S0", "ice", (x0 + 0.18, y0 + 0.18, 0.06), (x1, y1 - 0.18, 0.32), S0c, reg=True)                 # ice in the basin
    tbox("Terr_ice_S0", "ice", (x0 - 1.6, fy - 0.24, 0.0), (x0 + 0.02, fy + 0.24, 0.05), S0c)                       # ice over the drain
    tbox("Terr_water_S2", "water", (x0 + 0.18, y0 + 0.18, 0.06), (x1, y1 - 0.18, 0.28), S2c, reg=True)
    tbox("Terr_salt_S1", "salt", (x0 + 0.18, y0 + 0.18, 0.06), (x1, y1 - 0.18, 0.075), S1c)
    # pale-green stains below the drains (S0 and S1: the old coolant's mark on the ground), longer to the north
    for st, cn in (("S0", S0c), ("S1", S1c)):
        ln = 3.6 if north(fy) else 2.4
        tbox("Terr_stain_%s" % st, "stain", (x0 - 1.6 - ln, fy - 0.5, 0.0), (x0 - 1.6, fy + 0.5, 0.006), cn)
        tbox("Terr_stain_%s" % st, "stain", (x0 - 1.6 - ln * 0.6, fy - 0.85, 0.0), (x0 - 1.6, fy + 0.85, 0.004), cn)
# S1 heat shimmer as faint bands above the hot bands (a screen effect in the game; drawn here so it can be read)
for band, tier, half, zs, sb in BANDS[2:]:
    for yy in (-half * 0.55, -half * 0.15, half * 0.3, half * 0.7):
        bm = tb("Terr_shim_S1", "shimmer", S1c); ring = []
        x = -(half - (len(zs) - 2) * sb) - 0.6
        for j in range(9):
            z = zs[-1] + 0.2 + j * 0.45; dy = 0.18 * math.sin(j * 1.3 + yy)
            ring.append((bm.verts.new((x, yy - 0.6 + dy, z)), bm.verts.new((x, yy + 0.6 + dy, z))))
        for j in range(8): bm.faces.new((ring[j][0], ring[j][1], ring[j + 1][1], ring[j + 1][0]))
NOSN = 0
for key_, fl in flights.items():
    a, fs, s_ = key_; w = 1 - a; wmin, wmax = fl[0][0][w], fl[0][1][w]
    for i, (mn_, mx_) in enumerate(fl):
        if key_ == NEAR and i in (0, 1): continue          # the two broken foot treads keep the Master's steel
        z1 = mx_[2]; Fz = mx_[a] if s_ > 0 else mn_[a]
        def tb_ax(k_, mat, ca0, ca1, zz0, zz1):
            mn2, mx2 = [0, 0, zz0], [0, 0, zz1]; mn2[a], mx2[a] = min(ca0, ca1), max(ca0, ca1); mn2[w], mx2[w] = wmin + 0.15, wmax - 0.15
            tbox(k_, mat, mn2, mx2, coll="Terr_build")
        tb_ax("Terr_nosing", "nosing", Fz + s_ * 0.003, Fz - s_ * 0.075, z1 - 0.05, z1 + 0.003); NOSN += 1   # lit edge: top and front of the nosing
        tb_ax("Terr_joints", "cut", Fz + s_ * 0.002, Fz - s_ * 0.01, z1 - 0.12, z1 - 0.05)                   # the shadow line under it
# heat strip extras on the strip riser (Intake, south flank): steam levels and a shimmer pair, shown only in the strip
SF = FALLS["Intake"]; STEAM_LV = {}
for lv, (cnt, rmin, rmax) in enumerate(((3, 0.12, 0.2), (6, 0.2, 0.35), (10, 0.3, 0.55), (14, 0.45, 0.8)), start=1):
    rr = random.Random(900 + lv); nm = "Terr_steamstrip_L%d" % lv; STEAM_LV[lv] = nm
    for q in range(cnt):
        tball(nm, "steam", (-23.65 - rr.uniform(0.0, 0.5 + 0.25 * lv), SF + rr.uniform(-0.6, 0.6), rr.uniform(0.25, 2.1 + 0.15 * lv)), rr.uniform(rmin, rmax), "Terr_heatstrip")
for side in (-0.7, 0.75):
    bm = tb("Terr_shimstrip", "shimmer", "Terr_heatstrip"); ring = []
    for j in range(9):
        z = 0.3 + j * 0.3; dx = 0.05 * math.sin(j * 1.7 + side)
        ring.append((bm.verts.new((-23.75 + dx, SF + side - 0.25, z)), bm.verts.new((-23.75 + dx, SF + side + 0.25, z))))
    for j in range(8): bm.faces.new((ring[j][0], ring[j][1], ring[j + 1][1], ring[j + 1][0]))

TOBJ = []
for name, (bm, mk, cn) in TB.items():
    me = bpy.data.meshes.new(name); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0001); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    if "steam" in name or "shim" in name:
        for pg in me.polygons: pg.use_smooth = True
    ob = bpy.data.objects.new(name, me); coll(cn).objects.link(ob); ob.data.materials.append(M[mk]); TOBJ.append(ob)
vl.update()
print("TERRACE parts", {o.name: len(o.data.vertices) for o in TOBJ}, flush=True)

# ======================= 3. FUNCTION CHECK =======================
SH = STAIR_SHAPES + REG
def sh_box(sh):
    if sh[0] == "box": return sh[1], sh[2]
    if sh[0] == "prism":
        a = sh[1]; w = 1 - a; ca = [p[0] for p in sh[4]]; zz = [p[1] for p in sh[4]]
        mn = [0, 0, min(zz)]; mx = [0, 0, max(zz)]; mn[a], mx[a] = min(ca), max(ca); mn[w], mx[w] = sh[2], sh[3]; return mn, mx
    p0, p1, r = sh[1], sh[2], sh[3]
    return [min(p0[i], p1[i]) - r for i in range(3)], [max(p0[i], p1[i]) + r for i in range(3)]
SGRID = {}
for i, sh in enumerate(SH):
    mn, mx = sh_box(sh)
    for gx in range(int(math.floor(mn[0] / 2)), int(math.floor(mx[0] / 2)) + 1):
        for gy in range(int(math.floor(mn[1] / 2)), int(math.floor(mx[1] / 2)) + 1): SGRID.setdefault((gx, gy), []).append(i)
def in_poly(x, y, poly):
    c = False; n = len(poly)
    for i in range(n):
        (x1, y1), (x2, y2) = poly[i], poly[(i + 1) % n]
        if (y1 > y) != (y2 > y) and x < x1 + (y - y1) * (x2 - x1) / (y2 - y1): c = not c
    return c
def inside_new(p):
    p = Vector(p); e = 0.002
    for i in SGRID.get((int(math.floor(p[0] / 2)), int(math.floor(p[1] / 2))), ()):
        sh = SH[i]
        if sh[0] == "box":
            if all(sh[1][j] + e < p[j] < sh[2][j] - e for j in range(3)): return True
        elif sh[0] == "prism":
            a = sh[1]; w = 1 - a
            if sh[2] + e < p[w] < sh[3] - e and in_poly(p[a], p[2], sh[4]): return True
        else:
            p0, p1, r = sh[1], sh[2], sh[3]; d = p1 - p0; t = max(0.0, min(1.0, (p - p0).dot(d) / d.length_squared))
            if 0.0 < t < 1.0 and (p0 + d * t - p).length < r - e: return True
    return False
STONE1 = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(FREE)] + [o for o in STAIR_OBJS if o.name.startswith("StairA")] + \
         [o for o in TOBJ if o.name in ("Terr_fins", "Terr_basin")]
BVH1 = bvh_of(STONE1)
_meshes1 = [o for o in bpy.data.objects if o.type == "MESH" and o.visible_get()]
LOCK1 = {o.name: tuple(bounds(o)) for o in _meshes1 if not o.name.startswith(OLD + FREE + ("Terr", "Stair")) and not is_people(o.name) and not o.name.startswith("Ground")}
moved = [n for n, mn, mx in LOCK0 if n not in LOCK1 or any(abs(LOCK1[n][0][i] - mn[i]) > 1e-4 or abs(LOCK1[n][1][i] - mx[i]) > 1e-4 for i in range(3))]
SEAT1, CONT1 = seat_and_contact(LOCK0, BVH1)
seat_lost = {n: sorted(set(SEAT0[n]) - set(SEAT1[n])) for n in SEAT0 if set(SEAT0[n]) - set(SEAT1[n])}
contact_lost = [n for n in CONT0 if CONT0[n] and not CONT1[n]]
buried = []
for n, mn, mx in LOCK0:
    pts = [(mn[0] + a * (mx[0] - mn[0]), mn[1] + c * (mx[1] - mn[1]), mn[2] + e * (mx[2] - mn[2])) for a in (0.2, 0.5, 0.8) for c in (0.2, 0.5, 0.8) for e in (0.2, 0.5, 0.8)]
    if any(inside_new(p) for p in pts): buried.append(n)
SOL = [BVHTree.FromPolygons([o.matrix_world @ v.co for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons]) for o in STAIR_OBJS]
def surface_z(x, y, z0):
    best = None
    for b in SOL:
        hit = b.ray_cast(Vector((x, y, z0 + 0.6)), Vector((0, 0, -1)), 1.2)
        if hit[0] is not None and (best is None or hit[0].z > best): best = hit[0].z
    return best
def grid(mn, mx): return [(mn[0] + a * (mx[0] - mn[0]), mn[1] + b * (mx[1] - mn[1])) for a in (0.25, 0.5, 0.75) for b in (0.25, 0.5, 0.75)]
tops_ok, tops_bad, walk_n, walk_bad = 0, [], 0, []
for kind, boxes in (("tread", TREADS), ("deck", DECKS)):
    for mn, mx in boxes:
        z1 = mx[2]; good = True
        for x, y in grid(mn, mx):
            sz = surface_z(x, y, z1)
            if sz is None or not (z1 - 0.045 <= sz <= z1 + 0.006): good = False
            for hz in (0.3, 1.0, 1.8):
                walk_n += 1
                if inside_new((x, y, z1 + hz)):
                    walk_bad.append((kind, round(x, 2), round(y, 2), round(z1 + hz, 2)))
        if good: tops_ok += 1
        else: tops_bad.append((kind, [round(v, 2) for v in mn]))
for mn, mx in PEOPLE:
    for x, y in grid(mn, mx):
        for hz in (0.3, 1.0, 1.8):
            walk_n += 1
            if inside_new((x, y, mn[2] + hz)): walk_bad.append(("person", round(x, 2), round(y, 2)))
lever_spot = [((LEVER[0][0] + LEVER[1][0]) / 2, LEVER[1][1] + 0.35, 3.9 + hz) for hz in (0.3, 1.0, 1.8)]
lever_bad = [p for p in lever_spot if inside_new(p)]
# towers and the crane: no new solid inside a tower's footprint, nor in the crane swing above the Step2 landing round each tower
TOW = [(n, mn, mx) for n, mn, mx in LOCK0 if n.startswith("Tower") and not n.startswith("TowerPlinth")]
tower_hits = []
for sh in REG:
    mn, mx = sh_box(sh)
    for n, a, b in TOW:
        if mn[0] < b[0] and mx[0] > a[0] and mn[1] < b[1] and mx[1] > a[1] and mx[2] > a[2]: tower_hits.append(n)
crane_hits = 0; crane_flush = 0
for sh in REG:
    mn, mx = sh_box(sh); c = Vector([(mn[i] + mx[i]) / 2 for i in range(3)])
    for cx in (-8.5, 8.5):
        for cy in (-8.5, 8.5):
            if mx[2] > 6.6 and math.hypot(c.x - cx, c.y - cy) < 6.0:
                nr = BVH1.find_nearest(c)
                if nr[0] is None or nr[3] > 0.4: crane_hits += 1
                else: crane_flush += 1
REPORT = {"terraces_v02": {
    "source": os.path.basename(SRC) + " (cd7c982, opened, never saved over)", "saved_as": os.path.basename(BLEND),
    "bands": STATS, "courses_total": sum(v["courses"] for v in STATS.values()) + 10,
    "courses_note": "4 banded tiers + 5 course lines on each of the two top tiers (no setback there: the crown seat shoulder and the Turn are unchanged)",
    "landing_height_m": {b[0]: b[3][-1] for b in BANDS}, "landing_outer_edge_moved_in_m": LANDING_LOSS,
    "full_height_piers_for_locked_parts": {k: sorted(v) for k, v in BLOCKERS.items()},
    "pier_faces": {k: sorted(v) for k, v in PIERS.items()},
    "tier_mesh_verts_before_after": CUTV,
    "locked_parts_checked": len(LOCK0), "locked_parts_moved": moved,
    "locked_parts_seat_lost": seat_lost, "locked_parts_contact_lost": contact_lost,
    "locked_parts_newly_buried": sorted(set(buried)),
    "stairs_A": {"flights": len(flights), "treads_checked": len(TREADS), "decks_checked": len(DECKS),
                 "walking_surface_at_old_height": "%d of %d" % (tops_ok, len(TREADS) + len(DECKS)), "surface_missing_or_moved": tops_bad,
                 "master_steel_repairs": REPAIRS, "steel_flights_removed": True},
    "walk_points_checked": walk_n, "walk_points_blocked": walk_bad, "lever_spot_blocked": lever_bad,
    "new_solids_in_tower_footprints": sorted(set(tower_hits)), "new_solids_standing_free_in_crane_swing": crane_hits, "new_flush_details_in_crane_zone": crane_flush,
    "east_face": {"fall_channels": len(CH), "falls_per_band_y_m": FALLS, "basins_with_drains": len(BAS), "dot_row_dots": DOTS,
                  "fins": FINN, "block_joints": JN, "vent_slots": VN, "course_shadow_grooves": GROOVES},
    "stair_treads_with_lit_nosing": NOSN,
    "states": {"S0": "frozen ruin: rime (FROST 1), ice-choked channels, ice curtains, ice in basins, green stains below drains, north worst",
               "S1": "dry and hot: salt lines, green stains, fin-root glow, shimmer bands, no water so no steam",
               "S2": "coolant runs (T5): pale-green falls over the fins, water in basins, steam where water meets hot fins"}}}
ok = not (moved or seat_lost or contact_lost or buried or walk_bad or lever_bad or tops_bad or tower_hits or crane_hits)
REPORT["terraces_v02"]["FUNCTION_CHECK"] = "PASS" if ok else "FAIL"
print("CHECK", json.dumps(REPORT)[:3000], flush=True)
with open(CHECKP, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1)

# save: S1 shown, S0 / S2 / heat-strip parts hidden; materials of the milestone's own parts untouched
def show_state(st):
    for cn in ("Terr_S0", "Terr_S1", "Terr_S2", "Terr_heatstrip"):
        c = bpy.data.collections.get(cn)
        if c:
            for o in c.objects: o.hide_render = o.hide_viewport = (cn != "Terr_" + st)
show_state("S1")
for nm, val in (("TR_finroot", 0.05),):
    bpy.data.materials[nm].node_tree.nodes["GLOWS"].outputs[0].default_value = val
if not TESTDIR: bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND, flush=True)

# ======================= 4. AFTER renders =======================
apply_look(M); C1 = make_cams()
ROOT_B = bpy.data.materials["TR_finroot"].node_tree.nodes.get("Principled BSDF")
FIN_B = bpy.data.materials["TR_fin"].node_tree.nodes.get("Principled BSDF")
def glow(strength, col=(1.0, 0.32, 0.07), fin=0.0, fincol=(1.0, 0.4, 0.1)):
    ROOT_B.inputs["Emission Color"].default_value = (*col, 1); bpy.data.materials["TR_finroot"].node_tree.nodes["GLOWS"].outputs[0].default_value = strength
    FIN_B.inputs["Emission Color"].default_value = (*fincol, 1); FIN_B.inputs["Emission Strength"].default_value = fin
def hide_names(prefixes, hide):
    for o in bpy.data.objects:
        if o.name.startswith(prefixes): o.hide_render = hide
STATE_LOOK = {"S0": (1.0, 0.0), "S1": (0.0, 0.05), "S2": (0.0, 0.025)}
for st in ("S0", "S1", "S2"):
    show_state(st); fr, gl = STATE_LOOK[st]; set_frost(fr); glow(gl)
    for v in ("east110", "ground", "close"): render(C1[v], "%s_%s" % (st, v))
    if st == "S1": render(C1["far"], "S1_far")
show_state("S1"); set_frost(0.0); glow(0.05)
from bpy_extras.object_utils import world_to_camera_view
MS = {}
for nm in ("Scale_step1_body", "Scale_step1_head", "Scale_ground_body"):
    o = bpy.data.objects.get(nm)
    if o:
        mn_, mx_ = bounds(o); c = Vector([(mn_[i] + mx_[i]) / 2 for i in range(3)])
        for cv in ("east110", "scale"):
            p = world_to_camera_view(sc, C1[cv], c); MS["%s@%s" % (nm, cv)] = [round(p.x, 4), round(1 - p.y, 4)]
REPORT["terraces_v02"]["master_in_frame_uv"] = MS
with open(CHECKP, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1)
render(C1["scale"], "scale_foot")
black_on(); render(C1["east110"], "afterblack_east110"); render(C1["far"], "afterblack_far"); black_off()
# heat strip: one Intake riser (east, south flank), the heat table's rows before T5 and after T5 (coolant_on)
HEAT = {"cold": (0.0, (1.0, 0.32, 0.07), 0.0, (1, 0.4, 0.1)), "base": (0.05, (1.0, 0.30, 0.06), 0.0, (1, 0.4, 0.1)),
        "hot": (1.6, (1.0, 0.28, 0.05), 0.03, (1, 0.35, 0.08)), "nearred": (5.0, (1.0, 0.12, 0.03), 0.35, (1.0, 0.18, 0.04)),
        "meltdown": (16.0, (1.0, 0.75, 0.42), 3.0, (1.0, 0.6, 0.25))}
STRIP_STEAM = {"cold": 0, "base": 1, "hot": 2, "nearred": 3, "meltdown": 4}
for t in ("pre", "post"):
    for h in HEATS:
        st = ("S0" if h == "cold" else "S1") if t == "pre" else "S2"
        show_state(st); set_frost(1.0 if (h == "cold" and t == "pre") else (0.35 if h == "cold" else 0.0))
        g, col, fg, fcol = HEAT[h]
        if t == "post": g, fg = g * 0.5, fg * 0.4
        glow(g, col, fg, fcol)
        hide_names(("Terr_steam_S2",), True)
        for lv, nm in STEAM_LV.items(): bpy.data.objects[nm].hide_render = not (t == "post" and lv <= STRIP_STEAM[h])
        bpy.data.objects["Terr_shimstrip"].hide_render = not (t == "pre" and h in ("hot", "nearred", "meltdown"))
        if t == "pre" and h != "cold": hide_names(("Terr_shim_S1",), True)
        render(C1["strip"], "heat_%s_%s" % (h, t), 900, 600)
for t in ("pre", "post"):
    show_state("S1" if t == "pre" else "S2"); set_frost(0.0); glow(0.0, fin=0.0)
    hide_names(("Terr_steam_S2", "Terr_shim_S1", "Terr_shimstrip", "Terr_steamstrip"), True)
    render(C1["strip"], "heat_meltdown_%s_after" % t, 900, 600)
print("DONE terraces v02", flush=True)
