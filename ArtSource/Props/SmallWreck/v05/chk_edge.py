# blender -b --factory-startup -P chk_edge.py      can a standing man see an open edge of the snow over the ground? 27 points on each edge, made grounds and the 40 real places. A mark only at .97 or more (or .03 or less) is a corner that lies on closed snow
import sys, os; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0,H); import check5; from check5 import *
def opn(g, sl, n=11, eyes=True):
    s, w, pl, li, f = SH[sl, 1]; base = rise(sl)(3.7); up = seat(lambda x, y: g(x, y)+base, sl); hi = lambda x, y: g(x, y)+base-up
    E = Counter(tuple(sorted((tuple(np.round(w.v[a], 3)), tuple(np.round(w.v[b], 3))))) for F in w.F for a, b in zip(F, F[1:]+F[:1])); T = BVHTree.FromPolygons(w.v, w.F); H_ = BVHTree.FromPolygons(s.v, s.F); r = []
    for e, k in E.items():
        if k != 1: continue
        for t in (.001,.003,.01,.03,.06,.1,.15,.2,.25,.3,.35,.4,.45,.5,.55,.6,.65,.7,.75,.8,.85,.9,.94,.97,.99,.997,.999):
            p = V(np.array(e[0])*(1-t)+np.array(e[1])*t); d = p.z-hi(p.x, p.y)
            if d < .02 or (abs(p.x) < 2.2 and -.6 < p.y < 7.9): continue
            for a in range(24):
                if any((lambda q: all((q.lerp(p, u)).z > hi(*q.lerp(p, u).xy) for u in (.3, .6, .8, .9, .95, .98)) and T.ray_cast(q, (p-q).normalized(), (p-q).length-.02)[0] is None and H_.ray_cast(q, (p-q).normalized(), (p-q).length-.02)[0] is None)(V((p.x+R*math.cos(a*math.pi/12), p.y+R*math.sin(a*math.pi/12), hi(p.x+R*math.cos(a*math.pi/12), p.y+R*math.sin(a*math.pi/12))+1.7))) for R in (7, 11)): r.append((d, e, round(float(t), 3))); break
    return r
if __name__ == "__main__":
    m = 0; C = {}
    for sl in tail3.SLOPES:
        for kd in ("flat", "hump", "hollow", "leans to the door", "leans from the door", "saddle"):
            r = [q for q in opn(made(kd, sl), sl) if .03 <= q[2] <= .97]; [print("MADE", sl, kd, "%.2f m" % max(q[0] for q in r if q[1] == e), "at", sorted(q[2] for q in r if q[1] == e), [tuple(round(float(x), 2) for x in y) for y in e]) for e in {q[1] for q in r}]
    for k in sorted(Z.files, key=int):
        g, sl, h = real(k); r = opn(g, FILE(sl))
        if r: m += 1; [C.setdefault((FILE(sl), q[1]), []).append((k, round(q[0], 2), q[2])) for q in r]
    print("PLACES", m)
    for (sl, e), q in C.items(): print(sl, e, sorted({(a,t) for a, _, t in q}), max(z[1] for z in q))
