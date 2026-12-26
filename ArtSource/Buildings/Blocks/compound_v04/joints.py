# THE CONNECTION RULE as data and as a test: any variant of any station fits any other when each one passes this. python -B joints.py
# DOOR      3 wide, 3 high, its sill at z = 0, in the middle of a free strip: outside a wall 1 m thick; inside, 3 m deep and 3 m high of nothing. Anywhere on a side that is allowed, 5 cells or more from a corner (13 at the melt house: its corners are cut)
# WAY END   3 wide, 3 high, floor at z = -1, walls and roof outside that; its first cell touches the door. Turns twice, so no door looks into the next
# YARD END  the same door, a hood 5 wide and 4 deep over it, 3 m clear under it
# HOT END   MAKE-CAST and CAST-MELT only: the bars over the runner lie in the floor on the middle line of the door
# PIPE END  at z = 14, coming down on the station's middle, or up to 6 cells beside it on either axis: there something solid stands 3 to 14 m high, nothing at 14 and 15 over it. Only at the scrap's station, the power house and the melt house
# RAIL END  LOAD only: a strip 5 wide along its front, the rail in the middle at y = 2.5, 5 m clear over it from end to end
import sys; import compound as cp, variants as vr; from stations import *
SIDES = dict(LOAD=(1,)); PIPE = ("LOAD", "BREAK", "POWER", "MELT"); Zp = 14
def check(n, v, tr, guests=()):
    W = World(); w, d = vr.size(n, v); p = W.at(0, 0, w, d, tr); p.name = n; vr.VAR[n][v](p); [vr.guest(g, p, v) for g in guests]; G = W.G; q = (0, 0, (w if tr % 2 == 0 else d)-1, (d if tr % 2 == 0 else w)-1); W.P = dict(S={n: (q, tr)}, box=q); bad = []; doors = 0
    F = reach(G, W.AIR); [G.pop(k) for k in list(G) if F.get(k, 99) > 3]; sides = [(h+tr) % 4 for h in SIDES.get(n, (0, 1, 2, 3))]; mids = []
    i = INSET.get(n, 5)
    for h in sides:
        lo, hi = cp.span(q, h); e = cp.edge(q, h); dx, dy = D2[h]
        for u in ran(lo+i, hi-i):
            doors += 1; at = lambda a, b: (e-(dx+dy)*a, u+b) if dx else (u+b, e-(dx+dy)*a)
            if any((*at(a, b), z) in G for a in (1, 2, 3) for b in (-1, 0, 1) for z in (0, 1, 2)): bad.append(("NOT FREE INSIDE", h, u, [(at(a, b), z) for a in (1, 2, 3) for b in (-1, 0, 1) for z in (0, 1, 2) if (*at(a, b), z) in G][:2]))
            if any((*at(a, b), -1) not in G for a in (0, 1, 2, 3) for b in (-1, 0, 1)): bad.append(("NO FLOOR", h, u))
            mids.append((h, u, at(1, 0)))
    D = cp.walk(W, [(*mids[0][2], 0)]); [bad.append(("NOT JOINED UP INSIDE", h, u)) for h, u, c in mids if (*c, 0) not in D]      # from any door to any other
    near = lambda k: any((k[0]+a, k[1]+b, z) in W.tell[n] for a in ran(-2, 2) for b in ran(-2, 2) for z in ran(k[2]-5, k[2]+2)); any(near(k) for k in D) or bad.append(("THE WORK IS NOT REACHED",))
    old = len(G); fell = 0
    for h in sides:                                                      # a door in the middle and near both ends of each side: how much comes down
        lo, hi = cp.span(q, h)
        for u in (lo+i, (lo+hi)//2, hi-i): U = World(); U.G = dict(G); U.AIR = W.AIR; cp.door(U, W.P["S"], n, h, u); F = reach(U.G, U.AIR); fell = max(fell, sum(F.get(k, 99) > 3 for k in U.G))
    if fell > 12: bad.append(("A DOOR BRINGS DOWN", fell))
    if n in PIPE:
        m = ((q[0]+q[2])//2, (q[1]+q[3])//2); spots = [t for e in ran(-6, 6, 2) for t in ((m[0]+e, m[1]), (m[0], m[1]+e)) if any((*t, z) in G for z in range(3, Zp)) and (*t, Zp) not in G and (*t, Zp+1) not in G]
        if n == "MELT": spots = [1] if any((m[0]+s*12, m[1]+o, z) not in G for s in (-1, 1) for o in ran(-5, 5) for z in (Zp,)) else []
        spots or bad.append(("NO PLACE FOR A PIPE",))
    if n == "LOAD" and tr == 0 and any((x, y, z) in G for x in range(w) for y in (1, 2, 3) for z in range(5)): bad.append(("THE RAIL IS NOT CLEAR",))
    if n == "MELT" and (W.room not in D or any(k not in G for k in W.lid)): bad.append(("THE BOSS'S ROOM",))
    return doors, fell, bad
if __name__ == "__main__":
    N = T = 0
    for n in vr.VAR:
        g = [k for k, (h, f) in GUEST.items() if h == n]
        for v in range(len(vr.VAR[n])):
            for gs in ((), tuple(g)) if g else ((),):
                R = [check(n, v, tr, gs) for tr in range(4)]; N += R[0][0]; B = [b for r in R for b in r[2]]; T += len(B); print(n, "ABC"[v], "with "+gs[0]+"'s work" if gs else "", "size", vr.size(n, v), "door places", R[0][0], "falls at most", max(r[1] for r in R), "FAULTS", len(B), B[:4], flush=True)
    print("door places in all", N, "faults", T)
