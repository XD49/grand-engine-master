"""Read the saved enumerations (out/*.pkl) and write every table of the report into out/tables.md.

  python tables.py
"""
import json
import os
import pickle

import builds
import sim
import targets
from engine import SCENS, mean, sd

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "out")
FRAMES = ["pistol", "launcher", "axe"]
BINS = [0, 0.5, 1.0, 1.5, 2.0, 3.0, 4.0, 6.0, 10.0, 1e9]
BIN_NAMES = ["<0.5", "0.5-1", "1-1.5", "1.5-2", "2-3", "3-4", "4-6", "6-10", ">10"]


def load(label):
    got = pickle.load(open(os.path.join(OUT, label + ".pkl"), "rb"))
    return got


def solid(res, sk="s60"):
    """only the builds that stand on the full number of seeds (staged sets keep the rest on one or two)"""
    top = max(v[("S1", sk)]["n"] for v in res.values() if ("S1", sk) in v)
    return {k: v for k, v in res.items() if ("S1", sk) in v and v[("S1", sk)]["n"] >= top}


def nm(k):
    return builds.name(k[1], k[2] == "seq")


def row(res, k, sc, sk):
    a = res[k][(sc, sk)]
    bare = res[(k[0], (), k[2])][(sc, sk)]
    pw = mean(a, "pw")
    return pw, pw / max(1e-9, mean(bare, "pw")), a


def tops(W, title, res, sk, n=5, frames=FRAMES):
    W(f"\n### {title}\n")
    W("| frame | scenario | rank | build | power | x bare | +- | kills/shot | shots | reloads | bites | down | effects max |")
    W("|---|---|---|---|---|---|---|---|---|---|---|---|---|")
    for fr in frames:
        for sc in SCENS:
            for i, k in enumerate(targets.top(res, fr, sc, sk, n)):
                pw, x, a = row(res, k, sc, sk)
                W(f"| {fr} | {sc} | {i + 1} | {nm(k)} | {pw:.2f} | {x:.2f} | {sd(a):.2f} | {mean(a, 'kills') / max(1, mean(a, 'shots')):.2f} | {mean(a, 'shots'):.0f} | {mean(a, 'reloads'):.1f} | {mean(a, 'bites'):.1f} | {mean(a, 'down'):.2f} | {a['fx_max']:.0f} |")


def bare_table(W, title, res):
    W(f"\n### {title}\n")
    W("| frame | skill | " + " | ".join(f"{sc} power" for sc in SCENS) + " | " + " | ".join(f"{sc} bites" for sc in SCENS) + " | S4 kill s | S1 shots |")
    W("|---|---|" + "---|" * 12)
    for fr in FRAMES:
        for sk in ("s60", "s90"):
            v = res[(fr, (), "fixed")]
            W(f"| {fr} | {sk} | " + " | ".join(f"{mean(v[(sc, sk)], 'pw'):.2f}" for sc in SCENS) + " | " + " | ".join(f"{mean(v[(sc, sk)], 'bites'):.1f}" for sc in SCENS)
              + f" | {mean(v[('S4', sk)], 'big_t'):.0f} | {mean(v[('S1', sk)], 'shots'):.0f} |")


def hist(xs):
    out = [0] * len(BIN_NAMES)
    for x in xs:
        for i in range(len(BIN_NAMES)):
            if BINS[i] <= x < BINS[i + 1]:
                out[i] += 1
                break
    return out


def dist(W, title, sets, sk="s60"):
    W(f"\n### {title}\n")
    W("Count of builds by their best 'x bare' over the five scenarios.\n")
    W("| set | frame | builds | " + " | ".join(BIN_NAMES) + " | median | 90th pct | top |")
    W("|---|---|---|" + "---|" * (len(BIN_NAMES) + 3))
    for label, res, only_full in sets:
        for fr in FRAMES:
            rat = targets.ratios(res, fr, sk, next(k[2] for k in res))
            xs = sorted(max(v.values()) for k, v in rat.items() if (len(k[1]) == 6 if only_full else True))
            if not xs:
                continue
            h = hist(xs)
            W(f"| {label} | {fr} | {len(xs)} | " + " | ".join(str(c) for c in h) + f" | {xs[len(xs) // 2]:.2f} | {xs[int(len(xs) * 0.9)]:.2f} | {xs[-1]:.2f} |")


