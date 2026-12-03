# Art, 2026-12-04: ENGINE RUIN REMODEL v03 (Blender, Eevee). GM review round 1 on v02 (NOT APPROVED), fixes in GM's order:
#  1 OUTLINE: a real bite out of the north-east corner (Step0-2, to the ground) that shows the dark cast heart behind the fallen stone
#    (ch3 §2: the heart never broke, the stone body fell). Frame check: in the milestone +y = SOUTH, -y = NORTH, -x = east, +x = west
#    (ExhaustCollector_N is at -y). The old 110 m camera looks at the SOUTH face, so v03 adds a 110 m NORTH camera.
#  2 RUBBLE FOLLOWS GRAVITY: talus fans below each break, few and huge pieces, slabs tilted and half buried in snow or ash,
#    fallen blocks resting on the tread below each missing block. 3 EDGES: bevelled (rounded, uneven) tiers, gritty bump shader,
#    uneven course heights. 4 FROST AND ASH AS GEOMETRY: snow drifts banked against every riser (thickest north, thinnest south),
#    frost filling every joint, ash drifts at the feet. 5 BURN AND IMPACT (ch3 §6): burn rays round the crown seat (on the free stone;
#    the towers and crown are locked, so their burn is shown in the paint-over test only); impact craters at the north foot.
#  6 DAMAGE BIAS: north worst, east and west middle, south least (restored at first fire). The v02 south break and south-east collapse
#    are gone; the big face break is on the north face. 7 a paint-over test is done separately (tools/comfy).
# RUIN STATE (director 12-04, GM spec ch3 stage 0): three towers are broken stubs with the cast lining and rungs standing; the south(-east) tower
#   stands cracked, leaning 1.5 deg; the crown lies in pieces at the north foot. Visual only: the whole locked parts stay in the file, hidden and
#   unmoved (checked), shown again on wake. Other locked parts untouched ( stairs as in ruin v01, painted neutral grey: material waits on the director).
# FUNCTION CHECK: same test as v01/v02. Starts from the milestone ART_Engine_milestone_2026-12-04_pre-ruin.blend (never saved over).
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_ruin_v03.py
import bpy, bmesh, os, math, random, json
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC = os.path.join(GBD, "ART_Engine_milestone_2026-12-04_pre-ruin.blend")
BLEND = os.path.join(GBD, "ART_EngineRuin_v03.blend")
CHECK = os.path.join(RD, "ART_EngineRuin_function_check_v03.json")
def outp(look, view): return os.path.join(RD, "ART_EngineRuin_%s_%s_v03.png" % (look, view))
SHOTS = ([("map", v) for v in ("ground", "pulpit", "far", "farnorth", "nearnorth", "top")] +
         [("stone", v) for v in ("ground", "pulpit", "far", "farnorth", "nearnorth", "near")] +
         [("black", v) for v in ("ground", "pulpit", "far", "farnorth")] + [("baseblack", "farnorth")])
for p in [BLEND, CHECK] + [outp(*s) for s in SHOTS]:
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)

FREE = ("Step", "PyramidTop", "Core", "Exhaust")
def is_free(n): return n.startswith(FREE)
def is_people(n): return n.startswith(("Master_", "Scale_"))
STAIRS = ("Tread", "Stringer", "StairRail", "PulpitPost", "PulpitRailPost", "PulpitRail", "Pulpit_v03")
TIERS = {"Step0_v03": (23.5, 0.0, 2.2), "Step1": (18.5, 2.2, 4.4), "Step2": (13.5, 4.4, 6.6), "Step3": (8.5, 6.6, 8.8)}
SAFE = 10.5
COMPASS = {"-y": "N", "+x": "W", "-x": "E", "+y": "S"}
WEAR = {"N": (0.80, 0.30, 0.26, (2, 3)), "E": (0.50, 0.17, 0.15, (1, 2)), "W": (0.50, 0.17, 0.15, (1, 2)), "S": (0.20, 0.04, 0.05, (0, 1))}
DRIFT_H = {"N": 1.6, "E": 0.9, "W": 0.9, "S": 0.35}
rnd = random.Random(31)
sc = None; vl = None

def open_src():
    global sc, vl
    bpy.ops.wm.open_mainfile(filepath=SRC)
    sc = bpy.context.scene; vl = bpy.context.view_layer
    for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_rev")
    sc.render.engine = "BLENDER_EEVEE"
    sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1536, 1024, 100
    sc.render.use_freestyle = False; sc.render.image_settings.file_format = "PNG"
def newcam(name, loc, at=None, lens=28, ortho=None, quat=None):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_mode = "QUATERNION"
    co.rotation_quaternion = quat if quat is not None else (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return co
def north_cam():
    f = bpy.data.objects["Cam_far110_v07"]; m = f.matrix_world
    fwd = (m.to_3x3() @ Vector((0, 0, -1))); loc = m.translation
    c = newcam("Cam_far110_north_v03", (loc.x, -loc.y, loc.z), lens=f.data.lens, quat=Vector((fwd.x, -fwd.y, fwd.z)).to_track_quat("-Z", "Y"))
    c.data.sensor_width = f.data.sensor_width; c.data.sensor_fit = f.data.sensor_fit; c.data.clip_end = f.data.clip_end; return c
def black_look():
    BLK = bpy.data.materials.new("RU_black"); BLK.use_nodes = True
    b = BLK.node_tree.nodes.get("Principled BSDF"); b.inputs["Base Color"].default_value = (0, 0, 0, 1); b.inputs["Specular IOR Level"].default_value = 0.0
    for o in bpy.data.objects:
        if o.name.startswith("Ground") or is_people(o.name) or o.type == "LIGHT": o.hide_render = True
        elif o.type == "MESH":
            if o.data.users > 1: o.data = o.data.copy()
            o.data.materials.clear(); o.data.materials.append(BLK)
    w = bpy.data.worlds.new("RU_white"); w.use_nodes = True; bg = w.node_tree.nodes.get("Background")
    bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = 1.0; sc.world = w; sc.view_settings.view_transform = "Standard"
def render(cam, look, view):
    sc.camera = cam; sc.render.filepath = outp(look, view); bpy.ops.render.render(write_still=True); print("RENDERED", look, view)

# ---------- 0. the milestone's black outline from the new 110 m north camera (the file is opened, never saved) ----------
open_src(); c = north_cam(); black_look(); render(c, "baseblack", "farnorth")
open_src()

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
def face_box(bm, fw, yaw, u0, u1, n0, n1, z0, z1, R=None, pad=0.8, check=True):
    xa, ya = fw(u0, n0); xb, yb = fw(u1, n1)
    if check and clash((min(xa, xb), min(ya, yb), z0), (max(xa, xb), max(ya, yb), z1), pad): return False
    x0, y0 = fw((u0 + u1) / 2, (n0 + n1) / 2)
    add_box(bm, (x0, y0, (z0 + z1) / 2), (u1 - u0, n1 - n0, z1 - z0), rot(rz=yaw) @ (R or Matrix.Identity(3))); return True
def segments(h):
    u, out = -h, [-h]
    while u < h - 3.0:
        u += rnd.uniform(3.0, 5.0); out.append(min(u, h))
    if out[-1] < h: out[-1] = h
    return out
def apply_mod(o, mod):
    with bpy.context.temp_override(object=o, active_object=o): bpy.ops.object.modifier_apply(modifier=mod.name)
def apply_cut(o, cut):
    mod = o.modifiers.new("ruin", "BOOLEAN"); mod.operation = "DIFFERENCE"; mod.object = cut; mod.solver = "EXACT"; mod.use_self = True; apply_mod(o, mod)
DG = Vector((-1.0, -1.0, 0.0)).normalized()        # the north-east corner diagonal (east = -x, north = -y)
PG = Vector((1.0, -1.0, 0.0)).normalized()         # across it
def diag(x, y): v = Vector((x, y, 0.0)); return v.dot(DG), v.dot(PG)
def in_bite(x, y, margin=0.0):
    a, b = diag(x, y); return a > 19.4 - margin and abs(b) < 9.0 + margin
YAW_D = math.atan2(DG.y, DG.x)

# ---------- function check (same as v01/v02; added pieces get one BVH each so touching shells don't break the inside test) ----------
PIECES = []
def mesh_world(o):
    dg = bpy.context.evaluated_depsgraph_get(); oe = o.evaluated_get(dg); me = oe.to_mesh()
    vs = [o.matrix_world @ v.co for v in me.vertices]; fs = [tuple(p.vertices) for p in me.polygons]; oe.to_mesh_clear(); return vs, fs
def free_bvhs():
    out = []
    for o in bpy.data.objects:
        if o.type == "MESH" and is_free(o.name) and o.visible_get():
            if o.name.startswith(("StepRubble", "StepDrift", "StepAsh", "StepHeart", "StepDeco")): continue   # added below per piece / thin decals
            vs, fs = mesh_world(o)
            if fs: out.append(BVHTree.FromPolygons(vs, fs))
    for vs, fs in PIECES: out.append(BVHTree.FromPolygons(vs, fs))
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
            if o.type == "MESH" and not is_free(o.name) and not is_people(o.name) and not o.name.startswith(("Ground", "RuinState_")) and o.visible_get()]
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

