# Art, 2026-12-04: REBUILD STORYBOARD v03 (GM round 2 fixes: the G4 Turn on the keystone and seat; the cranes lift the FALLEN crown
# pieces from the north foot, only the craters stay; first fire 10 s). Built on v02 (Blender, Eevee; no AI). One face plus the crown, from GM's "Rebuild sequence v02"
# (office/gm 3ad6c12) on the GM-approved ruin v03 (40d4f65). The Lead's brief: 6-10 frames; the keystone beat left open
# (the player places it with the crane, about 10 s on the beat, OR a watched reward scene) and drawn to work both ways; stone stairs (GM's call).
# The face is the EAST face (the 2nd face woken); its tower is the NE corner tower (faces go round from the SE/south tower).
# Frame: +y south, -y north, -x east. The swing crane is a PROPOSED Ancient part (GM §5.3), placeholder shapes.
# GM's v01 round 1 notes are built in: a low hero camera against the sky (one push-in over the tower frames), the thaw (heat = build
# area = frost line, wet dark stone inside, a hard snow bank at the line), and rebuilt-not-renewed towers (soot, worn edges, a gap, the crack).
# Opens ART_EngineRuin_v03.blend and NEVER saves it (storyboard only; nothing locked moves in any file).
# Run: blender -b --factory-startup --python tools/blender/make_art_rebuild_storyboard_v02.py
import bpy, bmesh, os, math, json, random
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
SRC = os.path.join(GBD, "ART_EngineRuin_v03.blend")
OD = os.path.join(ROOT, "ArtSource", "Concept", "EngineRebuild")
FR = ["f01_ruin", "f02_heat_crane", "f03_tower_lift", "f04_tower_whole", "f05_face_lift", "f06_stairs_back", "f07_keystone",
      "f08_face_dressed", "f09_crown_rises", "f10_crown_seated"]
TEST = os.environ.get("RB_TESTDIR")   # camera tests go to a scratch folder, never to ArtSource
outp = lambda f: os.path.join(TEST or OD, "ART_Rebuild_E_%s_v03.png" % f)
for f in FR + ["f08_face_dressed_inset"]:
    if not TEST and os.path.exists(outp(f)): raise SystemExit("EXISTS, not overwriting: " + outp(f))
os.makedirs(OD, exist_ok=True)
rnd = random.Random(7)

bpy.ops.wm.open_mainfile(filepath=SRC)
sc = bpy.context.scene; vl = bpy.context.view_layer
sc.render.engine = "BLENDER_EEVEE"; sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1536, 1024, 100
sc.render.image_settings.file_format = "PNG"; sc.render.use_freestyle = False

# ---------- the v03 stone materials (same code as the approved ruin) ----------
FREE = ("Step", "PyramidTop", "Core", "Exhaust")
def is_free(n): return n.startswith(FREE)
def is_people(n): return n.startswith(("Master_", "Scale_"))
STAIRS = ("Tread", "Stringer", "StairRail", "PulpitPost", "PulpitRailPost", "PulpitRail", "Pulpit_v03")
CHK = json.load(open(os.path.join(GBD, "renders", "ART_EngineRuin_function_check_v03.json"), encoding="utf-8"))["ruin_v03"]
STUBMAT = {"RuinState_TowerStub_" + k: v["break_height_m"] for k, v in CHK["ruin_visual_state"]["towers"].items() if "break_height_m" in v}
src = open(os.path.join(ROOT, "tools", "blender", "make_art_engine_ruin_v03.py"), encoding="utf-8").read()
a = src.index("def flat(name, rgb"); b = src.index("bpy.ops.wm.save_as_mainfile")
c0 = src.index("\nMAT = {"); c1 = src.index("\npaint(LM)")
G = globals(); exec(src[a:b], G); exec(src[c0:c1], G)
paint(ST)

# ---------- night-cold light and the new materials ----------
w = bpy.data.worlds.new("RB_night"); w.use_nodes = True; bg = w.node_tree.nodes.get("Background")
bg.inputs[0].default_value = (0.16, 0.19, 0.26, 1); bg.inputs[1].default_value = 0.55; sc.world = w
for o in bpy.data.objects:
    if o.type == "LIGHT": o.data.energy *= 0.45; o.data.color = (0.72, 0.80, 1.0)
def emis(name, rgb, strength):
    m = bpy.data.materials.new(name); m.use_nodes = True; bn = m.node_tree.nodes.get("Principled BSDF")
    bn.inputs["Base Color"].default_value = (*rgb, 1); bn.inputs["Emission Color"].default_value = (*rgb, 1); bn.inputs["Emission Strength"].default_value = strength; return m
GLOW = emis("RB_glow_dull", (1.0, 0.36, 0.06), 6.0); FIRE = emis("RB_topfire", (1.0, 0.45, 0.08), 5.0); DOT = emis("RB_facedot", (1.0, 0.70, 0.25), 12.0)
HEAT = emis("RB_heatline", (1.0, 0.42, 0.08), 10.0); TURNLIT = emis("RB_turn_lit", (1.0, 0.62, 0.18), 14.0); SLOTGOLD = emis("RB_slot_gold", (1.0, 0.78, 0.30), 8.0)
CARVE = flat("RB_carved_line", (0.035, 0.03, 0.028), 1.0)
WET = flat("RB_wet_stone", (0.09, 0.085, 0.08), 0.3)
ZB = STUBMAT["RuinState_TowerStub_NE"]
STONE = stubstone("RB_course_stone", ZB + 5.0)
STAIRSTONE = gritstone("RB_stairs_stoneA", (0.40, 0.37, 0.33))   # stairs: option A stone (GM's look call 12-04)
BRZ, GOLD, ASH, SNOW, IRON = MAT["bronze"], MAT["gold"], MAT["ash"], MAT["snow"], MAT["iron"]
CW = gritstone("RB_counterweight", (0.30, 0.28, 0.26), snow=False)
SOOTM = flat("RB_soot_block", (0.055, 0.05, 0.046), 0.95)

# ---------- helpers ----------
SETS = {}
def put(k, o):
    SETS.setdefault(k, [])
    (SETS[k].extend(o) if isinstance(o, list) else SETS[k].append(o)); return o
