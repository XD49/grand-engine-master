# Stage 0 raiders with hand-keyed anims for M1: Siphon (1.3 m, 3 hp) and Glowplug (~3 m long, 10 hp) at the ladder sizes.
# Office Art 3D, 2026-12-04 (road map M1, Art 3D NOW: "Siphon, Glowplug ... at the ladder sizes with pivots", G with the
# run/attack/hit/death anims needed to read the fight). Rough on purpose: they only need to read in the fight.
# Rig: rigid grey box. Every moving part is its own mesh, bone-parented to a bone at its pivot (no skinning), so the FBX
# imports as a Generic rig with one take per clip. Clips are in place (the code moves the root), 30 fps.
#   Siphon   Run 12 f loop | Attack 24 f (0.3 s wind-up tell, lunge, bite, back off) | Hit 9 f | Death 30 f
#   Glowplug Run 15 f loop | Attack 30 f (crouch + tip pulse tell, pounce, lance strike) | Hit 9 f | Death 30 f
# Run: blender -b --factory-startup --python tools/blender/make_raiders_anim_s0.py
# Output: ArtSource/Creatures/<Name>/PH_<Name>_s0_v02.{blend,fbx}, renders/anim_s0_v02/ frames (composed by
#         tools/blender/compose_raiders_anim_s0.py). Never overwrites; v01 files are kept.
import bpy, math, os, sys
from mathutils import Vector, Matrix

sys.path.insert(0, os.path.dirname(__file__))
import make_board_visuals as V
import make_creatures_s0 as Cr
R = V.R

VER = "v02"; FPS = 30
BASE = Cr.BASE
for nm in ("Siphon", "Glowplug"):
    p = os.path.join(BASE, nm, "PH_%s_s0_%s.fbx" % (nm, VER))
    if os.path.exists(p): sys.exit("exists: never overwrite " + p)

Cr.JOBS.update({
    "GpHide":  ("#6A2E28", 0),    # enemy body, rust red (colour plan)
    "GpDark":  ("#4A221E", 0),
    "GpSteel": ("#6E6A66", 0),    # the spark-plug head
    "GpTip":   ("#FF7040", 2.5),  # tip + eyes: enemy light / the tell (orange; danger red stays the Knocker's)
})
part, empty, frustum, gem = Cr.part, Cr.empty, Cr.frustum, Cr.gem

# ---------------- Glowplug: low long hound, spark-plug lance head; tip of the lance to the tail tip ~3.0 m ----------------
def glowplug():
    root = empty("PH_Glowplug", (0, 0, 0), size=0.3)
    body = part("Body", [Cr.frustum((0, 0.05, 0.42), (0, 0.05, 0.86), 0.5, 1.4, 0.4, 1.3)],   # torso 1.4 long, 0.5 wide
                "GpHide", (0, 0, 0.64), root)
    # shoulders higher than the hips: a wedge on the front half
    part("Shoulder", [Cr.frustum((0, -0.42, 0.62), (0, -0.42, 0.95), 0.6, 0.5, 0.42, 0.42)], "GpHide", (0, -0.42, 0.62), body)
    fins = [Cr.frustum((0, y, 0.86 + 0.06 * (i < 3)), (0, y + 0.06, 1.0 + 0.06 * (i < 3)), 0.03, 0.16, 0.03, 0.06) for i, y in enumerate((-0.5, -0.3, -0.1, 0.1, 0.3, 0.5))]
    part("Fins", fins, "GpDark", (0, 0, 0.9), body)
    neck = part("Neck", [R.p_cyl((0, -0.6, 0.8), (0, -0.82, 0.84), 0.15, 6)], "GpDark", (0, -0.6, 0.8), body)
    head = part("Head", [R.p_cyl((0, -0.8, 0.84), (0, -1.12, 0.84), 0.17, 6),               # hex body
                         R.p_cyl((0, -1.12, 0.84), (0, -1.42, 0.83), 0.1, 6, r2=0.07)],     # insulator
                "GpSteel", (0, -0.8, 0.84), neck)
    part("Tip", [R.p_cyl((0, -1.42, 0.83), (0, -1.55, 0.82), 0.045, 6, r2=0.02)], "GpTip", (0, -1.42, 0.83), head)   # the tell: pulses before the pounce
    part("Eyes", [R.p_box((-0.13, -0.98, 0.95), (-0.06, -0.92, 0.99)), R.p_box((0.06, -0.98, 0.95), (0.13, -0.92, 0.99))], "GpTip", (0, -0.95, 0.97), head)
    t1 = part("Tail1", [R.p_cyl((0, 0.74, 0.74), (0, 1.12, 0.7), 0.05, 6, r2=0.035)], "GpDark", (0, 0.74, 0.74), body)
    part("Tail2", [R.p_cyl((0, 1.12, 0.7), (0, 1.45, 0.6), 0.035, 6, r2=0.02)], "GpDark", (0, 1.12, 0.7), t1)
    for nm, sx, y, back in (("FL", -1, -0.45, False), ("FR", 1, -0.45, False), ("BL", -1, 0.55, True), ("BR", 1, 0.55, True)):
        hip = Vector((0.27 * sx, y, 0.6)); knee = Vector((0.33 * sx, y + (0.16 if back else -0.06), 0.32)); foot = Vector((0.33 * sx, y + (-0.04 if back else 0.02), 0.0))
        up = part("Leg%s_U" % nm, [R.p_cyl(hip, knee, 0.07, 6, r2=0.05)], "GpDark", hip, body)
        part("Leg%s_L" % nm, [R.p_cyl(knee, foot, 0.045, 6, r2=0.03)], "GpSteel", knee, up)          # piston shin
    return root, dict(kind="box", sx=0.8, sy=1.8, sz=0.9, cz=0.45)     # wire = today's code box (1.8 long); the ladder size is ~3 m

