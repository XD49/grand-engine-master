# GM mockup: where the cylinders go in grey box v07c, the play camera, the F glide and the x-ray cut.
# Mockup only (proxy cylinders, never exported to the game).
# Run: blender -b --python tools/blender/gm_cylinder_camera_mockup.py -- <out_dir>
# Frame after FBX import: south face at Blender +Y (r = y), a (east +) = -x, h = z. Face line y 23.5.
import bpy, bmesh, math, sys, os
from mathutils import Vector, Matrix, Euler

ROOT = "D:/Game Dev/Dopamine Factory"
OUT = sys.argv[sys.argv.index("--") + 1] if "--" in sys.argv else ROOT + "/reports/board/img"
os.makedirs(OUT, exist_ok=True)
TAG = "GM - Cyl cam"

# ---------- numbers (face terms; r = 23.5 + o) ----------
CRANK_H = 4.5                       # v07c flywheel centre height (locked)
CYL_R = [4.5, 7.5, 10.5, 13.5]      # cylinder 1 (inner) .. 4 (outer): o -19, -16, -13, -10
BORE = 1.8; STROKE = 2.7; ROD = 4.8; THROW = STROKE / 2
BLOCK_HALF = 2.1; BLOCK_R0 = 3.4; BLOCK_R1 = 14.9; BLOCK_Z0 = 0.45; BLOCK_Z1 = 13.05
LINER_Z0, LINER_Z1 = 7.3, 12.0
PLAYER = Vector((-0.25, 23.1, 3.9))       # a +0.25, o -0.4, deck top
CAM_3P = Vector((-0.25, 26.9, 6.4)); AIM_3P = Vector((-0.25, 17.0, 5.2))
CAM_F = Vector((8.5, 25.0, 8.2)); AIM_F = Vector((0.0, 12.5, 7.0))
CAM_CODE = Vector((14.95, 22.93, 3.32)); FWD_CODE = Vector((-0.882, -0.383, 0.275))

bpy.ops.wm.read_factory_settings(use_empty=True)
sc = bpy.context.scene

def mat(name, rgb, a=1.0):
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    m.diffuse_color = (*rgb, a)
    return m

M = {
    'stone': mat("gm_stone", (0.55, 0.53, 0.50)), 'block': mat("gm_block", (0.30, 0.33, 0.38)),
    'liner': mat("gm_liner", (0.08, 0.08, 0.09)), 'piston': mat("gm_piston", (0.80, 0.78, 0.70)),
    'rod': mat("gm_rod", (0.62, 0.62, 0.66)), 'crank': mat("gm_crank", (0.85, 0.65, 0.20)),
    'cut': mat("gm_cut", (1.0, 0.45, 0.08)), 'fire': mat("gm_fire", (1.0, 0.85, 0.2)),
    'player': mat("gm_player", (0.15, 0.55, 0.95)), 'lectern': mat("gm_lectern", (0.75, 0.55, 0.22)),
    'cam': mat("gm_cam", (0.95, 0.15, 0.55)), 'bad': mat("gm_bad", (0.9, 0.1, 0.1)),
    'path': mat("gm_path", (0.95, 0.15, 0.55)), 'txt': mat("gm_txt", (0.05, 0.05, 0.05)),
    'txtw': mat("gm_txtw", (1, 1, 1)), 'cyl_top': mat("gm_cyltop", (1.0, 0.45, 0.08)),
    'ground': mat("gm_ground", (0.82, 0.84, 0.86)),
}

def imp(path):
    before = set(bpy.data.objects)
    bpy.ops.import_scene.fbx(filepath=path)
    new = [o for o in bpy.data.objects if o not in before]
    for o in new:
        for s in getattr(o, 'material_slots', []):
            m = s.material
            if m and m.use_nodes:
                b = m.node_tree.nodes.get("Principled BSDF")
                if b: m.diffuse_color = tuple(b.inputs["Base Color"].default_value)
    return new

