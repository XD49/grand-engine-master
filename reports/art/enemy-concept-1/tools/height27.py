"""SHEPHERD-27: heights above the ground for Systems (guard wall 2.6 m): the head (hood + sensor cage top), the work light and the highest point, in the walk and planted.
  blender -b <play.blend> -P height27.py"""
import bpy
sc = bpy.context.scene; O = bpy.data.objects
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
M = [o for o in kids(O['Crane']) if o.type == 'MESH' and len(o.data.polygons)]
def zs(names):
    v = [(o.matrix_world @ v.co).z for o in M if o.name in names for v in o.data.vertices]; return min(v), max(v)
def span(fr, names):
    lo, hi = [], []
    for f in fr: sc.frame_set(f); a, b = zs(names); lo.append(a); hi.append(b)
    return min(lo), max(lo), min(hi), max(hi)
ALL = [o.name for o in M]; gz = None
for lab, fr in (('walk 402-570', range(402, 571, 3)), ('planted, drop loop 761-825', range(761, 826, 2)), ('planted, charge hold 905-935', range(905, 936, 2)), ('plant hit 711', [711])):
    for nm, names in (('hood (Plate_1_Hood)', ['Plate_1_Hood']), ('body cage (Cage)', ['Cage']), ('core', ['Core']), ('lamp head', ['Lamp_Head']), ('everything', ALL)):
        a, b, c, d = span(fr, names); print('HEIGHT %-28s %-22s bottom %.2f..%.2f  top %.2f..%.2f m' % (lab, nm, a, b, c, d))
sc.frame_set(402); print('HEIGHT ground: lowest point of the model at 402 = %.2f' % zs(ALL)[0])
