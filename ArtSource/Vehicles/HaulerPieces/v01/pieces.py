# ART-HAULER-PIECES-1: three walk-in hulls and five scatter pieces of the approved hauler (ART-PLANE-1, aircraft A), 1.3 times its first size.
# blender -b --factory-startup -P pieces.py -- <folder>        writes one FBX for each piece: the steel, its COL_ solid, and empty points
# The pivot lies on the ground before sinking: the game sinks a piece 10 to 40 cm. The Shapes here are drawn with their snow line at z = 0; the walk-in ones go out raised by LIFT.
import sys, os; HV = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HV); from shape import *
RX = lambda a: Matrix.Rotation(math.radians(a), 4, "X"); RY = lambda a: Matrix.Rotation(math.radians(a), 4, "Y"); RZ = lambda a: Matrix.Rotation(math.radians(a), 4, "Z"); MV = lambda *p: Matrix.Translation(p)
W, H = 5.72, 5.46; ROOF = [3, 3.5, 4, 4.5, 5, 5.5, 6]; RIGHT, LEFT = ["D", 2, 3], [6, 7, "E"]; RING = ["D", 2, 3, 4, 5, 6, 7, "E"]
def window(h, x, c0, c1, L=.55):
    for d0, d1, ins in ((0, -.03, False), (T, T+.03, True)): h.pad(x-.07, x+L+.07, c0-.022, c1+.022, d0, d1, TR, STEEL, ins); h.pad(x, x+L, c0, c1, d1, d1+(-.012 if not ins else .012), TR, GLASS, ins)
def patch(h, seed, n, x0, x1, cs=((2.1, 2.9), (6.1, 6.9)), no=()):
    r = random.Random(seed)
    for i in range(n):
        a, b = cs[i % len(cs)]; L, c = r.uniform(.7, 1.7), r.uniform(.22, .36); x, c0 = r.uniform(x0, x1-L), r.uniform(a, b-c)
        if any(p < x+L and x < q for p, q in no): continue
        h.pad(x, x+L, c0, c0+c, 0, -.03-.008*(i % 3), PL, (RUST, STEEL, PAINT)[i % 3])
def bench(s, x0, x1, y, sd):
    """a folding bench on the wall: canvas on a tube frame"""
    s.box((x0, y, DECK+.40), (x1, y+sd*.42, DECK+.47), CL, (.34, .31, .27)); [s.box((x, y, DECK), (x+.05, y+sd*.05, DECK+.40), TR, STEEL, skip=(0, 1)) for x in (x0+.1, x1-.15)]
def crate(s, x, y, z, a, b, c, turn=0., tint=(.36, .38, .34)):
    s.box((x-a/2, y-b/2, z), (x+a/2, y+b/2, z+c), IN, tint, turn=turn, skip=(0,)); Q = Matrix.Translation((x, y, 0)) @ RZ(turn)
    for d in (-.32, .32): s.box((x+d*a-.03, y-b/2-.015, z), (x+d*a+.03, y+b/2+.015, z+c+.015), TR, SOOT, solid=False, skip=(0,)) if not turn else 0
def plate(s, a, b, out, L=2.0, skew=(0, 0), tint=STEEL):
    """a floor plate torn loose and bent down at a way in: from the floor's edge a-b down into the ground, so that he walks up it at any depth. One convex solid"""
    a, b = V((*a, DECK-.006)), V((*b, DECK-.006)); d = V((*out, 0)); e = (b-a).normalized(); R = []
    for f, z, w in ((0, 0, 0), (.5, -.27, .06), (1, -.74, .22)): R.append((a+d*L*f+e*(w+skew[0]*f)+V((0, 0, z)), b+d*L*f-e*(w-skew[1]*f)+V((0, 0, z))))
    U = [[p-V((0, 0, .09)) for p in r] for r in R]; c = sum((p for r in R+U for p in r), V())/12
    for i in (0, 1):
        s.flat([R[i][0], R[i][1], R[i+1][1], R[i+1][0]], PL, c, tint); s.flat([U[i][0], U[i][1], U[i+1][1], U[i+1][0]], PL, (R[i][0]+R[i+1][1])/2, SOOT)
        for k in (0, 1): s.flat([R[i][k], R[i+1][k], U[i+1][k], U[i][k]], TR, (R[i][1-k]+R[i+1][1-k])/2, SOOT)
    s.flat([R[2][0], R[2][1], U[2][1], U[2][0]], TR, c, SOOT); s.solid([p for r in R+U for p in r])
