"""SHEPHERD-26b: how much of each weak point shows with its plates on, from 8 sides at the player's eye height (1.65 m, 10 m away), at one frame. The same count as armour24h.py's COVERJSON, on any play model file.
  blender -b <blend> -P cover26.py -- [frame]      prints percent seen: front, front-left ... (45 degree steps; 180 = from behind)"""
import bpy, sys, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
ar = sys.argv[sys.argv.index('--') + 1:]; bpy.context.scene.frame_set(int(ar[0]) if ar else 402); bpy.context.view_layer.update(); O = bpy.data.objects
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
MESH = [o.name for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons)]
def tris_of(names):
    vs, ps = [], []
    for n in names:
        o = O[n]; me = o.data; me.calc_loop_triangles(); b = len(vs); vs += [o.matrix_world @ v.co for v in me.vertices]; ps += [tuple(b + i for i in t.vertices) for t in me.loop_triangles]
    return vs, ps
for w in ('Module_ArmDrive', 'Module_WalkDrive', 'Core'):
    wv, wp = tris_of([w]); selfT = BVHTree.FromPolygons(wv, wp); ov, op = tris_of([n for n in MESH if n != w]); oth = BVHTree.FromPolygons(ov, op); row = []
    for k in range(8):
        az = math.radians(k * 45); eye = Vector((10 * math.sin(az), -10 * math.cos(az), 1.65)); seen = tot = 0.0
        for p in wp:
            a, b, c = [wv[i] for i in p]; nrm = (b - a).cross(c - a); A_ = nrm.length / 2
            if A_ < 1e-9: continue
            nrm.normalize()
            for q_ in ((a + b + c) / 3, (4 * a + b + c) / 6, (a + 4 * b + c) / 6, (a + b + 4 * c) / 6):
                d = q_ - eye; L = d.length; d.normalize(); cs = -nrm.dot(d)
                if cs <= 0 or selfT.ray_cast(eye, d, L - 0.004)[0] is not None: continue
                tot += A_ * cs / 4
                if oth.ray_cast(eye, d, L - 0.004)[0] is None: seen += A_ * cs / 4
        row.append(round(100 * seen / tot, 1) if tot else 0.0)
    print('COVER26', w, row)
