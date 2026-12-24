# ART-PLANE-1: three directions for the whole aircraft, as blocked-out concept shapes (not game models). Metres.
# x runs from the nose (0) to the tail, y to the side, z = 0 is the hull's own bottom.
# Every direction is a dict of PARTS, so that it can be pulled apart along its breaks: {part: Shape}
# Materials: 0 plate, 1 trim, 2 dark glass, 3 patch plate, 4 pale paint, 5 burnt/dark, 6 lamp
import math, random
from mathutils import Vector as V, Matrix
PL, TR, GL, PA, WH, DK, LA = range(7)
class Shape:
    def __init__(s): s.v, s.F, s.uv, s.mi = [], [], [], []
    def face(s, pts, uv, m=PL): i = len(s.v); s.v += [tuple(p) for p in pts]; s.F.append(tuple(range(i, i+len(pts)))); s.uv.append([(a/2, b/2) for a, b in uv]); s.mi.append(m)
    def out(s, n0, c):
        """turn every face made since n0 so that it looks away from c (a point, or a function of the face's middle)"""
        for k in range(n0, len(s.F)):
            f = s.F[k]; p = [V(s.v[i]) for i in f]; m = sum(p, V())/len(p); n = sum(((p[i]-p[0]).cross(p[i+1]-p[0]) for i in range(1, len(p)-1)), V()); q = c(m) if callable(c) else c
            if n.dot(m-q) < 0: s.F[k] = f[::-1]; s.uv[k] = s.uv[k][::-1]
    def flat(s, pts, m=PL, flip=False):
        """a flat face, its picture laid on in metres"""
        pts = [V(p) for p in pts][::-1 if flip else 1]; a = (pts[1]-pts[0]).normalized(); n = a.cross(pts[-1]-pts[0]).normalized(); b = n.cross(a); s.face(pts, [((p-pts[0]).dot(a)+pts[0].x*.37, (p-pts[0]).dot(b)+pts[0].z*.31) for p in pts], m)
    def beam(s, a, b, w, h=None, m=TR, k=1.):
        n0 = len(s.F); a, b = V(a), V(b); h = h or w; d = (b-a).normalized(); up = V((0, 0, 1)) if abs(d.z) < .95 else V((1, 0, 0)); x = d.cross(up).normalized(); y = x.cross(d)
        R = [[c+x*p*w/2*q+y*r*h/2*q for p, r in ((-1, -1), (1, -1), (1, 1), (-1, 1))] for c, q in ((a, 1), (b, k))]
        for i in range(4): j = (i+1) % 4; s.flat([R[0][j], R[0][i], R[1][i], R[1][j]], m)
        s.flat(R[0], m); s.flat(R[1][::-1], m); s.out(n0, (a+b)/2)
    def box(s, a, b, m=TR):
        (x0, y0, z0), (x1, y1, z1) = [[f(p, q) for p, q in zip(a, b)] for f in (min, max)]; v = [V((x, y, z)) for z in (z0, z1) for x, y in ((x0, y0), (x1, y0), (x1, y1), (x0, y1))]; n0 = len(s.F)
        for q in ((0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)): s.flat([v[i] for i in q], m)
        s.out(n0, V((x0+x1, y0+y1, z0+z1))/2)
    def loft(s, rings, m=PL, caps=(True, True), glass=()):
        """rings of points, all as long; glass = {(step, side)}"""
        n = len(rings[0]); per = [0.]; n0 = len(s.F); C = [sum(r, V())/n for r in rings]; ax = (C[-1]-C[0]).normalized(); mid = lambda m: C[0]+ax*min(max((m-C[0]).dot(ax), .02), (C[-1]-C[0]).length-.02); L = []
        for i in range(n): per.append(per[-1]+(rings[0][(i+1) % n]-rings[0][i]).length)
        for k, (A, B) in enumerate(zip(rings, rings[1:])):
            for i in range(n):
                j = (i+1) % n; g = (k, i) in glass; q = [A[i], B[i], B[j], A[j]]; s.face(q, [(q_.x, per[i+(t in (2, 3))]) for t, q_ in enumerate(q)], GL if g else m)
                if g: L += [(a, b, .09) for a, b in ((A[i], B[i]), (B[i], B[j]), (A[i], A[j]))]
        for c, r in ((caps[0], rings[0]), (caps[1], rings[-1][::-1])):
            if c: s.flat(r, m)
        s.out(n0, lambda m: mid(m) if 1e-3 < (m-C[0]).dot(ax) < (C[-1]-C[0]).length-1e-3 else (C[0]+C[-1])/2); [s.beam(*q) for q in L]
