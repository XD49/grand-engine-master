# BODY-SUIT-2 step 2 (numpy, no AI): paint the A1 heated under-suit straight into v03's atlas.
# Every texel knows its 3D point and its polygon, so seams, stitches, panel padding and the shoulder cap are drawn
# ON the mesh's own polygon edges (the facets read as the suit's construction). Surfaces are CC0 photos
# (ambientCG / Poly Haven), projected in 3D and painted down to 1024 (PS2 rule: real detail, low resolution).
# run: python suit2_paint.py <work dir>     -> <work>/suit_1024.png (+ suit_masks.png for checking)
import sys, os, math
import numpy as np
from PIL import Image
from scipy import ndimage
W = sys.argv[1]; D = np.load(os.path.join(W, "mesh.npz"))
SRC = "D:/Game Dev/art-out/base-body-1/src/"
N = 2048; OUTN = 1024                                      # paint at 2048, box down to 1024 so 1-px seams stay clean
V, TV, TUV, TP = D["V"], D["tri_v"], D["tri_uv"], D["tri_p"]
PE, PA, PN, PC = D["pe"], D["pa"], D["pn"], D["pc"]
rng = np.random.default_rng(7)

# ------------------------------------------------------------------ rasterise: texel -> polygon, 3D point
pid = np.full((N, N), -1, np.int32); pos = np.zeros((N, N, 3), np.float32)
for t in range(len(TV)):
    uv = TUV[t] * N; p3 = V[TV[t]]
    x0, y0 = np.floor(uv.min(0)).astype(int) - 1; x1, y1 = np.ceil(uv.max(0)).astype(int) + 1
    x0, y0 = max(x0, 0), max(y0, 0); x1, y1 = min(x1, N - 1), min(y1, N - 1)
    xs, ys = np.meshgrid(np.arange(x0, x1 + 1) + 0.5, np.arange(y0, y1 + 1) + 0.5)
    a, b, c = uv; den = (b[1] - c[1]) * (a[0] - c[0]) + (c[0] - b[0]) * (a[1] - c[1])
    if abs(den) < 1e-12: continue
    w0 = ((b[1] - c[1]) * (xs - c[0]) + (c[0] - b[0]) * (ys - c[1])) / den
    w1 = ((c[1] - a[1]) * (xs - c[0]) + (a[0] - c[0]) * (ys - c[1])) / den
    w2 = 1 - w0 - w1; m = (w0 >= -1e-4) & (w1 >= -1e-4) & (w2 >= -1e-4)
    yy, xx = (ys[m] - 0.5).astype(int), (xs[m] - 0.5).astype(int)
    pid[yy, xx] = TP[t]; pos[yy, xx] = w0[m, None] * p3[0] + w1[m, None] * p3[1] + w2[m, None] * p3[2]
filled = pid >= 0
# texel size check
tri_area3 = [0.5 * np.linalg.norm(np.cross(V[v[1]] - V[v[0]], V[v[2]] - V[v[0]])) for v in TV]
print("TEXELS/m at 1024:", round(math.sqrt(filled.sum() / 4 / sum(tri_area3)), 1), "fill", round(filled.mean(), 3))
# pad: every empty texel copies its nearest filled one (no seams bleeding to background)
idx = ndimage.distance_transform_edt(~filled, return_distances=False, return_indices=True)
pid = pid[idx[0], idx[1]]; pos = pos[idx[0], idx[1]]
nrm = PN[pid]; X, Y, Z = pos[..., 0], pos[..., 1], pos[..., 2]; ax = np.abs(X)

# ------------------------------------------------------------------ sewn panels (per polygon) and the polygon across each edge
def panel_of(c, n):
    ax_ = abs(c[0])
    if c[2] > 1.515: return 1                                                    # knit hood
    if c[2] > 1.445 and ax_ < 0.085: return 2                                    # knit collar
    if ax_ > 0.752: return 3                                                     # glove liner
    if ax_ > 0.69 and c[2] > 1.2: return 4                                       # wrist cuff
    if c[2] < 0.105: return 5                                                    # sock
    if c[2] < 0.165: return 6                                                    # ankle cuff
    if c[2] > 1.40 and 0.075 < ax_ < 0.27 and n[2] > 0.30: return 7              # padded shoulder cap
    if ax_ > 0.20 and c[2] > 1.25: return 8 + (c[0] > 0)                         # sleeves
    if c[2] > 0.93: return 10 + (n[1] > 0)                                       # body front / back
    return 12 + (n[1] > 0) + 2 * (c[0] > 0)                                      # legs front / back, each side
