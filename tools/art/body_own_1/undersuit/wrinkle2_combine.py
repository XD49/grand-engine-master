# SUIT-WRINKLE-2 combine: painted base (paint_undersuit9: seams, stitches, zip, tint mask, no painted folds) + the BAKED cloth folds
# (wrinkle2_bake.py: tangent normal minus the low's own bake, AO) + a moderate dirt / wear / frost / salt pass. Cloth ("under") only:
# rib knit, pads, zip and plug keep their paint. The zip tape stays flat and stiff (folds fade out 1.3 cm either side of the centre).
# Everything darkens the grey albedo or lowers the tint mask a little, so the suit still takes any tint colour.
#   wear  (darker + shinier, rubbed): knees, seat, elbows, cuffs - and the fold crests a little
#   soot + oil (dark, lower tint, oil shinier): blotches on the front of the thighs (hands wiped), belly, forearms
#   frost rime (pale blue-white, matte, no tint): fold crests that face up (shoulders, tops of the forearms and thighs), the shoulders
#   salt lines (pale, broken tide lines): under the arms and across the lower back
# Run: python -I wrinkle2_combine.py <base tex dir> <bake dir> <out dir> <res>
import sys, os, json
import numpy as np
from PIL import Image
BASE, BAKE, OUT, RES = sys.argv[1], sys.argv[2], sys.argv[3], int(sys.argv[4]); os.makedirs(OUT, exist_ok=True)
US6 = "D:/Game Dev/art-out/body-own-1/us6"
FOLD = float(os.environ.get("WR2_FOLD", "1.0")); DIRT = float(os.environ.get("WR2_DIRT", "1.0"))
A = np.load(US6 + "/PL_UnderSuit.npz"); PARTS = json.load(open(US6 + "/info.json"))["parts"]
# ---- texel rasterizer: body position, normal and part per texel (PNG orientation: row 0 = v 1)
P = np.zeros((RES, RES, 3)); NN = np.zeros((RES, RES, 3)); PT = np.full((RES, RES), -1)
for t in range(len(A["part"])):
    uv = A["uv"][t] * RES; uv = np.stack([uv[:, 0], RES - uv[:, 1]], 1) - .5
    x0, y0 = np.floor(uv.min(0)).astype(int); x1, y1 = np.ceil(uv.max(0)).astype(int)
    x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, RES - 1), min(y1, RES - 1)
    if x1 < x0 or y1 < y0: continue
    X, Y = np.meshgrid(np.arange(x0, x1 + 1), np.arange(y0, y1 + 1)); q = np.stack([X.ravel(), Y.ravel()], 1).astype(float)
    a, b, c = uv; m = np.array([[b[0] - a[0], c[0] - a[0]], [b[1] - a[1], c[1] - a[1]]])
    if abs(np.linalg.det(m)) < 1e-9: continue
    l = np.linalg.solve(m, (q - a).T).T; w = np.stack([1 - l.sum(1), l[:, 0], l[:, 1]], 1); ok = (w > -.02).all(1)
    X, Y, w = X.ravel()[ok], Y.ravel()[ok], w[ok]
    P[Y, X] = w @ A["pos"][t]; NN[Y, X] = w @ A["nrm"][t]; PT[Y, X] = A["part"][t]
valid = PT >= 0
for _ in range(4):                                                      # grow into the gutter so edge texels get values
    for arr in (P, NN):
        s = np.zeros_like(arr); c = np.zeros(PT.shape)
        for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            sh = np.roll(valid, (dy, dx), (0, 1)); s += np.roll(arr, (dy, dx), (0, 1)) * sh[..., None]; c += sh
        arr[~valid] = (s / np.maximum(c, 1)[..., None])[~valid]
    nv = valid.copy()
    for dy, dx in ((0, 1), (0, -1), (1, 0), (-1, 0)):
        sh = np.roll(valid, (dy, dx), (0, 1)); PT = np.where(~valid & sh, np.roll(PT, (dy, dx), (0, 1)), PT); nv |= sh
    valid = nv
