"""BALANCE DRAFT 1: every table of reports/research/balance-tiers-coop-draft-1.md.

    cd tools\\balance\\tiersim
    python run_tiers.py            (about 15 minutes on 10 cores; --quick = a third of the runs)
    python run_tiers.py --tables   (rebuild out\\tables.md from out\\results.json)

Writes out\\results.json and out\\tables.md. TIERSIM_WORKERS=4 limits the cores.
"""
import json
import math
import os
import sys
import time

import engine
import tiersim

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "out")
RUNS = dict(ladder=300, steps=300, armour=300, kit=300, coop=150, stress=300, mixed=300, sens=300)

SENS = [  # (label, key, low, high): x0.8 and x1.2 unless a pair of values is given
    ("swarm health", "swarm_hp", None, None), ("swarm bite", "bite", None, None), ("swarm speed", "speed", None, None),
    ("swarm count", "count", None, None), ("most alive", "max_alive", None, None),
    ("breaker health", "brk_hp", None, None), ("breaker hit", "brk_hit", None, None), ("breakers in the siege (1 / 3)", "brk_count_x", 0.5, 1.5),
    ("gun damage", "p.dmg", None, None), ("gun rate", "p.rate", None, None), ("magazine", "p.mag", 36, 54), ("reload time", "p.reload", None, None),
    ("player health", "p.hp", None, None), ("mods on a crowd (x3 / x5)", "p.mod_x", 3.0, 5.0),
    ("hunt tickets (16 / 24)", "hunt", 16, 24), ("bite tickets (4 / 6)", "bite_tickets", 4, 6),
    ("share of bites that land", "bite_land", None, None), ("dodge chance", "dodge", None, None),
    ("aim (on target 0.48 / 0.72)", "on_target", 0.48, 0.72), ("eye hits (2% / 8%)", "eye", 0.02, 0.08), ("vent share", "vent", None, None),
    ("health regen", "regen_per_s", None, None), ("knock-down time", "down_s", None, None), ("crash time (vent open)", "brk_crash_s", None, None),
    ("wind-up time (vent open)", "brk_wind_s", None, None), ("body shove per hit", "knock_m", None, None), ("chain reach", "chain_m", None, None),
]


def P(D, tier, dg=0, da=0, **kw):
    T = D["tiers"][str(tier)]
    d = {"gun": max(0, min(5, T["gun_step"] + dg)), "armour": max(0, min(3, T["armour_step"] + da))}
    d.update(kw)
    return d