def nose():
    """the flight deck stays a closed room behind a wall with a doorway; behind it one side is torn away and the roof reaches over"""
    s = Shape(3); s.soot = [((12.6, 1.0, 3.5), 4.2, .9), ((9.6, -2.8, 2.6), 2.4, .8), ((1.0, 0, 1.4), 1.8, .5)]
    h = Hull(s, [(0, 1.82, 2.08, 1.3), (1.3, 3.9, 3.77, .715), (3.38, 4.94, 4.68, .325), (6.63, W, H, 0), (13.8, W, H, 0)], [0, 1.3, 3.38, 6.63, 9.3, 11.2, 12.6],
             gone={(4, i) for i in (12, 13, 14, 15)} | {(5, i) for i in (12, 13, 14, 15)} | {(1, 9)}, inner=(1, None),
             move={(4, 6.65): (.10, 0), (4, 6.3): (.45, 0), (4, 6): (1.15, 0), (5, 6): (0, -.30)},
             b={2: 0, 2.35: .15, 2.7: .45, 3: 1.05, 3.5: .55, 4: 1.2, 4.5: .65, 5: 1.05, 5.5: -.1, 6: -.75}); h.build()
    # the flight deck's glass: seven panes, one of them gone
    e = .06
    for c0, c1, i in ((3, 3.5, 6), (3.5, 4, 7), (4, 4.5, 8), (5, 5.5, 10), (5.5, 6, 11)):
        f = .10*(c1-c0)*2; [h.pad(1.3+.17, 3.38-.14, c0+f*.55, c1-f*.55, d0, d1, TR, GLASS, ins) for d0, d1, ins in ((0, -.02, False), (T, T+.02, True))]
    for x in (6.63, 9.16): h.band(x if x < 9 else 8.98, .20, 0, -.05, RING)
    h.band(11.2, .20, 0, -.05, ["D", 2, 3, 4, 5]); h.band(1.3, .14, 0, -.05, [0, 1, "D", 2, 3, 4, 5, 6, 7, "E"])
    for x in (4.9, 8.2): h.band(x, .16, T, T+.05, RING, inside=True)
    h.band(10.3, .16, T, T+.05, ["D", 2, 3, 4, 5], inside=True); h.band(11.9, .16, T, T+.05, ["D", 2, 3, 4, 5], inside=True)
    for x in (7.5, 9.6): window(h, x, 2.62, 2.79)
    window(h, 7.5, 6.21, 6.38); patch(h, 4, 7, 6.9, 12.2, no=((7.3, 8.3), (9.3, 12.6)) ); h.pad(9.9, 11.5, 2.08, 2.45, 0, -.035, PL, RUST); h.pad(7.0, 8.4, 6.55, 6.9, 0, -.035, PL, RUST)
    h.wall(1.32, .10); h.wall(6.70, .12, (-.62, 1.10, 2.45))
    # the radio hump with two bent whips, the probe
    zt = lambda x: h.P(x, 4.5).z; s.loft([[V((x, y, z)) for y, z in ((-w, zt(x)-.03), (w, zt(x)-.03), (w*.8, zt(x)+q), (-w*.8, zt(x)+q))] for x, w, q in ((3.7, .5, .25), (4.3, .65, .75), (6.4, .65, .75), (7.3, .5, .3))], PL)
    s.beam((4.7, -.3, zt(4.7)+.72), (5.3, -1.1, zt(5)+2.3), .05); s.beam((5.6, .3, zt(5.6)+.72), (6.9, .9, zt(6)+1.1), .05); s.beam((.05, 0, 1.5), (-1.5, .25, 1.2), .13, k=.5)
    s.indoor = True          # inside: the desk, one seat, the bare rails of the seat that was torn out, a bench, a crate
    s.loft([[V((x, y, z)) for x, z in ((1.42, DECK), (2.02, DECK), (2.02, DECK+.72), (1.70, DECK+1.02), (1.42, DECK+1.02))] for y in (-.95, .95)], TR, tint=(.30, .32, .33), k=2)
    for y in (-.55, 0, .55): s.box((1.99, y-.17, DECK+.42), (2.05, y+.17, DECK+.66), TR, GLASS, solid=False, skip=(5,))
    s.box((2.75, .55, DECK), (3.15, .85, DECK+.36), TR, STEEL, skip=(0,)); s.box((2.65, .40, DECK+.36), (3.25, 1.0, DECK+.50), CL, (.30, .27, .24)); s.loft([[V((x, y, z)) for x, z in ((a, DECK+.50), (a+.13, DECK+.50), (a+.35, DECK+1.25), (a+.24, DECK+1.27))] for a, y in ((3.12, .40), (3.12, 1.0))], CL, tint=(.30, .27, .24), k=2)
    for y in (-.95, -.60): s.box((2.55, y, DECK), (3.5, y+.06, DECK+.045), TR, RUST, solid=False, skip=(0,))
    s.spike((3.3, -.95, DECK+.02), (3.42, -.90, DECK+.02), (3.25, -.72, DECK+.30), .03, TR, RUST)
    bench(s, 7.4, 9.7, 2.0, 1); crate(s, 7.55, -1.75, DECK, 1.0, .8, .75, 0); crate(s, 7.45, -1.75, DECK+.75, .7, .5, .42, 0, (.40, .33, .26))
    for x0, x1 in ((7.0, 12.4),): [s.box((x0, y, DECK), (x1, y+.10, DECK+.03), TR, STEEL, solid=False, skip=(0,)) for y in (-1.1, 1.0)]
    s.indoor = False; plate(s, (9.75, -2.5), (12.2, -2.5), (0, -1), 1.9, (.1, -.25)); plate(s, (12.55, -1.95), (12.55, 2.0), (1, 0), 2.0, (.2, .05), RUST); h.rags(1, [6, 7, 8, 9, 10]); s.spike(h.N(5, 12, .06), h.N(4, 12, .06), h.N(5, 12, .06)+V((-.6, -.75, -.5)), .05)
    for y, L in ((-.6, .8), (.9, 1.25)): s.beam((12.9, y, 4.36), (13.2+L, y+.1, 4.30-L*.12), .10, .14)
    return s, (6.6, 0), dict(fire=(10.4, .9), stand=(9.2, .2), gaps=[(9.1, 14, -1)], h=h)
