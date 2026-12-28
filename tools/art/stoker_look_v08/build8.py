# MOB-LOOK-6 (stoker_look_v08): the director's Stoker reworked into a low-poly machine that could be built and could walk.
# His proportion is the guide (director 12-15: "follow the proportion loosely, make sure it is realistic"; "adjust the body
# model, add ridge and joint detail"; "detailed realistic robot design, but low poly, as low as our main character").
#   blender -b <his stoker_G_director_v01.blend> --python build8.py -- <out.blend> [L|M]
# Built in HIS units (80 cm), then the whole robot is scaled x1.25 to 1.0 m (player waist). Never saves over his file.
# Budget: Body B (stand-in player) = 7,452 tris. Rivets, weld beads, dents and scratches live in the shader (normal map).
import bpy, sys, os, math, bmesh
REPORT, DEPART = [], []
from mathutils import Vector, Matrix, Euler
A = sys.argv[sys.argv.index("--") + 1:]; OUTB = A[0]; VAR = A[1] if len(A) > 1 else "L"
HERE = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v08"
exec(open(HERE + "/lib8.py", encoding="utf-8").read())
assert os.path.abspath(OUTB) != os.path.abspath(bpy.data.filepath), "never overwrite the director's file"
SCALE = 1.25                     # 0.773 m -> 0.97 m to the cap top
CORE_R = 0.088                   # build units; x1.25 = 0.11 m radius = 22 cm core, shared with the pack
sc = bpy.context.scene; OB = bpy.data.objects
for o in OB: o["his"] = 1
body, root = OB["body_G"], OB["root_G"]
torso = OB["Cube.013"]; setp(torso, body)
PART = []                        # every added object
def tag(o, t="mech"):
    if o.get("d6") in (None, "detail"): o["d6"] = t
    PART.append(o); return o
def axis_rot(d): return Vector(d).normalized().to_track_quat("Z", "Y").to_euler()
def rod(m, par, a, b, r, v=10, t="mech"):
    a, b = Vector(a), Vector(b); return tag(fcyl(m, par, r, (b - a).length, (a + b) / 2, axis_rot(b - a), v), t)
def box_between(m, par, a, b, w, h, t="mech", up=Vector((0, 0, 1))):
    """box from a to b (w across, h the other way)."""
    a, b = Vector(a), Vector(b); d = b - a; ax = d.normalized(); u = up - ax * up.dot(ax)
    if u.length < 1e-4: u = ax.orthogonal()
    u.normalize(); v = ax.cross(u)
    bpy.ops.mesh.primitive_cube_add(size=1); o = bpy.context.object
    o.matrix_world = Matrix((v * w, u * h, ax * d.length)).transposed().to_4x4() @ Matrix.Identity(4)
    o.matrix_world.translation = (a + b) / 2; bpy.context.view_layer.update()
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    return tag(_put(o, m, par, False), t)
def wbox(o):
    bb = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return Vector([min(v[i] for v in bb) for i in range(3)]), Vector([max(v[i] for v in bb) for i in range(3)])
def wctr(o): a, b = wbox(o); return (a + b) / 2
dg = lambda: bpy.context.evaluated_depsgraph_get()
def hit(origin, direction, obj=None):
    obj = obj or torso; bpy.context.view_layer.update()
    mi = obj.matrix_world.inverted(); o_ = mi @ Vector(origin); d_ = (mi.to_3x3() @ Vector(direction)).normalized()
    ok, loc, nrm, _ = obj.ray_cast(o_, d_, depsgraph=dg())
    if not ok: return None, None
    return obj.matrix_world @ loc, (obj.matrix_world.to_3x3() @ nrm).normalized()
# ------------------------------------------------------------------ materials (all small detail in the shader)
PAINT, IRON = (0.34, 0.345, 0.335), (0.27, 0.275, 0.28)
SEAMS = dict(h=[0.165, -0.095, -0.165], v=[-0.108, 0.108], vb=[0.0])
m_torso = mat6("m6torso", PAINT, 0.35, 0.6, seams=SEAMS, soot=(0.075, -0.06, 0.145), rivets=True)
m_paint = mat6("m6paint", PAINT, 0.35, 0.6)
m_iron = mat6("m6iron", IRON, 0.75, 0.48, dent=0.6)
m_head = mat6("m6head", PAINT, 0.35, 0.6, seams=dict(h=[], v=[0.0]), rivets=True)
m_visor = emat("m6visor", (0.03, 0.03, 0.032), 0.25, (0.55, 0.62, 0.70), 0.15)
m_dark = emat("m6dark", (0.05, 0.048, 0.047), 0.7, metal=0.4)
m_hose = mat6("m6hose", (0.20, 0.20, 0.205), 0.0, 0.8, dent=0.0, scratch=0.3)
m_spring = emat("m6spring", (0.16, 0.16, 0.17), 0.4, metal=0.9)
m_wood = emat("m6wood", (0.20, 0.15, 0.10), 0.9)
m_firebox = emat("m6firebox", (0.02, 0.018, 0.017), 0.9, (1.0, 0.28, 0.05), 0.25)
for o in OB:
    if o.type != "MESH": continue
    nm = [m.name for m in o.data.materials]
    new = (m_torso if o == torso else m_head if o.name == "Cube.001" else m_paint if nm and nm[0].startswith("gpaint")
           else m_iron if nm and nm[0].startswith("giron") else m_visor if nm and nm[0] == "gvisor" else None)
    if new: o.data.materials.clear(); o.data.materials.append(new)
