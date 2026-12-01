# #26 v1 Throne surround: the pyramid (stage 0 grey boxes). Art, 2026-12-01.
# Brief: reports/Mechanist - Throne surround v0.md section 5. Director: "the end silhouette should be similar to a
# pyramid ... maybe a pyramid with four corner towers?" No glow from below: light comes from the top
# (lit corner-tower caps, a burning apex, the ship beam).
# Opens PH_RelicOpt2_FlywheelThrone_s0_v02.blend (never saved over), adds one option, saves a NEW file, renders.
# Run: blender -b ArtSource/Relic/Options/PH_RelicOpt2_FlywheelThrone_s0_v02.blend --python tools/blender/make_throne_pyramid.py -- <P1|P2|P3> [overwrite]
import bpy, math, os, sys
from mathutils import Vector
sys.path.insert(0, os.path.dirname(__file__))
import make_relic_options as R
import make_throne_surround as TS                    # quad(), rot_parts(), ROT, SUF

ROOT = R.ROOT
OUT = os.path.join(ROOT, "ArtSource", "Relic", "Options", "Pyramid")
RD = os.path.join(ROOT, "ArtSource", "Relic", "Options", "renders")
VER = "v01"
DECK, EDGE, CH = 1.4, 14.5, 2.0                       # deck top, plinth half width, arm channel half width
TIERS = [(14.5, 4.0), (11.8, 6.6), (9.0, 9.2), (6.2, 11.8)]   # P1 steps: (half width, top z), ~2.6 m each
quad, ROT, SUF = TS.quad, TS.ROT, TS.SUF
STATE = {}                                           # name -> list of objects, toggled per render

def reg(key, objs):
    STATE.setdefault(key, []).extend(objs if isinstance(objs, list) else [objs])
    return objs

def frustum(h0, z0, h1, z1, cx=0.0, cy=0.0):
    V = [(cx - h0, cy - h0, z0), (cx + h0, cy - h0, z0), (cx + h0, cy + h0, z0), (cx - h0, cy + h0, z0),
         (cx - h1, cy - h1, z1), (cx + h1, cy - h1, z1), (cx + h1, cy + h1, z1), (cx - h1, cy + h1, z1)]
    return (V, [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)])

def label(text, loc, rot, key, coll, size=1.0):
    cu = bpy.data.curves.new("n", "FONT"); cu.body = text; cu.size = size
    cu.align_x = "CENTER"; cu.align_y = "CENTER"; cu.extrude = 0.02
    to = bpy.data.objects.new("t", cu); bpy.context.scene.collection.objects.link(to)
    to.location = loc; to.rotation_euler = (0, 0, rot)
    dg = bpy.context.evaluated_depsgraph_get()
    me = bpy.data.meshes.new_from_object(to.evaluated_get(dg)); me.materials.clear(); me.materials.append(R.mat(key))
    no = bpy.data.objects.new("DialNum_" + text, me); no.matrix_world = to.matrix_world.copy()
    coll.objects.link(no); bpy.data.objects.remove(to); bpy.data.curves.remove(cu)
    return no

# ---------- shared: four corner towers with a cap that is lit (awake) or dark (asleep) ----------
def corner_towers(coll, top=13.0, short=6.0, c=12.9, w=1.3):
    for k in range(4):
        rp = lambda parts: TS.rot_parts(parts, ROT[k])
        reg("tall%d" % k, R.obj("CornerTower" + SUF[k], rp([R.p_box((c - w, -c - w, DECK), (c + w, -c + w, top - 1.4)),
                                                              R.p_box((c - w - 0.3, -c - w - 0.3, top - 1.4), (c + w + 0.3, -c + w + 0.3, top - 1.1))]), "stone", coll=coll))
        reg("lit%d" % k, R.obj("CornerCapLit" + SUF[k], rp([R.p_box((c - w + 0.2, -c - w + 0.2, top - 1.1), (c + w - 0.2, -c + w - 0.2, top))]), "ember", coll=coll))
        reg("dark%d" % k, R.obj("CornerCapDark" + SUF[k], rp([R.p_box((c - w + 0.2, -c - w + 0.2, top - 1.1), (c + w - 0.2, -c + w - 0.2, top))]), "steel_lo", coll=coll))
        reg("short%d" % k, R.obj("CornerStub" + SUF[k], rp([R.p_box((c - w, -c - w, DECK), (c + w, -c + w, short)),
                                                           R.p_box((c - w + 0.2, -c - w + 0.2, short), (c + w - 0.2, -c + w - 0.2, short + 0.6))]), "stone", coll=coll))