# ---------- 1. the milestone state ----------
vl.update()
BASE = state(); print("BASE STATE done", len(BASE[3]), "locked parts")
LOCKB.extend((mn, mx) for n, mn, mx in locked_parts() if not n.startswith(("Intake", "LowBay")))
HOPB = [(mn, mx) for n, mn, mx in locked_parts() if n.startswith(("Hopper", "Intake", "LowBay"))]   # keep added pieces off the feed mouths too
def clash_all(mn, mx, pad): return clash(mn, mx, pad) or any(all(mn[i] < b[i] + pad and mx[i] > a[i] - pad for i in range(3)) for a, b in HOPB)

# ---------- 2. the cut: wear by compass face, the north face break, the north-east bite, frost in the joints ----------
M = {"stone": None}
dropped, spills, fallen = [], [], []        # slumped blocks; spots below broken faces; fallen blocks on the tread below
BIG = {}
FROST = bmesh.new()                           # thin white fills in every joint groove (decals: not in the check)
NB = 0
for name, (h, z0, z1) in TIERS.items():
    o = bpy.data.objects[name]; th = z1 - z0
    me = bpy.data.meshes.new("RuinCut_" + name); bm = bmesh.new()
    for fname, fw, yaw in faces(h):
        cmp_ = COMPASS[fname]; pits, pmiss, pslump, nch = WEAR[cmp_]
        ox, oy = fw(0, -1.0)[0] - fw(0, 0)[0], fw(0, -1.0)[1] - fw(0, 0)[1]
        seg = segments(h)
        for u0, u1 in zip(seg[:-1], seg[1:]):
            if abs(u1) < h - 0.3:   # vertical joint down the face and across the tread, frost-filled
                if face_box(bm, fw, yaw, u1 - 0.07, u1 + 0.07, -0.05, 0.24, z0 - 0.02, z1 + 0.05, pad=0.1):
                    face_box(FROST, fw, yaw, u1 - 0.045, u1 + 0.045, 0.05, 0.22, z0 + 0.02, z1 - 0.02, check=False)
                if face_box(bm, fw, yaw, u1 - 0.07, u1 + 0.07, -0.05, 1.8, z1 - 0.15, z1 + 0.05, pad=0.1):
                    face_box(FROST, fw, yaw, u1 - 0.045, u1 + 0.045, 0.24, 1.78, z1 - 0.13, z1 - 0.06, check=False)
            # uneven courses: each block's bed joint at its own height (one or two), frost-filled
            for _ in range(1 if rnd.random() < 0.6 else 2):
                zb = z0 + th * rnd.uniform(0.28, 0.72)
                if face_box(bm, fw, yaw, u0 + 0.07, u1 - 0.07, -0.05, 0.12, zb - 0.06, zb + 0.06, pad=0.1):
                    face_box(FROST, fw, yaw, u0 + 0.1, u1 - 0.1, 0.04, 0.11, zb - 0.04, zb + 0.03, check=False)
            if name == "Step3" or min(abs(u0), abs(u1)) < SAFE or (u0 < 0 < u1): continue
            r = rnd.random(); dep = rnd.uniform(1.2, 1.8)
            xa, ya = fw(u0, -0.5); xb, yb = fw(u1, dep + 0.5)
            if clash((min(xa, xb), min(ya, yb), z0), (max(xa, xb), max(ya, yb), z1 + 0.5), 0.8): continue
            xm, ym = fw((u0 + u1) / 2, 0.0)
            if in_bite(xm, ym, 1.0): continue
            if rnd.random() < pits:
                a0 = rnd.uniform(u0, u1 - 1.5); face_box(bm, fw, yaw, a0, a0 + rnd.uniform(1.2, 3.0), 0.4, rnd.uniform(1.6, 3.0), z1 - rnd.uniform(0.15, 0.45), z1 + 0.05)
            if r < pmiss:
                face_box(bm, fw, yaw, u0 + 0.02, u1 - 0.02, -0.05, dep, z0, z1 + 0.05)
                spills.append((xm, ym, z0, ox, oy, u1 - u0)); fallen.append((fw, yaw, (u0 + u1) / 2, z0, u1 - u0, th))
            elif r < pmiss + pslump:
                face_box(bm, fw, yaw, u0 + 0.02, u1 - 0.02, -0.05, dep, z0, z1 + 0.05)
                drop = rnd.uniform(0.25, 0.6); out = rnd.uniform(0.05, 0.35)
                x, y = fw((u0 + u1) / 2, dep / 2 - out)
                R = rot(rz=yaw) @ rot(rx=rnd.uniform(-0.12, 0.0), ry=rnd.uniform(-0.06, 0.06), rz=rnd.uniform(-0.05, 0.05))
                dropped.append(((x, y, z0 + (th - 0.04) / 2 - drop * 0.5), (u1 - u0 - 0.1, dep - 0.1, th - 0.04 - drop * 0.5), R))
                spills.append((xm, ym, z0, ox, oy, (u1 - u0) * 0.5))
            else:
                for _ in range(rnd.randint(*nch)):
                    c = rnd.uniform(0.4, 1.1); a0 = rnd.uniform(u0, u1 - 1.0); a1 = min(u1, a0 + rnd.uniform(1.0, 3.0))
                    x, y = fw((a0 + a1) / 2, 0.0)
                    add_box(bm, (x, y, z1), (a1 - a0, c * 1.414, c * 1.414), rot(rz=yaw) @ rot(rx=math.pi / 4))
        # THE NORTH FACE BREAK (the v02 big break, moved from the south face to the north-west half of the north face)
        if fname == "-y":
            U = (-17.8, -11.6)
            if name == "Step1":
                ok = face_box(bm, fw, yaw, U[0], U[1], -0.2, 3.8, z0 - 0.1, z1 + 0.2, R=rot(rx=0.10, ry=0.04), pad=0.8)
                ok2 = face_box(bm, fw, yaw, U[0] - 0.8, U[1] - 1.4, -0.2, 2.2, z0 - 0.1, z1 + 0.2, R=rot(ry=-0.06), pad=0.8)
                BIG["step1"] = ok and ok2; x, y = fw(sum(U) / 2, -1.6); BIG["spill1"] = (x, y, z0, ox, oy)
            if name == "Step0_v03":
                BIG["step0"] = face_box(bm, fw, yaw, U[0] + 0.6, U[1] - 0.6, 4.6, 8.2, z1 - 1.0, z1 + 0.2, R=rot(rx=-0.06), pad=0.8)
                BIG["step0_face"] = face_box(bm, fw, yaw, U[0] + 1.0, U[1] - 1.5, -0.2, 2.6, 0.9, z1 + 0.2, R=rot(rx=0.12), pad=0.8)
                x, y = fw(sum(U) / 2, -2.2); BIG["spill0"] = (x, y, 0.0, ox, oy)
                # impact gouges at the foot where the crown came down (ch3 §6), on the north-east half of the north face
                for uu in (13.0, 16.5):
                    face_box(bm, fw, yaw, uu - 1.2, uu + 1.2, -0.2, rnd.uniform(0.9, 1.4), -0.2, rnd.uniform(0.6, 1.0), R=rot(rz=rnd.uniform(-0.3, 0.3)), pad=0.6)
            if name == "Step2":
                BIG["step2"] = face_box(bm, fw, yaw, -13.7, -11.9, -0.2, 2.4, z0 + 0.2, z1 + 0.1, pad=0.2)
    if name != "Step3":   # broken corners; small on the south side (sy = +1), larger north
        for sx in (-1, 1):
            for sy in (-1, 1):
                k = 0.55 if sy > 0 else 1.0; big = name != "Step2"
                for a, b, d in (((rnd.uniform(2.5, 4.5) if big else rnd.uniform(1.4, 2.2)) * k, (rnd.uniform(2.5, 4.5) if big else rnd.uniform(1.4, 2.2)) * k, th * rnd.uniform(0.4, 0.6) * k),
                                (rnd.uniform(1.0, 2.0) * k, rnd.uniform(1.0, 2.0) * k, th + 0.1)):
                    add_box(bm, (sx * (h - a / 2 + 0.05), sy * (h - b / 2 + 0.05), z1 - d / 2 + 0.05), (a + 0.1, b + 0.1, d + 0.1), rot(rz=rnd.uniform(-0.12, 0.12)))
    # THE NORTH-EAST BITE: the stone body fallen off the corner down to the ground, uneven edges
    if name in ("Step0_v03", "Step1", "Step2"):
        add_box(bm, DG * 29.0 + Vector((0, 0, 3.0)), (18.0, 17.0, 9.0), rot(rz=YAW_D))
        for off, a, zc, s in ((-8.0, 21.0, 4.6, (5.0, 4.0, 4.5)), (8.0, 21.6, 4.0, (5.5, 4.0, 4.0)), (-4.0, 19.6, 6.0, (3.5, 5.0, 3.0)),
                              (4.5, 19.4, 5.6, (3.0, 4.5, 2.6)), (0.0, 18.6, 6.4, (3.0, 5.0, 2.0))):
            p = DG * a + PG * off
            add_box(bm, (p.x, p.y, zc), s, rot(rnd.uniform(-0.25, 0.25), rnd.uniform(-0.25, 0.25), YAW_D + rnd.uniform(-0.4, 0.4)))
    bm.normal_update(); bm.to_mesh(me); bm.free()
    cut = link(me, "RuinCut_" + name); vl.update(); apply_cut(o, cut); bpy.data.objects.remove(cut, do_unlink=True)
    print("CUT", name)