def build_rows(D, q):
    R = {k: max(20, int(v * q)) for k, v in RUNS.items()}
    rows = []
    # A. the ladder: tier x gun step (one behind, on, one ahead) x players
    for t in range(1, 7):
        for dg in (-1, 0, 1):
            for n in (1, 2, 3, 4):
                rows.append(("ladder|%d|%+d|%d" % (t, dg, n), dict(tier=t, players=[P(D, t, dg)] * n), R["ladder"]))
    # A2. solo: every tier x every gun step (armour on step)
    for t in range(1, 7):
        for g in range(0, 6):
            rows.append(("steps|%d|%d" % (t, g), dict(tier=t, players=[{"gun": g, "armour": D["tiers"][str(t)]["armour_step"]}]), R["steps"]))
    # B. armour: tier x armour step (gun on step), solo
    for t in range(1, 7):
        for a in range(0, 4):
            rows.append(("armour|%d|%d" % (t, a), dict(tier=t, players=[{"gun": D["tiers"][str(t)]["gun_step"], "armour": a}]), R["armour"]))
    # C. tier 1 solo: what the kit must be worth; with and without breakers
    for kx in (1.0, 2.0, 3.0, 4.0, 5.0):
        for br in (1, 0):
            rows.append(("kit|%.0f|%d" % (kx, br), dict(tier=1, players=[P(D, 1, mod_x=kx)], over={} if br else {"brk_max": 0}), R["kit"]))
    # D. co-op formulas
    for t in (1, 3):
        for ck in (0.6, 0.8, 1.0, 1.2):
            for bh, bc in ((0.75, 0.0), (0.75, 0.5), (1.0, 0.5), (0.75, 0.75), (1.0, 0.75), (0.75, 1.0)):
                for n in (2, 3, 4):
                    rows.append(("coop|%d|%.1f|%.2f|%.2f|%d" % (t, ck, bh, bc, n),
                                 dict(tier=t, players=[P(D, t)] * n, coop=dict(count_per_extra=ck, breaker_hp_per_extra=bh, breaker_count_per_extra=bc)), R["coop"]))
    for t in (1, 3):  # the chosen formula without the 200 cap
        for n in (2, 3, 4):
            rows.append(("nocap|%d|%d" % (t, n), dict(tier=t, players=[P(D, t)] * n, coop=dict(engine_alive_cap=9999)), R["coop"]))
    # E. stress: one player down and out at 60% of the thaw; one player far from the fire
    for t in (1, 3):
        for n in (2, 3, 4):
            out = [P(D, t, out_at=0.6 * D["siege"]["thaw_s"])] + [P(D, t)] * (n - 1)
            far = [P(D, t, home=False)] + [P(D, t)] * (n - 1)
            rows.append(("stress|%d|%d|down, siege stays at n" % (t, n), dict(tier=t, players=out), R["stress"]))
            rows.append(("stress|%d|%d|down, the waves to come shrink to n-1" % (t, n), dict(tier=t, players=out, over={"rescale_out": True}), R["stress"]))
            rows.append(("stress|%d|%d|far, counted" % (t, n), dict(tier=t, players=far), R["stress"]))
            rows.append(("stress|%d|%d|far, not counted" % (t, n), dict(tier=t, players=far, n_scale=n - 1), R["stress"]))
    # F. mixed strength (player 0 = the guest)
    lo, hi = P(D, 1), P(D, 4)
    rows += [
        ("mixed|T1 siege|tier-1 player alone", dict(tier=1, players=[lo]), R["mixed"]),
        ("mixed|T1 siege|two tier-1 players", dict(tier=1, players=[lo, lo]), R["mixed"]),
        ("mixed|T1 siege|tier-4 guest, no scaling", dict(tier=1, players=[hi, lo]), R["mixed"]),
        ("mixed|T1 siege|tier-4 guest, lend-down (tier-1 loadout)", dict(tier=1, players=[lo, lo]), R["mixed"]),
        ("mixed|T1 siege|tier-4 guest, lend-down gun only (keeps his armour)", dict(tier=1, players=[{"gun": 1, "armour": hi["armour"]}, lo]), R["mixed"]),
        ("mixed|T1 siege|tier-4 player alone", dict(tier=1, players=[hi]), R["mixed"]),
        ("mixed|T4 siege|tier-4 player alone", dict(tier=4, players=[hi]), R["mixed"]),
        ("mixed|T4 siege|two tier-4 players", dict(tier=4, players=[hi, hi]), R["mixed"]),
        ("mixed|T4 siege|tier-1 guest, counted", dict(tier=4, players=[lo, hi]), R["mixed"]),
        ("mixed|T4 siege|tier-1 guest, not counted", dict(tier=4, players=[lo, hi], n_scale=1), R["mixed"]),
        ("mixed|T4 siege|tier-1 guest with a lent tier-4 gun, counted", dict(tier=4, players=[{"gun": hi["gun"], "armour": 0}, hi]), R["mixed"]),
        ("mixed|T4 siege|tier-1 player alone", dict(tier=4, players=[lo]), R["mixed"]),
    ]
    # G. sensitivity: tier 1 and tier 3, solo, on step
    for t in (1, 3):
        rows.append(("sens|%d|base|0" % t, dict(tier=t, players=[P(D, t)]), R["sens"] * 2))
        for label, key, lo_v, hi_v in SENS:
            for side, v in (("lo", lo_v), ("hi", hi_v)):
                ov = {key: v} if v is not None else {key: ("x", 0.8 if side == "lo" else 1.2)}
                rows.append(("sens|%d|%s|%s" % (t, label, side), dict(tier=t, players=[P(D, t)], over=ov), R["sens"]))
    return rows


# ---------------------------------------------------------------- the tables
def pct(x):
    return "%d%%" % round(100 * x)


def mean_p(r, f):
    return sum(p[f] for p in r["players"]) / len(r["players"])


