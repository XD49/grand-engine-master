"""GUN PARTS, DRAFT 1: every named gun, its builds, the homing options, the heat numbers, every layer-1 combination.

  python run_parts.py            everything (a few minutes on 10 cores); writes out/parts.pkl and out/parts_tables.md
  python run_parts.py --quick    a third of the seeds
  python run_parts.py --tables   only rebuild out/parts_tables.md from out/parts.pkl

Scenarios (parts.json): T2 the new siege, K1 pressure (80 alive at all times), C1 clumps, B1 one breaker alone.
Power = swarm kills per second while enemies are on the field. x plain = power / the same gun with no element and no mods (the higher of K1 and C1).
"""
import itertools
import json
import multiprocessing as mp
import os
import pickle
import sys
import time
from collections import Counter

import parts_sim as ps

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "out")
WALL = 6000.0   # assumed: the walls and the fire stand this much gnawing in one siege (about twice what the plain rifle lets through)
SUM = ["n", "pw", "kills", "busy", "shots", "reload_t", "box_t", "trips", "down", "downs", "hold_t", "taken", "self_hurt", "wall", "wall_ok", "held",
       "big_kills", "bigs", "big_ttk", "end", "left", "bursts", "carried"]
STATUS = [("none",), ("heat",), ("cold",), ("oil",), ("oil", "heat"), ("cold", "heat")]
_P = {}


def work(task):
    ovs, sp, scens, skills, seeds = task
    P = _P.get(ovs)
    if P is None:
        P = _P[ovs] = ps.load(overrides=json.loads(ovs) if ovs else None)
    out = {}
    for sc in scens:
        cap = P["scenarios"][sc]["cap_s"]
        for sk in skills:
            a = dict.fromkeys(SUM, 0.0)
            ch = Counter()
            for seed in seeds:
                r = ps.PSim(P, sp, sc, sk, seed).run()
                a["n"] += 1
                a["pw"] += r["kills"] / r["busy"]
                for f in ("kills", "busy", "shots", "reload_t", "box_t", "trips", "downs", "taken", "self_hurt", "wall", "big_kills", "bigs", "big_ttk", "end", "left", "bursts"):
                    a[f] += r[f]
                a["carried"] = r["carried"]
                a["down"] += 1.0 if r["downs"] > 0 else 0.0
                a["hold_t"] += r["first_down"] if r["first_down"] >= 0 else cap
                a["wall_ok"] += 1.0 if r["wall"] < WALL else 0.0
                a["held"] += 1.0 if (r["downs"] == 0 and r["wall"] < WALL) else 0.0
                ch.update(r["chains"])
            a["chains"] = dict(ch)
            out[(sc, sk)] = a
    return (ovs, sp), out


def run(pool, tasks, res):
    for key, out in pool.imap_unordered(work, tasks, chunksize=4):
        t = res.setdefault(key, {})
        for k, v in out.items():
            if k not in t:
                t[k] = v
            else:
                for f in SUM:
                    t[k][f] = v[f] if f == "carried" else t[k][f] + v[f]
                c = Counter(t[k]["chains"]); c.update(v["chains"]); t[k]["chains"] = dict(c)
    return res


def m(a, f):
    return a[f] / a["n"] if a["n"] else 0.0


def builds_for(P, name):
    """every element x every multiset of 0-3 fitting mods on a named gun"""
    out = []
    for st in STATUS:
        base = ps.spec(P, name, status=st)
        fit = [md for md in ps.MODS if ps.mod_fits(base, md)]
        for k in range(P["mod_slots"] + 1):
            for c in itertools.combinations_with_replacement(fit, k):
                out.append(ps.spec(P, name, status=st, mods=c))
    return out


def layer1(P):
    out = []
    for sh, ac, rd in itertools.product(P["shape"], P["action"], P["round"]):
        for gd in ("none", P["homing_pick"][sh]):
            for st in STATUS[:4]:
                out.append((sh, ac, rd, gd, st, ()))
    return out


HOMING_BASES = ["pistol", "rifle", "machine gun", "sniper", "shotgun", "auto shotgun", "launcher", "time bomb", "sky rain", "homing missile"]
GUIDES = ["none", "seek", "weak", "bulky", "lock", "slow"]
HEAT_GUNS = ["pistol", "rifle", "machine gun", "sniper", "shotgun", "auto shotgun", "launcher", "sky rain"]
HEAT_GRID = [(pd, bh) for pd in (1.0, 1.7, 3.4) for bh in (20.0, 35.0, 60.0)]


