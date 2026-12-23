# ART-KINDLING-1: a loose crumpled heap of twigs, bark curls and shavings. One mesh, one material each. Pivot on the ground (hand piece: in the fist).
#   blender -b --factory-startup -P kindling.py            exports Kindling_v01.fbx beside this file
import bpy, math, random, os
from mathutils import Vector as V
HERE = os.path.dirname(os.path.abspath(__file__))
class P:
    def __init__(s, seed): s.vs, s.F, s.uv, s.r = [], [], [], random.Random(seed)
    def face(s, pts, uvs): b = len(s.vs); s.vs += [tuple(p) for p in pts]; s.F.append(tuple(range(b, b+len(pts)))); s.uv.append(uvs)
    def strip(s, n, u, v): return (u, (n+.06+.88*v)/4)
    def twig(s, a, d, L, r, kink=.35, fork=False):                       # 3 sides, one bend, thin end a point: 10 triangles (a fork adds 3)
        R = s.r; d = d.normalized(); q = V((R.uniform(-1, 1), R.uniform(-1, 1), R.uniform(-.7, .5)))*kink; m = a+d*L*R.uniform(.4, .6); e = m+(d+q).normalized()*L*.5
        def ring(c, d, r): x = d.cross(V((.3, .2, 1))).normalized(); y = d.cross(x); return [c+(x*math.cos(t)+y*math.sin(t))*r for t in (0, 2.094, 4.189)]
        A, B = ring(a, d, r), ring(m, (d+q*.5).normalized(), r*.8); U = s.strip
        for i in range(3): j = (i+1) % 3; s.face((A[i], A[j], B[j], B[i]), [U(0, 0, i/3), U(0, 0, (i+1)/3), U(0, .5, (i+1)/3), U(0, .5, i/3)]); s.face((B[i], B[j], e), [U(0, .5, i/3), U(0, .5, (i+1)/3), U(0, 1, .5)])
        s.face((A[2], A[1], A[0]), [U(3, .1, .2), U(3, .2, .2), U(3, .15, .6)])
        if fork:
            f = m+(d-q*1.6+V((0, 0, .25))).normalized()*L*.34; C = ring(m, d, r*.55)
            for i in range(3): s.face((C[i], C[(i+1) % 3], f), [U(0, .5, 0), U(0, .5, 1), U(0, .9, .5)])
    def both(s, q, n0, n1, us): s.face(q, [s.strip(n0, u, v) for u, v in us]); s.face(q[::-1], [s.strip(n1, u, v) for u, v in us[::-1]])
    def curl(s, c, yaw, tilt, L, r, arc, n, n0, n1, twist=0.):           # a rolled strip: n flat pieces round an arc, both sides (4 triangles each)
        ax = V((math.cos(yaw)*math.cos(tilt), math.sin(yaw)*math.cos(tilt), math.sin(tilt))); x = ax.cross(V((0, 0, 1))).normalized(); y = x.cross(ax); st = -math.pi/2-arc/2+s.r.uniform(-.8, .8); g = []
        for i in range(n+1): t = st+arc*i/n; rr = r*(1-.25*i/n); o = c+(x*math.cos(t)+y*math.sin(t))*rr+ax*(twist*i/n); j = L*.24 if L > .1 else .006; g.append((o-ax*(L/2+s.r.uniform(-j, j)), o+ax*(L/2+s.r.uniform(-j, j))))
        for i in range(n): s.both([g[i][0], g[i][1], g[i+1][1], g[i+1][0]], n0, n1, [(0, i/n), (L*2.5, i/n), (L*2.5, (i+1)/n), (0, (i+1)/n)])
    def mound(s, rx, ry, h, n=7, c=(0, 0)):                              # the dark packed middle, so the heap has weight from far away
        R = s.r; a = []; b = []
        for i in range(n): t = i*math.tau/n; k = R.uniform(.8, 1.15); a.append(V((c[0]+rx*k*math.cos(t), c[1]+ry*k*math.sin(t), -.02))); k *= R.uniform(.5, .66); b.append(V((c[0]+rx*k*math.cos(t+.2), c[1]+ry*k*math.sin(t+.2), h*R.uniform(.6, .9))))
        top = V((c[0], c[1], h))
        for i in range(n): j = (i+1) % n; U = lambda u, v: s.strip(0, u, v); s.face((a[i], a[j], b[j], b[i]), [U(0, 0), U(.5, 0), U(.4, 1), U(.1, 1)]); s.face((b[i], b[j], top), [U(0, 0), U(.4, 0), U(.2, 1)])
    def tris(s): return sum(len(f)-2 for f in s.F)
