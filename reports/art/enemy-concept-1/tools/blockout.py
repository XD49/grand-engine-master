"""ENEMY-CONCEPT-1 blockout: a measured drawing instrument, NOT a game model.
Builds the swarm bell or the Shepherd from primitives and renders views (Workbench, headless).

Run (from this folder):
  blender -b -P blockout.py -- <who> <pose> <view> <out.png> [size] [ortho_scale] [cz]
  who:  bell | shep | scene_bell | scene_shep
  pose: bell: walk | closed | flare | climb | dead      shep: stand | raise | strike | bare | breast_off
  view: front | side | back | tq   (tq = three-quarter perspective)
Units are metres. Front of the machine looks along -Y.
"""
import bpy, bmesh, sys, math
from mathutils import Vector, Matrix, Euler

argv = sys.argv[sys.argv.index('--') + 1:]
WHO, POSE, VIEW, OUT = argv[0], argv[1], argv[2], argv[3]
SIZE = int(argv[4]) if len(argv) > 4 else 1400
OSCALE = float(argv[5]) if len(argv) > 5 else 2.4
CZ = float(argv[6]) if len(argv) > 6 else 1.0
R = math.radians

bpy.ops.wm.read_factory_settings(use_empty=True)
scene = bpy.context.scene
coll = scene.collection

MATS = {}
def mat(name, rgb):
    if name not in MATS:
        m = bpy.data.materials.new(name)
        m.diffuse_color = (*rgb, 1)
        MATS[name] = m
    return MATS[name]
IRON = lambda: mat('iron', (0.16, 0.17, 0.19))
IRON2 = lambda: mat('iron2', (0.26, 0.27, 0.29))
PLATE = lambda: mat('plate', (0.36, 0.37, 0.39))
DARK = lambda: mat('dark', (0.03, 0.03, 0.035))
CORE = lambda: mat('core', (1.0, 0.42, 0.05))
LAMP = lambda: mat('lamp', (1.0, 0.86, 0.45))
COMP = lambda: mat('comp', (0.55, 0.40, 0.22))
SNOW = lambda: mat('snow', (0.80, 0.82, 0.85))
MAN = lambda: mat('man', (0.45, 0.42, 0.38))

def obj_from_bm(name, bm, m, parent=None):
    me = bpy.data.meshes.new(name)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me)
    coll.objects.link(o)
    me.materials.append(m)
    if parent: o.parent = parent
    return o

def empty(name, loc=(0, 0, 0), rot=(0, 0, 0), parent=None):
    o = bpy.data.objects.new(name, None)
    coll.objects.link(o)
    o.location = loc; o.rotation_euler = rot
    if parent: o.parent = parent
    return o

def frustum(name, r1, r2, z0, z1, m, segs=12, parent=None, loc=(0, 0, 0), cap=True):
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=cap, segments=segs, radius1=r1, radius2=r2, depth=z1 - z0)
    bmesh.ops.translate(bm, verts=bm.verts, vec=(0, 0, (z0 + z1) / 2))
    o = obj_from_bm(name, bm, m, parent); o.location = loc
    return o

def box(name, size, loc, m, rot=(0, 0, 0), parent=None):
    bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1)
    bmesh.ops.scale(bm, verts=bm.verts, vec=size)
    o = obj_from_bm(name, bm, m, parent); o.location = loc; o.rotation_euler = rot
    return o

def sphere(name, r, loc, m, parent=None, sub=2):
    bm = bmesh.new()
    bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=r)
    o = obj_from_bm(name, bm, m, parent); o.location = loc
    return o

def rod(name, a, b, r, m, parent=None, segs=8):
    a, b = Vector(a), Vector(b)
    d = b - a
    bm = bmesh.new()
    bmesh.ops.create_cone(bm, cap_ends=True, segments=segs, radius1=r, radius2=r, depth=d.length)
    o = obj_from_bm(name, bm, m, parent)
    o.location = (a + b) / 2
    o.rotation_mode = 'QUATERNION'
    o.rotation_quaternion = Vector((0, 0, 1)).rotation_difference(d.normalized())
    return o