outline = imp(ROOT + "/GrandEngine/Assets/_Game/Art/Layout/PH_EngineOutline_s0_v12.fbx")
gb = imp(ROOT + "/ArtSource/Environment/EngineGreyBox/LD_EngineGB_s0_row73_v07c.fbx")
for o in outline + gb:
    if o.name.startswith("COL_"): o.hide_render = True; o.hide_viewport = True
steps = [bpy.data.objects[n] for n in ("Step0", "Step1", "Step2", "Step3")]
for i, s in enumerate(steps):
    s.data.materials.clear(); g = 0.66 - 0.06 * i
    s.data.materials.append(mat(f"gm_step{i}", (g, g * 0.97, g * 0.92)))

# the v07c south module mirrored to the other 3 faces (looks only)
gb_mesh = [o for o in gb if o.type == 'MESH' and not o.name.startswith("COL_")]
for k in (1, 2, 3):
    R = Matrix.Rotation(math.radians(90 * k), 4, 'Z')
    for o in gb_mesh:
        c = o.copy(); c.data = o.data; c.parent = None
        c.matrix_world = R @ o.matrix_world
        sc.collection.objects.link(c)

def box(name, x0, x1, y0, y1, z0, z1, m):
    me = bpy.data.meshes.new(name); bm = bmesh.new()
    bmesh.ops.create_cube(bm, size=1.0); bm.to_mesh(me); bm.free()
    o = bpy.data.objects.new(name, me); sc.collection.objects.link(o)
    o.location = ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2); o.scale = (x1 - x0, y1 - y0, z1 - z0)
    me.materials.append(m); bpy.context.view_layer.update()
    o.data.transform(Matrix.Diagonal((*o.scale, 1))); o.scale = (1, 1, 1)
    return o

def cyl(name, p0, p1, r, m, verts=24):
    p0, p1 = Vector(p0), Vector(p1); d = p1 - p0
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=r, depth=d.length, location=(p0 + p1) / 2)
    o = bpy.context.active_object; o.name = name
    o.rotation_euler = d.to_track_quat('Z', 'Y').to_euler()
    o.data.materials.append(m); return o

def boolean(target, cutter, op='DIFFERENCE', transfer=False):
    md = target.modifiers.new("b_" + cutter.name, 'BOOLEAN'); md.object = cutter; md.operation = op
    md.solver = 'EXACT'
    if transfer:
        try: md.material_mode = 'TRANSFER'
        except Exception: pass
    return md

def hide(o): o.hide_render = True; o.hide_viewport = True

# ---------- one arm (south), then copies ----------
arm = []
blk = box("Block_S", -BLOCK_HALF, BLOCK_HALF, BLOCK_R0, BLOCK_R1, BLOCK_Z0, LINER_Z0, M['block'])      # crankcase
jac = box("Jacket_S", -1.3, 1.3, BLOCK_R0 + 0.3, BLOCK_R1 - 0.3, LINER_Z0 - 0.01, 12.0, M['block'])      # cylinder jacket
hed = box("Head_S", -1.45, 1.45, BLOCK_R0 + 0.15, BLOCK_R1 - 0.15, 12.0, BLOCK_Z1, mat("gm_head", (0.22, 0.24, 0.28)))
cav = box("cav_case", -1.5, 1.5, BLOCK_R0 + 0.3, BLOCK_R1 - 0.3, 2.4, LINER_Z0 + 0.05, M['liner']); hide(cav)
boolean(blk, cav)
for i, r in enumerate(CYL_R):
    bc = cyl(f"cav_bore_{i+1}", (0, r, LINER_Z0 - 0.1), (0, r, LINER_Z1), BORE / 2, M['liner']); hide(bc)
    boolean(jac, bc)
    cyl(f"Liner_{i+1}", (0, r, LINER_Z0), (0, r, LINER_Z1), BORE / 2 + 0.02, M['liner'])
arm += [blk, jac, hed]
# the liners are thin shells: make them hollow so the cut shows the piston
for i in range(4):
    L = bpy.data.objects[f"Liner_{i+1}"]
    sol = L.modifiers.new("shell", 'SOLIDIFY'); sol.thickness = 0.06
    arm.append(L)
