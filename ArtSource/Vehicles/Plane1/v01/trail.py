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
# ---- the second set: ten pieces that the Level Designer can scatter, to be read from 40 to 80 m
def blades_():
    """the propeller alone, off its shaft, standing in the snow on two blades"""
    s = Shape(); prop(s, (0, 0, 0), 2.6, 4, w=.42); return s, T_(0, 0, 1.35) @ RZ(80) @ RY(-16) @ RX(28)
def engine_():
    """the whole engine, 6.4 m, nose down and its tail in the air"""
    s = Shape(); s.loft([octa(12.4, 1.1, 1.1, -.55), octa(13.0, 1.75, 1.8, -.92), octa(16.2, 1.75, 1.8, -.92), octa(17.6, 1.2, 1.2, -.6)]); prop(s, (12.2, 0, 0), 2.6, 4)
    for x in (13.6, 15.9): strip_(s, x, 0, 1.75, 1.8, -.92)
    for i in range(3): s.beam((14.0+i*.6, .8, 0), (14.4+i*.6, 1.2, -.12), .18, m=DK)
    s.beam((14.4, 0, .85), (14.1, 0, 1.75), .5, .16); s.beam((15.8, 0, .85), (15.9, 0, 1.6), .4, .16); jag(s, (17.4, 0, 0), 7, random.Random(5)); return s, T_(0, 0, 1.25) @ RZ(35) @ RY(-9) @ T_(-14.2, 0, 0)
def fin_():
    s = Shape(); blade(s, ((31.6, 0, 3.7), 5.0, .42), ((34.7, 0, 9.2), 2.4, .22), (0, 1, 0)); s.box((34.8, -.16, 9.2), (37.2, .16, 9.42)); s.box((36.6, -.13, 9.4), (36.95, .13, 9.75), DK); s.beam((35.35, .19, 4.2), (36.35, .13, 9.1), .09, .05, DK); s.beam((35.35, -.19, 4.2), (36.35, -.13, 9.1), .09, .05, DK); s.box((33.7, -.27, 6.0), (36.2, .27, 6.5), WH); return s, T_(0, 0, -.6) @ RZ(12) @ RX(9) @ RY(-10) @ T_(-34.4, 0, -4.0)
def nose_():
    s = Shape(); s.loft([octa(0, 1.4, 1.6, 1.0), octa(1.0, 3.0, 2.9, .55), octa(2.6, 3.8, 3.6, .25), octa(4.0, 4.15, 3.95, .1)], glass={(1, 3), (1, 5), (1, 4), (0, 0)}); strip(s, 3.85, 4.0, 4.15, 3.95, .1); s.beam((.1, 0, 1.9), (-1.6, 0, 1.95), .10, k=.5); jag(s, (3.9, 0, 2), 12, random.Random(7), 1.0); return s, T_(0, 0, -.35) @ RZ(38) @ RX(17) @ RY(-7) @ T_(-2.2, 0, 0)
def tail_():
    """the end of the tail with both its small wings, standing on its nose end"""
    s = Shape(); s.loft([octa(32.2, 3.7, 3.6, .3), octa(33.6, 3.4, 3.4, .45), octa(36.6, 2.2, 2.8, .9)]); strip(s, 33.5, 33.64, 3.4, 3.4, .45)
    for y in (1, -1): blade(s, ((33.6, y*.9, 2.9), 2.9, .3), ((34.7, y*6.4, 3.2), 1.7, .16), (0, 0, 1))
    blade(s, ((33.4, 0, 3.7), 3.3, .4), ((34.6, 0, 6.2), 2.6, .3), (0, 1, 0)); return s, T_(0, 0, .15) @ RZ(68) @ RX(-13) @ RY(-14) @ T_(-34.4, 0, -.4)
def hull_():
    """a slice of the hull, 3 m long, on its side: he sees through it"""
    s = Shape(); W_, H_ = 4.4, 4.2; A, B = octa(0, W_, H_, 0), octa(3.0, W_, H_, 0); a, b = octa(0, W_-.3, H_-.3, .15), octa(3.0, W_-.3, H_-.3, .15)
    for i in range(8):
        j = (i+1) % 8
        if i in (5,): continue
        e = B if i != 4 else [p.lerp(q, .45) for p, q in zip(A, B)]; g = b if i != 4 else [p.lerp(q, .45) for p, q in zip(a, b)]; n0 = len(s.F); s.flat([A[i], e[i], e[j], A[j]], PL); s.out(n0, V((1.5, 0, 2.1))); s.flat([a[i], g[i], g[j], a[j]], DK); s.flat([a[i], g[i], g[j], a[j]], DK, True)
    for R in (A, B, [p.lerp(q, .5) for p, q in zip(A, B)]):
        for i in range(8): s.beam(R[i], R[(i+1) % 8], .22, .16)
    for x in (.45, 1.9): [s.box((x, y*(W_/2-.02), 2.3), (x+.6, y*(W_/2+.05), 2.8), DK) for y in (-1, 1)]
    return s, T_(0, 0, -.5) @ RZ(58) @ RX(12) @ T_(-1.5, 0, 0)
def wing2_():
    """a wing with its engine hole: flat in the snow, its broken end up on its strut"""
    s = Shape(); blade(s, ((15.2, 8.2, 0), 3.8, .70), ((16.0, 17, 0), 2.6, .42), (0, 0, 1)); s.beam((16.6, 8.4, 0), (16.6, 7.3, -.15), .5, .14, k=.5); s.beam((17.8, 8.4, 0), (17.9, 7.6, .2), .35, .12, k=.5); s.box((17.5, 9.0, -.03), (18.6, 13.5, .13), TR); return s, T_(0, 0, 2.35) @ RZ(-84) @ RX(-21) @ RY(17) @ T_(-17, -8.2, 0)
def leg_():
    """one landing leg upside down, its ski and two wheels in the air"""
    s = Shape(); ski(s, 0, 0, 2.6, 0, 4.4, .9); s.beam((0, 0, .5), (.2, 0, 3.0), .32); [wheel(s, .15, d, .77, .8) for d in (-.66, .66)]; return s, T_(0, 0, 3.0) @ RZ(-12) @ RY(166) @ RX(6)
SCATTER = {"blades": ("Propeller alone", blades_), "engine": ("Whole engine", engine_), "fin": ("Tail fin", fin_), "tail": ("Tail end with both small wings", tail_), "nose": ("Nose with its windows", nose_), "wing": ("End of a wing, on end", wing_), "wing2": ("Broken wing, lying", wing2_), "hull": ("Slice of the hull", hull_), "ribs": ("Bare ribs", ribs_), "leg": ("Landing leg, upside down", leg_)}
