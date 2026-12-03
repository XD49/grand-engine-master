# Art, 2026-12-04: ENGINE RUIN REMODEL v02 (Blender only, Eevee; no AI). Builds on ruin v01 with Art's own critique (Lead, 12-04):
#   rubble of mixed sizes with lots of small chips (not even cubes); course lines kept and cut clearer so breaks read against intact stone;
#   ONE big break that reads at 110 m (on the face the 110 m camera sees); more wear on the far faces; the collapsed corner smaller
#   (no river: its cause is the Burnout, GM note b3d8c15 "the stone body fell"; no new lore); snow on top faces and frost in the cracks (shader only).
# Same rules as v01: starts from the milestone ART_Engine_milestone_2026-12-04_pre-ruin.blend (never changed); only the FREE stone (Step0-3)
#   is cut; ORANGE (locked) parts untouched, the stairs left as they are; nothing cut or dropped within 10.5 m of an axis except joints.
# FUNCTION CHECK: the same test as v01 (moved / seats lost / newly buried / walk spots blocked against the milestone).
# The milestone's black silhouettes are the v01 ones (same file, same cameras): ART_EngineRuin_baseblack_*_v01.png.
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_ruin_v02.py
import bpy, bmesh, os, math, random, json
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC = os.path.join(GBD, "ART_Engine_milestone_2026-12-04_pre-ruin.blend")
BLEND = os.path.join(GBD, "ART_EngineRuin_v02.blend")
CHECK = os.path.join(RD, "ART_EngineRuin_function_check_v02.json")
def outp(look, view): return os.path.join(RD, "ART_EngineRuin_%s_%s_v02.png" % (look, view))
SHOTS = ([("map", v) for v in ("ground", "pulpit", "far", "near", "top")] + [("stone", v) for v in ("ground", "pulpit", "far", "near", "farclose")] +
         [("black", v) for v in ("ground", "pulpit", "far")])
for p in [BLEND, CHECK] + [outp(*s) for s in SHOTS]:
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)

FREE = ("Step", "PyramidTop", "Core", "Exhaust")
def is_free(n): return n.startswith(FREE)
def is_people(n): return n.startswith(("Master_", "Scale_"))
TIERS = {"Step0_v03": (23.5, 0.0, 2.2), "Step1": (18.5, 2.2, 4.4), "Step2": (13.5, 4.4, 6.6), "Step3": (8.5, 6.6, 8.8)}
SAFE = 10.5
rnd = random.Random(21)

bpy.ops.wm.open_mainfile(filepath=SRC)
sc = bpy.context.scene; vl = bpy.context.view_layer
for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_rev")
sc.render.engine = "BLENDER_EEVEE"

# ---------- geometry helpers ----------
def link(me, name, m=None):
    ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob)
    if m: ob.data.materials.append(m)
    return ob
def box_verts(c, s, R=None):
    c = Vector(c); R = R or Matrix.Identity(3)
    return [c + R @ Vector((x * s[0], y * s[1], z * s[2])) for x in (-0.5, 0.5) for y in (-0.5, 0.5) for z in (-0.5, 0.5)]
BOXF = ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3))
def add_box(bm, c, s, rot=None):
    vs = [bm.verts.new(v) for v in box_verts(c, s, rot)]
    for f in BOXF: bm.faces.new([vs[i] for i in f])
def obj_box(name, c, s, m, rot=None):
    me = bpy.data.meshes.new(name); bm = bmesh.new(); add_box(bm, c, s, rot); bm.normal_update(); bm.to_mesh(me); bm.free(); return link(me, name, m)
def rot(rx=0.0, ry=0.0, rz=0.0): return (Matrix.Rotation(rz, 3, "Z") @ Matrix.Rotation(ry, 3, "Y") @ Matrix.Rotation(rx, 3, "X"))
def faces(h):
    return [("+y", lambda u, n: (u, h - n), 0.0), ("-y", lambda u, n: (-u, -h + n), math.pi),
            ("+x", lambda u, n: (h - n, -u), -math.pi / 2), ("-x", lambda u, n: (-h + n, u), math.pi / 2)]