print("BIG BREAK (north face)", BIG)

# ---------- 3. weathered edges: round and uneven (bevel on every free tier) ----------
for name in list(TIERS) + ["PyramidTop", "PyramidTop.001"]:
    o = bpy.data.objects[name]
    try:
        bv = o.modifiers.new("weather", "BEVEL"); bv.width = 0.22 if name.startswith("Step") else 0.12; bv.segments = 2
        bv.limit_method = "ANGLE"; bv.angle_limit = math.radians(40); bv.profile = 0.6; bv.use_clamp_overlap = True; apply_mod(o, bv)
        print("BEVEL", name)
    except Exception as e: print("BEVEL FAILED", name, e); o.modifiers.clear()

# ---------- 4. added pieces: rubble (few, huge), the heart, drifts, ash ----------
BMS = {k: bmesh.new() for k in ("big", "mid", "chip", "heart", "snow", "ash", "burn")}
COUNT = {k: 0 for k in BMS}
AVOID = [(-25.6, 22.0, 1.6)]   # the 1.8 m scale person stays visible
def put(kind, vs, fl, pad=0.4, check=True, piece=True):
    mn = [min(v[i] for v in vs) for i in range(3)]; mx = [max(v[i] for v in vs) for i in range(3)]
    if check:
        if clash_all(mn, mx, pad): return False
        if any(math.hypot((mn[0] + mx[0]) / 2 - ax, (mn[1] + mx[1]) / 2 - ay) < r for ax, ay, r in AVOID): return False
    bm = BMS[kind]; bv = [bm.verts.new(v) for v in vs]
    for f in fl: bm.faces.new([bv[i] for i in f])
    if piece: PIECES.append(([Vector(v) for v in vs], list(fl)))
    COUNT[kind] += 1; return True
ICO = []
def ico():
    if not ICO:
        b = bmesh.new(); bmesh.ops.create_icosphere(b, subdivisions=2, radius=1.0); b.verts.index_update()
        ICO.extend([[v.co.copy() for v in b.verts], [tuple(v.index for v in f.verts) for f in b.faces]]); b.free()
    return ICO
def blob(kind, c, rx, ry, rz, yaw=0.0, jit=0.2, pad=0.3, check=True):
    vs0, fl = ico(); R = rot(rz=yaw)
    vs = [Vector(c) + R @ Vector((v.x * rx * rnd.uniform(1 - jit, 1 + jit), v.y * ry * rnd.uniform(1 - jit, 1 + jit), v.z * rz * rnd.uniform(1 - jit * 0.5, 1 + jit * 0.5))) for v in vs0]
    return put(kind, vs, fl, pad=pad, check=check)
