# MOB-LOOK-7 v10b (SOCK=1, Lead 12-15: real recessed core socket, ~60 tris) on the v10 base (stoker_look_v10): v08b + the flue pipe run back (FLUE=1, Lead 12-15) + optional longer shin (SHIN=0.3 -> +30%).
# was MOB-LOOK-6b v08b (stoker_look_v08b): the v09 rig build plus the Lead's v08b brief and the director's 12-15 answers:
#   shoulder = his drum sunk into a socket in the shell (no flange/gearbox/housing stack), hip = sunk socket with a lip,
#   feet = one plain wide sprung plate (toes removed, director), grille L, swing-open drum (director: now the design),
#   arms 20% thicker (Lead note), back tidied (TIDY=1: no straps, no flue pipe run, one latch per hatch; TIDY=0 = v09 back).
# was MOB-LOOK-6b (stoker_look_v09): v08 rebuilt rig-ready: one rigid part per moving piece, tagged o['part'] for rig9.py.
# Changes from v08: hip = slewing ring (yaw) + pin (pitch), no shelf; shoulder push rods and knee rams -> rotary drive
# housings on the pins (full range, no followers); ankle = pin (pitch) + saddle pin (roll); toe torsion spring on the toe pin.
# was MOB-LOOK-6 (stoker_look_v08): the director's Stoker reworked into a low-poly machine that could be built and could walk.
# His proportion is the guide (director 12-15: "follow the proportion loosely, make sure it is realistic"; "adjust the body
# model, add ridge and joint detail"; "detailed realistic robot design, but low poly, as low as our main character").
#   blender -b <his stoker_G_director_v01.blend> --python build8.py -- <out.blend> [L|M]
# Built in HIS units (80 cm), then the whole robot is scaled x1.25 to 1.0 m (player waist). Never saves over his file.
# Budget: Body B (stand-in player) = 7,452 tris. Rivets, weld beads, dents and scratches live in the shader (normal map).
import bpy, sys, os, math, bmesh
REPORT, DEPART = [], []
from mathutils import Vector, Matrix, Euler
A = sys.argv[sys.argv.index("--") + 1:]; OUTB = A[0]; VAR = A[1] if len(A) > 1 else "L"; TIDY = int(A[2]) if len(A) > 2 else 1; NOUP = int(A[3]) if len(A) > 3 else 0; FLUE = int(A[4]) if len(A) > 4 else 1; SHIN = float(A[5]) if len(A) > 5 else 0.0; SOCK = int(A[6]) if len(A) > 6 else 1
HERE = "D:/Game Dev/Dopamine Factory/tools/art/stoker_look_v10"
exec(open(HERE + "/lib10.py", encoding="utf-8").read())
CUR = "torso"; PIV = {}          # part tag for every new object; PIV[part] = (parent, pivot, axis, frame_z, kind)
_put0 = _put
def _put(o, m, par, smooth=False, tag="detail"):
    r = _put0(o, m, par, smooth, tag)
    if "part" not in o: o["part"] = CUR
    return r
def piv(part, parent, p, axis, kind="hinge", frame=None): PIV[part] = (parent, Vector(p), Vector(axis).normalized(), frame, kind)
assert os.path.abspath(OUTB) != os.path.abspath(bpy.data.filepath), "never overwrite the director's file"
SCALE = 1.25                     # 0.773 m -> 0.97 m to the cap top
CORE_R = 0.088                   # build units; x1.25 = 0.11 m radius = 22 cm core, shared with the pack
sc = bpy.context.scene; OB = bpy.data.objects
for o in OB: o["his"] = 1
body, root = OB["body_G"], OB["root_G"]
torso = OB["Cube.013"]; setp(torso, body)
HISPART = {"Cube.013": "torso", "Cube.001": "head", "Cube.002": "head", "Cube": "head",
           "Cylinder.001": "upper_arm_R", "Cube.003": "upper_arm_R", "Cylinder.002": "forearm_R", "Cube.004": "forearm_R", "Cube.005": "hand_R",
           "Cylinder.003": "upper_arm_L", "Cube.008": "upper_arm_L", "Cylinder.004": "forearm_L", "Cube.009": "forearm_L", "Cube.010": "hand_L",
           "Cube.024": "thigh_L", "Cylinder.009": "shin_L", "Cube.025": "shin_L", "Cube.027": "thigh_R", "Cylinder.010": "shin_R", "Cube.028": "shin_R"}
for n_, p_ in HISPART.items(): OB[n_]["part"] = p_
LR = {1: "L", -1: "R"}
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
# joint surgery on his boxes: cut a limb end back to a plane, or pull its corners inside a radius round the joint axis
def own(o):
    if o.data.users > 1: o.data = o.data.copy()
def clip_plane(o, P0, n):
    own(o); M = o.matrix_world; Mi = M.inverted(); n = Vector(n).normalized(); P0 = Vector(P0)
    for v in o.data.vertices:
        w = M @ v.co; d = (w - P0).dot(n)
        if d < 0: v.co = Mi @ (w - n * d)