for p_ in torso.data.polygons: p_.use_smooth = True
# his limb boxes carry 3-segment bevels (188 tris each): collapse them to ~45 % (same outline, fewer edge loops)
for n, rt_ in (("Cube.003", .42), ("Cube.004", .42), ("Cube.008", .42), ("Cube.009", .42), ("Cube.024", .42), ("Cube.025", .42), ("Cube.027", .42), ("Cube.028", .42),
              ("Cube.005", .55), ("Cube.010", .55), ("Cube.013", .7), ("Cube.001", .75)):
    o = OB[n]; dm = o.modifiers.new("lowpoly", "DECIMATE"); dm.ratio = rt_; bpy.context.view_layer.update()
    me2 = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); o.modifiers.clear(); o.data = me2
DEPART.append(("Limbs, palms, shell", "his bevelled boxes reduced (limbs 188 -> ~80 tris, palms 108 -> ~60, shell 896 -> ~620)", "triangle budget; outline kept within a few mm"))
# ------------------------------------------------------------------ core: his wire dome -> core8 drum at the same centre and tilt, a little larger
for n in ("Cylinder.005", "Cylinder.006"): OB[n].hide_render = True; OB[n].hide_viewport = True; OB[n]["his_core_mockup"] = 1
hc = OB["Cylinder.005"]; mw = hc.matrix_world
CC = mw.translation.copy(); AX = (mw.to_3x3() @ Vector((0, 0, 1))).normalized()
if AX.y > 0: AX = -AX
R_HIS = round(max(math.hypot(v.co.x, v.co.y) for v in hc.data.vertices) * mw.to_3x3().col[0].length, 4)
TILT = math.atan2(AX.z, -AX.y); CORE_ROT = (-TILT, 0, 0); K = CORE_R / 0.14
dmn, dmx = wbox(OB["Cylinder.006"]); REPORT.append(f"his dome: socket r {R_HIS} (diam {2*R_HIS*SCALE*100:.1f} cm at 1.0 m), dome front y {dmn.y:.3f}")
DEPART.append(("Core", f"his socket {2*R_HIS*100:.1f} cm at 80 cm = {2*R_HIS*SCALE*100:.0f} cm at 1.0 m; enlarged to {2*CORE_R*SCALE*100:.0f} cm", "one drum size shared with the pack, no adapter"))
Rc = Euler(CORE_ROT).to_matrix(); u_ = Rc @ Vector((1, 0, 0)); w_ = Rc @ Vector((0, 0, 1))
# hinge: frame empty on the core's +X side (hinge axis = core up), swing empty (z rotation opens it), core under the swing
HPOS = CC + u_ * (0.158 * K)
hframe = bpy.data.objects.new("core_hinge", None); sc.collection.objects.link(hframe); hframe.location = HPOS; hframe.rotation_euler = CORE_ROT; setp(hframe, body); hframe["d6"] = "mech"
swing = bpy.data.objects.new("core_swing", None); sc.collection.objects.link(swing); swing["d6"] = "mech"
swing.parent = hframe; swing.location = (0, 0, 0)
bpy.context.view_layer.update()
core = core8(None, CC, VAR, 1.0, K, CORE_ROT); setp(core, swing)
REPORT.append(f"core centre {tuple(round(x, 3) for x in CC)}, tilt {math.degrees(TILT):.1f} deg, k {K:.3f}")
# firebox throat behind the drum (seen when the door is open): dark recess with a faint glow, plus the flue duct
sock = fcyl(m_firebox, body, CORE_R * 0.92, 0.01, CC - AX * 0.028, (math.pi / 2 - TILT, 0, 0), 20); tag(sock, "socket")
# collar round the drum (shrink-wrapped, baked rigid), low poly
bm = bmesh.new(); n = 18; ri, ro = CORE_R + 0.003, CORE_R + 0.018
vi = [bm.verts.new((ri * math.cos(2 * math.pi * i / n), 0, ri * math.sin(2 * math.pi * i / n))) for i in range(n)]
vo = [bm.verts.new((ro * math.cos(2 * math.pi * i / n), 0, ro * math.sin(2 * math.pi * i / n))) for i in range(n)]
for i in range(n): bm.faces.new((vi[i], vo[i], vo[(i + 1) % n], vi[(i + 1) % n]))
me = bpy.data.meshes.new("collar8"); bm.to_mesh(me); bm.free()
col = bpy.data.objects.new("collar8", me); sc.collection.objects.link(col); col.location = CC + AX * 0.03; col.rotation_euler = CORE_ROT
sw = col.modifiers.new("wrap", "SHRINKWRAP"); sw.target = torso; sw.wrap_method = "PROJECT"; sw.use_negative_direction = True; sw.use_positive_direction = True
sw.use_project_y = True; sw.wrap_mode = "ON_SURFACE"; sw.offset = 0.002
so = col.modifiers.new("thick", "SOLIDIFY"); so.thickness = 0.007; so.offset = 0.0
_put(col, m_iron, body, True); tag(col)
# body side of the hinge: two lugs on the collar + one long pin (the drum lifts straight off it)
for z in (-0.075, 0.075):
    p = HPOS + w_ * ((z - math.copysign(0.03, z)) * K)
    tag(fcube(m_iron, body, (0.02, 0.022, 0.012), p - AX * 0.004, CORE_ROT))
