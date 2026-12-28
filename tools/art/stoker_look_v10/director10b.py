# MOB-BOARD-1 v02 (Lead's fixes): textured v11c shots for the director's page, v11c day light + albedo B (same as look11c.py).
# Dark sooted socket; open ember basket (cage + embers + two sticks) on the back of the drum; lifted drum set on the snow;
# feed stick re-aimed into the basket; plain log under the sit pose; every shot auto-framed so the subject fills ~80 % of the height.
# usage: blender -b stoker_G_v11c_tex1024_rig.blend --python director10b.py -- <outdir>
import bpy, bmesh, math, sys, os, random
from mathutils import Vector, Quaternion, Matrix
from bpy_extras.object_utils import world_to_camera_view
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; OB = bpy.data.objects; random.seed(7)
TEX = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/Stoker/G/tex_v11c"
def upd(): bpy.context.view_layer.update()
sc.frame_set(1); upd()
# ---- v11c look: albedo B, AgX, raytracing, same overcast day
im = bpy.data.images.load(f"{TEX}/stoker_v11c_albedoB_1024.png", check_existing=True); im.colorspace_settings.name = "sRGB"
for m in bpy.data.materials:
    if m.name.startswith("m11c_atlas") and m.use_nodes and "T_albedo" in m.node_tree.nodes: m.node_tree.nodes["T_albedo"].image = im
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
for o in list(OB):
    if o.type in ("LIGHT", "CAMERA"): OB.remove(o)
def emat(n, c, r=0.8, e=None, es=0.0, metal=0.0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r; b.inputs["Metallic"].default_value = metal
    if e: b.inputs["Emission Color"].default_value = (*e, 1); b.inputs["Emission Strength"].default_value = es
    return m
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; BG = w.node_tree.nodes["Background"]
BG.inputs[0].default_value = (0.56, 0.59, 0.64, 1); BG.inputs[1].default_value = 1.0
bpy.ops.mesh.primitive_plane_add(size=120, location=(0, 0, 0)); gp = bpy.context.object; gp.name = "snow"; gp.data.materials.append(emat("snow", (0.62, 0.64, 0.68), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); su = OB.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(52), 0, math.radians(30)); sd.energy = 2.2; sd.color = (1.0, 0.98, 0.95)
cd = bpy.data.cameras.new("cam"); cam = OB.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def wv(objs):
    dg = bpy.context.evaluated_depsgraph_get(); P = []
    for o in objs:
        e = o.evaluated_get(dg); me = e.to_mesh(); P += [o.matrix_world @ v.co for v in me.vertices]; e.to_mesh_clear()
    return P
def shot(name, loc, tgt, pts, res=(1000, 1200), fill=0.8):
    sc.render.resolution_x, sc.render.resolution_y = res; rx, ry = res
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = 50; cd.shift_x = cd.shift_y = 0; upd()
    for _ in range(4):
        V = [world_to_camera_view(sc, cam, p) for p in pts]
        x0, x1 = min(v.x for v in V), max(v.x for v in V); y0, y1 = min(v.y for v in V), max(v.y for v in V)
        k = min(fill / (y1 - y0), 0.92 / (x1 - x0)); cd.lens *= k
        big = max(rx, ry); cd.shift_x += ((x0 + x1) / 2 - 0.5) * k * rx / big; cd.shift_y += ((y0 + y1) / 2 - 0.5) * k * ry / big; upd()
    sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True); print("SHOT", name, round(cd.lens, 1))
ROB = [o for o in OB if o.type == "MESH" and not o.hide_render and o.name != "snow"]
# ---- dark sooted socket (the chest firebox face no longer glows)
fb = bpy.data.materials["m11c_atlas_m6firebox"]; b = fb.node_tree.nodes["Principled BSDF"]; b.inputs["Emission Strength"].default_value = 0.0
for k in ("Base Color", "Roughness", "Metallic", "Normal"):
    for l in list(b.inputs[k].links): fb.node_tree.links.remove(l)