crank = cyl("Crank_S", (0, BLOCK_R0 - 0.2, CRANK_H), (0, 15.5, CRANK_H), 0.35, M['crank']); arm.append(crank)
pul = cyl("Pulley_S", (0, 3.0, CRANK_H), (0, 3.4, CRANK_H), 0.9, M['crank']); arm.append(pul)
# crank phase: 1 and 4 at top (1 firing), 2 and 3 at bottom
for i, r in enumerate(CYL_R):
    up = i in (0, 3)
    pin = Vector((0, r, CRANK_H + (THROW if up else -THROW)))
    wrist = Vector((0, r, pin.z + ROD))
    web = box(f"Web_{i+1}", -0.15, 0.15, r - 0.55, r + 0.55, min(pin.z, CRANK_H) - 0.3, max(pin.z, CRANK_H) + 0.3, M['crank'])
    rod = cyl(f"Rod_{i+1}", pin, wrist, 0.16, M['rod'])
    pis = cyl(f"Piston_{i+1}", (0, r, wrist.z - 0.45), (0, r, wrist.z + 1.05), BORE / 2 - 0.05, M['piston'])
    arm += [web, rod, pis]
    if i == 0:
        f = cyl("Fire_1", (0, r, wrist.z + 1.1), (0, r, LINER_Z1 - 0.05), BORE / 2 - 0.1, M['fire']); arm.append(f)
# exhaust header bundle to the SE corner tower side (a +, away from the F camera)
for i, r in enumerate(CYL_R):
    arm.append(cyl(f"Header_{i+1}", (-BLOCK_HALF, r, 12.3), (-BLOCK_HALF - 1.6, r - 0.4 * i, 12.3 - 0.3 * i), 0.3, M['block'], 12))
# temple channel: the steps lose the block's volume (the ridge stands out of the steps)
chan = []
for k in range(4):
    c = box(f"chan_{k}", -BLOCK_HALF, BLOCK_HALF, BLOCK_R0, BLOCK_R1, BLOCK_Z0, BLOCK_Z1 + 1, M['liner'])
    c.matrix_world = Matrix.Rotation(math.radians(90 * k), 4, 'Z') @ c.matrix_world; hide(c); chan.append(c)
for s in steps[1:]:
    for c in chan: boolean(s, c)

# copies of the arm on E, N, W (no cut)
for k in (1, 2, 3):
    R = Matrix.Rotation(math.radians(90 * k), 4, 'Z')
    for o in arm:
        c = o.copy(); c.data = o.data.copy() if o.type == 'MESH' else o.data
        sc.collection.objects.link(c); c.matrix_world = R @ o.matrix_world
        for md in list(c.modifiers):
            if md.type == 'BOOLEAN' and md.object and md.object.name.startswith("cav_"):
                pass  # keep cavities (hidden inside the solid block)

# x-ray cutter: the camera-side half (a < 0 = Blender x > 0) of the south arm's corridor
xr = box("XrayCutter", 0.0, 10.0, BLOCK_R0 - 0.05, 15.45, 2.2, 16.0, M['cut']); hide(xr)
xray_mods = []
for o in [blk, jac, hed] + steps[1:] + [bpy.data.objects[f"Liner_{i+1}"] for i in range(4)]:
    md = boolean(o, xr, transfer=True); md.show_render = md.show_viewport = False; xray_mods.append(md)
# outline Core/sockets kept as is

# ---------- player, lectern, ground ----------
box("Ground", -80, 80, -80, 80, -0.02, 0.0, M['ground'])
pl = cyl("Player", PLAYER, PLAYER + Vector((0, 0, 1.8)), 0.35, M['player'])
box("Player_face", -0.4, -0.1, PLAYER.y - 0.36, PLAYER.y - 0.3, 5.3, 5.5, M['txt'])  # facing in (-y)
lec = box("Lectern", -0.58, 0.58, 21.7, 22.4, 3.9, 4.75, M['lectern'])
dial = cyl("Dial", (0, 22.45, 4.55), (0, 22.5, 4.55), 0.33, M['txtw'])
lev = cyl("Lever", (-0.74, 21.95, 3.9), (-0.74, 22.6, 5.3), 0.05, M['lectern'])

