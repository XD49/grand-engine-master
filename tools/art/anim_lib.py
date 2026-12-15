# ANIM-1 shared helpers: load the masked character, bone sticks for renders, render rigs, stretch_test poses.
import bpy, math, os
from mathutils import Vector, Quaternion, Matrix

SRC = "ArtSource/Creatures/Master/tripo_v02/rig/tripo-out/master2rig-c177e128/model.fbx"
HEIGHT = 1.81

def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)

def import_src(path=SRC):
    """Import the Tripo rig FBX, turn it to face -Y (Blender front, = Unity +Z after export), scale to 1.81 m."""
    bpy.ops.import_scene.fbx(filepath=path)
    arm = next(o for o in bpy.data.objects if o.type == "ARMATURE")
    mesh = next(o for o in bpy.data.objects if o.type == "MESH")
    zs = [(mesh.matrix_world @ v.co).z for v in mesh.data.vertices]
    s = HEIGHT / (max(zs) - min(zs))
    arm.rotation_mode = "XYZ"
    arm.rotation_euler = (0, 0, math.radians(-90)); arm.scale = (s, s, s)
    bpy.context.view_layer.update()
    for o in (arm, mesh):
        o.select_set(True)
    bpy.context.view_layer.objects.active = arm
    bpy.ops.object.transform_apply(location=False, rotation=True, scale=True)
    bpy.context.view_layer.objects.active = mesh
    bpy.ops.object.select_all(action="DESELECT"); mesh.select_set(True)
    bpy.ops.object.transform_apply(location=True, rotation=True, scale=True)
    return arm, mesh

def bone_sticks(arm, name="BoneViz", r=0.012, col=(1.0, 0.45, 0.05)):
    """Octahedral stick per bone + a joint ball, as a mesh that follows the pose (one vertex group per bone)."""
    import bmesh
    me = bpy.data.meshes.new(name); ob = bpy.data.objects.new(name, me)
    bpy.context.scene.collection.objects.link(ob)
    bm = bmesh.new(); groups = []
    for b in arm.data.bones:
        h = b.head_local; t = b.tail_local; L = (t - h).length
        if L < 1e-5: continue
        m = b.matrix_local.to_3x3()
        x, y, z = m.col[0].normalized(), m.col[1].normalized(), m.col[2].normalized()
        w = min(r, L * 0.18)
        mid = h + (t - h) * 0.15
        ring = [bm.verts.new(mid + d * w) for d in (x, z, -x, -z)]
        a = bm.verts.new(h); c = bm.verts.new(t)
        fs = []
        for i in range(4):
            fs.append(bm.faces.new((a, ring[i], ring[(i + 1) % 4])))
            fs.append(bm.faces.new((c, ring[(i + 1) % 4], ring[i])))
        vs = [a, c] + ring
        groups.append((b.name, vs))
    bm.verts.index_update()
    idx = [(n, [v.index for v in vs]) for n, vs in groups]
    bm.to_mesh(me); bm.free()
    for n, ids in idx:
        g = ob.vertex_groups.new(name=n); g.add(ids, 1.0, "REPLACE")
    mod = ob.modifiers.new("arm", "ARMATURE"); mod.object = arm
    mat = bpy.data.materials.new(name + "_mat"); mat.use_nodes = True
    nt = mat.node_tree; bsdf = nt.nodes["Principled BSDF"]
    bsdf.inputs["Base Color"].default_value = (*col, 1); bsdf.inputs["Emission Color"].default_value = (*col, 1)
    bsdf.inputs["Emission Strength"].default_value = 3.0
    me.materials.append(mat)
    return ob

def setup_render(res=(600, 800)):
    sc = bpy.context.scene
    sc.render.engine = "BLENDER_EEVEE"
    sc.render.resolution_x, sc.render.resolution_y = res
    sc.render.film_transparent = False
    sc.view_settings.view_transform = "Standard"
    w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True
    w.node_tree.nodes["Background"].inputs[0].default_value = (0.42, 0.44, 0.47, 1)
    sun = bpy.data.objects.new("sun", bpy.data.lights.new("sun", "SUN")); sun.data.energy = 3.5
    sun.rotation_euler = (math.radians(40), 0, math.radians(-30)); sc.collection.objects.link(sun)
    cam = bpy.data.objects.new("cam", bpy.data.cameras.new("cam")); sc.collection.objects.link(cam); sc.camera = cam
    cam.data.type = "ORTHO"; cam.data.ortho_scale = 2.2
    return cam

def aim(cam, view, target=(0, 0, 0.92), scale=2.2):
    cam.data.ortho_scale = scale
    d = {"front": (0, -6, 0), "side": (6, 0, 0), "back": (0, 6, 0), "q": (4.2, -4.2, 1.2), "q2": (-4.2, -4.2, 1.2)}[view]
    cam.location = Vector(target) + Vector(d)
    cam.rotation_euler = (Vector(target) - cam.location).to_track_quat("-Z", "Y").to_euler()

