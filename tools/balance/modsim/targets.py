"""The Lead's targets, measured on an enumeration. Used by the report tables and by the search."""
import engine
from engine import SCENS, SWARM, mean

TOL = 1.03  # two numbers closer than 3% count as equal (run-to-run noise)


def power(res, key, sc, sk):
    return mean(res[key][(sc, sk)], "pw")


def rank_key(res, key, sc, sk):
    """rank inside one scenario: by power; the siege (S5) first by how few got through, since its power tops out"""
    a = res[key][(sc, sk)]
    if sc == "S5":
        return (-round(mean(a, "bites") + 13 * mean(a, "down"), 1), mean(a, "pw"))
    return (mean(a, "pw"), 0)


def ratios(res, frame, sk, mode="fixed"):
    """{slots: {scen: power / bare power}} for one frame"""
    bare = res[(frame, (), mode)]
    out = {}
    for key, v in res.items():
        if key[0] != frame:
            continue
        out[key] = {sc: mean(v[(sc, sk)], "pw") / max(1e-9, mean(bare[(sc, sk)], "pw")) for sc in SCENS}
    return out


def top(res, frame, sc, sk, n=10):
    keys = [k for k in res if k[0] == frame]
    keys.sort(key=lambda k: rank_key(res, k, sc, sk), reverse=True)
    return keys[:n]


def measure(res, frames, mods, sk="s60", slots=6):
    """every target as numbers, per frame"""
    out = {}
    for fr in frames:
        rat = ratios(res, fr, sk)
        keys = list(rat)
        best = {k: max(rat[k].values()) for k in keys}
        full = [k for k in keys if len(k[1]) == slots]
        m = {}
        m["top_x"] = max(best.values())
        m["top_build"] = max(best, key=best.get)
        m["top_scen"] = max(rat[m["top_build"]], key=rat[m["top_build"]].get)
        m["full_top_x"] = max(best[k] for k in full)
        m["full_median_x"] = sorted(best[k] for k in full)[len(full) // 2]
        m["best_x_all"] = sorted(best.values())
        m["scen_top_x"] = {sc: max(rat[k][sc] for k in keys) for sc in SCENS}
        # top-3 on a swarm scenario and on the big enemy
        t4 = set(top(res, fr, "S4", sk, 3))
        both = set()
        for sc in SWARM:
            both |= t4 & set(top(res, fr, sc, sk, 3))
        m["both"] = sorted(both)
        # mods in a top-10
        seen = {}
        for sc in SCENS:
            for k in top(res, fr, sc, sk, 10):
                for mod in set(k[1]):
                    seen.setdefault(mod, set()).add(sc)
        fit = sorted({mod for k in keys for mod in k[1]})
        m["mods"] = fit
        m["in_top10"] = {mod: sorted(seen.get(mod, [])) for mod in fit}
        # the best a mod ever adds: power with it / power of the same build with one copy taken out, best over builds and scenarios
        gain = {mod: (0.0, None, None) for mod in fit}
        for k in keys:
            for mod in set(k[1]):
                less = list(k[1]); less.remove(mod)
                k2 = (fr, tuple(less), k[2])
                if k2 not in rat:
                    continue
                for sc in SCENS:
                    if rat[k2][sc] > 0.02:  # ignore builds that do nothing at all
                        g = rat[k][sc] / rat[k2][sc]
                        if g > gain[mod][0]:
                            gain[mod] = (g, k, sc)
        m["gain"] = gain
        m["dead"] = [mod for mod in fit if gain[mod][0] < TOL]
        # strictly dominated: swapping one copy of A for B is never worse and somewhere better, in every build that holds A
        dom = []
        for a in fit:
            for b in fit:
                if a == b:
                    continue
                never_worse, better, n = True, False, 0
                for k in keys:
                    if a not in k[1]:
                        continue
                    sw = list(k[1]); sw.remove(a); sw.append(b)
                    k2 = (fr, tuple(sorted(sw, key=mods.index)), k[2])
                    if k2 not in rat:
                        continue
                    n += 1
                    for sc in SCENS:
                        x, y = rat[k][sc], rat[k2][sc]
                        if x > y * TOL and x > 0.05:
                            never_worse = False
                            break
                        if y > x * TOL:
                            better = True
                    if not never_worse:
                        break
                if n and never_worse and better:
                    dom.append((a, b))
        m["dominated"] = dom
        # the siege: the build that lets the fewest through
        s5 = top(res, fr, "S5", sk, 1)[0]
        a = res[s5][("S5", sk)]
        m["s5_best"] = s5; m["s5_down"] = mean(a, "down"); m["s5_bites"] = mean(a, "bites")
        out[fr] = m
    return out
