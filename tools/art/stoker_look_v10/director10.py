# MOB-BOARD-1: textured v11c shots that the director's page still lacks (no new design): front/back beside the player,
# core shut / swung open / lifted off, the five saved poses (markers stand, mid_stride, crouch_pick, feed, sit_on_log).
# usage: blender -b stoker_G_v11c_tex1024_rig.blend --python director10.py -- <outdir>
import bpy, math, sys, os
from mathutils import Vector, Quaternion
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; OB = bpy.data.objects
def upd(): bpy.context.view_layer.update()
sc.frame_set(1); upd()
ROB = [o for o in OB if o.type == "MESH" and not o.hide_render]
def wz(objs):
    dg = bpy.context.evaluated_depsgraph_get(); P = []
    for o in objs:
        e = o.evaluated_get(dg); me = e.to_mesh(); P += [o.matrix_world @ v.co for v in me.vertices]; e.to_mesh_clear()
    return P
P = wz(ROB); print("ROBOT bbox", [round(min(p[i] for p in P), 3) for i in range(3)], [round(max(p[i] for p in P), 3) for i in range(3)])
ZTOP = max(p.z for p in P)
# scene: overcast day, snow ground (same values as the v11c day sheet)
for o in list(OB):
    if o.type in ("LIGHT", "CAMERA") and o.name != "ember_G": OB.remove(o)
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]
bg.inputs["Color"].default_value = (0.62, 0.65, 0.7, 1); bg.inputs["Strength"].default_value = 0.9
sun = OB.new("S", bpy.data.lights.new("S", "SUN")); sc.collection.objects.link(sun); sun.data.energy = 2.0; sun.rotation_euler = (math.radians(55), 0, math.radians(-30))
g = bpy.data.meshes.new("G"); g.from_pydata([(-30, -30, 0), (30, -30, 0), (30, 30, 0), (-30, 30, 0)], [], [(0, 1, 2, 3)]); go = OB.new("G", g); sc.collection.objects.link(go)
sm = bpy.data.materials.new("snow"); sm.use_nodes = True; b = sm.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (0.62, 0.64, 0.68, 1); b.inputs["Roughness"].default_value = 0.9; g.materials.append(sm)
cd = bpy.data.cameras.new("c"); cam = OB.new("c", cd); sc.collection.objects.link(cam); sc.camera = cam
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48; sc.view_settings.view_transform = "AgX"
sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 90
def shot(name, loc, tgt, lens, res=(1200, 1400)):
    sc.render.resolution_x, sc.render.resolution_y = res
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
    sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True)
# ---- player for scale: Body B v03 (closed coat), its own texture, standing 0.9 m to the robot's right
bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB/BodyB_v03.fbx"); PB = list(bpy.context.selected_objects)
PARM = [o for o in PB if o.type == "ARMATURE"][0]
for o in PB:
    if o.name.startswith("Straps"): o.hide_render = True
PARM.location = (0.95, 0.05, 0); upd()
pz = min(p.z for p in wz([o for o in PB if o.type == "MESH" and not o.hide_render])); PARM.location.z -= pz; upd()
PH = max(p.z for p in wz([o for o in PB if o.type == "MESH" and not o.hide_render])); print("PLAYER top", round(PH, 3), "ROBOT top", round(ZTOP, 3))
mid = (0.45, 0, 0.85)
shot("scale_front", (1.2, -4.6, 1.3), mid, 50, (1400, 1200))
shot("scale_back", (-0.3, 4.6, 1.3), mid, 50, (1400, 1200))
for o in PB: o.hide_render = True
# ---- core: shut, swung open, lifted off (front 3/4, close)
D = OB["core_drum"]; D.rotation_mode = "QUATERNION"
AX = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}
def drum(deg):
    a = D["joint_axis"]; v = AX[a[1]] * (1 if a[0] == "+" else -1); D.rotation_quaternion = Quaternion(D["rest_q"]) @ Quaternion(v, math.radians(deg))
for o in OB:
    if o.animation_data: o.animation_data.action = None if o == D else o.animation_data.action
D.location = Vector(D["rest_loc"]); drum(0); upd()
C = sum((p for p in wz([D])), Vector()) / len(wz([D])); print("CORE centre", [round(c, 3) for c in C])
CL = ((C.x - 1.0, C.y - 1.55, C.z + 0.35), (C.x, C.y, C.z - 0.05), 55)
shot("core_shut", *CL, (1200, 1200))
drum(100); upd(); shot("core_open", *CL, (1200, 1200))
drum(0); D.location = Vector(D["rest_loc"]); upd()
D.matrix_world = __import__("mathutils").Matrix.Translation((0.42, -0.30, 0.20)) @ D.matrix_world; upd()
shot("core_lifted", *CL, (1200, 1200))
D.location = Vector(D["rest_loc"]); drum(0); upd()
# ---- the five saved poses (animation restored on the drum), front 3/4
if "core_drumAction" in bpy.data.actions: D.animation_data.action = bpy.data.actions["core_drumAction"]
for m in sorted(sc.timeline_markers, key=lambda m: m.frame):
    sc.frame_set(m.frame); upd()
    shot(f"pose_{m.name}", (-1.25, -1.75, 0.95), (0.05, 0.02, 0.45), 45, (1200, 1200))
print("DIRECTOR SHOTS DONE")
