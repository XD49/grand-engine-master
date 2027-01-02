"""SHEPHERD-21b: how much of each weak point a player can see, from 8 directions at eye height (1.65 m, from 10 m), plates on and with its own plate shot off.
  OPT=before|after blender -b <v10.blend> -P cover21.py -- <out.json>
Method: points spread over the weak point's surface; a ray from the eye to each; seen = nothing else is in the way. Share = seen area / the area that faces the eye.
hidden = under 2 %, seam only = under 12 %, exposed = more."""
import bpy, sys, os, math, json
from mathutils import Vector
from mathutils.bvhtree import BVHTree
HERE = os.path.dirname(os.path.abspath(__file__)); os.environ['NOLOOK'] = '1'; OUT = sys.argv[sys.argv.index('--') + 1]
exec(compile(open(os.path.join(HERE, 'armour21.py'), encoding='utf-8').read(), 'armour21.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'armour21.py')))
bpy.context.scene.frame_set(int(os.environ.get('FRAME', 0))); bpy.context.view_layer.update(); O = bpy.data.objects
WEAK = dict(Core=['Plate_2_BodyFront', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_5_FlankLeft'], Module_ArmDrive=['Plate_6_ShoulderGuard'], Module_WalkDrive=['Plate_7_HipGuardLeft'])
def tris_of(names):
    vs, ps = [], []
    for n in names:
        o = O[n]; me = o.data; me.calc_loop_triangles(); b = len(vs); vs += [o.matrix_world @ v.co for v in me.vertices]; ps += [tuple(b + i for i in t.vertices) for t in me.loop_triangles]
    return vs, ps
MESH = [o.name for o in O if o.type == 'MESH']; res = {}
for n_ in ('Module_WalkDrive', 'Module_ArmDrive', 'Thigh_L', 'Thigh_R', 'UpperArm', 'Hip', 'Pelvis', 'Body'):
    if n_ in O and O[n_].type == 'MESH': c_ = [O[n_].matrix_world @ Vector(b) for b in O[n_].bound_box]; print('BB', n_, [round(min(c[i] for c in c_), 2) for i in range(3)], [round(max(c[i] for c in c_), 2) for i in range(3)])
for w, plates in WEAK.items():
    wv, wp = tris_of([w]); selfT = BVHTree.FromPolygons(wv, wp); res[w] = {}
    for tag, off in (('plates_on', []), ('plate_off', plates)):
        ov, op = tris_of([n for n in MESH if n != w and n not in off]); oth = BVHTree.FromPolygons(ov, op); row = []; PTS = []
        for k in range(8):
            az = math.radians(k * 45); eye = Vector((10 * math.sin(az), -10 * math.cos(az), 1.65)); seen = tot = 0.0; PTS = []
            for p in wp:
                a, b, c = [wv[i] for i in p]; nrm = (b - a).cross(c - a); ar = nrm.length / 2
                if ar < 1e-9: continue
                nrm.normalize()
                for q in ((a + b + c) / 3, (4 * a + b + c) / 6, (a + 4 * b + c) / 6, (a + b + 4 * c) / 6):
                    d = q - eye; L = d.length; d.normalize(); cs = -nrm.dot(d)
                    if cs <= 0: continue
                    if selfT.ray_cast(eye, d, L - 0.004)[0] is not None: continue
                    tot += ar * cs / 4
                    if oth.ray_cast(eye, d, L - 0.004)[0] is None: seen += ar * cs / 4
                    if oth.ray_cast(eye, d, L - 0.004)[0] is None and tag == 'plates_on': PTS.append(q)
            if os.environ.get('DIAG') and tag == 'plates_on' and PTS: print('DIAG', w, k, 'n', len(PTS), 'min', [round(min(p[i] for p in PTS), 2) for i in range(3)], 'max', [round(max(p[i] for p in PTS), 2) for i in range(3)], 'mean', [round(sum(p[i] for p in PTS) / len(PTS), 2) for i in range(3)])
            row.append(round(100 * seen / tot, 1) if tot else 0.0)
        res[w][tag] = row
    print('COVER', os.environ.get('OPT'), w, res[w])
json.dump(res, open(OUT, 'w'), indent=1)