LOCKB = []
def clash(mn, mx, pad):
    return any(all(mn[i] < b[i] + pad and mx[i] > a[i] - pad for i in range(3)) for a, b in LOCKB)
def face_box(bm, fw, yaw, u0, u1, n0, n1, z0, z1, R=None, pad=0.8):
    xa, ya = fw(u0, n0); xb, yb = fw(u1, n1)
    if clash((min(xa, xb), min(ya, yb), z0), (max(xa, xb), max(ya, yb), z1), pad): return False
    x0, y0 = fw((u0 + u1) / 2, (n0 + n1) / 2)
    add_box(bm, (x0, y0, (z0 + z1) / 2), (u1 - u0, n1 - n0, z1 - z0), rot(rz=yaw) @ (R or Matrix.Identity(3))); return True
def segments(h):
    u, out = -h, [-h]
    while u < h - 3.0:
        u += rnd.uniform(3.0, 5.0); out.append(min(u, h))
    if out[-1] < h: out[-1] = h
    return out
def apply_cut(o, cut):
    mod = o.modifiers.new("ruin", "BOOLEAN"); mod.operation = "DIFFERENCE"; mod.object = cut; mod.solver = "EXACT"; mod.use_self = True
    with bpy.context.temp_override(object=o, active_object=o): bpy.ops.object.modifier_apply(modifier="ruin")

# ---------- function check (same as v01) ----------
RUBBLE_PIECES = []
def mesh_world(o):
    dg = bpy.context.evaluated_depsgraph_get(); oe = o.evaluated_get(dg); me = oe.to_mesh()
    vs = [o.matrix_world @ v.co for v in me.vertices]; fs = [tuple(p.vertices) for p in me.polygons]; oe.to_mesh_clear(); return vs, fs
def free_bvhs():
    out = []
    for o in bpy.data.objects:
        if o.type == "MESH" and is_free(o.name) and o.visible_get():
            if o.name.startswith("StepRubble"): continue   # merged rubble: added below, one BVH per piece
            vs, fs = mesh_world(o)
            if fs: out.append(BVHTree.FromPolygons(vs, fs))
    for vs, fs in RUBBLE_PIECES: out.append(BVHTree.FromPolygons(vs, fs))
    return out
def inside(bvhs, p):
    d0 = Vector((0.0013, 0.0007, 1.0)).normalized()
    for b in bvhs:
        n, q = 0, Vector(p)
        while n < 50:
            hit = b.ray_cast(q, d0, 200.0)
            if hit[0] is None: break
            n += 1; q = hit[0] + d0 * 1e-4
        if n % 2 == 1: return True
    return False
def touch(bvhs, p, dist=0.12): return any(b.find_nearest(p, dist)[0] is not None for b in bvhs)
def bounds(o):
    cs = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return [min(c[i] for c in cs) for i in range(3)], [max(c[i] for c in cs) for i in range(3)]
def locked_parts():
    return [(o.name,) + tuple(bounds(o)) for o in bpy.data.objects
            if o.type == "MESH" and not is_free(o.name) and not is_people(o.name) and not o.name.startswith("Ground") and o.visible_get()]
