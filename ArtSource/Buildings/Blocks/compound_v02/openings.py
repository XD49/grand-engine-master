# the two small openings (low flap, slag climb), walked from their inner side, and the smallest circle round the wall: python -B openings.py <first seed> <last seed>, then the fortress
import sys, math; import compound as c, fortress as ft; from multiprocessing import Pool
def depths(W, D, names): 
    o = {}
    for n, r in names.items(): v = [D[k] for k in D if c.in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3]]; o[n] = min(v) if v else None
    return o
def circle(P):                                                           # smallest circle, by stepping its centre toward the farthest point
    x = sum(p[0] for p in P)/len(P); y = sum(p[1] for p in P)/len(P)
    for i in range(1, 4000): f = max(P, key=lambda p: (p[0]-x)**2+(p[1]-y)**2); x += (f[0]-x)/(i+1); y += (f[1]-y)/(i+1)
    return 2*max(math.dist((x, y), p) for p in P)
def one(s):
    W = c.make(s)[0]; r = {"seed": s, "circle": round(circle(list(W.E))+1)}
    for g in ("flap", "slag"):
        (x, y), h = W.gate[g]; dx, dy = c.D2[h]; S = [(x-dx*i+a*abs(dy), y-dy*i+a*abs(dx), 0) for i in range(1, 9) for a in range(-16, 17)]; S = [k for k in S if k[:2] in W.inside and not any(c.in_(n, r_, k) and r_[0] <= k[0] <= r_[2] and r_[1] <= k[1] <= r_[3] for n, r_ in W.name.items()) and c.stand(W, *k)]
        near = min((abs(k[0]-x)+abs(k[1]-y) for k in S), default=None); d = depths(W, c.walk(W, [k for k in S if abs(k[0]-x)+abs(k[1]-y) == near]), W.name); r[g] = d["MELT"]; r[g+"_deepest"] = max(d, key=lambda n: 9999 if d[n] is None else d[n])
    return r
if __name__ == "__main__":
    a, b = map(int, sys.argv[1:3])
    with Pool(6) as p: R = p.map(one, range(a, b+1), 1)
    [print(r) for r in R[:3]]; C = sorted(r["circle"] for r in R)
    print("circle", C[0], C[len(C)//2], C[-1], "over 250:", sum(v > 250 for v in C), "of", len(C)); [print(g, "to the melt house", min(r[g] or 9999 for r in R), sorted(r[g] or 9999 for r in R)[len(R)//2], max(r[g] or 9999 for r in R), "deepest", c.Counter(r[g+"_deepest"] for r in R)) for g in ("flap", "slag")]
    W = ft.fort(); (x, y), h = W.gate["drain"]; z = ft.lev(y); d = depths(W, ft.walk(W, [(x-i, y+j, z) for i in (1, 2, 3) for j in (0, 1)]), W.name); print("fortress drain", d)
