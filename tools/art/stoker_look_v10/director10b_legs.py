# MOB-BOARD-1 v02: legs pick picture. Short legs (v11c textured rig) and longer shins (v10b long-shin rig, same meshes, v11c paint copied on),
# side by side, same side view (orthographic, so heights compare exactly), one thin line at the short one's top. Frames 1 (stand) and 21 (mid-step).
# usage: blender -b stoker_G_v11c_tex1024_rig.blend --python director10b_legs.py -- <outdir>
import bpy, math, sys, os
from mathutils import Vector
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT, exist_ok=True)
sc = bpy.context.scene; OB = bpy.data.objects
G = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/Stoker/G"
im = bpy.data.images.load(f"{G}/tex_v11c/stoker_v11c_albedoB_1024.png", check_existing=True); im.colorspace_settings.name = "sRGB"
for m in bpy.data.materials:
    if m.name.startswith("m11c_atlas") and m.use_nodes and "T_albedo" in m.node_tree.nodes: m.node_tree.nodes["T_albedo"].image = im
for o in list(OB):
    if o.type in ("LIGHT", "CAMERA"): OB.remove(o)
BASE = {o.name: o for o in OB}
with bpy.data.libraries.load(f"{G}/stoker_G_v10b_longshin_rig.blend", link=False) as (src, dst): dst.objects = list(src.objects)
LS = {}
for o in dst.objects:
    if o is None or o.type in ("LIGHT", "CAMERA"): continue
    sc.collection.objects.link(o); LS[o.name.rsplit(".", 1)[0] if o.name.rsplit(".", 1)[0] in BASE else o.name] = o
for n, o in LS.items():
    b = BASE.get(n)
    if o.type != "MESH" or b is None or len(b.data.vertices) != len(o.data.vertices): continue
    o.data.materials.clear()
    for m in b.data.materials: o.data.materials.append(m)
    for p, q in zip(o.data.polygons, b.data.polygons): p.material_index = q.material_index
    src_uv = b.data.uv_layers["atlas"]; dst_uv = o.data.uv_layers.get("atlas") or o.data.uv_layers.new(name="atlas")
    for i in range(len(o.data.loops)): dst_uv.data[i].uv = src_uv.data[i].uv
    o.data.uv_layers.active = dst_uv
    for u in list(o.data.uv_layers):
        if u.name != "atlas": o.data.uv_layers.remove(u)
    o.data.uv_layers["atlas"].active_render = True
for st in (BASE.get("stick"), LS.get("stick")):
    if st: st.hide_render = True
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
def emat(n, c, r=0.8, e=None, es=0.0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r
    if e: b.inputs["Emission Color"].default_value = (*e, 1); b.inputs["Emission Strength"].default_value = es
    return m
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; BG = w.node_tree.nodes["Background"]; BG.inputs[0].default_value = (0.56, 0.59, 0.64, 1); BG.inputs[1].default_value = 1.0
bpy.ops.mesh.primitive_plane_add(size=120); bpy.context.object.data.materials.append(emat("snow", (0.62, 0.64, 0.68), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); su = OB.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(52), 0, math.radians(115)); sd.energy = 2.2; sd.color = (1.0, 0.98, 0.95)   # side view: sun on the camera side
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"; cam = OB.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
GAP = 0.62
def wv(objs):
    dg = bpy.context.evaluated_depsgraph_get(); P = []
    for o in objs:
        e = o.evaluated_get(dg); me = e.to_mesh(); P += [o.matrix_world @ v.co for v in me.vertices]; e.to_mesh_clear()
    return P
bpy.ops.mesh.primitive_cube_add(size=1); line = bpy.context.object; line.data.materials.append(emat("line", (0.6, 0.12, 0.04), 0.5, (0.9, 0.18, 0.05), 1.5))
A = [o for o in BASE.values() if o.type == "MESH" and not o.hide_render and o.name not in ("snow",)]; L = [o for o in LS.values() if o.type == "MESH" and not o.hide_render]
for fr, name in ((1, "legs_stand"), (21, "legs_step")):
    sc.frame_set(fr); LS["root"].location.y = BASE["root"].location.y + GAP; bpy.context.view_layer.update()
    pa, pl = wv(A), wv(L); top = max(p.z for p in pa); topl = max(p.z for p in pl); print(name, "short top", round(top, 3), "long top", round(topl, 3))
    y0 = min(p.y for p in pa + pl) - 0.12; y1 = max(p.y for p in pa + pl) + 0.12
    line.location = (0.45, (y0 + y1) / 2, top); line.scale = (0.002, y1 - y0, 0.004); bpy.context.view_layer.update()
    sc.render.resolution_x, sc.render.resolution_y = 1400, 1000
    cam.location = (6.0, (y0 + y1) / 2, topl * 0.5 + 0.02); cam.rotation_euler = (math.radians(90), 0, math.radians(90))
    cd.ortho_scale = max((y1 - y0) * 1.02, (topl + 0.08) / 0.8 * 1.4)
    sc.render.filepath = f"{OUT}/{name}.jpg"; bpy.ops.render.render(write_still=True)
print("LEGS DONE")