def mid():
    """open at the front, a big bite out of one side under the stump of the wing, a wall at the back: the deep end is the lee"""
    s = Shape(5); s.soot = [((8.9, 2.9, 3.6), 3.4, .95), ((.6, 0, 4.2), 2.6, .8), ((8.6, 5.8, 5.2), 2.6, .9), ((9.2, 1.6, .1), 2.0, .5)]
    h = Hull(s, [(0, W, H, 0), (20, W, H, 0)], [1.1, 3.4, 6.5, 9.1, 11.9, 15.4, 19.3], gone={(j, i) for j in (2, 3) for i in (2, 3, 4, 5)},
             move={(2, 2.35): (.12, 0), (2, 2.7): (.42, 0), (2, 3): (.85, 0), (3, 3): (0, .34), (4, 2.35): (-.12, 0), (4, 2.7): (-.5, 0), (4, 3): (-.75, 0)},
             f={2.35: .12, 2.7: .4, 3: 1.0, 3.5: .15, 4: .75, 4.5: -.9, 5: .45, 5.5: 1.0, 6: .30, 6.3: .22, 6.65: .08}, b={3: .12, 3.5: -.05, 4: .16, 4.5: 0, 5: .10, 5.5: .2, 6: 0, 2.7: .05, 6.3: .1}); h.build()
    for x in (3.4, 19.0): h.band(x, .20, 0, -.05, RING)
    for x in (6.35, 12.05): h.band(x, .20, 0, -.05, RING)
    h.band(15.4, .20, 0, -.05, RING); h.band(9.1, .20, 0, -.05, [4, 5, 6, 7, "E"])
    h.band(16.5, .75, 0, -.022, RING, PL, PALE)
    for x in (2.6, 4.9, 13.4, 16.9): h.band(x, .16, T, T+.05, RING, inside=True)
    h.band(7.8, .16, T, T+.05, [4, 5, 6, 7, "E"], inside=True); h.band(10.6, .16, T, T+.05, [4, 5, 6, 7, "E"], inside=True)
    for x in (4.2, 13.7, 17.5): window(h, x, 2.62, 2.79)
    for x in (1.9, 5.5, 8.2, 13.7, 17.5): window(h, x, 6.21, 6.38)
    patch(h, 8, 8, 1.6, 19, no=((6, 12.3), (15.9, 17.1), (4.1, 4.9), (13.6, 14.4), (17.4, 18.2), (15.2, 15.6))); h.pad(9.6, 11.3, 6.45, 6.75, 0, -.035, PL, RUST); h.pad(12.6, 14.6, 2.1, 2.5, 0, -.04, PL, RUST)
    h.wall(18.75, .12, (-.35, 1.37, 2.45))
    # the two pipes along the back, broken over the bite
    zt = BOT+H
    for y, r, a, b in ((.75, .26, 11.5, 19.2), (.30, .17, 11.5, 18.6)): s.beam((a, y, zt+r/2), (b, y, zt+r/2), r, up=(0, 0, 1))
    # the wing's middle, snapped on both sides, on its saddle. Its underside is a roof over the bite
    zw = zt+.62; blade(s, ((5.7, 0, zw), 5.6, 1.1), ((5.85, 5.3, zw+.10), 5.2, 1.0), (0, 0, 1), tips=(False, True), jag=[.1, .7, -.4, .5, .4, -.6, .45]); blade(s, ((5.7, 0, zw), 5.6, 1.1), ((6.0, -7.6, zw+.22), 4.8, .9), (0, 0, 1), tips=(False, True), jag=[-.2, .3, .1, .5, .5, -.3, .2])
    s.box((6.6, -1.6, zt-.02), (10.6, 1.6, zt+.30), TR, solid=True, k=1, skip=(0,))
    for y, L, x in ((5.45, 1.0, 7.0), (5.45, .7, 9.3), (-7.6, .9, 7.3), (-7.6, .6, 9.2)): d = 1 if y > 0 else -1; s.beam((x, y-d*.3, zw+.06), (x+.12, y+d*L, zw-.10*L), .30, .12, k=.6, tint=SOOT)
    s.beam((8.0, -2.80, .62), (7.8, -6.7, zw-.18), .36, .18); s.beam((9.7, -2.80, .62), (9.4, -6.7, zw-.10), .26, .14)
    s.loft([[V((x, y, z)) for y, z in ((-2.78, a), (-2.78, b), (-2.78-o*.55, b), (-2.78-o, b-.35), (-2.78-o, a))] for x, a, b, o in ((3.6, -.55, .15, .35), (4.3, -.675, .435, .8), (5.0, -.8, .72, 1.25), (12.2, -.8, .72, 1.25), (13.3, -.675, .41, .8), (14.4, -.55, .10, .35))], PL)
    s.indoor = True          # inside: floor rails, benches, crates lashed at the back
    for y in (-1.1, 1.0): s.box((1.6, y, DECK), (18.6, y+.10, DECK+.03), TR, STEEL, solid=False, skip=(0,))
    bench(s, 12.8, 15.1, -2.0, -1); bench(s, 3.7, 6.1, -2.0, -1); crate(s, 17.6, -1.65, DECK, 1.3, 1.0, .85); crate(s, 17.75, -1.7, DECK+.85, .8, .6, .45, 0, (.40, .33, .26)); crate(s, 16.2, -1.75, DECK, .8, .7, .55, 17); crate(s, 4.6, 1.85, DECK, 1.0, .7, .6, -12)
    s.indoor = False; plate(s, (1.15, -2.0), (1.15, 1.95), (-1, 0), 2.0, (0, .1)); plate(s, (7.0, 2.5), (11.0, 2.5), (0, 1), 2.0, (.25, 0), RUST); plate(s, (19.25, -1.0), (19.25, 1.95), (1, 0), 1.9, (.05, 0)); h.rags(-1, [6, 7, 8, 9, 10, 11]); s.spike(h.N(3, 6, .06), h.N(4, 6, .06), h.N(4, 6, .06)+V((-.5, .8, -.35)), .05)
    for y, L in ((-1.0, .9), (1.2, .5)): s.beam((1.0, y, 4.36), (.2-L, y+.1, 4.36-L*.2), .10, .14)
    return s, (10.0, 0), dict(fire=(15.6, .75), stand=(13.6, .3), gaps=[(6.4, 12, 1)], h=h)
