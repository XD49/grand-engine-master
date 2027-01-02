"""SHEPHERD-21: ARMOUR + HEAD + LAMP pass on the Crane, as STILLS FIRST. Builds the new parts in memory on a v10 .blend and renders through look21.py. Saves nothing.
  OPT=before|after|dead|off  VIEWS=...  blender -b <v10.blend> -P armour21.py -- <outdir> <prefix>
before = the model as it is.  after = new armour + hood + lamp.  dead = after, lamp shot out.  off = after, with the plates named in env HIDE shot off.
Director, 2 Jan: the armour "doesnt cover the core that much on where the armor meet"; the head "looks like no detail at all"; plates "look like a flat plain only. It need to protect or fit together more"; the lamp "should also match design to mecha ... it would be cool if we shoot its lamp".
Still eight shoot-off plates, same names and pivots: every new piece is added to the mesh of the plate it belongs to. New objects: Lamp_Head (the target), Lamp_Lens (lit), Lamp_Beam is NOT made (an effect for the game).
Body frame used here: x = the machine's left, u = up along the body, n = out of the belly (forward and down); origin = the core."""
import bpy, bmesh, sys, os, math
from mathutils import Vector
HERE = os.path.dirname(os.path.abspath(__file__)); OPT = os.environ.get('OPT', 'after'); scene = bpy.context.scene; scene.frame_set(0); bpy.context.view_layer.update()
O = bpy.data.objects; MAT = bpy.data.materials; C = O['Core'].matrix_world.translation.copy(); _a = math.radians(50.24)
X, U, N = Vector((1, 0, 0)), Vector((0, -math.cos(_a), math.sin(_a))), Vector((0, -math.sin(_a), -math.cos(_a)))
def Bf(x, u, n): return C + x * X + u * U + n * N
def tris(): return sum(len(p.vertices) - 2 for o in O if o.type == 'MESH' for p in o.data.polygons)
AUV = (0.385, 0.115, 0.545, 0.255)                                    # a plain bone white patch of the armour atlas (the old hood's top)
def _tri(v, lo, hi): w = hi - lo; t = (v % (2 * w)); return lo + (t if t <= w else 2 * w - t)
def hull(obj, mat, pts):
    """add the convex hull of world points to an object's mesh, with a material and box-mapped UVs"""
    o = O[obj]; me = o.data; mi = [m.name for m in me.materials].index(mat) if mat in [m.name for m in me.materials] else (me.materials.append(MAT[mat]) or len(me.materials) - 1)
    inv = o.matrix_world.inverted(); bm = bmesh.new(); bm.from_mesh(me); uv = bm.loops.layers.uv.verify(); vs = [bm.verts.new(inv @ Vector(p)) for p in pts]
    r = bmesh.ops.convex_hull(bm, input=vs); new = [f for f in r['geom'] if isinstance(f, bmesh.types.BMFace)]
    bmesh.ops.delete(bm, geom=[v for v in vs if v.is_valid and not v.link_faces], context='VERTS')
    for f in new:
        f.material_index = mi; f.smooth = False; nw = (o.matrix_world.to_3x3() @ f.normal).normalized(); ax = max(range(3), key=lambda i: abs(nw[i])); i0, i1 = [i for i in range(3) if i != ax]
        for l in f.loops:
            w = o.matrix_world @ l.vert.co
            l[uv].uv = (_tri(w[i0] * 0.42 + 0.07, AUV[0], AUV[2]), _tri(w[i1] * 0.42 + 0.03, AUV[1], AUV[3])) if mat == 'M_Crane_Armour' else (w[i0] * 0.5, w[i1] * 0.5)
    bm.to_mesh(me); bm.free(); me.update()
def slab(obj, mat, x, u, n, out, c=0.025):
    """a block in the body frame with its outer face chamfered. out = ('x'|'u'|'n', +1|-1): which face looks out"""
    ax = 'xun'.index(out[0]); r = [list(x), list(u), list(n)]; far = r[ax][1] if out[1] > 0 else r[ax][0]; near = r[ax][0] if out[1] > 0 else r[ax][1]; pts = []
    for d, ins in ((near, 0.0), (far - out[1] * c, 0.0), (far, c)):
        t = [i for i in range(3) if i != ax]
        for a in (r[t[0]][0] + ins, r[t[0]][1] - ins):
            for b in (r[t[1]][0] + ins, r[t[1]][1] - ins):
                q = [0, 0, 0]; q[ax] = d; q[t[0]] = a; q[t[1]] = b; pts.append(Bf(*q))
    hull(obj, mat, pts)
