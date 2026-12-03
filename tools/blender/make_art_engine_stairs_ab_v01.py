# Art, 2026-12-04: ENGINE STAIRS, two options A (stone) and B (black cast iron). Blender only (Eevee), no AI.
# Brief (Lead, director-approved): the stairs keep the same place, route and job and still reach the lever.
#   A STONE: cut into the Ancient engine from the start; S2 stone, worn and cracked but usable; carving rule (small hand-cut tick notches).
#   B DARK ANCIENT METAL: black cast iron, cast in one piece, no bolts, rivets or welds; rubbed gold where hands and feet touch;
#     must read unlike the Master's forged grey steel.
#   In both, the Master's grey steel only as small repairs.
# Wear and story only from GM's note "how the Ancients worked the engine v01" (office/gm b3d8c15, PROPOSED): stone flights cut into the face,
#   bottom steps worn into dips by feet, tick-ring line on the tread edges; cast flights one piece, keyed into the stone, tick-ring edges, gold wear.
#   (GM's fallen-flight ruin is NOT built: the brief says the stairs must stay usable.)
# Starts from the ruin v01 (ART_EngineRuin_v01.blend, unchanged). Every tread keeps its top (same rise, run, width); the Pulpit deck keeps its top.
# The old v03 stair parts (treads, stringers, rails, Pulpit deck, posts and rails) are replaced by the option's parts.
# FUNCTION CHECK: each old tread and deck spot still has a walking surface at its old height (+/- 4 cm worn dips);
#   points 0.3 / 1.0 / 1.8 m above every tread, deck and the lever spot are clear; no other locked part is newly buried.
# Run (one option per run): blender -b --factory-startup --python tools/blender/make_art_engine_stairs_ab_v01.py -- A
#                           blender -b --factory-startup --python tools/blender/make_art_engine_stairs_ab_v01.py -- B
import bpy, bmesh, os, sys, math, random, json
from mathutils import Vector, Matrix
from mathutils.bvhtree import BVHTree

OPT = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else "A"
assert OPT in ("A", "B")
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
RD = os.path.join(GBD, "renders")
SRC = os.path.join(GBD, "ART_EngineRuin_v01.blend")
TAG = {"A": "A_stone", "B": "B_castiron"}[OPT]
BLEND = os.path.join(GBD, "ART_EngineStairs_%s_v01.blend" % TAG)
CHECK = os.path.join(RD, "ART_EngineStairs_%s_function_check_v01.json" % TAG)
VIEWS = ("ground", "pulpit", "far", "stair")
def outp(view): return os.path.join(RD, "ART_EngineStairs_%s_%s_v01.png" % (TAG, view))
for p in [BLEND, CHECK] + [outp(v) for v in VIEWS]:
    if os.path.exists(p): raise SystemExit("EXISTS, not overwriting: " + p)
rnd = random.Random(7 if OPT == "A" else 8)

bpy.ops.wm.open_mainfile(filepath=SRC)
sc = bpy.context.scene; vl = bpy.context.view_layer
for c in ("State_idle", "State_rev", "State_shift"): vl.layer_collection.children[c].exclude = (c != "State_rev")
sc.render.engine = "BLENDER_EEVEE"
vl.update()

OLD = ("Tread_v03", "Stringer_v03", "StairRail_v03", "PulpitPost_v03", "PulpitRailPost_v03", "PulpitRail_v03", "Pulpit_v03")
FREE = ("Step", "PyramidTop", "Core", "Exhaust")
def is_people(n): return n.startswith(("Master_", "Scale_"))
def bounds(o):
    cs = [o.matrix_world @ Vector(c) for c in o.bound_box]
    return [min(c[i] for c in cs) for i in range(3)], [max(c[i] for c in cs) for i in range(3)]
