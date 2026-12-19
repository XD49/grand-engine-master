"""Weapon-mod balance simulator: the engine.

A 2D top-down event model of the Survival_GunPlay playground (LoopGun.cs / GunDummy.cs, branch survival/loop-g).
The player stands at the origin and does not move. Enemies run straight at the player.
One Sim = one build, one scenario, one skill level, one seed. See README.md for every assumption.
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
ORDERED = ("spread", "pierce", "bounce", "burst")  # the mods whose slot order matters in sequence mode
TWO_PI = 2.0 * math.pi


def _merge(a, b):
    for k, v in b.items():
        if isinstance(v, dict) and isinstance(a.get(k), dict):
            _merge(a[k], v)
        else:
            a[k] = v


def load_data(overrides=None, path=None):
    """data.json, plus optional overrides (a dict or a json path) merged on top."""
    with open(path or os.path.join(HERE, "data.json"), encoding="utf-8") as f:
        D = json.load(f)
    if overrides:
        if isinstance(overrides, str):
            with open(overrides, encoding="utf-8") as f:
                overrides = json.load(f)
        _merge(D, overrides)
    M = {k: dict(v) for k, v in D["mods"].items()}
    M.update({k: dict(v) for k, v in D["mods_extended"].items() if not k.startswith("_")})
    D["M"] = M
    sk = D["skills"]
    half = sk["ref_half_width_m"] / sk["ref_m"]
    for k, v in sk.items():
        if isinstance(v, dict):
            v["sigma"] = half / NormalDist().inv_cdf((1.0 + v["on_target"]) / 2.0)
    return D


def fits(D, frame, mod, slots):
    """A mod fits a frame when they share an attack type; a 'rides' mod also fits when a burst or a kill blast is slotted."""
    m = D["M"][mod]
    if frame_kind(D, frame) in m.get("not_on", ()):  # limit by KIND: e.g. pierce and bounce are bullet mods, not for the launcher
        return False
    if set(m["fits"]) & set(D["frames"][frame]["types"]):
        return True
    return bool(m.get("rides")) and ("burst" in slots or "kill_blast" in slots)


def frame_kind(D, frame):
    """the code path a frame uses: 'pistol' (any magazine gun, the rifle too), 'launcher' or 'axe'"""
    return D["frames"][frame].get("model", frame)


def wrap(a):
    return (a + math.pi) % TWO_PI - math.pi


# ---------------------------------------------------------------- scenario layouts
_layouts = {}


def layout(D, scen, seed):
    key = (id(D), scen, seed)
    got = _layouts.get(key)
    if got is not None:
        return got
    rng = random.Random(1000003 * seed + zlib.crc32(scen.encode()))
    S = D["scenarios"][scen]
    rows = []  # theta, r0, kind, t0
    kind = S["kind"]
    if kind == "ring":
        n = S["n"]
        for i in range(n):
            rows.append((TWO_PI * i / n + rng.uniform(-0.03, 0.03), S["r"] + rng.uniform(-1.0, 1.0), "swarm", 0.0))
    elif kind == "rush":
        for w in range(S["waves"]):
            d = rng.gauss(0.0, S["dir_sd"])
            cx, cy = S["r"] * math.cos(d), S["r"] * math.sin(d)
            for i in range(S["n"]):
                a, rr = i * 2.39996, 0.45 * math.sqrt(i + 0.5)  # the code's clump
                x, y = cx + math.cos(a) * rr, cy + math.sin(a) * rr
                rows.append((math.atan2(y, x), math.hypot(x, y), "swarm", w * S["every_s"]))
    elif kind == "line":
        n = S["n"]
        for i in range(n):
            x, y = S["r"], (i - (n - 1) / 2.0) * S["gap_m"]
            rows.append((math.atan2(y, x), math.hypot(x, y), "swarm", 0.0))
    elif kind == "big":
        rows.append((0.0, S["r"], "big", 0.0))
    elif kind == "siege":
        groups = S["n"] // S["file"]
        for g in range(groups):
            base = (g % 3) * TWO_PI / 3.0 + rng.gauss(0.0, S["side_sd"])
            for k in range(S["file"]):
                r0 = S["r"] + k * S["file_gap_m"]
                rows.append((base + rng.gauss(0.0, 0.3) / r0, r0, "swarm", g * S["over_s"] / groups))
        rows.append((rng.gauss(0.0, S["side_sd"]), S["r"], "breaker", S["breaker_t"]))
    elif kind == "thaw":
        # the played siege (SwarmSleeper.cs, origin/survival/siege-join): a thaw at full warmth; pulses from pulse_from, faster and
        # bigger with the thaw; a wave splits into groups from up to 'sides' sides; clumps and lines by turns; a group shares a speed
        lerp = lambda a, b, u: a + (b - a) * u
        t, pulses, spawned = S["pulse_from"] * S["thaw_s"], 0, 0
        while t <= S["thaw_s"] + 1e-9:  # at thaw 1 the core is taken: the waves stop
            thaw = t / S["thaw_s"]
            x = min(1.0, max(0.0, (thaw - S["pulse_from"]) / (1.0 - S["pulse_from"])))
            pulses += 1
            wave = min(int(round(lerp(S["wave"][0], S["wave"][1], x ** S["wave_pow"]))), S["total_max"] - spawned)
            if wave > 0:
                groups = max(1, -(-wave // S["group_max"])); sides = min(groups, S["sides_max"])
                a0, left = rng.uniform(0.0, TWO_PI), wave
                for gi in range(groups):
                    size = -(-left // (groups - gi)); left -= size
                    side = a0 + (gi % sides) * TWO_PI / sides + math.radians(rng.uniform(-18.0, 18.0))
                    r = rng.uniform(*S["spawn_m"]) + (gi // sides) * 7.0
                    cx, cy = r * math.cos(side), r * math.sin(side)
                    ux, uy = -math.cos(side), -math.sin(side)   # toward the player
                    sx, sy = -uy, ux                              # across
                    sp = rng.uniform(*D["enemies"][S["swarm"]]["speed"])
                    line = (pulses + gi) % 3 == 0
                    for i in range(size):
                        if line:
                            lat, lon = (i - (size - 1) * 0.5) * S["apart_m"] * 1.15, rng.uniform(-0.25, 0.25)
                        else:
                            rr, ang = S["apart_m"] * 0.62 * math.sqrt(i), i * 2.39996
                            lat, lon = math.cos(ang) * rr, math.sin(ang) * rr
                        px, py = cx + sx * lat + ux * lon, cy + sy * lat + uy * lon
                        rows.append((math.atan2(py, px), math.hypot(px, py), S["swarm"], t, sp * rng.uniform(0.97, 1.03)))
                spawned += wave
            if S["breakers_max"] > 0 and thaw >= S["breaker_from"] and pulses % S["breaker_every"] == 0:
                side = rng.uniform(0.0, TWO_PI)  # drawn after the wave, so the swarm is the same with and without breakers
                rows.append((side, rng.uniform(*S["spawn_m"]) + 8.0, S["breaker"], t + 1e-4 * pulses))
            t += lerp(S["first_every_s"], S["last_every_s"], x ** S["pulse_pow"])
    E = D["enemies"]
    small = lambda k: E[k].get("small", k == "swarm")
    th = np.array([r[0] for r in rows])
    out = dict(
        TH=th, CX=np.cos(th), CY=np.sin(th), R0=np.array([r[1] for r in rows]),
        SPD=np.array([r[4] if len(r) > 4 else rng.uniform(*E[r[2]]["speed"]) for r in rows]), T0=np.array([r[3] for r in rows]),
        RAD=np.array([E[r[2]]["rad"] for r in rows]), CON=np.array([E[r[2]]["contact_m"] for r in rows]),
        hp=[float(E[r[2]]["hp"]) for r in rows], bite=[E[r[2]]["bite"] for r in rows],
        stays=[E[r[2]]["stays"] for r in rows], bite_s=[E[r[2]].get("bite_s", 1.0) for r in rows],
        big=[i for i, r in enumerate(rows) if not small(r[2])], n=len(rows), cap=S["cap_s"],
        PRI=np.array([1.0 if E[r[2]].get("pri", E[r[2]]["stays"]) else 0.0 for r in rows]),
        arm=[E[r[2]].get("armour", 1.0) for r in rows],
        cyc=[E[r[2]] if E[r[2]].get("wind_s") else None for r in rows],  # a breaker that winds up and charges (the played siege)
        big_max=S.get("breakers_max", 0),
    )
    _layouts[key] = out
    return out


# ---------------------------------------------------------------- one run
class Sim:
    def __init__(s, D, frame, slots, mode, scen, skill, seed):
        s.D, s.frame, s.mode = D, frame, mode
        M, F, P = D["M"], D["frames"][frame], D["player"]
        s.kind = F.get("model", frame)
        s.F, s.M = F, M
        n = Counter(slots)
        g = lambda k: n.get(k, 0)
        s.n_spread, s.n_pierce, s.n_bounce, s.n_burst, s.n_area = g("spread"), g("pierce"), g("bounce"), g("burst"), g("area")
        s.n_kb, s.n_fork, s.n_ling, s.n_frenzy = g("kill_blast"), g("fork"), g("linger"), g("frenzy")
        s.seq = [m for m in slots if m in ORDERED]
        # global numbers
        s.dm = (M["kill_blast"]["hit"] ** g("kill_blast") * M["cull"]["hit"] ** g("cull") * M["fork"]["hit"] ** g("fork")
                * M["heavy"]["dmg"] ** g("heavy") * M["rapid"]["dmg"] ** g("rapid"))
        s.iv = M["heavy"]["interval"] ** g("heavy") * M["rapid"]["interval"] ** g("rapid") * M["frenzy"]["base_interval"] ** g("frenzy")
        s.area_mult = M["area"]["area"] ** g("area") * M["focus"]["area"] ** g("focus")
        s.area_dmg = M["area"]["dmg"] ** g("area") * M["focus"]["dmg"] ** g("focus")
        s.ling_mult = M["linger"]["dmg"] ** g("linger")
        s.cull = M["cull"]["share"] * g("cull")
        s.kb_life, s.kb_r = M["kill_blast"]["life"] * g("kill_blast"), M["kill_blast"]["r"]
        s.sp_dmg, s.sp_per = M["spread"]["dmg"], M["spread"]["per"]
        s.pi_cost = M["pierce"]["cost"]
        s.bo_carry, s.bo_range = M["bounce"]["carry"], M["bounce"]["range_m"]
        b = M["burst"]
        s.b_hit, s.b_blast, s.b_r, s.b_rper = b["hit"], b["blast"], b["r"], b["r_per"]
        s.n_pb, s.n_ls = g("point_blank"), g("long_shot")
        s.dist_on = (s.n_pb + s.n_ls) > 0
        s.once = bool(D["rules"].get("burst_once_per_shot"))
        s.shared = bool(D["rules"].get("pull_shared_hits"))
        s.sweep_bare = bool(D["rules"].get("axe_sweeps_bare"))
        s.turn_w, s.big_pri = D["sim"]["turn_w_m_per_rad"], D["sim"]["big_priority_m"]
        s.self_x = P["self_x"]
        # skill
        K = D["skills"][skill]
        s.sigma, s.eye, s.aim_rad, s.react, s.swing_err, s.lead_k = K["sigma"], K["eye"], K["aim_s_per_rad"], K["react_s"], K["swing_err_s"], K["lead"]
        s.sigma *= F.get("aim_x", 1.0)  # a frame's own aim error (automatic fire walks)
        s.vent_p = K.get("vent", 0.0)
        for m in set(slots):  # two plain drawbacks any mod may carry: "slow" (fire interval x) and "wild" (aim error x)
            s.iv *= M[m].get("slow", 1.0) ** g(m)
            s.sigma *= M[m].get("wild", 1.0) ** g(m)
        s.rng = random.Random(seed * 7919 + zlib.crc32((frame + scen + skill).encode()))
        # enemies
        L = layout(D, scen, seed)
        s.TH, s.CX, s.CY, s.R0, s.SPD, s.T0, s.RAD, s.CON = L["TH"], L["CX"], L["CY"], L["R0"], L["SPD"], L["T0"], L["RAD"], L["CON"]
        s.N = L["n"]
        s.hp = list(L["hp"]); s.maxhp = L["hp"]; s.bite, s.stays, s.bite_s = L["bite"], L["stays"], L["bite_s"]
        s.big = L["big"][0] if L["big"] else -1
        s.bigs = set(L["big"]); s.big_kills = 0; s.big_max = L["big_max"]; s.big_live = 0
        s.ARM, s.CYC = L["arm"], L["cyc"]
        s.armoured = any(a < 1.0 for a in s.ARM)
        s.vent = {}
        s.rng2 = random.Random(seed * 104729 + 17)  # the vent and the dodge: their own stream
        s.PRI = L["PRI"] * s.big_pri
        s.cap = L["cap"]
        s.alive = [True] * s.N
        s.ALIVE = np.ones(s.N, dtype=bool)
        s.H = np.zeros(s.N, dtype=bool)
        s.BH = [0] * s.N
        s.W2 = (s.bo_range + s.RAD) ** 2
        s.pt = -1.0
        # state
        s.t = 0.0
        s.hq = []; s.cnt = 0
        s.remaining = s.N; s.n_active = 0; s.busy = 0.0; s.busy_since = 0.0
        s.kills = s.bites = s.downs = s.shots = s.reloads = s.blasts = 0
        s.dry = 0.0; s.self_hurt = 0.0
        s.php = float(P["hp"]); s.pmax = float(P["hp"]); s.last_hurt = -99.0; s.regen_wait, s.regen = P["regen_wait_s"], P["regen_per_s"]
        s.fx = 0; s.fx_max = 0; s.fx_sum = 0; s.pull_id = 0
        s.kq = []; s.frz = []; s.patches = {}; s.patch_id = 0
        s.dealt_big = 0.0; s.big_dead_t = -1.0; s.big_first_t = -1.0; s.touched = 0
        s.idle = False; s.ready_t = 0.0; s.face = 0.0
        s.used = 0
        s.reload_t = 0.0; s.first_down = -1.0; s.max_active = 0; s.taken = 0.0; s.hits_taken = 0
        s.carried = F.get("carried", 0); s.carried_t = -1.0
        if s.kind == "pistol":
            s.mag = F["mag"]; s.interval0 = F["pull_s"]; s.stock0 = F["mags_start"]
        elif s.kind == "launcher":
            s.interval0 = F["reload_s"]; s.stock0 = F["shells_start"]
        else:
            s.interval0 = F["swing_s"]
        s.clear_t = -1.0

    # ------------------------------------------------ small tools
    def push(s, t, typ, a=None):
        s.cnt += 1
        heapq.heappush(s.hq, (t, s.cnt, typ, a))

    def positions(s, t):
        if t == s.pt:
            return
        dt = t - s.T0
        r = s.R0 - s.SPD * dt
        np.maximum(r, s.CON, out=r)
        s.R = r; s.X = r * s.CX; s.Y = r * s.CY; s.SP = dt >= 0.0; s.pt = t

    def frenzy(s):
        if not s.n_frenzy:
            return 1.0
        t = s.t
        s.frz = [e for e in s.frz if e > t]
        f = s.M["frenzy"]
        return 1.0 + f["per_kill"] * s.n_frenzy * min(len(s.frz), f["max"])

    def dist_mult(s, d):
        k = 1.0
        for name, n in (("point_blank", s.n_pb), ("long_shot", s.n_ls)):
            if n:
                m = s.M[name]
                u = min(1.0, max(0.0, (d - m["near_m"]) / (m["far_m"] - m["near_m"])))
                k *= (m["near"] + (m["far"] - m["near"]) * u) ** n
        return k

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
            s.taken += h; s.hits_taken += 1
        if s.php <= 0.0:
            s.downs += 1; s.php = s.pmax
            if s.first_down < 0:
                s.first_down = t

    def gone(s, i):
        s.alive[i] = False; s.ALIVE[i] = False
        s.remaining -= 1; s.n_active -= 1
        if s.n_active == 0:
            s.busy += s.t - s.busy_since

    def dmg(s, i, d, direct=False):
        if not s.alive[i]:
            return
        if s.armoured and s.ARM[i] < 1.0:
            # the shell takes a share; only a bullet on the open vent (in the wind-up) does it all
            if not (direct and s.vent.get(i) and s.rng2.random() < s.vent_p):
                d *= s.ARM[i]
        h = s.hp[i] - d
        dead = h <= s.cull * s.maxhp[i] + 1e-9
        if i == s.big:
            s.dealt_big += s.hp[i] if dead else d  # a cull is credited with the life it skips
            if s.big_first_t < 0:
                s.big_first_t = s.t
        if dead:
            s.kills += 1
            if i == s.big:
                s.big_dead_t = s.t
            if i in s.bigs:
                s.big_kills += 1
                if s.CYC[i]:
                    s.big_live -= 1
            s.gone(i)
            if s.n_frenzy:
                s.frz.append(s.t + s.M["frenzy"]["dur_s"])
            if s.n_kb:
                s.kq.append(i)
        else:
            s.hp[i] = h

    def blow(s, px, py, R, d, ex=-1, hurts=False, patch=True, kb=False, burst=0):
        """a blast: every body in R takes d (not 'ex'). burst = the pull this burst blast belongs to (0 = not a burst's blast):
        with the rule burst_once_per_shot a body takes one burst blast per pull."""
        s.fx += 1; s.blasts += 1
        dx = s.X - px; dy = s.Y - py
        lim = R + s.RAD
        m = s.ALIVE & s.SP & (dx * dx + dy * dy <= lim * lim)
        once = s.once and burst
        for j in np.nonzero(m)[0].tolist():
            if j == ex:
                continue
            if once:
                if s.BH[j] == burst:
                    continue
                s.BH[j] = burst
            s.dmg(j, d)
        if hurts:
            dd = math.hypot(px, py); reach = R + 0.5
            if dd < reach:
                s.hurt(d * s.self_x * (1.0 - dd / reach), True)
        if patch and s.n_ling:
            L = s.M["linger"]
            if len(s.patches) >= L["max_patches"]:
                del s.patches[min(s.patches)]
            s.patch_id += 1
            s.patches[s.patch_id] = [px, py, R, d * L["dps"] * s.n_ling * L["tick_s"], int(round(L["dur_s"] / L["tick_s"]))]
            s.push(s.t + L["tick_s"], 5, s.patch_id)

    def drain(s):
        kq = s.kq
        while kq:
            v = kq.pop()
            s.blow(float(s.X[v]), float(s.Y[v]), s.kb_r * s.area_mult, s.maxhp[v] * s.kb_life * s.area_dmg, v, False, False, True)

    def ray(s, ox, oy, c, sn, rng, skip_hit):
        dx = s.X - ox; dy = s.Y - oy
        al = dx * c + dy * sn
        pe = dy * c - dx * sn
        m = s.ALIVE & s.SP & (al > 0.05) & (al < rng) & (np.abs(pe) < s.RAD)
        if skip_hit:
            m &= ~s.H
        idx = np.nonzero(m)[0]
        if len(idx) > 1:
            idx = idx[np.argsort(al[idx])]
        return idx.tolist()

    def nearest(s, px, py, k=1, rmin=0.2, use_hit=True):
        dx = s.X - px; dy = s.Y - py
        d2 = dx * dx + dy * dy
        m = s.ALIVE & s.SP & (d2 > rmin * rmin) & (d2 <= s.W2)
        if use_hit:
            m &= ~s.H
        if not m.any():
            return -1 if k == 1 else []
        d2 = np.where(m, d2, 1e18)
        if k == 1:
            return int(d2.argmin())
        order = np.argsort(d2)[:k].tolist()
        return [j for j in order if m[j]]

    def behind(s, last, ux, uy):
        """the axe's pierce: the nearest un-hit body within behind_m of the last one, inside 40 deg of the swing's direction"""
        dx = s.X - s.X[last]; dy = s.Y - s.Y[last]
        d = np.sqrt(dx * dx + dy * dy)
        F = s.F
        m = s.ALIVE & s.SP & ~s.H & (d > 1e-3) & (d <= F["behind_m"]) & (dx * ux + dy * uy >= d * math.cos(math.radians(F["behind_deg"])))
        if not m.any():
            return -1
        return int(np.where(m, d, 1e18).argmin())

    # ------------------------------------------------ fixed order (today's code)
    def land(s, i, bounces, dmg, nb, weak, bullet=False):
        """a hit on a body, its burst, then its bounces (LoopGun.Land). dmg = before the burst's cut."""
        direct = s.dist_on and s.kind == "pistol"
        while True:
            s.H[i] = True; s.fx += 1
            hit = dmg
            if nb:
                hit *= s.b_hit ** nb
            if weak:
                hit *= s.F["weak_x"]
            if direct:
                hit *= s.dist_mult(float(s.R[i]))
            s.dmg(i, hit, bullet)
            if nb:
                s.blow(float(s.X[i]), float(s.Y[i]), (s.b_r + (nb - 1) * s.b_rper) * s.area_mult, hit * s.b_blast * s.area_dmg * s.ling_mult, i, burst=s.pull_id)
            if bounces <= 0:
                return
            j = s.nearest(float(s.X[i]), float(s.Y[i]))
            if j < 0:
                return
            i = j; bounces -= 1; dmg *= s.bo_carry; weak = False; bullet = False

    # ------------------------------------------------ slot sequence
    def impact(s, b, ux, uy, dmg, ptr, nb, weak, axe):
        """Sequence mode. The body takes the hit (and the burst, if one is already live). Then the projectile reads its next slots:
        burst = goes live from here on (and pops here if it was not live); pierce / bounce / spread = moves the projectile on.
        A move with no target ends the projectile. Slots left over are wasted."""
        seq = s.seq; nseq = len(seq)
        while True:
            s.H[b] = True; s.fx += 1
            hit = dmg * (s.b_hit ** nb if nb else 1.0) * (s.F["weak_x"] if weak else 1.0)
            s.dmg(b, hit)
            bx, by = float(s.X[b]), float(s.Y[b])
            if nb:
                s.blow(bx, by, (s.b_r + (nb - 1) * s.b_rper) * s.area_mult, hit * s.b_blast * s.area_dmg, b, burst=s.pull_id)
            moved = False
            while ptr < nseq:
                m = seq[ptr]; ptr += 1
                if m == "burst":
                    nb += 1
                    if nb == 1:
                        s.blow(bx, by, s.b_r * s.area_mult, dmg * s.b_hit * s.b_blast * s.area_dmg, b, burst=s.pull_id)
                    continue
                if m == "pierce":
                    if axe:
                        j = s.behind(b, ux, uy)
                    else:
                        lst = s.ray(bx, by, ux, uy, s.F["range_m"], True)
                        j = lst[0] if lst else -1
                    if j < 0:
                        return
                    dmg *= 1.0 - s.pi_cost; b = j; moved = True
                    break
                if m == "bounce":
                    j = s.nearest(bx, by)
                    if j < 0:
                        return
                    dx, dy = float(s.X[j]) - bx, float(s.Y[j]) - by
                    dd = math.hypot(dx, dy) or 1.0
                    ux, uy = dx / dd, dy / dd
                    dmg *= s.bo_carry; b = j; moved = True
                    break
                if m == "spread":
                    js = s.nearest(bx, by, 1 + s.sp_per)
                    if not js:
                        return
                    dmg *= s.sp_dmg
                    for j in js:
                        s.H[j] = True
                    for j in js:
                        dx, dy = float(s.X[j]) - bx, float(s.Y[j]) - by
                        dd = math.hypot(dx, dy) or 1.0
                        s.impact(j, dx / dd, dy / dd, dmg, ptr, nb, False, axe)
                    return
            if not moved:
                return
            weak = False

    def lead(s):
        """sequence mode at the muzzle: the leading spreads fan out, the leading bursts are live from the first hit"""
        ptr = fan = nb = 0
        seq = s.seq
        while ptr < len(seq) and seq[ptr] in ("spread", "burst"):
            if seq[ptr] == "spread":
                fan += 1
            else:
                nb += 1
            ptr += 1
        return ptr, fan, nb

    # ------------------------------------------------ the pistol
    def fire_pistol(s, tgt):
        F = s.F
        phi = float(s.TH[tgt]) + s.rng.gauss(0.0, s.sigma)
        seqm = s.mode == "seq"
        if seqm:
            ptr, fan, nb = s.lead()
        else:
            fan, nb = s.n_spread, s.n_burst
        many = 1 + s.sp_per * fan
        base = F["damage"] * s.dm * s.sp_dmg ** fan
        step = math.radians(s.M["spread"]["deg"])
        for p in range(many):
            a = phi + (p - (many - 1) * 0.5) * step
            c, sn = math.cos(a), math.sin(a)
            if p == 0 or not s.shared:
                s.H[:] = False
            s.fx += 1
            lst = s.ray(0.0, 0.0, c, sn, F["range_m"], s.shared)
            if not lst:
                continue
            weak = s.rng.random() < s.eye
            if seqm:
                s.impact(lst[0], c, sn, base, ptr, nb, weak, False)
                continue
            pierce, dmg, last = s.n_pierce, base, -1
            for b in lst:
                if s.H[b]:
                    continue
                s.land(b, s.n_bounce, dmg, nb, weak, True); weak = False
                last = b
                if pierce <= 0:
                    break
                pierce -= 1; dmg *= 1.0 - s.pi_cost
            if s.n_fork and last >= 0:
                fk = s.M["fork"]
                lx, ly = float(s.X[last]), float(s.Y[last])
                for k in range(1, s.n_fork + 1):
                    for sg in (-1.0, 1.0):
                        a2 = a + sg * math.radians(fk["deg"]) * k / s.n_fork
                        l2 = s.ray(lx, ly, math.cos(a2), math.sin(a2), fk["range_m"], True)
                        s.fx += 1
                        if l2:
                            s.land(l2[0], 0, dmg * fk["dmg"], nb, False)
        s.drain()
        s.mag -= 1
        t = s.t
        if s.carried and s.shots == s.carried:
            s.carried_t = t
        if s.mag <= 0:
            s.ready_t = s.reload(t)
        else:
            s.ready_t = t + max(F["min_shot_s"], s.interval0 * s.iv / s.frenzy())

    def reload(s, t):
        """a fresh magazine / shell: from the carried stock, which the pile tops up by one every pile_every_s (the player stands by the pile)"""
        F = s.F
        s.used += 1
        t_have = (s.used - s.stock0) * F["pile_every_s"]
        if t_have > t:
            s.dry += t_have - t; t = t_have
        s.reloads += 1
        if s.kind == "pistol":
            s.mag = F["mag"]
            if s.n_active > 0:
                s.reload_t += F["reload_s"]
            return t + F["reload_s"]
        return t + F["reload_s"] * s.iv / s.frenzy()

    # ------------------------------------------------ the launcher
    def pick_dense(s):
        m = s.ALIVE & s.SP
        idx = np.nonzero(m)[0]
        r = s.R[idx] - s.PRI[idx]
        order = np.argsort(r)[:10]
        cand = idx[order]; cand = cand[r[order] <= float(r.min()) + 6.0]
        R = s.F["blast_r"] * s.area_mult
        dx = s.X[cand][:, None] - s.X[idx][None, :]; dy = s.Y[cand][:, None] - s.Y[idx][None, :]
        cnt = (dx * dx + dy * dy <= R * R).sum(axis=1)
        return int(cand[int(cnt.argmax())])  # ties: the nearest (cand is sorted by distance)

    def fire_launcher(s, tgt):
        F = s.F
        d = float(s.R[tgt])
        tof = max(0.15, d / F["shell_speed"])
        rl = max(d - float(s.SPD[tgt]) * tof * s.lead_share(tgt), float(s.CON[tgt]))
        lat = s.rng.gauss(0.0, s.sigma * rl)
        dep = s.rng.gauss(0.0, min(s.sigma * rl * rl / F["aim_height_m"], F["range_err_cap"] * rl))
        ad = max(1.5, rl + dep)
        ath = float(s.TH[tgt]) + lat / max(rl, 1.0)
        if s.mode == "seq":
            ptr, fan, nb = s.lead()
            pi = 0
            while ptr < len(s.seq) and s.seq[ptr] == "pierce":
                pi += 1; ptr += 1
            bo = 0
        else:
            ptr, fan, nb, pi, bo = 0, s.n_spread, s.n_burst, s.n_pierce, s.n_bounce
        many = 1 + s.sp_per * fan
        K = s.dm * s.sp_dmg ** fan
        step = math.radians(s.M["spread"]["shell_deg"])
        for p in range(many):
            a = ath + (p - (many - 1) * 0.5) * step
            s.fx += 1
            s.push(s.t + ad / F["shell_speed"], 3, (ad * math.cos(a), ad * math.sin(a), K, bo, pi, nb, ptr, True, a, s.pull_id))
        s.ready_t = s.reload(s.t)

    def pick(s):
        """the target: the nearest, but a turn costs (the player sweeps along a front) and a big one comes first"""
        sc = s.R + s.turn_w * np.abs((s.TH - s.face + math.pi) % TWO_PI - math.pi) - s.PRI
        return int(np.where(s.ALIVE & s.SP, sc, 1e18).argmin())

    def lead_share(s, tgt):
        return 0.0 if s.stays[tgt] and s.R[tgt] <= s.CON[tgt] + 1e-6 else s.lead_k

    def skip_target(s, px, py, k=1):
        rmin = s.F["skip_min_x"] * s.F["blast_r"] * s.area_mult
        return s.nearest(px, py, k, rmin, False)

    def hop(s, px, py, j, K, bo, nb, ptr, pid):
        F = s.F
        bd = math.hypot(float(s.X[j]) - px, float(s.Y[j]) - py)
        T = F["hop_s"] * min(1.6, max(0.7, bd / 6.0))
        s.fx += 1
        s.push(s.t + T, 3, (float(s.X[j]), float(s.Y[j]), K, bo, 0, nb, ptr, False, 0.0, pid))

    def detonate(s, a):
        px, py, K, bo, pi, nb, ptr, approach, ang, pid = a
        F = s.F
        s.positions(s.t)
        if approach:
            c, sn = math.cos(ang), math.sin(ang)
            ad = math.hypot(px, py)
            al = s.X * c + s.Y * sn; pe = s.Y * c - s.X * sn
            m = s.ALIVE & s.SP & (al >= ad - F["approach_m"]) & (al <= ad) & (np.abs(pe) < s.RAD + F["shell_r"])
            idx = np.nonzero(m)[0]
            if len(idx) > 1:
                idx = idx[np.argsort(al[idx])]
            for b in idx.tolist():
                if pi > 0:
                    pi -= 1; s.fx += 1
                    s.dmg(b, F["shell_hit_dmg"] * K); K *= 1.0 - s.pi_cost
                else:
                    px, py = float(s.X[b]), float(s.Y[b])
                    break
        Kd = K * s.dist_mult(math.hypot(px, py)) if s.dist_on else K
        main = F["blast_dmg"] * Kd * s.area_dmg * s.ling_mult * (s.b_hit ** nb if nb else 1.0)
        s.blow(px, py, F["blast_r"] * s.area_mult, main, -1, True)
        s.seconds(px, py, main, nb, pid)
        if s.mode == "seq":
            seq = s.seq
            while ptr < len(seq):
                m = seq[ptr]; ptr += 1
                if m == "burst":
                    nb += 1
                    if nb == 1:
                        s.seconds(px, py, main * s.b_hit, 1, pid)
                elif m == "bounce":
                    j = s.skip_target(px, py)
                    if j >= 0:
                        s.hop(px, py, j, K * s.bo_carry, 0, nb, ptr, pid)
                    break
                elif m == "spread":
                    for j in s.skip_target(px, py, 1 + s.sp_per):
                        s.hop(px, py, j, K * s.sp_dmg, 0, nb, ptr, pid)
                    break
                # a pierce read after a detonation does nothing
        else:
            if s.n_fork and approach:
                fk = s.M["fork"]
                for k in range(1, s.n_fork + 1):
                    for sg in (-1.0, 1.0):
                        a2 = ang + sg * math.radians(fk["deg"]) * k / s.n_fork
                        s.fx += 1
                        s.push(s.t + 0.2, 3, (px + fk["launcher_m"] * math.cos(a2), py + fk["launcher_m"] * math.sin(a2), K * fk["dmg"], 0, 0, nb, 0, False, 0.0, pid))
            if bo > 0:
                j = s.skip_target(px, py)
                if j >= 0:
                    s.hop(px, py, j, K * s.bo_carry, bo - 1, nb, 0, pid)
        s.drain()

    def seconds(s, px, py, main, nb, pid):
        F = s.F
        for _ in range(F["second_per_burst"] * nb):
            rr = F["second_spread_m"] * s.area_mult * math.sqrt(s.rng.random()); aa = s.rng.uniform(0.0, TWO_PI)
            s.push(s.t + s.rng.uniform(*F["second_delay_s"]), 4, (px + rr * math.cos(aa), py + rr * math.sin(aa), main * s.b_blast, F["second_r"] * s.area_mult, pid))

    # ------------------------------------------------ the axe
    def fire_axe(s, tgt):
        F = s.F
        reach = F["reach_m"] * s.area_mult
        cone = math.radians(min(F["cone_max_deg"], F["cone_deg"] * s.area_mult))
        face = float(s.TH[tgt]) + s.rng.gauss(0.0, s.sigma * s.D["sim"]["axe_face_x"])
        dth = np.abs((s.TH - face + math.pi) % TWO_PI - math.pi)
        arc = s.ALIVE & s.SP & (s.R - s.RAD + 0.25 <= reach) & (dth <= cone * 0.5)
        if s.n_area > 0 or s.sweep_bare:
            first = np.nonzero(arc)[0].tolist()
        else:
            first = [int(np.where(arc, s.R, 1e18).argmin())] if arc.any() else []
        s.ready_t = s.t + s.interval0 * s.iv / s.frenzy()
        if not first:
            return
        sw = F["damage"] * s.area_dmg * s.dm
        s.H[:] = False
        seqm = s.mode == "seq"
        if seqm:
            ptr, _, nb = s.lead()
        for d in first:
            if s.H[d]:
                continue
            ux, uy = float(s.CX[d]), float(s.CY[d])
            if seqm:
                s.impact(d, ux, uy, sw, ptr, nb, False, True)
                continue
            s.land(d, s.n_bounce, sw, s.n_burst, False)
            last, dm_ = d, sw
            for _ in range(s.n_pierce):
                nbr = s.behind(last, ux, uy)
                if nbr < 0:
                    break
                dm_ *= 1.0 - s.pi_cost
                s.land(nbr, 0, dm_, s.n_burst, False); last = nbr
        s.drain()

    # ------------------------------------------------ the run
    def fire(s, aimed):
        if s.n_active == 0:
            s.idle = True
            if s.kind == "pistol" and s.mag < s.F["mag"]:
                s.ready_t = s.reload(s.t)  # a quiet moment: a fresh magazine
            return
        t = s.t
        s.positions(t)
        if s.kind == "launcher":
            tgt = s.pick_dense()
        else:
            tgt = s.pick()
        if s.kind == "axe":
            tgt = int(np.where(s.ALIVE & s.SP, s.R - s.RAD, 1e18).argmin())
            reach = s.F["reach_m"] * s.area_mult
            gap = float(s.R[tgt] - s.RAD[tgt]) + 0.25
            if gap > reach:  # nothing in reach: time the swing to meet the first one in
                meet = t + (gap - reach * s.D["sim"]["axe_meet_x"]) / float(s.SPD[tgt]) + abs(s.rng.gauss(0.0, s.swing_err))
                s.push(max(meet, t + 0.02), 2, False)
                return
        if not aimed:
            d = abs(wrap(float(s.TH[tgt]) - s.face))
            if d > s.D["sim"]["turn_free_rad"]:
                s.face = float(s.TH[tgt])
                s.push(t + d * s.aim_rad, 2, True)
                return
        s.face = float(s.TH[tgt])
        if s.fx > s.fx_max:
            s.fx_max = s.fx
        s.fx_sum += s.fx; s.fx = 0
        s.pull_id += 1; s.shots += 1
        if s.kind == "pistol":
            s.fire_pistol(tgt)
        elif s.kind == "launcher":
            s.fire_launcher(tgt)
        else:
            s.fire_axe(tgt)
        s.push(s.ready_t, 2, False)

    def run(s):
        spawns = Counter(s.T0.tolist())
        for t0, c in spawns.items():
            s.push(t0, 0, c)
        arr = (s.T0 + (s.R0 - s.CON) / s.SPD).tolist()
        for i in range(s.N):
            s.push(arr[i], 1, i)
            if s.CYC[i]:
                s.push(float(s.T0[i]), 6, i)
        first = s.F["swing_s"] * s.F["hit_at"] * s.iv if s.kind == "axe" else 0.0
        s.idle = True; s.ready_t = first
        hq = s.hq
        while hq:
            t, _, typ, a = heapq.heappop(hq)
            if t > s.cap:
                break
            s.t = t
            if typ == 2:
                s.fire(a)
            elif typ == 1:
                if s.alive[a] and s.CYC[a]:
                    s.vent[a] = True; s.PRI[a] = s.CYC[a].get("vent_pri_m", s.big_pri)  # it stops and winds up: the vent is open
                    s.push(t + s.CYC[a]["wind_s"], 7, (a, 1))
                elif s.alive[a]:
                    s.hurt(s.bite[a]); s.touched = 1
                    if s.stays[a]:
                        s.push(t + s.bite_s[a], 1, a)
                    else:
                        s.bites += 1; s.gone(a)
            elif typ == 0:
                if s.n_active == 0:
                    s.busy_since = t
                s.n_active += a
                if s.n_active > s.max_active:
                    s.max_active = s.n_active
                if s.idle:
                    s.idle = False
                    s.push(max(s.ready_t, t + s.react), 2, False)
            elif typ == 3:
                s.detonate(a)
            elif typ == 4:
                s.positions(t)
                s.blow(a[0], a[1], a[3], a[2], -1, True, burst=a[4])
                s.drain()
            elif typ == 6:  # a breaker comes: only if fewer than the most alive at once
                if s.big_live >= s.big_max:
                    s.bigs.discard(a); s.gone(a)
                else:
                    s.big_live += 1
            elif typ == 7:  # the breaker's round: wind-up (vent open) -> charge -> hit (or dodged) -> recover -> wind-up
                i, ph = a
                if s.alive[i]:
                    c = s.CYC[i]
                    if ph == 0:
                        s.vent[i] = True; s.PRI[i] = c.get("vent_pri_m", s.big_pri)
                        s.push(t + c["wind_s"], 7, (i, 1))
                    elif ph == 1:
                        s.vent[i] = False; s.PRI[i] = 0.0
                        s.push(t + float(s.CON[i]) / c["charge_ms"], 7, (i, 2))
                    else:
                        if s.rng2.random() >= c["dodge"]:
                            s.hurt(s.bite[i]); s.touched = 1
                        s.push(t + c["recover_s"], 7, (i, 0))
            elif typ == 5:
                p = s.patches.get(a)
                if p is not None:
                    s.positions(t)
                    s.blow(p[0], p[1], p[2], p[3], -1, False, False, True)
                    s.drain()
                    p[4] -= 1
                    if p[4] > 0:
                        s.push(t + s.M["linger"]["tick_s"], 5, a)
                    else:
                        del s.patches[a]
            if s.remaining == 0:
                s.clear_t = t
                break
        if s.n_active > 0:
            s.busy += min(s.t, s.cap) - s.busy_since
        if s.fx > s.fx_max:
            s.fx_max = s.fx
        s.fx_sum += s.fx
        end = s.clear_t if s.clear_t >= 0 else s.cap
        if s.big >= 0:
            tb = s.big_dead_t if s.big_dead_t >= 0 else end
            big_dps = s.dealt_big / max(1.0, tb - s.big_first_t) if s.big_first_t >= 0 else 0.0
        else:
            big_dps = 0.0
        return dict(
            clear_t=end, cleared=1.0 if s.clear_t >= 0 else 0.0, kills=s.kills, bites=s.bites, downs=s.downs, shots=s.shots,
            reloads=s.reloads, dry=s.dry, busy=max(s.busy, 0.25), big_dps=big_dps, fx_max=s.fx_max,
            fx_mean=s.fx_sum / max(1, s.shots), self_hurt=s.self_hurt, n=s.N, touched=s.touched,
            big_t=(s.big_dead_t if s.big_dead_t >= 0 else s.cap) if s.big >= 0 else 0.0,
            reload_t=s.reload_t, first_down=s.first_down, max_active=s.max_active, taken=s.taken, hits_taken=s.hits_taken,
            carried_t=s.carried_t, big_kills=s.big_kills, bigs=len(s.bigs), left=s.remaining,
        )


def run_one(D, frame, slots, mode, scen, skill, seed):
    return Sim(D, frame, slots, mode, scen, skill, seed).run()