PANEL = np.array([panel_of(PC[i], PN[i]) for i in range(len(PC))])
emap = {}
for pi_ in range(PE.shape[0]):
    for k in range(PE.shape[1]):
        a_, b_ = PE[pi_, k]
        if a_ >= 0: emap.setdefault(tuple(sorted((a_, b_))), []).append(pi_)
NB = np.full(PE.shape[:2], -1)
for pi_ in range(PE.shape[0]):
    for k in range(PE.shape[1]):
        a_, b_ = PE[pi_, k]
        if a_ >= 0: NB[pi_, k] = [q for q in emap[tuple(sorted((a_, b_)))] if q != pi_][0] if len(emap[tuple(sorted((a_, b_)))]) > 1 else -1
SEAM = (NB >= 0) & (PANEL[np.maximum(NB, 0)] != PANEL[:, None])
# ------------------------------------------------------------------ nearest polygon edge: distance, fold angle, run
dmin = np.full((N, N), 9.0, np.float32); amin = np.zeros((N, N), np.float32); tmin = np.zeros((N, N), np.float32)
dseam = np.full((N, N), 9.0, np.float32); tseam = np.zeros((N, N), np.float32)
for k in range(PE.shape[1]):
    e = PE[pid, k]; ok = e[..., 0] >= 0
    A = V[np.maximum(e[..., 0], 0)]; B = V[np.maximum(e[..., 1], 0)]
    AB = B - A; L2 = np.maximum((AB ** 2).sum(-1), 1e-12)
    t = np.clip(((pos - A) * AB).sum(-1) / L2, 0, 1); d = np.linalg.norm(pos - (A + AB * t[..., None]), axis=-1)
    d = np.where(ok, d, 9.0); better = d < dmin
    dmin = np.where(better, d, dmin); amin = np.where(better, PA[pid, k], amin); tmin = np.where(better, t * np.sqrt(L2), tmin)
    sb = SEAM[pid, k] & (d < dseam); dseam = np.where(sb, d, dseam); tseam = np.where(sb, t * np.sqrt(L2), tseam)
def ss(a, b, x):
    t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)

# ------------------------------------------------------------------ regions (v03 joints: wrist |x| .752, ankle z .103, neck top 1.505)
head = Z > 1.515
neck = (Z > 1.445) & (Z <= 1.515) & (ax < 0.085)
hand = ax > 0.752
cuffw = (ax > 0.69) & ~hand & (Z > 1.2)
foot = Z < 0.105
cuffa = (Z >= 0.105) & (Z < 0.165)
pc, pn = PC[pid], PN[pid]
cap = (pc[..., 2] > 1.40) & (np.abs(pc[..., 0]) > 0.075) & (np.abs(pc[..., 0]) < 0.27) & (pn[..., 2] > 0.30) & ~head & ~neck
arm = (ax > 0.19) & (Z > 1.25)
knit = head | neck | hand | cuffw | foot | cuffa
suit = ~knit & ~cap

# ------------------------------------------------------------------ photo sampling in 3D ("along" axis = along the limb)
def photo(fn, gray=True):
    im = Image.open(SRC + fn).convert("RGB"); a = np.asarray(im, np.float32) / 255
    return a.mean(-1) if gray else a
def sample(img, u, v, tile):
    h, w = img.shape[:2]; i = (np.mod(v / tile, 1) * h).astype(int) % h; j = (np.mod(u / tile, 1) * w).astype(int) % w
    return img[i, j]
along_x = arm | hand | cuffw
# 2D coords on the surface: u across the limb, v along it (ribs and wires run along v)
dom = np.argmax(np.abs(nrm), -1)
u = np.where(along_x, np.where(dom == 2, Y, Z), np.where(dom == 0, Y, X))
v = np.where(along_x, X, Z)
def detail(fn, tile, con):
    g = sample(photo(fn), u, v, tile); return (g - g.mean()) / (g.std() + 1e-6) * con
