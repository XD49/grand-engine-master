"""tiersim: the siege per danger tier, gun step and player count (BALANCE DRAFT 1).

An abstract model, not the game. One run = one siege. Time steps of 0.1 s.
Every body has one number for its place: the distance to its target (a player, or the fire).
It does not touch Unity and does not import modsim. The aim, vent and dodge numbers are copied from
tools/balance/modsim/data.json + draft2.json (skill s60). Every number is in tiers_draft1.json.

    import tiersim
    D = tiersim.load()
    cfg = tiersim.make_cfg(D, tier=1, players=[{"gun": 1, "armour": 0}])
    print(tiersim.run(cfg, seed=1))
"""
import json
import math
import os
import random
from statistics import NormalDist

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
SQ2 = math.sqrt(2.0)


def load(path=None):
    with open(path or os.path.join(HERE, "tiers_draft1.json"), encoding="utf-8") as f:
        return json.load(f)


def make_cfg(D, tier, players, n_scale=None, coop=None, over=None):
    """One flat config. players = list of {"gun": step, "armour": step, "home": bool, "mod_x": x, "out_at": s}.
    n_scale = the player count the siege is scaled for (default: len(players)).
    coop = values that replace D["coop"] ones (count_per_extra, breaker_hp_per_extra, breaker_count_per_extra, engine_alive_cap).
    over = {"key": value} or {"key": ("x", factor)} applied last; "p.key" = every player."""
    T = D["tiers"][str(tier)]
    S = D["sim"]
    C = dict(D["coop"]); C.update(coop or {})
    n = n_scale if n_scale is not None else len(players)
    c = dict(S)
    c.update(D["siege"])
    c.update(D["skill"])
    cx = 1.0 + C["count_per_extra"] * (n - 1)
    c["count"] = T["swarm_count"] * cx
    c["max_alive"] = min(T["swarm_alive"] * cx, C["engine_alive_cap"])
    c["swarm_hp"], c["bite"], c["speed"] = T["swarm_hp"], T["swarm_bite"], T["swarm_speed"]
    c["brk_hp"] = T["breaker_hp"] * (1.0 + C["breaker_hp_per_extra"] * (n - 1))
    c["brk_hit"] = T["breaker_hit"]
    c["brk_count_x"] = 1.0 + C["breaker_count_per_extra"] * (n - 1)
    c["n_scale"], c["count_k"], c["rescale_out"] = n, C["count_per_extra"], False  # rescale_out: the waves still to come shrink when a player is out for good
    c["fire_hp"] = S["fire_hp_t1"] * T["swarm_bite"] / D["tiers"]["1"]["swarm_bite"]  # the fort is built on-tier: it grows with the bite
    c["hunt"], c["bite_tickets"] = D["tickets"]["hunt_per_player"], D["tickets"]["bite_per_player"]
    c["brk_max"] = D["siege"]["breakers_max"] + (int(round(C["breaker_count_per_extra"] * (n - 1))) if C["breaker_count_per_extra"] > 0 else 0)
    pl = []
    for p in players:
        G = D["gun_steps"][str(p.get("gun", 1))]
        A = D["armour_steps"][str(p.get("armour", 0))]
        pl.append(dict(dmg=G["damage"], rate=G["rate"], mag=G["mag"], reload=G["reload_s"], carried=G["carried"],
                       aim_x=G["aim_x"], hp=A["health"], armour=A["armour"], mod_x=p.get("mod_x", S["mod_x"]),
                       home=p.get("home", True), out_at=p.get("out_at", -1.0)))
    c["players"] = pl
    for k, v in (over or {}).items():
        tgt, key = (c, k)
        if k.startswith("p."):  # every player
            for q in pl:
                q[k[2:]] = q[k[2:]] * v[1] if isinstance(v, tuple) else v
            continue
        tgt[key] = tgt[key] * v[1] if isinstance(v, tuple) else v
    return c


