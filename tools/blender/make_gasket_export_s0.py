# Stage-0 GAME MODEL of the Gasket v04 (port B, 24 m) for Unity: GrandEngine/Assets/_Game/Art/Layout/PH_Gasket_s0_v04.fbx.
# Art, 2026-12-02. Director rule: the Coder makes no layout geometry in code; LD + Art model it, the Coder imports it.
# Same geometry as tools/blender/make_gasket_portb_s0.py (v04, same seed): 48.5 m line, 1 m thick, 0.6 m foundation, 6 m corners,
# 8 pieces of 33.5 m (+-12..+-45.5 along each face), sill in the port, piers at +-12..13.6. No ground, engine, belts or player walls.
# Format (proposed to the Coder; change here if the Coder asks): 1 unit = 1 m; pivot = engine centre on the ground; exported like the
# creatures/buildings (forward -Z, up Y, FBX_SCALE_ALL; tick Bake Axis Conversion). Those were built facing Blender -Y = Unity +Z, so
# the layout is turned 180 deg about Z before export: Unity (X, Z) = world (x, y) of Grid.ToWorld, south face at -Z, east at +X.
# Hierarchy: Gasket > Face_S/E/N/W > Wall_<face>_<end> x2 (whole + broken + stub tiles + footing, one mesh), Sill, Piers, PierDots, Fallen,
# COL_Wall_<compass> x2, COL_Pier_<compass> x2 (hidden boxes: the Coder makes colliders from COL_*; none on the sill or rubble).
# v05 (director locked port 25 m, 2026-12-02; the LD's grid numbers): wall on tile row 49 (48.5..49.5, centre 49), port tiles -12..+12
# (+-12.5, whole sill tiles), 8 pieces of 33 tiles (+-12.5..+-45.5), corners tiles 46..49 open, court 99 m outside; piers on tiles
# +-13..14 (centre +-13.5, 1.6 m square). v04 is kept: -- --ver v04 --port 12 --half 48.5 --pier 12.8
# v06 (director READING 1, 2026-12-02): wall on tile row 73 (72.5..73.5), 8 pieces of 57 tiles (+-12.5..+-69.5), corners tiles 70..73
# open, court 147 m; colours in the FBX (sRGB); per face a Seal_<face> empty (rubble filling the port + COL_Seal_<face>) the Coder
# toggles when that face opens. v05 = -- --ver v05 --half 49 --seal 0; v04 = -- --ver v04 --port 12 --half 48.5 --pier 12.8 --end 45.5 --seal 0
# Run: blender -b --factory-startup --python tools/blender/make_gasket_export_s0.py -- --ver v06 --half 73
import bpy, math, os, sys, random
sys.path.insert(0, os.path.dirname(__file__))
import make_gasket_portb_s0 as G
FC, R, P = G.FC, G.R, G.P
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(k, d): return argv[argv.index(k) + 1] if k in argv else d
VER = arg("--ver", "v07")                                     # v07: the footing stops at the port edge (LD clash: it ran 5 cm into tile +-12); v06 = -- --ver v06
TRIM = VER >= "v07"
FC.HALF = G.HALF = float(arg("--half", "73"))                 # wall centre line = tile row (v04 48.5, v05 49)
FC.CORNER = FC.HALF - float(arg("--end", str(FC.HALF - 3.5)))  # pieces end 3.5 m inside the line (corner tiles open): v05 45.5, v06 69.5
SEAL = arg("--seal", "1") == "1"
PIER = float(arg("--pier", "13.5"))                           # pier centre along the face (v04 12.8 = PORT + 0.8)
ROOT = R.ROOT if hasattr(R, "ROOT") else os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUTDIR = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Layout"); os.makedirs(OUTDIR, exist_ok=True)
SRC = os.path.join(ROOT, "ArtSource", "Environment", "Forecourt"); RD = os.path.join(SRC, "renders")
FACES = "SENW"                                   # k = 0 south, 1 east, 2 north, 3 west (FC.rot)
SIDE = {0: ("W", "E"), 1: ("S", "N"), 2: ("E", "W"), 3: ("N", "S")}   # side -1 / +1 of face k, in compass words after rotation
MATN = {"fc_stone": "M_PH_GasketStone", "fc_broken": "M_PH_GasketBroken", "fc_foot": "M_PH_GasketFooting",
        "fc_fallen": "M_PH_GasketRubble", "fc_sill": "M_PH_Sill", "fc_sill2": "M_PH_SillWorn", "pier": "M_PH_Pier", "brass": "M_PH_Brass"}
