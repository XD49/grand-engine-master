"""The automatic rifle: a grid of candidates under DRAFT 2 (draft1.json + draft2.json), on the five old scenarios and the played siege (T1, T1s).

  python run_rifle.py            everything (about 15 minutes on 10 cores); writes out/rifle.pkl and out/rifle_tables.md
  python run_rifle.py --quick    fewer seeds
  python run_rifle.py --tables   only rebuild out/rifle_tables.md from out/rifle.pkl

Stage 1: every rifle candidate x every build of the five mods (0-6 slots, fixed order), S1 seeds, 60% skill.
Stage 2: per candidate the plain rifle, its best builds on the played siege and its strongest builds (x plain), S2 seeds, both skills.
The pistol, the launcher and the axe run every build under the same rules (the limit by kind included), for the comparison.
"""
import itertools
import json
import os
import pickle
import sys
import time

import builds
import engine
import sim

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "out")
OLD = ["S1", "S2", "S3", "S4", "S5"]
SCENS = OLD + ["T1", "T1s"]
FIELDS = ["n", "pw", "kills", "busy", "shots", "reloads", "reload_t", "down", "downs", "hold_t", "taken", "bites", "max_active",
          "carried_gone", "carried_t", "big_kills", "bigs", "left", "end", "big_t", "self_hurt", "fx_max"]
_D = {}