def ring(name, Rr, r, loc, m, rot=(0, 0, 0), teeth=0, parent=None, segs=24):
    bm = bmesh.new()
    prof = 4
    vs = []
    for i in range(segs):
        a = 2 * math.pi * i / segs
        row = []
        for j in range(prof):
            b = 2 * math.pi * j / prof + math.pi / 4
            rr = Rr + r * math.cos(b)
            row.append(bm.verts.new((rr * math.cos(a), rr * math.sin(a), r * math.sin(b))))
        vs.append(row)
    for i in range(segs):
        for j in range(prof):
            bm.faces.new((vs[i][j], vs[(i + 1) % segs][j], vs[(i + 1) % segs][(j + 1) % prof], vs[i][(j + 1) % prof]))
    o = obj_from_bm(name, bm, m, parent); o.location = loc; o.rotation_euler = rot
    for t in range(teeth):
        a = 2 * math.pi * t / teeth
        tt = box(name + '_t', (r * 2.2, r * 1.6, r * 1.4), ((Rr + r * 1.6) * math.cos(a), (Rr + r * 1.6) * math.sin(a), 0), m, rot=(0, 0, a), parent=o)
    return o

def arc_plate(name, r_top, r_bot, z_top, z_bot, az, width, m, thick=0.03, segs=4, parent=None, origin=None):
    """Curved rigid plate. az = centre azimuth in degrees, 0 = front (-Y), 90 = machine's left (+X is right, so 90 -> -X)... see azv()."""
    bm = bmesh.new()
    rows = []
    for i in range(segs + 1):
        a = R(az - width / 2 + width * i / segs)
        d = Vector((math.sin(a), -math.cos(a), 0))
        rows.append((bm.verts.new(d * r_top + Vector((0, 0, z_top))), bm.verts.new(d * r_bot + Vector((0, 0, z_bot))),
                     bm.verts.new(d * (r_top - thick) + Vector((0, 0, z_top))), bm.verts.new(d * (r_bot - thick) + Vector((0, 0, z_bot)))))
    for i in range(segs):
        a, b = rows[i], rows[i + 1]
        bm.faces.new((a[0], b[0], b[1], a[1])); bm.faces.new((a[2], a[3], b[3], b[2]))
        bm.faces.new((a[0], a[2], b[2], b[0])); bm.faces.new((a[1], b[1], b[3], a[3]))
    bm.faces.new((rows[0][0], rows[0][1], rows[0][3], rows[0][2]))
    bm.faces.new((rows[-1][0], rows[-1][2], rows[-1][3], rows[-1][1]))
    o = obj_from_bm(name, bm, m, parent)
    return o

def azv(az, r, z):
    a = R(az)
    return Vector((math.sin(a) * r, -math.cos(a) * r, z))

