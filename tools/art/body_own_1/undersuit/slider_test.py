# BODY-OWN-1 / body-shape sliders (director 2027-01-01): five sets of Mixamo bones scaled, looks only.
#   blender -b <work>/UnderSuit_v03.blend -P slider_test.py -- <render folder>
# Each slider scales a SET of bones. Length = bone Y, girth = bone X and Z. Bones outside the set keep their own size:
# in Blender their inherit_scale is "NONE" (they still follow the parent's tail). In Unity that is "scale the set, counter-scale
# the first child outside it" (Coder 5's side). No helper bones: every garment is skinned to the same Mixamo bones, so it follows.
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
RANGE = {"height": (.92, 1.08), "shoulders": (.80, 1.25), "chest and waist": (.85, 1.18), "arms": (.82, 1.25), "legs": (.85, 1.22)}
def reset():
    for pb in PB: pb.scale = (1, 1, 1); pb.bone.inherit_scale = "FULL"
def apply(name, s):
    for bones, ax in SL[name]:
        k = s if ax != "girth_w" else 1 + (s - 1) * .8                    # the waist moves a little less than the chest
        for n in bones:
            PB[n].scale = {"len": (1, k, 1), "girth": (k, 1, k), "girth_w": (k, 1, k)}[ax]
    inset = {n for bones, _ in SL[name] for n in bones}
    for n in inset:                                                     # children outside the set keep their own size
        for c in PB[n].children:
            if c.name not in inset: c.bone.inherit_scale = "NONE"
    bpy.context.view_layer.update()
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
reset(); pose(False); shot("base_t", (0, 0, .92)); pose(True); shot("base_run", hips())
for i, name in enumerate(SL):
    for j, s in enumerate(RANGE[name]):
        reset(); apply(name, s); pose(False); shot(f"s{i}_{j}_t", (0, 0, .92)); pose(True); shot(f"s{i}_{j}_run", hips())
        if name in ("shoulders", "arms"): pose(False); shot(f"s{i}_{j}_close", (.22, -.02, 1.38), 25, .7, 420, 420)
        if name in ("legs", "chest and waist"): pose(True); shot(f"s{i}_{j}_close", (hips()[0], hips()[1], 1.0), 20, .9, 420, 420)
print("SLIDERS DONE", RANGE)
