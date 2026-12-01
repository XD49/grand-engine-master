# Stage-0 GAME MODEL of the grey engine outline (the 1.5x layout stand-in) for Unity:
# GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v01.fbx. Art, 2026-12-02. Rule 17: no layout geometry in code; this replaces
# EngineCore.MakeOutline + LayoutMarks.Build (steps). NOT the relic (the director's model).
# Sizes from the code at engine_scale 1.5 (R 23): W = 2R+1 = 47 m; 4 steps of 2.2 m, each 10 m narrower (47/37/27/17);
# Intake_0..3 rims (Grid.Dirs order N, E, S, W) on the ground at the face; Core pit disc d 5.6 at 8.85 m; 6 sockets r 0.3 on a 3.4 m ring
# at 9.1 m; empties FireAt (10 m) and CoreLight (12 m).
# NEW: the LD's Z2 tray recess in every face of the bottom step: x -11.5..+11.5, 1.6 m deep (face 23.5 -> 21.9), 1.9 m high
# (a 0.3 m lintel above it). The Pulpit deck (3.6-3.9 m, 22.9..25.15 out) clears the outline without a slot: step 0 tops out at 2.2 m
# and step 1's face is at 18.5 m.
# Format = the Gasket's: 1 m, Y up, forward -Z / up Y, FBX_SCALE_ALL, Bake Axis Conversion; pivot = engine centre on the ground,
# world-aligned (built in world x/y = Unity X/Z, then turned 180 deg because these exports map Blender -Y to Unity +Z).
# Colliders: COL_* boxes (hidden): the core block + the recess sides and lintels to 3 m, the same 3 m as today's BoxCollider.
# v02 (2026-12-02, Systems + LD tray v02: basins sunk, plates 0.5 m): recess 2.0 m deep, OPEN-TOPPED notch (no lintel) so the sky lights
# the basins and plates; the GM's mouth arch goes on the notch back wall (not modelled here yet).
# Run: blender -b --factory-startup --python tools/blender/make_engine_outline_s0.py [-- --ver v01 --depth 1.6 --lintel 1]
import bpy, math, os, sys
sys.path.insert(0, os.path.dirname(__file__))
import make_forecourt_s0 as FC
R, P = FC.R, FC.P
argv = sys.argv[sys.argv.index("--") + 1:] if "--" in sys.argv else []
def arg(k, d): return argv[argv.index(k) + 1] if k in argv else d
VER = arg("--ver", "v02")                                    # v01: 1.6 m recess + 0.3 m lintel; v02: 2.0 m open notch (Systems + LD v02)
DEPTH = float(arg("--depth", "2.0")); LINTEL = arg("--lintel", "0") == "1"
ROOT = R.ROOT
OUTDIR = os.path.join(ROOT, "GrandEngine", "Assets", "_Game", "Art", "Layout"); os.makedirs(OUTDIR, exist_ok=True)
SRC = os.path.join(ROOT, "ArtSource", "Environment", "EngineOutline"); RD = os.path.join(SRC, "renders"); os.makedirs(RD, exist_ok=True)
RR = 23; W = 2 * RR + 1; H = W / 2.0                       # 47 m, face at 23.5
STEP_H, SHRINK = 2.2, 2 * round(RR * 0.22)                  # 2.2 m, 10 m
RX, RD_, RH, LH = 11.5, DEPTH, (1.9 if LINTEL else STEP_H), STEP_H                     # recess half width, depth, height; lintel top = step top
IN = H - RD_                                                 # 21.9: recess back wall
R.PAL.update(eng0="#6B6B70", eng1="#78787D", eng2="#85858A", eng3="#929297", rim="#8C8C8C", core="#402114", sock="#26202E")
MATN = {"eng0": "M_PH_EngineStep0", "eng1": "M_PH_EngineStep1", "eng2": "M_PH_EngineStep2", "eng3": "M_PH_EngineStep3",
        "rim": "M_PH_EngineRim", "core": "M_PH_EngineCore", "sock": "M_PH_EngineSocket"}

def rotk(parts, k):                                          # k = 0 south (face at y = -H), 1 east, 2 north, 3 west (world axes)
    return FC.rot(parts, k)

def step0_parts():
    """bottom step with a recess in each face, as non-overlapping boxes"""
    p = [R.p_box((-IN, -IN, 0), (IN, IN, STEP_H))]          # core square
    for k in range(4):
        side = [R.p_box((-IN, -H, 0), (-RX, -IN, STEP_H)), R.p_box((RX, -H, 0), (IN, -IN, STEP_H))]   # beside the recess
        if LINTEL: side.append(R.p_box((-RX, -H, RH), (RX, -IN, STEP_H)))                              # v01 lintel
        p += rotk(side, k)
        p += rotk([R.p_box((IN, -H, 0), (H, -IN, STEP_H))], k)                                         # one corner square per face
    return p

def collider_parts():
    p = [R.p_box((-IN, -IN, 0), (IN, IN, 3.0))]
    for k in range(4):
        p += rotk([R.p_box((-IN, -H, 0), (-RX, -IN, 3.0)), R.p_box((RX, -H, 0), (IN, -IN, 3.0)), R.p_box((IN, -H, 0), (H, -IN, 3.0))]
                  + ([R.p_box((-RX, -H, RH), (RX, -IN, 3.0))] if LINTEL else []), k)
    return p

