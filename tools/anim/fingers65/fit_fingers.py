# FINGERS-65: the game's own skeleton, not one body joint moved, with five real finger chains fitted to Art's bare hand.
#   blender -b --factory-startup -P fit_fingers.py -- <Mannequin_v03_zoned.fbx> <PL_BareHands.fbx> <today rigged_tpose.fbx> <new rigged_tpose.fbx> <out.fbx> [<picture folder>]
# Where a joint is: measured on Art's mesh. Which way it points at rest: as in Mixamo's new T-pose, so a clip bends it by the same angle.
# Art's fingers are curled a little as modelled: they are bound curled, opened to that T-pose, and bound again.
import bpy, sys, math, re
from mathutils import Vector, Matrix
BODY, HANDS, OLDT, NEWT, OUT, *PIC = sys.argv[sys.argv.index("--") + 1:]
P = "mixamorig:"; NAMES = ("Thumb", "Index", "Middle", "Ring", "Pinky")
# the finger's middle line on Art's left hand, tip first (rings of her mesh), m; then how far the joints stand from the tip along it
LINE = {"Index": [(.9174, -.0639, 1.3216), (.8997, -.0640, 1.3308), (.8805, -.0630, 1.3424), (.8614, -.0620, 1.3503), (.8490, -.0609, 1.3557), (.8200, -.0575, 1.3650)],
        "Middle": [(.9241, -.0260, 1.3238), (.9061, -.0275, 1.3310), (.8863, -.0320, 1.3415), (.8687, -.0355, 1.3522), (.8540, -.0375, 1.3575), (.8180, -.0410, 1.3665)],
        "Ring": [(.9101, .0071, 1.3283), (.8959, .0025, 1.3338), (.8770, -.0040, 1.3440), (.8600, -.0095, 1.3525), (.8470, -.0135, 1.3575), (.8120, -.0230, 1.3660)],
        "Pinky": [(.8730, .0255, 1.3360), (.8638, .0171, 1.3398), (.8518, .0110, 1.3485), (.8398, .0045, 1.3550), (.8290, -.0010, 1.3585), (.8000, -.0130, 1.3655)],
        "Thumb": [(.8469, -.1063, 1.3090), (.8318, -.0985, 1.3199), (.8188, -.0915, 1.3322), (.8045, -.0810, 1.3440), (.7930, -.0715, 1.3530), (.7740, -.0560, 1.3650)]}
JOINTS = {"Index": (88, 46, 23), "Middle": (95, 51, 25), "Ring": (88, 47, 24), "Pinky": (70, 36, 19), "Thumb": (88, 56, 27)}
def at(line, mm):
    pts = [Vector(p) for p in line]; left = mm / 1000
    for a, b in zip(pts, pts[1:]):
        d = (b - a).length
        if left <= d or b is pts[-1]: return a + (b - a) / d * left
        left -= d
def load(p):
    old = set(bpy.data.objects); bpy.ops.import_scene.fbx(filepath=p); return [o for o in bpy.data.objects if o not in old]
bpy.ops.wm.read_factory_settings(use_empty=True)
def tpose(p):      # the world turns and places of Mixamo's T-pose (the posed frame, not the bind)
    obs = load(p); arm = next(o for o in obs if o.type == "ARMATURE"); bpy.context.scene.frame_set(1); bpy.context.view_layer.update()
    r = {re.sub(r"^mixamorig\d*:", "", b.name): (arm.matrix_world @ b.matrix).to_quaternion() for b in arm.pose.bones}
    for o in obs: bpy.data.objects.remove(o)
    return r
told, tnew = tpose(OLDT), tpose(NEWT)
body = load(BODY); arm = next(o for o in body if o.type == "ARMATURE"); hobs = load(HANDS); hands = next(o for o in hobs if o.type == "MESH")
W = arm.matrix_world.copy(); WI = W.inverted(); before = {b.name: (W @ b.matrix_local).copy() for b in arm.data.bones}
HM = hands.matrix_world.copy(); hands.parent = None; hands.data.transform(HM); hands.matrix_world = Matrix.Identity(4); [hands.modifiers.remove(m) for m in list(hands.modifiers)]
for o in hobs:
    if o is not hands: bpy.data.objects.remove(o)
J = {}
for side, s in (("Left", 1), ("Right", -1)):
    f = lambda v: Vector((s * v.x, v.y, v.z))
    for n in NAMES: J[side, n] = [f(at(LINE[n], k)) for k in JOINTS[n]] + [f(Vector(LINE[n][0]))]
