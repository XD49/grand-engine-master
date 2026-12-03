# Art, 2026-12-04: TOWER REBUILD STORYBOARD v01 (Blender, Eevee; no AI). Six key frames for one tower, from GM's
# "Rebuild sequence v02" §6 (office/gm 3ad6c12), on the GM-approved ruin v03 (40d4f65). The east tower, woken as the 2nd face.
# Frame: +y south, -y north, -x east. Faces round from the SE tower (south, first fire): east face -> the NE tower (-8.5, -8.5).
# The swing crane is a PROPOSED new Ancient part (GM §5.3): cast dark bronze, pinned joints, shrink-fit rings, cast-link chain,
# one stone counterweight, thick curved arms; no bolts, rivets or welds. It lives in the stub's hollow well.
# Opens ART_EngineRuin_v03.blend and NEVER saves it (storyboard only; no 3D model change, so no function check is needed).
# Run: blender -b --factory-startup --python tools/blender/make_art_rebuild_storyboard_v01.py
import bpy, bmesh, os, math, json, random
from mathutils import Vector, Matrix

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GBD = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox")
SRC = os.path.join(GBD, "ART_EngineRuin_v03.blend")
OD = os.path.join(ROOT, "ArtSource", "Concept", "EngineRebuild")
FR = ["f1_ruin", "f2_heat", "f3_crane_rises", "f4_lift", "f5_seat", "f6_whole_lit"]
outp = lambda f: os.path.join(OD, "ART_Rebuild_NE_%s_v01.png" % f)
for f in FR:
    if os.path.exists(outp(f)): raise SystemExit("EXISTS, not overwriting: " + outp(f))
os.makedirs(OD, exist_ok=True)
rnd = random.Random(5)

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
TW = CHK["ruin_visual_state"]["towers"]
STUBMAT = {"RuinState_TowerStub_" + k: v["break_height_m"] for k, v in TW.items() if "break_height_m" in v}
src = open(os.path.join(ROOT, "tools", "blender", "make_art_engine_ruin_v03.py"), encoding="utf-8").read()
a = src.index("def flat(name, rgb"); b = src.index("bpy.ops.wm.save_as_mainfile")
c0 = src.index("\nMAT = {"); c1 = src.index("\npaint(LM)")
G = globals(); exec(src[a:b], G); exec(src[c0:c1], G)
paint(ST)

# ---------- lighting: night-cold value ----------
w = bpy.data.worlds.new("RB_night"); w.use_nodes = True; bg = w.node_tree.nodes.get("Background")
bg.inputs[0].default_value = (0.16, 0.19, 0.26, 1); bg.inputs[1].default_value = 0.55; sc.world = w
for o in bpy.data.objects:
    if o.type == "LIGHT":
        o.data.energy *= 0.45; o.data.color = (0.72, 0.80, 1.0)
def emis(name, rgb, strength):
    m = bpy.data.materials.new(name); m.use_nodes = True; bn = m.node_tree.nodes.get("Principled BSDF")
    bn.inputs["Base Color"].default_value = (*rgb, 1); bn.inputs["Emission Color"].default_value = (*rgb, 1); bn.inputs["Emission Strength"].default_value = strength; return m
GLOW = emis("RB_glow_dull", (1.0, 0.36, 0.06), 6.0); FIRE = emis("RB_topfire", (1.0, 0.45, 0.08), 5.0); DOT = emis("RB_facedot", (1.0, 0.70, 0.25), 12.0)
HEAT = emis("RB_heatline", (1.0, 0.42, 0.08), 10.0)
ZB = STUBMAT["RuinState_TowerStub_NE"]
WET = flat("RB_wet_stone", (0.09, 0.085, 0.08), 0.3); STONE = stubstone("RB_course_stone", ZB + 5.0)   # rebuilt, not renewed: the old soot darkens toward the top
BRZ, GOLD, ASH, SNOW, IRON = MAT["bronze"], MAT["gold"], MAT["ash"], MAT["snow"], MAT["iron"]
CW = gritstone("RB_counterweight", (0.30, 0.28, 0.26), snow=False)

