# MOB-LOOK-8 v11: look renders of the textured fire maker (tex11.py output), standing pose (frame 1).
# Day (washed-out overcast snow): 3/4 front, back, seam close-up, at each texture size in RESL (file swap, same atlas UV).
# Night: dark blue-black, one campfire (point light + embers); the core is the only other light.
# 25 m in fog: beauty + transmittance pass T = exp(-0.035 * distance) like dead10b (composited outside Blender).
# mode "proc" = the untextured v10b rig (procedural shader), for the before/after row.
# usage: blender -b <rig.blend> --python look11.py -- <outdir> <tex|proc> [texdir] [res,res,..]
import bpy, math, sys, os
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; OUT, MODE = A[0], A[1]; TEX = A[2] if len(A) > 2 else ""; RESL = [int(r) for r in A[3].split(",")] if len(A) > 3 else [1024, 512, 128]
os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene; OB = bpy.data.objects
sc.frame_set(1)
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 48
try: sc.eevee.use_raytracing = True
except Exception: pass
sc.view_settings.view_transform = "AgX"; sc.render.image_settings.file_format = "JPEG"; sc.render.image_settings.quality = 92
MESH = [o for o in OB if o.type == "MESH" and not o.hide_render]
P = [o.matrix_world @ Vector(c) for o in MESH for c in o.bound_box]
LO = Vector([min(p[i] for p in P) for i in range(3)]); HI = Vector([max(p[i] for p in P) for i in range(3)]); C = (LO + HI) / 2
print("BBOX", [round(v, 3) for v in LO], [round(v, 3) for v in HI])
TC = OB["torso"]; TP = [TC.matrix_world @ Vector(c) for c in TC.bound_box]; TCEN = sum(TP, Vector()) / 8
def emat(n, c, r=0.8, e=None, es=0.0):
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]
    b.inputs["Base Color"].default_value = (*c, 1); b.inputs["Roughness"].default_value = r
    if e: b.inputs["Emission Color"].default_value = (*e, 1); b.inputs["Emission Strength"].default_value = es
    return m
w = sc.world or bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; BG = w.node_tree.nodes["Background"]
bpy.ops.mesh.primitive_plane_add(size=120, location=(0, 0, LO.z)); gp = bpy.context.object; gp.name = "snow"; gp.data.materials.append(emat("snow", (0.62, 0.64, 0.68), 0.9))
sd = bpy.data.lights.new("sun", "SUN"); su = bpy.data.objects.new("sun", sd); sc.collection.objects.link(su); su.rotation_euler = (math.radians(52), 0, math.radians(30))
cd = bpy.data.cameras.new("cam"); cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def aim(loc, tgt, lens):
    cam.location = loc; cam.rotation_euler = (Vector(tgt) - Vector(loc)).to_track_quat("-Z", "Y").to_euler(); cd.lens = lens
def shot(name, rx=900, ry=1000, fmt="JPEG"):
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.image_settings.file_format = fmt
    sc.render.filepath = f"{OUT}/{name}.{'jpg' if fmt == 'JPEG' else 'png'}"; bpy.ops.render.render(write_still=True); print("SHOT", name)
def setres(r):
    if MODE != "tex": return
    for m in bpy.data.materials:
        if not m.name.startswith("m11_atlas") or not m.use_nodes: continue
        for n in m.node_tree.nodes:
            if n.type == "TEX_IMAGE" and n.name.startswith("T_"):
                k = n.name[2:]; fp = f"{TEX}/stoker_v11_{k}_{r}.png"; nc = k != "albedo"
                im = bpy.data.images.get(os.path.basename(fp)) or bpy.data.images.load(fp); im.colorspace_settings.name = "Non-Color" if nc else "sRGB"; n.image = im
TAGS = [(f"tex{r}", r) for r in RESL] if MODE == "tex" else [("proc", None)]
# ---- day
BG.inputs[0].default_value = (0.56, 0.59, 0.64, 1); BG.inputs[1].default_value = 1.0; sd.energy = 2.2; sd.color = (1.0, 0.98, 0.95)
H = HI.z - LO.z
for tag, r in TAGS:
    setres(r)
    aim((C.x + 1.55, C.y - 2.1, LO.z + 0.95), (C.x, C.y, LO.z + H * 0.5), 80); shot(f"day_front_{tag}")
    aim((C.x - 1.4, C.y + 2.2, LO.z + 1.05), (C.x, C.y, LO.z + H * 0.55), 80); shot(f"day_back_{tag}")
    aim((TCEN.x + 0.55, TCEN.y - 0.75, TCEN.z + 0.18), TCEN, 55); shot(f"day_close_{tag}")
