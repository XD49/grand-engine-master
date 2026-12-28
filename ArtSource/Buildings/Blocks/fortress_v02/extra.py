# the numbers for the page: python -B extra.py
import fortress as f; from collections import Counter
W = f.fort(); G = W.G; P = {k for k in G if G[k][0] == "Post"}; L = Counter(k[:2] for k in P); print("post blocks", len(P), "of", len(G), "columns", len(L), "mean", round(len(P)/len(L), 1), "longest", max(L.values()), "added under walls", W.extra)
S = f.held(W); solid = dict(W.lid and {k: 1 for k in W.lid}); lid = W.lid; W.lid = set(); F = f.held(W); W.lid = lid; bad = [k for k in G if F.get(k, 99) > 3]; print("the lid of the boss's room", len(lid), "cells; without the exception", len(bad), "blocks would fall")
r = W.name
for n, st in (("the snow at the gate's foot", [(x, y, f.surf(x, y)) for x in (22, 23, 24) for y in range(-14, -4)]), ("just inside the drain", [(66, 38, 15), (66, 39, 15), (65, 38, 15)])):
    D = f.walk(W, st); print(n, {m: min([v for k, v in D.items() if f.in_(m, b, k) and b[0] < k[0] < b[2] and b[1] < k[1] < b[3] and k[2] == W.lev[m]] or [None], key=lambda q: 9e9 if q is None else q) for m, b in r.items()})
U = {k for k in lid if F.get(k, 99) > 3}; n = 0                          # pillars of one block that the ceiling of the boss's room would need, placed greedily
while U: c = max(sorted(lid), key=lambda c: sum(abs(c[0]-k[0])+abs(c[1]-k[1]) <= 3 for k in U)); U -= {k for k in U if abs(c[0]-k[0])+abs(c[1]-k[1]) <= 3}; n += 1
print("pillars more for the boss's room, about", n)
