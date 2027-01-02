"""SHEPHERD-28: does the raised lamp hide the core or the head? Percent of each target seen from 8 sides (player's eye 1.65 m, 10 m away), with the lamp parts and with them taken away, on several frames.
  blender -b <lamp28 .blend> -P cover28.py -- 790 811 904 957      prints: target, frame, seen with lamp, seen without lamp (front, front-left ... 45 degree steps)"""
import bpy, sys, math
from mathutils import Vector
from mathutils.bvhtree import BVHTree
ar = [int(x) for x in sys.argv[sys.argv.index('--') + 1:]] or [790]; O = bpy.data.objects
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
MESH = [o.name for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons)]; LAMP = [n for n in MESH if n == 'Censer' or n.startswith('Lamp_')]; print('COVER28 lamp parts', LAMP, 'targets', [n for n in MESH if 'Head' in n or 'Hood' in n or n == 'Core'])
def tris_of(names):
    vs, ps = [], []
    for n in names:
        o = O[n]; me = o.data; me.calc_loop_triangles(); b = len(vs); vs += [o.matrix_world @ v.co for v in me.vertices]; ps += [tuple(b + i for i in t.vertices) for t in me.loop_triangles]
    return vs, ps
def seen_pct(w, others):
    wv, wp = tris_of([w]); selfT = BVHTree.FromPolygons(wv, wp); ov, op = tris_of(others); oth = BVHTree.FromPolygons(ov, op); row = []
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
    return row
for f in ar:
    bpy.context.scene.frame_set(f); bpy.context.view_layer.update()
    for w in [n for n in MESH if n in ('Core', 'Plate_1_Hood', 'Head')]:
        a = seen_pct(w, [n for n in MESH if n != w]); b = seen_pct(w, [n for n in MESH if n != w and n not in LAMP]); print('COVER28', w, f, 'with lamp', a, 'without', b, 'lost', [round(y - x, 1) for x, y in zip(a, b)])