def snowy(x, y): return y < -6.0 or rnd.random() < 0.35            # north side: snow; elsewhere mostly ash
def slab(x, y, zb, s, sink=0.4, tilt=0.45, mound=True):
    R = rot(rnd.uniform(-tilt, tilt), rnd.uniform(-tilt, tilt), rnd.uniform(0, math.pi))
    vs = [v + Vector((rnd.uniform(-0.15, 0.15), rnd.uniform(-0.15, 0.15), rnd.uniform(-0.12, 0.12))) for v in box_verts((x, y, zb + s[2] * (0.5 - sink)), s, R)]
    if not put("big" if max(s) > 2.2 else "mid", vs, BOXF): return False
    if mound:   # half buried: a drift of snow or ash banked round its foot
        r = max(s[0], s[1]) * 0.62; blob("snow" if snowy(x, y) else "ash", (x, y, zb), r, r * rnd.uniform(0.6, 0.9), max(s[2] * 0.42, 0.35), rnd.uniform(0, math.pi), check=False)
    return True
def chip(x, y, zb):
    r = rnd.uniform(0.22, 0.5); vs0, fl = ico(); c = Vector((x, y, zb + r * 0.25)); R = rot(rnd.uniform(-0.6, 0.6), rnd.uniform(-0.6, 0.6), rnd.uniform(0, math.pi))
    vs = [c + R @ Vector((v.x * r * rnd.uniform(0.8, 1.2), v.y * r * rnd.uniform(0.5, 0.9), v.z * r * rnd.uniform(0.35, 0.6))) for v in vs0]
    return put("chip", vs, fl)
def fan(x0, y0, zb, ox, oy, length, width, nbig, nmid, nchip, zf=None):
    """a talus fan below a break: the big pieces roll furthest (the toe), small ones stay near the face"""
    px_, py_ = -oy, ox
    zz = (lambda x, y: zb) if zf is None else zf
    def spot(tmin, tmax):
        t = rnd.uniform(tmin, tmax); w = width * (0.35 + 0.65 * t) * rnd.uniform(-0.5, 0.5)
        return x0 + ox * length * t + px_ * w, y0 + oy * length * t + py_ * w, t
    for n, kind in ((nbig, "big"), (nmid, "mid"), (nchip, "chip")):
        k = tries = 0
        while k < n and tries < n * 30:
            tries += 1
            if kind == "big":
                x, y, t = spot(0.35, 1.0); ok = slab(x, y, zz(x, y), (rnd.uniform(2.6, 5.5), rnd.uniform(1.4, 2.4), rnd.uniform(1.0, 1.9)), sink=rnd.uniform(0.3, 0.5))
            elif kind == "mid":
                x, y, t = spot(0.1, 0.9); ok = slab(x, y, zz(x, y), (rnd.uniform(0.9, 1.9), rnd.uniform(0.7, 1.3), rnd.uniform(0.5, 1.0)), sink=rnd.uniform(0.2, 0.4), mound=rnd.random() < 0.4)
            else:
                x, y, t = spot(0.0, 0.7); ok = chip(x, y, zz(x, y))
            if ok: k += 1
# the north-east bite: the corner's stone lies in a fan off the corner; slabs lean against the bared heart
dx, dy = DG.x, DG.y
c0 = DG * 30.5; fan(c0.x, c0.y, 0.0, dx, dy, 13.0, 20.0, 8, 12, 26)
for a, off in ((22.8, -4.5), (23.5, 3.5), (25.5, -0.5)):
    p = DG * a + PG * off; slab(p.x, p.y, 0.0, (rnd.uniform(3.5, 5.0), rnd.uniform(1.5, 2.2), rnd.uniform(1.4, 2.0)), sink=0.25, tilt=0.6)
if "spill1" in BIG:   # the north face break: blocks on the Step0 tread, then a fan to the ground
    x, y, z, ox, oy = BIG["spill1"]; fan(x, y, z, ox, oy, 3.0, 6.0, 2, 4, 8)
    x, y, z, ox, oy = BIG["spill0"]; fan(x + ox * 1.2, y + oy * 1.2, z, ox, oy, 9.0, 10.0, 4, 7, 14)
for fw, yaw, um, z0, w, th in fallen:   # each missing block lies broken on the tread (or ground) below its face
    x, y = fw(um + rnd.uniform(-0.6, 0.6), -rnd.uniform(1.2, 2.2))
    slab(x, y, z0, (min(w, 4.0) * rnd.uniform(0.45, 0.7), rnd.uniform(1.1, 1.6), th * rnd.uniform(0.45, 0.7)), sink=0.15, tilt=0.35)
for x, y, z, ox, oy, w in spills:
    for _ in range(rnd.randint(2, 4)):
        d = rnd.uniform(0.4, 2.2); t = rnd.uniform(-w / 2, w / 2); chip(x + ox * d - oy * t, y + oy * d + ox * t, z)
# THE HEART behind the fallen corner: dark cast iron, the cylinder block casing with ribs and one cylinder head (ch3: the heart never broke)
def heart_box(c, s, R):
    return put("heart", box_verts(c, s, R), BOXF, check=False)
RH = rot(rz=YAW_D)
heart_box(DG * 19.7 + Vector((0, 0, 3.4)), (1.4, 15.0, 6.8), RH)                                   # casing face, bared over 15 m
for zc in (1.2, 3.4, 5.6): heart_box(DG * 20.55 + Vector((0, 0, zc)), (0.35, 15.4, 0.45), RH)      # cast ribs
for off in (-4.2, 4.2):
    p = DG * 20.9 + PG * off
    cy_ = bmesh.new(); bmesh.ops.create_cone(cy_, cap_ends=True, segments=16, radius1=2.0, radius2=2.0, depth=1.0)
    M4 = Matrix.Translation((p.x, p.y, 3.5)) @ rot(rz=YAW_D).to_4x4() @ Matrix.Rotation(math.pi / 2, 4, "Y")
    bmesh.ops.transform(cy_, matrix=M4, verts=cy_.verts); cy_.verts.index_update()
    put("heart", [v.co.copy() for v in cy_.verts], [tuple(v.index for v in f.verts) for f in cy_.faces], check=False); cy_.free()
    for k in range(8):   # head bolts
        a = k * math.pi / 4; q = p + DG * 0.55 + PG * (1.55 * math.cos(a)) + Vector((0, 0, 3.5 + 1.55 * math.sin(a)))
        heart_box(q, (0.25, 0.3, 0.3), RH)