def siphon():
    return Cr.siphon()

# ---------------- rigid rig: a bone at every moving part's pivot ----------------
def rig(root, bone_names, name):
    bpy.context.view_layer.update()
    objs = Cr.tree(root)
    wm = {o: o.matrix_world.copy() for o in objs}
    arm_d = bpy.data.armatures.new(name + "_Arm"); arm = bpy.data.objects.new(name + "_Rig", arm_d)
    bpy.context.scene.collection.objects.link(arm)
    bpy.context.view_layer.objects.active = arm; arm.select_set(True)
    bpy.ops.object.mode_set(mode="EDIT")
    eb = arm_d.edit_bones
    rb = eb.new("Root"); rb.head = (0, 0, 0); rb.tail = (0, 0, 0.15)
    def bone_parent(o):
        p = o.parent
        while p is not None and p.name not in bone_names: p = p.parent
        return p.name if p is not None else "Root"
    for o in objs:
        if o.name in bone_names:
            b = eb.new(o.name); h = wm[o].translation; b.head = h; b.tail = h + Vector((0, 0, 0.12)); b.roll = 0
    for o in objs:
        if o.name in bone_names: eb[o.name].parent = eb[bone_parent(o)]
    bpy.ops.object.mode_set(mode="OBJECT")
    plan = {}
    for o in objs:          # decide every parent BEFORE re-parenting anything
        if o is root: continue
        p = o.parent
        if o.name in bone_names or p is root or p.name in bone_names:
            plan[o] = o.name if o.name in bone_names else bone_parent(o)      # onto a bone
        else:
            plan[o] = None                                                     # keeps its object parent (e.g. Sack under Socket_Sack)
    for o in objs:
        if o is root or plan[o] is None: continue
        o.parent = arm; o.parent_type = "BONE"; o.parent_bone = plan[o]
        o.matrix_world = wm[o]
    for o in objs:
        if o is not root and plan[o] is None: o.matrix_world = wm[o]
        if o.name == "Sack": o.hide_render = True        # the code shows it when the Siphon carries ore (ShowSack)
    for o in objs:
        if o.type == "MESH": o.name = o.name + "_Mesh"; o.data.name = o.name
    bpy.data.objects.remove(root, do_unlink=True)
    arm.name = name; arm_d.display_type = "STICK"
    for pb in arm.pose.bones: pb.rotation_mode = "XYZ"
    return arm

# key in WORLD terms: bones point +Z with roll 0, so bone X = world X, bone Y = world Z, bone Z = world -Y
def K(arm, bone, f, loc=(0, 0, 0), rot=(0, 0, 0)):
    pb = arm.pose.bones[bone]; x, y, z = loc; rx, ry, rz = (math.radians(a) for a in rot)
    pb.location = (x, z, -y); pb.rotation_euler = (rx, rz, -ry)
    pb.keyframe_insert("location", frame=f); pb.keyframe_insert("rotation_euler", frame=f)