def samples_below(mn, mx):
    cx, cy = (mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2; ix, iy = (mx[0] - mn[0]) * 0.3, (mx[1] - mn[1]) * 0.3
    return [Vector((cx + a * ix, cy + b * iy, mn[2] - 0.03)) for a, b in ((0, 0), (-1, -1), (1, -1), (-1, 1), (1, 1))]
def walk_points():
    pts = []
    for o in bpy.data.objects:
        n = o.name
        if o.type == "MESH" and o.visible_get() and (n.startswith(("Tread", "Pulpit_v03")) or (n.startswith("Master_") and n.endswith("_body"))):
            mn, mx = bounds(o); z = mn[2] if is_people(n) else mx[2]
            for a in (0.25, 0.5, 0.75):
                for b in (0.25, 0.5, 0.75):
                    for hz in (0.3, 1.0, 1.8):
                        pts.append((n, Vector((mn[0] + a * (mx[0] - mn[0]), mn[1] + b * (mx[1] - mn[1]), z + hz))))
    return pts
def state():
    b = free_bvhs(); L = locked_parts()
    sup = {n: [touch(b, p) or inside(b, p) for p in samples_below(mn, mx)] for n, mn, mx in L if mn[2] > 0.15}
    bur = {n: [inside(b, Vector((mn[0] + a * (mx[0] - mn[0]), mn[1] + c * (mx[1] - mn[1]), mn[2] + e * (mx[2] - mn[2]))))
               for a in (0.2, 0.5, 0.8) for c in (0.2, 0.5, 0.8) for e in (0.2, 0.5, 0.8)] for n, mn, mx in L}
    walk = [(n, inside(b, p)) for n, p in walk_points()]
    return sup, walk, bur, {n: (tuple(round(v, 4) for v in mn), tuple(round(v, 4) for v in mx)) for n, mn, mx in L}

# ---------- render helpers ----------
def flat(name, rgb, rough=0.85):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value = (*rgb, 1); b.inputs["Roughness"].default_value = rough; return m
def snowstone(name, rgb):
    """stone with snow on the up-facing tops and pale frost in the cracks (Eevee AO); shader only, no textures"""
    m = flat(name, rgb, 0.95)
    try:
        nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
        geo = N.new("ShaderNodeNewGeometry"); sep = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Normal"], sep.inputs[0])
        up = N.new("ShaderNodeMapRange"); up.inputs[1].default_value = 0.72; up.inputs[2].default_value = 0.9; L.new(sep.outputs[2], up.inputs[0])
        ao = N.new("ShaderNodeAmbientOcclusion"); ao.inputs["Distance"].default_value = 0.45
        fr = N.new("ShaderNodeMapRange"); fr.inputs[1].default_value = 0.45; fr.inputs[2].default_value = 0.9
        fr.inputs[3].default_value = 0.85; fr.inputs[4].default_value = 0.0; L.new(ao.outputs["AO"], fr.inputs[0])
        m1 = N.new("ShaderNodeMix"); m1.data_type = "RGBA"; m1.inputs[6].default_value = (*rgb, 1); m1.inputs[7].default_value = (0.66, 0.70, 0.75, 1)
        L.new(fr.outputs[0], m1.inputs[0])
        m2 = N.new("ShaderNodeMix"); m2.data_type = "RGBA"; m2.inputs[7].default_value = (0.90, 0.92, 0.95, 1)
        L.new(m1.outputs[2], m2.inputs[6]); L.new(up.outputs[0], m2.inputs[0])
        L.new(m2.outputs[2], b.inputs["Base Color"])
    except Exception as e: print("SNOW SHADER FALLBACK", e)
    return m
def newcam(name, loc, at, lens, ortho=None):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_mode = "QUATERNION"; co.rotation_quaternion = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return co
FARCAM = bpy.data.objects["Cam_far110_v07"]
fc = FARCAM.matrix_world.translation
FRONT = max((("+y", fc.y), ("-y", -fc.y), ("+x", fc.x), ("-x", -fc.x)), key=lambda t: t[1])[0]   # the face the 110 m camera sees
NORM = {"+y": (0, 1), "-y": (0, -1), "+x": (1, 0), "-x": (-1, 0)}[FRONT]
print("FRONT FACE (110 m camera)", FRONT, tuple(round(v, 1) for v in fc))
CAMS = {"ground": newcam("Cam_ruin_ground", (-40.0, 26.0, 1.7), (-13.0, 12.0, 9.5), 22),
        "pulpit": bpy.data.objects["Cam_pulpit_eye"], "far": FARCAM,
        "near": newcam("Cam_ruin_near", (-36.0, 36.0, 1.7), (-20.0, 20.0, 3.0), 28),
        "top": newcam("Cam_ruin_top", (0.0, 0.0, 90.0), (0.0, 0.0001, 0.0), 50, ortho=92)}
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1536, 1024, 100
sc.render.use_freestyle = False; sc.render.image_settings.file_format = "PNG"
def shot(look, view):
    sc.camera = CAMS[view]; sc.render.filepath = outp(look, view); bpy.ops.render.render(write_still=True); print("RENDERED", look, view)

# ---------- 1. the milestone state ----------
vl.update()
BASE = state(); print("BASE STATE done", len(BASE[3]), "locked parts")
LOCKB.extend((mn, mx) for n, mn, mx in locked_parts() if not n.startswith(("Intake", "LowBay")))

# ---------- 2. the ruin ----------
M = {"stone": flat("RU_stone", (0.55, 0.68, 0.82)), "steel": flat("RU_steel", (0.50, 0.52, 0.55), 0.6),
     "timber": flat("RU_timber", (0.36, 0.25, 0.15)), "stripe": flat("RU_stripe", (0.95, 0.75, 0.05), 0.5)}
FARF = {"+x", "-y"}        # the faces away from the ground camera: more wear
dropped, spills = [], []   # slumped blocks; spots where broken stone spilled onto the tread below
BIG = {}                   # the one big break (reads at 110 m)
for name, (h, z0, z1) in TIERS.items():
    o = bpy.data.objects[name]; th = z1 - z0
    me = bpy.data.meshes.new("RuinCut_" + name); bm = bmesh.new()
    for fname, fw, yaw in faces(h):
        far = fname in FARF
        ox, oy = fw(0, -1.0)[0] - fw(0, 0)[0], fw(0, -1.0)[1] - fw(0, 0)[1]   # outward unit vector of this face
        seg = segments(h)
        for u0, u1 in zip(seg[:-1], seg[1:]):
            # course joints: wider and deeper than v01 (0.12 x 0.22 m) so the intact courses read; on the arms too where clear of locked parts
            if abs(u1) < h - 0.3:
                face_box(bm, fw, yaw, u1 - 0.06, u1 + 0.06, -0.05, 0.22, z0 - 0.02, z1 + 0.05, pad=0.1)
                face_box(bm, fw, yaw, u1 - 0.06, u1 + 0.06, -0.05, 1.8, z1 - 0.14, z1 + 0.05, pad=0.1)
            # a bed joint along the face under the tread edge (the course line)
            if name != "Step3":
                face_box(bm, fw, yaw, u0 + 0.06, u1 - 0.06, -0.05, 0.1, z1 - 0.62, z1 - 0.52, pad=0.1)
            if name == "Step3" or min(abs(u0), abs(u1)) < SAFE or (u0 < 0 < u1): continue
            r = rnd.random(); dep = rnd.uniform(1.2, 1.8)
            xa, ya = fw(u0, -0.5); xb, yb = fw(u1, dep + 0.5)
            if clash((min(xa, xb), min(ya, yb), z0), (max(xa, xb), max(ya, yb), z1 + 0.5), 0.8): continue
            if rnd.random() < (0.7 if far else 0.45):
                a0 = rnd.uniform(u0, u1 - 1.5); face_box(bm, fw, yaw, a0, a0 + rnd.uniform(1.2, 3.0), 0.4, rnd.uniform(1.6, 3.0), z1 - rnd.uniform(0.15, 0.45), z1 + 0.05)
            pm, ps = (0.30, 0.22) if far else (0.20, 0.17)
            if r < pm:
                face_box(bm, fw, yaw, u0 + 0.02, u1 - 0.02, -0.05, dep, z0, z1 + 0.05)
                x, y = fw((u0 + u1) / 2, 0.0); spills.append((x, y, z0, ox, oy, u1 - u0))
            elif r < pm + ps:
                face_box(bm, fw, yaw, u0 + 0.02, u1 - 0.02, -0.05, dep, z0, z1 + 0.05)
                drop = rnd.uniform(0.25, 0.6); out = rnd.uniform(0.05, 0.35)
                x, y = fw((u0 + u1) / 2, dep / 2 - out)
                R = rot(rz=yaw) @ rot(rx=rnd.uniform(-0.1, 0.0), ry=rnd.uniform(-0.06, 0.06), rz=rnd.uniform(-0.05, 0.05))
                dropped.append(((x, y, z0 + (th - 0.04) / 2 - drop * 0.5), (u1 - u0 - 0.1, dep - 0.1, th - 0.04 - drop * 0.5), R))
                x, y = fw((u0 + u1) / 2, 0.0); spills.append((x, y, z0, ox, oy, (u1 - u0) * 0.5))
            else:
                for _ in range(rnd.randint(2, 3) if far else rnd.randint(1, 2)):
                    c = rnd.uniform(0.4, 1.1); a0 = rnd.uniform(u0, u1 - 1.0); a1 = min(u1, a0 + rnd.uniform(1.0, 3.0))
                    x, y = fw((a0 + a1) / 2, 0.0)
                    add_box(bm, (x, y, z1), (a1 - a0, c * 1.414, c * 1.414), rot(rz=yaw) @ rot(rx=math.pi / 4))
        # THE BIG BREAK (one, on the face the 110 m camera sees): Step1 broken open over 6 m down into Step0, the Step2 corner above it gone
        if fname == FRONT:
            if name == "Step1":
                ok = face_box(bm, fw, yaw, 11.6, 17.8, -0.2, 3.8, z0 - 0.1, z1 + 0.2, R=rot(rx=0.10, ry=0.04), pad=0.8)
                ok2 = face_box(bm, fw, yaw, 13.0, 18.6, -0.2, 2.2, z0 - 0.1, z1 + 0.2, R=rot(ry=-0.06), pad=0.8)
                BIG["step1"] = ok and ok2; x, y = fw(14.7, -1.6); BIG["spill1"] = (x, y, z0, ox, oy)
            if name == "Step0_v03":
                BIG["step0"] = face_box(bm, fw, yaw, 12.2, 17.2, 4.6, 8.2, z1 - 1.0, z1 + 0.2, R=rot(rx=-0.06), pad=0.8)
                x, y = fw(14.7, -2.2); BIG["spill0"] = (x, y, 0.0, ox, oy)
            if name == "Step2":
                BIG["step2"] = face_box(bm, fw, yaw, 11.9, 13.7, -0.2, 2.4, z0 + 0.2, z1 + 0.1, pad=0.2)
    if name != "Step3":
        for sx in (-1, 1):
            for sy in (-1, 1):
                big = name != "Step2"
                for a, b, d in ((rnd.uniform(2.5, 4.5) if big else rnd.uniform(1.4, 2.2), rnd.uniform(2.5, 4.5) if big else rnd.uniform(1.4, 2.2), th * rnd.uniform(0.4, 0.6)),
                                (rnd.uniform(1.0, 2.0), rnd.uniform(1.0, 2.0), th + 0.1)):
                    add_box(bm, (sx * (h - a / 2 + 0.05), sy * (h - b / 2 + 0.05), z1 - d / 2 + 0.05), (a + 0.1, b + 0.1, d + 0.1), rot(rz=rnd.uniform(-0.12, 0.12)))
    # the near-corner collapse, smaller than v01 (7 m cutter, was 9 m), and the back-corner one (5 m, was 6 m)
    if name in ("Step0_v03", "Step1", "Step2"):
        add_box(bm, (-21.2, 21.2, 2.4), (7.0, 7.0, 6.2), rot(math.radians(14), math.radians(-14), math.radians(45)))
        add_box(bm, (19.9, -19.9, 3.2), (5.0, 5.0, 4.4), rot(math.radians(-12), math.radians(10), math.radians(45)))
    bm.normal_update(); bm.to_mesh(me); bm.free()
    cut = link(me, "RuinCut_" + name); vl.update(); apply_cut(o, cut); bpy.data.objects.remove(cut, do_unlink=True)
    print("CUT", name)
print("BIG BREAK", BIG)
for i, (c, s, R) in enumerate(dropped): obj_box("StepBlock_slump", c, s, M["stone"], R)

# ---------- rubble: mixed sizes, mostly small chips; dressed blocks stay square, broken pieces are rough ----------
AVOID = [(-25.6, 22.0, 1.6)]   # the 1.8 m scale person stays visible
RB = {k: bmesh.new() for k in ("big", "mid", "chip")}
COUNT = {"big": 0, "mid": 0, "chip": 0}
def put(kind, vs, fl):
    mn = [min(v[i] for v in vs) for i in range(3)]; mx = [max(v[i] for v in vs) for i in range(3)]
    if clash(mn, mx, 0.5): return False
    if any(math.hypot((mn[0] + mx[0]) / 2 - ax, (mn[1] + mx[1]) / 2 - ay) < r for ax, ay, r in AVOID): return False
    bm = RB[kind]; bv = [bm.verts.new(v) for v in vs]
    for f in fl: bm.faces.new([bv[i] for i in f])
    RUBBLE_PIECES.append(([Vector(v) for v in vs], list(fl))); COUNT[kind] += 1; return True
ICO = []
def ico():
    if not ICO:
        b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=1, radius=1.0); b.verts.index_update()
        ICO.extend([[v.co.copy() for v in b.verts], [tuple(v.index for v in f.verts) for f in b.faces]]); b.free()
    return ICO