# ---- the chains, bound to the hand as Art modelled it
bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode="EDIT"); eb = arm.data.edit_bones; way = {}; R3 = W.to_quaternion().inverted()
for (side, n), pts in J.items():
    hq = before[P + side + "Hand"].to_quaternion()
    for i in range(1, 5):
        nm = f"{P}{side}Hand{n}{i}"; b = eb.get(nm) or eb.new(nm); k = f"{side}Hand{n}{i}"
        way[nm] = hq @ (told[side + "Hand"].inverted() @ tnew[side + "Hand"]) @ (tnew[side + "Hand"].inverted() @ tnew[k])       # its T-pose turn in our world
        L = (pts[i] - pts[i - 1]).length if i < 4 else .01; b.use_connect = False; b.parent = eb[P + side + "Hand"] if i == 1 else eb[f"{P}{side}Hand{n}{i - 1}"]
        # bound curled: the T-pose turn, swung so the bone lies along Art's finger
        y = way[nm] @ Vector((0, 1, 0)); to = (pts[i] - pts[i - 1]).normalized() if i < 4 else (pts[3] - pts[2]).normalized(); q = y.rotation_difference(to) @ way[nm]
        b.length = L; b.matrix = WI @ Matrix.LocRotScale(pts[i - 1], q, None); b.length = L; b.use_deform = True
bpy.ops.object.mode_set(mode="OBJECT")
# ---- skin: along its finger by where the point lies on the chain; beside another finger by nearness; behind the knuckles it stays the hand's
# the sleeve's end goes with the forearm alone: its four corners took up to 0.6 of the hand's turn, and then its walls fold in and the wrist shows through them
ends = {}
for side in ("Left", "Right"):
    o = next(o for o in body if o.type == "MESH" and o.name.startswith("Body_ForeArm_" + side[0])); vs = sorted(o.data.vertices, key=lambda v: -abs((o.matrix_world @ v.co).x))[:4]; ends[side] = sum(abs((o.matrix_world @ v.co).x) for v in vs) / 4
    for g in o.vertex_groups: g.remove([v.index for v in vs])
    o.vertex_groups[P + side + "ForeArm"].add([v.index for v in vs], 1, "REPLACE")
old = {g.index: g.name for g in hands.vertex_groups}; fore = {v.index: sum(g.weight for g in v.groups if "ForeArm" in old[g.group]) for v in hands.data.vertices}
hands.vertex_groups.clear(); G = {}
def put(i, n, w):
    if w > .004: G.setdefault(n, hands.vertex_groups.new(name=n) if n not in hands.vertex_groups else hands.vertex_groups[n]).add([i], w, "REPLACE")
ease = lambda x: (lambda t: t * t * (3 - 2 * t))(max(0, min(1, x)))
for v in hands.data.vertices:
    side = "Left" if v.co.x > 0 else "Right"; best = []
    for n in NAMES:
        p = J[side, n]; d = min(((v.co - (a + (b - a) * max(0, min(1, (v.co - a).dot(b - a) / (b - a).length_squared)))).length) for a, b in zip(p, p[1:])); best.append((d, n))
    best.sort(); d0 = best[0][0]; near = [(math.exp(-((d - d0) / .004) ** 2), n) for d, n in best if d - d0 < .009]; tot = sum(w for w, _ in near); w = {}
    for sh, n in near:
        sh /= tot; p = J[side, n]; seg = [(p[1] - p[0]).normalized(), ((p[1] - p[0]).normalized() + (p[2] - p[1]).normalized()).normalized(), ((p[2] - p[1]).normalized() + (p[3] - p[2]).normalized()).normalized()]
        wide = (.011, .006, .005) if n != "Thumb" else (.014, .008, .006); c = [ease(((v.co - p[k]).dot(seg[k]) / wide[k] + 1) / 2) for k in range(3)]; c[1] *= c[0]; c[2] *= c[1]
        for k, x in enumerate((c[0] - c[1], c[1] - c[2], c[2])): w[f"{P}{side}Hand{n}{k + 1}"] = w.get(f"{P}{side}Hand{n}{k + 1}", 0) + sh * x
        w[f"{P}{side}Hand"] = w.get(f"{P}{side}Hand", 0) + sh * (1 - c[0])
    fo = max(fore[v.index], 1 - ease((abs(v.co.x) - ends[side]) / .02))      # what lies inside the sleeve goes with the sleeve
    top = sorted(w.items(), key=lambda x: -x[1])[:3 if fo > .004 else 4]; t = sum(x for _, x in top)
    for n, x in top: put(v.index, n, x / t * (1 - fo))
    put(v.index, f"{P}{side}ForeArm", fo)
# ---- the sleeve hides the wrist: what of the hand lies inside the cuff is drawn in toward the forearm's line (the cuff's end has only four corners)
cuff = {}; pulled = 0
for s in (1, -1):
    o = next(o for o in body if o.type == "MESH" and o.name.startswith("Body_ForeArm_" + "LR"[s < 0])); e = sorted(((o.matrix_world @ v.co for v in o.data.vertices)), key=lambda c: -c.x * s)[:4]; c = sum(e, Vector()) / 4
    cuff[s] = (c, (max(q.y for q in e) - min(q.y for q in e)) / 2, (max(q.z for q in e) - min(q.z for q in e)) / 2)
