"""Gun-parts simulator (GUN PARTS, DRAFT 1). Paper model only; it shares nothing with sim.py but the ideas.

A gun is built from parts.json: Shape x Action x Round + Guidance + Element, then up to 3 effect mods.
One PSim = one gun, one scenario, one skill, one seed. Time steps of 0.1 s. Top-down 2D, polar: the player stands
still in the middle of the camp, every enemy walks straight in. See reports/research/gun-parts-draft-1.md.

  python -c "import parts_sim as ps; P=ps.load(); print(ps.run_one(P, ps.spec(P,'rifle',status=('heat',),mods=('bounce',)), 'T2', 's60', 0))"
"""
import heapq
import json
import math
import os
import random
import zlib
from collections import Counter
from statistics import NormalDist

import numpy as np

HERE = os.path.dirname(os.path.abspath(__file__))
TWO_PI = 2.0 * math.pi
MODS = ("spread", "pierce", "bounce", "area")


def load(path=None, overrides=None):
    with open(path or os.path.join(HERE, "parts.json"), encoding="utf-8") as f:
        P = json.load(f)
    if overrides:
        _merge(P, overrides)
    sk = P["skills"]
    half = sk["ref_half_width_m"] / sk["ref_m"]
    for v in sk.values():
        if isinstance(v, dict):
            v["sigma"] = half / NormalDist().inv_cdf((1.0 + v["on_target"]) / 2.0)
    sk["engage_z"] = NormalDist().inv_cdf((1.0 + sk["engage_p"]) / 2.0)
    return P


def _merge(a, b):
    for k, v in b.items():
        if isinstance(v, dict) and isinstance(a.get(k), dict):
            _merge(a[k], v)
        else:
            a[k] = v


def spec(P, named=None, shape="bullet", action="semi", round="solid", guide="none", status=("none",), mods=()):
    """a build: (shape, action, round, guide, status tuple, mods tuple). 'named' starts from a named gun."""
    if named:
        n = P["named"][named]
        shape, action, round = n["shape"], n["action"], n["round"]
        if n.get("guide") and guide == "none":
            guide = n["guide"]
    return (shape, action, round, guide, tuple(status), tuple(sorted(mods, key=MODS.index)))


def mod_fits(sp, mod):
    shape, action, rnd, guide, status, mods = sp
    if mod == "spread":
        return True
    if mod in ("pierce", "bounce"):
        return rnd == "solid" and shape in ("bullet", "pellets")
    return rnd != "solid" or "heat" in status  # area: the gun makes a blast


def make_gun(P, sp):
    shape, action, rnd, guide, status, mods = sp
    S, A, R, G = P["shape"][shape], P["action"][action], P["round"][rnd], P["guide"][guide]
    g = dict(P["base"])
    for part in (S, A, R, G):
        for k in P["mult_keys"]:
            if k in part:
                g[k] *= part[k]
    g = {k: v for k, v in g.items() if not k.startswith("_")}
    for k in ("mag", "carried", "rate", "reload"):  # an element's cost on the gun itself (two elements by turns: the mean of the two)
        x = 1.0
        for st in status:
            x *= P["status"][st].get(k, 1.0)
        g[k] *= x ** (1.0 / len(status))
    g["shape"], g["action"], g["round"], g["guide"], g["status"], g["mods"] = shape, action, rnd, guide, status, mods
    g["n"] = S["n"]
    g["mag"] = max(1, int(round(g["mag"])))
    g["carried"] = max(2, int(round(g["carried"] / g["mag"]))) * g["mag"]
    c = Counter(mods)
    g["n_spread"], g["n_pierce"], g["n_bounce"], g["n_area"] = c["spread"], c["pierce"] + A.get("pierce_free", 0), c["bounce"], c["area"]
    if not (rnd == "solid" and shape in ("bullet", "pellets")):
        g["n_pierce"] = 0
    g["homing"] = bool(G.get("homing"))
    g["lock_s"], g["fly_ms"], g["retarget_m"] = G.get("lock_s", 0.0), G.get("fly_ms", 0.0), G.get("retarget_m", 0.0)
    g["spin_s"] = A.get("spin_s", 0.0)
    M = P["mods"]
    g["area_r"], g["area_d"] = M["area"]["r"] ** g["n_area"], M["area"]["dmg"] ** g["n_area"]
    g["direct_x"], g["blast_x"] = R.get("direct", 1.0), R.get("blast", 0.0)
    g["blast_r"] = R.get("r0_m", 0.0) * (g["dmg"] / P["base"]["dmg"]) ** (1.0 / 3.0) * R.get("r_x", 1.0) * g["area_r"]
    g["fuse_s"], g["self_x"] = R.get("fuse_s", 0.0), R.get("self_x", 0.0)
    g["can_vent"] = g["vent"] > 0.0
    return g


# ---------------------------------------------------------------- layouts
_layouts = {}


