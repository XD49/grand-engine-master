# MOB-LOOK-5b (v07): his proportion is now a loose guide; mechanical joints + realism added (mech7.py). Base was v06:
# MOB-LOOK-5: add detail ON the director's own Stoker (stoker_G_director_v01.blend) without moving, scaling or reshaping
# any of his parts. Run with HIS file open; saves a COPY (never his file):
#   blender -b <his.blend> --python detail6.py -- <out.blend> [variant A..E]
# His parts keep their transforms + meshes. Changes to his objects: materials only (wear shader), and the unparented torso
# is parented to body_G keeping its world matrix (so the whole robot moves as one). His wire-grille core mock-up
# (Cylinder.005/.006) is hidden and replaced by core6 at the same centre, radius and tilt.
import bpy, sys, os, math, hashlib
from mathutils import Vector, Matrix, Euler
A = sys.argv[sys.argv.index("--") + 1:]; OUTB = A[0]; VAR = A[1] if len(A) > 1 else "A"
HERE = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v06"
exec(open(HERE + "/lib6.py", encoding="utf-8").read())
SRC = bpy.data.filepath
assert os.path.abspath(OUTB) != os.path.abspath(SRC), "never overwrite the director's file"
sc = bpy.context.scene; OB = bpy.data.objects
for o in OB: o["his"] = 1                                     # everything in his file, for the proof overlay
body, root = OB["body_G"], OB["root_G"]
torso = OB["Cube.013"]; setp(torso, body)                     # same world matrix, now moves with the robot
# ------------------------------------------------------------------ materials (wear in the shader = normal-map-able)
PAINT, IRON = (0.34, 0.345, 0.335), (0.27, 0.275, 0.28)
SEAMS = dict(h=[0.165, -0.095, -0.165], v=[-0.108, 0.108], vb=[0.0])          # torso local metres (origin z 0.505)
m_torso = mat6("m6torso", PAINT, 0.35, 0.6, seams=SEAMS, soot=(0.075, -0.06, 0.145))
m_paint = mat6("m6paint", PAINT, 0.35, 0.6)
m_iron = mat6("m6iron", IRON, 0.75, 0.48, dent=0.6)
m_head = mat6("m6head", PAINT, 0.35, 0.6, seams=dict(h=[], v=[0.0]))
m_visor = emat("m6visor", (0.03, 0.03, 0.032), 0.25, (0.55, 0.62, 0.70), 0.15)
for o in OB:
    if o.type != "MESH": continue
    nm = [m.name for m in o.data.materials]
    if o == torso: new = m_torso
    elif o.name == "Cube.001": new = m_head
    elif nm and nm[0].startswith("gpaint"): new = m_paint
    elif nm and nm[0].startswith("giron"): new = m_iron
    elif nm and nm[0] == "gvisor": new = m_visor
    else: continue
    o.data.materials.clear(); o.data.materials.append(new)
