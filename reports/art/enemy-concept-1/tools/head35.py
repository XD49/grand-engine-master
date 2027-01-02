"""SHEPHERD-35: the head cowl for reading B (canister square to the head) as a DESIGNED plate: flat slabs, hard bevels. MOCKUP on a copy of v15, nothing exported.
Runs the first part of head34.py (the canister placed square on the head), then builds:
  the mount (in Brain_Cradle): collar, a foot plate let into the nose barrel with four bolts, two brackets back to the head block, a clamp bar on the head deck
  the outer wires (Brain_Wires): five, from the top cap back under the cowl roof into the clamp bar
  the cowl (Plate_1_Hood), one hollow piece cut from a bevelled box:
    DES=1  LONG: the box runs back into the old cowl's roof; old back and side skirts kept; closed down to the foot plate; two vent slots low in the front
    DES=2  SHORT: only the weak place is covered, the black head shows behind; the front lip stops short, so the light shows UNDER the front edge
  DES=1|2 [CHECK=1] [FR=a-b,c-d] blender -b <v15 play.blend> -P head35.py -- <out dir>     -> <out dir>/optB.blend, optB.json
Canister space used below: x across, y toward the BACK of the head, z along the canister's axis (square to the head's sloped top)."""
import bpy, bmesh, sys, os, json, math
HERE = os.path.dirname(os.path.abspath(__file__)); os.environ['OPT'] = 'B'; DES = os.environ.get('DES', '2')
src = open(os.path.join(HERE, 'head34.py'), encoding='utf-8').read(); i0 = src.index("# ---- the mount and the outer wires"); i1 = src.index("info = dict(opt=OPT")
exec(compile(src[:i0], 'head34.py', 'exec'))
lp = lambda x, y, z: M @ Vector((x, y, z)); L = lambda x, h, t: Mi @ hp(x, h, t)
def solid(name, pts):
    bm = bmesh.new(); hull(bm, pts); me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); return o
box = lambda x0, x1, y0, y1, z0, z1: [Vector((x, y, z)) for x in (x0, x1) for y in (y0, y1) for z in (z0, z1)]
ZT = -0.185                                                               # top of the foot plate = where the cowl sits
# ---- the mount
o = O['Brain_Cradle']; bm = bmesh.new(); bm.from_mesh(o.data); seen = set(); drop = []
for v in bm.verts:                                                        # keep the hoops and stays, drop the old yoke
    if v in seen: continue
    isl = [v]; seen.add(v); i = 0
    while i < len(isl):
        for e in isl[i].link_edges:
            w = e.other_vert(isl[i])
            if w not in seen: seen.add(w); isl.append(w)
        i += 1
    if max(math.hypot(w.co.x, w.co.y) for w in isl) > 0.205 or max(abs(w.co.z) for w in isl) > 0.22: drop += isl
bmesh.ops.delete(bm, geom=drop, context='VERTS')
ring = lambda r, z, n=8: [Vector((r * math.cos(i * 2 * math.pi / n), r * math.sin(i * 2 * math.pi / n), z)) for i in range(n)]
hull(bm, ring(0.105, -0.150) + ring(0.135, ZT))                                                                            # collar under the base
hull(bm, [Vector((s * x, y, z)) for s in (-1, 1) for z in (ZT - 0.03, ZT) for (x, y) in ((0.17, -0.215), (0.245, -0.14), (0.245, 0.235))])   # foot plate
for sx in (-1, 1):
    for y in (-0.06, 0.16): hull(bm, [Vector((sx * 0.229 + 0.013 * math.cos(a), y + 0.013 * math.sin(a), z)) for a in (0.785, 2.356, 3.927, 5.498) for z in (ZT, ZT + 0.016)])   # bolts
    hull(bm, [Vector((sx * 0.20 + dx, y, z)) for dx in (-0.014, 0.014) for (y, z) in ((-0.11, ZT - 0.03), (0.235, ZT - 0.03), (0.235, -0.40), (0.20, -0.40))])                    # bracket
CL = (-0.37, -0.31, -0.085, -0.030)                                       # clamp bar on the head deck (head axes: h0, h1, t0, t1)
hull(bm, [L(x, h, t) for x in (-0.17, 0.17) for h in CL[:2] for t in CL[2:]])
finish(o, bm)
hd = O['Plate_1_Hood']; Mh = BD.matrix_world.inverted() @ hd.matrix_world; Mhi = Mh.inverted(); old_tris = ntris(hd); E = os.environ.get
P = dict(top=0.200, sh=0.140, w=0.21, tw=0.13, yf=-0.21, yr=0.20, th=0.030, lip=-0.07, rr=0.15, rt=0.13)
for k in list(P):
    if E('P_' + k): P[k] = float(E('P_' + k))
