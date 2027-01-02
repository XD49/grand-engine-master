"""SHEPHERD-27: the work light as a hanging thing. For every frame and every pair of hook angles (rx = fore-aft swing, ry = sideways swing about the boom's own second pin, degrees, Euler order YXZ in the upper arm's space) count the lamp triangles (boom below its bracket, yoke, head, lens) that cross any other part. The simulation (lampsim27.py) reads this as its collision map.
  HOOKDX=0.25 RX=-60,150,3 RY=-42,42,3 FR=402,1200,1 blender -b <play.blend> -P lampmap27.py -- <out.json>
HOOKDX moves the hook point along the arm's X (+ = toward the body's centre line). ASCII=1 prints the maps."""
import bpy, sys, json, math, os
from mathutils import Matrix, Euler, Vector
from mathutils.bvhtree import BVHTree
out = sys.argv[sys.argv.index('--') + 1]; E = os.environ.get
DX = float(E('HOOKDX', '0')); DY = float(E('HOOKDY', '0')); DZ = float(E('HOOKDZ', '0')); GROW = float(E('GROW', '1.0'))
rng = lambda s: [float(s.split(',')[0]) + i * float(s.split(',')[2]) for i in range(int(round((float(s.split(',')[1]) - float(s.split(',')[0])) / float(s.split(',')[2]))) + 1)]
RX = rng(E('RX', '-60,150,3')); RY = rng(E('RY', '-42,42,3')); f0, f1, fs = [int(x) for x in E('FR', '402,1200,1').split(',')]
sc = bpy.context.scene; O = bpy.data.objects; C = O['Censer']
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
LG = ('Censer', 'Lamp_Head', 'Lamp_Lens'); M = [o for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons) and o.name not in LG]
for o in M: o.data.calc_loop_triangles()
T = {o.name: [tuple(t.vertices) for t in o.data.loop_triangles] for o in M}
sc.frame_set(402); bpy.context.view_layer.update(); ci = C.matrix_world.inverted(); ZC = float(E('ZCUT', '-0.25')); YOKE = float(E('YOKE', '50'))
def part(names):
    V, Tr = [], []
    for n in names:
        o = O[n]; me = o.data; me.calc_loop_triangles(); m = ci @ o.matrix_world; b = len(V); vs = [m @ v.co for v in me.vertices]; V += vs
        Tr += [tuple(b + i for i in t.vertices) for t in me.loop_triangles if n != 'Censer' or all(vs[i].z < ZC for i in t.vertices)]
    return V, Tr
BV, BT = part(('Censer',)); HV, HT = part(('Lamp_Head', 'Lamp_Lens')); HP = (ci @ O['Lamp_Head'].matrix_world).translation.copy()          # the head turns in its yoke about HP
HV = [HP + (v - HP) * GROW for v in HV]          # a slightly fatter head = a safety margin
LT = BT + [tuple(len(BV) + i for i in t) for t in HT]
loc = C.location + Vector((DX, DY, DZ)); res = {}; par_ = {}; vert_ = {}
for f in range(f0, f1 + 1, fs):
    sc.frame_set(f); bpy.context.view_layer.update(); vs, ts = [], []
    for o in M: mw = o.matrix_world; b = len(vs); vs += [mw @ v.co for v in o.data.vertices]; ts += [tuple(b + i for i in t) for t in T[o.name]]
    env = BVHTree.FromPolygons(vs, ts); par = C.matrix_world @ C.matrix_basis.inverted(); rows = []
    dv = par.to_3x3().inverted() @ Vector((0, 0, -1)); vert = math.degrees(math.atan2(dv.y, -dv.z)); par_[f] = [list(r) for r in par]; vert_[f] = vert          # vert = the rx at which the boom hangs straight down
    for ry in RY:
        row = []
        for rx in RX:
            m = par @ Matrix.LocRotScale(loc, Euler((math.radians(rx), math.radians(ry), 0), 'YXZ'), None)
            hm = Matrix.Translation(HP) @ Matrix.Rotation(-math.radians(max(-YOKE, min(YOKE, rx - vert))), 4, 'X') @ Matrix.Translation(-HP)          # the head hangs level in its yoke, as far as the yoke lets it
            row.append(len(BVHTree.FromPolygons([m @ v for v in BV] + [m @ (hm @ v) for v in HV], LT).overlap(env)))
        rows.append(row)
    res[f] = rows
    if E('ASCII'):
        print('MAP f%d  straight down at rx %.0f   (rows: ry %g..%g, cols: rx %g..%g)' % (f, vert, RY[0], RY[-1], RX[0], RX[-1]))
        for ry, row in zip(RY, rows): print('MAP %4.0f ' % ry + ''.join('|' if abs(rx - vert) < (RX[1] - RX[0]) / 2 and n == 0 else '.' if n == 0 else '#' if n > 9 else 'o' for rx, n in zip(RX, row)))
json.dump(dict(rx=RX, ry=RY, loc=list(loc), yoke=YOKE, hp=list(HP), par=par_, vert=vert_, res=res), open(out, 'w')); print('LAMPMAP done', len(res), 'frames')
