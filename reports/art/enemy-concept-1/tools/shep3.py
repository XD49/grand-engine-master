"""SHEPHERD-3: the pile driver as a lonely dreadful machine. Reference board, six silhouettes, two tone drawings.
Own drawings (Pillow), no AI, nothing downloaded. Run: python shep3.py [ref|sil|tone|all]"""
import sys, math, random
from PIL import Image, ImageDraw
import mine as M
from bodies import S, man, lerp, INK, CORE, LAMP
from sheets import Page, F, W, GREY, RED
from body_sheets import strip, SKY, SNOW, FOG, fogt

PLATE = (118, 124, 134, 255); TINK = (50, 54, 62, 255); FROST = (226, 233, 241, 255); OR = (190, 90, 10); BL = (40, 90, 150); RD = (200, 30, 30)
def add(a, b, k=1.0): return (a[0] + b[0] * k, a[1] + b[1] * k)
def un(ang): a = math.radians(ang); return (math.cos(a), math.sin(a)), (-math.sin(a), math.cos(a))
def tone(c): return getattr(c, 'tone', False)
def pl(c, pts):
    if tone(c):
        c.poly(pts, PLATE); q = [c.P(*p) for p in pts]; c.d.line(q + [q[0]], fill=INK, width=3 * c.ss)
        a, b = pts[0], pts[len(pts) // 2]; c.limb([add(a, (b[0] - a[0], b[1] - a[1]), 0.3), add(a, (b[0] - a[0], b[1] - a[1]), 0.3 + 0.0) if False else (a[0] + (b[0] - a[0]) * 0.3, a[1] + (b[1] - a[1]) * 0.3 - 0.22)], 0.02, (86, 78, 74, 255))
    else: c.poly(pts)
def frost(c, pts):
    if tone(c): c.poly(pts, FROST)
def chain(c, x, y0, y1, sway=0.0):
    n = max(2, int((y0 - y1) / 0.13))
    for i in range(n + 1):
        t = i / n; c.ell(x + sway * t * t, y0 - (y0 - y1) * t, 0.032, 0.055)
def rags(c, x0, x1, y, lens, dx=0.0):
    n = len(lens); w = (x1 - x0) / n
    for i, l in enumerate(lens):
        a = x0 + i * w; c.poly([(a, y), (a + w * 0.8, y), (a + w * 0.7 + dx, y - l), (a + w * 0.25 + dx, y - l + 0.12)])
def shock(c, x, y=0.0):
    for r in (0.6, 1.1, 1.6):
        p, q = c.P(x - r, y + r * 0.3), c.P(x + r, y - r * 0.3); c.d.arc([p[0], p[1], q[0], q[1]], 180, 360, fill=(110, 145, 185), width=2 * c.ss + 1)
def cage(c, x, y, r=0.2):
    c.core(x, y, r * 0.75, LAMP if tone(c) else None)
    for dx in (-r, 0, r): c.limb([(x + dx, y - r), (x + dx * 0.6, y + r * 1.2)], 0.03)
    c.limb([(x - r, y - r), (x + r, y - r)], 0.05); c.poly([(x - r * 0.6, y + r * 1.2), (x + r * 0.6, y + r * 1.2), (x, y + r * 1.9)])
def censer(c, x, y0, y1, sway=0.0):
    chain(c, x, y0, y1 + 0.2, sway); X = x + sway
    c.poly([(X - 0.17, y1 + 0.2), (X + 0.17, y1 + 0.2), (X + 0.12, y1 - 0.1), (X - 0.12, y1 - 0.1)]); c.core(X, y1 + 0.06, 0.09)
def lattice(c, base, ang, L, ham=None, drum=True, shoe=True, hw=0.2):
    u, n = un(ang)
    for s in (-0.075, 0.075): c.limb([add(base, n, s), add(add(base, u, L), n, s)], 0.04)
    k = 0.15
    while k < L:
        p = add(base, u, k); c.limb([add(p, n, -0.075), add(add(p, u, 0.16), n, 0.075)], 0.025); k += 0.32
    if shoe: c.poly([add(base, n, -0.13), add(base, n, 0.13), add(base, u, -0.3)])
    tip = add(base, u, L)
    if drum:
        c.ell(tip[0], tip[1], 0.21, 0.21); 
        if tone(c): c.ell(tip[0], tip[1], 0.13, 0.13, PLATE)
    hp = None
    if ham is not None:
        hp = add(base, u, 0.3 + ham * (L - 0.75))
        c.limb([add(hp, u, 0.25), tip], 0.02)
        c.poly([add(add(hp, u, -0.3), n, -hw), add(add(hp, u, -0.3), n, hw), add(add(hp, u, 0.18), n, hw), add(add(hp, u, 0.3), n, hw * 0.5), add(add(hp, u, 0.3), n, -hw * 0.5), add(add(hp, u, 0.18), n, -hw)])
    return tip, hp
def leg(c, hip, fx, lift=0.0, w=0.13, fw=0.5):
    knee = (hip[0] + 0.42 + (fx - hip[0]) * 0.45, hip[1] * 0.6 + lift * 0.5); ank = (fx - 0.28, 0.5 + lift)
    c.limb([hip, knee, ank, (fx, 0.06 + lift)], w); c.foot(fx + 0.02, fw, 0.09, lift)
    if tone(c): pl(c, [add(knee, (-0.1, 0.16)), add(knee, (0.14, 0.1)), add(knee, (0.12, -0.3)), add(knee, (-0.08, -0.22))])
def torso(c, H, ang, L, w0=0.5, w1=0.7, ribs=False, core=0.5):
    u, n = un(ang); Sh = add(H, u, L)
    c.poly([add(H, n, -w0 / 2), add(H, n, w0 / 2), add(Sh, n, w1 / 2), add(Sh, n, -w1 / 2)]); c.ell(H[0], H[1], w0 * 0.58, w0 * 0.5)
    if ribs:
        for k in (0.3, 0.45, 0.6, 0.75):
            p = add(H, u, L * k); c.limb([add(p, n, -w0 * 0.42), add(p, n, 0.0)], 0.07, c.corec)
    if tone(c):
        for a, b in ((0.08, 0.38), (0.36, 0.68), (0.66, 1.02)):     # back plates, overlapping, uneven
            pl(c, [add(add(H, u, L * a), n, 0.04), add(add(H, u, L * a), n, w1 / 2 + 0.1), add(add(H, u, L * b), n, w1 / 2 + 0.04), add(add(H, u, L * b), n, 0.02)])
        if not ribs:
            for a, b in ((0.12, 0.42), (0.58, 0.98)):               # chest plates; the core shows between them
                pl(c, [add(add(H, u, L * a), n, -w0 / 2 - 0.05), add(add(H, u, L * a), n, -0.04), add(add(H, u, L * b), n, -0.04), add(add(H, u, L * b), n, -w1 / 2 - 0.03)])
        fp = add(add(H, u, L), n, w1 / 2 + 0.08); frost(c, [fp, add(fp, u, -L * 0.5), add(add(fp, u, -L * 0.45), n, 0.07), add(add(fp, u, -0.05), n, 0.1)])
    cp = add(add(H, u, L * core), n, -0.1); c.core(cp[0], cp[1], 0.1)
    return Sh, cp
def hood(c, Sh, ang):
    u, n = un(ang); pl(c, [add(Sh, n, 0.28), add(add(Sh, u, 0.5), n, 0.05), add(add(Sh, u, 0.42), (0.06, -0.8)), add(Sh, (0.0, -0.5))])

# ---------------------------------------------------------------- the six
def s1_standard(c):
    H = (0.0, 2.1); leg(c, H, 0.55); leg(c, H, -0.6)
    Sh, cp = torso(c, H, 72, 1.6); hood(c, Sh, 72)
    tip, hp = lattice(c, (1.3, 0.3), 89, 4.3, ham=0.55); cage(c, tip[0], tip[1] + 0.4)
    c.limb([Sh, (1.0, 3.0), (1.3, 3.1)], 0.11); chain(c, tip[0] - 0.25, tip[1], tip[1] - 1.3, -0.1); chain(c, tip[0] + 0.25, tip[1], tip[1] - 0.8)
    rags(c, 0.1, 0.9, 3.3, (0.9, 1.3, 0.7, 1.1))
def cross(c, pose='w0'):
    blow = pose[0] == 'b'
    fx = {'w0': (0.75, -0.55, 0, 0), 'w1': (0.1, 0.15, 0, 0.3), 'w2': (-0.55, 0.8, 0, 0)}.get(pose, (0.45, -0.5, 0, 0))
    hy = 1.82 if pose == 'w1' else 1.72; H = (0.0, hy)
    leg(c, H, fx[1], fx[3]); leg(c, H, fx[0], fx[2])
    sa = {'b0': 62, 'b1': 74, 'b2': 50}.get(pose, 42); Sh, cp = torso(c, H, sa, 1.55); hood(c, Sh, sa)
    u, n = un(sa); top = add(Sh, n, 0.42)
    if not blow:
        ru, rn = un(40); d = top[1] / ru[1]; base = add(top, ru, -d)
        tip, hp = lattice(c, base, 40, 4.8, ham=0.9)
        c.limb([Sh, add(base, ru, d - 0.9), add(add(base, ru, d - 1.0), rn, 0.05)], 0.11); ct = add(tip, ru, 0.45); cage(c, ct[0], ct[1], 0.17)
        if tone(c): frost(c, [add(add(base, ru, 0.6), rn, 0.1), add(add(base, ru, d - 1.2), rn, 0.1), add(add(base, ru, d - 1.2), rn, 0.17), add(add(base, ru, 0.8), rn, 0.2)])
        for k in (0.5, 1.5): chain(c, base[0] + ru[0] * (d - 1.6 - k), (d - 1.6 - k) * ru[1] - 0.1, (d - 1.6 - k) * ru[1] - 0.8 - k * 0.2)
    else:
        base = (1.75, 0.0); tip, hp = lattice(c, base, 90, 4.8, ham={'b0': 0.18, 'b1': 0.95, 'b2': 0.0}[pose])
        c.limb([Sh, (1.45, Sh[1] - 0.15), (1.72, Sh[1] + 0.1)], 0.11)
        chain(c, 1.5, 4.8, 3.9, -0.1); cage(c, 1.75, 5.25, 0.17)
        if pose == 'b2': shock(c, 1.75)
    ch = add(add(H, u, 1.15), n, -0.3); censer(c, ch[0], ch[1], 0.95, {'w0': -0.1, 'w2': 0.1, 'b2': 0.18}.get(pose, 0.0))
    b = add(add(H, u, 0.5), n, -0.28); rags(c, b[0] - 0.25, b[0] + 0.35, b[1], (0.5, 0.8, 0.45))
    return dict(Sh=Sh, core=cp, tip=tip, ham=hp, H=H, base=base)
def s3_hunch(c):
    c.limb([(-0.6, 1.5), (-1.5, 0.05)], 0.12); c.foot(-1.5, 0.45, 0.09)
    for fx in (0.45, 0.95): c.limb([(0.5, 1.5), (fx + 0.3, 0.8), (fx, 0.06)], 0.12); c.foot(fx, 0.45, 0.09)
    c.ell(0.15, 1.75, 0.85, 0.6)
    for x in (0.25, 0.45, 0.65, 0.82): c.limb([(x, 1.45), (x, 2.0)], 0.07, c.corec)
    tip, hp = lattice(c, (-0.75, 1.5), 74, 3.1, ham=0.8, shoe=False)
    pl(c, [(-0.7, 2.0), (0.6, 2.25), (0.45, 2.75), (-0.25, 3.2), (-0.55, 2.6)])
    chain(c, tip[0] + 0.2, tip[1], tip[1] - 1.1); chain(c, tip[0] - 0.3, tip[1] - 0.2, tip[1] - 1.6, -0.1); rags(c, -0.5, 0.5, 1.25, (0.5, 0.7, 0.4, 0.6))
def s4_gallows(c):
    for hx, fx in ((-0.5, -1.25), (-0.3, -0.55), (0.3, 0.6), (0.5, 1.3)): c.limb([(hx, 1.75), ((hx + fx) / 2 + (0.1 if fx > 0 else -0.1), 0.95), (fx, 0.05)], 0.09); c.foot(fx, 0.36, 0.08)
    pl(c, [(-0.65, 1.6), (0.65, 1.6), (0.55, 2.2), (-0.55, 2.2)]); c.core(0.2, 1.9, 0.1)
    tip, hp = lattice(c, (0.0, 2.2), 90, 2.7, shoe=False); cage(c, 0, tip[1] + 0.4)
    c.limb([tip, (1.5, 4.55)], 0.08); c.limb([(0, 3.8), (1.0, 4.62)], 0.04); chain(c, 1.5, 4.5, 3.0)
    c.poly([(1.28, 3.0), (1.72, 3.0), (1.72, 2.45), (1.6, 2.3), (1.4, 2.3), (1.28, 2.45)]); chain(c, -0.3, 4.8, 3.6, -0.15); rags(c, -0.6, 0.6, 1.6, (0.5, 0.3, 0.7, 0.4))
def s5_onearm(c):
    H = (0.0, 1.95); leg(c, H, 0.5); leg(c, H, -0.65)
    Sh, cp = torso(c, H, 58, 1.45, ribs=True); c.ell(Sh[0], Sh[1] + 0.05, 0.3, 0.26)
    tip, hp = lattice(c, add(Sh, (0.15, -0.1)), -46, 3.95, ham=0.85, drum=False, shoe=False); c.poly([add(tip, (-0.15, 0.15)), add(tip, (0.2, -0.1)), add(tip, (-0.1, -0.12))])
    chain(c, Sh[0] - 0.35, Sh[1], Sh[1] - 1.5, -0.1); chain(c, Sh[0] - 0.5, Sh[1] - 0.1, Sh[1] - 0.9, -0.1); rags(c, -0.3, 0.35, 1.7, (0.6, 0.9, 0.5))
def compass(c, pose='w0'):
    Ff, Fr, A = {'w0': ((1.3, 0), (-1.3, 0), (0.0, 4.5)), 'w1': ((1.3, 0), (0.5, 0.45), (1.05, 4.68)), 'w2': ((1.3, 0), (2.9, 0), (2.1, 4.62)),
                 'b0': ((0.6, 0), (-0.8, 0), (-0.1, 4.64)), 'b1': ((0.6, 0), (-0.8, 0), (-0.1, 4.64)), 'b2': ((0.6, 0), (-0.8, 0), (-0.1, 4.64))}[pose]
    def rl(Fp, ham):
        d = (A[0] - Fp[0], A[1] - Fp[1]); return lattice(c, Fp, math.degrees(math.atan2(d[1], d[0])), math.hypot(*d), ham=ham, drum=False)
    rl(Fr, None); tip, hp = rl(Ff, {'b0': 0.2, 'b1': 0.93, 'b2': 0.0}.get(pose, 0.88))
    c.ell(A[0], A[1], 0.26, 0.24); pl(c, [add(A, (-0.42, 0.1)), add(A, (0.42, 0.1)), add(A, (0.3, 0.38)), add(A, (-0.3, 0.38))]); frost(c, [add(A, (-0.3, 0.38)), add(A, (0.3, 0.38)), add(A, (0.15, 0.47)), add(A, (-0.2, 0.46))])
    sw = {'w0': -0.12, 'w1': 0.1, 'w2': 0.22, 'b2': 0.08}.get(pose, 0.0); B = (A[0] + sw, A[1] - 1.55)
    for s in (-0.22, 0.22): chain(c, A[0] + s * 0.4, A[1] - 0.2, B[1] + 0.75, sw + s * 0.6)
    c.poly([add(B, (-0.3, 0.75)), add(B, (0.3, 0.75)), add(B, (0.4, 0.0)), add(B, (0.3, -0.8)), add(B, (-0.25, -0.8)), add(B, (-0.36, 0.0))])
    for k in (0.55, 0.38, 0.21): c.limb([add(B, (-0.02, k)), add(B, (0.3, k))], 0.07, c.corec)
    if tone(c):
        pl(c, [add(B, (-0.4, 0.72)), add(B, (-0.04, 0.78)), add(B, (-0.04, 0.02)), add(B, (-0.44, -0.02))]); pl(c, [add(B, (-0.4, -0.06)), add(B, (0.0, -0.04)), add(B, (0.0, -0.84)), add(B, (-0.3, -0.84))])
        pl(c, [add(B, (0.04, -0.12)), add(B, (0.44, -0.04)), add(B, (0.34, -0.84)), add(B, (0.04, -0.84))])
    cp = add(B, (0.02, -0.45)); c.core(cp[0], cp[1], 0.1)
    rags(c, B[0] - 0.25, B[0] + 0.3, B[1] - 0.8, (0.7, 1.0, 0.5, 0.8), dx=-sw * 0.5); chain(c, B[0] + 0.05, B[1] - 0.8, B[1] - 1.75, -sw)
    if pose == 'b2': shock(c, 0.6)
    return dict(core=cp, tip=A, ham=hp, B=B)

SIX = [('1  STANDARD', s1_standard, '4.8 m. Carries the rail upright. Cage fire on top.'), ('2  CROSS CARRIER', lambda c: cross(c, 'w0'), '3.6 m stooped, 5.4 m planted. Drags the rail on its back. Censer under the chest, cage fire on the rail end.'),
       ('3  HUNCHBACK', s3_hunch, '4.5 m. Three legs. Rail grows out of the back. Furnace belly.'), ('4  GALLOWS', s4_gallows, '5 m. Four stilts. Hammer hangs free from a jib.'),
       ('5  ONE ARM', s5_onearm, '3.3 m. The rail is its only arm, dragged ahead. Furnace ribs.'), ('6  COMPASS', lambda c: compass(c, 'w0'), '4.7 m. No legs: it walks on its two rails. The body hangs between.')]

def fog_row(items, dist, H, label, n=20, seed=3, notes=()):
    SC = 2; Wp, Hp = W * SC, H * SC; ppm = 1663 * SC / dist; gy0 = Hp - int(0.09 * Hp); hz = gy0 - 1.6 * ppm
    im = Image.new('RGB', (Wp, Hp), FOG); d = ImageDraw.Draw(im)
    for y in range(int(max(hz, 0)), Hp): d.line((0, y, Wp, y), fill=lerp(FOG, (240, 242, 245), max(0.0, (y - hz) / (Hp - hz)) ** 0.6))
    rng = random.Random(seed); objs = []
    for i in range(7): objs.append((rng.uniform(dist * 1.25, dist * 2.6), rng.uniform(-1, 1), 'trunk', rng.random()))
    half = Wp / 2 / ppm
    for i in range(n): objs.append((dist + rng.uniform(-0.25, 0.3) * dist * 0.5, rng.uniform(-half * 0.95, half * 0.95), 'roller', i))
    for it in items: objs.append((it[2] if len(it) > 2 else dist, it[0], 'fn', it[1]))
    for dd, x, kind, k in sorted(objs, key=lambda o: -o[0]):
        pm = 1663 * SC / dd; gy = hz + 1.6 * pm; t = fogt(dd); ink = lerp(INK, FOG, t)
        if kind == 'trunk':
            cx = Wp / 2 + x * (Wp / 2); wd = 0.34 * pm; top = gy - 12 * pm
            d.polygon([(cx - wd / 2, gy), (cx + wd / 2, gy), (cx + wd * 0.28, top), (cx - wd * 0.28, top)], fill=lerp(ink, FOG, 0.45)); continue
        c = S(9.0, 6.4, pm, ink=ink + (255,), ground=0.0, ss=1, core=lerp(CORE, FOG, t * 0.5) + (255,)); c.dark = lerp(M.DARK, FOG, t) + (255,); c.ox = 4.5
        if kind == 'roller': M.mine_side(c, 'spike', (100, 250, 8, 170)[k % 4], eye=1.0 if k % 4 == 2 else 0.0)
        else: k(c)
        sp = c.im.crop((0, 0, c.w, c.h - int(0.25 * pm))); im.paste(sp, (int(Wp / 2 + x * pm - 4.5 * pm), int(gy - sp.height)), sp)
    im = im.resize((W, H), Image.LANCZOS); dd = ImageDraw.Draw(im)
    for xm, t in notes: dd.text((W / 2 + xm * 1663 / dist - len(t) * 9, 84), t, font=F(34, True), fill=(40, 70, 120))
    dd.rectangle((0, 0, 30 + len(label) * 21, 64), fill=(236, 238, 241)); dd.text((20, 10), label, font=F(38, True), fill=(50, 54, 62))
    return im

def sil():
    p = Page(16000)
    p.title('SHEPHERD-3: SIX SILHOUETTES', 'The pile driver as a lonely, dreadful machine. All drawn by hand (no AI). Black on fog.')
    p.bar('WEAK POINTS FIRST', RED)
    p.bullets([('These are outlines, not yet "cool"', 'They show shape, height, stance and where the fire and hammer sit. Whether it looks cool is decided in the tone drawing and later in 3D.'),
               ('Side view only', 'Every fog picture shows the machine from the side. From the front all six are thinner and some lose their shape. Not drawn yet.'),
               ('Thin parts vanish at 30 m', 'Chains, rags and the open rail frame fade first. At 30 m only the big masses and the fire count.')], sz=38)
    p.bar('THE SIX, with the player (1.8 m) and a roller (0.9 m)')
    for grp in (SIX[:3], SIX[3:]):
        cells = [(5.6, 2.6 if i != 1 or grp is SIX[3:] else 3.6, fn, name) for i, (name, fn, note) in enumerate(grp)]
        def extra(c):
            man(c); c.ox += 1.2; M.mine_side(c, 'spike', 100, eye=0.0)
        p.paste(strip(cells + [(2.6, 0.7, extra, '1.8 m and 0.9 m')], 5.9, snow=False))
        p.bullets([(name, note) for name, fn, note in grp], sz=36)
    p.bar('AT 30 m IN FOG, 20 rollers, all six in one row')
    p.paste(fog_row([(-14.5 + i * 5.6, fn) for i, (nm, fn, nt) in enumerate(SIX)] + [(15.6, man)], 30, 560, 'AT 30 m: 1 to 6 from the left, the player far right'))
    p.bar('AT 10 m IN FOG')
    p.paste(fog_row([(-3.6, SIX[0][1]), (0.6, SIX[1][1]), (4.0, SIX[2][1]), (-5.3, man)], 10, 1180, 'AT 10 m: 1, 2, 3 (9 of the 20 rollers in view)', n=9, seed=5))
    p.paste(fog_row([(-3.6, SIX[3][1]), (-0.6, SIX[4][1]), (3.6, SIX[5][1]), (-5.3, man)], 10, 1180, 'AT 10 m: 4, 5, 6 (9 of the 20 rollers in view)', n=9, seed=8))
    p.bar('HOW EACH ONE FAILS', RED)
    p.bullets([('1  Standard', 'A tall figure holding a pole with a light. It is the priest again. Closest to what he already saw.'),
               ('2  Cross carrier', 'Carrying a beam on the back is a strong human picture. The bent legs, the missing head and the hanging censer must keep it a machine.'),
               ('3  Hunchback', 'Three legs and a round belly: it can read as a walking stove, more odd than dreadful.'),
               ('4  Gallows', 'Four stilts read as a crane or a spider. It is a structure, not a being. Least lonely.'),
               ('5  One arm', 'Thin waist, two legs, one great arm: the nearest to a knight. Lowest of the six, so it hides in the crowd.'),
               ('6  Compass', 'The strangest walk, so the most animation risk. A body hanging under a frame can read as a hanged man; I keep it a cage, with no limbs.')], sz=38)
    p.bar('MY TOP TWO: 6 COMPASS, then 2 CROSS CARRIER')
    p.bullets([('6  Compass', 'It is not a man in any way: no legs, no arms, no head. It is the tallest thin vertical in the fog, and it gets taller and thinner when it plants for the blow.'),
               ('2  Cross carrier', 'The stoop and the dragged rail give the loneliness at once. It leaves a groove in the snow he can follow. When it plants the rail it doubles in height.')], sz=38)
    p.save('SHEPHERD3_silhouettes.jpg')

def tone_sheet():
    p = Page(16000)
    p.title('SHEPHERD-3: THE TOP TWO IN TONE', 'Plates, core, hoist, hammer. Its walk and its blow, three key poses each. Drawn by hand (no AI).')
    p.bar('WEAK POINTS FIRST', RED)
    p.bullets([('Flat tone, not a painting', 'Grey plates, white frost, orange fire. It shows where things sit. It does not yet show rust, soot, or the light in fog.'),
               ('Plate count is a plan', '14 plates each, but only the big ones can be drawn at this size. The full list is in the table.'),
               ('The walks are untested', 'Both gaits are my design on paper. The compass walk has no reference animal or machine; it needs a blockout test before anyone trusts it.')], sz=38)
    def T(fn, pose):
        def draw(c): k = c.ink; c.tone = True; c.ink = TINK; r = fn(c, pose); c.tone = False; c.ink = k; return r
        return draw
    # ---- compass
    p.bar('6  COMPASS: it walks on its two rails')
    def big6(c):
        c.tone = True; c.ink = TINK; r = compass(c, 'w0'); c.tone = False; c.ink = INK + (255,)
        c.limb([(-1.05, 2.25), add(r['core'], (-0.12, 0))], 0.02, RD + (255,)); c.limb([(-0.75, 2.98), add(r['B'], (0.0, 0.4))], 0.02, OR + (255,)); c.limb([(1.85, 3.45), add(r['ham'], (0.25, 0))], 0.02, OR + (255,))
        c.label(0.75, 5.05, 'HOIST MOTOR at the top joint', OR); c.label(1.9, 3.55, 'DROP HAMMER', OR); c.label(-4.6, 3.1, 'FURNACE (fire through ribs)', OR)
        c.label(-3.6, 2.35, 'CORE, mid-body', RD); c.label(1.0, 2.1, 'PLATES: grey', BL); c.label(-4.3, 0.75, 'rags and a chain: no limbs', BL); c.label(2.2, 0.35, 'rail shoe', BL); c.label(-4.3, 4.5, 'frost on top', BL)
        c.ox += 4.4; man(c); c.ox += 1.1; M.mine_side(c, 'spike', 100, eye=0.0)
    p.paste(strip([(11.4, 5.0, big6, '')], 5.7, snow=False))
    p.paste(strip([(7.2, 2.6, T(compass, k), cap) for k, cap in (('w0', 'WALK 1: both rails down, wide'), ('w1', 'WALK 2: pivots on one rail, swings the other'), ('w2', 'WALK 3: plants it ahead. About 2.6 m a step'))], 5.5, snow=False))
    p.paste(strip([(7.2, 3.4, T(compass, k), cap) for k, cap in (('b0', 'BLOW 1: closes up, stands tall'), ('b1', 'BLOW 2: winches the hammer up, 1.2 s'), ('b2', 'BLOW 3: drops it. One shell wakes'))], 5.5, snow=False))
    p.bullets([('Walk', 'Slow: one swing about every 1.5 s, so about 1.7 m a second. The body sways under the joint a beat late, like a hung weight.'),
               ('Blow', 'It pulls its rails together and becomes a single post 4.7 m high. It cannot walk while it winches: 2 s when it stands still. That is his chance.'),
               ('Why he kills it first', 'Shoot the hoist motor at the top joint and it can no longer wake anything. It is the highest point in the crowd.')], sz=38)
    p.table([['Plates', 'How many', 'Under them'], ['Body front, back', '2', 'Core'], ['Body flank', '2', 'Core, from the sides'], ['Furnace hood', '2', 'Furnace (fire)'], ['Top joint cover', '2', 'Hoist motor'],
             ['Hammer guards', '2', 'Hammer catch'], ['Rail shoes', '2', 'Rail feet'], ['Joint flanks', '2', 'Order coil'], ['Total', '14', '']], [420, 220, 1200], sz=32)
    # ---- cross carrier
    p.bar('2  CROSS CARRIER: it drags its rail')
    def big2(c):
        c.tone = True; c.ink = TINK; r = cross(c, 'w0'); c.tone = False; c.ink = INK + (255,)
        c.limb([(r['base'][0] - 2.6, 0.03), (r['base'][0] - 0.2, 0.03)], 0.07, (110, 145, 185, 255))
        c.label(2.1, 3.45, 'HOIST MOTOR', OR); c.label(1.9, 4.1, 'CAGE FIRE: 5.3 m when planted', OR); c.label(2.1, 2.98, 'DROP HAMMER', OR); c.label(1.7, 1.0, 'CENSER: the fire', OR)
        c.label(1.7, 1.9, 'CORE, mid-body', RD); c.limb([(1.68, 1.8), add(r['core'], (0.12, 0))], 0.02, RD + (255,))
        c.label(-3.9, 3.3, 'PLATES: grey', BL); c.label(1.6, 2.4, 'hood: no face', BL); c.label(-5.0, 1.6, 'frost on the rail', BL); c.label(-5.0, 0.6, 'the groove it leaves', BL)
        c.ox += 4.6; man(c); c.ox += 1.1; M.mine_side(c, 'spike', 100, eye=0.0)
    p.paste(strip([(11.4, 5.2, big2, '')], 5.0, snow=False))
    p.paste(strip([(7.2, 4.2, T(cross, k), cap) for k, cap in (('w0', 'WALK 1: long step, rail dragging'), ('w1', 'WALK 2: the weight goes over one leg'), ('w2', 'WALK 3: the rail jerks forward'))], 4.6, snow=False))
    p.paste(strip([(7.2, 2.6, T(cross, k), cap) for k, cap in (('b0', 'BLOW 1: swings the rail up and plants it'), ('b1', 'BLOW 2: leans back, winches up, 1.2 s'), ('b2', 'BLOW 3: drops it, bows. One shell wakes'))], 5.5, snow=False))
    p.bullets([('Walk', 'About 1.2 m a second, a man\'s walking pace. Each step the rail end jerks through the snow: a sound and a groove he can track.'),
               ('Blow', 'It takes about 3 s to swing the rail up the first time. Then it stands at 4.9 m, far above the crowd, one blow every 2 s.'),
               ('Why he kills it first', 'While it walks the hoist motor is low, at 3.2 m on the rail end, and easy to hit. Once planted it is at 4.8 m and harder. So: catch it walking.')], sz=38)
    p.table([['Plates', 'How many', 'Under them'], ['Back', '3', 'Core, order coil'], ['Chest', '2', 'Core'], ['Hood', '1', 'Nothing: a false face'], ['Hip', '2', 'Walk drive'], ['Knee', '2', 'Knee joints'],
             ['Hammer guards', '2', 'Hoist motor, hammer catch'], ['Arm', '2', 'Grip'], ['Total', '14', '']], [420, 220, 1200], sz=32)
    p.save('SHEPHERD3_top_two_tone.jpg')

def ref():
    GW = (150, 154, 162, 255)
    def fig(c, x, H=2.0, ang=86, L=1.3, head=True, tool=None, hang=False, weak=False, w0=0.5):
        o = c.ox; k = c.ink; c.ox += x
        if weak: c.ink = GW
        Hp = (0.0, H); leg(c, Hp, 0.35, w=0.12, fw=0.4); leg(c, Hp, -0.4, w=0.12, fw=0.4); Sh, cp = torso(c, Hp, ang, L, w0=w0, w1=w0 * 1.3)
        if head == 'face': c.ell(Sh[0] + 0.05, Sh[1] + 0.25, 0.2, 0.22); c.ell(Sh[0] + 0.15, Sh[1] + 0.3, 0.04, 0.04, c.bg)
        elif head == 'hood': hood(c, Sh, ang)
        if tool == 'small': c.limb([Sh, add(Sh, (0.5, -0.5)), add(Sh, (0.6, -1.0))], 0.1); c.limb([Sh, add(Sh, (-0.3, -0.6)), add(Sh, (-0.2, -1.1))], 0.1)
        if tool == 'big': lattice(c, (1.0, 0.1), 88, H + L + 1.2, ham=0.6); c.limb([Sh, (0.98, Sh[1] - 0.2)], 0.1)
        if hang: rags(c, -0.3, 0.5, H + 0.5, (0.8, 1.2, 0.6, 1.0)); chain(c, Sh[0] - 0.3, Sh[1], Sh[1] - 1.6, -0.15); chain(c, Sh[0] + 0.3, Sh[1] - 0.1, Sh[1] - 1.1)
        c.ox = o; c.ink = k
    def t_height(c): man(c); fig(c, 1.6, H=1.6, L=1.1, head='face', weak=True, w0=0.8); fig(c, 3.6, H=2.6, L=1.7, head=None, w0=0.4)
    def t_stoop(c): fig(c, 0.0, head='face', weak=True); fig(c, 2.0, ang=48, L=1.5, head='hood')
    def t_tool(c): fig(c, 0.0, head='face', tool='small', weak=True); fig(c, 2.3, ang=70, head=None, tool='big')
    def t_face(c): fig(c, 0.0, head='face', weak=True); fig(c, 2.0, ang=75, head='hood')
    def t_hang(c): fig(c, 0.0, head=None, weak=True); fig(c, 2.2, ang=70, head=None, hang=True)
    def t_vert(c):
        for x in (-1.6, -0.6, 0.5, 2.4, 3.3): c.ox += x; M.mine_side(c, 'spike', 100, eye=0.0); c.ox -= x
        lattice(c, (1.5, 0.0), 90, 4.4, ham=0.8); c.core(1.5, 4.85, 0.14)
    p = Page(12000)
    p.title('SHEPHERD-3: REFERENCE BOARD', 'Method, not copy. Works are NAMED in words. Every picture here is my own sketch (no AI, nothing downloaded).')
    p.bar('WEAK POINTS FIRST', RED)
    p.bullets([('No photographs on this board', 'I named the works and machines and drew my own thumbnails. Real photos of pile drivers and foundry cranes would teach more. I can add public-domain ones if wanted.'),
               ('The named works are from memory', 'I did not open the games or films today. The points are the ones I am sure of.')], sz=38)
    p.bar('WHAT MAKES A LONE FIGURE DREADFUL (grey = weak, black = strong)')
    p.paste(strip([(6.4, 1.2, t_height, '1  GREAT HEIGHT AND THINNESS'), (6.4, 1.9, t_stoop, '2  A STOOP'), (6.4, 1.6, t_tool, '3  ONE OVERSIZED TOOL, ASYMMETRY')], 5.6, snow=False))
    p.bullets([('1  Height and thinness', 'Two and a half men tall, but narrower than a man. Thin reads as starved and old, not as strong. Named: the tall wandering giants and the lone mounted sentinel of Elden Ring; the thin towering builders in the manga Blame!.'),
               ('2  A stoop', 'The head end hangs forward and low. It reads as carrying a weight for a very long time. Named: the bowed colossi of Shadow of the Colossus.'),
               ('3  One oversized tool', 'One thing, too big, on one side. No pair of arms. The tool is what it is for.')], sz=36)
    p.paste(strip([(6.4, 2.0, t_face, '4  A COVERED OR MISSING FACE'), (6.4, 1.9, t_hang, '5  THINGS HANGING OFF IT'), (6.4, 2.2, t_vert, '6  ONE LONELY VERTICAL IN THE FOG')], 5.6, snow=False))
    p.bullets([('4  No face', 'A hood, a plate, or nothing where the head should be. He cannot read what it wants. Named: the draped, faceless figures in the paintings of Zdzislaw Beksinski.'),
               ('5  Hanging cloth and chains', 'They sway a beat after the body. That late sway makes slow movement feel heavy. They also hold frost and snow.'),
               ('6  A single vertical', 'Everything else in the scene is low and round. One thin upright with a fire on top is seen before anything else. Named: the lonely machines standing in fields in the paintings of Simon Stalenhag.'),
               ('Slow, heavy gait', 'Not drawn here; it is in the key poses on the tone sheet. Long pause, then a big move. Never a quick step.')], sz=36)
    def m_pile(c): c.poly([(-1.4, 0), (1.0, 0), (1.0, 0.3), (-1.4, 0.3)]); lattice(c, (0.8, 0.3), 90, 4.4, ham=0.45, shoe=False); c.limb([(-1.2, 0.3), (0.8, 4.2)], 0.07); c.ell(-0.6, 0.6, 0.35, 0.3)
    def m_drop(c):
        for x in (-0.7, 0.7): c.limb([(x, 0), (x, 4.2)], 0.14)
        c.poly([(-0.9, 4.1), (0.9, 4.1), (0.6, 4.6), (-0.6, 4.6)]); c.poly([(-0.5, 2.4), (0.5, 2.4), (0.5, 3.2), (-0.5, 3.2)]); c.limb([(0, 3.2), (0, 4.2)], 0.03); c.poly([(-0.8, 0), (0.8, 0), (0.5, 0.6), (-0.5, 0.6)])
    def m_ladle(c):
        c.limb([(-2.0, 0), (-2.0, 4.0)], 0.14); c.limb([(2.0, 0), (2.0, 4.0)], 0.14); c.poly([(-2.2, 3.9), (2.2, 3.9), (2.2, 4.3), (-2.2, 4.3)]); c.poly([(-0.5, 4.3), (0.5, 4.3), (0.4, 4.6), (-0.4, 4.6)])
        chain(c, -0.45, 3.9, 2.3); chain(c, 0.45, 3.9, 2.3); c.poly([(-0.7, 2.3), (0.7, 2.3), (0.5, 1.2), (-0.5, 1.2)]); c.poly([(-0.6, 2.3), (0.6, 2.3), (0.56, 2.12), (-0.56, 2.12)], c.corec)
    def m_clock(c):
        c.poly([(-0.9, 0), (0.9, 0), (0.9, 0.2), (-0.9, 0.2)])
        for x in (-0.8, 0.8): c.limb([(x, 0), (x, 4.0)], 0.08)
        c.ring(0.0, 3.1, 0.7, w=0.06, teeth=20); c.ring(0.55, 2.0, 0.42, w=0.05, teeth=14); c.ring(-0.35, 1.55, 0.3, w=0.05, teeth=10); chain(c, -0.5, 3.0, 0.9); c.poly([(-0.68, 0.9), (-0.32, 0.9), (-0.32, 0.4), (-0.68, 0.4)]); c.limb([(0.4, 3.1), (0.5, 0.8)], 0.03); c.ell(0.5, 0.7, 0.16, 0.16)
    def m_censer(c):
        c.ell(0, 4.3, 0.1, 0.1)
        for s in (-0.25, 0.0, 0.25): chain(c, 0, 4.3, 2.2, s)
        c.ell(0, 1.9, 0.42, 0.4); c.poly([(-0.3, 2.2), (0.3, 2.2), (0.0, 2.7)]); c.poly([(-0.2, 1.55), (0.2, 1.55), (0.3, 1.3), (-0.3, 1.3)])
        for x in (-0.18, 0.0, 0.18): c.ell(x, 2.0, 0.05, 0.08, c.corec)
    def m_diver(c):
        c.poly([(-0.85, 0.4), (0.85, 0.4), (0.6, 1.5), (-0.6, 1.5)]); c.poly([(-0.55, 1.5), (0.55, 1.5), (0.5, 1.72), (-0.5, 1.72)]); c.ell(0, 2.3, 0.62, 0.62); c.ell(0.25, 2.35, 0.17, 0.17, c.bg)
        c.limb([(0.17, 2.35), (0.33, 2.35)], 0.03); c.limb([(0.25, 2.27), (0.25, 2.43)], 0.03); c.ell(-0.48, 2.3, 0.06, 0.14, c.bg); c.limb([(-0.3, 2.85), (-0.9, 3.4), (-1.3, 4.6)], 0.07)
    p.bar('REAL MACHINES FOR THE BODY')
    p.paste(strip([(6.4, 3.2, m_pile, 'PILE DRIVER RIG'), (6.4, 3.2, m_drop, 'DROP HAMMER'), (6.4, 3.2, m_ladle, 'FOUNDRY LADLE CRANE')], 5.0, snow=False))
    p.bullets([('Pile driver rig', 'A tall open mast, a block that rides it, one leaning stay. I take: the open frame (you see the fog through it), the block as the only heavy mass high up.'),
               ('Drop hammer', 'A heavy head lifted between guides and let fall on an anvil. I take: lift slow, fall fast, and the ground answers.'),
               ('Ladle crane', 'Fire carried high on chains, swinging, above men. I take: the fire hangs and sways; it is carried, not built in.')], sz=36)
    p.paste(strip([(6.4, 3.2, m_clock, 'TOWER CLOCKWORK'), (6.4, 3.2, m_censer, 'CENSER ON CHAINS'), (6.4, 3.2, m_diver, 'OLD DIVING HELMET')], 5.0, snow=False))
    p.bullets([('Tower clockwork', 'A falling weight on a chain drives toothed wheels. I take: the hoist is a drum, a ratchet and a weight. It ticks up and is let go.'),
               ('Censer', 'A fire pot on three chains. I take: the holy-foundry sign that is not a bell and not a word.'),
               ('Old diving helmet', 'A round riveted head with small blind ports. I take ONLY the blind ports and the air hose. The whole suit is a man, so it is not used as a body.')], sz=36)
    p.bar('OUR LOCKS, as I read them')
    p.bullets([('Look', 'Elden Ring feeling, but a machine. Holy foundry. Frozen, after a war. PS2 low poly. Nothing clean.'),
               ('Never', 'A man in armour. A priest. A bell. Written words. An insect by accident.'),
               ('Always', 'Core mid-body, head elsewhere or missing. 14 plates with parts under them. One drop hammer. A high fire.')], sz=36)
    p.save('SHEPHERD3_reference_board.jpg')

ROWS = [(0.585, (-1.0, 0.0, 1.0)), (1.455, (-0.5, 0.5)), (2.325, (0.0,))]
def wall_front(c, n=6):
    k = 0
    for y, xs in ROWS:
        for x in xs:
            if k < n: c.ox += x; M.mine_front(c, 'iris', (1.0, 0.33, 0.67, 1.0, 0.33, 1.0)[k], y=y); c.ox -= x
            k += 1
def wall_side(c, n=3):
    for i in range(n): M.mine_side(c, 'spike', 180, y=0.585 + 0.87 * i, eye=1.0)
def wall():
    TOP = [('6  COMPASS', lambda c: compass(c, 'b1'), 0.0), ('2  CROSS CARRIER', lambda c: cross(c, 'b1'), -0.9)]
    p = Page(16000)
    p.title('SHEPHERD-3: THE GUARD WALL', 'When he shoots the Shepherd, 6 rollers pile into a wall on the side the shots come from. Drawn by hand (no AI).')
    p.bar('WEAK POINTS FIRST', RED)
    p.bullets([('6 rollers make 2.9 m, not 2.5 m', 'Stacked 3, 2, 1 at 0.9 m each the wall is 2.9 m high to the spike tips, and only 3 m wide at the foot. 5 rollers (3, 2) give 2.0 m. I drew 6.'),
               ('I moved the fire up on both machines', 'Before this, the compass fire sat at 3 m and the cross carrier\'s only fire hung at 1 m, behind the wall. Now: compass furnace at 3.3 to 3.7 m, with its core kept lower at 2.6 m so the wall covers it; cross carrier has a cage fire on the rail end, 5.3 m when planted. The earlier two sheets are redrawn to match.'),
               ('The wall is narrow', '3 m wide at the foot, 1 m at the top. Two steps to the side and he sees the Shepherd again. That may be the right amount of trouble, or too little.'),
               ('The Shepherd is always drawn side-on', 'I have no front view of either machine yet. In the "front" pictures the WALL faces him; the Shepherd behind it is shown side-on.')], sz=38)
    p.bar('HOW THE WALL BUILDS: one roller at a time, eyes out')
    def st(n):
        return lambda c: wall_front(c, n)
    def sidev(c):
        c.ox -= 6.5; man(c); c.ox += 6.5; wall_side(c); c.ox += 2.4; compass(c, 'b1'); c.ox -= 2.4
        for y, t in ((2.9, 'wall top 2.9 m'), (3.5, 'fire 3.3 to 3.7 m'), (4.64, 'hoist motor 4.6 m')): c.limb([(-5.6, y), (4.0, y)], 0.012, BL + (255,)); c.label(-5.6, y + 0.42, t, BL)
        c.limb([(-5.6, 1.5), (-0.7, 1.5)], 0.02, RD + (255,)); c.label(-4.6, 1.48, 'his shots', RD)
    p.paste(strip([(3.4, 1.7, st(1), '1 roller: 0.9 m'), (3.4, 1.7, st(3), '3: the foot, 3 m wide'), (3.4, 1.7, st(6), '6: 2.9 m. About 1 s each, 6 s in all'), (11.5, 7.0, sidev, 'FROM THE SIDE: what stays above the wall')], 5.4, snow=False))
    p.bullets([('Eyes turned out', 'Every roller in the wall faces him with its iris. Some are open: he can shoot the wall down, one core at a time.'),
               ('One side only', 'The wall stands between him and the Shepherd. If he runs round, the wall must be rebuilt: the rollers let go and pile again on the new side.'),
               ('The rest keep coming', 'Only 6 leave the attack. The Shepherd keeps hammering behind the wall, one new roller every 2 s.')], sz=38)
    for name, fn, sx in TOP:
        p.bar(name + ': the wall in fog')
        p.paste(fog_row([(-8.5 + sx, fn), (-8.5, wall_front, 28.0), (8.0 + sx, fn), (8.0 - 2.6, wall_side)], 30, 560, 'AT 30 m', n=14, notes=((-8.5, 'FRONT: he shoots from here'), (8.0, 'FLANK: shots come from the left'))))
        p.paste(fog_row([(-2.9 + sx * 0.6, fn), (-2.9, wall_front, 8.4), (3.6 + sx * 0.6, fn), (3.6 - 2.3, wall_side)], 10, 1180, 'AT 10 m', n=4, seed=11, notes=((-2.9, 'FRONT'), (3.2, 'FLANK'))))
    p.bar('WHAT THE PICTURES SAY')
    p.bullets([('Compass', 'Front: the wall hides its body plates and the core. The furnace, the hammer at the top and the hoist motor all stay above it. The two rails stick out past the wall at the foot.'),
               ('Cross carrier', 'Front: the wall hides most of the bent body and the censer; the tip of the hood shows. Above it only the rail, the hammer, the hoist motor and the cage fire show above. It reads as a post with a light, not as a creature, while the wall stands.'),
               ('Flank', 'From the side the wall is one roller wide and hides nothing. So the wall rewards moving: the answer to it is to run, not to shoot harder.'),
               ('Core behind the wall', 'On both machines the core sits below 2.9 m. While the wall stands he can only hit the hoist motor (stops the waking) or the fire. To kill it he must break or pass the wall.')], sz=38)
    p.save('SHEPHERD3_guard_wall.jpg')

if __name__ == '__main__':
    if len(sys.argv) > 1 and sys.argv[1] in ('wall', 'all') or len(sys.argv) == 1: wall()
    a = sys.argv[1] if len(sys.argv) > 1 else 'all'
    if a in ('ref', 'all'): ref()
    a = sys.argv[1] if len(sys.argv) > 1 else 'all'
    if a in ('sil', 'all'): sil()
    if a in ('tone', 'all'): tone_sheet()
