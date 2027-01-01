"""ROLLER-2: the spiked MINE (swarm body), six eye holes, magnet joining. Own drawings (Pillow), no AI, nothing downloaded.
Metres; side views roll to the right. R = shell radius (0.45 = the 0.9 m unit, 0.35 = the 0.7 m unit)."""
import math
from bodies import DEADCORE
DARK = (58, 52, 50)
SPK = {'horn': (8, 0.34), 'stud': (16, 0.14), 'spike': (12, 0.30)}      # how many round the rim, length as a part of R

def _spike(c, var, y, R, a, L, ram=0.0):
    ca, sa = math.cos(a), math.sin(a)
    def pt(r, off=0.0): return (r * ca - off * sa, y + r * sa + off * ca)
    if ram or var == 'stud': c.limb([pt(0.9 * R), pt(R + L + ram)], (0.3 if ram else 0.22) * R)
    elif var == 'horn':
        c.limb([pt(0.9 * R), pt(R + L)], 0.12 * R); c.ell(*pt(R + L), 0.09 * R, 0.09 * R)
    else: c.poly([pt(0.93 * R, -0.16 * R), pt(R + L), pt(0.93 * R, 0.16 * R)])

def mine_side(c, var='spike', ang=0, R=0.45, y=None, eye=1.0, lit=True, kick=0.0):
    n, L = SPK[var]; L *= R
    if y is None: y = R + L
    o = (c.rot, c.piv); c.rot, c.piv = ang, (0, y)
    for k in range(1, n):
        _spike(c, var, y, R, 2 * math.pi * k / n, L, ram=(0.001 + kick) if k == n // 2 else 0.0)
    c.ell(0, y, R, R); c.cut([(-0.12 * R, y - R), (-0.12 * R, y + R)], 0.035 * R)
    for k in range(5):
        a = 2 * math.pi * k / 5 + 0.9; c.ring(-0.1 * R + 0.55 * R * math.cos(a), y + 0.55 * R * math.sin(a), 0.1 * R, 0.03 * R, c=c.bg)
    c.poly([(0.84 * R, y - 0.36 * R), (1.07 * R, y - 0.31 * R), (1.07 * R, y + 0.31 * R), (0.84 * R, y + 0.36 * R)])
    if eye > 0: c.ell(1.08 * R, y, 0.06 * R, 0.28 * R * eye, c.corec if lit else DEADCORE)
    c.rot, c.piv = o

def eye(c, kind, t, x, y, e, lit=True):
    """front view of the port. t = 0 shut, 1 open. e = port radius (0.13 m on the 0.9 m unit = a 26 cm target)."""
    col = c.corec if lit else DEADCORE; dark = getattr(c, 'dark', DARK)
    def circ(r, n=28, a0=0.0): return [(x + r * math.cos(a0 + 2 * math.pi * i / n), y + r * math.sin(a0 + 2 * math.pi * i / n)) for i in range(n)]
    c.ring(x, y, e * 1.16, 0.09 * e, c=c.bg)
    if kind == 'iris':      # six thick cast leaves, uneven, never a clean lens
        mult = (1.0, 0.94, 1.07, 0.95, 1.04, 0.93); a0 = 0.5 + t * 0.7; r = e * (0.07 + 0.93 * t); lip = 0.15 * e
        ang = [a0 + math.pi * i / 3 + (0.07 if i % 2 else -0.05) for i in range(6)]
        def hexa(shrink): return [(x + max(r * mult[i] - shrink, 0.0) * math.cos(ang[i]), y + max(r * mult[i] - shrink, 0.0) * math.sin(ang[i])) for i in range(6)]
        if t > 0:
            c.poly(hexa(0.0), dark); c.poly(hexa(lip), col)
            if getattr(c, 'detail', False) and lit: c.ell(x + 0.05 * e, y - 0.03 * e, 0.42 * r, 0.38 * r, (255, 214, 120, 255))
        v = hexa(0.0)
        for i in range(6):
            c.cut([v[i], (x + 1.1 * e * math.cos(ang[i] + 1.15), y + 1.1 * e * math.sin(ang[i] + 1.15))], 0.075 * e)
        if t == 0 and lit:      # the leaves never seal: a crack of fire shows
            for i in (1, 4): c.limb([v[i], (x + 0.55 * e * math.cos(ang[i] + 1.15), y + 0.55 * e * math.sin(ang[i] + 1.15))], 0.04 * e, col)
        for i in range(6):
            pa = math.pi * i / 3 + 0.3; c.ell(x + 0.93 * e * math.cos(pa), y + 0.93 * e * math.sin(pa), 0.05 * e, 0.05 * e, c.bg)
    elif kind == 'door':
        for yy in (-1.12, 1.12): c.cut([(x - 1.1 * e, y + yy * e), (x + 3.2 * e, y + yy * e)], 0.07 * e)
        if t > 0: c.poly(circ(0.95 * e), col)
        sx = x + 2.05 * e * t
        c.poly([(sx + 1.0 * e * math.cos(2 * math.pi * i / 28), y + 1.0 * e * math.sin(2 * math.pi * i / 28)) for i in range(28)])
        c.ring(sx, y, 0.98 * e, 0.07 * e, c=c.bg); c.limb([(sx - 0.45 * e, y), (sx + 0.45 * e, y)], 0.16 * e, c.bg)
    elif kind == 'seam':
        c.cut([(x, y - 3.2 * e), (x, y + 3.2 * e)], 0.07 * e)
        wh = 0.62 * e * t
        if t > 0:
            pts = [(x + wh * math.cos(math.radians(a)) * (1 + 0.18 * math.sin(a * 0.21)), y + 1.45 * e * math.sin(math.radians(a))) for a in range(-90, 91, 12)]
            pts += [(x - wh * math.cos(math.radians(a)) * (1 + 0.18 * math.cos(a * 0.17)), y + 1.45 * e * math.sin(math.radians(a))) for a in range(90, -91, -12)]
            c.poly(pts, col)
        else: c.limb([(x, y - 1.2 * e), (x, y + 1.2 * e)], 0.05 * e, dark)
    elif kind == 'grille':
        spots = [(0, 0)] + [(0.64 * math.cos(math.pi * k / 3), 0.64 * math.sin(math.pi * k / 3)) for k in range(6)]
        lit_n = round(7 * t)
        for i, (hx, hy) in enumerate(spots): c.ell(x + hx * e, y + hy * e, 0.26 * e, 0.26 * e, col if i < lit_n else dark)
    elif kind == 'socket':
        for r in (1.0, 0.74, 0.5): c.ring(x, y, r * e, 0.08 * e, c=c.bg)
        c.ell(x, y, 0.36 * e, 0.36 * e, dark)
        if t > 0: c.ell(x, y, 0.34 * e * t, 0.34 * e * t, col)
    elif kind == 'holes':
        lit_n = round(8 * t)
        for i in range(8):
            a = math.pi / 2 - 2 * math.pi * i / 8
            c.ell(x + 0.74 * e * math.cos(a), y + 0.74 * e * math.sin(a), 0.2 * e, 0.2 * e, col if i < lit_n else dark)
        c.ring(x, y, 0.3 * e, 0.07 * e, c=c.bg)

def mine_front(c, kind='iris', t=1.0, R=0.45, y=None, var='spike', lit=True):
    n, L = SPK[var]; L *= R
    if y is None: y = R + L
    for k in range(n): _spike(c, var, y, R, 2 * math.pi * (k + 0.5) / n, L)
    c.ell(0, y, R, R)
    for k in range(6):
        a = 2 * math.pi * k / 6 + 0.52
        c.ring(0.68 * R * math.cos(a), y + 0.68 * R * math.sin(a), 0.1 * R, 0.03 * R, c=c.bg)
    eye(c, kind, t, 0, y, 0.29 * R, lit)

def mine_dead(c, R=0.45):
    y = R
    for sgn, dx, rot in ((1, -0.55, -30), (-1, 0.6, 150)):
        c.put(dx=c.dx + dx * R / 0.45, dy=c.dy - 0.05, rot=rot, piv=(0, y))
        c.poly([(R * math.cos(math.radians(a)), y + R * math.sin(math.radians(a))) for a in range(180, 361, 10)])
        for a in (200, 235, 270, 305, 340): _spike(c, 'spike', y, R, math.radians(a), 0.3 * R)
        c.dx -= dx * R / 0.45; c.dy += 0.05; c.rot = 0
