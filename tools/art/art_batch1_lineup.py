# ART-1: batch 1 set line-up at true scale (Eevee). Loads the exported .blend collections? No: the FBXs, side by side on X, one render.
# blender -b --python art_batch1_lineup.py -- <out.png> <fbx>...
import bpy, sys, os, math
sys.path.append(os.path.dirname(os.path.abspath(__file__)))
from art_rigid_common import turntable
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; outp = os.path.abspath(a[0]); fbx = a[1:]
bpy.ops.wm.read_factory_settings(use_empty=True); x = 0.0
for f in fbx:
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=os.path.abspath(f)); new = [o for o in bpy.data.objects if o not in before]
    roots = [o for o in new if o.parent is None]; meshes = [o for o in new if o.type == 'MESH']
    bpy.context.view_layer.update()
    lo = min((o.matrix_world @ Vector(c)).x for o in meshes for c in o.bound_box); hi = max((o.matrix_world @ Vector(c)).x for o in meshes for c in o.bound_box)
    zmin = min((o.matrix_world @ Vector(c)).z for o in meshes for c in o.bound_box)
    for r in roots: r.location.x += x - lo; r.location.z -= zmin
    x += (hi - lo) + 0.35
    for m in meshes:
        for s in m.material_slots:
            if s.material and s.material.use_nodes:
                for n in s.material.node_tree.nodes:
                    if n.type == 'TEX_IMAGE': n.interpolation = 'Closest'
objs = [o for o in bpy.data.objects if o.type == 'MESH']
turntable(objs, outp[:-4], x, Vector((x / 2, 0, 0.6)), views=())   # sets light, ground, camera
sc = bpy.context.scene; cam = sc.camera; W = x - 0.35
sc.render.resolution_x, sc.render.resolution_y = 2400, 800
cam.data.type = 'ORTHO'; cam.data.ortho_scale = W + 0.6; e = math.radians(14)
cam.location = (W / 2, 20 * math.cos(e), 1.0 + 20 * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, math.pi)
sc.render.filepath = outp; bpy.ops.render.render(write_still=True)