meshes = [o for o in bpy.data.objects if o.type == "MESH" and o.visible_get()]
TREADS = [bounds(o) for o in meshes if o.name.startswith("Tread_v03")]
DECKS = [bounds(o) for o in meshes if o.name.startswith("Pulpit_v03")]
POSTS = [bounds(o) for o in meshes if o.name.startswith("PulpitPost_v03")]
PRAILS = [bounds(o) for o in meshes if o.name.startswith("PulpitRail_v03")]
PEOPLE = [bounds(o) for o in meshes if is_people(o.name) and o.name.endswith("_body")]
LEVER = bounds(bpy.data.objects["Lever_rev"])
LOCKED = [(o.name,) + tuple(bounds(o)) for o in meshes
          if not o.name.startswith(OLD + FREE) and not is_people(o.name) and not o.name.startswith("Ground")]
LOCKB = [(mn, mx) for n, mn, mx in LOCKED if not n.startswith(("Intake", "LowBay"))]
def clash(mn, mx, pad):
    return any(all(mn[i] < b[i] + pad and mx[i] > a[i] - pad for i in range(3)) for a, b in LOCKB)
def top_below(x0, x1, y0, y1, zmax):
    """highest top of a locked part under this footprint (below zmax), else 0"""
    t = 0.0
    for a, b in LOCKB:
        if a[0] < x1 and b[0] > x0 and a[1] < y1 and b[1] > y0 and b[2] < zmax: t = max(t, b[2])
    return t
for o in [o for o in bpy.data.objects if o.name.startswith(OLD)]: bpy.data.objects.remove(o, do_unlink=True)