def tail():
    """the roof is peeled off the front half and the two walls stand; behind it a short closed cave under the fin's stump"""
    s = Shape(9); s.soot = [((1.2, 0, 3.6), 3.2, .85), ((5.6, 0, 4.7), 2.6, .8), ((10., 0, 5.2), 2.4, .7)]
    h = Hull(s, [(0, W, H, 0), (6.5, W, 5.2, .13), (10.4, 4.42, 4.42, .585), (14.3, 2.86, 3.64, 1.17)], [.7, 1.85, 3.56, 5.3, 6.5, 10.4, 14.3], gone={(j, i) for j in (0, 1, 2) for i in (6, 7, 8, 9, 10, 11)}-{(2, 11), (2, 6)} | {(1, i) for i in (13, 14, 15)}, inner=(0, 5),
             move={(1, 3): (0, -.12), (1, 6): (0, .10), (3, 4): (-.65, 0), (3, 4.5): (.35, 0), (3, 5): (-.9, 0), (2, 5.5): (.7, .1), (2, 3.5): (.5, 0)},
             f={2.35: .10, 2.7: .3, 3: .2, 6: .55, 6.3: .35, 6.65: .12}); h.build()
    for x, cs in ((3.8, ["D", 2, 2.9]), (3.95, [6.1, 7, "E"]), (6.5, RING), (9.9, RING)): h.band(x, .20, 0, -.05, cs)
    for x, cs in ((2.6, ["D", 2, 2.8]), (4.5, RIGHT), (4.6, LEFT), (5.9, RING), (8.2, RING)): h.band(x, .16, T, T+.05, cs, inside=True)
    for a, b in ((1.67, 1.83), (3.58, 3.74)): h.pad(a, b, 6.30, 6.95, 0, -.05, TR, RUST)                 # the door's frame, in the hull's wall
    h.pad(1.67, 3.74, 6.23, 6.295, 0, -.05, TR, RUST)
    window(h, 4.75, 2.62, 2.79); window(h, 4.85, 6.21, 6.38); h.pad(1.5, 2.9, 2.12, 2.5, 0, -.035, PL, RUST); h.pad(7.2, 8.8, 2.25, 2.6, 0, -.035, PL, RUST); h.pad(7.0, 8.0, 6.5, 6.8, 0, -.035, PL, STEEL)
    h.wall(10.0, .12)
    # the fin, snapped at a third of its height, with its long root; one small wing whole, one snapped and hanging
    zt = lambda x: h.P(x, 4.5).z; A, B = blade(s, ((7.9, 0, zt(9.5)-.40), 6.3, .55), ((9.25, 0, zt(9.5)+1.75), 5.0, .46), (0, 1, 0), tips=(False, True), jag=[.9, .1, .7, -.35], root=lambda x: zt(x)-.08)
    blade(s, ((3.95+1.5, 0, zt(6)-.12), 3.6, .13), ((8.6, 0, zt(9.5)+.75), .8, .13), (0, 1, 0), TR, tips=(False, True), root=lambda x: zt(x)-.05)
    for x, L in ((10.3, .75), (12.1, 1.05), (13.1, .5)): s.beam((x, .02, zt(9.5)+1.3), (x+.35, .06*L, zt(9.5)+1.75+L), .20, .10, k=.7, tint=SOOT)
    zs = 2.75; blade(s, ((10.35, 1.35, zs), 3.75, .40), ((11.8, 8.2, zs+.35), 2.2, .22), (0, 0, 1), tips=(False, True)); s.beam((11.75, 8.24, zs+.36), (14.05, 8.24, zs+.36), .14, .24)
    blade(s, ((10.35, -1.35, zs), 3.75, .40), ((10.7, -3.0, zs-.05), 3.3, .36), (0, 0, 1), tips=(False, True), jag=[.2, .5, -.2, .3, .3, -.3, .5]); blade(s, ((10.8, -3.15, zs-.30), 3.1, .33), ((11.7, -5.0, .45), 2.6, .26), (0, .75, .6), tips=(True, True), jag=[.1, .3, 0, .4, .4, -.1, .3])
    s.indoor = True          # inside
    for y in (-1.1, 1.0): s.box((1.2, y, DECK), (8.6, y+.10, DECK+.03), TR, STEEL, solid=False, skip=(0,))
    crate(s, 9.15, .55, DECK, .9, .8, .7); crate(s, 9.25, -.55, DECK, .8, .9, .5, 0, (.40, .33, .26)); bench(s, 6.6, 8.0, 1.75, 1)
    s.indoor = False; plate(s, (.75, -2.1), (.75, 2.05), (-1, 0), 2.0, (.1, .1), RUST); plate(s, (1.74, -2.5), (3.67, -2.5), (0, -1), 1.9, (-.1, .1)); a, b = h.N(3, 8, .05), h.N(3, 9, .05); s.spike(a, b, (a+b)/2+V((-1.9, .35, 1.0)), .05); a, b = h.N(3, 9, .05), h.N(3, 10, .05); s.spike(a, b, (a+b)/2+V((-1.0, -.3, -.55)), .05)
    a, b = h.N(1, 6, .06), h.N(2, 6, .06); s.spike(a, b, (a+b)/2+V((-.2, .9, .55)), .05); a, b = h.N(1, 12, .06), h.N(0, 12, .06); s.spike(a, b, (a+b)/2+V((-.3, -.5, .6)), .05)
    return s, (6.4, 0), dict(fire=(7.3, -.35), stand=(5.4, .4), gaps=[(1.7, 3.7, -1)], h=h)