# ---------- P1: stepped pyramid ----------
def opt_P1(coll):
    for i, (h, z1) in enumerate(TIERS):                # each tier is 4 quadrant blocks; the arms lie in 2 m channels
        z0 = DECK if i == 0 else TIERS[i - 1][1]
        reg("tier%d" % i if i else "tier0", [])
        objs = quad("Tier%d" % (i + 1), [R.p_box((CH, -h, z0), (h, -CH, z1))], "stone", coll)
        for k, o in enumerate(objs): reg("tier%d_%d" % (i, k), o)
    # feed hoppers on the lowest step (z 4.0), clear of the headers, chute into the block flank
    cx, cy, b, t = 6.0, -13.0, TIERS[0][1], 7.0
    lo, hi = 0.7, 1.2
    hop = [([(cx - lo, cy - lo, b), (cx + lo, cy - lo, b), (cx + lo, cy + lo, b), (cx - lo, cy + lo, b),
             (cx - hi, cy - hi, t), (cx + hi, cy - hi, t), (cx + hi, cy + hi, t), (cx - hi, cy + hi, t)],
            [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)])]
    quad("Hopper", hop, "steel", coll)
    quad("Chute", [R.p_cyl((cx - 0.9, cy + 0.6, 5.2), (1.4, -11.0, 4.4), 0.3, n=8)], "steel_lo", coll)
    # firing-order dial on the top floor: one numbered plate per quadrant round the hub, sector 1 lit
    z = TIERS[-1][1]
    for k, n in enumerate([1, 3, 4, 2]):
        p = TS.rot_parts([R.p_box((CH + 0.4, -5.6, z), (5.6, -CH - 0.4, z + 0.12))], ROT[k])
        reg("tier3_%d" % k, R.obj("DialPlate_%d" % n, p, "ember" if n == 1 else "brass", coll=coll))
        c = ROT[k] @ Vector((3.8, -3.8, z + 0.14))
        reg("tier3_%d" % k, label(str(n), tuple(c), math.radians(90 * k), "heat" if n == 1 else "liner", coll, 1.6))
    # apex: a capstone frame over the hub (4 posts, a ring, a pyramid cap with the beam through it)
    # tall and sharp so the whole outline reads as a pyramid: open gallery (posts) then a steep cap to ~24 m
    a0, a1, ap = z, z + 1.8, 4.4
    posts = [R.p_box((x - 0.5, y - 0.5, a0), (x + 0.5, y + 0.5, a1)) for x in (-ap, ap) for y in (-ap, ap)]
    reg("apexposts", R.obj("ApexPosts", posts, "blued", coll=coll))
    reg("apexstone", R.obj("ApexCap", [frustum(ap + 0.8, a1, 1.2, 22.4)], "stone", coll=coll))
    reg("apexlit", R.obj("ApexLit", [frustum(1.2, 22.4, 0.5, 24.0)], "ember", coll=coll))
    reg("apexdark", R.obj("ApexDark", [frustum(1.2, 22.4, 0.5, 24.0)], "steel_lo", coll=coll))
    corner_towers(coll, top=10.0, short=5.0)

# ---------- P2: iron frame ----------
def opt_P2(coll):
    corner_towers(coll, top=9.0, short=6.0)
    crown_z, crown_r, c = 27.0, 3.6, 12.9
    legs = []
    for k in range(4):
        a = ROT[k] @ Vector((c, -c, 9.0)); b = ROT[k] @ Vector((crown_r * 0.8, -crown_r * 0.8, crown_z))
        legs.append((a, b)); R.obj("FrameLeg" + SUF[k], [R.p_cyl(tuple(a), tuple(b), 0.6, n=4)], "blued", coll=coll)
    ties = []
    for k in range(4):                                  # horizontal ties and X braces between neighbouring legs
        (a, b), (c2, d) = legs[k], legs[(k + 1) % 4]
        ts = (0.0, 0.3, 0.58, 0.82)
        pts = [(a.lerp(b, t), c2.lerp(d, t)) for t in ts]
        for p, q in pts[1:]: ties.append(R.p_cyl(tuple(p), tuple(q), 0.22, n=4))
        for (p0, q0), (p1, q1) in zip(pts, pts[1:]):
            ties.append(R.p_cyl(tuple(p0), tuple(q1), 0.16, n=4)); ties.append(R.p_cyl(tuple(q0), tuple(p1), 0.16, n=4))
    R.obj("FrameLattice", ties, "steel_lo", coll=coll)
    R.obj("Crown", [R.p_ring((0, 0, crown_z + 0.6), "z", crown_r + 0.9, crown_r - 0.3, 1.6, n=24)], "blued", coll=coll)
    reg("apexlit", R.obj("CrownLit", [R.p_ring((0, 0, crown_z + 1.6), "z", crown_r + 0.5, crown_r, 0.5, n=24)], "ember", coll=coll))
    reg("apexdark", R.obj("CrownDark", [R.p_ring((0, 0, crown_z + 1.6), "z", crown_r + 0.5, crown_r, 0.5, n=24)], "steel_lo", coll=coll))

