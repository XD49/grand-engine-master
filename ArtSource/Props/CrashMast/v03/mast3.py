# ART-MAST-3: the 16 m mast's cloth must also read from its end. Two ways, both on the mast of ../v02 (that one is not changed).
# X = the same cloth and a second one crossed at 90 degrees on its own stay   W = no sail: a torn sheet wound round the upper mast, seen from every side
# Export: blender -b --factory-startup -P mast3.py -- <folder>
import sys, os, math, random; H3 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H3+"/../v02", H3+"/../v01"]; import mast2; from mast2 import *
def wrap(o, w, lift, far=False, seed=3):
    """a sheet wound round the lattice, open on one side, blown out to +x at its lower edge, which hangs in tongues"""
    r = random.Random(seed); N, M = 14, 4; tong = [.55, .8, 1., .7, .95, .6, .88, 1., .66, .92, .58, .84, 1., .7, .5]; g = []
    for i in range(N+1):
        t = math.radians(-150+300*i/N); col = []
        for j in range(M+1):
            v = j/M; z = 7.1+.35*math.sin(2.3*t)*(1-v)-6.4*tong[i]*v; R_ = (.82-.052*max(z, 0))*1.30+.10+1.0*v**1.5+(.16*math.sin(4*t)+r.uniform(-.08, .08))*v; col.append(V(w(V((R_*math.cos(t)+.9*v*v, R_*math.sin(t), z))))+lift)
        g.append(col)
    gone = {(2, 3, 0), (3, 2, 1), (3, 3, 0), (3, 3, 1), (7, 3, 1), (9, 3, 0), (10, 2, 0), (10, 2, 1), (12, 3, 1)}
    for i in range(N):
        for j in range(M):
            c = [(g[i][j+1], (i*.36, j*.8+.8)), (g[i+1][j+1], (i*.36+.36, j*.8+.8)), (g[i+1][j], (i*.36+.36, j*.8)), (g[i][j], (i*.36, j*.8))]
            if far and not {(i, j, 0), (i, j, 1)} & gone:             # the far twin keeps the corners and drops the inside
                if j and not {(i, j-1, 0), (i, j-1, 1)} & gone and j % 2: continue
                if j % 2 == 0 and j+1 < M and not {(i, j+1, 0), (i, j+1, 1)} & gone: c[0] = (g[i][j+2], (i*.36, j*.8+1.6)); c[1] = (g[i+1][j+2], (i*.36+.36, j*.8+1.6))
            for t, q in enumerate(((0, 1, 3), (1, 2, 3)) if (i+j) % 2 else ((0, 1, 2), (0, 2, 3))):
                if (i, j, t) in gone: continue
                P, U = [c[k][0] for k in q], [c[k][1] for k in q]; o.face(P, U, CL); o.face(P[::-1], U[::-1], CL)
def braces(o, lift):
    """the far twin's upper lattice with the near one's own bars: v02's far twin had single diagonals, some leaning the wrong way, and that showed from the side"""
    w0 = mast.look_b()[4]; W = lambda z: .82-.052*max(z, 0); C = ((-1, -1), (1, -1), (1, 1), (-1, 1)); p = lambda i, z: V(w0(V((C[i % 4][0]*W(z), C[i % 4][1]*W(z), z))))+lift; Z = [0, 1.7, 3.4, 5.1, 6.9, 8.4]
    def bar(a, b, r):
        d = (b-a).normalized(); x = d.cross(V((0, 1, 0)) if abs(d.y) < .9 else V((1, 0, 0))).normalized(); y = d.cross(x); R = [[c+(x*math.cos(t)+y*math.sin(t))*r for t in (0, 2.094, 4.189)] for c in (a, b)]
        for i in range(3): j = (i+1) % 3; o.face([R[0][i], R[0][j], R[1][j], R[1][i]][::-1], [(0, .02), (0, .15), (1, .15), (1, .02)], TR)
    for i in range(4):
        for k in (2, 3, 4):
            a, b = Z[k], Z[k+1]; bar(p(i, b), p(i+1, b), .066)
            if (i, k) not in ((2, 4), (1, 3)): bar(p(i+(k+i) % 2, a), p(i+1-(k+i) % 2, b), .056)
    lean = Matrix.Rotation(math.radians(6), 3, V((-.3, -1, 0))); U = lambda z: .82+.07*(UPM-z); u = lambda i, z: lean @ V((C[i % 4][0]*U(z), C[i % 4][1]*U(z), z))
    for i in (0, 2, 3): bar(u(i+(1+i) % 2, 2.16), u(i+1-(1+i) % 2, 4.2), .072)          # the middle bay of the lower stage had none
