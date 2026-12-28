# blender -b --factory-startup -P side_render.py -- <out> [names]     study only: grey pictures of the pieces on their sides
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV); from render import *; import side; from mathutils import Vector as V3
LOOSE = {}
def noted(f):
    """remembers which faces the loose crates and the step plates are: orange in the pictures"""
    def g(s, *a, **k): n = len(s.F); r = f(s, *a, **k); LOOSE.setdefault(id(s), set()).update(range(n, len(s.F))); return r
    return g
pieces.crate, pieces.plate = noted(pieces.crate), noted(pieces.plate); OR = flat("loose", (.42, .17, .04)); G = flat("clay", (.21, .215, .22)); PLANE.hide_render = False
# pose: piece, roll, sink, outside camera, its aim, man outside (x, y), inside camera, its aim, man inside
P = {"mid_hole_down": ("Hauler_Mid", -90, .4, (-16, 13, 2.4), (-1, 1, 3.6), (-11.5, 2.6), (-8.6, 2.0, 1.7), (6, 2.4, 2.1), (-3.4, 2.9)),
     "mid_hole_up": ("Hauler_Mid", 90, .4, (-16, -13, 2.4), (-1, -1, 3.2), (-11.5, -2.6), (-8.6, -2.0, 1.7), (3, -2.4, 2.6), (-3.4, -2.9)),
     "nose_tear_down": ("Hauler_Nose", 90, .4, (12, -11, 2.2), (.8, -1, 2.3), (8.4, -3.0), (6.4, -2.0, 1.7), (-3, -2.6, 2.0), (2.4, -3.0)),
     "nose_tear_up": ("Hauler_Nose", -90, .4, (12, 11, 2.2), (.8, 1, 2.5), (8.4, 3.0), (6.4, 2.0, 1.7), (-3, 2.6, 2.2), (2.4, 3.0)),
     "tail_door_down": ("Hauler_Tail", 90, .4, (-13, -12, 2.4), (.5, -1.5, 3.6), (-8., -3.0), (-6.2, -2.0, 1.7), (3, -2.4, 2.1), (-.8, -3.0)),
     "tail_door_up": ("Hauler_Tail", -90, .4, (-13, 12, 2.4), (.5, 1.5, 2.9), (-8., 3.0), (-6.2, 2.0, 1.7), (3, 2.4, 2.1), (-.8, 3.0)),
     "slice_a": ("Hauler_HullSlice", 90, .4, (-6, -9, 2.0), (0, -1.5, 2.3), (-2.8, -4.4), None, None, None), "slice_b": ("Hauler_HullSlice", -90, .4, (-6, 9, 2.0), (0, 1.5, 2.3), (-2.8, 4.4), None, None, None)}
for k, (n, r, sk, oc, oa, mo, ic, ia, mi) in P.items():
    if A[1:] and k not in A[1:]: continue
    clear(); o = pieces.drawn(n, MT, sc.collection.objects.link); OBJ.append(o); [o.data.materials.__setitem__(i, G) for i in range(len(o.data.materials))]; o.data.materials.append(OR); [setattr(o.data.polygons[i], 'material_index', len(o.data.materials)-1) for i in LOOSE.get(id(pieces.make(n)[0]), ())]; o.matrix_world = side.turn(n, r, sk)
    man(*mo, .6); mi and man(*mi, 1.2); air("day"); look(oc, oa, 62); shoot(k+"_out", 1200, 675)
    if ic: look(ic, ia, 80); shoot(k+"_in", 1200, 675)
