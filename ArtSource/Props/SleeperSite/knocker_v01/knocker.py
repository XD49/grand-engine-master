# ART-SLEEPER-KNOCKER-1: the Knocker (the charger) as rigid parts on hinges, and three ways it could lie frozen. Concept block-out in metres, front to -Y, z = 0 is the snow.
# The shape follows the last drawn Knocker (reports/explore/enemies/en_v02_01_lineup.png): no head, a hunched barrel of lapped plates, boxed limbs on round joints, one long hammer arm (its right, -x), one short left arm, 5 m high.
# New: the bolted lid on its neck stands open, and the core sits in the neck.
# Every pose uses the same parts at the same size. A pose only turns them.
import sys, os, math, random; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))+"/../look_v01"); from looks import *
UP, FA, TH, SH = 1.40, 1.30, 1.30, 1.22          # upper arm, forearm, thigh, shin
BL = 1.05                                       # hammer: wrist to its face
RUST = 3; ICM = 8
class S3(S3):
    def loft(s, rings, m=PL, caps=(True, True), glass=()):
        """the family's loft, but every face gets its picture laid on flat in metres (the old one smears on upright parts)"""
        n0 = len(s.F); super().loft(rings, m, caps, glass)
        for k in range(n0, len(s.F)):
            p = [V(s.v[i]) for i in s.F[k]]; e = max(range(len(p)), key=lambda i: (p[(i+1) % len(p)]-p[i]).length); a = (p[(e+1) % len(p)]-p[e]).normalized(); n = sum(((p[i]-p[0]).cross(p[i+1]-p[0]) for i in range(1, len(p)-1)), V()); n = n.normalized() if n.length > 1e-9 else V((0, 0, 1)); b = n.cross(a); o = p[0]; h = (o.x*.37+o.y*.61+o.z*.29, o.z*.31+o.x*.17); s.uv[k] = [(((q-o).dot(a)+h[0])/2, ((q-o).dot(b)+h[1])/2) for q in p]
def add(s, p, T):
    n = len(s.v); s.v += [tuple(T @ V(q)) for q in p.v]; s.F += [tuple(i+n for i in f) for f in p.F]; s.uv += p.uv; s.mi += p.mi
def bone(a, b, side=(1, 0, 0)):
    """a frame at a: -z runs to b, x is the hinge"""
    a, b = V(a), V(b); z = (a-b).normalized(); x = V(side); x = (x-z*x.dot(z)).normalized(); y = z.cross(x); return Matrix.Translation(a) @ Matrix((x, y, z)).transposed().to_4x4()
def ik(a, t, l1, l2, hint):
    """the joint between two bones of fixed length, bent towards hint; gives (joint, end)"""
    a, t = V(a), V(t); d = t-a; L = min(d.length, (l1+l2)*.999); d.normalize(); k = (l1*l1-l2*l2+L*L)/(2*L); h = V(hint); h = (h-d*h.dot(d)).normalized(); return a+d*k+h*math.sqrt(max(l1*l1-k*k, 0)), a+d*L
def studs(s, a, b, n, r=.045, m=TR, out=(0, -1, 0)):
    a, b, o = V(a), V(b), V(out)
    for i in range(n): p = a.lerp(b, (i+.5)/n); s.beam(p-o*.02, p+o*.035, r*2, m=m, k=.6)
def tube(L, w, d, flare=1.12, m=PL):
    """one boxed limb: two lapped sleeves, rods showing at both ends, a drum at the top joint"""
    s = S3(); s.round((-w*.62, 0, 0), (1, 0, 0), [(0, w*.40), (.05, w*.46), (w*1.19, w*.46), (w*1.24, w*.40)], 10, TR)
    for x in (-1, 1):
        for y in (-1, 1): s.beam((x*w*.24, y*d*.22, -.05), (x*w*.24, y*d*.22, -L+.05), .09)
    R = lambda z, k: [V((x*w/2*k, y*d/2*k, z)) for x, y in ((-.72, -1), (.72, -1), (1, -.72), (1, .72), (.72, 1), (-.72, 1), (-1, .72), (-1, -.72))]
    s.loft([R(-.26*L, .92), R(-.30*L, 1.0), R(-.60*L, flare)], m); s.loft([R(-.56*L, 1.0), R(-.84*L, 1.06), R(-.87*L, .9)], m)
    s.loft([R(-.40*L, 1.10), R(-.46*L, 1.13)], TR); [studs(s, (-w*.32, y*d*.55, -z*L), (w*.32, y*d*.55, -z*L), 3, .035, out=(0, y, 0)) for z in (.34, .55, .80) for y in (-1, 1)]; return s
