"""Re-run everything: the enumerations, the csv files, the tables.

  python run_all.py            everything (about 8 minutes on 10 cores)
  python run_all.py --quick    a third of the seeds (about 3 minutes; rougher numbers)
  python run_all.py --only draft1-fixed,draft1-extended    some sets only (the others are read back from out/)

Sets:
  asplayed-fixed     today's five mods, today's numbers, today's fixed order      every build, 12 seeds, both skills
  asplayed-seq       the same in slot-sequence mode, every order that matters      staged (see below)
  draft1-fixed       the five mods with the DRAFT 1 numbers (draft1.json)          every build, 12 seeds, both skills
  draft1-extended    DRAFT 1 + the ten candidate mods, copies capped (EXT_CAPS)    staged
Staged = every build once at the 60% skill (STAGE1 seeds), then the best REFINE_TOP builds per frame and scenario
(and, for the extended list, the same builds with one mod taken out) again on STAGE2 seeds at both skills.
The csv column 'runs' says how many seeds a row stands on.
"""
import csv
import json
import os
import pickle
import sys
import time

import builds
import engine
import sim
import targets
from engine import SCENS, SKILLS, mean, sd

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "out")
REPORTS = os.path.normpath(os.path.join(HERE, "..", "..", "..", "reports", "research"))
FRAMES = ["pistol", "launcher", "axe"]
EXT_CAPS = {"spread": 2, "pierce": 2, "bounce": 2, "burst": 2, "area": 2}  # every candidate mod: 1 copy
SIEGES = ["S5", "S5b", "S5c"]


def all_mods(D):
    return builds.FIVE + [m for m in D["M"] if m not in builds.FIVE]


def staged(pool, ovr, bl, s1, s2, top_n, sub_n, mods):
    res = engine.run(pool, ovr, bl, s1, skills=["s60"])
    pick = set()
    for fr in FRAMES:
        pick |= {k for k in res if k[0] == fr and not k[1]}
        for sc in SCENS:
            best = targets.top(res, fr, sc, "s60", top_n)
            pick |= set(best)
            for k in best[:sub_n]:
                for m in set(k[1]):
                    less = list(k[1]); less.remove(m)
                    k2 = (fr, tuple(less), k[2])
                    if k2 in res:
                        pick.add(k2)
    pick = sorted(pick)
    engine.run(pool, ovr, pick, s2, skills=["s60"], res=res)
    engine.run(pool, ovr, pick, s2, skills=["s90"], res=res)
    return res, set(pick)


def write_csv(path, label, res, compact):
    per = ["power", "x_bare", "bites", "down", "kills_per_shot", "fx_max"] if compact else \
          ["power", "x_bare", "sd", "clear_s", "cleared", "kills", "bites", "reached", "down", "shots", "reloads", "dry_s", "kills_per_shot", "fx_max", "fx_mean", "self_hurt"]
    head = ["set", "mode", "frame", "build", "n_mods", "skill", "runs", "best_x", "best_scen"] + [f"{sc}_{p}" for sc in SCENS for p in per] + ["S4_kill_s"]
    with open(path, "w", newline="", encoding="utf-8") as f:
        w = csv.writer(f)
        w.writerow(head)
        for key in sorted(res, key=lambda k: (FRAMES.index(k[0]), len(k[1]), k[1])):
            fr, slots, mode = key
            bare = res[(fr, (), mode)]
            for sk in SKILLS:
                if (SCENS[0], sk) not in res[key]:
                    continue
                row, xs = [], {}
                for sc in SCENS:
                    a = res[key][(sc, sk)]
                    pw = mean(a, "pw"); x = pw / max(1e-9, mean(bare[(sc, sk)], "pw")); xs[sc] = x
                    v = {"power": pw, "x_bare": x, "sd": sd(a), "clear_s": mean(a, "clear"), "cleared": mean(a, "cleared"), "kills": mean(a, "kills"),
                         "bites": mean(a, "bites"), "reached": mean(a, "touched"), "down": mean(a, "down"), "shots": mean(a, "shots"),
                         "reloads": mean(a, "reloads"), "dry_s": mean(a, "dry"), "kills_per_shot": mean(a, "kills") / max(1.0, mean(a, "shots")),
                         "fx_max": a["fx_max"], "fx_mean": mean(a, "fx_mean"), "self_hurt": mean(a, "self_hurt")}
                    row += [round(v[p], 3) for p in per]
                bs = max(xs, key=xs.get)
                w.writerow([label, mode, fr, builds.name(slots, mode == "seq"), len(slots), sk, int(res[key][("S1", sk)]["n"]), round(xs[bs], 3), bs]
                           + row + [round(mean(res[key][("S4", sk)], "big_t"), 1)])


