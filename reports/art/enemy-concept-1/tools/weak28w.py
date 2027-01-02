"""SHEPHERD-28w: the head weak place at 0.25 m, a mockup on the v13c play model (nothing exported). Adds marker parts to a COPY of the blend:
  WITH=disc  a 0.25 m round port on the nose of the bare head (child of Body)      WITH=frame  an outline round the whole bare head block, 0.5 x 0.8 m
  WITH=wall  the top edge of a 2.6 m wall 1.5 m in front of the body, the roller guard wall stand-in   (comma list)
  WITH=disc,wall blender -b <v13c play.blend> -P weak28w.py -- <out.blend>"""
import bpy, bmesh, sys, os, math
from mathutils import Vector, Matrix
OUT = sys.argv[sys.argv.index('--') + 1]; WITH = os.environ.get('WITH', 'disc,wall').split(','); sc = bpy.context.scene; O = bpy.data.objects; BD = O['Body']
C = Vector((0.0, -1.86, 3.66)); TILT = 10.0; R = 0.125                                    # world place on frame 790: the nose of the head block; the port looks forward and 10 degrees down, at the player
def mat(name, col, e):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = col; b.inputs['Emission Color'].default_value = col; b.inputs['Emission Strength'].default_value = e; return m
def obj(name, bm, m, parent=None):
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); me.materials.append(m); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.visible_shadow = False
    if parent: sc.frame_set(790); bpy.context.view_layer.update(); o.parent = parent; o.matrix_parent_inverse = parent.matrix_world.inverted()
    return o
def box(bm, lo, hi, M=Matrix()):
    vs = [bm.verts.new(M @ Vector((x, y, z))) for x in (lo[0], hi[0]) for y in (lo[1], hi[1]) for z in (lo[2], hi[2])]
    for q in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in q])
M = Matrix.Translation(C) @ Matrix.Rotation(math.radians(-TILT), 4, 'X')                  # local -Y = out of the port
if 'disc' in WITH:
    bm = bmesh.new(); n = 20; ring = [bm.verts.new(M @ Vector((R * math.cos(i * 2 * math.pi / n), -0.05, R * math.sin(i * 2 * math.pi / n)))) for i in range(n)]; bm.faces.new(ring); obj('Weak_Port', bm, mat('M_Weak_Port', (1.0, 0.16, 0.03, 1), 3.0), BD)
    bm = bmesh.new()                                                                      # the black collar the port sits in, 3 cm rim, standing 5 cm proud of the nose
    for i in range(n):
        a0, a1 = i * 2 * math.pi / n, (i + 1) * 2 * math.pi / n; q = [(R * math.cos(a), R * math.sin(a)) for a in (a0, a1)]; p = [((R + 0.03) * math.cos(a), (R + 0.03) * math.sin(a)) for a in (a0, a1)]
        vs = [bm.verts.new(M @ Vector(v)) for v in ((q[0][0], -0.06, q[0][1]), (q[1][0], -0.06, q[1][1]), (p[1][0], -0.06, p[1][1]), (p[0][0], -0.06, p[0][1]), (p[0][0], 0.12, p[0][1]), (p[1][0], 0.12, p[1][1]))]; bm.faces.new(vs[:4]); bm.faces.new((vs[3], vs[2], vs[5], vs[4]))
    obj('Weak_Collar', bm, bpy.data.materials['M_Crane_Frame'], BD)
if 'frame' in WITH:
    bm = bmesh.new(); x0, x1, z0, z1, y, t = -0.25, 0.25, 3.32, 4.12, -1.90, 0.02
    for lo, hi in (((x0, y, z0), (x1, y + t, z0 + t)), ((x0, y, z1 - t), (x1, y + t, z1)), ((x0, y, z0), (x0 + t, y + t, z1)), ((x1 - t, y, z0), (x1, y + t, z1))): box(bm, lo, hi)
    obj('Weak_Frame', bm, mat('M_Weak_Frame', (1.0, 0.16, 0.03, 1), 3.0), BD)
if 'wall' in WITH:
    bm = bmesh.new(); box(bm, (-4.0, -3.26, 2.52), (4.0, -3.2, 2.6))                     # only its top edge and two end posts, so the machine behind stays in view
    for x in (-4.0, 3.94): box(bm, (x, -3.26, 0), (x + 0.06, -3.2, 2.6))
    obj('Guard_Wall', bm, mat('M_Wall_Line', (0.05, 0.25, 0.9, 1), 1.5))
bpy.ops.wm.save_as_mainfile(filepath=OUT); print('SAVED', OUT)