def piece(kind, x, y, z):
    R = rot(rnd.uniform(-0.5, 0.5), rnd.uniform(-0.5, 0.5), rnd.uniform(0, math.pi))
    if kind == "big":
        s = (rnd.uniform(2.4, 4.0), rnd.uniform(1.1, 1.8), rnd.uniform(0.9, 1.6)); R = rot(rnd.uniform(-0.3, 0.3), rnd.uniform(-0.3, 0.3), rnd.uniform(0, math.pi))
        return put(kind, box_verts((x, y, z + s[2] * 0.35), s, R), BOXF)
    if kind == "mid":
        s = (rnd.uniform(0.7, 1.6), rnd.uniform(0.5, 1.1), rnd.uniform(0.4, 0.9))
        vs = [v + Vector((rnd.uniform(-0.12, 0.12), rnd.uniform(-0.12, 0.12), rnd.uniform(-0.1, 0.1))) for v in box_verts((x, y, z + s[2] * 0.4), s, R)]
        return put(kind, vs, BOXF)
    r = rnd.uniform(0.14, 0.45); sy, sz = rnd.uniform(0.6, 1.0), rnd.uniform(0.35, 0.75)
    vs0, fl = ico(); c = Vector((x, y, z + r * sz * 0.6))
    vs = [c + R @ Vector((v.x * r * rnd.uniform(0.75, 1.25), v.y * r * sy * rnd.uniform(0.75, 1.25), v.z * r * sz * rnd.uniform(0.75, 1.25))) for v in vs0]
    return put(kind, vs, fl)