# ---------- cameras as markers + glide path ----------
def cam_marker(name, pos, aim, m, size=1.0):
    d = (Vector(aim) - Vector(pos)).normalized()
    o = cyl(name, pos, Vector(pos) + d * 1.4 * size, 0.55 * size, m, 4)
    me = o.data; bm = bmesh.new(); bm.from_mesh(me)
    for v in bm.verts:
        if v.co.z < 0: v.co.x *= 0.15; v.co.y *= 0.15
    bm.to_mesh(me); bm.free(); return o

markers = [cam_marker("M_cam3p", CAM_3P, AIM_3P, M['player']), cam_marker("M_camF", CAM_F, AIM_F, M['cam']),
           cam_marker("M_camCode", CAM_CODE, CAM_CODE + FWD_CODE, M['bad'])]
def glide(name, a, b, rise, m):
    pts = []
    for t in [i / 24 for i in range(25)]:
        s = t * t * (3 - 2 * t)
        pts.append(a.lerp(b, s) + Vector((0, 0, rise * math.sin(math.pi * t))))
    cu = bpy.data.curves.new(name, 'CURVE'); cu.dimensions = '3D'; cu.bevel_depth = 0.12
    sp = cu.splines.new('POLY'); sp.points.add(len(pts) - 1)
    for i, p in enumerate(pts): sp.points[i].co = (*p, 1)
    gl = bpy.data.objects.new(name, cu); sc.collection.objects.link(gl); cu.materials.append(m)
    markers.append(gl)

# v1 (director 2026-12-02): F = REV view (between B2 and a side section), then B2 for the ship + beam
V1 = os.environ.get("GM_V1") == "1"
CAM_R1 = Vector((17.0, 11.0, 9.6)); AIM_R1 = Vector((0.0, 9.6, 7.6))    # near section, ~5 deg off the cut normal
CAM_R2 = Vector((14.0, 19.5, 9.4)); AIM_R2 = Vector((0.0, 10.0, 7.6))   # halfway, ~34 deg off
AIM_B2_BEAM = Vector((0.0, 8.0, 12.0))
if V1:
    M['rev'] = mat("gm_rev", (0.10, 0.65, 0.35))
    markers += [cam_marker("M_camR1", CAM_R1, AIM_R1, M['rev']), cam_marker("M_camR2", CAM_R2, AIM_R2, M['rev'], 0.7)]
    glide("GlideIn", CAM_3P, CAM_R1, 2.0, M['path'])
    glide("GlideShip", CAM_R1, CAM_F, 1.0, M['rev'])
    beam = cyl("Beam", (0, 0, 9.0), (0, 0, 90.0), 2.0, M['fire'], 32); beam.hide_render = True
else:
    glide("GlidePath", CAM_3P, CAM_F, 1.4, M['path'])

sec = box("SectionCutter", 0.0, 60.0, -3.0, 40.0, -3.0, 30.0, M['cut']); hide(sec)
sec_mods = []
SEC_KEEP = set([blk, jac, hed] + steps + [bpy.data.objects[f"Liner_{i+1}"] for i in range(4)])
for o in SEC_KEEP:
    md = boolean(o, sec, transfer=True); md.show_render = md.show_viewport = False; sec_mods.append(md)

def show_markers(on):
    for o in markers: o.hide_render = not on

# ---------- labels ----------
labels = []
def text(body, loc, rot, size, m=M['txt'], group=None, align='LEFT'):
    cu = bpy.data.curves.new("t", 'FONT'); cu.body = body; cu.size = size; cu.align_x = align
    o = bpy.data.objects.new("T_" + body[:12], cu); sc.collection.objects.link(o)
    o.location = loc; o.rotation_euler = rot; cu.materials.append(m)
    if group is not None: group.append(o)
    return o

