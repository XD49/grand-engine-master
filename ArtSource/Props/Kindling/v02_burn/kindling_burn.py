# ART-KINDLING-2: the burning stages of the two kindling heaps. Same twigs, same places, same footprint as Kindling v01.
#   blender -b --factory-startup -P kindling_burn.py            exports KindlingBurn_v02.fbx beside this file
import bpy, math, random, os, sys
from mathutils import Vector as V
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE+"/../v01"); import kindling as K
TILE = dict(Lit=0, Half=1, Embers=2, Cold=3)
class Burn(K.P):
    def __init__(s, seed, stage): super().__init__(seed); s.g, s.n, s.q = stage, 0, random.Random(seed+100)
    def strip(s, n, u, v): u %= 1.0001; t = TILE[s.g]; return ((t+min(.99, max(.01, u)))/4, (n+.06+.88*v)/8)
    def bed(s, p): c = lambda x: min(.985, max(.015, .5+x*2)); return ((TILE[s.g]-1+c(p.x))/4, .5+c(p.y)/2)
    def stub(s, a, b, r, n=0):                                           # one straight burnt piece, 3 sides, both ends closed
        d = (b-a).normalized(); x = d.cross(V((.3, .2, 1))).normalized(); y = d.cross(x); g = lambda c, r: [c+(x*math.cos(t)+y*math.sin(t))*r for t in (0, 2.094, 4.189)]; A, B = g(a, r), g(b, r*.7); U = s.strip
        for i in range(3): j = (i+1) % 3; s.face((A[i], A[j], B[j], B[i]), [U(n, 0, i/3), U(n, 0, (i+1)/3), U(n, 1, (i+1)/3), U(n, 1, i/3)])
        s.face(A[::-1], [U(n, 0, .2), U(n, .04, .2), U(n, .02, .6)]); s.face(B, [U(n, .96, .2), U(n, 1, .2), U(n, .98, .6)])
    def twig(s, a, d, L, r, kink=.35, fork=False):
        mark = len(s.vs), len(s.F); super().twig(a, d, L, r, kink, fork); s.n += 1
        if s.g == "Lit": return
        pts = s.vs[mark[0]:]; ends = V(pts[0]).lerp(V(pts[1]), .5), V(pts[6]); del s.vs[mark[0]:], s.F[mark[1]:], s.uv[mark[1]:]     # the original is drawn first so the dice fall the same
        k = .52 if s.g == "Half" else .0; q = s.q; ends = list(ends)
        for i, e in enumerate(ends):
            if s.g != "Half" and (s.n+i) % 3: continue
            o = V(ends[1-i]); z = max(.010, e.z*k+.008); p = V((e.x, e.y, z)); m = V((o.x, o.y, max(.012, o.z*k+.008))); f = q.uniform(.30, .47) if s.g == "Half" else q.uniform(.12, .24); t = p.lerp(m, f); t.z = max(.012, t.z*.8+(.012 if s.g == "Half" else .006)); s.stub(p, t, r*(.92 if s.g == "Half" else .85))
    def curl(s, c, yaw, tilt, L, r, arc, n, n0, n1, twist=0.):
        mark = len(s.vs), len(s.F); super().curl(c, yaw, tilt, L, r*(.8 if s.g == "Lit" else 1), arc, n, n0, n1, twist)
        if s.g == "Lit": return
        del s.vs[mark[0]:], s.F[mark[1]:], s.uv[mark[1]:]
        if n0 == 1 or s.g == "Half": h = c.z*.45 if s.g == "Half" else .030; w = V((math.cos(yaw), math.sin(yaw), .15))*.035; p = V((c.x*.6, c.y*.6, h+.012)); s.stub(p-w, p+w, .014, 2)       # a coal where it lay
    def mound(s, rx, ry, h, n=7, c=(0, 0)):
        super().mound(rx, ry, h, n, c)
        if s.g == "Lit": return
        s.vs, s.F, s.uv = [], [], []; q = s.q; N = 11; half = s.g == "Half"; R0, rings = (.205, ((1, -.012), (.62, .034), (.28, .062))) if half else (.250, ((1, -.012), (.66, .020), (.30, .040)))
        g = [[V((R0*k*math.cos(i*math.tau/N+j*.2)*w, R0*k*math.sin(i*math.tau/N+j*.2)*w, z*(1 if j == 0 else q.uniform(.75, 1.25)))) for i, w in ((i, q.uniform(.88, 1.06)) for i in range(N))] for j, (k, z) in enumerate(rings)]; top = V((.01, 0, rings[-1][1]*1.1)); U = s.bed
        for j in range(2):
            for i in range(N): l = (i+1) % N; f = (g[j][i], g[j][l], g[j+1][l], g[j+1][i]); s.face(f, [U(p) for p in f])
        for i in range(N): f = (g[2][i], g[2][(i+1) % N], top); s.face(f, [U(p) for p in f])
def heap(seed, stage):
    keep = K.P; K.P = lambda sd: Burn(sd, stage)
    try: return K.heap(*(dict(A=(11, .25, .19, 14, 3, 3, (.13, .11, .085, 6)), B=(23, .25, .17, 14, 3, 3, (.12, .13, .08, 6)))[seed]))
    finally: K.P = keep
def material():
    m = bpy.data.materials.get("KindlingBurn") or bpy.data.materials.new("KindlingBurn"); m.use_nodes = True; t = m.node_tree; b = t.nodes["Principled BSDF"]; b.inputs["Roughness"].default_value = .95
    if not b.inputs["Base Color"].links:
        for f, s in (("", "Base Color"), ("_glow", "Emission Color")): i = t.nodes.new("ShaderNodeTexImage"); i.image = bpy.data.images.load(f"{HERE}/KindlingBurn{f}_256.png"); t.links.new(i.outputs[0], b.inputs[s])
        b.inputs["Emission Strength"].default_value = 2
    return m
def build(h, stage, m):
    p = heap(h, stage); me = bpy.data.meshes.new(f"KindlingBurn_{h}_{stage}"); me.from_pydata(p.vs, [], p.F); l = me.uv_layers.new(name="UVMap")
    for f, us in zip(me.polygons, p.uv):
        for i, u in zip(f.loop_indices, us): l.data[i].uv = u
    me.materials.append(m); o = bpy.data.objects.new(me.name, me); o["tris"] = p.tris(); return o
if __name__ == "__main__":
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); m = material(); out = HERE+"/KindlingBurn_v02.fbx"
    for h in "AB":
        f = K.build("Kindling_Heap"+h, m); print("FRESH", h, f["tris"], [round(v, 3) for v in f.dimensions])
        for g in TILE: o = build(h, g, m); bpy.context.scene.collection.objects.link(o); o.select_set(True); print("TRIS", o.name, o["tris"], [round(v, 3) for v in o.dimensions])
    bpy.ops.export_scene.fbx(filepath=out, use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); bpy.ops.import_scene.fbx(filepath=out)
    for o in bpy.data.objects: o.data.calc_loop_triangles(); print("BACK", o.name, len(o.data.loop_triangles), [round(v, 3) for v in o.dimensions], "uv", len(o.data.uv_layers), "mats", len(o.data.materials))