def pile(cx, cy, zb, n, rmax, hmax, mix=(0.10, 0.30), safe=True):
    k = tries = 0
    while k < n and tries < n * 25:
        tries += 1
        a = rnd.uniform(0, math.tau); r = rmax * math.sqrt(rnd.random()); x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
        if safe and min(abs(x), abs(y)) < SAFE + 1.0: continue
        q = rnd.random(); kind = "big" if q < mix[0] else ("mid" if q < mix[0] + mix[1] else "chip")
        z = zb + max(0.0, hmax * (1 - r / rmax) ** 1.3) * rnd.uniform(0.4, 1.0)
        if piece(kind, x, y, z): k += 1
pile(-22.4, 22.4, 0.0, 120, 5.2, 2.6)                       # the near-corner collapse (smaller than v01)
pile(-24.6, 24.6, 0.0, 40, 3.2, 0.4, mix=(0.0, 0.2))        # chips run out on the ground beyond it
pile(21.0, -21.0, 0.0, 60, 3.6, 1.6)                        # the back corner
if "spill1" in BIG:
    x, y, z, ox, oy = BIG["spill1"]; pile(x, y, z, 70, 2.6, 1.3, mix=(0.08, 0.32), safe=False)   # the big break spills onto the Step0 tread
    x, y, z, ox, oy = BIG["spill0"]; pile(x + ox * 1.0, y + oy * 1.0, z, 70, 3.0, 1.0, mix=(0.06, 0.30), safe=False)   # and down to the ground
