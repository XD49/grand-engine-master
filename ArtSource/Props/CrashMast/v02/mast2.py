# ART-MAST-2: look B by day. Three ways to make it call from 300 m, and its far twin. Metres, z = 0 is the snow, front to -Y.
# T = 16 m tall   C = the 10 m mast with a torn dark tarpaulin on its stay   TC = both   trail() = dark wreck plates on the snow
# Export: blender -b --factory-startup -P mast2.py -- <folder>
import sys, os, math, random; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../v01"]; import mast; from mast import *
CL = 3; UPM = 6.                                                     # material slot 3 = the cloth; UPM = how much taller T is
def stage(s, w, up=UPM):
    """the lower stage from -1.3 to up: four legs that meet the old ones, two bays, some skin"""
    W = lambda z: .82+.07*(up-z); C = ((-1, -1), (1, -1), (1, 1), (-1, 1)); p = lambda i, z: V((C[i % 4][0]*W(z), C[i % 4][1]*W(z), z)); s.warp = w; Z = [0, up*.36, up*.70, up]
    for i in range(4):
        q = [-1.3, *Z[1:]]
        for a, b in zip(q, q[1:]): s.beam(p(i, a), p(i, b), .24, v0=.01, ends=False)
        for k in range(3):
            a, b = Z[k], Z[k+1]; s.beam(p(i, b), p(i+1, b), .15, v0=.03, ends=False)
            if (i, k) != (1, 1): s.beam(p(i+(k+i) % 2, a), p(i+1-(k+i) % 2, b), .13, v0=.03, ends=False)
    def skin(i, a, b, f0=0., f1=1., off=.13, cut=0.):
        n = V((C[i][0]+C[(i+1) % 4][0], C[i][1]+C[(i+1) % 4][1], 0)).normalized()*off; g = lambda f, z, e: p(i, z).lerp(p(i+1, z), f)+n*e; o = [(f0, a), (f1, a), (f1, b-cut), (f0, b)]
        for e, r in ((1.35, 1), (1, -1)): s.face([g(*q, e) for q in o][::r], [((f+i)*1.9, z) for f, z in o][::r], PL)
    skin(0, -.7, Z[1], cut=.3); skin(3, -.7, Z[2], 0, .75, cut=.7); skin(1, Z[1], Z[2]); skin(0, Z[1]+.05, Z[2]-.4, .1, .8, cut=.6); skin(2, -.7, Z[1], .2, 1)
def rag(s, top, foot, seed=5, far=False):
    """a torn tarpaulin caught between the mast's head and a stay that runs out to the side: about 6 m wide, belly blown back, its lower edge in strips. Two sided"""
    r = random.Random(seed); N, M = 10, 5; A, B = V(top), V(foot); g = []; edge = [.74, 1., .80, .97, .60, .92, .70, .98, .66, .90, .52]          # the lower edge: long and short tongues
    for i in range(N+1):
        u = i/N; a = A.lerp(B, u); L = (.70*(a.z-.7)+.4)*(1-.30*u)*edge[i]; sag = .22*math.sin(math.pi*((u*3) % 1)); col = []
        for j in range(M+1): v = j/M; col.append(a+V((-.55*u*v+(.16*math.sin(5*u+4*v)+r.uniform(-.09, .09))*v, .60*math.sin(math.pi*min(u*1.1, 1))*math.sin(2.2*v)+.20*math.sin(10*u)*v, -L*v-sag*(1-v))))
        g.append(col)
    gone = {(2, 4, 1), (3, 4, 0), (4, 4, 1), (5, 4, 0), (5, 3, 1), (6, 3, 0), (6, 4, 0), (6, 4, 1), (8, 4, 0), (3, 2, 1), (4, 2, 0), (4, 2, 1), (8, 2, 1)}      # torn away, triangle by triangle
    if far:                                                         # the far twin: whole cells in a column become one sheet, torn cells stay as they are
        for i in range(N):
            j = 0
            while j < M:
                j1 = j
                while j1 < M and not {(i, j1, 0), (i, j1, 1)} & gone: j1 += 1
                if j1 > j: P = [g[i][j1], g[i+1][j1], g[i+1][j], g[i][j]]; U = [(i*.72+a, b*.72) for a, b in ((0, j1), (.72, j1), (.72, j), (0, j))]; s.face(P, U, CL); s.face(P[::-1], U[::-1], CL); j = j1
                else:
                    c = [g[i][j+1], g[i+1][j+1], g[i+1][j], g[i][j]]
                    for t, q in enumerate(((0, 1, 3), (1, 2, 3)) if (i+j) % 2 else ((0, 1, 2), (0, 2, 3))):
                        if (i, j, t) not in gone: P = [c[k] for k in q]; U = [((i+(k in (1, 2)))*.72, (j+(k < 2))*.72) for k in q]; s.face(P, U, CL); s.face(P[::-1], U[::-1], CL)
                    j += 1
        return
    for i in range(N):
        for j in range(M):
            c = [(g[i][j+1], (i*.72, j*.72+.72)), (g[i+1][j+1], (i*.72+.72, j*.72+.72)), (g[i+1][j], (i*.72+.72, j*.72)), (g[i][j], (i*.72, j*.72))]
            for t, q in enumerate(((0, 1, 3), (1, 2, 3)) if (i+j) % 2 else ((0, 1, 2), (0, 2, 3))):
                if (i, j, t) in gone: continue
                P, U = [c[k][0] for k in q], [c[k][1] for k in q]; s.face(P, U, CL); s.face(P[::-1], U[::-1], CL)
