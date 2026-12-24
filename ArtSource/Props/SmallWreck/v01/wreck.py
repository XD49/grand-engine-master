# ART-WRECK-S1: the small wreck where he sleeps the first night above the cliff. Two looks. Metres, z = 0 is the snow, front (the way in) to -Y.
# N = the nose of a small transport, torn open at the back, that open mouth is the way in; its wing stands on end beside it with the lamp
# T = the tail end, closed at both ends, the way in is the side door behind a snow drift he must clear; the lamp is on the tail fin
# Built with the mast's own Shape and pictures (2 m a tile, 64 px/m). Export: blender -b --factory-startup -P wreck.py -- <folder>
import sys, os, math, random; HW = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HW+"/../../CrashMast/v02", HW+"/../../CrashMast/v01"]; import mast2; from mast2 import *
OUTP = [(-1.42, -.35), (1.42, -.35), (1.88, .60), (1.88, 1.70), (1.12, 2.82), (-1.12, 2.82), (-1.88, 1.70), (-1.88, .60)]      # the hull's cut, seen from the front
FL = 4                                                               # the floor inside: the same plate with no snow on it
def hx(z, y, ys, k, dz, roll):
    """how far out the skin is at height z, y along the hull: the snow outside ends on the skin and never shows inside"""
    j = max(0, min(len(ys)-2, sum(q <= y for q in ys)-1)); t = max(0, min(1, (y-ys[j])/(ys[j+1]-ys[j]))); kk = k[j]+(k[j+1]-k[j])*t; zz = 1.25+(z-1.25-dz[j]-(dz[j+1]-dz[j])*t)/kk
    P = [(-.35, 1.42), (.60, 1.88), (1.70, 1.88), (2.82, 1.12)]; x = next((a[1]+(b[1]-a[1])*(zz-a[0])/(b[0]-a[0]) for a, b in zip(P, P[1:]) if a[0] <= zz <= b[0]), 1.42 if zz < 0 else 1.12); return x*kk, z*math.sin(math.radians(roll))
def prof(d=0.):
    """16 points: the eight corners and the middle of each side; d = how far inside the skin"""
    c = [V(p) for p in OUTP]; m = V((0, 1.25)); c = [p-V((math.copysign(d*1.05, p.x), math.copysign(d*1.05, p.y-m.y))) for p in c]; o = []
    for i in range(8): o += [c[i], (c[i]+c[(i+1) % 8])/2]
    return o
def hull(s, ys, k, dz, gone, jag, w=.13, seed=1, roll=0., inside=True):
    """skins over rings at ys (scale k, lift dz each); gone = {(ring, side)} left open; jag = {ring: teeth depth}. Every open edge gets its thickness"""
    r = random.Random(seed); Q = Matrix.Rotation(math.radians(roll), 3, "Y"); JG = {j: [t*(r.uniform(.2, 1.) if i % 2 else r.uniform(-.25, .25)) for i in range(16)] for j, t in jag.items()}
    G = [[[Q @ V((p.x*k[j], ys[j]+(JG[j][i] if j in jag else 0.), 1.25+(p.y-1.25)*k[j]+dz[j])) for i, p in enumerate(prof(d))] for j in range(len(ys))] for d in (0., w)]
    per = [0.]; P = prof()
    for i in range(16): per.append(per[-1]+(P[(i+1) % 16]-P[i]).length)
    n = len(ys)-1; have = lambda j, i: 0 <= j < n and (j, i % 16) not in gone
    for j in range(n):
        for i in range(16):
            if not have(j, i): continue
            a = i; b = (i+1) % 16; U = [(per[i], ys[j]), (per[i+1], ys[j]), (per[i+1], ys[j+1]), (per[i], ys[j+1])]
            s.face([G[0][j][a], G[0][j][b], G[0][j+1][b], G[0][j+1][a]][::-1], U[::-1], PL); mid = (G[0][j][a]+G[0][j][b]+G[0][j+1][b]+G[0][j+1][a])/4
            if inside: s.face([G[1][j][a], G[1][j][b], G[1][j+1][b], G[1][j+1][a]], U, PL)
            for (ja, ia, jb, ib), ok in (((j, b, j, a), have(j-1, i)), ((j+1, a, j+1, b), have(j+1, i)), ((j, a, j+1, a), have(j, i-1)), ((j+1, b, j, b), have(j, i+1))):
                if not ok: A, B, C, D = G[0][ja][ia], G[0][jb][ib], G[1][jb][ib], G[1][ja][ia]; L = (A-B).length; q = [A, B, C, D]; nn = (B-A).cross(D-A); q = q if nn.dot((A+B)/2-mid) > 0 else q[::-1]; s.face(q, [(0, .30), (L, .30), (L, .36), (0, .36)], TR)
    return G
