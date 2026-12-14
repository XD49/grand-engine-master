"""LAND-RULES-3 (Level Designer, 2026-12-15): revision of the v02 valley map.

1. Burned forest as a patchy burn: dense stands, thin stands, open gaps with stumps, lines along wet ground,
   blowdown strips lying with the wind.
2. The director's first set of ten things drawn strong, the other 40 faint; a "first set" column in the list.
3. A 300 m close-up of the spawn area.

Sketch generator only, not game code. Valley shape = v02 (same seeds 3 and 17).
Out: reports/design/land-rules/land_rules_v03.html + land_rules_v03_map.png + land_rules_v03_closeup.png
Run: python tools/level/ld_land_rules_v03.py
"""
import base64, io, math, os
import numpy as np
from PIL import Image

import ld_land_rules_v01 as v1
import ld_land_rules_v02 as v2
from ld_land_rules_v01 import text, esc, Labels, contour_paths, INK, MID, PAPER, FIRE, FIRE_D, WATER, WATER_D, FONT
from ld_land_rules_v02 import icon, gen_valley, spectral, poisson, TINT, ORDER, hexc, N, SIZE, CELL, DARK, ICE
from ld_land_rules_v03_data import SUBS, ROWS, RULES, FIRST

OUT = v1.OUT
SEEDS = (3, 17)
SHARE = {"gap": 0.20, "thin": 0.40, "dense": 0.40}     # start values, guess
NUM = {}
for _i, _r in enumerate(ROWS, 1):
    NUM.setdefault(_r[8], _i)
NAME = {r[8]: r[1] for r in ROWS}
FAINT_OP = 0.3


def idx(P):
    j = np.clip(((P[:, 0] + SIZE / 2) / CELL).astype(int), 0, N - 1)
    i = np.clip(((P[:, 1] + SIZE / 2) / CELL).astype(int), 0, N - 1)
    return i, j


def jgrid(rng, s, jit, box=SIZE / 2 - 2):
    a = np.arange(-box, box, s)
    X, Y = np.meshgrid(a, a)
    P = np.stack([X.ravel(), Y.ravel()], 1)
    return P + rng.uniform(-jit, jit, P.shape)


def burn_classes(g):
    """0 none, 1 gap (stumps), 2 thin, 3 dense, 4 spawn stand (8-28 m)."""
    rng = np.random.default_rng(g["seed"] + 31)
    bn = spectral(rng, 2.2, fmin=0.02, fmax=0.07)
    B = g["sub"] == "B"
    q1, q2 = np.quantile(bn[B], [SHARE["gap"], SHARE["gap"] + SHARE["thin"]])
    cls = np.zeros(B.shape, int)
    cls[B & (bn < q1)] = 1
    cls[B & (bn >= q1) & (bn < q2)] = 2
    cls[B & (bn >= q2)] = 3
    cls[B & (g["d_spawn"] < 30)] = 4
    return cls