TOP, SIDE, ISO = [], [], []
flat = (0, 0, math.pi)  # read with south (face) at the bottom of the picture
for i, r in enumerate(CYL_R):
    text(f"cyl {i+1}\no {r-23.5:.0f}", (-2.4, r + 0.5, 20), flat, 0.7, group=TOP)
text("flywheel o -7.5 (r 16)", (3.8, 16.5, 20), flat, 0.7, group=TOP)
text("Casting Wheel o -4.2", (-1.0, 19.0, 20), flat, 0.6, group=TOP, align='RIGHT')
text("deck + lectern + lever", (2.2, 22.0, 20), flat, 0.6, group=TOP)
text("P2 bar shelf", (4.6, 24.8, 20), flat, 0.6, group=TOP)
text("stair", (8.6, 22.6, 20), flat, 0.6, group=TOP); text("stair", (-8.4, 22.6, 20), flat, 0.6, group=TOP, align='RIGHT')
text("fuel|ore tray", (14.8, 25.8, 20), flat, 0.6, group=TOP); text("fuel|ore tray", (-10.2, 25.8, 20), flat, 0.6, group=TOP)
text("F end cam", (CAM_F.x + 0.8, CAM_F.y + 1.2, 20), flat, 0.7, M['cam'], TOP)
text("3rd-person cam", (CAM_3P.x + 0.8, CAM_3P.y + 1.2, 20), flat, 0.7, M['player'], TOP)
text("code F cam (R15 x1.516)\nclash", (CAM_CODE.x + 0.8, CAM_CODE.y + 1.0, 20), flat, 0.6, M['bad'], TOP)
text("x-ray cut: this half\nof the arm corridor", (9.0, 9.0, 20), flat, 0.7, M['cut'], TOP)
text("Core + sockets", (-3.2, 2.0, 20), flat, 0.6, group=TOP, align='RIGHT')
text("face line o 0", (-15.5, 23.0, 20), flat, 0.6, group=TOP, align='RIGHT')

side_rot = (math.pi / 2, 0, math.pi / 2)  # readable from +x looking -x
X = 12.0
for i, r in enumerate(CYL_R):
    text(f"{i+1}", (X, r - 0.25, 12.4), side_rot, 0.8, group=SIDE)
text("pistons (1-3-4-2), swept h 7.5-11.7", (X, 3.0, 15.2), side_rot, 0.7, group=SIDE)
text("crank h 4.5", (X, 3.6, 3.3), side_rot, 0.6, group=SIDE)
text("flywheel", (X, 15.0, 8.4), side_rot, 0.6, group=SIDE)
text("Casting\nWheel", (X, 17.6, 0.6), side_rot, 0.5, group=SIDE)
text("deck 3.9", (X, 21.0, 2.7), side_rot, 0.5, group=SIDE)
text("Master", (X, 22.6, 6.0), side_rot, 0.5, M['player'], SIDE)
text("F end cam", (X, 25.2, 9.3), side_rot, 0.6, M['cam'], SIDE)
text("3rd person", (X, 26.0, 5.1), side_rot, 0.5, M['player'], SIDE)
text("code F cam h 3.3", (X, 23.6, 2.3), side_rot, 0.5, M['bad'], SIDE)
text("orange = cut faces (section)", (X, 16.5, 14.0), side_rot, 0.6, M['cut'], SIDE)
text("steps: 2.2 / 4.4 / 6.6 / 8.8", (X, 16.5, 12.8), side_rot, 0.5, group=SIDE)

def only(groups_on):
    for g in (TOP, SIDE, ISO):
        for o in g: o.hide_render = g not in groups_on

# ---------- render setup ----------
sc.render.engine = 'BLENDER_WORKBENCH'
sh = sc.display.shading
sh.light = 'STUDIO'; sh.color_type = 'MATERIAL'; sh.show_cavity = True; sh.cavity_type = 'WORLD'
sh.show_shadows = True; sh.shadow_intensity = 0.35; sh.show_object_outline = True
sh.background_type = 'VIEWPORT'; sh.background_color = (0.93, 0.94, 0.95)
sc.render.film_transparent = False
wd = bpy.data.worlds.new("W"); wd.color = (0.80, 0.84, 0.88); sc.world = wd
sc.render.resolution_x, sc.render.resolution_y = 1400, 900
sc.view_settings.view_transform = 'Standard'

