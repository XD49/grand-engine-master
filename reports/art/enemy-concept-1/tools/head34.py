"""SHEPHERD-34: the canister's angle and a head cowl made to fit it. MOCKUP on a copy of v15; nothing is exported.
Three readings of "should the brain attach perpendicularly", side by side:
  OPT=A  as now: the canister stands upright when the machine stands (14 degrees off the body's up line)
  OPT=B  the canister stands SQUARE on the sloped top of the head, on the nose barrel
  OPT=C  the canister lies ALONG the head, plugged into the front face of the head block
For each: the seven canister parts keep their approved look; only the place, the angle, the mount and the outer wires change.
Plate_1_Hood gets a new front: the old cowl is cut behind the canister, and a fitted housing of plain slabs is built around the glass
(two prow walls with one narrow upright slit between them, two side walls, a roof with a ramp down to the old roof, a chin).
CHECK=1: cowl against the canister and the head block, canister against the head block, every moving part against both on every frame 402 to 1840.
  OPT=A|B|C [CHECK=1] [OLDHOOD=1] blender -b <v15 play.blend> -P head34.py -- <out dir>      -> <out dir>/opt<OPT>.blend, opt<OPT>.json
Head axes used here (in Body space): X across, H along the head toward the nose (forward and down), T square to the head's sloped top. Origin = the v15 glass middle."""
import bpy, bmesh, sys, os, json, math
from mathutils import Matrix, Vector
from mathutils.bvhtree import BVHTree
OUT = sys.argv[sys.argv.index('--') + 1]; E = os.environ.get; OPT = E('OPT', 'A'); CHECK = E('CHECK') == '1'
sc = bpy.context.scene; O = bpy.data.objects; BD = O['Body']; sc.frame_set(1200); bpy.context.view_layer.update()
PARTS = ['Brain', 'Brain_Fluid', 'Brain_Base', 'Brain_Glass', 'Brain_Cradle', 'Brain_Wires', 'Brain_WiresIn']
C0 = Vector((0.0, -2.0586, 1.4721)); Hh = Vector((0, -0.77, -0.64)).normalized(); Tt = Vector((0, Hh.z, -Hh.y)); Xx = Vector((1, 0, 0))
def hp(x, h, t): return C0 + Xx * x + Hh * h + Tt * t                      # head axes -> Body space
M0 = O['Brain_Glass'].matrix_basis.copy(); AX0 = (M0.to_3x3() @ Vector((0, 0, 1))).normalized()
def frame(centre, axis):                                                  # canister place: Z = its axis, X across, Y = Z x X
    z = axis.normalized(); y = z.cross(Xx).normalized(); m = Matrix.Identity(4)
    for i in range(3): m[i][0] = Xx[i]; m[i][1] = y[i]; m[i][2] = z[i]; m[i][3] = centre[i]
    return m
# ---- where the canister is, per option (h, t of its middle; its axis)
if OPT == 'A': M = M0.copy()
elif OPT == 'B': M = frame(hp(0, float(E('BH', '0.04')), float(E('BT', '0.03'))), Tt)
else: M = frame(hp(0, float(E('CH', '0.0')), float(E('CT', '0.06'))), Hh)
Mi = M.inverted()
for n in PARTS: O[n].matrix_basis = M.copy()
ntris = lambda o: sum(len(p.vertices) - 2 for p in o.data.polygons)
def tube(bm, pts, r, n=3):
    rings = []
    for i, p in enumerate(pts):
        d = (pts[min(i + 1, len(pts) - 1)] - pts[max(i - 1, 0)]).normalized(); a = d.cross(Vector((0.3, 0.5, 0.8))).normalized(); b = d.cross(a)
        rings.append([bm.verts.new(p + (a * math.cos(k * 2 * math.pi / n) + b * math.sin(k * 2 * math.pi / n)) * r) for k in range(n)])
    for r0, r1 in zip(rings, rings[1:]):
        for k in range(n): bm.faces.new((r0[k], r0[(k + 1) % n], r1[(k + 1) % n], r1[k]))
