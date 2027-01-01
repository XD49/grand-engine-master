# BODY-2K-1 "shade smooth" test on v03 (mesh unchanged, 870 tris). Same camera/light/grey as
# ArtSource/Characters/BaseMesh/v03/review/three_quarter.png (build_mannequin_v03.py stills).
# run: blender -b ArtSource/Characters/BaseMesh/v03/Mannequin_v03.blend --python smooth_look.py -- <outdir> <res> <variant,...> <view,...> [angle]
#   variant: flat | smooth | crease ; view: q34 | front | close_neck | close_hand | close_face | close_knee
import bpy, bmesh, sys, math, os
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]
OUT, RES, VARS, VIEWS = a[0], int(a[1]), a[2].split(","), a[3].split(",")
ANG = float(a[4]) if len(a) > 4 else 35.0
sc = bpy.context.scene; body = bpy.data.objects["Mannequin_v03"]
bm = bmesh.new(); bm.from_mesh(body.data)
print("MESH verts", len(bm.verts), "boundary edges", sum(1 for e in bm.edges if e.is_boundary), "nonmanifold", sum(1 for e in bm.edges if not e.is_manifold))
bm.free()
for o in list(sc.objects):
    if o.type in ("LIGHT", "CAMERA"): bpy.data.objects.remove(o)
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
w.node_tree.nodes["Background"].inputs[0].default_value = (0.8, 0.8, 0.82, 1); w.node_tree.nodes["Background"].inputs[1].default_value = 0.7
bpy.ops.object.light_add(type="SUN", rotation=(math.radians(40), math.radians(10), math.radians(-30))); bpy.context.object.data.energy = 1.5
sc.render.engine = "BLENDER_EEVEE"; sc.view_settings.view_transform = "Standard"
sc.render.resolution_x = sc.render.resolution_y = RES
cd = bpy.data.cameras.new("cam"); cd.type = "ORTHO"
cam = bpy.data.objects.new("cam", cd); sc.collection.objects.link(cam); sc.camera = cam
def shot(path, az, t, scale, el=0):
    r, e = math.radians(az), math.radians(el)
    d = Vector((math.sin(r) * math.cos(e), -math.cos(r) * math.cos(e), math.sin(e)))
    cam.location = t + d * 10; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cd.ortho_scale = scale
    sc.render.filepath = path; bpy.ops.render.render(write_still=True)
def shade(v):
    me = body.data
    for p in me.polygons: p.use_smooth = v != "flat"
    for e in me.edges: e.use_edge_sharp = False
    if v == "crease":
        bpy.context.view_layer.objects.active = body; body.select_set(True)
        bpy.ops.object.mode_set(mode="EDIT"); bpy.ops.mesh.select_all(action="SELECT")
        bpy.ops.mesh.set_sharpness_by_angle(angle=math.radians(ANG))
        bpy.ops.object.mode_set(mode="OBJECT")
        print("SHARP edges at", ANG, ":", sum(1 for e in me.edges if e.use_edge_sharp), "of", len(me.edges))
    me.update()
C = Vector((0, 0, 0.95))
VIEW = {"q34": (40, C, 2.3, 0), "front": (0, C, 2.3, 0),
        "close_neck": (40, Vector((0.05, 0, 1.40)), 0.75, 5), "close_face": (30, Vector((0, -0.02, 1.62)), 0.38, 0),
        "close_hand": (30, Vector((0.70, -0.03, 1.40)), 0.40, 20), "close_knee": (40, Vector((0.05, 0, 0.60)), 0.9, 0)}
for v in VARS:
    shade(v)
    for vw in VIEWS:
        az, t, s, el = VIEW[vw]; shot(os.path.join(OUT, f"{v}_{vw}.png"), az, t, s, el)
print("DONE")
