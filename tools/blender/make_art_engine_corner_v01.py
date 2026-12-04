# Art, 2026-12-03: ENGINE CORNER v01, the base render for the detail-scale and ruin test (design language Step B).
# The LOCKED shape: grey box v07 (signed v05 base, crown E +25%, pick 4 towers) with the towers at the locked 19.5 m (L32).
# Opens ART_EngineGreyBox_v07.blend (saved at 21.3 m) and rebuilds only the towers at 19.5 m, exactly as
# make_art_engine_greybox_v07.py does. Adds two 1.8 m stand-ins at the front-left corner for scale.
# Renders (Eevee, 1536 x 1024 to match the Codex output size):
#   corner: from the ground off the front-left corner (west of the diagonal so the crown shows beside the tower), eye height;
#   far:    the same 110 m front camera as v06/v07.
# Nothing is saved; the .blend is not changed.
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_corner_v01.py
import bpy, bmesh, os
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
OUTS = {v: os.path.join(RD, "ART_EngineCorner_%s_v01.png" % v) for v in ("corner", "far")}
for p in OUTS.values():
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)
bpy.ops.wm.open_mainfile(filepath=os.path.join(GBD, "ART_EngineGreyBox_v07.blend"))
sc = bpy.context.scene; vl = bpy.context.view_layer
DRAFT = bpy.data.materials["A_draft"]; MASTER = bpy.data.materials["A_master"]
T = {"c": 8.5, "r": 2.0, "z0": 6.6, "cap": 0.8, "cap_r": 2.6, "bands": (10.6, 14.6, 18.6, 22.6, 26.6)}
TOP = 19.5                                                      # L32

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

# ---- the towers at 19.5 m (same build as grey box v07) ----
for o in [o for o in bpy.data.objects if o.name.startswith("Tower") and "_v07" in o.name]:
    bpy.data.objects.remove(o, do_unlink=True)
st = TOP - T["cap"]; bands = [h for h in T["bands"] if h + 0.45 < st - 0.6 - 1.0]
for sx in (-1, 1):
    for sy in (-1, 1):
        x, y = sx * T["c"], sy * T["c"]
        box("TowerPlinth_c01", x - T["r"] - 0.5, x + T["r"] + 0.5, y - T["r"] - 0.5, y + T["r"] + 0.5, T["z0"], T["z0"] + 0.9, DRAFT)
        cyl("Tower_c01", (x, y, T["z0"]), (x, y, st), T["r"], DRAFT)
        cyl("TowerCap_c01", (x, y, st), (x, y, TOP), T["cap_r"], DRAFT)
        cyl("TowerCapNeck_c01", (x, y, st - 0.6), (x, y, st), T["r"] + 0.25, DRAFT)
        for h in bands: cyl("TowerBand_c01", (x, y, h), (x, y, h + 0.45), T["r"] + 0.18, DRAFT)

# ---- two 1.8 m stand-ins at the corner: one on the ground, one on step 1 (2.2 m) ----
for name, (x, y, z) in (("Scale_ground", (-25.6, 22.0, 0.0)), ("Scale_step1", (-20.0, 20.4, 2.2))):
    cyl(name + "_body", (x, y, z), (x, y, z + 1.45), 0.3, MASTER, 10)
    cyl(name + "_head", (x, y, z + 1.45), (x, y, z + 1.8), 0.2, MASTER, 10)

for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_rev")
def newcam(name, loc, at, lens):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_mode = "QUATERNION"; co.rotation_quaternion = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return co
CAMS = {"corner": newcam("Cam_corner_c01", (-40.0, 26.0, 1.7), (-13.0, 12.0, 9.5), 22),
        "far": bpy.data.objects["Cam_far110_v07"]}
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1536, 1024, 100
sc.render.use_freestyle = False           # no outlines: they draw the buried tray parts through the ground
vl.update()
for v, cam in CAMS.items():
    sc.camera = cam; sc.render.filepath = OUTS[v]; bpy.ops.render.render(write_still=True); print("RENDERED", v)
