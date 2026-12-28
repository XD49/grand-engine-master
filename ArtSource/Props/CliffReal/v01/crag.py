# ART-CLIFF-REAL-1: a crag built the way rock breaks. Layers (beds) run through the whole hill at one tilt; long cracks cut them into blocks; blocks have fallen out, so ledges and overhangs are left where they were.
# Three buttresses, each turned its own way, with snow gullies between. Nothing here is a wall: the hill's snow slope runs through, the rock stands out of it.   Metres, Z up, looks to -Y.
import bpy, math, random, numpy as np, openvdb as vdb
from mathutils import Vector as V
VX = .12; LO = np.array((-20., -6., -1.6)); HI = np.array((20., 17., 16.4)); N = np.round((HI-LO)/VX).astype(int); DIP, DIPY = math.tan(math.radians(9)), math.tan(math.radians(-7))    # the layers climb to the right by 9 degrees and sink into the hill by 7
sm = lambda a, b, x: (lambda t: t*t*(3-2*t))(np.clip((np.asarray(x, float)-a)/(b-a), 0, 1))
# name, middle x and y of its foot, turned (degrees, + = looks to the right), width, height, lean back per metre, seed
BUT = [("main", 1.2, -.8, 10, 9.8, 13.2, .30, 7), ("left", -9.9, 1.2, -22, 7.0, 9.6, .36, 3), ("right", 12.2, 1.9, 30, 6.6, 8.6, .36, 12), ("low", -14.8, 3.4, -44, 4.6, 6.6, .42, 5), ("knob", 4.6, -2.6, 34, 3.4, 4.2, .34, 9), ("rib", -3.2, .9, -30, 3.0, 9.0, .34, 15)]
GUL = [(-5.6, 1.5, 1.), (7.7, 1.3, .5)]                                  # the two gullies: middle x, half width, how much snow spills out
def ground(x, y):
    """the snow of the hill. The game's own ground should do this; it is here for the pictures and for cutting off what is buried"""
    x, y = np.asarray(x, float), np.asarray(y, float); n = .5*np.sin(.21*x+.13*y+1)+.35*np.sin(.41*x-.31*y+2)+.15*np.sin(.9*x+.7*y); t = np.clip((y+1.2+.8*n)/16, 0, 1); up = 11.4*t*t*(3-2*t)+.06*np.maximum(y-16, 0); up = up-.05*np.clip(-y-3, 0, 60)*1.0+.22*n
    for gx, w, s in GUL:
        d = y+1; r = np.abs(x-gx-.10*np.minimum(d, 0)); half = 1.7+.62*np.clip(-d, 0, 9); cone = s*3.1*np.clip(1-(-d)/7.5, 0, 1)*sm(1., 0., r/half/1.25)*(d < 0)+s*3.1*sm(1., 0, r/2.6)*np.clip(1-d/9, 0, 1)*(d >= 0); up = up+cone
    return up
def bedlines(r):
    z, L = -3.4, []
    while z < 19: L.append(z); z += r.choice((.55, .8, 1.15, 1.5, 1.9, 2.3))*r.uniform(.85, 1.15)
    return L