def cap(s, ring, hole=None, flip=False):
    """a bulkhead: a fan over a ring; two sided"""
    c = sum(ring, V((0, 0, 0)))/len(ring)
    for i in range(len(ring)): a, b = ring[i], ring[(i+1) % len(ring)]; q = [c, a, b]; u = [(p.x+2, p.z) for p in q]; s.face(q, u, PL); s.face(q[::-1], u[::-1], PL)
def ribs(s, G, js, w=.11, skip=()):
    """frames on the inner skin"""
    for j in js:
        for i in range(2, 16):
            if (j, i) in skip or i in (0, 1): continue
            a, b = G[1][j][i], G[1][j][(i+1) % 16]; s.beam(a, b, w, .08, v0=.03, ends=False)
def deck(s, y0, y1, x, z=.05, seed=2):
    """the floor: level, plates with a gap; the hull's own bottom is under it"""
    L = (y1-y0)/3
    for i in range(3): a, b = y0+i*L, y0+(i+1)*L; q = [(-x, a, z), (x, a, z), (x, b, z), (-x, b, z)]; s.face([V(p) for p in q], [(p[0]+2+i, p[1]) for p in q], FL)
def slab(s, pts, t, m=PL, top=None):
    """an outline in the XZ... any plane given by its points, thick t along its normal"""
    n = (pts[1]-pts[0]).cross(pts[-1]-pts[0]).normalized()*t/2; o = pts[0]; ax = (pts[1]-pts[0]).normalized(); ay = n.normalized().cross(ax); uv = lambda p: ((p-o).dot(ax), (p-o).dot(ay)); A, B = [p+n for p in pts], [p-n for p in pts]
    s.face(A, [uv(p) for p in pts], m); s.face(B[::-1], [uv(p) for p in pts][::-1], m)
    for i in range(len(pts)): j = (i+1) % len(pts); L = (pts[i]-pts[j]).length; s.face([B[i], B[j], A[j], A[i]], [(0, .30), (L, .30), (L, .30+t), (0, .30+t)], TR)
def wing(s, foot, h, c0, c1, lean, turn, seed=4):
    """a torn wing standing on its broken root: a thick blade, its skin gone in one bay so the spars show"""
    r = random.Random(seed); Q = Matrix.Rotation(turn, 3, "Z") @ Matrix.Rotation(math.radians(lean), 3, "Y"); f = V(foot); Z = [-.8, h*.30, h*.62, h*.86, h]; w = lambda z: c0+(c1-c0)*max(z, 0)/h; th = lambda z: .42-.26*max(z, 0)/h; sec = lambda z, e=0: [V((-w(z)*.45, 0, z)), V((-w(z)*.15, -th(z)/2, z)), V((w(z)*.55, -.03, z+e)), V((w(z)*.55, .03, z+e)), V((-w(z)*.15, th(z)/2, z))]
    S_ = [[f+Q @ p for p in sec(z, e)] for z, e in zip(Z, (0, .0, .15, -.1, -1.05))]
    for j in range(4):
        for i in range(5):
            if (j, i) in ((2, 1), (2, 3)): continue
            k = (i+1) % 5; q = [S_[j][i], S_[j][k], S_[j+1][k], S_[j+1][i]]; u = [(i*.7, Z[j]), (i*.7+.8, Z[j]), (i*.7+.8, Z[j+1]), (i*.7, Z[j+1])]; s.face(q, u, PL)
            if j in (1, 2, 3): s.face(q[::-1], u[::-1], PL)
    s.face(S_[-1], [(0, .3), (.5, .3), (1, .3), (1, .36), (.5, .36)], TR); P = lambda x, y, z: f+Q @ V((x, y, z))
    for x in (.05, w(h*.7)*.36): s.beam(P(x, 0, Z[2]-.1), P(x, 0, Z[3]+.1), .10, v0=.03, ends=False)
    s.beam(P(-.25, 0, h-.05), P(-.30, 0, h+.45), .10, v0=.03); return P(-.30, 0, h+.45)
