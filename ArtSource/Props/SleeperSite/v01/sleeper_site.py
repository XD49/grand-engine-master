# ART-SLEEPER-SITE-1: a grey stand-in for the first sleeper, its ice, its core, the snow on it. Metres, z = 0 is the snow, its face (the fire) to -Y.
# The numbers are the siege playground's: machine 3.2 wide, 2.4 deep, about 2.2 high; the core 1.21 up in the face; the fire spot 2.2 m in front of the face; the log pile 2.4 m to the side of the fire.
# Export: blender -b --factory-startup -P sleeper_site.py -- <folder>
import sys, os, math, random; HA = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HA+"/../../SmallSigns/v01", HA+"/../../SmallWreck/v01"]; import wreck, signs; from wreck import *
CORE, FACE, FIRE, PILE = V((0, -1.25, 1.21)), -1.2, (0., -3.4), (-2.4, -3.4)
def loft(s, R, m=PL, closed=True):
    """skins between rings of equal length; the ends are closed"""
    n = len(R[0]); per = [0]
    for i in range(n): per.append(per[-1]+(R[0][(i+1) % n]-R[0][i]).length)
    L = 0
    for A, B in zip(R, R[1:]):
        D = (sum(B, V((0, 0, 0)))-sum(A, V((0, 0, 0)))).length/n
        for i in range(n): j = (i+1) % n; s.face([A[i], A[j], B[j], B[i]], [(per[i], L), (per[i+1], L), (per[i+1], L+D), (per[i], L+D)], m)
        L += D
    if closed: s.face(R[0][::-1], [(p.x+1, p.z) for p in R[0][::-1]], m); s.face(R[-1], [(p.x+1, p.z) for p in R[-1]], m)
def box8(y, w, z0, z1, c=.30, dx=0.):
    """an eight cornered cut through the hull at y, seen from the front, turning so that the skin looks out"""
    return [V((dx+x, y, z)) for x, z in ((-w+c, z0), (w-c, z0), (w, z0+c), (w, z1-c*1.5), (w-c*1.6, z1), (-w+c*1.6, z1), (-w, z1-c*1.5), (-w, z0+c))][::-1]
def limb(s, a, k, f, w):
    """a folded leg: hip, knee, foot; a round joint at the knee"""
    a, k, f = V(a), V(k), V(f); s.beam(a, k, w, w*1.15, m=PL, b2=w*.8); s.beam(k, f, w*.82, w, m=PL, b2=w*.45); x = V((1, 0, 0)) if abs(k.x) > .5 else V((0, 1, 0)); s.beam(k-x*w*.62, k+x*w*.62, w*.95, m=TR); s.beam(k.lerp(f, .25)+V((0, -w*.5, .02)), k.lerp(f, .8)+V((0, -w*.42, .02)), .07, v0=.03)