def hammer():
    s = S3(); s.round((-.30, 0, 0), (1, 0, 0), [(0, .2), (.6, .2)], 10, TR); s.beam((-.2, 0, 0), (-.2, 0, -.36), .16); s.beam((.2, 0, 0), (.2, 0, -.36), .16); a, b = .56, .46
    R = lambda z, k: [V((x*a*k, y*b*k, z)) for x, y in ((-.86, -1), (.86, -1), (1, -.82), (1, .82), (.86, 1), (-.86, 1), (-1, .82), (-1, -.82))]
    s.loft([R(-.30, .93), R(-.36, 1), R(-BL+.10, 1.03), R(-BL, .94)], PL); s.loft([R(-.44, 1.05), R(-.54, 1.05)], TR); s.loft([R(-.84, 1.07), R(-.95, 1.07)], RUST)
    for y in (-1, 1): studs(s, (-.42, y*.48, -.49), (.42, y*.48, -.49), 5, .035, out=(0, y, 0))
    s.beam((.18, -b, -.60), (.52, -b*.9, -BL+.16), .03, m=DK); s.beam((.18, -b, -.60), (-.05, -b, -.80), .03, m=DK); return s          # a crack in the block
def hand():
    s = S3(); s.round((-.18, 0, 0), (1, 0, 0), [(0, .15), (.36, .15)], 10, TR); s.beam((0, 0, 0), (0, 0, -.30), .34, .24, PL, .85)
    for x in (-.12, .02, .15): s.beam((x, -.05, -.28), (x*1.2, -.10, -.50), .10, m=TR); s.beam((x*1.2, -.10, -.50), (x*1.2, .04, -.66), .08, m=TR, k=.6)
    return s
def foot():
    s = S3(); s.round((-.26, 0, 0), (1, 0, 0), [(0, .19), (.52, .19)], 10, TR); s.loft([[V((x*w, y, z)) for x, y in ((-1, -.62*k), (1, -.62*k), (1, .36*k), (-1, .36*k))] for w, z, k in ((.24, -.10, .5), (.36, -.16, .85), (.40, -.32, 1.))], PL); s.box((-.41, -.65, -.38), (.41, .38, -.31), RUST); return s
def ringy(z, w, d, y, n=14):
    return [V((w/2*math.copysign(abs(math.cos(t))**.8, math.cos(t)), y+d/2*math.copysign(abs(math.sin(t))**.8, math.sin(t)), z)) for t in [2*math.pi*(i+.5)/n for i in range(n)]]
def on_ring(s, z, w, d, y, deg):
    """a rivet that sits on the plate"""
    R = ringy(z, w, d, y); k = deg/360*14-.5; i = math.floor(k); a, b = R[i % 14], R[(i+1) % 14]; p = a.lerp(b, k-i); o = V((b.y-a.y, a.x-b.x, 0)).normalized(); o = o if o.dot(p-V((0, y, z))) > 0 else -o; s.beam(p-o*.03, p+o*.04, .07, m=TR, k=.6)
