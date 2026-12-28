"""UI-AMMO-2: the play camera and the grey-box rifle, rebuilt from the game's own numbers, to measure what is seen.
Camera: ValleySettings.CameraSettings (pivot 1.8 up, 0.4 right, 1.85 back, fov 70). Rifle: LoopGun.MakeRifle, scale 1.3.
x right, y up, z forward; his feet at 0,0,0."""
import numpy as np
from PIL import Image, ImageDraw

RS = 1.3
RIFLE = dict(receiver=((0, .03, .1), (.045, .06, .3), 0), handguard=((0, .03, .31), (.042, .048, .16), 0), barrel=((0, .04, .43), (.02, .02, .2), 0),
             stock=((0, .015, -.15), (.035, .07, .2), 0), grip=((0, -.045, 0), (.03, .09, .04), -14), sight=((0, .072, .1), (.016, .022, .07), 0),
             magazine=((0, -.06, .13), (.028, .12, .05), 12))
FACES = [(0, 1, 3, 2), (4, 5, 7, 6), (0, 1, 5, 4), (2, 3, 7, 6), (0, 2, 6, 4), (1, 3, 7, 5)]


def rot(yaw=0, pitch=0, roll=0):
    """pitch up is positive"""
    y, p, r = np.radians([yaw, pitch, roll])
    Y = np.array([[np.cos(y), 0, np.sin(y)], [0, 1, 0], [-np.sin(y), 0, np.cos(y)]])
    P = np.array([[1, 0, 0], [0, np.cos(p), np.sin(p)], [0, -np.sin(p), np.cos(p)]])
    R = np.array([[np.cos(r), -np.sin(r), 0], [np.sin(r), np.cos(r), 0], [0, 0, 1]])
    return Y @ P @ R


def corners(c, s, tilt=0):
    q = np.array([[x, y, z] for x in (-.5, .5) for y in (-.5, .5) for z in (-.5, .5)]) * s
    return q @ rot(pitch=-tilt).T + c


class Cam:
    def __init__(self, down=9.2, h=1080, up=1.8, right=.4, back=1.85, fov=70):
        self.h, self.w = h, h * 16 // 9
        self.f = h / 2 / np.tan(np.radians(fov / 2))
        self.R = rot(pitch=-down)
        self.o = np.array([right, up, 0]) - self.R @ np.array([0, 0, back])

    def px(self, p):
        q = (np.asarray(p, float) - self.o) @ self.R
        return np.c_[self.w / 2 + q[..., 0] / q[..., 2] * self.f, self.h / 2 - q[..., 1] / q[..., 2] * self.f, q[..., 2]]


def draw(cam, quads, ss=1):
    """quads: [(id, 4x3 world)] -> id map with a depth test"""
    W, H = cam.w * ss, cam.h * ss
    ids, zb = np.zeros((H, W), int), np.full((H, W), 1e9)
    for i, q in quads:
        p = cam.px(q)
        xy = p[:, :2] * ss
        x0, y0 = np.floor(xy.min(0)).astype(int)
        x1, y1 = np.ceil(xy.max(0)).astype(int) + 1
        x0, y0, x1, y1 = max(x0, 0), max(y0, 0), min(x1, W), min(y1, H)
        if x1 <= x0 or y1 <= y0:
            continue
        m = Image.new('1', (x1 - x0, y1 - y0))
        ImageDraw.Draw(m).polygon([(a - x0, b - y0) for a, b in xy], fill=1)
        m = np.array(m)
        A = np.c_[xy, np.ones(4)]   # 1/z is linear on the screen
        k = np.linalg.lstsq(A, 1 / p[:, 2], rcond=None)[0]
        gy, gx = np.mgrid[y0:y1, x0:x1]
        iz = k[0] * gx + k[1] * gy + k[2]
        z = 1 / np.maximum(iz, 1e-6)
        s = m & (z < zb[y0:y1, x0:x1])
        zb[y0:y1, x0:x1][s] = z[s]
        ids[y0:y1, x0:x1][s] = i
    return ids, zb


def rifle_quads(o, R, skip=()):
    out = []
    for i, (n, (c, s, t)) in enumerate(RIFLE.items(), 1):
        if n in skip:
            continue
        v = corners(np.array(c), np.array(s), t) * RS @ R.T + o
        out += [(i, v[list(f)]) for f in FACES]
    return out


NAMES = [''] + list(RIFLE)

# fitted to the two stills (dark-pixel overlap 0.85 and 0.82): grip position, (yaw, pitch, roll)
FIT = {'aim': ((.166, 1.188, .349), (-1.875, -8.375, -13.0)), 'low': ((.265, 1.071, .273), (-3.114, 1.494, .1))}


def on_rifle(pose, pts):
    o, e = FIT[pose]
    return np.array(pts, float) * RS @ rot(*e).T + np.array(o)


PHI = [32 + d for d in (-53, -34, -15, 15, 34, 53)]   # degrees round the hip from the spine, right is plus: 3 + 3


def spare(phi, yaw, c=(0, 0, 0), y=.93, rx=.135, rz=.105, line=.008):
    """a spare on the belt, thin edge out: 3.6 wide, 15.6 high, 6.5 deep (the game's own box). faces, line quad"""
    a = np.radians(phi)
    at = np.array([rx * np.sin(a), 0, -rz * np.cos(a)])
    n = np.array([np.sin(a) / rx, 0, -np.cos(a) / rz])
    n /= np.linalg.norm(n)
    M = np.stack([np.array([-n[2], 0, n[0]]), [0, 1, 0], n], 1)
    w = line / 2
    box = corners(np.array([0, y, .035]), np.array([.036, .156, .065])) @ M.T + at
    st = np.array([[-w, y - .05, .0685], [w, y - .05, .0685], [w, y + .05, .0685], [-w, y + .05, .0685]]) @ M.T + at
    Y = rot(yaw).T
    return [box[list(f)] @ Y + c for f in FACES], st @ Y + c


def hip(yaw, c=(0, 0, 0), y0=.7, y1=1.35, rx=.135, rz=.105, n=48):
    p = [np.array([rx * np.sin(2 * np.pi * i / n), 0, -rz * np.cos(2 * np.pi * i / n)]) for i in range(n + 1)]
    return [(1, np.array([a + [0, y0, 0], b + [0, y0, 0], b + [0, y1, 0], a + [0, y1, 0]]) @ rot(yaw).T + c) for a, b in zip(p, p[1:])]