wool = detail("acg/Fabric031/Fabric031_1K-JPG_Color.jpg", 0.22, 0.06)
twill = detail("ph/denmin_fabric_02_Diffuse.jpg", 0.30, 0.035)
knitd = detail("ph/knitted_fleece_Diffuse.jpg", 0.09, 0.10)
leath = detail("ph/fabric_leather_02_Diffuse.jpg", 0.35, 0.08)
dirt = sample(photo("ph/burned_ground_01_Diffuse.jpg"), u + 0.37 * v, v - 0.21 * u, 0.9); dirt = (dirt - dirt.mean()) / dirt.std()
big = ndimage.gaussian_filter(rng.standard_normal((64, 64)), 3, mode="wrap"); big = (big - big.mean()) / big.std()
def smooth_sample(img, uu, vv, tile):
    h, w = img.shape; return ndimage.map_coordinates(img, [np.mod(vv / tile, 1) * h, np.mod(uu / tile, 1) * w], order=1, mode="grid-wrap")
blot = smooth_sample(big, u * 0.7 + 0.3 * Y, v * 0.7 + 0.5 * X, 1.3)

# ------------------------------------------------------------------ base colours (sRGB 0-1), then light/dark painting
SUIT = np.array([0.225, 0.245, 0.27]); KNIT = np.array([0.31, 0.29, 0.21]); SOCK = np.array([0.44, 0.42, 0.39])
CAP = np.array([0.20, 0.16, 0.12]); GRIME = np.array([0.12, 0.105, 0.09])
col = np.zeros((N, N, 3), np.float32)
col[suit] = SUIT; col[cap] = CAP; col[knit] = KNIT; col[foot | cuffa] = SOCK
tex = np.where(suit, wool + twill, np.where(cap, leath, knitd))
col *= (1 + tex)[..., None]
# knit ribs on cuffs, collar and sock tops: stripes along the limb
rib = 0.5 + 0.5 * np.cos(2 * math.pi * u / 0.009)
ribz = cuffw | cuffa | neck | (head & (Z < 1.545))
col[ribz] *= (0.82 + 0.22 * rib[ribz])[..., None]

# panel padding: each facet is a sewn panel, fuller in the middle, pulled in at its seams
seam_edge = amin > 7.0
sp = suit | cap
# padding: a soft pull-in toward every fold, a deeper one toward real seams (no drawn lines on plain folds)
col[sp] *= (0.90 + 0.10 * np.where(seam_edge, ss(0.0, 0.03, dmin), 1.0))[sp][..., None]
col[sp] *= (0.82 + 0.18 * ss(0.0, 0.022, dseam))[sp][..., None]
groove = dseam < 0.0016
stitch = (np.abs(dseam - 0.0050) < 0.0009) & (np.mod(tseam / 0.0070, 1) < 0.55)
col[groove & sp] *= 0.62
col[stitch & sp] = col[stitch & sp] * 0.72 + 0.28 * np.array([0.46, 0.44, 0.38])

# heating wires: quilted channels along the limb every 4.2 cm (dark stitch line + raised light ridge beside it)
wl = np.mod(u / 0.042, 1)
wire = suit & (ax < 0.70) & (Z > 0.17) & ~(arm & (ax < 0.24))
col[wire & (wl < 0.035)] *= 0.80
col[wire & (wl > 0.045) & (wl < 0.14)] *= 1.05
# padded shoulder cap: diamond quilting + heavier edge
dq = (np.mod((X + Y) / 0.035, 1) < 0.06) | (np.mod((X - Y) / 0.035, 1) < 0.06)
col[cap & dq] *= 0.65
# front zip: collar to crotch on the centre line
zip_ = (np.abs(X) < 0.0065) & (nrm[..., 1] < -0.3) & (Z > 0.93) & (Z < 1.48)
teeth = zip_ & (np.mod(Z / 0.0045, 1) < 0.5)
col[zip_] = np.array([0.10, 0.10, 0.10]); col[teeth & (np.abs(X) < 0.0035)] = np.array([0.42, 0.41, 0.38])
col[suit & (np.abs(np.abs(X) - 0.010) < 0.0012) & (nrm[..., 1] < -0.3) & (Z > 0.93) & (Z < 1.48)] *= 0.55   # zip tape stitch
# heater plug on the right hip (figure's right = -x): bakelite block, brass pins, lead down the thigh
plug = (np.abs(X + 0.165) < 0.018) & (np.abs(Z - 0.985) < 0.030) & (nrm[..., 0] < -0.5)
col[plug] = np.array([0.07, 0.06, 0.055])
pins = plug & ((np.abs(Z - 0.975) < 0.004) | (np.abs(Z - 0.995) < 0.004)) & (np.abs(Y + 0.0) < 0.006)
col[pins] = np.array([0.55, 0.43, 0.22])
lead = (nrm[..., 0] < -0.3) & (Z < 0.955) & (Z > 0.55) & (np.abs(Y - 0.004 * np.sin(Z * 20)) < 0.0045) & ~plug
col[lead] = np.array([0.08, 0.075, 0.07])

