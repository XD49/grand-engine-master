# Fog check for the far silhouettes (ART-3b): render colour + a camera-distance pass (emission override), then fog in numpy:
#   out = mix(colour, fog colour, 1 - exp(-d * density)). density 0.018 leaves ~24% of the shape at 80 m, ~7% at 150 m.
# Usage: blender -b <FarSilhouettes_d0.blend> --python tools/art/art_far_fog.py -- out=<turntable dir> [fog=0.018]
import bpy, sys, os, math
import numpy as np
from mathutils import Vector
KV = dict(x.split("=", 1) for x in sys.argv[sys.argv.index("--") + 1:] if "=" in x); OUT = os.path.abspath(KV["out"]); D = float(KV.get("fog", 0.018))
sc = bpy.context.scene
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
wd = bpy.data.worlds.new("W"); sc.world = wd; wd.use_nodes = True; bg = wd.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.43, 0.45, 1); bg.inputs[1].default_value = 0.9
for nm_, e, rot in (("TT_Sun", 3.2, (50, 0, 35)), ("TT_Fill", 1.1, (65, 0, -140))):
    L_ = bpy.data.objects.new(nm_, bpy.data.lights.new(nm_, 'SUN')); L_.data.energy = e; L_.rotation_euler = [math.radians(a) for a in rot]; sc.collection.objects.link(L_)
bpy.ops.mesh.primitive_plane_add(size=3000); gp = bpy.context.active_object; gm = bpy.data.materials.new("Ground"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.55, 0.56, 0.58, 1); gp.data.materials.append(gm)
cam = bpy.data.objects.new("Cam", bpy.data.cameras.new("Cam")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 35; cam.data.clip_end = 5000
sc.render.resolution_x, sc.render.resolution_y = 1280, 560; sc.render.image_settings.file_format = 'PNG'; sc.render.image_settings.color_depth = '16'; sc.render.dither_intensity = 0.0
dm = bpy.data.materials.new("Dist"); dm.use_nodes = True; nt = dm.node_tree; nt.nodes.clear()
cd = nt.nodes.new("ShaderNodeCameraData"); mul = nt.nodes.new("ShaderNodeMath"); mul.operation = 'MULTIPLY'; mul.inputs[1].default_value = 1 / 400.0
em = nt.nodes.new("ShaderNodeEmission"); oo = nt.nodes.new("ShaderNodeOutputMaterial")
nt.links.new(cd.outputs["View Distance"], mul.inputs[0]); nt.links.new(mul.outputs[0], em.inputs[0]); nt.links.new(em.outputs[0], oo.inputs[0])
def render(path):
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
    im = bpy.data.images.load(path); a = np.array(im.pixels[:], np.float32).reshape(im.size[1], im.size[0], 4)[..., :3]; bpy.data.images.remove(im); return a
def save(arr, path):
    h, w = arr.shape[:2]; im = bpy.data.images.new("o", w, h); q = np.ones((h, w, 4), np.float32); q[..., :3] = arr; im.pixels.foreach_set(q.ravel())
    im.filepath_raw = path; im.file_format = 'PNG'; im.save(); bpy.data.images.remove(im)
FOG = np.array([0.78, 0.80, 0.83], np.float32)
for d in (80, 150):
    r, e = math.radians(200), math.radians(2); cz = Vector((0, 0, 4))
    cam.location = (cz.x - d * math.sin(r) * math.cos(e), cz.y - d * math.cos(r) * math.cos(e), cz.z + d * math.sin(e)); cam.rotation_euler = (math.pi / 2 - e, 0, -r)
    cam.data.lens = 35 if d == 80 else 50
    sc.view_settings.view_transform = 'Standard'; sc.view_layers[0].material_override = None; wd.node_tree.nodes["Background"].inputs[1].default_value = 0.9
    col = render(os.path.join(OUT, f"_col_{d}.png"))
    sc.view_layers[0].use_pass_mist = True; ms = wd.mist_settings; ms.start = 0.0; ms.depth = 1000.0; ms.falloff = 'LINEAR'
    sc.render.image_settings.media_type = 'MULTI_LAYER_IMAGE'; sc.render.image_settings.file_format = 'OPEN_EXR_MULTILAYER'; ex = os.path.join(OUT, f"_mist_{d}.exr"); sc.render.filepath = ex; bpy.ops.render.render(write_still=True)
    sc.render.image_settings.media_type = 'IMAGE'; sc.render.image_settings.file_format = 'PNG'
    import OpenImageIO as oiio
    inp = oiio.ImageInput.open(ex); dist = None; k = 0
    while inp.seek_subimage(k, 0):
        names = list(inp.spec().channelnames); px = np.asarray(inp.read_image("float"))
        mi = [i for i, n in enumerate(names) if "mist" in n.lower()]
        if mi: dist = np.flipud(px[..., mi[0]]) * 1000.0
        k += 1
    inp.close(); print("SUBIMAGES", k)
    print("DIST", float(dist.min()), float(np.median(dist)), float(dist.max())); os.remove(ex)
    f = (1 - np.exp(-dist * D))[..., None]; save(col * (1 - f) + FOG * f, os.path.join(OUT, f"FarSilhouettes_d0_fog_{d}m.png"))
    for p in (f"_col_{d}.png",): os.remove(os.path.join(OUT, p))
    print("FOG", d, "shape left ~", round(math.exp(-d * D) * 100), "%")