# ---------- helpers ----------
ALL = []
def obj(name, me, mat):
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); me.materials.append(mat); ALL.append(o); return o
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

# ---------- the NE (east) tower ----------
CX, CY = -8.5, -8.5; ZB = STUBMAT["RuinState_TowerStub_NE"]
OUT = Vector((-1, -1, 0)).normalized(); SIDE = Vector((-OUT.y, OUT.x, 0)); YAW = math.atan2(OUT.y, OUT.x)
C0 = Vector((CX, CY, 0))
SETS = {k: [] for k in ("folded", "raised", "lift", "seat", "heat", "fire", "courses2", "course3", "hang", "puff", "wake", "drop")}
def put(k, o): (SETS[k].extend(o) if isinstance(o, list) else SETS[k].append(o)); return o

# the folded crane, lying in the well (frame 1, 2, 6): mast stump, jib folded down beside it, snow and ash on the top that shows
put("folded", cyl("RB_crane_folded_mast", C0 + Vector((0, 0, ZB - 2.0)), 0.55, 4.0, BRZ))
put("folded", box("RB_crane_folded_jib", C0 + OUT * 0.6 + Vector((0, 0, ZB - 0.9)), (0.7, 0.7, 4.4), BRZ, Matrix.Rotation(math.radians(8), 3, SIDE)))
put("folded", ball("RB_crane_folded_snow", C0 + OUT * 0.7 + Vector((0, 0, ZB + 1.35)), 0.45, SNOW, (1.2, 1.2, 0.5)))

# the raised crane (frames 3-5): mast out of the well, shrink-fit rings with gold wear, a thick curved jib over the talus,
# a short back arm with one stone counterweight, pinned joints, the sheave at the tip
MT = ZB + 7.5
put("raised", cyl("RB_crane_mast", C0 + Vector((0, 0, (ZB - 3.0 + MT) / 2)), 0.62, MT - ZB + 3.0, BRZ))
for z in (ZB + 1.0, ZB + 3.6, ZB + 6.2): put("raised", cyl("RB_crane_ring", C0 + Vector((0, 0, z)), 0.74, 0.28, GOLD))
put("raised", cyl("RB_crane_head", C0 + Vector((0, 0, MT + 0.4)), 0.95, 0.8, BRZ))
pts = [C0 + Vector((0, 0, MT + 0.4))]
for i in range(1, 6):
    t = i / 5.0; pts.append(C0 + OUT * (10.5 * t) + Vector((0, 0, MT + 0.4 + 2.2 * math.sin(math.pi * t * 0.8) - 1.2 * t)))
for i in range(5):
    p, q = pts[i], pts[i + 1]; d = q - p; th = 0.95 - 0.1 * i
    put("raised", box("RB_crane_jib", (p + q) / 2, (d.length + 0.3, th, th * 1.25), BRZ, d.to_track_quat("X", "Z").to_matrix()))
    put("raised", cyl("RB_crane_pin", q, th * 0.55, th + 0.25, GOLD if i in (0, 4) else BRZ, Matrix.Rotation(math.pi / 2, 3, OUT.cross(Vector((0, 0, 1))).normalized())))
TIP = pts[-1]
put("raised", cyl("RB_crane_sheave", TIP + Vector((0, 0, -0.35)), 0.7, 0.35, GOLD, Matrix.Rotation(math.pi / 2, 3, SIDE)))
back = C0 - OUT * 3.6 + Vector((0, 0, MT + 0.2))
put("raised", box("RB_crane_backarm", (C0 + Vector((0, 0, MT + 0.4)) + back) / 2, (3.8, 0.8, 0.9), BRZ, Matrix.Rotation(YAW, 3, "Z")))
put("raised", box("RB_crane_counterweight", back + Vector((0, 0, -1.3)), (2.0, 2.0, 2.2), CW, Matrix.Rotation(YAW + 0.2, 3, "Z")))

