"""ENEMY-CONCEPT-1: the three swarm bodies (hauler, hound, strider) and three Shepherd looks as black outlines.
Own drawings (Pillow). Units are metres; side views face right; x = forward, y = up. No AI, nothing downloaded."""
import math, os, sys
from PIL import Image, ImageDraw
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '..', '..', 'enemy-ref-1', 'tools'))
from silhouettes import man as man_side, A_shep

INK = (20, 22, 26); CORE = (255, 132, 30); DEADCORE = (86, 74, 66); LAMP = (255, 214, 120)

def lerp(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))

class S:
    """small drawing board in metres, same calls as the ENEMY-REF-1 one, plus turn / shift / flip"""
    def __init__(s, w_m, h_m, ppm, ink=INK, bg=None, ground=0.12, ss=3, core=CORE):
        s.ss = ss; s.ppm = ppm * ss; s.w = int(w_m * s.ppm); s.h = int(h_m * s.ppm); s.ink = ink; s.corec = core
        s.bg = bg if bg else (0, 0, 0, 0)
        s.im = Image.new('RGBA', (s.w, s.h), s.bg if bg else (0, 0, 0, 0)); s.d = ImageDraw.Draw(s.im)
        s.ox = 0.0; s.gy = s.h - int(ground * s.ppm); s.labels = []; s.reset()
    def reset(s): s.rot = 0.0; s.piv = (0, 0); s.dx = 0.0; s.dy = 0.0; s.flip = 1
    def put(s, dx=0.0, dy=0.0, rot=0.0, piv=(0, 0), flip=1): s.dx, s.dy, s.rot, s.piv, s.flip = dx, dy, rot, piv, flip
    def P(s, x, y):
        if s.rot:
            a = math.radians(s.rot); x -= s.piv[0]; y -= s.piv[1]
            x, y = x * math.cos(a) - y * math.sin(a), x * math.sin(a) + y * math.cos(a)
            x += s.piv[0]; y += s.piv[1]
        x *= s.flip
        return ((s.ox + x + s.dx) * s.ppm, s.gy - (y + s.dy) * s.ppm)
    def poly(s, pts, c=None): s.d.polygon([s.P(*p) for p in pts], fill=c or s.ink)
    def ell(s, cx, cy, rx, ry, c=None):
        s.poly([(cx + rx * math.cos(2 * math.pi * i / 28), cy + ry * math.sin(2 * math.pi * i / 28)) for i in range(28)], c)
    def limb(s, pts, w, c=None):
        c = c or s.ink; q = [s.P(*p) for p in pts]; wp = max(1, int(w * s.ppm))
        s.d.line(q, fill=c, width=wp, joint='curve')
        for x, y in q: s.d.ellipse((x - wp / 2, y - wp / 2, x + wp / 2, y + wp / 2), fill=c)
    def ring(s, cx, cy, r, w=0.022, c=None, teeth=0):
        pts = [(cx + r * math.cos(2 * math.pi * i / 40), cy + r * math.sin(2 * math.pi * i / 40)) for i in range(41)]
        s.d.line([s.P(*p) for p in pts], fill=c or s.ink, width=max(2, int(w * s.ppm)))
        for i in range(teeth):
            a = 2 * math.pi * i / teeth
            s.limb([(cx + r * math.cos(a), cy + r * math.sin(a)), (cx + (r + 0.05) * math.cos(a), cy + (r + 0.05) * math.sin(a))], w, c)
    def cut(s, pts, w=0.018): s.d.line([s.P(*p) for p in pts], fill=s.bg, width=max(2, int(w * s.ppm)))
    def core(s, cx, cy, r=0.045, c=None): s.ell(cx, cy, r, r, c or s.corec)
    def foot(s, x, w=0.22, h=0.055, y=0.0): s.poly([(x - w / 2, y), (x + w / 2, y), (x + w / 2 - 0.03, y + h), (x - w / 2 + 0.03, y + h)])
    def window(s, cx, cy, w, h, r=0.12, lit=True):
        s.poly([(cx - w / 2, cy - h / 2), (cx + w / 2, cy - h / 2), (cx + w / 2, cy + h / 2), (cx - w / 2, cy + h / 2)], s.bg)
        for i in (-1, 0, 1): s.limb([(cx + i * w / 3, cy - h / 2), (cx + i * w / 3, cy + h / 2)], 0.03)
        s.core(cx, cy, r, None if lit else DEADCORE)
    def box(s, fwd, cz, depth, height, col, w=7):
        q = [s.P(fwd - depth / 2, cz - height / 2), s.P(fwd + depth / 2, cz - height / 2), s.P(fwd + depth / 2, cz + height / 2), s.P(fwd - depth / 2, cz + height / 2)]
        s.d.line(q + [q[0]], fill=col, width=w * s.ss // 3 + 2)
    def label(s, x, y, t, col=INK, sz=30):
        px, py = s.P(x, y); s.labels.append((px / s.ss, py / s.ss, t, col, sz))
    def out(s): return s.im.resize((s.w // s.ss, s.h // s.ss), Image.LANCZOS) if s.ss > 1 else s.im

def man(c): man_side(c)

# ================================================================ HAULER
H_ARMS = {'reach': [(0.78, 0.98), (1.12, 0.5), (1.06, 0.04)], 'pull': [(0.5, 1.06), (0.56, 0.5), (0.44, 0.02)],
          'lift': [(0.72, 1.2), (1.22, 1.12), (1.32, 0.82)], 'strike': [(0.4, 1.3), (0.9, 1.62), (1.18, 1.4)],
          'chop': [(0.85, 0.88), (1.22, 0.5), (1.12, 0.12)], 'sleep': [(0.62, 0.68), (0.9, 0.5)],
          'dead': [(0.72, 0.5), (1.08, 0.2), (1.2, 0.04)], 'climb': [(0.85, 0.95), (1.3, 0.78), (1.36, 0.48)], 'wall': [(1.0, 0.55), (1.5, 0.45), (1.6, 0.12)]}
def hauler(c, pose='reach', lit=True):
    c.poly([(-0.78, 0.06), (0.55, 0.06), (0.74, 0.24), (0.38, 0.66), (-0.32, 0.74), (-0.80, 0.40)])
    c.limb([(-0.85, 0.05), (0.62, 0.05), (0.78, 0.2)], 0.07)
    c.window(-0.05, 0.42, 0.42, 0.3, lit=lit)
    m = -0.12 if pose == 'dead' else 0.0
    c.limb([(-0.5, 0.7), (-0.5 + m, 1.02)], 0.07); c.ell(-0.5 + m, 1.05, 0.1, 0.08); c.ring(-0.58 + m, 1.12, 0.2, teeth=12)
    c.limb([(0.3, 0.6)] + H_ARMS[pose], 0.13)
def hauler_front(c, lit=True):
    c.poly([(-0.35, 0.04), (0.35, 0.04), (0.31, 0.62), (0.12, 0.72), (-0.12, 0.72), (-0.31, 0.62)])
    for sx in (-1, 1):
        c.limb([(0.3 * sx, 0.58), (0.52 * sx, 0.98), (0.56 * sx, 0.5), (0.5 * sx, 0.05)], 0.13)
    c.poly([(-0.05, 0.16), (0.05, 0.16), (0.05, 0.58), (-0.05, 0.58)], c.corec if lit else DEADCORE)
    c.limb([(0, 0.7), (0, 1.0)], 0.07); c.ell(0, 1.05, 0.11, 0.08); c.ring(0, 1.12, 0.2, teeth=12)

# ================================================================ HOUND
HIPS = [(-0.45, 0.62), (-0.28, 0.62), (0.3, 0.62), (0.46, 0.62)]
D_LEGS = {
    'stand': [((-0.51, 0.32), (-0.45, 0.05)), ((-0.23, 0.32), (-0.28, 0.05)), ((0.25, 0.32), (0.3, 0.05)), ((0.52, 0.32), (0.46, 0.05))],
    'gather': [((-0.6, 0.3), (-0.36, 0.05)), ((-0.42, 0.3), (-0.18, 0.05)), ((0.44, 0.3), (0.2, 0.05)), ((0.6, 0.3), (0.38, 0.05))],
    'stretch': [((-0.75, 0.5), (-1.05, 0.28)), ((-0.6, 0.5), (-0.9, 0.26)), ((0.66, 0.56), (1.0, 0.3)), ((0.8, 0.56), (1.12, 0.28))],
    'land': [((-0.72, 0.56), (-0.98, 0.36)), ((-0.56, 0.56), (-0.82, 0.34)), ((0.5, 0.3), (0.62, 0.05)), ((0.64, 0.32), (0.78, 0.05))],
}
def hound(c, pose='stand', lit=True, bite=False, dy=None):
    dy = {'stand': 0, 'gather': -0.1, 'stretch': 0.24, 'land': 0.0}[pose] if dy is None else dy
    o = c.dy; c.dy = o + dy
    for (hx, hy), (knee, foot) in zip(HIPS, D_LEGS[pose]):
        c.limb([(hx, hy), knee, foot], 0.17); c.foot(foot[0] + 0.02, 0.3, 0.07, foot[1] - 0.05)
    c.poly([(-0.66, 0.5), (0.55, 0.46), (0.66, 0.98), (0.2, 1.08), (-0.66, 0.9)])
    c.window(-0.04, 0.74, 0.44, 0.3, lit=lit)
    if bite:
        c.limb([(0.55, 0.88), (0.9, 0.86)], 0.18); c.poly([(0.84, 0.8), (1.16, 0.84), (1.16, 0.94), (0.86, 0.98)]); c.limb([(0.86, 0.78), (1.12, 0.64)], 0.06)
    else:
        c.limb([(0.55, 0.88), (0.86, 0.6)], 0.18); c.poly([(0.78, 0.5), (1.0, 0.5), (1.0, 0.64), (0.82, 0.7)])
    c.ring(0.3, 1.3, 0.2, teeth=12); c.limb([(0.3, 1.02), (0.3, 1.12)], 0.05)
    c.dy = o
def hound_asleep(c, lit=False):
    c.poly([(-0.62, 0.0), (0.55, 0.0), (0.6, 0.45), (0.2, 0.62), (-0.6, 0.5)])
    c.window(-0.02, 0.3, 0.42, 0.28, lit=lit)
    c.limb([(0.5, 0.4), (0.82, 0.12)], 0.17)
    c.ring(0.28, 0.82, 0.2, teeth=12); c.limb([(0.28, 0.55), (0.28, 0.64)], 0.05)
def hound_dead(c):
    c.poly([(-0.66, 0.02), (0.55, 0.0), (0.66, 0.5), (0.2, 0.6), (-0.66, 0.44)])
    c.window(-0.04, 0.27, 0.44, 0.28, lit=False)
    c.limb([(0.55, 0.38), (0.95, 0.1)], 0.18); c.poly([(0.88, 0.0), (1.12, 0.0), (1.12, 0.14), (0.9, 0.2)])
    for hx, a in ((-0.45, 150), (-0.28, 128), (0.3, 58), (0.46, 34)):
        r = math.radians(a); c.limb([(hx, 0.4), (hx + 0.32 * math.cos(r), 0.4 + 0.32 * math.sin(r)), (hx + 0.62 * math.cos(r), 0.4 + 0.58 * math.sin(r))], 0.16)
    c.ring(0.42, 0.14, 0.2, teeth=12)
def hound_front(c, lit=True):
    for sx in (-1, 1):
        c.limb([(0.2 * sx, 0.62), (0.23 * sx, 0.32), (0.2 * sx, 0.05)], 0.17); c.foot(0.2 * sx, 0.24, 0.07)
    c.poly([(-0.27, 0.5), (0.27, 0.5), (0.29, 0.9), (0.16, 1.06), (-0.16, 1.06), (-0.29, 0.9)])
    c.poly([(-0.04, 0.76), (0.04, 0.76), (0.04, 1.0), (-0.04, 1.0)], c.corec if lit else DEADCORE)
    c.poly([(-0.13, 0.48), (0.13, 0.48), (0.11, 0.7), (-0.11, 0.7)]); c.cut([(-0.1, 0.6), (0.1, 0.6)], 0.012)
    c.ring(0, 1.3, 0.2, teeth=12); c.limb([(0, 1.02), (0, 1.12)], 0.05)

# ================================================================ STRIDER
T_LEGS = {
    'stand': [((-0.32, 0.44), (-0.02, 0.06)), ((-0.16, 0.44), (0.14, 0.06))],
    'stepa': [((-0.34, 0.44), (-0.08, 0.06)), ((0.44, 0.74), (0.5, 0.48))],
    'stepb': [((-0.48, 0.5), (-0.58, 0.12)), ((0.22, 0.42), (0.52, 0.06))],
    'crouch': [((-0.5, 0.3), (-0.04, 0.06)), ((-0.34, 0.3), (0.14, 0.06))],
    'stamp': [((-0.34, 0.44), (-0.06, 0.06)), ((0.5, 1.0), (0.98, 0.86))],
}
def strider(c, pose='stand', lit=True, lean=0.0, dy=None):
    dy = (-0.3 if pose == 'crouch' else 0.0) if dy is None else dy
    for (hx, hy), (knee, foot) in zip(((-0.06, 0.78), (0.1, 0.78)), T_LEGS[pose]):
        c.limb([(hx, hy + dy), knee, foot], 0.16); c.foot(foot[0] + 0.06, 0.42, 0.07, foot[1] - 0.06)
    o = (c.rot, c.piv, c.dy)
    if lean and not c.rot: c.rot, c.piv = lean, (0.0, 0.78)
    c.dy = o[2] + dy
    c.poly([(-0.4, 0.66), (0.42, 0.72), (0.52, 1.3), (-0.24, 1.4)])
    c.window(0.08, 1.02, 0.42, 0.32, lit=lit)
    c.limb([(0.42, 0.82), (0.62, 0.66)], 0.1); c.ell(0.66, 0.6, 0.12, 0.1)
    c.ring(-0.24, 1.6, 0.2, teeth=12); c.limb([(-0.24, 1.36), (-0.24, 1.42)], 0.05)
    c.rot, c.piv, c.dy = o
def strider_asleep(c, lit=False):
    c.poly([(-0.42, 0.0), (0.42, 0.0), (0.5, 0.58), (-0.24, 0.7)])
    c.window(0.06, 0.32, 0.4, 0.3, lit=lit)
    c.ring(-0.22, 0.92, 0.2, teeth=12); c.limb([(-0.22, 0.66), (-0.22, 0.74)], 0.05)
    c.ell(0.55, 0.12, 0.11, 0.1)
def strider_front(c, lit=True):
    for sx in (-1, 1):
        c.limb([(0.16 * sx, 0.78), (0.2 * sx, 0.44), (0.17 * sx, 0.06)], 0.16); c.foot(0.17 * sx, 0.22, 0.07)
    c.poly([(-0.3, 0.68), (0.3, 0.68), (0.3, 1.36), (-0.3, 1.36)])
    c.window(0, 1.02, 0.4, 0.32, lit=lit)
    c.ell(0, 0.6, 0.12, 0.1)
    c.ring(0, 1.6, 0.2, teeth=12); c.limb([(0, 1.36), (0, 1.42)], 0.05)

# ================================================================ SHEPHERD LOOKS
def shep_robed(c, lit=True):
    A_shep(c)
def shep_robed_front(c):
    c.poly([(-0.62, 0), (0.62, 0), (0.44, 1.1), (0.4, 1.9), (-0.4, 1.9), (-0.44, 1.1)])
    for x in (-0.3, 0.0, 0.3): c.cut([(x, 1.0), (x * 1.4, 0.02)])
    c.cut([(-0.44, 1.12), (0.44, 1.12)])
    for x in (-0.1, 0, 0.1): c.poly([(x - 0.025, 1.22), (x + 0.025, 1.22), (x + 0.025, 1.58), (x - 0.025, 1.58)], c.corec)
    c.ell(-0.5, 1.95, 0.2, 0.16); c.ell(0.5, 1.95, 0.2, 0.16)
    c.ell(0, 2.22, 0.14, 0.14); c.poly([(-0.14, 2.3), (0, 2.68), (0.14, 2.3)]); c.ring(0, 2.3, 0.42, teeth=24)
    c.limb([(0.8, 0), (0.8, 2.9)], 0.05); c.poly([(0.7, 2.62), (0.9, 2.62), (0.84, 2.86), (0.76, 2.86)]); c.limb([(0.55, 1.9), (0.8, 1.55)], 0.1)
    c.limb([(-0.5, 1.95), (-0.72, 2.02), (-0.72, 1.82)], 0.03); c.poly([(-0.82, 1.82), (-0.62, 1.82), (-0.66, 1.54), (-0.78, 1.54)]); c.core(-0.72, 1.68, 0.06, LAMP)

def shep_driver(c, hammer=1.0):
    """PILE DRIVER: open gantry on two pillar legs, a drop hammer in a front guide, a brazier hoisted high on a jib"""
    for hx in (-0.18, 0.12):
        c.limb([(hx, 1.25), (hx - 0.06, 0.7), (hx + 0.02, 0.1)], 0.24); c.foot(hx + 0.1, 0.62, 0.1)
    c.poly([(-0.48, 1.12), (0.36, 1.12), (0.4, 2.1), (-0.5, 2.1)])                       # trunk, slabs
    c.cut([(-0.48, 1.45), (0.38, 1.45)]); c.cut([(-0.06, 1.12), (-0.06, 2.1)]); c.cut([(-0.5, 1.8), (0.4, 1.8)])
    c.window(-0.05, 1.62, 0.3, 0.26, 0.1)
    c.limb([(0.62, 0.0), (0.62, 2.75)], 0.07); c.limb([(0.36, 2.0), (0.62, 2.0)], 0.1); c.limb([(0.36, 1.3), (0.62, 1.3)], 0.08)   # guide rail
    c.poly([(0.46, hammer), (0.8, hammer), (0.8, hammer + 0.5), (0.46, hammer + 0.5)])   # hammer block
    c.poly([(0.5, hammer), (0.76, hammer), (0.7, hammer - 0.14), (0.56, hammer - 0.14)])
    c.ell(0.62, 2.78, 0.16, 0.12)                                                         # hoist motor on the rail top
    c.ell(-0.05, 2.32, 0.15, 0.17); c.ring(-0.1, 2.36, 0.44, teeth=24)                    # head + halo
    c.limb([(-0.3, 2.05), (-0.75, 3.25), (-0.2, 3.5)], 0.06)                              # jib
    c.limb([(-0.2, 3.5), (-0.2, 3.25)], 0.02); c.poly([(-0.36, 3.25), (-0.04, 3.25), (-0.1, 2.98), (-0.3, 2.98)]); c.core(-0.2, 3.13, 0.07, LAMP)
def shep_driver_front(c):
    for sx in (-1, 1):
        c.limb([(0.28 * sx, 1.25), (0.3 * sx, 0.7), (0.3 * sx, 0.1)], 0.26); c.foot(0.3 * sx, 0.4, 0.1)
    c.poly([(-0.5, 1.12), (0.5, 1.12), (0.55, 2.1), (-0.55, 2.1)])
    c.limb([(0, 0), (0, 2.75)], 0.07); c.poly([(-0.2, 1.0), (0.2, 1.0), (0.2, 1.5), (-0.2, 1.5)]); c.poly([(-0.15, 1.0), (0.15, 1.0), (0.1, 0.86), (-0.1, 0.86)])
    for x in (-0.36, 0.36): c.poly([(x - 0.03, 1.5), (x + 0.03, 1.5), (x + 0.03, 1.8), (x - 0.03, 1.8)], c.corec)
    c.ell(0, 2.78, 0.18, 0.12); c.ell(0, 2.32, 0.15, 0.17); c.ring(0, 2.36, 0.44, teeth=24)
    c.limb([(0.3, 2.05), (0.75, 3.25), (0.55, 3.5)], 0.06); c.poly([(0.39, 3.25), (0.71, 3.25), (0.65, 2.98), (0.45, 2.98)]); c.core(0.55, 3.13, 0.07, LAMP)

def shep_bearer(c, neck=0.0):
    """LAMP BEARER: tall four-legged walker, lamp on a long neck mast, a horn on its back"""
    for hx, k in ((-0.7, -0.1), (-0.5, 0.08), (0.45, -0.08), (0.66, 0.1)):
        c.limb([(hx, 1.7), (hx + k, 0.9), (hx, 0.08)], 0.17); c.foot(hx + 0.03, 0.34, 0.08)
    c.poly([(-0.95, 1.55), (0.85, 1.5), (0.98, 2.1), (0.3, 2.25), (-0.95, 2.1)])
    c.cut([(-0.35, 1.53), (-0.35, 2.18)]); c.cut([(0.35, 1.52), (0.35, 2.24)]); c.cut([(-0.95, 1.82), (0.95, 1.82)], 0.014)
    c.window(0.0, 1.84, 0.42, 0.3, 0.12)
    tip = (1.5 + neck * 0.5, 3.3 - neck)
    c.limb([(0.8, 2.0), (1.1, 2.8), tip], 0.1)                                            # neck mast
    c.ell(1.1, 2.8, 0.13, 0.13)
    c.limb([tip, (tip[0], tip[1] - 0.2)], 0.02); c.poly([(tip[0] - 0.17, tip[1] - 0.2), (tip[0] + 0.17, tip[1] - 0.2), (tip[0] + 0.11, tip[1] - 0.5), (tip[0] - 0.11, tip[1] - 0.5)])
    c.core(tip[0], tip[1] - 0.35, 0.075, LAMP); c.ring(tip[0] - 0.05, tip[1] + 0.02, 0.36, teeth=20)
    c.poly([(-0.75, 2.1), (-0.5, 2.1), (-0.15, 2.95), (-0.75, 3.05)])                    # horn bell, mouth up and forward
    c.ell(-0.62, 2.12, 0.2, 0.14)                                                         # bellows drum
    c.ell(0.98, 1.72, 0.13, 0.11)                                                         # head low in front
def shep_bearer_front(c):
    for sx in (-1, 1):
        c.limb([(0.36 * sx, 1.7), (0.42 * sx, 0.9), (0.4 * sx, 0.08)], 0.17); c.foot(0.4 * sx, 0.28, 0.08)
    c.poly([(-0.42, 1.5), (0.42, 1.5), (0.46, 2.05), (0.24, 2.22), (-0.24, 2.22), (-0.46, 2.05)])
    c.ell(0, 1.72, 0.14, 0.11)
    c.limb([(0, 2.1), (0, 3.3)], 0.1); c.poly([(-0.17, 3.1), (0.17, 3.1), (0.11, 2.8), (-0.11, 2.8)]); c.core(0, 2.95, 0.075, LAMP); c.ring(0, 3.32, 0.36, teeth=20)
    c.poly([(-0.14, 2.2), (0.14, 2.2), (0.34, 2.75), (-0.34, 2.75)])

# ================================================================ ROLLER (body 4): a cast-iron unit 0.7 m that rolls and leaps
RR = 0.35
def _port(c, y, lit, half=25):
    pts = [(0.13 * math.cos(math.radians(a)), y + 0.13 * math.sin(math.radians(a))) for a in (-half, 0, half)]
    pts += [(0.38 * math.cos(math.radians(a)), y + 0.38 * math.sin(math.radians(a))) for a in (half, half / 2, 0, -half / 2, -half)]
    c.poly(pts, c.bg); c.core(0.215, y, 0.095, None if lit else DEADCORE)
    for a in (-11, 11):
        r = math.radians(a); c.limb([(0.12 * math.cos(r), y + 0.12 * math.sin(r)), (0.355 * math.cos(r), y + 0.355 * math.sin(r))], 0.022)
def roller(c, v=1, ang=0, lit=True, y=RR, kick=0.0):
    """side view, rolling to the right. The port (eye) sits on the rolling rim and comes round. ang = where the eye points."""
    o = (c.rot, c.piv); c.rot, c.piv = ang, (0, y)
    if kick: c.limb([(-0.2, y), (-0.36 - kick, y)], 0.12)
    if v == 1:      # MINE: cast shot with lugs
        for k in range(1, 8):
            a = 2 * math.pi * k / 8; c.limb([(0.32 * math.cos(a), y + 0.32 * math.sin(a)), (0.42 * math.cos(a), y + 0.42 * math.sin(a))], 0.1)
        c.ell(0, y, RR, RR); c.cut([(-0.1, y - 0.33), (-0.1, y + 0.33)], 0.014); c.cut([(-0.34, y + 0.12), (0.1, y + 0.12)], 0.014)
    elif v == 2:    # CENSER: two pierced halves on a flange
        c.ell(0, y, RR + 0.045, RR + 0.045); c.ell(0, y, RR, RR, c.bg); c.ell(0, y, RR - 0.02, RR - 0.02)
        for k in range(1, 8):
            a = 2 * math.pi * k / 8
            for rr in (0.15, 0.25): c.ell(rr * math.cos(a + rr), y + rr * math.sin(a + rr), 0.028, 0.028, c.corec if lit else DEADCORE)
    else:           # DRUM: a thick cleated wheel, fire in the hub
        for k in range(12):
            a = 2 * math.pi * k / 12; c.limb([(0.33 * math.cos(a), y + 0.33 * math.sin(a)), (0.4 * math.cos(a), y + 0.4 * math.sin(a))], 0.07)
        c.ell(0, y, RR, RR); c.ell(0, y, 0.15, 0.15, c.bg); c.core(0, y, 0.1, None if lit else DEADCORE)
        for k in range(3):
            a = 2 * math.pi * k / 3; c.limb([(0.09 * math.cos(a), y + 0.09 * math.sin(a)), (0.16 * math.cos(a), y + 0.16 * math.sin(a))], 0.025)
    if v != 3: _port(c, y, lit)
    c.rot, c.piv = o
def roller_front(c, v=1, look=True, lit=True, y=RR):
    """front view. Poles left and right: a hook on one, a ring on the other. look = the eye has come round to face him."""
    if v == 3:
        c.poly([(-0.23, y - RR), (0.23, y - RR), (0.23, y + RR), (-0.23, y + RR)])
        for k in range(-3, 4): c.cut([(-0.23, y + k * 0.1), (0.23, y + k * 0.1)], 0.012)
        c.limb([(-0.3, y), (0.3, y)], 0.1); return
    c.limb([(-0.33, y), (-0.47, y), (-0.47, y + 0.1)], 0.07); c.limb([(0.33, y), (0.42, y)], 0.07); c.ring(0.47, y, 0.07, 0.03)
    if v == 1:
        for a in (60, 120, 240, 300):
            r = math.radians(a); c.limb([(0.32 * math.cos(r), y + 0.32 * math.sin(r)), (0.42 * math.cos(r), y + 0.42 * math.sin(r))], 0.1)
    c.ell(0, y, RR + (0.045 if v == 2 else 0), RR)
    col = c.corec if lit else DEADCORE
    if look:
        c.poly([(-0.14, y - 0.14), (0.14, y - 0.14), (0.14, y + 0.14), (-0.14, y + 0.14)], c.bg); c.core(0, y, 0.105, col)
        for x in (-0.05, 0.05): c.limb([(x, y - 0.14), (x, y + 0.14)], 0.022)
    else:
        c.poly([(-0.14, y + 0.2), (0.14, y + 0.2), (0.12, y + 0.3), (-0.12, y + 0.3)], c.bg); c.ell(0, y + 0.25, 0.09, 0.035, col)
    if v == 2:
        for sx in (-1, 1):
            for yy in (-0.18, 0.0, 0.18): c.ell(0.24 * sx, y + yy, 0.025, 0.025, col)
def roller_dead(c):
    c.put(rot=-35, piv=(0, RR), dx=c.dx, dy=c.dy - 0.06)
    c.poly([(RR * math.cos(math.radians(a)), RR + RR * math.sin(math.radians(a))) for a in range(170, 371, 10)])
    c.reset(); c.put(dx=0.75, dy=-0.05, rot=140, piv=(0, RR))
    c.poly([(RR * math.cos(math.radians(a)), RR + RR * math.sin(math.radians(a))) for a in range(150, 331, 10)])
    c.reset(); c.core(0.25, 0.1, 0.095, DEADCORE)
