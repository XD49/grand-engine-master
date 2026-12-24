# ART-PLANE-1, the trail: six pieces that tear off aircraft A, blocked out. {key: (name, Shape, matrix into the snow, height over the snow)}
import math, random; from plane import *; from plane import strip_
RX = lambda a: Matrix.Rotation(math.radians(a), 4, "X"); RY = lambda a: Matrix.Rotation(math.radians(a), 4, "Y"); RZ = lambda a: Matrix.Rotation(math.radians(a), 4, "Z"); T_ = lambda *p: Matrix.Translation(p)
def jag(s, C, n, r, L=.7, m=TR):
    """torn metal: thin bent strips sticking out round C along +x"""
    for i in range(n): a = r.uniform(0, 6.28); q = V(C)+V((0, math.cos(a)*.75, math.sin(a)*.75)); s.beam(q, q+V((r.uniform(.3, L), r.uniform(-.25, .25), r.uniform(-.25, .25))), .22, .04, m, .4)
def prop_():
    s = Shape(); s.loft([octa(12.4, 1.1, 1.1, -.55), octa(13.0, 1.75, 1.8, -.92), octa(14.3, 1.75, 1.8, -.92)]); prop(s, (12.2, 0, 0), 2.6, 4); strip_(s, 13.6, 0, 1.75, 1.8, -.92); jag(s, (14.2, 0, 0), 9, random.Random(2)); return s, T_(0, 0, 1.15) @ RZ(62) @ RY(20) @ T_(-12.8, 0, 0)
def stab_():
    s = Shape(); blade(s, ((33.6, 1.2, 0), 2.8, .3), ((34.7, 6.6, 0), 1.7, .16), (0, 0, 1)); s.beam((35.9, 1.6, .06), (36.2, 6.2, .06), .10); return s, T_(0, 0, -1.6) @ RZ(20) @ RY(14) @ RX(84) @ T_(-34.9, 0, 0)
def side_():
    s = Shape(); X = [(0, -.4), (1.6, -.4), (3.2, -.4), (4.9, -.4), (4.95, 1.2), (4.7, 1.5), (4.8, 2.6), (3.3, 2.75), (3.15, 3.6), (.5, 3.65), (.05, 3.3), (.1, 1.4)]; n0 = 0; f = [V((x, 0, z)) for x, z in X]; b = [p+V((0, .12, 0)) for p in f]; s.flat(f, PL); s.flat(b[::-1], DK)
    for i in range(12): j = (i+1) % 12; s.flat([f[i], b[i], b[j], f[j]], TR)
    for i in range(3): x = .75+i*1.35; s.box((x, -.05, 1.75), (x+.5, .02, 2.25), DK); [s.beam((a, -.05, c), (e, -.05, g), .09) for a, c, e, g in ((x, 1.75, x, 2.25), (x+.5, 1.75, x+.5, 2.25), (x-.05, 1.75, x+.55, 1.75), (x-.05, 2.25, x+.55, 2.25))]
    s.box((3.75, -.03, .15), (4.3, .01, 2.6), WH); [s.box((x, -.06, .25), (x+.12, .2, h), TR) for x, h in ((.45, 4.1), (1.8, 3.9), (3.0, 4.2), (4.5, 3.3))]; return s, T_(0, 0, -.55) @ RZ(-14) @ RX(-16) @ RY(9) @ T_(-2.4, 0, 0)
def ski_():
    s = Shape(); ski(s, 0, 0, 1.75, 0, 4.4, .9); s.beam((-.4, 0, 1.75), (1.3, 0, 1.8), .35); [wheel(s, .15, d, .77, .64) for d in (-.62, .62)]; return s, T_(0, 0, .75) @ RZ(55) @ RY(118) @ T_(.3, 0, -.6)
def ribs_():
    s = Shape(); W, H = 4.4, 4.2; r = random.Random(4); C = [octa(x, W, H, 0) for x in (0, 1.45, 2.9)]
    for k, R in enumerate(C):
        for i in range(8):
            if (k, i) not in ((0, 4), (0, 3), (2, 5)): s.beam(R[i], R[(i+1) % 8], .24, .12)
    for i in range(8):
        for k in (0, 1):
            if (k, i) not in ((0, 4), (1, 6)): s.beam(C[k][i], C[k+1][i].lerp(C[k][i], .0 if r.random() > .3 else .35), .10)
    for k, i in ((1, 1), (0, 2), (1, 2), (1, 7)): s.flat([C[k][i], C[k+1][i], C[k+1][(i+1) % 8], C[k][(i+1) % 8]], PL); s.flat([C[k][i], C[k][(i+1) % 8], C[k+1][(i+1) % 8], C[k+1][i]], DK)
    return s, T_(0, 0, -.75) @ RZ(62) @ RY(-9) @ RX(12) @ T_(-1.4, 0, 0)
def wing_():
    s = Shape(); blade(s, ((15.6, 15., 0), 2.95, .5), ((16.0, 22, 0), 2.0, .32), (0, 0, 1)); s.box((16.0, 21.9, -.15), (18.0, 22.1, .2)); s.beam((16.6, 15.3, .28), (17.1, 21.4, .2), .08); return s, T_(0, 0, -2.2) @ RZ(8) @ RY(-12) @ RX(80) @ T_(-17, -14.4, 0)
ALL6 = {"prop": ("Engine front with its propeller", prop_), "stab": ("Half of the tailplane", stab_), "side": ("Hull wall with three windows", side_), "ribs": ("Bare ribs of the hull", ribs_), "ski": ("Landing ski with its wheels", ski_), "wing": ("End of a wing", wing_)}