def schedule(c):
    """pulse times and wave sizes (the played siege's curve, SwarmSleeper), scaled to 'count' bodies; breaker times"""
    lerp = lambda a, b, u: a + (b - a) * u
    T = c["thaw_s"]
    t, raw = c["pulse_from"] * T, []
    while t <= T + 1e-9:
        x = min(1.0, max(0.0, (t / T - c["pulse_from"]) / (1.0 - c["pulse_from"])))
        raw.append((t, lerp(c["wave"][0], c["wave"][1], x ** c["wave_pow"])))
        t += lerp(c["first_every_s"], c["last_every_s"], x ** c["pulse_pow"])
    tot = sum(w for _, w in raw)
    waves, acc, given = [], 0.0, 0
    for tt, w in raw:
        acc += w * c["count"] / tot
        k = int(round(acc)) - given
        given += k
        waves.append((tt, k))
    brk = [tt for i, (tt, _) in enumerate(raw, 1) if tt / T >= c["breaker_from"] and i % c["breaker_every"] == 0]
    extra = int(round(len(brk) * (c.get("brk_count_x", 1.0) - 1.0)))  # co-op: more breakers, spread over the second half
    if extra < 0:
        brk = brk[:max(0, len(brk) + extra)]
    if extra > 0:
        lo, hi = c["breaker_from"] * T + 10.0, T - 8.0
        brk = sorted(brk + [lo + (hi - lo) * (j + 0.5) / extra for j in range(extra)])
    return waves, brk


class Pl:
    __slots__ = ("i", "hp", "maxhp", "arm", "dmg", "iv", "magsz", "mag", "reload", "carried0", "carried", "home", "modx",
                 "PH", "PHB", "up", "busy", "next", "kd", "last_hurt", "downs", "bites", "bhits", "taken", "kills", "rounds",
                 "reload_s", "up_s", "out_at", "out", "down_t", "rev_by", "reviving", "restocks", "OFF", "dives")