# ------------------------------------------------------------------ SWARM BELL
def build_bell(pose='walk', root_loc=(0, 0, 0), root_rot=(0, 0, 0), lit=True):
    root = empty('bell_root', root_loc, root_rot)
    body = empty('bell_body', parent=root)
    flare = {'stand': [0] * 6, 'walk': [20, -4, 20, -4, 20, -4], 'closed': [-6] * 6, 'flare': [62] * 6,
             'climb': [80, 35, 10, 10, 35, 80], 'dead': [8, 30, -4, 12, 40, 0]}[pose]
    if pose == 'walk':
        body.rotation_euler = (R(-5), R(5), 0)
    HZ, HR, L = 0.50, 0.27, 0.52
    for k in range(6):
        az = 30 + 60 * k
        hinge = empty('lame_hinge%d' % k, azv(az, HR, HZ), parent=body)
        hinge.rotation_euler = Euler((R(14 + flare[k]), 0, R(az + 180)), 'XYZ')
        # hinge local: +Y = outward, -Z = down the lame
        bm = bmesh.new()
        cols = 3
        rows = []
        for i in range(cols + 1):
            u = -1 + 2 * i / cols
            t = bm.verts.new((u * 0.15, -(u * u) * 0.035, 0.0))
            b = bm.verts.new((u * 0.215, -(u * u) * 0.05, -L))
            t2 = bm.verts.new((u * 0.15, -(u * u) * 0.035 - 0.03, 0.0))
            b2 = bm.verts.new((u * 0.215, -(u * u) * 0.05 - 0.03, -L))
            rows.append((t, b, t2, b2))
        for i in range(cols):
            a, b = rows[i], rows[i + 1]
            bm.faces.new((a[0], b[0], b[1], a[1])); bm.faces.new((a[2], a[3], b[3], b[2]))
            bm.faces.new((a[0], a[2], b[2], b[0])); bm.faces.new((a[1], b[1], b[3], a[3]))
        bm.faces.new((rows[0][0], rows[0][1], rows[0][3], rows[0][2]))
        bm.faces.new((rows[-1][0], rows[-1][2], rows[-1][3], rows[-1][1]))
        lame = obj_from_bm('lame%d' % k, bm, IRON2() if k % 2 else IRON(), hinge)
        # mould seam rib down the middle, two hook teeth at the lip, hinge knuckle
        box('rib', (0.025, 0.02, L * 0.92), (0, 0.012, -L * 0.5), IRON(), parent=hinge)
        for sx in (-0.12, 0.12):
            box('tooth', (0.07, 0.035, 0.09), (sx, -0.03, -L - 0.03), DARK(), rot=(R(20), 0, 0), parent=hinge)
        rod('knuckle', (-0.1, 0, 0), (0.1, 0, 0), 0.03, IRON(), parent=hinge)
    # waist ring, cage, core
    frustum('waist', 0.30, 0.30, 0.47, 0.53, IRON(), segs=12, parent=body)
    for k in range(6):
        p = azv(60 * k, 0.255, 0)
        box('bar%d' % k, (0.035, 0.035, 0.24), (p.x, p.y, 0.64), IRON(), rot=(0, 0, R(60 * k)), parent=body)
    sphere('core', 0.12, (0, 0, 0.64), CORE() if lit else DARK(), parent=body)
    frustum('cradle', 0.07, 0.11, 0.53, 0.56, IRON(), segs=8, parent=body)
    frustum('collar', 0.30, 0.30, 0.75, 0.80, IRON(), segs=12, parent=body)
    frustum('shoulder', 0.30, 0.13, 0.80, 1.00, IRON2(), segs=12, parent=body)
    for k in range(6):  # mould seams on the shoulder
        a, b = azv(60 * k, 0.305, 0.80), azv(60 * k, 0.135, 1.0)
        rod('seam', a, b, 0.012, IRON(), parent=body, segs=4)
    # crown = the head: a slotted sniffing drum, NOT a weak point
    frustum('crown', 0.105, 0.09, 1.00, 1.14, IRON(), segs=12, parent=body)
    for k in range(6):
        p = azv(60 * k + 30, 0.10, 1.07)
        box('slot', (0.03, 0.02, 0.09), p, DARK(), rot=(0, 0, R(60 * k + 30)), parent=body)
    frustum('cap', 0.12, 0.05, 1.14, 1.19, IRON2(), segs=12, parent=body)
    ring('loop', 0.05, 0.014, (0, 0, 1.23), IRON(), rot=(0, R(90), 0), parent=body, segs=12)
    # halo: toothed iron ring standing behind the crown
    ring('halo', 0.19, 0.016, (0, 0.13, 1.12), IRON2(), rot=(R(90), 0, 0), teeth=12, parent=body)
    rod('halo_strut', (0, 0.1, 0.95), (0, 0.13, 0.93 + 0.0), 0.012, IRON(), parent=body)
    rod('halo_strut2', (0, 0.13, 0.93), (0, 0.13, 0.95), 0.014, IRON(), parent=body)
    return root