def render(path):
    bpy.context.scene.render.filepath = os.path.abspath(path)
    bpy.ops.render.render(write_still=True)

# ---- stretch_test: rotations given in ARMATURE space (axis, degrees), so the same test drives every rig ----
X, Y, Z = Vector((1, 0, 0)), Vector((0, 1, 0)), Vector((0, 0, 1))
def LR(name): return [("Left_" + name, 1), ("Right_" + name, -1)]
# spec per bone: ("dir", vec) = point the bone along vec (armature space, any rest pose); ("roll", deg) = turn about
# its own axis; (axis_vector, deg) = extra turn in armature space. Character faces -Y, left side is +X.
def D(x, y, z): return ("dir", Vector((x, y, z)).normalized())
def arms(up, lo=None):
    lo = lo or up
    return {"Left_UpperArm": D(*up), "Left_LowerArm": D(*lo), "Right_UpperArm": D(-up[0], up[1], up[2]), "Right_LowerArm": D(-lo[0], lo[1], lo[2])}
def merge(*ds):
    out = {}
    for d in ds: out.update(d)
    return out
TP = arms((1, 0, 0))
POSES = [
    ("rest", {}),
    ("arms_up", arms((0.15, 0, 1))),
    ("arms_forward", arms((0.12, -1, 0))),
    ("elbow_bent", arms((0.15, -1, -0.1), (-0.05, 0.75, 0.66))),
    ("wrist_turn", merge(arms((0.12, -1, 0)), {"Left_Hand": ("roll", 90), "Right_Hand": ("roll", -90)})),
    ("deep_squat", merge(arms((0.3, -1, -0.2)), {"Left_UpperLeg": (X, -115), "Right_UpperLeg": (X, -115),
                    "Left_LowerLeg": (X, 140), "Right_LowerLeg": (X, 140), "Left_Foot": (X, -25), "Right_Foot": (X, -25),
                    "Spine": (X, 30)})),
    ("high_knee", merge(arms((0.7, 0, -0.7)), {"Left_UpperLeg": (X, -100), "Left_LowerLeg": (X, 110), "Left_Foot": (X, -10)})),
    ("spine_twist", merge(arms((0.7, 0, -0.7)), {"Spine": (Z, 20), "Chest": (Z, 20), "UpperChest": (Z, 20)})),
    ("head_turn", merge(arms((0.7, 0, -0.7)), {"Neck": (Z, 35), "Head": (Z, 35)})),
]

def arm_q(axis, deg):
    return Quaternion(axis, math.radians(deg))

def apply_pose(arm, spec):
    """Pose bones from a spec (see POSES); bones without an entry keep their rest turn relative to the parent."""
    pb = arm.pose.bones
    for p in pb:
        p.rotation_mode = "QUATERNION"; p.rotation_quaternion = (1, 0, 0, 0); p.location = (0, 0, 0)
    acc = {}
    for b in arm.data.bones:            # hierarchy order: parents first
        par = acc[b.parent.name] if b.parent else Quaternion()
        cur = par @ (b.tail_local - b.head_local).normalized()
        own = Quaternion(); e = spec.get(b.name)
        if e is not None:
            if e[0] == "dir": own = cur.rotation_difference(e[1])
            elif e[0] == "roll": own = Quaternion(cur, math.radians(e[1]))
            else: own = arm_q(*e)
        acc[b.name] = own @ par
        R = b.matrix_local.to_quaternion()
        pb[b.name].rotation_quaternion = R.inverted() @ (par.inverted() @ own @ par) @ R

def floor_hips(arm):
    """Move Hips so the lower foot stays at its rest height (feet on the floor)."""
    hips = arm.pose.bones.get("Hips")
    if hips is None: return
    hips.location = (0, 0, 0); bpy.context.view_layer.update()
    def low():
        zs = [(arm.matrix_world @ arm.pose.bones[n].head).z for n in ("Left_Foot", "Right_Foot") if n in arm.pose.bones]
        return min(zs)
    rest = min((arm.matrix_world @ arm.data.bones[n].head_local).z for n in ("Left_Foot", "Right_Foot"))
    dz = rest - low()
    R = arm.data.bones["Hips"].matrix_local.to_3x3().inverted()
    hips.location = R @ Vector((0, 0, dz)); bpy.context.view_layer.update()

def build_stretch_action(arm, name="stretch_test", step=20):
    if not arm.animation_data: arm.animation_data_create()
    act = bpy.data.actions.new(name); arm.animation_data.action = act
    for i, (pn, spec) in enumerate(POSES):
        f = 1 + i * step
        apply_pose(arm, spec); bpy.context.view_layer.update(); floor_hips(arm)
        for p in arm.pose.bones:
            p.keyframe_insert("rotation_quaternion", frame=f)
            p.keyframe_insert("location", frame=f)
        m = act.pose_markers.new(pn); m.frame = f
    bpy.context.scene.frame_start = 1; bpy.context.scene.frame_end = 1 + (len(POSES) - 1) * step
    return act

def pose_frame(name, step=20):
    return 1 + [p[0] for p in POSES].index(name) * step
