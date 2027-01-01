# SUIT-WRINKLE-2 step 3: bake the cloth-run folds (SuitHi_rest) down to the low suit in the rest pose: tangent normal (OpenGL, as
# Unity) + AO (5 cm reach, the fold valleys), Cycles only for the bake. Saved as float .npy (no 8-bit banding before the combine).
# Optional: the low mesh to bake onto can be a different blend/object (the silhouette-loop version), same UVs.
# Run: blender -b <Suit_wr2_sim_L*.blend> -P wrinkle2_bake.py -- <out folder> <res> [low .blend]
import bpy, sys, os
import numpy as np
a = sys.argv[sys.argv.index("--") + 1:]; OUT = a[0]; RES = int(a[1]); LOWB = a[2] if len(a) > 2 else None
os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; ARM = next(o for o in bpy.data.objects if o.type == "ARMATURE"); ARM.data.pose_position = "REST"
HR = bpy.data.objects["SuitHi_rest"]
if LOWB:
    with bpy.data.libraries.load(LOWB) as (src, dst): dst.objects = ["PL_UnderSuit"]
    lo = dst.objects[0]; lo.name = "LowBake"; sc.collection.objects.link(lo)
else:
    su = bpy.data.objects["PL_UnderSuit"]; lo = su.copy(); lo.data = su.data.copy(); lo.name = "LowBake"; sc.collection.objects.link(lo)
lo.modifiers.clear(); lo.parent = None; lo.matrix_world = HR.matrix_world.copy() if LOWB is None else lo.matrix_world
for o in sc.objects: o.hide_render = o not in (HR, lo); o.select_set(False)
for p in HR.data.polygons: p.use_smooth = True
img = bpy.data.images.new("bk", RES, RES, float_buffer=True)
mt = bpy.data.materials.new("bake"); mt.use_nodes = True; tn = mt.node_tree.nodes.new("ShaderNodeTexImage"); tn.image = img; mt.node_tree.nodes.active = tn
lo.data.materials.clear(); lo.data.materials.append(mt)
HR.data.materials.clear(); HR.data.materials.append(bpy.data.materials.new("hi"))
sc.render.engine = "CYCLES"; sc.cycles.device = "CPU"; sc.cycles.samples = 64
bk = sc.render.bake; bk.use_selected_to_active = True; bk.cage_extrusion = .02; bk.max_ray_distance = .045; bk.margin = 6; bk.normal_space = "TANGENT"
bk.normal_r, bk.normal_g, bk.normal_b = "POS_X", "POS_Y", "POS_Z"
HR.select_set(True); lo.select_set(True); bpy.context.view_layer.objects.active = lo
def get(): return np.array(img.pixels[:], dtype=np.float32).reshape(RES, RES, 4)[..., :3].copy()
bpy.ops.object.bake(type="NORMAL"); np.save(OUT + "/bake_N.npy", get()); print("NORMAL baked")
sc.world = sc.world or bpy.data.worlds.new("w"); sc.world.light_settings.distance = .05
img.pixels[:] = np.ones(RES * RES * 4, np.float32)
bpy.ops.object.bake(type="AO"); np.save(OUT + "/bake_AO.npy", get()[..., 0]); print("AO baked")
# the low's own (no-fold) normal bake, so the combine can keep only what the folds add (the low's shape is already in its geometry)
HR.hide_render = True; HR.select_set(False); lo2 = lo.copy(); lo2.data = lo.data.copy(); sc.collection.objects.link(lo2); lo2.data.materials.clear(); lo2.data.materials.append(bpy.data.materials["hi"])
lo2.hide_render = False; lo2.select_set(True); bpy.context.view_layer.objects.active = lo
bpy.ops.object.bake(type="NORMAL"); np.save(OUT + "/bake_N0.npy", get()); print("N0 baked")
print("BAKE DONE", OUT)