for x, y, z, ox, oy, w in spills:   # every missing or slumped block dropped a few pieces on the tread (or ground) below its face
    for _ in range(rnd.randint(4, 8)):
        d = rnd.uniform(0.3, 1.8); t = rnd.uniform(-w / 2, w / 2)
        piece("mid" if rnd.random() < 0.25 else "chip", x + ox * d - oy * t, y + oy * d + ox * t, z)
for sx, sy in ((1, 1), (-1, -1), (1, -1), (-1, 1)):   # scattered chips along every foot
    pile(sx * 24.9, sy * 17.5, 0.0, 10, 2.0, 0.2, mix=(0.0, 0.25)); pile(sx * 17.5, sy * 24.9, 0.0, 10, 2.0, 0.2, mix=(0.0, 0.25))
for k, bm in RB.items():
    me = bpy.data.meshes.new("StepRubble_" + k); bm.normal_update(); bm.to_mesh(me); bm.free(); link(me, "StepRubble_" + k, M["stone"])
print("RUBBLE", COUNT)

# ---------- the Master's patches (as v01; the shoring frame and cribbing moved out with the smaller collapse) ----------
def steel(c, s, R=None): return obj_box("StepPatch_steel", c, s, M["steel"], R)
d = 1.0 / math.sqrt(2)
for (x0, y0), (x1, y1) in (((-15.2 - d, 19.4 + d), (-19.4 - d, 15.2 + d)),):
    for x, y in ((x0, y0), (x1, y1)): steel((x, y, 2.2), (0.25, 0.25, 4.4))
    L = math.hypot(x1 - x0, y1 - y0); yaw = math.atan2(y1 - y0, x1 - x0)
    steel(((x0 + x1) / 2, (y0 + y1) / 2, 4.3), (L + 0.4, 0.3, 0.3), rot(rz=yaw))
    steel(((x0 + x1) / 2, (y0 + y1) / 2, 2.2), (L * 1.18, 0.12, 0.12), rot(rz=yaw) @ rot(ry=math.atan2(4.2, L)))
