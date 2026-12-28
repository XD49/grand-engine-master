# ART-SLEEPER-LOOK-1: three kinds of machine that could sleep in the ice at tier 1. Concept block-outs in metres, front to -Y, z = 0 is the snow.
# each function takes up = False (asleep) or True (awake) and gives (Shape, the core's middle, the ice's half widths and heights)
import sys, os, math, random; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))+"/../../../Vehicles/Plane1/v01"); import plane; from plane import *
CO = 7; RED = 9
class S3(Shape):
    def round(s, c, ax, prof, n=12, m=PL, e=0.):
        """a turned part: prof = [(how far along ax, radius)]"""
        c, ax = V(c), V(ax).normalized(); u = ax.cross(V((0, 0, 1)) if abs(ax.z) < .9 else V((1, 0, 0))).normalized(); w = ax.cross(u); s.loft([[c+ax*d+(u*math.cos(2*math.pi*i/n+e)+w*math.sin(2*math.pi*i/n+e))*r for i in range(n)] for d, r in prof], m)
    def leg(s, P, W, foot="spike", m=PL, xs=1):
        """boxes that taper, with a round drum at every joint"""
        P = [V(p) for p in P]
        for i, (a, b) in enumerate(zip(P, P[1:])):
            last = i == len(P)-2; k0 = 1.05 if abs((b-a).normalized().z) >= .8 else 3.6; k = (.25 if foot == "spike" else .8) if last else .8; s.beam(a, b, W[i], W[i]*1.25, m, k)
            if not last: d = (b-a); q = V((0, 0, .18*W[i])) if abs(d.normalized().z) < .8 else V((.62*W[i]*xs, 0, 0)); s.beam(a.lerp(b, .15)+q*k0, a.lerp(b, .85)+q*k0, W[i]*.28)          # the ram beside the bone
        for i, p in enumerate(P[:-1]): s.round(p-V((W[min(i, len(W)-1)]*.75, 0, 0)), (1, 0, 0), [(0, W[i]*.62), (W[i]*1.5, W[i]*.62)], 10, TR)
        if foot == "claw": p = P[-1]; [s.beam(p+V((o*W[-1], 0, 0)), p+V((o*W[-1]*1.5, -.16, -.42)), .13, m=TR, k=.4) for o in (-.4, 0, .4)]
        if foot == "flat": p = P[-1]; s.box(p+V((-W[-1]*.9, -W[-1]*1.7, -.12)), p+V((W[-1]*.9, W[-1]*1.1, .16)), TR)
    def hoop(s, c, ax, R, t, w, n=36, teeth=0., gap=(), m=TR):
        """a ring round c; gap = the pieces that are gone"""
        c, ax = V(c), V(ax).normalized(); u = ax.cross(V((0, 0, 1)) if abs(ax.z) < .9 else V((0, 1, 0))).normalized(); q = u.cross(ax); P = lambda i, r, d: c+(u*math.cos(2*math.pi*i/n)+q*math.sin(2*math.pi*i/n))*r+ax*d
        for i in range(n):
            if i in gap: continue
            A, B = [[P(k, R-t, -w/2), P(k, R, -w/2), P(k, R, w/2), P(k, R-t, w/2)] for k in (i, i+1)]; n0 = len(s.F)
            for j in range(4): e = (j+1) % 4; s.flat([A[j], A[e], B[e], B[j]], m)
            s.flat(A, m); s.flat(B, m); s.out(n0, sum(A+B, V())/8)
            if teeth:
                for f in (0, .5): n0 = len(s.F); T = [P(i+f, R-.02, -w*.3), P(i+f, R-.02, w*.3), P(i+f+.46, R-.02, w*.3), P(i+f+.46, R-.02, -w*.3)]; tp = P(i+f+.55, R+teeth, 0); [s.flat([T[j], T[(j+1) % 4], tp], TR) for j in range(4)]; s.out(n0, sum(T, V())/4)
        return P
    def core(s, c, r, ax=(0, -1, 0)):
        c, ax = V(c), V(ax).normalized(); s.round(c-ax*.22, ax, [(0, r*1.5), (.26, r*1.45), (.27, r*1.02), (.16, r*.98)], 12, TR); s.round(c-ax*.12, ax, [(0, r*.9), (.10, r*.9), (.17, r*.5)], 12, CO)
        u = ax.cross(V((0, 0, 1))).normalized(); w = u.cross(ax); [s.beam(c+u*r*o+w*r*1.1+ax*.07, c+u*r*o-w*r*1.1+ax*.07, .07) for o in (-.52, 0, .52)]; s.beam(c-u*r*1.1+ax*.09, c+u*r*1.1+ax*.09, .09)
        for i in range(6): a = i*math.pi/3+.26; u = ax.cross(V((0, 0, 1))).normalized(); q = c+(u*math.cos(a)+u.cross(ax)*math.sin(a))*r*1.24; s.beam(q+ax*.02, q+ax*.11, .09)
    def head(s, c, r, nod, m=PL, band=True, eye=True):
        """the family's head: a faceted dome over one slit. nod = how far it hangs, degrees"""
        c = V(c); Q = Matrix.Rotation(math.radians(nod), 3, "X"); up = Q @ V((0, 0, 1)); s.round(c, up, [(-.30*r, .80*r), (.02*r, 1.02*r), (.35*r, .98*r), (.72*r, .70*r), (.95*r, .28*r)], 12, m, .13)
        if band: s.round(c, up, [(.42*r, .975*r), (.60*r, .85*r)], 12, RED, .13)
        f = Q @ V((0, -1, 0)); x = V((1, 0, 0)); p = c+f*r*1.0+up*r*.05
        if eye: s.beam(p-x*r*.46, p+x*r*.46, .12*r, .22*r, LA if eye == "on" else DK)
        s.beam(p-x*r*.62+up*r*.20-f*.06*r, p+x*r*.62+up*r*.20-f*.06*r, .16*r, .10*r)
