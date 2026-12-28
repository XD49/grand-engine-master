# ART-SLEEPER-ICE-1: the first sleeper of ../v01 with its ice in four stages, each with its own snow, a low drift nobody can walk up, and a far version. Same machine, same pivot, same places.
# Export: blender -b --factory-startup -P sleeper_ice.py -- <folder>        Check the way up: ... -- check
import sys, os, math, random; HI_ = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HI_+"/../v01"]; import sleeper_site as S1; from sleeper_site import *
# stage: thickness, top at the face / sides / back, how far the heat has eaten down in front of the core, unevenness, icicles, snow left on the steel
ST = {1: (1.12, 2.02, .95, 1.10, .00, .24, 1.0, 1.0), 2: (.80, 1.86, .84, 1.00, .78, .22, .8, .78), 3: (.52, 1.50, .66, .88, 1.22, .24, .45, .5), 4: (.34, .66, .36, .55, .75, .24, .0, .22)}
N_ = 26
def tops(k, n=N_):
    """how high the ice stands in each of n directions. The fire is in front (-Y), so the ice goes there first"""
    _, F, Sd, Bk, dip, jit, _, _ = ST[k]; r = random.Random(2); J = [r.uniform(-1.2, .7) for _ in range(N_)]; T = []
    for i in range(n):
        a = 2*math.pi*i/n; c, q = math.cos(a), math.sin(a); u = math.degrees(math.atan2(c, -q)); j = J[round(i*N_/n) % N_]*jit*(1 if q > -.75 or k > 2 else .4)
        T.append(max(.0, F*max(0, -q)**2+Bk*max(0, q)+Sd*abs(c)+j-dip*math.exp(-((u-4)/26)**2)))
    return T
def shell4(k, n=N_):
    t, *_, ic, _ = ST[k]; s = Shape(); r = random.Random(2); T = tops(k, n); RG = []
    for m, (hh, out) in enumerate(((-.35, .62), (.10, .52), (.40, .27), (.74, .15), (1., .05), (1.02, -.35))):
        row = []
        for i in range(n):
            a = 2*math.pi*i/n; c, q = math.cos(a), math.sin(a); e = (abs(c/1.62)**4+abs(q/1.42)**4)**(-1/4); z = hh*T[i] if hh > 0 else hh; d = e+(out*t if out > 0 else out)*(1+.5*math.sin(5*a+m)+.35*math.sin(9*a+2))+r.uniform(-.05, .05)*t; row.append(V((d*c, d*q, z)))
        RG.append(row)
    for A, B in zip(RG, RG[1:]):
        for i in range(n):
            j = (i+1) % n
            if max(T[i], T[j]) < .16: continue                       # thawed through: open snow there
            P = [A[i], A[j], B[j], B[i]]; u = [(i*.5, A[i].z), (i*.5+.5, A[j].z), (i*.5+.5, B[j].z), (i*.5, B[i].z)]; s.face([P[0], P[1], P[2]], u[:3], 0); s.face([P[0], P[2], P[3]], [u[0], u[2], u[3]], 0)
    for i in range(15 if ic else 0):
        x = -1.75+i*.25; L = r.uniform(.12, .55)*(1 if abs(x) > .75 else .35)*ic; y = -.98-.04*r.random(); z = 1.72 if abs(x) > .75 else 1.95; w = .05+.05*L
        if ic < 1 and r.random() > ic+.1: continue
        for a, b in (((-w, 0), (w, 0)), ((w, 0), (0, w*1.6)), ((0, w*1.6), (-w, 0))): s.face([V((x+a[0], y+a[1], z)), V((x+.02, y, z-L)), V((x+b[0], y+b[1], z))], [(0, 0)]*3, 0)
    r = random.Random(40+k)
    for i in range((0, 0, 3, 6, 7)[k]):                              # pieces that have slid off and lie at the foot
        a = math.radians(-90+(r.uniform(18, 75) if i % 2 else -r.uniform(18, 75))); q = V((math.cos(a)*r.uniform(1.75, 2.15), math.sin(a)*r.uniform(1.65, 1.95), .06)); z = r.uniform(.10, .24)*(1 if k > 2 else .8); Q = [q+V((math.cos(b+a)*z*r.uniform(.7, 1.3), math.sin(b+a)*z*r.uniform(.7, 1.3), -.08)) for b in (0, 1.6, 3.1, 4.7)]; U = [p.lerp(q, .45)+V((0, 0, z*r.uniform(.8, 1.4))) for p in Q]
        for a_ in range(4): b_ = (a_+1) % 4; s.face([Q[a_], Q[b_], U[b_], U[a_]], [(0, 0), (.3, 0), (.3, .3), (0, .3)], 0)
        s.face(U, [(0, 0), (.3, 0), (.3, .3), (0, .3)], 0)
    return s