def machine():
    s = Shape(); Q = Matrix.Rotation(math.radians(5), 3, "Y"); c0 = V((0, 0, .9)); s.warp = lambda p: c0+Q @ (p-c0)          # it has sunk to one side
    loft(s, [box8(-1.12, 1.02, .25, 1.95), box8(-.55, 1.32, .0, 2.12), box8(.45, 1.36, -.1, 2.22), box8(1.05, 1.00, .1, 1.85), box8(1.25, .70, .4, 1.45)])
    for x in (-1, 1):                                                # thick shoulder plates over the legs, one torn short
        q = [V((x*p[0], p[1], p[2])) for p in ((.72, -1.05, 2.16), (1.72, -.92, 1.72), (1.78, .30 if x > 0 else -.25, 1.80), (.80, .62, 2.32))]; slab(s, q if x > 0 else q[::-1], .14)
        q = [V((x*p[0], p[1], p[2])) for p in ((1.72, -.92, 1.72), (1.86, -.88, 1.12), (1.90, .20 if x > 0 else -.35, 1.18), (1.78, .30 if x > 0 else -.25, 1.80))]; slab(s, q if x > 0 else q[::-1], .12)
    ring = lambda r, y, e=0.: [V((r*math.cos(2*math.pi*i/12+e), y, CORE.z+r*math.sin(2*math.pi*i/12+e))) for i in range(12)]                # the round window of the core: a thick rim, bolted, a dark hole behind
    loft(s, [ring(.62, -1.10), ring(.60, -1.27), ring(.44, -1.27), ring(.40, -1.12)], TR, False); a = ring(.41, -1.13); s.face(a, [(p.x+1, p.z) for p in a], CL)
    for i in range(6): a = i*math.pi/3+.26; p = V((.53*math.cos(a), -1.29, CORE.z+.53*math.sin(a))); s.beam(p, p+V((0, -.05, 0)), .09, v0=.03)
    for a in (.7, 2.45, 3.9, 5.5): p = V((.62*math.cos(a), -1.18, CORE.z+.62*math.sin(a))); s.beam(p, p+V((.42*math.cos(a), .04, .42*math.sin(a))), .13, .09, v0=.03, ends=False)
    s.warp = lambda p: c0+Q @ (p-c0); D = V((.12, -.35, 2.12)); n = 10                                                                   # the head: a low dome, hanging forward, its eye dead (the raiders' family)
    H = Matrix.Rotation(math.radians(14), 3, "X"); dome = [[D+H @ V((r*math.cos(2*math.pi*i/n), r*math.sin(2*math.pi*i/n), z)) for i in range(n)] for r, z in ((.50, -.10), (.62, .08), (.60, .24), (.42, .46), (.16, .56))]; loft(s, dome)
    e = [D+H @ V(p) for p in ((-.20, -.615, .12), (.20, -.615, .12), (.17, -.60, .24), (-.17, -.60, .24))]; s.face(e, [(0, 0), (.3, 0), (.3, .1), (0, .1)], CL)
    s.warp = lambda p: p
    for x in (-1, 1):
        q = [V((x*p[0], p[1], p[2])) for p in ((.66, -1.24, 1.86), (1.16, -1.02, 1.72), (1.20, -1.02, .82), (.70, -1.26, .62))]; slab(s, q if x < 0 else q[::-1], .10); s.beam((x*.30, -1.16, .72), (x*.52, -1.10, -.1), .14, v0=.03, ends=False); s.beam((x*.62, -1.12, .50), (x*1.0, -.95, .0), .09, v0=.03, ends=False)
    limb(s, (1.35, -.55, 1.25), (2.05, -1.35, 1.55), (1.95, -1.95, -.35), .42); limb(s, (-1.35, -.45, 1.05), (-2.10, -1.05, 1.15), (-2.35, -1.75, -.45), .42); limb(s, (1.2, .75, 1.0), (2.05, 1.35, 1.30), (2.35, 1.95, -.4), .40); limb(s, (-1.2, .75, .8), (-1.95, 1.55, .75), (-2.3, 2.0, -.5), .40)
    for x, y0, h in ((.62, .75, 2.95), (.92, .55, 2.55)): s.beam((x, y0, 1.95), (x+.14, y0+.10, h), .20, v0=.25)                           # two dead exhaust stacks: they stand out of the snow and give it a shape from far
    s.beam((-.5, .9, 1.9), (-1.05, 1.0, 2.75), .09, v0=.03, b2=.05); s.beam((-1.05, 1.0, 2.75), (-.78, 1.1, 2.98), .05, v0=.03)
    return s
def shell(n=26, seed=2):
    """the ice: thick at the foot, climbing the face and over the window, gone under the drift at the back; ragged at its upper edge"""
    s = Shape(); r = random.Random(seed); RG = []; J_ = [r.uniform(-.30, .16) for _ in range(n)]
    for k, (hh, out) in enumerate(((-.35, .62), (.10, .52), (.40, .27), (.74, .15), (1., .05), (1.02, -.35))):
        row = []
        for i in range(n):
            a = 2*math.pi*i/n; c, q = math.cos(a), math.sin(a); e = (abs(c/1.62)**4+abs(q/1.42)**4)**(-1/4); fr = max(0, -q)**2; top = 1.98*fr+1.05*max(0, q)+.80*abs(c)+J_[i]*(1 if q > -.75 else .25); z = hh*top if hh > 0 else hh; d = e+out*(1+.5*math.sin(5*a+k)+.35*math.sin(9*a+2))+r.uniform(-.05, .05); row.append(V((d*c, d*q, z)))
        RG.append(row)
    for A, B in zip(RG, RG[1:]):
        for i in range(n): j = (i+1) % n; P = [A[i], A[j], B[j], B[i]]; u = [(i*.5, A[i].z), (i*.5+.5, A[j].z), (i*.5+.5, B[j].z), (i*.5, B[i].z)]; s.face([P[0], P[1], P[2]], u[:3], 0); s.face([P[0], P[2], P[3]], [u[0], u[2], u[3]], 0)
    for i in range(15):                                              # icicles from the shoulder plates and the rim
        x = -1.75+i*.25; L = r.uniform(.12, .55)*(1 if abs(x) > .75 else .35); y = -.98-.04*r.random(); z = 1.72 if abs(x) > .75 else 1.95; w = .05+.05*L
        for a, b in (((-w, 0), (w, 0)), ((w, 0), (0, w*1.6)), ((0, w*1.6), (-w, 0))): s.face([V((x+a[0], y+a[1], z)), V((x+.02, y, z-L)), V((x+b[0], y+b[1], z))], [(0, 0)]*3, 0)
    return s