rod(m_dark, body, HPOS - w_ * (0.11 * K), HPOS + w_ * (0.105 * K), 0.0035, 6)
# latch keeper on the -X side
tag(fcube(m_iron, body, (0.012, 0.014, 0.022), CC - u_ * (0.155 * K + 0.004) - AX * 0.002, CORE_ROT))
# ------------------------------------------------------------------ surface strips: pressed ribs, spine, yoke, hip carrier (low poly)
def strip(pts, nrms, w, h, mat=None, par=None, closed=False, taper=0.7, name="rib"):
    bm = bmesh.new(); R = []; n_ = len(pts)
    for i in range(n_):
        p, nr = pts[i], nrms[i]
        a, b = pts[(i + 1) % n_] if closed else pts[min(i + 1, n_ - 1)], pts[(i - 1) % n_] if closed else pts[max(i - 1, 0)]
        t = (a - b).normalized(); bi = t.cross(nr).normalized(); p0 = p - nr * 0.002
        R.append([bm.verts.new(p0 - bi * w / 2), bm.verts.new(p0 + nr * (h + 0.002) - bi * w / 2 * taper),
                  bm.verts.new(p0 + nr * (h + 0.002) + bi * w / 2 * taper), bm.verts.new(p0 + bi * w / 2)])
    rng = range(n_) if closed else range(n_ - 1)
    for i in rng:
        a, b = R[i], R[(i + 1) % n_]
        for j in range(3): bm.faces.new((a[j], b[j], b[j + 1], a[j + 1]))
    if not closed:
        bm.faces.new(R[0][::-1]); bm.faces.new(R[-1])
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    return tag(_put(o, mat or m_iron, par or body, False))
def ring_pts(z, a0, a1, n_, r=0.5):
    P, N_ = [], []
    for i in range(n_):
        a = math.radians(a0 + (a1 - a0) * i / (n_ - 1 if a1 - a0 < 360 else n_))
        h, nr = hit((r * math.cos(a), r * math.sin(a), z), (-math.cos(a), -math.sin(a), 0))
        if h is not None: P.append(h); N_.append(nr)
    return P, N_
def line_pts(x, y_side, z0, z1, n_):
    P, N_ = [], []
    for i in range(n_):
        z = z0 + (z1 - z0) * i / (n_ - 1); h, nr = hit((x, y_side * 0.5, z), (0, -y_side, 0))
        if h is not None: P.append(h); N_.append(nr)
    return P, N_
P, N_ = ring_pts(0.41, 0, 360, 22); strip(P, N_, 0.016, 0.007, closed=True, name="belt_rib")            # pressed belt rib on the lower seam
P, N_ = line_pts(0.0, 1, 0.700, 0.330, 12); strip(P, N_, 0.034, 0.017, name="spine")                      # back spine: the frame the limbs hang from
P, N_ = ring_pts(0.655, 14, 166, 12); strip(P, N_, 0.03, 0.013, name="shoulder_yoke")                      # yoke across the back, shoulder to shoulder
P, N_ = ring_pts(0.375, 8, 172, 12); strip(P, N_, 0.026, 0.012, name="hip_carrier")                         # hip carrier round the back, hip to hip
P, N_ = line_pts(0.0, -1, 0.395, 0.315, 4); strip(P, N_, 0.022, 0.008, name="belly_keel")                  # pressed keel under the belt
for sx in (-1, 1):                                                                                          # side stiffening ribs, flange to belt
    P, N_ = [], []
    for i in range(5):
        z = 0.595 - 0.18 * i / 4; h, nr = hit((sx * 0.5, -0.035, z), (-sx, 0, 0))
        if h is not None: P.append(h); N_.append(nr)
    strip(P, N_, 0.014, 0.009, name="side_rib")
