# BODY-OWN-1 / body-shape sliders, v2 (director 1 Jan 2027: "try again with right method"): five sets of Mixamo bones scaled, looks only.
#   blender -b <work>/UnderSuit_v04.blend -P slider_test2.py -- <render folder>
# v1 STACKED: a bone in a set also inherited its parent's scale (forearm = arm x forearm). v2: EVERY child of a scaled bone,
# inside the set too, has inherit_scale NONE, so a slider number is each bone's FINAL size (children still follow the parent's tail).
# Chest: the shoulder joints (Left/RightShoulder heads) are put back where they were, so the chest grows round fixed joints
# (the game bakes sizes into a mesh copy; joints must not drift). No helper bones: every garment is skinned to the same Mixamo bones.
import bpy, sys, os, math
from mathutils import Vector as V
OUT = sys.argv[sys.argv.index("--") + 1]; os.makedirs(OUT, exist_ok=True); sc = bpy.context.scene
HP = os.path.dirname(os.path.abspath(__file__)); CH = os.path.abspath(HP + "/../../../..") + "/ArtSource/Characters/BaseMesh"
arm = next(o for o in bpy.data.objects if o.type == "ARMATURE"); PB = arm.pose.bones; M = lambda n: "mixamorig:" + n
LR = lambda *ns: [M(s + n) for n in ns for s in ("Left", "Right")]
# slider: (bones, axes) ; axes "len" -> (1, s, 1), "girth" -> (s, 1, s), "all" -> (s, s, s)
SL = {
    "height":          [([M("Spine"), M("Spine1"), M("Spine2"), M("Neck")] + LR("UpLeg", "Leg"), "len")],
    "shoulders":       [(LR("Shoulder"), "len")],
    "chest and waist": [([M("Spine1"), M("Spine2")], "girth"), ([M("Spine")], "girth_w")],
    "arms":            [(LR("Arm", "ForeArm"), "girth")],
    "legs":            [(LR("UpLeg", "Leg"), "girth")],
}
VALS = {"height": (.92, .95, 1.05, 1.08), "shoulders": (.80, .85, 1.20, 1.25), "chest and waist": (.82, .88, 1.15, 1.22), "arms": (.80, .88, 1.18, 1.28), "legs": (.82, .88, 1.18, 1.28)}
FIX = {"chest and waist": LR("Shoulder")}
def reset():
    for pb in PB: pb.scale = (1, 1, 1); pb.bone.inherit_scale = "FULL"
def apply(name, s):
    for bones, ax in SL[name]:
        k = s if ax != "girth_w" else 1 + (s - 1) * .8                    # the waist moves a little less than the chest
        for n in bones:
            PB[n].scale = {"len": (1, k, 1), "girth": (k, 1, k), "girth_w": (k, 1, k)}[ax]
    inset = {n for bones, _ in SL[name] for n in bones}
    for n in inset:                                                     # no stacking: every child of a scaled bone keeps only its own scale
        for c in PB[n].children: c.bone.inherit_scale = "NONE"
    bpy.context.view_layer.update()
def build(name, s, run):                                                # pose first, note the fixed joints, scale, put the joints back
    reset(); pose(run); keep = {n: PB[n].head.copy() for n in FIX.get(name, [])}; apply(name, s)
    for n, h in keep.items(): m = PB[n].matrix.copy(); m.translation = h; PB[n].matrix = m; bpy.context.view_layer.update()
    if not run:                                                         # stand on the ground (shorter legs would float)
        arm.location.z = 0; bpy.context.view_layer.update(); arm.location.z = FOOT0 - (arm.matrix_world @ PB[M("LeftToeBase")].head).z; bpy.context.view_layer.update()
    else: arm.location.z = 0; bpy.context.view_layer.update()
# ---- renders: same grey world + sun as fit_undersuit3.py, orange suit
sc.render.engine = "BLENDER_EEVEE"; sc.eevee.taa_render_samples = 32; sc.view_settings.view_transform = "Standard"
w = bpy.data.worlds.new("w"); sc.world = w; w.use_nodes = True; w.node_tree.nodes["Background"].inputs[0].default_value = (.42, .43, .45, 1); w.node_tree.nodes["Background"].inputs[1].default_value = .9
l = bpy.data.objects.new("s", bpy.data.lights.new("s", "SUN")); l.data.energy = 1.6; l.data.angle = .5; l.rotation_euler = (.7, 0, -.8); sc.collection.objects.link(l)
cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); cam.data.type = "ORTHO"; sc.collection.objects.link(cam); sc.camera = cam
for m in bpy.data.materials:
    if m.use_nodes:
        for n in m.node_tree.nodes:
            if n.bl_idname == "ShaderNodeMix" and n.blend_type == "MULTIPLY": n.inputs["B"].default_value = (1.72, .60, .10, 1)
