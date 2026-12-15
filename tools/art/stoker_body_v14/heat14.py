# MOB-BODY-3 (Lead 12-15): the grille ring segments read as flat orange paint by day. Make them heat-driven:
#   heat 0 = dark burnt iron (no glow), 0.5 = dull red, 1 = orange glow. The embers and the fire light follow the same heat.
# Game formula (for the Coder; h = heat 0..1, same on m14_grille_glow and m14_embers):
#   ring base colour = lerp((0.030, 0.027, 0.025), (0.11, 0.035, 0.012), h)   roughness = lerp(0.85, 0.5, h)
#   ring emission colour = lerp((1.0, 0.10, 0.02), (1.0, 0.27, 0.04), h)       ring emission strength = 1.4 * h^1.6
#   embers emission strength = 6 * h^1.3      fire point light (emberL) energy = 2.5 * h
# usage: blender -b <textured rig.blend> --python heat14.py -- <outdir> [save.blend]   renders the day heat trio (0, 0.5, 1) + close back + 3/4 front; saves the rig at heat 0
import bpy, sys, os, math
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; OUT = A[0]; SAVE = A[1] if len(A) > 1 else None; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; OB = bpy.data.objects; sc.frame_set(1)
def lerp(a, b, t): return tuple(x + (y - x) * t for x, y in zip(a, b))
RING = bpy.data.materials["m14_grille_glow"].node_tree.nodes["Principled BSDF"]; EMB = bpy.data.materials["m14_embers"].node_tree.nodes["Principled BSDF"]
LI = [o for o in OB if o.type == "LIGHT" and o.name.startswith("emberL")]
def heat(h):
    RING.inputs["Base Color"].default_value = (*lerp((0.030, 0.027, 0.025), (0.11, 0.035, 0.012), h), 1); RING.inputs["Roughness"].default_value = 0.85 + (0.5 - 0.85) * h
    RING.inputs["Emission Color"].default_value = (*lerp((1.0, 0.10, 0.02), (1.0, 0.27, 0.04), h), 1); RING.inputs["Emission Strength"].default_value = 1.4 * h ** 1.6
    EMB.inputs["Emission Strength"].default_value = 6.0 * h ** 1.3
    for l in LI: l.data.energy = 2.5 * h
for m in ("m14_grille_glow", "m14_embers"): bpy.data.materials[m]["heat_formula"] = "see tools/art/stoker_body_v14/heat14.py header"
if SAVE:
    heat(0.0); bpy.ops.wm.save_as_mainfile(filepath=SAVE, copy=True, compress=True); print("SAVED", SAVE)
# ---- same day as look11c.py
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
def emat(n, c, r):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; return m
w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; BG = w.node_tree.nodes["Background"]
BG.inputs[0].default_value = (0.56, 0.59, 0.64, 1); BG.inputs[1].default_value = 1.0
bpy.ops.mesh.primitive_plane_add(size=120, location=(0, 0, 0)); bpy.context.object.data.materials.append(emat("snow", (0.62, 0.64, 0.68), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(52), 0, math.radians(30)); sd.energy = 2.2; sd.color = (1.0, 0.98, 0.95)
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def aim(loc, tgt, lens): cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
def shot(n, rx=900, ry=1000): sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{n}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", n)
T = Vector((0, -0.02, 0.70))
for h in (0.0, 0.5, 1.0):
    heat(h); aim((0.62, -0.85, 0.92), T, 55); shot(f"heat_{int(h * 10):02d}_close", 900, 900)
heat(0.0); aim((1.55, -2.1, 0.95), (0, 0, 0.52), 80); shot("q34_front_heat0")
heat(1.0); aim((1.55, -2.1, 0.95), (0, 0, 0.52), 80); shot("q34_front_heat1")
heat(0.0); aim((-0.55, 0.75, 0.98), (0, 0.02, 0.70), 55); shot("close_back", 900, 900)
print("DONE")
