# ART-WRECK-FOOT-1: the wreck T of ../v04 on uneven ground. The hull and everything in it stay; what changes:
# 1. the snow round it goes on DOWN under its old edge (a skirt), and so do the ramp and the ramp's sides. On flat ground all of that is buried
# 2. the torn-off door leaf is a part of its own (it lay fixed to the hull and would hang in the air over a hollow)
# 3. a rule for the height: seat(). The floor goes just over the highest ground under it, never lower
import sys, os, math; H10 = os.path.dirname(os.path.abspath(__file__)); H3_ = H10+"/../v03"; sys.path[:0] = [H10+"/../v04", H3_, H3_+"/../v02", H3_+"/../v01"]; import tail4, tail3
from tail3 import V, Shape, SN, MID, DOOR_W, rise; import random
SKIRT = ((.75, .50), (1.75, 1.20), (3.10, 2.30)); OLD3, OLDB = tail3.tail3, tail3.bank2; RING = []; N = 56; LEAF_AT = V((-3.86, -.40, 0))
def bank5(w, *a):
    n0 = len(w.F); OLDB(w, *a); RING[:] = [w.F[n0+2*N+i][1] for i in range(N)]
def tail5(slope=0., door=DOOR_W, far=False):
    tail3.bank2 = bank5
    try: s, w, pl, li, f = OLD3(slope, door, far)
    finally: tail3.bank2 = OLDB
    C_ = {}; key = lambda i: tuple(round(q, 3) for q in w.v[i])
    for F in w.F:
        for i, j in zip(F, F[1:]+F[:1]): C_.setdefault(tuple(sorted((key(i), key(j)))), []).append((V(w.v[i]), V(w.v[j])))
    EDGE = [e[0][::-1] for e in C_.values() if len(e) == 1 and max(q.x for q in e[0]) < -1.9 and abs(e[0][0].y-MID) >= door/2+.2 and abs(e[0][1].y-MID) >= door/2+.2 and max(abs(q.y-MID) for q in e[0]) < 3 and min((q-V(w.v[i])).length for q in e[0] for i in RING) > .01]          # the open edges of the ramp's sides
    r = random.Random(12); P = [V(w.v[i]) for i in RING]; n = len(P); rows = [P]
    for d, z in SKIRT:                                                # each point goes straight out from the edge, by the edge's own run round about it
        Q = []
        for i, p in enumerate(P): t = P[(i+3) % n]-P[(i-3) % n]; o = V((t.y, -t.x, 0)).normalized(); o = o if o.dot(p-V((0, 3.7, 0))) > 0 else -o; k = 1+r.uniform(-.12, .12); Q.append(p+o*d*k-V((0, 0, z*(1+r.uniform(-.08, .08))*(1+.5*max(0, o.y))+d*k*max(0, o.y)*math.tan(math.radians(slope)))))          # down the hill it follows the hill as well
        rows.append(Q)
    for A, B in zip(rows, rows[1:]):
        for i in range(n): j = (i+1) % n; w.face([A[i], B[i], B[j], A[j]], [(0, 0)]*4, SN)
    gz = rise(slope); g0 = gz(MID); run = f["ramp"][0]; hw = door/2+.25; X = [(-1.95, .02), (-1.95-run*.5, g0*.5+.03), (-1.95-run, g0-.02), (-2.6-run, g0-.25), (-2.6-run-4.0, g0-.25-1.85)]; c = [[V((x, MID+e*hw, z)) for e in (-1, 1)] for x, z in X]      # the ramp goes on at 25 degrees
    m_ = [(p[0]+p[1])/2 for p in c]; w.face([c[3][0], c[4][0], m_[4], m_[3]], [(0, 0)]*4, SN); w.face([m_[3], m_[4], c[4][1], c[3][1]], [(0, 0)]*4, SN)
    for e, k in ((-1, 0), (1, 1)):                                    # the ramp's sides fall off at 40 degrees
        lo = [p[k]+V((0, e*3.5, -2.95)) for p in c]
        for i in range(3): q = [c[i][k], lo[i], lo[i+1], c[i+1][k]]; w.face(q if e < 0 else q[::-1], [(0, 0)]*4, SN)
        u = V((c[4][k].x+.6, lo[3].y, c[4][k].z-1.7)); q = [c[3][k], lo[3], u, c[4][k]]; w.face(q if e < 0 else q[::-1], [(0, 0)]*4, SN)          # the corner between the side and the front
    xm = -1.95-run; D_ = lambda p: V((-.25, .05*math.copysign(1, p.y-MID), -1.2)) if p.x < xm-.6 and abs(p.y-MID) < hw+.02 else V((-.45, .75*math.copysign(1, p.y-MID), -.85)) if p.x < xm-.6 else V((-.1, 1.6*math.copysign(1, p.y-MID), -1.5))
    for F in EDGE: a, b = F; w.face([a, a+D_(a), b+D_(b), b], [(0, 0)]*4, SN)          # the old ramp's sides ended in the open, up to .21 m over the ground (the Checker's find)
    for k in (0, 1): q = [c[3][k], c[3][k]+D_(c[3][k]), c[4][k]]; w.face(q if k else q[::-1], [(0, 0)]*3, SN)          # that strip's free end is joined to the ramp's front
    if not far:                                                       # 4. a drift under the tip of the low fin: it hung .59 m over the snow
        t = min((V(p) for p in s.v if p[1] > 6 and abs(p[0]) > 1.5), key=lambda p: p.z); tn = math.tan(math.radians(slope)); q = [[t+V((d*k*math.cos(a), d*k*math.sin(a)*1.15, h-max(0, d*k*math.sin(a)*1.15)*tn*1.25)) for i in range(10) for a, k in [(i*math.pi/5, 1+r.uniform(-.14, .14))]] for d, h in ((.45, .10), (1.3, -.42), (2.5, -1.35), (3.9, -3.2))]; c0 = t+V((0, 0, .22))
        for i in range(10): j = (i+1) % 10; w.face([c0, q[0][i], q[0][j]], [(0, 0)]*3, SN); [w.face([A[i], B[i], B[j], A[j]], [(0, 0)]*4, SN) for A, B in zip(q, q[1:])]
    leaf = Shape(); m = len(s.F)-6; cut = [([V(s.v[i])-LEAF_AT-V((0, 0, gz(-.4)-.03)) for i in F], u, q) for F, u, q in zip(s.F[m:], s.uv[m:], s.mi[m:])]; assert all(min(p.x for p in V_)+LEAF_AT.x > -5 and max(p.x for p in V_)+LEAF_AT.x < -2.9 for V_, *_ in cut)
    [leaf.face(p, u, q) for p, u, q in cut]; del s.F[m:], s.uv[m:], s.mi[m:]; used = sorted({i for F in s.F for i in F}); at = {o: k for k, o in enumerate(used)}; s.v = [s.v[i] for i in used]; s.F = [type(F)(at[i] for i in F) for F in s.F]
    f["leaf"] = leaf; return s, w, pl, li, f
