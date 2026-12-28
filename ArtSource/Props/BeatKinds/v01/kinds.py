# blender -b --factory-startup -P kinds.py      ART-BEAT-PLACEHOLDERS-1: 20 test markers, one plain shape + one flat colour a kind. Writes fbx/K01..K20.fbx and kinds.json. Foot at z = 0, the shape goes on 0.5 m under it (K09 and K10, the wide ones, 2 m)
import bpy, bmesh, math, os, json; from mathutils import Vector as V, Matrix
H = os.path.dirname(os.path.abspath(__file__)); TAU = 2*math.pi
class S:
    """closed pieces, z up, foot at 0"""
    def __init__(s): s.b = bmesh.new()
    def add(s, rows, cap=True):
        """rows of points from the bottom up; one point = a tip"""
        b = s.b; R = [[b.verts.new(p) for p in r] for r in rows]
        for a, c in zip(R, R[1:]):
            n = max(len(a), len(c))
            for i in range(n):
                q = [a[i % len(a)], a[(i+1) % len(a)], c[(i+1) % len(c)], c[i % len(c)]]; f = [v for k, v in enumerate(q) if v not in q[:k]]
                b.faces.new(f)
        if cap:
            if len(R[0]) > 2: b.faces.new(R[0][::-1])
            if len(R[-1]) > 2: b.faces.new(R[-1])
    def turn(s, prof, n=12, at=(0, 0), k=0.): s.add([[(at[0]+r*math.cos(TAU*(i+k)/n), at[1]+r*math.sin(TAU*(i+k)/n), z) for i in range(n)] if r > 0 else [(*at, z)] for r, z in prof])
    def box(s, x0, x1, y0, y1, z0, z1): s.add([[(x0, y0, z), (x1, y0, z), (x1, y1, z), (x0, y1, z)] for z in (z0, z1)])
    def bar(s, a, c, r, n=6):
        a, c = V(a), V(c); d = (c-a).normalized(); u = d.orthogonal().normalized(); w = d.cross(u); s.add([[p+r*(math.cos(TAU*i/n)*u+math.sin(TAU*i/n)*w) for i in range(n)] for p in (a, c)])
def ball(r, z, n=7, cut=None): return [(0 if i in (0, n) else r*math.sin(math.pi*i/n), z-r*math.cos(math.pi*i/n)) for i in range(n+1)]
def k01(s): s.box(-.8, .8, -.8, .8, -.5, 1.6)
def k02(s): s.box(-.25, .25, -.25, .25, -.5, 2.)
def k03(s): s.turn([(.55, -.5), (.55, 1.5)], 14)
def k04(s): s.turn([(1.25, -.5), (0, 2.)], 14)
def k05(s):
    s.box(-1, 1, -1, 1, .95, 1.25)
    for x in (-1, .72):
        for y in (-1, .72): s.box(x, x+.28, y, y+.28, -.5, .95)
def k06(s): s.turn([(.95, -.5), (.95, .35), (.32, .35), (.32, 1.3), (.95, 1.3), (.95, 1.65)], 14)
def k07(s): s.box(-1, 1, -1, 1, -.5, .45)
def k08(s): s.box(-.2, .2, -.2, .2, -.5, 2.); s.box(-.95, .95, -.2, .2, 1., 1.4); s.box(-.2, .2, -.95, .95, 1., 1.4)
def k09(s): q = 0.; s.add([[(x*r, y*r, z) for x, y in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for r, z in ((3.6, -2.), (3.6, 1.3), (2.5, 1.3), (2.5, 2.7), (1.5, 2.7), (1.5, 4.1), (.7, 4.1), (.7, 5.5))])
def k10(s):                                                          # four legs, so it is an arch from every side
    for a in (0, 1):
        n = 9; R = []
        for i in range(n+1):
            t = math.pi*i/n; o, c = 3.5, 2.45; g = lambda r, h: (r*math.cos(t), h*math.sin(t)); p, q = g(o, 7.), g(c, 5.8); R.append([(p[0], -.55, p[1]), (p[0], .55, p[1]), (q[0], .55, q[1]), (q[0], -.55, q[1])])
        for sg, k in ((1, 0), (-1, -1)): r = [(x, y, -2.) for x, y, z in R[k]]; R = [r]+R if k == 0 else R+[r]
        if a: R = [[(-y, x, z) for x, y, z in r] for r in R]
        s.add(R)
def k11(s): s.turn(ball(1., .5, 8), 14)
def k12(s): s.turn([(.12, -.5), (.12, .35), (1.05, 1.75)], 14)
def k13(s): s.turn([(.3, -.5), (.24, 1.), (1.05, .85), (.85, 1.45), (.45, 1.75), (0, 1.85)], 14)
def k14(s):
    c = V((0, 0, .75))
    for d in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1), (.7, .7, .7), (-.7, .7, .7), (.7, -.7, .7), (-.7, -.7, .7)):
        d = V(d).normalized(); u = d.orthogonal().normalized(); w = d.cross(u); s.add([[c+.24*(math.cos(TAU*i/4)*u+math.sin(TAU*i/4)*w) for i in range(4)], [c+d*1.25]])
