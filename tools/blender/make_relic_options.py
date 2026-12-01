# Grey-box (stage 0) relic redesign options for the Grand Engine.
# Art Director, 2026-12-01. Builds NEW PH_ files only; never opens or edits the director's relic files.
# Run: blender -b --factory-startup --python tools/blender/make_relic_options.py -- <opt 1..4|all>
# Output: ArtSource/Relic/Options/PH_RelicOpt<n>_<Name>_s0_v01.blend + renders/*.png
import bpy, bmesh, math, os, sys
from mathutils import Vector, Matrix, Quaternion

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "ArtSource", "Relic", "Options")
VER = "v02"

# ---------- palette (Art Style Guide v0) ----------
def lin(h):
    c = [int(h[i:i + 2], 16) / 255 for i in (1, 3, 5)]
    return [x / 12.92 if x <= 0.04045 else ((x + 0.055) / 1.055) ** 2.4 for x in c] + [1]

PAL = dict(steel="#6B6E78", steel_hi="#8E9199", steel_lo="#4C4F57", blued="#4E5A6E", burnished="#A39784",
           dust="#7A6C5A", stone="#857B6C", ember="#FF7A26", heat="#FFD98A", liner="#3A3A40", mouth="#404040",
           pit="#8A3A10", bone="#E6DDC8", player="#EDEDED", belt="#55575C", brass="#D8A24A")
MATS = {}
def mat(key):
    if key not in MATS:
        m = bpy.data.materials.new("PH_" + key)
        m.diffuse_color = lin(PAL[key])
        m.roughness = 0.6
        MATS[key] = m
    return MATS[key]

# ---------- mesh helpers (parts are (verts, faces) in world space) ----------
def p_box(mn, mx):
    (x0, y0, z0), (x1, y1, z1) = mn, mx
    v = [(x0, y0, z0), (x1, y0, z0), (x1, y1, z0), (x0, y1, z0), (x0, y0, z1), (x1, y0, z1), (x1, y1, z1), (x0, y1, z1)]
    f = [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]
    return v, f

def p_cyl(a, b, r, n=12, r2=None):
    a, b = Vector(a), Vector(b); d = b - a
    q = Vector((0, 0, 1)).rotation_difference(d.normalized())
    r2 = r if r2 is None else r2
    v = []
    for z, rr in ((0, r), (d.length, r2)):
        for i in range(n):
            t = 2 * math.pi * (i + 0.5) / n
            v.append(tuple(a + q @ Vector((rr * math.cos(t), rr * math.sin(t), z))))
    f = [tuple(range(n - 1, -1, -1)), tuple(range(n, 2 * n))]
    f += [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)]
    return v, f

def p_ring(c, axis, r_out, r_in, w, n=24):
    """flat ring (rim) centred at c, axis = 'x'|'y'|'z'"""
    c = Vector(c); ax = {"x": Vector((1, 0, 0)), "y": Vector((0, 1, 0)), "z": Vector((0, 0, 1))}[axis]
    q = Vector((0, 0, 1)).rotation_difference(ax)
    v = []
    for z in (-w / 2, w / 2):
        for rr in (r_out, r_in):
            for i in range(n):
                t = 2 * math.pi * i / n
                v.append(tuple(c + q @ Vector((rr * math.cos(t), rr * math.sin(t), z))))
    O0, I0, O1, I1 = 0, n, 2 * n, 3 * n
    f = []
    for i in range(n):
        j = (i + 1) % n
        f += [(O0 + i, O0 + j, O1 + j, O1 + i), (I0 + j, I0 + i, I1 + i, I1 + j),
              (O0 + j, O0 + i, I0 + i, I0 + j), (O1 + i, O1 + j, I1 + j, I1 + i)]
    return v, f