# ---------- P3: stone mound ----------
def opt_P3(coll):
    m = R.obj("Mound", [frustum(EDGE, DECK, 4.4, 9.8)], "stone", coll=coll)
    TS.R.bake_bool(m, [R.cutter([R.p_box((-CH, -EDGE - 1, 0), (CH, EDGE + 1, 12))], "liner"),
                       R.cutter([R.p_box((-EDGE - 1, -CH, 0), (EDGE + 1, CH, 12))], "liner")])
    corner_towers(coll, top=8.5, short=5.0)
    reg("apexlit", R.obj("HubLit", [R.p_ring((0, 0, 9.9), "z", 3.4, 2.4, 0.3, n=24)], "ember", coll=coll))
    reg("apexdark", R.obj("HubDark", [R.p_ring((0, 0, 9.9), "z", 3.4, 2.4, 0.3, n=24)], "steel_lo", coll=coll))

# ---------- states and renders ----------
def set_state(awake, low=False):
    """awake: set of quadrants (0 SE/S arm, 1 NE/E, 2 NW/N, 3 SW/W). low: asleep quadrants drop to the first step"""
    full = len(awake) == 4
    def show(key, on):
        for o in STATE.get(key, []): o.hide_render = not on
    for k in range(4):
        a = k in awake
        show("tall%d" % k, a or not low); show("short%d" % k, not a and low)
        show("lit%d" % k, a); show("dark%d" % k, not a and not low)
        for i in range(1, 4): show("tier%d_%d" % (i, k), a or not low)
        for o in bpy.data.objects:                       # exhaust flames only on awake arms
            if o.name.startswith("FlameMesh_") and o.name[len("FlameMesh_n"):] == SUF[k]: o.hide_render = not a
    up = full or not low                                 # P1 grows: the apex only stands on a full pyramid
    show("apexposts", up); show("apexstone", up)
    show("apexlit", full); show("apexdark", not full and up)
    bpy.data.objects["Beam"].hide_render = not full

def render(which):
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_WORKBENCH"; sc.render.resolution_x, sc.render.resolution_y = 1600, 900
    bpy.data.objects["PitGlow"].hide_render = True       # no glow from below any more
    w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.color = (0.55, 0.62, 0.70)
    sc.display.shading.background_type = "WORLD"
    side = R.cam("C_far_side", (55.0, -150.0, 9.0), look=(0.0, 0.0, 13.0), lens=85)
    side.data.clip_end = 2000
    ALL = {0, 1, 2, 3}
    shots = [("1_iso", "C_iso", ALL, False), ("2_top", "C_top", ALL, False),
             ("3_side_awake", "C_far_side", ALL, False), ("4_side_asleep", "C_far_side", set(), which == "P1")]
    if which == "P1":
        shots += [("5_grow_0", "C_iso", set(), True), ("6_grow_2", "C_iso", {0, 1}, True), ("7_grow_4", "C_iso", ALL, True),
                  ("8_growside_0", "C_far_side", set(), True), ("9_growside_2", "C_far_side", {0, 1}, True)]
    for tag, cname, awake, low in shots:
        sc.camera = bpy.data.objects[cname]; set_state(awake, low)
        sc.render.filepath = os.path.join(RD, "PH_RelicOpt2_Pyramid%s_s0_%s_%s.png" % (which, VER, tag))
        bpy.ops.render.render(write_still=True)
    set_state(ALL)

if __name__ == "__main__":
    which = sys.argv[sys.argv.index("--") + 1]
    for m in bpy.data.materials:
        if m.name.startswith("PH_"): R.MATS[m.name[3:]] = m
    coll = bpy.data.collections.new("Pyramid_" + which); bpy.context.scene.collection.children.link(coll)
    {"P1": opt_P1, "P2": opt_P2, "P3": opt_P3}[which](coll)
    os.makedirs(OUT, exist_ok=True)
    render(which)
    path = os.path.join(OUT, "PH_RelicOpt2_Pyramid%s_s0_%s.blend" % (which, VER))
    if os.path.exists(path) and "overwrite" not in sys.argv: print("EXISTS, not overwriting:", path)
    else: bpy.ops.wm.save_as_mainfile(filepath=path, copy=True)
    print("DONE pyramid", which, "verts/tris", R.stats())