HALF, HT, CORNER = FC.HALF, FC.HT, FC.CORNER
PORT = G.PORT = float(arg("--port", "12.5"))                 # port half width (v04 12)

def join(objs, name):
    objs = [o for o in objs if o]
    bpy.ops.object.select_all(action="DESELECT")
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    if len(objs) > 1: bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active; o.name = name; o.data.name = name
    return o

def piece(k, side, rng):
    """FC.piece with the blocks on the game's tile edges (tiles are centred on whole metres, Grid.ToWorld): a half block at
    the port edge (12..12.5) then 33 whole tiles to the corner (12.5..45.5). FC.piece laid round(33.5) = 34 blocks from the
    corner end, so it ran 0.5 m into the port or the corner and its joints were half a tile off."""
    a0, a1 = (-HALF + CORNER, -PORT) if side < 0 else (PORT, HALF - CORNER)
    edges = sorted({a0, a1} | {e + 0.5 for e in range(int(math.floor(a0)), int(math.ceil(a1))) if a0 < e + 0.5 < a1})
    spans = list(zip(edges[:-1], edges[1:]))
    y0, y1 = -HALF - FC.TH / 2, -HALF + FC.TH / 2
    J = 0.015
    good, broke, low, foot, fallen = [], [], [], [], []
    po0, po1 = (0.05, 0.0) if (TRIM and side > 0) else ((0.0, 0.05) if TRIM else (0.0, 0.0))   # v07: no overhang at the port end
    foot.append(R.p_box((a0 - (0.05 - po0), y0 - 0.12, -0.02), (a1 + (0.05 - po1), y1 + 0.12, 0.1)))
    for s0, s1 in spans:
        x0, x1 = s0 + J, s1 - J
        r = rng.random()
        if r < 0.1:
            h = rng.uniform(0.18, 0.32); low.append(FC.quad_block(x0, x1, y0 + J, y1 - J, [h + rng.uniform(-0.05, 0.05) for _ in range(4)]))
            fx, fy, a = (x0 + x1) / 2 + rng.uniform(-0.6, 0.6), y0 - rng.uniform(1.4, 2.6), rng.uniform(0, math.pi)
            fallen.append(([(fx + dx * math.cos(a) - dy * math.sin(a), fy + dx * math.sin(a) + dy * math.cos(a), z)
                            for dx, dy, z in [(-0.5, -0.3, 0), (0.5, -0.3, 0), (0.5, 0.3, 0), (-0.5, 0.3, 0),
                                              (-0.5, -0.3, 0.45), (0.5, -0.3, 0.45), (0.5, 0.3, 0.45), (-0.5, 0.3, 0.45)]],
                           [(0, 3, 2, 1), (4, 5, 6, 7), (0, 1, 5, 4), (1, 2, 6, 5), (2, 3, 7, 6), (3, 0, 4, 7)]))
        elif r < 0.35:
            broke.append(FC.quad_block(x0, x1, y0 + J, y1 - J, [rng.uniform(0.38, 0.58) for _ in range(4)]))
        else:
            good.append(FC.quad_block(x0, x1, y0 + J, y1 - J, [HT + rng.uniform(-0.02, 0.0)] * 4))
    for _ in range(int(len(spans) * 0.12)):
        cx, cy = rng.uniform(a0, a1), y0 - rng.uniform(1.2, 3.5); s = rng.uniform(0.12, 0.3)
        fallen.append(R.p_box((cx - s, cy - s, 0), (cx + s, cy + s, s * 1.2)))
    out = []
    for nm, parts, key in (("Whole", good, "fc_stone"), ("Broken", broke, "fc_broken"), ("Stub", low, "fc_broken"),
                           ("Footing", foot, "fc_foot"), ("Fallen", fallen, "fc_fallen")):
        if parts: out.append(R.obj("FC_%s_%d%s" % (nm, k, "W" if side < 0 else "E"), FC.rot(parts, k), key))
    return out

