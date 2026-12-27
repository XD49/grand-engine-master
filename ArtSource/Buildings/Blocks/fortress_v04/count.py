# the counts a coder asked for: python -B count.py <F1 = fortress seed 1, 1 = compound seed 1, 1C / 1D = its crippled / dead state ...>
import sys; import fortress as ft, compound as c, stations as s, states as st; from collections import Counter
def merged(W, EARTH):                                                           # plain cubes only: their open faces, flat, joined into the largest rectangles inside 16 x 16 m chunks
    G = W.G; pl = {}; full = lambda k: k in G and G[k][0] in s.CUBE and G[k][0] in ("Block", "Cast")
    for k, (t, a) in G.items():
        if t not in ("Block", "Cast"): continue
        for d in s.D6:
            q = s.add(k, d)
            if full(q) or EARTH(q): continue
            i = 0 if d[0] else 1 if d[1] else 2; u, v = [j for j in range(3) if j != i]; pl.setdefault((d, k[i], (t, a == 'F'), k[u]//16, k[v]//16), set()).add((k[u], k[v]))
    n = sum(map(len, pl.values())); r = 0
    for P in pl.values():
        while P:
            x, y = min(P); w = 1
            while (x+w, y) in P: w += 1
            h = 1
            while all((x+i, y+h) in P for i in range(w)): h += 1
            P -= {(x+i, y+j) for i in range(w) for j in range(h)}; r += 1
    return n, r
if __name__ == "__main__":
    for q in sys.argv[1:]:
        f_ = q[0] == "F"; W = ft.make(int(q[1:]))[0] if f_ else c.make(int(q.rstrip("CD")))[0]; q[-1] in "CD" and st.age(W, dict(C="CRIPPLED", D="DEAD")[q[-1]]); s.Dug.AIR = W.AIR; s.Dug.EARTH = W.earth if f_ else None; EARTH = W.earth if f_ else lambda k: k[2] < 0 and k not in W.AIR and k not in W.G; C = Counter(t for t, a in W.G.values()); n = len(W.G); F = s.Dug(W.G).run(); T = Counter()
        for f in F: T[f[3]] += len(f[0])-2
        a, b = merged(W, EARTH); cube = C["Block"]+C["Cast"]; oth = sum(v for k, v in T.items() if k not in ("Block", "Cast")); hid = sum(all(s.add(k, d) in W.G and W.G[s.add(k, d)][0] in ("Block", "Cast") for d in s.D6) for k in W.G); wall = sum(1 for x, y, z in W.G if (x, y) in W.E); area = len(W.inside)
        print(f"SEED {q}: blocks {n} | plain cubes {cube} = {cube/n:.0%} | shaped {n-cube} | drawn as now {sum(T.values())} tris, cubes {T['Block']+T['Cast']}, shaped {oth} | cubes flat and joined: {a} faces -> {b} rectangles = {2*b} tris, in all {2*b+oth} | buried on all sides {hid} | outer wall {wall} | inside the wall {area} m2, wall {len(W.E)} m, chunks {len({(x//16, y//16, z//16) for x, y, z in W.G})} | senses {dict(Counter(v[0] for v in W.sense))}"); print("   ", C.most_common(), "\n    tris", T.most_common())
