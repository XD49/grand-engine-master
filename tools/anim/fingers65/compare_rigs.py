# FINGERS-65: how far apart are two Mixamo skeletons of our body, at rest and through the same clip?
#   blender -b --factory-startup -P compare_rigs.py -- <old folder> <new folder> <file.fbx> [<file.fbx> ...]
# The same file names must be in both folders. A file with one frame (the T-pose) is read as the rest pose.
# Joints are matched by name without 'mixamorig:'. Distances are in mm, in the file's own world (floor at 0).
import bpy, sys, os, re, math
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; OLD, NEW, FILES = a[0], a[1], a[2:]
short = lambda n: re.sub(r"^mixamorig\d*:", "", n)

def read(path):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=path)
    arm = next(o for o in bpy.data.objects if o.type == "ARMATURE"); sc = bpy.context.scene
    W = arm.matrix_world; rest = {short(b.name): W @ b.head_local for b in arm.data.bones}
    act = arm.animation_data.action if arm.animation_data else None
    f0, f1 = (int(round(act.frame_range[0])), int(round(act.frame_range[1]))) if act else (1, 1)
    fr = []
    for f in range(f0, f1 + 1):
        sc.frame_set(f); M = {short(p.name): arm.matrix_world @ p.matrix for p in arm.pose.bones}; fr.append(M)
    return rest, fr

mm = lambda v: v.length * 1000
for name in FILES:
    (ro, fo), (rn, fn) = read(os.path.join(OLD, name)), read(os.path.join(NEW, name))
    both = [b for b in ro if b in rn]; n = min(len(fo), len(fn))
    print(f"\n== {name}: old {len(ro)} joints {len(fo)} frames, new {len(rn)} joints {len(fn)} frames, shared {len(both)}; only old: {[b for b in ro if b not in rn]}")
    print(f"{'joint':20}{'rest':>8}{'clip mean':>11}{'clip max':>10}   (mm)")
    worst = 0
    for side in ("Left", "Right"):  # the finger-length table: each joint's straight distance from the wrist joint
        for tag, r in (("old", ro), ("new", rn)):
            print(f"  {tag} {side} wrist to: " + "; ".join(f + " " + " ".join(f"{mm(r[side + 'Hand' + f + str(i)] - r[side + 'Hand']):.0f}" for i in (1, 2, 3, 4) if side + "Hand" + f + str(i) in r) for f in ("Thumb", "Index", "Middle", "Ring", "Pinky") if side + "Hand" + f + "1" in r))
    for b in both:
        d = [mm(fo[i][b].translation - fn[i][b].translation) for i in range(n)]; worst = max(worst, max(d)); print(f"{b:20}{mm(ro[b] - rn[b]):8.1f}{sum(d) / n:11.1f}{max(d):10.1f}")
    # the left hand seen from the right hand: what a two-handed grip feels
    rel = lambda M: (M["RightHand"].inverted() @ M["LeftHand"]).translation * M["RightHand"].to_scale().x
    g = [mm(rel(fo[i]) - rel(fn[i])) for i in range(n)]
    turn = lambda b: max(fo[i][b].to_quaternion().rotation_difference(fn[i][b].to_quaternion()).angle * 57.29578 for i in range(n))
    print(f"left hand seen from the right hand: mean {sum(g) / n:.1f}, max {max(g):.1f} mm; hand turn max L {turn('LeftHand'):.1f} R {turn('RightHand'):.1f} deg; worst joint {worst:.1f} mm")
    if n > 1:  # which finger joints really move in the new clip (local turn from the rest pose, degrees: least to most)
        for b in sorted(x for x in rn if re.search("Hand(Thumb|Index|Middle|Ring|Pinky)[123]$", x)):
            par = b[:-1] + str(int(b[-1]) - 1) if b[-1] != "1" else re.match("LeftHand|RightHand", b)[0]
            q = [(fn[i][par].inverted() @ fn[i][b]).to_quaternion() for i in range(n)]; q0 = q[0]
            print(f"  new {b:18} moves {max(q0.rotation_difference(x).angle for x in q) * 57.29578:6.1f} deg through the clip, bent {2 * math.degrees(math.acos(min(1, abs(q0.w)))):6.1f} deg")