for cx, cy in ((-22.0, 17.6), (-17.6, 22.0)):
    for k in range(7):
        z = 0.15 + k * 0.3; yaw = 0.0 if k % 2 == 0 else math.pi / 2
        for off in (-0.8, 0.8):
            dx, dy = (0.0, off) if k % 2 == 0 else (off, 0.0)
            obj_box("StepPatch_crib", (cx + dx, cy + dy, z), (2.4, 0.3, 0.3), M["timber"], rot(rz=yaw))
for x in (-14.0, -16.5):
    steel((x, 18.5 + 0.03, 3.3), (0.15, 0.06, 2.3))
    steel((x, 18.5 - 0.7, 4.4 + 0.03), (0.15, 1.45, 0.06))
steel((-23.5 - 0.03, 17.4, 1.1), (0.06, 0.15, 2.3))
steel((-23.5 - 0.04, 18.9, 1.0), (0.08, 2.6, 1.8)); steel((17.8, 23.5 + 0.04, 1.0), (2.6, 0.08, 1.8))
sx0, w, run, rise = -16.6, 1.0, 3.6, 2.2
for k in range(12):
    t = (k + 0.5) / 12
    obj_box("StepPatch_stair", (sx0, 23.5 + run * (1 - t), rise * t - 0.02), (w, run / 12 + 0.04, 0.05), M["steel"])
ang = math.atan2(rise, run)
for side in (-1, 1):
    steel((sx0 + side * w / 2, 23.5 + run / 2, rise / 2 + 0.05), (0.06, math.hypot(run, rise), 0.25), rot(rx=ang))
    steel((sx0 + side * w / 2, 23.5 + run / 2, rise / 2 + 1.0), (0.05, math.hypot(run, rise), 0.05), rot(rx=ang))
obj_box("StepPatch_stripe", (sx0 + w / 2 + 0.03, 23.5 + run / 2, rise / 2 + 1.0), (0.02, 1.2, 0.1), M["stripe"], rot(rx=ang))
vl.update()
for o in [o for o in bpy.data.objects if o.name.startswith("StepPatch")]:
    if clash(*bounds(o), 0.3): print("PATCH CLASH", o.name, bounds(o))

