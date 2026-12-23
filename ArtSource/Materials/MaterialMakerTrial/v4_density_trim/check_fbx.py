# reads the exported files back: names, sizes, triangles, materials
import bpy, sys, glob, os
for f in sorted(glob.glob(os.path.join(os.path.dirname(os.path.abspath(__file__)), "models", "*.fbx"))):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=f)
    for o in sorted(bpy.data.objects, key=lambda o: o.name): bpy.context.view_layer.update(); o.data.calc_loop_triangles(); print("BACK", os.path.basename(f), o.name, len(o.data.loop_triangles), [round(v, 2) for v in o.dimensions], [round(v, 2) for v in o.location], [m.name for m in o.data.materials], len(o.data.uv_layers))
