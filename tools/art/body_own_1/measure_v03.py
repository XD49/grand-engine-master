# BODY-OWN-1 step 1: read NUMBERS only from v03 (Mixamo rig joints + section widths/depths at body stations).
# Output: a markdown table (the record that proportion was copied, not mesh) + a json the builder reads.
# run: blender -b ArtSource/Characters/BaseMesh/v03_zones/Mannequin_v03_zoned.blend --python measure_v03.py -- <out.md> <out.json>
import bpy, bmesh, sys, json
from mathutils import Vector
a = sys.argv[sys.argv.index("--") + 1:]; MD, JS = a[0], a[1]
arm = [o for o in bpy.data.objects if o.type == "ARMATURE"][0]; mw = arm.matrix_world
J = {b.name.replace("mixamorig:", ""): list(mw @ b.head_local) for b in arm.data.bones}
J["HeadTop_End_tail"] = list(mw @ arm.data.bones["mixamorig:HeadTop_End"].tail_local)
# all body parts as one point cloud of triangles (world space, rest pose)
dg = bpy.context.evaluated_depsgraph_get(); tris = []
for o in bpy.data.objects:
    if o.type != "MESH": continue
    me = o.evaluated_get(dg).to_mesh(); me.calc_loop_triangles(); M = o.matrix_world
    for t in me.loop_triangles: tris.append([M @ me.vertices[i].co for i in t.vertices])
    o.evaluated_get(dg).to_mesh_clear()
def section(axis, val, keep):
    """cut all triangles with plane axis=val; return extents of segment points that pass keep(p)."""
    pts = []
    for t in tris:
        for i in range(3):
            p, q = t[i], t[(i + 1) % 3]; dp, dq = p[axis] - val, q[axis] - val
            if (dp < 0) != (dq < 0) and dp != dq:
                r = p + (q - p) * (dp / (dp - dq))
                if keep(r): pts.append(r)
    if not pts: return None
    xs, ys, zs = [p.x for p in pts], [p.y for p in pts], [p.z for p in pts]
    return dict(xmin=min(xs), xmax=max(xs), ymin=min(ys), ymax=max(ys), zmin=min(zs), zmax=max(zs))
R = {}
TORSO = [("crotch", 0.94), ("hip", 1.00), ("waist", 1.10), ("lower_chest", 1.22), ("chest", 1.32), ("armpit", 1.38), ("shoulder_top", 1.45), ("neck_base", 1.49), ("trap", 1.51), ("neck", 1.52), ("neck_mid", 1.54), ("neck_top", 1.56)]
for n, z in TORSO:
    R[n] = section(2, z, lambda p: abs(p.x) < 0.19)
LEG = [("thigh_top", 0.88), ("thigh_mid", 0.72), ("above_knee", 0.56), ("knee", J["LeftLeg"][2]), ("below_knee", 0.43),
       ("calf", 0.36), ("shin_low", 0.22), ("ankle", J["LeftFoot"][2] + 0.01)]
for n, z in LEG:
    R[n] = section(2, z, lambda p: p.x > 0.005)
ARM = [("arm_root", J["LeftArm"][0] + 0.02), ("upper_arm_mid", 0.32), ("above_elbow", 0.42), ("elbow", J["LeftForeArm"][0]),
       ("below_elbow", 0.50), ("forearm", 0.56), ("wrist", J["LeftHand"][0] - 0.01)]
for n, x in ARM:
    R[n] = section(0, x, lambda p: p.z > 1.25)
R["head"] = dict(top=max(max(p.z for p in t) for t in tris), **{k: v for k, v in section(2, 1.64, lambda p: True).items()})
HEADS = [("jaw", 1.60), ("mouth", 1.62), ("eye", 1.67), ("brow", 1.70), ("crown", 1.75)]
for n, z in HEADS: R["head_" + n] = section(2, z, lambda p: True)
# front-view top line of the shoulders (traps): highest surface point in a thin slice x = c
SH = [0.04, 0.06, 0.08, 0.10, 0.12, 0.14, 0.16, 0.18, 0.20]
R["shoulder_line"] = []
for c in SH:
    s_ = section(0, c, lambda p: p.z > 1.40 and p.z < 1.60)
    R["shoulder_line"].append([c, s_["zmax"] if s_ else None, s_["ymin"] if s_ else None, s_["ymax"] if s_ else None])
