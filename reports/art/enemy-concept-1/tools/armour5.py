"""SHEPHERD-13, Crane v05: the ARMOUR as data, MODELLED this time (v03's plates were one slab with painted detail).
Two styles on the same seven plates, same pivots and names (env STYLE):
  A  MECHA HARD SURFACE: every plate is a dark back layer with separate chamfered blocks on it at different heights. The gaps between blocks are real panel breaks and notches.
  K  KNIGHT (a trial): the same plates as old plate armour: a keeled breastplate and backplate, fauld and culet lames, a layered pauldron, a tasset at the hip, flutes, rolled edges, a helm.
Pure Python: read by the model (crane_rig5.py, in Blender) and by the painters (tex11.py / tex12.py take it in place of armour3).
Each plate is flat (h, v) metres plus d = metres OUT from the plate's inner face. General styles only: no existing design, emblem or marking set was copied. Words are invented."""
import math, os
STYLE = os.environ.get('STYLE', 'A')
S = 128; ATLAS = 512; M = 0.04
def mir(pts): return [(-h, v) for h, v in reversed(pts)]
def sym(half): return half + mir(half)
def ngon(cx, cy, r, n, a0=0.0): return [(cx + r * math.cos(a0 + i * 2 * math.pi / n), cy + r * math.sin(a0 + i * 2 * math.pi / n)) for i in range(n)]
def rect(h0, v0, h1, v1): return [(h0, v0), (h1, v0), (h1, v1), (h0, v1)]
def strip(a, b, w): dx, dy = b[0] - a[0], b[1] - a[1]; L = math.hypot(dx, dy); nx, ny = -dy / L * w / 2, dx / L * w / 2; return [(a[0] - nx, a[1] - ny), (b[0] - nx, b[1] - ny), (b[0] + nx, b[1] + ny), (a[0] + nx, a[1] + ny)]
def scale(p, k): ch = sum(q[0] for q in p) / len(p); cv = sum(q[1] for q in p) / len(p); return [(ch + (h - ch) * k, cv + (v - cv) * k) for h, v in p]
def Sl(p, d0, d1, c='base', i=0.08, l=1, f=None, cur=False): return dict(k='s', p=p, d=(d0, d1), c=c, i=i, l=l, f=f, cur=cur)
def Mi(s):
    """the mirror image of a slab (h -> -h)"""
    t = dict(s); t['p'] = mir(s['p']); f = s['f']; t['f'] = (lambda h, v: f(-h, v)) if f else None; return t
def both(s): return [s, Mi(s)]
def wedge(r0, r1, a0, a1): return [(r0 * math.cos(a0), r0 * math.sin(a0)), (r1 * math.cos(a0), r1 * math.sin(a0)), (r1 * math.cos((a0 + a1) / 2) / math.cos((a1 - a0) / 2), r1 * math.sin((a0 + a1) / 2) / math.cos((a1 - a0) / 2)), (r1 * math.cos(a1), r1 * math.sin(a1)), (r0 * math.cos(a1), r0 * math.sin(a1))]