def low(x, y):
    """the snow round it, now without the long ramp: it reaches the lower hull and stops there"""
    b = math.exp(-(max(0, abs(x+.35)-1.1)/1.25)**2); h = .62*b*(math.exp(-(max(0, y-1.35)/1.5)**2) if y > .9 else math.exp(-((.9-y)/.55)**2)); h += .44*math.exp(-((x+2.55)/.8)**2-((y+.2)/1.5)**2)+.34*math.exp(-((x-2.6)/.7)**2-((y-.2)/1.3)**2); return h+.30*math.exp(-((abs(x)-2.1)/.5)**2-((y+1.45)/.6)**2)+.12*math.exp(-(x/1.6)**2-((y+1.75)/.45)**2)
def drift():
    w = Shape(); r = random.Random(8); X = [-5.6, -4.4, -3.4, -2.8, -2.3, -1.8, -1.3, -.7, 0, .6, 1.2, 1.7, 2.2, 2.7, 3.3, 4.4]; Y = [-2.9, -2.1, -1.5, -.9, -.3, .3, .8, 1.2, 1.7, 2.4, 3.3, 4.4]; g = []; m = len(Y)
    for x in X:
        for y in Y: e = x in (X[0], X[-1]) or y in (Y[0], Y[-1]); g.append(V((x+r.uniform(-.1, .1), y+r.uniform(-.1, .1), -.5 if e else low(x, y)-.06+r.uniform(-.02, .04))))
    for i in range(len(X)-1):
        for j in range(m-1): w.face([g[i*m+j], g[(i+1)*m+j], g[(i+1)*m+j+1], g[i*m+j+1]], [(0, 0)]*4, SN)
    return w
def snow4(k, n=N_):
    """the snow that goes with the ice: the cushions on the steel, and the snow lying on the ice's upper edge away from the fire"""
    w = Shape(); r = random.Random(8); q_ = ST[k][7]; t = ST[k][0]
    def cap(P, h, side):                                             # it melts from the fire's side: the front corners draw back first
        P = [V(p) for p in P]; c = sum(P, V((0, 0, 0)))/len(P); back = max(p.y for p in P); sh = 1-q_; P = [p.lerp(V((c.x, max(c.y, back-.25), c.z)), sh*(.85 if p.y < c.y else .35)) for p in P]; P = [V((p.x, p.y, p.z)) for p in P]; c = sum(P, V((0, 0, 0)))/len(P); h *= .45+.55*q_; T_ = [p.lerp(c, .28)+V((0, 0, h*r.uniform(.8, 1.1))) for p in P]; m = len(P)
        for i in range(m): j = (i+1) % m; w.face([P[i], P[j], T_[j], T_[i]], [(0, 0)]*4, SN)
        w.face(T_, [(0, 0)]*m, SN)
    cap(((-1.3, -.15, 2.05), (-.5, .1, 2.24), (.45, .0, 2.12), (1.2, .1, 2.08), (1.0, 1.0, 1.72), (-.2, 1.2, 1.80), (-1.15, .95, 1.86)), .22, 0); cap(((-1.70, -.80, 1.96), (-.85, -.95, 2.30), (-.85, .3, 2.40), (-1.70, -.35, 2.02)), .13, 1)
    if k < 4: cap(((.80, -.90, 2.12), (1.62, -.80, 1.68), (1.68, .15, 1.76), (.88, .45, 2.26)), .15, 1)
    if k < 3: D = V((.30, -.33, 2.42)); cap([D+V((.46*math.cos(a), .42*math.sin(a), .0)) for a in [2*math.pi*i/8 for i in range(8)]], .17, 0)
    T = tops(k, n)
    for i in range(n):                                               # on the ice's edge
        j = (i+1) % n; a = [2*math.pi*q/n for q in (i, j)]
        if min(T[i], T[j]) < .3 or min(math.sin(q) for q in a) < (-1.01 if k == 1 else -.55 if k == 2 else -.2): continue
        R = [[(abs(math.cos(b)/1.62)**4+abs(math.sin(b)/1.42)**4)**(-1/4)+o for o in ((.17 if math.sin(b) > -.5 else .06)*t, .02, -.34)] for b in a]; Z = [[T[q]+h for h in (-.10, .07+.05*q_, .10)] for q in (i, j)]; P = [[V((R[s][m]*math.cos(a[s]), R[s][m]*math.sin(a[s]), Z[s][m])) for m in range(3)] for s in (0, 1)]
        for m in (0, 1): w.face([P[0][m], P[1][m], P[1][m+1], P[0][m+1]], [(0, 0)]*4, SN)
    return w