def target_table(W, title, sets, mods_of):
    W(f"\n### {title}\n")
    W("| set | frame | top x bare (build, scenario) | six-mod top | six-mod median | top-3 on big AND a swarm | mods in no top-10 | dead mods | dominated | best siege build: down share, bites |")
    W("|---|---|---|---|---|---|---|---|---|---|")
    ms = {}
    for label, res in sets:
        m = ms[label] = targets.measure(res, FRAMES, mods_of[label], "s60")
        for fr in FRAMES:
            f = m[fr]
            W(f"| {label} | {fr} | {f['top_x']:.2f} ({nm(f['top_build'])}, {f['top_scen']}) | {f['full_top_x']:.2f} | {f['full_median_x']:.2f} | "
              f"{', '.join(nm(k) for k in f['both']) or '-'} | {', '.join(k for k, v in f['in_top10'].items() if not v) or '-'} | {', '.join(f['dead']) or '-'} | "
              f"{', '.join(a + ' < ' + b for a, b in f['dominated']) or '-'} | {nm(f['s5_best'])}: {f['s5_down']:.2f}, {f['s5_bites']:.1f} |")
    return ms


def gain_table(W, title, m):
    W(f"\n### {title}\n")
    W("Best gain = the most one copy of the mod ever adds (power with it / power of the same build without it), over all builds and scenarios.\n")
    W("| frame | mod | best gain | in build | on | top-10 on |")
    W("|---|---|---|---|---|---|")
    for fr in FRAMES:
        for mod in m[fr]["mods"]:
            g, k, sc = m[fr]["gain"][mod]
            W(f"| {fr} | {mod} | x{g:.2f} | {nm(k) if k else '-'} | {sc or '-'} | {' '.join(m[fr]['in_top10'][mod]) or 'none'} |")


def scen_top(W, title, sets, sk="s60"):
    W(f"\n### {title}\n")
    W("| set | frame | " + " | ".join(SCENS) + " |")
    W("|---|---|" + "---|" * len(SCENS))
    for label, res in sets:
        for fr in FRAMES:
            cells = []
            for sc in SCENS:
                keys = [k for k in res if k[0] == fr]
                k = max(keys, key=lambda k: mean(res[k][(sc, sk)], "pw"))
                cells.append(f"x{row(res, k, sc, sk)[1]:.2f} {nm(k)}")
            W(f"| {label} | {fr} | " + " | ".join(cells) + " |")


def order_matters(W, seq_all, sk="s60"):
    W("\n### Sequence mode: how much the slot order changes one set of mods\n")
    W("For every set of mods with two or more orders: power of its best order / power of its worst order, on the scenario where the set is strongest (stage-1 seeds).\n")
    W("| frame | sets with 2+ orders | median best/worst | 90th pct | sets where order changes power by 1.5x or more | example (best order vs worst order) |")
    W("|---|---|---|---|---|---|")
    for fr in FRAMES:
        groups = {}
        for k in seq_all:
            if k[0] == fr:
                groups.setdefault(tuple(sorted(k[1])), []).append(k)
        rs = []
        for g, ks in groups.items():
            if len(ks) < 2:
                continue
            best = (0, None, None, None)
            for sc in SCENS:
                p = [(mean(seq_all[k][(sc, sk)], "pw"), k) for k in ks]
                hi, lo = max(p), min(p)
                if hi[0] > best[0]:
                    best = (hi[0], hi[0] / max(lo[0], 1e-6), hi[1], lo[1], sc)
            rs.append(best[1:])
        rs.sort(key=lambda r: r[0])
        big = [r for r in rs if r[0] >= 1.5]
        ex = rs[int(len(rs) * 0.9)]
        W(f"| {fr} | {len(rs)} | {rs[len(rs) // 2][0]:.2f} | {ex[0]:.2f} | {len(big)} ({100 * len(big) / len(rs):.0f}%) | {nm(ex[1])} vs {nm(ex[2])} on {ex[3]}: x{ex[0]:.2f} |")