DEPART.append(("Torso shell", "belt rib, side ribs, belly keel, spine, back yoke and hip carrier added as low strips (7-17 mm proud)", "a 3 mm shell this size needs stiffening; the limbs need a frame to hang from"))
# maker's plate under the core, on the chest between collar and belt
mp, mn_ = hit((0, -0.5, 0.444), (0, 1, 0)); tag(fcube(m_iron, body, (0.052, 0.004, 0.022), mp + mn_ * 0.003, axis_rot(mn_)))
for bx in (-0.021, 0.021): tag(fcyl(m_dark, body, 0.0028, 0.003, mp + mn_ * 0.005 + Vector((bx, 0, 0)), axis_rot(mn_), 6))
tag(fcube(m_dark, body, (0.034, 0.002, 0.003), mp + mn_ * 0.0055 + Vector((0, 0, 0.004)), axis_rot(mn_)))
# lifting eyes on the shoulders of the shell (crane/winch points)
for sx in (-1, 1):
    h, nr = hit((sx * 0.085, 0.0, 1.0), (0, 0, -1))
    tag(fcube(m_iron, body, (0.018, 0.012, 0.01), h + nr * 0.004, axis_rot(nr)))
    tag(fring(m_iron, body, 0.011, 0.0028, h + nr * 0.017, (0, 0, math.pi / 2), 8, 4))
# ------------------------------------------------------------------ shoulders: through-shaft from the yoke, flange, bearing housing, cap, push rod
ARM = {-1: ("Cylinder.001", "Cube.003", "Cylinder.002", "Cube.004", "Cube.005", ("Cube.006", "Cube.007")),
       1: ("Cylinder.003", "Cube.008", "Cylinder.004", "Cube.009", "Cube.010", ("Cube.011", "Cube.012"))}
def limb_frame(o):
    Mw = o.matrix_world; vs = [Mw @ v.co for v in o.data.vertices]; ctr = sum(vs, Vector()) / len(vs)
    es = [(vs[e.vertices[0]], vs[e.vertices[1]]) for e in o.data.edges]
    lg = max(es, key=lambda e: (e[1] - e[0]).length); ax = (lg[1] - lg[0]).normalized()
    if ax.z < 0: ax = -ax
    ln = max((v - ctr).dot(ax) for v in vs) - min((v - ctr).dot(ax) for v in vs)
    return ctr, ax, ln
for sx, (sh, up, el, fo, pa, fing) in ARM.items():
    S = wctr(OB[sh]); h, nr = hit((sx * 0.4, S.y, S.z), (-sx, 0, 0))
    REPORT.append(f"shoulder {sx:+d}: gap to shell {abs(S.x) - abs(h.x):.3f}")
    fl = h - Vector((sx * 0.002, 0, 0))
    tag(fcyl(m_iron, body, 0.040, 0.007, fl + Vector((sx * 0.003, 0, 0)), (0, math.pi / 2, 0), 14))        # mounting flange (rivets in shader)
    outer = S.x + sx * 0.022
    rod(m_iron, body, (fl.x, S.y, S.z), (outer, S.y, S.z), 0.025, 12)                                       # bearing housing over the shaft
    rod(m_dark, body, (fl.x, S.y, S.z), (outer + sx * 0.008, S.y, S.z), 0.009, 6)                           # through-shaft end
    tag(fcyl(m_iron, body, 0.013, 0.007, Vector((outer + sx * 0.005, S.y, S.z)), (0, math.pi / 2, 0), 6))   # cap nut
    tag(fcube(m_iron, body, (0.012, 0.046, 0.028), Vector((S.x + sx * 0.002, S.y + 0.01, S.z - 0.03)), (0, 0, 0)))   # arm lug
    a_h, a_n = hit((sx * 0.4, 0.06, S.z - 0.07), (-sx, 0, 0))
    c, ax, ln = limb_frame(OB[up]); tgt = c + Vector((0, 0.024, 0)); anc = a_h + a_n * 0.012
    tag(fcube(m_iron, body, (0.014, 0.02, 0.024), a_h + a_n * 0.006, axis_rot(a_n)))
    d = tgt - anc; rod(m_iron, body, anc, anc + d * 0.55, 0.009, 8); rod(m_paint, body, anc + d * 0.5, tgt, 0.0055, 6)   # push-rod actuator