def prop(s, c, r, bent=(), w=.44):
    """four broad blades on a hub, along -x; bent = {blade: how far its end is folded back}"""
    c = V(c); s.loft([octa(c.x-.98, .30, .30, c.z-.15, y=c.y), octa(c.x-.58, .78, .78, c.z-.39, y=c.y), octa(c.x+.33, .94, .94, c.z-.47, y=c.y)], TR, k=2)
    for i in range(4):
        a = math.pi/2*i+.35; d = V((0, math.cos(a), math.sin(a))); tw = .5; e = V((math.sin(tw), -math.sin(a)*math.cos(tw), math.cos(a)*math.cos(tw))); q = bent.get(i, 0) if bent else 0
        P = [[c+d*u*r+V((b*q, 0, 0))+(e*v*w*1.25+d.cross(e)*t*g) for v, t in ((-.5, 1), (.5, 1), (.5, -1), (-.5, -1))] for u, w, b, g in ((.12, .36, 0, .10), (.48, .62, .10, .06), (.80, .56, .5, .045), (1.-.10*bool(q), .44, 1., .03))]; s.loft(P, TR, caps=(False, True), k=1)
def engine():
    s = Shape(12); s.soot = [((1.2, 0, .6), 2.6, .95), ((4.6, 0, 0), 2., .8)]; prop(s, (-.25, 0, 0), 3.35, {0: 1.3, 3: .7}); f = [(0, 1.43, 1.43, -.715), (.78, 2.28, 2.34, -1.19), (4.94, 2.28, 2.34, -1.19), (6.76, 1.56, 1.56, -.78)]; s.loft([octa(*q) for q in f], PL)
    for x in (1.2, 4.3): s.loft([octa(x, 2.38, 2.44, -1.24), octa(x+.2, 2.38, 2.44, -1.24)], TR, solid=False)
    for i in range(3): s.beam((1.9+i*.8, 1.05, 0), (2.4+i*.8, 1.55, -.14), .24, tint=SOOT)
    s.beam((1.9, 0, 1.0), (1.5, .15, 2.25), .65, .20, k=.8); s.beam((3.8, 0, 1.0), (3.95, -.1, 2.0), .52, .2, k=.8, tint=SOOT); s.beam((2.4, -.5, 1.0), (2.9, -.9, 1.9), .12, tint=SOOT)
    for i, L, o in ((0, .9, .35), (1, .5, .1), (3, 1.1, .5), (4, .6, -.15), (6, .8, .2)): A, B = [octa(6.76, 1.56, 1.56, -.78)[(i+q) % 8] for q in (0, 1)]; m = (A+B)/2; s.spike(A.lerp(B, .06), A.lerp(B, .9), m+V((L, m.y*o, m.z*o)), .05)
    return s, MV(0, 0, .95) @ RX(8) @ RY(-10) @ MV(-3.0, 0, 0)
