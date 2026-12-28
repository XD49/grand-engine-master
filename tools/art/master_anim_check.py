# Check a rigged + animated Tripo character: import the FBX, print mesh/bone/action stats, render stills of each clip.
# Run: blender -b --python tools/art/master_anim_check.py -- <anim.fbx> <out_dir>
import bpy, sys, os, math
from mathutils import Vector

fbx, out = sys.argv[sys.argv.index("--") + 1:][:2]
os.makedirs(out, exist_ok=True)
bpy.ops.wm.read_factory_settings(use_empty=True)
bpy.ops.import_scene.fbx(filepath=fbx)

meshes = [o for o in bpy.data.objects if o.type == "MESH"]
arms = [o for o in bpy.data.objects if o.type == "ARMATURE"]
tris = sum(sum(len(p.vertices) - 2 for p in m.data.polygons) for m in meshes)
print("STAT meshes", len(meshes), "tris", tris, "verts", sum(len(m.data.vertices) for m in meshes))
for a in arms:
    print("STAT armature", a.name, "bones", len(a.data.bones))
    print("STAT bones", ", ".join(b.name for b in a.data.bones))
for act in bpy.data.actions:
    print("STAT action", act.name, tuple(round(v) for v in act.frame_range))

# bounds of the mesh in world space
pts = [m.matrix_world @ Vector(c) for m in meshes for c in m.bound_box]
lo = Vector((min(p.x for p in pts), min(p.y for p in pts), min(p.z for p in pts)))
hi = Vector((max(p.x for p in pts), max(p.y for p in pts), max(p.z for p in pts)))
size = hi - lo; mid = (lo + hi) / 2
print("STAT size", tuple(round(v, 3) for v in size))

sc = bpy.context.scene
sc.render.engine = "BLENDER_EEVEE_NEXT" if "BLENDER_EEVEE_NEXT" in [e.identifier for e in bpy.types.RenderSettings.bl_rna.properties["engine"].enum_items] else "BLENDER_EEVEE"
sc.render.resolution_x, sc.render.resolution_y = 480, 600
sc.render.film_transparent = False
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.35, 0.37, 0.4, 1)
w.node_tree.nodes["Background"].inputs[1].default_value = 1.0
sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3
sun.rotation_euler = (math.radians(50), 0, math.radians(35)); sc.collection.objects.link(sun)
cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
h = max(size.x, size.y, size.z)

def aim(az):
    d = h * 6.0; cam.data.clip_start = 0.01; cam.data.lens = 60
    cam.location = mid + Vector((math.sin(az) * d, -math.cos(az) * d, h * 1.2))
    cam.rotation_euler = (mid + Vector((0, 0, h * 0.45)) - cam.location).to_track_quat("-Z", "Y").to_euler()

arm = arms[0] if arms else None
for act in bpy.data.actions:
    if arm:
        arm.animation_data_create(); arm.animation_data.action = act
        try:
            if act.slots: arm.animation_data.action_slot = act.slots[0]
        except Exception: pass
    f0, f1 = act.frame_range
    for i, t in enumerate((0.1, 0.35, 0.6, 0.85)):
        sc.frame_set(int(f0 + (f1 - f0) * t))
        aim(math.radians(140 if i % 2 else 40))   # front-side and back-side (third-person) views
        safe = "".join(c if c.isalnum() else "_" for c in act.name)
        sc.render.filepath = os.path.join(out, f"{safe}_{i}.png")
        bpy.ops.render.render(write_still=True)
print("DONE")
