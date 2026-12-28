# how deep the lowest block of every post goes into the hill, taken at the middle of its cell and at its lower edge
import sys; import fortress as ft, extra as e; W = e.W; G = W.G; low = {}
for (x, y, z), v in G.items():
    if v[0] == "Post": low[x, y] = min(z, low.get((x, y), 999))
f = [(ft.out_(x+.5, y+.5)-z, ft.out_(x+.5, y)-z, (x, y, z)) for (x, y), z in low.items() if (x, y, z-1) not in G]; on = len(low)-len(f)
print("feet", len(f), "standing on another block", on)
for n, i in (("middle", 0), ("lower edge", 1)): q = sorted(a[i] for a in f); print(n, "least %.2f mean %.2f most %.2f" % (q[0], sum(q)/len(q), q[-1]), "under half a metre", sum(a < .5 for a in q), "not in the ground", sum(a <= 0 for a in q))
print(sorted(f)[:6])