# the courses coming back: big ring blocks (dry joints, 6 per course), stained with the old soot and burn-ray streaks
CH = 1.25
def course(k, z0, tag):
    for j in range(6):
        a0 = j * math.tau / 6 + 0.012 + 0.2 * k; a1 = (j + 1) * math.tau / 6 - 0.012 + 0.2 * k
        put(tag, ring_seg("RB_course", CX, CY, 1.64, 2.0, z0, z0 + CH - 0.015, a0, a1, STONE))
    for j in range(4):   # burn-ray streaks on the outside, kept (rebuilt, not renewed)
        t = YAW + rnd.uniform(-1.6, 1.6); r = 2.01
        put(tag, box("RB_course_burnray", Vector((CX + r * math.cos(t), CY + r * math.sin(t), z0 + CH / 2)), (0.03, rnd.uniform(0.12, 0.3), CH * 0.95), MAT["burn"], Matrix.Rotation(t, 3, "Z")))
course(0, ZB - 0.25, "courses2"); course(1, ZB - 0.25 + CH, "courses2")
course(2, ZB - 0.25 + 2 * CH, "course3")

# the hanging block (frame 4) with its course mark: dots for the course, notches for its place in the ring; ash streaming off it
HB = TIP + Vector((0, 0, -5.2)) - OUT * 0.0
hb = ring_seg("RB_block_hanging", -1.82, 0, 1.64, 2.0, -CH / 2, CH / 2, -0.62, 0.62, STONE); hb.location = HB; hb.rotation_euler = (0.12, 0.05, YAW + math.pi + 0.35); put("hang", hb); vl.update()
for i in range(3): put("hang", cyl("RB_mark_dot", hb.matrix_world @ Vector((0.2, -0.3 + i * 0.3, 0.25)), 0.07, 0.04, IRON, Matrix.Rotation(math.pi / 2, 3, "Y") @ Matrix.Identity(3)))
for i in range(2): put("hang", box("RB_mark_notch", hb.matrix_world @ Vector((0.2, -0.15 + i * 0.3, -0.2)), (0.04, 0.06, 0.22), IRON))
put("hang", chain("RB_chain_lift", TIP + Vector((0, 0, -0.6)), HB + Vector((0, 0, CH / 2 + 0.6)), IRON))
for i in range(4):
    put("hang", box("RB_sling", HB + Matrix.Rotation(YAW + i * math.pi / 2, 3, "Z") @ Vector((1.0, 0, CH / 2 + 0.3)), (0.08, 0.08, 1.2), IRON))
for i in range(14):
    put("hang", ball("RB_ash_stream", HB + Vector((rnd.uniform(-1.2, 1.2), rnd.uniform(-1.2, 1.2), -CH / 2 - 0.3 - i * 0.45)), 0.12 + 0.02 * rnd.random(), ASH if i % 3 else SNOW))
# frame 3: the chain drops slack into the talus
put("drop", chain("RB_chain_drop", TIP + Vector((0, 0, -0.6)), C0 + OUT * 10.0 + Vector((0, 0, 3.4)), IRON))
# frame 5: the block is seated (course 3 is in); a puff of ash and frost at the seam; the chain hangs slack beside the tower
for i in range(18):
    t = rnd.uniform(0, math.tau); r = rnd.uniform(1.9, 2.8)
    put("puff", ball("RB_puff", Vector((CX + r * math.cos(t), CY + r * math.sin(t), ZB - 0.25 + 2 * CH + rnd.uniform(-0.2, 0.5))), rnd.uniform(0.25, 0.6), SNOW if i % 2 else ASH, (1.3, 1.3, 0.8)))
put("seat", chain("RB_chain_slack", TIP + Vector((0, 0, -0.6)), TIP + Vector((0, 0, -4.5)), IRON))