def place_v3(g):
    T = v2.place_things(g)                     # v02 landmarks (same rules)
    cls = burn_classes(g)
    g["cls"] = cls
    rng = np.random.default_rng(g["seed"] + 41)
    sub, water = g["sub"], g["water"]

    def keep(P, m):
        i, j = idx(P)
        return P[m[i, j]]
    dsp = lambda P: np.hypot(P[:, 0] - g["spawn"][0], P[:, 1] - g["spawn"][1])
    T["dense"] = keep(jgrid(rng, 4.5, 1.4), cls == 3)
    T["thin"] = keep(jgrid(rng, 15, 4.5), cls == 2)
    P = jgrid(rng, 6, 1.8); d = dsp(P); P = P[(d > 8) & (d < 28)]
    i, j = idx(P); T["spawnst"] = P[(~water[i, j]) & np.isin(sub[i, j], ["B", "W", "S"]) & (sub[i, j] != "S")]
    T["stump"] = keep(jgrid(rng, 7, 2.5), cls == 1)
    # lines of dead trees along wet ground: creeks + shores
    wl = []
    for c in g["creeks"]:
        xy = c["xy"]
        nr = np.gradient(xy, axis=0); nr = np.stack([-nr[:, 1], nr[:, 0]], 1); nr /= np.linalg.norm(nr, axis=1)[:, None] + 1e-9
        for sgn in (-1, 1):
            wl.append(xy[::2] + sgn * (6 + rng.uniform(-1, 1.5, (len(xy[::2]), 1))) * nr[::2])
    wl = np.concatenate(wl)
    i, j = idx(wl); wl = wl[np.isin(sub[i, j], ["B", "W"]) & ~water[i, j] & (g["t"][i, j] < 5)]
    P = jgrid(rng, 5, 1.2); i, j = idx(P)
    shore = P[(g["d_water"][i, j] > 5) & (g["d_water"][i, j] < 9) & np.isin(sub[i, j], ["B", "W"]) & ~water[i, j]]
    wl = np.concatenate([wl, shore]) if len(shore) else wl
    T["wetline"] = wl[dsp(wl) > 8]
    # blowdown strips, logs lie with the wind
    wind = np.array([-g["ca"], -g["sa"]]); wang = math.atan2(wind[1], wind[0])
    centres = poisson(rng, 4000, 110, lambda p: cls[v2.cell(g, *p)] in (2, 3) and np.hypot(*(p - g["spawn"])) > 40)
    logs, strips = [], []
    for c in centres:
        L, Wd = rng.uniform(30, 60), rng.uniform(8, 12)
        u = np.array([math.cos(wang), math.sin(wang)]); v = np.array([-u[1], u[0]])
        strips.append((c, wang, L, Wd))
        for _ in range(int(L * Wd / 28)):
            m = c + u * rng.uniform(-L / 2, L / 2) + v * rng.uniform(-Wd / 2, Wd / 2)
            if cls[v2.cell(g, *m)] not in (1, 2, 3):
                continue
            a = wang + rng.normal(0, 0.09); ln = rng.uniform(7, 14)
            e = np.array([math.cos(a), math.sin(a)]) * ln / 2
            logs.append((m - e, m + e))
    T["logs"], T["strips"] = logs, strips
    T["tangle"] = [s[0] for s in strips]
    # stump-field icons: the purest gap cells
    def pure(p, code, r=4):
        i, j = v2.cell(g, *p); w = cls[max(i - r, 0):i + r + 1, max(j - r, 0):j + r + 1]
        return (w == code).mean() > 0.85
    T["stumps"] = poisson(rng, 6000, 220, lambda p: cls[v2.cell(g, *p)] == 1 and pure(p, 1))[:3]
    # willow in clumps along water
    wn = spectral(rng, 2.5, fmin=0.03, fmax=0.2)
    P = jgrid(rng, 4, 1.2); i, j = idx(P)
    m = (~water[i, j]) & (sub[i, j] != "S") & (((g["d_water"][i, j] > 3) & (g["d_water"][i, j] < 16)) |
                                               ((g["d_river"][i, j] > 9) & (g["d_river"][i, j] < 15))) & (wn[i, j] > 0.3)
    T["willow"] = P[m]
    # snowdrifts on the lee (downwind) side of islands, boulders, log jams and the cut banks
    def lee_edge(p):
        i, j = v2.cell(g, *p)
        if sub[i, j] != "S":
            return False
        q = p + wind * 10; i2, j2 = v2.cell(g, *q)
        return sub[i2, j2] not in ("S", "V")
    drifts = [(p, rng.uniform(25, 45), rng.uniform(8, 12)) for p in poisson(rng, 6000, 45, lee_edge)]
    for k in ("erratic", "logjam"):
        for p in T[k]:
            drifts.append((np.asarray(p).reshape(-1)[:2] + wind * 4, rng.uniform(22, 34), rng.uniform(7, 10)))
    T["drifts"] = drifts
    T["snowdrift"] = [d_[0] + wind * d_[1] * 0.5 for d_ in drifts[:1]]
    T["wind"] = wind
    return T


# =============================================================================
# drawing
# =============================================================================
def rgb_full(g):
    H = g["H"]
    gy, gx = np.gradient(H, CELL)
    az, alt = math.radians(315), math.radians(40)
    sl = np.arctan(np.hypot(gx, gy)); asp = np.arctan2(gy, -gx)
    hs = np.clip(np.sin(alt) * np.cos(sl) + np.cos(alt) * np.sin(sl) * np.cos(az - asp), 0, 1)
    rgb = np.zeros(H.shape + (3,))
    for k, c in TINT.items():
        rgb[g["sub"] == k] = c
    cls = g["cls"]
    rgb[cls == 3] = (208, 208, 202)
    rgb[cls == 2] = (226, 226, 220)
    rgb[cls == 1] = (240, 237, 231)
    rgb[cls == 4] = (228, 228, 222)
    rgb[g["water"]] = (196, 211, 222)
    rgb = rgb * (0.72 + 0.34 * hs)[..., None]
    rgb[np.degrees(sl) > 35] *= 0.8
    return Image.fromarray(np.clip(rgb[::-1], 0, 255).astype(np.uint8))


def view_png(g, n_px, cx, cy, span):
    im = rgb_full(g)
    l = (cx - span / 2 + SIZE / 2) / CELL; r = (cx + span / 2 + SIZE / 2) / CELL
    t = (SIZE / 2 - (cy + span / 2)) / CELL; b = (SIZE / 2 - (cy - span / 2)) / CELL
    im = im.resize((n_px, n_px), Image.BICUBIC, box=(l, t, r, b))
    buf = io.BytesIO(); im.save(buf, "PNG")
    return base64.b64encode(buf.getvalue()).decode()


def drift_path(p, wind, L, w, tx, k):
    u = wind; v = np.array([-u[1], u[0]])
    pts = []
    for s in np.linspace(0, 1, 9):
        pts.append(p + u * L * s + v * w * 0.5 * math.sin(math.pi * min(1, s * 1.6 + 0.05)) * (1 - 0.4 * s))
    for s in np.linspace(1, 0, 9):
        pts.append(p + u * L * s - v * w * 0.5 * math.sin(math.pi * min(1, s * 1.6 + 0.05)) * (1 - 0.4 * s))
    return "M" + " L".join(f"{tx(*q)[0]:.1f},{tx(*q)[1]:.1f}" for q in pts) + " Z"