def ox(up=False):
    """A: a beast of burden on its knees"""
    s = S3(); h = 2.15 if up else 0.; R = lambda y, w, a, b: [V((x*w/2, y, a+z*(b-a)+h)) for x, z in ((-.6, 0), (.6, 0), (1, .3), (1, .68), (.62, 1), (-.62, 1), (-1, .68), (-1, .3))]
    s.loft([R(-1.25, 1.5, .55, 2.05), R(-.95, 2.1, .35, 2.5), R(.2, 2.2, .25, 2.55), R(1.5, 1.8, .35, 2.05), R(2.1, 1.1, .7, 1.7)])
    for y in (-.75, .35, 1.3): s.loft([R(y, 2.3-.18*max(y, 0), .28+.03*y, 2.6-.22*max(y, 0)), R(y+.14, 2.3-.18*max(y, 0), .28+.03*y, 2.6-.22*max(y, 0))], TR)
    s.core((0, -1.33, 1.28+h), .36)
    for x in (-1, 1):
        s.beam((x*.62, -1.25, .75+h), (x*.95, -.9, 2.3+h), .2); hp, hq = (x*1.12, -.65, 1.85+h), (x*1.02, 1.35, 1.6+h)
        s.leg([hp, (x*1.62, -1.75, .42), (x*1.72, -.15, .16)] if not up else [hp, (x*1.62, -1.25-.35*x, 2.15), (x*1.72, -1.1-.75*x, .1)], (.52, .42), "flat", xs=x)
        s.leg([hq, (x*1.55, .55, .45), (x*1.66, 2.15, .14)] if not up else [hq, (x*1.5, 2.0+.3*x, 2.0), (x*1.6, 1.4+.6*x, .1)], (.46, .38), "flat", xs=x)
        s.beam((x*.85, -.5, 2.66+h), (x*1.86, -.45, 1.98+h), 1.5, .16, PL, .8)
    c = (0, -1.55, 2.35) if not up else (0, -2.0, 4.65); s.beam((0, -.75, 2.2+h), c, .5, .5, TR); s.head(c, .56, 34 if not up else 4, eye="on" if up else True)
    s.hoop((0, -.62, 2.42+h), (0, -.55, .30) if up else (0, -.62, .30), 1.32, .14, .16, 32, gap=(4, 5, 6))                            # the yoke: the family's ring, round its neck
    for a in (.45, 2.7): s.beam((math.cos(a)*.6, -.5, 2.3+h), (math.cos(a)*1.25, -.72, 2.42+h+math.sin(a)*1.0), .12)
    for x in (-.35, .35): s.beam((x, .85, 2.3+h), (x*1.2, 1.1, 3.2+h), .24); s.box((x-.5, .2, 2.5+h), (x+.45, .3, 2.7+h), TR)
    s.box((-.55, .45, 2.45+h), (.55, 1.0, 2.75+h), TR); s.beam((0, 1.9, 1.3+h), (0, 2.7, 1.0+h if up else .4), .22, k=.5); return s, V((0, -1.5, 1.28+h)), (1.95, 2.35, .35, 1.0, 1.15)
