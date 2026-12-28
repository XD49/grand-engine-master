"""UI-TOP-2: the weather ring (A) and the vane in a dish (D) for the top of the screen. Mock-up pieces in Art's own method: real relief, Art's metal maps, Art's light.
   python top.py <map folder> [names]   then see build.sh. Nothing in Art's folder is changed."""
import sys, os
HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, os.path.join(HERE, '../../../ArtSource/UI/Hud3D/v02'))
import numpy as np
from shape import Piece, fbm, clip, lin

W, H, CX, CY = 144, 126, 72, 60                         # the ring hangs from the top edge: its first 3 px are cut off by the screen
RO, RG, RI = 63, 57, 44                                 # outer rim, groove from 44 to 57, number glass inside 41
DX, DY, DA, DB = 72, 88, 66, 31                         # the dish of D, seen at a slant
MARKS = [(40, 1, 1), (-90, 3, 1), (180, 3, 1), (-90, 1, 0), (60, 4, 1), (120, 1, 1), (-50, 2, 1), (-90, 4, 1), (180, 4, 1)]
MARKS += [(0, s, on) for s in (1, 2, 3, 4) for on in (1, 0)]    # from where (0 = ahead, + = right), strength 1 to 4, does it reach him
rad = np.radians


def polar(p):
    x, y = p.X - CX, p.Y - CY
    return np.hypot(x, y), np.degrees(np.arctan2(x, -y))


def oldbrass(p, m, n, f, c):
    dull = m * (1 - .85 * clip((c - .50) * 5))
    p.C = p.C * (1 - dull[..., None]) + (lin((84, 76, 60)) * (.45 + .75 * n[..., None]) * (.7 + .6 * f[..., None])) * dull[..., None]
    p.M, p.R = np.maximum(p.M * (1 - m), dull * .55), p.R * (1 - dull) + (.42 + .25 * f) * dull


def floor(p, m, col, n, f):
    """a recess where nobody wipes: dark, damp, dust in it"""
    e = lin(col) * (.70 + .5 * n[..., None]) * (.75 + .5 * f[..., None])
    p.C = p.C * (1 - m[..., None]) + e * m[..., None]
    p.M *= 1 - m
    p.R = p.R * (1 - m) + .72 * m


def ring():
    p = Piece(W, H, 24, 91)
    d, an = polar(p)
    p.up(p.cb(3, -20, 138, 41, 7), 8, 2.2)              # the bracket that holds it to the edge of the screen
    p.up(d - RO + 1, 9, 1.2)
    p.tube(d - (RO + RG) / 2, 15, 3.1)
    p.H = np.where(d < RG, 3.6, p.H)
    p.tube(d - (RI - 1.6), 14, 2.2)
    p.H = np.where(d < RI - 3.6, 2.6, p.H)
    for x, y, k in ((9, 13, 'hex'), (135, 13, 'slot')):
        p.bolt(x, y, 2.6, 1.7, False, k)
    for a in (-135, 135):                               # two clips on the rim
        x, y = CX + np.sin(rad(a)) * 60, CY - np.cos(rad(a)) * 60
        p.up(p.rb(x - 5, y - 5, 10, 10, 1.5), 16.5, 1)
        p.bolt(x, y, 2., 1.2, False, 'slot')
    p.weld(20, 21, 26, 26, 1.1)
    p.hit = np.maximum(p.hit, clip(1.4 - np.abs(d - RO + 2) / 1.6) * clip((fbm(p.sh, 16, 5, 2) - .45) * 5) * .8)
    p.grind(3)
    p.ice(.9, 1.4)
    d2 = d
    p.H = np.where((d2 < RG - .4) & (d2 > RI + .8), 3.6, p.H)
    p.H = np.where(d2 < RI - 3.8, 2.6, p.H)
    p.iced = np.where((d2 < RG) & (d2 > RI + .6) | (d2 < RI - 3.6), 0, p.iced)
    p.maps()
    n, f, c = fbm(p.sh, 26, 9, 3), fbm(p.sh, 5, 10, 3), fbm(p.sh, 9, 11, 3)
    ice = 1 - p.iced.clip(0, 1)
    oldbrass(p, ((d < RI + .6) & (d > RI - 3.8)) * ice, n, f, c)
    g = clip((RG - .3 - d) * 2) * clip((d - RI - .6) * 2)
    floor(p, g, (34, 37, 40), n, f)
    # cut marks: four long, four short. The one straight up (ahead) is broad
    s = np.abs((an + 22.5) % 45 - 22.5) * np.pi / 180 * d
    big = np.abs((an + 45) % 90 - 45) < 12
    t = clip(1.1 - s / np.where(big, .9, .6)) * np.where(big, 1, (d > 52)) * g * clip((fbm(p.sh, 6, 21, 3) - .22) * 7)
    p.C = p.C * (1 - t[..., None] * .85) + lin((120, 124, 124)) * t[..., None] * .85
    b = clip((RI - 3.7 - d) * 2)                        # the number's dark glass
    p.C = p.C * (1 - b[..., None]) + lin((10, 13, 16)) * b[..., None]
    p.M *= 1 - b
    p.R = p.R * (1 - b) + .5 * b
    return p