def sill(k, rng):
    a, b = [], []
    m = int(math.floor(PORT - 0.5 + 1e-6))
    spans = [(xc - 0.485, xc + 0.485) for xc in range(-m, m + 1)]
    if PORT - (m + 0.5) > 0.05: spans += [(-PORT + 0.015, -m - 0.515), (m + 0.515, PORT - 0.015)]   # half tiles (24 m port only)
    for x0, x1 in spans:
        part = R.p_box((x0, -HALF - 0.48, 0), (x1, -HALF + 0.48, rng.uniform(0.04, 0.07)))
        (a if rng.random() < 0.7 else b).append(part)
    s1 = R.obj("Sill_%d" % k, FC.rot(a, k), "fc_sill"); s2 = R.obj("SillWorn_%d" % k, FC.rot(b, k), "fc_sill2")
    return s1, s2

def piers(k, rng):
    parts, dots = [], []
    for sx in (-1, 1):
        cx = sx * PIER; h = [rng.uniform(2.4, 3.4) for _ in range(4)]
        parts.append(FC.quad_block(cx - 0.8, cx + 0.8, -HALF - 0.8, -HALF + 0.8, h))
        parts.append(R.p_box((cx - 0.95, -HALF - 0.95, 0), (cx + 0.95, -HALF + 0.95, 0.3)))     # plinth
        fx = cx - sx * 0.8                                                  # GM: stroke dots 1-3-4-2 on the port face
        for j, n in enumerate((1, 3, 4, 2)):
            z = 2.1 - j * 0.32; r = 0.07 + 0.025 * (n == 1)
            dots.append(R.p_cyl((fx, -HALF, z), (fx - sx * 0.04, -HALF, z), r, 10))
    return R.obj("Piers_%d" % k, FC.rot(parts, k), "pier"), R.obj("PierDots_%d" % k, FC.rot(dots, k), "brass")

def col_box(name, k, x0, x1, y0, y1, z1, parent):
    o = R.obj(name, FC.rot([R.p_box((x0, y0, 0), (x1, y1, z1))], k), "fc_stone")
    o.data.materials.clear(); o.parent = parent; o.display_type = "WIRE"; o.hide_render = True
    return o

def seal(k, face, rng):
    """the rubble that shuts a sealed port: tumbled blocks across the port (tiles -12..12) on the wall row, 0.6-1.7 m high"""
    parts = []
    x = -PORT + 0.1
    while x < PORT - 0.4:
        w = rng.uniform(0.7, 1.6); x1 = min(x + w, PORT - 0.1)
        for row in (-1, 1):
            h = rng.uniform(0.6, 1.7); yc = -HALF + row * rng.uniform(0.15, 0.45); d = rng.uniform(0.5, 0.9)
            parts.append(FC.quad_block(x, x1, yc - d / 2, yc + d / 2, [h + rng.uniform(-0.25, 0.15) for _ in range(4)]))
        x = x1 + rng.uniform(0.02, 0.12)
    for _ in range(14):                                                    # spill on both sides of the line
        cx, cy = rng.uniform(-PORT, PORT), -HALF + rng.choice((-1, 1)) * rng.uniform(0.9, 2.2); sz = rng.uniform(0.15, 0.4)
        parts.append(R.p_box((cx - sz, cy - sz, 0), (cx + sz, cy + sz, sz * 1.1)))
    e = bpy.data.objects.new("Seal_" + FACES[k], None); bpy.context.scene.collection.objects.link(e); e.parent = face
    R.obj("SealRubble_" + FACES[k], FC.rot(parts, k), "fc_fallen").parent = e
    col_box("COL_Seal_" + FACES[k], k, -PORT, PORT, -HALF - 0.9, -HALF + 0.9, 1.8, e)