def main():
    os.makedirs(OUT, exist_ok=True)
    pk = os.path.join(OUT, "parts.pkl")
    if "--tables" in sys.argv:
        tables(pickle.load(open(pk, "rb")))
        return
    quick = "--quick" in sys.argv
    div = 3 if quick else 1
    S_scr = list(range(0, 3 // div + (1 if quick else 0)))          # the screen
    S_full = list(range(10, 10 + 12 // div))                         # the full rows
    P = ps.load()
    t0 = time.time()
    G = {"runs_screen": len(S_scr), "runs_full": len(S_full)}
    workers = int(os.environ.get("MODSIM_WORKERS", max(1, (os.cpu_count() or 4) - 2)))
    with mp.Pool(workers) as pool:
        # 1. the named guns plain, both skills
        plain = [ps.spec(P, nm) for nm in P["named"]]
        res = run(pool, [("", sp, ["T2", "K1", "C1", "B1"], ["s60", "s90"], S_full) for sp in plain], {})
        print(f"plain: {time.time() - t0:.0f} s", flush=True)
        # 2. every build of every named gun: screen
        allb = {nm: builds_for(P, nm) for nm in P["named"]}
        scr = run(pool, [("", sp, ["T2", "K1", "C1"], ["s60"], S_scr) for nm in allb for sp in allb[nm]], {})
        G["n_builds"] = sum(len(v) for v in allb.values())
        print(f"screen: {G['n_builds']} builds, {time.time() - t0:.0f} s", flush=True)
        picks = {}
        for nm in allb:
            p0 = ("", ps.spec(P, nm))
            keys = [("", sp) for sp in allb[nm] if sp[5] or sp[4] != ("none",)]
            a = sorted(keys, key=lambda k: siege_rank(scr, k), reverse=True)[:8]
            b = sorted(keys, key=lambda k: x_plain(scr, k, p0), reverse=True)[:8]
            one = [k for k in keys if len(k[1][4]) == 1]
            c = sorted(one, key=lambda k: siege_rank(scr, k), reverse=True)[:6]
            picks[nm] = list(dict.fromkeys(a + b + c))
        todo = sorted({k[1] for v in picks.values() for k in v})
        run(pool, [("", sp, ["T2", "K1", "C1", "B1"], ["s60"], S_full) for sp in todo], res)
        print(f"best builds: {len(todo)} builds, {time.time() - t0:.0f} s", flush=True)
        # 3. homing options
        hom = [ps.spec(P, nm, guide=gd) for nm in HOMING_BASES for gd in GUIDES]
        hom = [(sp[0], sp[1], sp[2], gd, sp[4], sp[5]) for sp, gd in zip(hom, [gd for nm in HOMING_BASES for gd in GUIDES])]
        hres = run(pool, [("", sp, ["T2", "K1", "C1", "B1"], ["s60", "s90"], S_full) for sp in hom], {})
        print(f"homing: {len(hom)} guns, {time.time() - t0:.0f} s", flush=True)
        # 4. heat numbers
        heat = {}
        tasks = []
        for pd, bh in HEAT_GRID:
            ovs = json.dumps({"status": {"heat": {"per_dmg": pd}}, "status_rules": {"burst_heat": bh}}, sort_keys=True)
            for nm in HEAT_GUNS:
                tasks.append((ovs, ps.spec(P, nm, status=("heat",)), ["T2", "K1", "C1"], ["s60"], S_full[:max(2, len(S_full) // 2)]))
        run(pool, tasks, heat)
        print(f"heat grid: {len(tasks)} rows, {time.time() - t0:.0f} s", flush=True)
        # 5. every layer-1 combination, no mods
        l1 = layer1(P)
        lres = run(pool, [("", sp, ["T2", "K1", "B1"], ["s60"], S_scr) for sp in l1], {})
        print(f"layer 1: {len(l1)} guns, {time.time() - t0:.0f} s", flush=True)
    G["seconds"] = time.time() - t0
    got = dict(G=G, res=res, scr=scr, picks=picks, hres=hres, heat=heat, lres=lres)
    pickle.dump(got, open(pk, "wb"))
    tables(got)
    print(f"done in {time.time() - t0:.0f} s; tables in {os.path.join(OUT, 'parts_tables.md')}")


def pw(res, k, sc, sk="s60"):
    return m(res[k][(sc, sk)], "pw")


def x_plain(res, k, p0, sk="s60"):
    return max(pw(res, k, sc, sk) / max(1e-9, pw(res, p0, sc, sk)) for sc in ("K1", "C1"))


def siege_rank(res, k, sk="s60"):
    a = res[k][("T2", sk)]
    return (round(m(a, "held"), 2), -round(m(a, "down"), 2), round(m(a, "hold_t") / 5.0), -m(a, "wall"))


def bname(sp, P=None, named=None):
    shape, action, rnd, guide, status, mods = sp
    c = Counter(mods)
    ms = " ".join(f"{md}{c[md] if c[md] > 1 else ''}" for md in ps.MODS if c[md])
    st = "+".join(status) if status != ("none",) else ""
    return (st + (" " if st and ms else "") + ms) or "plain"


def gname(sp):
    shape, action, rnd, guide, status, mods = sp
    return f"{shape} / {action} / {rnd}" + (f" / {guide}" if guide != "none" else "")


def tables(got):
    P = ps.load()
    G, res, scr, picks, hres, heat, lres = got["G"], got["res"], got["scr"], got["picks"], got["hres"], got["heat"], got["lres"]
    L = []
    W = L.append
    cap = P["scenarios"]["T2"]["cap_s"]
    W("# Gun parts tables (run_parts.py)\n")
    W(f"Runs per full row: {G['runs_full']}. Runs per screen row: {G['runs_screen']}. Skill 60% unless said. Run time {G['seconds']:.0f} s. Builds screened: {G['n_builds']}.")
    W(f"T2 = the new siege. K1 = pressure (80 alive at all times, 90 s). C1 = clumps of 12. B1 = one breaker alone. Wall limit {WALL:.0f}.\n")

    lay = ps.layout(P, "T2", 10)
    waves = Counter(round(r[2], 1) for r in lay["rows"])
    W("## The siege as the sim runs it (seed 10)\n")
    W("| pulse | at s | swarm in the wave | swarm so far |")
    W("|---|---|---|---|")
    tot = 0
    for i, t in enumerate(sorted(waves)):
        tot += waves[t]
        W(f"| {i + 1} | {t:.0f} | {waves[t]} | {tot} |")
    W(f"\nBreakers at {lay['big'][0][2]:.0f} s and {lay['big'][1][2]:.0f} s.\n")

    W("## The named guns: what the parts make\n")
    W("| gun | parts | damage per piece | pieces | rounds/s | magazine | reload s | carried | opens fire at m (60%) | blast m | paper damage/s, trigger held |")
    W("|" + "---|" * 11)
    for nm in P["named"]:
        sp = ps.spec(P, nm)
        g = ps.make_gun(P, sp)
        s = ps.PSim(P, sp, "B1", "s60", 0)
        per = g["dmg"] * g["n"] * (g["direct_x"] if g["blast_x"] else 1.0)
        dps = per * g["mag"] / (g["mag"] / g["rate"] + g["reload"])
        W(f"| {nm} | {gname(sp)} | {g['dmg']:.0f} | {g['n']} | {g['rate']:.2f} | {g['mag']} | {g['reload']:.1f} | {g['carried']} | {s.eng:.0f} | {g['blast_r']:.1f} | {dps:.0f} |")

    def row(R, k, p0=None, sk="s60"):
        a, kk, c, b = R[k][("T2", sk)], R[k][("K1", sk)], R[k][("C1", sk)], R[k].get(("B1", sk))
        busy = max(1e-9, m(a, "busy"))
        x = f"{x_plain(R, k, p0, sk):.2f}" if p0 else "-"
        ttk = f"{m(b, 'end'):.0f}" if b else "-"
        bk = f"{100 * m(b, 'big_kills'):.0f}" if b else "-"
        return (f"{m(kk, 'pw'):.2f} | {m(c, 'pw'):.2f} | {m(a, 'pw'):.2f} | {x} | {100 * m(a, 'reload_t') / busy:.0f} | {100 * m(a, 'box_t') / busy:.0f} | {100 * m(a, 'held'):.0f} | {100 * m(a, 'down'):.0f} | "
                f"{m(a, 'hold_t'):.0f} | {m(a, 'wall'):.0f} | {m(a, 'left'):.0f} | {m(a, 'shots'):.0f} | {m(a, 'shots') / max(1, a['carried']):.1f} | {m(a, 'big_kills'):.1f} | {ttk} | {bk} | {m(a, 'self_hurt'):.0f}")
    HEAD = ("K1 kills/s | C1 kills/s | T2 kills/s | x plain | T2 reload % | T2 at the box % | T2 held % | T2 fell % | T2 first fall s | T2 wall harm | T2 swarm left | T2 rounds | x carried | T2 breakers killed (of 2) | B1 time s | B1 killed % | own blast harm")
    NC = HEAD.count("|") + 1

    for sk in ("s60", "s90"):
        W(f"\n## Plain named guns, skill {sk[1:]}%\n")
        W("| gun | " + HEAD + " |")
        W("|" + "---|" * (NC + 1))
        for nm in P["named"]:
            W(f"| {nm} | " + row(res, ("", ps.spec(P, nm)), None, sk) + " |")
    ks = [pw(res, ("", ps.spec(P, nm)), "K1") for nm in P["named"]]
    hs = [m(res[("", ps.spec(P, nm))][("T2", "s60")], "hold_t") for nm in P["named"]]
    W(f"\nK1 kills/s: lowest {min(ks):.2f}, highest {max(ks):.2f}, middle of the two {0.5 * (min(ks) + max(ks)):.2f}, spread +-{100 * (max(ks) - min(ks)) / (max(ks) + min(ks)):.0f}%.")
    W(f"T2 first fall: earliest {min(hs):.0f} s, latest {max(hs):.0f} s, spread +-{100 * (max(hs) - min(hs)) / (max(hs) + min(hs)):.0f}%.")

    full = lambda k: k in res and res[k][("T2", "s60")]["n"] >= G["runs_full"]
    W("\n## Each named gun: plain, its best 3 builds on the siege, its best single-element build, its strongest build by x plain\n")
    W("| gun | build | " + HEAD + " |")
    W("|" + "---|" * (NC + 2))
    tops = {}
    for nm in P["named"]:
        p0 = ("", ps.spec(P, nm))
        keys = [k for k in picks[nm] if full(k)]
        best = sorted(keys, key=lambda k: siege_rank(res, k), reverse=True)[:3]
        one = sorted([k for k in keys if len(k[1][4]) == 1], key=lambda k: siege_rank(res, k), reverse=True)[:2]
        strong = sorted(keys, key=lambda k: x_plain(res, k, p0), reverse=True)[:2]
        tops[nm] = list(dict.fromkeys(best + one + strong))
        W(f"| {nm} | plain | " + row(res, p0) + " |")
        for k in tops[nm]:
            W(f"| {nm} | {bname(k[1])} | " + row(res, k, p0) + " |")

    W("\n## Runaways: builds over x4 of their own plain gun (full rows), and the screen count\n")
    W("| gun | build | x plain | K1 kills/s | C1 kills/s | T2 held % |")
    W("|---|---|---|---|---|---|")
    for nm in P["named"]:
        p0 = ("", ps.spec(P, nm))
        for k in sorted([k for k in picks[nm] if full(k)], key=lambda k: x_plain(res, k, p0), reverse=True):
            x = x_plain(res, k, p0)
            if x > 4.0:
                W(f"| {nm} | {bname(k[1])} | {x:.2f} | {pw(res, k, 'K1'):.2f} | {pw(res, k, 'C1'):.2f} | {100 * m(res[k][('T2', 's60')], 'held'):.0f} |")
    W("\n| gun | builds screened | over x4 in the screen | over x3 | strongest in the screen | its x |")
    W("|---|---|---|---|---|---|")
    for nm in P["named"]:
        p0 = ("", ps.spec(P, nm))
        keys = [k for k in scr if k[1][:4] == p0[1][:4]]
        xs = sorted(((x_plain(scr, k, p0), k) for k in keys), reverse=True)
        W(f"| {nm} | {len(keys)} | {sum(1 for x, _ in xs if x > 4)} | {sum(1 for x, _ in xs if x > 3)} | {bname(xs[0][1][1])} | {xs[0][0]:.2f} |")

    W("\n## Parts in the top builds (screen, 60%): how often each mod and element is in a gun's 10 best siege builds and 10 strongest builds\n")
    cols = list(ps.MODS) + ["heat", "cold", "oil", "oil+heat", "cold+heat", "no element"]
    W("| gun | " + " | ".join(cols) + " |")
    W("|---|" + "---|" * len(cols))
    tot = Counter()
    for nm in P["named"]:
        p0 = ("", ps.spec(P, nm))
        keys = [k for k in scr if k[1][:4] == p0[1][:4] and k != p0]
        top = set(sorted(keys, key=lambda k: siege_rank(scr, k), reverse=True)[:10]) | set(sorted(keys, key=lambda k: x_plain(scr, k, p0), reverse=True)[:10])
        c = Counter()
        for k in top:
            for md in set(k[1][5]):
                c[md] += 1
            c["+".join(k[1][4]) if k[1][4] != ("none",) else "no element"] += 1
        tot.update(c)
        W(f"| {nm} | " + " | ".join(f"{c[x]}/{len(top)}" for x in cols) + " |")
    W("| all | " + " | ".join(str(tot[x]) for x in cols) + " |")

    W("\n## Mods and elements one at a time on each named gun (screen rows): x plain on K1 / C1, T2 first fall\n")
    singles = [("none",), ("heat",), ("cold",), ("oil",)]
    W("| gun | " + " | ".join(["spread", "pierce", "bounce", "area", "heat", "cold", "oil", "oil+heat", "cold+heat"]) + " |")
    W("|---|" + "---|" * 9)
    for nm in P["named"]:
        p0 = ("", ps.spec(P, nm))
        cells = []
        for md in ps.MODS:
            k = ("", ps.spec(P, nm, mods=(md,)))
            cells.append(f"{pw(scr, k, 'K1') / pw(scr, p0, 'K1'):.2f} / {pw(scr, k, 'C1') / pw(scr, p0, 'C1'):.2f} / {m(scr[k][('T2', 's60')], 'hold_t'):.0f}" if k in scr else "-")
        for st in STATUS[1:]:
            k = ("", ps.spec(P, nm, status=st))
            cells.append(f"{pw(scr, k, 'K1') / pw(scr, p0, 'K1'):.2f} / {pw(scr, k, 'C1') / pw(scr, p0, 'C1'):.2f} / {m(scr[k][('T2', 's60')], 'hold_t'):.0f}")
        W(f"| {nm} | " + " | ".join(cells) + f" |  (plain first fall {m(scr[p0][('T2', 's60')], 'hold_t'):.0f})")

    W("\n## Heat: heat per point of damage x heat handed on by a burst (no mods, 60%)\n")
    W("x = K1 kills/s against the same gun plain. Chain = bursts set off by one trigger pull, as shares of the pulls that burst anything (K1 + C1 + T2).\n")
    W("| gun | heat per round % | burst hands on % | K1 x plain | C1 x plain | T2 first fall s | bursts per 100 rounds | chain 1 | 2 | 3 | 4-5 | 6-11 | 12+ | mean chain |")
    W("|" + "---|" * 14)
    for nm in HEAT_GUNS:
        p0 = ("", ps.spec(P, nm))
        sp = ps.spec(P, nm, status=("heat",))
        g = ps.make_gun(P, sp)
        for pd, bh in HEAT_GRID:
            ovs = json.dumps({"status": {"heat": {"per_dmg": pd}}, "status_rules": {"burst_heat": bh}}, sort_keys=True)
            a = heat[(ovs, sp)]
            ch = Counter()
            shots = bursts = 0
            for sc in ("T2", "K1", "C1"):
                ch.update(a[(sc, "s60")]["chains"]); shots += a[(sc, "s60")]["shots"]; bursts += a[(sc, "s60")]["bursts"]
            n = max(1, sum(ch.values()))
            sh = lambda lo, hi: 100.0 * sum(v for c, v in ch.items() if lo <= int(c) <= hi) / n
            mean = sum(int(c) * v for c, v in ch.items()) / n
            W(f"| {nm} | {min(999, pd * g['dmg']):.0f} | {bh:.0f} | {pw(heat, (ovs, sp), 'K1') / pw(res, p0, 'K1'):.2f} | {pw(heat, (ovs, sp), 'C1') / pw(res, p0, 'C1'):.2f} | "
              f"{m(a[('T2', 's60')], 'hold_t'):.0f} | {100.0 * bursts / max(1, shots):.0f} | {sh(1, 1):.0f} | {sh(2, 2):.0f} | {sh(3, 3):.0f} | {sh(4, 5):.0f} | {sh(6, 11):.0f} | {sh(12, 99):.0f} | {mean:.1f} |")

    W("\n## Homing: each option on each gun, both skills\n")
    W("K1 kills/s, T2 first fall s, B1 time to kill a breaker s. 'x none' = K1 against the same gun without homing at the same skill.\n")
    W("| gun | option | 60%: K1 | x none | T2 first fall | T2 held % | T2 rounds | B1 s | 90%: K1 | x none | T2 first fall | T2 held % | B1 s | 60% with homing / 90% without (K1) |")
    W("|" + "---|" * 14)
    for nm in HOMING_BASES:
        b = ps.spec(P, nm)
        k0 = ("", (b[0], b[1], b[2], "none", b[4], b[5]))
        for gd in GUIDES:
            k = ("", (b[0], b[1], b[2], gd, b[4], b[5]))
            c = [nm if nm != "homing missile" else "missile (lob/bolt/explosive)", gd]
            for sk in ("s60", "s90"):
                a, bb = hres[k][("T2", sk)], hres[k][("B1", sk)]
                c += [f"{pw(hres, k, 'K1', sk):.2f}", f"{pw(hres, k, 'K1', sk) / pw(hres, k0, 'K1', sk):.2f}", f"{m(a, 'hold_t'):.0f}", f"{100 * m(a, 'held'):.0f}"]
                if sk == "s60":
                    c.append(f"{m(a, 'shots'):.0f}")
                c.append(f"{m(bb, 'end'):.0f}")
            c.append(f"{pw(hres, k, 'K1', 's60') / pw(hres, k0, 'K1', 's90'):.2f}")
            W("| " + " | ".join(c) + " |")

    W("\n## Every layer-1 combination, no mods (screen rows): the 40 strongest and the 25 weakest on K1\n")
    keys = sorted(lres, key=lambda k: pw(lres, k, "K1"), reverse=True)
    W("| rank | gun | element | K1 kills/s | T2 first fall s | T2 held % | T2 wall harm | B1 s | T2 rounds / carried |")
    W("|" + "---|" * 9)
    for i, k in enumerate(keys):
        if i < 40 or i >= len(keys) - 25:
            a = lres[k][("T2", "s60")]
            W(f"| {i + 1} | {gname(k[1])} | {'+'.join(k[1][4])} | {pw(lres, k, 'K1'):.2f} | {m(a, 'hold_t'):.0f} | {100 * m(a, 'held'):.0f} | {m(a, 'wall'):.0f} | {m(lres[k][('B1', 's60')], 'end'):.0f} | {m(a, 'shots') / max(1, a['carried']):.1f} |")
    W("\n## Layer-1 parts: mean and best K1, mean T2 first fall, over every combination that holds the part\n")
    W("| slot | part | guns | mean K1 | best K1 | mean T2 first fall s | best T2 first fall s | mean B1 s | best B1 s | in the top 40 by K1 | in the top 40 by T2 |")
    W("|" + "---|" * 11)
    t40k = set(keys[:40])
    t40t = set(sorted(lres, key=lambda k: siege_rank(lres, k), reverse=True)[:40])
    for slot, idx, names in (("shape", 0, P["shape"]), ("action", 1, P["action"]), ("round", 2, P["round"]), ("guidance", 3, ["none", "slow", "lock"]), ("element", 4, [s[0] for s in STATUS[:4]])):
        for part in names:
            ks_ = [k for k in lres if (k[1][idx][0] if idx == 4 else k[1][idx]) == part]
            kv = [pw(lres, k, "K1") for k in ks_]
            hv = [m(lres[k][("T2", "s60")], "hold_t") for k in ks_]
            bv = [m(lres[k][("B1", "s60")], "end") for k in ks_]
            W(f"| {slot} | {part} | {len(ks_)} | {sum(kv) / len(kv):.2f} | {max(kv):.2f} | {sum(hv) / len(hv):.0f} | {max(hv):.0f} | {sum(bv) / len(bv):.0f} | {min(bv):.0f} | "
              f"{sum(1 for k in ks_ if k in t40k)} | {sum(1 for k in ks_ if k in t40t)} |")

    open(os.path.join(OUT, "parts_tables.md"), "w", encoding="utf-8").write("\n".join(L) + "\n")


if __name__ == "__main__":
    main()
