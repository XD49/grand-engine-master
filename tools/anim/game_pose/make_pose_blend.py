# The game's own rifle poses for Art: reads the json CwProbeSuit writes (-cwPoseOut) and lays them as keys on the suit's armature, with the rifle beside it.
# Run: blender -b --factory-startup -P make_pose_blend.py -- <poses.json> <out.blend> <skinned fbx> [more skinned fbx on the same 41 bones]
import bpy, sys, json
from mathutils import Matrix, Vector
src, out, *fbx = sys.argv[sys.argv.index("--") + 1:]
D = json.load(open(src)); C = Matrix(((-1, 0, 0, 0), (0, 0, -1, 0), (0, 1, 0, 0), (0, 0, 0, 1)))     # Unity (right, up, ahead) to Blender (-X, -Y ahead, Z up)
mat = lambda m: Matrix([[m[f"e{r}{c}"] for c in range(4)] for r in range(4)])
bpy.ops.wm.read_factory_settings(use_empty=True); arms = []
for f in fbx:
    had = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=f, use_anim=False); new = [o for o in bpy.data.objects if o not in had]
    a = next(o for o in new if o.type == "ARMATURE")
    if arms:                                                   # every later piece goes onto the first armature
        for o in new:
            if o.type == "MESH":
                w = o.matrix_world.copy(); o.parent = arms[0]; o.matrix_world = w
                for m in o.modifiers:
                    if m.type == "ARMATURE": m.object = arms[0]
        bpy.data.objects.remove(a)
    else: arms.append(a)
arm = arms[0]; W = arm.matrix_world.copy(); Wi = W.inverted(); rest = {n: C @ mat(m) @ C.inverted() for n, m in zip(D["bones"], D["rest"])}
off = max((W @ arm.data.bones[n].head_local - rest[n].translation).length for n in rest); print(f"GAMEPOSE rest: no joint more than {off*1000:.2f} mm from the game's"); assert off < 0.002 and len(rest) == len(arm.data.bones), (off, len(rest), len(arm.data.bones))
parts = []
for p in D["parts"]:
    v = [(-q["x"], -q["z"], q["y"]) for q in p["at"]]; t = p["tris"]; me = bpy.data.meshes.new("rifle_" + p["name"]); me.from_pydata(v, [], [(t[i], t[i+2], t[i+1]) for i in range(0, len(t), 3)]); o = bpy.data.objects.new(me.name, me); bpy.context.scene.collection.objects.link(o); o.rotation_mode = "QUATERNION"; parts.append(o)
depth = lambda b: 0 if b.parent is None else 1 + depth(b.parent); order = sorted(arm.pose.bones, key=lambda b: depth(b.bone)); worst = 0
for b in order: b.rotation_mode = "QUATERNION"
for i, pose in enumerate(D["poses"]):
    fr = 1 + i * 10; bpy.context.scene.frame_set(fr); bpy.context.scene.timeline_markers.new(pose["name"], frame=fr); want = {n: C @ mat(m) @ C.inverted() for n, m in zip(D["bones"], pose["bones"])}
    for b in order:
        b.matrix = Wi @ (want[b.name] @ rest[b.name].inverted()) @ W @ b.bone.matrix_local; bpy.context.view_layer.update()
        for k in ("location", "rotation_quaternion", "scale"): b.keyframe_insert(k, frame=fr)
    worst = max(worst, max((W @ b.head - want[b.name].translation).length for b in order))
    for o, m in zip(parts, pose["parts"]):
        o.matrix_world = C @ mat(m) @ C.inverted()
        for k in ("location", "rotation_quaternion", "scale"): o.keyframe_insert(k, frame=fr)
    bpy.context.view_layer.update(); h = W @ arm.pose.bones["mixamorig:LeftHand"].head; k = W @ arm.pose.bones["mixamorig:LeftHandIndex1"].head; mid = (h + k) / 2
    gap = min((o.matrix_world @ v.co - mid).length for o in parts for v in o.data.vertices) if parts else -1
    print(f"GAMEPOSE frame {fr} {pose['name']}: left palm's middle bone point is {gap*100:.1f} cm from the nearest point of the rifle")
assert parts, "no rifle in the poses"; print(f"GAMEPOSE poses: no joint more than {worst*1000:.2f} mm from the game's")
bpy.context.scene.frame_start = 1; bpy.context.scene.frame_end = 1 + (len(D["poses"]) - 1) * 10; bpy.context.scene.frame_set(1)
def holds(act):
    for l in getattr(act, "layers", []):
        for s in l.strips:
            for bag in s.channelbags: yield from bag.fcurves
    if not hasattr(act, "layers"): yield from act.fcurves
for a in bpy.data.actions:
    for c in holds(a):
        for k in c.keyframe_points: k.interpolation = "CONSTANT"
bpy.ops.wm.save_as_mainfile(filepath=out); print("GAMEPOSE saved", out)