def clamp_rad(o, C, ax, rmax, sel):
    own(o); M = o.matrix_world; Mi = M.inverted(); ax = Vector(ax).normalized(); C = Vector(C)
    for v in o.data.vertices:
        w = M @ v.co
        if not sel(w): continue
        d = w - C; a = ax * d.dot(ax); r = d - a
        if r.length > rmax: v.co = Mi @ (C + a + r.normalized() * rmax)
XV = Vector((1, 0, 0))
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
CUR = "core_drum"; core = core8(None, CC, VAR, 1.0, K, CORE_ROT); setp(core, swing); CUR = "torso"
piv("core_drum", "torso", HPOS, w_, "hinge", (u_, w_))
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
if not TIDY:
    P, N_ = line_pts(0.0, 1, 0.650, 0.330, 11); strip(P, N_, 0.034, 0.017, name="spine")                  # back spine: the frame the limbs hang from
    P, N_ = ring_pts(0.655, 14, 166, 12); strip(P, N_, 0.03, 0.013, name="shoulder_yoke")                  # yoke across the back, shoulder to shoulder
    P, N_ = ring_pts(0.375, 8, 172, 12); strip(P, N_, 0.026, 0.012, name="hip_carrier")                     # hip carrier round the back, hip to hip
else: DEPART.append(("Back (tidy)", "spine, yoke and hip-carrier straps removed: the shell is the frame (monocoque)", "the Lead's note: flat straps read stuck on"))
P, N_ = line_pts(0.0, -1, 0.395, 0.315, 4); strip(P, N_, 0.022, 0.008, name="belly_keel")                  # pressed keel under the belt
# (v08 side ribs removed: they stood proud into the arm's swing)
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
    S = wctr(OB[sh]); h, nr = hit((sx * 0.4, S.y, S.z), (-sx, 0, 0)); side = LR[sx]
    REPORT.append(f"shoulder {sx:+d}: gap to shell {abs(S.x) - abs(h.x):.3f}")
    fl = h - Vector((sx * 0.002, 0, 0)); outer = S.x + sx * 0.022
    for nm_ in ((fo,) if NOUP else (up, fo)):                                                                                     # Lead: arms read thin -> thicker, outward mostly, same length
        o_ = OB[nm_]; own(o_); c0, a0, _ = limb_frame(o_); M_ = o_.matrix_world; Mi_ = M_.inverted()
        for v in o_.data.vertices:
            w_ = M_ @ v.co; d_ = w_ - c0; al = a0 * d_.dot(a0); r0 = d_ - al
            fa = 1.12 if r0.x * sx > 0 else 1.0; rr = Vector((r0.x * (1.3 if r0.x * sx > 0 else 1.0), r0.y * fa, r0.z * fa))                     # grows outward + a little fore-aft; inner face stays clear of the shell
            v.co = Mi_ @ (c0 + al + rr)
    sm, sM = wbox(OB[sh]); dr_ = (sM.z - sm.z) / 2; din = sm.x if sx > 0 else sM.x                          # his shoulder drum: radius, inner face
    wx = max(abs(hit((sx * 0.4, S.y + dy_, S.z + dz_), (-sx, 0, 0))[0].x) for dz_ in (-0.2, -0.15, -0.1, -0.05, 0.0) for dy_ in (-0.04, 0.0, 0.04))
    clip_plane(OB[up], Vector((sx * (wx + 0.004), 0, 0)), Vector((sx, 0, 0)))                                   # v08b: inner face 4 mm clear of the widest shell it swings past
    cu_, axu_, _ = limb_frame(OB[up]); clip_plane(OB[up], S, -axu_); clamp_rad(OB[up], S, XV, 0.028, lambda w, S=S, a=axu_: (w - S).dot(a) > -0.012)
    CUR = "torso"                                                                                           # v08b: socket sunk in the shell, his drum is the bearing
    gx = din - sx * 0.0005
    rod(m_dark, body, (h.x - sx * 0.008, S.y, S.z), (gx, S.y, S.z), dr_ - 0.001, 12)                         # dark socket throat: the drum runs into the shell
    tag(fcyl(m_iron, body, dr_ + 0.012, 0.004, Vector((h.x + sx * 0.0005, S.y, S.z)), (0, math.pi / 2, 0), 14))   # socket collar, flush on the shell
    tag(fring(m_iron, body, dr_ + 0.0045, 0.0032, Vector((din + sx * 0.002, S.y, S.z)), (0, math.pi / 2, 0), 14, 4))  # socket lip round the drum
    CUR = "upper_arm_" + side
    tag(fcyl(m_dark, body, 0.012, 0.004, Vector((S.x + sx * ((sM.x - sm.x) / 2 + 0.001), S.y, S.z)), (0, math.pi / 2, 0), 8))   # axle end on the drum face
    tag(fcube(m_iron, body, (0.012, 0.046, 0.028), Vector((S.x + sx * 0.009, S.y + 0.01, S.z - 0.03)), (0, 0, 0)))   # arm lug (v08b: 7 mm further out, clears the shell on the swing)
    piv("upper_arm_" + side, "torso", S, (1, 0, 0))
    CUR = "torso"
