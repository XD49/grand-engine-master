# Art, 2026-12-04: ENGINE RUIN REMODEL v01 (Blender only, Eevee; no AI pass).
# Director 12-04: "remodel the silhouette of the blue part, which is the part that we allow AI to change first to make it look like ruin ...
#   just continue using Blender ... We can get the idea from the concept already."
# Starts from the milestone ART_Engine_milestone_2026-12-04_pre-ruin.blend (never changed). Only the BLUE (free, D10) stone changes:
#   Step0_v03, Step1, Step2, Step3 (PyramidTop, Core and the DRAFT exhaust are left as they are). ORANGE (locked) parts are not touched.
# What the ruin is (ideas from the concept paint-overs v01/v02, S2 scale + collapsed + patched):
#   S2 masonry: one 2.2 m course per tier, blocks 3-5 m long, joints cut into faces and treads.
#   Heavy wear: missing blocks, slumped blocks (dropped and tilted), chipped top edges, broken tier corners (broken steps).
#   Collapse: the near corner (-x,+y) caved in down to the ground; a smaller collapse at the back corner (+x,-y).
#   Fallen blocks at the foot: a big rubble slope at the near corner, scattered fallen blocks along every foot.
#   The Master's patches: thin grey steel shoring frames, timber cribbing, steel straps on cracked blocks, steel plates over holes,
#   and a narrow steel stair over the rubble with ONE black and yellow stripe band.
# SAFE ZONE: nothing is cut or dropped within 10.5 m of an axis (the four working arms: stairs, Pulpits, Casting Wheels, bar mouths),
#   and Step3 (the towers stand on its corners) only gets joints.
# FUNCTION CHECK (automatic, same rules as the silhouette pass): no locked part moves; none newly buried in stone; every locked part that rested
#   on the old stone still does; no new stone or patch inside any stair tread, Pulpit deck or work spot (0.3 / 1.0 / 1.8 m above it).
# Renders 1536 x 1024: lock-map colours (blue free / orange locked) and a plain stone look from the ground corner, the Pulpit eye, 110 m,
#   a ruin close-up and the top plan; all-black silhouettes of the milestone and of the ruin (for the old vs new overlay).
# Run: blender -b --factory-startup --python tools/blender/make_art_engine_ruin_v01.py
import bpy, bmesh, os, math, random, json
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC = os.path.join(GBD, "ART_Engine_milestone_2026-12-04_pre-ruin.blend")
BLEND = os.path.join(GBD, "ART_EngineRuin_v01.blend")
CHECK = os.path.join(RD, "ART_EngineRuin_function_check_v01.json")
def outp(look, view): return os.path.join(RD, "ART_EngineRuin_%s_%s_v01.png" % (look, view))
SHOTS = ([("map", v) for v in ("ground", "pulpit", "far", "near", "top")] + [("stone", v) for v in ("ground", "pulpit", "far", "near")] +
         [(k, v) for k in ("baseblack", "black") for v in ("ground", "pulpit", "far")])
for p in [BLEND, CHECK] + [outp(*s) for s in SHOTS]:
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)

FREE = ("Step", "PyramidTop", "Core", "Exhaust")
def is_free(n): return n.startswith(FREE)
def is_people(n): return n.startswith(("Master_", "Scale_"))
TIERS = {"Step0_v03": (23.5, 0.0, 2.2), "Step1": (18.5, 2.2, 4.4), "Step2": (13.5, 4.4, 6.6), "Step3": (8.5, 6.6, 8.8)}   # half, z0 (above ground), z1
SAFE = 10.5          # no ruin within this distance of an axis
rnd = random.Random(12)

bpy.ops.wm.open_mainfile(filepath=SRC)
sc = bpy.context.scene; vl = bpy.context.view_layer
for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_rev")
sc.render.engine = "BLENDER_EEVEE"

# ---------- geometry helpers ----------
def link(me, name, m=None):
    ob = bpy.data.objects.new(name, me); sc.collection.objects.link(ob)
    if m: ob.data.materials.append(m)
    return ob
def add_box(bm, c, s, rot=None):
    """box centre c, full size s, optional rotation Matrix (3x3), into bmesh bm"""
    c = Vector(c); R = rot or Matrix.Identity(3); vs = []
    for x in (-0.5, 0.5):
        for y in (-0.5, 0.5):
            for z in (-0.5, 0.5): vs.append(bm.verts.new(c + R @ Vector((x * s[0], y * s[1], z * s[2]))))
    for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in f])