OF = sym([(0.30, 1.52), (0.44, 1.44), (0.46, 1.05), (0.42, 0.62), (0.20, 0.30), (0.08, 0.19)])
OB = sym([(0.14, 1.62), (0.36, 1.52), (0.47, 1.30), (0.47, 0.20), (0.40, 0.12)])
FL = [(-0.10, 0.42), (0.30, 0.42), (0.44, 0.70), (0.44, 1.30), (0.20, 1.48), (-0.20, 1.48), (-0.36, 1.25), (-0.36, 0.65)]
OH = [(-0.55, 0.55), (0.55, 0.55), (0.68, 0.30), (0.68, -0.10), (0.14, -0.85), (-0.14, -0.85), (-0.68, -0.10), (-0.68, 0.30)]
P = {}
if STYLE == 'A':
    # ------------------------------------------------------------ 2 breastplate: collar blocks, a core cover with a ridge, two intake blocks, a split skirt
    P['Plate_2_BodyFront'] = dict(outline=OF, geo=[Sl(scale(OF, 0.95), 0, 0.045, 'acc', 0.03, 0)]
        + both(Sl([(0.045, 1.21), (0.18, 1.17), (0.455, 1.25), (0.44, 1.44), (0.30, 1.52), (0.045, 1.52)], 0.035, 0.125, 'base', 0.09))
        + both(Sl([(0.20, 1.25), (0.41, 1.31), (0.40, 1.42), (0.28, 1.48), (0.20, 1.46)], 0.12, 0.15, 'acc', 0.12, 2))
        + [Sl([(-0.15, 1.14), (0.15, 1.14), (0.20, 0.80), (0.0, 0.44), (-0.20, 0.80)], 0.04, 0.165, 'bone', 0.10, 2), Sl([(-0.06, 1.10), (0.06, 1.10), (0.125, 0.80), (0.0, 0.60), (-0.125, 0.80)], 0.16, 0.20, 'acc', 0.14, 2),
           Sl(rect(-0.035, 1.28, 0.035, 1.50), 0.04, 0.10, 'acc', 0.15)]
        + both(Sl([(0.24, 1.12), (0.455, 1.19), (0.46, 1.05), (0.43, 0.68), (0.25, 0.70)], 0.035, 0.105, 'base', 0.08))
        + both(Sl([(0.045, 0.60), (0.415, 0.62), (0.20, 0.30), (0.08, 0.19), (0.045, 0.20)], 0.035, 0.095, 'acc', 0.09))
        + both(Sl([(0.10, 0.56), (0.32, 0.57), (0.19, 0.37), (0.10, 0.31)], 0.09, 0.115, 'base', 0.14, 2)),
        vents=[(0.29, 0.77, 0.40, 1.03, 4, 0.10, 0.118), (-0.40, 0.77, -0.29, 1.03, 4, 0.10, 0.118)], bosses=[(0.34, 0.65, 0.035, 0.04, 0.10), (-0.34, 0.65, 0.035, 0.04, 0.10)], cups=[], tubes=[],
        decals=[('tri', 0.0, 0.875, 0.17, 'red'), ('text', 0.305, 1.365, 0.05, 'CR-07', 'mark', 0), ('sigil', -0.305, 1.365, 0.075, 'mark'), ('text', -0.345, 1.12, 0.04, 'CORE', 'red', 0), ('chev', 0.205, 0.46, 0.10, 0.07, 2, 'mark', -90), ('chev', -0.205, 0.46, 0.10, 0.07, 2, 'mark', -90),
                ('ticks', (0.44, 1.02), (0.44, 0.74), 8, 0.03, 'mark'), ('arrow', 0.0, 1.22, 0.035, -90, 'mark')])
    # ------------------------------------------------------------ 3 back plate: a spine block with a vent, shoulder blocks, a wrong-tone repair block, two thruster housings
    P['Plate_3_BodyBack'] = dict(outline=OB, geo=[Sl(scale(OB, 0.95), 0, 0.045, 'acc', 0.03, 0), Sl(rect(-0.12, 0.42, 0.12, 1.56), 0.04, 0.15, 'acc', 0.10, 2), Sl([(-0.065, 0.46), (0.065, 0.46), (0.065, 0.72), (0.0, 0.78), (-0.065, 0.72)], 0.145, 0.18, 'base', 0.14, 2)]
        + both(Sl([(0.17, 1.12), (0.47, 1.12), (0.47, 1.30), (0.36, 1.52), (0.17, 1.60)], 0.035, 0.115, 'bone', 0.08))
        + [Sl([(0.17, 0.62), (0.47, 0.66), (0.47, 1.06), (0.17, 1.06)], 0.035, 0.09, 'alt', 0.08), Sl(mir([(0.17, 0.62), (0.47, 0.66), (0.47, 1.06), (0.17, 1.06)]), 0.035, 0.09, 'base', 0.08)]
        + both(Sl([(0.17, 0.16), (0.40, 0.12), (0.47, 0.20), (0.47, 0.58), (0.17, 0.56)], 0.035, 0.125, 'acc', 0.09)),
        vents=[(-0.08, 1.14, 0.08, 1.42, 5, 0.145, 0.165)], bosses=[(0.32, 0.60, 0.035, 0.04, 0.10), (-0.32, 0.60, 0.035, 0.04, 0.10)], cups=[(0.315, 0.36, 0.10, 0.12, 0.20), (-0.315, 0.36, 0.10, 0.12, 0.20)], tubes=[],
        decals=[('tri', 0.0, 0.95, 0.17, 'red'), ('text', 0.32, 1.30, 0.055, 'CR-07', 'blk', 0), ('text', 0.32, 1.21, 0.038, 'FDRY 3', 'blk', 0), ('sigil', -0.32, 1.27, 0.075, 'blk'), ('text', 0.32, 0.20, 0.045, 'HOT', 'mark', 0), ('text', -0.32, 0.20, 0.045, 'HOT', 'mark', 0),
                ('ticks', (-0.45, 1.02), (-0.45, 0.70), 9, 0.03, 'mark'), ('bars', 0.31, 0.86, 0.04, 'mark', 1), ('chev', -0.32, 0.86, 0.12, 0.08, 2, 'mark', -90)])
    # ------------------------------------------------------------ 4, 5 flank doors: a cap with a vent, an eight-sided door over the core, side rails, a sill, two hinge blocks
    def flank(top, odd, g):
        G = lambda p: p if g > 0 else mir(p); dg = lambda d: d if g > 0 else 180 - d; ol = G(FL)
        return dict(outline=ol, geo=[Sl(scale(ol, 0.95), 0, 0.04, 'acc', 0.03, 0), Sl(G([(-0.34, 1.27), (0.44, 1.30), (0.20, 1.48), (-0.20, 1.48)]), 0.035, 0.11, top, 0.08),
                    Sl(ngon(g * 0.04, 0.89, 0.27, 8, math.pi / 8), 0.04, 0.13, 'acc', 0.10, 2), Sl(ngon(g * 0.04, 0.89, 0.165, 8, math.pi / 8), 0.125, 0.155, 'base', 0.14, 2),
                    Sl(G([(-0.36, 0.66), (-0.27, 0.62), (-0.27, 1.20), (-0.36, 1.23)]), 0.035, 0.095, 'base', 0.10), Sl(G([(0.35, 0.66), (0.44, 0.72), (0.44, 1.26), (0.35, 1.22)]), 0.035, 0.095, 'base', 0.10),
                    Sl(G([(-0.10, 0.42), (0.30, 0.42), (0.40, 0.58), (-0.30, 0.58)]), 0.035, 0.115, 'acc', 0.09), Sl(G(rect(0.36, 1.00, 0.44, 1.14)), 0.09, 0.145, 'acc', 0.12, 2), Sl(G(rect(0.36, 0.76, 0.44, 0.90)), 0.09, 0.145, 'acc', 0.12, 2)],
                    vents=[(g * 0.04 - 0.17, 1.32, g * 0.04 + 0.17, 1.43, 5, 0.105, 0.122)], bosses=[(g * -0.315, 0.92, 0.035, 0.09, 0.13)], cups=[], tubes=[],
                    decals=[('tri', g * 0.04, 0.885, 0.15, 'red'), ('arrow', g * -0.315, 1.06, 0.035, -90, 'mark'), ('ticks', (g * 0.10 - 0.18, 0.455), (g * 0.10 + 0.18, 0.455), 10, 0.03, 'mark'), ('text', g * 0.05, 0.525, 0.04, 'LATCH' if odd else 'NO STEP', 'mark', 0)]
                           + ([('sigil', g * -0.24, 1.35, 0.045, 'blk')] if not odd else [('chev', g * -0.24, 1.35, 0.07, 0.05, 2, 'blk', dg(0))]))
    P['Plate_4_FlankRight'] = flank('alt', True, -1); P['Plate_5_FlankLeft'] = flank('bone', False, 1)
    # ------------------------------------------------------------ 6 shoulder guard: thin (the arm passes just outside it). An eight-sided shield in four blocks round a hub.
    P['Plate_6_ShoulderGuard'] = dict(outline=ngon(0, 0, 0.645, 8, math.pi / 8), geo=[Sl(ngon(0, 0, 0.63, 8, math.pi / 8), 0, 0.02, 'acc', 0.02, 0)]
        + [Sl(wedge(0.33, 0.585, math.pi / 8 + i * math.pi / 2 + 0.05, math.pi / 8 + (i + 1) * math.pi / 2 - 0.05), 0.012, 0.024, 'base' if i % 2 else 'bone', 0.06) for i in range(4)] + [Sl(ngon(0, 0, 0.29, 8, math.pi / 8), 0.012, 0.034, 'acc', 0.10, 2)],
        vents=[], bosses=[], cups=[], tubes=[],
        decals=[('ring', 0.0, 0.0, 0.45, 0.57, 16), ('text', 0.0, 0.03, 0.20, '07', 'mark', 0), ('text', 0.0, -0.165, 0.045, 'ARM DRIVE', 'haz', 0), ('ticks_ring', 0.0, 0.0, 0.345, 0.375, 24, 'mark')])
    # ------------------------------------------------------------ 7 (and 8) hip guard: a top beam, a centre shield, two blades
    BL = [(0.43, 0.28), (0.68, 0.28), (0.68, -0.10), (0.14, -0.85), (0.06, -0.74), (0.43, -0.10)]
    P['Plate_7_HipGuardLeft'] = dict(outline=OH, geo=[Sl(scale(OH, 0.94), 0, 0.04, 'acc', 0.03, 0), Sl([(-0.55, 0.55), (0.55, 0.55), (0.66, 0.34), (-0.66, 0.34)], 0.03, 0.115, 'bone', 0.07),
                                                       Sl([(-0.30, 0.28), (0.30, 0.28), (0.36, -0.05), (0.0, -0.52), (-0.36, -0.05)], 0.04, 0.14, 'acc', 0.10, 2)] + both(Sl(BL, 0.03, 0.10, 'base', 0.08))
        + both(Sl([(0.47, 0.22), (0.63, 0.22), (0.63, -0.02), (0.47, -0.02)], 0.095, 0.12, 'acc', 0.14, 2)),
        vents=[(0.49, 0.0, 0.61, 0.20, 3, 0.12, 0.135), (-0.61, 0.0, -0.49, 0.20, 3, 0.12, 0.135)], bosses=[(-0.47, 0.445, 0.04, 0.11, 0.14), (0.47, 0.445, 0.04, 0.11, 0.14)], cups=[], tubes=[],
        decals=[('haz', [(0.68, -0.10), (0.14, -0.85), (0.06, -0.74), (0.55, -0.06)]), ('haz', [(-0.14, -0.85), (-0.68, -0.10), (-0.55, -0.06), (-0.06, -0.74)]),
                ('text', -0.19, 0.03, 0.19, '0', 'mark', 0), ('text', 0.19, 0.03, 0.19, '7', 'mark', 0), ('text', 0.0, -0.25, 0.045, 'KEEP CLEAR', 'haz', 0), ('text', -0.12, 0.445, 0.055, 'WALK DRIVE', 'blk', 0), ('sigil', 0.28, 0.445, 0.055, 'blk')])
    #  1 hood: a shaped cowl, a crest fin over it, two cheek plates. Points are (u up the body, n front-to-back, half width); each hull is built on both sides at once.
    HOOD = [[(1.97, -0.30, 0.32), (1.97, 0.40, 0.32), (2.26, 0.30, 0.25), (2.50, -0.10, 0.13), (2.38, -0.62, 0.09), (2.02, -0.52, 0.28)],
            [(2.04, 0.42, 0.06), (2.34, 0.34, 0.05), (2.64, -0.12, 0.035), (2.52, -0.80, 0.03), (2.40, -0.66, 0.05), (2.10, 0.30, 0.06)]]
    HOOD1 = [[(2.00, -0.40, 0.33), (2.00, 0.30, 0.33), (2.26, 0.24, 0.30), (2.19, -0.50, 0.30), (2.03, -0.36, 0.40), (2.03, 0.26, 0.40), (2.22, 0.20, 0.36), (2.16, -0.44, 0.36)]]      # one side each
    HD = dict(side=[('sigil', -0.06, 2.12, 0.07, 'mark'), ('text', 0.12, 2.05, 0.045, 'FOUNDRY 3', 'mark', 0), ('chev', -0.55, 2.34, 0.09, 0.06, 2, 'haz', 180)], top=[('chev', 0.0, 2.36, 0.10, 0.07, 3, 'haz', 90), ('bars', 0.22, 2.12, 0.035, 'mark', 2)])