# ------------------------------------------------------------------ SHEPHERD
def build_shep(pose='stand', root_loc=(0, 0, 0), root_rot=(0, 0, 0)):
    root = empty('shep_root', root_loc, root_rot)
    plates_on = pose != 'bare'
    # ---- walking frame (always there, seen when plates are off)
    box('pelvis', (0.46, 0.30, 0.20), (0, 0, 1.08), IRON(), parent=root)
    for sx in (-1, 1):
        hip = Vector((0.2 * sx, 0, 1.05)); knee = Vector((0.23 * sx, -0.14, 0.58)); ank = Vector((0.23 * sx, 0.06, 0.10))
        rod('thigh', hip, knee, 0.09, IRON2(), parent=root)
        rod('shin', knee, ank, 0.075, IRON2(), parent=root)
        rod('piston', hip + Vector((0, 0.1, -0.05)), knee + Vector((0, 0.09, 0.12)), 0.025, IRON(), parent=root)
        sphere('knee', 0.11, knee, IRON(), parent=root, sub=1)
        box('foot', (0.36, 0.62, 0.08), (0.25 * sx, -0.05, 0.04), IRON(), parent=root)
    rod('spine', (0, 0.05, 1.1), (0, 0.05, 2.05), 0.07, IRON(), parent=root)
    # walk drive (component) behind the pelvis
    rod('walk_drive', (-0.17, 0.24, 1.08), (0.17, 0.24, 1.08), 0.14, COMP(), parent=root, segs=10)
    # core cage, mid body
    for k in range(6):
        p = azv(60 * k + 30, 0.20, 1.38)
        box('cbar', (0.03, 0.03, 0.40), p, IRON(), parent=root)
    frustum('ccap0', 0.22, 0.22, 1.16, 1.20, IRON(), parent=root)
    frustum('ccap1', 0.22, 0.22, 1.56, 1.60, IRON(), parent=root)
    sphere('core', 0.15, (0, 0, 1.38), CORE(), parent=root)
    # shoulder beam
    rod('yoke', (-0.44, 0.02, 1.95), (0.44, 0.02, 1.95), 0.07, IRON(), parent=root)
    # striker motor (component), right shoulder. The machine's right is -X seen from the front view... we put it at +X.
    SH = Vector((0.46, 0.0, 1.95))
    rod('striker_motor', SH + Vector((-0.08, 0, 0)), SH + Vector((0.12, 0, 0)), 0.14, COMP(), parent=root, segs=10)
    # arm + staff by pose
    if pose == 'raise':
        elbow = SH + Vector((0.14, -0.10, 0.42)); hand = elbow + Vector((0.02, -0.22, 0.36)); staff_base = 0.95
    elif pose == 'strike':
        elbow = SH + Vector((0.12, -0.30, -0.30)); hand = elbow + Vector((0.02, -0.28, -0.22)); staff_base = 0.0
    else:
        elbow = SH + Vector((0.14, -0.22, -0.42)); hand = elbow + Vector((0.02, -0.30, 0.10)); staff_base = 0.0
    rod('upper_arm', SH + Vector((0.1, 0, 0)), elbow, 0.055, IRON2(), parent=root)
    rod('fore_arm', elbow, hand, 0.045, IRON2(), parent=root)
    sphere('elbow', 0.07, elbow, IRON(), parent=root, sub=1)
    box('fist', (0.12, 0.12, 0.16), hand, IRON(), parent=root)
    sx, sy = hand.x, hand.y
    rod('staff', (sx, sy, staff_base), (sx, sy, staff_base + 3.0), 0.03, IRON(), parent=root)
    frustum('ram', 0.10, 0.03, staff_base + 0.0, staff_base + 0.16, IRON2(), parent=root, loc=(sx, sy, 0), segs=8)
    # staff head: the tolling bell with a ring
    frustum('staff_bell', 0.13, 0.06, staff_base + 2.62, staff_base + 2.86, IRON2(), parent=root, loc=(sx, sy, 0), segs=10)
    ring('staff_ring', 0.11, 0.014, (sx, sy, staff_base + 3.02), IRON(), rot=(R(90), 0, 0), parent=root, segs=16)
    # lamp boom (left side, fixed: no second arm) + heat lamp (component)
    LS = Vector((-0.46, 0.0, 1.95)); tip = Vector((-0.50, -0.62, 2.02))
    rod('boom', LS, tip, 0.035, IRON(), parent=root)
    rod('chain', tip, tip + Vector((0, 0, -0.22)), 0.012, IRON(), parent=root, segs=4)
    LP = tip + Vector((0, 0, -0.36))
    sphere('lamp', 0.10, LP, LAMP(), parent=root)
    for k in range(4):
        p = LP + azv(90 * k + 45, 0.115, 0)
        box('lbar', (0.02, 0.02, 0.26), p, IRON(), parent=root)
    frustum('lcap', 0.14, 0.03, LP.z + 0.13, LP.z + 0.20, IRON2(), parent=root, loc=(LP.x, LP.y, 0), segs=8)
    frustum('lbase', 0.13, 0.13, LP.z - 0.15, LP.z - 0.12, IRON2(), parent=root, loc=(LP.x, LP.y, 0), segs=8)
    # head: tall slotted crown, NOT a weak point
    frustum('neck', 0.09, 0.09, 2.0, 2.12, IRON(), parent=root, loc=(0, 0.03, 0))
    frustum('crown', 0.15, 0.13, 2.12, 2.36, IRON2(), parent=root, loc=(0, 0.0, 0))
    frustum('mitre', 0.15, 0.02, 2.36, 2.68, IRON(), parent=root, segs=8)
    for k in range(8):
        p = azv(45 * k, 0.145, 2.24)
        box('slot', (0.03, 0.02, 0.15), p, DARK(), rot=(0, 0, R(45 * k)), parent=root)
    ring('halo', 0.42, 0.022, (0, 0.17, 2.32), IRON2(), rot=(R(90), 0, 0), teeth=24, parent=root, segs=32)
    rod('hstrut', (0, 0.08, 2.0), (0, 0.17, 1.92), 0.02, IRON(), parent=root)
    rod('hstrut2', (0, 0.17, 1.90), (0, 0.17, 1.92), 0.02, IRON(), parent=root)
    if not plates_on:
        return root
    # ---- plates (all rigid, all break off)
    P = PLATE()
    if pose != 'breast_off':
        arc_plate('breast', 0.33, 0.38, 1.86, 1.14, 0, 100, P, segs=5, parent=root)
        for dx in (-0.12, 0, 0.12):  # louvre slots: the core glow leaks through, bullets do not
            box('louvre', (0.035, 0.03, 0.36), (dx, -0.365 + abs(dx) * 0.16, 1.40), CORE(), parent=root)
    arc_plate('back', 0.33, 0.38, 1.86, 1.14, 180, 100, P, segs=5, parent=root)
    for az in (90, 270):
        arc_plate('flank', 0.33, 0.38, 1.80, 1.14, az, 72, IRON2(), segs=3, parent=root)
    for k in range(8):  # skirt
        az = 22.5 + 45 * k
        arc_plate('skirt%d' % k, 0.40, 0.66, 1.16, 0.22, az, 42, P if k % 2 else IRON2(), segs=2, parent=root)
        a, b = azv(az, 0.41, 1.14), azv(az, 0.67, 0.24)
        rod('sseam', a, b, 0.014, IRON(), parent=root, segs=4)
    frustum('waistband', 0.42, 0.42, 1.10, 1.18, IRON(), segs=16, parent=root)
    frustum('mantle', 0.40, 0.20, 1.84, 2.04, IRON2(), segs=12, parent=root)
    for sxn in (-1, 1):  # shoulder plates
        arc_plate('pauldron', 0.14, 0.33, 2.16, 1.66, 90 * sxn, 200, P, segs=6, parent=root).location = (0.30 * sxn, 0, 0)
    return root

