"""SHEPHERD-25: look20.py (combo mode + hit rings), plus WALK=<m/s>: the machine really travels (walk clips carry no root motion), seen from its right with a post every metre, to compare two walks.
  RIGJSON=<json> FRAMES=402-570 CAM=side RES=1440,480 WALK=0.457 CYCLE=0|1 blender -b <blend> -P look25.py -- <outdir> <prefix>
Posts, ring and travel are render only."""
import bpy, os, sys, bmesh
HERE = os.path.dirname(os.path.abspath(__file__)); src = open(os.path.join(HERE, 'look20.py'), encoding='utf-8').read(); W = os.environ.get('WALK')
if W:
    W = float(W); Y0 = 3.0; mv = bpy.data.objects.new('walk_root', None); bpy.context.scene.collection.objects.link(mv); bpy.data.objects['Crane'].parent = mv; CY = int(os.environ.get('CYCLE', 0))
    def _go(sc, *a): (bpy.data.objects.get('Mover') or mv).location = (0, Y0 - W * ((sc.frame_current - 402) / 24.0 + CY * 7.0), 0)
    bpy.app.handlers.frame_change_pre.append(_go)
    m = bpy.data.materials.new('post'); m.use_nodes = True; m.node_tree.nodes['Principled BSDF'].inputs['Base Color'].default_value = (0.03, 0.03, 0.03, 1); bm = bmesh.new()
    for i in range(-6, 6):
        g = bmesh.ops.create_cube(bm, size=1.0)['verts']
        for v in g: v.co.x = v.co.x * 0.06 - 2.6; v.co.y = v.co.y * 0.06 + i; v.co.z = (v.co.z + 0.5) * (1.0 if i % 5 == 0 else 0.5)
    me = bpy.data.meshes.new('posts'); bm.to_mesh(me); bm.free(); me.materials.append(m); bpy.context.scene.collection.objects.link(bpy.data.objects.new('posts', me))
    src = src.replace("open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read()", "open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read().replace(\"elif CAMN == 'side': view(-90, 22.0, (0, -2.0, 3.6), 3.0, lens=30)\", \"elif CAMN == 'side': view(-90, 20.0, (0, -0.8, 3.5), 3.5, lens=30)\")")
    assert 'view(-90, 20.0' in src
for _n in [x for x in os.environ.get('HIDE', '').split(',') if x]: bpy.data.objects[_n].hide_render = True          # look10's combo mode does not apply HIDE itself
if os.environ.get('CAM') == 'charge':          # close on the weight through the charged drop, from the front right
    src = src.replace("open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read()", "open(os.path.join(HERE, 'look10.py'), encoding='utf-8').read().replace(\"elif CAMN == 'side': view(\", \"elif CAMN == 'charge': view(-55, 9.5, (0, -1.6, 3.6), 3.2, lens=35)\\n        elif CAMN == 'side': view(\")"); assert "CAMN == 'charge'" in src
exec(compile(src, 'look20.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look20.py')))