def heap(seed, R, H, nt, nb, ns, mound):                                 # twigs lie across each other at every angle, low ones flat, high ones tipped
    p = P(seed); r = p.r; p.mound(*mound)
    for i in range(nt):
        k = i/(nt-1); yaw = i*2.4+r.uniform(-.5, .5); L = r.uniform(1.25, 1.95)*R; z = .012+k*H*.62; el = r.uniform(-.08, .12)+k*r.uniform(.0, .42)*(1 if i % 3 else -.5)
        d = V((math.cos(yaw)*math.cos(el), math.sin(yaw)*math.cos(el), math.sin(el))); off = V((-math.sin(yaw), math.cos(yaw), 0))*r.uniform(-.5, .5)*R*(1-.6*k); a = off-d*L*r.uniform(.38, .62)+V((0, 0, z)); a.z = max(a.z, .008); p.twig(a, d, L, r.uniform(.007, .0115), .5, i % 4 == 1)
    for i in range(nb): t = i*2.2+.6; q = r.uniform(.35, .75)*R; h = H*(1-q/R)*.9+.03; p.curl(V((q*math.cos(t), q*math.sin(t), h)), r.uniform(0, 6), r.uniform(-.3, .3), r.uniform(.13, .20), r.uniform(.022, .03), 3.6, 3, 1, 2)
    for i in range(ns): t = i*2.4+1.9; q = r.uniform(.25, .85)*R; h = max(.025, H*(1-q/R)*.75+.02); p.curl(V((q*math.cos(t), q*math.sin(t), h)), r.uniform(0, 6), r.uniform(-.5, .5), r.uniform(.022, .03), r.uniform(.026, .036), 7.2, 5, 3, 3, r.choice((-1, 1))*r.uniform(.07, .11))
    return p
def hand(seed):                                                          # one fistful: twigs bristle out of both sides of the fist (long way = X), curls caught between them
    p = P(seed); r = p.r
    for i in range(9):
        s = 1 if i % 2 else -1; d = V((s, r.uniform(-.8, .8), r.uniform(-.55, .7))); L = r.uniform(.2, .32); c = V((0, r.uniform(-.025, .025), r.uniform(-.025, .025))); p.twig(c-d.normalized()*L*.38, d, L, r.uniform(.008, .013), .5, i % 4 == 1)
    for c, y, t in ((V((.09, .02, .035)), .4, .3), (V((-.10, -.02, .02)), 2.6, -.2)): p.curl(c, y, t, .13, .024, 3.6, 3, 1, 2)
    for c, y in ((V((.10, -.02, .0)), 1.2), (V((-.05, .015, .03)), .3), (V((-.11, .02, .0)), 2.)): p.curl(c, y, .3, .024, .026, 7.2, 5, 3, 3, .08)
    return p
PIECES = dict(Kindling_HeapA=lambda: heap(11, .25, .19, 14, 3, 3, (.13, .11, .085, 6)), Kindling_HeapB=lambda: heap(23, .25, .17, 14, 3, 3, (.12, .13, .08, 6)), Kindling_Hand=lambda: hand(4))
def material():
    m = bpy.data.materials.get("Kindling") or bpy.data.materials.new("Kindling"); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; b.inputs["Roughness"].default_value = .95
    if not b.inputs["Base Color"].links: i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(HERE+"/Kindling_64.png"); t.links.new(i.outputs[0], b.inputs["Base Color"])
    return m
def build(name, m):
    p = PIECES[name](); me = bpy.data.meshes.new(name); me.from_pydata(p.vs, [], p.F); l = me.uv_layers.new(name="UVMap")
    for f, us in zip(me.polygons, p.uv):
        for i, u in zip(f.loop_indices, us): l.data[i].uv = u
    me.materials.append(m); o = bpy.data.objects.new(name, me); o["tris"] = p.tris(); return o
if __name__ == "__main__":
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); m = material(); out = HERE+"/Kindling_v01.fbx"
    for n in PIECES: o = build(n, m); bpy.context.scene.collection.objects.link(o); o.select_set(True); print("TRIS", n, o["tris"], "verts", len(o.data.vertices), [round(v, 3) for v in o.dimensions])
    bpy.ops.export_scene.fbx(filepath=out, use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False)
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.ops.import_scene.fbx(filepath=out)
    for o in bpy.data.objects: o.data.calc_loop_triangles(); print("BACK", o.name, len(o.data.loop_triangles), [round(v, 3) for v in o.dimensions], "uv", len(o.data.uv_layers), "mats", len(o.data.materials))