else:
    # ============================================================ K, the KNIGHT trial
    kf = lambda h, v: 0.11 * max(0.0, 1 - abs(h) / 0.47) * (0.35 + 0.65 * math.sin(math.pi * min(1.0, max(0.0, (v - 0.10) / 1.5))))      # the keel: highest down the centre line, fullest at the belly
    lame = lambda v0, v1, k=0.05: (lambda h, v: k * (v1 - v) / (v1 - v0))                                                            # a lame: its lower edge stands proud over the next one
    BR = sym([(0.30, 1.52), (0.44, 1.44), (0.46, 1.05), (0.42, 0.60)])
    P['Plate_2_BodyFront'] = dict(outline=OF, bulge=kf, geo=[Sl(BR + [(0.0, 0.60), (0.0, 1.52), (0.0, 1.06), (0.23, 1.06), (-0.23, 1.06)], 0, 0.05, 'base', 0.03, 1, cur=True),
                                                             Sl(sym([(0.42, 0.64), (0.32, 0.47)]), 0.02, 0.055, 'base', 0.03, 2, lame(0.47, 0.64), True), Sl(sym([(0.35, 0.52), (0.22, 0.33)]), 0.02, 0.055, 'bone', 0.03, 2, lame(0.33, 0.52), True),
                                                             Sl(sym([(0.24, 0.38), (0.20, 0.30), (0.08, 0.19)]), 0.02, 0.055, 'base', 0.03, 2, lame(0.19, 0.38), True)]
        + [Sl(strip((s * 0.07, 0.70), (s * x1, 1.40), 0.035), 0.045, 0.07, 'base', 0.2, 2) for s in (-1, 1) for x1 in (0.16, 0.30)] + [Sl(strip((0.0, 0.64), (0.0, 1.48), 0.045), 0.045, 0.075, 'base', 0.2, 2)],
        vents=[], bosses=[], cups=[], rivets=[(s * 0.38, v, 0.016) for s in (-1, 1) for v in (0.72, 1.00, 1.28)] + [(s * 0.31, 0.56, 0.014) for s in (-1, 1)] + [(s * h, 0.43, 0.014) for s in (-1, 1) for h in (0.12, 0.27)],
        tubes=[([(-0.30, 1.52), (0.30, 1.52)], 0.038, 0.045), ([(0.30, 1.52), (0.44, 1.44), (0.46, 1.05)], 0.032, 0.045), ([(-0.30, 1.52), (-0.44, 1.44), (-0.46, 1.05)], 0.032, 0.045)],
        decals=[('tri', 0.0, 0.875, 0.16, 'red'), ('sigil', -0.29, 1.30, 0.075, 'mark'), ('text', 0.28, 1.30, 0.05, 'CR-07', 'mark', 0), ('text', 0.0, 0.26, 0.035, 'CORE', 'red', 0)])
    kb = lambda h, v: 0.08 * max(0.0, 1 - abs(h) / 0.48) * (0.4 + 0.6 * math.sin(math.pi * min(1.0, max(0.0, (v - 0.05) / 1.65))))
    BU = sym([(0.14, 1.62), (0.36, 1.52), (0.47, 1.30), (0.47, 0.62)])
    P['Plate_3_BodyBack'] = dict(outline=OB, bulge=kb, geo=[Sl(BU + [(0.0, 0.62), (0.0, 1.62), (0.0, 1.10), (0.24, 1.10), (-0.24, 1.10)], 0, 0.05, 'base', 0.03, 1, cur=True),
                                                            Sl(sym([(0.47, 0.66), (0.47, 0.46)]), 0.02, 0.055, 'base', 0.03, 2, lame(0.46, 0.66), True), Sl(sym([(0.47, 0.51), (0.47, 0.30)]), 0.02, 0.055, 'alt', 0.03, 2, lame(0.30, 0.51), True),
                                                            Sl(sym([(0.47, 0.35), (0.47, 0.20), (0.40, 0.12)]), 0.02, 0.055, 'base', 0.03, 2, lame(0.12, 0.35), True), Sl(strip((0.0, 0.66), (0.0, 1.58), 0.05), 0.045, 0.08, 'base', 0.2, 2)]
        + [Sl(strip((s * 0.10, 0.72), (s * 0.34, 1.40), 0.035), 0.045, 0.07, 'base', 0.2, 2) for s in (-1, 1)] + [Sl(strip((s * 0.16, 0.72), (s * 0.43, 1.12), 0.035), 0.045, 0.07, 'base', 0.2, 2) for s in (-1, 1)],
        vents=[], bosses=[], cups=[], rivets=[(s * 0.41, v, 0.016) for s in (-1, 1) for v in (0.25, 0.40, 0.58, 0.80, 1.10)],
        tubes=[([(-0.14, 1.62), (0.14, 1.62)], 0.038, 0.045), ([(0.14, 1.62), (0.36, 1.52), (0.47, 1.30)], 0.032, 0.045), ([(-0.14, 1.62), (-0.36, 1.52), (-0.47, 1.30)], 0.032, 0.045)],
        decals=[('tri', 0.0, 0.95, 0.15, 'red'), ('sigil', -0.30, 1.30, 0.07, 'mark'), ('text', 0.30, 1.30, 0.05, 'CR-07', 'mark', 0)])
    def flank(top, odd, g):
        G = lambda p: p if g > 0 else mir(p); ol = G(FL); fb = lambda h, v: 0.06 * max(0.0, 1 - ((h - g * 0.04) / 0.46) ** 2) * max(0.0, 1 - ((v - 0.95) / 0.60) ** 2)      # a shallow dome
        return dict(outline=ol, bulge=fb, geo=[Sl(ol + [(g * 0.04, 0.95), (g * 0.04, 0.68), (g * 0.04, 1.24), (g * -0.16, 0.95), (g * 0.24, 0.95)], 0, 0.045, 'base', 0.03, 1, cur=True),
                    Sl(ngon(g * 0.04, 0.93, 0.21, 10), 0.04, 0.075, top, 0.12, 2, cur=True), Sl(ngon(g * 0.04, 0.93, 0.07, 6), 0.07, 0.12, 'acc', 0.55, 2),
                    Sl(G(rect(-0.36, 1.155, 0.44, 1.235)), 0.03, 0.058, 'acc', 0.02, 2), Sl(G(rect(-0.36, 0.605, 0.44, 0.685)), 0.03, 0.058, 'acc', 0.02, 2), Sl(G(rect(-0.25, 1.14, -0.15, 1.25)), 0.055, 0.08, 'bone', 0.15, 2), Sl(G(rect(-0.25, 0.59, -0.15, 0.70)), 0.055, 0.08, 'bone', 0.15, 2)],
                    vents=[], bosses=[], cups=[], rivets=[(g * h, v, 0.016) for h in (-0.05, 0.12, 0.30) for v in (1.195, 0.645)],
                    tubes=[(G([(-0.20, 1.48), (0.20, 1.48)]), 0.03, 0.04), (G([(-0.10, 0.42), (0.30, 0.42)]), 0.03, 0.04)],
                    decals=[('tri', g * 0.04, 1.33, 0.12, 'red')] + ([('sigil', g * 0.30, 1.34, 0.05, 'mark')] if not odd else []))
    P['Plate_4_FlankRight'] = flank('alt', True, -1); P['Plate_5_FlankLeft'] = flank('base', False, 1)
    # the pauldron: three lames stepping up and inward, and a rondel. Thin, as the arm passes just outside.
    P['Plate_6_ShoulderGuard'] = dict(outline=ngon(0, 0, 0.675, 12), geo=[Sl(ngon(0, 0, 0.675, 12), 0, 0.018, 'base', 0.05, 1), Sl(ngon(0, 0.07, 0.56, 12), 0.012, 0.03, 'bone', 0.05, 2), Sl(ngon(0, 0.13, 0.43, 12), 0.024, 0.04, 'base', 0.06, 2), Sl(ngon(0, 0.13, 0.16, 8), 0.034, 0.048, 'acc', 0.45, 2)],
        vents=[], bosses=[], cups=[], tubes=[], rivets=[(0.62 * math.cos(a), 0.62 * math.sin(a), 0.016) for a in [i * math.pi / 6 + 0.26 for i in range(12)]],
        decals=[('ring', 0.0, 0.0, 0.58, 0.665, 20), ('text', 0.0, -0.43, 0.08, '07', 'mark', 0), ('text', 0.0, -0.545, 0.038, 'ARM DRIVE', 'haz', 0)])
    # the tasset: three lames with a centre keel, flutes running to the point
    kt = lambda h, v: 0.05 * max(0.0, 1 - abs(h) / 0.70)
    P['Plate_7_HipGuardLeft'] = dict(outline=OH, bulge=kt, geo=[Sl([(-0.55, 0.55), (0.55, 0.55), (0.68, 0.30), (0.68, 0.22), (-0.68, 0.22), (-0.68, 0.30), (0.0, 0.55), (0.0, 0.22)], 0, 0.045, 'base', 0.03, 1, lame(0.22, 0.55, 0.035), True),
                                                                Sl([(-0.68, 0.30), (0.68, 0.30), (0.68, -0.10), (0.60, -0.21), (-0.60, -0.21), (-0.68, -0.10), (0.0, 0.30), (0.0, -0.21)], 0, 0.045, 'bone', 0.03, 2, lame(-0.21, 0.30, 0.04), True),
                                                                Sl([(-0.63, -0.17), (0.63, -0.17), (0.14, -0.85), (-0.14, -0.85), (0.0, -0.17), (0.0, -0.85)], 0, 0.045, 'base', 0.03, 2, lame(-0.85, -0.17, 0.03), True)]
        + [Sl(strip((x0, -0.22), (x1, -0.78), 0.035), 0.05, 0.075, 'base', 0.2, 2) for x0, x1 in ((-0.36, -0.07), (0.0, 0.0), (0.36, 0.07))],
        vents=[], bosses=[], cups=[], rivets=[(s * 0.60, v, 0.018) for s in (-1, 1) for v in (0.26, -0.16)] + [(s * 0.50, 0.44, 0.018) for s in (-1, 1)],
        tubes=[([(0.68, -0.10), (0.14, -0.85), (-0.14, -0.85), (-0.68, -0.10)], 0.034, 0.05)],
        decals=[('haz', [(0.66, 0.02), (0.60, -0.12), (-0.60, -0.12), (-0.66, 0.02)]), ('text', 0.0, 0.14, 0.11, '07', 'mark', 0), ('text', 0.0, 0.40, 0.05, 'WALK DRIVE', 'blk', 0)])
    # the helm: a skull with a comb, and a beaked visor with a sight slit (painted)
    HOOD = [[(1.97, -0.34, 0.34), (1.97, 0.40, 0.34), (2.30, 0.34, 0.29), (2.54, 0.05, 0.17), (2.58, -0.20, 0.10), (2.40, -0.60, 0.19), (2.05, -0.66, 0.29)],
            [(2.28, 0.41, 0.035), (2.62, 0.07, 0.03), (2.66, -0.22, 0.03), (2.46, -0.70, 0.03), (2.36, -0.58, 0.035), (2.20, 0.36, 0.035)],
            [(2.00, -0.60, 0.29), (2.24, -0.62, 0.24), (2.21, -0.84, 0.04), (2.03, -0.82, 0.05), (2.30, -0.60, 0.10)]]
    HOOD1 = []
    HD = dict(side=[('band', rect(-0.80, 2.135, -0.50, 2.165), 'blk'), ('sigil', -0.02, 2.16, 0.07, 'mark')], top=[('band', rect(-0.26, 2.135, 0.26, 2.165), 'blk')])