# ---------- 3. function check ----------
st = state()
bs, bw, bb, bl = BASE; ns, nw, nb, nl = st
buried = sorted(n for n in bb if any(b and not a for a, b in zip(bb[n], nb.get(n, [False] * 27))))
lost = sorted(n for n in bs if any(a and not b for a, b in zip(bs[n], ns.get(n, [False] * 5))))
moved = sorted(n for n in bl if bl[n] != nl.get(n))
bwd, nwd = {}, {}
for n, f in bw: bwd.setdefault(n, []).append(f)
for n, f in nw: nwd.setdefault(n, []).append(f)
blocked = sorted(n for n in nwd if any(b and not a for a, b in zip(bwd.get(n, [False] * 99), nwd[n])))
REPORT = {"ruin_v02": {"locked_parts_checked": len(bl), "locked_parts_moved": moved, "support_lost": lost,
          "walk_points_checked": len(nw), "locked_parts_newly_buried_in_stone": buried, "walk_spots_blocked_by_new_stone": blocked,
          "supported_points_old": sum(sum(v) for v in bs.values()), "supported_points_new": sum(sum(v) for v in ns.values()),
          "big_break_face": FRONT, "big_break_cuts_made": {k: v for k, v in BIG.items() if isinstance(v, bool)},
          "new_objects": {"slumped_blocks": len(dropped), "rubble_pieces": COUNT,
                          "patch_parts": sum(1 for o in bpy.data.objects if o.name.startswith("StepPatch"))}}}
print("CHECK", json.dumps(REPORT)[:1500])
with open(CHECK, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1)

# ---------- 4. save + render ----------
bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND)
bx, by = BIG.get("spill1", (0, 0, 0, 0, 0))[:2]   # a closer camera on the big break, from the 110 m camera's side, 42 m out
CAMS["farclose"] = newcam("Cam_ruin_farclose", (bx + NORM[0] * 42.0 - NORM[1] * 4.0, by + NORM[1] * 42.0 + NORM[0] * 4.0, 6.0), (bx * 0.55, by * 0.55, 4.0), 30)
LM = {"locked": flat("LM_locked", (0.62, 0.30, 0.08)), "free": M["stone"], "draft": flat("LM_draft", (0.42, 0.18, 0.45)), "people": flat("LM_people", (0.9, 0.9, 0.9))}
ST = {"locked": flat("ST_bronze", (0.20, 0.16, 0.12), 0.6), "free": snowstone("ST_snowstone", (0.34, 0.31, 0.28)), "draft": flat("ST_draft", (0.22, 0.18, 0.15), 0.7),
      "people": flat("ST_people", (0.95, 0.75, 0.10))}
def group(n):
    if is_people(n): return "people"
    if n.startswith("Exhaust"): return "draft"
    if n.startswith(("StepPatch", "StepBlock", "StepRubble")): return n
    if is_free(n): return "free"
    return "locked"
def paint(P):
    for o in bpy.data.objects:
        if o.type != "MESH" or o.name.startswith("Ground"): continue
        g = group(o.name)
        if g.startswith("StepPatch"): m = M["stripe"] if "stripe" in g else (M["timber"] if "crib" in g else M["steel"])
        elif g.startswith(("StepBlock", "StepRubble")): m = P["free"]
        else: m = P[g]
        if o.data.users > 1: o.data = o.data.copy()
        o.data.materials.clear(); o.data.materials.append(m)
        for s in o.material_slots: s.link = "DATA"
paint(LM)
for v in ("ground", "pulpit", "far", "near", "top"): shot("map", v)
paint(ST)
for v in ("ground", "pulpit", "far", "near", "farclose"): shot("stone", v)
BLK = flat("RU_black", (0, 0, 0), 1.0); BLK.node_tree.nodes.get("Principled BSDF").inputs["Specular IOR Level"].default_value = 0.0
for o in bpy.data.objects:
    if o.name.startswith("Ground") or is_people(o.name) or o.type == "LIGHT": o.hide_render = True
    elif o.type == "MESH":
        if o.data.users > 1: o.data = o.data.copy()
        o.data.materials.clear(); o.data.materials.append(BLK)
w = bpy.data.worlds.new("RU_white"); w.use_nodes = True; bg = w.node_tree.nodes.get("Background")
bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = 1.0; sc.world = w; sc.view_settings.view_transform = "Standard"
for v in ("ground", "pulpit", "far"): shot("black", v)
print("DONE", CHECK)