def obj_box(name, c, s, m, rot=None):
    me = bpy.data.meshes.new(name); bm = bmesh.new(); add_box(bm, c, s, rot); bm.normal_update(); bm.to_mesh(me); bm.free(); return link(me, name, m)
def rot(rx=0.0, ry=0.0, rz=0.0): return (Matrix.Rotation(rz, 3, "Z") @ Matrix.Rotation(ry, 3, "Y") @ Matrix.Rotation(rx, 3, "X"))
def faces(h):
    """the four faces of a tier: (name, to_world(u, n) -> (x, y), yaw of the face)"""
    return [("+y", lambda u, n: (u, h - n), 0.0), ("-y", lambda u, n: (-u, -h + n), math.pi),
            ("+x", lambda u, n: (h - n, -u), -math.pi / 2), ("-x", lambda u, n: (-h + n, u), math.pi / 2)]
LOCKB = []   # locked part boxes (filled after the milestone state): nothing new may be cut or dropped within PAD of them
def clash(mn, mx, pad):
    return any(all(mn[i] < b[i] + pad and mx[i] > a[i] - pad for i in range(3)) for a, b in LOCKB)
def face_box(bm, fw, yaw, u0, u1, n0, n1, z0, z1, R=None, pad=0.8):
    xa, ya = fw(u0, n0); xb, yb = fw(u1, n1)
    if clash((min(xa, xb), min(ya, yb), z0), (max(xa, xb), max(ya, yb), z1), pad): return False
    x0, y0 = fw((u0 + u1) / 2, (n0 + n1) / 2)
    add_box(bm, (x0, y0, (z0 + z1) / 2), (u1 - u0, n1 - n0, z1 - z0), rot(rz=yaw) @ (R or Matrix.Identity(3))); return True
def segments(h):
    """block joints along one face, -h..h, blocks 3-5 m"""
    u, out = -h, [-h]
    while u < h - 3.0:
        u += rnd.uniform(3.0, 5.0); out.append(min(u, h))
    if out[-1] < h: out[-1] = h
    return out
def apply_cut(o, cut):
    mod = o.modifiers.new("ruin", "BOOLEAN"); mod.operation = "DIFFERENCE"; mod.object = cut; mod.solver = "EXACT"; mod.use_self = True
    with bpy.context.temp_override(object=o, active_object=o): bpy.ops.object.modifier_apply(modifier="ruin")

# ---------- function check (same rules as make_art_engine_silhouette_pass_v01.py) ----------
def mesh_world(o):
    dg = bpy.context.evaluated_depsgraph_get(); oe = o.evaluated_get(dg); me = oe.to_mesh()
    vs = [o.matrix_world @ v.co for v in me.vertices]; fs = [tuple(p.vertices) for p in me.polygons]; oe.to_mesh_clear(); return vs, fs
def free_bvhs():
    out = []
    for o in bpy.data.objects:
        if o.type == "MESH" and is_free(o.name) and o.visible_get():
            vs, fs = mesh_world(o)
            if fs: out.append(BVHTree.FromPolygons(vs, fs))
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
def newcam(name, loc, at, lens, ortho=None):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    if ortho: cd.type = "ORTHO"; cd.ortho_scale = ortho
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_mode = "QUATERNION"; co.rotation_quaternion = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return co
CAMS = {"ground": newcam("Cam_ruin_ground", (-40.0, 26.0, 1.7), (-13.0, 12.0, 9.5), 22),
        "pulpit": bpy.data.objects["Cam_pulpit_eye"], "far": bpy.data.objects["Cam_far110_v07"],
        "near": newcam("Cam_ruin_near", (-36.0, 36.0, 1.7), (-20.0, 20.0, 3.0), 28),
        "top": newcam("Cam_ruin_top", (0.0, 0.0, 90.0), (0.0, 0.0001, 0.0), 50, ortho=92)}
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1536, 1024, 100
sc.render.use_freestyle = False; sc.render.image_settings.file_format = "PNG"
def shot(look, view):
    sc.camera = CAMS[view]; sc.render.filepath = outp(look, view); bpy.ops.render.render(write_still=True); print("RENDERED", look, view)
