"""SHEPHERD-27: the work light simulated once as a hanging thing, then baked.
  python lampsim27.py <map.json from lampmap27.py> <out.json>
A rigid boom on a two-pin hook (rx fore-aft, ry sideways, Euler YXZ in the upper arm's space), a point weight at the head's pin, real gravity, the hook carried by the v12 body motion. The collision map says, per frame, which angle pairs put the lamp inside another part; the weight is pushed out of those, bounces (E) and loses some slide (MU).
The clips are run in play order with the loops repeated so each loop has settled; the last pass of each is kept. The clip ends that the game cuts between (walk 402/570/1200, drop loop 761/825/1049, charge hold 905/935) are then pinned to one value each by bending the last frames of the clip before them.
Env: E=0.35 MU=0.25 DAMP=0.9 NS=8 RYLIM=18 MARG=0.6 BLEND=20"""
import sys, json, math, os
import numpy as np
from scipy.ndimage import distance_transform_edt as edt
src, out = sys.argv[1:3]; ev = lambda k, v: float(os.environ.get(k, v))
REST, MU, DAMP, NS, RYLIM, MARG, BLEND = ev('E', 0.35), ev('MU', 0.25), ev('DAMP', 0.9), int(ev('NS', 8)), ev('RYLIM', 18), ev('MARG', 0.6), int(ev('BLEND', 20))
d = json.load(open(src)); RX = np.array(d['rx']); RY = np.array(d['ry']); cell = RX[1] - RX[0]; loc = np.array(d['loc']); L = -d['hp'][2]
FR = sorted(int(k) for k in d['res']); PAR = {f: np.array(d['par'][str(f)]) for f in FR}; VERT = {f: d['vert'][str(f)] for f in FR}
SDF = {}
for f in FR:
    blk = np.array(d['res'][str(f)]) > 0; blk[np.abs(RY) > RYLIM + 1e-6, :] = True; b = np.pad(blk, 1, constant_values=True)          # the hinge stops are walls too
    SDF[f] = (edt(~b) - edt(b))[1:-1, 1:-1]          # cells: + free, - inside something
def sdf_at(fa, fb, t, p):
    x = (p[0] - RX[0]) / cell; y = (p[1] - RY[0]) / cell; x = min(max(x, 0.0), len(RX) - 1.001); y = min(max(y, 0.0), len(RY) - 1.001); i = int(x); j = int(y); u = x - i; v = y - j
    def s(F): return (F[j, i] * (1 - u) + F[j, i + 1] * u) * (1 - v) + (F[j + 1, i] * (1 - u) + F[j + 1, i + 1] * u) * v
    return s(SDF[fa]) * (1 - t) + s(SDF[fb]) * t
def dirv(p):
    rx, ry = math.radians(p[0]), math.radians(p[1]); return np.array((-math.sin(ry), math.cos(ry) * math.sin(rx), -math.cos(ry) * math.cos(rx)))
def ang(v): return np.array((math.degrees(math.atan2(v[1], -v[2])), math.degrees(math.asin(max(-1.0, min(1.0, -v[0]))))))
def frame_(fa, fb, t):
    m = PAR[fa] * (1 - t) + PAR[fb] * t; R = m[:3, :3]; return m[:3, 3] + R @ loc, R
# ---------------- the play order: (clip, first, last, repeats). A loop's last frame is the same pose as its first, so a repeat runs first..last-1.
ORDER = [('walk', 402, 570, 3), ('plant', 571, 760, 1), ('loop', 761, 825, 3), ('haul', 826, 904, 1), ('hold', 905, 935, 3), ('cdrop', 936, 1004, 1), ('toloop', 1005, 1049, 1), ('loop2', 761, 825, 2), ('pull', 1050, 1200, 1), ('walk2', 402, 570, 1)]
tl = []; keep = {}
for name, a, b, n in ORDER:
    for k in range(n):
        last = b if n == 1 else b - 1; start = len(tl); tl += list(range(a, last + 1))
        if name in ('walk', 'plant', 'loop', 'haul', 'hold', 'cdrop', 'toloop', 'pull') and k == n - 1: keep[name] = (start, a, b)
g = np.array((0, 0, -9.81)); dt = 1.0 / 24 / NS
h, R = frame_(tl[0], tl[0], 0); p = np.array((VERT[tl[0]], 0.0))
def push_out(fa, fb, t, p):
    for it in range(12):
        s = sdf_at(fa, fb, t, p)
        if s >= MARG: break
        e = 0.5 * cell; gx = sdf_at(fa, fb, t, p + (e, 0)) - sdf_at(fa, fb, t, p - (e, 0)); gy = sdf_at(fa, fb, t, p + (0, e)) - sdf_at(fa, fb, t, p - (0, e)); n = np.array((gx, gy)); ln = np.linalg.norm(n)
        if ln < 1e-6: n = np.array((-1.0, 0.0)); ln = 1.0
        n /= ln; p = p + n * min(cell, (MARG - s) * cell)
    return p