def slice_():
    s = Shape(14); s.soot = [((3.4, 1.5, 4.0), 2.4, .85), ((.4, -2.6, 1.), 1.6, .7)]
    h = Hull(s, [(0, W, H, 0), (5, W, H, 0)], [.3, 2.1, 3.9], gone={(0, 2), (1, 2), (0, 3), (1, 3), (1, 4), (1, 5), (1, 6), (1, 7), (1, 8)}, move={(1, 5): (.55, 0), (1, 4.5): (.35, 0), (1, 4): (-.1, 0), (1, 3.5): (.25, 0)}, f={3: .3, 3.5: -.1, 4: .35, 6: .3, 6.3: -.1, 5.5: .25, 6.65: .2}, b={3: .3, 3.5: .55, 4: .1, 4.5: .5, 5.5: .5, 6: .1, 6.3: .45, 6.65: .15}); h.build()
    for x in (.75, 3.4): h.band(x, .20, 0, -.05, [6, 7, "E"]); h.band(x, .16, T, T+.05, [6, 7, "E"], inside=True)
    h.band(.75, .2, 0, -.05, [3, 4]); [window(h, x, 6.21, 6.38) for x in (1.2, 2.5)]; h.pad(1.1, 2.7, 6.5, 6.85, 0, -.035, PL, RUST)
    s.beam((.55, .6, 4.55), (.62, -1.75, 4.55), .20, .16, tint=SOOT); h.rags(1, [9, 11, 12], (.3, .7)); h.rags(-1, [7, 11], (.3, .6))
    return s, MV(0, 0, -.06) @ RX(3) @ RY(2) @ MV(-2.1, 0, 0)
def propeller():
    s = Shape(16); s.soot = [((0, 0, 0), 1.0, .6)]; prop(s, (0, 0, 0), 3.35, {1: .9}); s.beam((.33, 0, 0), (1.1, .1, -.1), .36, k=.7, tint=SOOT); return s, MV(0, 0, 1.75) @ RY(-14) @ RX(27)