def action(arm, nm, n, keys, loop):
    act = bpy.data.actions.new(nm); act.use_fake_user = True
    arm.animation_data_create(); arm.animation_data.action = act
    for pb in arm.pose.bones: pb.location = (0, 0, 0); pb.rotation_euler = (0, 0, 0)
    bones = {b for (b, *_r) in keys}
    for b in bones:          # rest key at both ends so untouched channels hold still
        K(arm, b, 0); K(arm, b, n)
    for (b, f, loc, rot) in keys: K(arm, b, f, loc, rot)
    act.frame_range = (0, n); act.use_frame_range = True
    act["loop"] = loop
    return act

def ease(t): return 0.5 - 0.5 * math.cos(math.pi * t)

def siphon_clips(arm):
    A = []
    # Run: 12 f gallop-trot, diagonal pairs, bob twice per cycle
    k = []
    for f in range(0, 13, 3):
        s = math.sin(2 * math.pi * f / 12)
        k += [("Body", f, (0, 0, 0.05 * abs(math.cos(2 * math.pi * f / 12))), (4 * s, 0, 0)),
              ("Leg_FL", f, (0, 0, 0), (32 * s, 0, 0)), ("Leg_BR", f, (0, 0, 0), (32 * s, 0, 0)),
              ("Leg_FR", f, (0, 0, 0), (-32 * s, 0, 0)), ("Leg_BL", f, (0, 0, 0), (-32 * s, 0, 0)),
              ("Stalk", f, (0, 0, 0), (-10 * s, 0, 0)), ("Tube", f, (0, 0, 0), (8 * s, 0, 0))]
    A.append(action(arm, "Siphon_Run", 12, k, True))
    # Attack: wind-up (the tell) 0-9 = 0.3 s, lunge 9-13, bite hold 13-17, back off 17-24
    k = [("Body", 9, (0, 0.14, 0.04), (-12, 0, 0)), ("Tube", 9, (0, 0, 0), (-40, 0, 0)), ("Stalk", 9, (0, 0, 0), (15, 0, 0)),
         ("Leg_FL", 9, (0, 0, 0), (-15, 0, 0)), ("Leg_FR", 9, (0, 0, 0), (-15, 0, 0)), ("Leg_BL", 9, (0, 0, 0), (20, 0, 0)), ("Leg_BR", 9, (0, 0, 0), (20, 0, 0)),
         ("Body", 13, (0, -0.38, -0.04), (16, 0, 0)), ("Tube", 13, (0, 0, 0), (35, 0, 0)), ("Stalk", 13, (0, 0, 0), (-20, 0, 0)),
         ("Leg_FL", 13, (0, 0, 0), (35, 0, 0)), ("Leg_FR", 13, (0, 0, 0), (35, 0, 0)), ("Leg_BL", 13, (0, 0, 0), (-30, 0, 0)), ("Leg_BR", 13, (0, 0, 0), (-30, 0, 0)),
         ("Body", 17, (0, -0.34, -0.05), (14, 0, 0)), ("Tube", 17, (0, 0, 0), (42, 0, 0)),
         ("Body", 21, (0, 0.1, 0.02), (-4, 0, 0)), ("Tube", 21, (0, 0, 0), (-5, 0, 0))]
    A.append(action(arm, "Siphon_Attack", 24, k, False))
    k = [("Body", 2, (0, 0.12, 0.03), (-14, 0, 9)), ("Stalk", 3, (0, 0, 0), (25, 0, 0)), ("Tube", 2, (0, 0, 0), (-20, 0, 0)), ("Body", 5, (0, 0.04, 0), (-4, 0, 2))]
    A.append(action(arm, "Siphon_Hit", 9, k, False))
    k = [("Body", 8, (0, 0.08, 0.1), (-22, 0, 0)), ("Stalk", 8, (0, 0, 0), (20, 0, 0)),
         ("Body", 18, (0.15, 0, -0.28), (0, 85, 0)), ("Stalk", 18, (0, 0, 0), (70, 0, 0)), ("Tube", 18, (0, 0, 0), (40, 0, 0)),
         ("Leg_FL", 18, (0, 0, 0), (60, 0, 0)), ("Leg_FR", 18, (0, 0, 0), (55, 0, 0)), ("Leg_BL", 18, (0, 0, 0), (-50, 0, 0)), ("Leg_BR", 18, (0, 0, 0), (-60, 0, 0)),
         ("Body", 30, (0.15, 0, -0.3), (0, 90, 0)), ("Stalk", 30, (0, 0, 0), (75, 0, 0)), ("Tube", 30, (0, 0, 0), (40, 0, 0)),
         ("Leg_FL", 30, (0, 0, 0), (60, 0, 0)), ("Leg_FR", 30, (0, 0, 0), (55, 0, 0)), ("Leg_BL", 30, (0, 0, 0), (-50, 0, 0)), ("Leg_BR", 30, (0, 0, 0), (-60, 0, 0))]
    A.append(action(arm, "Siphon_Death", 30, k, False))
    return A

