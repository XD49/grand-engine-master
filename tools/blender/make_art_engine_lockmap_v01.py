# Art, 2026-12-03: ENGINE LOCK MAP v01. Which parts of the engine are LOCKED and which are FREE to reshape.
# Director 12-03: "do not stick to the step pyramid volume part.. in that area we can still move abit... only lock the functional part".
# Locks file v06: the pyramid volume is D10 (soft). Everything functional or signed one by one stays locked (L04-L12, L30-L33).
# Opens grey box v07, rebuilds the towers at the locked 19.5 m (as make_art_engine_corner_v01.py), recolours:
#   LOCKED = bronze-orange, FREE (pyramid volume: steps, pyramid top, core) = pale blue, DRAFT (exhaust) = purple, people = white.
# Renders the corner and the 110 m front views (Eevee, 1536 x 1024). Nothing is saved; the .blend is not changed.
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_lockmap_v01.py
import bpy, bmesh, os
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
OUTS = {v: os.path.join(RD, "ART_EngineLockMap_%s_v01.png" % v) for v in ("corner", "far")}
for p in OUTS.values():
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)
bpy.ops.wm.open_mainfile(filepath=os.path.join(GBD, "ART_EngineGreyBox_v07.blend"))
sc = bpy.context.scene; vl = bpy.context.view_layer
DRAFT = bpy.data.materials["A_draft"]; MASTER = bpy.data.materials["A_master"]
T = {"c": 8.5, "r": 2.0, "z0": 6.6, "cap": 0.8, "cap_r": 2.6, "bands": (10.6, 14.6, 18.6, 22.6, 26.6)}
TOP = 19.5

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
for name, (x, y, z) in (("Scale_ground", (-25.6, 22.0, 0.0)), ("Scale_step1", (-20.0, 20.4, 2.2))):
    cyl(name + "_body", (x, y, z), (x, y, z + 1.45), 0.3, MASTER, 10)
    cyl(name + "_head", (x, y, z + 1.45), (x, y, z + 1.8), 0.2, MASTER, 10)

def flat(name, rgb):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes.get("Principled BSDF"); b.inputs["Base Color"].default_value = (*rgb, 1); b.inputs["Roughness"].default_value = 0.8
    return m
M = {"locked": flat("LM_locked", (0.62, 0.30, 0.08)), "free": flat("LM_free", (0.55, 0.68, 0.82)),
     "draft": flat("LM_draft", (0.42, 0.18, 0.45)), "people": flat("LM_people", (0.9, 0.9, 0.9))}
FREE = ("Step", "PyramidTop", "Core")
def group(n):
    if n.startswith(("Master_", "Scale_")): return "people"
    if n.startswith("Exhaust"): return "draft"
    if n.startswith(FREE): return "free"
    return "locked"
for o in bpy.data.objects:
    if o.type != "MESH" or o.name.startswith("Ground"): continue
    g = group(o.name)
    o.data = o.data.copy() if o.data.users > 1 else o.data
    o.data.materials.clear(); o.data.materials.append(M[g])
    for s in o.material_slots: s.link = "DATA"
for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_rev")
def newcam(name, loc, at, lens):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_mode = "QUATERNION"; co.rotation_quaternion = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return co
CAMS = {"corner": newcam("Cam_corner_lm01", (-40.0, 26.0, 1.7), (-13.0, 12.0, 9.5), 22), "far": bpy.data.objects["Cam_far110_v07"]}
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1536, 1024, 100
sc.render.use_freestyle = False
vl.update()
for v, cam in CAMS.items():
    sc.camera = cam; sc.render.filepath = OUTS[v]; bpy.ops.render.render(write_still=True); print("RENDERED", v)
