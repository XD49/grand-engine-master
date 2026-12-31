# BUILD-1: writes the builds of rules_brace.py (the page's script) with what holds and what stands, for the C# tests.
#   python dump_fixture.py <folder of rules_brace.py> > frame_builds.txt
# One build is five lines: name | bonus wallbrace | ground "x,y,h ..." | pieces "kind,x,y,k,a,s ..." | hold bits | standing bits
import sys
sys.path.insert(0, sys.argv[1])
from rules_brace import *
KIND = dict(c=0, w=1, d=2, n=3, b=4, f=5, r=6)
cases = []
def add(name, w, bonus=True, wallbrace=True):
    v = W(w.g); v.p = set(w.p)
    taken = {q[1:4] for q in v.p if q[0] in "wdn"}       # the script's wall rows put a wall in the column's own cell at the support: the game never has
    v.p -= {q for q in v.p if q[0] == 'c' and q[1:4] in taken}   # two pieces in one cell, so the column cell is dropped there (the reaches stay the page's: checked below)
    cases.append((name, v, bonus, wallbrace))
def limit(name, make, lo, hi, **kw):          # the last size that stands, and the next one that does not
    best = None
    for n in range(lo, hi):
        if stands(make(n), **kw): best = n
        else: break
    assert best is not None, name
    add(f"{name}: {best} stands", make(best), **kw); add(f"{name}: {best + 1} does not", make(best + 1), **kw)
def gone(name, w, pieces, **kw):
    assert all(q in w.p for q in pieces), name; v = W(w.g); v.p = set(w.p) - set(pieces); add(name, v, **kw)
# A
add("bare beam", cant()); add("knee brace", cant(knee=1)); add("brace two long", cant(knee=2)); add("three braces in a line", cant(knee=3, colh=6))
for d, n in ((1, 2), (2, 3), (3, 3), (2, 2), (1, 1)): add(f"truss {d} m deep on {n} columns", truss(deep=d, ncol=n))
for sk in (0, 4, 6): add(f"1 m truss, brace of bay {sk + 1} missing", truss(L=8, deep=1, ncol=2, skip=sk))
t = truss(L=7, deep=1, ncol=2); add("standing 8 m truss", t)
gone("8 m truss gnawed: first bay's brace", t, [('r', 0, 0, 4, 0, 1)]); gone("8 m truss gnawed: brace of bay 5", t, [('r', 4, 0, 4, 0, 1)])
gone("8 m truss gnawed: column under the support", t, [('c', 0, 0, k) for k in range(6)]); gone("8 m truss gnawed: base's lowest brace", t, [('r', -1, 0, 0, 0, -1)])
# B
limit("bare bridge without both ends", lambda D: bridge(D, 0), 2, 60, bonus=False)
limit("bare bridge", lambda D: bridge(D, 0), 2, 60)
limit("bridge trussed 1 m on lone columns", lambda D: bridge(D, 1), 2, 60)
limit("bridge trussed 2 m on lone columns", lambda D: bridge(D, 2), 2, 60)
def bbridge(D, deep, ncol):
    w = bridge(D, deep)
    for x0, sg in ((0, -1), (D, 1)):
        for c in range(1, ncol):
            x = x0 + sg * c; w.col(x, 0, 0, 4 + 2 * deep)
            for k in range(0, 4 + 2 * deep, 2): w.brace(min(x, x - sg), 0, k, 0, 1)
            for d in range(deep + 1): w.p.add(('b', x, 0, 4 + 2 * d, 0))
    return w
for deep, ncol in ((1, 2), (2, 2), (2, 3)): limit(f"bridge trussed {deep} m, each end on {ncol} braced columns", lambda D: bbridge(D, deep, ncol), 2, 60)
for D, deep in ((8, 0), (span(1), 1)):
    b = bridge(D, deep); gone(f"{D} m bridge deep {deep}, one end column gnawed", b, [q for q in b.p if q[0] == 'c' and q[1] == D])