def camera(name, pos, aim=None, ortho=None, lens=None, rot=None):
    cd = bpy.data.cameras.new(name)
    o = bpy.data.objects.new(name, cd); sc.collection.objects.link(o); o.location = pos
    if aim is not None: o.rotation_euler = (Vector(aim) - Vector(pos)).to_track_quat('-Z', 'Y').to_euler()
    if rot is not None: o.rotation_euler = rot
    if ortho: cd.type = 'ORTHO'; cd.ortho_scale = ortho
    if lens: cd.lens = lens; cd.sensor_width = 36; cd.sensor_fit = 'HORIZONTAL'
    cd.clip_end = 1000; cd.clip_start = 0.05
    return o

def bbmin_x(o):
    return min((o.matrix_world @ Vector(c)).x for c in o.bound_box)

def render(cam, fname, xray=False, mk=True, groups=(), section=False):
    for md in xray_mods: md.show_render = xray and not section
    for md in sec_mods: md.show_render = section
    show_markers(mk); only(groups)
    hidden = []
    if section:  # true section at a = 0: drop everything wholly on the camera side
        for o in sc.objects:
            if o.type in ('MESH', 'CURVE') and not o.hide_render and o not in SEC_KEEP and o.name != "Ground" \
               and not o.name.startswith(("M_cam", "T_", "Glide")) and bbmin_x(o) > 0.2:
                o.hide_render = True; hidden.append(o)
    sc.camera = cam; sc.render.filepath = os.path.join(OUT, fname)
    bpy.ops.render.render(write_still=True); print("WROTE", sc.render.filepath)
    for o in hidden: o.hide_render = False

c_top = camera("C_top", (0, 14.3, 60), rot=(0, 0, math.pi), ortho=44)
c_side = camera("C_side", (60, 13.5, 7.5), rot=(math.pi / 2, 0, math.pi / 2), ortho=32)
iso_dir = Vector((1, 1, 0)).normalized() * math.cos(math.radians(35)) + Vector((0, 0, math.sin(math.radians(35))))
c_iso = camera("C_iso", Vector((0, 8, 4)) + iso_dir * 150, aim=(0, 8, 4), ortho=62)
c_3p = camera("C_3p", CAM_3P, aim=AIM_3P, lens=24)
c_f = camera("C_F", CAM_F, aim=AIM_F, lens=14)
c_code = camera("C_code", CAM_CODE, aim=CAM_CODE + FWD_CODE, lens=14)

def caption(cam, body):
    cd = cam.data
    hw = cd.ortho_scale / 2 if cd.type == 'ORTHO' else 18.0 / cd.lens
    hh = hw * sc.render.resolution_y / sc.render.resolution_x + cd.shift_y * 2 * hw  # top edge, with lens shift
    t = text(body, (0, 0, 0), (0, 0, 0), hw * 0.055)
    t.parent = cam; t.location = (-hw * 0.96, hh - (hw * sc.render.resolution_y / sc.render.resolution_x) * 0.14, -1.0); t.rotation_euler = (0, 0, 0)
    lines = body.count("\n") + 1
    pl = box("cap_bg_" + cam.name, -hw, -hw * 0.96 + hw * 0.035 * max(len(l) for l in body.split("\n")),
             t.location.y - hw * 0.055 * (lines - 0.3), hh, -1.01, -1.005, M['txtw'])
    pl.parent = cam
    t.data.materials.clear(); t.data.materials.append(M['txt'])
    return t