b.inputs["Metallic"].default_value = 0.0
b.inputs["Base Color"].default_value = (0.018, 0.016, 0.015, 1); b.inputs["Roughness"].default_value = 0.95
# sooted liner over the pocket walls (the shell texture is glossy there): open tube + back disc, chest socket r 0.102, y -0.108..-0.044 (world)
bpy.ops.mesh.primitive_cylinder_add(vertices=24, radius=0.098, depth=0.07, end_fill_type="NOTHING", location=(0, -0.078, 0.71), rotation=(math.radians(90), 0, 0))
lin = bpy.context.object; lin.data.materials.append(emat("soot_liner", (0.016, 0.014, 0.013), 0.97)); lin.parent = OB["torso"]; lin.matrix_parent_inverse = OB["torso"].matrix_world.inverted()
bpy.ops.mesh.primitive_circle_add(vertices=24, radius=0.099, fill_type="NGON", location=(0, -0.046, 0.71), rotation=(math.radians(90), 0, 0))
ld = bpy.context.object; ld.data.materials.append(lin.data.materials[0]); ld.parent = OB["torso"]; ld.matrix_parent_inverse = OB["torso"].matrix_world.inverted()
# ---- drum: drop the solid dark dome + single ember, build an open cage basket with embers and two sticks (drum-local, opening toward +Y)
D = OB["core_drum"]; me = D.data; bm = bmesh.new(); bm.from_mesh(me)
cut = {i for i, m in enumerate(me.materials) if m.name.startswith(("c6dark", "c6emb"))}
bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.material_index in cut], context="FACES"); bmesh.ops.delete(bm, geom=[v for v in bm.verts if not v.link_faces], context="VERTS")
bm.to_mesh(me); bm.free()
CX, Y0, Y1, R = -0.124, -0.022, 0.10, 0.082
iron = emat("basket_iron", (0.035, 0.033, 0.032), 0.7, metal=0.6); soot = emat("basket_soot", (0.015, 0.013, 0.012), 0.95)
hot = emat("ember_hot", (0.2, 0.05, 0.01), 0.6, (1.0, 0.20, 0.02), 1.0); warm = emat("ember_warm", (0.12, 0.03, 0.01), 0.7, (0.9, 0.10, 0.01), 0.45)
char = emat("char", (0.025, 0.022, 0.02), 0.9); wood = emat("wood_charred", (0.16, 0.10, 0.06), 0.85)
BK = []
def add(o, mat): o.data.materials.clear(); o.data.materials.append(mat); o.parent = D; o.matrix_parent_inverse = Matrix(); BK.append(o); return o
def cyl(r, depth, loc, rot, mat, v=8):
    bpy.ops.mesh.primitive_cylinder_add(vertices=v, radius=r, depth=depth); o = bpy.context.object; o.location = loc; o.rotation_euler = rot; return add(o, mat)
cyl(R * 0.98, 0.006, (CX, Y0, 0), (math.radians(90), 0, 0), soot, 24)                       # sooted back plate behind the grille
for i in range(12):                                                                               # cage bars along the drum axis
    a = 2 * math.pi * i / 12; cyl(0.0045, Y1 - Y0, (CX + R * math.cos(a), (Y0 + Y1) / 2, R * math.sin(a)), (math.radians(90), 0, 0), iron, 6)
for y in (Y0 + 0.01, (Y0 + Y1) / 2, Y1):                                                          # three hoops
    bpy.ops.mesh.primitive_torus_add(major_radius=R, minor_radius=0.005, major_segments=24, minor_segments=6); o = bpy.context.object
    o.location = (CX, y, 0); o.rotation_euler = (math.radians(90), 0, 0); add(o, iron)
for i in range(22):                                                                               # ember bed in the lower half
    r = random.uniform(0.010, 0.02); a = random.uniform(math.radians(200), math.radians(340)); rr = random.uniform(0.0, R - r - 0.008)
    p = (CX + rr * math.cos(a), random.uniform(Y0 + 0.02, Y1 - 0.01), max(rr * math.sin(a), -R + r + 0.006))
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=r, location=p); o = bpy.context.object; o.scale = (1, random.uniform(0.7, 1.2), random.uniform(0.6, 0.9))
    add(o, random.choice((hot, warm, warm, char)))
for (dx, z, ry, rz) in ((-0.02, -0.035, 15, 8), (0.025, -0.02, -20, -12)):                         # two sticks lying in the basket, glowing tips
    s = cyl(0.012, 0.15, (CX + dx, (Y0 + Y1) / 2 + 0.01, z), (math.radians(90 + ry), 0, math.radians(rz)), wood, 7)
    bpy.ops.mesh.primitive_ico_sphere_add(subdivisions=1, radius=0.014); t = bpy.context.object; t.parent = s; t.location = (0, 0, -0.07); t.data.materials.append(hot); BK.append(t)
fl = bpy.data.lights.new("basket_glow", "POINT"); fl.energy = 2.5; fl.color = (1.0, 0.45, 0.15); fl.shadow_soft_size = 0.04
flo = OB.new("basket_glow", fl); sc.collection.objects.link(flo); flo.parent = D; flo.location = (CX, (Y0 + Y1) / 2 + 0.02, -0.02)
upd()
BAS = [o for o in BK if o.parent == D]
D.rotation_mode = "QUATERNION"
AX = {"X": Vector((1, 0, 0)), "Y": Vector((0, 1, 0)), "Z": Vector((0, 0, 1))}
def drum(deg):
    a = D["joint_axis"]; v = AX[a[1]] * (1 if a[0] == "+" else -1); D.rotation_quaternion = Quaternion(D["rest_q"]) @ Quaternion(v, math.radians(deg))