torso.data.materials.clear(); torso.data.materials.append(m_torso)
# ------------------------------------------------------------------ his core mock-up -> core6 (same centre, radius, tilt)
for n in ("Cylinder.005", "Cylinder.006"): OB[n].hide_render = True; OB[n].hide_viewport = True; OB[n]["his_core_mockup"] = 1
hc = OB["Cylinder.005"]; mw = hc.matrix_world
CC = mw.translation.copy(); AX = (mw.to_3x3() @ Vector((0, 0, 1))).normalized()   # cylinder axis = core facing
if AX.y > 0: AX = -AX
R_SOCK = max(v.co.length for v in hc.data.vertices if abs(v.co.z) < 1e-3 or True) * mw.to_3x3().col[0].length
R_SOCK = round(max(math.hypot(v.co.x, v.co.y) for v in hc.data.vertices) * mw.to_3x3().col[0].length, 4)
K = R_SOCK / 0.14
TILT = math.atan2(AX.z, -AX.y)                                 # upward tilt of the core face
CORE_ROT = (-TILT, 0, 0)
core = core6(body, CC, VAR, 1.0, K, CORE_ROT)
print("SOCKET radius", R_SOCK, "diameter cm", round(2 * R_SOCK * 100, 1), "k", round(K, 3), "tilt deg", round(math.degrees(TILT), 1), "centre", tuple(round(x, 3) for x in CC))
# socket behind the core (seen when the core is out): dark recess, contacts, latch slots
sockE = bpy.data.objects.new("socket6", None); sc.collection.objects.link(sockE); sockE.location = CC; sockE.rotation_euler = CORE_ROT; setp(sockE, body)
sk_dark = emat("m6sock", (0.035, 0.034, 0.036), 0.7)
def at(e, p): return e.matrix_world @ Vector(p)
bpy.context.view_layer.update()
fcyl(sk_dark, sockE, R_SOCK * 0.97, 0.012, at(sockE, (0, 0.004, 0)), Euler(CORE_ROT).to_matrix().to_euler() if False else (math.pi / 2 - TILT, 0, 0), 40, tag="socket")
for i in range(4): fcube(m_iron, sockE, (0.006, 0.006, 0.016), at(sockE, (-0.024 + 0.016 * i, -0.004, -0.02)), (-TILT, 0, 0), tag="socket")
# ------------------------------------------------------------------ chest collar round the socket (shrink-wrapped plate + bolts)
dg = lambda: bpy.context.evaluated_depsgraph_get()
def hit(origin, direction):
    bpy.context.view_layer.update()
    mi = torso.matrix_world.inverted(); o_ = mi @ Vector(origin); d_ = (mi.to_3x3() @ Vector(direction)).normalized()
    ok, loc, nrm, _ = torso.ray_cast(o_, d_, depsgraph=dg())
    if not ok: return None, None
    return torso.matrix_world @ loc, (torso.matrix_world.to_3x3() @ nrm).normalized()
import bmesh
bm = bmesh.new(); n = 48; ri, ro = R_SOCK + 0.002, R_SOCK + 0.017
vi = [bm.verts.new((ri * math.cos(2 * math.pi * i / n), 0, ri * math.sin(2 * math.pi * i / n))) for i in range(n)]
vo = [bm.verts.new((ro * math.cos(2 * math.pi * i / n), 0, ro * math.sin(2 * math.pi * i / n))) for i in range(n)]
for i in range(n): bm.faces.new((vi[i], vo[i], vo[(i + 1) % n], vi[(i + 1) % n]))
me = bpy.data.meshes.new("collar6"); bm.to_mesh(me); bm.free()
col = bpy.data.objects.new("collar6", me); sc.collection.objects.link(col); col.location = CC + AX * 0.03; col.rotation_euler = CORE_ROT
sw = col.modifiers.new("wrap", "SHRINKWRAP"); sw.target = torso; sw.wrap_method = "PROJECT"; sw.use_negative_direction = True; sw.use_positive_direction = True
sw.use_project_y = True; sw.wrap_mode = "ON_SURFACE"; sw.offset = 0.002
so = col.modifiers.new("thick", "SOLIDIFY"); so.thickness = 0.006; so.offset = 0.0
bv = col.modifiers.new("bev", "BEVEL"); bv.width = 0.0015; bv.segments = 1
_put(col, m_iron, body, True)
for i in range(12):                                            # bolt heads round the collar
    a = 2 * math.pi * (i + 0.5) / 12; rr = (ri + ro) / 2
    p = Matrix.Translation(CC) @ Euler(CORE_ROT).to_matrix().to_4x4() @ Vector((rr * math.cos(a), 0, rr * math.sin(a)))
    h, nr = hit(p + AX * 0.08, -AX)
    if h: b = fcyl(m_iron, body, 0.0045, 0.006, h + nr * 0.0055, nr.to_track_quat("Z", "Y").to_euler(), 6, False)
# ------------------------------------------------------------------ rivet rows along the torso seams (bake candidates)
riv = []
def rivet(p, nr, r=0.0034):
    o = fsph(m_iron, body, r, p + nr * 0.0006, 8, 4, 0.55); o.rotation_euler = nr.to_track_quat("Z", "Y").to_euler(); riv.append(o)
