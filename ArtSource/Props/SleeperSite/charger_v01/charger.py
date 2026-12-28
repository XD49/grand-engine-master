# ART-SLEEPER-CHARGER-1: the four-legged charger of the first raid as rigid parts on hinges, and three ways it lies frozen. Concept block-out in metres, front to -Y, z = 0 is the snow.
# Sizes follow the grey box he fought (SwarmBreaker.cs): body 2.0 wide, 1.3 high, 3.0 long, 0.6 m over the ground; a ram plate 2.2 wide; a hump; four legs at x 1.1, y 0.96; the vent on its brow, 0.6 wide.
# New: the skin (lapped plates, cables, the faith ring round the vent) and a knee in each leg. The core sits behind the vent, the place he shoots.
# Every pose uses the same parts at the same size. A pose only turns them.
import sys, os, math, random; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))+"/../knocker_v01"); from knocker import *
L1, L2 = .70, .66                                # thigh, shin
VENT = V((0, -1.66, 1.24)); VAX = V((0, -1, .16)).normalized()
def cable(s, a, b, sag, r=.035, n=5, side=(0, 0, 0)):
    a, b, q = V(a), V(b), V(side); P = [a.lerp(b, i/n)+(V((0, 0, -sag))+q)*4*(i/n)*(1-i/n) for i in range(n+1)]
    for p, t in zip(P, P[1:]): s.beam(p, t, r*2, m=DK)
def sect(y, w, z0, z1, c=.26, top=.62):
    """a slice of the body: a box with cut corners, narrower on top"""
    return [V((x, y, z)) for x, z in ((-w/2+c, z0), (w/2-c, z0), (w/2, z0+c), (w/2, z1-c*1.5), (w/2*top, z1), (-w/2*top, z1), (-w/2, z1-c*1.5), (-w/2, z0+c))]