def layout(P, scen, seed):
    key = (id(P), scen, seed)
    got = _layouts.get(key)
    if got is not None:
        return got
    rng = random.Random(1000003 * seed + zlib.crc32(scen.encode()))
    S = P["scenarios"][scen]
    E = P["enemies"]["swarm"]
    rows = []  # theta, r0, t0, speed
    big = []   # theta, r0, t0
    if S["kind"] == "thaw":
        lerp = lambda a, b, u: a + (b - a) * u
        t, pulses = S["pulse_from"] * S["thaw_s"], 0
        while t <= S["thaw_s"] + 1e-9:
            x = min(1.0, max(0.0, (t / S["thaw_s"] - S["pulse_from"]) / (1.0 - S["pulse_from"])))
            pulses += 1
            wave = int(round(lerp(S["wave"][0], S["wave"][1], x ** S["wave_pow"])))
            groups = max(1, -(-wave // S["group_max"])); sides = min(groups, S["sides_max"])
            a0, left = rng.uniform(0.0, TWO_PI), wave
            for gi in range(groups):
                size = -(-left // (groups - gi)); left -= size
                side = a0 + (gi % sides) * TWO_PI / sides + math.radians(rng.uniform(-18.0, 18.0))
                r = rng.uniform(*S["spawn_m"]) + (gi // sides) * 7.0
                cx, cy = r * math.cos(side), r * math.sin(side)
                ux, uy = -math.cos(side), -math.sin(side)
                sx, sy = -uy, ux
                sp = rng.uniform(*E["speed"])
                line = (pulses + gi) % 3 == 0
                for i in range(size):
                    if line:
                        lat, lon = (i - (size - 1) * 0.5) * S["apart_m"] * 1.15, rng.uniform(-0.25, 0.25)
                    else:
                        rr, ang = S["apart_m"] * 0.62 * math.sqrt(i), i * 2.39996
                        lat, lon = math.cos(ang) * rr, math.sin(ang) * rr
                    px, py = cx + sx * lat + ux * lon, cy + sy * lat + uy * lon
                    rows.append((math.atan2(py, px), math.hypot(px, py), t, sp * rng.uniform(0.97, 1.03)))
            t += lerp(S["first_every_s"], S["last_every_s"], x ** S["pulse_pow"])
        for tb in S["breaker_at_s"]:
            big.append((rng.uniform(0.0, TWO_PI), rng.uniform(*S["spawn_m"]), tb))
    elif S["kind"] == "rush":
        for w in range(S["waves"]):
            d = rng.uniform(0.0, TWO_PI) if S["dir_sd"] <= 0 else rng.gauss(0.0, S["dir_sd"])
            cx, cy = S["r"] * math.cos(d), S["r"] * math.sin(d)
            sp = rng.uniform(*E["speed"])
            for i in range(S["n"]):
                a, rr = i * 2.39996, 0.45 * math.sqrt(i + 0.5)
                x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
                rows.append((math.atan2(y, x), math.hypot(x, y), w * S["every_s"], sp))
    elif S["kind"] == "endless":
        for gi in range(S["n"] // S["group"]):
            side, r = rng.uniform(0.0, TWO_PI), rng.uniform(*S["spawn_m"])
            cx, cy = r * math.cos(side), r * math.sin(side)
            sp = rng.uniform(*E["speed"])
            for i in range(S["group"]):
                rr, ang = S["apart_m"] * 0.62 * math.sqrt(i), i * 2.39996
                px, py = cx + math.cos(ang) * rr, cy + math.sin(ang) * rr
                rows.append((math.atan2(py, px), math.hypot(px, py), 0.0, sp))
    elif S["kind"] == "duel":
        big.append((0.0, S["r"], 0.0))
    if S["kind"] != "endless":
        rows.sort(key=lambda r: r[2])
    out = dict(rows=rows, big=big, cap=S["cap_s"])
    _layouts[key] = out
    return out


# ---------------------------------------------------------------- one run
class PSim:
    def __init__(s, P, sp, scen, skill, seed):
        s.P, s.g = P, make_gun(P, sp)
        g = s.g
        K, RU, s.SR = P["skills"][skill], P["rules"], P["status_rules"]
        s.B = P["enemies"]["breaker"]
        E = P["enemies"]["swarm"]
        L = layout(P, scen, seed)
        rows, big = L["rows"], L["big"]
        ns, nb = len(rows), len(big)
        N = ns + nb
        s.N, s.ns = N, ns
        s.TH = np.array([r[0] for r in rows] + [b[0] for b in big])
        s.CX, s.CY = np.cos(s.TH), np.sin(s.TH)
        s.R = np.array([r[1] for r in rows] + [b[1] for b in big])
        s.T0 = [r[2] for r in rows] + [b[2] for b in big]
        s.SPD = np.array([r[3] for r in rows] + [s.B["walk_ms"]] * nb)
        s.RAD = np.array([E["rad"]] * ns + [s.B["rad"]] * nb)
        s.BIG = np.zeros(N, dtype=bool); s.BIG[ns:] = True
        s.hp = [float(E["hp"])] * ns + [float(s.B["hp"])] * nb
        s.ALIVE = np.zeros(N, dtype=bool)   # spawned and alive
        s.dead = [False] * N
        s.HUNT = np.zeros(N, dtype=bool)
        s.heat = np.zeros(N); s.chill = np.zeros(N); s.hot_t = np.full(N, -99.0); s.cold_t = np.full(N, -99.0)
        s.soak = [-1.0] * N; s.brit = [-1.0] * N; s.burst_done = [False] * N
        s.nbite = np.full(N, -1.0)
        s.BE = [0] * N; s.BB = [0] * N
        s.con, s.wall_m = E["contact_m"], RU["wall_m"]
        s.bite, s.bite_s = E["bite"], E["bite_s"]
        s.hmax, s.bmax, s.max_alive = RU["hunters_max"], RU["biters_max"], RU["max_alive"]
        s.turn_w, s.turn_free, s.dt = RU["turn_w_m_per_rad"], RU["turn_free_rad"], RU["dt"]
        s.cap = L["cap"]
        s.next_sw = 0
        s.bstate = {}  # breaker index -> [phase, until]
        s.vent = {}
        s.b_t0 = {}; s.big_kills = 0; s.big_ttk = 0.0; s.bigs_seen = 0
        # skill
        s.sigma0 = K["sigma"]
        s.sigma = 0.0 if g["homing"] else K["sigma"] * g["aim"]
        s.eye_p = min(0.95, K["eye"] * g["eye"])
        s.vent_p = K["vent"] * g["vent"]
        s.aim_rad, s.react, s.lead_k = K["aim_s_per_rad"] * g["turn"], K["react_s"], (1.0 if g["homing"] else K["lead"])
        # how far the player opens fire
        shape = g["shape"]
        z = P["skills"]["engage_z"]
        if shape == "bullet":
            s.eng = g["range"] if g["homing"] else min(g["range"], 0.25 / (z * s.sigma) * (1.3 if g["blast_x"] else 1.0))
        elif shape == "pellets":
            s.eng = min(g["range"], P["shape"]["pellets"]["eng_m"])
        elif shape == "lob":
            r_eff = g["blast_r"] if g["blast_x"] else 1.0
            s.eng = g["range"] if g["homing"] else min(g["range"], math.sqrt(1.9 * r_eff / s.sigma))
        else:
            s.eng = g["range"]
        s.min_m = P["shape"][shape].get("min_m", 0.0)
        if g["blast_x"]:
            s.min_m = max(s.min_m, g["blast_r"] + 1.0)
        s.area_gun = shape in ("lob", "sky") or g["blast_x"] > 0
        s.dense_r = g["blast_r"] if g["blast_x"] else (P["shape"]["sky"]["zone_m"] if shape == "sky" else 1.0)
        s.rng = random.Random(seed * 7919 + zlib.crc32((scen + skill).encode()))
        s.rng2 = random.Random(seed * 104729 + 17)
        # state
        s.t = 0.0; s.hq = []; s.cnt = 0
        s.kills = s.shots = s.reloads = s.downs = s.trips = 0
        s.busy = 0.0; s.reload_t = 0.0; s.box_t = 0.0; s.first_down = -1.0
        PL = P["player"]
        s.php = s.pmax = float(PL["hp"]); s.last_hurt = -99.0; s.regen_wait, s.regen, s.box_s = PL["regen_wait_s"], PL["regen_per_s"], PL["box_s"]
        s.taken = 0.0; s.self_hurt = 0.0; s.wall = 0.0; s.wall_log = []
        s.mag = g["mag"]; s.left = g["carried"]; s.mags_used = 0
        s.ready_t = 0.0; s.face = 0.0; s.aimed = False; s.lock = -1; s.last_shot = -99.0; s.spun = False
        s.pull = 0; s.bq = []; s.chains = Counter(); s.bursts = 0
        s.idle = True; s.max_active = 0
        s.dmg_big = 0.0
        s.X = s.R * s.CX; s.Y = s.R * s.CY

    # ------------------------------------------------ tools
    def push(s, t, typ, a):
        s.cnt += 1
        heapq.heappush(s.hq, (t, s.cnt, typ, a))

    def hurt(s, h, own=False):
        if h <= 0.5:
            return
        t = s.t
        if t - s.last_hurt > s.regen_wait:
            s.php = min(s.pmax, s.php + (t - s.last_hurt - s.regen_wait) * s.regen)
        s.php -= h; s.last_hurt = t
        if own:
            s.self_hurt += h
        else:
            s.taken += h
        if s.php <= 0.0:
            s.downs += 1; s.php = s.pmax
            if s.first_down < 0:
                s.first_down = t

    def kill(s, i):
        s.ALIVE[i] = False; s.dead[i] = True
        if s.BIG[i]:
            s.big_kills += 1; s.big_ttk += s.t - s.b_t0[i]
            s.bstate.pop(i, None); s.vent.pop(i, None)
        else:
            s.kills += 1

    def dmg(s, i, d, vent=False):
        if s.dead[i] or not s.ALIVE[i]:
            return
        if s.BIG[i]:
            if not vent:
                d *= s.B["armour"]
        if s.brit[i] > s.t:
            d *= s.SR["brittle_x"]
        if s.BIG[i]:
            s.dmg_big += min(d, s.hp[i])
        s.hp[i] -= d
        if s.hp[i] <= 1e-9:
            s.kill(i)

    # ------------------------------------------------ heat, cold, oil
    def add_heat(s, i, amt):
        if s.burst_done[i] or amt <= 0.0:
            return
        if s.soak[i] > s.t:
            amt *= s.SR["oil_heat_x"]
        c = s.chill[i]
        if c > 0.0 and s.brit[i] <= s.t:
            k = min(c, amt); s.chill[i] = c - k; amt -= k
        h = s.heat[i] + amt
        s.heat[i] = h; s.hot_t[i] = s.t
        if h >= 100.0:
            s.burst_done[i] = True
            s.bq.append(i)

    def add_chill(s, i, amt):
        if s.dead[i]:
            return
        h = s.heat[i]
        if h > 0.0:
            k = min(h, amt); s.heat[i] = h - k; amt -= k
        if s.brit[i] > s.t:
            return
        c = s.chill[i] + amt
        s.cold_t[i] = s.t
        if c >= 100.0:
            c = 100.0; s.brit[i] = s.t + s.SR["brittle_s"]
        s.chill[i] = c

    def status(s, i, st, base, x=1.0, splash=True):
        if st == "heat":
            s.add_heat(i, s.P["status"]["heat"]["per_dmg"] * base * x)
            return
        S = s.P["status"][st]
        near = ()
        if splash and S.get("splash_m", 0.0) > 0.0:  # cold and oil splash on the bodies around the one hit
            dx = s.X - s.X[i]; dy = s.Y - s.Y[i]
            near = np.nonzero(s.ALIVE & (dx * dx + dy * dy <= (S["splash_m"] + s.RAD) ** 2))[0].tolist()
        if st == "cold":
            amt = S["per_dmg"] * base * x
            s.add_chill(i, amt)
            for j in near:
                if j != i:
                    s.add_chill(j, amt * S["splash_x"])
        elif st == "oil":
            until = s.t + S["soak_s"]
            if not s.dead[i]:
                s.soak[i] = until
            for j in near:
                s.soak[j] = until

    def drain(s, pid):
        """the heat bursts waiting: each body bursts once; a body takes one burst blast per trigger pull; the blast hands heat on"""
        if not s.bq:
            return
        SR, g = s.SR, s.g
        n = 0
        while s.bq:
            j = s.bq.pop(0)
            n += 1
            oily = s.soak[j] > s.t
            r = SR["burst_r_m"] * g["area_r"] * (SR["oil_burst_r_x"] if oily else 1.0)
            d = SR["burst_dmg"] * g["area_d"]
            hh = SR["burst_heat"] * (SR["oil_burst_heat_x"] if oily else 1.0)
            s.heat[j] = 0.0
            px, py = float(s.X[j]), float(s.Y[j])
            dx = s.X - px; dy = s.Y - py
            lim = r + s.RAD
            m = s.ALIVE & (dx * dx + dy * dy <= lim * lim)
            for v in np.nonzero(m)[0].tolist():
                if s.BB[v] == pid:
                    continue
                s.BB[v] = pid
                s.dmg(v, d)
                if v != j:
                    s.add_heat(v, hh)
        s.bursts += n
        s.chains[min(n, 12)] += 1

    # ------------------------------------------------ hits
    def st_now(s):
        st = s.g["status"]
        return st[s.mags_used % len(st)]

    def hit(s, i, d, pid, st, first, fall=1.0):
        """one projectile on one body. d = the projectile's damage before the element's cut."""
        g = s.g
        sx = s.P["status"][st].get("dmg", 1.0) if st != "none" else 1.0
        dd = d * sx * fall
        if g["blast_x"] == 0.0:
            if s.BIG[i]:
                v = s.vent.get(i, 0)
                ok = False
                if v and g["can_vent"]:
                    ok = s.rng2.random() < min(0.95, s.vent_p * (s.B["crash_vent_x"] if v == 2 else 1.0))
                s.dmg(i, dd, ok)
            elif first and s.eye_p > 0.0 and s.rng.random() < s.eye_p:
                s.kill(i)
            else:
                s.dmg(i, dd)
            if st != "none":
                s.status(i, st, d * fall)
        elif g["fuse_s"] > 0.0:
            s.dmg(i, dd * g["direct_x"])
            s.push(s.t + g["fuse_s"], 2, (i, 0.0, 0.0, dd, pid, st, d * fall))
        else:
            s.dmg(i, dd * g["direct_x"])
            if st != "none":
                s.status(i, st, d * fall)
            s.blast(float(s.X[i]), float(s.Y[i]), dd, pid, st, d * fall, i)

    def blast(s, px, py, dd, pid, st, base, ex=-1):
        """the round's own blast: every body inside takes blast_x of the round (not the body hit); one blast per body per trigger pull"""
        g = s.g
        r = g["blast_r"]
        d = dd * g["blast_x"] * g["area_d"]
        dx = s.X - px; dy = s.Y - py
        lim = r + s.RAD
        m = s.ALIVE & (dx * dx + dy * dy <= lim * lim)
        bx = s.SR["blast_status_x"]
        for j in np.nonzero(m)[0].tolist():
            if j == ex or s.BE[j] == pid:
                continue
            s.BE[j] = pid
            s.dmg(j, d)
            if st != "none":
                s.status(j, st, base * g["blast_x"], bx, False)
            if s.soak[j] > s.t:
                s.add_heat(j, s.SR["oil_blast_heat"] / s.SR["oil_heat_x"])
        dist = math.hypot(px, py); reach = r + 0.5
        if dist < reach:
            s.hurt(d * g["self_x"] * (1.0 - dist / reach), True)

    def ray(s, a, d, pid, st, eye_ok):
        g = s.g
        c, sn = math.cos(a), math.sin(a)
        al = s.X * c + s.Y * sn
        pe = s.Y * c - s.X * sn
        m = s.ALIVE & (al > 0.05) & (al < g["range"]) & (np.abs(pe) < s.RAD)
        idx = np.nonzero(m)[0]
        if len(idx) == 0:
            return
        if len(idx) > 1:
            idx = idx[np.argsort(al[idx])]
        H = set()
        pierce = g["n_pierce"]
        for b in idx.tolist():
            if b in H or s.dead[b]:
                continue
            s.land(b, d, pid, st, eye_ok, H)
            eye_ok = False
            if pierce <= 0:
                break
            pierce -= 1; d *= 1.0 - s.P["mods"]["pierce"]["cost"]

    def land(s, i, d, pid, st, first, H):
        g = s.g
        bounces = g["n_bounce"]
        pel = s.fall if g["shape"] == "pellets" else None
        while True:
            H.add(i)
            s.hit(i, d, pid, st, first, pel(float(s.R[i])) if pel else 1.0)
            if bounces <= 0:
                return
            px, py = float(s.X[i]), float(s.Y[i])
            dx = s.X - px; dy = s.Y - py
            d2 = dx * dx + dy * dy
            br = s.P["mods"]["bounce"]["range_m"]
            m = s.ALIVE & (d2 > 0.04) & (d2 <= (br + s.RAD) ** 2)
            for h in H:
                m[h] = False
            if not m.any():
                return
            i = int(np.where(m, d2, 1e18).argmin())
            bounces -= 1; d *= s.P["mods"]["bounce"]["carry"]; first = False

    def fall(s, dist):
        S = s.P["shape"]["pellets"]
        if dist <= S["full_m"]:
            return 1.0
        u = min(1.0, (dist - S["full_m"]) / (S["zero_m"] - S["full_m"]))
        return 1.0 + (S["far_x"] - 1.0) * u

    # ------------------------------------------------ the trigger pull
    def do_pull(s, tgt):
        g, P = s.g, s.P
        s.pull += 1; s.shots += 1
        pid = s.pull
        st = s.st_now()
        M = P["mods"]["spread"]
        copies = 1 + M["per"] * g["n_spread"]
        d = g["dmg"] * M["dmg"] ** g["n_spread"]
        shape = g["shape"]
        th = float(s.TH[tgt])
        if shape in ("bullet", "pellets"):
            phi = th + (s.rng.gauss(0.0, s.sigma) if s.sigma > 0 else 0.0)
            offs = []
            if shape == "bullet":
                step = math.radians(M["deg"])
                offs = [(p - (copies - 1) * 0.5) * step for p in range(copies)]
            else:
                cone = math.radians(P["shape"]["pellets"]["cone_deg"]) * M["cone_x"] ** g["n_spread"] * (0.3 if g["homing"] else 1.0)
                offs = [s.rng.gauss(0.0, cone) for _ in range(g["n"] * copies)]
            if g["fly_ms"] > 0.0:
                s.push(s.t + float(s.R[tgt]) / g["fly_ms"], 3, (tgt, [phi - th + o for o in offs], d, pid, st))
            else:
                mid = len(offs) // 2
                for k, o in enumerate(offs):
                    s.ray(phi + o, d, pid, st, k == mid or shape == "pellets")
                s.drain(pid)
        else:
            dist = float(s.R[tgt])
            stop = s.con if s.HUNT[tgt] else s.wall_m
            if s.BIG[tgt]:
                moving = False
            else:
                moving = dist > stop + 1e-6
            v = float(s.SPD[tgt]) * (1.0 - s.SR["cold_slow_max"] * min(1.0, float(s.chill[tgt]) / 100.0)) if moving else 0.0
            if shape == "lob":
                tof = max(0.4, dist / P["shape"]["lob"]["speed_ms"])
                T = tof + (g["fuse_s"] if not g["homing"] else 0.0)
                ex = 1.0
            else:
                tof = P["shape"]["sky"]["delay_s"]
                T = tof + 0.3
                ex = 0.5
            rl = max(dist - v * T * s.lead_k, stop if moving else 0.5)
            if g["self_x"] > 0.0:
                rl = max(rl, s.min_m)  # he never aims a blast at his own feet
            step = math.radians(M["shell_deg"])
            for p in range(copies if shape == "lob" else 1):
                if g["homing"]:
                    lat = dep = 0.0
                else:
                    lat = s.rng.gauss(0.0, s.sigma * rl) * ex
                    dep = s.rng.gauss(0.0, min(s.sigma * rl * rl / 1.9, 0.35 * rl)) * ex
                ad = max(1.5, rl + dep)
                a = th + lat / max(rl, 1.0) + (p - (copies - 1) * 0.5) * step
                if shape == "lob":
                    s.push(s.t + tof, 1, (ad * math.cos(a), ad * math.sin(a), d, pid, st, tgt if (g["homing"] and p == (copies - 1) // 2) else -1))
                else:
                    s.push(s.t + tof, 4, (ad * math.cos(a), ad * math.sin(a), d, pid, st, g["n"] * copies, tgt if g["homing"] else -1))

    def ev_land(s, a):
        """a lobbed shell comes down"""
        px, py, d, pid, st, tgt = a
        g = s.g
        if tgt >= 0:  # homing: it follows its target, or the last place it stood
            px, py = float(s.X[tgt]), float(s.Y[tgt])
            if s.ALIVE[tgt]:
                s.hit(tgt, d, pid, st, False)
                s.drain(pid)
                return
        if g["blast_x"] == 0.0:  # a solid shell: the nearest body it touches
            dx = s.X - px; dy = s.Y - py
            d2 = dx * dx + dy * dy
            m = s.ALIVE & (d2 <= (s.P["shape"]["lob"]["touch_m"] + s.RAD) ** 2)
            if m.any():
                s.hit(int(np.where(m, d2, 1e18).argmin()), d, pid, st, False)
        elif g["fuse_s"] > 0.0:
            sx = s.P["status"][st].get("dmg", 1.0) if st != "none" else 1.0
            s.push(s.t + g["fuse_s"], 2, (-1, px, py, d * sx, pid, st, d))
        else:
            sx = s.P["status"][st].get("dmg", 1.0) if st != "none" else 1.0
            s.blast(px, py, d * sx, pid, st, d)
        s.drain(pid)

    def ev_bomb(s, a):
        """a timed charge goes off: where its carrier is now, or where it lies"""
        i, px, py, dd, pid, st, base = a
        if i >= 0:
            px, py = float(s.X[i]), float(s.Y[i])
        if st != "none" and i >= 0:
            s.status(i, st, base)
        s.blast(px, py, dd, pid, st, base)
        s.drain(pid)

    def ev_fly(s, a):
        """slow homing rounds arrive"""
        tgt, offs, d, pid, st = a
        g = s.g
        if not s.ALIVE[tgt]:
            dx = s.X - s.X[tgt]; dy = s.Y - s.Y[tgt]
            d2 = dx * dx + dy * dy
            m = s.ALIVE & (d2 <= g["retarget_m"] ** 2)
            if not m.any():
                return
            tgt = int(np.where(m, d2, 1e18).argmin())
        th = float(s.TH[tgt])
        mid = len(offs) // 2
        for k, o in enumerate(offs):
            s.ray(th + o, d, pid, st, False)
        s.drain(pid)

    def ev_rain(s, a):
        """the sky shot splits: pieces fall on bodies inside the zone, different bodies first"""
        px, py, d, pid, st, n, tgt = a
        g, S = s.g, s.P["shape"]["sky"]
        if tgt >= 0:
            px, py = float(s.X[tgt]), float(s.Y[tgt])
        zone = S["zone_m"] * s.P["mods"]["spread"]["zone_x"] ** g["n_spread"]
        dx = s.X - px; dy = s.Y - py
        m = s.ALIVE & (dx * dx + dy * dy <= zone * zone)
        idx = np.nonzero(m)[0].tolist()
        if not idx:
            return
        s.rng.shuffle(idx)
        p = 1.0 if g["homing"] else S["hit_p"]
        k = 0
        for _ in range(n):
            if s.rng.random() >= p:
                continue
            for _try in range(len(idx)):
                j = idx[k % len(idx)]; k += 1
                if s.ALIVE[j]:
                    s.hit(j, d, pid, st, False)
                    break
        s.drain(pid)

    # ------------------------------------------------ the player
    def pick_dense(s, cand):
        idx = np.nonzero(cand)[0]
        r = s.R[idx]
        order = np.argsort(r)[:10]
        c = idx[order]; c = c[r[order] <= float(r.min()) + 8.0]
        al = np.nonzero(s.ALIVE)[0]
        dx = s.X[c][:, None] - s.X[al][None, :]; dy = s.Y[c][:, None] - s.Y[al][None, :]
        cnt = (dx * dx + dy * dy <= s.dense_r * s.dense_r).sum(axis=1)
        return int(c[int(cnt.argmax())])

    def pick(s):
        g = s.g
        sw = s.ALIVE & ~s.BIG
        if g["can_vent"]:
            best, br = -1, 1e9
            for b, v in s.vent.items():
                if v and s.ALIVE[b]:
                    rb = float(s.R[b])
                    if rb <= (s.eng if g["shape"] == "pellets" else g["range"]) and rb < br:
                        best, br = b, rb
            if best >= 0:
                return best
        inr = sw & (s.R <= s.eng)
        if not inr.any():
            if not sw.any():  # nothing but breakers: shoot the shell if the gun cannot do better
                for b in s.bstate:
                    if s.ALIVE[b] and float(s.R[b]) <= min(g["range"], max(s.eng, 21.0)) and not g["can_vent"]:
                        return b
            return -1
        if s.area_gun:
            far = inr & (s.R >= s.min_m)
            if not far.any():
                if g["self_x"] > 0.0:
                    return -1  # he will not blow himself up: a gun with a blast is helpless against what stands on him
                far = inr
            return s.pick_dense(far)
        sc = s.R + s.turn_w * np.abs((s.TH - s.face + math.pi) % TWO_PI - math.pi)
        return int(np.where(inr, sc, 1e18).argmin())

    def fire(s):
        g, t = s.g, s.t
        if not s.ALIVE.any():
            s.idle = True
            if s.mag < g["mag"]:
                s.mag = g["mag"]; s.mags_used += 1
                s.ready_t = t + g["reload"]
            else:
                s.ready_t = t + s.dt
            return
        if s.idle:
            s.idle = False
            s.ready_t = max(s.ready_t, t + s.react)
            if s.ready_t > t:
                return
        tgt = s.pick()
        if tgt < 0:
            s.ready_t = t + s.dt
            return
        if not s.aimed:
            d = abs((float(s.TH[tgt]) - s.face + math.pi) % TWO_PI - math.pi)
            wait = d * s.aim_rad if d > s.turn_free else 0.0
            if g["lock_s"] > 0.0 and tgt != s.lock:
                wait += g["lock_s"]
            if g["spin_s"] > 0.0 and t - s.last_shot > 0.5:
                wait = max(wait, g["spin_s"])
            s.face = float(s.TH[tgt]); s.lock = tgt
            if wait > 0.0:
                s.aimed = True
                s.ready_t = t + wait
                return
        s.aimed = False
        if not s.ALIVE[tgt]:
            s.ready_t = t + 0.02
            return
        s.do_pull(tgt)
        s.last_shot = t
        s.mag -= 1; s.left -= 1
        iv = 1.0 / g["rate"]
        if s.left <= 0:
            s.left = g["carried"]; s.mag = g["mag"]; s.mags_used += 1; s.trips += 1
            s.box_t += s.box_s
            s.ready_t = t + s.box_s
        elif s.mag <= 0:
            s.mag = g["mag"]; s.mags_used += 1; s.reloads += 1
            s.reload_t += g["reload"]
            s.ready_t = t + g["reload"]
        else:
            s.ready_t = (s.ready_t if t - s.ready_t < s.dt else t) + iv

    # ------------------------------------------------ the run
    def breakers(s):
        B, t, dt = s.B, s.t, s.dt
        for i, stt in list(s.bstate.items()):
            ph = stt[0]
            slow = 1.0 - s.SR["cold_slow_max"] * min(1.0, float(s.chill[i]) / 100.0)
            if ph == 0:    # walks in
                s.R[i] = max(B["stand_m"], s.R[i] - B["walk_ms"] * slow * dt)
                if s.R[i] <= B["stand_m"] + 1e-6:
                    stt[0], stt[1] = 1, t + B["wind_s"]; s.vent[i] = 1
            elif ph == 1:  # winds up, vent open
                if t >= stt[1]:
                    stt[0] = 2; s.vent[i] = 0
            elif ph == 2:  # charges
                s.R[i] = max(1.5, s.R[i] - B["charge_ms"] * dt)
                if s.R[i] <= 1.5 + 1e-6:
                    s.wall += B["wall_hurt"]
                    if s.rng2.random() < B["dodge"]:
                        stt[0], stt[1] = 3, t + B["crash_s"]; s.vent[i] = 2; s.R[i] = B["crash_m"]
                    else:
                        s.hurt(B["hurt"])
                        stt[0], stt[1] = 4, t + B["recover_s"]
            elif ph in (3, 4):  # crashed (vent open) or resting
                if t >= stt[1]:
                    stt[0] = 5; s.vent[i] = 0
            else:          # walks back out
                s.R[i] = min(B["stand_m"], s.R[i] + B["back_ms"] * dt)
                if s.R[i] >= B["stand_m"] - 1e-6:
                    stt[0], stt[1] = 1, t + B["wind_s"]; s.vent[i] = 1

    def run(s):
        dt, N, ns = s.dt, s.N, s.ns
        T0 = s.T0
        any_status = s.g["status"] != ("none",)
        SR = s.SR
        next_log = 0.0
        big_i = ns
        while s.t <= s.cap:
            t = s.t
            # arrivals
            n_alive = int(np.count_nonzero(s.ALIVE[:ns]))
            while s.next_sw < ns and T0[s.next_sw] <= t and n_alive < s.max_alive:
                s.ALIVE[s.next_sw] = True; s.next_sw += 1; n_alive += 1
            while big_i < N and T0[big_i] <= t:
                s.ALIVE[big_i] = True; s.bstate[big_i] = [0, 0.0]; s.b_t0[big_i] = t; s.bigs_seen += 1
                big_i += 1
            n_act = n_alive + len(s.bstate)
            if n_act > 0:
                s.busy += dt
                if n_act > s.max_active:
                    s.max_active = n_act
            elif s.next_sw >= ns and big_i >= N:
                break
            sw = s.ALIVE & ~s.BIG
            # the hunters: the nearest take the free places
            need = s.hmax - int(np.count_nonzero(s.HUNT & sw))
            if need > 0:
                cand = sw & ~s.HUNT
                if cand.any():
                    ci = np.nonzero(cand)[0]
                    for j in ci[np.argsort(s.R[ci])[:need]].tolist():
                        s.HUNT[j] = True
            # walk
            if n_alive:
                slow = 1.0 - SR["cold_slow_max"] * np.minimum(1.0, s.chill / 100.0) if any_status else 1.0
                stop = np.where(s.HUNT, s.con, s.wall_m)
                nr = np.maximum(s.R - s.SPD * slow * dt, np.minimum(stop, s.R))
                s.R = np.where(sw, nr, s.R)
            if s.bstate:
                s.breakers()
            s.X = s.R * s.CX; s.Y = s.R * s.CY
            # events
            hq = s.hq
            while hq and hq[0][0] <= t:
                _, _, typ, a = heapq.heappop(hq)
                if typ == 1:
                    s.ev_land(a)
                elif typ == 2:
                    s.ev_bomb(a)
                elif typ == 3:
                    s.ev_fly(a)
                else:
                    s.ev_rain(a)
            # bites and the walls
            if n_alive:
                sw = s.ALIVE & ~s.BIG
                at = np.nonzero(sw & s.HUNT & (s.R <= s.con + 1e-6))[0]
                for j in at[:s.bmax].tolist():
                    nb = s.nbite[j]
                    if nb < 0:
                        s.nbite[j] = t + 0.4
                    elif nb <= t:
                        s.hurt(s.bite); s.nbite[j] = t + s.bite_s
                ng = int(np.count_nonzero(sw & ~s.HUNT & (s.R <= s.wall_m + 1e-6)))
                if ng:
                    s.wall += ng * s.bite / s.bite_s * dt
            if any_status:
                s.heat = np.where(t - s.hot_t > SR["heat_hold_s"], np.maximum(s.heat - SR["heat_decay_per_s"] * dt, 0.0), s.heat)
                s.chill = np.where(t - s.cold_t > SR["cold_hold_s"], np.maximum(s.chill - SR["cold_decay_per_s"] * dt, 0.0), s.chill)
                for i in np.nonzero(s.chill >= 99.0)[0].tolist():  # brittle bodies stay at 100 while brittle, then drop
                    if s.brit[i] > t:
                        s.chill[i] = 100.0
                    elif s.brit[i] > 0:
                        s.chill[i] = SR["brittle_after"]; s.brit[i] = -1.0
            # the player
            guard = 0
            while s.ready_t <= t and guard < 6:
                s.fire(); guard += 1
            if t >= next_log:
                s.wall_log.append(s.wall); next_log += 5.0
            s.t = t + dt
        left = int(np.count_nonzero(s.ALIVE[:ns])) + (ns - s.next_sw)
        return dict(
            kills=s.kills, busy=max(s.busy, 0.25), shots=s.shots, reloads=s.reloads, reload_t=s.reload_t, box_t=s.box_t, trips=s.trips,
            downs=s.downs, first_down=s.first_down, taken=s.taken, self_hurt=s.self_hurt, wall=s.wall, wall_log=s.wall_log,
            big_kills=s.big_kills, bigs=s.bigs_seen, big_ttk=s.big_ttk, dmg_big=s.dmg_big, left=left, end=s.t, n=ns,
            max_active=s.max_active, bursts=s.bursts, chains=dict(s.chains), carried=s.g["carried"],
        )


def run_one(P, sp, scen, skill, seed):
    return PSim(P, sp, scen, skill, seed).run()