def bed(s, x, y, z=.05, turn=0.):
    """a fold-down crew bunk: a frame on two legs, a thin mattress, a rolled blanket for a pillow. 0.75 x 1.95 m"""
    P = lambda a, b, c: V((x, y, z))+Matrix.Rotation(turn, 3, "Z") @ V((a, b, c))
    for a in (-.36, .36): s.beam(P(a, -.97, .36), P(a, .97, .36), .06, v0=.03); [s.beam(P(a, b, 0), P(a, b, .36), .05, v0=.03, ends=False) for b in (-.85, .85)]
    def bx(a0, a1, b0, b1, c0, c1, m, sag=0):
        v = [P(a, b, c) for c in (c0, c1) for a, b in ((a0, b0), (a1, b0), (a1, b1), (a0, b1))]
        for q in ((0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7), (4, 5, 6, 7)): p = [v[i] for i in q]; s.face(p, [((t-p[0]).dot((p[1]-p[0]).normalized()), (t-p[0]).length if i == 3 else 0 if i < 2 else (p[3]-p[0]).length) for i, t in enumerate(p)], m)
    bx(-.35, .35, -.94, .94, .37, .47, CL); s.beam(P(-.30, .78, .56), P(.30, .78, .56), .20, .18, m=CL)
def bank(s, x, y0, y1, h, seed, hu, way=None, out=2.6):
    """snow blown against the hull: a ring of strips round a box |x| by y0..y1; h(angle) its height, way(p) = 0 where the way in stays free"""
    r = random.Random(seed); n = 56; c = V((0, (y0+y1)/2, 0)); hy = (y1-y0)/2; P = []
    for k, (d, f) in enumerate(((-.28, 1.), (.35, .82), (1.1, .42), (out, -.06))):
        row = []
        for i in range(n):
            a = 2*math.pi*i/n; u = V((math.cos(a), math.sin(a), 0)); t = min(x/max(abs(u.x), 1e-6), hy/max(abs(u.y), 1e-6)); p = c+u*t; q = V((max(-1, min(1, p.x/x*1.02)), max(-1, min(1, (p.y-c.y)/hy*1.02)), 0)); nrm = u if abs(abs(p.x)-x) < .3 and abs(abs(p.y-c.y)-hy) < .3 else V((q.x if abs(p.x) > x*.99 else 0, q.y if abs(p.y-c.y) > hy*.99 else 0, 0)).normalized()
            p = p+nrm*d*(1+r.uniform(-.1, .1)*(k > 0)); g = (way(p) if way else 1.); z = h(a)*f*(1+r.uniform(-.10, .10))*g if f > 0 else -.12; z = z if f <= 0 else max(z, -.10)
            if k == 0: a_, b_ = hx(z, p.y, *hu); p = V((math.copysign(a_-.015, p.x) if abs(abs(p.x)-1.62) < .06 else max(-a_+.015, min(a_-.015, p.x))+b_, p.y, 0))
            row.append(V((p.x, p.y, z)))
        P.append(row)
    for k in range(3):
        for i in range(n): j = (i+1) % n; s.face([P[k][i], P[k+1][i], P[k+1][j], P[k][j]], [(0, 0)]*4, SN)
def roof(s, G, js, sides, t, seed, holes=()):
    """a snow cap on the hull's top: thickest in the middle, thin at its edge; follows the skin"""
    r = random.Random(seed); I = list(sides); pt = []
    for a, j in enumerate(js):
        row = []
        for b, i in enumerate(I): p = G[0][j][i % 16]; e = min(a, len(js)-1-a, 1)*min(b, len(I)-1-b, 1); m = min(b, len(I)-1-b)/((len(I)-1)/2); row.append(p+V((0, 0, .015+(t*(.45+.55*m)*r.uniform(.8, 1.2) if e else 0))))
        pt.append(row)
    for a in range(len(js)-1):
        for b in range(len(I)-1):
            if (js[a], I[b] % 16) in holes: continue
            s.face([pt[a][b], pt[a][b+1], pt[a+1][b+1], pt[a+1][b]], [(0, 0)]*4, SN)