# ------------------------------------------------------------------ man (scale only)
def build_man(loc=(0, 0, 0), rotz=0):
    root = empty('man', loc, (0, 0, rotz))
    m = MAN()
    for sx in (-1, 1):
        rod('leg', (0.11 * sx, 0, 0.0), (0.11 * sx, 0, 0.92), 0.085, m, parent=root)
        rod('arm', (0.26 * sx, 0, 1.45), (0.28 * sx, -0.08, 0.88), 0.06, m, parent=root)
    box('torso', (0.46, 0.27, 0.62), (0, 0, 1.22), m, parent=root)
    box('pack', (0.36, 0.22, 0.50), (0, 0.24, 1.28), m, parent=root)
    sphere('head', 0.12, (0, 0, 1.68), m, parent=root)
    rod('rifle', (0.18, -0.55, 1.18), (0.26, 0.15, 1.32), 0.03, DARK(), parent=root)
    return root

# ------------------------------------------------------------------ build
tq_target = (0, 0, 0.7)
if WHO == 'bell':
    build_bell(POSE, root_rot=(R(84), 0, R(20)) if POSE == 'dead' else (0, 0, 0), root_loc=(0, 0, 0.36) if POSE == 'dead' else (0, 0, 0), lit=POSE not in ('dead', 'closed'))
