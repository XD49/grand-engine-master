"""SHEPHERD-13: the CRANE v05 = v04's body, pivots, names, tree and clip frames (crane_rig4.py, so the half-speed motion), with the ARMOUR MODELLED, two ways (env STYLE):
  STYLE=A  PH_ShepherdCrane_s0_v05_mecha    mecha hard surface: stepped blocks on a dark back layer, chamfers, real panel breaks, vent ribs, cups, hinge blocks, a cowl with a crest
  STYLE=K  PH_ShepherdCrane_s0_v05_knight   a TRIAL: the same seven plates as old plate armour (keel, lames, flutes, rolled edges, rivets, a helm)
The plate shapes are data in armour5.py; the paint comes from tex13.py (env PAINT picks the scheme the file is saved with, default K).
Run headless:  STYLE=A blender -b -P crane_rig5.py -- <fbx_out_dir> <work_dir>"""
import os, sys
HERE = os.path.dirname(os.path.abspath(__file__)); STYLE = os.environ.get('STYLE', 'A'); PAINT = os.environ.get('PAINT', 'K'); TAG = dict(A='mecha', K='knight')[STYLE]
r4 = open(os.path.join(HERE, 'crane_rig4.py'), encoding='utf-8').read(); r4 = r4[:r4.rindex('exec(compile(src')]
exec(compile(r4, 'crane_rig4_head', 'exec'))                    # gives src (crane_rig3.py with v04's motion), sub(), WARP, EV
KIT = r'''
# ================================================================== v05: the armour is BUILT from armour5's slabs. Each slab: a flat back at d0, a wall, a chamfer, a top at d1 (which may follow a keel or tilt like a lame).
def _hull2(k, pts):
    bm_ = BM[k]; vs = [bm_.verts.new(Vector(p)) for p in pts]; r = bmesh.ops.convex_hull(bm_, input=vs)
    junk = list({g for g in r.get('geom_interior', []) + r.get('geom_unused', []) if isinstance(g, bmesh.types.BMVert) and g.is_valid and not g.link_faces})
    if junk: bmesh.ops.delete(bm_, geom=junk, context='VERTS')
hull = _mark(_hull2)
DK = {'Plate_4_FlankRight': 0.85, 'Plate_6_ShoulderGuard': 1.0}; DKALL = DK_ALL_                               # the right door stays a little flatter: the arm drive turns just outside it
def _pip(poly, h, v): return all((poly[(i + 1) % len(poly)][0] - poly[i][0]) * (v - poly[i][1]) - (poly[(i + 1) % len(poly)][1] - poly[i][1]) * (h - poly[i][0]) >= -1e-6 for i in range(len(poly)))
def _dense(p, step=0.16, closed=True):
    out = []
    for i in range(len(p) if closed else len(p) - 1):
        a, b = p[i], p[(i + 1) % len(p)]; n = max(1, int(math.hypot(b[0] - a[0], b[1] - a[1]) / step + 0.5)); out += [(a[0] + (b[0] - a[0]) * j / n, a[1] + (b[1] - a[1]) * j / n) for j in range(n)]
    return out if closed else out + [p[-1]]
def _top(sp, s, h, v): return (sp['bulge'](h, v) if (s['cur'] and sp['bulge']) else 0.0) + (s['f'](h, v) if s['f'] else 0.0)
def top_at(sp, h, v): return max([s['d'][1] + _top(sp, s, h, v) for s in sp['geo'] if _pip(armour3.hullp(s['p']), h, v)] or [0.0])
def kit(nm, to3, inv, inner, outer, inset, piv, key=None):
    sp = armour3.P[key or nm]; sg = 1 if outer > inner else -1; dk = DK.get(nm, DKALL); Z = lambda d: inner + sg * dk * d; PIV[nm] = piv; mset('Armour')
    for j, s in enumerate(sp['geo']):
        d0, d1 = s['d']
        if d1 <= d0: continue
        P2 = armour3.hullp(s['p']); curved = bool((s['cur'] and sp['bulge']) or s['f']); ring = _dense(P2) if curved else P2; extra = [q for q in s['p'] if q not in P2] if curved else []
        ch = sum(q[0] for q in P2) / len(P2); cv_ = sum(q[1] for q in P2) / len(P2); k = 1 - s['i']; c = min(0.4 * (d1 - d0), 0.030); ins = lambda q: (ch + (q[0] - ch) * k, cv_ + (q[1] - cv_) * k)
        inn = [to3(h, v, Z(d0)) for h, v in P2]; n0 = len(BM[nm].faces)
        hull(nm, inn + [to3(h, v, Z(d1 - c + _top(sp, s, h, v))) for h, v in ring] + [to3(*q, Z(d1 + _top(sp, s, *q))) for q in map(ins, ring)] + [to3(h, v, Z(d1 + _top(sp, s, h, v))) for h, v in extra])
        if j == 0: back_dark(nm, n0, inn)
        o_ = (to3(ch, cv_, Z(1.0)) - to3(ch, cv_, Z(0.0))).normalized()
        for fc in list(BM[nm].faces)[n0:]:                                                       # the wall of every slab is bare steel: you see the THICKNESS of the plate, and no paint is smeared down an edge
            fc.normal_update()
            if abs(fc.normal.dot(o_)) < 0.30: fc.material_index = MI['Steel']
    for h0, v0, h1, v1, n, d0, d1 in sp['vents3']:                                               # a vent: ribs standing between the dark slots
        wide = (h1 - h0) > (v1 - v0)
        for i in range(n + 1):
            f0, f1 = max(0.0, (i - 0.22) / n), min(1.0, (i + 0.22) / n); r_ = (h0 + (h1 - h0) * f0, v0, h0 + (h1 - h0) * f1, v1) if wide else (h0, v0 + (v1 - v0) * f0, h1, v0 + (v1 - v0) * f1)
            q = [(r_[0], r_[1]), (r_[2], r_[1]), (r_[2], r_[3]), (r_[0], r_[3])]; hull(nm, [to3(h, v, Z(d0)) for h, v in q] + [to3(h, v, Z(d1)) for h, v in q])
    for h, v, r, d0, d1 in sp['cups']: cyl(nm, to3(h, v, Z(d0)), to3(h, v, Z(d1)), r, segs=8, r2=r * 0.78)      # a thruster-like cup
    for pts, r, d in sp['tubes']:                                                                 # a rolled edge
        pp = _dense(pts, 0.16, False); b3 = lambda q: to3(q[0], q[1], Z(d + (sp['bulge'](*q) if sp['bulge'] else 0.0)))
        for a_, b_ in zip(pp, pp[1:]): cyl(nm, b3(a_), b3(b_), r, segs=5)
    mset('Steel')
    for h, v, r, d0, d1 in sp['bosses3']: cyl(nm, to3(h, v, Z(d0)), to3(h, v, Z(d1)), r, segs=6)      # hard points
    for h, v, r in sp['rivets']: p_ = to3(h, v, Z(top_at(sp, h, v) + 0.004)); hull(nm, [p_ + Vector(q) * r * 1.4 for q in ((1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1))])
    mset('Armour'); INV[nm] = (key or nm, inv)
'''
KIT = KIT.replace('DK_ALL_', dict(A='1.40', K='1.25')[STYLE])
sub("import armour3\n", "import armour5 as armour3\n")
sub("NAME = 'PH_ShepherdCrane_s0_v04'", "NAME = 'PH_ShepherdCrane_s0_v05_%s'" % TAG)
sub("# 2 breastplate and 3 back plate: flat space is (h = y across, v = u up the body)", KIT + "# 2 breastplate and 3 back plate: flat space is (h = y across, v = u up the body)")
sub("hull('Plate_1_Hood', [B(u, n, s * w) for u, n, w in ((1.97, -0.36, 0.40), (1.97, 0.42, 0.40), (2.30, 0.30, 0.30), (2.62, -0.15, 0.16), (2.45, -0.80, 0.10), (2.00, -0.62, 0.34)) for s in (-1, 1)])",
    "for _h in armour3.HOOD: hull('Plate_1_Hood', [B(u, n, s * w) for u, n, w in _h for s in (-1, 1)])\nfor _h in armour3.HOOD1:\n    for s in (-1, 1): hull('Plate_1_Hood', [B(u, n, s * w) for u, n, w in _h])")
