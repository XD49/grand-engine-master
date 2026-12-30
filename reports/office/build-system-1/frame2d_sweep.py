# BUILD-SYSTEM-1, 7e: the frame calculation (frame2d.py) run again at other strengths and pushes, plus walls as braces and deeper bridges.
# Question: does the ORDER of the builds hold when the settings move?   python frame2d_sweep.py > frame2d_sweep.txt
import copy, sys
import frame2d as F
from frame2d import *
F.KIND['web'] = (0.0, 3.2e5, 800.0, 8.5, 320.0)     # a wall's stiffness as two diagonals and a post; its weight is put on as load
BASE = copy.deepcopy(F.KIND)
def walltruss(L, high, mid, nb=2, W=3.0):           # beam rows with WALLS between them (W = weight of one 1 by 1 wall), on a braced base
    top = 2 + high; b = B().line((0, 0), (0, top), 'column').foot(0); base(b, nb, top)
    for r in (range(2, top + 1) if mid else (2, top)): b.line((-nb, r), (L, r), 'beam')
    for i in range(L):
        for lv in range(2, top):
            b.add((i, lv), (i + 1, lv + 1), 'web'); b.add((i, lv + 1), (i + 1, lv), 'web'); b.add((i + 1, lv), (i + 1, lv + 1), 'web')
            for n in ((i, lv), (i + 1, lv), (i, lv + 1), (i + 1, lv + 1)): b.load(n, W / 4)
    return b
def suite(push):
    r = {}
    r['bare'] = reach(cant, 1, 40); r['knee'] = reach(lambda L: cant(L, 1), 2, 40); r['knee2'] = reach(lambda L: cant(L, 2), 3, 40)
    r['truss1 on 2 col'] = reach(lambda L: truss(L, 1, nb=1), 2, 80); r['truss2 on 3 col'] = reach(lambda L: truss(L, 2, nb=2), 2, 80)
    r['truss1 on 1 col'] = reach(lambda L: truss(L, 1), 2, 40)
    r['bridge bare'] = reach(bridge, 2, 80); r['bridge truss1'] = reach(lambda D: bridge(D, 1), 2, 120); r['bridge truss2'] = reach(lambda D: bridge(D, 2), 2, 160)
    r['lone'] = reach(lambda H: tower(H), 1, 80, push); r['tied pair /2m'] = reach(lambda H: tower(H, (0, 1), tie=2), 2, 120, push)
    r['braced pair'] = reach(lambda H: tower(H, (0, 1), brace=True), 2, 200, push); r['braced three'] = reach(lambda H: tower(H, (0, 1, 2), brace=True), 2, 260, push)
    r['wall 2m on bare tip'] = reach(lambda L: cant(L, 0, 3.0), 1, 30); r['wall on truss1'] = reach(lambda L: truss(L, 1, wall=3.0, nb=1), 2, 60)
    r['walls 1 high, 2 rows'] = reach(lambda L: walltruss(L, 1, True, nb=1), 2, 60)
    r['walls 2 high, 2 rows'] = reach(lambda L: walltruss(L, 2, False, nb=1), 2, 60)
    r['walls 2 high, 3 rows'] = reach(lambda L: walltruss(L, 2, True, nb=2), 2, 80)
    return r
def setk(beam=1.0, colm=1.0, joint=1.0):
    F.KIND.clear(); F.KIND.update(copy.deepcopy(BASE))
    for k in ('beam', 'brace', 'wall', 'web'):
        w, EA, EI, Mc, Nc = F.KIND[k]; F.KIND[k] = (w, EA, EI * (joint if k == 'brace' else 1), Mc * beam, Nc * beam)
    w, EA, EI, Mc, Nc = F.KIND['column']; F.KIND['column'] = (w, EA * colm, EI * colm, Mc * colm * beam, Nc * colm * beam)
RUNS = [("as in frame2d.txt", {}, 0.25), ("wood 0.6 as strong", dict(beam=0.6), 0.25), ("wood 1.6 as strong", dict(beam=1.6), 0.25),
        ("columns half as strong", dict(colm=0.5), 0.25), ("columns twice as strong", dict(colm=2.0), 0.25),
        ("push 0.10", {}, 0.10), ("push 0.50", {}, 0.50), ("brace ends 10 times stiffer", dict(joint=10.0), 0.25)]