def fin():
    s = Shape(18); s.soot = [((2.5, 0, 0), 2.6, .8)]; blade(s, ((0, 0, 0), 6.5, .55), ((4.03, 0, 7.15), 3.1, .30), (0, 1, 0), tips=(True, True)); s.box((4.1, -.2, 7.12), (7.35, .2, 7.42), TR, k=1); s.box((6.5, -.17, 7.42), (6.95, .17, 7.85), TR, GLASS, skip=(0,))
    for x in (6.42, 6.98): s.box((x-.03, -.2, 7.42), (x+.03, .2, 7.95), TR, STEEL, skip=(0,))
    for y, q in ((-.11, -.076), (.15, .10)): s.beam((4.85, y, .3), (6.15, q, 6.85), .10, .05, tint=SOOT, solid=False)
    for x, L in ((1.4, .5), (3.0, .9), (4.4, .6), (5.6, .8)): s.beam((x, 0, .1), (x+.1, .12*L, -L), .26, .12, k=.6, tint=SOOT)
    return s, MV(0, 0, -.35) @ RX(11) @ RY(-13) @ MV(-3.4, 0, 0)
def wing():
    """the end of a wing, propped on its own broken spars: its underside shows. It must lie near another piece"""
    s = Shape(20); s.soot = [((2.0, 0, 0), 2.8, .9)]; blade(s, ((0, 0, 0), 4.9, .90), ((.55, 7.4, .12), 3.5, .60), (0, 0, 1), tips=(True, True)); s.box((.6, 7.35, -.12), (4.0, 7.62, .42), TR, k=1)
    s.box((4.0, 1.6, -.06), (5.4, 5.6, .06), PL, RUST, k=1); r = random.Random(3)
    for x, L in ((.8, 1.5), (1.9, 2.1), (3.1, 1.2)): s.beam((x, .15, 0), (x+.15, -L, -.12*L), .34, .16, k=.6, tint=SOOT)
    s.beam((1.3, 1.9, -.28), (1.0, .7, -1.9), .30, .16, tint=SOOT); s.beam((2.6, 1.9, -.28), (2.9, .9, -1.6), .24, .14, tint=SOOT)
    return s, MV(0, 0, 1.55) @ RX(-15) @ RY(7) @ MV(-2.6, -2.6, 0)
HULLS = {"Hauler_Nose": nose, "Hauler_Mid": mid, "Hauler_Tail": tail}; SMALL = {"Hauler_Engine": engine, "Hauler_HullSlice": slice_, "Hauler_Propeller": propeller, "Hauler_Fin": fin, "Hauler_WingEnd": wing}
LIFT = .36                                                 # the FBX of a walk-in piece is raised by this: sunk 10 to 40 cm its floor lies 38 to 8 cm over the ground
SLIDE = {"Hauler_Nose": (-1, 0), "Hauler_Mid": (0, -1), "Hauler_Tail": (1, 0), "Hauler_Engine": (-1, 0), "Hauler_HullSlice": (0, -1), "Hauler_Propeller": (-1, 0), "Hauler_Fin": (-1, 0), "Hauler_WingEnd": (0, 1)}
def lift(name): return LIFT if name in HULLS or name == "Hauler_HullSlice" else 0.
def slide(name):
    """-> a point 5 m ahead along its slide, and the two ends of the edge that is dug in, in the FBX's own frame"""
    s, info = make(name); d = V((*SLIDE[name], 0)); z = V((0, 0, lift(name))); h = info.get("h"); X = lambda x, y, k: V((x-info["cx"], y, k))+z
    if name == "Hauler_Nose": E = [X(3.38, y, h.P(3.38, 0).z) for y in (-1.3, 1.3)]           # the chin
    elif name == "Hauler_Mid": E = [X(x, -2.86, BOT) for x in (1.1, 19.3)]                      # the closed side, under the float
    elif name == "Hauler_Tail": E = [X(10.4, y, h.P(10.4, 0).z) for y in (-1.2, 1.2)]         # where the belly turns up
    elif name == "Hauler_Fin": L = [p for p in s.v if p.z < .2]; E = [f(L, key=lambda p: p.x) for f in (min, max)]          # it stands in the line of its own root
    else:
        e = V((-d.y, d.x, 0)); L = [p for p in s.v if p.z < (-.4 if name == "Hauler_HullSlice" else .35)]; m = max(p.dot(d) for p in L); L = [p for p in L if p.dot(d) > m-.7]; a, b = min(L, key=lambda p: p.dot(e)), max(L, key=lambda p: p.dot(e)); E = [a+z, b+z]
    return {"SlideTo": d*5, "DugA": E[0], "DugB": E[1]}