def obj(name, me, mat):
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); me.materials.append(mat); return o
def from_bm(name, bm, mat): me = bpy.data.meshes.new(name); bm.normal_update(); bm.to_mesh(me); bm.free(); return obj(name, me, mat)
def box(name, c, s, mat, R=None):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.scale(bm, vec=s, verts=bm.verts)
    if R is not None: bmesh.ops.transform(bm, matrix=R.to_4x4(), verts=bm.verts)
    bmesh.ops.translate(bm, vec=c, verts=bm.verts); return from_bm(name, bm, mat)
def cyl(name, c, r, h, mat, R=None, seg=24):
    bm = bmesh.new(); bmesh.ops.create_cone(bm, cap_ends=True, segments=seg, radius1=r, radius2=r, depth=h)
    if R is not None: bmesh.ops.transform(bm, matrix=R.to_4x4(), verts=bm.verts)
    bmesh.ops.translate(bm, vec=c, verts=bm.verts); return from_bm(name, bm, mat)
def ball(name, c, r, mat, sz=(1, 1, 1)):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r); bmesh.ops.scale(bm, vec=sz, verts=bm.verts)
    for v in bm.verts: v.co *= rnd.uniform(0.85, 1.12)
    bmesh.ops.translate(bm, vec=c, verts=bm.verts); return from_bm(name, bm, mat)
def torus(name, c, R_, r, mat, Rm):
    bm = bmesh.new(); n, m = 12, 6
    vs = [[bm.verts.new(Rm @ Vector(((R_ + r * math.cos(q)) * math.cos(p), (R_ + r * math.cos(q)) * math.sin(p), r * math.sin(q))) + c)
           for q in [j * math.tau / m for j in range(m)]] for p in [i * math.tau / n for i in range(n)]]
    for i in range(n):
        for j in range(m): bm.faces.new((vs[i][j], vs[(i + 1) % n][j], vs[(i + 1) % n][(j + 1) % m], vs[i][(j + 1) % m]))
    return from_bm(name, bm, mat)
def ring_seg(name, cx, cy, r0, r1, z0, z1, a0, a1, mat, n=6):
    bm = bmesh.new(); V = []
    for i in range(n + 1):
        t = a0 + (a1 - a0) * i / n; cs, sn = math.cos(t), math.sin(t)
        V.append([bm.verts.new((cx + r * cs, cy + r * sn, z)) for r, z in ((r0, z0), (r1, z0), (r1, z1), (r0, z1))])
    for i in range(n):
        for k in range(4): bm.faces.new((V[i][k], V[i + 1][k], V[i + 1][(k + 1) % 4], V[i][(k + 1) % 4]))
    bm.faces.new(V[0][::-1]); bm.faces.new(V[n]); return from_bm(name, bm, mat)
def chain(name, p0, p1, mat, link=0.42):
    d = p1 - p0; L = d.length; n = max(2, int(L / (link * 0.8))); u = d.normalized(); out = []
    base = u.to_track_quat("Z", "Y").to_matrix()
    for i in range(n):
        Rm = base @ Matrix.Rotation(math.pi / 2, 3, "Y") @ Matrix.Rotation(math.pi / 2 * (i % 2), 3, "X")
        out.append(torus(name, p0 + u * (i + 0.5) * L / n, link * 0.5, 0.06, mat, Rm))
    return out
def light(tag, name, loc, energy, col):
    L = bpy.data.lights.new(name, "POINT"); L.energy = energy; L.color = col; lo = bpy.data.objects.new(name, L); lo.location = loc
    sc.collection.objects.link(lo); return put(tag, lo)
def wverts(o): return [(o.matrix_basis if o.parent is None else o.matrix_world) @ v.co for v in o.data.vertices]   # hidden objects: no evaluated matrix
def centre(o): vs = wverts(o); return sum(vs, Vector()) / max(len(vs), 1)
def cut(o, c, s):
    me = bpy.data.meshes.new("RB_cut"); bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1.0); bmesh.ops.scale(bm, vec=s, verts=bm.verts)
    bmesh.ops.translate(bm, vec=c, verts=bm.verts); bm.to_mesh(me); bm.free(); co = bpy.data.objects.new("RB_cut", me); sc.collection.objects.link(co); vl.update()
    vl.objects.active = o; m = o.modifiers.new("rb", "BOOLEAN"); m.operation = "DIFFERENCE"; m.object = co; m.solver = "EXACT"
    with bpy.context.temp_override(object=o, active_object=o): bpy.ops.object.modifier_apply(modifier=m.name)
    bpy.data.objects.remove(co, do_unlink=True)

# the swing crane: mast with shrink-fit rings (gold wear), a thick curved jib of pinned segments, sheave at the tip,
# a short back arm with ONE stone counterweight; returns the sheave point
def crane(tag, base, z0, z1, d, reach, rise=2.2, drop=1.2):
    d = Vector((d.x, d.y, 0)).normalized(); side = Vector((-d.y, d.x, 0)); yaw = math.atan2(d.y, d.x)
    put(tag, cyl("RB_crane_mast", Vector((base.x, base.y, (z0 + z1) / 2)), 0.62, z1 - z0, BRZ))
    for z in (z1 - 6.5, z1 - 3.9, z1 - 1.3):
        if z > z0 + 0.3: put(tag, cyl("RB_crane_ring", Vector((base.x, base.y, z)), 0.74, 0.28, GOLD))
    head = Vector((base.x, base.y, z1 + 0.4)); put(tag, cyl("RB_crane_head", head, 0.95, 0.8, BRZ))
    pts = [head]
    for i in range(1, 6):
        t = i / 5.0; pts.append(head + d * (reach * t) + Vector((0, 0, rise * math.sin(math.pi * t * 0.8) - drop * t)))
    for i in range(5):
        p, q = pts[i], pts[i + 1]; dd = q - p; th = 0.95 - 0.1 * i
        put(tag, box("RB_crane_jib", (p + q) / 2, (dd.length + 0.3, th, th * 1.25), BRZ, dd.to_track_quat("X", "Z").to_matrix()))
        put(tag, cyl("RB_crane_pin", q, th * 0.55, th + 0.25, GOLD if i in (0, 4) else BRZ, Matrix.Rotation(math.pi / 2, 3, side)))
    put(tag, cyl("RB_crane_sheave", pts[-1] + Vector((0, 0, -0.35)), 0.7, 0.35, GOLD, Matrix.Rotation(math.pi / 2, 3, side)))
    back = head - d * 3.6 + Vector((0, 0, -0.2))
    put(tag, box("RB_crane_backarm", (head + back) / 2, (3.8, 0.8, 0.9), BRZ, Matrix.Rotation(yaw, 3, "Z")))
    put(tag, box("RB_crane_counterweight", back + Vector((0, 0, -1.3)), (2.0, 2.0, 2.2), CW, Matrix.Rotation(yaw + 0.2, 3, "Z")))
    return pts[-1] + Vector((0, 0, -0.6))