def sitter(up=False):
    """B: a small brother of the Watcher, sitting"""
    s = S3(); h = 2.25 if up else 0.; f = 0. if up else 1.; c = lambda z, y, w, d: [V((x*w/2, y+q*d/2, z+h)) for x, q in ((-.55, -1), (.55, -1), (1, -.4), (1, .5), (.55, 1), (-.55, 1), (-1, .5), (-1, -.4))]
    s.loft([c(.35, .45, 1.0, .8), c(.75, .42, 1.15, .9), c(1.15, .25, .95, .75), c(1.75, .05*f, 1.75, 1.05), c(2.45, -.2*f, 2.0, 1.0), c(2.75, -.25*f, .9, .6)]); s.core((0, -.62 if not up else -.56, 1.92+h), .32, (0, -1, -.10 if not up else 0)); Y = -.2*f
    for z in (.72, 1.12): s.loft([c(z, .42 if z < 1 else .25, 1.22 if z < 1 else 1.05, .95 if z < 1 else .82), c(z+.10, .40 if z < 1 else .23, 1.22 if z < 1 else 1.1, .95 if z < 1 else .82)], TR)
    for x in (-1, 1):
        s.round((x*1.02, Y, 2.45+h), (x, 0, .25), [(-.1, .46), (.28, .44), (.42, .2)], 10); s.beam((x*.3, Y-.52, 2.35+h), (x*.85, Y-.45, 1.65+h), .16)
        s.leg([(x*1.25, Y, 2.3+h), (x*1.62, .25, 1.25), (x*1.35, -.95, .40)] if not up else [(x*1.25, Y, 2.3+h), (x*1.55, .15-.2*x, 1.05+h), (x*1.45, -.35-.35*x, .05+h)], (.36, .32), "claw", xs=x)
        s.leg([(x*.5, .3, .62), (x*.88, -1.15, 1.62), (x*.80, -1.35, .16)] if not up else [(x*.5, .4, .5+h), (x*.62, .05-.35*x, 1.45), (x*.66, .35-.75*x, .12)], (.48, .40), "flat", xs=x)
    H = (0, -.72, 3.05) if not up else (0, -.12, 3.3+h); s.beam((0, Y, 2.6+h), H, .34, .34, TR); s.head(H, .43, 38 if not up else 0, eye="on" if up else True); s.round(H, Matrix.Rotation(math.radians(38 if not up else 0), 3, "X") @ V((0, 0, 1)), [(-.52, .22), (-.28, .34)], 10, TR)
    hc = V((0, .30, 3.0)) if not up else V((0, .45, 3.35+h)); s.hoop(hc, (0, -1, -.28*f), 1.0, .09, .10, 32, gap=(5, 6, 7, 8) if not up else (5, 6, 7, 8)); s.beam((0, Y+.3, 2.55+h), hc+V((0, .1*f, -.93)), .14); [s.beam((x*.3, Y+.35, 2.5+h), hc+V((x*.72, .05, -.62)), .08) for x in (-1, 1)]
    return s, V((0, -.8, 1.92+h)), (1.75, 1.55, .55, .95, 1.6)