BLK = flat("RU_black", (0, 0, 0), 1.0); BLK.node_tree.nodes.get("Principled BSDF").inputs["Specular IOR Level"].default_value = 0.0
def black_pass(look):
    keep = {o.name: (o.hide_render, [s.material for s in o.material_slots]) for o in bpy.data.objects}
    w0 = sc.world; vt = sc.view_settings.view_transform
    for o in bpy.data.objects:
        if o.name.startswith("Ground") or is_people(o.name) or o.type == "LIGHT": o.hide_render = True
        elif o.type == "MESH":
            if o.data.users > 1: o.data = o.data.copy()
            o.data.materials.clear(); o.data.materials.append(BLK)
            for s in o.material_slots: s.link = "DATA"
    w = bpy.data.worlds.new("RU_white"); w.use_nodes = True; bg = w.node_tree.nodes.get("Background")
    bg.inputs[0].default_value = (1, 1, 1, 1); bg.inputs[1].default_value = 1.0; sc.world = w; sc.view_settings.view_transform = "Standard"
    for v in ("ground", "pulpit", "far"): shot(look, v)
    for o in bpy.data.objects:   # put the file's own materials back (the saved .blend keeps them)
        if o.name in keep:
            o.hide_render = keep[o.name][0]
            if o.type == "MESH":
                o.data.materials.clear()
                for m in keep[o.name][1]: o.data.materials.append(m)
    sc.world = w0; sc.view_settings.view_transform = vt

# ---------- 1. the milestone: function state + black silhouettes ----------
vl.update()
BASE = state(); print("BASE STATE done", len(BASE[3]), "locked parts")
LOCKB.extend((mn, mx) for n, mn, mx in locked_parts() if not n.startswith(("Intake", "LowBay")))   # Intake strips sit inside the old Step0 foot; LowBays are ground plates on the axes
black_pass("baseblack")

# ---------- 2. the ruin ----------
M = {"stone": flat("RU_stone", (0.55, 0.68, 0.82)), "steel": flat("RU_steel", (0.50, 0.52, 0.55), 0.6),
     "timber": flat("RU_timber", (0.36, 0.25, 0.15)), "stripe": flat("RU_stripe", (0.95, 0.75, 0.05), 0.5)}
NEAR = (-1, 1); BACK = (1, -1)
dropped = []   # slumped blocks to add back after the cut: (centre, size, R)
for name, (h, z0, z1) in TIERS.items():
    o = bpy.data.objects[name]; th = z1 - z0
    me = bpy.data.meshes.new("RuinCut_" + name); bm = bmesh.new()
    for fname, fw, yaw in faces(h):
        seg = segments(h)
        for u0, u1 in zip(seg[:-1], seg[1:]):
            # joint: a 0.08 m groove down the face and 1.6 m across the tread, only off the working arms
            if SAFE < abs(u1) < h - 0.3:
                face_box(bm, fw, yaw, u1 - 0.04, u1 + 0.04, -0.05, 0.15, z0 - 0.02, z1 + 0.05, pad=0.1)
                face_box(bm, fw, yaw, u1 - 0.04, u1 + 0.04, -0.05, 1.6, z1 - 0.1, z1 + 0.05, pad=0.1)
            if name == "Step3" or min(abs(u0), abs(u1)) < SAFE or (u0 < 0 < u1): continue
            r = rnd.random(); dep = rnd.uniform(1.2, 1.7)
            xa, ya = fw(u0, -0.5); xb, yb = fw(u1, dep + 0.5)
            if clash((min(xa, xb), min(ya, yb), z0), (max(xa, xb), max(ya, yb), z1 + 0.5), 0.8): continue
            if rnd.random() < 0.45:   # broken tread slabs: shallow pits in the tread behind the face
                a0 = rnd.uniform(u0, u1 - 1.5); face_box(bm, fw, yaw, a0, a0 + rnd.uniform(1.2, 3.0), 0.4, rnd.uniform(1.6, 3.0), z1 - rnd.uniform(0.15, 0.4), z1 + 0.05)
            if r < 0.22:      # a missing block
                face_box(bm, fw, yaw, u0 + 0.02, u1 - 0.02, -0.05, dep, z0 + (0.0 if name != "Step0_v03" else 0.0), z1 + 0.05)
            elif r < 0.40:    # a slumped block: cut it out, add it back dropped and tilted
                face_box(bm, fw, yaw, u0 + 0.02, u1 - 0.02, -0.05, dep, z0, z1 + 0.05)
                drop = rnd.uniform(0.25, 0.55); out = rnd.uniform(0.05, 0.3)
                x, y = fw((u0 + u1) / 2, dep / 2 - out)
                R = rot(rz=yaw) @ rot(rx=rnd.uniform(-0.08, 0.0), ry=rnd.uniform(-0.05, 0.05), rz=rnd.uniform(-0.04, 0.04))
                dropped.append(((x, y, z0 + (th - 0.04) / 2 - drop * 0.5), (u1 - u0 - 0.1, dep - 0.1, th - 0.04 - drop * 0.5), R))
            else:             # chipped top edges (45 degree wedges along the arris), one or two per block
                for _ in range(1 + (rnd.random() < 0.5)):
                    c = rnd.uniform(0.4, 1.1); a0 = rnd.uniform(u0, u1 - 1.0); a1 = min(u1, a0 + rnd.uniform(1.0, 3.0))
                    x, y = fw((a0 + a1) / 2, 0.0)
                    add_box(bm, (x, y, z1), (a1 - a0, c * 1.414, c * 1.414), rot(rz=yaw) @ rot(rx=math.pi / 4))
    # broken tier corners (broken steps), not on Step3 (the towers stand there); Step2 kept clear of the tower plinths (to 11.0)
    if name != "Step3":
        for sx in (-1, 1):
            for sy in (-1, 1):
                big = name != "Step2"
                for a, b, d in ((rnd.uniform(2.5, 4.5) if big else rnd.uniform(1.4, 2.2), rnd.uniform(2.5, 4.5) if big else rnd.uniform(1.4, 2.2), th * rnd.uniform(0.4, 0.6)),
                                (rnd.uniform(1.0, 2.0), rnd.uniform(1.0, 2.0), th + 0.1)):   # a broken step: a big shallow bite, then a deep corner
                    add_box(bm, (sx * (h - a / 2 + 0.05), sy * (h - b / 2 + 0.05), z1 - d / 2 + 0.05), (a + 0.1, b + 0.1, d + 0.1), rot(rz=rnd.uniform(-0.12, 0.12)))
    # the near-corner collapse (down to the ground) and the smaller back-corner collapse
    if name in ("Step0_v03", "Step1", "Step2"):
        add_box(bm, (-20.7, 20.7, 2.6), (9.0, 9.0, 7.0), rot(math.radians(14), math.radians(-14), math.radians(45)))
        add_box(bm, (19.6, -19.6, 3.4), (6.0, 6.0, 5.0), rot(math.radians(-12), math.radians(10), math.radians(45)))
    bm.normal_update(); bm.to_mesh(me); bm.free()
    cut = link(me, "RuinCut_" + name); vl.update(); apply_cut(o, cut); bpy.data.objects.remove(cut, do_unlink=True)
    for m in list(o.data.materials): pass
    print("CUT", name)