def far():
    """everything in one mesh for 100 m and more: the machine's outline and the snow. The ice is a second part and the core a third, because both change"""
    s = Shape(); Q = Matrix.Rotation(math.radians(5), 3, "Y"); c0 = V((0, 0, .9)); s.warp = lambda p: c0+Q @ (p-c0)
    loft(s, [box8(-1.12, 1.02, .25, 1.95), box8(-.3, 1.36, -.05, 2.18), box8(1.25, .80, .3, 1.6)])
    for x in (-1, 1):
        q = [V((x*p[0], p[1], p[2])) for p in ((.72, -1.05, 2.16), (1.75, -.92, 1.74), (1.80, .1, 1.80), (.80, .62, 2.32))]; slab(s, q if x > 0 else q[::-1], .14); s.beam((x*1.80, -.9, 1.45), (x*1.84, .1, 1.5), .16, .62, m=PL)
    D = V((.12, -.35, 2.12)); H = Matrix.Rotation(math.radians(14), 3, "X"); loft(s, [[D+H @ V((r*math.cos(math.pi*i/3), r*math.sin(math.pi*i/3), z)) for i in range(6)] for r, z in ((.60, -.08), (.62, .22), (.22, .55))]); s.warp = lambda p: p
    for a, k, f, w in (((1.35, -.55, 1.25), (2.05, -1.35, 1.55), (1.95, -1.95, -.35), .42), ((-1.35, -.45, 1.05), (-2.10, -1.05, 1.15), (-2.35, -1.75, -.45), .42), ((1.2, .75, 1.0), (2.05, 1.35, 1.30), (2.35, 1.95, -.4), .40), ((-1.2, .75, .8), (-1.95, 1.55, .75), (-2.3, 2.0, -.5), .40)): s.beam(a, k, w, w*1.15, m=PL, b2=w*.9, ends=False); s.beam(V(k)+V((0, 0, w*.5)), f, w*.86, w, m=PL, b2=w*.45)
    for x, y0, h in ((.62, .75, 2.95), (.92, .55, 2.55)): s.beam((x, y0, 1.95), (x+.14, y0+.10, h), .20, v0=.25)
    s.beam((-.5, .9, 1.9), (-1.05, 1.0, 2.75), .09, v0=.03, b2=.05, ends=False); s.beam((-1.05, 1.0, 2.75), (-.78, 1.1, 2.98), .05, v0=.03, ends=False)
    for P, h in ((((-1.3, -.15, 2.05), (.0, .1, 2.20), (1.2, .1, 2.08), (1.0, 1.0, 1.72), (-1.15, .95, 1.86)), .20), (((-1.70, -.80, 1.96), (-.85, -.95, 2.30), (-.85, .3, 2.40), (-1.70, -.35, 2.02)), .13), (((.80, -.90, 2.12), (1.62, -.80, 1.68), (1.68, .15, 1.76), (.88, .45, 2.26)), .15), (((.76, -.33, 2.42), (.3, .09, 2.42), (-.16, -.33, 2.42), (.3, -.75, 2.42)), .16)):
        P = [V(p) for p in P]; c = sum(P, V((0, 0, 0)))/len(P)+V((0, 0, h)); m = len(P)
        for i in range(m): s.face([P[i], P[(i+1) % m], c], [(0, 0)]*3, SN)
    X = [-5, -3.2, -2.3, -1.2, 0, 1.2, 2.2, 3.2, 4.4]; Y = [-2.7, -1.5, -.4, .9, 1.9, 3.8]; g = [V((x, y, -.4 if x in (X[0], X[-1]) or y in (Y[0], Y[-1]) else low(x, y)-.04)) for x in X for y in Y]; m = len(Y)
    for i in range(len(X)-1):
        for j in range(m-1): s.face([g[i*m+j], g[(i+1)*m+j], g[(i+1)*m+j+1], g[i*m+j+1]], [(0, 0)]*4, SN)
    return s
def far_ice():
    """a dull shell for the far version, shown while the ice is whole or three quarters"""
    s = Shape(); n = 13; T = tops(1, n)
    for m0, m1, o0, o1 in ((-.2, .45, .30, .20), (.45, .94, .20, -.05)):
        for i in range(n):
            j = (i+1) % n; P = []
            if m1 > .5 and i == 9: continue                          # the core's window stays open
            for q, h, o in ((i, m0, o0), (j, m0, o0), (j, m1, o1), (i, m1, o1)): a = 2*math.pi*q/n; c, e_ = math.cos(a), math.sin(a); d = (abs(c/1.62)**4+abs(e_/1.42)**4)**(-1/4)+o; P.append(V((d*c, d*e_, h*T[q] if h > 0 else h)))
            s.face(P, [(0, 0)]*4, 0)
    return s
