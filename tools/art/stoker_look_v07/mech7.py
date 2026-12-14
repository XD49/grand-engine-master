# MOB-LOOK-5b mechanics, exec'd inside detail7.py (needs OB, body, torso, hit, m_iron, m_paint, CC, AX, TILT, CORE_ROT, R_SOCK, core, limb_frame).
# Every joint gets a real load path: shoulder trunnion through a torso flange, elbow/knee clevis cheeks, hip brackets
# under the torso, wrist swivel, neck slewing ring. Realism: firebox door (wood in), draft slider (air in), flue (vent stub,
# smoke out), rear access hatch, three toggle clamps + a carry handle holding the core.
import bmesh
MECH = []
def tag(o, t="mech"): o["d6"] = t; MECH.append(o); return o
def axis_rot(d): return Vector(d).normalized().to_track_quat("Z", "Y").to_euler()
def rod(m, par, a, b, r, v=12, t="mech"):
    a, b = Vector(a), Vector(b); return tag(fcyl(m, par, r, (b - a).length, (a + b) / 2, axis_rot(b - a), v), t)
def discx(m, par, c, r, d, v=20): return tag(fcyl(m, par, r, d, c, (0, math.pi / 2, 0), v))
def boltring(par, c, ax, rr, n, r=0.0035, ph=0.0):
    ax = Vector(ax).normalized(); u = ax.orthogonal().normalized(); w = ax.cross(u)
    for i in range(n):
        a = ph + 2 * math.pi * i / n; p = Vector(c) + (u * math.cos(a) + w * math.sin(a)) * rr
        tag(fcyl(m_iron, par, r, 0.004, p, axis_rot(ax), 6, False))
m_dark = emat("m6dark", (0.05, 0.048, 0.047), 0.7, metal=0.4)
m_ember = emat("m6ember", (0.03, 0.02, 0.016), 0.8, (1.0, 0.30, 0.05), 0.35)
m_mouth = emat("m6mouth", (0.012, 0.010, 0.009), 0.9, (1.0, 0.28, 0.05), 0.03)   # dark firebox, faint ember
hipL, hipR = OB["hip_G_L"], OB["hip_G_R"]
ARM = {-1: ("Cylinder.001", "Cube.003", "Cylinder.002", "Cube.004", "Cube.005"), 1: ("Cylinder.003", "Cube.008", "Cylinder.004", "Cube.009", "Cube.010")}
LEG = {1: (hipL, "Cube.024", "Cylinder.009", "Cube.025"), -1: (hipR, "Cube.027", "Cylinder.010", "Cube.028")}
def wctr(o): bb = [o.matrix_world @ Vector(c) for c in o.bound_box]; return sum(bb, Vector()) / 8
REPORT = []
# ------------------------------------------------------------------ shoulders: flange on the torso, trunnion drum, axle through his ball, cap nut
for sx, (sh, up, el, fo, pa) in ARM.items():
    S = wctr(OB[sh]); h, nr = hit((sx * 0.4, S.y, S.z), (-sx, 0, 0))
    gap = abs(S.x) - abs(h.x); REPORT.append(f"shoulder {sx:+d}: ball centre x {S.x:.3f}, torso side x {h.x:.3f}, gap {gap*1000:.0f} mm")
    fl = h - Vector((sx * 0.002, 0, 0))
    discx(m_iron, body, fl + Vector((sx * 0.003, 0, 0)), 0.042, 0.007, 28)                       # bolted mounting flange
    boltring(body, fl + Vector((sx * 0.0075, 0, 0)), (sx, 0, 0), 0.034, 8)
    outer = S.x + sx * 0.024                                                                         # drum runs from flange to past his ball
    rod(m_iron, body, (fl.x, S.y, S.z), (outer, S.y, S.z), 0.026, 20)                                 # trunnion drum (bearing housing)
    rod(m_dark, body, (fl.x, S.y, S.z), (outer + sx * 0.008, S.y, S.z), 0.009, 12)                   # axle
    tag(fcyl(m_iron, body, 0.013, 0.008, Vector((outer + sx * 0.006, S.y, S.z)), (0, math.pi / 2, 0), 6, False))   # castle nut
    tag(fcube(m_iron, body, (0.012, 0.05, 0.03), Vector((S.x + sx * 0.002, S.y + 0.012, S.z - 0.03)), (0, 0, 0), 0.002))  # arm lug under the drum
    # push-rod actuator: torso back bracket -> upper arm (the arm is driven, not hanging)
    a_h, a_n = hit((sx * 0.4, 0.06, S.z - 0.07), (-sx, 0, 0))
    M, (e2, e3, ln), axu = limb_frame(OB[up]); mid = M.translation
    tgt = mid + Vector((0, 0.025, 0)); anc = a_h + a_n * 0.012
    tag(fcube(m_iron, body, (0.014, 0.02, 0.024), a_h + a_n * 0.006, axis_rot(a_n), 0.002))
    d = tgt - anc; rod(m_iron, body, anc, anc + d * 0.55, 0.0085, 12); rod(m_paint, body, anc + d * 0.5, tgt, 0.0055, 10)