def trunk(lid="open", core=True):
    s = S3(); s.loft([sect(-1.35, 1.45, .12, 1.10), sect(-1.2, 1.7, .06, 1.16), sect(1.25, 1.62, .06, 1.12), sect(1.45, 1.2, .2, .95)], DK)      # the dark inside
    # five lapped plates from the tail to the shoulders: each stands over the one behind it
    for i, (y0, y1, w0, w1, z1, z2, m) in enumerate(((.98, 1.50, 1.72, 1.40, 1.16, 1.02, PL), (.42, 1.08, 1.86, 1.76, 1.26, 1.16, PL), (-.14, .54, 1.96, 1.88, 1.34, 1.24, RUST), (-.72, 0, 2.0, 1.98, 1.36, 1.32, PL), (-1.42, -.58, 1.84, 2.04, 1.30, 1.38, PL))):
        s.loft([sect(y0, w0, .02+.03*(i == 0), z1), sect(y0+.05, w0*1.01, .0, z1+.01), sect(y1, w1, .04, z2)], m)
        for x in (-1, 1): studs(s, (x*w0*.505, y0+.12, .36), (x*w0*.505, y0+.12, 1.0), 4, .035, out=(x, 0, 0)); studs(s, (x*.06, y0+.12, z1), (x*.56, y0+.12, z1), 3, .03, out=(0, 0, 1))
    # the hump: an engine block under two plates, pipes along it
    H = lambda y, w, z: [V((x*w, y, q)) for x, q in ((-1, 1.2), (1, 1.2), (1, z-.12), (.7, z), (-.7, z), (-1, z-.12))]
    s.loft([H(-.45, .50, 1.58), H(-.38, .60, 1.70), H(.30, .60, 1.70), H(.34, .52, 1.62)], PL); s.loft([H(.24, .53, 1.60), H(.95, .53, 1.56), H(1.05, .42, 1.40)], TR); [s.box((-.62, y, 1.2), (.62, y+.05, 1.74-.12*(y > .2)), TR) for y in (-.18, .10)]
    for x, z in ((-.30, 1.62), (-.02, 1.66), (.27, 1.60)): s.round((x, .50, z), (0, 1, 0), [(0, .09), (.52, .09), (.55, .12), (.62, .12)], 8, TR)
    for x in (-.52, .52): s.round((x, 1.36, .62), (x*.4, 1, .15), [(0, .17), (.18, .17), (.20, .21), (.34, .21), (.34, .15), (.20, .13)], 10, TR)          # two exhausts
    # the brow: a round housing, the vent in it, the faith ring round it, a visor over it
    s.round(VENT-VAX*.62, VAX, [(0, .40), (.10, .47), (.50, .47), (.54, .42), (.62, .42), (.62, .31), (.38, .29)], 14, TR); s.hoop(VENT-VAX*.06, VAX, .56, .09, .09, 28, .09, gap=(3, 4, 5)); u = V((1, 0, 0)); w = u.cross(VAX)
    if core:
        s.round(VENT-VAX*.30, VAX, [(0, .29), (.10, .29), (.20, .17)], 12, CO); [s.beam(VENT+u*o+w*.33+VAX*.01, VENT+u*o-w*.33+VAX*.01, .05) for o in (-.17, 0, .17)]
    else: s.round(VENT-VAX*.30, VAX, [(0, .29), (.02, .29)], 12, DK)
    # the shutter: three curved plates that slide. Open = pushed back over the housing like a hood; shut = down in front of the vent
    for i in range(3):
        c, r0 = VENT-VAX*(.16+.13*i), .60-.035*i
        if lid == "open": A, B = [[c+VAX*o+(u*math.cos(a)-w*math.sin(a))*q for a in [math.pi*(.07+.86*j/8) for j in range(9)] for o, q in ((e, r0), (e, r0-.05))] for e in (0, -.16)]; s.loft([[*A[0::2], *A[1::2][::-1]], [*B[0::2], *B[1::2][::-1]]], (PL, PL, RUST)[i])
        else: s.beam(VENT-u*.33+w*(.2*(i-1))+VAX*.05, VENT+u*.33+w*(.2*(i-1))+VAX*.05, .06, .20, PL)
    # the ram: three heavy panels, the middle one low so the vent looks over it, a ploughed edge under them
    for x0, x1, z1, y in ((-1.1, -.44, 1.09, -1.50), (.44, 1.1, 1.05, -1.50), (-.48, .48, .74, -1.56)):
        a = [V((x, q, z)) for z, q in ((.10, y-.20), (.02, y-.34), (.34, y-.37), (z1-.10, y-.26), (z1, y-.10), (z1, y+.12), (.10, y+.12)) for x in (x0,)]; s.loft([[V((x0, p.y+(.16 if x0 < -1 else 0), p.z)) for p in a], [V((x0+.10, p.y, p.z)) for p in a], [V((x1-.10, p.y, p.z)) for p in a], [V((x1, p.y+(.16 if x1 > 1 else 0), p.z)) for p in a]], PL)
        studs(s, (x0+.08, y-.32, .62), (x1-.08, y-.32, .62), 3 if x1-x0 < .8 else 4, .05)
    s.beam((-1.06, -1.80, .06), (1.06, -1.80, .06), .16, .12, RUST); s.beam((-.92, -1.89, .52), (-.58, -1.88, .24), .03, m=DK); s.beam((.62, -1.87, .80), (.98, -1.88, .40), .03, m=DK); s.beam((.80, -1.88, .60), (1.0, -1.86, .70), .03, m=DK)      # old scars
    for x in (-1, 1):
        s.beam((x*.78, -1.42, .40), (x*.86, -.80, .30), .20, .16, TR)
        for y in (-.96, .96): s.round((x*.86, y, .36), (x, 0, 0), [(0, .30), (.12, .30), (.16, .24)], 12, TR)          # the hips
        # looms: from the hump into the brow, along the flank, and loops that hang under the belly
        [cable(s, (x*(.38+.08*i), -.42, 1.52-.05*i), (x*(.30+.07*i), -1.30, 1.42-.10*i), -.10+.05*i, .03, 4, (x*.10, 0, 0)) for i in range(3)]; [cable(s, (x*.98, -.62+.1*i, .72-.12*i), (x*.90, .95, .70-.13*i), .10+.05*i, .03, 5, (x*.10, 0, 0)) for i in range(2)]
        [cable(s, (x*(.22+.2*i), -1.15+.3*i, .06), (x*(.30+.12*i), .55+.25*i, .06), .16+.07*i, .032, 5) for i in range(3)]
    cable(s, (-.35, 1.30, 1.0), (-.75, 1.42, .35), -.05, .04, 5, (0, .22, 0)); cable(s, (.10, 1.42, .95), (.30, 1.45, .28), .0, .04, 5, (.1, .25, 0)); return s
