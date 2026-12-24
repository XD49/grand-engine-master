# ART-SIGN-1: three small finds between the stops above the cliff. Each has one dark upright thing (seen from far) and one small thing at its foot (worth the walk). Metres, z = 0 is the snow, front to -Y.
#   wing = a torn wing end stuck in the snow, a kit bag in its lee      chute = a crate under a parachute caught on a dead tree      camp = a frozen soldier at a dead fire behind the windbreak he put up
# Export: blender -b --factory-startup -P signs.py -- <folder>
import sys, os, math, random; HG = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HG+"/../../SmallWreck/v01"]; import wreck; from wreck import *
BK = 5                                                               # slot 5: the bark picture
def cloth(s, g, gone=(), k=.72):
    """a sheet from a grid of points, two sided"""
    for i in range(len(g)-1):
        for j in range(len(g[0])-1):
            c = [g[i][j+1], g[i+1][j+1], g[i+1][j], g[i][j]]; w = [(i*k, j*k+k), (i*k+k, j*k+k), (i*k+k, j*k), (i*k, j*k)]
            for t, q in enumerate(((0, 1, 3), (1, 2, 3)) if (i+j) % 2 else ((0, 1, 2), (0, 2, 3))):
                if (i, j, t) in gone: continue
                P = [c[a] for a in q]; U = [w[a] for a in q]; s.face(P, U, CL); s.face(P[::-1], U[::-1], CL)
def heap(s, at, r0, h, seed, squash=1., lee=2.4, out=1.):
    """snow against a thing: high on the lee side"""
    r = random.Random(seed); n = 14; P = []
    for k, (d, f) in enumerate(((0, 1.), (.45, .85), (1.1, .4), (1.9*out, -.12))):
        for i in range(n): a = 2*math.pi*i/n; e = .45+.55*max(0, math.cos(a-lee)); q = (r0*(.25 if k == 0 else 1)+d*(.7+.6*e))*(1+r.uniform(-.06, .06)); P.append(V((at[0]+q*math.cos(a), at[1]+q*math.sin(a)*squash, h*f*e if f > 0 else f)))
    c = V((at[0], at[1], h*.8))
    for i in range(n): s.face([c, P[i], P[(i+1) % n]], [(0, 0)]*3, SN)
    for k in range(3):
        for i in range(n): j = (i+1) % n; s.face([P[k*n+i], P[(k+1)*n+i], P[(k+1)*n+j], P[k*n+j]], [(0, 0)]*4, SN)
def s_wing():
    """3.4 m of wing end, leaning; its flap hangs from one hinge"""
    s, w = Shape(), Shape(); wing(s, (0, 0, 0), 3.4, 1.9, 1.25, 15, math.radians(20), seed=7)
    Q = Matrix.Rotation(math.radians(20), 3, "Z"); f = lambda x, y, z: Q @ V((x, y, z)); slab(s, [f(*p) for p in ((1.42, -.10, 1.95), (1.98, -.32, 1.78), (1.72, -.52, .38), (1.18, -.30, .30))], .05); s.beam(f(1.30, -.02, 2.0), f(1.62, -.2, 1.9), .06, v0=.03)
    heap(w, (0, .12), .75, .75, 3, lee=2.0); return s, w, [("CF_KitBag", (.75, -1.35), .5)], dict(tall=3.4)