def nose():
    """N -> steel shape, snow shape, lamp, facts"""
    s, w = Shape(), Shape(); ys = [0, 1.3, 2.6, 3.9, 5.2, 6.3, 7.2]; k = [1.02, 1, 1, 1, .98, .76, .36]; dz = [0, 0, 0, 0, -.03, -.22, -.48]
    gone = {(0, 9), (0, 10), (1, 10), (0, 0), (0, 1), (5, 8), (5, 9), (5, 10), (5, 7)}; G = hull(s, ys, k, dz, gone-{(5, 8), (5, 9), (5, 10), (5, 7)}, {0: -1.15}, roll=-4)      # the roof's corner at the mouth is torn away: the smoke goes out there
    cap(s, G[0][6]); cap(s, G[1][4]); ribs(s, G, (1, 2, 3), skip={(1, 10), (1, 9)}); deck(s, -.35, 5.2, 1.50)
    for i in (7, 8, 9, 10):                                          # the cockpit's glass: dark panes just over the skin
        a, b, c, d = G[0][5][i], G[0][5][i+1], G[0][4][i+1], G[0][4][i]; m = (a+b+c+d)/4; q = [m+(p-m)*.80 for p in (a, b, c, d)]; nn = (q[1]-q[0]).cross(q[3]-q[0]).normalized(); q = [p+nn*(.02 if nn.dot(m-V((0, 5.5, 1.2))) > 0 else -.02) for p in q]; q = q if nn.dot(m-V((0, 5.5, 1.2))) > 0 else q[::-1]; s.face(q, [(0, 0), (1, 0), (1, 1), (0, 1)], CL)
    s.beam(G[0][0][9]+V((.1, .2, .0)), G[0][0][9]+V((-.35, -.95, -.55)), .09, v0=.03); s.beam(G[1][0][4]+V((0, .1, 0)), G[1][0][4]+V((.10, -.85, .30)), .08, v0=.03)       # bent rails at the tear
    li = s.lamp(wing(s, (-3.5, 2.3, 0), 7.4, 2.7, 1.5, -7, math.radians(38))); bed(s, .82, 3.75)
    slab(s, [V(p) for p in ((2.5, -2.6, .02), (4.0, -2.1, .10), (3.7, -.9, .55), (2.6, -1.3, .38))], .06)
    way = lambda p: max(.0, min(1, (abs(p.x)-1.0)/.9)) if p.y < .5 else 1.
    bank(w, 1.9, .15, 7.0, lambda a: 1.0+.55*math.cos(a-.35)+.25*math.sin(a), 3, (ys, k, dz, -4), way); roof(w, G, (1, 2, 3, 4), range(6, 13), .20, 5, holes={(1, 10)}); drift_at(w, (-3.5, 2.3), .7, 6)
    return s, w, None, li, dict(look="N", floor=(-1.30, 1.30, .3, 5.0), bed=(.82, 3.75), fire=(-.25, 1.35), man=(-.45, 3.4), G=G, gone=gone)