def overrides():
    """draft1 + draft2 + one frame per grid point"""
    ov = json.load(open(os.path.join(HERE, "draft1.json"), encoding="utf-8"))
    sim._merge(ov, json.load(open(os.path.join(HERE, "draft2.json"), encoding="utf-8")))
    base, grid = ov["frames"]["rifle"], ov["rifle_grid"]
    names = []
    for d, r, m, l in itertools.product(grid["damage"], grid["rate"], grid["mag"], grid["reload_s"]):
        f = {k: v for k, v in base.items() if not k.startswith("_")}
        f.update(damage=d, rate=r, mag=m, reload_s=l, pull_s=1.0 / r)
        f["carried"] = base["carried"] if base["carried"] % m == 0 else (base["carried"] // m + 1) * m  # whole magazines: 300 or 315
        name = f"rifle_d{d}_r{r}_m{m}_l{int(round(l * 10))}"
        ov["frames"][name] = f
        names.append(name)
    ov["frames"]["rifle"]["pull_s"] = 1.0 / base["rate"]
    return ov, names


def work(task):
    ovs, frame, slots, seeds, scens, skills = task
    D = _D.get(ovs)
    if D is None:
        D = _D[ovs] = sim.load_data(json.loads(ovs))
    out = {}
    for sc in scens:
        cap = D["scenarios"][sc]["cap_s"]
        for sk in skills:
            a = dict.fromkeys(FIELDS, 0.0)
            for seed in seeds:
                r = sim.Sim(D, frame, slots, "fixed", sc, sk, seed).run()
                a["n"] += 1
                a["pw"] += r["big_dps"] if sc == "S4" else r["kills"] / r["busy"]
                for f in ("kills", "busy", "shots", "reloads", "reload_t", "downs", "taken", "bites", "max_active", "big_kills", "bigs", "left", "big_t", "self_hurt"):
                    a[f] += r[f]
                a["down"] += 1.0 if r["downs"] > 0 else 0.0
                a["hold_t"] += r["first_down"] if r["first_down"] >= 0 else cap
                a["carried_gone"] += 1.0 if r["carried_t"] >= 0 else 0.0
                a["carried_t"] += r["carried_t"] if r["carried_t"] >= 0 else r["clear_t"]
                a["end"] += r["clear_t"]
                a["fx_max"] = max(a["fx_max"], r["fx_max"])
            out[(sc, sk)] = a
    return (frame, slots), out


def run(pool, ovs, bl, seeds, skills, res):
    tasks = [(ovs, f, s, seeds, SCENS, skills) for f, s in bl]
    for key, out in pool.imap_unordered(work, tasks, chunksize=8):
        t = res.setdefault(key, {})
        for k, v in out.items():
            if k not in t:
                t[k] = dict(v)
            else:
                for f in FIELDS:
                    t[k][f] = max(t[k][f], v[f]) if f == "fx_max" else t[k][f] + v[f]
    return res


def m(a, f):
    return a[f] / a["n"] if a["n"] else 0.0


def x_plain(res, key, sc, sk="s60"):
    return m(res[key][(sc, sk)], "pw") / max(1e-9, m(res[(key[0], ())][(sc, sk)], "pw"))


def best_x(res, key, sk="s60"):
    xs = {sc: x_plain(res, key, sc, sk) for sc in OLD}
    sc = max(xs, key=xs.get)
    return xs[sc], sc


def siege_rank(res, key, sk="s60"):
    """the played siege, with and without the breakers: first by how seldom he falls, then how late, then by the harm taken"""
    a, b = res[key][("T1", sk)], res[key][("T1s", sk)]
    return (-round(m(a, "down") + m(b, "down"), 2), round(m(a, "hold_t") + m(b, "hold_t"), 0), -m(a, "taken") - m(b, "taken"))


def main():
    os.makedirs(OUT, exist_ok=True)
    p = os.path.join(OUT, "rifle.pkl")
    if "--tables" in sys.argv:
        got = pickle.load(open(p, "rb"))
        tables(*got)
        return
    quick = "--quick" in sys.argv
    s1, s2 = ([0], [1, 2, 3]) if quick else ([0, 1], list(range(2, 12)))
    ov, names = overrides()
    ovs = json.dumps(ov, sort_keys=True)
    D = sim.load_data(json.loads(ovs))
    t0 = time.time()
    res, picks = {}, {}
    with engine.pool() as pool:
        every = [(f, s) for f in names for s in builds.multisets(D, f, builds.FIVE)]
        run(pool, ovs, every, s1, ["s60"], res)
        print(f"stage 1: {len(every)} builds, {time.time() - t0:.0f} s", flush=True)
        pick = set()
        for f in names:
            keys = [k for k in res if k[0] == f]
            a = sorted(keys, key=lambda k: siege_rank(res, k), reverse=True)[:8]
            b = sorted(keys, key=lambda k: best_x(res, k)[0], reverse=True)[:8]
            picks[f] = set(a) | set(b) | {(f, ())}
            pick |= picks[f]
        pick = sorted(pick)
        run(pool, ovs, pick, s2, ["s60"], res)
        res90 = run(pool, ovs, pick, s2, ["s90"], {})
        for k, v in res90.items():
            res[k].update(v)
        print(f"stage 2: {len(pick)} builds, {time.time() - t0:.0f} s", flush=True)
        ref = {}
        others = [(f, s) for f in ("pistol", "launcher", "axe") for s in builds.multisets(D, f, builds.FIVE)]
        run(pool, ovs, others, s1 + s2, ["s60"], ref)
        print(f"pistol, launcher, axe: {len(others)} builds, {time.time() - t0:.0f} s", flush=True)
    pickle.dump((res, picks, ref, names, len(s1) + len(s2)), open(p, "wb"))
    tables(res, picks, ref, names, len(s1) + len(s2))
    print(f"done in {time.time() - t0:.0f} s; tables in {os.path.join(OUT, 'rifle_tables.md')}")


def spec(D, f):
    F = D["frames"][f]
    return F["damage"], F["rate"], F["mag"], F["reload_s"]


def tables(res, picks, ref, names, full):
    ov, _ = overrides()
    D = sim.load_data(ov)
    L = []
    W = L.append
    T = D["scenarios"]["T1"]
    thaw = lambda t: min(100.0, 100.0 * t / T["thaw_s"])
    solid = lambda k: res[k][("T1", "s60")]["n"] >= full

    W("# Rifle tables (run_rifle.py)\n")
    W(f"Seeds per row: {full}. Skill 60% unless said. T1 = the played siege. T1s = the same without the breakers. Power = kills per busy second.")
    W("Fell % = share of runs in which the player went down at least once. First fall = the mean time of the first fall (210 s when he never fell).\n")

    lay = sim.layout(D, "T1", 0)
    waves = {}
    for t, b in zip(lay["T0"].tolist(), [i in lay["big"] for i in range(lay["n"])]):
        w = waves.setdefault(round(t, 1), [0, 0]); w[1 if b else 0] += 1
    W("## The played siege as the sim runs it (seed 0)\n")
    W("| pulse | at s | thaw % | swarm in the wave | breaker | swarm so far |")
    W("|---|---|---|---|---|---|")
    tot = 0
    for i, t in enumerate(sorted(waves)):
        tot += waves[t][0]
        W(f"| {i + 1} | {t:.0f} | {thaw(t):.0f} | {waves[t][0]} | {'yes' if waves[t][1] else ''} | {tot} |")

    W("\n## Plain rifles\n")
    W("| dmg | rate /s | mag | reload s | shots to kill | trigger held: reload share % | S2 kills/s | S5 kills/s | S5 down % | T1 kills/s | T1 reload share % | T1 fell % | T1 first fall s | (thaw %) | T1s fell % | T1s first fall s | T1 rounds | carried gone at s | breakers killed | 90% skill: T1s fell % | 90%: T1s first fall s |")
    W("|" + "---|" * 20)
    for f in names:
        d, r, mg, rl = spec(D, f)
        k = (f, ())
        a, s5, s2 = res[k][("T1", "s60")], res[k][("S5", "s60")], res[k][("S2", "s60")]
        a9, b = res[k][("T1s", "s90")], res[k][("T1s", "s60")]
        W(f"| {d} | {r} | {mg} | {rl} | {-(-20 // d)} | {100 * rl / (mg / r + rl):.0f} | {m(s2, 'pw'):.2f} | {m(s5, 'pw'):.2f} | {100 * m(s5, 'down'):.0f} | {m(a, 'pw'):.2f} | "
          f"{100 * m(a, 'reload_t') / max(1e-9, m(a, 'busy')):.0f} | {100 * m(a, 'down'):.0f} | {m(a, 'hold_t'):.0f} | {thaw(m(a, 'hold_t')):.0f} | {100 * m(b, 'down'):.0f} | {m(b, 'hold_t'):.0f} | {m(a, 'shots'):.0f} | "
          f"{m(a, 'carried_t'):.0f} | {m(a, 'big_kills'):.1f}/{m(a, 'bigs'):.1f} | {100 * m(a9, 'down'):.0f} | {m(a9, 'hold_t'):.0f} |")

    W("\n## Each rifle: plain and its best 3 builds on the played siege\n")
    W("Best = falls least often over T1 and T1s, then latest, then least harm. x plain = power / the same rifle's plain power. Best x = the build's highest x plain on S1-S5.\n")
    W("| rifle (dmg/rate/mag/reload) | build | T1 kills/s | T1 x plain | T1 reload share % | T1 fell % | T1 first fall s | T1s fell % | T1s first fall s | breakers killed | T1 rounds | kills/round | carried gone at s | S5 x plain | best x (where) |")
    W("|" + "---|" * 15)
    for f in names:
        d, r, mg, rl = spec(D, f)
        keys = [k for k in picks[f] if solid(k) and k[1]]
        top = sorted(keys, key=lambda k: siege_rank(res, k), reverse=True)[:3]
        for k in [(f, ())] + top:
            a, b = res[k][("T1", "s60")], res[k][("T1s", "s60")]
            bx, bs = best_x(res, k)
            W(f"| {d}/{r}/{mg}/{rl} | {builds.name(k[1])} | {m(a, 'pw'):.2f} | {x_plain(res, k, 'T1'):.2f} | {100 * m(a, 'reload_t') / max(1e-9, m(a, 'busy')):.0f} | {100 * m(a, 'down'):.0f} | "
              f"{m(a, 'hold_t'):.0f} | {100 * m(b, 'down'):.0f} | {m(b, 'hold_t'):.0f} | {m(a, 'big_kills'):.1f}/{m(a, 'bigs'):.1f} | {m(a, 'shots'):.0f} | {m(a, 'kills') / max(1.0, m(a, 'shots')):.2f} | {m(a, 'carried_t'):.0f} | "
              f"{x_plain(res, k, 'S5'):.2f} | {bx:.2f} ({bs}) |")

    W("\n## Each rifle: its strongest builds by x plain (S1-S5), and the runaways\n")
    W("| rifle (dmg/rate/mag/reload) | top build | best x (where) | 2nd | x | 3rd | x | builds over x5 (of those run on full seeds) |")
    W("|" + "---|" * 8)
    for f in names:
        d, r, mg, rl = spec(D, f)
        keys = sorted([k for k in picks[f] if solid(k) and k[1]], key=lambda k: best_x(res, k)[0], reverse=True)
        c = [f"{d}/{r}/{mg}/{rl}"]
        for i, k in enumerate(keys[:3]):
            bx, bs = best_x(res, k)
            c += [builds.name(k[1]), f"{bx:.2f} ({bs})" if i == 0 else f"{bx:.2f}"]
        c.append(str(sum(1 for k in keys if best_x(res, k)[0] > 5.0)))
        W("| " + " | ".join(c) + " |")

    W("\n## x plain by scenario: the top build of each damage (rate 10, mag 30, reload 2.0)\n")
    W("| rifle | build | " + " | ".join(SCENS) + " |")
    W("|---|---|" + "---|" * len(SCENS))
    for f in names:
        d, r, mg, rl = spec(D, f)
        if (r, mg, rl) != (10, 30, 2.0):
            continue
        keys = sorted([k for k in picks[f] if solid(k) and k[1]], key=lambda k: best_x(res, k)[0], reverse=True)[:3]
        for k in keys:
            W(f"| dmg {d} | {builds.name(k[1])} | " + " | ".join(f"{x_plain(res, k, sc):.2f}" for sc in SCENS) + " |")

    W("\n## Pistol, launcher, axe under the same rules (limit by kind included)\n")
    W("| frame | build | best x (where) | " + " | ".join(f"{sc} power" for sc in SCENS) + " | T1 fell % | T1 first fall s | T1s fell % | T1s first fall s | T1 shots | T1 breakers killed |")
    W("|---|---|---|" + "---|" * (len(SCENS) + 6))
    for fr in ("pistol", "launcher", "axe"):
        keys = [k for k in ref if k[0] == fr and k[1]]
        byx = sorted(keys, key=lambda k: best_x(ref, k)[0], reverse=True)[:3]
        six = sorted([k for k in keys if len(k[1]) == 6], key=lambda k: best_x(ref, k)[0], reverse=True)[:1]
        bys = sorted(keys, key=lambda k: siege_rank(ref, k), reverse=True)[:3]
        seen = []
        for k in [(fr, ())] + byx + six + bys:
            if k in seen:
                continue
            seen.append(k)
            a, b = ref[k][("T1", "s60")], ref[k][("T1s", "s60")]
            bx, bs = best_x(ref, k)
            W(f"| {fr} | {builds.name(k[1])} | {bx:.2f} ({bs}) | " + " | ".join(f"{m(ref[k][(sc, 's60')], 'pw'):.2f}" for sc in SCENS)
              + f" | {100 * m(a, 'down'):.0f} | {m(a, 'hold_t'):.0f} | {100 * m(b, 'down'):.0f} | {m(b, 'hold_t'):.0f} | {m(a, 'shots'):.0f} | {m(a, 'big_kills'):.1f}/{m(a, 'bigs'):.1f} |")

    W("\n## Plain rifle against the plain pistol (power, each scenario; rate 10, mag 30 and 45, reload 2.0)\n")
    W("| frame | " + " | ".join(SCENS) + " |")
    W("|---|" + "---|" * len(SCENS))
    W("| pistol | " + " | ".join(f"{m(ref[('pistol', ())][(sc, 's60')], 'pw'):.2f}" for sc in SCENS) + " |")
    for f in names:
        d, r, mg, rl = spec(D, f)
        if r == 10 and rl == 2.0:
            W(f"| rifle {d}/{r}/{mg}/{rl} | " + " | ".join(f"{m(res[(f, ())][(sc, 's60')], 'pw'):.2f}" for sc in SCENS) + " |")

    open(os.path.join(OUT, "rifle_tables.md"), "w", encoding="utf-8").write("\n".join(L) + "\n")


if __name__ == "__main__":
    main()
