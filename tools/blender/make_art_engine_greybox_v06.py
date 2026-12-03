# Art, 2026-12-03: ENGINE GREY BOX v06. The director on the silhouettes sheet: "keep crown E and take pick 4's tall towers",
# and "I think the crown can be higher as well, but same design".
# v06 = the SIGNED v05 at 1.25x (opened, not rebuilt) +
#   - DRAFT corner towers rebuilt as pick 4: heavy round shafts from step 2 (6.6 m) to 30.0 m, banded, wide flat caps,
#     on the same four corners (8.5, 8.5) as v05;
#   - crown E unchanged in design, only taller: its ribs stretch about the crown base; the hoops, collar, cap and the
#     DRAFT Governor balls (D3b) ride up with it. Shown at the v05 height and at +25% and +50% (crown height, not the ribs).
#   - the beam (D4) and the Governor balls stay as they are, still DRAFT.
# Renders for each crown height: third person from the ground, from the Pulpit, far front at 110 m (rev), far front with
# the beam on (shift), and a pure black far-front silhouette (do the towers and the crown fight?).
# Plan: reports/explore/Art - Engine grey box v06 plan.md
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_greybox_v06.py
import bpy, bmesh, math, os, json
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
SRC = os.path.join(GBD, "ART_EngineGreyBox_v05.blend")
BLEND = os.path.join(GBD, "ART_EngineGreyBox_v06.blend")
RD = os.path.join(GBD, "renders")
TAG = "ART_EngineGreyBox_%s_v06.png"
NUMJ = os.path.join(RD, "ART_EngineGreyBox_numbers_v06.json")
H_OPTS = {"c100": 0.0, "c125": 0.25, "c150": 0.50}          # crown height: v05, +25%, +50%
VIEWS = ("thirdp", "pulpit", "far", "farbeam", "sil")
# v06b (run with ENGINE_V06B=1): the same model, only the ground and Pulpit cameras aimed higher so the 29.8 m tower tops and
# the taller crown are in frame (the v06 ground/Pulpit renders kept v05's aim and cut them). Nothing else is rendered or saved.
V06B = bool(os.environ.get("ENGINE_V06B"))
if V06B:
    TAG, VIEWS = "ART_EngineGreyBox_%s_v06b.png", ("thirdp", "pulpit")
    BLEND, NUMJ = None, None
for p in [q for q in (BLEND, NUMJ) if q] + [os.path.join(RD, TAG % ("%s_%s" % (h, v))) for h in H_OPTS for v in VIEWS]:
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)

bpy.ops.wm.open_mainfile(filepath=SRC)
sc = bpy.context.scene; vl = bpy.context.view_layer
ZT = 13.2                      # pyramid top (v05)
B = ZT + 0.35                  # crown base: top of the beam-mouth ring; the ribs start here
RIB_TOP = ZT + 8.2             # v05 rib top = collar bottom
CROWN_H0 = 22.7 - ZT           # v05 crown: 13.2 -> 22.7 (cap top) = 9.5 m
TOWER = {"c": 8.5, "r": 2.0, "z0": 6.6, "shaft_top": 29.0, "cap": 0.8, "cap_r": 2.6, "bands": (10.6, 14.6, 18.6, 22.6, 26.6)}
TOWER_TOP = TOWER["shaft_top"] + TOWER["cap"]                 # 29.8 m

DRAFT = bpy.data.materials["A_draft"]

# ---- the pick 4 towers (DRAFT): delete v05 towers, rebuild on the same corners ----
for o in [o for o in bpy.data.objects if o.name.split(".")[0] in ("Tower", "TowerCap", "TowerBand", "TowerFoot", "TowerPlinth")]:
    bpy.data.objects.remove(o, do_unlink=True)
def link(me, name, m):
    ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob); ob.data.materials.append(m); return ob
def cyl(name, p0, p1, r, m, n=24):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=n, radius1=r, radius2=r, depth=d.length)
    bm.to_mesh(me); bm.free(); ob = link(me, name, m)
    ob.location = (p0 + p1) / 2; ob.rotation_mode = "QUATERNION"; ob.rotation_quaternion = d.to_track_quat("Z", "Y"); return ob
def box(name, x0, x1, y0, y1, z0, z1, m):
    me = bpy.data.meshes.new(name); bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0)
    for v in bm.verts: v.co = Vector(((x0 + x1) / 2 + v.co.x * (x1 - x0), (y0 + y1) / 2 + v.co.y * (y1 - y0), (z0 + z1) / 2 + v.co.z * (z1 - z0)))
    bm.to_mesh(me); bm.free(); return link(me, name, m)
T = TOWER
for sx in (-1, 1):
    for sy in (-1, 1):
        x, y = sx * T["c"], sy * T["c"]
        box("TowerPlinth_v06", x - T["r"] - 0.5, x + T["r"] + 0.5, y - T["r"] - 0.5, y + T["r"] + 0.5, T["z0"], T["z0"] + 0.9, DRAFT)
        cyl("Tower_v06", (x, y, T["z0"]), (x, y, T["shaft_top"]), T["r"], DRAFT)
        cyl("TowerCap_v06", (x, y, T["shaft_top"]), (x, y, TOWER_TOP), T["cap_r"], DRAFT)
        cyl("TowerCapNeck_v06", (x, y, T["shaft_top"] - 0.6), (x, y, T["shaft_top"]), T["r"] + 0.25, DRAFT)
        for h in T["bands"]: cyl("TowerBand_v06", (x, y, h), (x, y, h + 0.45), T["r"] + 0.18, DRAFT)