tz = torso.matrix_world.translation.z
for hz in SEAMS["h"]:
    z = tz + hz + 0.0075
    for i in range(30):
        a = 2 * math.pi * i / 30
        h, nr = hit((0.4 * math.cos(a), 0.4 * math.sin(a), z), (-math.cos(a), -math.sin(a), 0))
        if h is None: continue
        if hz > 0.1 and h.y < 0 and abs(h.x) < R_SOCK + 0.03 and abs(z - CC.z) < R_SOCK + 0.03: continue
        rivet(h, nr)
for vx in SEAMS["v"]:
    for side in (-1, 1):
        for j in range(12):
            z = tz - 0.08 + 0.0215 * j
            if z > tz + 0.158: break
            h, nr = hit((vx + math.copysign(0.0075, vx), side * 0.4, z), (0, -side, 0))
            if h is not None: rivet(h, nr)
for j in range(14):
    z = tz - 0.15 + 0.0215 * j
    h, nr = hit((0.0075, 0.4, z), (0, -1, 0))
    if h is not None: rivet(h, nr)
print("RIVETS", len(riv))
# ------------------------------------------------------------------ joint hardware on his joints (pins, nuts, sleeves)
def local_box(o):
    vs = [v.co for v in o.data.vertices]; mn = Vector([min(v[i] for v in vs) for i in range(3)]); mx = Vector([max(v[i] for v in vs) for i in range(3)])
    return mn, mx
def place(o, M, size):
    o.matrix_world = M @ Matrix.Diagonal((*size, 1.0))
def mk_cube(m, M, size, tag="detail", bev=0.0015):
    bpy.ops.mesh.primitive_cube_add(size=1); o = _o(); place(o, M, size)
    bpy.context.view_layer.update(); bpy.ops.object.transform_apply(location=False, rotation=False, scale=True)
    if bev: b = o.modifiers.new("b", "BEVEL"); b.width = bev; b.segments = 1
    return _put(o, m, body, False, tag)
def mk_cyl(m, M, r, d, v=12, tag="detail"):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=d); o = _o(); o.matrix_world = M
    return _put(o, m, body, True, tag)
def limb_frame(o):
    """world frame of one of his box limbs (meshes may have rotation applied): long axis from its longest edges."""
    Mw = o.matrix_world; vs = [Mw @ v.co for v in o.data.vertices]; ctr = sum(vs, Vector()) / len(vs)
    es = [(vs[e.vertices[0]], vs[e.vertices[1]]) for e in o.data.edges]
    lg = max(es, key=lambda e: (e[1] - e[0]).length); ax = (lg[1] - lg[0]).normalized()
    cr = [e for e in es if abs((e[1] - e[0]).normalized().dot(ax)) < 0.2]
    a2 = (cr[0][1] - cr[0][0]).normalized(); a3 = ax.cross(a2).normalized()
    ext = lambda a: max((v - ctr).dot(a) for v in vs) - min((v - ctr).dot(a) for v in vs)
    M = Matrix((a2, a3, ax)).transposed().to_4x4(); M.translation = ctr
    return M, (ext(a2), ext(a3), ext(ax)), ax
for n in ("Cylinder.001", "Cylinder.002", "Cylinder.003", "Cylinder.004", "Cylinder.009", "Cylinder.010"):   # pins both ends
    Mw, (e2, e3, d), _ax = limb_frame(OB[n]); r = max(e2, e3) / 2
    for sgn in (-1, 1):
        mk_cyl(m_iron, Mw @ Matrix.Translation((0, 0, sgn * (d / 2 + 0.0015))), r * 0.62, 0.003, 16)
        mk_cyl(m_iron, Mw @ Matrix.Translation((0, 0, sgn * (d / 2 + 0.0035))), r * 0.30, 0.004, 6)