caption(c_top, "A  TOP: south face, cylinders in v07c (centre up, face down)")
caption(c_side, "B  SIDE SECTION at a = 0 (looking east): heights + cameras")
caption(c_iso, "C  FACTORY ISO (35 deg): the four rows read as a plus crest")
caption(c_3p, "D  3RD PERSON on the deck: before F (no x-ray)")
caption(c_f, "E  F END FRAMING (proposed B2) + x-ray on")
caption(c_code, "F  TODAY'S CODE F CAMERA (R15 pose x1.516): clash")

P = TAG + " "
render(c_top, P + "1 top.png", xray=False, groups=(TOP,))
render(c_side, P + "2 side section.png", groups=(SIDE,), section=True)
render(c_iso, P + "3 iso factory view.png", xray=False, mk=False)
render(c_3p, P + "4 third person on deck.png", xray=False, mk=False)
render(c_f, P + "5 F end framing xray.png", xray=True, mk=False)
render(c_f, P + "5b F end framing no xray.png", xray=False, mk=False)
render(c_code, P + "6 code F cam today.png", xray=True, mk=False)
# one sheet: 2 columns x 3 rows
import numpy as np
names = ["1 top", "2 side section", "3 iso factory view", "4 third person on deck", "5 F end framing xray", "6 code F cam today"]
W, H, G = 1400, 900, 16
sheet = np.ones((3 * H + 4 * G, 2 * W + 3 * G, 4), dtype=np.float32) * np.array([0.15, 0.16, 0.18, 1.0], dtype=np.float32)
for i, n in enumerate(names):
    img = bpy.data.images.load(os.path.join(OUT, P + n + ".png"))
    px = np.array(img.pixels[:], dtype=np.float32).reshape(H, W, 4)
    row, col = i // 2, i % 2
    y0 = sheet.shape[0] - (G + (row + 1) * (H + G)) + G  # numpy rows run bottom-up like Blender pixels
    x0 = G + col * (W + G)
    sheet[y0:y0 + H, x0:x0 + W] = px
out = bpy.data.images.new("sheet", sheet.shape[1], sheet.shape[0], alpha=True)
out.pixels = sheet.ravel(); out.filepath_raw = os.path.join(OUT, TAG + " SHEET.png"); out.file_format = 'PNG'; out.save()
print("WROTE", out.filepath_raw)

def make_sheet(panels, fname, cols=2):
    rows = (len(panels) + cols - 1) // cols
    sh_ = np.ones((rows * H + (rows + 1) * G, cols * W + (cols + 1) * G, 4), dtype=np.float32) * np.array([0.15, 0.16, 0.18, 1.0], dtype=np.float32)
    for i, n in enumerate(panels):
        img = bpy.data.images.load(os.path.join(OUT, P + n + ".png"))
        px = np.array(img.pixels[:], dtype=np.float32).reshape(H, W, 4)
        row, col = i // cols, i % cols
        y0 = sh_.shape[0] - (row + 1) * (H + G); x0 = G + col * (W + G)
        sh_[y0:y0 + H, x0:x0 + W] = px
    o = bpy.data.images.new(fname, sh_.shape[1], sh_.shape[0], alpha=True)
    o.pixels = sh_.ravel(); o.filepath_raw = os.path.join(OUT, fname); o.file_format = 'PNG'; o.save()
    print("WROTE", o.filepath_raw)