BEDS = bedlines(random.Random(21))
def blocks(only=None):
    """every block as its planes (n, d): inside where n.p <= d"""
    out = []
    for name, cx, cy, turn, W, Hh, lean, seed in BUT:
        if only and name not in only: continue
        r = random.Random(seed); a = math.radians(turn); O = V((cx, cy, 0)); F = V((math.sin(a), -math.cos(a), 0)); U = V((math.cos(a), math.sin(a), 0)); u, cut = -W/2, []
        while u < W/2-.4: cut.append(u); u += r.choice((.8, 1.1, 1.4, 1.8, 2.4))*r.uniform(.85, 1.15)
        cut.append(W/2); sk = r.uniform(-.10, .10); K = len(cut)-1; walk = 0; skew = r.uniform(-.2, .2)*W; run = {}; nz_ = lambda d: V((-DIP, -DIPY, 1)).normalized()
        for k in range(1, len(BEDS)):                                    # ledges: one layer has lost its upper blocks over a few neighbours, then the ledge runs out
            if BEDS[k]-BEDS[max(run, default=0)] > 1.1 and r.random() < .72: n = max(2, round(K*r.uniform(.3, .65))); a_ = r.randrange(-1, K-n+2); dd = r.uniform(1.0, 1.55); run[k] = {q: dd*r.uniform(.8, 1.15) for q in range(a_, a_+n)}
        for i in range(K):
            um = (cut[i]+cut[i+1])/2; f = 0; e = abs(um)/(W/2); round_ = -2.6*e**2.2*(1+.25*r.random()); walk = .6*walk+r.uniform(-.6, .5); top = Hh*(1-.42*abs((um+skew)/(W/2))**3)+min(walk, .5); back = r.uniform(-.25, .25); su = sk+r.uniform(-.05, .05); s0 = sk
            for k in range(len(BEDS)-1):
                z0, z1 = BEDS[k], BEDS[k+1]; zc = z0+(cx+U.x*um)*DIP; th = z1-z0
                if zc+th*.35 > top: break
                L_ = run.get(k, {}).get(i, 0); keep_ = i in run.get(k+1, {})                 # keep_: a ledge lies on this block, so its top stays whole
                if k and zc > .2: back += L_ or (-.42*r.random() if r.random() < .42 else r.uniform(-.05, .10))                       # a ledge, an overhang, or hardly a step
                want = lean*max(zc, 0); back += 0 if L_ else .30*(want-back) if back < want-.9 else .30*(want-back) if back > want+.7 else 0; f = round_-back
                near = top-zc < 2.6; w = cut[i+1]-cut[i]; eL, eR = (r.uniform(-.5, .7) if i == 0 else 0), (r.uniform(-.7, .5) if i == K-1 else 0); parts = [(cut[i]+eL, cut[i+1]+eR, z0, z1)]          # the ends are broken too, never one flat side                       # weak places break small: near the top, and here and there
                if w > 1.2 and r.random() < (0 if near else .28): c = cut[i]+w*r.uniform(.35, .65); parts = [(cut[i]+eL, c, z0, z1), (c, cut[i+1]+eR, z0, z1)]
                if th > 1.5 and r.random() < .22: q = r.randrange(len(parts)); a_, b_, _, _ = parts[q]; m_ = z0+th*r.uniform(.35, .65); parts[q:q+1] = [(a_, b_, z0, m_), (a_, b_, m_, z1)]
                for a_, b_, y0, y1 in parts:
                    fp = f+(r.uniform(-.30, .16) if len(parts) > 1 else 0); uc = (a_+b_)/2; zp = zc-z0+(y0+y1)/2; P = []; tu, tz = r.uniform(-.24, .24)*(.5 if keep_ else 1), 0 if keep_ else r.uniform(-.06, .16); nf = (F+U*tu+V((0, 0, tz))).normalized(); P.append((nf, nf.dot(O+U*uc+F*fp+V((0, 0, zp)))))
                    nu = lambda s, sg: ((U*sg+F*(r.uniform(-.05, .28) if (i == 0 and sg < 0) or (i == K-1 and sg > 0) else 0)+V((0, 0, -s*sg))).normalized()); s1 = su if b_ == cut[i+1] else (s0+su)/2+r.uniform(-.06, .06); s2 = s0 if a_ == cut[i] else (s0+su)/2+r.uniform(-.06, .06); g = .012
                    P.append((nu(s1, 1), nu(s1, 1).dot(O+U*(b_-g)))); P.append((nu(s2, -1), nu(s2, -1).dot(O+U*(a_+g))))
                    n = V((-DIP+r.uniform(-.03, .03), -DIPY+r.uniform(-.05, .04), 1)).normalized(); c = O+U*uc+F*fp; c.z = y1+c.x*DIP+c.y*DIPY; P.append((n, n.dot(c))); n = V((-DIP, -DIPY, 1)).normalized(); P.append((-n, -n.dot(V((0, 0, y0-.22))))); P.append((-F, -F.dot(O+F*(fp-r.uniform(7., 8.)))))
                    for _ in range(1+(near and r.random() < .6)):
                        if not keep_ and r.random() < (.25 if near else .38):              # a corner has split off
                            sg = r.choice((-1, 1)); q = (F*r.uniform(.5, 1)+U*sg*r.uniform(.5, 1)+V((0, 0, r.uniform(-.1, 1.2)))).normalized(); c = O+U*(uc+sg*(b_-a_)/2)+F*fp+V((0, 0, zp+(y1-y0)*.4)); P.append((q, q.dot(c)-r.uniform(.12, .55)))
                    out.append(P)
            s0 = su
    r = random.Random(77)
    for k in range(0 if only else 26):                                                  # what has fallen: blocks lying in the cones and at the foot, half under the snow
        gx = r.choice((-5.6, -5.6, 7.7, 1.0, -10)); x, y = gx+r.gauss(-.3, 1.9), r.uniform(-5.4, -2.4); s = r.choice((.28, .35, .45, .6, .95)); c = V((x, y, float(ground(x, y))+s*.12)); P = []
        for q in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1), (1, 1, 1), (-1, .5, 1), (.4, -1, .8)): n = (V(q).normalized()+V((r.uniform(-.35, .35), r.uniform(-.35, .35), r.uniform(-.35, .35)))).normalized(); P.append((n, n.dot(c)+s*r.uniform(.5, .95)))
        out.append(P)
    return out