for n, where in (("Cube.003", "low"), ("Cube.004", "low"), ("Cube.008", "low"), ("Cube.009", "low"),
                 ("Cube.024", "low"), ("Cube.027", "low"), ("Cube.025", "high"), ("Cube.028", "high")):   # sleeves near the joints
    M, (w2, w3, ln), ax = limb_frame(OB[n])
    ends = (-1, 1) if where == "both" else ((1,) if (ax.z > 0) == (where == "high") else (-1,))
    o_ = OB[n]; Mw_ = o_.matrix_world; vs_ = [Mw_ @ v.co for v in o_.data.vertices]
    es_ = [vs_[ed.vertices[1]] - vs_[ed.vertices[0]] for ed in o_.data.edges]
    cr_ = [d for d in es_ if abs(d.normalized().dot(ax)) < 0.35]
    e2 = cr_[0]; e3 = min(cr_, key=lambda d: abs(d.normalized().dot(e2.normalized())))   # his real cross edges (box may be sheared)
    for e in ends:
        bpy.ops.mesh.primitive_cube_add(size=1); o = _o()
        Sh = Matrix((e2 * 1.09, e3 * 1.09, ax * 0.011)).transposed().to_4x4(); o.data.transform(Sh)
        o.location = M.translation + ax * (e * (ln / 2 - 0.016)); b_ = o.modifiers.new("b", "BEVEL"); b_.width = 0.0015; b_.segments = 1
        _put(o, m_iron, body, False)
# hoses: torso back -> upper arm back, both sides (inside his outline in front and side view)
hose_m = mat6("m6hose", (0.20, 0.20, 0.205), 0.0, 0.8, dent=0.0, scratch=0.3)
for sx in (-1, 1):
    cu = bpy.data.curves.new(f"hose{sx}", "CURVE"); cu.dimensions = "3D"; cu.bevel_depth = 0.0055; cu.bevel_resolution = 2; cu.resolution_u = 10
    sp = cu.splines.new("BEZIER"); sp.bezier_points.add(1)
    pts = [(sx * 0.098, 0.055, 0.600), (sx * 0.150, 0.068, 0.548)]
    for bp_, p, hd in zip(sp.bezier_points, pts, ((sx * -0.01, -0.01, 0.03), (sx * -0.02, 0.0, 0.03))):
        bp_.co = p; bp_.handle_left = Vector(p) - Vector(hd) * 0.0 + Vector((0, 0, 0.0)); bp_.handle_right = Vector(p)
    sp.bezier_points[0].handle_right = (sx * 0.12, 0.074, 0.600); sp.bezier_points[1].handle_left = (sx * 0.14, 0.076, 0.570)
    sp.bezier_points[0].handle_left = (sx * 0.085, 0.045, 0.600); sp.bezier_points[1].handle_right = (sx * 0.155, 0.064, 0.535)
    ho = bpy.data.objects.new(f"hose6_{sx}", cu); sc.collection.objects.link(ho); ho.data.materials.append(hose_m); setp(ho, body); ho["d6"] = "detail"
    for p in pts: mk_cyl(m_iron, Matrix.Translation(p), 0.0085, 0.012, 12)          # hose ferrules
# ------------------------------------------------------------------ head: cowl with one slit visor (frame, brow, rivets)
hd = OB["Cube.001"]; sl = OB["Cube.002"]
for p_ in torso.data.polygons: p_.use_smooth = True          # shading only (his torso was flat-shaded); shape unchanged
def wbox(o):
    bb = [o.matrix_world @ Vector(c) for c in o.bound_box]; return Vector([min(v[i] for v in bb) for i in range(3)]), Vector([max(v[i] for v in bb) for i in range(3)])
def hhit(origin, direction):
    bpy.context.view_layer.update(); mi = hd.matrix_world.inverted()
    ok, loc, nrm, _ = hd.ray_cast(mi @ Vector(origin), (mi.to_3x3() @ Vector(direction)).normalized(), depsgraph=bpy.context.evaluated_depsgraph_get())
    return (hd.matrix_world @ loc, (hd.matrix_world.to_3x3() @ nrm).normalized()) if ok else (None, None)