if V1:
    text("REV cam R1 (pick)", (CAM_R1.x + 0.8, CAM_R1.y + 1.0, 20), flat, 0.7, M['rev'], TOP)
    text("REV cam R2", (CAM_R2.x + 0.8, CAM_R2.y + 1.0, 20), flat, 0.6, M['rev'], TOP)
    text("B2 = ship/beam cam", (CAM_F.x - 1.0, CAM_F.y - 1.6, 20), flat, 0.6, M['cam'], TOP)
    for o in list(sc.objects):  # re-caption the v1 panels
        if o.name.startswith("cap_bg_C_top"): o.hide_render = True
    for o in [o for o in sc.objects if o.parent == c_top and o.type == 'FONT']: o.hide_render = True
    c_top.location = (2.0, 14.3, 60)
    caption(c_top, "G  TOP v1: F glide in (pink) to REV, ship glide (green) to B2")
    c_r1 = camera("C_R1", CAM_R1, aim=AIM_R1, lens=24)
    c_r2 = camera("C_R2", CAM_R2, aim=AIM_R2, lens=20)
    c_b2 = camera("C_B2beam", CAM_F, aim=AIM_B2_BEAM, lens=14)
    caption(c_r1, "H  REV view R1 (pick): near section, 24 mm, x-ray on")
    caption(c_r2, "I  REV view R2: halfway to B2, 20 mm, x-ray on")
    caption(c_b2, "J  SHIP: B2 after the lever pull, tilted up for the beam")
    render(c_top, P + "v1 7 top glide.png", groups=(TOP,))
    render(c_r1, P + "v1 8 REV R1.png", xray=True, mk=False)
    render(c_r2, P + "v1 9 REV R2.png", xray=True, mk=False)
    bpy.data.objects["Beam"].hide_render = False
    for o in sc.objects:
        if o.parent == c_f: o.hide_render = True  # c_b2 shares c_f's spot: drop panel E's caption
    for i in (2, 3, 4):
        r = CYL_R[i - 1]
        cyl(f"Fire_{i}", (0, r, 11.8), (0, r, LINER_Z1 - 0.05), BORE / 2 - 0.1, M['fire'])
    render(c_b2, P + "v1 10 SHIP B2 beam.png", xray=True, mk=False)
    make_sheet(["v1 7 top glide", "v1 8 REV R1", "v1 9 REV R2", "v1 10 SHIP B2 beam"], TAG + " SHEET v1.png")

if V1 and os.environ.get("GM_V2") == "1":
    # v2 (director 2026-12-02): R1 square to the cut, lower + closer, wider lens, the Master at the far right
    CAM_V2 = Vector((float(os.environ.get("V2X", 9.5)), float(os.environ.get("V2Y", 13.8)), float(os.environ.get("V2Z", 5.0))))
    PITCH = math.radians(float(os.environ.get("V2P", 5.0))); SHIFT = float(os.environ.get("V2S", 0.08)); LENS = float(os.environ.get("V2L", 12.0))
    bpy.data.objects["Beam"].hide_render = True
    for n in ("M_camR1", "M_camR2", "GlideIn", "GlideShip"):
        o = bpy.data.objects[n]; o.hide_render = True; markers.remove(o)
    for o in TOP:
        if o.data.body.startswith("REV cam"): o.hide_render = True; o.data.body = ""
    fwd = Vector((-math.cos(PITCH), 0, math.sin(PITCH)))
    markers += [cam_marker("M_camV2", CAM_V2, CAM_V2 + fwd, M['rev'])]
    glide("GlideInV2", CAM_3P, CAM_V2, 2.0, M['path'])
    glide("GlideShipV2", CAM_V2, CAM_F, 1.0, M['rev'])
    text("REV cam v2 (final)", (CAM_V2.x + 0.8, CAM_V2.y + 1.0, 20), flat, 0.7, M['rev'], TOP)
    for o in [o for o in sc.objects if o.parent == c_top]: o.hide_render = True
    caption(c_top, "K  TOP v2: glide in (pink) to REV v2, ship glide (green) to B2")
    cv = camera("C_V2", CAM_V2, rot=(math.pi / 2 + PITCH, 0, math.pi / 2), lens=LENS)
    cv.data.shift_y = SHIFT
    caption(cv, f"L  REV v2 (final): square to the cut, {LENS:.0f} mm, pitch +{math.degrees(PITCH):.0f} deg, shift {SHIFT}")
    for o in sc.objects:  # rev, not ship: only cylinder 1 firing
        if o.name.startswith("Fire_") and o.name != "Fire_1": o.hide_render = True
    render(c_top, P + "v2 11 top.png", groups=(TOP,))
    render(cv, P + "v2 12 REV hero.png", xray=True, mk=False)
bpy.ops.wm.save_as_mainfile(filepath=os.path.join(OUT, "_gm_cyl_cam_mockup.blend"))
