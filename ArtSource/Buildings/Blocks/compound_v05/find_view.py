# where in a compound does a man see the most of two different stations at once: python -B find_view.py <seed>
import sys, math; import compound as c
def views(W, R=62, keep=6, one=None):                                   # one: look for the best sight of this station alone
    G = W.G; at = {}; x0, y0, x1, y1 = W.P["box"]; V_ = []; D = c.walk(W, [(W.gate["rail"][0][0]-4, W.gate["rail"][0][1], 0)])
    for n, r in W.name.items():
        for x in c.ran(r[0]-2, r[2]+2):
            for y in c.ran(r[1]-2, r[3]+2): at[x, y] = n
    P = [k for k in D if k[2] == 0 and k[0] % 4 == 0 and k[1] % 4 == 0 and k[:2] not in at and k[:2] in W.inside and not any((*k[:2], z) in G for z in range(1, 15))]
    for x, y, z in P:
        for w in range(0, 360, 30):
            hit = {}; near = 0
            for a in range(-32, 33, 5):
                for e in range(-10, 31, 5):
                    t, f = math.radians(w+a), math.radians(e); d = (math.cos(t)*math.cos(f), math.sin(t)*math.cos(f), math.sin(f)); q = 1.
                    while q < R:
                        k = (math.floor(x+.5+d[0]*q), math.floor(y+.5+d[1]*q), math.floor(1.7+d[2]*q))
                        if k[2] < 0 or k[2] > 41: break
                        if k in G:
                            n = at.get(k[:2]) if k[2] > 2 or k[:2] in at else None
                            if n and q > 7: hit[n] = hit.get(n, 0)+1
                            near += q < 7; break
                        q += .7
            s = sorted(hit.items(), key=lambda v: -v[1])
            if one: hit.get(one) and V_.append((hit[one]-near*.5, (x, y), w, s[:4])); continue
            if len(s) > 1: V_.append((round(math.sqrt(s[0][1]*s[1][1])+3*len(s)-near*.4, 1), (x, y), w, s[:4]))
    out = []
    for v in sorted(V_, reverse=True):
        if all(abs(v[1][0]-o[1][0])+abs(v[1][1]-o[1][1]) > 14 for o in out): out.append(v)
        if len(out) == keep: break
    return out
if __name__ == "__main__":
    for s in map(int, sys.argv[1:]):
        W = c.make(s)[0]; print("SEED", s, W.P["throws"], W.gate); [print("  ", v) for v in views(W)]; print("  the melt house"); [print("  ", v) for v in views(W, 75, 5, "MELT")]
        for l in W.P["L"]:
            if l.kind == "way": m = max(4, min(l.L-5, round(l.L*(.35+.3*l.R)))); print("   way", l.A, l.B, "last leg", l.L-m, "corner", l.cell(m, l.ub), "door", l.cell(l.L, l.ub), "| first leg", m, l.cell(m, l.ua), l.cell(-1, l.ua))
