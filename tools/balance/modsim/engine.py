"""Run many builds over many scenarios on all cores, and keep the sums."""
import json
import math
import multiprocessing as mp
import os

import sim

SCENS = ["S1", "S2", "S3", "S4", "S5"]
SWARM = ["S1", "S2", "S3", "S5"]
SKILLS = ["s60", "s90"]
FIELDS = ["n", "pw", "pw2", "clear", "cleared", "kills", "bites", "touched", "down", "shots", "reloads", "dry", "fx_max", "fx_mean", "self_hurt", "big_t"]

_D = {}


def _data(ovr):
    D = _D.get(ovr)
    if D is None:
        if len(_D) > 6:
            _D.clear()
        D = _D[ovr] = sim.load_data(json.loads(ovr) if ovr else None)
    return D


def work(task):
    ovr, frame, slots, mode, seeds, scens, skills = task
    D = _data(ovr)
    out = {}
    for sc in scens:
        for sk in skills:
            a = dict.fromkeys(FIELDS, 0.0)
            for seed in seeds:
                r = sim.Sim(D, frame, slots, mode, sc, sk, seed).run()
                pw = r["big_dps"] if sc == "S4" else r["kills"] / r["busy"]
                a["n"] += 1; a["pw"] += pw; a["pw2"] += pw * pw
                a["clear"] += r["clear_t"]; a["cleared"] += r["cleared"]; a["kills"] += r["kills"]; a["bites"] += r["bites"]
                a["touched"] += r["touched"]; a["down"] += 1.0 if r["downs"] > 0 else 0.0
                a["shots"] += r["shots"]; a["reloads"] += r["reloads"]; a["dry"] += r["dry"]
                a["fx_max"] = max(a["fx_max"], r["fx_max"]); a["fx_mean"] += r["fx_mean"]; a["self_hurt"] += r["self_hurt"]; a["big_t"] += r["big_t"]
            out[(sc, sk)] = a
    return (frame, slots, mode), out


def merge(a, b):
    for k, v in b.items():
        if k not in a:
            a[k] = dict(v)
            continue
        t = a[k]
        for f in FIELDS:
            t[f] = max(t[f], v[f]) if f == "fx_max" else t[f] + v[f]


def workers():
    return max(1, int(os.environ.get("MODSIM_WORKERS", (os.cpu_count() or 4) - 2)))


def run(pool, ovr, builds, seeds, scens=SCENS, skills=SKILLS, res=None):
    """builds = [(frame, slots, mode)]; returns {(frame, slots, mode): {(scen, skill): sums}} (added into res when given)"""
    o = json.dumps(ovr, sort_keys=True) if ovr else ""
    tasks = [(o, f, s, m, seeds, scens, skills) for f, s, m in builds]
    res = {} if res is None else res
    for key, out in pool.imap_unordered(work, tasks, chunksize=max(1, min(16, len(tasks) // (workers() * 4) or 1))):
        merge(res.setdefault(key, {}), out)
    return res


def mean(a, f):
    return a[f] / a["n"] if a["n"] else 0.0


def sd(a):
    n = a["n"]
    if n < 2:
        return 0.0
    m = a["pw"] / n
    return math.sqrt(max(0.0, a["pw2"] / n - m * m) * n / (n - 1))


def pool():
    return mp.Pool(workers())