for i, (c, s, R) in enumerate(dropped): obj_box("StepBlock_slump", c, s, M["stone"], R)

# fallen blocks at the foot: a rubble slope at the near corner, a smaller heap at the back corner, scattered blocks along every foot
AVOID = [(-25.6, 22.0, 1.8)]   # the 1.8 m scale person stays visible
def free_spot(x, y):
    if min(abs(x), abs(y)) < SAFE + 1.5: return False
    return all(math.hypot(x - ax, y - ay) > r for ax, ay, r in AVOID)
def rubble(cx, cy, n, rmax, big, hmax):
    k = 0; tries = 0
    while k < n and tries < n * 20:
        tries += 1
        a = rnd.uniform(0, math.tau); r = rmax * math.sqrt(rnd.random()); x, y = cx + math.cos(a) * r, cy + math.sin(a) * r
        if not free_spot(x, y): continue
        L = rnd.uniform(3.0, 5.0) if rnd.random() < big else rnd.uniform(0.8, 2.2)
        D = min(L, rnd.uniform(1.0, 1.8)); H = rnd.uniform(0.7, 2.0) if L > 2.5 else rnd.uniform(0.5, 1.2)
        z = max(0.0, hmax * (1 - r / rmax)) * rnd.uniform(0.4, 1.0) + H * 0.35
        ob = obj_box("StepRubble", (x, y, z), (L, D, H), M["stone"], rot(rnd.uniform(-0.45, 0.45), rnd.uniform(-0.45, 0.45), rnd.uniform(0, math.pi)))
        vl.update(); mn, mx = bounds(ob)
        if clash(mn, mx, 0.8): bpy.data.objects.remove(ob, do_unlink=True); continue
        k += 1
rubble(-23.0, 23.0, 46, 6.5, 0.22, 3.8)
rubble(21.5, -21.5, 20, 4.5, 0.2, 2.4)
for sx, sy in ((1, 1), (-1, -1), (1, -1), (-1, 1)):
    rubble(sx * 24.8, sy * 18.0, 4, 2.2, 0.3, 0.8); rubble(sx * 18.0, sy * 24.8, 4, 2.2, 0.3, 0.8)