def look3(k, dist=False):
    """-> shape, light, first snow face, solid boxes, warp"""
    src = "TC" if k in ("TC", "X") else "T"; s, li, n, boxes, w = mast2.look(src); base = lambda p: p
    if dist: f_ = mast2.far(src); s = f_; n = len(s.F)
    if k == "TC": return s, li, n, boxes, w
    lift = Matrix.Rotation(math.radians(6), 3, V((-.3, -1, 0))) @ V((0, 0, UPM)); w0 = mast.look_b()[4]; o = Shape(); o.warp = base
    keep = lambda f: k != "X" or max(s.v[i][1] for i in f) < 6.                # X: the bare third stay gives way to the crossed one
    for q, (f, u, m) in enumerate(zip(s.F[:n], s.uv, s.mi)):
        if keep(f) and not (dist and 24 <= q < 51): o.face([V(s.v[i]) for i in f], u, m)
    if dist: braces(o, lift)
    if k == "X":
        c = V(w0(V((0, 0, 8.3))))+lift; R_ = lambda p: V((c.x-(p.y-c.y), c.y+(p.x-c.x), p.z)); a = V(w0(V((.42, -.42, 8.3))))+lift; b = V((7.2+UPM*.35, -.8, 1.2+UPM*.35)); g = b+(b-a).normalized()*(1.5+b.z)/abs((b-a).normalized().z)
        t = Shape(); t.warp = base; a = a-V((0, 0, .7)); g = g-V((0, 0, .0)); t.beam(a, g, .06, ends=False); b = a.lerp(g, .60); mast2.rag(t, a.lerp(b, .02), b, seed=11, far=dist)
        for f, u, m in zip(t.F, t.uv, t.mi): o.face([R_(V(t.v[i])) for i in f], u, m)
    else: wrap(o, w0, lift, dist)
    n2 = len(o.F)
    if not dist:
        for f, u, m in zip(s.F[n:], s.uv[n:], s.mi[n:]): o.face([V(s.v[i]) for i in f], u, m)
    return o, li, n2, boxes, w
def make3(k, mats, link, dist=False):
    s, li, n, boxes, w = look3(k, dist); nm = "Crash_Mast_B_"+{"TC": "TC", "X": "TX", "W": "TW"}[k]
    if dist: return [obj(s, nm+"_Far", mats, link)], li, None
    return [obj(s, nm, mats, link, range(n)), obj(s, nm+"_Snow", mats, link, range(n, len(s.F)))], li, mast.solid(boxes, w)
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; os.makedirs(O, exist_ok=True); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark")]; Lk = bpy.context.scene.collection.objects.link
    def out(T, n):
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T]; bpy.context.view_layer.objects.active = T[0]
        for o in T:
            if o.type == "MESH": o.data.calc_loop_triangles(); print("MAST", n, o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{n}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    for k, nm in (("X", "Crash_Mast_B_TX"), ("W", "Crash_Mast_B_TW")):
        T, li, so = make3(k, ms, Lk); me = bpy.data.meshes.new("COL"); me.from_pydata(so.v, [], so.F); c = bpy.data.objects.new("COL_"+nm, me); Lk(c); e = bpy.data.objects.new("LIGHT_"+nm, None); e.location = li; Lk(e); out(T+[c, e], nm); T, _, _ = make3(k, ms, Lk, True); k == "X" and out(T, nm+"_Far")          # the wound sheet's far twin is over the limit, so it is not written