p = push_out(tl[0], tl[0], 0, p); x = h + L * (R @ dirv(p)); xp = x.copy(); hb, Rb = h, R; res = []; hits = []
for i in range(len(tl)):
    fa = tl[i]; fb = tl[i + 1] if i + 1 < len(tl) else tl[i]
    res.append(ang(R.T @ (x - h) / L))
    for s_ in range(NS):
        t = (s_ + 1) / NS; h2, R2 = frame_(fa, fb, t); xu = x + (x - xp) * (1 - DAMP * dt) + g * dt * dt; xu = h2 + L * (xu - h2) / np.linalg.norm(xu - h2)
        pu = ang(R2.T @ (xu - h2) / L); sd = sdf_at(fa, fb, t, pu)
        if sd < MARG:
            pc = push_out(fa, fb, t, pu); n = pc - pu; ln = np.linalg.norm(n)
            if ln > 1e-9:
                n /= ln; pprev = ang(Rb.T @ (x - hb) / L); v = pu - pprev; w = -(sdf_at(fa, fb, t, pc) - sdf_at(fa, fb, max(0.0, t - 1.0 / NS), pc)) * cell if s_ else 0.0; w = max(-2.0, min(2.0, w))
                vn = float(v @ n); vt = v - vn * n; vrel = vn - w; vn2 = w - REST * vrel if vrel < 0 else vn; v2 = vn2 * n + vt * (1 - MU)
                if vrel < -0.25: hits.append((i, fa, round(-vrel * NS * 24, 0)))
                xn = h2 + L * (R2 @ dirv(pc)); xp = hb + L * (Rb @ dirv(pc - v2)); x = xn
            else: xp, x = x, xu
        else: xp, x = x, xu
        hb, Rb = h2, R2
    h, R = hb, Rb
res = np.array(res)
# ---------------- cut the clips out of the run, pin the ends the game cuts between
cv = {}
for name, (start, a, b) in keep.items():
    for f in range(a, b + 1): cv[f] = res[min(start + f - a, len(res) - 1)].copy()
def bend(a, b, target):          # the last BLEND frames of a clip lean toward the value its last frame has to have
    n = min(BLEND, b - a); dlt = target - cv[b]
    for k in range(n + 1): u = k / n; cv[b - n + k] = cv[b - n + k] + dlt * (u * u * (3 - 2 * u))
Wv, Lv, Hv = cv[402].copy(), cv[761].copy(), cv[905].copy()
bend(402, 570, Wv); bend(571, 760, Lv); bend(761, 825, Lv); bend(826, 904, Hv); bend(905, 935, Hv); bend(1005, 1049, Lv); bend(1050, 1200, Wv)
print('SIM seams (deg jump into the next clip):', {b: [round(float(x), 1) for x in cv[b] - cv[a]] for a, b in ((570, 571), (760, 761), (825, 826), (904, 905), (935, 936), (1004, 1005), (1049, 1050))})
for f in sorted(cv): cv[f] = push_out(f, f, 0, cv[f])          # a bent frame may lean into something: pushed back out
for f in sorted(cv):          # and if the push did not get it out, the nearest free place on the map
    if sdf_at(f, f, 0, cv[f]) < 0.3:
        ok = np.argwhere(SDF[f] >= 1.0); c = min(ok, key=lambda q: (RX[q[1]] - cv[f][0]) ** 2 + (RY[q[0]] - cv[f][1]) ** 2); cv[f] = np.array((RX[c[1]], RY[c[0]]), dtype=float); print('SIM frame', f, 'moved to the nearest free place', cv[f])
bad = [f for f in sorted(cv) if sdf_at(f, f, 0, cv[f]) < 0]
tilt = {f: -max(-d['yoke'], min(d['yoke'], cv[f][0] - VERT[f])) for f in cv}
json.dump(dict(rx={f: float(cv[f][0]) for f in sorted(cv)}, ry={f: float(cv[f][1]) for f in sorted(cv)}, tilt=tilt, vert=VERT, loc=list(loc), hits=hits, params=dict(E=REST, MU=MU, DAMP=DAMP, NS=NS, RYLIM=RYLIM, MARG=MARG, BLEND=BLEND)), open(out, 'w'))
print('SIM frames', len(cv), 'pins W %s L %s H %s' % (np.round(Wv, 1), np.round(Lv, 1), np.round(Hv, 1)), 'inside-the-map frames after bending:', bad[:30], len(bad))
for name, (start, a, b) in keep.items():
    A_ = np.array([cv[f] for f in range(a, b + 1)]); lean = np.array([cv[f][0] - VERT[f] for f in range(a, b + 1)]); st = np.abs(np.diff(A_, axis=0)).max(axis=0)
    print('SIM %-7s rx %4.0f..%4.0f  ry %4.0f..%4.0f  lean from straight down %4.0f..%4.0f  max step %.1f/%.1f deg  knocks %d' % (name, A_[:, 0].min(), A_[:, 0].max(), A_[:, 1].min(), A_[:, 1].max(), lean.min(), lean.max(), st[0], st[1], len({h_[0] for h_ in hits if start <= h_[0] <= start + b - a})))