# ---- 25 m in fog (game size only)
r_game = RESL[-1] if MODE == "tex" else None; setres(r_game); tg = TAGS[-1][0]
FAR = ((C.x + 17.0, C.y - 18.3, LO.z + 1.6), (C.x, C.y, LO.z + H * 0.5), 85)
aim(*FAR); shot(f"far25_{tg}", 1400, 900, "PNG")
tm = bpy.data.materials.new("Tpass"); tm.use_nodes = True; nt = tm.node_tree; bs = nt.nodes["Principled BSDF"]
bs.inputs["Base Color"].default_value = (0, 0, 0, 1); bs.inputs["Roughness"].default_value = 1; bs.inputs["Specular IOR Level"].default_value = 0; bs.inputs["Emission Color"].default_value = (1, 1, 1, 1)
cdn = nt.nodes.new("ShaderNodeCameraData"); mth = nt.nodes.new("ShaderNodeMath"); mth.operation = "MULTIPLY"; mth.inputs[1].default_value = -0.035
ex = nt.nodes.new("ShaderNodeMath"); ex.operation = "EXPONENT"
nt.links.new(cdn.outputs["View Z Depth"], mth.inputs[0]); nt.links.new(mth.outputs[0], ex.inputs[0]); nt.links.new(ex.outputs[0], bs.inputs["Emission Strength"])
SAVED = {}
for o in [o for o in sc.objects if o.type == "MESH"]:
    SAVED[o.name] = [sl.material for sl in o.material_slots]
    if not o.material_slots: o.data.materials.append(tm)
    for sl in o.material_slots: sl.link = "OBJECT"; sl.material = tm
BG.inputs[1].default_value = 0.0; sd.energy = 0.0; vt = sc.view_settings.view_transform; sc.view_settings.view_transform = "Standard"
shot(f"far25_{tg}_T", 1400, 900, "PNG")
for n, ms in SAVED.items():
    for sl, m in zip(sc.objects[n].material_slots, ms): sl.material = m; sl.link = "DATA"
sc.view_settings.view_transform = vt
# ---- night by the campfire (game size)
BG.inputs[0].default_value = (0.010, 0.013, 0.022, 1); BG.inputs[1].default_value = 1.0; sd.energy = 0.04; sd.color = (0.6, 0.7, 1.0)
FX, FY = C.x + 0.85, C.y - 0.55
logm = emat("log", (0.035, 0.025, 0.018), 0.9); embm = emat("ember", (0.1, 0.03, 0.01), 0.6, (1.0, 0.32, 0.06), 6.0)
for i in range(5):
    a = i * 2 * math.pi / 5
    bpy.ops.mesh.primitive_cylinder_add(vertices=8, radius=0.03, depth=0.42, location=(FX + 0.08 * math.cos(a), FY + 0.08 * math.sin(a), LO.z + 0.07), rotation=(math.radians(70), 0, a + math.pi / 2))
    bpy.context.object.data.materials.append(logm)
bpy.ops.mesh.primitive_cone_add(vertices=8, radius1=0.12, depth=0.09, location=(FX, FY, LO.z + 0.03)); bpy.context.object.data.materials.append(embm)
flm = emat("flame", (0, 0, 0), 1.0, (1.0, 0.22, 0.02), 1.4)
for i, (dx, dy, hh, rr) in enumerate(((0, 0, 0.30, 0.075), (0.05, 0.03, 0.2, 0.05), (-0.04, 0.04, 0.22, 0.05))):
    bpy.ops.mesh.primitive_cone_add(vertices=8, radius1=rr, depth=hh, location=(FX + dx, FY + dy, LO.z + 0.05 + hh / 2)); bpy.context.object.data.materials.append(flm); bpy.context.object.visible_shadow = False
fl = bpy.data.lights.new("fire", "POINT"); fl.energy = 75; fl.color = (1.0, 0.40, 0.12); fl.shadow_soft_size = 0.18
fo = bpy.data.objects.new("fire", fl); sc.collection.objects.link(fo); fo.location = (FX, FY, LO.z + 0.32)
aim((C.x - 1.3, C.y - 2.9, LO.z + 0.95), (C.x + 0.3, C.y - 0.3, LO.z + H * 0.42), 50); shot(f"night_fire_{tg}", 1280, 900)
aim((C.x + 1.5, C.y - 2.4, LO.z + 0.75), (C.x, C.y, LO.z + H * 0.55), 70); shot(f"night_fire2_{tg}", 1280, 900)
print("DONE")