DEPART.append(("Shoulders", "his drum runs in a socket sunk in the shell: dark throat, flush collar, lip; only a flat axle end outside (v09 flange/gearbox/housing/cap stack removed)", "his drum is the bearing; the knob is gone"))
DEPART.append(("Arms", "upper arm and forearm boxes about 20% thicker (30% outward, 12% fore-aft, inner face kept clear of the shell), same length", "the Lead's note: thin for a machine that hauls wood"))
# elbows: clevis cheeks + pin; wrist: swivel collar
for sx, (sh, up, el, fo, pa, fing) in ARM.items():
    E = wctr(OB[el]); sd = LR[sx]; CUR = "upper_arm_" + sd
    c, ax, ln = limb_frame(OB[fo]); endp = c - ax * ln / 2
    pmn, pmx = wbox(OB[pa]); dz = (endp.z - 0.016) - pmx.z                      # his palm sat 2 cm inside the forearm: drop the hand below it
    if dz < 0: OB[pa].location.z += dz; bpy.context.view_layer.update(); REPORT.append(f"hand {sx:+d} lowered {-dz*SCALE*100:.1f} cm to clear the wrist")
    pmn, pmx = wbox(OB[pa]); ptop = Vector(((pmn.x + pmx.x) / 2, (pmn.y + pmx.y) / 2, pmx.z)); wd = (ptop - endp).normalized()
    cu_, axu_, _ = limb_frame(OB[up]); clip_plane(OB[up], E + axu_ * 0.045, axu_)                      # upper arm ends above the elbow: fork
    clip_plane(OB[fo], E, -ax); clamp_rad(OB[fo], E, XV, 0.024, lambda w, E=E, a=ax: (w - E).dot(a) > -0.01)   # forearm tongue inside the ball
    clamp_rad(OB[fo], ptop, wd, 0.016, lambda w, p=endp, a=ax: (w - p).dot(a) < 0.02)                  # forearm tapers into the wrist collar
    fxs = [(OB[fo].matrix_world @ v.co).x for v in OB[fo].data.vertices]; bxs = [(OB[el].matrix_world @ v.co).x for v in OB[el].data.vertices]
    xin, xout = min(fxs + bxs) - 0.0035, max(fxs + bxs) + 0.0035                                       # fork cheeks clear the forearm and its ball
    for x_ in (xin, xout):
        e_ = Vector((x_, E.y, E.z)); box_between(m_iron, body, e_, e_ + axu_ * 0.054, 0.026, 0.004, up=XV)   # fork plates
        tag(fcyl(m_iron, body, 0.028, 0.004, e_, (0, math.pi / 2, 0), 12))
    rod(m_dark, body, Vector((xin - 0.006, E.y, E.z)), Vector((xout + 0.006, E.y, E.z)), 0.005, 6)
    CUR = "forearm_" + sd; piv(CUR, "upper_arm_" + sd, E, (1, 0, 0))
    clip_plane(OB[pa], ptop, wd)                                                                         # palm top square to the swivel axis
    rod(m_iron, body, endp - wd * 0.004, ptop - wd * 0.0015, 0.017, 10)
    CUR = "hand_" + sd; wx = Vector((1, 0, 0)) - wd * wd.x
    piv(CUR, "forearm_" + sd, ptop, wd, "swivel", (wx.normalized(), wd))
    tag(fring(m_iron, body, 0.0215, 0.0032, ptop - wd * 0.003, axis_rot(wd), 10, 3))
    CUR = "torso"
# ------------------------------------------------------------------ hands: three-finger gripper (two fingers + opposed thumb), pinned knuckles
# left hand (sx +1) holds a stick (fore-aft, it feeds the core on its left), right hand open. His two finger plates per hand are replaced.
STICK_R = 0.016
for sx, (sh, up, el, fo, pa, fing) in ARM.items():
    for f in fing: OB[f].hide_render = True; OB[f].hide_viewport = True; OB[f]["replaced"] = 1
    pmn, pmx = wbox(OB[pa]); pc = (pmn + pmx) / 2; zb = pmn.z; hw = (pmx.x - pmn.x) / 2
    REPORT.append(f"palm {sx:+d}: x {pc.x:.3f} y {pc.y:.3f} bottom z {zb:.3f} size {pmx.x-pmn.x:.3f} x {pmx.y-pmn.y:.3f}")
    holds = sx == 1; sd = LR[sx]; CUR = "hand_" + sd
    C = Vector((pc.x, pc.y, zb - 0.026))                       # stick centre under the palm
    # knuckle block under the palm
    tag(fcube(m_iron, body, (pmx.x - pmn.x + 0.004, pmx.y - pmn.y + 0.004, 0.012), Vector((pc.x, pc.y, zb - 0.004)), (0, 0, 0)))
    for side, ys in ((1, (-0.011, 0.011)), (-1, (0.0,))):      # outer side: two fingers; inner side: thumb
        kx = pc.x + side * sx * (hw - 0.003)
        out = Vector((math.copysign(1, kx - pc.x), 0, 0))
        for yo in ys:
            K0 = Vector((kx, pc.y + yo, zb - 0.008)); fn = "thumb" if side < 0 else ("finger_a" if yo < 0 else "finger_b")
            if holds:   # curl round the stick
                K1 = Vector((C.x + out.x * (STICK_R + 0.008), K0.y, C.z + 0.002)); K2 = Vector((C.x + out.x * 0.004, K0.y, C.z - STICK_R - 0.008))
            else:       # open, slightly splayed
                K1 = K0 + out * 0.012 + Vector((0, 0, -0.03)); K2 = K1 + out * 0.004 + Vector((0, 0, -0.026))
            CUR = "hand_" + sd; rod(m_dark, body, K0 - Vector((0, 0.0065, 0)), K0 + Vector((0, 0.0065, 0)), 0.0042, 6)
            CUR = f"{fn}1_{sd}"; piv(CUR, "hand_" + sd, K0, (0, 1, 0))
            box_between(m_iron, body, K0, K1, 0.011, 0.009, up=Vector((0, 1, 0)))
            rod(m_dark, body, K1 - Vector((0, 0.0065, 0)), K1 + Vector((0, 0.0065, 0)), 0.0042, 6)
            CUR = f"{fn}2_{sd}"; piv(CUR, f"{fn}1_{sd}", K1, (0, 1, 0))
            box_between(m_iron, body, K1, K2, 0.009, 0.008, up=Vector((0, 1, 0)))
    if holds:   # the stick: a split branch, ~4 cm thick, 56 cm long at full size
        CUR = "stick"; st = rod(m_wood, body, C + Vector((0, -0.2, 0.012)), C + Vector((0, 0.25, -0.01)), STICK_R, 6, "stick")
        piv("stick", "hand_L", C, (0, 1, 0), "prop")
    CUR = "torso"