NECK = V((0, -.10, 2.12)); NAX = V((0, -.30, .954)).normalized()
def torso(core=True):
    """pelvis middle = 0, spine up; the belt, a waist of ribs, four lapped plates over the chest and the hunched back, the neck with its lid open"""
    s = S3(); s.round((-.52, 0, 0), (1, 0, 0), [(0, .30), (.08, .36), (.96, .36), (1.04, .30)], 12, TR); s.loft([ringy(-.22, .72, .62, 0), ringy(.12, .98, .74, 0)], PL)
    s.loft([ringy(.10, 1.10, .84, 0), ringy(.42, 1.12, .86, 0)], TR); studs(s, (-.42, -.43, .26), (.42, -.43, .26), 6); studs(s, (-.42, .43, .26), (.42, .43, .26), 6, out=(0, 1, 0)); s.box((-.14, -.52, .12), (.14, -.40, .40), TR)
    s.loft([ringy(.38, .84, .66, 0), ringy(.62, .86, .70, .02), ringy(.86, 1.2, .95, .06)], DK); [s.loft([ringy(z, .92+.5*(z-.4), .74+.4*(z-.4), .02), ringy(z+.07, .92+.5*(z-.4), .74+.4*(z-.4), .02)], TR) for z in (.46, .60, .74)]
    # the plates: each one stands out over the one below it
    for z0, z1, w0, w1, d0, d1, y0, y1, m in ((.72, 1.12, 1.50, 1.62, 1.16, 1.32, .06, .10, PL), (1.02, 1.46, 1.80, 1.84, 1.48, 1.52, .12, .16, PL), (1.36, 1.78, 1.96, 1.72, 1.62, 1.50, .18, .18, RUST), (1.70, 2.02, 1.78, 1.18, 1.52, 1.08, .16, .04, PL)):
        s.loft([ringy(z0, w0, d0, y0), ringy(z0+.05, w0*1.015, d0*1.015, y0), ringy(z1, w1, d1, y1)], m); [on_ring(s, z0+.10, w0*1.01, d0*1.01, y0, a) for a in range(12, 360, 24)]
    for x in (-1, 1): s.round((x*.80, .12, 1.58), (x, 0, 0), [(0, .40), (.22, .40), (.30, .30)], 12, TR)          # the shoulder's seat
    s.beam((-.55, -.60, 1.75), (-.78, -.50, 1.05), .16, .10, TR); s.beam((.30, .98, 1.75), (.42, .80, .75), .13, .13, TR); s.beam((-.05, 1.0, 1.75), (.05, .82, .75), .10, .10, TR)
    # the neck: a thick ring, the core behind bars in it, the lid thrown back on its hinge
    s.round(NECK-NAX*.30, NAX, [(0, .56), (.20, .58), (.21, .64), (.36, .64), (.40, .58), (.40, .47), (.18, .44)], 14, TR); u = V((1, 0, 0)); w = u.cross(NAX)
    for i in range(10): a = 2*math.pi*(i+.5)/10; q = NECK+(u*math.cos(a)+w*math.sin(a))*.525; s.beam(q+NAX*.08, q+NAX*.16, .09)
    if core:
        s.round(NECK-NAX*.24, NAX, [(0, .40), (.16, .40), (.27, .24)], 12, CO)
        for o in (-.2, .2): s.beam(NECK+u*o+w*.46+NAX*.10, NECK+u*o-w*.46+NAX*.10, .07)
        s.beam(NECK-u*.48+NAX*.12, NECK+u*.48+NAX*.12, .08)
    else: s.round(NECK-NAX*.24, NAX, [(0, .42), (.02, .42)], 12, DK)
    if core != "shut": b = V((0, .80, .60)); h = NECK-w*.60+NAX*.05; c = h+V((0, .60, -.80))*.50; s.round(c, b, [(-.05, .46), (.05, .50), (.11, .32)], 12, PL); s.round(c, b, [(-.09, .36), (-.04, .36)], 12, DK)
    else: b = NAX; h = NECK-w*.60+NAX*.10; c = NECK+NAX*.17; s.round(c, b, [(-.06, .50), (.05, .54), (.12, .34), (.20, .30), (.22, .16)], 12, PL)
    s.beam(h-u*.3, h+u*.3, .13); return s
def icicles(s, seed, lo=.55, n=60):
    """ice hanging from the undersides"""
    r = random.Random(seed); o = S3(); done = []
    for k in r.sample(range(len(s.F)), len(s.F)):
        if len(done) >= n: break
        p = min((V(s.v[i]) for i in s.F[k]), key=lambda q: q.z)
        if p.z < lo or s.mi[k] in (CO, DK) or any((p-q).length < .16 for q in done) or any(abs(p.x-V(s.v[f[0]]).x) < .13 and abs(p.y-V(s.v[f[0]]).y) < .13 and .05 < p.z-V(s.v[f[0]]).z < .7 for f in s.F[::1]): continue
        done.append(p); L = min(r.choice((.12, .18, .25, .42)), p.z-.1); o.beam(p+V((0, 0, .05)), p-V((r.uniform(-.02, .02), 0, L)), .055, m=ICM, k=.12)
    return o
def build(pose):
    """pose: pelvis, lean (degrees forward), roll, arms and legs as targets. gives (shape, core's middle, core's axis, joints)"""
    P = pose; T = Matrix.Translation(P["pelvis"]) @ Matrix.Rotation(math.radians(P.get("roll", 0)), 4, "Y") @ Matrix.Rotation(math.radians(P["lean"]), 4, "X"); s = S3(); add(s, torso(P.get("core", True)), T); J = {}
    for k, x in (("R", -1), ("L", 1)):
        a = T @ V((x*1.12, .12, 1.58)); big = k == "R"; k1, k2 = (UP, FA) if big else (.95, .85); e, w = ik(a, P["hand"+k], k1, k2, P["elbow"+k]); q = (T.to_3x3() @ V((1, 0, 0)))
        add(s, tube(k1, .62 if big else .42, .60 if big else .40), bone(a, e, q)); add(s, tube(k2, .60 if big else .36, .58 if big else .34, 1.2 if big else 1.05), bone(e, w, q)); d = V(P["face"+k]) if "face"+k in P else (w-e); add(s, hammer() if big else hand(), bone(w, w+d, q))
        p = S3(); W = .52 if big else .36          # the shoulder's own lapped plates turn with the arm
        for i, (z, g) in enumerate(((.42, 1.0), (.12, 1.16), (-.22, 1.26))): p.loft([[V((c[0]*g*W*x if c[0] > 0 else c[0]*W*x*.5, c[1]*g*W, z+c[2])) for c in ((-.4, -1, 0), (.6, -1, 0), (1, -.6, 0), (1, .6, 0), (.6, 1, 0), (-.4, 1, 0))], [V((c[0]*(g+.1)*W*x if c[0] > 0 else c[0]*W*x*.5, c[1]*(g+.08)*W, z-.34)) for c in ((-.4, -1), (.6, -1), (1, -.6), (1, .6), (.6, 1), (-.4, 1))]], (PL, TR, PL)[i])
        add(s, p, bone(a, e, q)); J["hand"+k] = w; J["elbow"+k] = e
        h = T @ V((x*.62, 0, 0)); n, f = ik(h, P["foot"+k], TH, SH, P["knee"+k]); q = V((1, 0, 0)); add(s, tube(TH, .62, .62), bone(h, n, q)); add(s, tube(SH, .56, .56, 1.15), bone(n, f, q)); add(s, foot(), bone(f, f-V(P.get("sole"+k, (0, 0, 1))), q)); J["foot"+k] = f; J["knee"+k] = n
    return s, T @ NECK, (T.to_3x3() @ NAX), J