def hoof():
    """a blunt iron hoof with three teeth for the ice"""
    s = S3(); s.round((-.17, 0, 0), (1, 0, 0), [(0, .13), (.34, .13)], 10, TR); R = lambda z, a, b: [V((x*a, y*b, z)) for x, y in ((-.6, -1), (.6, -1), (1, -.5), (1, .7), (.7, 1), (-.7, 1), (-1, .7), (-1, -.5))]; s.loft([R(-.04, .12, .14), R(-.12, .20, .22), R(-.24, .22, .25)], PL)
    for x in (-.12, 0, .12): s.beam((x, -.16, -.20), (x*1.1, -.24, -.34), .09, m=TR, k=.35)
    return s
def build(pose):
    """pose: at (the middle of the body's belly), lean (nose down +), roll, turn, feet as targets. gives (shape, vent's middle, vent's axis, feet)"""
    P = pose; T = Matrix.Translation(P["at"]) @ Matrix.Rotation(math.radians(P.get("turn", 0)), 4, "Z") @ Matrix.Rotation(math.radians(P.get("roll", 0)), 4, "Y") @ Matrix.Rotation(math.radians(P.get("lean", 0)), 4, "X"); s = S3(); add(s, trunk(P.get("lid", "open"), P.get("core", True)), T); J = {}; X = T.to_3x3() @ V((1, 0, 0))
    for k, x, y in (("FR", -1, -.96), ("FL", 1, -.96), ("BR", -1, .96), ("BL", 1, .96)):
        h = T @ V((x*1.12, y, .36)); f, hint = P[k]; n, e = ik(h, f, L1, L2, hint); add(s, tube(L1, .36, .38, 1.16), bone(h, n, X)); add(s, tube(L2, .30, .32, .95), bone(n, e, X)); add(s, hoof(), bone(e, e-V(P.get("sole"+k, (0, 0, 1))), X)); s.beam(h.lerp(n, .2)+X*x*.05+(h-n).cross(X).normalized()*.24, n.lerp(e, .4)+(h-n).cross(X).normalized()*.12, .06, m=TR); J[k] = e
    return s, T @ VENT, T.to_3x3() @ VAX, J
def legs(at, z=.22): return {k: ((x*1.16, y+at, z), (0, b, .1)) for k, x, y, b in (("FR", -1, -1.12, 1), ("FL", 1, -.88, 1), ("BR", -1, .92, -1), ("BL", 1, 1.14, -1))}
STAND = dict(at=(0, 0, .60), **legs(0))
# A: it lay down. Legs folded under its sides, the ram on the snow.
BED = dict(at=(0, 0, .02), lean=5, roll=-5, turn=6, FR=((-1.55, -1.55, .14), (-.5, .9, 1)), FL=((1.35, -1.50, .14), (.4, .9, 1)), BR=((-1.45, .35, .12), (-.4, .8, 1)), BL=((1.62, 1.75, .12), (.5, -.3, 1)))
# B: it was climbing out. The tail is deep in the snow, the nose and one leg are up.
REAR = dict(at=(0, .35, -.30), lean=-26, roll=5, turn=-5, FR=((-1.62, -1.15, 1.55), (-.2, -1, .3)), soleFR=(0, .55, -.8), FL=((1.45, -1.20, .16), (.5, -.6, 1)), BR=((-1.2, 1.3, -1.5), (0, 1, 0)), BL=((1.2, 1.3, -1.5), (0, 1, 0)))
# C: it fell on its side. Its legs stand out stiff, its belly and its cables show.
SIDE = dict(at=(-.55, 0, .92), roll=80, lean=0, turn=-10, FR=((-1.75, -1.75, 1.95), (-.3, -1, .6)), soleFR=(.9, .2, .1), FL=((-1.55, -1.35, .12), (0, -1, .1)), soleFL=(.9, .3, .2), BR=((-1.95, 1.0, 1.55), (.1, 1, .5)), soleBR=(.9, -.2, .3), BL=((-1.6, 1.45, .10), (0, 1, .1)), soleBL=(.9, 0, .2))
POSES = dict(A=BED, B=REAR, C=SIDE)
if __name__ == "__main__":
    for k, p in dict(UP=STAND, **POSES).items():
        s, c, ax, J = build(p); v = [q for q in s.v if q[2] > 0]; g = lambda i: (min(q[i] for q in v), max(q[i] for q in v)); print(k, "x %.2f %.2f y %.2f %.2f z %.2f %.2f" % (*g(0), *g(1), *g(2)), "core", tuple(round(q, 2) for q in c), "looks", tuple(round(q, 2) for q in ax), "tris", sum(len(f)-2 for f in s.F), "short", {n: round((J[n]-V(p[n][0])).length, 2) for n in J})