# SNOW DRIFTS banked against every riser (thickest north), and against the foot of Step0
def drift(fw, yaw, u0, u1, z, hgt, dep):
    vs = []
    for u in (u0, u1):
        for n, zz in ((0.08, z - 0.05), (0.08, z + hgt), (-dep, z - 0.05)):
            x, y = fw(u, n); vs.append(Vector((x, y, zz)))
    tip = Vector((0, 0, 0))
    fl = ((0, 1, 2), (5, 4, 3), (0, 3, 4, 1), (1, 4, 5, 2), (0, 2, 5, 3))
    mn = [min(v[i] for v in vs) for i in range(3)]; mx = [max(v[i] for v in vs) for i in range(3)]
    cx, cy = (mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2
    if in_bite(cx, cy, 2.0): return False
    return put("snow", vs, fl, pad=0.25)
LEVELS = [(23.5, 0.0, 9.0)] + [(h, z0, 2.4) for h, z0, z1 in list(TIERS.values())[1:]]   # (face half, base z, max depth)
for h, zb, dmax in LEVELS:
    for fname, fw, yaw in faces(h):
        H = DRIFT_H[COMPASS[fname]]
        u = -h + 0.3
        while u < h - 0.6:
            L = rnd.uniform(1.6, 3.6); u1 = min(h - 0.3, u + L)
            hg = H * rnd.uniform(0.55, 1.25) * (1.3 if zb == 0.0 else 1.0)
            drift(fw, yaw, u, u1, zb, hg, min(dmax, hg * rnd.uniform(2.0, 2.8)))
            u = u1 + 0.06
# ASH drifts at the feet (north heaviest) and round the impact
for k in range(46):
    side = rnd.choice(["-y"] * 7 + ["-x", "+x", "-x", "+x"]); t = rnd.uniform(-26.0, 26.0); d = rnd.uniform(24.5, 30.0)
    x, y = {"-y": (t, -d), "+y": (t, d), "-x": (-d, t), "+x": (d, t)}[side]
    blob("ash", (x, y, 0.0), rnd.uniform(1.6, 3.6), rnd.uniform(1.0, 2.2), rnd.uniform(0.18, 0.5 if side == "-y" else 0.3), rnd.uniform(0, math.pi))
# IMPACT at the north foot where the crown came down (ch3 §6): scorched craters with ash and broken-stone rims (the crown stays whole)
IMPACT = [(-6.0, -35.0, 4.2), (4.5, -40.5, 3.0), (-15.5, -38.0, 2.4)]
for cx, cy, r in IMPACT:
    cy_ = bmesh.new(); bmesh.ops.create_cone(cy_, cap_ends=True, segments=20, radius1=r * 1.25, radius2=r * 1.1, depth=0.03)
    bmesh.ops.translate(cy_, vec=(cx, cy, 0.03), verts=cy_.verts); cy_.verts.index_update()
    put("burn", [v.co.copy() for v in cy_.verts], [tuple(v.index for v in f.verts) for f in cy_.faces], check=False, piece=False); cy_.free()
    for k in range(14):
        a = k * math.tau / 14 + rnd.uniform(-0.15, 0.15); rr = r * rnd.uniform(0.95, 1.2)
        blob("ash", (cx + math.cos(a) * rr, cy + math.sin(a) * rr, 0.0), rnd.uniform(0.7, 1.3), rnd.uniform(0.4, 0.7), rnd.uniform(0.35, 0.6), a, check=False)
    for k in range(4): chip(cx + rnd.uniform(-r, r) * 0.6, cy + rnd.uniform(-r, r) * 0.6, 0.0)
# BURN RAYS round the crown seat (on the free stone: the pyramid top, its shoulder and the Step3 top)
def ray(z, r0, r1, a, w):
    p0 = Vector((math.cos(a), math.sin(a), 0)); q = Vector((-p0.y, p0.x, 0))
    A, B = p0 * r0, p0 * r1
    vs = [A + q * w + Vector((0, 0, z)), A - q * w + Vector((0, 0, z)), B + Vector((0, 0, z)),
          A + q * w + Vector((0, 0, z + 0.025)), A - q * w + Vector((0, 0, z + 0.025)), B + Vector((0, 0, z + 0.025))]
    return put("burn", vs, ((0, 2, 1), (3, 4, 5), (0, 1, 4, 3), (1, 2, 5, 4), (2, 0, 3, 5)), pad=0.02, piece=False)
for z, r0, r1, n in ((13.205, 0.6, 1.85, 18), (11.005, 1.9, 2.85, 22), (8.805, 2.9, 8.2, 30)):
    for k in range(n):
        a = k * math.tau / n + rnd.uniform(-0.08, 0.08)
        ray(z, r0, r0 + (r1 - r0) * rnd.uniform(0.5, 1.0), a, rnd.uniform(0.08, 0.28) * (r0 + 0.5))

# ---------- 4b. THE RUIN STATE OF THE TOWERS AND THE CROWN (visual only; the whole parts stay, hidden and unmoved) ----------
HIDDEN = {}
RSC = bpy.data.collections.new("RuinState_whole_parts_hidden_until_wake"); sc.collection.children.link(RSC)
def hide_whole(o):
    if o.name in HIDDEN: return
    HIDDEN[o.name] = o.matrix_world.copy(); o.hide_viewport = True; o.hide_render = True
    if RSC not in o.users_collection: RSC.objects.link(o)
def dup(o, name, M=None):
    n = o.copy(); n.data = o.data.copy(); n.name = name; n.modifiers.clear(); sc.collection.objects.link(n)
    n.hide_viewport = False; n.hide_render = False
    if M is not None: n.matrix_world = M @ o.matrix_world
    return n
def ctr(o): mn, mx = bounds(o); return Vector(((mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2, (mn[2] + mx[2]) / 2)), mn, mx
def ground_z(x, y):
    if in_bite(x, y): return 0.0
    return max([z1 for h, z0, z1 in TIERS.values() if abs(x) < h and abs(y) < h] + [0.0])
def cut_with(o, boxes, op="DIFFERENCE", cyl=None):
    me = bpy.data.meshes.new("RuinStateCut"); bm = bmesh.new()
    for c, s_, R in boxes: add_box(bm, c, s_, R)
    if cyl:
        c, r, z0, z1 = cyl; b2 = bmesh.new(); bmesh.ops.create_cone(b2, cap_ends=True, segments=24, radius1=r, radius2=r, depth=z1 - z0)
        bmesh.ops.translate(b2, vec=(c[0], c[1], (z0 + z1) / 2), verts=b2.verts); tmp = bpy.data.meshes.new("t"); b2.to_mesh(tmp); b2.free(); bm.from_mesh(tmp)
    bm.normal_update(); bm.to_mesh(me); bm.free(); cut = link(me, "RuinStateCut")
    vl.update()
    mod = o.modifiers.new("rs", "BOOLEAN"); mod.operation = op; mod.object = cut; mod.solver = "EXACT"; apply_mod(o, mod)
    bpy.data.objects.remove(cut, do_unlink=True)
CORNER = {(-1, -1): "NE", (1, -1): "NW", (-1, 1): "SE", (1, 1): "SW"}
SOUTH_TOWER = "SE"
STUBS = {}
STUBMAT = {}
TP = ("Tower_c01", "TowerBand_c01", "TowerCapNeck_c01", "TowerCap_c01")
groups = {}
for o in list(bpy.data.objects):
    if o.type == "MESH" and o.name.startswith(TP) and o.visible_get():
        c, mn, mx = ctr(o); groups.setdefault(CORNER[(1 if c.x > 0 else -1, 1 if c.y > 0 else -1)], []).append(o)
for cn, parts in groups.items():
    body = [o for o in parts if o.name.startswith("Tower_c01")][0]; bc, bmn, bmx = ctr(body); cx, cy = bc.x, bc.y
    out = Vector((cx, cy, 0)).normalized()
    if cn == SOUTH_TOWER:   # stands, cracked, leans 1.5 deg outward
        ax = Vector((-out.y, out.x, 0)); P = Vector((cx, cy, bmn[2]))
        M = Matrix.Translation(P) @ Matrix.Rotation(math.radians(1.5), 4, ax) @ Matrix.Translation(-P)
        for o in parts:
            n = dup(o, "RuinState_South" + o.name, M)
            if o is body:   # one big diagonal crack, cut in from the outward face
                cc = Vector((cx, cy, 12.4)) + out * 1.55; Rc = rot(rz=math.atan2(out.y, out.x)) @ Matrix.Rotation(math.radians(32), 3, "X")
                cut_with(n, [(cc, (1.6, 0.16, 9.5), Rc), (cc + out * 0.3 + Vector((0, 0, 3.6)), (1.2, 0.5, 1.1), Rc)])
            hide_whole(o)
        STUBS[cn] = {"state": "standing, cracked, leans 1.5 deg"}; continue
    zb = bmn[2] + (bmx[2] - bmn[2]) * rnd.uniform(0.33, 0.48)
    stub = dup(body, "RuinState_TowerStub_" + cn)
    yaw = math.atan2(out.y, out.x)
    jag = [(Vector((cx, cy, zb + 10.0)), (9.0, 9.0, 20.0), rot(rnd.uniform(-0.18, 0.18), rnd.uniform(-0.18, 0.18), rnd.uniform(0, 1)))]
    for k in range(5):
        a = yaw + k * math.tau / 5 + rnd.uniform(-0.3, 0.3); q = Vector((cx + math.cos(a) * 2.0, cy + math.sin(a) * 2.0, zb + rnd.uniform(-1.4, 0.2)))
        jag.append((q, (rnd.uniform(1.4, 2.4), rnd.uniform(1.2, 2.0), rnd.uniform(1.0, 2.2)), rot(rnd.uniform(-0.6, 0.6), rnd.uniform(-0.6, 0.6), a)))
    cut_with(stub, jag, cyl=((cx, cy), 1.62, zb - 3.2, zb + 6.0))   # jagged top, and a hollow well inside (room for the folded crane)
    STUBMAT[stub.name] = zb
    for o in parts:
        mn, mx = bounds(o)
        if o is body or mn[2] > zb - 0.6: hide_whole(o)
    # the cast lining standing above the stone: 16 staves broken to uneven heights; rungs with gold wear at the hand-holds
    for k in range(16):
        a = k * math.tau / 16; top = zb + max(0.3, rnd.uniform(1.2, 3.8) * (0.55 + 0.45 * math.cos(a - yaw - math.pi)))
        c = Vector((cx + math.cos(a) * 1.52, cy + math.sin(a) * 1.52, (zb - 3.0 + top) / 2))
        obj_box("RuinState_TowerLining_" + cn, c, (0.17, 0.62, top - (zb - 3.0)), None, rot(rz=a))
    for k in range(9):
        z = zb - 1.0 + k * 0.36
        for side in (-1, 1):
            q = Vector((cx, cy, z)) - out * 1.18 + Vector((-out.y, out.x, 0)) * side * 0.32
            obj_box("RuinState_TowerRungPost_" + cn, q, (0.08, 0.08, 0.36), None)
        obj_box("RuinState_TowerRung_" + cn, Vector((cx, cy, z)) - out * 1.18, (0.09, 0.72, 0.07), None, rot(rz=yaw))
    # the fallen tower stone: a talus fan down the tiers, and the cap lying at its toe
    st0 = Vector((cx, cy, 0)) + out * 4.2
    fan(st0.x, st0.y, 0.0, out.x, out.y, 15.0, 9.0, 4, 6, 10, zf=ground_z)
    cap = [o for o in parts if o.name.startswith("TowerCap_c01")][0]; cc, _, _ = ctr(cap)
    tgt = Vector((cx, cy, 0)) + out * rnd.uniform(15.0, 18.0); tgt.z = ground_z(tgt.x, tgt.y) + 0.15
    if not in_bite(tgt.x, tgt.y):
        dup(cap, "RuinState_FallenCap_" + cn, Matrix.Translation(tgt) @ rot(rnd.uniform(0.9, 1.3), rnd.uniform(-0.3, 0.3), rnd.uniform(0, math.pi)).to_4x4() @ Matrix.Translation(-cc))
        blob("snow" if tgt.y < -6 else "ash", (tgt.x, tgt.y, tgt.z - 0.15), 2.4, 1.8, 0.8, rnd.uniform(0, 3), check=False)
    STUBS[cn] = {"state": "broken stub", "break_height_m": round(zb, 2), "of_full_height": round((zb - bmn[2]) / (bmx[2] - bmn[2]), 2)}
# THE CROWN, down in pieces at the north foot round the impact craters; the seat on top left bare (burn rays round it)
crown = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(("CrE_", "Crown_"))]
def place(o, name, tgt, R, sink):
    c, mn, mx = ctr(o); n = dup(o, name, Matrix.Translation(tgt) @ R.to_4x4() @ Matrix.Translation(-c)); vl.update()
    nmn, nmx = bounds(n); n.location.z -= (nmn[2] - tgt.z) + (nmx[2] - nmn[2]) * sink; return n
ob = bpy.data.objects
hoop = place(ob["CrE_hoop"], "RuinState_Crown_RingSegment", Vector((-6.0, -35.0, 0.0)), rot(1.15, 0.2, 0.4), 0.0)
vl.update(); hc = ctr(hoop)[0]
cut_with(hoop, [(hc + Vector((2.2, 0, 0)), (4.4, 9.0, 9.0), rot(rz=0.4))])
place(ob["Crown_Cap"], "RuinState_Crown_Cap", Vector((4.5, -40.5, 0.0)), rot(1.05, -0.3, 0.8), 0.4)
place(ob["Crown_TopCollar"], "RuinState_Crown_Collar", Vector((-11.0, -33.5, 0.0)), rot(0.5, 1.2, 0.3), 0.35)
balls = [o for o in crown if o.name.startswith("Crown_Ball") and o.visible_get()]
if balls: place(balls[0], "RuinState_Crown_Ball", Vector((-15.5, -38.0, 0.0)), rot(0.3, 0.2, 0.0), 0.5)
ribs = [o for o in crown if o.name.startswith("CrE_rib") and o.visible_get()][:6]
for i, o in enumerate(ribs):
    place(o, "RuinState_Crown_Rib", Vector((-1.5 + i * 0.55, -37.5 + rnd.uniform(-0.8, 0.8), 0.0)), rot(0.0, math.pi / 2 - rnd.uniform(0.05, 0.25), rnd.uniform(-0.5, 0.5)), 0.25)
for x, y, r in ((-6.0, -35.0, 3.2), (4.5, -40.5, 2.6), (-11.0, -33.5, 2.2), (-15.5, -38.0, 1.8), (0.0, -37.5, 2.8)):
    blob("snow", (x + rnd.uniform(-0.6, 0.6), y + rnd.uniform(-0.6, 0.6), 0.0), r, r * 0.7, rnd.uniform(0.5, 0.8), rnd.uniform(0, 3), check=False)
    blob("ash", (x + rnd.uniform(-1, 1), y + rnd.uniform(-1, 1), 0.0), r * 0.9, r * 0.6, 0.35, rnd.uniform(0, 3), check=False)
for o in crown: hide_whole(o)
print("RUIN STATE", STUBS, "hidden whole parts", len(HIDDEN))
for k, bm in BMS.items():
    me = bpy.data.meshes.new("Step_" + k); bm.normal_update(); bm.to_mesh(me); bm.free()
    nm = {"big": "StepRubble_big", "mid": "StepRubble_mid", "chip": "StepRubble_chip", "heart": "StepHeart_iron", "snow": "StepDrift_snow",
          "ash": "StepAsh_drift", "burn": "StepDeco_burn"}[k]
    link(me, nm)
me = bpy.data.meshes.new("StepDeco_frost"); FROST.normal_update(); FROST.to_mesh(me); FROST.free(); link(me, "StepDeco_frost")
for i, (c, s, R) in enumerate(dropped): obj_box("StepBlock_slump", c, s, None, R)
print("PIECES", COUNT)

# ---------- 5. the Master's patches: steel shoring and timber cribbing moved to the fallen north-east corner ----------
STEEL = []
def steel(c, s, R=None): o = obj_box("StepPatch_steel", c, s, None, R); STEEL.append(o); return o
for off in (-7.6, 7.6):   # two posts at the bite's flanks, a beam under the Step1 overhang, a brace
    p = DG * 18.9 + PG * off; steel((p.x, p.y, 2.2), (0.3, 0.3, 4.4))
p0, p1 = DG * 18.9 + PG * -7.6, DG * 18.9 + PG * 7.6
steel(((p0.x + p1.x) / 2, (p0.y + p1.y) / 2, 4.3), (15.6, 0.32, 0.32), rot(rz=YAW_D + math.pi / 2))
steel(((p0.x + p1.x) / 2, (p0.y + p1.y) / 2, 2.2), (15.6 * 1.05, 0.14, 0.14), rot(rz=YAW_D + math.pi / 2) @ rot(ry=math.atan2(4.0, 15.6)))
for off in (-5.5, 5.5):
    p = DG * 21.8 + PG * off
    for k in range(7):
        z = 0.15 + k * 0.3
        for o2 in (-0.8, 0.8):
            q = p + (PG if k % 2 == 0 else DG) * o2
            obj_box("StepPatch_crib", (q.x, q.y, z), (2.4, 0.3, 0.3), None, rot(rz=YAW_D + (0 if k % 2 == 0 else math.pi / 2) + math.pi / 2))
for x in (-14.0, -16.5):
    steel((x, 18.5 + 0.03, 3.3), (0.15, 0.06, 2.3)); steel((x, 18.5 - 0.7, 4.4 + 0.03), (0.15, 1.45, 0.06))
steel((-23.5 - 0.03, 17.4, 1.1), (0.06, 0.15, 2.3)); steel((-23.5 - 0.04, 18.9, 1.0), (0.08, 2.6, 1.8)); steel((17.8, 23.5 + 0.04, 1.0), (2.6, 0.08, 1.8))
sx0, w, run, rise = -16.6, 1.0, 3.6, 2.2
for k in range(12):
    t = (k + 0.5) / 12; obj_box("StepPatch_stair", (sx0, 23.5 + run * (1 - t), rise * t - 0.02), (w, run / 12 + 0.04, 0.05), None)
ang = math.atan2(rise, run)
for side in (-1, 1):
    steel((sx0 + side * w / 2, 23.5 + run / 2, rise / 2 + 0.05), (0.06, math.hypot(run, rise), 0.25), rot(rx=ang))
    steel((sx0 + side * w / 2, 23.5 + run / 2, rise / 2 + 1.0), (0.05, math.hypot(run, rise), 0.05), rot(rx=ang))
obj_box("StepPatch_stripe", (sx0 + w / 2 + 0.03, 23.5 + run / 2, rise / 2 + 1.0), (0.02, 1.2, 0.1), None, rot(rx=ang))
vl.update()
for o in [o for o in bpy.data.objects if o.name.startswith("StepPatch")]:
    if clash(*bounds(o), 0.3): print("PATCH CLASH", o.name, [round(v, 2) for v in bounds(o)[0]])

# ---------- 6. function check ----------
st = state()
bs, bw, bb, bl = BASE; ns, nw, nb, nl = st
buried = sorted(n for n in bb if any(b and not a for a, b in zip(bb[n], nb.get(n, [False] * 27))))
lost = sorted(n for n in bs if n not in HIDDEN and any(a and not b for a, b in zip(bs[n], ns.get(n, [False] * 5))))
moved = sorted(n for n in bl if n not in HIDDEN and bl[n] != nl.get(n))
hidden_unmoved = all(bpy.data.objects[n].matrix_world == M_ for n, M_ in HIDDEN.items())
bwd, nwd = {}, {}
for n, f in bw: bwd.setdefault(n, []).append(f)
for n, f in nw: nwd.setdefault(n, []).append(f)
blocked = sorted(n for n in nwd if any(b and not a for a, b in zip(bwd.get(n, [False] * 99), nwd[n])))
REPORT = {"ruin_v03": {"locked_parts_checked": len(bl), "locked_parts_moved": moved, "support_lost": lost,
          "walk_points_checked": len(nw), "locked_parts_newly_buried_in_stone": buried, "walk_spots_blocked_by_new_stone": blocked,
          "supported_points_old": sum(sum(v) for v in bs.values()), "supported_points_new": sum(sum(v) for v in ns.values()),
          "ruin_visual_state": {"whole_parts_hidden_until_wake": len(HIDDEN), "hidden_parts_unmoved": hidden_unmoved, "towers": STUBS,
              "crown": "down in pieces at the north foot (copies); the whole crown hidden, unmoved"},
          "frame": "+y south, -y north, -x east, +x west (ExhaustCollector_N at -y)",
          "north_face_break_cuts_made": {k: v for k, v in BIG.items() if isinstance(v, bool)},
          "new_objects": {"slumped_blocks": len(dropped), "pieces": COUNT,
                          "patch_parts": sum(1 for o in bpy.data.objects if o.name.startswith("StepPatch"))}}}
print("CHECK", json.dumps(REPORT)[:1600])
with open(CHECK, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1)

# ---------- 7. materials, save, render ----------
def flat(name, rgb, rough=0.85):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value = (*rgb, 1); b.inputs["Roughness"].default_value = rough; return m
def gritstone(name, rgb, snow=True):
    """stone with grit (noise bump, value break-up), snow on the up-facing tops, pale frost in the deep corners (AO); no image textures"""
    m = flat(name, rgb, 0.95)
    try:
        nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
        nz = N.new("ShaderNodeTexNoise"); nz.inputs["Scale"].default_value = 2.2; nz.inputs["Detail"].default_value = 8.0
        bump = N.new("ShaderNodeBump"); bump.inputs["Strength"].default_value = 0.55; bump.inputs["Distance"].default_value = 0.08
        L.new(nz.outputs["Fac"], bump.inputs["Height"]); L.new(bump.outputs["Normal"], b.inputs["Normal"])
        vr = N.new("ShaderNodeMapRange"); vr.inputs[3].default_value = 0.72; vr.inputs[4].default_value = 1.15; L.new(nz.outputs["Fac"], vr.inputs[0])
        base = N.new("ShaderNodeMix"); base.data_type = "RGBA"; base.blend_type = "MULTIPLY"; base.inputs[0].default_value = 1.0
        base.inputs[6].default_value = (*rgb, 1); L.new(vr.outputs[0], base.inputs[7])
        col = base.outputs[2]
        if snow:
            geo = N.new("ShaderNodeNewGeometry"); sep = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Normal"], sep.inputs[0])
            up = N.new("ShaderNodeMapRange"); up.inputs[1].default_value = 0.7; up.inputs[2].default_value = 0.88; L.new(sep.outputs[2], up.inputs[0])
            ao = N.new("ShaderNodeAmbientOcclusion"); ao.inputs["Distance"].default_value = 0.6
            fr = N.new("ShaderNodeMapRange"); fr.inputs[1].default_value = 0.4; fr.inputs[2].default_value = 0.9
            fr.inputs[3].default_value = 0.9; fr.inputs[4].default_value = 0.0; L.new(ao.outputs["AO"], fr.inputs[0])
            m1 = N.new("ShaderNodeMix"); m1.data_type = "RGBA"; L.new(col, m1.inputs[6]); m1.inputs[7].default_value = (0.68, 0.72, 0.77, 1); L.new(fr.outputs[0], m1.inputs[0])
            m2 = N.new("ShaderNodeMix"); m2.data_type = "RGBA"; m2.inputs[7].default_value = (0.90, 0.92, 0.95, 1)
            L.new(m1.outputs[2], m2.inputs[6]); L.new(up.outputs[0], m2.inputs[0]); col = m2.outputs[2]
        L.new(col, b.inputs["Base Color"])
    except Exception as e: print("GRIT SHADER FALLBACK", name, e)
    return m
bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND)
CAMS = {"ground": newcam("Cam_ruin_ground", (-40.0, 26.0, 1.7), (-13.0, 12.0, 9.5), 22), "pulpit": bpy.data.objects["Cam_pulpit_eye"],
        "far": bpy.data.objects["Cam_far110_v07"], "farnorth": north_cam(),
        "near": newcam("Cam_ruin_near", (-36.0, 36.0, 1.7), (-20.0, 20.0, 3.0), 28),
        "nearnorth": newcam("Cam_ruin_nearnorth", (-44.0, -40.0, 2.0), (-17.0, -17.0, 4.0), 26),
        "top": newcam("Cam_ruin_top", (0.0, 0.0, 90.0), (0.0, 0.0001, 0.0), 50, ortho=92)}
