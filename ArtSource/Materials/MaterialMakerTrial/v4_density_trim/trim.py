# ART-MM-4 part B: the trim pieces, built from numbers. Metres; x = along the wall, y = across, z = up; origin = the middle of the cell's foot, as GridWall. Strips are 0.5 m long, from the middle of the cell (x = 0) to its edge (x = 0.5), exactly like the game's "arm"; turn them with the arm.
# Export:  blender -b --factory-startup -P trim.py -- <folder>     (one FBX per tier; every piece is its own object at the origin)
import bpy, math, random
from mathutils import Vector as V
H, P = .1875, .25                                                      # half thickness of an arm, half width of a pole
STRIP, PLAIN, SPLIT, ROPE, END = (0., .2), (.2, .5), (.35, .5), (.2, .35), (.5, 1.)
class Piece:
    def __init__(s, seed=1, up=0.): s.vs, s.F, s.uv, s.mi, s.sm, s.r, s.up = [], [], [], [], [], random.Random(seed), up
    def face(s, pts, uv, inside, mi=0, smooth=False):                  # always turned away from "inside"
        pts = [V(p) for p in pts]; n = (pts[1]-pts[0]).cross(pts[2]-pts[0]); c = sum(pts, V())/len(pts)
        if n.dot(c-V(inside)) < 0: pts, uv = pts[::-1], uv[::-1]
        i = len(s.vs); s.vs += [tuple(p) for p in pts]; s.F.append(tuple(range(i, i+len(pts)))); s.uv.append([(u/2, (v+s.up)/2) for u, v in uv]); s.mi.append(mi); s.sm.append(smooth)
    def sweep(s, prof, xs, inside, off=lambda k: (0, 0), smooth=False, mi=0):   # prof = [(y, z), (y, z), (band v0, v1)] one per strip of faces; xs = places along x
        for (y0, z0), (y1, z1), (v0, v1) in prof:
            for k in range(len(xs)-1): (a, b), (c, d) = off(k), off(k+1); s.face([(xs[k], y0+a, z0+b), (xs[k+1], y0+c, z0+d), (xs[k+1], y1+c, z1+d), (xs[k], y1+a, z1+b)], [(xs[k], v0), (xs[k+1], v0), (xs[k+1], v1), (xs[k], v1)], (.25, *inside), mi, smooth)
    def both(s, f): f(1); f(-1)
    def block(s, x0, x1, y0, y1, z0, z1, top=0., wob=.008, skip="", tx=.008, u=0., band=(.0, .5), inside=None):   # a rough stone: eight corners moved a little, top edge drawn in by "top"
        j = lambda: s.r.uniform(-wob, wob); B = [V((x+j(), y+j(), z0+j())) for x, y in ((x0, y0), (x1, y0), (x1, y1), (x0, y1))]; T = [V((x+j(), y+j(), z1+j())) for x, y in ((x0+tx, y0+top), (x1-tx, y0+top), (x1-tx, y1-top), (x0+tx, y1-top))]; c = sum(B+T, V())/8; h = min(z1-z0, .5)
        for i, n in enumerate("fRbL"):
            if n not in skip: q = (i+1) % 4; L = (B[q]-B[i]).length; w = u+i*.27; s.face([B[i], B[q], T[q], T[i]], [(w, 0), (w+L, 0), (w+L, min(.29, h)), (w, min(.29, h))], c)
        for n, R in (("t", T), ("d", B)):
            if n not in skip: s.face(R, [(p.x+u, .3+(p.y-y0)) for p in R], c)
    def cap(s, r0, r1, r2, z0, z1, z2, under=True, wob=0., uv=lambda a, b: (a+.25, b+.75)):   # square cap: a straight edge, a slope, a flat top
        j = lambda: s.r.uniform(-wob, wob); ring = lambda r, z: [V((a*r+j(), b*r+j(), z+j())) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; A, B, C = ring(r0, z0), ring(r0 if not wob else r0-.01, z1), ring(r1, z2); c = (0, 0, (z0+z1)/2)
        for i in range(4): q = (i+1) % 4; s.face([A[i], A[q], B[q], B[i]], [(i*.5, .02), (i*.5+2*r0, .02), (i*.5+2*r0, .02+z1-z0), (i*.5, .02+z1-z0)], c); s.face([B[i], B[q], C[q], C[i]], [(i*.5, .22), (i*.5+2*r0, .22), (i*.5+2*r0-.05, .3), (i*.5+.05, .3)], c)
        if r2: s.face(C, [uv(p.x*.25/r1, p.y*.25/r1) for p in C], c)
        if under: I = ring(r2 or P, z0); [s.face([A[i], A[(i+1) % 4], I[(i+1) % 4], I[i]], [(i*.5, .24), (i*.5+.5, .24), (i*.5+.5, .29), (i*.5, .29)], (0, 0, z1)) for i in range(4)]
def tube(s, r, z0, z1, n, v, out=0., mi=0, r1=None, once=False):       # a ring of faces round a post
    r1 = r if r1 is None else r1
    for i in range(n):
        a, b = i*2*math.pi/n, (i+1)*2*math.pi/n; q = [(r*math.cos(a), r*math.sin(a), z0), (r*math.cos(b), r*math.sin(b), z0), (r1*math.cos(b), r1*math.sin(b), z1), (r1*math.cos(a), r1*math.sin(a), z1)]; u0, u1 = (i*2/n, (i+1)*2/n) if once else (a*r, b*r); s.face(q, [(u0, v[0]), (u1, v[0]), (u1, v[1]), (u0, v[1])], (0, 0, (z0+z1)/2), mi, True)
def steel():
    D = {}
    p = D["Steel_Cap"] = Piece(); a, b = H+.04, H+.0725
    def f(k): p.sweep([((k*H, .84), (k*a, .84), (.3, .34)), ((k*a, .84), (k*a, .965), (.035, .16)), ((k*a, .965), (k*b, .965), (.3, .34)), ((k*b, .965), (k*b, 1.), (.44, .48)), ((k*b, 1.), (0, 1.), (.22, .48))], (0, .5), (0, .92))
    p.both(f)
    p = D["Steel_Belt"] = Piece(up=1.); p.both(lambda k: p.sweep([((k*H, .845), (k*(H+.035), .845), (.3, .34)), ((k*(H+.035), .845), (k*(H+.035), .975), (.03, .17)), ((k*(H+.035), .975), (k*H, 1.), (.44, .485))], (0, .5), (0, .92)))
    p = D["Steel_Base"] = Piece(); p.both(lambda k: p.sweep([((k*(H+.06), -.08), (k*(H+.06), .11), (.005, .195)), ((k*(H+.06), .11), (k*H, .15), (.42, .49))], (0, .5), (0, .05)))
    p = D["Steel_SeamV"] = Piece(up=1.)
    def g(k):
        w, d = .065, k*(H+.024)
        for x0, y0, x1, y1, v0, v1 in ((.5-w, d, .5+w, d, .035, .165), (.5-w, k*H, .5-w, d, .44, .47), (.5+w, d, .5+w, k*H, .44, .47)): p.face([(x0, y0, 0), (x1, y1, 0), (x1, y1, .85), (x0, y0, .85)], [(0, v0), (0, v1), (.85, v1), (.85, v0)], (.5, k*.1, .42))
    p.both(g)
    p = D["Steel_Corner"] = Piece(); t, w = P+.018, .11
    for sx in (1, -1):
        for sy in (1, -1):
            q = lambda A, B, v0, v1, u: p.face([(sx*A[0], sy*A[1], 0), (sx*B[0], sy*B[1], 0), (sx*B[0], sy*B[1], 1), (sx*A[0], sy*A[1], 1)], [(u, v0), (u, v1), (u+1, v1), (u+1, v0)], (sx*(P-.05), sy*(P-.05), .5))
            q((t-w, t), (t, t), .045, .155, .125*(sx+1)); q((t, t), (t, t-w), .155, .045, .125*(sy+1)); q((t-w, t), (t-w, P), .45, .47, 0); q((t, t-w), (P, t-w), .45, .47, 0)
    p = D["Steel_PostCap"] = Piece(); p.cap(.30, .20, .25, 1.0, 1.045, 1.08); p = D["Steel_PostBase"] = Piece(); p.cap(.325, .262, 0, -.08, .05, .085, under=False)
    return D
def wood():
    D = {}; bend = lambda k: ((0, 0), (.012, -.008), (0, 0))[k]
    p = D["Wood_Cap"] = Piece()
    def f(k): p.sweep([((k*H*.8, .845), (k*.215, .845), (.10, .13)), ((k*.215, .845), (k*.255, .905), (.02, .09)), ((k*.255, .905), (k*.185, .975), (.09, .185)), ((k*.185, .975), (0, 1.), (.36, .49))], (0, .27, .5), (0, .9), bend, True)
    p.both(f)
    def pole(p, k, y, z, r, sides, xs, off, v=(.0, .2), mi=0): A = [math.radians(d) for d in sides]; q = [(k*(y+r*math.cos(a)), z+r*math.sin(a)) for a in A]; n = len(q)-1; p.sweep([(q[i], q[i+1], (v[0]+(v[1]-v[0])*i/n, v[0]+(v[1]-v[0])*(i+1)/n)) for i in range(n)], xs, (k*y, z), off, True, mi)
    p = D["Wood_Belt"] = Piece(up=1.)
    def g(k): pole(p, k, H+.035, .92, .058, (-110, -45, 15, 75, 130), (0, .27, .5), bend); pole(p, k, H+.035, .915, .070, (-120, -35, 40, 130), (.225, .305), lambda i: (.012, -.008), ROPE)
    p.both(g)
    p = D["Wood_Base"] = Piece(); p.both(lambda k: pole(p, k, H+.045, .03, .075, (-30, 25, 80, 135), (0, .5), lambda i: (0, 0)))
    p = D["Wood_SeamV"] = Piece(up=1.)
    def h(k):
        for (x0, y0), (x1, y1), v in (((.44, H), (.485, H+.05), (.35, .42)), ((.485, H+.05), (.56, H), (.42, .5))): p.face([(x0, k*y0, .02), (x1, k*y1, .02), (x1, k*y1, .86), (x0, k*y0, .86)], [(0, v[0]), (0, v[1]), (.84, v[1]), (.84, v[0])], (.5, k*.1, .42))
    p.both(h)
    p = D["Wood_Brace"] = Piece(up=1.); a, b = V((-.52, 0, .10)), V((.52, 0, .86)); ax = (b-a).normalized(); n = V((-ax.z, 0, ax.x))
    def e(k):
        q = [(-.05, H), (-.03, H+.045), (.03, H+.05), (.055, H)]
        for i in range(3): (s0, y0), (s1, y1) = q[i], q[i+1]; O = V((0, k*y0, 0)); Q = V((0, k*y1, 0)); L = (b-a).length; v = (.02+.055*i, .075+.055*i); p.face([a+n*s0+O, b+n*s0+O, b+n*s1+Q, a+n*s1+Q], [(0, v[0]), (L, v[0]), (L, v[1]), (0, v[1])], (0, k*.1, .48), 0, True)
    p.both(e)
    p = D["Wood_Post"] = Piece(); tube(p, .27, 0, 1, 10, (0, 1), mi=1, once=True)
    p = D["Wood_Corner"] = Piece(); tube(p, .272, .845, .885, 10, (.2, .2375), r1=.298); tube(p, .298, .885, .945, 10, (.2375, .3125)); tube(p, .298, .945, .985, 10, (.3125, .35), r1=.272)
    p = D["Wood_PostCap"] = Piece(); N = 10; R = [(.27*math.cos(i*2*math.pi/N), .27*math.sin(i*2*math.pi/N)) for i in range(N)]; zt = lambda x, y: 1.075+.17*x+.06*y
    for i in range(N): A, B = R[i], R[(i+1) % N]; p.face([(*A, 1), (*B, 1), (*B, zt(*B)), (*A, zt(*A))], [(i*2/N, 0), ((i+1)*2/N, 0), ((i+1)*2/N, zt(*B)-1), (i*2/N, zt(*A)-1)], (0, 0, 1.02), 1, True)
    p.face([(*q, zt(*q)) for q in R], [(.25+q[0]*.86, .75+q[1]*.86) for q in R], (0, 0, 0))
    p = D["Wood_PostBase"] = Piece(); tube(p, .335, -.08, .20, 10, (.0, .28), mi=1, r1=.272, once=True)
    return D
def stone():
    D = {}; g = .003
    for n, sd in (("Stone_CapA", 3), ("Stone_CapB", 8)):
        p = D[n] = Piece(sd, up=float(sd == 8)); p.block(g, .5-g, -.262, .262, .85, .985 if sd == 3 else 1.0, .028, .006, u=sd*.11)
    p = D["Stone_Belt"] = Piece(5); p.both(lambda k: p.block(g, .5-g, *sorted((k*(H-.02), k*(H+.04))), .855, .995, .012, .007, skip="b" if k < 0 else "f", u=k*.3))
    p = D["Stone_Base"] = Piece(6, up=1.); p.both(lambda k: p.block(g, .5-g, *sorted((k*(H-.05), k*(H+.09))), -.08, .24+.02*k, .035, .010, skip="db" if k < 0 else "df", u=k*.2))
    p = D["Stone_SeamV"] = Piece(7)
    def f(k):
        for i, (a, b, w) in enumerate(((.0, .29, .17), (.305, .59, .12), (.605, .845, .17))): p.block(.5-w, .5+w, *sorted((k*(H-.03), k*(H+.04))), a, b, .014, .008, skip="b" if k < 0 else "f", u=i*.4)
    p.both(f)
    p = D["Stone_Corner"] = Piece(9)
    for i, (a, b, r) in enumerate(((.0, .29, .285), (.305, .59, .268), (.605, .845, .285), (.86, 1.0, .268))): p.block(-r, r, -r, r, a, b, .014, .007, tx=.014, u=i*.37)
    p = D["Stone_PostCap"] = Piece(4); p.cap(.325, .26, .25, 1.0, 1.085, 1.12, wob=.009, uv=lambda a, b: (a+.25, b+.75)); p = D["Stone_PostBase"] = Piece(2, up=1.); p.cap(.355, .285, 0, -.08, .20, .245, under=False, wob=.009)
    return D
def snow():                                                            # shared by the three tiers; show it when snow lies
    D = {}; p = D["Snow_Cap"] = Piece(); q = [(-.262, .955), (-.29, 1.0), (-.23, 1.045), (-.08, 1.07), (.08, 1.07), (.23, 1.045), (.29, 1.0), (.262, .955)]; bend = lambda k: ((0, 0), (.012, .014), (0, 0))[k]
    p.sweep([(q[i], q[i+1], (i*.1, i*.1+.1)) for i in range(7)], (0, .22, .5), (0, .97), bend, True)
    p = D["Snow_CapEnd"] = Piece(); p.sweep([(q[i], q[i+1], (i*.1, i*.1+.1)) for i in range(7)], (.245, .5), (0, .97), lambda k: (0, 0), True)                # beside a post: starts at the post's face
    p = D["Snow_CapEndRound"] = Piece(); p.sweep([(q[i], q[i+1], (i*.1, i*.1+.1)) for i in range(7)], (.12, .5), (0, .97), lambda k: (0, 0), True)               # the same beside a round wood post
    p = D["Snow_Post"] = Piece(3); R = [((-1, -1), (1, -1), (1, 1), (-1, 1)), (.315, -.045), (.335, .0), (.27, .05), (.10, .075)]; rg = [[V((a*r+p.r.uniform(-.012, .012), b*r+p.r.uniform(-.012, .012), z)) for a, b in R[0]] for r, z in R[1:]]   # z = 0 is the top of the post's cap
    for A, B in zip(rg, rg[1:]): [p.face([A[i], A[(i+1) % 4], B[(i+1) % 4], B[i]], [(0, 0), (.5, 0), (.5, .1), (0, .1)], (0, 0, 0), 0, True) for i in range(4)]
    p.face(rg[-1], [(0, 0), (.2, 0), (.2, .2), (0, .2)], (0, 0, 0), 0, True); return D
TIERS = {"Steel": steel, "Wood": wood, "Stone": stone, "Snow": snow}
def tris(p): return sum(len(f)-2 for f in p.F)
def build(name, p, mats):
    me = bpy.data.meshes.new(name); me.from_pydata(p.vs, [], p.F); l = me.uv_layers.new(name="tile")
    for f, us in zip(me.polygons, p.uv):
        for i, u in zip(f.loop_indices, us): l.data[i].uv = u
    [me.materials.append(m) for m in mats]
    for f, i, s in zip(me.polygons, p.mi, p.sm): f.material_index = i; f.use_smooth = s
    import bmesh; b = bmesh.new(); b.from_mesh(me); bmesh.ops.remove_doubles(b, verts=b.verts, dist=.0005)
    for x in b.edges:
        if len(x.link_faces) == 2 and x.calc_face_angle(0) > math.radians(75): x.smooth = False
    b.to_mesh(me); b.free(); return bpy.data.objects.new(name, me)
if __name__ == "__main__":
    import sys, os; O = sys.argv[sys.argv.index("--")+1]; os.makedirs(O, exist_ok=True); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete()
    for t, f in TIERS.items():
        bpy.ops.object.select_all(action="DESELECT"); ms = [bpy.data.materials.new(n) for n in ({"Wood": ("Trim_Wood", "Post_Wood"), "Snow": ("Snow",)}.get(t, ("Trim_"+t,)))]; obs = []
        for n, p in f().items(): o = build(n, p, ms if 1 in p.mi else ms[:1]); bpy.context.scene.collection.objects.link(o); o.select_set(True); obs.append(o); print("TRIS", n, tris(p), [round(v, 3) for v in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/WallTrim_{t}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False)
        [bpy.data.objects.remove(o) for o in obs]