# ---------- the towers: whole originals (hidden in the ruin, unmoved) and the ruin copies ----------
TP = ("Tower_c01", "TowerBand_c01", "TowerCapNeck_c01", "TowerCap_c01")
def corner(v): return ("N" if v.y < 0 else "S") + ("E" if v.x < 0 else "W")
WHOLE = {k: [] for k in ("NE", "NW", "SE", "SW")}
for o in bpy.data.objects:
    if o.type == "MESH" and o.name.startswith(TP) and o.hide_render: WHOLE[corner(centre(o))].append(o)
RUINCOPY = {k: [o for o in bpy.data.objects if o.name.startswith("RuinState_") and o.name.endswith(("_" + k,)) or
                (o.name.startswith("RuinState_") and ("_" + k + ".") in o.name)] for k in ("NE", "NW", "SW")}
TOPZ = {k: (max(v.z for o in WHOLE[k] for v in wverts(o)) if WHOLE[k] else 19.5) for k in WHOLE}
TC = {"NE": Vector((-8.5, -8.5, 0)), "NW": Vector((8.5, -8.5, 0)), "SE": Vector((-8.5, 8.5, 0)), "SW": Vector((8.5, 8.5, 0))}
for k in ("NE", "NW", "SW"):
    for o in WHOLE[k]: o.data.materials.clear(); o.data.materials.append(STONE if o.name.startswith(("Tower_c01", "TowerBand")) else ST["locked"])
print("WHOLE", {k: len(v) for k, v in WHOLE.items()}, "RUINCOPY", {k: len(v) for k, v in RUINCOPY.items()}, "TOPZ", TOPZ)

# ---------- 1. the NE tower rebuild (as v01) ----------
CX, CY = -8.5, -8.5; C0 = TC["NE"]; OUT = Vector((-1, -1, 0)).normalized(); YAW = math.atan2(OUT.y, OUT.x)
put("folded", cyl("RB_crane_folded_mast", C0 + Vector((0, 0, ZB - 2.0)), 0.55, 4.0, BRZ))
put("folded", box("RB_crane_folded_jib", C0 + OUT * 0.6 + Vector((0, 0, ZB - 0.9)), (0.7, 0.7, 4.4), BRZ, Matrix.Rotation(math.radians(8), 3, Vector((-OUT.y, OUT.x, 0)))))
put("folded", ball("RB_crane_folded_snow", C0 + OUT * 0.7 + Vector((0, 0, ZB + 1.35)), 0.45, SNOW, (1.2, 1.2, 0.5)))
TIP = crane("stubcrane", C0, ZB - 3.0, ZB + 7.5, OUT, 10.5)
put("drop", chain("RB_chain_drop", TIP, C0 + OUT * 10.0 + Vector((0, 0, 3.4)), IRON))
CH = 1.25
def course(k, z0, tag):
    for j in range(6):
        a0 = j * math.tau / 6 + 0.012 + 0.2 * k; a1 = (j + 1) * math.tau / 6 - 0.012 + 0.2 * k
        put(tag, ring_seg("RB_course", CX, CY, 1.64, 2.0, z0, z0 + CH - 0.015, a0, a1, STONE))
    for j in range(4):
        t = YAW + rnd.uniform(-1.6, 1.6)
        put(tag, box("RB_course_burnray", Vector((CX + 2.01 * math.cos(t), CY + 2.01 * math.sin(t), z0 + CH / 2)), (0.03, rnd.uniform(0.12, 0.3), CH * 0.95), MAT["burn"], Matrix.Rotation(t, 3, "Z")))
course(0, ZB - 0.25, "courses2"); course(1, ZB - 0.25 + CH, "courses2")
HB = TIP + Vector((0, 0, -4.6))
hb = ring_seg("RB_block_hanging", -1.82, 0, 1.64, 2.0, -CH / 2, CH / 2, -0.62, 0.62, STONE); hb.location = HB; hb.rotation_euler = (0.12, 0.05, YAW + math.pi + 0.35); put("hang", hb); vl.update()
for i in range(3): put("hang", cyl("RB_mark_dot", hb.matrix_world @ Vector((0.2, -0.3 + i * 0.3, 0.25)), 0.07, 0.04, IRON, Matrix.Rotation(math.pi / 2, 3, "Y")))
for i in range(2): put("hang", box("RB_mark_notch", hb.matrix_world @ Vector((0.2, -0.15 + i * 0.3, -0.2)), (0.04, 0.06, 0.22), IRON))
put("hang", chain("RB_chain_lift", TIP, HB + Vector((0, 0, CH / 2 + 0.6)), IRON))
for i in range(12):
    put("hang", ball("RB_ash_stream", HB + Vector((rnd.uniform(-1.2, 1.2), rnd.uniform(-1.2, 1.2), -CH / 2 - 0.3 - i * 0.45)), 0.13, ASH if i % 3 else SNOW))
put("heat", cyl("RB_glow_well", C0 + Vector((0, 0, ZB - 1.6)), 1.45, 2.8, GLOW))
for j in range(7):
    t = YAW + rnd.uniform(-1.4, 1.4)
    put("heat", box("RB_glow_crack", Vector((CX + 2.02 * math.cos(t), CY + 2.02 * math.sin(t), ZB - 1.4 - rnd.uniform(0, 2))), (0.04, 0.07, rnd.uniform(1.0, 2.6)), GLOW, Matrix.Rotation(t, 3, "Z") @ Matrix.Rotation(rnd.uniform(-0.4, 0.4), 3, "X")))
