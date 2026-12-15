# MOB-BODY-1: render views of the v13 body. usage: blender -b <v13.blend> --python shots13.py -- <outdir> <set> [res]
# sets: look (front, side, back, 3q closed + 3q open), see (through the open chest), bend, joints, dead
import bpy, math, sys, os, json
from mathutils import Vector, Quaternion, Matrix
from mathutils.bvhtree import BVHTree
A = sys.argv[sys.argv.index("--") + 1:]; OUT, SET = A[0], A[1]; RES = float(A[2]) if len(A) > 2 else 1.0
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.quality = 92
def upd(): bpy.context.view_layer.update()
def emat(n, c, r=0.8):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; return m
w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; BG = w.node_tree.nodes["Background"]
BG.inputs[0].default_value = (0.55, 0.58, 0.62, 1); BG.inputs[1].default_value = 0.9
bpy.ops.mesh.primitive_plane_add(size=60, location=(0, 0, 0)); GP = bpy.context.object; GP.name = "snow"; GP.data.materials.append(emat("snow", (0.62, 0.64, 0.68), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 3.0; su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(50), 0, math.radians(-35))
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def aim(loc, tgt, lens=50): cam.location = Vector(loc); cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
def shot(name, rx=900, ry=1000):
    sc.render.resolution_x, sc.render.resolution_y = int(rx * RES), int(ry * RES); sc.render.image_settings.file_format = "JPEG"
    sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", name)
AX = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}
def rest(o): o.rotation_mode = "QUATERNION"; o.rotation_quaternion = Quaternion(o["rest_q"])
def door(deg): o = OB["grille_door"]; o.rotation_quaternion = Quaternion(o["rest_q"]) @ Quaternion(AX["Z"], math.radians(deg))
def waist(yaw=0, pitch=0, roll=0):
    o = OB["chest"]; o.rotation_quaternion = Quaternion(o["rest_q"]) @ Quaternion(AX["Z"], math.radians(yaw)) @ Quaternion(AX["X"], math.radians(pitch)) @ Quaternion(AX["Y"], math.radians(roll))
C = Vector((0, 0, 0.52))
sc.frame_set(1); upd()
if SET in ("look", "see", "bend"):                      # manual poses: drop the keys of the parts posed by hand, hide the held stick
    for n in ("chest", "grille_door"): OB[n].animation_data_clear(); rest(OB[n])
    OB["stick"].hide_render = True; upd()
if SET == "look":
    for nm, d, lens in (("front", (0, -2.6, 0.6), 70), ("side", (2.6, 0, 0.6), 70), ("back", (0, 2.6, 0.6), 70), ("q34", (1.6, -2.0, 1.05), 70)):
        aim(d, (0, 0, 0.5), lens); shot(nm)
    door(120); upd(); aim((1.3, -1.6, 1.1), (0, 0, 0.55), 70); shot("q34_open")
    aim((0.2, -0.9, 0.78), (0, 0, 0.7), 50); shot("open_close", 900, 800)
    door(0); upd()
if SET == "see":
    door(120); OB["fuel"].hide_render = True; OB["embers"].hide_render = True; OB["emberL"].hide_render = True; upd()
    aim((0.0, -1.5, 0.72), (0, 0, 0.705), 70); shot("see_through_open", 900, 800)
    door(0); upd(); OB["fuel"].hide_render = False; OB["embers"].hide_render = False; OB["emberL"].hide_render = False
    aim((0.0, -1.5, 0.72), (0, 0, 0.705), 70); shot("see_through_shut_lit", 900, 800)

if SET == "bend":
    for nm, wv, d in (("bend_yaw25", (25, 0, 0), (0.9, -2.2, 1.3)), ("bend_fwd18", (0, 18, 0), (2.6, 0, 0.6)), ("bend_back15", (0, -15, 0), (2.6, 0, 0.6)), ("bend_roll12", (0, 0, 12), (0, -2.6, 0.6))):
        waist(*wv); upd(); aim(d, (0, 0, 0.5), 70); shot(nm, 900, 1000)
    waist(0, 0, 0); upd()
JT = {"shoulder": ("upper_arm_L", "chest", (0.8, -0.6, 0.3), 0.62), "hip": ("hip_L", "torso", (0.9, -0.55, 0.05), 0.62),
      "waist": ("chest", "torso", (0.6, -0.8, 0.1), 0.7), "neck": ("head", "chest", (0.5, -0.8, 0.35), 0.6)}
if SET == "joints":
    OB["stick"].hide_render = True
    for pn, fr in (("stand", 1), ("mid_stride", 21), ("sit", 81), ("dead", 101)):
        sc.frame_set(fr); upd()
        for jn, (part, ref, dv, dist) in JT.items():
            P = OB[part].matrix_world.translation.copy(); R = OB[ref].matrix_world.to_3x3().normalized()
            v = (R @ Vector(dv)).normalized(); v.z = max(v.z, 0.15); v.normalize()
            if pn == "dead": v = Vector((0.55 if jn != "neck" else 0.2, -0.45, 0.9)).normalized()
            aim(P + v * dist, P, 50); shot(f"j_{pn}_{jn}", 600, 600)
if SET == "dead":
    sc.frame_set(101); upd(); T = OB["chest"].matrix_world.translation
    aim(T + Vector((0.9, -1.1, 1.3)), T + Vector((0, 0, -0.05)), 50); shot("dead_open", 1000, 800)
    aim(T + Vector((0.05, -0.15, 1.1)), T, 50); shot("dead_top", 900, 800)
    sc.frame_set(61); upd(); aim((1.2, -1.5, 1.0), (0, 0, 0.55), 70); shot("feed", 900, 1000)
    sc.frame_set(41); upd(); aim((2.4, -0.6, 0.7), (0, 0, 0.45), 70); shot("crouch", 900, 1000)
    sc.frame_set(21); upd(); aim((1.9, -1.8, 0.9), (0, 0, 0.5), 70); shot("stride", 900, 1000)
