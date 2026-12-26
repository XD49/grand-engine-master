# SYS-LANDMARKS-1: which daughter is in which state, by the Lead's rulings of 26 Dec, on the Level Designer's stored runs (l<seed>.json of density_layers.py).
#   python -B states.py <folder> [folder of lookouts.py]     nothing is written there, only read
import sys, json, glob, os, statistics as st
from collections import Counter
DEAD, CRIP = 6, 6                                                    # the Lead's stand-ins
NAME = {17: "The Cut (1)", 18: "tier 1, second type", 27: "tier 2, first", 28: "tier 2, second", 37: "tier 3, first", 38: "tier 3, second", 47: "tier 4, first", 48: "tier 4, second"}
def states(DD, how):
    for q in DD: q["s"] = None; q["why"] = ""
    for b in {q["kind"] for q in DD}:                                # 1. one of each type is picked to run: The Cut the nearest one, the others one with rail
        K = [q for q in DD if q["kind"] == b]; R = [q for q in K if q["rail"]] or K
        p = min(K, key=lambda q: q["walk"]) if b == 17 else sorted(R, key=lambda q: q["walk"])[{"nearest": 0, "second": min(1, len(R)-1), "farthest": -1}[how]]; p["s"] = "running"; p["why"] = "picked"
    for q in DD:                                                     # 2. every other one without rail is starved, and that is crippled
        if not q["s"] and not q["rail"]: q["s"] = "crippled"; q["why"] = "starved"
    left = sorted((q for q in DD if not q["s"] and q["tier"] <= 2), key=lambda q: q["walk"])      # 3. from home outward: dead, then struck, then running
    for q in left[:DEAD]: q["s"] = "dead"
    n = max(0, CRIP-sum(q["s"] == "crippled" for q in DD))
    for q in left[DEAD:DEAD+n]: q["s"] = "crippled"; q["why"] = "struck"
    for q in DD: q["s"] = q["s"] or "running"
