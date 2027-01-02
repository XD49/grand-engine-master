"""SHEPHERD-26b: where can the work light hang? For every frame 402..1200 and every swing offset (degrees about the Censer's own X, the only keyed channel), count triangles of the lamp (Lamp_Head, Lamp_Lens, Censer below its bracket) crossing any other part.
  blender -b <play.blend> -P lampfree26.py -- <out.json> [step_deg] [range_deg]"""
import bpy, sys, json, math
from mathutils import Matrix
from mathutils.bvhtree import BVHTree
ar = sys.argv[sys.argv.index('--') + 1:]; out = ar[0]; STEP = float(ar[1]) if len(ar) > 1 else 3.0; RNG = float(ar[2]) if len(ar) > 2 else 90.0
sc = bpy.context.scene; O = bpy.data.objects; C = O['Censer']
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
LG = ('Censer', 'Lamp_Head', 'Lamp_Lens'); M = [o for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons) and o.name not in LG]
for o in M: o.data.calc_loop_triangles()
T = {o.name: [tuple(t.vertices) for t in o.data.loop_triangles] for o in M}
sc.frame_set(402); bpy.context.view_layer.update(); ci = C.matrix_world.inverted(); LV, LT = [], []          # the lamp as one mesh in the Censer's space
for n in LG:
    o = O[n]; me = o.data; me.calc_loop_triangles(); m = ci @ o.matrix_world; b = len(LV); vs = [m @ v.co for v in me.vertices]; LV += vs
    LT += [tuple(b + i for i in t.vertices) for t in me.loop_triangles if n != 'Censer' or all(vs[i].z < -0.25 for i in t.vertices)]
import os
ABS = os.environ.get('ABS')          # ABS=lo,hi: the candidates are absolute boom angles (degrees, in the parent's space), not offsets from the v12 swing
offs = [i * STEP for i in range(int(-RNG / STEP), int(RNG / STEP) + 1)] if not ABS else [float(ABS.split(',')[0]) + i * STEP for i in range(int((float(ABS.split(',')[1]) - float(ABS.split(',')[0])) / STEP) + 1)]; res = {}; base = {}
for f in range(402, 1201):
    sc.frame_set(f); bpy.context.view_layer.update(); vs, ts = [], []
    for o in M: mw = o.matrix_world; b = len(vs); vs += [mw @ v.co for v in o.data.vertices]; ts += [tuple(b + i for i in t) for t in T[o.name]]
    env = BVHTree.FromPolygons(vs, ts); cw = C.matrix_world.copy(); row = []
    for d in offs:
        m = cw @ Matrix.Rotation(math.radians(d) - (C.rotation_euler.x if ABS else 0.0), 4, 'X'); row.append(len(BVHTree.FromPolygons([m @ v for v in LV], LT).overlap(env)))
    res[f] = row; base[f] = C.rotation_euler.x
json.dump(dict(abs=bool(ABS), offs=offs, res=res, base=base), open(out, 'w')); print('LAMPFREE done')