DEPART.append(("Hands", "his two flat finger plates per hand -> two fingers + an opposed thumb, each with two pinned joints", "a gripper that can close round a stick and carry it"))
# ------------------------------------------------------------------ neck: slewing ring under his cap head
tz_top = hit((0, 0, 1.0), (0, 0, -1))[0].z
tag(fcyl(m_iron, body, 0.052, 0.013, Vector((0, 0, tz_top - 0.002)), (0, 0, 0), 16))
CUR = "head"; piv("head", "torso", (0, 0, tz_top + 0.004), (0, 0, 1), "swivel")
clip_plane(OB["Cube.001"], (0, 0, tz_top + 0.0085), (0, 0, 1)); clip_plane(OB["Cube"], (0, 0, tz_top + 0.0085), (0, 0, 1))
tag(fcyl(m_dark, body, 0.046, 0.004, Vector((0, 0, tz_top + 0.0068)), (0, 0, 0), 14))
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
# ------------------------------------------------------------------ hips: slewing ring sunk in the shell (yaw), cheeks + pin (pitch). v08 shelf removed.
CUR = "torso"
hipL, hipR = OB["hip_G_L"], OB["hip_G_R"]
LEG = {1: (hipL, "Cube.024", "Cylinder.009", "Cube.025", "Cube.026"), -1: (hipR, "Cube.027", "Cylinder.010", "Cube.028", "Cube.029")}
HIPZ = {}
for sx, (hp, th, kn, sh, ft) in LEG.items():
    sd = LR[sx]; T = wctr(OB[th])
    zu = min(hit((T.x + r_ * math.cos(a_), T.y + r_ * math.sin(a_), 0.0), (0, 0, 1))[0].z for r_ in (0.0, 0.036) for a_ in [i * math.pi / 4 for i in range(8)])
    PZ = zu - 0.048; HIPZ[sx] = PZ; PIN = Vector((T.x, T.y, PZ))
    clip_plane(OB[th], PIN, (0, 0, -1)); clamp_rad(OB[th], PIN, XV, 0.02, lambda w, z=PZ: w.z > z - 0.006)   # thigh top rounded inside the drum
    CUR = "torso"; tag(fcyl(m_dark, hp, 0.033, 0.014, Vector((T.x, T.y, zu + 0.003)), (0, 0, 0), 12))               # v08b: dark socket sunk in the shell underside
    tag(fring(m_iron, hp, 0.0375, 0.0035, Vector((T.x, T.y, zu - 0.001)), (0, 0, 0), 14, 4))                          # socket lip
    CUR = "hip_" + sd; piv(CUR, "torso", (T.x, T.y, zu - 0.009), (0, 0, 1), "swivel")
    tag(fcyl(m_iron, hp, 0.031, 0.010, Vector((T.x, T.y, zu - 0.007)), (0, 0, 0), 12))                              # turning race, rides up into the socket
    for side in (-1, 1): tag(fcube(m_iron, hp, (0.006, 0.046, 0.059), Vector((T.x + side * 0.033, T.y, zu - 0.0425)), (0, 0, 0)))
    CUR = "thigh_" + sd; piv(CUR, "hip_" + sd, PIN, (1, 0, 0))
    rod(m_dark, hp, (T.x - 0.04, T.y, PZ), (T.x + 0.04, T.y, PZ), 0.007, 6)
    rod(m_iron, hp, (T.x - 0.029, T.y, PZ), (T.x + 0.029, T.y, PZ), 0.021, 10)