def octa(x, w, h, z, c=.9, y=0.):
    """the hull's cut: a box with its corners off, as the crash field's hulls have. Sides: 0 bottom, 1 low right, 2 right, 3 high right, 4 top, 5 high left, 6 left, 7 low left"""
    c = min(c, w*.3, h*.3); return [V((x, y+a, z+b)) for a, b in ((-w/2+c, 0), (w/2-c, 0), (w/2, c), (w/2, h-c), (w/2-c, h), (-w/2+c, h), (-w/2, h-c), (-w/2, c))]
def blade(s, a, b, n, m=PL):
    """a wing or a fin from section a to section b = (front edge point, chord, thickness); n = the way its thickness points"""
    n = V(n).normalized(); sec = lambda q: [V(q[0])+V((q[1]*f, 0, 0))+n*q[2]*g for f, g in ((0, 0), (.12, -.38), (.45, -.42), (1, -.02), (1, .02), (.45, .58), (.12, .48))]; A, B = sec(a), sec(b); flip = (B[0]-A[0]).cross(V((1, 0, 0))).dot(n) > 0
    for i in range(7): j = (i+1) % 7; q = [A[i], A[j], B[j], B[i]]; s.flat(q, m, flip)
    s.flat(A, m, not flip); s.flat(B, m, flip)
def prop(s, c, r, n, tw=.5, w=.34):
    """a propeller, seen standing still: broad square blades, twisted"""
    c = V(c)
    for i in range(n):
        a = 2*math.pi*i/n+.35; d = V((0, math.cos(a), math.sin(a))); e = V((math.sin(tw), -math.sin(a)*math.cos(tw), math.cos(a)*math.cos(tw))); t = d.cross(e)*.05
        P = [c+d*u*r+e*v*w for u, v in ((.10, -.22), (.42, -.5), (1, -.42), (1, .42), (.42, .55), (.10, .22))]; s.flat([p+t for p in P], TR); s.flat([p-t for p in P], TR, True)
    s.loft([octa(c.x-.75, .25, .25, c.z-.125, y=c.y), octa(c.x-.45, .6, .6, c.z-.3, y=c.y), octa(c.x+.25, .72, .72, c.z-.36, y=c.y)], TR)
def lattice(s, a, b, w0, w1, n, t=.13):
    """an open girder with four legs: the same thing as the mast above the cliff"""
    a, b = V(a), V(b); C = ((-1, -1), (1, -1), (1, 1), (-1, 1)); P = lambda i, k: a.lerp(b, k/n)+V((0, C[i % 4][0], C[i % 4][1]))*(w0+(w1-w0)*k/n)/2
    for i in range(4):
        s.beam(P(i, 0), P(i, n), t*1.35)
        for k in range(n+1): s.beam(P(i, k), P(i+1, k), t*.8)
        for k in range(n): s.beam(P(i+(k+i) % 2, k), P(i+1-(k+i) % 2, k+1), t*.7)
def ski(s, x, y, top, z, L=3.6, w=.75):
    """a fat ski on two legs: he lands on snow"""
    s.loft([[V((x+a, y+b*w/2, z+c)) for b, c in ((-1, e), (1, e), (1, e+.2), (-1, e+.2))] for a, e in ((-L*.60, .75), (-L*.46, .12), (-L*.3, 0), (L*.4, 0), (L*.5, .06))], TR)
    for d in (-.5, .55): s.beam((x+d*.5, y*.86, top), (x+d*1.5, y, z+.2), .26, .26)
    s.beam((x-.2, y*.86, top), (x+.75, y, z+.25), .14)
def strip(s, x0, x1, w, h, z, c=.9, m=TR, out=.05): s.loft([octa(x0, w+2*out, h+2*out, z-out, c), octa(x1, w+2*out, h+2*out, z-out, c)], m)     # a band round the hull: a frame or the pale paint
def patches(s, seed, n, x0, x1, w, z0, z1):
    """plates of other machines bolted over holes"""
    r = random.Random(seed)
    for i in range(n): x, z, a, b, sd = r.uniform(x0, x1), r.uniform(z0, z1), r.uniform(.5, 1.6), r.uniform(.4, 1.0), r.choice((-1, 1)); s.box((x, sd*(w/2-.02), z), (x+a, sd*(w/2+.045), z+b), PA if i % 2 else TR)