def seat(ground, slope):
    """how far the whole wreck goes up (or down) from the plane it was made for. ground(x, y) = the height over that plane's 0, the plane being rise(slope)
    the floor (.05) stays 5 cm over the highest ground under it; the sill and the ramp stay free; it never goes down more than .15"""
    U = [ground(x*.4, y*.4) for x in range(-4, 5) for y in range(0, 14)]; g0 = rise(slope)(MID); run = max(1.2, -g0/math.tan(math.radians(24)))
    R = [ground(-1.95-run*t, MID+e*.65)-(0+(g0)*t) for t in (0, .25, .5, .75) for e in (-1, 0, 1)]
    return max(max(U), max(R)+.02, -.15)
FILE = lambda sl: min(tail3.SLOPES, key=lambda q: abs(q-sl))
def skyward(o):
    """all snow faces look up: the game draws and stands on one side only"""
    import bmesh; o = tail3.smooth(o); b = bmesh.new(); b.from_mesh(o.data); bmesh.ops.triangulate(b, faces=b.faces); b.normal_update(); bmesh.ops.reverse_faces(b, faces=[f for f in b.faces if f.normal.z < 0]); b.to_mesh(o.data); b.free(); return o
def make5(mats, link, slope=0., door=DOOR_W, far=False, name="Small_Wreck_T5"):
    s, w, pl, li, f = tail5(slope, door, far); o, m = tail3.obj, tail3.smooth
    return [o(s, name+("_Far" if far else ""), mats, link), skyward(o(w, f"{name}_Snow{slope:g}{'_Far' if far else ''}", mats, link)), m(o(pl, f"{name}_DoorSnow{slope:g}", mats, link))], li, f
if __name__ == "__main__":
    p = H10+"/../v04/tail4.py"; s = open(p, encoding="utf8").read(); m = s[s.index('    p = H3_+"/tail3.py"'):]
    def r5(a, b):
        global m; assert m.count(a) == 1, a; m = m.replace(a, b)
    r5('\'n = "Small_Wreck_T4"\'', '\'n = "Small_Wreck_T5"\''); r5('g.update(rag_=rag_,', 'g.update(make3=make5, tail3=tail5, make5=make5, tail5=tail5, LEAF_AT=LEAF_AT, rag_=rag5, skyward=skyward,'); r5('r("far=True)", "far=True, name=n)")', 'r("out(make3(ms, Lk, 3, far=True)[0][:1], n+\\"_Far\\")", "out(make3(ms, Lk, 3, far=True, name=n)[0][:1], n+\\"_Far\\"); LF = tail5(3)[4][\\"leaf\\"]; out([obj(LF, n+\\"_DoorLeaf\\", ms, Lk), col(LF, n+\\"_DoorLeaf\\")], n+\\"_DoorLeaf\\")")')
    r5('"tail4 export"', '"tail5 export"'); r5("m=m", "m=m") if False else None
    # the ramp's solid copy looked down, he would have sunk through it (since v03): skyward()
    m = m.replace('    import textwrap;', '    r(\'out(X+[col(w, nm),\', \'out(X+[skyward(col(w, nm)),\')\n    r(\'pt("GROUND_"+nm, (0, 0, gz(0)))\', \'pt("GROUND_"+nm, (0, 0, gz(0))), pt("PLACE_DoorLeaf_"+str(sl)+"deg", (LEAF_AT.x, LEAF_AT.y, gz(LEAF_AT.y)))\')\n    import textwrap;')
    def rag5(link): o = tail4.rag_(link); o.name = "Small_Wreck_T5_Rag"; return o
    import textwrap; from tail4 import GUN, lay, rag_; exec(compile(textwrap.dedent(m), "tail4 main", "exec"), {**globals(), "H3_": H3_})