def bc(): return D.matrix_world @ Vector((CX, (Y0 + Y1) / 2, 0))
DACT = D.animation_data.action if D.animation_data else None
if D.animation_data: D.animation_data.action = None
# ---- player for scale: Body B v03, own texture, standing 0.95 m to the robot's right
bpy.ops.import_scene.fbx(filepath="D:/Game Dev/Dopamine Factory/ArtSource/Characters/AnimCheck/BodyB/BodyB_v03.fbx"); PB = list(bpy.context.selected_objects)
PARM = [o for o in PB if o.type == "ARMATURE"][0]; PM = [o for o in PB if o.type == "MESH" and not o.name.startswith("Straps")]
for o in PB:
    if o.name.startswith("Straps"): o.hide_render = True
PARM.location = (-0.95, 0.05, 0); upd(); PARM.location.z -= min(p.z for p in wv(PM)); upd()
D.location = Vector(D["rest_loc"]); drum(0); fl.energy = 0; upd()
both = wv(ROB + PM)
shot("scale_front", (2.7, -8.2, 1.5), (-0.45, 0, 0.85), both, (1200, 1100), 0.82)
shot("scale_back", (-4.0, 7.6, 1.5), (-0.45, 0, 0.85), both, (1200, 1100), 0.82)
for o in PB: o.hide_render = True
# ---- core: shut / swung open (looking into the basket) / lifted off and set on the snow
TOR = [OB["torso"], D] + BAS
shot("core_shut", (-0.75, -1.45, 1.05), (0.0, -0.1, 0.72), wv([OB["torso"], D]), (1000, 1000), 0.8)
drum(100); fl.energy = 2.5; upd()
n = (D.matrix_world.to_3x3() @ Vector((0, 1, 0))).normalized(); c = bc()
eye = c + n * 0.85 + Vector((0, -0.75, 0)) + Vector((0, 0, 0.42))
shot("core_open", eye, c, [p for p in wv(TOR) if p.z > 0.5], (1000, 1000), 0.8)
drum(0); upd(); M0 = D.matrix_world.copy()
D.parent = None; D.matrix_world = M0; upd()
lift = Matrix.Translation((0.42, -0.38, 0.0)) @ Matrix.Rotation(math.radians(-40), 4, "Z")
loc0 = M0.translation; D.matrix_world = Matrix.Translation(loc0) @ lift @ Matrix.Translation(-loc0) @ M0; upd()
D.location.z -= min(p.z for p in wv([D])) - 0.005; fl.energy = 1.2; upd()
shot("core_lifted", (-0.9, -2.0, 1.25), (0.25, -0.3, 0.45), wv([OB["torso"], D]), (1000, 1000), 0.8)
D.parent = OB["torso"]; D.matrix_parent_inverse = Matrix(); D.location = Vector(D["rest_loc"]); drum(0); fl.energy = 0; upd()
# ---- the five saved poses (drum animation back on), feed stick into the basket, log under the sit
if DACT: D.animation_data.action = DACT
ST = OB["stick"]; lw = bpy.data.objects.new
log = None
for m in sorted(sc.timeline_markers, key=lambda m: m.frame):
    sc.frame_set(m.frame); upd(); fl.energy = 0
    if m.name == "feed":
        fl.energy = 2.5; L = ST.data.vertices; ys = [v.co.y for v in L]; y_lo, y_hi = min(ys), max(ys)
        MW = ST.matrix_world; e_lo, e_hi = MW @ Vector((0, y_lo, 0)), MW @ Vector((0, y_hi, 0))
        fa = OB["finger_a1_L"].matrix_world.translation; grip, far_local = (e_lo, y_hi) if (e_lo - fa).length < (e_hi - fa).length else (e_hi, y_lo)
        tgt = bc() + (D.matrix_world.to_3x3() @ Vector((0, 0, -0.02)))
        d = (tgt - fa).normalized(); ax = Vector((0, 1 if far_local > 0 else -1, 0))
        q = ax.rotation_difference(d); Mn = q.to_matrix().to_4x4(); Mn.translation = tgt - (q @ Vector((0, far_local, 0)))
        ST.matrix_world = Mn; upd(); print("FEED stick tip in basket", round((ST.matrix_world @ Vector((0, far_local, 0)) - tgt).length, 3))
    if m.name == "sit_on_log":
        tv = wv([OB["torso"]]); tz = min(p.z for p in tv); low = [p for p in tv if p.z < tz + 0.04]
        cx = sum(p.x for p in low) / len(low); cy = sum(p.y for p in low) / len(low); r = 0.09
        bpy.ops.mesh.primitive_cylinder_add(vertices=12, radius=r, depth=0.75, location=(cx, cy, max(tz - r, r)), rotation=(0, math.radians(90), 0))
        log = bpy.context.object; log.data.materials.append(emat("log_bark", (0.11, 0.08, 0.06), 0.9)); upd(); print("LOG top", round(log.location.z + r, 3), "torso bottom", round(tz, 3))
    pts = wv([o for o in ROB if not o.hide_render] + BAS + ([log] if log and m.name == "sit_on_log" else []))
    shot(f"pose_{m.name}", (-1.25, -1.75, 0.95), (0.05, 0.02, 0.45), pts, (1000, 1100), 0.8)
print("DIRECTOR SHOTS DONE")