def s_chute():
    """a dead tree snaps the parachute: the cloth hangs from a broken branch, blown to one side; the crate stands on its corner under it"""
    s, w = Shape(), Shape(); r = random.Random(5); pt = [V(p) for p in ((0, 0, -.6), (.05, 0, 1.4), (-.08, .05, 3.0), (.10, 0, 4.3), (.02, -.04, 5.0))]; rad = [.21, .17, .13, .08, .05]
    def limb(pt, rad, n=6):
        R = []
        for i, (p, q) in enumerate(zip(pt, rad)): d = (pt[min(i+1, len(pt)-1)]-pt[max(i-1, 0)]).normalized(); x = d.cross(V((0, 1, 0))).normalized(); y = d.cross(x); R.append([p+x*q*math.cos(2*math.pi*a/n)+y*q*math.sin(2*math.pi*a/n) for a in range(n)])
        L = 0
        for i in range(len(R)-1):
            D = (pt[i+1]-pt[i]).length
            for a in range(n): b = (a+1) % n; s.face([R[i][b], R[i][a], R[i+1][a], R[i+1][b]], [((a+1)*2/n*.5, L), (a*2/n*.5, L), (a*2/n*.5, L+D), ((a+1)*2/n*.5, L+D)], BK)
            L += D
        s.face(R[-1], [(.1*math.cos(a), .1*math.sin(a)) for a in range(n)], BK)
    limb(pt, rad)
    for a, b, q in (((0, 0, 3.3), (1.15, -.10, 4.15), .055), ((0, 0, 2.5), (-.95, .25, 3.1), .05), ((.05, 0, 3.9), (-.55, -.3, 4.7), .035)): a, b = V(a), V(b); limb([a, a.lerp(b, .55)+V((0, 0, -.08)), b], [q, q*.75, q*.35], 5)
    N, M = 9, 5; g = []; hang = [V((-.62, -.10, 3.02)), V((-.05, -.16, 3.95)), V((.55, -.14, 3.78)), V((1.08, -.12, 4.08))]; ed = [.80, 1.05, .70, 1.0, .62, .95, .74, 1.08, .66, .92]
    for i in range(N+1):
        u = i/N*3; k = min(int(u), 2); t = u-k; a = hang[k].lerp(hang[k+1], t)-V((0, 0, .34*math.sin(math.pi*t))); L = 2.9*ed[i]; col = []
        for j in range(M+1): v = j/M; col.append(a+V((.95*v*v+(i/N-.5)*.75*v+r.uniform(-.06, .06)*v, -.55*math.sin(1.9*v)+.17*math.sin(9*i/N+2)*v, -L*v*(1-.12*v))))
        g.append(col)
    cloth(s, g, {(2, 4, 0), (4, 4, 1), (4, 3, 0), (6, 4, 0), (7, 2, 1), (7, 3, 0)}, .6)
    Q = Matrix.Rotation(math.radians(-24), 3, "Z") @ Matrix.Rotation(math.radians(17), 3, "X") @ Matrix.Rotation(math.radians(-11), 3, "Y"); c = V((.95, -1.35, .22)); hx_, hy_, hz_ = .60, .42, .42; W = lambda x, y, z: c+Q @ V((x*hx_, y*hy_, z*hz_))        # the crate, 1.2 x .84 x .84 m, steel, strapped
    for q in (((-1, -1, -1), (1, -1, -1), (1, -1, 1), (-1, -1, 1)), ((1, -1, -1), (1, 1, -1), (1, 1, 1), (1, -1, 1)), ((1, 1, -1), (-1, 1, -1), (-1, 1, 1), (1, 1, 1)), ((-1, 1, -1), (-1, -1, -1), (-1, -1, 1), (-1, 1, 1)), ((-1, -1, 1), (1, -1, 1), (1, 1, 1), (-1, 1, 1))):
        p = [W(*k) for k in q]; a, b = (p[1]-p[0]).length, (p[3]-p[0]).length; s.face(p, [(.1, .1), (.1+a, .1), (.1+a, .1+b), (.1, .1+b)], PL)
    E = [(x, y, z) for x in (-1, 1) for y in (-1, 1) for z in (-1, 1)]
    for a in E:
        for b in E:
            if a < b and sum(p != q for p, q in zip(a, b)) == 1: s.beam(W(*a), W(*b), .085, v0=.03)
    for x in (-.45, .45): s.beam(W(x, -1.03, -1), W(x, -1.03, 1.03), .07, .03, v0=.03, ends=False); s.beam(W(x, -1, 1.03), W(x, 1, 1.03), .07, .03, v0=.03, ends=False)
    for i, k in ((1, (-1, 1, 1)), (3, (-1, -1, 1)), (5, (1, 1, 1)), (7, (1, -1, 1))): s.beam(g[i][M], W(*k), .022, v0=.03, ends=False)
    heap(w, (0, 0), .22, .45, 6); heap(w, (1.0, -1.15), .62, .42, 8, lee=1.6); return s, w, [], dict(tall=5.0)