def glowplug_clips(arm):
    A = []
    legs = ("FL", "FR", "BL", "BR"); ph = dict(FL=0.0, FR=0.12, BL=0.5, BR=0.62)    # rotary gallop
    k = []
    for f in range(0, 16, 3):
        t = f / 15
        k += [("Body", f, (0, 0, 0.06 * math.sin(2 * math.pi * t * 2) ** 2), (5 * math.sin(2 * math.pi * t), 0, 0)),
              ("Tail1", f, (0, 0, 0), (0, 0, 15 * math.sin(2 * math.pi * t))), ("Tail2", f, (0, 0, 0), (0, 0, 20 * math.sin(2 * math.pi * t - 0.8))),
              ("Neck", f, (0, 0, 0), (-4 * math.sin(2 * math.pi * t), 0, 0))]
        for l in legs:
            s = math.sin(2 * math.pi * (t + ph[l]))
            k += [("Leg%s_U" % l, f, (0, 0, 0), (40 * s, 0, 0)), ("Leg%s_L" % l, f, (0, 0, 0), (-25 * max(0, s) if l[0] == "F" else 30 * max(0, -s), 0, 0))]
    A.append(action(arm, "Glowplug_Run", 15, k, True))
    # Attack: crouch + tip pulse (the tell) 0-10, pounce 10-16, strike 16-20, recover 20-30
    k = [("Body", 10, (0, 0.15, -0.16), (8, 0, 0)), ("Neck", 10, (0, 0, 0), (6, 0, 0))]
    k += [("Leg%s_U" % l, 10, (0, 0, 0), ((-30 if l[0] == "F" else 35), 0, 0)) for l in legs]
    k += [("Leg%s_L" % l, 10, (0, 0, 0), ((40 if l[0] == "F" else -45), 0, 0)) for l in legs]
    k += [("Tip", 4, (0, 0, 0), (0, 0, 0)), ("Tip", 7, (0, -0.03, 0), (0, 0, 0)), ("Tip", 10, (0, -0.05, 0), (0, 0, 0))]
    k += [("Body", 16, (0, -0.9, 0.38), (-10, 0, 0)), ("Neck", 16, (0, 0, 0), (-8, 0, 0))]
    k += [("Leg%s_U" % l, 16, (0, 0, 0), ((55 if l[0] == "F" else -55), 0, 0)) for l in legs]
    k += [("Leg%s_L" % l, 16, (0, 0, 0), (0, 0, 0)) for l in legs]
    k += [("Body", 20, (0, -1.3, 0.05), (12, 0, 0)), ("Neck", 20, (0, -0.1, 0), (14, 0, 0)), ("Tip", 20, (0, -0.05, 0), (0, 0, 0)),
          ("Body", 26, (0, -0.4, 0), (2, 0, 0)), ("Tip", 26, (0, 0, 0), (0, 0, 0))]
    A.append(action(arm, "Glowplug_Attack", 30, k, False))
    k = [("Body", 2, (0, 0.18, 0.04), (-8, 0, 10)), ("Neck", 2, (0, 0, 0), (-18, 0, 15)), ("Tail1", 3, (0, 0, 0), (20, 0, 0)), ("Body", 5, (0, 0.06, 0), (-2, 0, 3))]
    A.append(action(arm, "Glowplug_Hit", 9, k, False))
    k = [("Body", 8, (0, 0.1, 0.12), (-14, 0, 0)), ("Neck", 8, (0, 0, 0), (-25, 0, 0))]
    k += [("Leg%s_U" % l, 16, (0, 0, 0), ((50 if l[0] == "F" else -40), 0, 0)) for l in legs]
    k += [("Leg%s_L" % l, 16, (0, 0, 0), ((-60 if l[0] == "F" else 60), 0, 0)) for l in legs]
    k += [("Body", 16, (0, 0, -0.3), (6, 0, 0)), ("Body", 24, (0.2, 0, -0.34), (0, -80, 0)), ("Neck", 24, (0, 0, 0), (25, 0, 20)),
          ("Tail1", 24, (0, 0, 0), (25, 0, 0)), ("Tail2", 24, (0, 0, 0), (30, 0, 0)),
          ("Body", 30, (0.2, 0, -0.36), (0, -88, 0)), ("Neck", 30, (0, 0, 0), (30, 0, 22)), ("Tail1", 30, (0, 0, 0), (25, 0, 0)), ("Tail2", 30, (0, 0, 0), (30, 0, 0))]
    k += [(b, 30, (0, 0, 0), r) for (b, f, l_, r) in k if f == 16 and b.startswith("Leg")]
    A.append(action(arm, "Glowplug_Death", 30, k, False))
    return A