put("heat", box("RB_wet_band", Vector((-14.8, 6.0, 4.42)), (2.6, 24.0, 0.04), WET))
put("heat", box("RB_heat_line", Vector((-16.15, 6.0, 4.45)), (0.14, 24.0, 0.08), HEAT))
light("heat", "RB_glow_light", C0 + Vector((0, 0, ZB + 0.8)), 2500, (1.0, 0.45, 0.12))

# ---------- 2. the east face: the crane on the whole NE tower turns to the face ----------
TZ = TOPZ["NE"]
FTIP = crane("facecrane", C0, TZ - 3.0, TZ + 4.5, Vector((-1.0, 0.55, 0)), 10.0, rise=1.6, drop=2.2)
SB = FTIP + Vector((0, 0, -6.2))   # a big step block for the face, on its way to the Step1 tread
put("facelift", box("RB_stepblock_hanging", SB, (2.2, 3.6, 2.0), ST["free"], Matrix.Rotation(0.25, 3, "Z")))
put("facelift", chain("RB_chain_face", FTIP, SB + Vector((0, 0, 1.6)), IRON))
for i in range(4): put("facelift", box("RB_sling", SB + Matrix.Rotation(0.25 + i * math.pi / 2, 3, "Z") @ Vector((0.9, 0, 1.3)), (0.08, 0.08, 1.2), IRON))
for i in range(8): put("facelift", ball("RB_ash_stream", SB + Vector((rnd.uniform(-1, 1), rnd.uniform(-1.5, 1.5), -1.3 - i * 0.5)), 0.14, ASH if i % 2 else SNOW))
# blocks already back on the east face (new big blocks set on the Step1/Step2 tread edges)
for y in (-3.5, 2.6, 9.0):
    put("faceset", box("RB_stepblock_set", Vector((-17.2, y, 5.0)), (2.2, 3.4, 1.2), ST["free"]))

# the east stairs: stone A, broken treads and a rubble slope up to the Pulpit in the ruin; clean flights once rebuilt
ETREAD = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(("Tread_v03", "Stringer_v03")) and centre(o).x < -19.0]
for o in ETREAD:
    if o.data.users > 1: o.data = o.data.copy()
    o.data.materials.clear(); o.data.materials.append(STAIRSTONE)
TREADS = sorted([o for o in ETREAD if o.name.startswith("Tread")], key=lambda o: centre(o).z)
BROKEN = [o for i, o in enumerate(TREADS) if i % 3 == 1 or (i % 5 == 0 and i > 4)]
for o in TREADS:
    c = centre(o)
    for k in range(2):
        put("slope", ball("RB_slope_rubble", c + Vector((rnd.uniform(-0.6, 0.6), rnd.uniform(-0.6, 0.6), 0.35 + rnd.uniform(0, 0.4))), rnd.uniform(0.45, 0.85), ST["free"], (1.3, 1.0, 0.6)))
    if rnd.random() < 0.5: put("slope", ball("RB_slope_snow", c + Vector((0, 0, 0.6)), 0.6, SNOW, (1.6, 1.2, 0.35)))
print("EAST TREADS", len(TREADS), "broken", len(BROKEN))

# the keystone of the face: the last block, centre of the Step1 riser behind the Pulpit; its slot is cut (this session only)
KS = Vector((-18.05, 0.0, 3.3)); KSS = (1.1, 2.4, 2.1)
cut(bpy.data.objects["Step1"], KS, (KSS[0] + 0.02, KSS[1] + 0.04, KSS[2] + 0.04))
def arc_yz(name, f, r0, r1, a0, a1, mat, n=6, dx=0.05):   # a flat arc band on the keystone's outer face (the y-z plane)
    bm = bmesh.new(); V = []
    for i in range(n + 1):
        t = a0 + (a1 - a0) * i / n; cs, sn = math.cos(t), math.sin(t)
        V.append([bm.verts.new(f + Vector((x, r * cs, r * sn))) for r, x in ((r0, 0), (r1, 0), (r1, -dx), (r0, -dx))])
    for i in range(n):
        for k in range(4): bm.faces.new((V[i][k], V[i + 1][k], V[i + 1][(k + 1) % 4], V[i][(k + 1) % 4]))
    bm.faces.new(V[0][::-1]); bm.faces.new(V[n]); return from_bm(name, bm, mat)
def keystone(tag, c):
    put(tag, box("RB_keystone", c, KSS, ST["free"]))
    # the Turn, approved G4 shape: a SOLID hub, four thick straight square-ended arms, four short arcs with wide gaps that never touch the arms
    f = c + Vector((-KSS[0] / 2 - 0.02, 0, 0))
    put(tag, cyl("RB_ks_hub", f, 0.26, 0.06, CARVE, Matrix.Rotation(math.pi / 2, 3, "Y"), seg=32))
    for ang in range(4):
        t = ang * math.pi / 2; dv = Vector((0, math.cos(t), math.sin(t))); a_in, a_out, wd = 0.2, 0.92, 0.24
        put(tag, box("RB_ks_arm", f + dv * ((a_in + a_out) / 2), (0.06, abs(dv.y) * (a_out - a_in) + abs(dv.z) * wd, abs(dv.z) * (a_out - a_in) + abs(dv.y) * wd), CARVE))
        q = t + math.pi / 4; put(tag, arc_yz("RB_ks_arc", f, 0.6, 0.76, q - 0.3, q + 0.3, CARVE))
keystone("ks_hang", KS + Vector((-1.6, 0.4, 5.2)))
keystone("ks_set", KS)
for dz in (-1, 1): put("slotglow", box("RB_slot_gold", KS + Vector((-0.56, 0, dz * (KSS[2] / 2 + 0.03))), (0.05, KSS[1], 0.05), SLOTGOLD))
for dy in (-1, 1): put("slotglow", box("RB_slot_gold", KS + Vector((-0.56, dy * (KSS[1] / 2 + 0.03), 0)), (0.05, 0.05, KSS[2]), SLOTGOLD))
KTOP = KS + Vector((-1.6, 0.4, 5.2 + KSS[2] / 2))
put("ks_hang", chain("RB_chain_key", KTOP + Vector((0, 0, 9.0)), KTOP + Vector((0, 0, 0.5)), IRON))
for i in range(4): put("ks_hang", box("RB_sling", KTOP + Vector((0.4 * (1 if i % 2 else -1), 0.9 * (1 if i < 2 else -1), 0.3)), (0.08, 0.08, 0.8), IRON))