DEPART.append(("Shoulders", "flange + bearing housing bridge the 19-23 mm gap; cap nut 2 cm past his ball", "the arm now hangs on a shaft carried by the yoke, driven by a push rod"))
# elbows: clevis cheeks + pin; wrist: swivel collar
for sx, (sh, up, el, fo, pa, fing) in ARM.items():
    E = wctr(OB[el])
    for side in (-1, 1): tag(fcyl(m_iron, body, 0.028, 0.004, E + Vector((side * 0.0215, 0, 0)), (0, math.pi / 2, 0), 12))
    rod(m_dark, body, E - Vector((0.028, 0, 0)), E + Vector((0.028, 0, 0)), 0.005, 6)
    c, ax, ln = limb_frame(OB[fo]); endp = c - ax * ln / 2
    pmn, pmx = wbox(OB[pa]); ptop = Vector(((pmn.x + pmx.x) / 2, (pmn.y + pmx.y) / 2, pmx.z))
    rod(m_iron, body, endp + (endp - ptop).normalized() * 0.004, ptop - Vector((0, 0, 0.003)), 0.017, 10)
    tag(fring(m_iron, body, 0.018, 0.0035, ptop + Vector((0, 0, 0.002)), (0, 0, 0), 10, 3))
# ------------------------------------------------------------------ hands: three-finger gripper (two fingers + opposed thumb), pinned knuckles
# right hand (sx -1) holds a stick (fore-aft), left hand open. His two finger plates per hand are replaced.
STICK_R = 0.016
for sx, (sh, up, el, fo, pa, fing) in ARM.items():
    for f in fing: OB[f].hide_render = True; OB[f].hide_viewport = True; OB[f]["replaced"] = 1
    pmn, pmx = wbox(OB[pa]); pc = (pmn + pmx) / 2; zb = pmn.z; hw = (pmx.x - pmn.x) / 2
    REPORT.append(f"palm {sx:+d}: x {pc.x:.3f} y {pc.y:.3f} bottom z {zb:.3f} size {pmx.x-pmn.x:.3f} x {pmx.y-pmn.y:.3f}")
    holds = sx == -1
    C = Vector((pc.x, pc.y, zb - 0.026))                       # stick centre under the palm
    # knuckle block under the palm
    tag(fcube(m_iron, body, (pmx.x - pmn.x + 0.004, pmx.y - pmn.y + 0.004, 0.012), Vector((pc.x, pc.y, zb - 0.004)), (0, 0, 0)))
    for side, ys in ((1, (-0.011, 0.011)), (-1, (0.0,))):      # outer side: two fingers; inner side: thumb
        kx = pc.x + side * sx * (hw - 0.003)
        out = Vector((math.copysign(1, kx - pc.x), 0, 0))
        for yo in ys:
            K0 = Vector((kx, pc.y + yo, zb - 0.008))
            if holds:   # curl round the stick
                K1 = Vector((C.x + out.x * (STICK_R + 0.008), K0.y, C.z + 0.002)); K2 = Vector((C.x + out.x * 0.004, K0.y, C.z - STICK_R - 0.008))
            else:       # open, slightly splayed
                K1 = K0 + out * 0.012 + Vector((0, 0, -0.03)); K2 = K1 + out * 0.004 + Vector((0, 0, -0.026))
            box_between(m_iron, body, K0, K1, 0.011, 0.009, up=Vector((0, 1, 0)))
            box_between(m_iron, body, K1, K2, 0.009, 0.008, up=Vector((0, 1, 0)))
            for k_ in (K0, K1): rod(m_dark, body, k_ - Vector((0, 0.0065, 0)), k_ + Vector((0, 0.0065, 0)), 0.0042, 6)
    if holds:   # the stick: a split branch, ~4 cm thick, 56 cm long at full size
        st = rod(m_wood, body, C + Vector((0, -0.2, 0.012)), C + Vector((0, 0.25, -0.01)), STICK_R, 6, "stick")
DEPART.append(("Hands", "his two flat finger plates per hand -> two fingers + an opposed thumb, each with two pinned joints", "a gripper that can close round a stick and carry it"))
# ------------------------------------------------------------------ neck: slewing ring under his cap head
tz_top = hit((0, 0, 1.0), (0, 0, -1))[0].z
tag(fcyl(m_iron, body, 0.052, 0.013, Vector((0, 0, tz_top - 0.002)), (0, 0, 0), 16))
tag(fcyl(m_dark, body, 0.046, 0.004, Vector((0, 0, tz_top + 0.006)), (0, 0, 0), 14))
# head: visor hood (cheap bars round the slit)
hd = OB["Cube.001"]; sl = OB["Cube.002"]
smn_w, smx_w = wbox(sl); scw = (smn_w + smx_w) / 2; sw_, sh_ = smx_w.x - smn_w.x, smx_w.z - smn_w.z
def hood_bar(x, z, w, h_, yfront):
    hp, _ = hit((x, -0.4, z), (0, 1, 0), hd); ys = (hp.y + 0.004) if hp else yfront + 0.006
    tag(fcube(m_iron, body, (w, max(0.003, ys - yfront), h_), Vector((x, (ys + yfront) / 2, z)), (0, 0, 0)))