def look(k):
    """-> shape, light, first snow face, solid boxes, warp"""
    up = UPM if "T" in k else 0.; s, li, n, boxes, w = mast.look_b(); F = [(s.v, s.F, s.uv, s.mi)]; o = Shape(); lift = V((0, 0, up)); st = [(f, u, m) for f, u, m in zip(s.F[:n], s.uv, s.mi)]
    base = lambda p: p
    if up:                                                          # drop the old foot under the joint and its loose snow-bound stay ends; the old legs stand in the new ones
        lean = Matrix.Rotation(math.radians(6), 3, V((-.3, -1, 0))); W = lambda p: lean @ p; stage(o, W); lift = W(V((0, 0, up)))
        for f, u, m in st:
            P = [V(s.v[i]) for i in f]
            if max(p.z for p in P) < .3 or min(p.z for p in P) < -.25 and max(abs(p.x)+abs(p.y) for p in P) > 3.2: continue
            P = [p+lift if p.z > -.3 else V((p.x, p.y, -.3))+lift for p in P]; o.warp = base; o.face(P, [(a*2, b*2) for a, b in u], m)
        q = V(w(V((.35, .35, 6.9))))+lift; o.beam(q, (6.2, 6.4, -.3), .07, ends=False); boxes = [((0, 0, -1.3), 1.45, up, .95), ((0, 0, up), .95, up+8.9, .60)]; li = V(li)+lift
    else:
        for f, u, m in st: o.warp = base; o.face([s.v[i] for i in f], [(a*2, b*2) for a, b in u], m)
    if "C" in k:
        a = V(w(V((.42, -.42, 8.3))))+lift; b = V((7.2+up*.35, -.8, 1.2+up*.35)); g = b+(b-a).normalized()*(1.5+b.z)/abs((b-a).normalized().z); o.warp = base; o.beam(a, g, .06, ends=False); rag(o, a.lerp(b, .02), a.lerp(b, .92))
    n = len(o.F); o.warp = base; drift(o, 1.25 if up else .95, 8); return o, V(li), n, boxes, (lambda p: Matrix.Rotation(math.radians(6), 3, V((-.3, -1, 0))) @ p) if up else w