def runaways(W, title, res, sk="s60", limit=4.0, n=12):
    W(f"\n### {title}\n")
    W("| frame | builds over x4 bare | of | worst five (x bare, scenario) |")
    W("|---|---|---|---|")
    for fr in FRAMES:
        rat = targets.ratios(res, fr, sk, next(k[2] for k in res))
        best = {k: max(v.items(), key=lambda t: t[1]) for k, v in rat.items()}
        over = sorted((k for k in best if best[k][1] > limit), key=lambda k: -best[k][1])
        W(f"| {fr} | {len(over)} | {len(best)} | " + "; ".join(f"{nm(k)} x{best[k][1]:.1f} {best[k][0]}" for k in over[:5]) + " |")


def siege_table(W, G):
    W("\n### The siege at three sizes (60% skill unless said)\n")
    W("S5 = 120 swarm in 60 s, S5b = 140, S5c = 180, each with the 300 hp breaker. Down = share of runs where the player's 100 hp ran out at least once.\n")
    W("| set | frame | build | S5 bites / down | S5b bites / down | S5c bites / down | S5c down at 90% skill | S5c kills/shot |")
    W("|---|---|---|---|---|---|---|---|")
    for label, res in G.items():
        for fr in FRAMES:
            keys = sorted((k for k in res if k[0] == fr), key=lambda k: mean(res[k][("S5c", "s60")], "bites"))
            for k in keys[:4] + [(fr, (), "fixed")]:
                c = lambda sc, sk="s60": f"{mean(res[k][(sc, sk)], 'bites'):.1f} / {mean(res[k][(sc, sk)], 'down'):.2f}"
                a = res[k][("S5c", "s60")]
                W(f"| {label} | {fr} | {nm(k)} | {c('S5')} | {c('S5b')} | {c('S5c')} | {mean(res[k][('S5c', 's90')], 'down'):.2f} | {mean(a, 'kills') / max(1, mean(a, 'shots')):.2f} |")


def ammo_table(W, title, res, sk="s60"):
    W(f"\n### {title}\n")
    W("The build with the most kills per shot on each swarm scenario, and what it costs in speed. Stock at the start: 6 magazines of 14 (84 rounds), 8 shells.\n")
    W("| frame | scenario | most kills/shot | build | its x bare | shots | ran dry (s) | bare kills/shot | bare shots |")
    W("|---|---|---|---|---|---|---|---|---|")
    for fr in ("pistol", "launcher"):
        for sc in ("S1", "S2", "S3", "S5"):
            keys = [k for k in res if k[0] == fr]
            kps = lambda k: mean(res[k][(sc, sk)], "kills") / max(1.0, mean(res[k][(sc, sk)], "shots"))
            k = max(keys, key=kps)
            b = (fr, (), k[2])
            W(f"| {fr} | {sc} | {kps(k):.2f} | {nm(k)} | {row(res, k, sc, sk)[1]:.2f} | {mean(res[k][(sc, sk)], 'shots'):.0f} | {mean(res[k][(sc, sk)], 'dry'):.1f} | {kps(b):.2f} | {mean(res[b][(sc, sk)], 'shots'):.0f} |")


def skill_table(W, title, res):
    W(f"\n### {title}\n")
    W("Best 'x bare' per scenario at each skill level, and the bare frame's own gain from skill.\n")
    W("| frame | scenario | bare power 60% | bare power 90% | top x bare 60% | top x bare 90% | same top build? |")
    W("|---|---|---|---|---|---|---|")
    for fr in FRAMES:
        for sc in SCENS:
            ks = [k for k in res if k[0] == fr and (sc, "s90") in res[k]]
            a = max(ks, key=lambda k: mean(res[k][(sc, "s60")], "pw")); b = max(ks, key=lambda k: mean(res[k][(sc, "s90")], "pw"))
            bare = res[(fr, (), a[2])]
            W(f"| {fr} | {sc} | {mean(bare[(sc, 's60')], 'pw'):.2f} | {mean(bare[(sc, 's90')], 'pw'):.2f} | {row(res, a, sc, 's60')[1]:.2f} {nm(a)} | {row(res, b, sc, 's90')[1]:.2f} {nm(b)} | {'yes' if a == b else 'no'} |")