# ------------------------------------------------------------------ elbows: clevis cheeks either side of his elbow drum
for sx, (sh, up, el, fo, pa) in ARM.items():
    E = wctr(OB[el]); hw = OB[el].dimensions.z / 2 if False else 0.0175
    for side in (-1, 1): discx(m_iron, body, E + Vector((side * (hw + 0.004), 0, 0)), 0.029, 0.004, 20)
    # wrist: swivel collar + bearing ring between forearm end and palm
    M, (e2, e3, ln), axf = limb_frame(OB[fo]); endp = M.translation + axf * (-ln / 2 if axf.z > 0 else ln / 2)
    P = wctr(OB[pa]); ptop = Vector((P.x, P.y, P.z + OB[pa].dimensions.z / 2 if False else P.z))
    pb = [OB[pa].matrix_world @ Vector(c) for c in OB[pa].bound_box]; ptop = Vector((P.x, P.y, max(v.z for v in pb)))
    rod(m_iron, body, endp + (endp - ptop).normalized() * 0.004, ptop - Vector((0, 0, 0.003)), 0.017, 16)
    tag(fring(m_iron, body, 0.018, 0.003, ptop + Vector((0, 0, 0.002)), (0, 0, 0), 24, 6))
# ------------------------------------------------------------------ neck: slewing ring under his cap head
tz_top = hit((0, 0, 1.0), (0, 0, -1))[0].z
tag(fcyl(m_iron, body, 0.052, 0.014, Vector((0, 0, tz_top - 0.002)), (0, 0, 0), 32))
tag(fcyl(m_dark, body, 0.047, 0.004, Vector((0, 0, tz_top + 0.007)), (0, 0, 0), 32))
boltring(body, Vector((0, 0, tz_top + 0.0055)), (0, 0, 1), 0.0485, 10, 0.003)
REPORT.append(f"neck ring top z {tz_top + 0.009:.3f}, head bottom z 0.690")
# ------------------------------------------------------------------ hips: bracket under the torso, drum + cheeks round the thigh top, pin
for sx, (hp, th, kn, sh) in LEG.items():
    T = wctr(OB[th]); u, un = hit((T.x, T.y, 0.0), (0, 0, 1)); zu = u.z
    REPORT.append(f"hip {sx:+d}: torso underside z {zu:.3f} at x {T.x:.3f}")
    tag(fcube(m_iron, hp, (0.064, 0.042, 0.014), Vector((T.x, T.y, zu - 0.002)), (0, 0, 0), 0.003))     # bolted pad
    for side in (-1, 1): tag(fcube(m_iron, hp, (0.006, 0.05, 0.05), Vector((T.x + side * 0.033, T.y, zu - 0.02)), (0, 0, 0), 0.002))
    rod(m_iron, hp, (T.x - 0.03, T.y, zu - 0.026), (T.x + 0.03, T.y, zu - 0.026), 0.022, 18)               # bearing drum on the thigh top
    rod(m_dark, hp, (T.x - 0.041, T.y, zu - 0.026), (T.x + 0.041, T.y, zu - 0.026), 0.007, 10)             # hip pin
    for side in (-1, 1): tag(fcyl(m_iron, hp, 0.010, 0.006, Vector((T.x + side * 0.041, T.y, zu - 0.026)), (0, math.pi / 2, 0), 6, False))
# ------------------------------------------------------------------ knees: clevis cheeks + pin round his ball knee, thigh/shin straps
for sx, (hp, th, kn, sh) in LEG.items():
    Kc = wctr(OB[kn]); hw = OB[kn].dimensions.x / 2
    for side in (-1, 1):
        tag(fcyl(m_iron, hp, 0.027, 0.005, Kc + Vector((side * (hw + 0.003), 0, 0)), (0, math.pi / 2, 0), 20))
        tag(fcube(m_iron, hp, (0.005, 0.03, 0.05), Kc + Vector((side * (hw + 0.003), 0, 0.035)), (0, 0, 0), 0.001))   # strap to thigh
        tag(fcube(m_iron, hp, (0.005, 0.03, 0.05), Kc + Vector((side * (hw + 0.003), 0, -0.035)), (0, 0, 0), 0.001))  # strap to shin
    rod(m_dark, hp, Kc - Vector((hw + 0.009, 0, 0)), Kc + Vector((hw + 0.009, 0, 0)), 0.006, 10)
