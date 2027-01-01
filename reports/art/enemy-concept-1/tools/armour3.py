"""SHEPHERD-11, Crane v03: the ARMOUR as data. Pure Python, read by both the model (crane_rig3.py, inside Blender) and the painter (tex11.py).
Every plate is drawn flat in its own (h, v) metres: h across, v up. The model turns (h, v) into 3D; the painter turns it into pixels of one atlas.
Our own design: panels, vents, bosses, hazard bands and invented marks. Words and numbers are allowed since 2 Jan (director): a few short stencils a maintenance crew would paint, all invented (unit CR-07 of Foundry 3). Nobody's emblem or marking set."""
import math
S = 128          # pixels a metre in the armour atlas (small marks need it; the rest of the machine stays at 64)
ATLAS = 512
M = 0.04         # margin round each plate, metres
def mir(pts): return [(-h, v) for h, v in reversed(pts)]
def sym(half): return half + mir(half)
def ngon(cx, cy, r, n, a0=0.0): return [(cx + r * math.cos(a0 + i * 2 * math.pi / n), cy + r * math.sin(a0 + i * 2 * math.pi / n)) for i in range(n)]
def rect(h0, v0, h1, v1): return [(h0, v0), (h1, v0), (h1, v1), (h0, v1)]

# colour keys: base = the worn main paint, acc = dark accent panels, bone = pale panels, alt = a replaced panel in the wrong tone
# mark = marking colour (bone white), haz = hazard yellow, blk = black, red = the core warning
P = {}
# ---------------------------------------------------------------- 2 breastplate (h = across the chest, v = up the leaning body). Hides the CORE.
P['Plate_2_BodyFront'] = dict(
    outline=sym([(0.30, 1.52), (0.44, 1.44), (0.46, 1.05), (0.42, 0.62), (0.20, 0.30), (0.08, 0.19)]),
    blocks=[([(-0.42, 0.62), (0.42, 0.62), (0.20, 0.30), (0.08, 0.19), (-0.08, 0.19), (-0.20, 0.30)], 'acc')],
    panels=[([(-0.13, 1.30), (0.13, 1.30), (0.17, 0.78), (0.0, 0.44), (-0.17, 0.78)], 0.035, 'bone'),
            ([(0.20, 1.47), (0.40, 1.40), (0.42, 1.16), (0.20, 1.20)], 0.025, 'acc'), ([(-0.40, 1.40), (-0.20, 1.47), (-0.20, 1.20), (-0.42, 1.16)], 0.025, 'acc')],
    vents=[(0.22, 0.74, 0.40, 0.98, 4), (-0.40, 0.74, -0.22, 0.98, 4)],
    bosses=[(0.33, 0.55, 0.04), (-0.33, 0.55, 0.04), (0.0, 1.40, 0.05)], nozz=[],
    decals=[('tri', 0.0, 0.90, 0.20, 'red'), ('bars', 0.0, 0.66, 0.05, 'blk', 5), ('chev', 0.0, 1.13, 0.20, 0.10, 2, 'blk', -90),
            ('arrow', 0.33, 0.66, 0.05, -90, 'mark'), ('arrow', -0.33, 0.66, 0.05, -90, 'mark'), ('ticks', (-0.44, 1.38), (-0.44, 1.08), 9, 0.035, 'mark'),
            ('text', 0.31, 1.31, 0.055, 'CR-07', 'mark', 0), ('sigil', -0.31, 1.31, 0.09, 'mark'), ('text', 0.0, 1.245, 0.06, 'CORE', 'red', 0), ('band', [(-0.16, 0.345), (0.16, 0.345), (0.13, 0.30), (-0.13, 0.30)], 'haz')])