# frame 2: heat. A dull orange glow through the cracks of the stub and up the cast spine; a heat line runs along the east face,
# the frost melted back to wet dark stone behind a hard line
put("heat", cyl("RB_glow_well", C0 + Vector((0, 0, ZB - 1.6)), 1.45, 2.8, GLOW))
for j in range(7):
    t = YAW + rnd.uniform(-1.4, 1.4)
    put("heat", box("RB_glow_crack", Vector((CX + 2.02 * math.cos(t), CY + 2.02 * math.sin(t), ZB - 1.4 - rnd.uniform(0, 2))), (0.04, 0.07, rnd.uniform(1.0, 2.6)), GLOW, Matrix.Rotation(t, 3, "Z") @ Matrix.Rotation(rnd.uniform(-0.4, 0.4), 3, "X")))
put("heat", box("RB_wet_band", Vector((-14.8, 6.0, 4.42)), (2.6, 24.0, 0.04), WET))   # on the Step1 tread of the east face, in camera
put("heat", box("RB_heat_line", Vector((-16.15, 6.0, 4.45)), (0.14, 24.0, 0.08), HEAT))
L = bpy.data.lights.new("RB_glow_light", "POINT"); L.energy = 2500; L.color = (1.0, 0.45, 0.12); lo = bpy.data.objects.new("RB_glow_light", L)
lo.location = C0 + Vector((0, 0, ZB + 0.8)); sc.collection.objects.link(lo); ALL.append(lo); put("heat", lo)

# frame 6: whole and lit. The whole NE tower shows again (the hidden original, unmoved), the crane folds back, the top fire lights,
# the east face's dot on the step row glows; soot rays stay on the rebuilt stone
TP = ("Tower_c01", "TowerBand_c01", "TowerCapNeck_c01", "TowerCap_c01")
def wverts(o): return [(o.matrix_basis if o.parent is None else o.matrix_world) @ v.co for v in o.data.vertices]   # hidden objects have no evaluated bounds; use the mesh
def ne(o):
    cs = wverts(o); x = sum(v.x for v in cs) / len(cs); y = sum(v.y for v in cs) / len(cs); return x < 0 and y < 0
WAKE = [o for o in bpy.data.objects if o.type == "MESH" and o.name.startswith(TP) and o.hide_render and ne(o)]
STUBNE = [o for o in bpy.data.objects if o.name.startswith(("RuinState_TowerStub_NE", "RuinState_TowerLining_NE", "RuinState_TowerRung", "RuinState_FallenCap_NE")) and ("_NE" in o.name)]
for o in WAKE: o.data.materials.clear(); o.data.materials.append(STONE if o.name.startswith(("Tower_c01", "TowerBand")) else ST["locked"])
topz = max(v.z for o in WAKE for v in wverts(o)) if WAKE else 19.5
put("fire", cyl("RB_topfire", C0 + Vector((0, 0, topz + 0.5)), 1.1, 1.0, FIRE))
put("fire", ball("RB_topfire_flame", C0 + Vector((0, 0, topz + 1.5)), 0.9, FIRE, (1, 1, 1.8)))
L2 = bpy.data.lights.new("RB_fire_light", "POINT"); L2.energy = 6000; L2.color = (1.0, 0.55, 0.18); l2 = bpy.data.objects.new("RB_fire_light", L2)
l2.location = C0 + Vector((0, 0, topz + 2.5)); sc.collection.objects.link(l2); ALL.append(l2); put("fire", l2)
put("fire", cyl("RB_face_dot", Vector((-18.53, -4.0, 3.3)), 0.7, 0.06, DOT, Matrix.Rotation(math.pi / 2, 3, "Y")))   # the east face dot on the step row
for j in range(6):   # soot rays kept round the rebuilt top
    t = YAW + j * math.tau / 6 + rnd.uniform(-0.3, 0.3)
    put("fire", box("RB_top_burnray", Vector((CX + 2.02 * math.cos(t), CY + 2.02 * math.sin(t), topz - 2.6)), (0.03, rnd.uniform(0.15, 0.35), rnd.uniform(1.6, 3.2)), MAT["burn"], Matrix.Rotation(t, 3, "Z")))