NN /= np.linalg.norm(NN, axis=2, keepdims=True) + 1e-9
x, y, z = P[..., 0], P[..., 1], P[..., 2]; ax = np.abs(x)
under = PT == PARTS.index("under")
# ---- bakes, 1024 -> RES (Blender pixel rows bottom-up -> flip)
def down(a):
    a = a[::-1]; k = a.shape[0] // RES; return a.reshape(RES, k, RES, k, *a.shape[2:]).mean((1, 3))
n1 = down(np.load(BAKE + "/bake_N.npy")) * 2 - 1; n0 = down(np.load(BAKE + "/bake_N0.npy")) * 2 - 1; ao = down(np.load(BAKE + "/bake_AO.npy"))
fx, fy = n1[..., 0] - n0[..., 0], n1[..., 1] - n0[..., 1]
fade = np.where(y < -.02, np.clip((ax - .013) / .012, 0, 1), 1.)          # folds fade out on the front zip tape
fw = under * fade * FOLD; fx *= fw; fy *= fw
ao = np.where(under, ao, 1.); ao = 1 - (1 - np.clip(ao, 0, 1)) * fade
# crest / valley from the fold normal field (divergence; + = crest)
dv = (np.roll(fx, -1, 1) - np.roll(fx, 1, 1)) - (np.roll(fy, -1, 0) - np.roll(fy, 1, 0)); crest = np.clip(-dv * 4, 0, 1) * under; valley = np.clip(dv * 4, 0, 1) * under
# ---- base maps
Ab = np.asarray(Image.open(BASE + "/PL_UnderSuit_A.png").convert("RGB"), float) / 255; Nb = np.asarray(Image.open(BASE + "/PL_UnderSuit_N.png").convert("RGB"), float) / 255 * 2 - 1
MS = np.asarray(Image.open(BASE + "/PL_UnderSuit_MS.png").convert("RGBA"), float) / 255; T = np.asarray(Image.open(BASE + "/PL_UnderSuit_T.png").convert("L"), float) / 255
# ---- noise (value noise on body positions, deterministic)
def vnoise(p, f, seed):
    q = p * f; i = np.floor(q).astype(np.int64); r = q - i; r = r * r * (3 - 2 * r); out = 0
    for dx in (0, 1):
        for dy in (0, 1):
            for dz in (0, 1):
                h = (i[..., 0] + dx) * 73856093 ^ (i[..., 1] + dy) * 19349663 ^ (i[..., 2] + dz) * 83492791 ^ seed * 2654435761
                h = ((h * 2654435761) >> 7) & 0xFFFF; v = h / 65535.
                out = out + v * (r[..., 0] if dx else 1 - r[..., 0]) * (r[..., 1] if dy else 1 - r[..., 1]) * (r[..., 2] if dz else 1 - r[..., 2])
    return out