sub("top = B(u, -0.59, y)", "top = B(u, -0.79, y)")
sub("n0 = len(BM['Plate_6_ShoulderGuard'].faces); inn = ring6(0.675, yg - 0.065); hull('Plate_6_ShoulderGuard', inn + ring6(0.62, yg - 0.093) + ring6(0.38, yg - 0.103)); back_dark('Plate_6_ShoulderGuard', n0, inn)\n",
    "kit('Plate_6_ShoulderGuard', lambda h, v, dp: Vector((S[0] + h, dp, S[1] + v)), INV['Plate_6_ShoulderGuard'][1], yg - 0.065, yg - 0.10, 0, PIV['Plate_6_ShoulderGuard'])\n")
sub("for i in range(6): bolt('Plate_6_ShoulderGuard', Vector((S[0] + 0.51 * math.cos(i * math.pi / 3), yg - 0.097, S[1] + 0.51 * math.sin(i * math.pi / 3))), 0.024)\n", "")
sub("'T_Crane_Armour' + ('_B' if SCHEME == 'B' else '')", "'T_Crane_Armour_5%s_F%s'" % (STYLE, PAINT))
sub("mat('M_Crane_DrivePaint', 'T_Crane_Yellow')", "mat('M_Crane_DrivePaint', 'T_Crane_Yellow_F%s')" % PAINT)
src = src.replace("crane_rig4.json", "crane_rig5%s.json" % STYLE).replace("crane_rig4_8.json", "crane_rig5%s_8.json" % STYLE).replace("crane_piv4.json", "crane_piv5%s.json" % STYLE)
exec(compile(src, 'crane_rig3_as_v05', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'crane_rig3.py'), WARPSRC=WARP, EVSRC=EV))