top, sh, w, tw, yf, yr, th, lip, rr, rt_ = (P[k] for k in ('top', 'sh', 'w', 'tw', 'yf', 'yr', 'th', 'lip', 'rr', 'rt')); bev = 0.07
# ---- the outer wires: top cap -> low under the roof -> the clamp bar
o = O['Brain_Wires']; bm = bmesh.new()
for a, x in ((30, 0.12), (60, 0.06), (90, 0.0), (120, -0.06), (150, -0.12)):
    p0 = Vector((0.07 * math.cos(math.radians(a)), 0.07 * math.sin(math.radians(a)), 0.150)); p3 = L(x, -0.335, -0.06); p1 = p0 + Vector((0, 0.03, top - th - 0.172)); p2 = Vector((x, 0.21, top - th - 0.06))
    tube(bm, [p0 * (1 - u) ** 3 + p1 * 3 * u * (1 - u) ** 2 + p2 * 3 * u * u * (1 - u) + p3 * u ** 3 for u in (0, 0.25, 0.5, 0.75, 1)], 0.008)
finish(o, bm)
# ---- the cowl: a bevelled box, hollowed, opened at the back, with its hint cut in
def shell(g, ybk, zlo):                                                   # g = how far inside the outer skin
    pts = []
    for z in (zlo, sh - g * 0.4): pts += [lp(s * x, y, z) for s in (-1, 1) for (x, y) in ((w - bev - g * 0.4, yf + g), (w - g, yf + bev + g * 0.4), (w - g, ybk))]
    pts += [lp(s * x, y, top - g) for s in (-1, 1) for (x, y) in ((tw - bev - g * 0.4, yf + 0.08 + g * 0.7), (tw - g * 0.7, yf + 0.08 + bev + g * 0.4), (tw - g * 0.7, ybk))]
    return pts
sect = lambda h, ww, t0, t1, rw, rt: [hp(s * ww, h, t) for s in (-1, 1) for t in (t0, t1)] + [hp(s * rw, h, rt) for s in (-1, 1)]
CUT = -0.40
if DES == '1':
    outer = solid('o', shell(0, yr, ZT) + sect(CUT - 0.06, 0.37, -0.07, rt_, 0.20, rr))
    cuts = [solid('i', shell(th, 0.9, -0.7) + sect(CUT - 0.30, 0.37 - th, -0.7, rt_ - th, 0.20, rr - th))]
    for z0, z1 in ((-0.095, -0.062), (-0.030, 0.003)): cuts.append(solid('v', [lp(x, y, z) for x in (-0.095, 0.095) for y in (-0.6, -0.02) for z in (z0, z1)]))       # two vent slots
else:
    outer = solid('o', shell(0, yr, ZT)); cuts = [solid('i', shell(th, 0.9, -0.7))]
    cuts.append(solid('g', [lp(x, y, z) for x in (-0.6, 0.6) for (y, z) in ((-0.6, -0.6), (-0.6, lip), (-0.07, lip), (0.24, -0.6))]))                                   # the front lip stops short: light under the edge
for c in cuts: m = outer.modifiers.new('b', 'BOOLEAN'); m.operation = 'DIFFERENCE'; m.object = c; m.solver = 'EXACT'
bpy.context.view_layer.update(); capme = bpy.data.meshes.new_from_object(outer.evaluated_get(bpy.context.evaluated_depsgraph_get()))
for c in cuts + [outer]: bpy.data.objects.remove(c)
bm = bmesh.new()
if DES == '1':                                                            # old cowl: roof cut behind the glass, side skirts stay
    bm.from_mesh(hd.data); bm.transform(Mh); seen = set(); roof = []
    for v in bm.verts:
        if v in seen: continue
        isl = [v]; seen.add(v); i = 0
        while i < len(isl):
            for e in isl[i].link_edges:
                w_ = e.other_vert(isl[i])
                if w_ not in seen: seen.add(w_); isl.append(w_)
            i += 1
        if max((w_.co - C0).dot(Tt) for w_ in isl) > -0.09: roof += isl
    rs = set(roof); geom = roof + [e for e in bm.edges if e.verts[0] in rs] + [f for f in bm.faces if f.verts[0] in rs]
    r = bmesh.ops.bisect_plane(bm, geom=geom, plane_co=hp(0, CUT, 0), plane_no=Hh, clear_outer=True)
    bmesh.ops.triangle_fill(bm, use_beauty=True, use_dissolve=False, edges=[e for e in r['geom_cut'] if isinstance(e, bmesh.types.BMEdge)])
cb = bmesh.new(); cb.from_mesh(capme); bmesh.ops.dissolve_limit(cb, angle_limit=0.01, verts=cb.verts[:], edges=cb.edges[:]); bmesh.ops.triangulate(cb, faces=cb.faces[:]); cb.to_mesh(capme); cb.free()
print('CAP tris', len(capme.polygons)); bm.from_mesh(capme); bpy.data.meshes.remove(capme); bm.transform(Mhi); finish(hd, bm)
P = dict(P, des=DES); OPT = 'B'; q = M.to_quaternion(); fc = (M.to_3x3() @ Vector((0, -1, 0)))
exec(compile(src[i1:], 'head34.py', 'exec'))
print('HEAD35', json.dumps(dict(des=DES, quat_wxyz=[round(x, 5) for x in q], euler_xyz_deg=[round(math.degrees(x), 2) for x in M.to_euler('XYZ')], facing_body=[round(x, 4) for x in fc])))