def main():
    quick = "--quick" in sys.argv
    only = None
    if "--only" in sys.argv:
        only = sys.argv[sys.argv.index("--only") + 1].split(",")
    full = list(range(4 if quick else 12))
    s1, s2 = ([0], [1, 2, 3]) if quick else ([0, 1], [2, 3, 4, 5, 6, 7, 8, 9])
    x1 = [0]
    os.makedirs(OUT, exist_ok=True)
    draft = json.load(open(os.path.join(HERE, "draft1.json"), encoding="utf-8"))
    D0, D1 = sim.load_data(), sim.load_data(draft)
    t00 = time.time()
    with engine.pool() as pool:
        def do(label, fn):
            p = os.path.join(OUT, label + ".pkl")
            if only is not None and label not in only and os.path.exists(p):
                return pickle.load(open(p, "rb"))
            t0 = time.time()
            got = fn()
            pickle.dump(got, open(p, "wb"))
            n = len(got[0]) if isinstance(got, tuple) else len(got)
            print(f"{label}: {n} builds, {time.time() - t0:.0f} s", flush=True)
            return got

        five = lambda D, mode: [(f, s, mode) for f in FRAMES for s in (builds.multisets(D, f, builds.FIVE) if mode == "fixed" else builds.sequences(D, f, builds.FIVE))]
        A = do("asplayed-fixed", lambda: engine.run(pool, None, five(D0, "fixed"), full))
        B = do("asplayed-seq", lambda: staged(pool, None, five(D0, "seq"), s1, s2, 60, 0, builds.FIVE))
        C = do("draft1-fixed", lambda: engine.run(pool, draft, five(D1, "fixed"), full))
        mods = all_mods(D1)
        caps = {m: EXT_CAPS.get(m, 1) for m in mods}
        ext = [(f, s, "fixed") for f in FRAMES for s in builds.multisets(D1, f, mods, caps)]
        E = do("draft1-extended", lambda: staged(pool, draft, ext, x1, s2, 80, 30, mods))

        # the siege at three sizes, for the builds that hold it best
        def siege():
            out = {}
            for label, ovr, res in (("asplayed", None, A), ("draft1", draft, C), ("draft1-extended", draft, E[0])):
                bl = set()
                for fr in FRAMES:
                    bl |= set(targets.top(res, fr, "S5", "s60", 5)) | {(fr, (), "fixed")}
                out[label] = engine.run(pool, ovr, sorted(bl), full, scens=SIEGES)
            return out
        G = do("siege", siege)
    write_csv(os.path.join(REPORTS, "weapon-mods-sim-asplayed-fixed.csv"), "asplayed-fixed", A, False)
    write_csv(os.path.join(REPORTS, "weapon-mods-sim-asplayed-seq.csv"), "asplayed-seq", B[0], True)
    write_csv(os.path.join(REPORTS, "weapon-mods-sim-draft1-fixed.csv"), "draft1-fixed", C, False)
    write_csv(os.path.join(REPORTS, "weapon-mods-sim-draft1-extended.csv"), "draft1-extended", E[0], True)
    import tables
    tables.main()
    print(f"all done in {time.time() - t00:.0f} s; csv files in {REPORTS}; tables in {os.path.join(OUT, 'tables.md')}")


if __name__ == "__main__":
    main()