def field(only=None):
    f = np.full(N, .5, np.float32); ax = [LO[i]+VX*np.arange(N[i]) for i in range(3)]
    for P in blocks(only):
        # corners of the block, to know where to look
        C = [];
        for a in range(len(P)):
            for b in range(a+1, len(P)):
                for c in range(b+1, len(P)):
                    M = np.array([P[a][0], P[b][0], P[c][0]]); d = np.linalg.det(M)
                    if abs(d) < 1e-3: continue
                    p = np.linalg.solve(M, [P[a][1], P[b][1], P[c][1]])
                    if all(np.dot(n, p) <= q+1e-3 for n, q in P): C.append(p)
        if not C: continue
        C = np.array(C); i0 = np.clip(((C.min(0)-LO)/VX-7).astype(int), 0, N); i1 = np.clip(((C.max(0)-LO)/VX+8).astype(int), 0, N)
        if (i1 <= i0).any(): continue
        X, Y, Z = np.meshgrid(*[ax[i][i0[i]:i1[i]] for i in range(3)], indexing="ij"); m = np.full(X.shape, -9., np.float32)
        X, Y, Z = X+.15*np.sin(.9*Z+.5*Y+.3*X)+.05*np.sin(4.1*Z+2.7*X), Y+.17*np.sin(.8*X+.7*Z+2)+.06*np.sin(3.6*X-3.1*Z), Z+.16*np.sin(.75*X+.6*Y+4)+.05*np.sin(3.9*X+2*Y)           # no line in rock is ruler straight
        for n, q in P: m = np.maximum(m, n.x*X+n.y*Y+n.z*Z-q)
        s = tuple(slice(i0[i], i1[i]) for i in range(3)); f[s] = np.minimum(f[s], m)
    return np.clip(f, -.5, .5), ax
def blur(f, n=1):
    for _ in range(n):
        for a in range(3): f = (np.roll(f, 1, a)+2*f+np.roll(f, -1, a))/4
    return f