def wheel_(up=False):
    """C: the saw. A toothed wheel as high as a house's door, twice over, with the machine folded up in its hub"""
    s = S3(); z = 1.45 if not up else 3.1; ax = V((0, -1, .16)).normalized() if not up else V((0, -1, -.10)).normalized(); c = V((0, 0, z)); R = 2.65
    P = s.hoop(c, ax, R, .30, .20, 40, .26, gap=(9, 10) if not up else (9, 10)); s.hoop(c, ax, R-.42, .10, .32, 40)
    for i in range(6): a = 40*(i+.33)/6; s.beam(P(a, .7, 0), P(a, R-.2, 0), .26, .20, k=.7); s.beam(P(a, 1.55, 0), P(a+3.2, R-.3, 0), .12)
    s.round(c, ax, [(-1.05, .55), (-.85, .95), (.25, 1.02), (.42, .80), (.52, .72)], 12); s.round(c, ax, [(-.35, 1.08), (-.22, 1.08)], 12, TR); s.core(c+ax*.62, .38, ax)
    u = V((0, 0, 1))-ax*ax.z; u.normalize(); H = c+u*1.12+ax*.20; s.beam(c+u*.6, H, .5, .5, TR); s.head(H, .52, 24 if not up else 2, eye="on" if up else True)
    for x in (-1, 1):
        if not up: s.leg([(x*.8, .75, 1.75), (x*1.75, 1.15, 2.65), (x*2.35, .75, .9), (x*2.25, .15, -.3)], (.42, .34, .28), xs=x); s.leg([(x*.6, 1.0, 1.2), (x*1.15, 2.1, 1.75), (x*1.6, 2.5, -.3)], (.42, .34), xs=x)
        else: s.leg([(x*.8, .55, z+.1), (x*1.95, .35, z+1.15), (x*2.75, -.9-.3*x, 1.35), (x*2.95, -1.3-.3*x, -.1)], (.42, .34, .28), xs=x); s.leg([(x*.6, .9, z-.1), (x*1.35, 1.9, z+.9), (x*1.95, 2.8+.3*x, -.1)], (.42, .34), xs=x)
    return s, c+ax*.8, (2.45, 1.5, .30, 1.05, 1.0)
ALL = dict(A=ox, B=sitter, C=wheel_)
def ice(dims, seed=1, n=30):
    """a ragged collar of ice round the machine, open in front of the core"""
    a, b, front, side, back = dims; r = random.Random(seed); s = S3(); H = []
    for i in range(n): t = 2*math.pi*i/n; q = -math.sin(t); H.append(max(.18, (front*max(q, 0)**2+back*max(-q, 0)**2+side*math.cos(t)**2)*r.uniform(.6, 1.45)))
    rows = []
    for f, o in ((-.3, .75), (.25, .55), (.65, .30), (1., .06), (1.03, -.45)): rows.append([V((math.cos(2*math.pi*i/n)*(a+o)*(1+r.uniform(-.05, .05)), .35+math.sin(2*math.pi*i/n)*(b+o)*(1+r.uniform(-.05, .05)), H[i]*f if f > 0 else f)) for i in range(n)])
    for A, B in zip(rows, rows[1:]):
        for i in range(n): j = (i+1) % n; s.flat([A[i], A[j], B[j]], 8); s.flat([A[i], B[j], B[i]], 8)
    for i in range(16): t = r.uniform(3.5, 5.9); p = V((math.cos(t)*(a+r.uniform(.5, 1.5)), .35+math.sin(t)*(b+r.uniform(.5, 1.4)), 0)); w = r.uniform(.12, .34); s.beam(p+V((0, 0, -.1)), p+V((r.uniform(-.2, .2), r.uniform(-.2, .2), w*1.1)), w*1.5, w, 8, .5)
    return s