def hull(bm, pts):                                                        # one plain convex slab from its corner points
    hb = bmesh.new(); vs = [hb.verts.new(p) for p in pts]; r = bmesh.ops.convex_hull(hb, input=vs)
    junk = list({v for k in ('geom_interior', 'geom_unused') for v in r[k] if isinstance(v, bmesh.types.BMVert)})
    if junk: bmesh.ops.delete(hb, geom=junk, context='VERTS')
    bmesh.ops.dissolve_limit(hb, angle_limit=0.002, verts=hb.verts[:], edges=hb.edges[:])
    bmesh.ops.recalc_face_normals(hb, faces=hb.faces[:]); me = bpy.data.meshes.new('tmp'); hb.to_mesh(me); hb.free(); bm.from_mesh(me); bpy.data.meshes.remove(me)
def finish(o, bm):
    bmesh.ops.triangulate(bm, faces=[f for f in bm.faces if len(f.verts) > 4])
    for f in bm.faces: f.smooth = False; f.material_index = 0
    bm.to_mesh(o.data); bm.free(); o.data.update()
# ---- the mount and the outer wires, rebuilt for B and C (A keeps the approved ones)
if OPT != 'A':
    o = O['Brain_Cradle']; bm = bmesh.new(); bm.from_mesh(o.data); seen = set(); drop = []
    for v in bm.verts:                                                    # keep the hoops and stays (close to the glass), drop the old yoke
        if v in seen: continue
        isl = [v]; seen.add(v); i = 0
        while i < len(isl):
            for e in isl[i].link_edges:
                w = e.other_vert(isl[i])
                if w not in seen: seen.add(w); isl.append(w)
            i += 1
        if max(math.hypot(w.co.x, w.co.y) for w in isl) > 0.205 or max(abs(w.co.z) for w in isl) > 0.22: drop += isl
    print('CRADLE kept', len(bm.verts) - len(drop), 'of', len(bm.verts), 'verts'); bmesh.ops.delete(bm, geom=drop, context='VERTS')
    L = lambda x, h, t: Mi @ hp(x, h, t)                                  # head axes -> canister space
    ring = lambda r, z, n=8: [Vector((r * math.cos(i * 2 * math.pi / n), r * math.sin(i * 2 * math.pi / n), z)) for i in range(n)]
    if OPT == 'B':                                                        # a foot: collar under the base down onto the nose barrel, two struts back to the head block
        hull(bm, ring(0.105, -0.150) + ring(0.135, -0.215))
        for s in (-1, 1): hull(bm, [Vector((s * 0.10 + dx, 0.10 + dy, -0.13 + dz)) for dx in (-0.015, 0.015) for dy in (0, 0.03) for dz in (0, 0.03)] + [L(s * 0.14 + dx, -0.30 + dh, -0.085 + dt) for dx in (-0.015, 0.015) for dh in (0, 0.03) for dt in (0, 0.03)])
    else:                                                                 # a socket: collar between the base and the front face of the head block, a saddle down onto the nose barrel
        zb = (Mi @ hp(0, -0.195, 0.06)).z; hull(bm, ring(0.105, -0.150) + ring(0.14, zb))
        hull(bm, [Vector((dx, -0.125, dz)) for dx in (-0.05, 0.05) for dz in (-0.09, 0.03)] + [Vector((dx, -0.185, dz)) for dx in (-0.07, 0.07) for dz in (-0.11, 0.05)])
    finish(o, bm)
    o = O['Brain_Wires']; bm = bmesh.new(); top = 0.150
    for i, (a, x, h) in enumerate(((50, 0.13, -0.34), (90, 0.03, -0.40), (130, -0.13, -0.34), (20, 0.20, -0.30), (160, -0.20, -0.30))):   # five wires from the top cap back into the head block
        p0 = Vector((0.07 * math.cos(math.radians(a)), 0.07 * math.sin(math.radians(a)), top)); p3 = L(x, h, -0.10)
        if OPT == 'B': p1 = p0 + Vector((0, 0.02, 0.055)); p2 = Vector((p3.x, p3.y, p0.z - 0.02))
        else:                                                             # C: out of the front cap, round the upper side of the glass, back to the block
            r = 0.185; an = math.radians(90 + (a - 90) * 0.75); p1 = Vector((r * math.cos(an), r * math.sin(an), top + 0.03)); p2 = Vector((r * math.cos(an), r * math.sin(an), -0.17))
        pts = [p0 * (1 - u) ** 3 + p1 * 3 * u * (1 - u) ** 2 + p2 * 3 * u * u * (1 - u) + p3 * u ** 3 for u in (0, 0.25, 0.5, 0.75, 1)]; tube(bm, pts, 0.008)
    finish(o, bm)