def ladder(s, x, y, z0, z1):
    for d in (-.2, .2): s.beam((x+d, y, z0), (x+d, y, z1), .05)
    for i in range(int((z1-z0)/.35)): s.beam((x-.2, y, z0+.2+i*.35), (x+.2, y, z0+.2+i*.35), .04)
def door(s, x, y, w=1.3, h=2.0, z=.25):
    k = 1 if y > 0 else -1; s.box((x, y-.02*k, z), (x+w, y+.05*k, z+h), DK)
    for a, b in (((x, z), (x, z+h)), ((x+w, z), (x+w, z+h)), ((x-.07, z), (x+w+.07, z)), ((x-.07, z+h), (x+w+.07, z+h))): s.beam((a[0], y+.05*k, a[1]), (b[0], y+.05*k, b[1]), .14)
# ------------------------------------------------------------------------------------------------------------------- A: the hauler
def hauler():
    """36.6 m long, 44 m wide. The three hulls of the crash field put back in line: nose 10.6, hold 15, tail 11, all 4.4 x 4.2"""
    P = {k: Shape() for k in ("nose", "hold", "tail", "fin", "stabL", "stabR", "wingL", "wingR", "outL", "outR", "engL", "engR", "wingC", "gear")}; W, HT = 4.4, 4.2; e = .6
    s = P["nose"]; R = [octa(0, 1.4, 1.6, 1.0), octa(1.0, 3.0, 2.9, .55), octa(2.6, 3.8, 3.6, .25), octa(5.1, W, HT, 0), octa(10.6, W, HT, 0)]; s.loft(R, glass={(1, 3), (1, 5), (1, 4), (0, 0)})
    for x in (5.1, 8.2, 10.45): strip(s, x, x+.14, W, HT, 0)
    s.box((2.7, -.5, 3.7), (5.4, .5, 4.35)); s.box((3.2, -.35, 4.3), (4.4, .35, 4.7)); [s.beam((3.6, y, 4.6), (3.9, y*3.2, 6.1), .05) for y in (-.25, .25)]      # the radio hump and its two whips
    s.loft([octa(1.7, .5, .3, -.05), octa(2.1, 1.1, .75, -.35), octa(3.2, 1.1, .75, -.35), octa(3.7, .7, .4, -.05)], TR); s.box((1.68, -.3, -.12), (1.78, .3, .12), GL)       # the eye under the chin
    s.beam((.1, 0, 1.9), (-1.6, 0, 1.95), .10, k=.5); patches(s, 3, 5, 5.4, 9.2, W, .9, 2.6); door(s, 8.55, -W/2)
    for x in (5.9, 6.9): [s.box((x, y*(W/2-.02), 2.45), (x+.42, y*(W/2+.03), 2.85), GL) for y in (-1, 1)]
    s = P["hold"]; s.loft([octa(10.6, W, HT, 0), octa(25.6, W, HT, 0)])
    for i in range(6): strip(s, 10.75+i*2.93, 10.9+i*2.93, W, HT, 0)
    strip(s, 22.75, 23.35, W, HT, 0, m=WH, out=.02); patches(s, 8, 9, 11.4, 21.5, W, .9, 2.7)                                                        # one pale band, painted by hand
    for i in range(5): [s.box((11.6+i*2.3, y*(W/2-.02), 2.5), (12.0+i*2.3, y*(W/2+.03), 2.85), GL) for y in (-1, 1)]
    s.beam((10.6, .55, HT+.1), (25.6, .55, HT+.1), .22); s.beam((10.6, .25, HT+.07), (25.6, .25, HT+.07), .14)                                      # pipes along the back
    for y in (-1, 1): s.loft([octa(13.2, .6, .6, .2, y=y*2.3), octa(14.2, 1.5, 1.35, -.15, y=y*2.55), octa(20.5, 1.5, 1.35, -.15, y=y*2.55), octa(22.2, .5, .5, .3, y=y*2.3)], TR)
    s = P["tail"]; s.loft([octa(25.6, W, HT, 0), octa(30.6, W, 4.0, .1), octa(33.6, 3.4, 3.4, .45), octa(36.6, 2.2, 2.8, .9)])
    for x in (25.75, 28.2, 30.55): strip(s, x, x+.14, W, HT-.04*(x-25), .02*(x-25))
    s.flat([(26.4, -1.5, -.05), (31.2, -1.5, .1), (31.2, 1.5, .1), (26.4, 1.5, -.05)], TR, True); door(s, 27.0, -W/2); [s.box((29.3, y*(W/2-.02), 2.5), (29.7, y*(W/2+.03), 2.85), GL) for y in (-1, 1)]; patches(s, 5, 3, 26.2, 28.6, W, .9, 2.4)
    s = P["fin"]; blade(s, ((31.6, 0, 3.7), 5.0, .42), ((34.7, 0, 9.2), 2.4, .22), (0, 1, 0)); s.box((34.8, -.16, 9.2), (37.2, .16, 9.42)); s.box((36.6, -.13, 9.4), (36.95, .13, 9.75), LA); blade(s, ((28.4, 0, 4.0), 3.4, .1), ((32.4, 0, 5.2), .5, .1), (0, 1, 0), TR)
    for k, y in (("stabL", 1), ("stabR", -1)): blade(P[k], ((33.6, y*.9, 2.9), 2.9, .3), ((34.7, y*6.4, 3.2), 1.7, .16), (0, 0, 1))
    blade(P["wingC"], ((14.9, -2.6, 4.3), 4.4, .85), ((14.9, 2.6, 4.3), 4.4, .85), (0, 0, 1)); P["wingC"].box((15.4, -1.6, 3.9), (18.8, 1.6, 4.35))
    for k, o, g, y in (("wingL", "outL", "engL", 1), ("wingR", "outR", "engR", -1)):
        blade(P[k], ((14.9, y*2.6, 4.3), 4.4, .85), ((15.2, y*8.2, 4.5), 3.8, .70), (0, 0, 1)); blade(P[o], ((15.2, y*8.2, 4.5), 3.8, .70), ((16.0, y*22, 5.1), 2.0, .32), (0, 0, 1)); P[o].box((16.0, y*21.9, 4.95), (18.0, y*22.1, 5.3))
        P[k].beam((16.6, y*2.15, .95), (16.4, y*7.4, 4.2), .30, .16); P[k].beam((17.9, y*2.15, .95), (17.6, y*7.4, 4.2), .22, .12)              # wing struts: cheap and rough
        for d in (.35, .62): P[o].beam((15.4+d*3.2, y*8.6, 4.85), (16.0+d*1.8, y*21, 5.28), .07)
        s = P[g]; s.loft([octa(12.4, 1.1, 1.1, 3.35, y=y*5.9), octa(13.0, 1.75, 1.8, 2.98, y=y*5.9), octa(16.6, 1.75, 1.8, 2.98, y=y*5.9), octa(18.8, .8, .9, 3.6, y=y*5.9)]); prop(s, (12.2, y*5.9, 3.9), 2.6, 4); s.box((12.32, y*5.9-.35, 2.95), (13.3, y*5.9+.35, 3.2), DK)
        for i in range(3): s.beam((14.0+i*.55, y*(5.9+.8), 3.9), (14.35+i*.55, y*(5.9+1.15), 3.75), .16, m=DK)
        strip_(s, 13.6, y*5.9, 1.75, 1.8, 2.98); strip_(s, 16.3, y*5.9, 1.75, 1.8, 2.98)
    g = P["gear"]; [ski(g, 17.6, y*2.75, .1, -1.55, 4.4, .9) for y in (-1, 1)]; ski(g, 6.0, 0, .05, -1.55, 3.0, .8)
    for x, y, r in ((17.75, 2.75, .64), (17.75, -2.75, .64), (6.1, 0, .5)): [wheel(g, x, y+d, -1.42+r, r) for d in (-.62, .62)]                  # wheels through the skis, so that he can use a road as well as snow
    return P, 1.55
