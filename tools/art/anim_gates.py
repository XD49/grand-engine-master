# ANIM-1 gate renders. Run: blender -b <body.blend> --python tools/art/anim_gates.py -- gate=1|2|2c|f1|f2 tag=A out=<dir>
import bpy, sys, os, math
sys.path.insert(0, os.path.dirname(__file__)); import anim_lib as L
args = dict(a.split("=", 1) for a in sys.argv[sys.argv.index("--") + 1:])
out = os.path.abspath(args["out"]); tag = args["tag"]; os.makedirs(out, exist_ok=True)
arm = bpy.data.objects["Armature"]
meshes = [o for o in bpy.data.objects if o.type == "MESH" and o.name != "BoneViz"]
for m in meshes:
    for md in m.modifiers:
        if md.type == "ARMATURE": md.show_viewport = True; md.show_render = True
cam = L.setup_render((560, 760))
sc = bpy.context.scene; sc.eevee.taa_render_samples = 16
if args["gate"] == "1":
    if arm.animation_data: arm.animation_data.action = None
    for p in arm.pose.bones: p.rotation_quaternion = (1, 0, 0, 0); p.location = (0, 0, 0)
    viz = L.bone_sticks(arm, r=0.014)
    for v in ("front", "side"):
        L.aim(cam, v, (0, 0, 0.92), 2.0)
        viz.hide_render = True; [setattr(m, "hide_render", False) for m in meshes]; sc.render.film_transparent = False
        L.render(f"{out}/{tag}_g1_{v}_mesh.png")
        viz.hide_render = False; [setattr(m, "hide_render", True) for m in meshes]; sc.render.film_transparent = True
        L.render(f"{out}/{tag}_g1_{v}_bones.png")
elif args["gate"] == "2c":
    from mathutils import Vector
    act = bpy.data.actions["stretch_test"]; arm.animation_data.action = act
    try: arm.animation_data.action_slot = act.slots[0]
    except Exception: pass
    sc.render.resolution_x, sc.render.resolution_y = 520, 520
    CL = [("arms_up", "Left_UpperArm", (0.5, -1, 0.1), 0.85), ("arms_forward", "Left_UpperArm", (1, -0.3, 0.6), 0.85),
          ("elbow_bent", "Left_LowerArm", (1, -0.2, 0.15), 0.8), ("wrist_turn", "Left_Hand", (0.6, -0.7, 0.8), 0.6),
          ("deep_squat", "Left_LowerLeg", (1, -0.35, 0.2), 1.0), ("high_knee", "Left_UpperLeg", (0.8, -1, 0.15), 0.9),
          ("spine_twist", "Spine", (0.6, -1, 0.2), 0.95), ("head_turn", "Neck", (0.7, -1, 0.3), 0.7)]
    for pn, bn, d, scl in CL:
        sc.frame_set(L.pose_frame(pn)); bpy.context.view_layer.update()
        tgt = arm.matrix_world @ arm.pose.bones[bn].head
        cam.data.ortho_scale = scl
        cam.location = tgt + Vector(d).normalized() * 5
        cam.rotation_euler = (tgt - cam.location).to_track_quat("-Z", "Y").to_euler()
        L.render(f"{out}/{tag}_g2c_{pn}.png")
elif args["gate"] == "f1":
    # feet close-up at rest: mesh, and the bones on their own (transparent) to lay over it
    if arm.animation_data: arm.animation_data.action = None
    for p in arm.pose.bones: p.rotation_quaternion = (1, 0, 0, 0); p.location = (0, 0, 0)
    viz = L.bone_sticks(arm, r=0.008)
    sc.render.resolution_x, sc.render.resolution_y = 560, 420
    for v, tgt, scl in (("front", (0, -0.05, 0.16), 0.75), ("side", (0.19, -0.06, 0.16), 0.56)):
        L.aim(cam, v, tgt, scl)
        viz.hide_render = True; [setattr(m, "hide_render", False) for m in meshes]; sc.render.film_transparent = False
        L.render(f"{out}/{tag}_f1_{v}_mesh.png")
        viz.hide_render = False; [setattr(m, "hide_render", True) for m in meshes]; sc.render.film_transparent = True
        L.render(f"{out}/{tag}_f1_{v}_bones.png")
elif args["gate"] == "f2":
    # ankle / toe poses (left foot), then squat + high knee from the stretch test for the coat and the mask
    from mathutils import Vector
    if arm.animation_data: arm.animation_data.action = None
    X, Y = Vector((1, 0, 0)), Vector((0, 1, 0))
    FP = [("ankle_up", {"Left_Foot": (X, -30)}), ("ankle_down", {"Left_Foot": (X, 40)}),
          ("toes_bend", {"Left_Foot": (X, 15), "Left_Toes": (X, -45)}), ("ankle_roll", {"Left_Foot": (Y, 25)})]
    sc.render.resolution_x, sc.render.resolution_y = 480, 420
    for pn, spec in FP:
        L.apply_pose(arm, spec); bpy.context.view_layer.update()
        L.aim(cam, "side" if pn != "ankle_roll" else "front", (0.19, -0.06, 0.15) if pn != "ankle_roll" else (0.19, -0.06, 0.15), 0.6)
        L.render(f"{out}/{tag}_f2_{pn}.png")
    act = bpy.data.actions["stretch_test"]; arm.animation_data.action = act
    try: arm.animation_data.action_slot = act.slots[0]
    except Exception: pass
    sc.render.resolution_x, sc.render.resolution_y = 480, 640
    for pn in ("deep_squat", "high_knee"):
        sc.frame_set(L.pose_frame(pn)); bpy.context.view_layer.update()
        for v in ("front", "q"):
            L.aim(cam, v, (0, 0, 0.82), 1.9); L.render(f"{out}/{tag}_f2_{pn}_{v}.png")
else:
    act = bpy.data.actions["stretch_test"]; arm.animation_data.action = act
    try: arm.animation_data.action_slot = act.slots[0]
    except Exception: pass
    for pn, _ in L.POSES:
        sc.frame_set(L.pose_frame(pn))
        for v in ("q", "q2"):
            L.aim(cam, v, (0, 0, 0.85), 2.3)
            L.render(f"{out}/{tag}_g2_{pn}_{v}.png")