def fbm(p, f, seed, o=4): return sum(vnoise(p, f * 2 ** k, seed + k) * .5 ** k for k in range(o)) / (2 - .5 ** (o - 1))
def win(v, c, w): return np.exp(-((v - c) / w) ** 2)
n1f, n2f = fbm(P, 9, 1), fbm(P, 30, 2)
arm = ((ax > .19) & (z > 1.25)).astype(float); leg = ((z < .88) & (ax < .30)).astype(float)
# wear zones (T-pose rest positions, as the WRINKLE-1 painter)
def sm(v, lo, hi): return np.clip((v - lo) / (hi - lo), 0, 1)        # soft edge (hard boxes read as patches sewn on: 1st combine)
jit = .03 * (fbm(P, 6, 31) - .5)                                          # ragged zone edges
knee = leg * win(z + jit, .50, .075) * sm(-y, -.01, .04)                  # front of the knee
seat = sm(y, .0, .05) * win(z + jit, .90, .07) * sm(.19 - ax, 0, .05)
elbow = arm * win(ax + jit, .458, .05) * sm(y, -.03, .03)                 # back of the elbow
cuff = arm * sm(ax + jit, .58, .63) + leg * sm(.27 - z - jit, 0, .06)
wear = np.clip(knee * 1.1 + seat * .9 + elbow * .9 + cuff * .8, 0, 1) * (.55 + .7 * n1f) + .10 * crest      # crests only a touch (at .35 their shine read as white scribbles)
wear = np.clip(wear, 0, 1) * under * DIRT
soot_z = leg * sm(-y, -.01, .03) * win(z, .70, .12) + sm(-y, .02, .05) * win(z, 1.05, .08) * sm(.17 - ax, 0, .04) * .7 + arm * win(ax, .54, .07) * .6
soot = np.clip((fbm(P, 14, 5) - .55) * 6, 0, 1) * soot_z * under * DIRT
oil = np.clip((fbm(P, 22, 9) - .68) * 8, 0, 1) * np.maximum(leg, (z > .9) & (z < 1.2)) * under * DIRT
up = np.clip(NN[..., 2], 0, 1)
patch = sm(fbm(P, 12, 23), .45, .70)                                          # frost sits in patches, not over whole panels
# shoulders only (in the T-pose rest the top of the ARM also faces up: 1st gate painted the whole upper arm white), fold tops only where
# they face the sky; both kept thin (1st gate read as peeling white paint)
frost = np.clip(crest * .7 * sm(up, .45, .8) + sm(z, 1.36, 1.42) * sm(NN[..., 2], .35, .7) * .7 * sm(ax, .06, .10) * sm(.24 - ax, 0, .04) * patch, 0, 1) * (.35 + .6 * n2f) * under * DIRT
frost = np.clip(frost, 0, 1)
sz = ((np.hypot(ax - .19, z - 1.30) < .07) & (np.abs(y) < .05)) * 1. + ((y > .03) & (np.abs(z - 1.08) < .07) & (ax < .16)) * 1.
# soft tide bands, not hard broken strokes (2nd gate: hard thin iso lines read as white scribbles)
iso = np.clip(1 - np.abs(((fbm(P, 11, 13) * 4.0) % 1) - .5) / .12, 0, 1); salt = .45 * iso * sz * sm(fbm(P, 40, 17), .35, .6) * under * DIRT
# ---- apply
Aw = Ab.copy(); ms = MS.copy(); tm = T.copy()
shade = (.50 + .50 * ao) * (1 - .10 * valley) * (1 + .06 * crest)
Aw *= np.where(under[..., None], shade[..., None], 1.)
Aw *= (1 - .30 * wear)[..., None]; ms[..., 3] = np.clip(ms[..., 3] + .18 * wear, 0, 1)
Aw = Aw * (1 - .55 * soot[..., None]) + np.array([.09, .08, .07]) * .0; tm *= 1 - .55 * soot
Aw *= (1 - .35 * oil)[..., None]; ms[..., 3] = np.clip(ms[..., 3] + .15 * oil, 0, 1); tm *= 1 - .25 * oil
fc = np.array([.74, .78, .84]); Aw = Aw * (1 - .75 * frost[..., None]) + fc * .75 * frost[..., None]; tm *= 1 - .85 * frost; ms[..., 3] *= 1 - .6 * frost
sc_ = np.array([.70, .69, .65]); Aw = Aw * (1 - .6 * salt[..., None]) + sc_ * .6 * salt[..., None]; tm *= 1 - .7 * salt
# normal: whiteout blend of the painted detail (seams, stitches, zip) with the baked folds
Nf = np.dstack([Nb[..., 0] + fx, Nb[..., 1] + fy, Nb[..., 2]]); Nf /= np.linalg.norm(Nf, axis=2, keepdims=True)
def sv(a, n, mode="RGB"): Image.fromarray(np.uint8(np.clip(a, 0, 1) * 255 + .5), mode).save(OUT + f"/PL_UnderSuit_{n}.png")
sv(Aw, "A"); sv(Nf * .5 + .5, "N"); sv(ms, "MS", "RGBA"); sv(tm, "T", "L")
np.savez_compressed(OUT + "/masks.npz", wear=wear, soot=soot, oil=oil, frost=frost, salt=salt, crest=crest, ao=ao)
print("COMBINE", OUT, "fold |xy| p99 %.2f" % np.percentile(np.hypot(fx, fy)[under], 99), "frost %.3f wear %.3f soot %.3f salt %.4f" % (frost[under].mean(), wear[under].mean(), soot[under].mean(), salt[under].mean()))
