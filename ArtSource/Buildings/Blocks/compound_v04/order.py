# ART-COMPOUND-1, fourth version: THE ORDER OF THE STATIONS FROM THE SEED. Plain Python: python -B order.py counts every order the rules allow
# FIXED, because the work needs it: the metal runs MELT > CAST > MAKE, the parts lie beside the joining hall, a joined machine goes straight to the waking house, a woken one to the cold yard. The rail is at LOAD, the main gate at WAKE
# FREE: which of three stations are left out (their work then goes on in the neighbour), what comes first behind the loading yard, where the hot houses hang, where power and watch hang, which ways are open yards
import random, itertools
LEAVE = dict(BREAK="LOAD", STORE="JOIN", COLD="WAKE")                     # left out > the station that does its work
MAY = dict(POWER=("BREAK", "STORE", "JOIN", "MAKE"), WATCH=("BREAK", "STORE", "JOIN", "WAKE", "COLD", "MAKE"))
def trees(out=()):                                                       # every allowed order for one set of left out stations, as a dict child > parent, LOAD the root
    has = [n for n in ("LOAD", "BREAK", "STORE", "JOIN", "WAKE", "COLD", "MAKE", "CAST", "MELT", "POWER", "WATCH") if n not in out]; T = []
    fix = [("JOIN", "WAKE"), ("MAKE", "CAST"), ("CAST", "MELT")]+[("STORE", "JOIN")]*("STORE" in has)+[("WAKE", "COLD")]*("COLD" in has)
    mid = [n for n in ("BREAK", "STORE", "JOIN", "MAKE") if n in has]; E = [e for e in itertools.combinations(mid, 2) if e != ("STORE", "JOIN")]
    for first in mid:                                                    # the loading yard has the rail on three sides, so it has one door
        for k in range(len(mid)):
            for add in itertools.combinations(E, k):
                for p in [m for m in MAY["POWER"] if m in has]:
                    for w in [m for m in MAY["WATCH"] if m in has]:
                        L = fix+[("LOAD", first)]+list(add)+[(p, "POWER"), (w, "WATCH")]
                        if len(L) != len(has)-1: continue
                        N = {}; [(N.setdefault(a, []).append(b), N.setdefault(b, []).append(a)) for a, b in L]; par = {"LOAD": None}; Q = ["LOAD"]
                        for a in Q: [(par.__setitem__(b, a), Q.append(b)) for b in sorted(N.get(a, ())) if b not in par]
                        if len(par) != len(has) or max(map(len, N.values())) > 4 or any(len(N.get(n, ())) > 3 for n in ("WAKE", "BREAK", "MAKE", "COLD")): continue
                        d = {}
                        for s in ("LOAD", "WAKE"):
                            D = {s: 0}; Q2 = [s]
                            for a in Q2: [(D.__setitem__(b, D[a]+1), Q2.append(b)) for b in N[a] if b not in D]
                            d = {n: min(d.get(n, 99), D[n]) for n in D}
                        if all(d[n] < d["MELT"] for n in d if n != "MELT"): T.append(par)       # the heart is the farthest from both gates
    return T
OUTS = [c for k in range(4) for c in itertools.combinations(LEAVE, k)]; ALL = {o: trees(o) for o in OUTS}
def order(seed, again=0):                                                         # the order of one daughter: (left out, [(from, to, kind)] in the order of placing)
    R = random.Random(f"order {seed}"+f" again {again}"*bool(again)); n = R.choice((0, 1, 1, 2, 2, 3)); out = R.choice([o for o in OUTS if len(o) == n]); T = ALL[out]
    first = R.choice(sorted({k for t in T for k, v in t.items() if v == "LOAD"})); hot = R.choice(sorted({t["MAKE"] for t in T if t[first] == "LOAD"})); par = R.choice([t for t in T if t[first] == "LOAD" and t["MAKE"] == hot]); L = []; Q = ["LOAD"]      # first what meets him behind the rail, then where the heat hangs, then the rest: so each of these comes up equally often
    for a in Q:
        for b in [b for b in par if par[b] == a]: Q.append(b); L.append([a, b, None])
    while True:                                                          # open yard or covered way, at least 3 yards and 2 ways; of the two hot links one may be a yard
        for l in L: l[2] = "yard" if R.random() < (.25 if l[1] in ("CAST", "MELT") else .35 if l[1] in ("POWER", "WATCH", "COLD") else .75) else "way"
        k = [l[2] for l in L]; h = [l[2] for l in L if l[1] in ("CAST", "MELT")]
        if k.count("yard") >= 3 and k.count("way") >= 2 and h != ["yard"]*2: return out, [tuple(l) for l in L]
def says(seed):
    out, L = order(seed); return f"seed {seed}: without {', '.join(out) or 'nothing'} | "+", ".join(f"{a}{'=' if k == 'yard' else '-'}{b}" for a, b, k in L)
if __name__ == "__main__":
    [print(o or "all eleven", len(t)) for o, t in ALL.items()]; print("orders in all", sum(map(len, ALL.values()))); [print(says(s)) for s in range(1, 13)]
    S = [(o, tuple(sorted((a, b) for a, b, _ in L))) for o, L in map(order, range(1, 25))]; print("different among seeds 1 to 24:", len(set(S)))