smn_w, smx_w = wbox(sl); scw = (smn_w + smx_w) / 2; sw_, sh_ = smx_w.x - smn_w.x, smx_w.z - smn_w.z
def hood_bar(x, z, w, h, yfront):                   # a bar from the cap surface out to yfront (visor housing)
    hp, _ = hhit((x, -0.4, z), (0, 1, 0)); ys = (hp.y + 0.004) if hp else yfront + 0.006
    mk_cube(m_iron, Matrix.Translation((x, (ys + yfront) / 2, z)), (w, max(0.003, ys - yfront), h), bev=0.0008)
yf = smn_w.y - 0.002
hood_bar(scw.x, smx_w.z + 0.0035, sw_ + 0.012, 0.004, yf); hood_bar(scw.x, smn_w.z - 0.0035, sw_ + 0.012, 0.004, yf)
for sx in (-1, 1): hood_bar(scw.x + sx * (sw_ / 2 + 0.004), scw.z, 0.004, sh_ + 0.011, yf)
hood_bar(scw.x, smx_w.z + 0.012, sw_ + 0.026, 0.005, yf - 0.005)      # brow shelf over the slit
hmn, hmx = wbox(hd); hcw = (hmn + hmx) / 2
for sx in (-1, 1):
    for zz in (-0.022, -0.004):
        hp, nr = hhit((sx * 0.3, hcw.y, hcw.z + zz), (-sx, 0, 0))
        if hp: o = fsph(m_iron, body, 0.0035, hp + nr * 0.0005, 8, 4, 0.5); o.rotation_euler = nr.to_track_quat("Z", "Y").to_euler()
# ------------------------------------------------------------------ hands: knuckle pin, finger hooks, palm bolt; wrist cuffs are sleeves
for palm, fa, fb in (("Cube.005", "Cube.006", "Cube.007"), ("Cube.010", "Cube.011", "Cube.012")):
    pa = OB[palm]; a_, b_ = OB[fa], OB[fb]
    def wb(o):
        bb = [o.matrix_world @ Vector(c) for c in o.bound_box]; return Vector([min(v[i] for v in bb) for i in range(3)]), Vector([max(v[i] for v in bb) for i in range(3)])
    pmn, pmx = wb(pa); amn, amx = wb(a_); bmn, bmx = wb(b_)
    x0, x1 = min(amn.x, bmn.x) - 0.0015, max(amx.x, bmx.x) + 0.0015; zc = amx.z - 0.006; yc = (amn.y + amx.y) / 2
    mk_cyl(m_iron, Matrix.Translation(((x0 + x1) / 2, yc, zc)) @ Euler((0, math.pi / 2, 0)).to_matrix().to_4x4(), 0.0042, x1 - x0, 10)
    for fmn, fmx, inward in ((amn, amx, 1 if amn.x < bmn.x else -1), (bmn, bmx, -1 if amn.x < bmn.x else 1)):
        fx = (fmn.x + fmx.x) / 2 + inward * 0.004
        mk_cube(m_iron, Matrix.Translation((fx, (fmn.y + fmx.y) / 2, fmn.z + 0.004)), (0.006, fmx.y - fmn.y, 0.008), bev=0.001)   # tip hook
    o = fsph(m_iron, body, 0.004, Vector(((pmn.x + pmx.x) / 2, pmn.y - 0.0005, (pmn.z + pmx.z) / 2)), 8, 4, 0.5); o.rotation_euler = (math.pi / 2, 0, 0)
# ------------------------------------------------------------------ v07: wider snow feet (his 7 x 13 cm plate -> 11 x 19 cm, same centre)
FOOT_W, FOOT_L = 0.11, 0.19
for fn in ("Cube.026", "Cube.029"):
    f_ = OB[fn]; Mw = f_.matrix_world; Mi = Mw.inverted(); ws = [Mw @ v.co for v in f_.data.vertices]
    mn = Vector([min(v[i] for v in ws) for i in range(3)]); mx = Vector([max(v[i] for v in ws) for i in range(3)]); c = (mn + mx) / 2
    kx, ky = FOOT_W / (mx.x - mn.x), FOOT_L / (mx.y - mn.y)
    for v, w in zip(f_.data.vertices, ws): v.co = Mi @ Vector((c.x + (w.x - c.x) * kx, c.y + (w.y - c.y) * ky, w.z))
    f_["v07_changed"] = "foot plate widened"
