"""SHEPHERD-26 clash check: every frame of every v12 clip, which parts cut through which. Triangle against triangle (BVH overlap), parts that sit on the same rigid parent are skipped.
  blender -b <model.blend> -P clash26.py -- <out.json> [step]
Counts crossing triangle pairs per frame for each pair (static part, moving part). Run it on v12 too: a pair that already crossed there by the same amount is an old joint overlap, not a new clash."""
import bpy, sys, json
from mathutils.bvhtree import BVHTree
out = sys.argv[sys.argv.index('--') + 1]; step = int((sys.argv[sys.argv.index('--') + 1:] + ['1', '1'])[1]); sc = bpy.context.scene; O = bpy.data.objects
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
M = [o for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons)]
def grp(o):          # the rigid group: the nearest ancestor (or itself) that has keys
    while o and not (o.animation_data and o.animation_data.action): o = o.parent
    return o.name if o else 'Crane'
G = {o.name: grp(o) for o in M}
for o in M: o.data.calc_loop_triangles()
T = {o.name: [tuple(t.vertices) for t in o.data.loop_triangles] for o in M}
WATCH = [n for n in G if n.startswith('Plate_') or n in ('Cage', 'HipShaft', 'Lamp_Head', 'Lamp_Lens', 'Drive_Pan', 'Censer', 'Core', 'Module_ArmDrive')]
pairs = [(a, b.name) for a in WATCH for b in M if b.name != a and G[a] != G[b.name] and not (b.name in WATCH and b.name < a)]
# a part and the part it hangs on always touch at the joint: still counted, the baseline takes them out
res = {}
for f in range(402, 1201, step):
    sc.frame_set(f); bpy.context.view_layer.update(); tr = {}
    for o in M: mw = o.matrix_world; tr[o.name] = BVHTree.FromPolygons([mw @ v.co for v in o.data.vertices], T[o.name])
    for a, b in pairs:
        n = len(tr[a].overlap(tr[b]))
        if n: res.setdefault(a + '|' + b, {})[f] = n
json.dump(dict(groups=G, res=res), open(out, 'w'))
print('CLASH26', len(res), 'pairs cross at some frame')