def wheel(s, x, y, z, r, w=.34):
    ring = lambda y_, q: [V((x+q*math.cos(i*math.pi/6), y_, z+q*math.sin(i*math.pi/6))) for i in range(12)]; s.loft([ring(y-w/2, r*.8), ring(y-w/2+.06, r), ring(y+w/2-.06, r), ring(y+w/2, r*.8)][::1], DK)
    for k in (-1, 1): s.box((x-.16, y+k*(w/2), z-.16), (x+.16, y+k*(w/2+.05), z+.16))
def strip_(s, x, y, w, h, z): s.loft([octa(x, w+.1, h+.1, z-.05, y=y), octa(x+.12, w+.1, h+.1, z-.05, y=y)], TR)
# ------------------------------------------------------------------------------------------------------------------- B: the crane
def crane():
    """27 m long, 34 m wide. A small crew cab and two engines on one straight wing; two open girders carry the tail; the hold is a box that hangs under it and can be dropped"""
    P = {k: Shape() for k in ("cab", "pod", "wingC", "wingL", "wingR", "engL", "engR", "boomL", "boomR", "tail", "gear")}; Z = 4.0
    s = P["cab"]; s.loft([octa(0, 1.3, 1.1, Z+.5), octa(.9, 2.3, 2.2, Z+.05), octa(2.4, 2.7, 2.6, Z), octa(9.8, 2.7, 2.6, Z), octa(12.6, 1.5, 1.5, Z+.6)], glass={(1, 3), (1, 5), (1, 4), (1, 2), (1, 6)})
    for x in (2.5, 4.9, 9.6): strip(s, x, x+.13, 2.7, 2.6, Z)
    strip(s, 5.5, 5.95, 2.7, 2.6, Z, m=WH, out=.02); door(s, 3.2, -1.35, 1.0, 1.7, Z+.3); s.box((3.4, -.4, Z+2.55), (5.0, .4, Z+3.0)); s.beam((4.0, .2, Z+3), (4.4, .9, Z+4.4), .05); s.beam((.2, 0, Z+.8), (-1.2, 0, Z+.8), .09, k=.5); patches(s, 2, 3, 6.4, 8.6, 2.7, Z+.7, Z+1.4)
    s = P["pod"]; s.loft([octa(2.2, 3.3, 2.6, .35), octa(3.0, 3.76, 3.17, 0), octa(14.2, 3.76, 3.17, 0), octa(15.0, 3.3, 2.6, .35)])
    for i in range(5): strip(s, 3.2+i*2.7, 3.34+i*2.7, 3.76, 3.17, 0)
    door(s, 4.1, -1.88); s.box((14.98, -1.2, .4), (15.08, 1.2, 2.6), DK); patches(s, 7, 6, 6.4, 13, 3.76, .8, 1.9)
    for x in (4.2, 8.8, 12.6): [s.beam((x, y*1.0, 3.1), (x+.2, y*.85, Z+.4), .24) for y in (-1, 1)]; s.beam((x, -1.2, 3.28), (x, 1.2, 3.28), .3)
    for y in (-1, 1): s.beam((4.2, y*1.0, 3.2), (8.8, y*.9, Z+.2), .12)
    blade(P["wingC"], ((5.6, -4.9, Z+2.3), 4.0, .8), ((5.6, 4.9, Z+2.3), 4.0, .8), (0, 0, 1))
    for k, g, b, y in (("wingL", "engL", "boomL", 1), ("wingR", "engR", "boomR", -1)):
        blade(P[k], ((5.6, y*4.9, Z+2.3), 4.0, .8), ((6.3, y*17, Z+2.9), 2.6, .4), (0, 0, 1)); P[k].box((6.3, y*16.9, Z+2.5), (9.1, y*17.12, Z+3.5)); P[k].beam((7.2, y*5.6, Z+1.2), (7.4, y*10.4, Z+2.4), .2, .12)
        s = P[g]; s.loft([octa(3.3, 1.1, 1.1, Z+1.45, y=y*4.9), octa(3.9, 1.8, 1.9, Z+1.05, y=y*4.9), octa(8.6, 1.8, 1.9, Z+1.05, y=y*4.9), octa(10.4, 1.4, 1.4, Z+1.3, y=y*4.9)]); prop(s, (3.1, y*4.9, Z+2.0), 2.55, 4); s.box((3.2, y*4.9-.35, Z+.95), (4.6, y*4.9+.35, Z+1.2), DK); [s.beam((5.2+i*.6, y*5.75, Z+2), (5.55+i*.6, y*6.1, Z+1.9), .16, m=DK) for i in range(3)]; strip_(s, 4.3, y*4.9, 1.8, 1.9, Z+1.05); strip_(s, 8.3, y*4.9, 1.8, 1.9, Z+1.05)
        s = P[b]; lattice(s, (10.3, y*4.9, Z+2.0), (25.4, y*4.9, Z+2.4), 1.5, .85, 8); s.box((13.9, y*4.9-.68, Z+1.4), (17.6, y*4.9-.62, Z+2.7), PL); s.beam((10.3, y*4.9, Z+2.0), (25, y*4.9, Z+2.4), .2)
        blade(P["tail"], ((23.8, y*4.9, Z+1.4), 2.9, .3), ((25.3, y*4.9, Z+5.2), 1.8, .18), (0, 1, 0)); P["tail"].box((25.3, y*4.9-.1, Z+5.2), (27.1, y*4.9+.1, Z+5.4))
    P["tail"].box((26.6, 4.78, Z+5.4), (26.95, 5.04, Z+5.75), LA); blade(P["tail"], ((24.4, -4.9, Z+3.1), 2.3, .3), ((24.4, 4.9, Z+3.1), 2.3, .3), (0, 0, 1))
    g = P["gear"]
    for y in (-1, 1): g.beam((6.6, y*4.9, Z+1.2), (6.4, y*4.6, -.3), .3); g.beam((8.4, y*4.9, Z+1.2), (7.0, y*4.6, -.1), .18); g.beam((6.6, y*4.6, .5), (6.6, y*1.4, Z+.2), .14); ski_(g, 6.8, y*4.6, -.75, 4.6, .85)
    ski_(g, 1.9, 0, -.75, 2.4, .6); g.beam((1.9, 0, -.5), (1.7, 0, Z+.3), .24); g.beam((1.9, 0, .6), (3.4, 0, Z+.1), .14); return P, .75