# hand and foot length (from the joints and the mesh tips)
hand_tip = max(max(p.x for p in t) for t in tris); foot_toe = min(min(p.y for p in t) for t in tris if min(p.z for p in t) < 0.12)
heel = max(max(p.y for p in t) for t in tris if min(p.z for p in t) < 0.12)
R["hand_len"] = hand_tip - J["LeftHand"][0]; R["foot_len"] = heel - foot_toe; R["foot_heel_y"] = heel; R["foot_toe_y"] = foot_toe
R["height"] = max(max(p.z for p in t) for t in tris)
json.dump(dict(joints=J, st=R), open(JS, "w"), indent=1)
cm = lambda v: f"{v * 100:.1f}"
L = ["# BODY-OWN-1: v03 numbers (the only thing taken from v03)", "",
     "Read by `tools/art/body_own_1/measure_v03.py` from `Mannequin_v03_zoned.blend` (rest T-pose, metres in the file, cm here).",
     "No vertex, face, loop layout or UV of v03 is used by the builder: it reads only this table's json.", "",
     f"Total height {cm(R['height'])} cm. Hand length (wrist joint to fingertip, T-pose) {cm(R['hand_len'])} cm. Foot length heel to toe {cm(R['foot_len'])} cm.",
     f"Head: top of head {cm(R['head']['top'])} cm; at z 164 width {cm(R['head']['xmax'] - R['head']['xmin'])} cm, depth {cm(R['head']['ymax'] - R['head']['ymin'])} cm.", "",
     "## Joints (Mixamo rig, left side; right is the mirror)", "", "| joint | x | y | z |", "|---|---|---|---|"]
for k in ["Hips", "Spine", "Spine1", "Spine2", "Neck", "Head", "HeadTop_End", "LeftShoulder", "LeftArm", "LeftForeArm", "LeftHand",
          "LeftHandIndex1", "LeftHandThumb1", "LeftUpLeg", "LeftLeg", "LeftFoot", "LeftToeBase", "LeftToe_End"]:
    if k in J: L.append(f"| {k} | {cm(J[k][0])} | {cm(J[k][1])} | {cm(J[k][2])} |")
L += ["", "## Stations: full width (x) and depth (y), front/back faces (y), centre", "",
      "| station | at | width | depth | front y | back y | centre x |", "|---|---|---|---|---|---|---|"]
for n, z in TORSO + LEG:
    s = R[n]; L.append(f"| {n} | z {cm(z)} | {cm(s['xmax'] - s['xmin'])} | {cm(s['ymax'] - s['ymin'])} | {cm(s['ymin'])} | {cm(s['ymax'])} | {cm((s['xmax'] + s['xmin']) / 2)} |")
L += ["", "## Head sections", "", "| level | z | width | depth | front y | back y |", "|---|---|---|---|---|---|"]
for n, z in HEADS:
    s = R["head_" + n]; L.append(f"| {n} | {cm(z)} | {cm(s['xmax'] - s['xmin'])} | {cm(s['ymax'] - s['ymin'])} | {cm(s['ymin'])} | {cm(s['ymax'])} |")
L += ["", "## Shoulder top line (front view): highest point of the body at each x, and its front/back y", "", "| x | top z | front y | back y |", "|---|---|---|---|"]
for c, z, yf, yb in R["shoulder_line"]: L.append(f"| {cm(c)} | {cm(z)} | {cm(yf)} | {cm(yb)} |")
L += ["", "Arm stations (T-pose, cut across x): height (z) and depth (y)", "", "| station | at x | height | depth | top z | bottom z | front y |", "|---|---|---|---|---|---|---|"]
for n, x in ARM:
    s = R[n]; L.append(f"| {n} | {cm(x)} | {cm(s['zmax'] - s['zmin'])} | {cm(s['ymax'] - s['ymin'])} | {cm(s['zmax'])} | {cm(s['zmin'])} | {cm(s['ymin'])} |")
open(MD, "w", encoding="utf8").write("\n".join(L) + "\n"); print("MEASURED", len(R))