def box(obj, mat, x, u, n): hull(obj, mat, [Bf(a, b, c_) for a in x for b in u for c_ in n])
def wbox(obj, mat, lo, hi): hull(obj, mat, [Vector((a, b, c_)) for a in (lo[0], hi[0]) for b in (lo[1], hi[1]) for c_ in (lo[2], hi[2])])
def rod(obj, mat, p, q, r, segs=6, r2=None):
    p, q = Vector(p), Vector(q); d = (q - p).normalized(); s = d.orthogonal().normalized(); t = d.cross(s)
    hull(obj, mat, [e + rr * (math.cos(2 * math.pi * i / segs) * s + math.sin(2 * math.pi * i / segs) * t) for e, rr in ((p, r), (q, r if r2 is None else r2)) for i in range(segs)])
HIPX = float(os.environ.get('HIPX', 0.99)); TOPY = float(os.environ.get('TOPY', -0.34)); RIMX = float(os.environ.get('RIMX', -0.64)); RIM0, RIM1, PAN0, PAN1 = [int(os.environ.get(k, d)) for k, d in (('RIM0', 28), ('RIM1', 332), ('PAN0', 85), ('PAN1', 316))]
ARM, STEEL, GLOW, MOD = 'M_Crane_Armour', 'M_Crane_Frame', 'M_Crane_Glow', 'M_Crane_Module'
def build():
    F, K, FR, FL, HD, SG = 'Plate_2_BodyFront', 'Plate_3_BodyBack', 'Plate_4_FlankRight', 'Plate_5_FlankLeft', 'Plate_1_Hood', 'Plate_6_ShoulderGuard'
    # ---------------- 2 BODY FRONT: side lips that wrap the corner in front of the flank plates, a stepped gorget up under the hood, an apron below
    for s in (-1, 1):
        slab(F, ARM, sorted((s * 0.42, s * 0.665)), (-0.62, 0.62), (0.435, 0.62), ('x', s), 0.04)
        for u_ in (-0.46, -0.16, 0.16, 0.46): box(F, STEEL, sorted((s * 0.655, s * 0.69)), (u_ - 0.03, u_ + 0.03), (0.48, 0.54))               # bolt line
    slab(F, ARM, (-0.43, 0.43), (0.58, 0.93), (0.40, 0.585), ('n', 1), 0.04); slab(F, ARM, (-0.35, 0.35), (0.87, 1.12), (0.33, 0.50), ('n', 1), 0.035)
    slab(F, ARM, (-0.41, 0.41), (-0.96, -0.60), (0.38, 0.57), ('n', 1), 0.04)
    box(F, STEEL, (-0.07, 0.07), (0.70, 0.84), (0.585, 0.615)); box(F, STEEL, (-0.30, -0.22), (-0.86, -0.72), (0.57, 0.60)); box(F, STEEL, (0.22, 0.30), (-0.86, -0.72), (0.57, 0.60))      # latch, two bolts heads
    for x_ in (-0.24, 0.24): box(F, STEEL, (x_ - 0.02, x_ + 0.02), (0.62, 0.90), (0.585, 0.60))                                              # ribs on the gorget
    # ---------------- 3 BODY BACK: the same lips behind the flank plates, a step up to the hood's hinge, a tail step
    for s in (-1, 1):
        slab(K, ARM, sorted((s * 0.42, s * 0.62)), (-0.68, 0.70), (-0.62, -0.435), ('x', s), 0.04)
        for u_ in (-0.50, -0.18, 0.18, 0.50): box(K, STEEL, sorted((s * 0.61, s * 0.645)), (u_ - 0.03, u_ + 0.03), (-0.55, -0.49))
    slab(K, ARM, (-0.41, 0.41), (0.68, 1.08), (-0.59, -0.40), ('n', -1), 0.04); slab(K, ARM, (-0.41, 0.41), (-1.00, -0.68), (-0.59, -0.40), ('n', -1), 0.04)
    for x_ in (-0.26, 0.0, 0.26): box(K, STEEL, (x_ - 0.02, x_ + 0.02), (0.72, 1.04), (-0.605, -0.59))
    # ---------------- 4, 5 FLANKS: longer up and down (stepped), hinge barrels on the back edge, a latch over the front lip
    for P_, s in ((FR, -1), (FL, 1)):
        slab(P_, ARM, sorted((s * 0.47, s * 0.585)), (0.58, 1.00), (-0.385, 0.385), ('x', s), 0.035); slab(P_, ARM, sorted((s * 0.47, s * 0.585)), (-0.82, -0.40), (-0.385, 0.385), ('x', s), 0.035)
        for u0, u1 in ((-0.34, -0.12), (0.26, 0.48)): rod(P_, STEEL, Bf(s * 0.645, u0, -0.40), Bf(s * 0.645, u1, -0.40), 0.05)                 # hinge barrels
        box(P_, STEEL, sorted((s * 0.63, s * 0.70)), (-0.03, 0.11), (0.30, 0.47)); box(P_, STEEL, sorted((s * 0.585, s * 0.61)), (0.66, 0.92), (-0.05, 0.05)); box(P_, STEEL, sorted((s * 0.585, s * 0.61)), (-0.74, -0.48), (-0.05, 0.05))
        # the thin glowing seam at each corner belongs to the frame: it stays when the plates are shot off
        box('Cage', GLOW, sorted((s * 0.50, s * 0.575)), (-0.56, 0.58), (0.398, 0.428)); box('Cage', GLOW, sorted((s * 0.50, s * 0.575)), (-0.60, 0.64), (-0.428, -0.398))
    # ---------------- 6 SHOULDER GUARD: was one thin sheet. A second layer, a hub cap, a bolt ring
    cu, cn, x0 = 0.845, 0.035, -1.36
    def disc(mat, r, xa, xb, segs=8, rot=0.0): hull(SG, mat, [Bf(xx, cu + rr * math.cos(rot + 2 * math.pi * i / segs), cn + rr * math.sin(rot + 2 * math.pi * i / segs)) for xx, rr in ((xa, r), (xb, r * 0.9)) for i in range(segs)])
    disc(ARM, 0.52, x0, x0 - 0.06, 8, math.pi / 8); disc(STEEL, 0.17, x0 - 0.06, x0 - 0.11, 8)
    for i in range(8): a = 2 * math.pi * (i + 0.5) / 8; box(SG, STEEL, (x0 - 0.025, x0), (cu + 0.62 * math.cos(a) - 0.03, cu + 0.62 * math.cos(a) + 0.03), (cn + 0.62 * math.sin(a) - 0.03, cn + 0.62 * math.sin(a) + 0.03))
    # ---------------- 7, 8 HIP GUARDS: a hinge across the top that says how they hang
    for P_, s in (('Plate_7_HipGuardLeft', 1), ('Plate_8_HipGuardRight', -1)):
        xg = 1.30 if s > 0 else -1.22; rod(P_, STEEL, (xg + s * 0.02, -0.42, 2.33), (xg + s * 0.02, 0.42, 2.33), 0.06)
        for y_ in (-0.30, 0.30): wbox(P_, STEEL, (min(xg, xg + s * 0.09), y_ - 0.06, 2.12), (max(xg, xg + s * 0.09), y_ + 0.06, 2.36))
    # ---------------- SHEPHERD-21b: "The armor should protect weak point from many angle". The hip guards get returns that wrap the drive; the shoulder guard gets a rim
    if os.environ.get('WRAP', '1') == '1':
        for P_, s in (('Plate_7_HipGuardLeft', 1), ('Plate_8_HipGuardRight', -1)):
            xo = 1.30 if s > 0 else -1.22; xi = s * HIPX
            for f in (-1, 1):                                                                                                                   # front and back returns
                hull(P_, ARM, [Vector((x_, f * y_, z_)) for x_, y_, z_ in ((xo, 0.64, 1.02), (xo, 0.64, 2.40), (xo, 0.76, 1.10), (xo, 0.76, 2.36), (xi, 0.66, 1.26), (xi, 0.66, 2.40), (xi, 0.76, 1.32), (xi, 0.76, 2.36))])
                for z_ in (1.45, 1.85, 2.22): wbox(P_, STEEL, (min(xo, xi) + 0.06, min(f * 0.76, f * 0.785), z_ - 0.03), (max(xo, xi) - 0.06, max(f * 0.76, f * 0.785), z_ + 0.03))
            hull(P_, ARM, [Vector((x_, y_, z_)) for x_ in (xo, xi) for y_, z_ in ((-0.76, 2.36), (-0.70, 2.47), (TOPY, 2.47), (TOPY, 2.38), (-0.76, 2.30))])    # top return, in front of the stack
            hull(P_, ARM, [Vector((x_, y_, z_)) for x_ in (xo, xi) for y_, z_ in ((0.76, 2.36), (0.70, 2.47), (0.69, 2.47), (0.69, 2.38), (0.76, 2.30))]) if False else None
        for i in range(RIM0, RIM1, 29):                                                                                                        # a cowl round the arm drive, open only where the arm leaves it. In the real build plate 6 turns WITH the upper arm
            a0, a1 = math.radians(i), math.radians(min(i + 29, RIM1))
            hull(SG, ARM, [Bf(xx, cu + rr * math.cos(a), cn + rr * math.sin(a)) for a in (a0, a1) for xx, rr in ((x0, 0.69), (x0, 0.78), (RIMX, 0.69), (RIMX, 0.76))])
            am = (a0 + a1) / 2; box(SG, STEEL, (x0 + 0.10, x0 + 0.16), (cu + 0.785 * math.cos(am) - 0.03, cu + 0.785 * math.cos(am) + 0.03), (cn + 0.785 * math.sin(am) - 0.03, cn + 0.785 * math.sin(am) + 0.03))
    # ---------------- 1 HOOD: a new head. Same outline; a sensor slit, a brow, a jaw, cheek vents, a bolted cover, a hinge, a dark rim
    me = O[HD].data; bm = bmesh.new(); bm.to_mesh(me); bm.free()                                                                                 # the old 64-triangle cowl goes
    sh = [(1.11, 0.30, 0.32), (1.11, -0.40, 0.32), (1.40, -0.30, 0.25), (1.64, 0.10, 0.13), (1.52, 0.62, 0.09), (1.16, 0.52, 0.28)]
    hull(HD, ARM, [Bf(s * w, u, n) for u, n, w in sh for s in (-1, 1)])                                                                          # the shell
    hull(HD, ARM, [Bf(s * w, u, n) for u, n, w in ((1.18, -0.44, 0.06), (1.48, -0.36, 0.05), (1.78, 0.10, 0.035), (1.66, 0.80, 0.03), (1.54, 0.64, 0.05), (1.24, -0.32, 0.06)) for s in (-1, 1)])     # the crest
    hull(HD, STEEL, [Bf(s * w, u, n) for u, n, w in ((1.27, 0.55, 0.275), (1.40, 0.585, 0.215), (1.27, 0.615, 0.25), (1.40, 0.645, 0.195), (1.27, 0.50, 0.275), (1.40, 0.50, 0.215)) for s in (-1, 1)])  # the sensor slit: a dark band across the face
    hull(HD, MOD, [Bf(s * w, u, n) for u, n, w in ((1.305, 0.635, 0.19), (1.37, 0.655, 0.17), (1.305, 0.55, 0.19), (1.37, 0.55, 0.17)) for s in (-1, 1)])                                            # its glass
    hull(HD, ARM, [Bf(s * w, u, n) for u, n, w in ((1.385, 0.50, 0.23), (1.385, 0.665, 0.215), (1.56, 0.70, 0.12), (1.60, 0.40, 0.16), (1.42, 0.69, 0.20)) for s in (-1, 1)])                       # the brow, over the slit
    hull(HD, ARM, [Bf(s * w, u, n) for u, n, w in ((1.10, 0.40, 0.33), (1.10, 0.60, 0.30), (1.30, 0.645, 0.25), (1.30, 0.45, 0.29), (1.16, 0.635, 0.29)) for s in (-1, 1)])                         # the jaw, under it
    for s in (-1, 1):
        hull(HD, ARM, [Bf(s * w, u, n) for u, n, w in ((1.14, 0.40, 0.33), (1.14, -0.30, 0.33), (1.40, -0.24, 0.30), (1.33, 0.50, 0.30), (1.17, 0.36, 0.40), (1.17, -0.26, 0.40), (1.36, -0.20, 0.36), (1.30, 0.44, 0.36))])   # cheek plate
        for k in range(4): box(HD, STEEL, sorted((s * 0.395, s * 0.43)), (1.19, 1.34), (-0.17 + k * 0.10, -0.115 + k * 0.10))                                 # cheek vent, three slats
        rod(HD, STEEL, Bf(s * 0.30, 1.10, -0.43), Bf(s * 0.12, 1.10, -0.43), 0.05)                                                               # hinge barrels at the back: it tips up and off
        box(HD, STEEL, sorted((s * 0.40, s * 0.43)), (1.19, 1.23), (0.28, 0.34)); box(HD, STEEL, sorted((s * 0.40, s * 0.43)), (1.19, 1.23), (-0.24, -0.18))                # cheek bolts
    hull(HD, ARM, [Bf(s * w, u + du, n + dn) for u, n, w in ((1.16, -0.40, 0.20), (1.39, -0.32, 0.18), (1.55, -0.06, 0.12)) for s in (-1, 1) for du, dn in ((0, 0), (0.03, -0.04))])              # bolted cover on the top
    for u, n, w in ((1.19, -0.43, 0.17), (1.38, -0.355, 0.15)):
        for s in (-1, 1): box(HD, STEEL, (s * w - 0.02, s * w + 0.02), (u, u + 0.04), (n - 0.03, n + 0.005))
    hull(HD, STEEL, [Bf(s * w, u + du, n + dn) for u, n, w in ((1.40, -0.31, 0.255), (1.45, -0.225, 0.235)) for s in (-1, 1) for du, dn in ((0, 0), (0.025, -0.03))])              # a dark groove across the top
    hull(HD, STEEL, [Bf(s * w, u, n) for u, n, w in ((1.085, 0.32, 0.335), (1.085, -0.42, 0.335), (1.115, 0.32, 0.335), (1.115, -0.42, 0.335)) for s in (-1, 1)])                                   # dark rim under the shell
    # ---------------- THE LAMP: the iron cage lantern becomes a crane work light on a drop boom. Censer = boom + yoke (stays); Lamp_Head = the target; Lamp_Lens = the light
    cz = O['Censer']; P = cz.matrix_world.translation.copy(); me = cz.data; bm = bmesh.new(); bm.to_mesh(me); bm.free()
    if 'Censer_Fire' in O: bpy.data.objects.remove(O['Censer_Fire'], do_unlink=True)
    H = P + Vector((0, 0, -1.78)); d = Vector((0, -math.cos(math.radians(18)), -math.sin(math.radians(18)))); sx = Vector((1, 0, 0)); up = sx.cross(d)
    wbox('Censer', STEEL, P + Vector((-0.11, -0.09, -0.14)), P + Vector((0.11, 0.09, 0.0)))                                                   # top bracket
    for s in (-1, 1): rod('Censer', STEEL, P + Vector((s * 0.07, 0, -0.12)), H + Vector((s * 0.33, 0, 0.46)), 0.03, 4)                       # two boom rods, spreading
    wbox('Censer', STEEL, P + Vector((-0.16, -0.025, -0.95)), P + Vector((0.16, 0.025, -0.89)))                                               # cross brace
    wbox('Censer', STEEL, H + Vector((-0.37, -0.04, 0.42)), H + Vector((0.37, 0.04, 0.50)))                                                   # yoke bar
    for s in (-1, 1): hull('Censer', STEEL, [H + Vector((s * a, b, c_)) for a in (0.335, 0.375) for b, c_ in ((-0.05, 0.44), (0.05, 0.44), (-0.07, -0.06), (0.07, -0.06))]); rod('Censer', STEEL, H + Vector((s * 0.27, 0, 0)), H + Vector((s * 0.41, 0, 0)), 0.055)   # yoke arms + pivot pins
    cab = [P + Vector((0.0, 0.07, -0.10)), P + Vector((0.03, 0.16, -0.70)), P + Vector((-0.02, 0.10, -1.25)), H - 0.40 * d + 0.18 * up, H - 0.32 * d + 0.05 * up]
    for a, b in zip(cab, cab[1:]): rod('Censer', MOD, a, b, 0.022, 4)                                                                         # the cable, sagging down the boom into the back of the head
    def child(name, parent, at):
        m = bpy.data.meshes.new(name); m.uv_layers.new(name='UVMap'); o = bpy.data.objects.new(name, m); scene.collection.objects.link(o); bpy.context.view_layer.update(); o.parent = O[parent]; o.matrix_parent_inverse = O[parent].matrix_world.inverted(); o.location = at; bpy.context.view_layer.update(); return o
    if os.environ.get('WRAP', '1') == '1':
        child('Drive_Pan', 'Hips', Vector((0.88, 0, 1.83)))
        # the walk drive sits in a steel pan on the hips (frame, stays): a back disc and a rim, open below where the thigh swings
        Z0 = 1.83; pt = lambda x_, r_, t_: Vector((x_, r_ * math.sin(math.radians(t_)), Z0 - r_ * math.cos(math.radians(t_))))
        hull('Drive_Pan', STEEL, [pt(x_, 0.63, t_) for x_ in (0.865, 0.895) for t_ in range(0, 360, 30)])
        for t_ in range(PAN0, PAN1, 33): hull('Drive_Pan', STEEL, [pt(x_, r_, t2) for t2 in (t_, min(t_ + 33, PAN1)) for x_ in (0.865, 0.985) for r_ in (0.60, 0.655)])
    child('Lamp_Head', 'Censer', H); child('Lamp_Lens', 'Lamp_Head', H + 0.26 * d)
    def ring(obj, mat, t0, r0, t1, r1, segs=8): hull(obj, mat, [H + t * d + r * (math.cos(2 * math.pi * (i + 0.5) / segs) * sx + math.sin(2 * math.pi * (i + 0.5) / segs) * up) for t, r in ((t0, r0), (t1, r1)) for i in range(segs)])
    ring('Lamp_Head', STEEL, -0.20, 0.27, 0.22, 0.27); ring('Lamp_Head', STEEL, 0.22, 0.30, 0.25, 0.30); ring('Lamp_Head', MOD, -0.33, 0.15, -0.20, 0.23)      # drum, bezel, back cap
    for t in (-0.15, -0.06, 0.03): ring('Lamp_Head', STEEL, t, 0.33, t + 0.025, 0.33)                                                        # cooling fins
    hull('Lamp_Head', STEEL, [H + t * d + a * sx + b * up for t, a, b in ((0.18, -0.31, 0.12), (0.18, 0.31, 0.12), (0.18, -0.21, 0.33), (0.18, 0.21, 0.33), (0.52, -0.29, 0.25), (0.52, 0.29, 0.25), (0.52, -0.20, 0.31), (0.52, 0.20, 0.31))])    # visor over the lens
    hull('Lamp_Head', STEEL, [H + t * d + a * sx + b * up for t in (-0.12, 0.12) for a in (-0.11, 0.11) for b in (-0.26, -0.37)])            # a box under it: the ballast
    ring('Lamp_Lens', 'M_Crane_Fire', 0.252, 0.255, 0.268, 0.21)
    for n_ in ('Censer', 'Lamp_Head', 'Lamp_Lens'): o_ = O[n_]; c_ = [o_.matrix_world @ v.co for v in o_.data.vertices]; print('LAMP', n_, [round(x, 2) for x in o_.matrix_world.translation], [round(min(p[i] for p in c_), 2) for i in range(3)], [round(max(p[i] for p in c_), 2) for i in range(3)], o_.hide_render)
    if OPT == 'dead': O['Lamp_Lens'].data.materials[0] = MAT[MOD]
T0 = tris()
if OPT != 'before':
    build(); per = {o.name: sum(len(p.vertices) - 2 for p in o.data.polygons) for o in O if o.type == 'MESH'}
    print('ARMOUR21 tris before %d after %d' % (T0, tris()), {k: per[k] for k in sorted(per) if k.startswith(('Plate_', 'Lamp', 'Censer', 'Cage'))})
else: print('ARMOUR21 tris before %d' % T0)
if not os.environ.get('NOLOOK'): exec(compile(open(os.path.join(HERE, 'look21.py'), encoding='utf-8').read(), 'look21.py', 'exec'), dict(__name__='__main__', __file__=os.path.join(HERE, 'look21.py')))