_C = {}
def make(name):
    """-> Shape in its own frame: the pivot on the snow in the middle of the piece, and the places (fire, a man)"""
    if name in _C: return _C[name]
    if name in HULLS: s, (cx, cy), info = HULLS[name](); M = MV(-cx, -cy, 0); info = dict(info, cx=cx)
    else: s, M = SMALL[name](); info = {}
    s.v = [M @ V(p) for p in s.v]; s.col = [[M @ p for p in c] for c in s.col]
    if name not in HULLS: c = [sum(f(p[i] for p in s.v) for f in (min, max))/2 for i in (0, 1)]; q = V((*c, 0)); s.v = [p-q for p in s.v]; s.col = [[p-q for p in k] for k in s.col]
    _C[name] = s, info; return s, info
def drawn(name, mats, link):
    import bpy; s, _ = make(name); used = sorted(set(s.mi)); me = bpy.data.meshes.new(name); me.from_pydata([tuple(p) for p in s.v], [], s.F); [me.materials.append(mats[m]) for m in used]; me.polygons.foreach_set("material_index", [used.index(m) for m in s.mi])
    for n in ("tile", "macro"): u = me.uv_layers.new(name=n); u.data.foreach_set("uv", [c for f in s.uv for p in f for c in p] if n == "tile" else [q for f in s.F for i in f for q in ((s.v[i].x+s.v[i].y*.7+3.3)/7.3, s.v[i].z/7.3)])
    c = me.color_attributes.new(name="Dirt", type="BYTE_COLOR", domain="CORNER"); c.data.foreach_set("color", [q for f in s.c for p in f for q in (*p, 1.)]); o = bpy.data.objects.new(name, me); link(o); return o
def solid(name, link):
    """every convex part as its own closed shell in one mesh"""
    import bpy, bmesh; s, _ = make(name); out = bmesh.new(); parts = []
    for c in s.col:
        b = bmesh.new(); [b.verts.new(p) for p in c]; bmesh.ops.remove_doubles(b, verts=b.verts, dist=.002); r = bmesh.ops.convex_hull(b, input=b.verts); bmesh.ops.delete(b, geom=list({g for g in r["geom_interior"]+r["geom_unused"] if isinstance(g, bmesh.types.BMVert)}), context="VERTS"); bmesh.ops.dissolve_limit(b, angle_limit=math.radians(1.5), verts=b.verts, edges=b.edges); bmesh.ops.recalc_face_normals(b, faces=b.faces); bmesh.ops.triangulate(b, faces=b.faces); me = bpy.data.meshes.new("t"); b.to_mesh(me); parts.append(([v.co.copy() for v in me.vertices], [tuple(p.vertices) for p in me.polygons])); out.from_mesh(me); bpy.data.meshes.remove(me); b.free()
    me = bpy.data.meshes.new("COL_"+name); out.to_mesh(me); out.free(); o = bpy.data.objects.new("COL_"+name, me); link(o); return o, parts
tris = lambda me: sum(len(p.vertices)-2 for p in me.polygons)
if __name__ == "__main__":
    import bpy; O = sys.argv[sys.argv.index("--")+1]; os.makedirs(O, exist_ok=True); bpy.ops.wm.read_factory_settings(use_empty=True); L = bpy.context.scene.collection.objects.link; mats = [bpy.data.materials.new(n) for n in ("Hull_Plate", "Hull_Trim", "Hull_Inside", "Hull_TrimInside", "Hull_Cloth")]
    for n in {**HULLS, **SMALL}:
        [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; o = drawn(n, mats, L); c, parts = solid(n, L); _, info = make(n); E = [o, c]
        for k in ("fire", "stand"):
            if k in info: e = bpy.data.objects.new("PLACE_"+k.capitalize(), None); e.empty_display_size = .3; e.location = (info[k][0]-info["cx"], info[k][1], DECK+LIFT); L(e); E.append(e)
        for q in (o, c): q.data.transform(MV(0, 0, lift(n))); q.data.update()
        for k, p in slide(n).items(): e = bpy.data.objects.new("PLACE_"+k, None); e.empty_display_size = .3; e.location = p; L(e); E.append(e); print("SLIDE", n, k, [round(q, 2) for q in p])
        bpy.ops.object.select_all(action="DESELECT"); [q.select_set(True) for q in E]
        print("PIECE", n, "drawn tris", tris(o.data), "solid tris", tris(c.data), "convex parts", len(parts), "size", [round(q, 1) for q in o.dimensions], "z", round(min(v.co.z for v in o.data.vertices), 2), round(max(v.co.z for v in o.data.vertices), 2), "materials", len(o.data.materials))
        bpy.ops.export_scene.fbx(filepath=f"{O}/{n}.fbx", use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False, colors_type="LINEAR")
