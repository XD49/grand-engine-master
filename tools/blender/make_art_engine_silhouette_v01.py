# Art, 2026-12-03: ENGINE SILHOUETTES, step 2, base renders. The director SIGNED grey box v05 at 1.25x (L30).
# Opens ART_EngineGreyBox_v05.blend (saved at 1.25x) and renders it as a flat silhouette:
#   locked/signed parts = black, DRAFT parts (crown D3, beam D4, corner towers, exhaust) = mid grey,
#   the 1.8 m Master stand-ins = blue #2050FF, ground and sky = white. No lines, no light.
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_silhouette_v01.py
# Refuses to overwrite. Eevee only.
import bpy, os, math
from mathutils import Vector

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GB = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
BLEND = os.path.join(GB, "ART_EngineGreyBox_v05.blend")
RD = os.path.join(GB, "renders")
TAG = "ART_EngineSil_%s_v01.png"
CAMS = {  # name: (location, look-at, lens mm)
    "far_front": ((0.0, 110.0, 1.7), (0.0, 0.0, 9.5), 50),
    "far_threeq": ((72.0, 84.0, 1.7), (0.0, 0.0, 9.5), 50),
    "mid_threeq": ((30.0, 52.0, 1.7), (0.0, 4.0, 10.0), 28),
}
for k in CAMS:
    if os.path.exists(os.path.join(RD, TAG % k)): raise SystemExit("EXISTS: " + TAG % k)

bpy.ops.wm.open_mainfile(filepath=BLEND)
sc = bpy.context.scene

def flat(m, rgb):
    m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
    e = nt.nodes.new("ShaderNodeEmission"); e.inputs[0].default_value = (*rgb, 1.0); e.inputs[1].default_value = 1.0
    o = nt.nodes.new("ShaderNodeOutputMaterial"); nt.links.new(e.outputs[0], o.inputs[0])
    try: m.blend_method = "OPAQUE"
    except Exception: pass

BLACK, GREY, BLUE, WHITE = (0, 0, 0), (0.42, 0.42, 0.42), (0.0144, 0.0802, 1.0), (1, 1, 1)   # BLUE = #2050FF in linear
for m in bpy.data.materials:
    n = m.name
    if n.startswith("A_draft") or n in ("A_beam",): flat(m, GREY)
    elif n == "A_master": flat(m, BLUE)
    elif n in ("A_ground", "A_halo"): flat(m, WHITE)
    else: flat(m, BLACK)
# any object with no material renders black too
blk = bpy.data.materials.new("S_black"); flat(blk, BLACK)
for ob in sc.objects:
    if ob.type == "MESH" and len(ob.data.materials) == 0: ob.data.materials.append(blk)
for ob in [o for o in sc.objects if o.type == "LIGHT"]: ob.hide_render = True

w = bpy.data.worlds.new("Wsil"); sc.world = w; w.use_nodes = True
bg = w.node_tree.nodes.get("Background"); bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = 1.0
sc.render.use_freestyle = False
sc.view_settings.view_transform = "Standard"; sc.view_settings.look = "None"
sc.view_settings.exposure = 0.0; sc.view_settings.gamma = 1.0
try: sc.eevee.use_bloom = False
except Exception: pass
sc.render.resolution_x, sc.render.resolution_y, sc.render.film_transparent = 1600, 1000, False

for k, (loc, at, lens) in CAMS.items():
    cd = bpy.data.cameras.new("SilCam_" + k); cd.lens = lens; cd.clip_end = 1000
    co = bpy.data.objects.new("SilCam_" + k, cd); sc.collection.objects.link(co)
    co.location = Vector(loc); co.rotation_euler = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y").to_euler()
    sc.camera = co; sc.render.filepath = os.path.join(RD, TAG % k)
    bpy.ops.render.render(write_still=True); print("RENDER", TAG % k)