yf = smn_w.y - 0.002
hood_bar(scw.x, smx_w.z + 0.0035, sw_ + 0.012, 0.004, yf); hood_bar(scw.x, smn_w.z - 0.0035, sw_ + 0.012, 0.004, yf)
for s_ in (-1, 1): hood_bar(scw.x + s_ * (sw_ / 2 + 0.004), scw.z, 0.004, sh_ + 0.011, yf)
hood_bar(scw.x, smx_w.z + 0.012, sw_ + 0.026, 0.005, yf - 0.005)
# ------------------------------------------------------------------ hips: bracket under the shell, cheeks, bearing drum, pin
hipL, hipR = OB["hip_G_L"], OB["hip_G_R"]
LEG = {1: (hipL, "Cube.024", "Cylinder.009", "Cube.025", "Cube.026"), -1: (hipR, "Cube.027", "Cylinder.010", "Cube.028", "Cube.029")}
for sx, (hp, th, kn, sh, ft) in LEG.items():
    T = wctr(OB[th]); u, un = hit((T.x, T.y, 0.0), (0, 0, 1)); zu = u.z
    tag(fcube(m_iron, hp, (0.06, 0.04, 0.012), Vector((T.x, T.y, zu - 0.001)), (0, 0, 0)))
    for side in (-1, 1): tag(fcube(m_iron, hp, (0.006, 0.046, 0.046), Vector((T.x + side * 0.033, T.y, zu - 0.02)), (0, 0, 0)))
    rod(m_iron, hp, (T.x - 0.029, T.y, zu - 0.026), (T.x + 0.029, T.y, zu - 0.026), 0.021, 10)
    rod(m_dark, hp, (T.x - 0.04, T.y, zu - 0.026), (T.x + 0.04, T.y, zu - 0.026), 0.007, 6)
# ------------------------------------------------------------------ knees: clevis + pin round his ball, hydraulic ram behind the knee
for sx, (hp, th, kn, sh, ft) in LEG.items():
    Kc = wctr(OB[kn]); hw = OB[kn].dimensions.x / 2
    for side in (-1, 1):
        tag(fcyl(m_iron, hp, 0.026, 0.005, Kc + Vector((side * (hw + 0.003), 0, 0)), (0, math.pi / 2, 0), 12))
        tag(fcube(m_iron, hp, (0.005, 0.026, 0.05), Kc + Vector((side * (hw + 0.003), 0, 0.035)), (0, 0, 0)))
        tag(fcube(m_iron, hp, (0.005, 0.026, 0.05), Kc + Vector((side * (hw + 0.003), 0, -0.035)), (0, 0, 0)))
    rod(m_dark, hp, Kc - Vector((hw + 0.009, 0, 0)), Kc + Vector((hw + 0.009, 0, 0)), 0.006, 6)
    tmn, tmx = wbox(OB[th]); smn, smx = wbox(OB[sh])
    top = Vector((Kc.x, tmx.y + 0.014, Kc.z + 0.09)); bot = Vector((Kc.x, smx.y + 0.014, Kc.z - 0.075))
    for p_ in (top, bot):
        tag(fcube(m_iron, hp, (0.016, 0.02, 0.014), p_ - Vector((0, 0.008, 0)), (0, 0, 0)))
        rod(m_dark, hp, p_ - Vector((0.011, 0, 0)), p_ + Vector((0.011, 0, 0)), 0.004, 6)
    d = bot - top; rod(m_iron, hp, top, top + d * 0.58, 0.011, 8); rod(m_spring, hp, top + d * 0.5, bot, 0.006, 6)   # ram: barrel + polished rod
# ------------------------------------------------------------------ ankles + feet: pin, coil-spring damper, splayed sprung toes
def coil(par, a, b, R, r, turns=3, per=6):
    a, b = Vector(a), Vector(b); ax = (b - a); L_ = ax.length; ax.normalize(); u = ax.orthogonal().normalized(); w = ax.cross(u)
    pts = [a + ax * (L_ * i / (turns * per)) + (u * math.cos(2 * math.pi * i / per) + w * math.sin(2 * math.pi * i / per)) * R for i in range(turns * per + 1)]
    return tube(m_spring, par, pts, r, 4, "mech", "spring")