P['Plate_1_Hood_side'] = dict(outline=rect(-0.86, 1.95, 0.44, 2.68), geo=[Sl(rect(-0.86, 1.95, 0.44, 2.68), 0, 0, 'base', 0, 0), Sl(rect(-0.86, 1.95, 0.44, 2.04), 0, 0, 'acc', 0, 0)], vents=[], bosses=[], cups=[], tubes=[], decals=HD['side'])
P['Plate_1_Hood_top'] = dict(outline=rect(-0.42, 1.95, 0.42, 2.68), geo=[Sl(rect(-0.42, 1.95, 0.42, 2.68), 0, 0, 'base', 0, 0), Sl(rect(-0.05, 1.95, 0.05, 2.68), 0, 0, 'acc', 0, 0)], vents=[], bosses=[], cups=[], tubes=[], decals=HD['top'])

# ---------------------------------------------------------------- the painter's view of the same data (the keys tex11.py reads)
def hullp(pts):
    """convex hull of 2D points, counter-clockwise: what the model's hull looks like from the front, so the paint matches it"""
    pts = sorted(set(pts))
    if len(pts) < 3: return pts
    cr = lambda o, a, b: (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0]); lo, up = [], []
    for q in pts:
        while len(lo) >= 2 and cr(lo[-2], lo[-1], q) <= 0: lo.pop()
        lo.append(q)
    for q in reversed(pts):
        while len(up) >= 2 and cr(up[-2], up[-1], q) <= 0: up.pop()
        up.append(q)
    return lo[:-1] + up[:-1]