def far(k):
    """the far twin: the same outline in a quarter to a third of the triangles, legs as three-sided bars, skins as one sheet, the dish a flat disc"""
    s, li, n, boxes, w = look(k); up = UPM if "T" in k else 0.; o = Shape(); lean = Matrix.Rotation(math.radians(6), 3, V((-.3, -1, 0))); lift = lean @ V((0, 0, up)) if up else V((0, 0, 0)); f0 = lambda p: V(w0(V(p)))+lift; w0 = mast.look_b()[4]
    def bar(a, b, r, m=TR):
        a, b = V(a), V(b); d = (b-a).normalized(); x = d.cross(V((0, 1, 0)) if abs(d.y) < .9 else V((1, 0, 0))).normalized(); y = d.cross(x); R = [[c+(x*math.cos(t)+y*math.sin(t))*r for t in (0, 2.094, 4.189)] for c in (a, b)]
        for i in range(3): j = (i+1) % 3; o.face([R[0][i], R[0][j], R[1][j], R[1][i]][::-1], [(0, .02), (0, .15), (1, .15), (1, .02)], m)
    W = lambda z: .82-.052*max(z, 0); C = ((-1, -1), (1, -1), (1, 1), (-1, 1)); p = lambda i, z: f0((C[i % 4][0]*W(z), C[i % 4][1]*W(z), z)); two = lambda q, m=PL: (o.face(q, [(v.x, v.z) for v in q], m), o.face(q[::-1], [(v.x, v.z) for v in q[::-1]], m))
    for i, t in enumerate((10., 9., 8.55, 9.3)): bar(p(i, 0 if up else -1.), p(i, 6.9), .11); bar(p(i, 6.9), p(i, t), .11)
    for i, a, b in ((0, 3.4, 5.1), (0, 5.1, 6.9), (0, 6.9, 8.4), (1, 1.7, 3.4), (1, 3.4, 5.1), (3, 5.1, 6.9), (2, 3.4, 5.1), (1, 5.1, 6.9), (2, 5.1, 6.9)): bar(p(i, a), p(i+1, b), .06)
    two([p(0, 0 if up else -.6), p(1, 0 if up else -.6), p(1, 2.9), p(0, 3.4)]); two([p(3, 0 if up else -.6), p(0, 0 if up else -.6), p(0, 2.5), p(3, 5.)]); two([p(0, 5.1), p(0, 5.1).lerp(p(1, 5.1), .62), p(0, 6.4).lerp(p(1, 6.4), .62), p(0, 6.9)]); two([p(1, 0 if up else -.6), p(1, 0).lerp(p(2, 0), .7), p(1, 1.4).lerp(p(2, 1.4), .7), p(1, 1.6)])
    c = V((0, -W(8)-.55, 7.75)); R = Matrix.Rotation(math.radians(14), 3, "X"); d = [f0(c+R @ V((1.22*math.cos(a), .0, 1.22*math.sin(a)))) for a in [2*math.pi*i/12 for i in (0, 1, 2, 4, 5, 6, 7, 8, 9, 10, 11)]]; two(d[:3]+[f0(c+V((0, .2, .2)))]+d[3:])
    if not up: bar(w0(V((W(6.9), W(6.9), 6.9))), (4.0, 4.4, -.3), .028)
    q = li; bar(q-V((-.45, 0, .5)), q-V((0, 0, .33)), .06); bar(q-V((0, 0, .33)), q+V((0, 0, .27)), .13)
    if up:
        U = lambda z: .82+.07*(up-z); u = lambda i, z: lean @ V((C[i % 4][0]*U(z), C[i % 4][1]*U(z), z))
        for i in range(4): bar(u(i, -1.), u(i, up), .14); bar(u(i+i % 2, 0), u(i+1-i % 2, 2.2), .08); bar(u(i, 4.2), u(i+1, up), .08)
        two([u(0, 2.2), u(1, 2.2), u(1, 3.2), u(0, 3.8)]); two([u(2, -.7).lerp(u(3, -.7), .2), u(3, -.7), u(3, 2.16), u(2, 2.16).lerp(u(3, 2.16), .2)]); q = V(w0(V((.35, .35, 6.9))))+lift; bar(q, (6.2, 6.4, -.3), .045); [bar(u(i, z), u(i+1, z), .10) for i, z in ((0, 4.2), (3, 4.2), (0, 2.16), (2, 4.2))]
        two([u(0, -.7), u(1, -.7), u(1, 1.9), u(0, 2.2)]); two([u(3, -.7), u(3, -.7).lerp(u(0, -.7), .75), u(3, 3.5).lerp(u(0, 3.5), .75), u(3, 4.2)]); two([u(1, 2.2), u(2, 2.2), u(2, 4.2), u(1, 4.2)])
    if "C" in k:                                                     # the cloth's own points
        a = V(w0(V((.42, -.42, 8.3))))+lift; b = V((7.2+up*.35, -.8, 1.2+up*.35)); rag(o, a.lerp(b, .02), a.lerp(b, .92), far=True)
        bar(a, b+(b-a).normalized()*(1.5+b.z), .05)
    return o