def build():
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    root = bpy.data.objects.new("EngineOutline", None); bpy.context.scene.collection.objects.link(root)
    R.obj("Step0", step0_parts(), "eng0").parent = root
    for i in range(1, 4):
        w = W / 2.0 - i * SHRINK / 2.0
        R.obj("Step%d" % i, [R.p_box((-w, -w, i * STEP_H), (w, w, (i + 1) * STEP_H))], "eng%d" % i).parent = root
    # Intake rims, code order Grid.Dirs = N, E, S, W: on the ground just inside the face line (Half - 0.22, 0.3 deep, 0.05 high)
    for i, k in enumerate((2, 1, 0, 3)):                      # Dirs index -> rotk face
        c = -(H - 0.22)
        R.obj("Intake_%d" % i, rotk([R.p_box((-(W - 1) / 2, c - 0.15, 0), ((W - 1) / 2, c + 0.15, 0.05))], k), "rim").parent = root
    R.obj("Core", [R.p_cyl((0, 0, 8.82), (0, 0, 8.88), 2.8, 24)], "core").parent = root
    for i in range(6):
        a = (i + 0.5) / 6 * math.pi * 2
        bpy.ops.mesh.primitive_uv_sphere_add(segments=8, ring_count=6, radius=0.3, location=(math.sin(a) * 3.4, math.cos(a) * 3.4, 9.1))
        s = bpy.context.active_object; s.name = "Socket_%d" % i; s.data.name = s.name
        s.data.materials.append(R.mat("sock")); s.parent = root
        bpy.context.view_layer.update(); s.data.transform(s.matrix_basis); s.matrix_basis.identity(); s.parent = root
    col = R.obj("COL_Engine", collider_parts(), "eng0"); col.data.materials.clear(); col.parent = root; col.hide_render = True
    for nm, z in (("FireAt", 10.0), ("CoreLight", 12.0)):
        e = bpy.data.objects.new(nm, None); e.location = (0, 0, z); bpy.context.scene.collection.objects.link(e); e.parent = root
    for m in bpy.data.materials:
        for key, nm in MATN.items():
            if m.name in ("M_" + key, "PH_" + key): m.name = nm
    for o in bpy.data.objects:                                # world x/y -> 180 deg so Unity X/Z = world x/y
        if o.type == "MESH":
            for v in o.data.vertices: v.co.x, v.co.y = -v.co.x, -v.co.y
            o.data.update()
    return root

def tree(o):
    yield o
    for c in o.children: yield from tree(c)

if __name__ == "__main__":
    root = build()
    path = os.path.join(OUTDIR, "PH_EngineOutline_s0_%s.fbx" % VER)
    if os.path.exists(path): print("EXISTS, not overwriting:", path); sys.exit(0)
    bpy.ops.object.select_all(action="DESELECT")
    for o in tree(root): o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             bake_space_transform=False, object_types={"EMPTY", "MESH"}, use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE")
    print("EXPORTED", path)
    ms = [o for o in tree(root) if o.type == "MESH" and not o.name.startswith("COL_")]
    print("STATS verts %d tris %d nodes %d" % (sum(len(o.data.vertices) for o in ms),
          sum(sum(len(p.vertices) - 2 for p in o.data.polygons) for o in ms), len(list(tree(root)))))
    bpy.ops.wm.save_as_mainfile(filepath=os.path.join(SRC, "PH_EngineOutline_s0_%s.blend" % VER))
    # check: re-import with the Gasket and the LD's trays, print Unity-axis bounds, render
    for o in list(bpy.data.objects): bpy.data.objects.remove(o)
    for f in ("PH_EngineOutline_s0_%s.fbx" % VER, "PH_Gasket_s0_v04.fbx", "LD_Trays_Z2_s0.fbx"):
        if os.path.exists(os.path.join(OUTDIR, f)): bpy.ops.import_scene.fbx(filepath=os.path.join(OUTDIR, f), axis_forward="-Z", axis_up="Y")
    for o in bpy.data.objects:
        if o.type == "MESH" and (o.name.startswith(("Step", "Intake_", "COL_Engine", "Core", "Basin_inL", "Plate_out"))):
            ws = [o.matrix_world @ v.co for v in o.data.vertices]
            print("NODE %-14s unityX %7.2f..%7.2f unityZ %7.2f..%7.2f y %5.2f..%5.2f" % (o.name, min(-p.x for p in ws), max(-p.x for p in ws),
                  min(-p.y for p in ws), max(-p.y for p in ws), min(p.z for p in ws), max(p.z for p in ws)))
        if o.name.startswith("COL_"): o.hide_render = True
    P.workbench(bg=(0.62, 0.66, 0.72)); bpy.context.scene.display.shading.show_cavity = True
    R.obj("Ground", [R.p_box((-90, -90, -0.2), (90, 90, 0))], "fc_ground")
    FC.RD, FC.VER = RD, VER
    FC.shot("EO_iso", FC.iso_cam("C_eo", (0, 0, 3), 70))
    FC.shot("EO_recess_south", FC.iso_cam("C_rs", (0, 23.5, 1.5), 22))      # Blender +Y = Unity -Z (south)
    FC.shot("EO_recess_north_trays", FC.iso_cam("C_rn", (0, -23.5, 1.5), 22, yaw=225))