SPEC = {
    "Siphon": (siphon, ["Body", "Leg_FL", "Leg_FR", "Leg_BL", "Leg_BR", "Tube", "Stalk"], siphon_clips,
               dict(cam=(3.2, -2.6, 1.5), look=(0, -0.2, 0.55), lens=42)),
    "Glowplug": (glowplug, ["Body", "Neck", "Head", "Tip", "Tail1", "Tail2"] + ["Leg%s_%s" % (l, s) for l in ("FL", "FR", "BL", "BR") for s in ("U", "L")],
                 glowplug_clips, dict(cam=(5.4, -4.2, 2.2), look=(0, -0.5, 0.6), lens=42)),
}

def export(arm, path):
    bpy.ops.object.select_all(action="DESELECT")
    arm.select_set(True)
    for o in arm.children_recursive: o.select_set(True)
    arm.animation_data.action = None
    bpy.ops.export_scene.fbx(filepath=path, use_selection=True, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y",
                             object_types={"ARMATURE", "EMPTY", "MESH"}, add_leaf_bones=False, primary_bone_axis="Y", secondary_bone_axis="X",
                             bake_anim=True, bake_anim_use_all_actions=True, bake_anim_use_nla_strips=False, bake_anim_force_startend_keying=True,
                             bake_anim_simplify_factor=0.0)
    print("EXPORTED", path, flush=True)

def tris(arm):
    n = 0
    for o in arm.children_recursive:
        if o.type == "MESH": n += sum(len(p.vertices) - 2 for p in o.data.polygons)
    return n

def render_frames(name, arm, acts, cam):
    sc = bpy.context.scene; out = os.path.join(BASE, name, "renders", "anim_s0_%s" % VER); os.makedirs(out, exist_ok=True)
    g = Cr.ground()
    sc.render.engine = "BLENDER_WORKBENCH"; sh = sc.display.shading; sh.light = "STUDIO"; sh.color_type = "MATERIAL"
    sh.show_shadows = True; sh.show_cavity = False
    sc.render.resolution_x, sc.render.resolution_y = 480, 360; sc.render.fps = FPS
    sc.camera = R.cam("C_anim", cam["cam"], look=cam["look"], lens=cam["lens"])
    for a in acts:
        arm.animation_data.action = a; n = int(a.frame_range[1])
        for f in range(n + 1):
            sc.frame_set(f); sc.render.filepath = os.path.join(out, "%s_f%03d.png" % (a.name, f))
            bpy.ops.render.render(write_still=True)
    return out

def main():
    meta = {}
    for name, (maker, bones, clips, cam) in SPEC.items():
        V.reset(); Cr.MAT.clear()
        sc = bpy.context.scene; sc.render.fps = FPS
        root, spec = maker()
        arm = rig(root, set(bones), "PH_" + name)
        acts = clips(arm)
        d = os.path.join(BASE, name); stem = "PH_%s_s0_%s" % (name, VER)
        export(arm, os.path.join(d, stem + ".fbx"))
        bpy.ops.wm.save_as_mainfile(filepath=os.path.join(d, stem + ".blend"), copy=True)
        out = render_frames(name, arm, acts, cam)
        meta[name] = dict(tris=tris(arm), bones=["Root"] + bones, clips={a.name: dict(frames=int(a.frame_range[1]), seconds=round(a.frame_range[1] / FPS, 2), loop=bool(a["loop"])) for a in acts})
        print("STATS", name, meta[name], flush=True)
    import json
    for name in meta:
        json.dump(meta[name], open(os.path.join(BASE, name, "renders", "anim_s0_%s" % VER, "meta.json"), "w"), indent=1)
    print("ALL DONE", flush=True)

if __name__ == "__main__":
    main()
