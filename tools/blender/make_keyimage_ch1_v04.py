"""Ch 1 key image, base render v01 (World Book ch 1, Art layer, sheet 1-A). Office Art Director, 2026-12-02.
Home at dusk: the stepped engine (grey box LD_EngineGB_s0_row73_v08.blend = v07c contents + v06 hoppers, director yes),
only the south mouths lit, the warm thawed fan south, frost beyond, the Cold Smoke wall on the north horizon with the
God Engine shadow (R1) in it, the Master (yours yellow, 1.8 m) at the foot of the south stair.
Eevee + ray tracing. Opens the LD blend read-only and saves a NEW file under ArtSource/KeyArt (never over the LD file).
Run: blender -b --factory-startup --python tools/blender/make_keyimage_ch1_v01.py
"""
import bpy, os, sys, math
from mathutils import Vector

VER = "v04"   # v04: R1 shadow brought into frame (left of Home), tighter lens; v03:   # v03: camera west of the forecourt post, R1 shadow off to the left and hazier; v02:   # v02: sky ramp fixed, smoke farther/flatter, R1 fainter and farther, camera closer, mouths brighter
ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
GB = os.path.join(ROOT, "ArtSource", "Environment", "EngineGreyBox", "LD_EngineGB_s0_row73_v08.blend")
OUTD = os.path.join(ROOT, "ArtSource", "KeyArt", "ch1_home_dusk")
PNG = os.path.join(OUTD, "KA_ch1_home_dusk_base_%s.png" % VER)
BLEND = os.path.join(OUTD, "KA_ch1_home_dusk_%s.blend" % VER)
if os.path.exists(PNG) or os.path.exists(BLEND):
    sys.exit("exists, bump VER")
os.makedirs(OUTD, exist_ok=True)
bpy.ops.wm.open_mainfile(filepath=GB)
sc = bpy.context.scene

def lin(h):
    h = h.lstrip("#"); c = [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    return tuple(v / 12.92 if v <= 0.04045 else ((v + 0.055) / 1.055) ** 2.4 for v in c)

def pmat(name, hexc, rough=0.8, emit=None, estr=0.0):
    m = bpy.data.materials.new(name); m.use_nodes = True
    b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*lin(hexc), 1); b.inputs["Roughness"].default_value = rough
    if emit:
        b.inputs["Emission Color"].default_value = (*lin(emit), 1); b.inputs["Emission Strength"].default_value = estr
    return m

def box(name, loc, size, m, rot_z=0):
    bpy.ops.mesh.primitive_cube_add(location=loc); o = bpy.context.object; o.name = name
    o.scale = (size[0] / 2, size[1] / 2, size[2] / 2); o.rotation_euler.z = rot_z; o.data.materials.append(m); return o

def cyl(name, loc, r, depth, m, verts=64, scale=(1, 1, 1)):
    bpy.ops.mesh.primitive_cylinder_add(vertices=verts, radius=r, depth=depth, location=loc); o = bpy.context.object
    o.name = name; o.scale = scale; o.data.materials.append(m); return o

# 1. hide the LD helper volumes and their cameras' clutter
for c in bpy.data.collections:
    if c.name.startswith("Volumes"):
        c.hide_render = True
# 2. fire only in the south mouths (throats + intake arches on the south face)
FIRE = pmat("KA_fire_S", "#3A1A10", 0.6, "#FF7A2E", 40.0)
n_lit = 0
for o in bpy.data.objects:
    if o.type == "MESH" and o.name.endswith("_S") and o.active_material and o.active_material.name in ("M_LD_throat",):
        o.data = o.data.copy(); o.data.materials.clear(); o.data.materials.append(FIRE); n_lit += 1
print("KA lit south throats", n_lit)
for x in (-16.5, 16.5, 0.0):                                   # the warm spill in front of the south mouths
    bpy.ops.object.light_add(type="POINT", location=(x, 35.5, 1.4)); L = bpy.context.object
    L.data.energy = 22000; L.data.color = lin("#FF8A3A"); L.data.shadow_soft_size = 1.5