bpy.context.view_layer.update()
# ------------------------------------------------------------------ feet: ankle cheeks + pin, toe lip, bolts (plates keep his outline)
for foot, shin in (("Cube.026", "Cube.025"), ("Cube.029", "Cube.028")):
    f_, s_ = OB[foot], OB[shin]
    fb = [f_.matrix_world @ Vector(c) for c in f_.bound_box]; fmn = Vector([min(v[i] for v in fb) for i in range(3)]); fmx = Vector([max(v[i] for v in fb) for i in range(3)])
    sb = [s_.matrix_world @ Vector(c) for c in s_.bound_box]; smn2 = Vector([min(v[i] for v in sb) for i in range(3)]); smx2 = Vector([max(v[i] for v in sb) for i in range(3)])
    cx, cy = (smn2.x + smx2.x) / 2, (smn2.y + smx2.y) / 2
    for x in (smn2.x + 0.0015, smx2.x - 0.0015):
        mk_cube(m_iron, Matrix.Translation((x, cy, fmx.z + 0.02)), (0.004, 0.034, 0.04), bev=0.001)
    mk_cyl(m_iron, Matrix.Translation((cx, cy, fmx.z + 0.024)) @ Euler((0, math.pi / 2, 0)).to_matrix().to_4x4(), 0.006, smx2.x - smn2.x + 0.004, 10)
    mk_cube(m_iron, Matrix.Translation(((fmn.x + fmx.x) / 2, fmn.y + 0.003, fmx.z - 0.002)), (fmx.x - fmn.x - 0.004, 0.006, 0.006), bev=0.001)
    for bx in (-1, 1):
        for by in (0.018, 0.045):
            o = fsph(m_iron, body, 0.0035, Vector(((fmn.x + fmx.x) / 2 + bx * 0.02, fmn.y + by, fmx.z)), 8, 4, 0.5)
# ------------------------------------------------------------------ smoke vent stub (tag "vent": shown with and without)
vent_m = m_iron
VB = Vector((0.03, 0.052, 0.690)); VD = Vector((0, math.sin(math.radians(14)), math.cos(math.radians(14))))
q = VD.to_track_quat("Z", "Y").to_euler()
for (r, d, off, v) in ((0.0105, 0.05, 0.025, 12), (0.0135, 0.006, 0.05, 12), (0.016, 0.003, 0.061, 12)):
    o = fcyl(vent_m, body, r, d, VB + VD * off, q, v, tag="vent")
for i in range(3): fcube(vent_m, body, (0.0025, 0.0025, 0.012), VB + VD * 0.057 + Vector((0.011 * math.cos(2.1 * i), 0.011 * math.sin(2.1 * i), 0)), q, tag="vent")   # cap stays
o = fcyl(emat("m6soot", (0.02, 0.02, 0.02), 0.9), body, 0.0075, 0.002, VB + VD * 0.0505, q, 12, tag="vent")
tip = bpy.data.objects.new("vent_tip", None); sc.collection.objects.link(tip); tip.location = VB + VD * 0.07; setp(tip, body); tip["d6"] = "vent"
exec(open("D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v07/mech7.py", encoding="utf-8").read())
# ------------------------------------------------------------------ report + save the copy
bpy.context.view_layer.update(); D = bpy.context.evaluated_depsgraph_get()
def tris(sel):
    t = 0
    for o in OB:
        if o.type in ("MESH", "CURVE") and sel(o) and not o.hide_render:
            me_ = o.evaluated_get(D).to_mesh(); me_.calc_loop_triangles(); t += len(me_.loop_triangles); o.evaluated_get(D).to_mesh_clear()
    return t
print("TRIS his", tris(lambda o: o.get("his") and not o.get("his_core_mockup")), "added", tris(lambda o: not o.get("his")),
      "of which core", tris(lambda o: o.get("d6") == "core"), "rivets", sum(1 for _ in riv) * 48)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True)
print("DETAIL SAVED", OUTB)