def ski_(s, x, y, z, L, w): s.loft([[V((x+a, y+b*w/2, z+c)) for b, c in ((-1, e), (1, e), (1, e+.2), (-1, e+.2))] for a, e in ((-L*.60, .75), (-L*.46, .12), (-L*.3, 0), (L*.4, 0), (L*.5, .06))], TR); s.beam((x-L*.3, y, z+.28), (x+L*.35, y, z+.28), .3, .25)
# ------------------------------------------------------------------------------------------------------------------- C: the barge
def barge():
    """25 m long, 17 m wide. A slab-sided armoured hull that hangs between four square jet blocks. No propellers; it lands straight down"""
    P = {k: Shape() for k in ("nose", "hold", "tail", "jetFL", "jetFR", "jetBL", "jetBR", "fins", "gear")}
    sec = lambda x, w, h, z, t=.72: [V((x, a*w/2, z+b*h)) for a, b in ((-t, 0), (t, 0), (1, .28), (1, .62), (t*.92, 1), (-t*.92, 1), (-1, .62), (-1, .28))]
    s = P["nose"]; s.loft([sec(0, 2.0, .9, 1.0), sec(1.3, 3.6, 2.1, .45), sec(4.0, 4.9, 3.9, .05), sec(8.0, 5.2, 4.2, 0)], glass={(1, 4), (1, 3), (1, 5)}); s.box((1.0, -.9, .2), (2.2, .9, .6)); s.box((.95, -.6, .28), (1.05, .6, .5), GL); s.loft([sec(4.6, 1.6, .5, 3.95), sec(5.2, 2.2, .85, 3.95), sec(7.8, 2.2, .85, 3.95)], TR); 
    s = P["hold"]; s.loft([sec(8, 5.2, 4.2, 0), sec(17.5, 5.2, 4.2, 0)])
    for i in range(5): x = 8.1+i*2.27; s.loft([sec(x, 5.36, 4.36, -.08), sec(x+.3, 5.36, 4.36, -.08)], TR)
    s.loft([sec(15.4, 5.24, 4.24, -.02), sec(16.0, 5.24, 4.24, -.02)], WH); door(s, 10.75, -2.62, 1.3, 2.0, .45); patches(s, 4, 8, 8.8, 14.6, 5.2, 1.3, 1.9); s.box((8.6, -.8, 4.15), (16.8, .8, 4.6)); [s.beam((8.4, y, 4.35), (17.2, y, 4.35), .2) for y in (-1.15, 1.15)]
    s = P["tail"]; s.loft([sec(17.5, 5.2, 4.2, 0), sec(21, 5.0, 4.0, .2), sec(25, 3.8, 2.4, 1.7)]); s.flat([(18.6, -1.7, .02), (24.4, -1.25, 1.42), (24.4, 1.25, 1.42), (18.6, 1.7, .02)], TR, True); s.loft([sec(20.9, 5.2, 4.2, .1), sec(21.15, 5.2, 4.2, .1)], TR)
    for y in (-1, 1): blade(P["fins"], ((20.4, y*1.5, 3.7), 4.2, .35), ((23.2, y*3.9, 7.4), 2.2, .2), (0, .84, -.54*y))
    P["fins"].box((24.7, 3.75, 7.4), (25.05, 4.05, 7.75), LA)
    for k, x, y, t in (("jetFL", 6.6, 1, 28), ("jetFR", 6.6, -1, 28), ("jetBL", 17.6, 1, 28), ("jetBR", 17.6, -1, 28)):
        s = P[k]; Q = Matrix.Rotation(math.radians(t), 3, "Y"); c = V((x, y*6.6, 3.5)); a = Shape(); L = 2.7; bx = lambda x_, w, h: [V((x_, p, q)) for p, q in ((-w/2, -h/2+.35), (-w/2+.35, -h/2), (w/2-.35, -h/2), (w/2, -h/2+.35), (w/2, h/2-.35), (w/2-.35, h/2), (-w/2+.35, h/2), (-w/2, h/2-.35))]
        a.loft([bx(-L, 1.9, 1.9), bx(-L+.5, 2.4, 2.4), bx(L*.55, 2.4, 2.4), bx(L, 1.7, 1.7)]); a.box((-L-.02, -.72, -.72), (-L+.1, .72, .72), DK); a.box((L-.1, -.62, -.62), (L+.03, .62, .62), DK)
        for z in (-.36, 0, .36): a.beam((-L-.05, -.75, z), (-L-.05, .75, z), .09)
        for z_ in (-1.9, .1, 1.2): a.loft([bx(z_, 2.52, 2.52), bx(z_+.16, 2.52, 2.52)], TR)
        a.beam((-1.6, .4, 1.25), (1.0, .4, 1.25), .18); s.v = [tuple(c+Q.inverted() @ V(p)) for p in a.v]; s.F, s.uv, s.mi = a.F, a.uv, a.mi
        s.beam((x, y*2.3, 3.35), (x, y*5.5, 3.5), 1.5, .8, PL); s.beam((x-.9, y*2.5, 1.7), (x-.2, y*5.5, 3.1), .24); s.beam((x+.9, y*2.5, 1.7), (x+.2, y*5.5, 3.1), .24)
    g = P["gear"]
    for y in (-1, 1): g.box((5.4, y*1.75-.32, -1.05), (19.6, y*1.75+.32, -.8)); g.beam((5.5, y*1.75, -.95), (4.2, y*1.75, -.35), .5, .2); [g.beam((x, y*1.6, .15), (x+.2, y*1.75, -.85), .28) for x in (6.6, 11.4, 18.0)]
    return P, 1.05