for sx, (hp, th, kn, sh, ft) in LEG.items():
    OB[ft].hide_render = True; OB[ft].hide_viewport = True; OB[ft]["replaced"] = 1
    fmn, fmx = wbox(OB[ft]); smn, smx = wbox(OB[sh]); cx, cy = (smn.x + smx.x) / 2, (smn.y + smx.y) / 2
    AZ_ = fmx.z + 0.024; FC = Vector(((fmn.x + fmx.x) / 2, (fmn.y + fmx.y) / 2, 0))
    REPORT.append(f"foot {sx:+d}: his plate {fmx.x-fmn.x:.3f} x {fmx.y-fmn.y:.3f}, centre {FC.x:.3f},{FC.y:.3f}")
    for x in (smn.x + 0.0015, smx.x - 0.0015): tag(fcube(m_iron, hp, (0.004, 0.034, 0.04), Vector((x, cy, AZ_ - 0.004)), (0, 0, 0)))
    rod(m_dark, hp, (smn.x - 0.004, cy, AZ_), (smx.x + 0.004, cy, AZ_), 0.006, 6)
    heel = tag(fcube(m_iron, hp, (0.08, 0.075, 0.016), Vector((cx, cy + 0.012, 0.008)), (0, 0, 0), 0.002))      # heel block under the ankle
    tag(fcube(m_iron, hp, (0.03, 0.04, 0.024), Vector((cx, cy, 0.026)), (0, 0, 0)))                                 # ankle saddle
    TOEB = Vector((cx, cy - 0.026, 0.008))                                                                          # toe hinge line
    rod(m_dark, hp, TOEB - Vector((0.042, 0, 0)), TOEB + Vector((0.042, 0, 0)), 0.006, 6)
    for ang in (-20, 0, 20):                                                                                          # three splayed toes
        a = math.radians(ang * sx); dvec = Vector((math.sin(a), -math.cos(a), 0)); base = TOEB + Vector((math.sin(a) * 0.012 + (ang / 20) * 0.018 * sx, 0, 0))
        tip = base + dvec * 0.105
        box_between(m_iron, hp, base, tip, 0.046, 0.012, up=Vector((0, 0, 1)))
        box_between(m_iron, hp, tip + Vector((0, 0, 0.002)), tip + dvec * 0.012 + Vector((0, 0, -0.002)), 0.040, 0.008, up=Vector((0, 0, 1)))   # claw lip
        coil(hp, base + dvec * 0.02 + Vector((0, 0, 0.012)), Vector((cx + math.sin(a) * 0.01, cy - 0.006, AZ_ - 0.008)), 0.0065, 0.0016, 2, 6) if ang == 0 else None
    tag(fcube(m_iron, hp, (0.05, 0.014, 0.02), Vector((cx, cy + 0.048, 0.012)), (0, 0, 0)))                          # heel spur
    coil(hp, Vector((cx, cy + 0.04, 0.02)), Vector((cx, smx.y - 0.004, AZ_ + 0.05)), 0.008, 0.0018, 2, 6)             # heel spring damper
DEPART.append(("Feet", "his 7 x 13 cm plate -> heel block + three splayed toes on a hinge pin, about 19 x 24 cm footprint at full size", "spreads the load on snow; toes flex on uneven ground"))
DEPART.append(("Knees, ankles", "ram behind each knee, spring damper behind each ankle, clevis cheeks and pins", "each joint shows what moves it and what carries it"))
# ------------------------------------------------------------------ vent = flue with a rain cap; pipe run from the firebox to the flue
VB = Vector((0.03, 0.052, 0.690)); VD = Vector((0, math.sin(math.radians(14)), math.cos(math.radians(14)))); q = VD.to_track_quat("Z", "Y").to_euler()
for (r, d, off) in ((0.0105, 0.05, 0.025), (0.0135, 0.006, 0.05)): tag(fcyl(m_iron, body, r, d, VB + VD * off, q, 10), "vent")
for i in range(3): tag(fcube(m_iron, body, (0.0025, 0.0025, 0.018), VB + VD * 0.06 + Vector((0.012 * math.cos(2.1 * i), 0.012 * math.sin(2.1 * i), 0)), q), "vent")
tag(fcyl(m_iron, body, 0.022, 0.012, VB + VD * 0.074, q, 10, r2=0.004), "vent")                                       # rain cap (cone)
tag(fcyl(emat("m6soot", (0.02, 0.02, 0.02), 0.9), body, 0.0075, 0.002, VB + VD * 0.0505, q, 8), "vent")
tip = bpy.data.objects.new("vent_tip", None); sc.collection.objects.link(tip); tip.location = VB + VD * 0.068; setp(tip, body); tip["d6"] = "vent"
pts = []
for i in range(7):
    z = 0.47 + (0.665 - 0.47) * i / 6; h, nr = hit((0.045, 0.5, z), (0, -1, 0)); pts.append(h + nr * 0.012)