# balaclava: knit hood over the whole head, one eye opening on the front
EZ = 1.666
eye_open = head & (np.abs(Z - EZ) < 0.016) & (np.abs(X) < 0.054) & (nrm[..., 1] < -0.2)
rim = head & ~eye_open & (np.abs(Z - EZ) < 0.022) & (np.abs(X) < 0.060) & (nrm[..., 1] < -0.2)
skin = np.array([0.47, 0.34, 0.27]) * (1 + 0.5 * twill[..., None])
col[eye_open] = skin[eye_open]
ex = (np.abs(X) - 0.030) / 0.014; ez = (Z - EZ + 0.001) / 0.0055
socket = eye_open & (ex ** 2 + ez ** 2 < 1)
col[socket] = np.array([0.06, 0.05, 0.05])
col[eye_open & (Z - EZ > 0.006)] *= 0.55                                     # brow shadow under the knit
col[eye_open & (Z - EZ < -0.010)] *= 0.80
col[rim] *= 0.70                                                             # rolled knit edge
col[head & ~eye_open & (np.abs(X) < 0.004) & (Z > 1.69)] *= 0.7             # centre seam of the hood, back and top

# ------------------------------------------------------------------ wear: grime in seams and folds, knees, seat, elbows, cuffs
g = np.zeros((N, N), np.float32)
g += 0.35 * ss(0.010, 0.0, dmin) * seam_edge                                # dirt collects in seams
g += 0.55 * ss(0.26, 0.05, Z)                                               # lower legs: snow-wet and muddy
g += 0.45 * np.exp(-((Z - 0.50) / 0.06) ** 2) * (nrm[..., 1] < 0)            # knees
g += 0.40 * np.exp(-((Z - 0.90) / 0.08) ** 2) * (nrm[..., 1] > 0.2)          # seat
g += 0.35 * np.exp(-((ax - 0.46) / 0.05) ** 2) * arm * (nrm[..., 2] < 0.2)   # elbows
g += 0.30 * (cuffw | hand) + 0.30 * foot * (nrm[..., 2] < 0.5) + 0.15
g += 0.18 * np.clip(blot, 0, None) + 0.10 * np.clip(dirt, -1, 2)
g = np.clip(g * (0.75 + 0.35 * np.clip(dirt * 0.5 + 0.5, 0, 1)), 0, 0.85)
g = np.where(foot | cuffa, np.minimum(g, 0.42), g); g = np.where(head, np.minimum(g, 0.30), g)
col = col * (1 - g[..., None]) + GRIME * g[..., None] * (0.8 + 0.2 * (1 + dirt[..., None] * 0.3))
# painted-down light (PS2 habit): undersides and armpits a touch darker, tops a touch lighter
col *= (0.86 + 0.14 * np.clip(nrm[..., 2] * 0.5 + 0.5, 0, 1))[..., None]
pit = np.exp(-((ax - 0.19) / 0.04) ** 2) * np.exp(-((Z - 1.40) / 0.06) ** 2)
col *= (1 - 0.35 * pit)[..., None]
# a few scorch marks from the wreck fire
sc = np.clip((blot - 2.0) * 2, 0, 1) * suit
col *= (1 - 0.35 * sc)[..., None]

col = np.clip(col, 0, 1)
img = Image.fromarray((col * 255 + 0.5).astype(np.uint8)).resize((OUTN, OUTN), Image.BOX).transpose(Image.FLIP_TOP_BOTTOM)
img.save(os.path.join(W, "suit_1024.png"))
m = np.zeros((N, N, 3), np.uint8); m[suit] = (70, 90, 120); m[cap] = (160, 60, 40); m[knit] = (90, 110, 50); m[groove] = 255; m[zip_] = (255, 255, 0)
Image.fromarray(m).resize((OUTN, OUTN), Image.NEAREST).transpose(Image.FLIP_TOP_BOTTOM).save(os.path.join(W, "suit_masks.png"))
print("PAINTED", "cap texels", int(cap.sum()), "seam-edge share", round(float(seam_edge.mean()), 2))