ORDER = [("bare", "knee"), ("knee", "knee2"), ("knee2", "truss1 on 2 col"), ("truss1 on 2 col", "truss2 on 3 col"), ("truss1 on 1 col", "truss1 on 2 col"),
         ("bridge bare", "bridge truss1"), ("bridge truss1", "bridge truss2"), ("bare", "bridge bare"), ("lone", "braced pair"), ("braced pair", "braced three"),
         ("wall 2m on bare tip", "wall on truss1"), ("walls 1 high, 2 rows", "truss1 on 2 col"), ("walls 2 high, 2 rows", "truss2 on 3 col"), ("walls 2 high, 3 rows", "truss2 on 3 col")]
if __name__ == "__main__":
    res = []
    for nm, kw, push in RUNS:
        setk(**kw); r = suite(push); res.append((nm, r)); print(nm); print("   " + "; ".join(f"{k} {v}" for k, v in r.items())); sys.stdout.flush()
    print("ORDER: is the first never more than the second? (a tie counts as kept)")
    for a, b in ORDER:
        bad = [nm for nm, r in res if r[a] is None or r[b] is None or r[a] > r[b]]
        print(f"   {a} <= {b}: " + ("kept in all" if not bad else "BROKEN in: " + ", ".join(bad)))
    # ---- extra, at the first setting only: bridges on braced bases, and walls side by side as a tower
    setk()
    def bridgeb(D, deep, nb):
        top = 2 + deep; b = B()
        for x0, sg in ((0, -1), (D, 1)):
            for c in range(nb + 1):
                x = x0 + sg * c; b.line((x, 0), (x, top), 'column').foot(x)
                if c:
                    lo, hi = min(x, x - sg), max(x, x - sg)
                    for y in range(top): b.add((lo, y), (hi, y + 1), 'brace') if (y + c) % 2 == 0 else b.add((lo, y + 1), (hi, y), 'brace')
        for d in range(deep + 1): b.line((-nb, 2 + d), (D + nb, 2 + d), 'beam')
        for d in range(deep):
            for i in range(D): b.add((i, 2 + d), (i + 1, 3 + d), 'brace') if (i + d) % 2 == 0 else b.add((i, 3 + d), (i + 1, 2 + d), 'brace')
        return b
    def walltower(H, n, W=3.0):
        b = tower(H, tuple(range(n)))
        for c in range(n - 1):
            for y in range(H):
                b.add((c, y), (c + 1, y + 1), 'web'); b.add((c, y + 1), (c + 1, y), 'web')
                for nd in ((c, y), (c + 1, y), (c, y + 1), (c + 1, y + 1)): b.load(nd, W / 4)
        return b
    print("EXTRA, first setting:")
    print("   bridge trussed 1 m deep, each end on 2 braced columns:", reach(lambda D: bridgeb(D, 1, 1), 2, 160), "m; 2 m deep on 2 braced columns:", reach(lambda D: bridgeb(D, 2, 1), 2, 160), "m; 2 m deep on 3:", reach(lambda D: bridgeb(D, 2, 2), 2, 200), "m")
    print("   walls side by side as a tower (posts as strong as columns, each 1 by 1 wall weighs 3): two:", reach(lambda H: walltower(H, 2), 2, 200, 0.25), "m; three:", reach(lambda H: walltower(H, 3), 2, 260, 0.25), "m")
    def part(H, lo=0, hi=10**6, skip=()):
        b = tower(H, (0, 1))
        for y in range(lo, min(H, hi)):
            if y not in skip: b.add((0, y), (1, y + 1), 'brace') if y % 2 == 0 else b.add((1, y), (0, y + 1), 'brace')
        return b
    print("PART: two columns braced only in part: only above 4 m:", reach(lambda H: part(H, 4), 5, 80, 0.25), "m; only above 2 m:", reach(lambda H: part(H, 2), 3, 80, 0.25), "m; the lowest brace missing:", reach(lambda H: part(H, 0, skip=(0,)), 2, 80, 0.25), "m; braced only up to 8 m:", reach(lambda H: part(H, 0, 8), 2, 80, 0.25), "m")