# the face is dressed: tower top fire, the east face's dot on the step row, the Turn's EAST arm lit on the crown seat
def fire(tag, k):
    c = TC[k]; tz = TOPZ[k]
    put(tag, cyl("RB_topfire", c + Vector((0, 0, tz + 0.5)), 1.1, 1.0, FIRE)); put(tag, ball("RB_topfire_flame", c + Vector((0, 0, tz + 1.5)), 0.9, FIRE, (1, 1, 1.8)))
    light(tag, "RB_fire_light_" + k, c + Vector((0, 0, tz + 2.5)), 6000, (1.0, 0.55, 0.18))
fire("fireNE", "NE")
for k in ("NW", "SE", "SW"): fire("fireOthers", k)
put("facedot", cyl("RB_face_dot", Vector((-18.53, -6.0, 3.3)), 0.7, 0.06, DOT, Matrix.Rotation(math.pi / 2, 3, "Y")))
# the Turn carved in the crown seat floor: the shoulder of the pyramid top (z 11.0) round the beam-mouth block; the hub is the block itself
SZ = 11.05; ARMS = {"E": Vector((-1, 0, 0)), "S": Vector((0, 1, 0)), "W": Vector((1, 0, 0)), "N": Vector((0, -1, 0))}   # the seat Turn sits just above the burn rays (top 11.03)
for k, dv in ARMS.items():
    for lit in (False, True):
        put(("turnlit_" if lit else "turndark_") + k, box("RB_turn_arm_" + k, dv * 2.6 + Vector((0, 0, SZ)), (abs(dv.x) * 1.4 + 0.5, abs(dv.y) * 1.4 + 0.5, 0.03), TURNLIT if lit else CARVE))
for q in range(4):
    a0 = q * math.pi / 2 + 0.5; a1 = (q + 1) * math.pi / 2 - 0.5   # short arcs, wide gaps, clear of the arms
    for lit in (False, True): put("turnarc_lit" if lit else "turnarc_dark", ring_seg("RB_turn_arc", 0, 0, 2.78, 3.1, SZ - 0.01, SZ + 0.02, a0, a1, TURNLIT if lit else CARVE))
light("seatglow", "RB_seat_light", Vector((-2.0, 0, SZ + 1.5)), 600, (1.0, 0.6, 0.2))

# ---------- 3. the fourth face: all four towers' cranes turn inward; the crown rises one piece per beat ----------
for k in ("NE", "NW", "SE", "SW"):
    tz = TOPZ[k] if WHOLE[k] else 19.5
    tip = crane("crowncranes", TC[k], tz - 3.0, tz + 4.5, -TC[k], 9.2, rise=1.4, drop=1.8)
    TC[k + "_tip"] = tip
RING = bpy.data.objects.get("RuinState_Crown_RingSegment")
HOOP = bpy.data.objects.get("CrE_hoop")
RING_M0 = RING.matrix_world.copy() if RING else None
RING_UP = (Matrix.Translation((0, 0, 4.2)) @ HOOP.matrix_basis) if (RING and HOOP) else None
if RING_UP is not None:
    top = RING_UP @ Vector((0, 0, max(v.co.z for v in RING.data.vertices)))
    for k in ("NE", "NW", "SE", "SW"): put("crownchains", chain("RB_chain_crown", TC[k + "_tip"], Vector((top.x * 0.3 + TC[k].x * 0.12, top.y * 0.3 + TC[k].y * 0.12, top.z + 0.4)), IRON))
CROWN_WHOLE = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(("CrE_", "Crown_")) and o.hide_render]
CROWN_COPIES = [o for o in bpy.data.objects if o.name.startswith("RuinState_Crown")]
put("crownglow", torus("RB_crown_turnband", Vector((0, 0, 17.0)), 2.6, 0.09, TURNLIT, Matrix.Identity(3)))

# ---------- talus of the three broken towers: split out so it can leave as the towers rise ----------
def islands(o):
    me = o.data; bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table(); seen = set(); out = []
    for v in bm.verts:
        if v.index in seen: continue
        st = [v]; isl = []
        while st:
            x = st.pop()
            if x.index in seen: continue
            seen.add(x.index); isl.append(x.index); st.extend(e.other_vert(x) for e in x.link_edges)
        out.append(isl)
    bm.free(); return out
TAL = {k: [] for k in ("NE", "NW", "SW")}
for nm in ("StepRubble_big", "StepRubble_mid", "StepRubble_chip", "StepDrift_snow", "StepAsh_drift"):
    o = bpy.data.objects.get(nm)
    if not o: continue
    mw = o.matrix_world; me = o.data; take = []
    for isl in islands(o):
        cc = sum((mw @ me.vertices[i].co for i in isl), Vector()) / len(isl)
        for k in TAL:
            out = Vector((TC[k].x, TC[k].y, 0)).normalized(); rel = Vector((cc.x, cc.y, 0)) - TC[k]; al = rel.dot(out); ac = abs(rel.dot(Vector((-out.y, out.x, 0))))
            if 2.0 < al < 19.0 and ac < 6.5 and Vector((cc.x, cc.y, 0)).length < 23.0: take.append((k, al, isl)); break
    if not take: continue
    bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table()
    for k, al, isl in take:
        nb = bmesh.new(); vm = {i: nb.verts.new(mw @ bm.verts[i].co) for i in isl}
        for f in {f for i in isl for f in bm.verts[i].link_faces}:
            try: nb.faces.new([vm[v.index] for v in f.verts])
            except Exception: pass
        TAL[k].append((al, from_bm("RB_talus_" + k, nb, me.materials[0])))
    bmesh.ops.delete(bm, geom=[bm.verts[i] for k, al, isl in take for i in isl], context="VERTS"); bm.to_mesh(me); bm.free()
for k in TAL: TAL[k].sort(key=lambda t: t[0])
print("TALUS", {k: len(v) for k, v in TAL.items()})