DEPART.append(("Hips", "v08 bracket shelf -> a socket sunk in the shell underside with a lip; the leg's turning race rides up into it (yaw), cheeks and pin below (pitch)", "two stacked axes for turning on the spot and stepping; no shelf"))
# ------------------------------------------------------------------ knees: clevis + pin round his ball, rotary drive housing on the outer cheek
for sx, (hp, th, kn, sh, ft) in LEG.items():
    sd = LR[sx]; Kc = wctr(OB[kn]); own(OB[kn]); M_ = OB[kn].matrix_world; Mi_ = M_.inverted()
    for v in OB[kn].data.vertices:                                                                                     # his knee ball, narrowed to fit inside the fork
        w = M_ @ v.co; w.x = Kc.x + (w.x - Kc.x) * 0.8; v.co = Mi_ @ w
    hw = OB[kn].dimensions.x * 0.8 / 2
    clip_plane(OB[th], Kc + Vector((0, 0, 0.045)), (0, 0, 1))                                                         # thigh ends above the knee: fork
    clip_plane(OB[sh], Kc, (0, 0, -1)); clamp_rad(OB[sh], Kc, XV, 0.024, lambda w, z=Kc.z: w.z > z - 0.008)          # shin tongue inside the ball
    CUR = "thigh_" + sd
    for side in (-1, 1):
        tag(fcyl(m_iron, hp, 0.026, 0.005, Kc + Vector((side * (hw + 0.003), 0, 0)), (0, math.pi / 2, 0), 12))
        tag(fcube(m_iron, hp, (0.005, 0.026, 0.072), Kc + Vector((side * (hw + 0.003), 0, 0.024)), (0, 0, 0)))       # fork plates
    tag(fcube(m_iron, hp, (2 * hw + 0.011, 0.02, 0.012), Kc + Vector((0, 0, 0.054)), (0, 0, 0)))                      # fork bridge under the thigh
    tag(fcyl(m_dark, hp, 0.02, 0.012, Kc + Vector((sx * (hw + 0.0115), 0, 0)), (0, math.pi / 2, 0), 10))            # drive housing (geared motor) on the pin
    tag(fcube(m_iron, hp, (0.012, 0.02, 0.03), Kc + Vector((sx * (hw + 0.0115), 0.006, 0.028)), (0, 0, 0)))             # its torque arm, bolted to the thigh
    CUR = "shin_" + sd; piv(CUR, "thigh_" + sd, Kc, (1, 0, 0))
    rod(m_dark, hp, Kc - Vector((hw + 0.009, 0, 0)), Kc + Vector((hw + 0.009, 0, 0)), 0.006, 6)
# ------------------------------------------------------------------ ankles + feet: pin (pitch), saddle pin (roll), heel block, one plain wide plate (v08b)
def coil(par, a, b, R, r, turns=3, per=6):
    a, b = Vector(a), Vector(b); ax = (b - a); L_ = ax.length; ax.normalize(); u = ax.orthogonal().normalized(); w = ax.cross(u)
    pts = [a + ax * (L_ * i / (turns * per)) + (u * math.cos(2 * math.pi * i / per) + w * math.sin(2 * math.pi * i / per)) * R for i in range(turns * per + 1)]
    return tube(m_spring, par, pts, r, 4, "mech", "spring")
SPRING = {}
def plate_foot(par, C, W, L_, H):
    """flat plate: chamfered outline, flat sole at z = 0"""
    cf, cb = 0.024, 0.0145; w2, f, b = W / 2, -L_ / 2, L_ / 2
    out = [(-w2 + cf, f), (w2 - cf, f), (w2, f + cf), (w2, b - cb), (w2 - cb, b), (-w2 + cb, b), (-w2, b - cb), (-w2, f + cf)]
    bm = bmesh.new(); lo = [bm.verts.new((C.x + x, C.y + y, 0.0)) for x, y in out]; hi = [bm.verts.new((C.x + x, C.y + y, H)) for x, y in out]
    bm.faces.new(lo[::-1]); bm.faces.new(hi)
    for i in range(len(out)): j = (i + 1) % len(out); bm.faces.new((lo[i], lo[j], hi[j], hi[i]))
    me = bpy.data.meshes.new("foot_plate"); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new("foot_plate", me); sc.collection.objects.link(o)
    return tag(_put(o, m_iron, par, False))
