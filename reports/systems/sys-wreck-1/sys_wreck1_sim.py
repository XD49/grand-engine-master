# SYS-WRECK-1: what the finds buy, in seconds, and the Level Designer's two evenings rerun with the items in.
# Uses the head of tools/level/ld_crash3_v5.py unchanged (field, times, planner); only the loss and refill are patched.
import os, io, sys, contextlib
R = os.path.abspath(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", ".."))
p = os.path.join(R, "tools", "level", "ld_crash3_v5.py")
src = open(p, encoding="utf-8").read(); src = src[:src.index("CAREFUL = evening")]
K = 0.104                                   # warmth a second per degree (LoopNight.asset zeroK)
TIN_S, TIN_C = 90.0, 4.0                    # proposal (SYS-FOOD-1 v2): a hot tin eaten at the fire = +4 for 90 s

def seconds(loss, coat, tin, bar=100.0, to=45.0):
    r = loss - K * coat; need = bar - to
    if not tin: return need / r
    a = max(r - K * TIN_C, 0.0) * TIN_S
    return need / max(r - K * TIN_C, 1e-6) if a >= need else TIN_S + (need - a) / r

def world():
    G = {"__file__": p, "__name__": "ld"}
    with contextlib.redirect_stdout(io.StringIO()): exec(compile(src, p, "exec"), G)
    return G

def run(limit, coatC, tins_on, fight=False):
    G = world(); base = G["loss"]; IT = G["IT"]
    for it in IT:                            # the cut items' bags refilled: gloves -> a tin, scarf -> flare, goggles -> matches
        it["note"] = it["note"].replace("gloves", "tins (2)").replace("scarf", "flare (2)").replace("goggles", "matches (2)")
    st = dict(coat=0.0, t0=-99.0)
    G["loss"] = lambda s: max(0.0, base(s) - K * st["coat"] - (K * TIN_C if st["t0"] <= s < st["t0"] + TIN_S else 0.0))
    tab = {}
    def drain(s0, dur):                      # the same integral as the Level Designer's drain, from a 0.1 s table (fast)
        key = (st["coat"], st["t0"])
        if key not in tab:
            c = [0.0]
            for i in range(4000): c.append(c[-1] + G["loss"](i * 0.1) * 0.1)
            tab[key] = c
        c = tab[key]; at = lambda x: (lambda i, f: c[i] + (c[i + 1] - c[i]) * f)(min(int(x * 10), 3999), x * 10 - min(int(x * 10), 3999))
        return at(s0 + dur) - at(s0) if s0 + dur < 400 else 1e9
    G["drain"] = drain
    left = set(range(len(IT))); s, w, at, hp, tins = 0.0, 100.0, "F1", 0.0, 0
    log, wood, got = [], 0, []; openS = 0.0
    while s < 200:
        eat = tins_on and tins > 0 and s >= 37.5
        if eat: st["t0"] = s
        if fight and s >= 60: fight = False; w -= sum(G["loss"](s + i) for i in range(20)); s += 20; openS += 20; log.append((G["hm"](G["gm"](s)), ["PATROL: 20 s in the open"], at, 20, round(w), 0, 0)); 
        b = G["best_outing"](at, s, w, left, limit)
        if b is None: break
        sc, seq, e, dur, wend, hpl, _ = b
        if not seq and sc[0] < 0 and log and log[-1][2] == e: break
        if eat: tins -= 1
        for i in seq:
            left.discard(i); wood += G["WOOD"].get(IT[i]["kind"], 0)
            if IT[i]["kind"] in G["FINDK"]: got.append(IT[i]["note"])
            if IT[i]["kind"] == "body": st["coat"] = coatC
            if "tins" in IT[i]["note"]: tins += 1
        log.append((G["hm"](G["gm"](s)), [IT[i]["note"] for i in seq], e, round(dur), round(wend), round(hpl, 1), "hot tin" if eat else ""))
        s += dur; openS += dur; hp += hpl; at = e
        ref = min((100 - wend) / (G["REFILL"] + K * st["coat"]), 200 - s); w = wend + ref * (G["REFILL"] + K * st["coat"]); s += ref
    return dict(wood=wood, finds=len(got), got=got, hp=hp, at=at, log=log, openS=openS)

if __name__ == "__main__":
    for nm, L in (("21:00", 1.65), ("23:00", 1.90), ("blizzard", 3.0)):
        print(nm, "bare %.1f" % seconds(L, 0, 0), *["| %s %.1f (+%.1f)" % (n, seconds(L, c, t), seconds(L, c, t) - seconds(L, 0, 0))
              for n, c, t in (("coat3", 3, 0), ("coat4", 4, 0), ("coat6", 6, 0), ("tin", 0, 1), ("coat3+tin", 3, 1), ("coat6+tin", 6, 1))])
    from concurrent.futures import ProcessPoolExecutor
    cases = [(who, lim, nm, c, t, f) for who, lim in (("careful", 45.0), ("greedy", -10.0))
             for nm, c, t, f in (("bare", 0, 0, False), ("coat3", 3, 0, False), ("coat6", 6, 0, False), ("coat3+tins", 3, 1, False), ("coat3+tins+patrol", 3, 1, True))]
    with ProcessPoolExecutor(4) as ex:
        fs = [(x, ex.submit(run, x[1], x[3], x[4], x[5])) for x in cases]
        for x, f in fs:
            r = f.result(); print("\n==", x[0], x[2], "| wood", r["wood"], "finds", r["finds"], "hp %.1f" % r["hp"], "open %.0f s" % r["openS"], "ends", r["at"])
            if x[2] not in ("coat3", "coat6"): [print("  ", y) for y in r["log"]]