# 3. ground: frost far, thawed warm fan to the south
GND = pmat("KA_frost_ground", "#B9BCC0", 0.9)
FAN = pmat("KA_thawed_fan", "#6E6250", 0.95)
bpy.ops.mesh.primitive_plane_add(size=2000, location=(0, 0, -0.05)); bpy.context.object.data.materials.append(GND)
cyl("KA_fan", (0, 70, -0.03), 1.0, 0.02, FAN, 96, (70, 85, 1))
cyl("KA_ring", (0, 0, -0.02), 58, 0.02, FAN, 96)

# 4. the Cold Smoke wall on the north horizon + the God Engine shadow (R1) inside it
SMOKE = pmat("KA_cold_smoke", "#6A5E58", 1.0)
SHADOW = pmat("KA_r1_shadow", "#6A5E64", 1.0)
for i in range(60):
    a = math.radians(195 + i * 2.5); r = 900 + 60 * math.sin(i * 1.7)
    bpy.ops.mesh.primitive_uv_sphere_add(segments=24, ring_count=12, location=(r * math.cos(a), r * math.sin(a), 4))
    o = bpy.context.object; o.name = "KA_smoke_%02d" % i; o.data.materials.append(SMOKE)
    o.scale = (70 + 20 * math.cos(i), 40, 22 + 9 * math.sin(i * 2.3)); bpy.ops.object.shade_smooth()
for k, (w, h) in enumerate(((90, 30), (64, 28), (40, 26), (18, 30))):    # stepped silhouette, much bigger than Home
    box("KA_R1_step%d" % k, (-640, -1500, 2.6 * (sum(hh for _, hh in ((90, 30), (64, 28), (40, 26), (18, 30))[:k]) + h / 2)), (w * 4.4, w * 4.4, h * 2.6), SHADOW)

# 5. the Master at the foot of the south stair (yours yellow, 1.8 m)
YOURS = pmat("KA_yours", "#F2B226", 0.6)
box("KA_Master", (-4.0, 44.0, 0.9), (0.55, 0.4, 1.8), YOURS)

# 6. dusk sky (palette v2 dusk), sun low in the west, mist
w = sc.world or bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True
nt = w.node_tree; nt.nodes.clear()
tc = nt.nodes.new("ShaderNodeTexCoord"); sep = nt.nodes.new("ShaderNodeSeparateXYZ")
ramp = nt.nodes.new("ShaderNodeValToRGB"); bg = nt.nodes.new("ShaderNodeBackground"); out = nt.nodes.new("ShaderNodeOutputWorld")
nt.links.new(tc.outputs["Generated"], sep.inputs[0]); nt.links.new(sep.outputs["Z"], ramp.inputs["Fac"])
ramp.color_ramp.elements[0].position = 0.0; ramp.color_ramp.elements[0].color = (*lin("#A97B63"), 1)
ramp.color_ramp.elements[1].position = 0.4; ramp.color_ramp.elements[1].color = (*lin("#48556E"), 1)
nt.links.new(ramp.outputs[0], bg.inputs["Color"]); bg.inputs["Strength"].default_value = 1.0
nt.links.new(bg.outputs[0], out.inputs["Surface"])
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(82), 0, math.radians(-75))); S = bpy.context.object
S.data.energy = 2.2; S.data.color = lin("#E08A5A"); S.data.angle = math.radians(3)

# 7. camera: standing in the south fan, low, looking north at the lit face
bpy.ops.object.camera_add(location=(-14, 96, 2.4)); C = bpy.context.object; C.name = "KA_cam"
d = Vector((-12, 0, 13)) - C.location; C.rotation_euler = d.to_track_quat("-Z", "Y").to_euler()
C.data.lens = 38; C.data.clip_end = 3000; sc.camera = C

sc.render.engine = "BLENDER_EEVEE"; sc.eevee.use_raytracing = True; sc.eevee.taa_render_samples = 64
sc.view_settings.view_transform = "AgX"; sc.view_settings.look = "AgX - Base Contrast" if False else "None"
sc.render.resolution_x, sc.render.resolution_y, sc.render.resolution_percentage = 1600, 900, 100
sc.render.filepath = PNG; sc.render.image_settings.file_format = "PNG"
bpy.ops.wm.save_as_mainfile(filepath=BLEND, copy=True)
bpy.ops.render.render(write_still=True)
print("KA wrote", PNG)