# ---------------------------------------------------------------- 3 back plate. Hides the CORE.
P['Plate_3_BodyBack'] = dict(
    outline=sym([(0.14, 1.62), (0.36, 1.52), (0.47, 1.30), (0.47, 0.20), (0.40, 0.12)]),
    blocks=[(rect(-0.47, 0.12, 0.47, 0.34), 'acc'), (rect(0.16, 0.62, 0.47, 1.00), 'alt')],
    panels=[(rect(-0.13, 0.40, 0.13, 1.52), 0.035, 'acc'), ([(0.19, 1.46), (0.40, 1.30), (0.40, 1.06), (0.19, 1.06)], 0.025, 'bone'), ([(-0.40, 1.30), (-0.19, 1.46), (-0.19, 1.06), (-0.40, 1.06)], 0.025, 'bone')],
    vents=[(-0.09, 1.16, 0.09, 1.42, 5)],
    bosses=[(0.40, 0.50, 0.04), (-0.40, 0.50, 0.04)], nozz=[(0.27, 0.48, 0.10), (-0.27, 0.48, 0.10)],
    decals=[('tri', 0.0, 0.88, 0.18, 'red'), ('chev', 0.0, 0.58, 0.18, 0.09, 2, 'haz', -90), ('text', 0.295, 1.26, 0.06, 'CR-07', 'blk', 0), ('text', 0.295, 1.16, 0.04, 'FDRY 3', 'blk', 0), ('sigil', -0.30, 1.22, 0.08, 'blk'), ('text', 0.0, 0.21, 0.07, 'HOT', 'mark', 0),
            ('ticks', (-0.45, 0.95), (-0.45, 0.65), 9, 0.035, 'mark'), ('arrow', 0.27, 0.66, 0.045, -90, 'mark'), ('arrow', -0.27, 0.66, 0.045, -90, 'mark'), ('bars', -0.30, 0.78, 0.04, 'mark', 1),
            ('band', rect(-0.47, 0.30, 0.47, 0.34), 'haz')])
# ---------------------------------------------------------------- 4, 5 flank doors (h = front to back, v = up the body). Each hides the CORE from its side.
FL = [(-0.10, 0.42), (0.30, 0.42), (0.44, 0.70), (0.44, 1.30), (0.20, 1.48), (-0.20, 1.48), (-0.36, 1.25), (-0.36, 0.65)]
def flank(top, odd, g):
    """g = -1 draws the door mirrored (h' = -h): the right door is seen from the other side, so its paint must be flipped to read true"""
    R_ = lambda h0, v0, h1, v1: rect(min(g * h0, g * h1), v0, max(g * h0, g * h1), v1); ol = FL if g > 0 else [(-h, v) for h, v in reversed(FL)]; dg = lambda d: d if g > 0 else 180 - d
    return dict(outline=ol, blocks=[(R_(-0.36, 1.27, 0.44, 1.48), top), (R_(-0.36, 0.42, 0.44, 0.57), 'acc')],
                panels=[(ngon(g * 0.04, 0.89, 0.25, 8, math.pi / 8), 0.03, 'acc')],
                vents=[(g * 0.04 - 0.18, 1.31, g * 0.04 + 0.18, 1.43, 6)], bosses=[(g * -0.26, 0.70, 0.035), (g * 0.34, 0.74, 0.035), (g * 0.34, 1.20, 0.035), (g * -0.27, 1.16, 0.035)], nozz=[],
                decals=[('tri', g * 0.04, 0.89, 0.19, 'red'), ('arrow', g * 0.04, 1.20, 0.045, -90, 'mark'), ('arrow', g * 0.04, 0.585, 0.045, 90, 'mark'), ('arrow', g * -0.27, 0.89, 0.045, dg(0), 'mark'), ('arrow', g * 0.36, 0.89, 0.045, dg(180), 'mark'),
                        ('ticks', (g * 0.10 - 0.18, 0.455), (g * 0.10 + 0.18, 0.455), 10, 0.03, 'mark'), ('text', g * 0.04, 0.515, 0.045, 'LATCH' if odd else 'NO STEP', 'mark', 0)]
                       + ([('sigil', g * 0.31, 1.37, 0.07, 'blk')] if not odd else [('chev', g * -0.27, 1.37, 0.10, 0.07, 2, 'blk', dg(0))]))
P['Plate_4_FlankRight'] = flank('alt', True, -1)          # the replaced panel: its top band came off another machine
P['Plate_5_FlankLeft'] = flank('bone', False, 1)
# ---------------------------------------------------------------- 6 shoulder guard (h, v about the shoulder pivot). Covers the ARM DRIVE: a hazard ring.
P['Plate_6_ShoulderGuard'] = dict(
    outline=ngon(0, 0, 0.675, 12), blocks=[(ngon(0, 0, 0.36, 12), 'acc')], panels=[], vents=[], bosses=[], nozz=[],
    decals=[('ring', 0.0, 0.0, 0.45, 0.62, 16), ('ticks_ring', 0.0, 0.0, 0.39, 0.42, 24, 'mark'), ('text', 0.0, 0.03, 0.27, '07', 'mark', 0), ('text', 0.0, -0.21, 0.055, 'ARM DRIVE', 'haz', 0), ('arrow', 0.0, 0.30, 0.04, -90, 'haz'),
            ('arrow', 0.30, 0.0, 0.04, 180, 'haz'), ('arrow', -0.30, 0.0, 0.04, 0, 'haz')])