# ---- the cowl: the old one keeps its back and its side skirts; in front a fitted cap is built round the glass
hd = O['Plate_1_Hood']; Mh = BD.matrix_world.inverted() @ hd.matrix_world; Mhi = Mh.inverted(); old_tris = ntris(hd)
P = dict(A=dict(ro=0.214, z0=-0.19, z1=0.18, sl0=-0.09, sl1=0.07, cut=-0.62), B=dict(ro=0.214, z0=-0.19, z1=0.18, sl0=-0.02, sl1=0.14), C=dict(ro=0.214, z0=-0.19, z1=0.18, sl0=0.0, sl1=0.0))[OPT]
for k in list(P):
    if E('P_' + k): P[k] = float(E('P_' + k))
def solid(name, pts):
    bm = bmesh.new(); hull(bm, pts); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); return o
if E('OLDHOOD') != '1':
    TH = 0.034; CUT = P.get('cut', -0.40); ro, z0, z1 = P['ro'], P['z0'], P['z1']
    cap = lambda r, z, n=8: [M @ Vector((r * math.cos((i + 0.5) * 2 * math.pi / n), r * math.sin((i + 0.5) * 2 * math.pi / n), z)) for i in range(n)]
    sect = lambda h, w, t0, t1, rw, rt: [hp(s * w, h, t) for s in (-1, 1) for t in (t0, t1)] + [hp(s * rw, h, rt) for s in (-1, 1)]
    outer = solid('cowl_outer', cap(ro, z0) + cap(ro, z1) + cap(ro - 0.075, z1 + 0.05) + sect(CUT - 0.06, 0.37, -0.07, 0.13, 0.20, 0.15))
    ri = ro - TH; far = [M.translation + Hh * h + Xx * x + Tt * -0.7 for h in (-0.8, 0.12) for x in (-0.16, 0.16)]
    inner = solid('cowl_inner', cap(ri, z0 - 0.02) + cap(ri, z1 - TH) + cap(ri - 0.075, z1 + 0.05 - TH) + sect(CUT - 0.30, 0.37 - TH, -0.7, 0.13 - TH, 0.20, 0.18 - TH) + far)
    cuts = [inner]
    if OPT == 'C':                                                        # the cap's own end is the window: a small eight-sided port in the nose, on the glass's axis
        cuts.append(solid('cowl_slit', [M @ Vector((0.045 * math.cos(i * math.pi / 4), 0.045 * math.sin(i * math.pi / 4), z)) for i in range(8) for z in (0.05, 0.6)]))
    else:                                                                 # one narrow upright slit in the front of the cap, at the height of the brain
        cuts.append(solid('cowl_slit', [M.translation + Xx * x + Hh * h + (M.to_3x3() @ Vector((0, 0, 1))) * z for x in (-0.014, 0.014) for h in (0.02, 0.6) for z in (P['sl0'], P['sl1'])]))
    for c in cuts: m = outer.modifiers.new('b', 'BOOLEAN'); m.operation = 'DIFFERENCE'; m.object = c; m.solver = 'EXACT'
    bpy.context.view_layer.update(); capme = bpy.data.meshes.new_from_object(outer.evaluated_get(bpy.context.evaluated_depsgraph_get()))
    for c in cuts + [outer]: bpy.data.objects.remove(c)
    bm = bmesh.new(); bm.from_mesh(hd.data); bm.transform(Mh); seen = set(); roof = []; bt0 = None
    for v in bm.verts:                                                    # old cowl: the roof pieces are cut behind the glass, the side skirts stay
        if v in seen: continue
        isl = [v]; seen.add(v); i = 0
        while i < len(isl):
            for e in isl[i].link_edges:
                w = e.other_vert(isl[i])
                if w not in seen: seen.add(w); isl.append(w)
            i += 1
        if max((w.co - C0).dot(Tt) for w in isl) > -0.09: roof += isl
    print('OLD COWL roof verts', len(roof), 'of', len(bm.verts)); rs = set(roof); geom = roof + [e for e in bm.edges if e.verts[0] in rs] + [f for f in bm.faces if f.verts[0] in rs]
    r = bmesh.ops.bisect_plane(bm, geom=geom, plane_co=hp(0, CUT, 0), plane_no=Hh, clear_outer=True)
    ce = [e for e in r['geom_cut'] if isinstance(e, bmesh.types.BMEdge)]; bmesh.ops.triangle_fill(bm, use_beauty=True, use_dissolve=False, edges=ce)
    cb = bmesh.new(); cb.from_mesh(capme); bmesh.ops.dissolve_limit(cb, angle_limit=0.01, verts=cb.verts[:], edges=cb.edges[:]); bmesh.ops.triangulate(cb, faces=cb.faces[:]); cb.to_mesh(capme); cb.free()
    info_cap = len(capme.polygons); bm.from_mesh(capme); bpy.data.meshes.remove(capme); bm.transform(Mhi); finish(hd, bm); print('CAP tris', info_cap)