def shot(name, t, az=20, osz=2.1, rx=420, ry=640, el=.12):
    a = math.radians(az); d = V((math.sin(a), -math.cos(a), el)).normalized(); cam.location = V(t) + d * 8; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); cam.data.ortho_scale = osz
    sc.render.resolution_x, sc.render.resolution_y = rx, ry; sc.render.filepath = f"{OUT}/{name}.png"; bpy.ops.render.render(write_still=True)
# run pose from Coder 5's clip, scale keys stripped so the sliders hold
old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f"{CH}/v03/mixamo/Rifle_Pack_49/run forward.fbx")
new = [o for o in bpy.data.objects if o not in old]; RUN = next(o for o in new if o.type == "ARMATURE").animation_data.action
for o in new: o.hide_render = True
def fcurves(a):
    if hasattr(a, "fcurves"): return a.fcurves
    return [fc for ly in a.layers for st in ly.strips for cb in st.channelbags for fc in cb.fcurves]
def strip_scale(a):
    for ly in getattr(a, "layers", []):
        for st in ly.strips:
            for cb in st.channelbags:
                for fc in [fc for fc in cb.fcurves if fc.data_path.endswith(".scale")]: cb.fcurves.remove(fc)
    if hasattr(a, "fcurves"):
        for fc in [fc for fc in a.fcurves if fc.data_path.endswith(".scale")]: a.fcurves.remove(fc)
strip_scale(RUN); r0, r1 = RUN.frame_range; FR = int(r0 + (r1 - r0) * .1)
def pose(run):
    if run: arm.animation_data_create(); arm.animation_data.action = RUN; arm.animation_data.action_slot = RUN.slots[0]; sc.frame_set(FR)
    else:
        if arm.animation_data: arm.animation_data.action = None
        for pb in PB: pb.rotation_quaternion = (1, 0, 0, 0); pb.location = (0, 0, 0)
        sc.frame_set(1)
    bpy.context.view_layer.update()
def hips(): h = arm.matrix_world @ PB[M("Hips")].head; return (h.x, h.y, .92)
reset(); pose(False); FOOT0 = (arm.matrix_world @ PB[M("LeftToeBase")].head).z
reset(); pose(False); shot("base_t", (0, 0, .92)); print("HEIGHT 1.0", round((arm.matrix_world @ PB[M("Head")].tail).z, 3)); pose(True); shot("base_run", hips())
CL = {"shoulders": [("front", (0, 0, 1.30), 0, .95)], "chest and waist": [("front", (0, 0, 1.22), 0, .95), ("side", (0, 0, 1.22), 90, .95)],
      "arms": [("arm", (.45, 0, 1.43), 0, .75), ("wrist", (.70, 0, 1.43), 10, .30)], "legs": [("front", (0, 0, .62), 0, 1.15), ("side", (0, 0, .62), 90, 1.15)], "height": []}
for i, name in enumerate(SL):
    for j, v in enumerate(VALS[name] + (1.0,)):
        tag = f"s{i}_{j}" if v != 1.0 else f"s{i}_b"
        build(name, v, False)
        if v != 1.0: shot(f"{tag}_t", (0, 0, .92))
        for cn, t, az, osz in CL[name]: shot(f"{tag}_{cn}", t, az, osz, 420, 420, .04)
        if name == "height": print("HEIGHT T", v, round((arm.matrix_world @ PB[M("Head")].tail).z, 3), "hip", round((arm.matrix_world @ PB[M("LeftUpLeg")].head).z, 3), "shoulder", round((arm.matrix_world @ PB[M("LeftArm")].head).z, 3))
        if name == "chest and waist": print("SHOULDER JOINT", v, [tuple(round(c, 4) for c in (arm.matrix_world @ PB[n].head)) for n in (M("LeftShoulder"), M("LeftArm"))])
        if v == 1.0: continue
        build(name, v, True); shot(f"{tag}_run", hips())
print("SLIDERS2 DONE", VALS)
