"""SHEPHERD-28 check: the lamp parts against every other part on every frame, then how far the lamp head can turn when locked.
  blender -b <A or B .blend from lamp28.py> -P check28.py -- <out.json>"""
import bpy, sys, json, math
from mathutils.bvhtree import BVHTree
out = sys.argv[sys.argv.index('--') + 1]; sc = bpy.context.scene; O = bpy.data.objects
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
M = [o for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons)]
LAMP = [o for o in M if o.name in ('Censer', 'Lamp_Yoke', 'Lamp_Head', 'Lamp_Lens', 'Lamp_Strut', 'Lamp_StrutCollar', 'Lamp_CatchCollar')]; REST = [o for o in M if o not in LAMP]
OK = {('Censer', 'UpperArm'), ('Lamp_Yoke', 'Censer'), ('Lamp_Head', 'Lamp_Yoke'), ('Lamp_Lens', 'Lamp_Head'), ('Lamp_Strut', 'Lamp_LockShelf'), ('Lamp_CatchCollar', 'Lamp_Catch'), ('Censer', 'Lamp_Catch')}
def bvh(o):
    m = o.matrix_world; return BVHTree.FromPolygons([m @ v.co for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons])
def cross(As, Bs):
    r = {}; tb = {b.name: bvh(b) for b in Bs}
    for a in As:
        ta = bvh(a)
        for b in Bs:
            n = len(ta.overlap(tb[b.name]))
            if n: r[(a.name, b.name)] = n
    return r
FIX = [o for o in M if o.name in ('Lamp_LockShelf', 'Lamp_Catch', 'Lamp_CatchPost')]; BODY = [o for o in REST if o not in FIX]; OK |= {('Lamp_LockShelf', 'Forearm'), ('Lamp_CatchPost', 'Body'), ('Lamp_Catch', 'Lamp_CatchPost')}
WIN = (('walk', 402, 711), ('swing up', 712, 742), ('locked', 743, 1054), ('unlock', 1055, 1085), ('pull-out end', 1086, 1200)); res = {}
for f in range(402, 1201):
    sc.frame_set(f); bpy.context.view_layer.update(); w = [n for n, a, b in WIN if a <= f <= b][0]
    for k, n in list(cross(LAMP, REST).items()) + list(cross(FIX, BODY + [o for o in FIX if o.name == 'Lamp_CatchPost']).items()):
        e = res.setdefault('%s | %s|%s' % (w, *k), [0, 0, f, f]); e[0] += 1; e[1] = max(e[1], n); e[3] = f
for k in sorted(res): print('CHK', k, 'frames %d max %d  first %d last %d' % tuple(res[k]), '(joint)' if tuple(k.split(' | ')[1].split('|')) in OK else '')
YK = O['Lamp_Yoke']; HD = O['Lamp_Head']; HEADP = [O['Lamp_Yoke'], O['Lamp_Head'], O['Lamp_Lens']]; OTH = [o for o in M if o not in HEADP]; lim = {}
for f in (790, 811, 904, 957):
    sc.frame_set(f); bpy.context.view_layer.update(); p0 = YK.rotation_euler.z; t0 = HD.rotation_euler.x; base = cross(HEADP, OTH); pans = {}; tilts = {}
    for dp in range(-180, 181, 10):
        YK.rotation_euler.z = p0 + math.radians(dp); bpy.context.view_layer.update(); c = {k: n for k, n in cross(HEADP, OTH).items() if n > base.get(k, 0)}; pans[dp] = ['%s|%s %d' % (*k, n) for k, n in c.items()]
    YK.rotation_euler.z = p0
    for tl in range(-90, 91, 5):
        HD.rotation_euler.x = math.radians(tl); bpy.context.view_layer.update(); c = cross([O['Lamp_Head'], O['Lamp_Lens']], [o for o in M if o.name not in ('Lamp_Head', 'Lamp_Lens')]); tilts[tl] = ['%s|%s %d' % (*k, n) for k, n in c.items()]
    lim[f] = dict(aim_pan=round(math.degrees(p0), 1), aim_tilt=round(math.degrees(t0), 1), pan=pans, tilt=tilts)
    print('LIM f%d aim pan %.0f tilt %.0f | pan offsets that cross:' % (f, math.degrees(p0), math.degrees(t0)), {k: v for k, v in pans.items() if v}); print('LIM f%d tilt:' % f, {k: v for k, v in tilts.items()})
json.dump(dict(clash={k: v for k, v in res.items()}, limits=lim), open(out, 'w'), indent=1)