def main():
    D1 = sim.load_data(json.load(open(os.path.join(HERE, "draft1.json"), encoding="utf-8")))
    A = load("asplayed-fixed"); B, _ = load("asplayed-seq"); C = load("draft1-fixed"); E, _ = load("draft1-extended"); G = load("siege")
    Bs, Es = solid(B), solid(E)
    ext_mods = builds.FIVE + [m for m in D1["M"] if m not in builds.FIVE]
    lines = []
    W = lines.append
    W("# Weapon-mod simulator: tables\n")
    W("Made by tables.py from the saved runs. Power = kills per busy second on the swarm scenarios, damage per second on the big enemy (S4). 'x bare' = power / the bare frame's power on the same scenario.")
    W(f"\nBuilds: as-played fixed {len(A)}, as-played sequence {len(B)} ({len(Bs)} on full seeds), DRAFT 1 fixed {len(C)}, DRAFT 1 extended {len(E)} ({len(Es)} on full seeds).")
    W("\n## 1. As played (fixed order)")
    bare_table(W, "Bare frames", A)
    tops(W, "Top five per frame and scenario, 60% skill", A, "s60")
    runaways(W, "Runaways (over x4 bare on some scenario), 60% skill", A)
    mods_of = {"as played": builds.FIVE, "DRAFT 1": builds.FIVE}
    ms = target_table(W, "The targets, before and after", [("as played", A), ("DRAFT 1", C)], mods_of)
    gain_table(W, "What each mod is worth, as played", ms["as played"])
    skill_table(W, "Skill: 60% against 90%, as played", A)
    ammo_table(W, "Ammo, as played", A)
    W("\n## 2. Fixed order against slot sequence (as played numbers)")
    scen_top(W, "Best build per scenario, 60% skill", [("fixed", A), ("sequence", Bs)])
    runaways(W, "Sequence mode runaways (full-seed builds only)", Bs)
    dist(W, "Spread of build power, fixed against sequence", [("fixed, all builds", A, False), ("sequence, all orders (stage-1 seeds)", B, False), ("fixed, six-mod", A, True), ("sequence, six-mod (stage-1 seeds)", B, True)])
    order_matters(W, B)
    tops(W, "Sequence mode: top five per frame and scenario, 60% skill", Bs, "s60")
    W("\n## 3. DRAFT 1 (five mods, fixed order)")
    bare_table(W, "Bare frames, DRAFT 1", C)
    tops(W, "DRAFT 1: top five per frame and scenario, 60% skill", C, "s60")
    runaways(W, "DRAFT 1 runaways", C)
    dist(W, "Spread of build power, before and after", [("as played, all", A, False), ("DRAFT 1, all", C, False), ("as played, six-mod", A, True), ("DRAFT 1, six-mod", C, True)])
    gain_table(W, "What each mod is worth, DRAFT 1", ms["DRAFT 1"])
    skill_table(W, "Skill: 60% against 90%, DRAFT 1", C)
    ammo_table(W, "Ammo, DRAFT 1", C)
    W("\n## 4. DRAFT 1 + the ten candidate mods (fixed order, copies capped)")
    tops(W, "Extended list: top five per frame and scenario, 60% skill (full-seed builds)", Es, "s60")
    runaways(W, "Extended list runaways (full-seed builds)", Es)
    me = targets.measure(Es, FRAMES, ext_mods, "s60")
    gain_table(W, "What each mod is worth, extended list (full-seed builds)", me)
    dist(W, "Spread of build power, extended list (stage-1 seeds)", [("extended, all", E, False), ("extended, six-mod", E, True)])
    siege_table(W, G)
    open(os.path.join(OUT, "tables.md"), "w", encoding="utf-8", newline="\n").write("\n".join(lines) + "\n")
    print("tables:", os.path.join(OUT, "tables.md"), len(lines), "lines")


if __name__ == "__main__":
    main()