def s_camp():
    """his windbreak: a tarpaulin on two poles and a wing rib, iced stiff, torn; he sits against his pack in its lee; the fire is black"""
    s, w = Shape(), Shape(); r = random.Random(9); A, B_, C = V((-1.45, .55, -.4)), V((1.30, .75, -.4)), V((.05, .95, -.4)); a, b, c = V((-1.55, .42, 2.15)), V((1.42, .62, 1.75)), V((.02, .86, 1.98))
    for p, q in ((A, a), (B_, b), (C, c)): s.beam(p, q, .085, v0=.03)
    s.beam(a+V((-.12, 0, -.06)), c+V((.1, 0, -.06)), .05, v0=.03); s.beam(b, V((2.35, 1.35, -.05)), .03, v0=.03); s.beam(a, V((-2.45, 1.05, -.05)), .03, v0=.03)
    N, M = 8, 4; g = []; ed = [1, 1.02, .97, 1., .98, 1., .70, .52, .86]
    for i in range(N+1):
        u = i/N*2; k = min(int(u), 1); t = u-k; P = (a, c, b); q = P[k].lerp(P[k+1], t)-V((0, .05, .10+.16*math.sin(math.pi*t))); g.append([q+V((r.uniform(-.03, .03), -.05+.20*math.sin(math.pi*v)*(1 if i % 8 else .2)+.05*math.sin(3*i+v*4)*v, -(q.z+.05)*ed[i]*v)) for v in [j/M for j in range(M+1)]])
    cloth(s, g, {(6, 3, 0), (6, 3, 1), (6, 2, 1), (3, 1, 1), (7, 3, 0)}, .5)
    heap(w, (0, 1.1), 1.35, .80, 4, squash=.42, lee=1.57, out=.9); return s, w, [("CF_Crewman_Slumped", (-.35, .10), .25), ("CF_KitBag", (1.35, -.05), 2.2), ("CF_AmmoCase_Open", (-1.05, -.35), .7), ("FIRE", (.15, -1.15), 0)], dict(tall=2.2)
SIGN = dict(wing=s_wing, chute=s_chute, camp=s_camp); NAME = dict(wing="Sign_Wing", chute="Sign_Chute", camp="Sign_Camp")
def rest(w, props):
    """each prop lies on the snow as drawn, 3 cm in"""
    from mathutils.bvhtree import BVHTree; T = BVHTree.FromPolygons(w.v, w.F); return [(n, (*p, max(0, (T.ray_cast(V((*p, 5)), V((0, 0, -1)))[0] or V((0, 0, 0))).z)-(.03 if n != "FIRE" else 0)), t) for n, p, t in props]
def make_g(k, mats, link): s, w, props, f = SIGN[k](); props = rest(w, props); return [obj(s, NAME[k], mats, link), smooth(obj(w, NAME[k]+"_Snow", mats, link))], props, f
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark", "Steel_Plate_Dark_NoSnow", "Bark_Frosted")]; Lk = bpy.context.scene.collection.objects.link
    for k in SIGN:
        T, props, f = make_g(k, ms, Lk); E = []; s = SIGN[k]() [0]; F = [q for q, m in zip(s.F, s.mi) if m != CL]; me = bpy.data.meshes.new("COL"); me.from_pydata(s.v, [], F); c = bpy.data.objects.new("COL_"+NAME[k], me); Lk(c); E.append(c)
        for i, (n, p, t) in enumerate(props): e = bpy.data.objects.new(f"PLACE_{NAME[k]}_{i}_{n}", None); e.location = p; e.rotation_euler.z = t; Lk(e); E.append(e)
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T+E]; bpy.context.view_layer.objects.active = T[0]; bpy.context.view_layer.update()
        for o in T: o.data.calc_loop_triangles(); print("SIGN", o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{NAME[k]}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