for sx, (hp, th, kn, sh, ft) in LEG.items():
    sd = LR[sx]
    OB[ft].hide_render = True; OB[ft].hide_viewport = True; OB[ft]["replaced"] = 1
    fmn, fmx = wbox(OB[ft]); smn, smx = wbox(OB[sh]); cx, cy = (smn.x + smx.x) / 2, (smn.y + smx.y) / 2
    AZ_ = fmx.z + 0.024; FC = Vector(((fmn.x + fmx.x) / 2, (fmn.y + fmx.y) / 2, 0))
    REPORT.append(f"foot {sx:+d}: his plate {fmx.x-fmn.x:.3f} x {fmx.y-fmn.y:.3f}, centre {FC.x:.3f},{FC.y:.3f}")
    clip_plane(OB[sh], (0, 0, AZ_ + 0.03), (0, 0, 1))                                                                  # shin ends above the ankle: fork
    CUR = "shin_" + sd; ct, cb = AZ_ + 0.034, 0.026
    for x in (smn.x + 0.0015, smx.x - 0.0015): tag(fcube(m_iron, hp, (0.004, 0.03, ct - cb), Vector((x, cy, (ct + cb) / 2)), (0, 0, 0)))
    CUR = "ankle_" + sd; piv(CUR, "shin_" + sd, (cx, cy, AZ_), (1, 0, 0))
    rod(m_dark, hp, (smn.x - 0.004, cy, AZ_), (smx.x + 0.004, cy, AZ_), 0.006, 6)
    tag(fcube(m_iron, hp, (0.03, 0.04, 0.012), Vector((cx, cy, 0.042)), (0, 0, 0)))                                 # ankle saddle on the pin
    for x in (cx - 0.0135, cx + 0.0135): tag(fcube(m_iron, hp, (0.003, 0.04, 0.019), Vector((x, cy, 0.0285)), (0, 0, 0)))   # saddle cheeks
    rod(m_dark, hp, (cx - 0.0, cy - 0.03, 0.024), (cx, cy + 0.03, 0.024), 0.005, 6)                                        # roll pin, fore-aft
    CUR = "foot_" + sd; piv(CUR, "ankle_" + sd, (cx, cy, 0.024), (0, 1, 0))
    tag(fcube(m_iron, hp, (0.018, 0.05, 0.02), Vector((cx, cy, 0.022)), (0, 0, 0)))                                  # central roll lug
    FW, FL, FH, FY = 0.144, 0.208, 0.012, cy - 0.034                                                            # v08b: one plain wide plate (director 12-15)
    plate_foot(hp, Vector((cx, FY, 0)), FW, FL, FH)
    tag(fcube(m_iron, hp, (0.05, 0.014, 0.012), Vector((cx, cy + 0.048, FH + 0.006)), (0, 0, 0)))                     # heel spring anchor block on the plate
    CUR = "heel_spring_" + sd; a_ = Vector((cx, cy + 0.04, 0.014)); b_ = Vector((cx, smx.y - 0.004, AZ_ + 0.05))
    coil(hp, a_, b_, 0.008, 0.0018, 2, 6); dd = (b_ - a_).normalized()
    piv(CUR, "foot_" + sd, a_, dd, "stretch", (Vector((1, 0, 0)), dd)); SPRING[CUR] = ("shin_" + sd, b_)
    CUR = "torso"
DEPART.append(("Feet", "his 7 x 13 cm plate -> one plain wide plate 18 x 26 cm at full size, chamfered corners, flat sole; toes removed (director 12-15)", "spreads the load on snow; the ankle pins and heel spring give the give"))
DEPART.append(("Knees, ankles", "v08 knee ram -> rotary drive housing on the knee pin (full range); ankle pin + fore-aft saddle pin (pitch + roll); heel spring damper kept", "procedural feet need pitch and roll at the ankle; a ram behind the knee would bottom out in a crouch"))
# ------------------------------------------------------------------ vent = flue with a rain cap; pipe run from the firebox to the flue
_vh, _vn = hit((0.065, 0.062, 1.0), (0, 0, -1)); VB = _vh - Vector((0, 0, 0.004)); VD = Vector((0, math.sin(math.radians(14)), math.cos(math.radians(14)))); q = VD.to_track_quat("Z", "Y").to_euler()
CUR = "vent"; piv("vent", "torso", VB, VD, "fixed")
for (r, d, off) in ((0.0105, 0.05, 0.025), (0.0135, 0.006, 0.05)): tag(fcyl(m_iron, body, r, d, VB + VD * off, q, 10), "vent")
for i in range(3): tag(fcube(m_iron, body, (0.0025, 0.0025, 0.018), VB + VD * 0.06 + Vector((0.012 * math.cos(2.1 * i), 0.012 * math.sin(2.1 * i), 0)), q), "vent")
tag(fcyl(m_iron, body, 0.022, 0.012, VB + VD * 0.074, q, 10, r2=0.004), "vent")                                       # rain cap (cone)
tag(fcyl(emat("m6soot", (0.02, 0.02, 0.02), 0.9), body, 0.0075, 0.002, VB + VD * 0.0505, q, 8), "vent")
tip = bpy.data.objects.new("vent_tip", None); sc.collection.objects.link(tip); tip.location = VB + VD * 0.068; setp(tip, body); tip["d6"] = "vent"
pts = []
for i in (range(7) if (not TIDY or FLUE) else []):
    z = 0.47 + (0.665 - 0.47) * i / 6; h, nr = hit((0.065, 0.5, z), (0, -1, 0)); pts.append(h + nr * 0.012)