# ---------------------------------------------------------------- 7 (and 8) hip guard (h, v about the hip pivot). Covers the WALK DRIVE: hazard bands on its lower edges.
P['Plate_7_HipGuardLeft'] = dict(
    outline=[(-0.55, 0.55), (0.55, 0.55), (0.68, 0.30), (0.68, -0.10), (0.14, -0.85), (-0.14, -0.85), (-0.68, -0.10), (-0.68, 0.30)],
    blocks=[(rect(-0.68, 0.38, 0.68, 0.55), 'bone')],
    panels=[([(-0.30, 0.28), (0.30, 0.28), (0.36, -0.05), (0.0, -0.50), (-0.36, -0.05)], 0.04, 'acc')],
    vents=[(-0.50, 0.08, -0.40, 0.30, 4), (0.40, 0.08, 0.50, 0.30, 4)], bosses=[(-0.46, 0.45, 0.04), (0.46, 0.45, 0.04), (0.0, -0.70, 0.04)], nozz=[],
    decals=[('haz', [(0.68, -0.10), (0.14, -0.85), (0.02, -0.74), (0.55, -0.02)]), ('haz', [(-0.14, -0.85), (-0.68, -0.10), (-0.55, -0.02), (-0.02, -0.74)]),
            ('text', -0.21, 0.04, 0.21, '0', 'mark', 0), ('text', 0.21, 0.04, 0.21, '7', 'mark', 0), ('text', 0.0, -0.24, 0.05, 'KEEP CLEAR', 'haz', 0),
            ('text', -0.18, 0.465, 0.06, 'WALK DRIVE', 'blk', 0), ('sigil', 0.30, 0.465, 0.065, 'blk'), ('ticks', (0.58, 0.30), (0.58, 0.0), 9, 0.03, 'mark')])
# ---------------------------------------------------------------- 1 hood: painted only. Two views: its sides (h = front to back) and its top (h = across).
P['Plate_1_Hood_side'] = dict(
    outline=[(-0.36, 1.97), (0.42, 1.97), (0.30, 2.30), (-0.15, 2.62), (-0.80, 2.45), (-0.62, 2.00)],
    blocks=[([(-0.80, 2.45), (-0.62, 2.00), (-0.40, 1.97), (-0.50, 2.55)], 'acc'), (rect(-0.36, 1.97, 0.42, 2.06), 'bone')], panels=[], vents=[(0.02, 2.12, 0.26, 2.22, 5)], bosses=[], nozz=[],
    decals=[('sigil', -0.18, 2.30, 0.10, 'mark'), ('text', 0.13, 2.33, 0.06, 'FOUNDRY 3', 'mark', 0), ('ticks', (-0.30, 2.015), (0.36, 2.015), 14, 0.03, 'blk'), ('chev', -0.62, 2.28, 0.10, 0.07, 2, 'haz', 180)])
P['Plate_1_Hood_top'] = dict(
    outline=rect(-0.42, 1.95, 0.42, 2.65), blocks=[(rect(-0.07, 1.95, 0.07, 2.65), 'acc'), (rect(-0.42, 1.95, 0.42, 2.03), 'bone')], panels=[], vents=[], bosses=[], nozz=[],
    decals=[('chev', 0.0, 2.40, 0.12, 0.08, 3, 'haz', 90), ('bars', 0.24, 2.18, 0.04, 'mark', 2), ('bars', -0.24, 2.18, 0.04, 'mark', 5)])
for k, p in P.items():
    hs = [q[0] for q in p['outline']]; vs = [q[1] for q in p['outline']]; p['box'] = (min(hs) - M, min(vs) - M, max(hs) + M, max(vs) + M)
    p['size'] = (int(math.ceil((p['box'][2] - p['box'][0]) * S)), int(math.ceil((p['box'][3] - p['box'][1]) * S)))
# shelf packing, tallest first: the same answer every run
x = y = rowh = 0
for k in sorted(P, key=lambda k: (-P[k]['size'][1], k)):
    w, h = P[k]['size']
    if x + w > ATLAS: x = 0; y += rowh; rowh = 0
    P[k]['at'] = (x, y); x += w; rowh = max(rowh, h)
assert y + rowh <= ATLAS, ('atlas full', y + rowh)
P['Plate_8_HipGuardRight'] = P['Plate_7_HipGuardLeft']          # the eighth plate wears the same paint
def px(k, h, v):
    """pixel place in the atlas of a point of plate k"""
    p = P[k]; return p['at'][0] + (h - p['box'][0]) * S, p['at'][1] + (p['box'][3] - v) * S
def uv(k, h, v): a, b = px(k, h, v); return a / ATLAS, 1.0 - b / ATLAS
if __name__ == '__main__':
    for k, p in P.items(): print(k, p['size'], p['at'])