# C
limit("lone column", lambda H: tower(H), 1, 40)
limit("two columns tied every 2 m", lambda H: tower(H, n=2, tie=2), 1, 40)
for n in (2, 3, 4): limit(f"{n} columns braced", lambda H: tower(H, n=n, brace=True), 1, 40)
for n in (1, 2, 3): limit(f"{n} walls side by side", lambda H: tower(H, n=n, kind='w'), 1, 40)
limit("two columns braced to 8 m, bare above", lambda H: tower(H, n=2, brace=True, braceto=8), 8, 30)
def part(H, lo, skip=()):
    w = tower(H, n=2, brace=True); w.p -= {q for q in w.p if q[0] == 'r' and (q[3] < 2 * lo or q[3] // 2 in skip)}; return w
for H in (12, 13): add(f"two columns braced only above 4 m, {H} m", part(H, 4))
for H in (14, 15): add(f"two columns braced only above 2 m, {H} m", part(H, 2))
for H in (15, 16, 17): add(f"two columns, lowest brace missing, {H} m", part(H, 0, (0,)))
t = tower(16, n=2, brace=True); add("16 m braced pair", t)
gone("16 m pair gnawed: lowest brace", t, [('r', 0, 0, 0, 0, 1)]); gone("16 m pair gnawed: brace half way", t, [('r', 0, 0, 16, 0, 1)]); gone("16 m pair gnawed: one foot", t, [('c', 0, 0, 0)])
# D
def tip(make, L, k):
    w = make(L); w.col(L - 1, 0, k, k + 4, 'w'); w.p.add(('b', L - 1, 0, k + 4, 1)); return w
for nm, make, k, best in (("bare beam", lambda L: cant(L), 4, 2), ("knee brace", lambda L: cant(L, knee=1), 4, 3), ("truss 1 m", lambda L: truss(L, 1, 2), 6, 6), ("truss 2 m", lambda L: truss(L, 2, 3), 8, 10)):
    assert stands(tip(make, best, k)) and not stands(tip(make, best + 1, k)), nm
    add(f"wall and roof beam on the tip of a {nm}: square {best}", tip(make, best, k)); add(f"wall and roof beam on the tip of a {nm}: square {best + 1}", tip(make, best + 1, k))
# E
add("wall rows 1 m, 2 rows, 2 columns", truss(deep=1, ncol=2, wall=True))
w = W().flat(-4, 34)
for c in (0, -1): w.col(c, 0, 0, 8)
for k in (0, 2, 4, 6): w.brace(-1, 0, k, 0, 1)
w.row(-1, 30, 0, 4).row(-1, 30, 0, 8)
for i in range(31): w.col(i, 0, 4, 8, 'w')
add("walls 2 m between 2 rows", w)
add("walls 2 m, 3 rows, 3 columns", truss(deep=2, ncol=3, wall=True)); add("walls 2 m, 3 rows, walls not counted", truss(deep=2, ncol=3, wall=True), wallbrace=False)
for kind, nm in (('d', 'doors'), ('n', 'windows')):
    w = truss(deep=1, ncol=2, wall=True); w.p = {((kind,) + q[1:]) if q[0] == 'w' else q for q in w.p}; add(f"1 m rows with {nm}", w)
w = W().flat(-4, 34).col(0, 0, 0, 4).row(0, 30, 0, 4)
for i in range(31): w.col(i, 0, 4, 5, 'w')
w.row(0, 30, 0, 5); add("half walls between two rows", w)
# F
for fl in (1, 2, 3, 4, 5, 6): add(f"hut {fl} floors", hut(fl)[0])
for fl in (3, 4): add(f"hut {fl} floors, walls not counted", hut(fl)[0], wallbrace=False)
h, posts = hut(2)
for (x, y) in posts[:2] + posts[4:5]: gone(f"two-floor hut, column {x} {y} gnawed", h, [q for q in h.p if q[0] == 'c' and (q[1], q[2]) == (x, y)])
# G
for n in (3, 4, 5, 6, 7, 8, 9, 10, 12):
    g = {(x, y): 0 for x in range(-1, n + 1) for y in range(-1, n + 1)}; w = W(g)
    for x in range(n):
        for y in range(n):
            if x in (0, n - 1) or y in (0, n - 1): w.col(x, y, 0, 4, 'w')
            w.floor(x, y, 4)
    add(f"room {n}: roof alone", w); f = fallen(w); nb = 0
    while f and nb < n:
        nb += 1; w2 = W(g); w2.p = set(w.p)
        ys = [round(i * (n - 1) / (nb + 1)) for i in range(1, nb + 1)]
        for y in ys: w2.row(0, n - 1, y, 4, 0)
        f = fallen(w2)
        if f and all(q[0] in 'bf' for q in f) and nb >= (n - 2 + 2) // 3:
            w3 = W(g); w3.p = set(w2.p)
            for y in ys: w3.col(n // 2, y, 0, 4)
            add(f"room {n}: {nb} beam lines, a column under each", w3)
            if not fallen(w3): f = set()
        else: add(f"room {n}: {nb} beam lines", w2)
# H
add("1.5 m column, beam, floors past its end", W().flat(-2, 6).col(0, 0, 0, 3).row(0, 3, 0, 3).floor(4, 0, 3).floor(5, 0, 3))
add("walls hanging sideways", W().flat(-2, 6).col(0, 0, 0, 4, 'w').col(1, 0, 2, 4, 'w').col(2, 0, 2, 4, 'w'))
add("wall on a plain floor", W().flat(-2, 6).col(0, 0, 0, 4).floor(0, 0, 4).floor(1, 0, 4).col(1, 0, 4, 8, 'w'))
# I: the builds whose order of placing is tried (what holds of each, as the script does)
for nm, w in (("truss 1 m deep", truss(L=7, deep=1, ncol=2)), ("bare bridge 8 m", bridge(8, 0)), ("trussed bridge", bridge(span(1), 1)), ("braced pair 16 m", tower(16, n=2, brace=True)), ("two-floor hut", hut(2)[0]), ("wall rows", truss(L=6, deep=1, ncol=2, wall=True))):
    taken = {q[1:4] for q in w.p if q[0] in 'wdn'}; w.p -= {q for q in w.p if q[0] == 'c' and q[1:4] in taken}
    full = W(w.g); full.p = solve(w); assert order_ok(full), nm; add("order: " + nm, full)
want = {"wall rows 1 m, 2 rows, 2 columns": 5, "walls 2 m between 2 rows": 4, "walls 2 m, 3 rows, 3 columns": 8, "walls 2 m, 3 rows, walls not counted": 4, "1 m rows with doors": 4, "1 m rows with windows": 4}
for name, w, bonus, wb in cases:
    if name in want: assert rowreach(w, 0, 4, bonus=bonus, wallbrace=wb) == want[name], (name, rowreach(w, 0, 4, bonus=bonus, wallbrace=wb))
out = []
for name, w, bonus, wb in cases:
    ps = sorted(w.p, key=lambda q: (KIND[q[0]],) + tuple(q[1:])); kw = dict(bonus=bonus, wallbrace=wb)
    hold = solve(w, **kw); stand = w.p - fallen(w, **kw)
    out.append(name); out.append(f"{int(bonus)} {int(wb)}")
    out.append(" ".join(f"{x},{y},{h}" for (x, y), h in sorted(w.g.items())))
    out.append(" ".join(",".join(str(v) for v in ((KIND[q[0]],) + tuple(q[1:]) + (0, 0))[:6]) for q in ps))
    out.append("".join("1" if q in hold else "0" for q in ps)); out.append("".join("1" if q in stand else "0" for q in ps))
sys.stdout.write("\n".join(out) + "\n")
sys.stderr.write(f"{len(cases)} builds, {sum(len(c[1].p) for c in cases)} pieces\n")