MAT = {"steel": flat("RU_steel", (0.50, 0.52, 0.55), 0.6), "timber": flat("RU_timber", (0.36, 0.25, 0.15)), "stripe": flat("RU_stripe", (0.95, 0.75, 0.05), 0.5),
       "iron": flat("RU_castiron", (0.075, 0.07, 0.068), 0.55), "snow": flat("RU_snow", (0.90, 0.92, 0.95), 0.9), "ash": flat("RU_ash", (0.11, 0.105, 0.10), 1.0),
       "burn": flat("RU_burn", (0.04, 0.035, 0.03), 1.0), "frost": flat("RU_frost", (0.80, 0.84, 0.90), 0.8), "stairs": flat("RU_stairs_neutral", (0.42, 0.42, 0.42), 0.8),
       "gold": flat("RU_goldwear", (0.62, 0.45, 0.16), 0.35), "bronze": flat("RU_darkbronze", (0.155, 0.085, 0.040), 0.5), "ruinmap": flat("LM_ruinstate", (0.95, 0.70, 0.45))}
LM = {"locked": flat("LM_locked", (0.62, 0.30, 0.08)), "free": flat("LM_free", (0.55, 0.68, 0.82)), "draft": flat("LM_draft", (0.42, 0.18, 0.45)),
      "people": flat("LM_people", (0.9, 0.9, 0.9)), "stairs": flat("LM_stairs", (0.62, 0.30, 0.08))}