def obj(name, parts, key, origin=(0, 0, 0), coll=None):
    V, F = [], []
    o = Vector(origin)
    for v, f in parts:
        k = len(V); V += [tuple(Vector(p) - o) for p in v]; F += [tuple(i + k for i in fc) for fc in f]
    me = bpy.data.meshes.new(name); me.from_pydata(V, [], F); me.update()
    me.materials.append(mat(key))
    ob = bpy.data.objects.new(name, me); ob.location = o
    (coll or bpy.context.scene.collection).objects.link(ob)
    return ob

def empty(name, loc, coll, size=0.3):
    e = bpy.data.objects.new(name, None); e.empty_display_size = size; e.location = loc
    coll.objects.link(e); return e

def bake_bool(ob, cutters, op="DIFFERENCE"):
    for c in cutters:
        m = ob.modifiers.new("b", "BOOLEAN"); m.operation = op; m.object = c
        m.solver = "EXACT"; m.use_self = True; m.use_hole_tolerant = True; m.material_mode = "TRANSFER"
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(ob.evaluated_get(dg))
    ob.modifiers.clear(); old = ob.data; ob.data = me; bpy.data.meshes.remove(old)

def cutter(parts, key):
    c = obj("_cut", parts, key); c.hide_render = True; c.hide_viewport = True; return c

# ---------- options ----------
BORE, THROW, ROD = 1.2, 0.9, 3.2
OPTS = {
    1: dict(name="FrontCrank", title="Front Crank", crank_z=4.0, deck=1.4, ys=[-12.5, -10.5, -8.5, -6.5],
            crank_y=(-14.0, -3.0), fly=(-3.6, 2.5, 0.6, "disc"), centre="gear", exhaust="towers",
            nose="handcrank", hole=4.4, mouths=[6, 8, 10, 12]),
    2: dict(name="FlywheelThrone", title="Flywheel Throne", crank_z=4.0, deck=1.4, ys=[-5.0, -7.0, -9.0, -11.0],
            crank_y=(-13.1, -2.2), fly=(-13.1, 3.5, 0.8, "spoked"), centre="gear_small", exhaust="towers",
            nose="barring", hole=4.4, mouths=[6, 8, 10, 12]),
    3: dict(name="ExhaustSpire", title="Exhaust Spire", crank_z=4.0, deck=1.4, ys=[-12.5, -10.5, -8.5, -6.5],
            crank_y=(-14.0, -3.3), fly=(-3.6, 2.0, 0.6, "disc"), centre="chimney", exhaust="chimney",
            nose="handcrank", hole=4.4, mouths=[10, 12]),
    4: dict(name="OldIron", title="Old Iron", crank_z=3.2, deck=1.4, ys=[-12.5, -10.5, -8.5, -6.5],
            crank_y=(-14.0, -3.3), fly=(-3.6, 3.0, 0.5, "spoked"), centre="gear", exhaust="towers",
            nose="handcrank", hole=4.4, mouths=[6, 8, 10, 12], inverted=True),
}