info = dict(opt=OPT, params={k: v for k, v in P.items()}, centre_body=[round(x, 4) for x in M.translation], axis_body=[round(x, 4) for x in (M.to_3x3() @ Vector((0, 0, 1)))],
            axis_vs_body_up_deg=round(math.degrees(math.acos(max(-1, min(1, (M.to_3x3() @ Vector((0, 0, 1))).z)))), 1), moved_m=round((M.translation - M0.translation).length, 3),
            hood_tris=ntris(hd), hood_tris_old=old_tris, part_tris={n: ntris(O[n]) for n in PARTS})
def kids(o): return [o] + [k for c in o.children for k in kids(c)]
OBJS = kids(O['Crane']); info['tris'] = sum(ntris(o) for o in OBJS if o.type == 'MESH')
for f in (790, 712, 486):                                                 # how far the canister's axis is from straight up, in the poses
    sc.frame_set(f); bpy.context.view_layer.update(); ax = (BD.matrix_world @ M).to_3x3() @ Vector((0, 0, 1)); info['tilt_f%d' % f] = round(math.degrees(math.acos(max(-1, min(1, ax.normalized().z)))), 1); info['world_f%d' % f] = [round(x, 3) for x in (BD.matrix_world @ M).translation]
print('HEAD34', json.dumps(info))
if CHECK:
    tree = lambda o, mw: BVHTree.FromPolygons([mw @ v.co for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons])
    def gapd(oa, ma, ta, ob, mb, tb_): return min(min(tb_.find_nearest(ma @ v.co)[3] for v in oa.data.vertices), min(ta.find_nearest(mb @ v.co)[3] for v in ob.data.vertices))
    bt = {n: tree(O[n], M) for n in PARTS}; ht = tree(hd, Mh); cg = O['Cage']; sc.frame_set(1200); bpy.context.view_layer.update(); Mc = BD.matrix_world.inverted() @ cg.matrix_world; ct = tree(cg, Mc)
    info['hood_x_brain'] = {n: len(ht.overlap(bt[n])) for n in PARTS}; info['hood_gap_brain'] = {n: round(gapd(hd, Mh, ht, O[n], M, bt[n]), 4) for n in PARTS}
    info['hood_x_cage'] = len(ht.overlap(ct)); info['cage_x_brain'] = {n: len(ct.overlap(bt[n])) for n in PARTS}
    others = [o for o in OBJS if o.type == 'MESH' and o.name not in PARTS and o is not hd and o is not cg]; SAMP = (402, 486, 640, 712, 811, 956, 1160, 1250, 1412, 1570, 1640, 1760); rel = {}
    for f in SAMP:
        sc.frame_set(f); bpy.context.view_layer.update(); bi = BD.matrix_world.inverted()
        for o in others: rel.setdefault(o.name, []).append(bi @ o.matrix_world)
    same = lambda ms: all(max(abs(a - b) for ra, rb in zip(m, ms[0]) for a, b in zip(ra, rb)) < 1e-5 for m in ms)
    static = [o for o in others if same(rel[o.name])]; moving = [o for o in others if o not in static]
    info['static_x'] = {o.name: [n for n in PARTS if tree(o, rel[o.name][0]).overlap(bt[n])] + (['Plate_1_Hood'] if tree(o, rel[o.name][0]).overlap(ht) else []) for o in static}
    info['static_x'] = {k: v for k, v in info['static_x'].items() if v}
    NEAR = ('Neck_1', 'Neck_2', 'Neck_3', 'Lamp_Yoke', 'Lamp_Head', 'Forearm', 'UpperArm', 'Staff'); hits = {}; gap = {}
    FR = [f for a_ in E('FR', '402-1840').split(',') for f in range(int(a_.split('-')[0]), int(a_.split('-')[1]) + 1)]
    for f in FR:
        sc.frame_set(f); bpy.context.view_layer.update(); bi = BD.matrix_world.inverted(); ph = 'walk' if f <= 570 else 'fight' if f <= 1200 else 'neck clips'
        for o in moving:
            mw = bi @ o.matrix_world; t = tree(o, mw)
            for n in PARTS:
                if t.overlap(bt[n]): hits.setdefault('%s x %s' % (o.name, n), []).append(f)
            if t.overlap(ht): hits.setdefault('%s x Plate_1_Hood' % o.name, []).append(f)
            if o.name in NEAR:
                d = min(gapd(o, mw, t, O['Brain_Glass'], M, bt['Brain_Glass']), gapd(o, mw, t, O['Brain_Cradle'], M, bt['Brain_Cradle'])); k = '%s to canister, %s' % (o.name, ph)
                if d < gap.get(k, (9, 0))[0]: gap[k] = (round(d, 3), f)
                d = gapd(o, mw, t, hd, Mh, ht); k = '%s to cowl, %s' % (o.name, ph)
                if d < gap.get(k, (9, 0))[0]: gap[k] = (round(d, 3), f)
    info['moving_clash'] = {k: (len(v), v[0], v[-1]) for k, v in sorted(hits.items())}; info['gap'] = dict(sorted(gap.items()))
    for k in ('hood_x_brain', 'hood_gap_brain', 'hood_x_cage', 'cage_x_brain', 'static_x', 'moving_clash', 'gap'): print('CHK', k, info[k])
json.dump(info, open(os.path.join(OUT, 'opt%s%s.json' % (OPT, '_old' if E('OLDHOOD') == '1' else '')), 'w'), indent=1)
sc.frame_set(0); bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, 'opt%s.blend' % OPT), copy=True); print('SAVED opt' + OPT, info['tris'], 'tris, cowl', info['hood_tris'])
