"""UI-BODY-1: draws Art's real heat pack (pack15_HIGH3.blend, the scene behind stoker_pack_v15.fbx) through the play camera, small and flat-shaded, so it can sit on the stills.
My frame: x right, y up, z forward, his feet at 0. The head and the torn wires are not in Art's file yet: plain stand-ins by me."""
import os
import numpy as np
from PIL import Image
import ammo_view as V

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), '../..'))
D = np.load(ROOT + '/reports/ui/ui-body-1/_raw/pack_v15.npz')
NM = [str(n) for n in D['names']]
T0 = np.stack([-D['T'][..., 0], D['T'][..., 2], -D['T'][..., 1]], -1)
TEX = np.asarray(Image.open(ROOT + '/ArtSource/Characters/Stoker/G/tex_v15g/stoker_v15g_albedoB_1024.png').convert('RGB')) / 255.
FLAT = {'pk_strap': (.35, .34, .33), 'pk_rope': (.44, .40, .33), 'pk_scrap': (.36, .35, .34), 'pk_rag': (.40, .37, .34), 'm14_embers': (.1, .06, .05), 'm14_grille_glow': (.2, .19, .185)}
AX = np.array([0, 1.26, -.30])                                     # middle of the ring

uv = D['U'].mean(1) % 1
COL = TEX[((1 - uv[:, 1]) * 1023).astype(int), (uv[:, 0] * 1023).astype(int)]
KIND = np.zeros(len(T0), int)                                     # 1 ring, 2 embers
for i, n in enumerate(NM):
    s = D['M'] == i
    if n in FLAT:
        COL[s] = FLAT[n]
    KIND[s] = 1 if 'glow' in n else 2 if 'ember' in n else 0
keep = (T0.mean(1)[:, 2] < -.07) & (np.abs(T0.mean(1)[:, 0]) < .2)
T0, COL, KIND = T0[keep], COL[keep], KIND[keep]


def boxes(c, s, tilt=0):
    v = V.corners(np.array(c, float), np.array(s, float), tilt)
    return [t for f in V.FACES for t in (v[[f[0], f[1], f[2]]], v[[f[0], f[2], f[3]]])]


def wire(p):
    out = []
    for a, b in zip(p, p[1:]):
        a, b = np.array(a, float), np.array(b, float)
        for w in ([.004, 0, 0], [0, .003, .003]):
            w = np.array(w)
            out += [np.array([a - w, b - w, b + w]), np.array([a - w, b + w, a + w])]
    return out


HEAD = boxes((0, 1.485, -.205), (.13, .075, .11)) + boxes((0, 1.455, -.2), (.08, .03, .08))
EYE = boxes((0, 1.487, -.261), (.08, .014, .006))
WIRES = [t for p in ([(-.15, 1.36, -.2), (-.19, 1.34, -.22), (-.205, 1.30, -.23)], [(-.15, 1.33, -.22), (-.18, 1.29, -.24), (-.185, 1.25, -.24)], [(.15, 1.37, -.2), (.19, 1.36, -.22), (.21, 1.32, -.22)],
                     [(.15, 1.33, -.22), (.185, 1.31, -.24), (.19, 1.26, -.25)], [(-.05, 1.12, -.2), (-.06, 1.05, -.21), (-.04, 1.0, -.2)], [(.0, 1.12, -.21), (.01, 1.04, -.22), (.0, .985, -.2)], [(.05, 1.12, -.2), (.065, 1.06, -.21), (.06, 1.02, -.2)]) for t in wire(p)]
for q, c in ((HEAD, (.26, .27, .29)), (EYE, (.05, .05, .055)), (WIRES, (.09, .085, .08))):
    T0, COL, KIND = np.concatenate([T0, np.array(q)]), np.concatenate([COL, np.tile(c, (len(q), 1))]), np.concatenate([KIND, np.zeros(len(q), int)])

NAT = np.degrees(np.arctan2(T0.mean(1)[:, 0], T0.mean(1)[:, 1] - 1.25)) % 360        # clock angle on the ring, 0 at the top


def place(p, yaw, lean, roll, at):
    """turn about the spine at chest height, then move"""
    piv = np.array([0, 1.25, 0])
    return (np.asarray(p, float) - piv) @ V.rot(yaw, -lean, roll).T + piv + at


def raster(cam, tris, box, ss=3):
    x0, y0, x1, y1 = box
    W, H = (x1 - x0) * ss, (y1 - y0) * ss
    ids, zb = np.full((H, W), -1), np.full((H, W), 1e9)
    P = cam.px(tris.reshape(-1, 3)).reshape(-1, 3, 3)
    P[..., 0], P[..., 1] = (P[..., 0] - x0) * ss, (P[..., 1] - y0) * ss
    for i, p in enumerate(P):
        a, b = np.maximum(np.floor(p[:, :2].min(0)).astype(int), 0), np.ceil(p[:, :2].max(0)).astype(int) + 1
        b = np.minimum(b, (W, H))
        if (b <= a).any():
            continue
        gx, gy = np.meshgrid(np.arange(a[0], b[0]) + .5, np.arange(a[1], b[1]) + .5)
        (ax, ay, az), (bx, by, bz), (cx, cy, cz) = p
        d = (by - cy) * (ax - cx) + (cx - bx) * (ay - cy)
        if abs(d) < 1e-9:
            continue
        u = ((by - cy) * (gx - cx) + (cx - bx) * (gy - cy)) / d
        v = ((cy - ay) * (gx - cx) + (ax - cx) * (gy - cy)) / d
        w = 1 - u - v
        z = 1 / np.maximum(u / az + v / bz + w / cz, 1e-9)
        s = (u >= 0) & (v >= 0) & (w >= 0) & (z < zb[a[1]:b[1], a[0]:b[0]])
        zb[a[1]:b[1], a[0]:b[0]][s] = z[s]
        ids[a[1]:b[1], a[0]:b[0]][s] = i
    return ids


# light: (ambient, direct, direction to the light), matched by eye to the man in each still
LIT = {'fire': ((.10, .105, .13), (.62, .34, .16), (.8, .15, .3)), 'dark': ((.085, .095, .115), (.05, .06, .07), (.3, .8, .2)),
       'day': ((.62, .65, .70), (.45, .44, .42), (.3, .85, -.3)), 'fog': ((.62, .64, .66), (.22, .22, .22), (0, 1, 0))}


def lit(cam, tris, col, light):
    n = np.cross(tris[:, 1] - tris[:, 0], tris[:, 2] - tris[:, 0])
    n /= np.linalg.norm(n, axis=1, keepdims=True) + 1e-12
    n[((tris.mean(1) - cam.o) * n).sum(1) > 0] *= -1
    am, di, d = [np.array(v) for v in LIT[light]]
    d = d / np.linalg.norm(d)
    k = np.clip(n @ d, 0, 1)[:, None]
    c = col * (am * (.75 + .25 * n[:, 1:2]) + di * k)
    if light == 'fog':
        c = c * .8 + .10
    return np.clip(c, 0, 1) * 255