if __name__ == "__main__":
    F = sorted(glob.glob(sys.argv[1]+"/l*.json"), key=lambda f: int(os.path.basename(f)[1:-5])); m = lambda v: f"{min(v):.1f} / {st.median(v):.1f} / {max(v):.1f}" if v else "none"
    print(len(F), "lands. least / middle / most")
    al = [[q for q in json.load(open(f))["all"]] for f in F]; print("daughters of a type on one land:", {NAME[b]: m([sum(q["layer"] == "daughter" and q["kind"] == b for q in A) for A in al]) for b in NAME})
    LOOK = {int(os.path.basename(f)[1:-5]): json.load(open(f)) for f in glob.glob(sys.argv[2]+"/o*.json")} if len(sys.argv) > 2 else {}
    for f, A in zip(F, al):
        K = sorted((q for q in A if q["layer"] == "daughter" and q["kind"] == 17), key=lambda q: q["walk"])
        if not K[0]["rail"]: print("nearest Cut without rail:", os.path.basename(f), round(K[0]["walk"]), "m; the nearest with rail", round(next(q["walk"] for q in K if q["rail"])), "m")
    for how in ("farthest", "nearest", "second"):
        W = {}; C = []; one = Counter(); base = Counter(); first = {b: [] for b in NAME}; old = {b: [] for b in NAME}; near = []; cutrail = 0; bad = 0; stv = []; order = Counter(); n3 = Counter(); types = []; meet = Counter()
        for A in al:
            DD = [q for q in A if q["layer"] == "daughter"]; states(DD, how); c = Counter(q["s"] for q in DD); C.append((c["running"], c["crippled"], c["dead"])); stv.append(sum(q["why"] == "starved" for q in DD))
            for q in DD: W.setdefault(q["s"], []).append(q["walk"]/1000); one[q["why"]] += 1
            for b in NAME:
                first[b].append(min(q["walk"] for q in DD if q["kind"] == b and q["s"] == "running")/1000); old[b].append(min(q["walk"] for q in DD if q["kind"] == b)/1000)
            bad += any(not any(q["kind"] == b and q["s"] == "running" for q in DD) for b in NAME); p = min((q for q in DD if q["kind"] == 17), key=lambda q: q["walk"]); cutrail += not p["rail"]
            for q in sorted(DD, key=lambda q: q["walk"])[:3]: n3[q["s"]] += 1
            order[min(DD, key=lambda q: q["walk"])["kind"]] += 1; types.append(len({q["kind"] for q in DD if q["s"] == "dead"}))
            for b in NAME:
                K = sorted((q for q in DD if q["kind"] == b), key=lambda q: q["walk"]); meet[b, K[0]["s"]] += 1
            for r in A:
                if r["layer"] == "rebel" and r["kind"] == "over a daughter": q = min(DD, key=lambda q: (q["at"][0]-r["at"][0])**2+(q["at"][1]-r["at"][1])**2); base[q["s"]+(" picked" if q["why"] == "picked" else "")] += 1
        print("\n== picked for the other types: the", how, "one with rail"); print("running, crippled, dead:", Counter(C).most_common()); print("lands without a running one of some type:", bad, "| nearest Cut without rail on", cutrail, "lands")
        print("starved per land:", Counter(stv), "sum", sum(stv), "| causes", dict(one)); print("walk from home, km:", {k: m(v) for k, v in W.items()}); print("the three nearest daughters:", dict(n3), "| the nearest of all is of type", dict(order))
        print("first running of each type, km:"); [print("  ", NAME[b], m(first[b]), " nearest of that type in any state", m(old[b])) for b in NAME]
        if how == "nearest":
            all_ = [q for A in al for q in A if q["layer"] == "daughter"]; print("same state as in the Level Designer's own run:", sum(q["s"] == q.get("state") for q in all_), "of", len(all_)); per = lambda f_: {s: (lambda v: f"{sum(v)} in all, {min(v)} / {st.median(v):.0f} / {max(v)}")([sum(q["layer"] == "daughter" and q["s"] == s and f_(q) for q in A) for A in al]) for s in ("running", "crippled", "dead")}
            for t in (1, 2, 3, 4): print("   tier", t, per(lambda q: q["tier"] == t))
            for b in NAME: print("  ", NAME[b], per(lambda q: q["kind"] == b))
            no = [(i, q) for i, A in enumerate(al) for q in A if q["layer"] == "daughter" and not q["rail"]]; M = [(i, q) for i, q in no if q["s"] == "running"]; print("no rail:", len(no), "on", len({i for i, q in no}), "lands | running by the masts:", len(M), "on", len({i for i, q in M}), "lands, by tier", dict(Counter(q["tier"] for i, q in M))); print("lands where a type has no daughter with rail at all:", sum(any(not any(q["layer"] == "daughter" and q["kind"] == b and q["rail"] for q in A) for b in NAME) for A in al)); T2 = [(min([q["walk"] for q in A if q["layer"] == "daughter" and q["tier"] == 2 and q["s"] == "dead"], default=0), min(q["walk"] for q in A if q["layer"] == "daughter" and q["tier"] == 2 and q["s"] == "running")) for A in al]; print("lands with a dead tier 2 daughter:", sum(d > 0 for d, r in T2), "| she lies farther than the first running one of tier 2 on", sum(d > r for d, r in T2))
            print("The Cut, Great Step, Closed Bowl, White Table in this order:", sum(first[17][i] < first[27][i] < first[37][i] < first[47][i] for i in range(len(al))), "| Still Lake after the first Great Step:", sum(first[18][i] > first[27][i] for i in range(len(al))), "| Lone Hill after Closed Bowl:", sum(first[28][i] > first[37][i] for i in range(len(al))))
            w = lambda A, b: [q["walk"]/1000 for q in A if q["layer"] == "daughter" and q["kind"] == b and q["rail"]] or [q["walk"]/1000 for q in A if q["layer"] == "daughter" and q["kind"] == b]; print("tiers 1, 2 and 3 in full order, the most that any choice of tier 2 daughters could give:", sum(all(any(max(first[17][i], min(w(A, 18))) < v < min(first[37][i], first[38][i]) for v in w(A, b)) for b in (27, 28)) for i, A in enumerate(al)))
        up = sum(1 for i in range(len(al)) if min(first[b][i] for b in (27, 28)) < min(first[b][i] for b in (37, 38)) and first[17][i] < min(first[b][i] for b in (27, 28))); print("lands where the first running one of tier 1, 2 and 3 come in this order from home:", up)
        n = range(len(al)); lo = lambda T, i: min(first[b][i] for b in T); hi = lambda T, i: max(first[b][i] for b in T); t1, t2, t3, t4 = (17, 18), (27, 28), (37, 38), (47, 48)
        print("both types counted, lands where every running boss of the lower tier is nearer: 1 before 2:", sum(hi(t1, i) < lo(t2, i) for i in n), "| 2 before 3:", sum(hi(t2, i) < lo(t3, i) for i in n), "| 3 before 4:", sum(hi(t3, i) < lo(t4, i) for i in n), "| 1, 2 and 3 in order:", sum(hi(t1, i) < lo(t2, i) and hi(t2, i) < lo(t3, i) for i in n), "| all four:", sum(hi(t1, i) < lo(t2, i) and hi(t2, i) < lo(t3, i) and hi(t3, i) < lo(t4, i) for i in n))
        print("the nearest one of each type is:", {NAME[b]: {k[1]: v for k, v in meet.items() if k[0] == b} for b in NAME if b < 30})
        print("types among the dead ones:", Counter(types)); print("the Level Designer's bases would now stand over:", dict(base))
        if LOOK and how == "nearest":
            S = {"running": [], "struck": [], "starved": [], "dead": []}; ok = Counter(); same = [0, 0]; dealt = Counter()
            for f, A in zip(F, al):
                DD = [q for q in A if q["layer"] == "daughter"]; l = LOOK[int(os.path.basename(f)[1:-5])]
                for q, o in zip(DD, l): assert q["at"] == o["at"]; q["look"] = o["seen"] >= 30
                for r in A:
                    if r["layer"] == "rebel" and r["kind"] == "over a daughter": q = min(range(len(DD)), key=lambda i: (DD[i]["at"][0]-r["at"][0])**2+(DD[i]["at"][1]-r["at"][1])**2); same[l[q]["seen"] == r["size"]] += 1
                for k in S: S[k].append(sum(q["look"] for q in DD if (q["why"] if q["why"] in ("struck", "starved") else q["s"]) == k))
                a, b = (S["struck"][-1], S["running"][-1])
                for n in (2, 4): dealt[n, a >= n//2 and b >= n//2] += 1
            print("daughters with a height to look down from, per land:", {k: m(v) for k, v in S.items()}, "\nlands where half of 2 and half of 4 bases find a struck one and half a running one:", dict(dealt), "| control, same % seen as in the stored runs:", same[1], "of", sum(same))