# ---- crown E: same design, taller. Store v05 state, then set a height ----
def base(o): return o.name.split(".")[0]
RIBS = [o for o in bpy.data.objects if base(o) == "CrE_rib"]
RIB_Z = {o.name: [v.co.z for v in o.data.vertices] for o in RIBS}
SCALED = [o for o in bpy.data.objects if base(o) in ("CrE_hoop", "CrownLight")]                    # centres scale about B
RIDE = [o for o in bpy.data.objects if base(o).startswith(("Crown_TopCollar", "Crown_Cap", "Crown_Sleeve", "Crown_Arm", "Crown_Link", "Crown_Ball", "Beam_halo"))]
GLOW = [o for o in bpy.data.objects if base(o) == "Crown_InnerGlow"]
LOC0 = {o.name: o.location.z for o in SCALED + RIDE + GLOW}
SCL0 = {o.name: o.scale.z for o in GLOW}
for o in RIBS:                              # rib verts are in world z (object at the origin, turned about z only)
    assert o.location.length < 1e-4 and o.parent is None, o.name

def set_crown(p):
    """p = extra crown height as a fraction of the v05 crown (9.5 m); the ribs (7.85 m) carry all of it"""
    k = 1.0 + CROWN_H0 * p / (RIB_TOP - B); ride = (RIB_TOP - B) * (k - 1)
    for o in RIBS:
        for v, z in zip(o.data.vertices, RIB_Z[o.name]): v.co.z = B + (z - B) * k
        o.data.update()
    for o in SCALED: o.location.z = B + (LOC0[o.name] - B) * k
    for o in RIDE: o.location.z = LOC0[o.name] + ride
    for o in GLOW: o.location.z = B + (LOC0[o.name] - B) * k; o.scale.z = SCL0[o.name] * k
    vl.update(); return k, ZT + CROWN_H0 * (1 + p)

def set_state(st):
    for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_" + st)
    vl.update()

# ---- cameras: the v05 third person and Pulpit cameras, + far front at 110 m, eye height ----
def newcam(name, loc, at, lens):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_mode = "QUATERNION"; co.rotation_quaternion = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return co
CAMS = {"thirdp": bpy.data.objects["Cam_thirdp"], "pulpit": bpy.data.objects["Cam_pulpit_eye"],
        "far": newcam("Cam_far110_v06", (0.0, 110.0, 1.7), (0.0, 0.0, 14.5), 50)}
CAMS["farbeam"] = CAMS["far"]
# v05's thirdp / pulpit cameras were framed for a 22.7 m crown; widen them a little so a 30 m tower top fits
CAMS["thirdp"].data.lens = 17.0
CAMS["pulpit"].data.lens = 20.0
if V06B:                                      # same positions and lenses, aimed higher
    for k, at in (("thirdp", (2.0, 0.0, 18.0)), ("pulpit", (0.0, 0.0, 20.0))):
        c = CAMS[k]; c.rotation_mode = "QUATERNION"; c.rotation_quaternion = (Vector(at) - c.location).to_track_quat("-Z", "Y")
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1600, 1000, 100

numbers = {"tower": dict(TOWER, top=TOWER_TOP), "crown_v05_top": ZT + CROWN_H0, "crown_v05_height": CROWN_H0, "options": {}}
def shoot(tag):
    sc.render.filepath = os.path.join(RD, TAG % tag); bpy.ops.render.render(write_still=True); print("RENDERED", tag)

for h, p in H_OPTS.items():
    k, top = set_crown(p)
    numbers["options"][h] = {"extra": p, "rib_stretch": round(k, 4), "crown_height": round(CROWN_H0 * (1 + p), 3), "crown_top": round(top, 3),
                             "tower_above_crown": round(TOWER_TOP - top, 3)}
    set_state("rev")
    for v in [v for v in ("thirdp", "pulpit", "far") if v in VIEWS]: sc.camera = CAMS[v]; shoot("%s_%s" % (h, v))
    if "farbeam" in VIEWS: set_state("shift"); sc.camera = CAMS["farbeam"]; shoot("%s_farbeam" % h)
if V06B: raise SystemExit(0)

# save the working file at +25% (the middle option) before the silhouette pass changes the materials
set_crown(H_OPTS["c125"]); set_state("rev"); bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True)

# ---- the silhouette pass: everything black except the Masters (blue), ground and sky white; no lines, no lights ----
def flat(m, rgb):
    m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    e = nt.nodes.new("ShaderNodeEmission"); e.inputs[0].default_value = (*rgb, 1.0)
    o = nt.nodes.new("ShaderNodeOutputMaterial"); nt.links.new(e.outputs[0], o.inputs[0])
for m in bpy.data.materials:
    flat(m, (0.0144, 0.0802, 1.0) if m.name == "A_master" else (1, 1, 1) if m.name in ("A_ground", "A_halo") else (0, 0, 0))
for o in sc.objects:
    if o.type == "LIGHT": o.hide_render = True
w = bpy.data.worlds.new("Wsil"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = 1.0
sc.render.use_freestyle = False; sc.view_settings.view_transform = "Standard"
sc.camera = CAMS["far"]
for h, p in H_OPTS.items():
    set_crown(p); set_state("rev"); shoot("%s_sil" % h)
json.dump(numbers, open(NUMJ, "w"), indent=1); print("NUMBERS", json.dumps(numbers))
