# ART-3 lineup: smelter beside bench + field burner + 1.8 m figure, axe and pistol at hand height. Eevee, grey rig.
# blender -b --python tools/art/art_art3_lineup.py -- out=<png>
import bpy, sys, math, os
a = sys.argv[sys.argv.index("--") + 1:]; KV = dict(x.split("=", 1) for x in a)
bpy.ops.wm.read_factory_settings(use_empty=True); sc = bpy.context.scene
def imp(path, x, y=0, z=0, rz=0):
    before = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=path, axis_forward='-Z', axis_up='Y')
    new = [o for o in bpy.data.objects if o not in before]; roots = [o for o in new if o.parent is None]
    for r in roots: r.location = (x, y, z); r.rotation_euler[2] = math.radians(rz)
B = "ArtSource/Buildings/"; P = "ArtSource/Props/"
imp(B + "Bench/d0_512_A/BenchA_d0_512.fbx", -3.0, rz=90)
imp(B + "FieldBurner/d0_512_A/FieldBurnerA_d0_512.fbx", -1.4)
imp(B + "Smelter/d0_512_A/SmelterA_d0_512.fbx", 0.9)
imp(P + "Axe/d0_256_A/AxeA_d0_256.fbx", 2.75, z=0.85)
imp(P + "Pistol/d0_256_A/PistolA_d0_256.fbx", 3.15, z=1.05)
bpy.ops.mesh.primitive_cylinder_add(radius=0.2, depth=1.8, location=(2.95, 0.4, 0.9)); fig = bpy.context.active_object
fm = bpy.data.materials.new("Fig"); fm.use_nodes = True; fm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.3, 0.3, 0.32, 1); fig.data.materials.append(fm)
sc.render.engine = 'BLENDER_EEVEE' if 'BLENDER_EEVEE' in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties['engine'].enum_items] else 'BLENDER_EEVEE_NEXT'
sc.view_settings.view_transform = 'Standard'
w = bpy.data.worlds.new("W"); sc.world = w; w.use_nodes = True; bg = w.node_tree.nodes["Background"]; bg.inputs[0].default_value = (0.42, 0.43, 0.45, 1); bg.inputs[1].default_value = 0.9
for nm, e, rot in (("S", 3.2, (50, 0, 35)), ("F", 1.1, (65, 0, -140))):
    L = bpy.data.objects.new(nm, bpy.data.lights.new(nm, 'SUN')); L.data.energy = e; L.rotation_euler = [math.radians(r) for r in rot]; sc.collection.objects.link(L)
bpy.ops.mesh.primitive_plane_add(size=80); gm = bpy.data.materials.new("G"); gm.use_nodes = True
gm.node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (0.55, 0.56, 0.58, 1); bpy.context.active_object.data.materials.append(gm)
cam = bpy.data.objects.new("C", bpy.data.cameras.new("C")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.lens = 35
cam.location = (0.2, -7.6, 2.3); cam.rotation_euler = (math.radians(82), 0, 0)
sc.render.resolution_x = 1500; sc.render.resolution_y = 640; sc.render.filepath = os.path.abspath(KV["out"]); bpy.ops.render.render(write_still=True)