UPR = dict(pelvis=(0, .15, 2.78), lean=16, handR=(-1.65, -.62, 1.72), elbowR=(-.6, .8, 0), faceR=(-.05, -.12, -1), core='shut', handL=(1.45, -.3, 2.75), elbowL=(.4, 1, 0), footR=(-.75, -.35, .38), kneeR=(0, -1, 0), footL=(.78, .55, .38), kneeL=(0, -1, 0))
# A: down on both knees, its weight on the hammer. The whole machine is there to see.
KNE = dict(pelvis=(0, 1.05, 1.12), lean=79, roll=-4, handR=(-1.72, -1.60, 1.12), elbowR=(-.6, .9, .35), faceR=(.05, -.05, -1), handL=(1.55, -1.02, .42), elbowL=(.7, .8, .2), footR=(-.80, 1.75, .10), kneeR=(0, -1, -.3), soleR=(0, 1, .25), footL=(.86, 1.95, .10), kneeL=(0, -1, -.3), soleL=(0, 1, .25))
# B: stopped in the middle of its charge, the snow risen to its knees
RUN = dict(pelvis=(0, 1.0, 1.12), lean=72, roll=5, handR=(-1.55, -2.15, 1.18), elbowR=(-1, .5, .3), faceR=(.08, -1, -.10), handL=(1.75, .95, 1.10), elbowL=(.6, .3, 1), footR=(-.78, 2.95, .02), kneeR=(0, -1, -.6), soleR=(0, 1, .7), footL=(.80, -.10, -1.0), kneeL=(0, -1, .2))
# C: buried to the chest, the hammer still raised over its head
ARM = dict(pelvis=(0, .75, -.42), lean=40, roll=6, handR=(-2.05, .25, 3.55), elbowR=(-1, .3, -.2), faceR=(-.12, -.95, .45), handL=(1.72, -.75, .30), elbowL=(.8, .8, .3), footR=(-.75, .2, -2.8), kneeR=(0, -1, 0), footL=(.8, 1.3, -2.8), kneeL=(0, -1, 0))
POSES = dict(A=KNE, B=RUN, C=ARM)
def played():
    """the charger he fought: a grey box in the game today. Sizes read from SwarmBreaker.cs"""
    s = S3(); s.box((-1, -1.5, .6), (1, 1.5, 1.9)); s.box((-1.1, -1.86, .63), (1.1, -1.5, 1.67)); s.box((-.6, -.45, 1.9), (.6, 1.05, 2.3)); s.beam((0, -1.62, 1.77), (0, -1.86, 1.77), .55, .34, CO); [s.box((x-.14, y-.14, 0), (x+.14, y+.14, 1.0)) for x in (-1.1, 1.1) for y in (-.96, .96)]; return s
if __name__ == "__main__":
    for k, p in dict(UP=UPR, **POSES).items():
        s, c, ax, J = build(p); v = s.v; v = [q for q in v if q[2] > 0]; g = lambda i: (min(q[i] for q in v), max(q[i] for q in v)); print(k, "x %.2f %.2f y %.2f %.2f z %.2f %.2f" % (*g(0), *g(1), *g(2)), "core", tuple(round(q, 2) for q in c), "looks", tuple(round(q, 2) for q in ax), "tris", sum(len(f)-2 for f in s.F)); print("   short of target", {n: round((J[n]-V(p[n])).length, 2) for n in ("handR", "handL", "footR", "footL")}, "elbowR", tuple(round(q, 1) for q in J["elbowR"]), "knees", round(J["kneeR"].z, 2), round(J["kneeL"].z, 2))