def H_(x, y):
    """the snow round it: a long drift up its back (the wind comes from +Y), horns past both sides, a hollow in front where the fire goes"""
    b = math.exp(-(max(0, abs(x+.35)-1.1)/1.25)**2); h = 1.62*b*(math.exp(-(max(0, y-1.15)/2.1)**2) if y > .9 else math.exp(-((.9-y)/.55)**2)); h += .62*math.exp(-((x+2.55)/.8)**2-((y+.2)/1.5)**2)+.42*math.exp(-((x-2.6)/.7)**2-((y-.2)/1.3)**2); return h+.40*math.exp(-((abs(x)-2.1)/.5)**2-((y+1.45)/.6)**2)+.16*math.exp(-(x/1.6)**2-((y+1.75)/.45)**2)
def snow():
    w = Shape(); r = random.Random(8); X = [-7, -5.4, -4.2, -3.4, -2.8, -2.3, -1.8, -1.3, -.7, 0, .6, 1.2, 1.7, 2.2, 2.7, 3.3, 4.2, 5.4]; Y = [-2.9, -2.1, -1.5, -.9, -.3, .3, .8, 1.2, 1.7, 2.4, 3.3, 4.5, 6.0]; g = []
    for x in X:
        for y in Y: e = x in (X[0], X[-1]) or y in (Y[0], Y[-1]); g.append(V((x+r.uniform(-.1, .1), y+r.uniform(-.1, .1), -.5 if e else H_(x, y)-.06+r.uniform(-.02, .04))))
    m = len(Y)
    for i in range(len(X)-1):
        for j in range(m-1): w.face([g[i*m+j], g[(i+1)*m+j], g[(i+1)*m+j+1], g[i*m+j+1]], [(0, 0)]*4, SN)
    def capsnow(P, h, tilt=0):                                       # snow lying on the steel: a low cushion
        c = sum(P, V((0, 0, 0)))/len(P); T_ = [p.lerp(c, .28)+V((0, 0, h*r.uniform(.8, 1.1))) for p in P]; n = len(P)
        for i in range(n): j = (i+1) % n; w.face([P[i], P[j], T_[j], T_[i]], [(0, 0)]*4, SN)
        w.face(T_, [(0, 0)]*n, SN)
    capsnow([V(p) for p in ((-1.3, -.15, 2.05), (-.5, .1, 2.24), (.45, .0, 2.12), (1.2, .1, 2.08), (1.0, 1.0, 1.72), (-.2, 1.2, 1.80), (-1.15, .95, 1.86))], .22); capsnow([V(p) for p in ((-1.70, -.80, 1.96), (-.85, -.95, 2.30), (-.85, .3, 2.40), (-1.70, -.35, 2.02))], .13); capsnow([V(p) for p in ((.80, -.90, 2.12), (1.62, -.80, 1.68), (1.68, .15, 1.76), (.88, .45, 2.26))], .15)
    D = V((.30, -.33, 2.42)); capsnow([D+V((.46*math.cos(a), .42*math.sin(a), .0)) for a in [2*math.pi*i/8 for i in range(8)]], .17); return w
def ball(r=.30):
    s = Shape(); n = 10; R = [[CORE+V((r*math.cos(b)*math.cos(2*math.pi*i/n), r*math.cos(b)*math.sin(2*math.pi*i/n), r*math.sin(b))) for i in range(n)] for b in (-1.2, -.6, 0, .6, 1.2)]; loft(s, R, 0); return s
def make_s(mats, ice, core, link): return dict(steel=obj(machine(), "Sleeper1", mats, link), snow=smooth(obj(snow(), "Sleeper1_Snow", mats, link)), ice=obj(shell(), "Sleeper1_Ice", [ice], link), core=smooth(obj(ball(), "Sleeper1_Core", [core], link)))
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; bpy.ops.object.select_all(action="SELECT"); bpy.ops.object.delete(); nm = bpy.data.materials.new; ms = [nm(n) for n in ("Steel_Plate_Dark", "Trim_Steel_Dark", "Snow_GroundShader", "Tarp_Dark", "Steel_Plate_Dark_NoSnow")]; Lk = bpy.context.scene.collection.objects.link; T = make_s(ms, nm("Ice_Clear"), nm("Core_Glow"), Lk); E = []
    for s, n in ((machine(), "COL_Sleeper1"), (snow(), "COL_Sleeper1_Snow")): me = bpy.data.meshes.new(n); me.from_pydata(s.v, [], s.F); c = bpy.data.objects.new(n, me); Lk(c); E.append(c)
    for n, p in (("CORE", CORE), ("FIRE", (*FIRE, 0)), ("LOGPILE", (*PILE, 0))): e = bpy.data.objects.new(n+"_Sleeper1", None); e.location = p; Lk(e); E.append(e)
    for o in T.values(): o.data.calc_loop_triangles(); print("SLEEPER", o.name, "tris", len(o.data.loop_triangles), "size", [round(q, 1) for q in o.dimensions])
    bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in list(T.values())+E]; bpy.context.view_layer.update(); bpy.ops.export_scene.fbx(filepath=f"{O}/Sleeper1_StandIn.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