# ---------- GM v01 fix 3: REBUILT, NOT RENEWED. The whole towers keep their history: course joints, soot-dark blocks toward the top,
# worn edges, one missing block left as a gap, the old crack lines. Full set on NE (the hero tower), joints and soot on NW/SW. ----------
def worn(k, full):
    c = TC[k]; tag = "worn_" + k; r = 2.0; z0, z1 = 6.6, 18.6; rk = random.Random(hash(k) % 1000)
    face = math.atan2(7.0 - c.y, -36.0 - c.x)   # the side the hero camera sees
    zs = [z0 + 0.35 + i * 1.25 for i in range(int((z1 - z0) / 1.25))]
    for i, z in enumerate(zs):
        put(tag, ring_seg("RB_joint_ring", c.x, c.y, r - 0.02, r + 0.03, z - 0.03, z + 0.03, 0, math.tau, CARVE, n=32))
        for j in range(8):
            t = (j + 0.5 * (i % 2)) * math.tau / 8
            put(tag, box("RB_joint_vert", Vector((c.x + (r + 0.01) * math.cos(t), c.y + (r + 0.01) * math.sin(t), z + 0.625)), (0.05, 0.05, 1.22), CARVE, Matrix.Rotation(t, 3, "Z")))
            if z > 13.5 and rk.random() < (0.45 if z > 15.5 else 0.22):   # soot-darkened blocks, more toward the top, with streaks running down
                a0 = t + 0.02; a1 = t + math.tau / 8 - 0.02
                put(tag, ring_seg("RB_soot_block", c.x, c.y, r - 0.01, r + 0.04, z + 0.04, z + 1.21, a0, a1, SOOTM, n=4))
                for s_ in range(2):
                    q = a0 + rk.uniform(0.1, 0.9) * (a1 - a0); L_ = rk.uniform(0.8, 2.6)
                    put(tag, box("RB_soot_streak", Vector((c.x + (r + 0.03) * math.cos(q), c.y + (r + 0.03) * math.sin(q), z + 0.05 - L_ / 2)), (0.04, rk.uniform(0.08, 0.2), L_), SOOTM, Matrix.Rotation(q, 3, "Z")))
    if not full: return
    for i in range(9):   # worn edges: chipped block corners along the joints
        t = face + rk.uniform(-1.3, 1.3); z = rk.choice(zs[2:]) + rk.choice((0.0, 1.25))
        put(tag, box("RB_worn_notch", Vector((c.x + r * math.cos(t), c.y + r * math.sin(t), z)), (0.22, rk.uniform(0.25, 0.45), rk.uniform(0.18, 0.3)), CARVE, Matrix.Rotation(t, 3, "Z") @ Matrix.Rotation(0.6, 3, "X")))
    t = face + 0.32; z = zs[-2] + 0.625   # one missing block, left as a gap: dark hole with a lit lower lip
    put(tag, ring_seg("RB_missing_block", c.x, c.y, r - 0.05, r + 0.06, z - 0.6, z + 0.6, t - 0.33, t + 0.33, MAT["burn"], n=4))
    put(tag, ring_seg("RB_missing_lip", c.x, c.y, r + 0.06, r + 0.2, z - 0.64, z - 0.58, t - 0.33, t + 0.33, STONE, n=4))
    t = face - 0.45; z = 17.8   # the old crack: a zigzag down from the top, kept
    for i in range(8):
        t2 = t + rk.uniform(-0.12, 0.12); z2 = z - rk.uniform(0.55, 0.9)
        p, q = Vector((c.x + (r + 0.03) * math.cos(t), c.y + (r + 0.03) * math.sin(t), z)), Vector((c.x + (r + 0.03) * math.cos(t2), c.y + (r + 0.03) * math.sin(t2), z2))
        dd = q - p; put(tag, box("RB_crack", (p + q) / 2, (dd.length + 0.05, 0.07, 0.07), MAT["burn"], dd.to_track_quat("X", "Z").to_matrix()))
        t, z = t2, z2
worn("NE", True); worn("NW", False); worn("SW", False)

# ---------- GM v01 fix 2: THAW. Heat = the build area = the frost line. Snow and frost leave the stone inside the line, the stone goes
# wet and dark, and a hard snow bank stays at the line. One shared node group drives every snow/frost stone material. ----------
TG = bpy.data.node_groups.new("RB_thaw", "ShaderNodeTree")
TG.interface.new_socket("thaw", in_out="OUTPUT", socket_type="NodeSocketFloat")
def thaw_group():
    N = TG.nodes; L = TG.links; go = N.new("NodeGroupOutput"); geo = N.new("ShaderNodeNewGeometry"); sep = N.new("ShaderNodeSeparateXYZ")
    L.new(geo.outputs["Position"], sep.inputs[0]); V = {k: N.new("ShaderNodeValue") for k in ("F", "C", "R", "T")}
    def m(op, a, b=0.0):
        n = N.new("ShaderNodeMath"); n.operation = op
        for i, s in enumerate((a, b)):
            if isinstance(s, (int, float)): n.inputs[i].default_value = s
            else: L.new(s, n.inputs[i])
        return n.outputs[0]
    x, y = sep.outputs[0], sep.outputs[1]
    wedge = m("MULTIPLY", m("MULTIPLY", m("GREATER_THAN", x, V["F"].outputs[0]), m("LESS_THAN", m("ADD", x, m("MULTIPLY", m("ABSOLUTE", y), 0.35)), V["C"].outputs[0])),
              m("LESS_THAN", m("SQRT", m("ADD", m("MULTIPLY", x, x), m("MULTIPLY", y, y))), V["R"].outputs[0]))
    dx, dy = m("ADD", x, 8.5), m("ADD", y, 8.5)
    disc = m("LESS_THAN", m("SQRT", m("ADD", m("MULTIPLY", dx, dx), m("MULTIPLY", dy, dy))), V["T"].outputs[0])
    L.new(m("MAXIMUM", wedge, disc), go.inputs[0]); return V
TV = thaw_group()
NONE = (999.0, -999.0, 0.0, 0.0)
def thawed(p, st):
    F_, C_, R_, T_ = st
    return (p.x > F_ and p.x + 0.35 * abs(p.y) < C_ and math.hypot(p.x, p.y) < R_) or math.hypot(p.x + 8.5, p.y + 8.5) < T_