def k15(s):                                                          # two rings crossed, so it is a ring from every side
    n, m = 18, 6; b = s.b
    for a in (0, 1):
        G = [[b.verts.new((y, x, z) if a else (x, y, z)) for x, y, z in (((2.65+.6*math.cos(TAU*j/m))*math.cos(TAU*i/n), .6*math.sin(TAU*j/m), 2.75+(2.65+.6*math.cos(TAU*j/m))*math.sin(TAU*i/n)) for j in range(m))] for i in range(n)]
        for i in range(n):
            for j in range(m): b.faces.new((G[i][j], G[(i+1) % n][j], G[(i+1) % n][(j+1) % m], G[i][(j+1) % m]))
def k16(s): s.turn([(0, -.5), (2.7, 3.), (0, 6.5)], 4)
def k17(s): s.turn([(1.3, -.5), (0, 15.)], 5)
def k18(s): s.turn([(2.4, -.5), (.35, 5.4), (2.4, 11.)], 6)
def k19(s):
    s.turn([(.65, -.5), (.65, 6.)], 8)
    for i in range(3): a = TAU*i/3; s.bar((0, 0, 5.6), (3.4*math.cos(a), 3.4*math.sin(a), 12.6), .55)
def k20(s): s.turn([(.38, -.5), (.38, 8.3)], 8); s.turn(ball(2.2, 9.8, 8), 14)
# id: shape name, colour. The colours were picked by how they look 80 m off in the day fog: dark ones all turn into the same grey there
K = dict(K01=("box", "FF4600"), K02=("post", "00FFFF"), K03=("drum", "FFFF00"), K04=("cone", "FFBEFF"), K05=("table", "FFBE00"), K06=("reel", "004682"), K07=("slab", "8200BE"), K08=("cross", "00FF00"), K09=("steps", "4682FF"), K10=("arch", "46BEBE"),
         K11=("ball", "00BE46"), K12=("funnel", "FF00BE"), K13=("mushroom", "8200FF"), K14=("spikes", "00BEFF"), K15=("ring", "FF00FF"), K16=("diamond", "BE8200"), K17=("needle", "BE82FF"), K18=("hourglass", "BE4682"), K19=("fork", "BEFF82"), K20=("ball on a pole", "468200"))
SIZE = lambda k: "small" if k in ("K01", "K02", "K03", "K04", "K05", "K06", "K07", "K08", "K11", "K12", "K13", "K14") else "big" if k in ("K09", "K10", "K15", "K16") else "tall"
srgb = lambda h: [int(h[i:i+2], 16)/255 for i in (0, 2, 4)]; lin = lambda c: [x/12.92 if x <= .04045 else ((x+.055)/1.055)**2.4 for x in c]
def make(k):
    s = S(); globals()[k.lower()](s); bmesh.ops.recalc_face_normals(s.b, faces=s.b.faces); me = bpy.data.meshes.new(k); s.b.to_mesh(me); s.b.free(); return bpy.data.objects.new(k, me)
if __name__ == "__main__":
    J = {}; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete()
    for k, (n, h) in K.items():
        o = make(k); bpy.context.scene.collection.objects.link(o); m = bpy.data.materials.new("MK_"+k); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; c = (*srgb(h), 1); b.inputs["Base Color"].default_value = c; b.inputs["Roughness"].default_value = 1          # the plain screen colour on purpose: the game reads the file's number as a screen colour
        if SIZE(k) == "tall": b.inputs["Emission Color"].default_value = c; b.inputs["Emission Strength"].default_value = 1
        o.data.materials.append(m); bpy.ops.object.select_all(action="DESELECT"); o.select_set(True)
        bpy.ops.export_scene.fbx(filepath=f"{H}/fbx/{k}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
        q = [v.co for v in o.data.vertices]; o.data.calc_loop_triangles(); J[k] = dict(shape=n, colour="#"+h, emissive=SIZE(k) == "tall", made_by="people" if k <= "K10" else "nature", size=SIZE(k), height_m=round(max(v.z for v in q), 2), below_ground_m=round(-min(v.z for v in q), 2), width_m=round(max(max(v.x for v in q)-min(v.x for v in q), max(v.y for v in q)-min(v.y for v in q)), 2), triangles=len(o.data.loop_triangles)); print("KIND", k, J[k])
    json.dump(J, open(H+"/kinds.json", "w"), indent=1)
