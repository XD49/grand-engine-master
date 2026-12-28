# MOB-LOOK-6b v08b: before/after close-ups on any rig file (frame 1): back 3/4, back flat, shoulder, hip, foot, front 3/4.
# usage: blender -b <rig.blend> --python ba8b.py -- <outdir> <prefix>
import bpy, math, sys
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; OUT, PRE = A[0], A[1]; sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y = 800, 800; sc.eevee.taa_render_samples = 32
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 90
w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (0.55, 0.58, 0.63, 1)
bpy.ops.mesh.primitive_plane_add(size=6); g = bpy.context.object; gm = bpy.data.materials.new("g"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.42, 0.43, 0.45, 1); g.data.materials.append(gm)
sd = bpy.data.lights.new("sun", "SUN"); sd.energy = 3.0; su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(50), 0, math.radians(150))
cd = bpy.data.cameras.new("c"); cam = bpy.data.objects.new("c", cd); sc.collection.objects.link(cam); sc.camera = cam
sc.frame_set(1)
def shot(n, loc, tgt, lens):
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
    sc.render.filepath = f"{OUT}/{PRE}_{n}.jpg"; bpy.ops.render.render(write_still=True)
shot("back34", (0.95, 1.35, 0.95), (0, 0, 0.62), 50)
shot("back", (0, 1.9, 0.62), (0, 0, 0.62), 55)
shot("front34", (1.45, -1.95, 0.95), (0, 0, 0.45), 50)
shot("shoulder", (0.75, -0.35, 0.95), (0.19, 0, 0.78), 50)
shot("hip", (0.55, -0.75, 0.2), (0.11, 0, 0.36), 50)
shot("foot", (0.5, -0.7, 0.35), (0.11, -0.03, 0.03), 50)