def make4(k, mats, ice, core, link):
    """k = 1..4 the stage, 0 = the ice is off"""
    T = dict(steel=obj(machine(), "Sleeper1", mats, link), drift=smooth(obj(drift(), "Sleeper1_Drift", mats, link)), core=smooth(obj(ball(), "Sleeper1_Core", [core], link)))
    if k: T.update(ice=obj(shell4(k), f"Sleeper1_Ice_{k}", [ice], link), snow=obj(snow4(k), f"Sleeper1_IceSnow_{k}", mats, link))
    return T
def check():
    """from the flat snow, walking only: slopes to 42 degrees and steps to .30 m (the game's own numbers), then once more with steps to .50"""
    import numpy as np; from collections import deque; from mathutils.bvhtree import BVHTree
    for nm, DR in (("v01", S1.snow), ("v02", drift)):
        v, F = [], []
        for s in [machine(), DR()]+([snow4(1)] if nm == "v02" else []): k = len(v); v += [V(q) for q in s.v]; F += [[i+k for i in f] for f in s.F]
        T = BVHTree.FromPolygons(v, F); G = .1; X = np.arange(-8, 7, G); Y = np.arange(-5, 7.5, G); fl = {}
        for i, x in enumerate(X):
            for j, y in enumerate(Y):
                z = 6.; L = [0.]
                for _ in range(20):
                    h = T.ray_cast(V((x, y, z)), V((0, 0, -1)))
                    if h[0] is None or h[0].z < .01: break
                    if abs(h[1].z) > math.cos(math.radians(42)) and T.ray_cast(h[0]+V((0, 0, .03)), V((0, 0, 1)), 1.2)[0] is None: L.append(h[0].z)          # a floor needs 1.2 m of free room over it, so nothing inside the hull counts
                    z = h[0].z-.02
                top = T.ray_cast(V((x, y, 6)), V((0, 0, -1)))[0]; fl[i, j] = [q for q in L if q > 0 or top is None or top.z < .05]
        for step in (.30, .50):
            seen = {(0, 0, 0.)}; Q = deque(seen)
            while Q:
                i, j, z = Q.popleft()
                for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                    for q in fl.get((i+a, j+b), ()):
                        if q-z <= max(step, .1) and z-q < 1.5 and (i+a, j+b, q) not in seen: seen.add((i+a, j+b, q)); Q.append((i+a, j+b, q))
            hi = max(seen, key=lambda c: c[2]); roof = max(q for L in fl.values() for q in L); print("WALK", nm, "steps to %.2f m: highest place reached %.2f m at %.1f %.1f" % (step, hi[2], X[hi[0]], Y[hi[1]]), "| the highest flat place there is %.2f" % roof)
if __name__ == "__main__":
    if sys.argv[-1] == "check": check(); sys.exit()
    import bpy; O = sys.argv[sys.argv.index("--")+1]; nm = bpy.data.materials.new; ms = [nm(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark", "Steel_Plate_Dark_NoSnow")]; ice, cg, icf = nm("Ice_Clear"), nm("Core_Glow"), nm("Ice_Far")
    def out(name, E):
        for o in E:
            if o.type == "MESH": o.data.calc_loop_triangles(); print("SLEEPER4", name, o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions], "from the pivot", [round(q, 2) for q in o.location])
        bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in E]; bpy.context.view_layer.update(); bpy.ops.export_scene.fbx(filepath=f"{O}/{name}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); Lk = bpy.context.scene.collection.objects.link; T = make4(1, ms, ice, cg, Lk); E = list(T.values())
    for k in (2, 3, 4): E += [obj(shell4(k), f"Sleeper1_Ice_{k}", [ice], Lk), obj(snow4(k), f"Sleeper1_IceSnow_{k}", ms, Lk)]
    for s, n in ((machine(), "COL_Sleeper1"), (drift(), "COL_Sleeper1_Drift")): me = bpy.data.meshes.new(n); me.from_pydata(s.v, [], s.F); c = bpy.data.objects.new(n, me); Lk(c); E.append(c)
    for n, p in (("CORE", CORE), ("FIRE", (*FIRE, 0)), ("LOGPILE", (*PILE, 0))): e = bpy.data.objects.new(n+"_Sleeper1", None); e.location = p; Lk(e); E.append(e)
    out("Sleeper1_v2", E); out("Sleeper1_Far", [obj(far(), "Sleeper1_Far", ms, Lk), obj(far_ice(), "Sleeper1_Far_Ice", [icf], Lk)])