def build(n):
    O = OPTS[n]
    bpy.ops.wm.read_factory_settings(use_empty=True)
    MATS.clear()
    sc = bpy.context.scene
    arm = bpy.data.collections.new("Arm_S"); sc.collection.children.link(arm)
    shared = bpy.data.collections.new("Shared"); sc.collection.children.link(shared)
    cz, deck, ys = O["crank_z"], O["deck"], O["ys"]
    inv = O.get("inverted", False)
    hw = BORE / 2 + 0.45                         # block half width
    yo, yi = min(ys) - 1.0, max(ys) + 1.0        # block ends
    # cylinder vertical span
    if inv:
        xh = cz + THROW + ROD                    # crosshead pin at TDC
        cyl0, cyl1 = xh + 1.2, xh + 1.2 + THROW * 2 + 1.2
    else:
        cyl0, cyl1 = cz + THROW + 0.3, cz + THROW + ROD + 1.0
    head = cyl1 + 0.6

    # ----- Block (static casing) -----
    parts = []
    if inv:
        parts.append(p_box((-hw, yo, cyl0), (hw, yi, cyl1)))                 # cylinder block up top
        parts.append(p_box((-hw - 0.4, yo - 0.2, cyl0 - 0.5), (hw + 0.4, yi + 0.2, cyl0)))  # entablature
        parts.append(p_box((-hw * 0.8, yo, cyl1), (hw * 0.8, yi, head)))        # heads
        parts.append(p_box((-1.6, yo - 0.3, 0), (1.6, yi + 0.3, cz - THROW - 0.4)))  # bed plate
        for y in ys + [yo, yi]:                                                  # A-frame legs
            for s in (-1, 1):
                parts.append(p_cyl((s * 1.9, y, 0), (s * (hw + 0.1), y, cyl0 - 0.5), 0.22, 6))
        for y in ys:                                                             # crosshead guides
            for s in (-1, 1):
                parts.append(p_box((s * 0.42 - 0.08, y - 0.15, cz + 1.2), (s * 0.42 + 0.08, y + 0.15, cyl0 - 0.5)))
    else:
        parts.append(p_box((-hw - 0.3, yo, deck - 0.1), (hw + 0.3, yi, cz + THROW + 0.4)))  # crankcase
        parts.append(p_box((-hw, yo, cz + THROW + 0.4), (hw, yi, cyl1)))                  # cylinder block
        parts.append(p_box((-hw * 0.85, yo, cyl1), (hw * 0.85, yi, head)))                # heads
        for y in ys:                                                                       # relief doors
            parts.append(p_box((-hw - 0.36, y - 0.45, deck + 0.3), (-hw - 0.29, y + 0.45, cz + 0.3)))
    block = obj("Block", parts, "steel", (0, (yo + yi) / 2, 0), arm)
    cuts = [cutter([p_cyl((0, y, cyl0 - (0 if inv else 0.4)), (0, y, cyl1 - 0.2), BORE / 2, 12) for y in ys], "liner")]
    if not inv:
        cuts.append(cutter([p_box((-hw + 0.05, yo + 0.3, deck + 0.2), (hw - 0.05, yi - 0.3, cz + THROW + 0.45))], "liner"))
    bake_bool(block, cuts)

    # ----- crank, pins, flywheel -----
    c0, c1 = O["crank_y"]
    cparts = [p_cyl((0, c0, cz), (0, c1, cz), 0.28, 10)]
    pins = []
    for i, y in enumerate(ys):
        ang = 0 if i in (0, 3) else math.pi                      # 0,180,180,0 (straight 4)
        pz = cz + THROW * math.cos(ang)
        pins.append((0, y, pz))
        for dy in (-0.45, 0.45):
            cparts.append(p_box((-0.35, y + dy - 0.12, min(cz, pz) - 0.35), (0.35, y + dy + 0.12, max(cz, pz) + 0.35)))
        cparts.append(p_cyl((0, y - 0.45, pz), (0, y + 0.45, pz), 0.22, 8))
    crank = obj("Crank", cparts, "steel_hi", (0, c0, cz), arm)
    fy, fr, fw, fkind = O["fly"]
    if fkind == "disc":
        fparts = [p_cyl((0, fy - fw / 2, cz), (0, fy + fw / 2, cz), fr, 24)]
    else:
        fparts = [p_ring((0, fy, cz), "y", fr, fr - 0.45, fw, 32), p_cyl((0, fy - fw, cz), (0, fy + fw, cz), 0.6, 12)]
        for k in range(6):
            t = k * math.pi / 3
            fparts.append(p_cyl((0, fy, cz), (math.cos(t) * (fr - 0.3), fy, cz + math.sin(t) * (fr - 0.3)), 0.14, 6))
    fly = obj("Flywheel", fparts, "steel_hi", (0, fy, cz), arm)
    if fkind == "spoked" and O["nose"] == "barring":              # barring holes in the rim
        holes = [p_box((math.cos(k * math.pi / 8) * (fr - 0.22) - 0.08, fy - fw / 2 - 0.02, cz + math.sin(k * math.pi / 8) * (fr - 0.22) - 0.08),
                       (math.cos(k * math.pi / 8) * (fr - 0.22) + 0.08, fy + fw / 2 + 0.02, cz + math.sin(k * math.pi / 8) * (fr - 0.22) + 0.08)) for k in range(16)]
        obj("BarringHoles", holes, "steel_lo", (0, fy, cz), arm)

    # ----- pistons + rods -----
    for i, (y, pin) in enumerate(zip(ys, pins)):
        wz = pin[2] + ROD                                          # wrist / crosshead pin, straight above the crank
        if inv:
            pp = [p_box((-0.4, y - 0.3, wz - 0.25), (0.4, y + 0.3, wz + 0.25))]          # crosshead = Piston_n (GM rig tip)
            top = cyl0 + 0.4 + (pin[2] - (cz - THROW))
            obj("PistonRod_%d" % (i + 1), [p_cyl((0, y, wz), (0, y, top), 0.1, 6)], "steel_hi", (0, y, wz), arm)
            obj("PistonHead_%d" % (i + 1), [p_cyl((0, y, top), (0, y, top + 0.6), BORE / 2 - 0.04, 12)], "steel_hi", (0, y, top), arm)
        else:
            pp = [p_cyl((0, y, wz - 0.3), (0, y, wz + 0.7), BORE / 2 - 0.04, 12)]
        obj("Piston_%d" % (i + 1), pp, "steel_hi", (0, y, wz), arm)
        obj("Rod_%d" % (i + 1), [p_box((-0.13, y - 0.1, pin[2]), (0.13, y + 0.1, wz))], "burnished", pin, arm)
        empty("Pin_%d" % (i + 1), pin, arm, 0.25)

    # ----- intakes (dark trumpets, top, +x side) -----
    tr = []
    for y in ys:
        tr.append(p_cyl((-0.35, y, head), (-0.35, y, head + 1.1), 0.22, 8, 0.38))
    obj("Intakes", tr, "steel_lo", (0, (yo + yi) / 2, head), arm)

    # ----- exhaust: per-cylinder pipes from the -x side of the head -----
    stacks, lips = [], []
    if O["exhaust"] == "towers":
        T = Vector((9.5, -9.5, 0)); th = head + 3.5   # SE tower: away from the camera ref
        tower = obj("Tower", [p_cyl((T.x, T.y, deck), (T.x, T.y, th), 1.3, 12), p_cyl((T.x, T.y, th - 0.6), (T.x, T.y, th), 1.55, 12)], "blued", (T.x, T.y, deck), arm)
        for i, y in enumerate(ys):
            a = Vector((hw, y, cyl1 - 0.5))
            k = Vector((hw + 1.2, y, cyl1 - 0.5))
            ang = math.pi * 0.25 + i * math.pi * 0.5
            lip = Vector((T.x + 0.75 * math.cos(ang), T.y + 0.75 * math.sin(ang), th))
            entry = Vector((T.x + 1.2 * (k - T).normalized().x, T.y + 1.2 * (k - T).normalized().y, cyl1 - 1.5 - i * 0.6))
            obj("Header_%d" % (i + 1), [p_cyl(a, k, 0.22, 8), p_cyl(k, entry, 0.22, 8)], "blued", tuple(a), arm)
            obj("Stack_%d" % (i + 1), [p_cyl(lip - Vector((0, 0, 0.3)), lip + Vector((0, 0, 0.9)), 0.28, 8)], "blued", tuple(lip), arm)
            lips.append(lip + Vector((0, 0, 0.9)))
    else:  # chimney: down through the deck and inward under it
        for i, y in enumerate(ys):
            a = Vector((hw, y, cyl1 - 0.5)); k = Vector((hw + 0.8, y, cyl1 - 0.5)); d = Vector((hw + 0.8, y, deck + 0.1))
            obj("Header_%d" % (i + 1), [p_cyl(a, k, 0.22, 8), p_cyl(k, d, 0.22, 8)], "blued", tuple(a), arm)
        for i in range(4):   # 16 ports ring the chimney collar, 4 per arm, flashing in firing order (GM)
            ang = -math.pi / 2 + (i - 1.5) * (math.pi / 8)
            lip = Vector((1.75 * math.cos(ang), 1.75 * math.sin(ang), 3.0))
            obj("Stack_%d" % (i + 1), [p_cyl(lip - Vector((0, 0, 0.3)), lip + Vector((0, 0, 0.4)), 0.18, 8)], "blued", tuple(lip), arm)
            lips.append(lip + Vector((0, 0, 0.4)))
    for i, lp in enumerate(lips):
        f = empty("Flame_%d" % (i + 1), tuple(lp), arm)
        obj("FlameMesh_%d" % (i + 1), [p_cyl(lp, lp + Vector((0, 0, 1.6)), 0.3, 8, 0.05)], "ember", tuple(lp), arm)

    # ----- operator station (lever box), outer end -----
    LB = Vector((1.5, -15.0, 0))
    obj("LeverBox", [p_box((LB.x - 0.45, LB.y - 0.3, 0), (LB.x + 0.45, LB.y + 0.3, 1.0))], "steel", tuple(LB), arm)
    obj("LeverGear", [p_cyl((LB.x - 0.2, LB.y - 0.1, 1.0), (LB.x - 0.2, LB.y - 0.25, 1.6), 0.04, 6), p_cyl((LB.x - 0.2, LB.y - 0.25, 1.6), (LB.x - 0.2, LB.y - 0.27, 1.7), 0.09, 8)], "burnished", tuple(LB), arm)
    obj("LeverThrottle", [p_cyl((LB.x + 0.2, LB.y - 0.1, 1.0), (LB.x + 0.2, LB.y - 0.3, 1.45), 0.04, 6), p_box((LB.x + 0.05, LB.y - 0.34, 1.42), (LB.x + 0.35, LB.y - 0.26, 1.5))], "burnished", tuple(LB), arm)
    obj("Lamp", [p_cyl((LB.x, LB.y, 1.0), (LB.x, LB.y, 1.2), 0.12, 8)], "ember", tuple(LB), arm)
    if O["nose"] == "handcrank":     # starting dog on the crank nose, chain-driven down to a hand crank at the station
        obj("StartChainCase", [p_box((-0.3, c0 - 0.75, 0.6), (0.3, c0 - 0.2, cz + 0.4))], "steel_lo", (0, c0 - 0.5, 0.6), arm)
        obj("HandCrank", [p_cyl((0, c0 - 0.75, 1.0), (0, c0 - 1.15, 1.0), 0.06, 6), p_box((-0.04, c0 - 1.2, 1.0), (0.04, c0 - 1.12, 1.45)),
                          p_cyl((0, c0 - 1.16, 1.45), (0, c0 - 1.45, 1.45), 0.05, 6)], "burnished", (0, c0 - 0.95, 1.0), arm)
    else:                            # barring bar resting in the rim + clutch/gearbox beside the station
        obj("BarringBar", [p_cyl((-0.6, -15.4, 0.0), (math.cos(-2.2) * (fr - 0.22), fy - 0.2, cz + math.sin(-2.2) * (fr - 0.22)), 0.05, 6)], "burnished", (-0.6, -15.4, 0), arm)
        obj("DropGearbox", [p_box((-6.2, -15.0, 0), (-4.0, -12.4, 2.2)), p_cyl((-4.0, fy, cz), (-3.6, fy, cz), 0.5, 10)], "steel", (-5, -13.7, 0), arm)
        obj("ShiftLinkage", [p_cyl((LB.x - 0.45, LB.y, 0.8), (-4.0, LB.y, 0.8), 0.05, 6)], "burnished", (-1, LB.y, 0.8), arm)
    # mouths on the outer face
    mparts = []
    for mx in O["mouths"]:
        for s in (-1, 1):
            mparts.append(p_box((s * mx - 0.5, -14.62, 0.0), (s * mx + 0.5, -14.45, 1.2)))
    obj("Mouths", mparts, "mouth", (0, -14.5, 0), arm)
    for k, mx in enumerate(sorted([-m for m in O["mouths"]] + O["mouths"])):
        empty("Mouth_S_%d" % (k + 1), (mx, -14.44, 0.01), arm, 0.4)
    # power shaft to the centre
    if O["centre"] in ("gear", "gear_small"):
        gr = 1.7 if O["centre"] == "gear" else 1.3
        obj("PowerShaft", [p_cyl((0, c1, cz), (0, -gr - 0.1, cz), 0.25, 10), p_cyl((0, -gr - 0.5, cz), (0, -gr + 0.1, cz - 0.5), 0.65, 12, 0.3)], "steel_hi", (0, -2, cz), arm)

    bpy.context.view_layer.update()
    # ----- duplicate the arm to E, N, W (rotate about Z) -----
    for side, deg in (("E", 90), ("N", 180), ("W", 270)):
        c = bpy.data.collections.new("Arm_" + side); sc.collection.children.link(c)
        R = Matrix.Rotation(math.radians(deg), 4, "Z")
        for ob in list(arm.objects):
            d = ob.copy(); d.name = ob.name + "_" + side; d.matrix_world = R @ ob.matrix_world; c.objects.link(d)
    bpy.context.view_layer.update()
    # rig parenting on the south arm only (keeps world transforms)
    def par(child, parent):
        c, p = bpy.data.objects[child], bpy.data.objects[parent]
        c.parent = p; c.matrix_parent_inverse = p.matrix_world.inverted()
    for i in range(4):
        par("Pin_%d" % (i + 1), "Crank"); par("FlameMesh_%d" % (i + 1), "Flame_%d" % (i + 1))
    par("Flywheel", "Crank")
    if inv:
        for i in range(4):
            par("PistonRod_%d" % (i + 1), "Piston_%d" % (i + 1)); par("PistonHead_%d" % (i + 1), "Piston_%d" % (i + 1))
    root = empty("Engine_S", (0, 0, 0), arm, 1.0)
    for ob in arm.objects:
        if ob.parent is None and ob != root:
            ob.parent = root

    # ----- shared: ground, deck ring, pit, centre -----
    obj("Ground", [p_box((-60, -60, -0.2), (60, 60, 0))], "dust", (0, 0, 0), shared)
    h = O["hole"]
    dk = obj("Deck", [p_box((-14.5, -14.5, 0), (14.5, 14.5, deck))], "stone", (0, 0, 0), shared)
    dc = [p_box((-h, -h, -1), (h, h, deck + 1))]
    if O["fly"][3] == "spoked" and O["nose"] == "barring":            # wheel slots at the outer edges
        for deg in (0, 90, 180, 270):
            R = Matrix.Rotation(math.radians(deg), 4, "Z")
            v, f = p_box((-fr - 0.3, -15, -1), (fr + 0.3, fy + fw, deck + 1)); dc.append(([tuple(R @ Vector(p)) for p in v], f))
    if inv:                                                            # open bed trenches
        for deg in (0, 90, 180, 270):
            R = Matrix.Rotation(math.radians(deg), 4, "Z")
            v, f = p_box((-1.7, -14.6, -1), (1.7, -h + 0.1, deck + 1)); dc.append(([tuple(R @ Vector(p)) for p in v], f))
    if O["fly"][1] + 0.3 > cz - 0:                                     # flywheel pits under inward wheels
        for deg in (0, 90, 180, 270):
            R = Matrix.Rotation(math.radians(deg), 4, "Z")
            if O["nose"] != "barring":
                v, f = p_box((-fr - 0.3, fy - fw, -1), (fr + 0.3, -h + 0.1, deck + 1)); dc.append(([tuple(R @ Vector(p)) for p in v], f))
    bake_bool(dk, [cutter(dc, "stone")])
    obj("PitFloor", [p_cyl((0, 0, -0.6), (0, 0, 0.02), h * 1.2, 24)], "steel_lo", (0, 0, 0), shared)
    obj("PitGlow", [p_cyl((0, 0, 0.02), (0, 0, 0.05), 2.8, 24)], "pit", (0, 0, 0), shared)
    obj("Sockets", [p_cyl((2.2 * math.cos(k * math.pi / 3), 2.2 * math.sin(k * math.pi / 3), 0), (2.2 * math.cos(k * math.pi / 3), 2.2 * math.sin(k * math.pi / 3), 0.45), 0.28, 8) for k in range(6)], "bone", (0, 0, 0), shared)
    beam_z = 0
    if O["centre"] in ("gear", "gear_small"):
        gr = 1.7 if O["centre"] == "gear" else 1.3
        teeth = [p_box((math.cos(k * math.pi / 12) * gr - 0.12, math.sin(k * math.pi / 12) * gr - 0.12, cz - 0.95), (math.cos(k * math.pi / 12) * gr + 0.12, math.sin(k * math.pi / 12) * gr + 0.12, cz - 0.6)) for k in range(24)]
        obj("CombiningGear", [p_cyl((0, 0, cz - 1.2), (0, 0, cz - 0.7), gr, 24)] + teeth, "brass", (0, 0, cz - 1), shared)
        obj("GearPedestal", [p_cyl((0, 0, 0), (0, 0, cz - 1.2), 0.8, 12)], "steel", (0, 0, 0), shared)
        obj("RotorShaft", [p_cyl((0, 0, cz - 0.7), (0, 0, cz + 5), 0.35, 10), p_ring((0, 0, cz + 5), "z", 1.2, 0.7, 0.4, 16)], "steel_hi", (0, 0, cz), shared)
        beam_z = cz + 5
    else:
        obj("Chimney", [p_cyl((0, 0, 0), (0, 0, 21.8), 1.6, 16), p_ring((0, 0, 21.6), "z", 1.85, 1.3, 0.5, 16), p_cyl((0, 0, 0), (0, 0, 3.0), 1.9, 16)], "blued", (0, 0, 0), shared)
        for sx in (-1, 1):
            for sy in (-1, 1):
                obj("Crucible", [p_cyl((sx * 9.5, sy * 9.5, deck), (sx * 9.5, sy * 9.5, deck + 2.2), 2.0, 12, 1.6)], "steel_lo", (sx * 9.5, sy * 9.5, deck), shared)
                obj("CrucibleMelt", [p_cyl((sx * 9.5, sy * 9.5, deck + 2.2), (sx * 9.5, sy * 9.5, deck + 2.25), 1.45, 12)], "ember", (sx * 9.5, sy * 9.5, deck), shared)
                obj("Chute", [p_box((sx * 11 - 0.5, sy * 13.5 - 0.5, 0), (sx * 11 + 0.5, sy * 13.5 + 0.5, deck + 0.4))], "steel", (sx * 11, sy * 13.5, 0), shared)
        beam_z = 22
    beam = obj("Beam", [p_cyl((0, 0, beam_z), (0, 0, beam_z + 40), 0.6, 12, 1.4)], "heat", (0, 0, beam_z), shared)
    # scale refs: player at the station, one belt into a mouth
    obj("PH_PlayerScale", [p_cyl((1.5, -16.2, 0), (1.5, -16.2, 1.45), 0.35, 8), p_cyl((1.5, -16.2, 1.45), (1.5, -16.2, 1.8), 0.25, 8)], "player", (1.5, -16.2, 0), shared)
    mx0 = -O["mouths"][0]
    obj("PH_BeltScale", [p_box((mx0 - 0.46, -24, 0), (mx0 + 0.46, -14.5, 0.12))] + [p_box((mx0 - 0.15, -23 + 1.5 * k, 0.12), (mx0 + 0.15, -22.7 + 1.5 * k, 0.42)) for k in range(6)], "belt", (mx0, -19, 0), shared)

    # ----- x-ray copy: Cut_S = Block with the camera-near half (x<0) removed -----
    cut = block.copy(); cut.data = block.data.copy(); cut.name = "Cut_S"; arm.objects.link(cut)
    bake_bool(cut, [cutter([p_box((-20, -30, -5), (0, 10, 30))], "ember")])
    cut.hide_render = True
    return O, beam, cut

