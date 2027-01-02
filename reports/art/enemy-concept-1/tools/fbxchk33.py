"""SHEPHERD-33: read the exported FBX back and compare with the .blend it came from.   blender -b <v15 play.blend> -P fbxchk33.py -- <v15 play.fbx>
Checks: object and triangle count, parents, world place of neck, body, staff and the seven brain parts on 12 frames, vertex colour and UV on the brain parts, materials, textures."""
import bpy, sys, math
sc = bpy.context.scene; O = bpy.data.objects; P = ['Brain', 'Brain_Fluid', 'Brain_Base', 'Brain_Glass', 'Brain_Cradle', 'Brain_Wires', 'Brain_WiresIn']
names = ['Neck_Mount', 'Neck_Root', 'Neck_1', 'Neck_2', 'Neck_3', 'Lamp_Yoke', 'Lamp_Head', 'Lamp_Lens', 'Body', 'Staff', 'Plate_1_Hood'] + P; ref = {}
for f in (402, 486, 640, 712, 811, 1160, 1250, 1412, 1570, 1640, 1760, 1840):
    sc.frame_set(f); bpy.context.view_layer.update(); ref[f] = {n: O[n].matrix_world.copy() for n in names}
tri = lambda o: sum(len(p.vertices) - 2 for p in o.data.polygons); t0 = {o.name: tri(o) for o in O if o.type == 'MESH'}; n0 = len(O)
bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=sys.argv[-1]); sc = bpy.context.scene; O = bpy.data.objects
t1 = {o.name: tri(o) for o in O if o.type == 'MESH'}
print('FBX objects', len(O), 'of', n0, '| meshes', len(t1), '| tris', sum(t1.values()), 'of', sum(t0.values()), '| per-object tris same:', t0 == t1)
worst = 0
for f, d in ref.items():
    sc.frame_set(f + 1); bpy.context.view_layer.update()
    for n, m in d.items():
        w = O[n].matrix_world; e = (w.translation - m.translation).length; a = math.degrees(w.to_quaternion().rotation_difference(m.to_quaternion()).angle); worst = max(worst, e, a / 100)
        if e > 0.01 or a > 0.5: print('DIFF', f, n, round(e, 3), round(a, 2))
print('FBX worst place error m / angle error /100 deg', round(worst, 4)); print('PARENTS', {n: O[n].parent.name for n in names if O[n].parent})
for n in P:
    o = O[n]; print('PART', n, 'tris', t1[n], 'local place', [round(x, 4) for x in o.matrix_local.translation], 'scale', [round(x, 3) for x in o.matrix_local.to_scale()], 'colour', [c.name for c in o.data.color_attributes], 'uv', [u.name for u in o.data.uv_layers], 'mat', [m.name for m in o.data.materials])
print('IMAGES', sorted(i.name for i in bpy.data.images))