SNOWC, FROSTC = (0.90, 0.92, 0.95), (0.68, 0.72, 0.77)
near3 = lambda c, t: all(abs(c[i] - t[i]) < 0.01 for i in range(3))
def thaw_mat(mt, dark):
    nt = mt.node_tree; N = nt.nodes; L = nt.links; b = N.get("Principled BSDF")
    tg = N.new("ShaderNodeGroup"); tg.node_tree = TG; t = tg.outputs[0]
    inv = N.new("ShaderNodeMath"); inv.operation = "SUBTRACT"; inv.inputs[0].default_value = 1.0; L.new(t, inv.inputs[1])
    for n in list(N):
        if n.bl_idname == "ShaderNodeMix" and n.data_type == "RGBA" and n.inputs[0].links and (near3(n.inputs[7].default_value, SNOWC) or near3(n.inputs[7].default_value, FROSTC)):
            src_ = n.inputs[0].links[0].from_socket; mu = N.new("ShaderNodeMath"); mu.operation = "MULTIPLY"
            L.new(src_, mu.inputs[0]); L.new(inv.outputs[0], mu.inputs[1]); L.new(mu.outputs[0], n.inputs[0])
    bc = b.inputs["Base Color"]; dk = N.new("ShaderNodeMix"); dk.data_type = "RGBA"; dk.blend_type = "MULTIPLY"; L.new(t, dk.inputs[0]); dk.inputs[7].default_value = (dark, dark * 0.97, dark * 0.95, 1)
    if bc.links: L.new(bc.links[0].from_socket, dk.inputs[6])
    else: dk.inputs[6].default_value = tuple(bc.default_value)
    L.new(dk.outputs[2], bc)
    r0 = b.inputs["Roughness"].default_value; rg = N.new("ShaderNodeMath"); rg.operation = "MULTIPLY_ADD"; L.new(t, rg.inputs[0])
    rg.inputs[1].default_value = -(r0 - 0.28); rg.inputs[2].default_value = r0; L.new(rg.outputs[0], b.inputs["Roughness"])
NTHAW = 0
for mt in list(bpy.data.materials):
    if not (mt.use_nodes and mt.node_tree and mt.node_tree.nodes.get("Principled BSDF")): continue
    hasnow = any(n.bl_idname == "ShaderNodeMix" and n.data_type == "RGBA" and near3(n.inputs[7].default_value, SNOWC) for n in mt.node_tree.nodes)
    if hasnow: thaw_mat(mt, 0.45); NTHAW += 1
G_ = bpy.data.objects["Ground"]
for s in G_.material_slots:
    if s.material and s.material.use_nodes: thaw_mat(s.material, 0.22); NTHAW += 1
print("THAW MATERIALS", NTHAW)
# the snow and frost pieces on the steps: one object per island, so they can leave as the line passes
SNOWBITS = []
for nm in ("StepDrift_snow", "StepDeco_frost"):
    o = bpy.data.objects.get(nm)
    if not o: continue
    mw = o.matrix_world; me = o.data; bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table()
    for isl in islands(o):
        nb = bmesh.new(); vm = {i: nb.verts.new(mw @ bm.verts[i].co) for i in isl}
        for f_ in {f_ for i in isl for f_ in bm.verts[i].link_faces}:
            try: nb.faces.new([vm[v.index] for v in f_.verts])
            except Exception: pass
        cc = sum((v.co for v in nb.verts), Vector()) / max(len(nb.verts), 1); SNOWBITS.append((cc, from_bm("RB_snowbit", nb, me.materials[0])))
    bm.free(); o.hide_render = True
SLOPESNOW = [(centre(o), o) for o in SETS.get("slope", []) if o.name.startswith("RB_slope_snow")]
print("SNOW BITS", len(SNOWBITS))
# the hard frost edge: a snow bank on the ground just outside the line, one mesh per thaw stage
def bank(tag, st):
    bm = bmesh.new(); n = 0; S = 1.0
    for i in range(-62, 63):
        for j in range(-62, 63):
            p = Vector((i * S, j * S, 0))
            if max(abs(p.x), abs(p.y)) < 23.8 or thawed(p, st): continue
            if any(thawed(p + Vector(dd), st) for dd in ((S, 0, 0), (-S, 0, 0), (0, S, 0), (0, -S, 0))):
                g = bmesh.ops.create_icosphere(bm, subdivisions=1, radius=1.0)
                sz = (rnd.uniform(0.8, 1.2), rnd.uniform(0.8, 1.2), rnd.uniform(0.35, 0.6))
                for v in g["verts"]: v.co = Vector((v.co.x * sz[0], v.co.y * sz[1], v.co.z * sz[2])) + p + Vector((rnd.uniform(-0.3, 0.3), rnd.uniform(-0.3, 0.3), 0.05))
                n += 1
    if n: put(tag, from_bm("RB_frost_bank", bm, MAT["snow"]))
    else: bm.free()
    return n

# ---------- cameras ----------
def cam(name, loc, at, lens):
    cd = bpy.data.cameras.new(name); cd.lens = lens; cd.clip_end = 1000
    c = bpy.data.objects.new(name, cd); sc.collection.objects.link(c); c.location = loc; c.rotation_mode = "QUATERNION"
    c.rotation_quaternion = (Vector(at) - Vector(loc)).to_track_quat("-Z", "Y"); return c
# GM v01 fix 1: LOW AND NEAR. The tower frames are one hero camera at standing height with a gentle push-in (h0 -> h3), the tower and
# the crane arm against the sky; the face frames are one low east camera; the crown is low from the north-north-east, against the sky.
HAIM = (-9.0, -9.0, 14.0)
CAM = {"h0": cam("Cam_rb_hero0", (-36.0, 7.0, 1.8), HAIM, 28), "h1": cam("Cam_rb_hero1", (-34.4, 6.2, 1.9), HAIM, 28),
       "h2": cam("Cam_rb_hero2", (-32.8, 5.4, 2.0), HAIM, 28), "h3": cam("Cam_rb_hero3", (-31.2, 4.6, 2.1), HAIM, 28),
       "east": cam("Cam_rb_east", (-60.0, 9.0, 5.0), (-14.0, -2.0, 9.0), 30),
       "key": cam("Cam_rb_key", (-33.0, 8.5, 6.5), (-19.0, 0.3, 4.6), 30),
       "seat": cam("Cam_rb_seat", (0.0, 0.0, 30.0), (0.0, 0.0001, 0.0), 30),
       "crown": cam("Cam_rb_crown", (-17.0, -50.0, 2.6), (0.0, 0.0, 15.5), 26)}