def run(c, seed):
    rng = random.Random(seed)
    R = rng.random
    dt, T = c["dt"], c["thaw_s"]
    end = T + c["escape_s"]
    waves, brk_t = schedule(c)
    N = sum(k for _, k in waves)
    hp = np.zeros(N); d = np.full(N, 99.0); alive = np.zeros(N, dtype=bool); role = np.full(N, -1, dtype=np.int64); bn = np.zeros(N)
    sig0 = (c["ref_half_m"] / c["ref_m"]) / NormalDist().inv_cdf((1.0 + c["on_target"]) / 2.0)
    P = []
    npl = len(c["players"])
    for i, q in enumerate(c["players"]):
        p = Pl(); p.i = i
        p.hp = p.maxhp = float(q["hp"]); p.arm = q["armour"]; p.dmg = q["dmg"]; p.iv = 1.0 / q["rate"]
        p.magsz = p.mag = q["mag"]; p.reload = q["reload"]; p.carried0 = p.carried = q["carried"]; p.home = q["home"]; p.modx = q["mod_x"]
        sg = sig0 * q["aim_x"]
        p.PH = [math.erf(c["ref_half_m"] / (max(k * 0.5, 0.5) * sg) / SQ2) for k in range(200)]
        p.PHB = [math.erf(1.0 / (max(k * 0.5, 0.5) * sg) / SQ2) for k in range(200)]  # the breaker's body is 2 m wide
        p.up = True; p.busy = 0.0; p.next = 0.0; p.kd = -1.0; p.last_hurt = -99.0
        p.downs = p.bites = p.bhits = p.kills = p.rounds = p.restocks = p.dives = 0
        p.taken = p.reload_s = p.up_s = 0.0
        p.out_at = q["out_at"]; p.out = False; p.down_t = 0.0; p.rev_by = -1; p.reviving = None
        P.append(p)
    for p in P:  # how far a body is for this player, by the body's target: own hunters 0, the fire and home mates' hunters +side_m, else out of sight
        off = np.full(npl + 1, 1e6)
        off[p.i + 1] = 0.0
        if p.home:
            off[0] = c["side_m"]
            for q in P:
                if q.home and q is not p:
                    off[q.i + 1] = c["side_m"]
        p.OFF = off
    solo = npl == 1
    contact, speed, bite, bite_s, land = c["contact_m"], c["speed"], c["bite"], c["bite_s"], c["bite_land"]
    hunt, btix = c["hunt"], c["bite_tickets"]
    eye, knock, open_m = c["eye"], c["knock_m"], c["open_range_m"]
    fire = fire0 = c["fire_hp"]; fire_out_t = -1.0
    pend = 0; nxt = 0; wi = 0; n_alive = 0; peak = 0; spawned = 0
    brks = []; bi = 0; brk_pending = 0; brk_ttk = []; brk_spawned = 0; brk_killed = 0
    refill_t = 0.0
    wipe_t = -1.0
    max_alive, brk_max, n_in = c["max_alive"], c["brk_max"], c["n_scale"]
    nt = int(round(end / dt))

    def hurt(p, raw, t, big):
        a = p.arm
        dm = raw * (1.0 - a / (a + c["armour_k"] * raw)) if a > 0 else raw
        if t - p.last_hurt > c["regen_wait_s"]:
            pass
        p.hp -= dm; p.last_hurt = t; p.taken += dm
        if big:
            p.bhits += 1
        else:
            p.bites += 1
        if p.hp <= 0.0:
            down(p, t)

    def down(p, t):
        p.up = False; p.downs += 1; p.down_t = t; p.rev_by = -1
        m = alive & (role == p.i)
        role[m] = -1  # his hunters turn to the fire
        d[m] += c["side_m"]
        if p.reviving is not None:
            p.reviving[0].rev_by = -1; p.reviving = None
        for b in brks:
            if b["tgt"] == p.i:
                b["tgt"] = -2  # picks anew

    def kill(i, p):
        nonlocal n_alive
        alive[i] = False; n_alive -= 1; p.kills += 1

    def hit_body(i, p, t):
        if R() < eye:
            kill(i, p)
        else:
            h = hp[i] - p.dmg
            if h <= 1e-9:
                kill(i, p)
            else:
                hp[i] = h; d[i] += knock
        if p.modx > 1.0:  # the mods, as a chain: the extra damage goes to bodies next to the one hit (none near = wasted)
            extra = p.modx - 1.0
            k = int(math.ceil(extra))
            m = alive & (p.OFF[role + 1] < 1e5) & (np.abs(d - d[i]) < c["chain_m"])
            m[i] = False
            idx = np.nonzero(m)[0]
            if len(idx):
                each = p.dmg * extra / k
                for j in (idx.tolist() if len(idx) <= k else rng.sample(idx.tolist(), k)):
                    h = hp[j] - each
                    if h <= 1e-9:
                        kill(j, p)
                    else:
                        hp[j] = h

    for step in range(nt):
        t = step * dt
        # ---- the waves
        while wi < len(waves) and waves[wi][0] <= t:
            pend += waves[wi][1]; wi += 1
        if pend and t <= T and n_alive < max_alive:
            k = int(min(pend, max_alive - n_alive))
            if k > 0:
                sl = slice(nxt, nxt + k)
                alive[sl] = True; hp[sl] = c["swarm_hp"]; role[sl] = -1
                d[sl] = np.array([rng.uniform(*c["spawn_m"]) for _ in range(k)])
                nxt += k; pend -= k; n_alive += k; spawned += k
        if n_alive > peak:
            peak = n_alive
        while bi < len(brk_t) and brk_t[bi] <= t:
            brk_pending += 1; bi += 1
        if brk_pending and sum(1 for b in brks if b["hp"] > 0) < brk_max:
            brk_pending -= 1; brk_spawned += 1
            brks.append(dict(hp=c["brk_hp"], st="walk", until=t + c["brk_walk_s"], tgt=-2, vent=False, close=False, t0=-1.0))
        # ---- a player leaves (forced), revives
        for p in P:
            if p.out_at >= 0 and not p.out and t >= p.out_at:
                p.out = True
                if p.up:
                    down(p, t); p.downs -= 1
                if c["rescale_out"] and n_in > 1:
                    f = (1.0 + c["count_k"] * (n_in - 2)) / (1.0 + c["count_k"] * (n_in - 1)); n_in -= 1
                    waves = waves[:wi] + [(tt, int(round(k * f))) for tt, k in waves[wi:]]
                    pend = int(pend * f); max_alive *= f; brk_max = max(1, int(round(brk_max * f)))
                    rest = brk_t[bi:]
                    brk_t = brk_t[:bi] + [x for j, x in enumerate(rest) if int((j + 1) * f + 1e-9) > int(j * f + 1e-9)]
            if p.up:
                p.up_s += dt
                if t - p.last_hurt > c["regen_wait_s"] and p.hp < p.maxhp:
                    p.hp = min(p.maxhp, p.hp + c["regen_per_s"] * dt)
                if p.reviving is not None and t >= p.reviving[1]:
                    q = p.reviving[0]; p.reviving = None
                    if not q.up and not q.out:
                        q.up = True; q.hp = q.maxhp * c["revive_health"]; q.busy = t + 0.5; q.next = t + 0.5; q.last_hurt = t; q.rev_by = -1
            elif not p.out and p.home and p.rev_by < 0 and t >= p.down_t + c["revive_reach_s"]:
                best = None
                for q in P:
                    if q.up and q.home and q.reviving is None and q.kd < t:
                        if best is None or q.hp > best.hp:
                            best = q
                if best is not None:
                    dur = c["revive_s"] + c["revive_add_s"] * (p.downs - 1)
                    best.reviving = (p, t + dur); best.busy = max(best.busy, t + dur); p.rev_by = best.i
        if not any(p.up for p in P):
            wipe_t = t
            break
        # ---- tickets: top up each player's hunters from the bodies nearest the fire
        if t >= refill_t:
            refill_t = t + c["refill_s"]
            for p in P:
                if not p.up:
                    continue
                need = hunt - int(np.count_nonzero(alive & (role == p.i)))
                if need > 0:
                    cand = np.nonzero(alive & (role == -1))[0]
                    if len(cand):
                        if len(cand) > need:
                            cand = cand[np.argsort(d[cand])[:need]]
                        role[cand] = p.i
                        if p.home:
                            d[cand] = d[cand] + c["side_m"] * 0.5
                        else:
                            d[cand] = np.array([c["far_m"] * rng.uniform(0.6, 1.2) for _ in range(len(cand))])
                        bn[cand] = 0.0
        # ---- bodies move, bite, gnaw
        np.subtract(d, speed * dt, out=d, where=alive)
        hm = alive & (role >= 0)
        np.maximum(d, contact, out=d, where=hm)
        rm = alive & (role == -1)
        np.maximum(d, 0.0, out=d, where=rm)
        at_fire = int(np.count_nonzero(rm & (d <= 0.0)))
        if at_fire and t <= T and fire > 0.0:
            fire -= min(at_fire, c["fire_slots"]) * bite / bite_s * dt * c["raid_x"]
            if fire <= 0.0:
                fire_out_t = t
        for p in P:
            if not p.up:
                continue
            idx = np.nonzero(hm & (role == p.i) & (d <= contact + 1e-6))[0]
            if len(idx):
                kd = p.kd > t
                for i in idx[:btix].tolist():
                    b0 = bn[i]
                    if b0 == 0.0:
                        bn[i] = t + c["bite_first_s"]
                    elif b0 <= t:
                        bn[i] = t + bite_s
                        if kd or R() < land:
                            hurt(p, bite, t, False)
                            if not p.up:
                                break
        # ---- breakers
        for b in brks:
            if b["hp"] <= 0:
                continue
            if b["tgt"] == -2 or (b["tgt"] >= 0 and not P[b["tgt"]].up):
                taken = {x["tgt"] for x in brks if x["hp"] > 0 and x is not b}
                free = [p.i for p in P if p.up and p.i not in taken]
                b["tgt"] = rng.choice(free) if free else -1  # -1: nobody free, it goes for the walls
            if t < b["until"]:
                continue
            st = b["st"]
            if st in ("walk", "recover", "crash"):
                b["st"] = "wind"; b["until"] = t + c["brk_wind_s"]; b["vent"] = True; b["close"] = False
                if b["t0"] < 0:
                    b["t0"] = t
            elif st == "wind":
                b["st"] = "charge"; b["until"] = t + c["brk_charge_s"]; b["vent"] = False
            elif st == "charge":
                tg = b["tgt"]
                if tg < 0:
                    if t <= T:
                        fire -= b_hit_wall(c)
                        if fire <= 0.0 and fire_out_t < 0:
                            fire_out_t = t
                    b["st"] = "recover"; b["until"] = t + c["brk_recover_s"]
                else:
                    p = P[tg]
                    if p.kd <= t and R() < c["dodge"]:
                        p.dives += 1
                        p.busy = max(p.busy, t + c["dive_s"])
                        b["st"] = "crash"; b["until"] = t + c["brk_crash_s"]; b["vent"] = True; b["close"] = True
                    else:
                        hurt(p, c["brk_hit"], t, True)
                        if p.up:
                            p.kd = t + c["down_s"]; p.busy = max(p.busy, p.kd)
                            if p.reviving is not None:  # a knock-down breaks the revive
                                p.reviving[0].rev_by = -1; p.reviving = None
                        b["st"] = "recover"; b["until"] = t + c["brk_recover_s"]
        if not any(p.up for p in P):
            wipe_t = t
            break
        # ---- players shoot
        for p in P:
            if not p.up or t < p.busy:
                continue
            while p.next <= t:
                # an open vent comes first
                tb = None
                for b in brks:
                    if b["hp"] > 0 and b["vent"]:
                        tg = b["tgt"]
                        if tg == p.i or (p.home and (tg == -1 or (tg >= 0 and P[tg].home))):
                            tb = b
                            break
                if tb is not None:
                    dist = 5.0 if tb["close"] else c["brk_wind_m"]
                    if tb["tgt"] != p.i:
                        dist += c["side_m"]
                    if R() < p.PHB[int(dist * 2)]:
                        share = c["vent_close"] if tb["close"] else c["vent"]
                        tb["hp"] -= p.dmg * (1.0 if R() < share else c["brk_shell"])
                        if tb["hp"] <= 0:
                            brk_killed += 1; brk_ttk.append(t - tb["t0"]); p.kills += 0
                else:
                    eff = d + p.OFF[role + 1]
                    eff[~alive] = 1e9
                    i = int(eff.argmin())
                    e = float(eff[i])
                    if e > open_m:
                        # nothing in range: a quiet moment, a fresh magazine
                        if p.mag < p.magsz * 0.6:
                            p.mag = p.magsz; p.busy = t + p.reload; p.reload_s += p.reload
                        p.next = t + dt
                        break
                    if R() < p.PH[int(e * 2)]:
                        hit_body(i, p, t)
                    else:
                        near = int(np.count_nonzero(eff < open_m))
                        if near > 1 and R() < min(c["stray_max"], c["stray_per_body"] * near):
                            j = rng.choice(np.nonzero(eff < open_m)[0].tolist())
                            hit_body(j, p, t)
                p.mag -= 1; p.rounds += 1; p.carried -= 1
                p.next += p.iv
                if p.next < t:
                    p.next = t + p.iv
                if p.carried <= 0:
                    p.carried = p.carried0; p.restocks += 1; p.mag = p.magsz
                    p.busy = t + c["restock_s"]; p.next = p.busy
                    break
                if p.mag <= 0:
                    p.mag = p.magsz; p.busy = t + p.reload; p.reload_s += p.reload; p.next = p.busy
                    break
    else:
        t = end
    held = wipe_t < 0 and fire_out_t < 0
    return dict(
        hold=1.0 if held else 0.0, wipe=1.0 if wipe_t >= 0 else 0.0, fire_out=1.0 if fire_out_t >= 0 else 0.0,
        end_t=wipe_t if wipe_t >= 0 else end, fire_left=max(0.0, fire) / fire0, spawned=spawned, n=N, peak=peak,
        brk_spawned=brk_spawned, brk_killed=brk_killed, brk_ttk=sum(brk_ttk), brk_ttk_n=len(brk_ttk),
        players=[dict(downs=p.downs, bites=p.bites, bhits=p.bhits, taken=p.taken, kills=p.kills, rounds=p.rounds,
                      reload_s=p.reload_s, up_s=p.up_s, restocks=p.restocks, dives=p.dives) for p in P],
    )


