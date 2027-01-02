# FINGERS-65: does a hand really turn another way in the new clip, or does only its bone have another axis?
# Each joint's turn is taken from its own rest pose, so a bone that merely points elsewhere at rest gives 0.
#   blender -b --factory-startup -P hand_turn.py -- <old folder> <new folder> <file.fbx> [...]
import bpy, sys, os, re, math
a = sys.argv[sys.argv.index("--") + 1:]
def read(path):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=path)
    arm = next(o for o in bpy.data.objects if o.type == "ARMATURE"); W = arm.matrix_world; n = lambda b: re.sub(r"^mixamorig\d*:", "", b.name)
    f0, f1 = (int(round(x)) for x in arm.animation_data.action.frame_range); rest = {n(b): (W @ b.matrix_local).to_quaternion() for b in arm.data.bones}; fr = []
    for f in range(f0, f1 + 1): bpy.context.scene.frame_set(f); fr.append({n(p): (W @ p.matrix).to_quaternion() for p in arm.pose.bones})
    return rest, fr, [o.name for o in bpy.data.objects if o.type == "MESH"]
ang = lambda p, q: math.degrees(2 * math.acos(min(1, abs(p.dot(q)))))
for name in a[2:]:
    (ro, fo, mo), (rn, fn, mn) = read(os.path.join(a[0], name)), read(os.path.join(a[1], name)); k = min(len(fo), len(fn)); print(f"TURN == {name}, skin in the files: {mo} {mn}")
    for b in ("LeftArm", "LeftForeArm", "LeftHand", "RightArm", "RightForeArm", "RightHand", "Spine2", "Head", "LeftHandIndex1", "RightHandIndex1"):
        d = [ang(fo[i][b] @ ro[b].inverted(), fn[i][b] @ rn[b].inverted()) for i in range(k)]
        print(f"TURN {b:16} bone axis apart at rest {ang(ro[b], rn[b]):5.1f} deg; real turn apart: mean {sum(d) / k:4.1f}, max {max(d):4.1f} deg")