if not TIDY or FLUE:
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
    CUR = "hatch_fan" if HX < 0 else "hatch_ash"
    ah, an = hit((HX, 0.5, HZ), (0, -1, 0)); plate("hatch", HW, HH, (HX, ah.y, HZ), 1, 0.004, m_paint, off=0.002, seg=2)
    hp_, hn_ = hit((HX, 0.5, HZ + HH / 2 - 0.004), (0, -1, 0)); piv(CUR, "torso", hp_ + hn_ * 0.008, (1, 0, 0))
    for bx in (-HW / 2 + 0.012, HW / 2 - 0.012):
        p, nr = hit((HX + bx, 0.5, HZ + HH / 2 - 0.004), (0, -1, 0)); tag(fcyl(m_iron, body, 0.0045, 0.016, p + nr * 0.008, (0, math.pi / 2, 0), 6))   # hinge knuckles
        if not TIDY: p, nr = hit((HX + bx, 0.5, HZ - HH / 2 + 0.006), (0, -1, 0)); tag(fcube(m_iron, body, (0.008, 0.008, 0.014), p + nr * 0.009, axis_rot(nr)))   # latch
    if TIDY: p, nr = hit((HX, 0.5, HZ - HH / 2 + 0.006), (0, -1, 0)); tag(fcube(m_iron, body, (0.016, 0.008, 0.012), p + nr * 0.009, axis_rot(nr)))   # one centre latch
DEPART.append(("Back hatches", "fan service hatch and an ash door, hinged at the top, latched at the bottom", "a way in to the fan and to empty the ash"))
DEPART.append(("Firebox", "v07 belly door removed: wood now goes in through the core door (see the core mechanic)", "one feed point, the one the Lead proposed"))
CUR = "torso"
DEPART.append(("Rig", "one rigid object per moving part, origin on its pivot, clean parent chain from a ground-level root", "procedural animation: the Coder drives the transforms"))
# ------------------------------------------------------------------ scale to the player's waist, then cut into rigid parts
TY = (wctr(OB["Cube.024"]).y + wctr(OB["Cube.027"]).y) / 2
piv("torso", "root", (0, TY, (HIPZ[1] + HIPZ[-1]) / 2), (0, 0, 1), "free")
if SOCK:                                                                                                         # v10b: the core seat is a real pocket in the shell
    bpy.ops.mesh.primitive_cylinder_add(vertices=14, radius=CORE_R * 0.95, depth=0.09, location=CC + AX * 0.015, rotation=(math.pi / 2 - TILT, 0, 0))
    cut = bpy.context.object; setp(cut, body); cut.name = "REF_socket_cut"; cut.data.materials.append(m_firebox); cut.hide_render = True; cut.display_type = "WIRE"
    bo = torso.modifiers.new("socket", "BOOLEAN"); bo.operation = "DIFFERENCE"; bo.solver = "EXACT"; bo.object = cut; bo.material_mode = "TRANSFER"
    bpy.context.view_layer.update(); REPORT.append("core socket: pocket r %.3f m, floor %.3f m behind the drum centre" % (CORE_R * 0.95 * SCALE, 0.03 * SCALE))
    DEPART.append(("Core socket", "the drum seats in a real pocket in the shell: dark firebox walls and floor, hinge lugs on the rim", "with the core gone you see an empty hole, not a lid (Lead 12-15)"))
root.scale = tuple(v * SCALE for v in root.scale); bpy.context.view_layer.update(); D_ = dg()
keepw = {o.name: o.matrix_world.copy() for o in OB if o.type in ("LIGHT",) or o.name == "vent_tip"}
parts, nopart = {}, []
for o in list(OB):
    if o.type != "MESH" or o.hide_render or o.name.startswith("REF_"): continue
    pt = o.get("part")
    if pt is None: nopart.append((o.name, o.get("d6"))); pt = "torso"
    me = bpy.data.meshes.new_from_object(o.evaluated_get(D_)); me.transform(o.matrix_world)
    n = bpy.data.objects.new("w_" + o.name, me); n["newpart"] = pt; parts.setdefault(pt, []).append(n)
print("NOPART", nopart)
olds = [o for o in OB if not o.get("newpart") and o.name not in keepw]
for o in olds: bpy.data.objects.remove(o, do_unlink=True)
for o in OB:
    if o.name in keepw: o.parent = None; o.matrix_world = keepw[o.name]
for pt, objs in parts.items():
    for o in objs: sc.collection.objects.link(o)
    if len(objs) > 1:
        with bpy.context.temp_override(active_object=objs[0], object=objs[0], selected_objects=objs, selected_editable_objects=objs):
            bpy.ops.object.join()
    o = objs[0]; o.name = pt; o.data.name = pt
if SHIN > 0:                                                                                                    # v10 variant: longer shin, body raised, feet stay on the ground
    LOW = {p_ for p_ in parts if p_.startswith(("ankle_", "foot_", "heel_spring_"))}
    K_ = PIV["shin_L"][1] * SCALE; A_ = PIV["ankle_L"][1] * SCALE; DW = SHIN * (K_ - A_).length; DB = DW / SCALE
    zt, zb = K_.z - 0.05, A_.z + 0.05
    def lift(z): return DW if z >= zt else (0.0 if z <= zb else DW * (z - zb) / (zt - zb))
    for pt, objs in parts.items():
        if pt in LOW: continue
        me = OB[pt].data
        for v in me.vertices: v.co.z += lift(v.co.z) if pt.startswith("shin_") else DW
        me.update()
    for k in list(PIV):
        if k in LOW: continue
        par, p, ax, fr, kind = PIV[k]; PIV[k] = (par, p + Vector((0, 0, DB)), ax, fr, kind)
    for k in list(SPRING):
        tp, b_ = SPRING[k]; SPRING[k] = (tp, b_ + Vector((0, 0, lift(b_.z * SCALE) / SCALE)))
    for n_ in keepw: keepw[n_] = Matrix.Translation((0, 0, DW)) @ keepw[n_]
    REPORT.append(f"long shin: +{SHIN*100:.0f}% = +{DW*100:.1f} cm, body raised the same")
    DEPART.append(("Legs (variant)", f"shin +{SHIN*100:.0f}% (+{DW*100:.1f} cm at full size), everything above the knee raised the same", "faster walk at a calmer step rate (Lead 12-15); his proportion changes, director picks"))