def build():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    rng = random.Random(7)                                          # same seed as the v04 grey box (tiles now grid-aligned, so the breakage differs)
    root = bpy.data.objects.new("Gasket", None); bpy.context.scene.collection.objects.link(root)
    for k in range(4):
        face = bpy.data.objects.new("Face_" + FACES[k], None); bpy.context.scene.collection.objects.link(face); face.parent = root
        fallen = []
        for i, side in enumerate((-1, 1)):
            parts = piece(k, side, rng)
            fallen += [o for o in parts if "_Fallen_" in o.name]
            w = join([o for o in parts if "_Fallen_" not in o.name], "Wall_%s_%s" % (FACES[k], SIDE[k][i])); w.parent = face
        s1, s2 = sill(k, rng); piers(k, rng)
        join([s1, s2], "Sill_" + FACES[k]).parent = face
        bpy.data.objects["Piers_%d" % k].name = "Piers_" + FACES[k]; bpy.data.objects["Piers_" + FACES[k]].parent = face
        bpy.data.objects["PierDots_%d" % k].name = "PierDots_" + FACES[k]; bpy.data.objects["PierDots_" + FACES[k]].parent = face
        if fallen: join(fallen, "Fallen_" + FACES[k]).parent = face
        y0, y1 = -HALF - FC.TH / 2, -HALF + FC.TH / 2
        for i, sx in enumerate((-1, 1)):
            a, b = sorted((sx * PORT, sx * (HALF - CORNER)))
            col_box("COL_Wall_%s_%s" % (FACES[k], SIDE[k][i]), k, a, b, y0, y1, HT, face)
            c = sx * PIER
            col_box("COL_Pier_%s_%s" % (FACES[k], SIDE[k][i]), k, c - 0.95, c + 0.95, -HALF - 0.95, -HALF + 0.95, 3.4, face)
        if SEAL: seal(k, face, rng)
    for key, nm in MATN.items():
        for m in bpy.data.materials:
            if m.name in ("M_" + key, "PH_" + key): m.name = nm
    # apply the 180 deg turn into the mesh data so every node exports with an identity rotation
    for o in bpy.data.objects:
        if o.type == "MESH":
            me = o.data
            for v in me.vertices: v.co.x, v.co.y = -v.co.x, -v.co.y
            me.update()
    return root

def tree(o):
    yield o
    for c in o.children: yield from tree(c)

if __name__ == "__main__":
    root = build()
    path = os.path.join(OUTDIR, "PH_Gasket_s0_%s.fbx" % VER)
    if os.path.exists(path): print("EXISTS, not overwriting:", path); sys.exit(0)
    bpy.ops.object.select_all(action="DESELECT")
    for o in tree(root): o.select_set(True)
    for m in bpy.data.materials:                                   # FBX carries the node Base Color, not diffuse_color: copy it (fixed 2026-12-02; earlier exports came in 0.8 grey)
        m.use_nodes = True; b = m.node_tree.nodes.get("Principled BSDF")
        if b: b.inputs["Base Color"].default_value = [((c * 12.92) if c <= 0.0031308 else (1.055 * c ** (1 / 2.4) - 0.055)) for c in m.diffuse_color[:3]] + [1.0]   # sRGB hex values, like the LD files (Unity reads FBX colours as sRGB)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE")
    print("EXPORTED", path)
    nv = sum(len(o.data.vertices) for o in tree(root) if o.type == "MESH" and not o.name.startswith("COL_"))
    nt = sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in tree(root) if o.type == "MESH" and not o.name.startswith("COL_"))
    print("STATS verts %d tris %d objects %d" % (nv, nt, len(list(tree(root)))))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SRC, "PH_Gasket_s0_export_%s.blend" % VER))
    # check: re-import into an empty scene, list the hierarchy and bounds in Unity axes, render the import
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    bpy.ops.import_scene.fbx(filepath=path, axis_forward="-Z", axis_up="Y")
    for o in bpy.data.objects:
        if o.type == "MESH":
            ws = [o.matrix_world @ v.co for v in o.data.vertices]
            # Unity (bake axis conversion) = Blender world with -Y forward -> +Z: unity X = -bx, unity Z = -by
            ux = [-p.x for p in ws]; uz = [-p.y for p in ws]
            if o.name.startswith(("Wall_", "COL_", "Sill_", "SealRubble_")):
                print("NODE %-18s parent %-8s unityX %7.2f..%7.2f unityZ %7.2f..%7.2f top %.2f" % (o.name, o.parent.name if o.parent else "-", min(ux), max(ux), min(uz), max(uz), max(p.z for p in ws)))
        if o.name.startswith("COL_"): o.hide_render = True
    P.workbench(bg=(0.62, 0.66, 0.72)); bpy.context.scene.display.shading.show_cavity = True
    G2 = HALF + 20; R.obj("Ground", [R.p_box((-G2, -G2, -0.2), (G2, G2, 0))], "fc_ground")
    os.makedirs(RD, exist_ok=True); FC.RD = RD; FC.VER = VER
    FC.shot("fbx_reimport_overview", FC.iso_cam("C_fbx_over", (0, 0, 2), HALF * 2.65))
    FC.shot("fbx_reimport_port", FC.iso_cam("C_fbx_port", (0, HALF, 0.5), 36))
    c = R.cam("C_fbx_plan", (0, 0, 300), look=(0, 0, 0), ortho=HALF * 2.2); c.data.clip_end = 3000
    FC.shot("fbx_reimport_plan", c, 1200, 1200)