def mark(a, s, on):
    """a painted steel shoe that runs in the groove. Longer = stronger. Its tooth points at him, from the side the wind comes from"""
    p = Piece(W, H, 24, 5 + s)
    d, an = polar(p)
    da = (an - a + 180) % 360 - 180
    hw = {1: 9, 2: 20, 3: 38, 4: 82}[s]
    al = (np.abs(da) - hw) * np.pi / 180 * d            # px past its end
    m = np.maximum(np.abs(d - 50.5) - 4.6, al)
    side = np.abs(da) * np.pi / 180 * d
    tooth = np.maximum(side - np.clip((d - 33) * .62, 0, 8.6), d - 50)
    tooth = np.maximum(tooth, 33.4 - d)
    m = np.minimum(m, tooth)
    gap = np.abs(((np.abs(da) - 9 + 7.5) % 15) - 7.5) * np.pi / 180 * d      # one notch for each step of strength: it can be counted and it is not one clean band
    m = np.maximum(m, np.where((np.abs(da) > 8) & (d > 45), .75 - gap, -9))
    p.H = np.where(m < 0, 15.5 + np.clip(-m, 0, 1.2), p.H)
    n, f = fbm(p.sh, 14, 8 + s, 3), fbm(p.sh, 4, 9 + s, 3)
    c = lin((166, 173, 175) if on else (98, 103, 106)) * (.80 + .30 * n[..., None])
    ch = clip((clip(1 + m / 2.2) * .55 + (f - .5) * 1.5 + (n - .5) * .9 - .42) * 7)
    c = c * (1 - ch[..., None]) + lin((62, 56, 52)) * (.7 + .6 * f[..., None]) * ch[..., None]
    p.C, p.M, p.R, p.see = clip(c), np.zeros(p.sh), np.full(p.sh, .75), np.ones(p.sh)
    return p


def lens():
    """dust, frost at the rim and scratches on the number's glass"""
    p = Piece(W, H, 24, 7)
    d, an = polar(p)
    r = RI - 3.6
    m = d < r
    p.H = np.where(m, 9 + 6 * np.sqrt(np.maximum(1 - (d / (r * 1.2)) ** 2, 0)), -1.)
    n, f = fbm(p.sh, 12, 3, 3), fbm(p.sh, 3, 4, 2)
    A, c = np.zeros(p.sh), np.zeros(p.sh + (3,))
    for col, q in (((52, 48, 40), clip(1 - (r - d) / (2 + 9 * n * clip(.5 + (p.Y - CY) / r))) * .75),
                   ((150, 166, 180), np.exp(-((d - r * .86) / 2.4) ** 2) * clip(1 - np.abs(an + 46) / 40) * .34),
                   ((186, 200, 212), clip((d / r - .90 + (n - .5) * .34) * 5) * (.4 + .7 * f) * clip(.55 - (p.X - CX) / 60) * .55)):
        q = clip(q) * m
        c = c * (1 - q[..., None]) + lin(col) * q[..., None]
        A = A * (1 - q) + q
    p.C, p.M, p.R, p.see = c, np.zeros(p.sh), np.clip(.14 + A * .5, .05, .8), A
    return p


def ell(p, a, b, y=DY):
    q = np.hypot((p.X - DX) / a, (p.Y - y) / b)
    return (q - 1) * b * .55 + (q - 1) * a * .25