pts.append(VB + Vector((0, -0.004, -0.004)))
tag(tube(m_iron, body, pts, 0.0085, 5, "vent", "flue_pipe"), "vent")
for p_ in (pts[1], pts[4]): tag(fcube(m_iron, body, (0.026, 0.01, 0.006), p_ - Vector((0, 0.004, 0)), (0, 0, 0)), "vent")   # pipe clips
DEPART.append(("Back", "flue pipe up the back into the vent, rain cap on the vent", "smoke path from the firebox; the cap keeps snow out"))
# ------------------------------------------------------------------ rear access hatch: hinged at the top, two latches at the bottom
def plate(name, w, hgt, ctr, face, thick, mat, par=None, off=0.0015, seg=3):
    bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=seg, y_segments=seg, size=0.5)
    for v in bm.verts: v.co = Vector((v.co.x * w, 0, v.co.y * hgt))
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.location = Vector(ctr) + Vector((0, face * 0.06, 0))
    sw = o.modifiers.new("wrap", "SHRINKWRAP"); sw.target = torso; sw.wrap_method = "PROJECT"; sw.use_project_y = True
    sw.use_negative_direction = True; sw.use_positive_direction = True; sw.wrap_mode = "ON_SURFACE"; sw.offset = off
    so = o.modifiers.new("thick", "SOLIDIFY"); so.thickness = thick; so.offset = 1.0 if face < 0 else -1.0
    _put(o, mat, par if par else body, True); bpy.context.view_layer.update()
    me2 = bpy.data.meshes.new_from_object(o.evaluated_get(dg())); o.modifiers.clear(); o.data = me2
    return tag(o)
for HX, HZ, HW, HH in ((-0.07, 0.55, 0.075, 0.10), (0.075, 0.44, 0.06, 0.05)):        # fan service hatch (left), ash door (right, low)
    ah, an = hit((HX, 0.5, HZ), (0, -1, 0)); plate("hatch", HW, HH, (HX, ah.y, HZ), 1, 0.004, m_paint, off=0.002)
    for bx in (-HW / 2 + 0.012, HW / 2 - 0.012):
        p, nr = hit((HX + bx, 0.5, HZ + HH / 2 - 0.004), (0, -1, 0)); tag(fcyl(m_iron, body, 0.0045, 0.016, p + nr * 0.008, (0, math.pi / 2, 0), 6))   # hinge knuckles
        p, nr = hit((HX + bx, 0.5, HZ - HH / 2 + 0.006), (0, -1, 0)); tag(fcube(m_iron, body, (0.008, 0.008, 0.014), p + nr * 0.009, axis_rot(nr)))   # latch
DEPART.append(("Back hatches", "fan service hatch and an ash door, hinged at the top, latched at the bottom", "a way in to the fan and to empty the ash"))
DEPART.append(("Firebox", "v07 belly door removed: wood now goes in through the core door (see the core mechanic)", "one feed point, the one the Lead proposed"))
# ------------------------------------------------------------------ scale to the player's waist, report, save
bpy.context.view_layer.update()
loose = [o for o in OB if o.parent is None and o not in (root, body) and o.type in ("MESH", "EMPTY", "CURVE")]
print("LOOSE", [o.name for o in loose], "body parent", body.parent.name if body.parent else None)
for o in loose:
    if o.name.startswith("REF_"): continue
    setp(o, body)
root.scale = tuple(v * SCALE for v in root.scale); bpy.context.view_layer.update()
D_ = dg(); top = 0.0
def tris(sel):
    t = 0
    for o in OB:
        if o.type in ("MESH", "CURVE") and sel(o) and not o.hide_render:
            me_ = o.evaluated_get(D_).to_mesh(); me_.calc_loop_triangles(); t += len(me_.loop_triangles); o.evaluated_get(D_).to_mesh_clear()
    return t
for o in OB:
    if o.type == "MESH" and not o.hide_render and not o.name.startswith("REF_") and o.get("d6") != "stick":
        top = max(top, max((o.matrix_world @ Vector(c)).z for c in o.bound_box))
TH = tris(lambda o: o.get("his") and not o.get("his_core_mockup") and not o.name.startswith("REF_"))
TA = tris(lambda o: not o.get("his") and o.get("d6") != "stick"); TC = tris(lambda o: o.get("d6") == "core")
print("TRIS his_kept", TH, "added", TA, "core", TC, "total", TH + TA, "stick", tris(lambda o: o.get("d6") == "stick"))
print("HEIGHT top", round(top, 3), "loose reparented", len(loose))
for r in REPORT: print("REPORT", r)
for d in DEPART: print("DEPART", " | ".join(d))
heavy = sorted(((tris(lambda o, n=o.name: o.name == n), o.name) for o in OB if o.type == "MESH" and not o.hide_render), reverse=True)[:12]
print("HEAVY", heavy)
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True)
print("SAVED", OUTB)