def pick_pt(g, mask, cx, cy, span, avoid, r=3, pur=0.9):
    ys_, xs_ = np.nonzero(mask)
    best = None
    for q in np.random.default_rng(5).permutation(len(xs_))[:1500]:
        i, j = ys_[q], xs_[q]
        x, y = g["xs"][j], g["xs"][i]
        if abs(x - cx) > span * 0.4 or abs(y - cy) > span * 0.4:
            continue
        if mask[max(i - r, 0):i + r + 1, max(j - r, 0):j + r + 1].mean() < pur:
            continue
        if min((np.hypot(x - a[0], y - a[1]) for a in avoid), default=1e9) < span * 0.12:
            continue
        dd = np.hypot(x - cx, y - cy)
        if best is None or dd < best[0]:
            best = (dd, np.array([x, y]))
    return None if best is None else best[1]


def draw_view(g, T, ox, oy, M, cx, cy, span, mode):
    """mode: 'map' (1 km, labelled), 'small' (seed 2), 'close' (300 m close-up)."""
    k = M / span
    close = mode == "close"
    tx = lambda x, y: (ox + M / 2 + (x - cx) * k, oy + M / 2 - (y - cy) * k)
    inview = lambda p, m=0: abs(p[0] - cx) < span / 2 - m and abs(p[1] - cy) < span / 2 - m
    s = [f'<image x="{ox}" y="{oy}" width="{M}" height="{M}" href="data:image/png;base64,{view_png(g, M, cx, cy, span)}"/>']
    cid = f'mc{g["seed"]}{mode}'
    s.append(f'<clipPath id="{cid}"><rect x="{ox}" y="{oy}" width="{M}" height="{M}"/></clipPath><g clip-path="url(#{cid})">')
    step = 2 if close else 10
    for lev, pts in contour_paths(g["X"], g["Y"], g["H"], np.arange(step, 400, step), tx):
        major = lev % (10 if close else 50) == 0
        s.append(f'<polyline points="{pts}" fill="none" stroke="#4b545b" stroke-opacity="{0.4 if major else 0.18}" stroke-width="{1.0 if major else 0.6}"/>')
    L = Labels()
    wind = T["wind"]
    # creeks + river ice (first set: river)
    for c in g["creeks"]:
        pts = " ".join(f"{tx(*p)[0]:.1f},{tx(*p)[1]:.1f}" for p in c["xy"])
        s.append(f'<polyline points="{pts}" fill="none" stroke="{WATER_D}" stroke-width="{max(1.2, 3 * k):.1f}" stroke-linecap="round"/>')
    pts = " ".join(f"{tx(*p)[0]:.1f},{tx(*p)[1]:.1f}" for p in g["river_xy"])
    s.append(f'<polyline points="{pts}" fill="none" stroke="{WATER_D}" stroke-width="{18 * k + 2:.1f}" stroke-linecap="round" stroke-linejoin="round"/>')
    s.append(f'<polyline points="{pts}" fill="none" stroke="{ICE}" stroke-width="{15 * k:.1f}" stroke-linecap="round" stroke-linejoin="round"/>')
    for p in g["river_xy"][::4]:
        if inview(p):
            L.block_pt(*tx(*p), 8 * k + 2)
    # snowdrifts (first set) under the trees
    for p, Ld, wd in T["drifts"]:
        if inview(p, -30):
            s.append(f'<path d="{drift_path(p, wind, Ld, wd, tx, k)}" fill="#ffffff" stroke="#7b8287" stroke-width="{1.3 if close else 1}"/>')
    # ---- faint layer (not in the first set)
    f = [f'<g opacity="{FAINT_OP}">']
    for p in T["bogpine"]:
        x, y = tx(*p); f.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{max(1.6, 2.2 * k):.1f}" fill="#4f5a52"/>')
    for p in T["ghost"]:
        x, y = tx(*p); f.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{max(1.6, 2.4 * k):.1f}" fill="#ffffff" stroke="#4b545b"/>')
    for seg in T["cutbank"]:
        pp = " ".join(f"{tx(*p)[0]:.1f},{tx(*p)[1]:.1f}" for p in seg)
        f.append(f'<polyline points="{pp}" fill="none" stroke="#3f474d" stroke-width="{max(2.0, 3.5 * k):.1f}"/>')
    rx_ = g["river_xy"][40:320:5]
    nrm = np.gradient(rx_, axis=0); nrm = np.stack([-nrm[:, 1], nrm[:, 0]], 1); nrm /= np.linalg.norm(nrm, axis=1)[:, None] + 1e-9
    wolf = rx_ + 14 * nrm
    f.append('<polyline points="' + " ".join(f"{tx(*p)[0]:.1f},{tx(*p)[1]:.1f}" for p in wolf) +
             f'" fill="none" stroke="{DARK}" stroke-width="1.6" stroke-dasharray="1 5" stroke-linecap="round"/>')
    f.append("</g>")
    s.extend(f)
    # ---- burned forest: stumps, dead trees, wet lines, blowdown
    rs = 1.5 if close else (0.75 if mode == "map" else 0.4)
    for p in T["stump"]:
        if inview(p, -5):
            x, y = tx(*p); s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{rs:.1f}" fill="none" stroke="#3b3631" stroke-width="{1 if close else 0.8}"/>')
    rt = 1.7 if close else (0.95 if mode == "map" else 0.45)
    for key in ("dense", "thin", "spawnst", "wetline"):
        for p in T[key]:
            if inview(p, -5):
                x, y = tx(*p); s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{rt}" fill="{DARK}"/>')
    lw = 2.4 if close else (1.3 if mode == "map" else 0.8)
    for a, b in T["logs"]:
        if inview(a, -20):
            (x1, y1), (x2, y2) = tx(*a), tx(*b)
            s.append(f'<line x1="{x1:.1f}" y1="{y1:.1f}" x2="{x2:.1f}" y2="{y2:.1f}" stroke="#262b2f" stroke-width="{lw}" stroke-linecap="round"/>')
    # ---- first set: spruce islands, willow
    for p in T["spruce"]:
        if inview(p, -10):
            x, y = tx(*p); s.append(f'<circle cx="{x:.1f}" cy="{y:.1f}" r="{max(1.8, 2.6 * k):.1f}" fill="#4e5d52" stroke="#2f3a33" stroke-width="0.6"/>')
    for p in T["willow"]:
        if inview(p, -5):
            x, y = tx(*p); z = 1.6 if close else 0.8
            s.append(f'<path d="M{x - 3 * z},{y + 2 * z} l{1.5 * z},{-4 * z} l{1.5 * z},{4 * z} l{1.5 * z},{-4 * z} l{1.5 * z},{4 * z}" fill="none" stroke="#3f474d" stroke-width="{1.2 if close else 1}"/>')
    # pond
    px_, py_ = tx(*g["pc"])
    s.append(f'<ellipse cx="{px_:.1f}" cy="{py_:.1f}" rx="{g["prx"] * k:.1f}" ry="{g["pry"] * k:.1f}" transform="rotate({-math.degrees(g["prot"]):.1f} {px_:.1f} {py_:.1f})" fill="{WATER}" stroke="{WATER_D}" stroke-width="2"/>')
    L.block_pt(px_, py_, max(g["prx"], g["pry"]) * k * 0.8)
    s.append("</g>")
    # ---- landmark icons
    sc = {"map": 0.85, "small": 0.6, "close": 1.0}[mode]
    kinds = ("gravel", "lead", "logjam", "erratic", "stumps",
             "driftwood", "dam", "lodge", "spring", "aufeis", "mound", "bogpool", "scree", "fall", "bigtree", "birch", "berry",
             "midden", "moose", "raven", "cairn", "axe", "hut", "avalanche")
    lm = []
    for kind in kinds:
        ik = {"driftwood": "drift"}.get(kind, kind)
        if mode == "small" and ik not in FIRST and ik not in ("bigtree",):
            continue
        for p in T.get(kind, []):
            p = np.asarray(p).reshape(-1)[:2]
            if inview(p, 10 / k):
                lm.append((ik, p))
    for ik, p in lm:
        x, y = tx(*p)
        strong = ik in FIRST or ik == "bigtree"
        op = "" if strong else f' opacity="{FAINT_OP + 0.15}"'
        s.append(f'<g{op}><circle cx="{x:.1f}" cy="{y:.1f}" r="{14 * sc:.1f}" fill="#ffffff" fill-opacity="0.9" stroke="{"#2b3136" if ik in FIRST else "#8a939a"}" stroke-width="{1.6 if ik in FIRST else 0.8}"/>{icon(ik, x, y, sc * 0.9)}</g>')
        L.block_pt(x, y, 14 * sc + 1)
    sx, sy = tx(*g["spawn"])
    s.append(icon("fire", sx, sy, 1.0 if mode != "small" else 0.8))
    L.block_pt(sx, sy, 10)
    bounds = (ox + 4, oy + 4, ox + M - 4, oy + M - 4)
    lab = []
    if mode == "small":
        s.extend(lab)
    else:
        fs = 16 if close else 15
        lab.append(L.place(sx, sy, "spawn + fire", 16, bounds, fill=FIRE_D, weight="700",
                           cands=[(14, -12), (14, 24), (-120, -12), (-120, 24), (-50, -22), (-50, 36)]))
        fx, fy = tx(*g["first"])
        d1 = float(np.hypot(*(g["first"] - g["spawn"])))
        lab.append(L.place(fx, fy, f"26 first spruce island, big live trees ~{d1:.0f} m", fs, bounds, weight="700",
                           cands=[(30 if close else 22, 5), (-(30 if close else 22) - L.size(f"26 first spruce island, big live trees ~{d1:.0f} m", fs)[0], 5),
                                  (-180, -40 if close else -28), (-180, 50 if close else 40)]))
        if close:
            # pond, spawn stand, stand types, river
            lab.append(L.place(px_, py_, "8 the big pond", fs, bounds, weight="700", fill="#2f4d63",
                               cands=[(-50, g["pry"] * k + 26), (g["prx"] * k + 6, 30), (-50, g["pry"] * k + 46)]))
            ang = math.atan2(*(g["spawn"] - g["pc"])[::-1])
            for a in (ang + 1.6, ang - 1.6, ang + 3.14, ang):
                q = g["spawn"] + 18 * np.array([math.cos(a), math.sin(a)])
                qx, qy = tx(*q)
                t_ = L.place(qx, qy, "thin dead trees 8-28 m round the spawn", fs, bounds, must=False, fill="#2b3136",
                             cands=[(-150, 5), (-150, -12), (-150, 22)])
                if t_:
                    lab.append(t_); break
            avoid = [g["spawn"], g["first"], g["pc"]]
            for code, nm in ((3, "dense dead stand, 3-6 m apart"), (2, "thin dead stand, 10-20 m apart"), (1, "25 open burn gap: stumps only")):
                q = pick_pt(g, g["cls"] == code, cx, cy, span, avoid, r=3, pur=0.95)
                if q is None:
                    q = pick_pt(g, g["cls"] == code, cx, cy, span, avoid, r=1, pur=0.8)
                if q is not None:
                    avoid.append(q)
                    qx, qy = tx(*q)
                    w_ = L.size(nm, fs)[0]
                    t_ = L.place(qx, qy, nm, fs, bounds, must=False, weight="700", fill="#1f2428",
                                 cands=[(-w_ / 2, 5), (-w_ / 2, -14), (-w_ / 2, 24), (8, 5), (-w_ - 8, 5)])
                    if t_:
                        lab.append(t_)
            rp = [p for p in g["river_xy"] if inview(p, 30) and np.hypot(*(p - g["pc"])) > 50]
            if rp:
                qx, qy = tx(*rp[len(rp) // 2])
                lab.append(L.place(qx, qy, "1 river ice", fs, bounds, must=False, weight="700", fill="#2f4d63",
                                   cands=[(14 * k, 5), (-14 * k - 90, 5), (-40, -10 * k - 6), (-40, 10 * k + 18)]) or "")
            wp = [p for p in T["willow"] if inview(p, 30)]
            if wp:
                qx, qy = tx(*wp[len(wp) // 3])
                lab.append(L.place(qx, qy, "29 willow", fs, bounds, must=False, weight="700") or "")
            dp = [d_ for d_ in T["drifts"] if inview(d_[0], 30)]
            if dp:
                q = dp[0][0] + wind * dp[0][1] * 0.6
                qx, qy = tx(*q)
                lab.append(L.place(qx, qy, "45 snowdrift (lee side)", fs, bounds, must=False, weight="700") or "")
            st = [st_ for st_ in T["strips"] if inview(st_[0], 30)]
            if st:
                qx, qy = tx(*st[0][0])
                lab.append(L.place(qx, qy, "24 blowdown: logs lie with the wind", fs, bounds, must=False, weight="700") or "")
        if mode == "map":
            st = sorted(T["strips"], key=lambda z: np.hypot(*(z[0] - g["spawn"])))
            for z in st[1:6]:
                qx, qy = tx(*z[0])
                t_ = L.place(qx, qy, "24 blowdown strip", 15, bounds, must=False, weight="700")
                if t_:
                    lab.append(t_); break
            for d_ in T["drifts"]:
                q = d_[0] + wind * d_[1] * 0.6
                qx, qy = tx(*q)
                t_ = L.place(qx, qy, "45 snowdrift", 15, bounds, must=False, weight="700")
                if t_:
                    lab.append(t_); break
        # first-set names once (map) / every icon numbered
        seen = set()
        for ik, p in lm:
            x, y = tx(*p)
            n = NUM.get(ik)
            first = ik in FIRST
            nm = f"{n} {NAME[ik].split(' (')[0].lower()}"
            if first and ik not in seen:
                w_ = L.size(nm, fs)[0]
                t_ = L.place(x, y, nm, fs, bounds, must=False, weight="700",
                             cands=[(16, 5), (-16 - w_, 5), (-w_ / 2, -18), (-w_ / 2, 30)])
                if t_:
                    seen.add(ik); lab.append(t_); continue
            t_ = L.place(x, y, f"{n}", 14 if not first else 15, bounds, must=False, cands=[(13, -9), (-24, -9), (13, 18), (-24, 18)],
                         weight="700" if first else "400", fill="#1f2428" if first else "#7b8287")
            if t_:
                lab.append(t_)
        if mode == "map":
            for code in ORDER:
                m = g["sub"] == code
                if m.sum() < 40:
                    continue
                ys_, xs_ = np.nonzero(m)
                for q in np.random.default_rng(3).permutation(len(xs_))[:300]:
                    i, j = ys_[q], xs_[q]
                    if (g["sub"][max(i - 6, 0):i + 7, max(j - 6, 0):j + 7] != code).mean() > 0.1:
                        continue
                    x, y = tx(g["xs"][j], g["xs"][i])
                    nm = SUBS[code].upper()
                    t_ = L.place(x, y, nm, 15, bounds, must=False, weight="700", fill="#1f2428",
                                 cands=[(-L.size(nm, 15)[0] / 2, 5), (-L.size(nm, 15)[0] / 2, -14), (-L.size(nm, 15)[0] / 2, 24)])
                    if t_:
                        lab.append(t_); break
        s.extend([z for z in lab if z])
    # wind + scale
    if mode != "small":
        wx, wy = ox + M - 70, oy + 40
        d = np.array([wind[0], -wind[1]]) * 26
        s.append(f'<rect x="{wx - 52}" y="{wy - 30}" width="108" height="70" fill="{PAPER}" fill-opacity="0.92" rx="4"/>')
        s.append(f'<line x1="{wx - d[0]:.1f}" y1="{wy - d[1]:.1f}" x2="{wx + d[0]:.1f}" y2="{wy + d[1]:.1f}" stroke="{INK}" stroke-width="3" marker-end="url(#arr)"/>')
        s.append(text(wx, wy + 32, "wind (guess)", 15, anchor="middle", halo=False))
        bl = 100 if not close else 50
        lbl = "100 m = 86 s walk" if not close else "50 m = 43 s walk"
        bx, by = ox + 16, oy + M - 18
        s.append(f'<rect x="{bx - 8}" y="{by - 22}" width="{bl * k + 175:.0f}" height="34" fill="{PAPER}" fill-opacity="0.92" rx="3"/>')
        s.append(f'<path d="M{bx},{by} L{bx + bl * k:.1f},{by}" stroke="{INK}" stroke-width="3"/>')
        s.append(text(bx + bl * k + 8, by + 5, lbl, 15, halo=False))
    s.append(f'<rect x="{ox}" y="{oy}" width="{M}" height="{M}" fill="none" stroke="#9aa4ab"/>')
    return "\n".join(s)


def legend(sx, y, with_subs, g):
    s = []
    if with_subs:
        s.append(text(sx, y, "Sub-biomes", 18, weight="700", halo=False))
        tot = g["sub"].size
        for i, c in enumerate(ORDER):
            yy = y + 26 + i * 26
            s.append(f'<rect x="{sx}" y="{yy - 12}" width="30" height="18" fill="{hexc(TINT[c])}" stroke="#8a939a"/>')
            s.append(text(sx + 40, yy + 2, f"{SUBS[c]} ({100 * (g['sub'] == c).sum() / tot:.0f} %)", 15, halo=False))
        y += 26 + 7 * 26 + 12
    s.append(text(sx, y, "Burned forest patches", 18, weight="700", halo=False))
    pr = [((208, 208, 202), "dense stand, trunks 3-6 m apart"), ((226, 226, 220), "thin stand, 10-20 m apart"),
          ((240, 237, 231), "open burn gap, stumps only (25)")]
    for i, (c, lb) in enumerate(pr):
        yy = y + 26 + i * 26
        s.append(f'<rect x="{sx}" y="{yy - 12}" width="30" height="18" fill="{hexc(c)}" stroke="#8a939a"/>')
        s.append(text(sx + 40, yy + 2, lb, 15, halo=False))
    y += 26 + 3 * 26 + 12
    s.append(text(sx, y, "First set (strong)", 18, weight="700", halo=False))
    marks = [
        (f'<rect x="{sx + 2}" y="@y0" width="28" height="9" fill="{ICE}" stroke="{WATER_D}" stroke-width="2"/>', "1 river ice; 2, 4, 6, 17 icons"),
        (f'<line x1="{sx + 4}" y1="@y" x2="{sx + 16}" y2="@y" stroke="#262b2f" stroke-width="2"/><line x1="{sx + 14}" y1="@y" x2="{sx + 28}" y2="@y1" stroke="#262b2f" stroke-width="2"/>', "24 blowdown logs, lying with the wind"),
        (f'<circle cx="{sx + 10}" cy="@y" r="1.5" fill="none" stroke="#3b3631"/><circle cx="{sx + 20}" cy="@y" r="1.5" fill="none" stroke="#3b3631"/>', "25 stumps in an open gap"),
        (f'<circle cx="{sx + 10}" cy="@y" r="4" fill="#4e5d52"/><circle cx="{sx + 20}" cy="@y" r="4" fill="#4e5d52"/>', "26 live spruce island; 27 big tree icon"),
        (f'<path d="M{sx + 6},@y2 l2,-6 l2,6 l2,-6 l2,6 l2,-6 l2,6" fill="none" stroke="#3f474d" stroke-width="1.2"/>', "29 willow"),
        (f'<path d="M{sx + 2},@y Q{sx + 12},@y0 {sx + 30},@y Q{sx + 12},@y2 {sx + 2},@y Z" fill="#fff" stroke="#7b8287"/>', "45 snowdrift, lee side of things"),
        (f'<circle cx="{sx + 10}" cy="@y" r="1.6" fill="{DARK}"/><circle cx="{sx + 20}" cy="@y" r="1.6" fill="{DARK}"/>', "23 standing dead (the burn itself)"),
    ]
    for i, (sym, lb) in enumerate(marks):
        yy = y + 26 + i * 25
        s.append(sym.replace("@y0", str(yy - 6)).replace("@y1", str(yy + 4)).replace("@y2", str(yy + 5)).replace("@y", str(yy)))
        s.append(text(sx + 40, yy + 5, lb, 15, halo=False))
    y += 26 + len(marks) * 25 + 10
    s.append(text(sx, y, "Everything else is drawn faint: in the", 15, fill=MID, halo=False))
    s.append(text(sx, y + 20, "list, later, not in the first build.", 15, fill=MID, halo=False))
    return "\n".join(s)


DEFS = '<defs><marker id="arr" markerWidth="8" markerHeight="8" refX="6" refY="4" orient="auto"><path d="M0,0 L8,4 L0,8 Z" fill="#2b3136"/></marker></defs>'


def picture_map(g, T, g2, T2):
    M, ox, oy = 960, 24, 100
    SW = 400; sx, sy = ox + M + 36, oy + 30
    W = sx + SW + 24; Hh = oy + M + 40
    s = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {Hh}" width="{W}" height="{Hh}" {FONT}>', DEFS,
         f'<rect width="{W}" height="{Hh}" fill="#e9ecee"/>',
         text(ox, 34, "The start valley, 1 km across: patchy burn, first set strong (seed 1)", 22, weight="700", halo=False),
         text(ox, 60, "Same valley as v02. Strong = the ten things of the first set; faint = later. Numbers = rows of the list. Lines every 10 m. North up.", 16, fill=MID, halo=False),
         text(ox, 82, "Burned forest now in patches: dense stands, thin stands, open gaps with stumps, blowdown strips lying with the wind.", 16, fill=MID, halo=False)]
    s.append(draw_view(g, T, ox, oy, M, 0, 0, SIZE, "map"))
    s.append(text(sx, sy - 10, "Seed 2 (small): same rules", 18, weight="700", halo=False))
    s.append(draw_view(g2, T2, sx, sy, SW, 0, 0, SIZE, "small"))
    s.append(legend(sx, sy + SW + 40, True, g))
    s.append("</svg>")
    return "\n".join(s), W, Hh


def picture_close(g, T):
    span = 300.0
    c = g["spawn"] * 0.6 + g["first"] * 0.2 + g["pc"] * 0.2
    M, ox, oy = 900, 24, 100
    sx = ox + M + 36; W = sx + 400 + 24; Hh = oy + M + 40
    d1 = float(np.hypot(*(g["first"] - g["spawn"])))
    s = [f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 {W} {Hh}" width="{W}" height="{Hh}" {FONT}>', DEFS,
         f'<rect width="{W}" height="{Hh}" fill="#e9ecee"/>',
         text(ox, 34, "Close-up: the 300 m round the spawn, where the first play happens (seed 1)", 22, weight="700", halo=False),
         text(ox, 60, "Every dead trunk drawn at its real spacing. Height lines every 2 m. North up. Same seed as the 1 km map.", 16, fill=MID, halo=False),
         text(ox, 82, f"Spawn by the big pond; thin dead trees 8-28 m out; the first live big trees ~{d1:.0f} m out; the river ice starts at the pond.", 16, fill=MID, halo=False)]
    s.append(draw_view(g, T, ox, oy, M, c[0], c[1], span, "close"))
    # count what is inside the close-up
    inside = lambda P: int(np.sum((np.abs(np.asarray(P)[:, 0] - c[0]) < span / 2) & (np.abs(np.asarray(P)[:, 1] - c[1]) < span / 2))) if len(P) else 0
    s.append(legend(sx, oy + 30, False, g))
    y = oy + 30 + 26 * 3 + 38 + 26 + 7 * 25 + 80
    s.append(text(sx, y, "Inside this 300 m square", 18, weight="700", halo=False))
    rows = [("standing dead trunks", inside(np.concatenate([T["dense"], T["thin"], T["spawnst"], T["wetline"]]))),
            ("stumps in gaps", inside(T["stump"])), ("blowdown logs", sum(1 for a, b in T["logs"] if abs(a[0] - c[0]) < span / 2 and abs(a[1] - c[1]) < span / 2)),
            ("live spruce", inside(T["spruce"])), ("willow stems", inside(T["willow"]))]
    for i, (a, n) in enumerate(rows):
        s.append(text(sx, y + 26 + i * 24, f"{a}: {n}", 15, halo=False))
    s.append("</svg>")
    return "\n".join(s), W, Hh


# =============================================================================
# page
# =============================================================================
def list_html():
    rows, grp = [], None
    for i, (gname, name, looks, subs, common, size, reads, src, ic) in enumerate(ROWS, 1):
        if gname != grp:
            rows.append(f'<tr class="grp"><td colspan="9">{esc(gname)}</td></tr>'); grp = gname
        isvg = f'<svg viewBox="0 0 34 30" width="34" height="30">{icon(ic, 17, 15, 1.0)}</svg>'
        subtxt = "all" if subs == "all" else ", ".join(subs.split())
        srct = {"study": "from the study", "add": "my addition", "guess": "my guess"}[src]
        fs_ = '<td class="fs">FIRST SET</td>' if ic in FIRST else "<td></td>"
        cl = ' class="first"' if ic in FIRST else ""
        rows.append(f'<tr{cl}><td class="n">{i}</td><td>{isvg}</td><td><b>{esc(name)}</b><br><span class="lk">{esc(looks)}</span></td>{fs_}'
                    f'<td>{subtxt}</td><td>{esc(common)}</td><td>{esc(size)}</td><td>{esc(reads)}</td><td class="src {src}">{srct}</td></tr>')
    return "\n".join(rows)


def rules_html():
    out = []
    for c in ORDER:
        lis = "".join(f"<li>{esc(l)}</li>" for l in RULES[c])
        new = ' <span class="new">patch rule new in v03</span>' if c == "B" else ""
        out.append(f'<div class="card{" hl" if c == "B" else ""}"><h3><span class="sw" style="background:{hexc(TINT[c])}"></span>{c}: {esc(SUBS[c])}{new}</h3><ul>{lis}</ul></div>')
    return "\n".join(out)


HEAD = """<!DOCTYPE html>
<html lang="en"><head><meta charset="utf-8"><title>Land rules v03</title>
<style>
body { margin:0; background:#e9ecee; color:#2b3136; font-family:"Segoe UI", Arial, sans-serif; }
.wrap { max-width:1500px; margin:0 auto; padding:18px 14px 40px; }
h1 { font-size:24px; margin:0 0 4px; } h2 { font-size:20px; margin:30px 0 8px; } h3 { font-size:17px; margin:0 0 6px; }
.sub { font-size:16px; color:#5a646c; margin:0 0 10px; }
table { border-collapse:collapse; width:100%; font-size:15px; background:#f4f6f7; }
th, td { text-align:left; padding:4px 7px; border-bottom:1px solid #d3d9dd; vertical-align:middle; }
th { background:#dde2e6; }
tr.grp td { background:#cfd6db; font-weight:700; font-size:16px; }
tr.first td { background:#e2e7ea; } td.fs { font-weight:700; font-size:13px; white-space:nowrap; color:#1f2428; }
td.n { color:#5a646c; width:26px; } .lk { color:#4a535a; }
td.src { white-space:nowrap; font-size:14px; } td.src.add { color:#2f4d63; } td.src.guess { color:#8a4308; }
.cards { display:grid; grid-template-columns:repeat(auto-fill,minmax(440px,1fr)); gap:12px; }
.card { background:#f4f6f7; border:1px solid #c3cad0; border-radius:6px; padding:10px 14px; } .card.hl { border:2px solid #5a646c; }
.card li { font-size:15px; margin-bottom:4px; } .card ul { margin:0; padding-left:18px; }
.new { font-size:13px; font-weight:400; color:#5a646c; margin-left:6px; }
.sw { display:inline-block; width:18px; height:14px; border:1px solid #8a939a; margin-right:8px; vertical-align:-1px; }
.note { background:#f4f6f7; border-left:4px solid #9aa4ab; padding:8px 12px; font-size:15px; }
svg.map { width:100%; height:auto; border:1px solid #c3cad0; border-radius:6px; display:block; margin-bottom:14px; }
</style></head><body><div class="wrap">
<h1>Land rules v03: the start valley, patchy burn and the first set</h1>
<p class="sub">Level Designer, Tue 15 Dec 2026, job LAND-RULES-3, from the director's verdict on v02. Same valley and seeds as v02. Made by <code>tools/level/ld_land_rules_v03.py</code>, a sketch generator, not game code.</p>
<p class="note"><b>What changed from v02.</b> (1) The burned forest is a patchy burn: dense stands, thin stands, open gaps with only stumps, lines of dead trees along wet ground, and blowdown strips lying with the wind (new patch rule in the B box; shares and sizes are my guess). (2) The ten things of the first set are marked in the list and drawn strong on the map; the other 40 are faint. (3) A 300 m close-up of the spawn area. No beat layer, no mobs.</p>
"""


def write_page(map_svg, Wm, Hm, cl_svg, Wc, Hc):
    h = HEAD
    h += "<h2>Part C: the map</h2>" + map_svg.replace("<svg ", '<svg class="map" ', 1).replace(f'width="{Wm}" height="{Hm}"', "", 1)
    h += "<h2>Close-up: the spawn area, 300 m</h2>" + cl_svg.replace("<svg ", '<svg class="map" ', 1).replace(f'width="{Wc}" height="{Hc}"', "", 1)
    h += "<h2>Part A: what the valley holds</h2>"
    h += ('<p class="sub">Sub-biome letters: ' + "; ".join(f"<b>{c}</b> {esc(SUBS[c])}" for c in ORDER) +
          '. Shaded rows are the FIRST SET agreed by the director (ten things). "Reads from" = how far you can make it out in the 38 m starter fog.</p>')
    h += ('<table><tr><th>#</th><th></th><th>Thing, and what it looks like in snow</th><th>First set</th><th>Sub-biome</th><th>How common</th><th>Size</th>'
          '<th>Reads from (38 m fog)</th><th>Source</th></tr>' + list_html() + "</table>")
    h += "<h2>Part B: seven sub-biomes and their rules</h2>" + f'<div class="cards">{rules_html()}</div>'
    h += ('<p class="sub" style="margin-top:10px">Priority where rules overlap: water, then river edge, ravine, valley side, wet flats, spruce island, open bog, and burned forest last (the default). '
          'Wind direction and every distance are start values, my guesses unless the row says "from the study".</p>')
    h += "</div></body></html>"
    with open(os.path.join(OUT, "land_rules_v03.html"), "w", encoding="utf-8") as f:
        f.write(h)


def main():
    g = gen_valley(SEEDS[0]); T = place_v3(g)
    g2 = gen_valley(SEEDS[1]); T2 = place_v3(g2)
    B = g["sub"] == "B"
    print("burn shares:", {n: round(float((g["cls"][B] == c).mean()), 2) for n, c in (("gap", 1), ("thin", 2), ("dense", 3), ("spawn", 4))})
    print("strips", len(T["strips"]), "logs", len(T["logs"]), "dead", sum(len(T[k]) for k in ("dense", "thin", "spawnst", "wetline")),
          "stumps", len(T["stump"]), "willow", len(T["willow"]), "drifts", len(T["drifts"]))
    out = []
    for name, (svg, W, H) in (("map", picture_map(g, T, g2, T2)), ("closeup", picture_close(g, T))):
        sp = os.path.join(OUT, f"land_rules_v03_{name}.svg")
        with open(sp, "w", encoding="utf-8") as f:
            f.write(svg)
        v1.render_png(sp, os.path.join(OUT, f"land_rules_v03_{name}.png"), W, H)
        os.remove(sp)
        out.append((svg, W, H))
    write_page(*out[0], *out[1])
    print("wrote land_rules_v03.html + map/closeup PNG")


if __name__ == "__main__":
    main()
