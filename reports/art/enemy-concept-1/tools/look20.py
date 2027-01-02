"""SHEPHERD-20: look10.py mode combo + a RING drawn on the snow at every ground strike (render only, not in the model), so the size of the hit can be judged.
  RIGJSON=<crane_rig10 json> FRAMES=a-b CAM=player|side RES=w,h blender -b <v10.blend> -P look20.py -- <outdir> <prefix> [step]
Ring radius: the charged slam 5.7 m (the director's number). Call 3.0 m and pulse 2.0 m are MY placeholders, only to show something."""
import bpy, bmesh, sys, os, math, json
HERE = os.path.dirname(os.path.abspath(__file__)); J = json.load(open(os.environ['RIGJSON'])); K = J['combo']; argv = sys.argv[sys.argv.index('--') + 1:]
m = bpy.data.materials.new('ring'); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (0.02, 0.02, 0.025, 1); b.inputs['Roughness'].default_value = 1.0
for sw, rad in zip(K['swings'], (3.0, 2.0, K['swings'][2].get('ring_radius_m', 5.7))):
    bm = bmesh.new(); N = 48
    for i in range(N):
        a0, a1 = 2 * math.pi * i / N, 2 * math.pi * (i + 1) / N
        bm.faces.new([bm.verts.new((r * math.cos(a), r * math.sin(a), 0)) for r, a in ((0.965, a0), (1.0, a0), (1.0, a1), (0.965, a1))])
    me = bpy.data.meshes.new('ring'); bm.to_mesh(me); bm.free(); me.materials.append(m); o = bpy.data.objects.new('HitRing_' + sw['name'][:5], me); bpy.context.scene.collection.objects.link(o)
    L = sw['lands']; h = sw['hit_frame']
    for f, s, z in ((h - 1, 0.05, -3.0), (h, 0.25, 0.03), (h + 7, 1.0, 0.03), (h + 20, 1.0, 0.03), (h + 21, 1.0, -3.0)):
        o.location = (-L['right_of_root_m'], -L['forward_of_root_m'], z); o.scale = (rad * s, rad * s, 1); o.keyframe_insert('location', frame=f); o.keyframe_insert('scale', frame=f)
    o.location = (0, 0, -3.0); o.keyframe_insert('location', frame=0)
    for fc in o.animation_data.action.fcurves if hasattr(o.animation_data.action, 'fcurves') else []:
        for kp in fc.keyframe_points: kp.interpolation = 'LINEAR'
sys.argv = sys.argv[:sys.argv.index('--') + 1] + [argv[0], argv[1], 'combo'] + argv[2:]
exec(compile(open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read(), 'look10.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look10.py')))