# ---------- materials ----------
def flat(name, rgb, rough=0.85, metal=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True; b = m.node_tree.nodes.get("Principled BSDF")
    b.inputs["Base Color"].default_value = (*rgb, 1); b.inputs["Roughness"].default_value = rough; b.inputs["Metallic"].default_value = metal; return m
MAT = {"stone": flat("SA_stone", (0.34, 0.31, 0.28), 0.95), "worn": flat("SA_worn", (0.47, 0.44, 0.39), 0.7), "cut": flat("SA_cut", (0.11, 0.10, 0.09), 1.0),
       "iron": flat("SB_castiron", (0.030, 0.030, 0.034), 0.55, 0.6), "gold": flat("SB_goldwear", (0.85, 0.62, 0.22), 0.3, 1.0),
       "steel": flat("SR_steel", (0.50, 0.52, 0.55), 0.6, 0.3), "stripe": flat("SR_stripe", (0.95, 0.75, 0.05), 0.5)}
BMS = {}
SHAPES = []   # every solid made, for an exact inside test (touching faces in a merged mesh fool a ray-parity test)
def bm_of(k):
    if k not in BMS: BMS[k] = bmesh.new()
    return BMS[k]
def add_box(k, mn, mx, pad=None):
    """axis box into material bucket k; with pad, skipped (False) if it clashes with a locked part"""
    if pad is not None and clash(mn, mx, pad): return False
    SHAPES.append(("box", list(mn), list(mx)))
    bm = bm_of(k); vs = [bm.verts.new((x, y, z)) for x in (mn[0], mx[0]) for y in (mn[1], mx[1]) for z in (mn[2], mx[2])]
    for f in ((0, 1, 3, 2), (4, 6, 7, 5), (0, 4, 5, 1), (2, 3, 7, 6), (0, 2, 6, 4), (1, 5, 7, 3)): bm.faces.new([vs[i] for i in f])
    return True
def prism(k, a, w0, w1, prof):
    """profile [(coord on axis a, z)] extruded across the other horizontal axis from w0 to w1"""
    SHAPES.append(("prism", a, min(w0, w1), max(w0, w1), list(prof)))
    bm = bm_of(k); w = 1 - a; ring = []
    for ww in (w0, w1):
        r = []
        for ca, z in prof:
            v = [0.0, 0.0, z]; v[a] = ca; v[w] = ww; r.append(bm.verts.new(v))
        ring.append(r)
    n = len(prof); bm.faces.new(ring[0]); bm.faces.new(list(reversed(ring[1])))
    for i in range(n): bm.faces.new((ring[0][i], ring[0][(i + 1) % n], ring[1][(i + 1) % n], ring[1][i]))
def cyl(k, p0, p1, r, n=10):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0; SHAPES.append(("cyl", p0.copy(), p1.copy(), r))
    M = Matrix.Translation((p0 + p1) / 2) @ d.to_track_quat("Z", "Y").to_matrix().to_4x4()
    bmesh.ops.create_cone(bm_of(k), cap_ends=True, segments=n, radius1=r, radius2=r, depth=d.length, matrix=M)
def box_ax(k, a, ca0, ca1, w0, w1, z0, z1, pad=None):
    mn, mx = [0, 0, z0], [0, 0, z1]; w = 1 - a
    mn[a], mx[a] = min(ca0, ca1), max(ca0, ca1); mn[w], mx[w] = min(w0, w1), max(w0, w1)
    return add_box(k, mn, mx, pad)

# ---------- flights: group the old treads ----------
flights = {}
for mn, mx in TREADS:
    a = 0 if (mx[0] - mn[0]) < (mx[1] - mn[1]) else 1; w = 1 - a
    c = [(mn[i] + mx[i]) / 2 for i in range(3)]
    key = (a, 1 if c[w] > 0 else -1, 1 if c[a] > 0 else -1)
    flights.setdefault(key, []).append((mn, mx))
for k in flights: flights[k].sort(key=lambda t: t[1][2])
NEAR = (0, 1, -1)        # the flight seen from the ground corner and the stair camera (-x side of the +y face)
FACE = 23.5              # the Step0 face; the stairs are cut into it
REPAIRS = 0

for key, fl in flights.items():
    a, fs, s = key; w = 1 - a
    near = key == NEAR
    wmin, wmax = fl[0][0][w], fl[0][1][w]
    inner = (wmin, fs * FACE) if fs > 0 else (fs * FACE, wmax)    # the part of the width inside the face
    outer = (fs * FACE, wmax) if fs > 0 else (wmin, fs * FACE)
    for i, (mn, mx) in enumerate(fl):
        z1 = mx[2]; F = mx[a] if s > 0 else mn[a]; B = F - s * (mx[a] - mn[a] + 0.01)   # nosing (downhill) and back
        if OPT == "A":
            # --- A: a solid stone step block; bottom steps worn into dips, nosings rounded by feet, some cracked
            low = i < 5
            dip = rnd.uniform(0.015, 0.04) if low else rnd.uniform(0.0, 0.01)
            c = rnd.uniform(0.05, 0.07) if low else rnd.uniform(0.02, 0.04)   # nosings rounded by feet (kept inside the first 7 cm)
            zt = z1 - dip
            broken = near and i in (0, 1)       # the Master's small repair: two broken foot treads, outer half gone
            parts = [inner] if broken else [inner, outer]; cracked = False
            if not broken and rnd.random() < 0.25:   # a crack across the step: two pieces, one settled 1.5 cm
                cut = wmin + rnd.choice((rnd.uniform(0.85, 1.4), rnd.uniform(1.6, 2.15))); parts = [(wmin, cut - 0.015), (cut + 0.015, wmax)]; cracked = True
            for j, (w0, w1) in enumerate(parts):
                mnb = [0, 0, 0.06]; mxb = [0, 0, zt]; mnb[a], mxb[a] = min(F, B), max(F, B); mnb[w], mxb[w] = w0, w1
                zb = 0.06 if not clash(mnb, mxb, 0.03) else zt - 0.4
                zz = zt - (min(0.015, 0.04 - dip) if (cracked and j == 1) else 0.0)   # the settled piece; total wear stays within 4 cm
                prism("stone", a, w0, w1, [(F, zb), (B, zb), (B, zz), (F - s * c, zz), (F, zz - c)])
                if low: box_ax("worn", a, F - s * c, B + s * 0.03, w0 + 0.5, w1 - 0.5, zz, zz + 0.004)
            if broken:
                REPAIRS += 1
                box_ax("steel", a, F, B, outer[0], outer[1], z1 - 0.05, z1)                 # steel plate tread over the broken outer half
                box_ax("steel", a, F - s * 0.02, F - s * 0.08, outer[0], outer[1], 0.06, z1 - 0.05)   # its steel leg
            if not low:   # the carving rule: small hand-cut tick notches along the riser (tick-ring line)
                t = wmin + 0.12
                while t < wmax - 0.12:
                    box_ax("cut", a, F + s * 0.004, F - s * 0.002, t - 0.02, t + 0.02, zz - 0.09, zz - 0.03); t += 0.2
            # stone cheek walls (parapets), stepped with the treads, at both edges; a gap at the broken foot (steel rail there)
            for ew, side in ((wmin, "in" if fs > 0 else "out"), (wmax, "out" if fs > 0 else "in")):
                if broken and side == "out": continue
                ok = box_ax("stone", a, F, B, ew - 0.15, ew + 0.15, 0.06, z1 + 0.95, pad=0.03)
                if not ok: box_ax("stone", a, F, B, ew - 0.15, ew + 0.15, z1 - 0.5, z1 + 0.95, pad=0.03)
        else:
            # --- B: a cast iron tread plate with a thick nosing, a tick-ring of cast teeth under it, gold wear where feet land
            box_ax("iron", a, F, B, wmin, wmax, z1 - 0.06, z1)
            box_ax("iron", a, F, F - s * 0.06, wmin, wmax, z1 - 0.13, z1)
            t = wmin + 0.1
            while t < wmax - 0.1:
                box_ax("iron", a, F + s * 0.015, F - s * 0.02, t - 0.02, t + 0.02, z1 - 0.18, z1 - 0.13); t += 0.15
            if near and i == 1:
                REPAIRS += 1; box_ax("steel", a, F + s * 0.01, B, wmin + 0.4, wmax - 0.4, z1 - 0.05, z1 + 0.003)   # the Master's steel plate over a cracked tread
            else:
                g = 0.30 if i < 6 else 0.22
                box_ax("gold", a, F - s * 0.01, F - s * 0.20, (wmin + wmax) / 2 - (wmax - wmin) * g, (wmin + wmax) / 2 + (wmax - wmin) * g, z1, z1 + 0.004)
    # flight-long parts for B: cast side plates (one piece, keyed into the ground), cast rails with gold rub, balusters
    if OPT == "B":
        mn0, mx0 = fl[0]; mnL, mxL = fl[-1]
        F0 = mx0[a] if s > 0 else mn0[a]; BL = (mnL[a] if s > 0 else mxL[a])
        t0, tL = mx0[2], mxL[2]
        for ew in (wmin, wmax):
            for w0, w1 in ((ew - 0.05, ew + 0.05),):
                prism("iron", a, w0, w1, [(F0 + s * 0.15, -0.25), (F0 + s * 0.15, t0 + 0.12), (BL, tL + 0.12), (BL, tL - 0.75), (F0 - s * 0.9, -0.25)])
            # keyed foot: a cast shoe sunk into the stone at the bottom
            box_ax("iron", a, F0 + s * 0.35, F0 - s * 0.6, ew - 0.12, ew + 0.12, -0.2, 0.25)
            # handrail (hands rubbed it gold along the top) and cast balusters every third tread
            inward = 0.06 if ew == wmin else -0.06
            r0 = (F0, t0 + 0.95); rL = (BL, tL + 0.95)
            def P(ca, z, ww): v = [0.0, 0.0, z]; v[a] = ca; v[w] = ww; return v
            cyl("iron", P(r0[0], r0[1], ew + inward), P(rL[0], rL[1], ew + inward), 0.045)
            if not (near and ew == (wmax if fs > 0 else wmin)):
                cyl("gold", P(r0[0], r0[1] + 0.035, ew + inward), P(rL[0], rL[1] + 0.035, ew + inward), 0.022)
            else:   # the Master's steel splint clamped over a cracked rail near the foot, one stripe band
                REPAIRS += 1
                ca_a = F0 - s * 0.2; ca_b = F0 - s * 1.6
                za = t0 + 0.95 + (tL - t0) * (abs(ca_a - F0) / abs(BL - F0)); zb_ = t0 + 0.95 + (tL - t0) * (abs(ca_b - F0) / abs(BL - F0))
                cyl("steel", P(ca_a, za + 0.06, ew + inward), P(ca_b, zb_ + 0.06, ew + inward), 0.035)
                cyl("stripe", P(ca_a - s * 0.5, za + 0.06 + (zb_ - za) * 0.36, ew + inward), P(ca_a - s * 0.75, za + 0.06 + (zb_ - za) * 0.54, ew + inward), 0.04)
                cyl("gold", P(ca_b, zb_ + 0.035, ew + inward), P(rL[0], rL[1] + 0.035, ew + inward), 0.022)
            for i, (mn, mx) in enumerate(fl):
                if i % 3 == 1:
                    F = mx[a] if s > 0 else mn[a]; ca = F - s * 0.14
                    zr = t0 + 0.95 + (tL - t0) * (abs(ca - F0) / abs(BL - F0))
                    box_ax("iron", a, ca - 0.035, ca + 0.035, ew + inward - 0.035, ew + inward + 0.035, mx[2], zr)

# ---------- the Pulpit decks (top kept), their supports and rails ----------
for mn, mx in DECKS:
    if OPT == "A": add_box("stone", (mn[0], mn[1], mx[2] - 0.5), mx)
    else:
        add_box("iron", (mn[0], mn[1], mx[2] - 0.12), mx)
        add_box("iron", (mn[0] + 0.1, mn[1] + 0.1, mx[2] - 0.32), (mx[0] - 0.1, mx[1] - 0.1, mx[2] - 0.12))   # cast ribbed under-plate
        cx, cy = (mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2; hx, hy = (mx[0] - mn[0]) * 0.18, (mx[1] - mn[1]) * 0.18
        add_box("gold", (cx - hx, cy - hy, mx[2]), (cx + hx, cy + hy, mx[2] + 0.004))
for mn, mx in POSTS:
    cx, cy = (mn[0] + mx[0]) / 2, (mn[1] + mx[1]) / 2
    if OPT == "A":
        h = 0.26; zb = max(mn[2], top_below(cx - h, cx + h, cy - h, cy + h, mx[2] - 0.6))
        add_box("stone", (cx - h, cy - h, zb), (cx + h, cy + h, mx[2] - 0.45))
    else:
        cyl("iron", (cx, cy, mn[2]), (cx, cy, mx[2] - 0.25), 0.15, 12)
        add_box("iron", (cx - 0.24, cy - 0.24, mn[2]), (cx + 0.24, cy + 0.24, mn[2] + 0.3))   # cast foot keyed into the stone
for mn, mx in PRAILS:
    ax = 0 if (mx[0] - mn[0]) > (mx[1] - mn[1]) else 1; o = 1 - ax
    lc = (mn[o] + mx[o]) / 2; zdeck = mn[2] - 0.95
    u = mn[ax]
    while u < mx[ax] - 0.01:
        u1 = min(u + 0.5, mx[ax])
        if OPT == "A":
            box_ax("stone", ax, u, u1, lc - 0.11, lc + 0.11, zdeck, mx[2], pad=0.06)
        else:
            box_ax("iron", ax, (u + u1) / 2 - 0.03, (u + u1) / 2 + 0.03, lc - 0.03, lc + 0.03, zdeck, mx[2] - 0.04, pad=0.04)
        u = u1
    if OPT == "B":
        p0 = [0, 0, mx[2] - 0.03]; p1 = [0, 0, mx[2] - 0.03]; p0[ax], p1[ax] = mn[ax], mx[ax]; p0[o] = p1[o] = lc
        cyl("iron", p0, p1, 0.045)
        g0 = list(p0); g1 = list(p1); g0[2] = g1[2] = mx[2] + 0.005
        if abs(lc) < 21.5 and abs(lc) > 20.5:   # the inner rail at the lever: rubbed gold by the hand at the lever
            g0[ax], g1[ax] = -1.8, 1.8; cyl("gold", g0, g1, 0.022)

made = []
for k, bm in BMS.items():
    me = bpy.data.meshes.new("Stair%s_%s" % (OPT, k))
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=0.0001); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(me); bm.free()
    nm = ("StairRep_" if k in ("steel", "stripe") else "Stair%s_" % OPT) + k
    ob = bpy.data.objects.new(nm, me); sc.collection.objects.link(ob); ob.data.materials.append(MAT[k]); made.append(ob)
vl.update()

# ---------- function check ----------
def bvh(o):
    vs = [o.matrix_world @ v.co for v in o.data.vertices]; fsx = [tuple(p.vertices) for p in o.data.polygons]
    return BVHTree.FromPolygons(vs, fsx)
SOL = [bvh(o) for o in made]
def in_poly(x, y, poly):
    c = False; n = len(poly)
    for i in range(n):
        (x1, y1), (x2, y2) = poly[i], poly[(i + 1) % n]
        if (y1 > y) != (y2 > y) and x < x1 + (y - y1) * (x2 - x1) / (y2 - y1): c = not c
    return c
def inside(p):
    p = Vector(p); e = 0.002
    for sh in SHAPES:
        if sh[0] == "box":
            if all(sh[1][i] + e < p[i] < sh[2][i] - e for i in range(3)): return True
        elif sh[0] == "prism":
            a = sh[1]; w = 1 - a
            if sh[2] + e < p[w] < sh[3] - e and in_poly(p[a], p[2], sh[4]): return True
        else:
            p0, p1, r = sh[1], sh[2], sh[3]; d = p1 - p0; t = max(0.0, min(1.0, (p - p0).dot(d) / d.length_squared))
            if 0.0 < t < 1.0 and (p0 + d * t - p).length < r - e: return True
    return False
def surface_z(x, y, z0):
    best = None
    for b in SOL:
        hit = b.ray_cast(Vector((x, y, z0 + 0.6)), Vector((0, 0, -1)), 1.2)
        if hit[0] is not None and (best is None or hit[0].z > best): best = hit[0].z
    return best
def grid(mn, mx): return [(mn[0] + a * (mx[0] - mn[0]), mn[1] + b * (mx[1] - mn[1])) for a in (0.25, 0.5, 0.75) for b in (0.25, 0.5, 0.75)]
tops_ok, tops_bad, walk_n, walk_bad = 0, [], 0, []
for kind, boxes in (("tread", TREADS), ("deck", DECKS)):
    for mn, mx in boxes:
        z1 = mx[2]; good = True
        for x, y in grid(mn, mx):
            sz = surface_z(x, y, z1)
            if sz is None or not (z1 - 0.045 <= sz <= z1 + 0.006): good = False
            for hz in (0.3, 1.0, 1.8):
                walk_n += 1
                if inside((x, y, z1 + hz)): walk_bad.append((kind, round(x, 2), round(y, 2), round(z1 + hz, 2)))
        if good: tops_ok += 1
        else: tops_bad.append((kind, [round(v, 2) for v in mn]))
for mn, mx in PEOPLE:
    for x, y in grid(mn, mx):
        for hz in (0.3, 1.0, 1.8):
            walk_n += 1
            if inside((x, y, mn[2] + hz)): walk_bad.append(("person", round(x, 2), round(y, 2)))
lever_spot = [((LEVER[0][0] + LEVER[1][0]) / 2, LEVER[1][1] + 0.35, 3.9 + hz) for hz in (0.3, 1.0, 1.8)]
lever_bad = [p for p in lever_spot if inside(p)]
buried = []
for n, mn, mx in LOCKED:
    pts = [Vector((mn[0] + a * (mx[0] - mn[0]), mn[1] + c * (mx[1] - mn[1]), mn[2] + e * (mx[2] - mn[2])))
           for a in (0.2, 0.5, 0.8) for c in (0.2, 0.5, 0.8) for e in (0.2, 0.5, 0.8)]
    if any(inside(p) for p in pts): buried.append(n)
REPORT = {"stairs_%s_v01" % TAG: {"flights": len(flights), "treads_checked": len(TREADS), "decks_checked": len(DECKS),
          "walking_surface_at_old_height": "%d of %d" % (tops_ok, len(TREADS) + len(DECKS)), "surface_missing_or_moved": tops_bad,
          "walk_points_checked": walk_n, "walk_points_blocked": walk_bad, "lever_spot_blocked": lever_bad,
          "other_locked_parts_checked": len(LOCKED), "other_locked_parts_newly_buried": sorted(set(buried)), "master_steel_repairs": REPAIRS}}
print("CHECK", json.dumps(REPORT)[:1500])
with open(CHECK, "w", encoding="utf-8") as f: json.dump(REPORT, f, indent=1)
bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True); print("SAVED", BLEND)