def drift_at(s, at, r0, seed): t = Shape(); drift(t, r0, seed); [s.face([V(t.v[i])+V((*at, 0)) for i in f], u, m) for f, u, m in zip(t.F, t.uv, t.mi) if max(t.v[i][0] for i in f)+at[0] < -1.95]          # none of it inside the hull
def tail():
    s, w, pl = Shape(), Shape(), Shape(); ys = [0, .45, 1.95, 2.95, 4.2, 5.4, 7.3, 9.4]; k = [.90, 1, 1, 1, 1, .93, .62, .30]; dz = [0, 0, 0, 0, 0, .06, .30, .62]
    DOOR = {(2, i) for i in (11, 12, 13, 14)}; TEAR = {(3, 9), (3, 8)}; G = hull(s, ys, k, dz, DOOR | TEAR, {}, roll=3)
    cap(s, G[0][0]); cap(s, G[1][5]); cap(s, G[0][7]); ribs(s, G, (1, 2, 3, 4), skip={(j, i) for j in (2, 3) for i in (11, 12, 13, 14)}); deck(s, .0, 5.4, 1.50)
    for a, b in ((0, 6), (3, 9), (12, 5), (14, 7)): s.beam(G[0][0][a]+V((0, -.05, 0)), G[0][0][b]+V((0, -.05, 0)), .12, v0=.03)            # what is left of the frame where the plane broke
    sd = [G[0][2][15], G[0][2][14], G[0][2][13], G[0][2][12], G[0][2][11]]; fr = [G[0][3][15], G[0][3][14], G[0][3][13], G[0][3][12], G[0][3][11]]
    for q in (sd, fr): [s.beam(a+V((-.03, 0, 0)), b+V((-.03, 0, 0)), .13, v0=.03) for a, b in zip(q, q[1:])]
    s.beam(sd[-1]+V((-.03, 0, 0)), fr[-1]+V((-.03, 0, 0)), .13, v0=.03)
    fin = [V((0, 5.5, 2.55)), V((0, 9.0, 2.35)), V((0, 9.7, 7.6)), V((0, 8.75, 7.75)), V((0, 8.35, 7.35)), V((0, 8.05, 6.2))]; slab(s, fin, .20); li = s.lamp((0, 9.2, 7.6))
    slab(s, [V(p) for p in ((.55, 7.2, 1.95), (3.5, 8.0, 2.05), (3.4, 9.0, 2.05), (.4, 9.1, 2.0))], .13); slab(s, [V(p) for p in ((-.6, 7.3, 1.9), (-2.4, 8.2, .1), (-2.2, 9.2, .0), (-.4, 9.0, 1.9))], .13)                # one tailplane holds, one hangs to the snow
    slab(s, [V(p) for p in ((-3.0, .3, .04), (-3.1, 1.25, .10), (-4.75, 1.3, .30), (-4.6, .35, .24))], .07); bed(s, .82, 1.45)
    way = lambda p: max(.10, min(1, (abs(p.y-2.45)-.55)/.8)) if p.x < 0 else 1.
    bank(w, 1.9, .1, 7.4, lambda a: 1.0-.35*math.cos(a)+.20*math.sin(2*a), 8, (ys, k, dz, 3), way); roof(w, G, (1, 2, 3, 4, 5), range(6, 13), .20, 9, holes=TEAR | DOOR)
    r = random.Random(4); R_ = [[(-1.35, 1.75, .06), (-1.35, 2.45, .06), (-1.35, 3.15, .06)], [(-1.62, 1.72, 1.02), (-1.60, 2.45, 1.28), (-1.62, 3.18, 1.10)], [(-2.05, 1.6, 1.05), (-2.1, 2.45, 1.32), (-2.05, 3.3, 1.08)], [(-2.75, 1.4, .62), (-2.85, 2.45, .74), (-2.75, 3.5, .60)], [(-4.0, 1.1, -.08), (-4.2, 2.45, -.08), (-4.0, 3.8, -.08)]]          # the drift in the door
    for a, b in zip(R_, R_[1:]):
        for i in range(2): pl.face([V(a[i]), V(a[i+1]), V(b[i+1]), V(b[i])], [(0, 0)]*4, SN)
    for i in (0, 2): e = [V(x[i]) for x in R_]; b = [V((p.x, p.y, -.1)) for p in e]; [pl.face(([b[j], e[j], e[j+1], b[j+1]] if i else [b[j], b[j+1], e[j+1], e[j]]), [(0, 0)]*4, SN) for j in range(4)]
    return s, w, pl, li, dict(look="T", floor=(-1.30, 1.30, .35, 5.2), bed=(.82, 1.45), fire=(-.25, 3.75), man=(-.55, 2.3), G=G, gone=DOOR | TEAR)
LOOK = dict(N=nose, T=tail)
def smooth(o):
    import bmesh; q = bmesh.new(); q.from_mesh(o.data); bmesh.ops.remove_doubles(q, verts=q.verts, dist=.002); bmesh.ops.recalc_face_normals(q, faces=q.faces)
    up = sum(f.normal.z*f.calc_area() for f in q.faces)
    if up < 0: bmesh.ops.reverse_faces(q, faces=q.faces)
    q.to_mesh(o.data); q.free(); return o
def make_w(k, mats, link):
    """-> [steel, snow, door drift or none], lamp place, facts"""
    s, w, pl, li, f = LOOK[k](); n = "Small_Wreck_"+k; T = [obj(s, n, mats, link), smooth(obj(w, n+"_Snow", mats, link))]
    if pl: T.append(smooth(obj(pl, n+"_DoorSnow", mats, link)))
    return T, li, f
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; os.makedirs(O, exist_ok=True); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); ms = [bpy.data.materials.new(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark", "Steel_Plate_Dark_NoSnow")]; Lk = bpy.context.scene.collection.objects.link
    for k in LOOK:
        T, li, f = make_w(k, ms, Lk); n = "Small_Wreck_"+k; s = LOOK[k]()[0]; me = bpy.data.meshes.new("COL"); me.from_pydata(s.v, [], s.F); c = bpy.data.objects.new("COL_"+n, me); Lk(c); E = [c]
        for t, p in (("LIGHT_", li), ("FIRE_", (*f["fire"], .05)), ("BED_", (*f["bed"], .47))): e = bpy.data.objects.new(t+n, None); e.location = p; Lk(e); E.append(e)
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in T+E]; bpy.context.view_layer.objects.active = T[0]; bpy.context.view_layer.update()
        for o in T: o.data.calc_loop_triangles(); print("WRECK", o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions], "lamp", [round(q, 1) for q in li])
        bpy.ops.export_scene.fbx(filepath=f"{O}/{n}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