def plate(seed, L, W_, fold, ribs):
    """a torn hull plate, bent once, one end dug in the snow: a dark sheet with a thickness, ribs on its back"""
    r = random.Random(seed); s = Shape(); xs = [-L/2, -L*.1, L*.22, L/2]; hz = [0, 0, fold*.45, fold]; top = [[V((x, y*W_/2*(1+r.uniform(-.22, .16)), z+r.uniform(-.05, .05))) for y in (-1, -.2, 1)] for x, z in zip(xs, hz)]; top[3][1] = top[3][1]+V((-.35*L/3, 0, 0)); dn = V((0, 0, -.07))
    for i in range(3):
        for j in range(2): q = [top[i][j], top[i+1][j], top[i+1][j+1], top[i][j+1]]; u = [(p.x+3, p.y+3) for p in q]; s.face(q, u, PL); s.face([p+dn for p in q][::-1], u[::-1], PL)
    e = [top[i][0] for i in range(4)]+[top[3][1], top[3][2]]+[top[i][2] for i in (2, 1, 0)]+[top[0][1]]
    for a, b in zip(e, e[1:]+e[:1]): s.face([a+dn, b+dn, b, a], [(0, .30), ((b-a).length, .30), ((b-a).length, .335), (0, .335)])
    for k in range(ribs): y = (-.55+k*.9/max(ribs-1, 1))*W_/2; s.beam((-L*.4, y, -.12), (L*.2, y, fold*.42-.12), .12, .16); s.beam((L*.2, y, fold*.42-.12), (L*.44, y, fold*.88-.12), .12, .16)
    return s
PLATES = [(1, 3.4, 1.9, 1.3, 3), (2, 2.4, 1.5, 1.7, 2), (3, 4.2, 1.3, .8, 2)]
def obj(s, name, mats, link, r=None):
    import bpy; r = r if r is not None else range(len(s.F)); ix = {}; F = [[ix.setdefault(i, len(ix)) for i in s.F[f]] for f in r]; me = bpy.data.meshes.new(name); me.from_pydata([s.v[i] for i in ix], [], F); a, b = me.uv_layers.new(name="tile"), me.uv_layers.new(name="macro"); use = sorted({s.mi[f] for f in r}); [me.materials.append(mats[m]) for m in use]
    for p, f in zip(me.polygons, r):
        p.material_index = use.index(s.mi[f]); p.use_smooth = s.mi[f] in (SN, CL)
        for l, u in zip(p.loop_indices, s.uv[f]): c = me.vertices[me.loops[l].vertex_index].co; a.data[l].uv = u; b.data[l].uv = ((c.x+c.y*.7+3.3)/7.3, c.z/7.3)
    if s.mi[r[0]] == SN: import bmesh; q = bmesh.new(); q.from_mesh(me); bmesh.ops.remove_doubles(q, verts=q.verts, dist=.001); bmesh.ops.recalc_face_normals(q, faces=q.faces); q.to_mesh(me); q.free()
    o = bpy.data.objects.new(name, me); link(o); return o
def make(k, mats, link, dist=False):
    """-> [objects], place of the light, solid shape"""
    if k == "B" and not dist: a, b, li, so = mast.make("B", mats, link); return [a, b], li, so
    s, li, n, boxes, w = look(k); nm = "Crash_Mast_B"+("" if k == "B" else "_"+k)
    if dist: return [obj(far(k), nm+"_Far", mats, link), obj(s, nm+"_Snow", mats, link, range(n, len(s.F)))], li, None
    return [obj(s, nm, mats, link, range(n)), obj(s, nm+"_Snow", mats, link, range(n, len(s.F)))], li, mast.solid(boxes, w)
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; os.makedirs(O, exist_ok=True); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark")]; Lk = bpy.context.scene.collection.objects.link
    def out(T, n):
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T]; bpy.context.view_layer.objects.active = T[0]
        for o in T:
            if o.type == "MESH": o.data.calc_loop_triangles(); print("MAST", n, o.name, "tris", len(o.data.loop_triangles), "z %.2f to %.2f" % (min(v.co.z for v in o.data.vertices), max(v.co.z for v in o.data.vertices)), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{n}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    for k in ("B", "T", "C", "TC"):
        nm = "Crash_Mast_B"+("" if k == "B" else "_"+k)
        if k != "B":
            T, li, so = make(k, ms, Lk); me = bpy.data.meshes.new("COL"); me.from_pydata(so.v, [], so.F); c = bpy.data.objects.new("COL_"+nm, me); Lk(c); e = bpy.data.objects.new("LIGHT_"+nm, None); e.location = li; Lk(e); out(T+[c, e], nm)
        T, _, _ = make(k, ms, Lk, True); bpy.data.objects.remove(T[1]); out(T[:1], nm+"_Far")
    for i, q in enumerate(PLATES): out([obj(plate(*q), f"Crash_Trail_Plate_{i+1}", ms, Lk)], f"Crash_Trail_Plate_{i+1}")