def dish():
    p = Piece(W, H, 24, 63)
    p.up(p.cb(3, -20, 138, 72, 7), 9, 2.2)              # the number's plate, at the top edge
    p.up(ell(p, DA, DB, DY + 4), 7, 1.5)                # the dish: its side wall, then its rim
    p.up(ell(p, DA, DB), 13, 1.6)
    in_ = ell(p, DA - 6, DB - 5)
    p.H = np.where(in_ < 0, 4, p.H)
    p.up(p.cb(3, -20, 138, 72, 7), 15, 2.2)
    for x, y, k in ((9, 8, 'hex'), (135, 8, 'slot'), (9, 45, 'slot'), (135, 45, 'rivet')):
        p.bolt(x, y, 2.4, 1.6, False, k)
    p.window(20, 7, 104, 39, 4., 5, 3)
    p.calm(26, 9, 92, 35, .10, 3)
    p.grind(3)
    p.ice(.9, 1.4)
    inn = (in_ < -.5) & (p.cb(3, -20, 138, 72, 7) > .6)
    p.H = np.where(inn, 4, p.H)
    p.iced = np.where(inn, 0, p.iced)
    p.maps()
    n, f = fbm(p.sh, 20, 9, 3), fbm(p.sh, 5, 10, 3)
    g = clip(-in_ * 2 - .6) * inn
    floor(p, g, (40, 43, 46), n, f)
    x, z = (p.X - DX) / (DA - 6), -(p.Y - DY) / (DB - 5)
    q, an = np.hypot(x, z), np.degrees(np.arctan2(x, z))
    t = clip(1.2 - np.abs((an + 22.5) % 45 - 22.5) * np.pi / 180 * q * 44) * (q > .80) * (q < .97) * g
    p.C = p.C * (1 - t[..., None] * .8) + lin((124, 128, 128)) * t[..., None] * .8
    return p


def vane(a, s, on):
    """the arrow flies with the wind: it points to where the wind goes, so to the lee side"""
    p = Piece(W, H, 24, 15 + s)
    go = rad(a + 180)
    k = {1: .62, 2: .78, 3: .95, 4: 1.12}[s]
    n, f = fbm(p.sh, 12, 8 + s, 3), fbm(p.sh, 4, 9 + s, 3)
    c = np.zeros(p.sh + (3,))
    for low in (5, 0):                                  # its shadowed side first, then its top
        x, z = p.X - DX, -(p.Y - DY + 7 - low) / .48
        u, v = x * np.sin(go) + z * np.cos(go), x * np.cos(go) - z * np.sin(go)
        L = 44 * k
        head = np.maximum(np.abs(v) - (L - u) * .62, (L - 24 * k) - u)
        shaft = np.maximum(np.abs(v) - 3.4, np.abs(u) - L + 6)
        tail = np.maximum(np.abs(np.abs(v) - (-u - L + 24) * .55 - 2) - 3.2, np.abs(u + L - 9) - 11)
        m = np.minimum(np.minimum(head, shaft), tail)
        q = m < 0
        p.H = np.where(q, (12 if low else 17) + np.clip(-m, 0, 1.4), p.H)
        ch = clip((clip(1 + m / 2.5) * .5 + (f - .5) * 1.5 + (n - .5) * .9 - .42) * 7)[..., None]
        t = lin((166, 173, 175) if on else (98, 103, 106)) * (.80 + .30 * n[..., None]) * (.22 if low else 1)
        t = t * (1 - ch) + lin((62, 56, 52)) * (.7 + .6 * f[..., None]) * ch * (.4 if low else 1)
        c = np.where(q[..., None], t, c)
    p.C, p.M, p.R, p.see = clip(c), np.zeros(p.sh), np.full(p.sh, .75), np.ones(p.sh)
    return p


ALL = dict(ring=ring, glass_ring=lens, dish=dish)
for q in MARKS:
    ALL['mark_%d_%d_%d' % q] = lambda q=q: mark(*q)
    ALL['vane_%d_%d_%d' % q] = lambda q=q: vane(*q)
if __name__ == '__main__':
    O, *names = sys.argv[1:]
    os.makedirs(O, exist_ok=True)
    for n, f in ALL.items():
        if not names or n in names:
            p = f()
            p.save(f'{O}/{n}.npz')
            print(n, bool(np.isnan(p.C).any()), flush=True)
