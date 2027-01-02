"""SHEPHERD-26b: a new swing for the work light from the free-space map of lampfree26.py (ABS mode: boom angle in its parent's space against frame).
Finding: the full-size lamp is as wide as the arm it hangs from, so a band of angles (about +15..+75) is always the upper arm itself. The lamp cannot pass it; it stays on ONE side in every clip.
  SIDE=front : below the band (hangs in front of the forearm in the walk as approved; held out forward over the head in the attacks)
  SIDE=back  : above the band (hangs straight down in the attacks as v12; carried folded back over the shoulder in the walk)
For every frame 402..1200 it picks the angle that crosses nothing, moves least and stays near the v12 swing (or near REST); loop ends are pinned so the loops close. Writes {frame: radians}.
  SIDE=front python lampplan26.py <free_abs.json> <out.json>"""
import sys, json, math, os
import numpy as np
J = json.load(open(sys.argv[1])); OUT = sys.argv[2]; SIDE = os.environ.get('SIDE', 'front'); MARG = int(os.environ.get('MARG', 1)); CUT = float(os.environ.get('CUT', 40)); VMAX = float(os.environ.get('VMAX', 6)); SM = int(os.environ.get('SMOOTH', 12))
ang = np.array(J['offs']); F = list(range(402, 1201)); res = np.array([J['res'][str(f)] for f in F], float); base = np.degrees(np.array([J['base'][str(f)] for f in F])); n, m = res.shape
LO, HI = [float(x) for x in os.environ.get('LIMIT', '-60,150').split(',')]
blocked = res > 0; pen = res.copy()
for k in range(1, MARG + 1):
    sh = np.zeros_like(blocked); sh[:, k:] |= blocked[:, :-k]; sh[:, :-k] |= blocked[:, k:]; pen += sh * 0.5
wall = (ang > CUT) if SIDE == 'front' else (ang < CUT); wall = wall | (ang < LO) | (ang > HI)
tgt = np.clip(base, None, CUT - 30) if SIDE == 'front' else np.where(base < CUT, 87 + 0.5 * (base - 3), np.clip(base, CUT + 40, None))          # back: in the walk pose it rides folded back and keeps half of the v12 bob          # want: the v12 swing where it is on this side
if os.environ.get('REST'):
    r0, r1 = [float(x) for x in os.environ['REST'].split(',')]; tgt = np.where(base < CUT, r0, r1)          # or two rest angles: walk pose, attack pose
GROUPS = dict(W=[402, 570, 1200], L=[761, 825, 1049], H=[905, 935])
step = ang[1] - ang[0]; K = int(VMAX / step)
def plan(pin):
    cost = np.full((n, m), 1e18); prev = np.zeros((n, m), int)
    def node(i):
        c = pen[i] * 1e4 + 1e12 * wall + 0.02 * (ang - tgt[i]) ** 2
        for g, fs in GROUPS.items():
            if F[i] in fs and pin.get(g) is not None: c = c + 1e9 * (np.abs(ang - pin[g]) > step * 0.51)
        return c
    cost[0] = node(0)
    for i in range(1, n):
        best = np.full(m, 1e18); arg = np.zeros(m, int)
        for d in range(-K, K + 1):          # never faster than VMAX degrees a frame
            c = np.full(m, 1e18)
            if d >= 0: c[d:] = cost[i - 1][:m - d] if d else cost[i - 1]
            else: c[:d] = cost[i - 1][-d:]
            c = c + 3.0 * (d * step) ** 2; better = c < best; best[better] = c[better]; arg[better] = (np.arange(m) - d)[better]
        prev[i] = arg; cost[i] = best + node(i)
    j = int(cost[-1].argmin()); path = [j]
    for i in range(n - 1, 0, -1): j = int(prev[i][j]); path.append(j)
    path = path[::-1]; return np.array([ang[p] for p in path]), [(F[i], int(res[i][p])) for i, p in enumerate(path) if res[i][p] > 0]
a, bad = plan({})
pin = {g: float(ang[np.abs(ang - np.median([a[F.index(f)] for f in fs])).argmin()]) for g, fs in GROUPS.items()}
a, bad = plan(pin)
def cell(i, v): return res[i][int(np.clip(round((v - ang[0]) / step), 0, m - 1))]
s = a.copy()          # soften the 3 degree steps; pinned frames stay; a softened frame that would cross goes back to the planned one
for it in range(SM):
    t = s.copy(); t[1:-1] = 0.25 * s[:-2] + 0.5 * s[1:-1] + 0.25 * s[2:]
    for g, fs in GROUPS.items():
        for f in fs: t[F.index(f)] = pin[g]
    for i in range(n):
        if cell(i, t[i]) > 0 or cell(i, t[i] - step / 2) > 0 or cell(i, t[i] + step / 2) > 0: t[i] = s[i]
    s = t
json.dump(dict(side=SIDE, pin=pin, curve={str(f): math.radians(float(v)) for f, v in zip(F, s)}, old={str(f): math.radians(float(b)) for f, b in zip(F, base)}, bad=bad), open(OUT, 'w'))
print('LAMPPLAN', SIDE, 'pins', pin, 'crossing frames on the path', len(bad), bad[:12], 'range %.1f..%.1f (v12 %.1f..%.1f)' % (s.min(), s.max(), base.min(), base.max()), 'max step %.1f deg/frame (v12 %.1f)' % (np.abs(np.diff(s)).max(), np.abs(np.diff(base)).max()))
print(' '.join('%d:%.0f' % (f, s[F.index(f)]) for f in range(402, 1201, 14)))
