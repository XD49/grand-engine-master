# MOB-MESH-1b: flat silhouette masks (orthographic, front + side) so two versions can be overlaid in the same frame.
# usage: blender -b <rig.blend> --python sil15.py -- <outdir> [frame]
import bpy, sys, os, math
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; OUT = A[0]; FR = int(A[1]) if len(A) > 1 else 1
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects; sc.frame_set(FR)
for o in list(OB):
    if o.type in ("LIGHT", "CAMERA"): bpy.data.objects.remove(o)
    elif o.type == "MESH" and o.name in ("stick", "snow"): o.hide_render = True
m = bpy.data.materials.new("blk"); m.use_nodes = True; nt = m.node_tree; nt.nodes.clear()
e = nt.nodes.new("ShaderNodeEmission"); e.inputs[0].default_value = (0, 0, 0, 1); out = nt.nodes.new("ShaderNodeOutputMaterial"); nt.links.new(e.outputs[0], out.inputs[0])
for o in OB:
    if o.type == "MESH":
        for i in range(len(o.data.materials)): o.data.materials[i] = m
        if not o.data.materials: o.data.materials.append(m)
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 8; sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (1, 1, 1, 1)
sc.render.image_settings.file_format = "PNG"; sc.render.resolution_x, sc.render.resolution_y = 900, 1300
cd = bpy.data.cameras.new("c"); cd.type = "ORTHO"; cd.ortho_scale = 1.15; cam = bpy.data.objects.new("c", cd); sc.collection.objects.link(cam); sc.camera = cam
T = Vector((0, 0, 0.5))
for n, d in (("front", (0, -1, 0)), ("side", (1, 0, 0)), ("back", (0, 1, 0))):
    d = Vector(d); cam.location = T + d * 3; cam.rotation_euler = (-d).to_track_quat("-Z", "Y").to_euler()
    sc.render.filepath = f"{OUT}/sil_{n}.png"; bpy.ops.render.render(write_still=True); print("SIL", n)
