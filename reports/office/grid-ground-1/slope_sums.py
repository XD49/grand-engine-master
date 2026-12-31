# GRID-GROUND-1: the sums for point 5. Pure arithmetic, no game code. Run: python slope_sums.py
# Land: a plane rising along world x at the given angle. Squares: 1 m, along the world's axes.
# Build: n x n squares of 1 m, turned by `turn` degrees; a world square is "within 2" when its middle lies within 2 m of the build's outline.
# (a) every square within 2 snaps to the nearest half metre of its own middle.
# (b) as (a), no square moves more than 1 m, and the outer ring (the squares 1 to 2 m out) blends back to the natural ground.
# (c) the pick: the build's own squares all go to ONE level (the half metre nearest the natural height at the build's middle);
#     the two rings outside blend back to the natural ground. Refused where a square would move more than the cap.
import math
S = 5  # samples a side per square for the earth sums
def run(n, deg, turn, cap=1.0):
    t = math.tan(math.radians(deg)); c, s = math.cos(math.radians(turn)), math.sin(math.radians(turn))
    h = lambda x, z: t * x
    def dist(x, z):  # distance from a point to the build's outline (0 inside); the build is centred on 0,0
        u, v = x * c + z * s, -x * s + z * c; a = n / 2.0
        du, dv = max(abs(u) - a, 0.0), max(abs(v) - a, 0.0); return math.hypot(du, dv)
    R = int(n) + 6; sq = {}
    for i in range(-R, R):
        for j in range(-R, R):
            d = dist(i + 0.5, j + 0.5)
            if d <= 2.0: sq[(i, j)] = d
    snap = lambda v: round(v * 2) / 2.0
    out = {}
    # ---- (a) and (b): each square its own nearest level
    lvl = {k: snap(h(k[0] + 0.5, k[1] + 0.5)) for k in sq}
    def stats(target, name, blend):
        moved = 0; earth = 0.0; most = 0.0
        for (i, j), d in sq.items():
            m = 0.0
            for a in range(S):
                for b in range(S):
                    x, z = i + (a + 0.5) / S, j + (b + 0.5) / S; nat = h(x, z); want = target(i, j, x, z)
                    if blend:
                        dd = dist(x, z); w = 1.0 if dd <= 1.0 else max(0.0, 2.0 - dd)   # full to 1 m out, then back to natural at 2 m
                        want = nat + (want - nat) * w
                    dlt = want - nat; earth += abs(dlt) / (S * S); m = max(m, abs(dlt))
            if m > 0.02: moved += 1
            most = max(most, m)
        return moved, earth, most
    def risers(level):  # level differences between neighbouring squares of the set
        r = 0.0
        for (i, j) in sq:
            for di, dj in ((1, 0), (0, 1)):
                if (i + di, j + dj) in sq: r = max(r, abs(level[(i, j)] - level[(i + di, j + dj)]))
        return r
    def edge(level):  # the jump at the outer edge: a snapped square against natural ground at their shared side
        r = 0.0
        for (i, j) in sq:
            for di, dj in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                if (i + di, j + dj) not in sq:
                    ex = i + (1 if di == 1 else 0 if di == -1 else 0.5)
                    r = max(r, abs(level[(i, j)] - h(ex, j + 0.5)))
        return r
    m, e, mo = stats(lambda i, j, x, z: lvl[(i, j)], 'a', False)
    out['a'] = dict(squares=len(sq), moved=m, earth=e, most=mo, riser=risers(lvl), edge=edge(lvl), levels=len(set(lvl[k] for k in sq if sq[k] == 0)))
    m, e, mo = stats(lambda i, j, x, z: lvl[(i, j)], 'b', True)
    out['b'] = dict(squares=len(sq), moved=m, earth=e, most=mo, riser=risers(lvl), edge=0.0, levels=out['a']['levels'])
    # ---- (c): one level under the build, two rings blend back
    L = snap(h(0, 0)); m, e, mo = stats(lambda i, j, x, z: L, 'c', True)
    # the steepest ground in the blend ring: natural slope plus the cut or fill taken up over 1 m
    worst = max(abs(L - h(x, 0)) for x in (-n / 2.0 * (abs(c) + abs(s)), n / 2.0 * (abs(c) + abs(s))))
    ring = math.degrees(math.atan(t + worst / 1.0))
    out['c'] = dict(squares=len(sq), moved=m, earth=e, most=mo, riser=0.0, edge=0.0, ring=ring, ok=mo <= cap + 1e-6)
    return out
print("build      slope turn | shape squares moved  earth m3  most moved m  highest riser m  edge jump m  levels under the build | note")
for n, name in ((1, "bench 1x1"), (6, "build 6x6")):
    for deg in (10, 20, 35):
        for turn in (0, 15):
            o = run(n, deg, turn)
            for k in ('a', 'b'):
                r = o[k]; print(f"{name:10} {deg:5} {turn:4} |  ({k})  {r['squares']:6} {r['moved']:5} {r['earth']:9.1f} {r['most']:13.2f} {r['riser']:16.2f} {r['edge']:12.2f} {r['levels']:6}")
            r = o['c']; print(f"{name:10} {deg:5} {turn:4} |  (c)  {r['squares']:6} {r['moved']:5} {r['earth']:9.1f} {r['most']:13.2f} {0:16.2f} {0:12.2f} {1:6} | ring up to {r['ring']:.0f} deg; {'ok' if r['ok'] else 'OVER the 1 m cap: refused, or built in two levels'}")
print()
print("a riser on the ground's 0.5 m points is a ramp 0.5 m long: 0.25 m = %.0f deg, 0.5 m = %.0f deg, 1.0 m = %.0f deg" % tuple(math.degrees(math.atan(r / 0.5)) for r in (0.25, 0.5, 1.0)))
print("today's rule for a build cell (5 heights within 0.25 m, 1 m cell): the steepest slope that passes, cell along the slope %.1f deg, cell turned 45 %.1f deg" % (math.degrees(math.atan(0.25 / 1.0)), math.degrees(math.atan(0.25 / math.sqrt(2)))))