ALL = dict(A=hauler, B=crane, C=barge)

# how each comes apart: piece -> how far it is pulled away in the drawing of the breaks
APART = dict(
 A=dict(nose=(-5, 0, 0), hold=(0, 0, 0), tail=(5, 0, 0), fin=(5, 0, 1.6), stabL=(5, 2, 0), stabR=(5, -2, 0), wingC=(0, 0, 2.4), wingL=(0, 1.2, 2.4), wingR=(0, -1.2, 2.4), outL=(0, 4.5, 2.4), outR=(0, -4.5, 2.4), engL=(-2.6, 1.2, 1.6), engR=(-2.6, -1.2, 1.6), gear=(0, 0, 0)),
 B=dict(cab=(-3.5, 0, 1.8), pod=(0, 0, 0), wingC=(0, 0, 2.6), wingL=(0, 3, 2.6), wingR=(0, -3, 2.6), engL=(-1.5, 1.5, 1.5), engR=(-1.5, -1.5, 1.5), boomL=(3.5, 1.5, 1.6), boomR=(3.5, -1.5, 1.6), tail=(6, 0, 1.6), gear=(0, 0, 0)),
 C=dict(nose=(-4, 0, 0), hold=(0, 0, 0), tail=(4, 0, 0), fins=(5, 0, 1.6), jetFL=(-1.5, 2.6, .6), jetFR=(-1.5, -2.6, .6), jetBL=(1, 2.6, .6), jetBR=(1, -2.6, .6), gear=(0, 0, 0)))