# ---------- renders: the stone look of the ruin sheet; the stairs in their own materials ----------
ST = {"locked": flat("ST_bronze", (0.20, 0.16, 0.12), 0.6), "free": flat("ST_stone", (0.34, 0.31, 0.28), 0.95), "draft": flat("ST_draft", (0.22, 0.18, 0.15), 0.7),
      "people": flat("ST_people", (0.95, 0.75, 0.10)), "steel": MAT["steel"], "timber": flat("ST_timber", (0.36, 0.25, 0.15)), "stripe": MAT["stripe"]}
for o in bpy.data.objects:
    if o.type != "MESH" or o.name.startswith(("Ground", "Stair")): continue
    n = o.name
    if is_people(n): m = ST["people"]
    elif n.startswith("StepPatch"): m = ST["stripe"] if "stripe" in n else (ST["timber"] if "crib" in n else ST["steel"])
    elif n.startswith("Exhaust"): m = ST["draft"]
    elif n.startswith(FREE): m = ST["free"]
    else: m = ST["locked"]
    if o.data.users > 1: o.data = o.data.copy()
    o.data.materials.clear(); o.data.materials.append(m)
    for sl in o.material_slots: sl.link = "DATA"
def newcam(name, loc, at, lens):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    co = bpy.data.objects.new(name, cd); sc.collection.objects.link(co)
    co.location = loc; co.rotation_mode = "QUATERNION"; co.rotation_quaternion = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return co
CAMS = {"ground": newcam("Cam_stairs_ground", (-40.0, 26.0, 1.7), (-13.0, 12.0, 9.5), 22),
        "pulpit": bpy.data.objects["Cam_pulpit_eye"], "far": bpy.data.objects["Cam_far110_v07"],
        "stair": newcam("Cam_stairs_close", (-14.5, 31.5, 2.4), (-4.2, 22.4, 2.6), 26)}
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1536, 1024, 100
sc.render.use_freestyle = False; sc.render.image_settings.file_format = "PNG"
for v in VIEWS:
    sc.camera = CAMS[v]; sc.render.filepath = outp(v); bpy.ops.render.render(write_still=True); print("RENDERED", v)
print("DONE", TAG)