elif WHO == 'shep':
    build_shep(POSE)
elif WHO == 'scene_bell':
    SN = 0.28
    box('snow', (40, 40, 0.02), (0, 0, SN), SNOW())
    build_bell('walk', (0, 0, 0), (0, 0, R(0)))
    build_bell('walk', (-1.25, 1.5, 0), (0, 0, R(8)))
    build_bell('flare', (1.3, 1.2, 0), (0, 0, R(-14)))
    build_bell('closed', (-2.3, 3.4, -0.45), lit=False)
    build_man((1.9, -0.4, SN), R(150))
    tq_target = (0.2, 0.4, 0.85)
elif WHO == 'scene_shep':
    SN = 0.28
    box('snow', (40, 40, 0.02), (0, 0, SN), SNOW())
    build_shep(POSE if POSE in ('stand', 'raise', 'strike') else 'stand')
    build_bell('walk', (-1.5, -0.9, 0), (0, 0, R(10)))
    build_bell('closed', (1.9, -1.2, -0.5), lit=False)
    build_bell('closed', (2.6, 0.6, -0.55), lit=False)
    build_man((2.3, -1.9, SN), R(160))
    tq_target = (0.5, -0.4, 1.55)

# ------------------------------------------------------------------ camera + render
cam_d = bpy.data.cameras.new('cam'); cam = bpy.data.objects.new('cam', cam_d); coll.objects.link(cam); scene.camera = cam
if VIEW == 'tq':
    cam_d.lens = 50
    t = Vector(tq_target)
    dist = OSCALE
    cam.location = t + Vector((math.sin(R(-32)) * dist, -math.cos(R(-32)) * dist, dist * 0.16))
    d = t - cam.location
    cam.rotation_euler = d.to_track_quat('-Z', 'Y').to_euler()
else:
    cam_d.type = 'ORTHO'; cam_d.ortho_scale = OSCALE
    if VIEW == 'front': cam.location = (0, -20, CZ); cam.rotation_euler = (R(90), 0, 0)
    if VIEW == 'back': cam.location = (0, 20, CZ); cam.rotation_euler = (R(90), 0, R(180))
    if VIEW == 'side': cam.location = (20, 0, CZ); cam.rotation_euler = (R(90), 0, R(90))
    cam_d.clip_end = 100

scene.render.engine = 'BLENDER_WORKBENCH'
sh = scene.display.shading
sh.light = 'STUDIO'; sh.color_type = 'MATERIAL'
sh.show_cavity = True; sh.cavity_type = 'BOTH'; sh.curvature_ridge_factor = 1.2; sh.curvature_valley_factor = 1.4
sh.show_object_outline = True; sh.object_outline_color = (0, 0, 0)
sh.show_shadows = VIEW == 'tq'; sh.shadow_intensity = 0.35
sh.show_specular_highlight = False
scene.display.render_aa = '16'
scene.render.film_transparent = VIEW != 'tq'
if VIEW == 'tq':
    w = bpy.data.worlds.new('w'); scene.world = w; w.color = (0.62, 0.64, 0.67)
    scene.render.resolution_x = SIZE; scene.render.resolution_y = int(SIZE * 0.66)
else:
    scene.render.resolution_x = SIZE; scene.render.resolution_y = SIZE
scene.view_settings.view_transform = 'Standard'
scene.render.image_settings.file_format = 'PNG'
scene.render.filepath = OUT
bpy.ops.render.render(write_still=True)
print('WROTE', OUT)
