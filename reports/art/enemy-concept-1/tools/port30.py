"""SHEPHERD-30: is the 0.25 m head port (SHEPHERD-28w: on the nose of the bare head) hidden by the neck or the lamp? 8 sides at 10 m plus the close player's eye; 61 points on the port.
  blender -b <pose.blend> -P port30.py -- 790 811 904 957"""
import bpy, sys, math
from mathutils import Vector
fr = [int(x) for x in sys.argv[sys.argv.index('--') + 1:]]; sc = bpy.context.scene; O = bpy.data.objects; BD = O['Body']
for n in ('Plate_1_Hood', 'Lamp_Cone'):
    if n in O: O[n].hide_viewport = True; O[n].hide_set(True)
sc.frame_set(790); bpy.context.view_layer.update(); CL = BD.matrix_world.inverted() @ Vector((0.0, -1.91, 3.66)); AX = BD.matrix_world.inverted().to_3x3() @ Vector((1, 0, 0)); UP = BD.matrix_world.inverted().to_3x3() @ Vector((0, -math.sin(math.radians(10)), math.cos(math.radians(10))))
pts = [(0, 0)] + [(0.125 * k / 4 * math.cos(a * math.pi / 7.5), 0.125 * k / 4 * math.sin(a * math.pi / 7.5)) for k in range(1, 5) for a in range(15)]
for f in fr:
    sc.frame_set(f); bpy.context.view_layer.update(); dg = bpy.context.evaluated_depsgraph_get(); mw = BD.matrix_world; c = mw @ CL; ax = mw.to_3x3() @ AX; up = mw.to_3x3() @ UP; nrm = ax.cross(up); out = []
    eyes = [('%d' % az, Vector((c.x + 10 * math.sin(math.radians(az)), c.y - 10 * math.cos(math.radians(az)), 1.65))) for az in range(0, 360, 45)] + [('close', Vector((0, -4.8, 1.65)))]
    for nm, e in eyes:
        facing = (e - c).normalized().dot(nrm if nrm.y < 0 else -nrm); neck = other = 0
        for u, v in pts:
            p = c + ax * u + up * v; d = p - e; r = sc.ray_cast(dg, e, d.normalized(), distance=d.length - 0.02)
            if r[0]:
                if r[4].name.startswith(('Neck_', 'Lamp_')): neck += 1
                else: other += 1
        out.append('%s:%s neck %d%% body %d%%' % (nm, 'faces' if facing > 0.17 else 'edge-on/behind', round(100 * neck / len(pts)), round(100 * other / len(pts))))
    print('PORT', f, ' | '.join(out))