# the Master's patches (thin grey steel, timber cribbing, one stripe band)
def steel(c, s, R=None): return obj_box("StepPatch_steel", c, s, M["steel"], R)
for (x0, y0), (x1, y1) in (((-15.2, 19.4), (-19.4, 15.2)),):   # a shoring frame along the collapse edge of Step1/Step2
    for x, y in ((x0, y0), (x1, y1)): steel((x, y, 2.2), (0.25, 0.25, 4.4))
    L = math.hypot(x1 - x0, y1 - y0); yaw = math.atan2(y1 - y0, x1 - x0)
    steel(((x0 + x1) / 2, (y0 + y1) / 2, 4.3), (L + 0.4, 0.3, 0.3), rot(rz=yaw))
    steel(((x0 + x1) / 2, (y0 + y1) / 2, 2.2), (L * 1.18, 0.12, 0.12), rot(rz=yaw) @ rot(ry=math.atan2(4.2, L)))
for cx, cy in ((-22.0, 17.2), (-17.2, 22.0)):   # timber cribbing under the broken Step0 edge
    for k in range(7):
        z = 0.15 + k * 0.3; yaw = 0.0 if k % 2 == 0 else math.pi / 2
        for off in (-0.8, 0.8):
            dx, dy = (0.0, off) if k % 2 == 0 else (off, 0.0)
            obj_box("StepPatch_crib", (cx + dx, cy + dy, z), (2.4, 0.3, 0.3), M["timber"], rot(rz=yaw))
# steel straps round three cracked blocks and steel plates over two holes (on the near faces, off the arms)
for x in (-14.0, -16.5):
    steel((x, 18.5 + 0.03, 3.3), (0.15, 0.06, 2.3))
    steel((x, 18.5 - 0.7, 4.4 + 0.03), (0.15, 1.45, 0.06))
steel((-23.5 - 0.03, 17.4, 1.1), (0.06, 0.15, 2.3))
steel((-23.5 - 0.04, 18.9, 1.0), (0.08, 2.6, 1.8)); steel((17.8, 23.5 + 0.04, 1.0), (2.6, 0.08, 1.8))
# a narrow steel stair over the rubble to the Step0 tread, with ONE black and yellow stripe band on its rail
sx0, w, run, rise = -16.6, 1.0, 3.6, 2.2   # clear of the hopper mouths (10.5-14.5 off the axis)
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
REPORT = {"ruin_v01": {"locked_parts_checked": len(bl), "locked_parts_moved": moved, "support_lost": lost,
          "walk_points_checked": len(nw), "locked_parts_newly_buried_in_stone": buried, "walk_spots_blocked_by_new_stone": blocked,
          "supported_points_old": sum(sum(v) for v in bs.values()), "supported_points_new": sum(sum(v) for v in ns.values()),
          "new_objects": {"slumped_blocks": len(dropped), "rubble_blocks": sum(1 for o in bpy.data.objects if o.name.startswith("StepRubble")),
                          "patch_parts": sum(1 for o in bpy.data.objects if o.name.startswith("StepPatch"))}}}
print("CHECK", json.dumps(REPORT)[:1500])
with open(CHECK, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1)

# ---------- 4. save + render ----------
bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND)
LM = {"locked": flat("LM_locked", (0.62, 0.30, 0.08)), "free": M["stone"], "draft": flat("LM_draft", (0.42, 0.18, 0.45)), "people": flat("LM_people", (0.9, 0.9, 0.9))}
ST = {"locked": flat("ST_bronze", (0.20, 0.16, 0.12), 0.6), "free": flat("ST_stone", (0.34, 0.31, 0.28), 0.95), "draft": flat("ST_draft", (0.22, 0.18, 0.15), 0.7),
      "people": flat("ST_people", (0.95, 0.75, 0.10))}
def group(n):
    if is_people(n): return "people"
    if n.startswith("Exhaust"): return "draft"
    if n.startswith("StepPatch") or n.startswith("StepBlock") or n.startswith("StepRubble"): return n
    if is_free(n): return "free"
    return "locked"
def paint(P):
    for o in bpy.data.objects:
        if o.type != "MESH" or o.name.startswith("Ground"): continue
        g = group(o.name)
        if g.startswith("StepPatch"):
            m = M["stripe"] if "stripe" in g else (M["timber"] if "crib" in g else M["steel"])
        elif g.startswith(("StepBlock", "StepRubble")): m = P["free"]
        else: m = P[g]
        if o.data.users > 1: o.data = o.data.copy()
        o.data.materials.clear(); o.data.materials.append(m)
        for s in o.material_slots: s.link = "DATA"
paint(LM)
for v in ("ground", "pulpit", "far", "near", "top"): shot("map", v)
paint(ST)
for v in ("ground", "pulpit", "far", "near"): shot("stone", v)
black_pass("black")
print("DONE", CHECK)
