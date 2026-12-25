"""Tests the layouts in scene.py without Blender: python -B check_routes.py
Shared cells; a way WIDE metres wide from the start to every room, past open channels, slag and blanks; walls that hang over the hill.
Not tested: free heights, whether halls are closed, whether the metal reaches the moulds, snow banks, jumping up or down."""
import re, math, os, sys
from collections import deque
s = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "scene.py"), encoding="utf8").read()
WIDE, G = .98, .1                                                        # a 1 m way, less a hair for rounding; grid step
NAMES = "WM WF WD WP BW BF BD BP WS WO WB BS WN W1 WC WR FN FT FM WA WI WH WX BN BC BR BL WK FC FS WT RE RC P3 FL".split()
F = dict(WM=(2,1,3), WN=(2,1,3), W1=(1,1,3), WC=(1,1,3), WT=(1,1,3), P3=(1,1,3), WD=(4,1,4), WK=(2,2,1), WA=(2,2,1), WI=(2,4,4), WH=(6,6,7), WS=(3,3,12), WX=(4,2,5), WO=(2,2,3), WF=(2,2,0), FT=(2,2,0), FS=(2,2,0), FM=(2,2,0), FN=(2,2,0), FC=(2,2,0), WR=(2,2,0), RE=(2,1,0), RC=(1,1,0), FL=(2,3,0))
OPEN = ("WF", "FT", "FS", "FM"); FLAT = OPEN+("FN", "FC", "WR", "RE", "RC", "FL")
class V:
    def __init__(q, t): q.x, q.y, q.z = t
    def __iter__(q): return iter((q.x, q.y, q.z))
    def __add__(q, o): return V([a+b for a, b in zip(q, o)])
    def __mul__(q, k): return V([a*k for a in q])
    def __getitem__(q, i): return (q.x, q.y, q.z)[i]
src = lambda fn: re.search(r"def "+fn+r"\(.*?(?=\n(?:def |W = |[A-Za-z]))", s, re.S).group(0)
def rect(n, x, y, yaw, hole=True):                                       # what blocks him: rectangles x0, x1, y0, y1
    a, b = (1.2, .4) if n == "WB" else F[n][:2]; t = yaw % 180 != 0; a, b = (b, a) if t else (a, b); r = (x-a/2, x+a/2, y-b/2, y+b/2)
    if n == "WD": return [(x-.5, x+.5, y-2, y-1), (x-.5, x+.5, y+1, y+2)] if t else [(x-2, x-1, y-.5, y+.5), (x+1, x+2, y-.5, y+.5)]
    if n == "WI": return [(r[0], r[1], r[2], y-1.8), (r[0], r[1], y+.2, r[3])]    # its archway
    return [r]
def layout(fn):
    P, L = [], []; no = lambda *a, **k: 0; g = {n: n for n in NAMES}
    g.update(math=math, V=V, DC={}, OBJ=[], WARM=0, lamp=no, drift=no, cap=no, mt=no, put=lambda n, x, y, z=0, yaw=0, **k: P.append((n, x, y, z, yaw)),
             mesh=lambda vs, *a, **k: L.append((min(v[0] for v in vs), max(v[0] for v in vs), min(v[1] for v in vs), max(v[1] for v in vs))))
    for f in ("slag", "blanks", fn): exec(src(f), g)
    g[fn](); return P, L
def test(fn, starts, rooms, box, hill):
    P, slag = layout(fn); K = [p for p in P if p[0] != "WB"]; bad = 0; print("==", fn, len(K), "kit pieces")
    occ = {}
    for n, x, y, z, yaw in K:
        a, b, h = F[n]; a, b = (b, a) if yaw % 180 else (a, b)
        for i in range(a):
            for j in range(b):
                for l in range(h): occ.setdefault((round(x-a/2+.5+i), round(y-b/2+.5+j), math.floor(z+.01)+l), []).append(n)
    for k, v in occ.items():
        if len(v) > 1 and sorted(v) != ["WA", "WD"]: bad += 1; print("SHARED CELL", k, v)
    solid = [r for n, x, y, z, yaw in P if n not in FLAT and not (n == "WK" and z < 0) and not (n == "WA" and fn == "daughter2") for r in rect(n, x, y, yaw)]
    kit = [r for n, x, y, z, yaw in K if n not in FLAT and n not in ("WK", "WA") for r in rect(n, x, y, yaw)]
    for n, x, y, z, yaw in P:
        if n == "WB":
            q = rect(n, x, y, yaw)[0]
            for r in kit:
                if min(q[1], r[1])-max(q[0], r[0]) > .02 and min(q[3], r[3])-max(q[2], r[2]) > .02: bad += 1; print("BLANK INSIDE A PIECE", (round(x, 2), round(y, 2), z), r)
    hot = [rect(n, x, y, yaw)[0] for n, x, y, z, yaw in K if n in OPEN]; x0, x1, y0, y1 = box; nx, ny = round((x1-x0)/G), round((y1-y0)/G); shut = set(); m = WIDE/2
    for r in solid+hot+slag:
        for i in range(max(0, math.ceil((r[0]-m-x0)/G+1e-6)), min(nx, math.floor((r[1]+m-x0)/G-1e-6))+1):
            for j in range(max(0, math.ceil((r[2]-m-y0)/G+1e-6)), min(ny, math.floor((r[3]+m-y0)/G-1e-6))+1): shut.add((i, j))
    for name, p in starts.items():
        c = (round((p[0]-x0)/G), round((p[1]-y0)/G)); seen = {c}; Q = deque([c]); assert c not in shut, name
        while Q:
            i, j = Q.popleft()
            for d in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                k = (i+d[0], j+d[1])
                if k not in seen and k not in shut and 0 <= k[0] <= nx and 0 <= k[1] <= ny: seen.add(k); Q.append(k)
        for r, p in rooms.items():
            ok = any((round((p[0]-x0)/G)+a, round((p[1]-y0)/G)+b) in seen for a in range(-4, 5) for b in range(-4, 5)); bad += not ok; print("  from", name, "to", r, "ok" if ok else "NO WAY")
    if hill:
        H = eval(re.search(r"HILL = (\[.*?\])", s).group(1)); low = {}; gh = lambda y: next(a[1]+(b[1]-a[1])*(y-a[0])/(b[0]-a[0]) for a, b in zip(H, H[1:]) if a[0] <= y <= b[0])
        for (x, y, l) in occ: low[(x, y)] = min(low.get((x, y), 99), l)
        for y in sorted({c[1] for c in low}):
            for x in (min(c[0] for c in low if c[1] == y), max(c[0] for c in low if c[1] == y)):
                if low[(x, y)] > gh(y+.5): bad += 1; print("HANGS", x, y, "%.2f m" % (low[(x, y)]-gh(y+.5)))
    print("  FAULTS", bad); return bad
if __name__ == "__main__":
    a = test("daughter", {"south gate": (10, -16), "yard, west of the ramps": (-1.5, -12)}, {"yard west": (-2.5, -4), "yard east": (3.5, -4), "yard north-west": (-3.5, 1), "hall west": (7, -2), "hall south-west": (7, -7), "hall north": (10, 2), "hall east": (14, -3)}, (-7, 19, -24, 6), False)
    b = test("daughter2", {"foot of the hill": (7, 19)}, {"pit west": (-3.5, 0), "pit east": (4, -4), "casting hall": (8, 6), "casting hall, far side": (14, 0), "joining hall": (3, 13), "court": (8, 12)}, (-7.5, 18, -6.4, 22), True)
    sys.exit(1 if a+b else 0)