# ---------- renders ----------
def cam(name, loc, look=None, fwd=None, lens=None, ortho=None, vfov=None):
    c = bpy.data.cameras.new(name); o = bpy.data.objects.new(name, c); bpy.context.scene.collection.objects.link(o)
    o.location = loc
    d = (Vector(look) - Vector(loc)) if look else Vector(fwd)
    o.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
    c.clip_end = 400
    if ortho: c.type = "ORTHO"; c.ortho_scale = ortho
    if lens: c.lens = lens; c.sensor_width = 36; c.sensor_fit = "HORIZONTAL"
    if vfov: c.sensor_fit = "VERTICAL"; c.angle_y = math.radians(vfov)
    return o

def render_all(n, O, beam, cut):
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"
    sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    sh = sc.display.shading
    sh.light = "STUDIO"; sh.color_type = "MATERIAL"; sh.show_cavity = True; sh.cavity_type = "BOTH"
    sh.show_shadows = True; sh.show_object_outline = True; sh.background_type = "VIEWPORT" if hasattr(sh, "background_type") else None
    sc.display.shadow_focus = 0.6
    world = bpy.data.worlds.new("W"); world.color = lin("#3A3F46")[:3]; sc.world = world
    sc.render.film_transparent = False
    sc.view_settings.view_transform = "Standard"
    rd = os.path.join(OUT, "renders"); os.makedirs(rd, exist_ok=True)
    south_xray = [o for o in bpy.data.objects if o.name in ("Block",) or o.name.startswith(("Stack_",)) and "_" not in o.name[6:]]
    shots = [
        ("1_top", cam("C_top", (0, 0, 120), look=(0, 0.001, 0), ortho=62), True, False),
        ("2_iso", cam("C_iso", (-38, -48, 49), look=(0, 0, 7), ortho=64), True, False),
        ("3_third", cam("C_third", (1.5, -21.5, 3.4), look=(1.0, -10, 5.5), vfov=60), False, False),
        ("4_xray", cam("C_ref", (-9.861, -15.123, 2.189), fwd=(0.882, 0.383, 0.275), lens=14), False, True),
        ("5_station", cam("C_station", (5.8, -18.2, 2.3), look=(0.0, -14.4, 1.6), lens=24), False, False),
        ("6_centre", cam("C_centre", (6, -15, 21), look=(0, 0, 2), lens=24), True, False),
    ]
    for tag, c, show_beam, xray in shots:
        sc.camera = c
        beam.hide_render = not show_beam
        cut.hide_render = not xray
        for o in south_xray: o.hide_render = xray
        sc.render.filepath = os.path.join(rd, "PH_RelicOpt%d_s0_%s_%s.png" % (n, VER, tag))
        bpy.ops.render.render(write_still=True)
    for o in south_xray: o.hide_render = False
    cut.hide_render = True; beam.hide_render = False

def stats():
    v = t = 0
    for o in bpy.data.objects:
        if o.type == "MESH" and not o.hide_viewport:
            v += len(o.data.vertices); t += sum(len(p.vertices) - 2 for p in o.data.polygons)
    return v, t

if __name__ == "__main__":
    arg = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "all"
    os.makedirs(OUT, exist_ok=True)
    for n in (OPTS if arg == "all" else [int(arg)]):
        O, beam, cut = build(n)
        render_all(n, O, beam, cut)
        path = os.path.join(OUT, "PH_RelicOpt%d_%s_s0_%s.blend" % (n, O["name"], VER))
        if "nosave" in sys.argv:
            pass
        elif os.path.exists(path):
            print("EXISTS, not overwriting:", path)
        else:
            bpy.ops.wm.save_as_mainfile(filepath=path)
        print("DONE opt", n, O["title"], "verts/tris", stats())