# the tower's talus: split its loose stones out of the merged rubble so they can leave as the courses go back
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
TAL = []
for nm in ("StepRubble_big", "StepRubble_mid", "StepRubble_chip", "StepDrift_snow", "StepAsh_drift"):
    o = bpy.data.objects.get(nm)
    if not o: continue
    mw = o.matrix_world; me = o.data; take = []
    for isl in islands(o):
        cc = sum((mw @ me.vertices[i].co for i in isl), Vector()) / len(isl); rel = cc - C0; al = rel.dot(OUT); ac = abs(rel.dot(SIDE))
        if 2.0 < al < 19.0 and ac < 6.5 and Vector((cc.x, cc.y, 0)).length < 23.0: take.append((al, isl))
    if not take: continue
    bm = bmesh.new(); bm.from_mesh(me); bm.verts.ensure_lookup_table()
    for al, isl in take:
        nb = bmesh.new(); vm = {}
        for i in isl: vm[i] = nb.verts.new(mw @ bm.verts[i].co)
        fs = {f for i in isl for f in bm.verts[i].link_faces}
        for f in fs:
            try: nb.faces.new([vm[v.index] for v in f.verts])
            except Exception: pass
        TAL.append((al, nm, from_bm("RB_talus_" + nm, nb, me.materials[0])))
    bmesh.ops.delete(bm, geom=[bm.verts[i] for al, isl in take for i in isl], context="VERTS"); bm.to_mesh(me); bm.free()
TAL.sort(key=lambda t: t[0])
print("TALUS PIECES", len(TAL), "WAKE", [o.name for o in WAKE], "STUB", [o.name for o in STUBNE])

# ---------- camera: from the east-north-east, eye level on the ground, looking up at the tower ----------
cd = bpy.data.cameras.new("Cam_rebuild_NE"); cd.lens = 24; cd.clip_end = 1000
cam = bpy.data.objects.new("Cam_rebuild_NE", cd); sc.collection.objects.link(cam)
cam.location = (-37.0, -3.0, 17.0); cam.rotation_mode = "QUATERNION"; cam.rotation_quaternion = (Vector((-11.0, -8.5, 10.5)) - cam.location).to_track_quat("-Z", "Y")
sc.camera = cam

# ---------- frames ----------
ON = {"f1_ruin": ["folded"], "f2_heat": ["folded", "heat"], "f3_crane_rises": ["raised", "heat", "drop"],
      "f4_lift": ["raised", "courses2", "hang"], "f5_seat": ["raised", "courses2", "course3", "puff", "seat"], "f6_whole_lit": ["folded", "fire"]}
GONE = {"f1_ruin": 0.0, "f2_heat": 0.0, "f3_crane_rises": 0.0, "f4_lift": 0.35, "f5_seat": 0.5, "f6_whole_lit": 1.0}
SCALE = [o for o in bpy.data.objects if o.name.startswith("Scale_")]
MASTER = [o for o in bpy.data.objects if o.name.startswith("Master_")]
for f in FR:
    on = set(ON[f])
    for k, objs in SETS.items():
        for o in objs: o.hide_render = k not in on
    if f == "f3_crane_rises":   # the glow lingers in the well only
        for o in SETS["heat"]: o.hide_render = not o.name.startswith(("RB_glow_well", "RB_glow_light", "RB_glow_crack"))
    if f == "f6_whole_lit":
        for o in SETS["folded"]: o.hide_render = not o.name.startswith("RB_crane_folded_jib")   # only the folded jib top shows inside the lit top? hidden by the tower
    whole = f == "f6_whole_lit"
    for o in WAKE: o.hide_render = not whole
    for o in STUBNE: o.hide_render = whole
    n = int(round(GONE[f] * len(TAL)))
    for i, (al, nm, o) in enumerate(TAL): o.hide_render = i < n
    for o in SCALE: o.hide_render = True
    for o in MASTER: o.hide_render = f != "f2_heat"
    sc.render.filepath = outp(f); bpy.ops.render.render(write_still=True); print("RENDERED", f)
print("DONE storyboard v01 (the ruin v03 file was not saved)")