rt = bpy.data.objects.new("root", None); sc.collection.objects.link(rt); rt.empty_display_size = 0.2
FR = {"root": Matrix.Identity(4)}
AXN = {0: "X", 1: "Y", 2: "Z"}
def frame(pt):
    par, p, ax, fr, kind = PIV[pt]; P = p * SCALE
    if kind == "stretch":
        y = ax; x = (fr[0] - y * fr[0].dot(y)).normalized(); z = x.cross(y); Rm = Matrix((x, y, z)).transposed()
    elif fr is not None:
        z = fr[1].normalized(); x = (fr[0] - z * fr[0].dot(z)).normalized(); y = z.cross(x); Rm = Matrix((x, y, z)).transposed()
    else: Rm = Matrix.Identity(3)
    return Matrix.Translation(P) @ Rm.to_4x4(), Rm
order = ["torso"]; todo = [k for k in PIV if k != "torso"]
while todo:
    for k in list(todo):
        if PIV[k][0] in order or PIV[k][0] == "root": order.append(k); todo.remove(k)
missing = [k for k in parts if k not in PIV]; print("PARTS_WITHOUT_PIVOT", missing)
for pt in order:
    o = OB[pt]; M, Rm = frame(pt); o.data.transform(M.inverted()); o.data.update()
    par, p, ax, fr, kind = PIV[pt]; parent = rt if par == "root" else OB[par]
    o.parent = parent; o.matrix_parent_inverse = Matrix.Identity(4); o.matrix_basis = parent.matrix_world.inverted() @ M
    bpy.context.view_layer.update()
    al = Rm.inverted() @ ax; i = max(range(3), key=lambda j: abs(al[j]))
    o["joint_parent"] = par; o["joint_kind"] = kind; o["joint_axis"] = ("+" if al[i] > 0 else "-") + AXN[i]; o["axis_err_deg"] = round(math.degrees(al.angle(Vector([0, 0, 0][:i] + [math.copysign(1, al[i])] + [0, 0, 0][i + 1:3]))), 3)
    o["pivot_world"] = tuple(round(v, 4) for v in M.translation)
    o.rotation_mode = "QUATERNION"; o["rest_q"] = tuple(o.rotation_quaternion); o["rest_loc"] = tuple(o.location)
for k, (tp, b_) in SPRING.items():
    e = bpy.data.objects.new(k + "_target", None); sc.collection.objects.link(e); e.empty_display_size = 0.01
    e.parent = OB[tp]; e.matrix_parent_inverse = Matrix.Identity(4); e.matrix_basis = OB[tp].matrix_world.inverted() @ Matrix.Translation(b_ * SCALE)
    c = OB[k].constraints.new("STRETCH_TO"); c.target = e; c.volume = "NO_VOLUME"; c.keep_axis = "PLANE_X"; c.rest_length = (b_ * SCALE - PIV[k][1] * SCALE).length
for n_, mw in keepw.items():
    o = OB[n_]; par = OB["vent"] if n_ == "vent_tip" else OB["torso"]; o.parent = par; o.matrix_parent_inverse = Matrix.Identity(4); o.matrix_basis = par.matrix_world.inverted() @ mw
bpy.context.view_layer.update(); D_ = dg()
def ntris(o):
    me_ = o.evaluated_get(D_).to_mesh(); me_.calc_loop_triangles(); t = len(me_.loop_triangles); o.evaluated_get(D_).to_mesh_clear(); return t
TT = {o.name: ntris(o) for o in OB if o.type == "MESH"}
print("TRIS total", sum(v for k, v in TT.items() if k != "stick"), "stick", TT.get("stick"), "parts", len(TT))
print("PARTTRIS", sorted(TT.items(), key=lambda kv: -kv[1]))
top = max((o.matrix_world @ Vector(c)).z for o in OB if o.type == "MESH" and o.name != "stick" for c in o.bound_box)
bot = min((o.matrix_world @ v.co).z for o in OB if o.type == "MESH" and o.name.startswith(("foot",)) for v in o.data.vertices)
print("HEIGHT top", round(top, 3), "sole min z", round(bot, 4))
print("AXES", [(o.name, o["joint_parent"], o["joint_kind"], o["joint_axis"], o["axis_err_deg"]) for o in OB if "joint_axis" in o])
for r in REPORT: print("REPORT", r)
for d in DEPART: print("DEPART", " | ".join(d))
bpy.ops.wm.save_as_mainfile(filepath=OUTB, copy=True)
print("SAVED", OUTB)