def mesh(f, name, tris, keep, small=90):
    g = vdb.FloatGrid(.5); g.copyFromArray(f.astype(np.float32)); p, t, q = g.convertToPolygons(0., 0.) if False else (lambda r: r if len(r) == 3 else (r[0], np.zeros((0, 3), int), r[1]))(g.convertToPolygons(0.)); p = p*VX+LO
    F = [tuple(int(j) for j in i) for i in t]+[tuple(int(j) for j in i) for i in q]; me = bpy.data.meshes.new(name); me.from_pydata(p.tolist(), [], F); me.update(); o = bpy.data.objects.new(name, me); bpy.context.scene.collection.objects.link(o)
    import bmesh; b = bmesh.new(); b.from_mesh(me); b.verts.ensure_lookup_table(); co = np.array([v.co for v in b.verts]); k = keep(co); bmesh.ops.delete(b, geom=[x for x in b.faces if not any(k[v.index] for v in x.verts)], context="FACES")
    seen = set(); [bmesh.ops.delete(b, geom=isl, context="VERTS") for isl in islands(b) if len(isl) < small]; bmesh.ops.recalc_face_normals(b, faces=b.faces) if False else None; b.to_mesh(me); b.free()
    n = sum(len(x.vertices)-2 for x in me.polygons); m = o.modifiers.new("d", "DECIMATE"); m.ratio = min(1, tris/n); m.use_collapse_triangulate = True; dg = bpy.context.evaluated_depsgraph_get(); me2 = bpy.data.meshes.new_from_object(o.evaluated_get(dg)); o.modifiers.clear(); o.data = me2; print("MESH", name, n, "->", len(me2.polygons)); return o
def islands(b):
    todo = set(b.verts); L = []
    while todo:
        s = [todo.pop()]; I = list(s)
        while s:
            v = s.pop()
            for e in v.link_edges:
                w = e.other_vert(v)
                if w in todo: todo.discard(w); s.append(w); I.append(w)
        L.append(I)
    return L
def trim(o, d=.5):
    """what lies deeper than half a metre under the snow is cut off after the thinning, so the lower edge stays buried"""
    import bmesh; b = bmesh.new(); b.from_mesh(o.data); bmesh.ops.delete(b, geom=[f for f in b.faces if all(v.co.z < float(ground(v.co.x, v.co.y))-d for v in f.verts)], context="FACES"); b.to_mesh(o.data); b.free(); print("TRIM", o.name, len(o.data.polygons))
def shift(f, k): g = np.full_like(f, .5); g[:, :, k:] = f[:, :, :-k]; return g
def crag(rock=7000, snow=3000):
    f, ax = field(); print("SOLID %.0f m3" % ((f < 0).sum()*VX**3)); X, Y = np.meshgrid(ax[0], ax[1], indexing="ij"); G = ground(X, Y)[:, :, None]-ax[2][None, None, :]          # > 0 under the snow
    R = mesh(blur(f), "Crag_A", rock, lambda c: c[:, 2] > ground(c[:, 0], c[:, 1])-1.6); trim(R)
    s = blur(np.minimum.reduce([shift(f, k) for k in (1, 2, 3)]), 2)+.15; s = np.maximum(s, G-.05); at = lambda c, h: h[tuple(np.clip(np.round((c-LO)/VX).astype(int), 0, N-1).T)]
    S = mesh(s, "Crag_A_Snow", snow, lambda c: (at(c, f) > -.05), 160); return R, S
PIECES = dict(P1=(("main", "knob"), 3000, 1300), P2=(("left", "rib"), 2000, 900), P3=(("right",), 1200, 500), P4=(("low",), 800, 350))
def pieces():
    """the same crag as four loose lumps, each cut off 2.5 m under the snow, so that it can be turned and sunk elsewhere"""
    for n, (only, a, b) in PIECES.items():
        f, ax = field(only); R = mesh(blur(f), "Crag_"+n, a, lambda c: c[:, 2] > ground(c[:, 0], c[:, 1])-2.5); s = blur(np.minimum.reduce([shift(f, k) for k in (1, 2, 3)]), 2)+.15
        at = lambda c, h: h[tuple(np.clip(np.round((c-LO)/VX).astype(int), 0, N-1).T)]; S = mesh(s, "Crag_"+n+"_Snow", b, lambda c: (at(c, f) > -.05) & (c[:, 2] > ground(c[:, 0], c[:, 1])-2.), 160); x, y = next((q[1], q[2]) for q in BUT if q[0] == only[0])
        for o in (R, S): o.data.transform(__import__("mathutils").Matrix.Translation((-x, -y-2, 0)))
if __name__ == "__main__":
    import sys, os; H = os.path.dirname(os.path.abspath(__file__)); bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); T = crag(); pieces(); bpy.ops.wm.save_as_mainfile(filepath=H+"/Crag_v01.blend", compress=True)