def analytic(D):
    """hits to kill and hits to die, per tier and step: no simulation"""
    S, K = D["sim"], D["skill"]
    out = {}
    for t in range(1, 7):
        T = D["tiers"][str(t)]
        for g in range(0, 6):
            G = D["gun_steps"][str(g)]
            shots = math.ceil(T["swarm_hp"] / G["damage"] - 1e-9)
            per = G["damage"] * (K["vent"] + (1 - K["vent"]) * S["brk_shell"])
            out[("kill", t, g)] = dict(shots=shots, s=shots / G["rate"], vent_s=T["breaker_hp"] / (per * G["rate"]),
                                       vent_hits=math.ceil(T["breaker_hp"] / G["damage"] - 1e-9))
        for a in range(0, 4):
            A = D["armour_steps"][str(a)]
            cut = lambda h: h * (1 - A["armour"] / (A["armour"] + S["armour_k"] * h)) if A["armour"] else h
            out[("die", t, a)] = dict(bite=cut(T["swarm_bite"]), hit=cut(T["breaker_hit"]),
                                      bites=math.ceil(A["health"] / cut(T["swarm_bite"]) - 1e-9), hits=math.ceil(A["health"] / cut(T["breaker_hit"]) - 1e-9))
    return out


def tables(D, R):
    A = analytic(D)
    L = []
    w = L.append
    # ---- T_hits
    w("<!--hits-->")
    w("| Tier | Swarm hp | Gun: behind / on / ahead | Shots to kill a body | Seconds of open vent to kill the breaker | Armour: behind / on / ahead | Bites to die | Breaker hits to die |")
    w("|---|---|---|---|---|---|---|---|")
    for t in range(1, 7):
        T = D["tiers"][str(t)]
        g, a = T["gun_step"], T["armour_step"]
        gs = [max(0, g - 1), g, min(5, g + 1)]
        as_ = [max(0, a - 1), a, min(3, a + 1)]
        w("| %d | %d | %s | %s | %s | %s | %s | %s |" % (
            t, T["swarm_hp"], " / ".join("G%d" % x for x in gs), " / ".join("%d" % A[("kill", t, x)]["shots"] for x in gs),
            " / ".join("%.1f" % A[("kill", t, x)]["vent_s"] for x in gs), " / ".join("A%d" % x for x in as_),
            " / ".join("%d" % A[("die", t, x)]["bites"] for x in as_), " / ".join("%d" % A[("die", t, x)]["hits"] for x in as_)))
    # ---- T_steps: solo hold, tier x gun step
    w("<!--steps-->")
    w("| Tier | G0 pistol | G1 | G2 | G3 | G4 | G5 | expected |")
    w("|---|---|---|---|---|---|---|---|")
    for t in range(1, 7):
        cells = []
        for g in range(0, 6):
            r = R["steps|%d|%d" % (t, g)]
            cells.append("%s (%d)" % (pct(r["hold"]), A[("kill", t, g)]["shots"]))
        w("| %d | %s | G%d |" % (t, " | ".join(cells), D["tiers"][str(t)]["gun_step"]))
    # ---- T_ladder
    w("<!--ladder-->")
    w("| Tier | Gun | Players | Hold | Wiped | Fire out | Kills each | Bites on each, per min | Breaker hits each | Downs each | Reloading | Rounds each | Breakers killed | Breaker time to kill, s | Most alive |")
    w("|---|---|---|---|---|---|---|---|---|---|---|---|---|---|---|")
    for t in range(1, 7):
        for dg, lab in ((-1, "behind"), (0, "on step"), (1, "ahead")):
            for n in (1, 2, 3, 4):
                r = R["ladder|%d|%+d|%d" % (t, dg, n)]
                g = max(0, min(5, D["tiers"][str(t)]["gun_step"] + dg))
                w("| %d | G%d %s | %d | %s | %s | %s | %.0f | %.1f | %.2f | %.2f | %s | %.0f | %s | %.1f | %.0f |" % (
                    t, g, lab, n, pct(r["hold"]), pct(r["wipe"]), pct(r["fire_out"]), mean_p(r, "kills"), mean_p(r, "bites_min"), mean_p(r, "bhits"),
                    mean_p(r, "downs"), pct(mean_p(r, "reload_share")), mean_p(r, "rounds"), pct(r["brk_kill_share"]), r["brk_ttk"], r["peak"]))
    # ---- T_ladder_short: hold only
    w("<!--ladder_short-->")
    w("| Tier | behind: 1 / 2 / 3 / 4 players | on step: 1 / 2 / 3 / 4 | ahead: 1 / 2 / 3 / 4 |")
    w("|---|---|---|---|")
    for t in range(1, 7):
        w("| %d | %s |" % (t, " | ".join(" / ".join(pct(R["ladder|%d|%+d|%d" % (t, dg, n)]["hold"]) for n in (1, 2, 3, 4)) for dg in (-1, 0, 1))))
    # ---- T_armour
    w("<!--armour-->")
    w("| Tier | A0 | A1 | A2 | A3 | expected |")
    w("|---|---|---|---|---|---|")
    for t in range(1, 7):
        w("| %d | %s | A%d |" % (t, " | ".join("%s (%d / %d)" % (pct(R["armour|%d|%d" % (t, a)]["hold"]), A[("die", t, a)]["bites"], A[("die", t, a)]["hits"]) for a in range(4)),
                                D["tiers"][str(t)]["armour_step"]))
    # ---- T_kit
    w("<!--kit-->")
    w("| Kit worth on a crowd | Hold, with breakers | Hold, no breakers | Kills | Breaker hits taken | Breakers killed |")
    w("|---|---|---|---|---|---|")
    for kx in (1, 2, 3, 4, 5):
        a, b = R["kit|%d|1" % kx], R["kit|%d|0" % kx]
        w("| x%d | %s | %s | %.0f | %.2f | %s |" % (kx, pct(a["hold"]), pct(b["hold"]), mean_p(a, "kills"), mean_p(a, "bhits"), pct(a["brk_kill_share"])))
    # ---- T_coop
    w("<!--coop-->")
    w("| Tier | Count per extra player | Breaker hp per extra | Breakers per extra | Hold: 2 / 3 / 4 players | Kills each | Bites each, per min | Breaker hits each | Downs each | Gap to solo |")
    w("|---|---|---|---|---|---|---|---|---|---|")
    score = {}
    for t in (1, 3):
        s = R["ladder|%d|+0|1" % t]
        w("| %d | solo | | | %s | %.0f | %.1f | %.2f | %.2f | |" % (t, pct(s["hold"]), mean_p(s, "kills"), mean_p(s, "bites_min"), mean_p(s, "bhits"), mean_p(s, "downs")))
        for ck in (0.6, 0.8, 1.0, 1.2):
            for bh, bc in ((0.75, 0.0), (0.75, 0.5), (1.0, 0.5), (0.75, 0.75), (1.0, 0.75), (0.75, 1.0)):
                rs = [R["coop|%d|%.1f|%.2f|%.2f|%d" % (t, ck, bh, bc, n)] for n in (2, 3, 4)]
                gap = sum(abs(r["hold"] - s["hold"]) for r in rs) / 3
                score[(ck, bh, bc)] = score.get((ck, bh, bc), 0) + gap / 2
                f = lambda k: " / ".join(("%.0f" if k == "kills" else "%.1f" if k == "bites_min" else "%.2f") % mean_p(r, k) for r in rs)
                w("| %d | +%.1f | +%.2f | +%.2f | %s | %s | %s | %s | %s | %d pts |" % (
                    t, ck, bh, bc, " / ".join(pct(r["hold"]) for r in rs), f("kills"), f("bites_min"), f("bhits"), f("downs"), round(100 * gap)))
    w("<!--coop_best-->")
    w("| Count per extra | Breaker hp per extra | Breakers per extra | Mean gap to solo hold (tiers 1 and 3, 2-4 players) |")
    w("|---|---|---|---|")
    for (ck, bh, bc), v in sorted(score.items(), key=lambda kv: kv[1])[:8]:
        w("| +%.1f | +%.2f | +%.2f | %d pts |" % (ck, bh, bc, round(100 * v)))
    w("<!--nocap-->")
    w("| Tier | Players | Hold with the 200 cap | Hold without | Most alive with / without |")
    w("|---|---|---|---|---|")
    for t in (1, 3):
        for n in (2, 3, 4):
            a, b = R["ladder|%d|+0|%d" % (t, n)], R["nocap|%d|%d" % (t, n)]
            w("| %d | %d | %s | %s | %.0f / %.0f |" % (t, n, pct(a["hold"]), pct(b["hold"]), a["peak"], b["peak"]))
    # ---- T_stress
    w("<!--stress-->")
    w("| Tier | Players | Case | Hold | Wiped | Fire out | Fire left | Kills, the others each | Downs, the others each |")
    w("|---|---|---|---|---|---|---|---|---|")
    for t in (1, 3):
        for n in (2, 3, 4):
            b = R["ladder|%d|+0|%d" % (t, n)]
            w("| %d | %d | all at the fire | %s | %s | %s | %s | %.0f | %.2f |" % (t, n, pct(b["hold"]), pct(b["wipe"]), pct(b["fire_out"]), pct(b["fire_left"]), mean_p(b, "kills"), mean_p(b, "downs")))
            for case in ("down, siege stays at n", "down, the waves to come shrink to n-1", "far, counted", "far, not counted"):
                r = R["stress|%d|%d|%s" % (t, n, case)]
                o = r["players"][1:]
                w("| %d | %d | one %s | %s | %s | %s | %s | %.0f | %.2f |" % (t, n, case, pct(r["hold"]), pct(r["wipe"]), pct(r["fire_out"]), pct(r["fire_left"]),
                                                                           sum(p["kills"] for p in o) / len(o), sum(p["downs"] for p in o) / len(o)))
    # ---- T_mixed
    w("<!--mixed-->")
    w("| Siege | Case | Hold | Guest: share of kills | Guest: downs | Guest: bites per min | Host: kills | Host: downs | Breaker time to kill, s |")
    w("|---|---|---|---|---|---|---|---|---|")
    for k, r in R.items():
        if not k.startswith("mixed|"):
            continue
        _, siege, case = k.split("|")
        ps = r["players"]
        if len(ps) == 1:
            w("| %s | %s | %s | | %.2f | %.1f | %.0f | | %.1f |" % (siege, case, pct(r["hold"]), ps[0]["downs"], ps[0]["bites_min"], ps[0]["kills"], r["brk_ttk"]))
        else:
            tot = max(1e-9, ps[0]["kills"] + ps[1]["kills"])
            w("| %s | %s | %s | %s | %.2f | %.1f | %.0f | %.2f | %.1f |" % (siege, case, pct(r["hold"]), pct(ps[0]["kills"] / tot), ps[0]["downs"], ps[0]["bites_min"],
                                                                         ps[1]["kills"], ps[1]["downs"], r["brk_ttk"]))
    # ---- T_sens
    w("<!--sens-->")
    w("| Number | Tier 1: hold at low / base / high | swing | Tier 3: hold at low / base / high | swing | Biggest swing |")
    w("|---|---|---|---|---|---|")
    rowsS = []
    for label, key, lo_v, hi_v in SENS:
        cells, big = [], 0.0
        for t in (1, 3):
            b = R["sens|%d|base|0" % t]["hold"]
            lo, hi = R["sens|%d|%s|lo" % (t, label)]["hold"], R["sens|%d|%s|hi" % (t, label)]["hold"]
            sw = max(abs(lo - b), abs(hi - b), abs(hi - lo))
            big = max(big, sw)
            cells.append("%s / %s / %s | %d pts" % (pct(lo), pct(b), pct(hi), round(100 * sw)))
        rowsS.append((big, "| %s | %s | %d pts |" % (label, " | ".join(cells), round(100 * big))))
    for _, line in sorted(rowsS, key=lambda x: -x[0]):
        w(line)
    w("<!--end-->")
    return "\n".join(L)


def main():
    os.makedirs(OUT, exist_ok=True)
    D = tiersim.load()
    path = os.path.join(OUT, "results.json")
    if "--tables" not in sys.argv:
        q = 1 / 3 if "--quick" in sys.argv else 1.0
        rows = build_rows(D, q)
        print("%d rows, %d runs" % (len(rows), sum(r[2] for r in rows)), flush=True)
        t = time.time()
        R = engine.run_rows(rows)
        R["_seconds"] = time.time() - t
        with open(path, "w", encoding="utf-8") as f:
            json.dump(R, f, indent=0)
        print("%.0f s for %d runs" % (R["_seconds"], R["_runs"]), flush=True)
    with open(path, encoding="utf-8") as f:
        R = json.load(f)
    with open(os.path.join(OUT, "tables.md"), "w", encoding="utf-8") as f:
        f.write("runs: %d, seconds: %.0f\n\n" % (R["_runs"], R["_seconds"]) + tables(D, R))
    print("tables: out\\tables.md")


if __name__ == "__main__":
    main()