ST = {"locked": flat("ST_bronze", (0.20, 0.16, 0.12), 0.6), "free": gritstone("ST_gritstone", (0.34, 0.31, 0.28)), "draft": flat("ST_draft", (0.22, 0.18, 0.15), 0.7),
      "people": flat("ST_people", (0.95, 0.75, 0.10)), "stairs": MAT["stairs"]}
def stubstone(name, zb):
    m = gritstone(name, (0.34, 0.31, 0.28))
    try:   # soot from the burn: darker toward the broken top
        nt = m.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF"); src = b.inputs["Base Color"].links[0].from_socket
        geo = N.new("ShaderNodeNewGeometry"); sep = N.new("ShaderNodeSeparateXYZ"); L.new(geo.outputs["Position"], sep.inputs[0])
        g = N.new("ShaderNodeMapRange"); g.inputs[1].default_value = zb - 3.0; g.inputs[2].default_value = zb; g.inputs[3].default_value = 1.0; g.inputs[4].default_value = 0.18
        L.new(sep.outputs[2], g.inputs[0])
        mx_ = N.new("ShaderNodeMix"); mx_.data_type = "RGBA"; mx_.blend_type = "MULTIPLY"; mx_.inputs[0].default_value = 1.0
        L.new(src, mx_.inputs[6]); L.new(g.outputs[0], mx_.inputs[7]); L.new(mx_.outputs[2], b.inputs["Base Color"])
    except Exception as e: print("SOOT FALLBACK", e)
    return m