for v in hands.data.vertices:
    s = 1 if v.co.x > 0 else -1; c, hy, hz = cuff[s]; past = v.co.x * s - c.x * s
    if past > .03: continue
    d = abs(v.co.y - c.y) / hy + abs(v.co.z - c.z) / hz; lim = .3 if past < -.045 else .3 + .32 * (past + .045) / .025 if past < -.02 else .62 + .2 * (past + .02) / .02 if past < 0 else .82 + 1.2 * past / .03      # 1 = on the cuff's own edge
    if d > lim: k = lim / d; v.co.y = c.y + (v.co.y - c.y) * k; v.co.z = c.z + (v.co.z - c.z) * k; pulled += 1
print(f"FIT wrist: {pulled} points drawn in under the cuffs")
m = hands.modifiers.new("Armature", "ARMATURE"); m.object = arm
# ---- open the fingers to the T-pose and make that the rest
bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode="POSE"); opened = {}
for side in ("Left", "Right"):
    for n in NAMES:
        for i in range(1, 5):
            pb = arm.pose.bones[f"{P}{side}Hand{n}{i}"]; here = (W @ pb.matrix).to_translation(); was = (W @ pb.bone.matrix_local).to_quaternion(); pb.matrix = WI @ Matrix.LocRotScale(here, way[pb.name], None); bpy.context.view_layer.update()
            opened[side, n, i] = math.degrees(was.rotation_difference(way[pb.name]).angle)
bpy.ops.object.mode_set(mode="OBJECT"); bpy.context.view_layer.objects.active = hands; hands.select_set(True); bpy.ops.object.modifier_apply(modifier="Armature")
bpy.context.view_layer.objects.active = arm; bpy.ops.object.mode_set(mode="POSE"); bpy.ops.pose.armature_apply(selected=False); bpy.ops.object.mode_set(mode="OBJECT")
m = hands.modifiers.new("Armature", "ARMATURE"); m.object = arm; hands.parent = arm; hands.matrix_parent_inverse = W.inverted(); hands.name = hands.data.name = "PL_BareHands5"
moved = max((((W @ arm.data.bones[n].matrix_local).to_translation() - M.to_translation()).length, n) for n, M in before.items() if not re.search("Hand(Thumb|Index)", n))
turned = max((math.degrees(min(a := (W @ arm.data.bones[n].matrix_local).to_quaternion().rotation_difference(M.to_quaternion()).angle, 2 * math.pi - a)), n) for n, M in before.items() if not re.search("Hand(Thumb|Index)", n))
print(f"FIT bones {len(before)} -> {len(arm.data.bones)}; body joints: most moved {moved[0] * 1000:.3f} mm, most turned {turned[0]:.3f} deg")
for side in ("Left", "Right"):
    w = before[P + side + "Hand"].to_translation(); print("FIT", side, "wrist to: " + "; ".join(n + " " + " ".join(f"{((W @ arm.data.bones[f'{P}{side}Hand{n}{i}'].matrix_local).to_translation() - w).length * 1000:.0f}" for i in (1, 2, 3, 4)) for n in NAMES))
    print("FIT", side, "opened from Art's curl, deg: " + "; ".join(n + " " + " ".join(f"{opened[side, n, i]:.0f}" for i in (1, 2, 3)) for n in NAMES))
bad = [v.index for v in hands.data.vertices if abs(sum(g.weight for g in v.groups) - 1) > .01]; print(f"FIT skin: {len(hands.data.vertices)} points, {len(bad)} whose shares do not add up to 1")
for o in list(bpy.data.objects):
    if o.type == "MESH" and re.search("Hand_[LR]", o.name): print("FIT grey hand left out:", o.name); bpy.data.objects.remove(o)
bpy.ops.object.select_all(action="SELECT")
bpy.ops.export_scene.fbx(filepath=OUT, use_selection=True, object_types={"ARMATURE", "MESH"}, apply_scale_options="FBX_SCALE_ALL", axis_forward="-Z", axis_up="Y", add_leaf_bones=False, bake_anim=False, mesh_smooth_type="FACE", primary_bone_axis="Y", secondary_bone_axis="X")
if PIC:
    sc = bpy.context.scene; sc.render.engine = "BLENDER_WORKBENCH"; sc.display.shading.show_cavity = True; sc.render.resolution_x = sc.render.resolution_y = 700; arm.hide_render = True
    cam = bpy.data.objects.new("c", bpy.data.cameras.new("c")); sc.collection.objects.link(cam); sc.camera = cam; cam.data.type = "ORTHO"; cam.data.ortho_scale = .28
    def shot(name):
        for k, d in (("top", (0, 0, 1)), ("front", (0, -1, 0))):
            d = Vector(d); cam.location = Vector((.84, -.04, 1.36)) + d * 3; cam.rotation_euler = d.to_track_quat("Z", "Y").to_euler(); sc.render.filepath = f"{PIC[0]}/{name}_{k}.png"; bpy.ops.render.render(write_still=True)
    shot("rest")
    for n in NAMES:
        for i in (1, 2, 3): pb = arm.pose.bones[f"{P}LeftHand{n}{i}"]; pb.rotation_mode = "XYZ"; pb.rotation_euler = (math.radians(55 if n != "Thumb" else 20), 0, 0)
    bpy.context.view_layer.update(); shot("fist")
