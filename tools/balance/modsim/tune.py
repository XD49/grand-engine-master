"""The search for DRAFT 1 numbers. Not part of the normal re-run (it takes about 25 minutes). DRAFT 1 (draft1.json) was picked by hand from its steps: see the report.

  python tune.py variants    the rule switches, each on its own, with today's numbers
  python tune.py search      coordinate descent over the five mods' numbers, from today's numbers (plus the rules in START)

The loss is the Lead's target list (targets.py) as one number, plus a small price for every number moved away from today's.
The search runs the full five-mod enumeration (1,008 builds, 5 scenarios) at the 60% skill level on a few seeds per step.
"""
import json
import math
import sys
import time

import builds
import engine
import sim
import targets

SEEDS = [0, 1, 2, 3]
FRAMES = ["pistol", "launcher", "axe"]

# the handles: (mod, number, the ladder of values to try); ratios, in steps big enough to notice
GRID = [
    ("mods", "burst", "blast", [0.20, 0.25, 0.30, 0.35, 0.45, 0.60]),
    ("mods", "burst", "hit", [0.70, 0.80, 0.90, 1.00]),
    ("mods", "bounce", "carry", [0.50, 0.55, 0.65, 0.75]),
    ("mods", "pierce", "cost", [0.10, 0.15, 0.20, 0.30]),
    ("mods", "spread", "dmg", [0.45, 0.50, 0.55, 0.60, 0.65]),
    ("mods", "area", "area", [1.25, 1.35, 1.50]),
    ("mods", "area", "dmg", [0.70, 0.80, 0.85, 0.90]),
    ("frames", "axe", "damage", [20, 25, 30]),
    ("frames", "launcher", "second_per_burst", [1, 2, 3]),
]
START = {"rules": {}}


def evaluate(pool, ovr, D0, bl):
    res = engine.run(pool, ovr, bl, SEEDS, skills=["s60"])
    return targets.measure(res, FRAMES, builds.FIVE, "s60"), res


def loss(m, ovr, D0, verbose=False):
    parts = {}
    # 1. a full six-mod build is 3-4x the bare frame on its best scenario (the axe is judged apart: see the report)
    t1 = 0.0
    for fr in ("pistol", "launcher"):
        x = m[fr]["top_x"]
        if x > 4.0:
            t1 += math.log(x / 4.0) ** 2 * 6
        if x < 3.0:
            t1 += math.log(3.0 / x) ** 2 * 6
    x = m["axe"]["top_x"]  # the axe: its plain swing hits one body and a sweep hits many, so its range is wider by nature
    t1 += math.log(max(1.0, x / 15.0)) ** 2 * 3 + math.log(max(1.0, 3.0 / x)) ** 2 * 3
    parts["budget"] = t1
    # 2. nothing is top-3 on a swarm scenario and on the big enemy
    parts["both"] = 0.5 * sum(len(m[fr]["both"]) for fr in FRAMES)
    # 3. every mod in a top-10 somewhere, 4. none dead, none strictly dominated
    parts["top10"] = 0.4 * sum(1 for fr in FRAMES for mod, sc in m[fr]["in_top10"].items() if not sc)
    parts["dead"] = 0.4 * sum(len(m[fr]["dead"]) for fr in FRAMES)
    parts["dominated"] = 0.2 * sum(len(m[fr]["dominated"]) for fr in FRAMES)
    # 5. the best swarm build still fails the siege some of the time at 60%
    best = min(m[fr]["s5_down"] for fr in FRAMES)
    parts["siege"] = 3.0 * max(0.0, 0.15 - best) + 1.0 * max(0.0, best - 0.85)
    # the price of change
    ch = 0.0
    for sec, mod, num, _ in GRID:
        new = ovr.get(sec, {}).get(mod, {}).get(num)
        old = D0[sec][mod][num]
        if new is not None and new != old:
            ch += 0.05 + (0.3 * abs(math.log(max(new, 0.05) / max(old, 0.05))) if old > 0 else 0.1)
    parts["change"] = ch
    total = sum(parts.values())
    if verbose:
        print("   loss %.3f  " % total + "  ".join(f"{k} {v:.2f}" for k, v in parts.items()))
        for fr in FRAMES:
            f = m[fr]
            print(f"   {fr:8s} top x{f['top_x']:.2f} ({builds.name(f['top_build'][1])} on {f['top_scen']})  six-mod top x{f['full_top_x']:.2f} median x{f['full_median_x']:.2f}"
                  f"  both {[builds.name(k[1]) for k in f['both']]}  no top-10 {[k for k, v in f['in_top10'].items() if not v]}  dead {f['dead']}"
                  f"  dominated {f['dominated']}  siege best {builds.name(f['s5_best'][1])} down {f['s5_down']:.2f} bites {f['s5_bites']:.1f}")
    return total


def main():
    what = sys.argv[1] if len(sys.argv) > 1 else "variants"
    D0 = sim.load_data()
    bl = [(f, s, "fixed") for f in FRAMES for s in builds.multisets(D0, f, builds.FIVE)]
    with engine.pool() as pool:
        if what == "variants":
            for label, ovr in [("as played", {}), ("burst once per shot", {"rules": {"burst_once_per_shot": True}}),
                               ("pellets share hits", {"rules": {"pull_shared_hits": True}}),
                               ("axe sweeps bare", {"rules": {"axe_sweeps_bare": True}}),
                               ("burst once + axe sweeps bare", {"rules": {"burst_once_per_shot": True, "axe_sweeps_bare": True}})]:
                t0 = time.time()
                m, _ = evaluate(pool, ovr, D0, bl)
                print(f"== {label}  ({time.time() - t0:.0f} s)")
                loss(m, ovr, D0, True)
            return
        cur = json.loads(json.dumps(START))
        if len(sys.argv) > 2:
            cur = json.load(open(sys.argv[2]))
        m, _ = evaluate(pool, cur, D0, bl)
        best = loss(m, cur, D0, True)
        for sweep in range(2):
            moved = False
            for sec, mod, num, ladder in GRID:
                now = cur.get(sec, {}).get(mod, {}).get(num, D0[sec][mod][num])
                for v in ladder:
                    if v == now:
                        continue
                    trial = json.loads(json.dumps(cur))
                    trial.setdefault(sec, {}).setdefault(mod, {})[num] = v
                    m, _ = evaluate(pool, trial, D0, bl)
                    print(f"sweep {sweep}  {mod}.{num} {now} -> {v} (best {best:.3f})", flush=True)
                    L = loss(m, trial, D0, True)
                    if L < best - 0.02:
                        best, cur, now, moved = L, trial, v, True
                        loss(m, trial, D0, True)
            print("after sweep", sweep, json.dumps(cur))
            if not moved:
                break
        print("RESULT", json.dumps(cur, indent=1))


if __name__ == "__main__":
    main()