for k in ("h0", "h1", "h2", "h3"): CAM[k].data.shift_y = 0.08
# the seat inset is a CUT-AWAY PLAN: straight down, orthographic, the near clip drops everything above the seat floor (z 11.6)
CAM["seat"].data.type = "ORTHO"; CAM["seat"].data.ortho_scale = 10.0; CAM["seat"].data.clip_start = 30.0 - 11.6

# ---------- frames: which sets show, which tower is whole ----------
# thaw stages (FRONT x, wedge C, radius R, disc round the NE tower foot T): none -> the tower foot -> the east face -> out to the frost edge
TH = {"f01_ruin": NONE, "f02_heat_crane": (999.0, -999.0, 0.0, 6.0), "f03_tower_lift": (-16.0, -2.0, 999.0, 9.0), "f04_tower_whole": (-20.0, -2.0, 999.0, 11.0),
      "f05_face_lift": (-27.0, -1.0, 999.0, 12.0), "f06_stairs_back": (-33.0, 0.0, 999.0, 12.0), "f07_keystone": (-38.0, 0.0, 999.0, 12.0),
      "f08_face_dressed": (-38.0, 0.0, 999.0, 12.0), "f09_crown_rises": (-999.0, 999.0, 40.0, 0.0), "f10_crown_seated": (-999.0, 999.0, 40.0, 0.0)}
STAGES = sorted(set(TH.values()))
for i, st in enumerate(STAGES): print("BANK", i, st, bank("bank_%d" % i, st))
BANKTAG = {f: "bank_%d" % STAGES.index(TH[f]) for f in FR}
F = {
 "f01_ruin":          dict(cam="h0",    on=["folded", "slope"], whole=[], gone={}, broken=True, slot=True),
 "f02_heat_crane":    dict(cam="h1",    on=["stubcrane", "drop", "heat", "slope"], whole=[], gone={}, broken=True, slot=True),
 "f03_tower_lift":    dict(cam="h2",    on=["stubcrane", "courses2", "hang", "slope"], whole=[], gone={"NE": 0.4}, broken=True, slot=True),
 "f04_tower_whole":   dict(cam="h3",    on=["facecrane", "slope", "facelift"], whole=["NE"], gone={"NE": 1.0}, broken=True, slot=True),
 "f05_face_lift":     dict(cam="east",  on=["facecrane", "facelift", "faceset", "slope"], whole=["NE"], gone={"NE": 1.0}, broken=True, slot=True),
 "f06_stairs_back":   dict(cam="east",  on=["facecrane", "faceset"], whole=["NE"], gone={"NE": 1.0}, broken=False, slot=True),
 "f07_keystone":      dict(cam="key",   on=["faceset", "ks_hang", "slotglow"], whole=["NE"], gone={"NE": 1.0}, broken=False, slot=True),
 "f08_face_dressed":  dict(cam="east",  inset="seat", on=["faceset", "ks_set", "fireNE", "facedot", "turnlit_E", "turndark_S", "turndark_W", "turndark_N", "turnarc_dark", "seatglow"],
                           whole=["NE"], gone={"NE": 1.0}, broken=False, slot=False),
 "f09_crown_rises":   dict(cam="crown", on=["faceset", "ks_set", "fireNE", "fireOthers", "crowncranes", "crownchains", "turnlit_E", "turnlit_S", "turnlit_W", "turnlit_N", "turnarc_lit"],
                           whole=["NE", "NW", "SW"], gone={"NE": 1.0, "NW": 1.0, "SW": 1.0}, broken=False, slot=False, ringup=True),
 "f10_crown_seated":  dict(cam="crown", on=["faceset", "ks_set", "fireNE", "fireOthers", "crownglow"], whole=["NE", "NW", "SW"], gone={"NE": 1.0, "NW": 1.0, "SW": 1.0},
                           broken=False, slot=False, crown=True),
}
for f in FR: F[f]["on"] = F[f]["on"] + [BANKTAG[f]] + ["worn_" + k for k in F[f]["whole"]]
PEOPLE = [o for o in bpy.data.objects if is_people(o.name)]
if TEST:
    for i, (loc, at, lens) in enumerate(json.loads(os.environ.get("RB_SEATCAMS", "[]"))): CAM["seat%d" % i] = cam("Cam_t%d" % i, loc, at, lens)
for f in (os.environ["RB_ONLY"].split(",") if TEST else FR):
    d = F[f]; on = set(d["on"])
    for k, objs in SETS.items():
        for o in objs: o.hide_render = k not in on
    for k in ("NE", "NW", "SW"):
        wh = k in d["whole"]
        for o in WHOLE[k]: o.hide_render = not wh
        for o in RUINCOPY[k]: o.hide_render = wh
        n = int(round(d["gone"].get(k, 0.0) * len(TAL[k])))
        for i, (al, o) in enumerate(TAL[k]): o.hide_render = i < n
    for o in BROKEN: o.hide_render = d["broken"]
    cr = d.get("crown", False); up = d.get("ringup", False)
    for o in CROWN_WHOLE: o.hide_render = not (cr or (up and o is not HOOP))
    for o in CROWN_COPIES: o.hide_render = cr or (up and o is not RING)
    if RING is not None: RING.matrix_world = RING_UP if d.get("ringup") else RING_M0
    for o in PEOPLE: o.hide_render = True
    st = TH[f]
    for v, x in zip(("F", "C", "R", "T"), st): TV[v].outputs[0].default_value = x
    for cc, o in SNOWBITS: o.hide_render = thawed(cc, st)
    for cc, o in SLOPESNOW:
        if thawed(cc, st): o.hide_render = True
    sc.camera = CAM[d["cam"]]; sc.render.filepath = outp(f); bpy.ops.render.render(write_still=True); print("RENDERED", f)
    if TEST and d.get("inset"):
        for k in [k for k in CAM if k.startswith("seat") and k != "seat"]:
            sc.camera = CAM[k]; sc.render.filepath = outp(f + "_" + k); bpy.ops.render.render(write_still=True)
    if d.get("inset"):
        sc.camera = CAM[d["inset"]]; sc.render.filepath = outp(f + "_inset"); bpy.ops.render.render(write_still=True); print("RENDERED", f, "inset")
print("DONE storyboard v03 (the ruin v03 file was not saved)")
