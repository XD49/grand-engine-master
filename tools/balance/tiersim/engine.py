"""many rows on all cores. A row = (name, kwargs for tiersim.make_cfg, runs)."""
import os
import time
from multiprocessing import Pool

import tiersim

_D = None


def _job(a):
    global _D
    if _D is None:
        _D = tiersim.load()
    name, kw, runs, seed0 = a
    c = tiersim.make_cfg(_D, **kw)
    r = tiersim.run_many(c, range(seed0, seed0 + runs))
    r["name"] = name
    return r


def run_rows(rows, seed0=1000, workers=None):
    """rows: list of (name, kwargs, runs). Returns {name: result}, in order."""
    workers = workers or int(os.environ.get("TIERSIM_WORKERS", max(1, (os.cpu_count() or 4) - 2)))
    t = time.time()
    jobs = [(n, kw, runs, seed0) for n, kw, runs in rows]
    with Pool(workers) as p:
        out = p.map(_job, jobs, chunksize=1)
    res = {r["name"]: r for r in out}
    res["_seconds"] = time.time() - t
    res["_runs"] = sum(r[2] for r in rows)
    return res
