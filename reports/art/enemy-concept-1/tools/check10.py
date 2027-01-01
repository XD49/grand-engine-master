"""SHEPHERD-10: read an exported Crane FBX back and print every object's world position on some frames, and the pivots, as json.
  blender -b -P check10.py -- <fbx> <out.json>"""
import bpy, sys, json
a = sys.argv[sys.argv.index('--') + 1:]
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=a[0], anim_offset=0.0)
out = {'n': len(bpy.data.objects), 'tris': sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in bpy.data.objects if o.type == 'MESH'), 'frames': {}, 'images': [i.name for i in bpy.data.images],
       'parent': {o.name: (o.parent.name if o.parent else None) for o in bpy.data.objects}}
out['end'] = int(max(k.co[0] for o in bpy.data.objects if o.animation_data and o.animation_data.action for fc in (o.animation_data.action.fcurves if hasattr(o.animation_data.action, 'fcurves') else [c for l in o.animation_data.action.layers for st in l.strips for cb in st.channelbags for c in cb.fcurves]) for k in fc.keyframe_points))
for f in (0, 12, 30, 41, 80, 127, 130, 154, 180, 202, 215, 228) + ((230, 242, 272, 284, 314) if out['end'] > 229 else ()):   # 230 to 314 = WalkHeavy, v02 only
    bpy.context.scene.frame_set(f); out['frames'][f] = {o.name: [round(x, 4) for x in o.matrix_world.translation] + [round(x, 4) for x in o.matrix_world.to_euler()] for o in bpy.data.objects}
json.dump(out, open(a[1], 'w'))