for k, p in P.items():
    p['blocks'] = [(hullp(s['p']), s['c']) for s in p['geo'] if s['l'] <= 1]; p['panels'] = [(hullp(s['p']), s['d'][1] - s['d'][0], s['c']) for s in p['geo'] if s['l'] >= 2]
    p['vents3'] = list(p['vents']); p['bosses3'] = list(p['bosses']); p.setdefault('rivets', []); p.setdefault('bulge', None)
    p['vents'] = [v[:5] for v in p['vents']]; p['nozz'] = [(c[0], c[1], c[2]) for c in p['cups']]; p['bosses'] = [(b[0], b[1], b[2]) for b in p['bosses']] + list(p['rivets'])
    hs = [q[0] for q in p['outline']]; vs = [q[1] for q in p['outline']]; p['box'] = (min(hs) - M, min(vs) - M, max(hs) + M, max(vs) + M)
    p['size'] = (int(math.ceil((p['box'][2] - p['box'][0]) * S)), int(math.ceil((p['box'][3] - p['box'][1]) * S)))
x = y = rowh = 0
for k in sorted(P, key=lambda k: (-P[k]['size'][1], k)):
    w, h = P[k]['size']
    if x + w > ATLAS: x = 0; y += rowh; rowh = 0
    P[k]['at'] = (x, y); x += w; rowh = max(rowh, h)
assert y + rowh <= ATLAS, ('atlas full', y + rowh)
P['Plate_8_HipGuardRight'] = P['Plate_7_HipGuardLeft']
def px(k, h, v): p = P[k]; return p['at'][0] + (h - p['box'][0]) * S, p['at'][1] + (p['box'][3] - v) * S
def uv(k, h, v): a, b = px(k, h, v); return a / ATLAS, 1.0 - b / ATLAS
if __name__ == '__main__':
    for k, p in P.items(): print(k, p['size'], p['at'], len(p['geo']))
