# ART-COMPOUND-1, fourth version: the SAME daughter in three states. RUNNING is what compound.py makes. CRIPPLED and DEAD are the same blocks, aged by rule from the same seed. Plain Python: python -B states.py <seed ...> tests both
# CRIPPLED, as SYS-LANDMARKS-1 has her "struck" by the rebels: the melt house is burnt out and open, with it the casting hall and about half the other stations. The power house, the waking house and the watch house still live. One breach in the wall, every sense near it out, a third of the others too
# DEAD: nothing glows. The stack has broken off, holes in every roof, three breaches, masts down, every sense out, snow on every open floor
import random, math; import compound as cp; from stations import *; from collections import Counter
HEAT = ("Channel", "Grate", "Slot", "Basin")
def age(W, state):
    W.state = state; W.cold = set(); W.out = set(); W.breach = []; W.holes = 0; W.drop = 0
    if state == "RUNNING": return W
    G = W.G; S = W.P["S"]; R = random.Random(f"{state} {W.P['seed']}"); dead = state == "DEAD"; lanes = {(q[0]+i, q[1]+j) for l in W.P["L"] for a, b in W.route[l.A, l.B] for q in (l.cell(a, b),) for i in ran(-1, 1) for j in ran(-1, 1)}|{(x+i, y+j) for _, _, _, (x, y), _ in W.doors for i in ran(-4, 4) for j in ran(-4, 4)}
    rest = [n for n in S if n not in ("MELT", "POWER", "CAST", "WAKE", "WATCH")]; random.Random(f"cold {W.P['seed']}").shuffle(rest); W.coldst = set(S) if dead else ({"MELT", "CAST"}&set(S))|set(rest[:(len(rest)+1)//2]); near = lambda k, n, m=2: S[n][0][0]-m <= k[0] <= S[n][0][2]+m and S[n][0][1]-m <= k[1] <= S[n][0][3]+m
    W.cold = {k for k, (t, a) in G.items() if t in HEAT and (dead or any(near(k, n) for n in W.coldst))}
    if not dead:                                                         # a runner is cold where the house it leads to is cold
        for l in W.P["L"]:
            if l.A in W.coldst or l.B in W.coldst: r = l.rect(); W.cold |= {k for k in G if G[k][0] in HEAT and r[0] <= k[0] <= r[2] and r[1] <= k[1] <= r[3]}
    lit = lambda x, y: not dead and not any(near((x, y), n) for n in W.coldst) and not any(l.rect()[0] <= x <= l.rect()[2]+1 and l.rect()[1] <= y <= l.rect()[3]+1 and (l.A in W.coldst or l.B in W.coldst) for l in W.P["L"])
    W.lamps = [q for q in W.lamps if lit(q[0], q[1])]
    fall = Counter()
    def pull(k):
        if k in G: del G[k]; fall[k[:2]] += 1
    # ---- holes in the roofs: round, a few metres wide, where the frost got in. What stands on the ground stays
    F = reach(G, W.AIR); top = {}
    for x, y, z in G: top[x, y] = max(top.get((x, y), -9), z)
    for n in sorted(W.coldst):
        r = S[n][0]; C = [(x, y) for x in ran(r[0]+2, r[2]-2) for y in ran(r[1]+2, r[3]-2) if top.get((x, y), 0) >= 3 and F.get((x, y, top[x, y]), 0) > 0 and G[(x, y, top[x, y])][0] in ("Half", "Block", "Slope")]
        burnt = n == "MELT" and not dead
        for _ in range(R.randint(2, 4) if dead else 5 if burnt else R.randint(1, 2)):
            if not C: break
            cx, cy = R.choice(C); e = R.uniform(3.4, 5.4) if burnt else R.uniform(2.2, 4.8 if dead else 3.4); W.holes += 1
            for x, y in C:
                if math.hypot(x-cx, y-cy) < e+R.uniform(-.7, .5): [pull((x, y, z)) for z in ran(3, 17) if F.get((x, y, z), 0) > 0]
    if dead:                                                             # the stack has broken off on a slant, as high as half its old height; most of it lies on the melt house's roof and outside
        r = S["MELT"][0]; c = ((r[0]+r[2])//2, (r[1]+r[3])//2); a = R.uniform(0, 6.28)
        for k in [k for k in G if k[2] > 22 and abs(k[0]-c[0]) < 5 and abs(k[1]-c[1]) < 5 and k[2] > 27+((k[0]-c[0])*math.cos(a)+(k[1]-c[1])*math.sin(a))*1.3+R.uniform(-.8, .8)]: del G[k]; W.drop += 1
        d = (round(math.cos(a)), round(math.sin(a))) if abs(math.cos(a)) > .4 and abs(math.sin(a)) > .4 else (round(math.cos(a)), round(math.sin(a)))
        for n in ran(6, 14):                                             # the length that fell on the roof still lies there, on its side
            for i in ran(-1, 1):
                q = (c[0]+d[0]*n+(i if not d[0] else 0), c[1]+d[1]*n+(i if d[0] else 0)); h = next((z for z in range(18, 6, -1) if (*q, z) in G), None)
                for z in (h+1, h+2) if h else ():
                    k = (*q, z)
                    if k not in G and not (n % 5 == 4 and z == h+2): G[k] = ("Cast" if n % 5 == 0 else "Block", 0)
    # ---- the breaches: the wall is down in a ragged V, its blocks lie on both sides, a gap 3 m wide goes through at the bottom
    gates = [q for q, _ in W.gate.values()]; got = []; C = []
    for run in W.line:
        for j in range(14, len(run)-14):
            c = run[j]; t = (run[j+1][0]-c[0], run[j+1][1]-c[1]); s_ = [run[j+b] for b in ran(-9, 9)]
            if any((s_[b+9][0]-c[0], s_[b+9][1]-c[1]) != (t[0]*b, t[1]*b) for b in ran(-9, 9)) or any(abs(c[0]-g[0])+abs(c[1]-g[1]) < 24 for g in gates): continue
            u = (t[1], t[0]); side = [all((c[0]+u[0]*q*g+t[0]*b, c[1]+u[1]*q*g+t[1]*b, 0) not in G for q in ran(1, 5) for b in (-1, 0, 1)) for g in (1, -1)]
            if all(side): C.append((c, t, u))
    random.Random(f"breach {W.P['seed']}").shuffle(C); want = 3 if dead else 1      # the same first breach in both states: a dead daughter was a crippled one before
    for c, t, u in C:
        if len(got) == want: break
        if any(abs(c[0]-q[0])+abs(c[1]-q[1]) < 60 for q in got): continue
        got.append(c); gone = set()
        for b in ran(-9, 9):
            h = max(0, min(9, int((abs(b)-1.5)*1.25+R.uniform(-.6, 1.2)))) if abs(b) > 1 else 0
            for q in ran(-2, 2):
                k = (c[0]+t[0]*b+u[0]*q, c[1]+t[1]*b+u[1]*q)
                if k in W.E or k in W.piers: [G.pop((*k, z), None) and gone.add((*k, z)) for z in range(h, 14)]
        W.sense = [s for s in W.sense if not (abs(s[1]-c[0])+abs(s[2]-c[1]) < 11 and (s[1], s[2], s[3]-1) not in G)]
        for b in ran(-7, 7):
            for q in ran(-4, 4):
                k = (c[0]+t[0]*b+u[0]*q, c[1]+t[1]*b+u[1]*q)
                if abs(b) > 1 and k not in lanes and (*k, 0) not in G and (*k, -1) not in G and R.random() < 1.05-abs(q)*.16-abs(b)*.04: G[(*k, 0)] = ("Rubble", 0); abs(q) < 3 and 2 < abs(b) < 6 and R.random() < .5 and G.__setitem__((*k, 1), ("Rubble", 0))
        W.breach.append((c, u))
    if dead:
        for a, b, z in W.mast[2::2]:                                     # every second mast has snapped
            for k in [k for k in G if k[2] > 7 and abs(k[0]-a) < 4 and abs(k[1]-b) < 2]: del G[k]
        W.mast = W.mast[:1]
        P_ = sorted(k for k in G if G[k][0] == "Pipe" and k[2] > 9 and not any(near(k, n, 3) for n in S)); W.gaps = 0      # the pipe bridge is down in places; its legs still stand
        for _ in range(4):
            if not P_: break
            c = R.choice(P_); W.gaps += 1
            for k in [k for k in P_ if abs(k[0]-c[0])+abs(k[1]-c[1]) < 9]: G.pop(k, None)
            P_ = [k for k in P_ if abs(k[0]-c[0])+abs(k[1]-c[1]) > 30]
    while True:                                                          # the game's own rule again: what now hangs out more than 3 falls too
        F = reach(G, W.AIR); o = [k for k in G if F.get(k, 99) > 3]
        if not o: break
        [pull(k) for k in o]
    for (x, y), n in sorted(fall.items()):                               # what fell lies under its hole, never where he must walk
        z = next((z for z in range(12, -2, -1) if (x, y, z) in G), None)
        if z is None or (x, y) in lanes or z > 8 or G[(x, y, z)][0] not in ("Block", "Cast") or R.random() < .45: W.drop += n; continue
        G[(x, y, z+1)] = ("Rubble", 0)
    W.out = {i for i in range(len(W.sense)) if dead or R.random() < .33 or any(abs(W.sense[i][1]-c[0])+abs(W.sense[i][2]-c[1]) < 45 for c, _ in W.breach) or any(near(W.sense[i][1:3], n, 9) for n in W.coldst)}
    W.lid = [k for k in W.lid if k in G]; return W
def check(W):                                                            # every station and the boss's room are still reached; from a breach too
    bad = []; c, h = W.gate["rail"]; D = cp.walk(W, [(c[0]-4, c[1], 0)])
    for n, (r, _) in W.P["S"].items():
        if not any(cp.in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3] for k in D): bad.append(("NOT REACHED", n))
    if W.room not in D: bad.append(("BOSS ROOM SHUT",))
    for (c, u) in W.breach:
        D = cp.walk(W, [(c[0]+u[0]*q, c[1]+u[1]*q, 0) for q in (-6, 6) if (c[0]+u[0]*q, c[1]+u[1]*q) not in W.inside]); any((c[0]+u[0]*q, c[1]+u[1]*q, 0) in D for q in (-3, 3)) or bad.append(("BREACH BLOCKED", c)); W.through = [n for n, (r, _) in W.P["S"].items() if any(cp.in_(n, r, k) and r[0] < k[0] < r[2] and r[1] < k[1] < r[3] for k in D)]
    F = reach(W.G, W.AIR); any(F.get(k, 99) > 3 for k in W.G) and bad.append(("HANGS",)); return bad
if __name__ == "__main__":
    import sys
    for s in sys.argv[1:] or (1, 2, 3):
        for st in ("CRIPPLED", "DEAD"): W = cp.make(int(s))[0]; n = len(W.G); age(W, st); b = check(W); print(f"seed {s} {st}: blocks {n} -> {len(W.G)}, cold houses {sorted(W.coldst)}, holes {W.holes}, breaches {len(W.breach)}, senses out {len(W.out)} of {len(W.sense)}, lamps {len(W.lamps)}, warm cells left {sum(v[0] in HEAT and v[1] not in ('dark', 'cold') and k not in W.cold for k, v in W.G.items())}, FAULTS {b}", flush=True)