# ------------------------------------------------------------------ shrink-wrapped plates on the torso (door, frame, hatch)
def plate(name, w, hgt, ctr, face, thick, mat, par=None, off=0.0015, seg=8):
    bm = bmesh.new(); bmesh.ops.create_grid(bm, x_segments=seg, y_segments=seg, size=0.5)
    for v in bm.verts: v.co = Vector((v.co.x * w, 0, v.co.y * hgt))
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); o.location = Vector(ctr) + Vector((0, face * 0.06, 0))
    sw = o.modifiers.new("wrap", "SHRINKWRAP"); sw.target = torso; sw.wrap_method = "PROJECT"; sw.use_project_y = True
    sw.use_negative_direction = True; sw.use_positive_direction = True; sw.wrap_mode = "ON_SURFACE"; sw.offset = off
    so = o.modifiers.new("thick", "SOLIDIFY"); so.thickness = thick; so.offset = 1.0 if face < 0 else -1.0
    bv = o.modifiers.new("bev", "BEVEL"); bv.width = 0.0012; bv.segments = 1
    _put(o, mat, par if par else body, True); bpy.context.view_layer.update()
    me2 = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); o.modifiers.clear(); o.data = me2   # bake: rigid plate (door swings)
    return tag(o)
# firebox door (wood goes in here): front belly under the core, frame glows faintly through the gap
DZ = 0.385; fh, fn_ = hit((0, -0.4, DZ), (0, 1, 0))
plate("firebox_mouth", 0.105, 0.055, (0, fh.y, DZ), -1, 0.0015, m_mouth, off=0.0005)
hinge = bpy.data.objects.new("firebox_door", None); sc.collection.objects.link(hinge)
hx = -0.052; hh, _ = hit((hx, -0.4, DZ), (0, 1, 0)); hinge.location = (hx, hh.y - 0.006, DZ); setp(hinge, body); hinge["d6"] = "mech"
door = plate("firebox_door_plate", 0.100, 0.050, (0, fh.y, DZ), -1, 0.005, m_iron, par=hinge, off=0.0025)
for dz in (-0.017, 0.017): tag(fcyl(m_iron, hinge, 0.0055, 0.016, Vector((hx - 0.002, hh.y - 0.006, DZ + dz)), (0, 0, 0), 10))   # hinge knuckles
hd_, hn_ = hit((0.038, -0.4, DZ), (0, 1, 0))
tag(fcube(m_iron, hinge, (0.007, 0.012, 0.03), hd_ + hn_ * 0.012, axis_rot(hn_), 0.002))                    # latch handle
tag(fcube(m_dark, hinge, (0.05, 0.003, 0.012), fh + fn_ * 0.0085 + Vector((0, 0, -0.013)), (0, 0, 0)))          # draft slider (air in)
for i in range(4): tag(fcube(m_ember, hinge, (0.006, 0.003, 0.007), fh + fn_ * 0.0095 + Vector((-0.015 + 0.01 * i, 0, -0.013)), (0, 0, 0)))
REPORT.append(f"firebox door 10 x 5 cm at z {DZ}, hinge x {hx}")
# rear access hatch (bolted), back-left between the seams
AZ, AXX = 0.56, -0.054; ah, an = hit((AXX, 0.4, AZ), (0, -1, 0))
plate("access_hatch", 0.08, 0.10, (AXX, ah.y, AZ), 1, 0.004, m_paint, off=0.002)
for bx in (-0.033, 0.033):
    for bz in (-0.043, 0.043):
        p, nr = hit((AXX + bx, 0.4, AZ + bz), (0, -1, 0)); tag(fcyl(m_iron, body, 0.0035, 0.004, p + nr * 0.0075, axis_rot(nr), 6, False))
p, nr = hit((AXX, 0.4, AZ + 0.03), (0, -1, 0)); tag(fcube(m_iron, body, (0.02, 0.006, 0.008), p + nr * 0.009, (0, 0, 0), 0.0015))   # lift tab
# ------------------------------------------------------------------ core retention: 3 toggle clamps on the collar + carry handle on the core
Rc = Euler(CORE_ROT).to_matrix(); u_ = Rc @ Vector((1, 0, 0)); w_ = Rc @ Vector((0, 0, 1))
for a in (90, 210, 330):
    ar = math.radians(a); dirv = u_ * math.cos(ar) + w_ * math.sin(ar)
    base = CC + dirv * (R_SOCK + 0.012); bh, bn = hit(base + AX * 0.08, -AX)
    if bh is None: continue
    q = (bn.to_track_quat("Z", "Y")).to_euler()
    tag(fcube(m_iron, body, (0.012, 0.012, 0.010), bh + bn * 0.011, axis_rot(bn), 0.0015))                           # clamp body
    lv = fcube(m_iron, body, (0.006, 0.026, 0.004), bh + bn * 0.017 - dirv * 0.008, (0, 0, 0), 0.001)                # lever reaching onto the core rim
    lv.rotation_euler = dirv.to_track_quat("Y", "Z").to_euler(); tag(lv)
top = CC + w_ * (R_SOCK + 0.004) + AX * 0.016                                                         # carry bail on the core rim (comes out with the core)
for sxh in (-1, 1): rod(m_iron, core, top + u_ * (sxh * 0.022) - AX * 0.014, top + u_ * (sxh * 0.022), 0.0035, 8, "core")
rod(m_iron, core, top - u_ * 0.025, top + u_ * 0.025, 0.0045, 10, "core")
print("MECH parts", len(MECH)); [print("MECH", r) for r in REPORT]
