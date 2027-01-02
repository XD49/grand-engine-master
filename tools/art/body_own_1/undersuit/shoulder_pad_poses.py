# Pose sets for the SHOULDER-PAD fit and check: Mixamo rifle clips, arms raised, and the game's own exported poses
# (Coder 5's ArmatureAction from game_rifle_poses.blend, appended onto our armature: same 41 bones, same rest).
import bpy, math
from mathutils import Vector as V, Matrix
ROOT = "D:/Game Dev/Dopamine Factory/ArtSource/Characters/BaseMesh/v03/mixamo/Rifle_Pack_49/"
GAME = "D:/Game Dev/art-out/body-own-1/hands1/game_pose/game_rifle_poses.blend"
def _clip(f):
    old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=ROOT + f + ".fbx"); new = [x for x in bpy.data.objects if x not in old]
    act = next(x for x in new if x.type == "ARMATURE").animation_data.action
    for x in new: bpy.data.objects.remove(x)
    for ly in getattr(act, "layers", []):
        for st in ly.strips:
            for cb in st.channelbags:
                for fc in [fc for fc in cb.fcurves if fc.data_path.endswith(".scale")]: cb.fcurves.remove(fc)
    return act
def reset(ARM):
    if ARM.animation_data: ARM.animation_data.action = None
    for pb in ARM.pose.bones: pb.matrix_basis = Matrix()
    bpy.context.view_layer.update()
def _act(ARM, act, frame):
    def f():
        reset(ARM); ARM.animation_data_create(); ARM.animation_data.action = act; ARM.animation_data.action_slot = act.slots[0]
        bpy.context.scene.frame_set(int(frame)); bpy.context.view_layer.update()
    return f
def _up(ARM, deg):
    def f():
        reset(ARM)
        for s, d in (("Left", -deg), ("Right", deg)):
            pb = ARM.pose.bones[f"mixamorig:{s}Arm"]; h = pb.head.copy()
            pb.matrix = Matrix.Translation(h) @ Matrix.Rotation(math.radians(d), 4, ARM.matrix_world.inverted().to_3x3() @ V((0, 1, 0))) @ Matrix.Translation(-h) @ pb.matrix
            bpy.context.view_layer.update()
    return f
def poses(ARM, train=False):
    out = []
    for f, ts in (("idle", (.1, .5)), ("idle aiming", (.3, .7)), ("idle crouching aiming", (.3,)), ("run forward", (.25, .75) + ((0, .5) if train else ()))):
        a = _clip(f); r0, r1 = a.frame_range
        for t in ts: out.append((f"{f.replace('idle ', '')} {t}", _act(ARM, a, r0 + (r1 - r0) * t)))
    for d in ((30, 60, 90) if train else (60,)): out.append((f"arms up {d}", _up(ARM, d)))
    with bpy.data.libraries.load(GAME, link=False) as (src, dst): dst.actions = ["ArmatureAction"]
    g = dst.actions[0]; g.name = "game_poses"
    for n, fr in [("g aim_idle", 1), ("g stand_idle", 11)] + [(f"g jog_{i}", 21 + 10 * i) for i in range(8)] + [(f"g run_{i}", 101 + 10 * i) for i in range(8)]:
        out.append((n, _act(ARM, g, fr)))
    return out