SOOT = {}
def pick(n, P):
    if n.startswith("RuinState_"):
        if P is LM: return MAT["ruinmap"]
        if n.startswith("RuinState_TowerStub"):
            if n not in SOOT: SOOT[n] = stubstone("ST_stub_" + n, STUBMAT[n])
            return SOOT[n]
        if n.startswith("RuinState_TowerLining"): return MAT["iron"]
        if n.startswith("RuinState_TowerRung"): return MAT["gold"]
        if n.startswith("RuinState_South") and ("Tower_c01" in n or "TowerBand" in n): return P["free"]
        if n.startswith("RuinState_Crown"): return MAT["bronze"]
        return P["locked"]
    if is_people(n): return P["people"]
    if n.startswith("StepPatch"): return MAT["stripe"] if "stripe" in n else (MAT["timber"] if "crib" in n else MAT["steel"])
    if n.startswith("StepHeart"): return MAT["iron"]
    if n.startswith("StepDrift"): return MAT["snow"]
    if n.startswith("StepAsh"): return MAT["ash"]
    if n.startswith("StepDeco_burn"): return MAT["burn"]
    if n.startswith("StepDeco_frost"): return MAT["frost"]
    if n.startswith("Exhaust"): return P["draft"]
    if n.startswith(STAIRS): return P["stairs"]
    if is_free(n): return P["free"]
    return P["locked"]
def paint(P):
    for o in bpy.data.objects:
        if o.type != "MESH" or o.name.startswith("Ground"): continue
        if o.data.users > 1: o.data = o.data.copy()
        o.data.materials.clear(); o.data.materials.append(pick(o.name, P))
        for s in o.material_slots: s.link = "DATA"
paint(LM)
for v in ("ground", "pulpit", "far", "farnorth", "nearnorth", "top"): render(CAMS[v], "map", v)
paint(ST)
for v in ("ground", "pulpit", "far", "farnorth", "nearnorth", "near"): render(CAMS[v], "stone", v)
black_look()
for v in ("ground", "pulpit", "far", "farnorth"): render(CAMS[v], "black", v)
print("DONE", CHECK)