def b_hit_wall(c):
    return c["brk_hit"] * c["brk_wall_x"]


def run_many(c, seeds):
    """sums over many runs: one flat dict of means"""
    n = 0
    S = dict(hold=0.0, wipe=0.0, fire_out=0.0, end_t=0.0, fire_left=0.0, spawned=0.0, peak=0.0, brk_spawned=0.0, brk_killed=0.0,
             brk_ttk=0.0, brk_ttk_n=0.0)
    npl = len(c["players"])
    PS = [dict(downs=0.0, bites=0.0, bhits=0.0, taken=0.0, kills=0.0, rounds=0.0, reload_s=0.0, up_s=0.0, restocks=0.0, dives=0.0) for _ in range(npl)]
    for s in seeds:
        r = run(c, s)
        n += 1
        for k in S:
            S[k] += r[k]
        for i, q in enumerate(r["players"]):
            for k in PS[i]:
                PS[i][k] += q[k]
    out = {k: v / n for k, v in S.items() if k not in ("brk_ttk", "brk_ttk_n")}
    out["brk_ttk"] = S["brk_ttk"] / S["brk_ttk_n"] if S["brk_ttk_n"] else float("nan")
    out["brk_kill_share"] = S["brk_killed"] / S["brk_spawned"] if S["brk_spawned"] else float("nan")
    out["runs"] = n
    out["players"] = []
    for q in PS:
        up = max(q["up_s"], 1e-9)
        out["players"].append(dict(
            downs=q["downs"] / n, kills=q["kills"] / n, rounds=q["rounds"] / n, taken=q["taken"] / n,
            bites_min=q["bites"] / up * 60.0, bhits=q["bhits"] / n, reload_share=q["reload_s"] / up, up_s=q["up_s"] / n,
            restocks=q["restocks"] / n, dives=q["dives"] / n))
    return out
