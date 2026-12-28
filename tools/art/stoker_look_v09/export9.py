# MOB-LOOK-6b: joint table (JSON + markdown) from the rig file: parent, kind, local axis, limits, rest pivot, notes.
# usage: blender -b stoker_G_v09_rig.blend --python export9.py -- lim9.json poses_v09.json outdir
import bpy, sys, json, math
from mathutils import Vector
A = sys.argv[sys.argv.index("--") + 1:]; LIM = json.load(open(A[0])); PS = json.load(open(A[1])); OUT = A[2]
OB = bpy.data.objects; bpy.context.scene.frame_set(1)
NOTE = {
 "torso": "free body (root child): the Coder places it (position + pitch/roll/yaw). Pivot = between the hip pins.",
 "hip": "slewing ring under the hip: leg yaw. Inward stop only from the other foot when the feet stand together; the ring itself turns +-60.",
 "thigh": "hip pitch pin. Negative = thigh forward.",
 "shin": "knee pin. Positive = knee bends (foot goes back). Rest is straight.",
 "ankle": "ankle pitch pin. Negative = toes up. Flat foot: ankle = -(torso pitch + thigh + shin).",
 "foot": "ankle roll pin (fore-aft, under the pitch pin): stacked second hinge for sloped ground.",
 "toes": "toe pin with a torsion spring: toes bend up for toe-off (negative); +0 = flat on the ground.",
 "upper_arm": "shoulder shaft: one axis only (swing fore-aft). No side lift. Negative = arm forward/up.",
 "forearm": "elbow pin. Negative = bend. Rest already has a 58 deg bend, so -60 = 118 deg total.",
 "hand": "wrist swivel about the forearm line.",
 "finger": "finger pins (two per finger). Left hand values are limited by the stick it holds; free hand +-80.",
 "thumb": "thumb pins. Limits depend on the pose (right thumb meets the hip at rest).",
 "head": "neck swivel on its ring: full turn clear +-150.",
 "core_drum": "the core is a door: vertical side pin, 0 = shut, opens to 150.",
 "hatch": "service hatch on a top hinge.",
 "vent": "fixed to the torso (no joint).",
 "heel_spring": "stretch spring, not driven: aim local +Y at heel_spring_X_target (child of the shin), scale Y = distance / rest length.",
 "stick": "prop held in hand_L; detach to drop.",
}
def note(n):
    for k, v in NOTE.items():
        if n.startswith(k): return v
    return ""
rows = []
for o in sorted([o for o in OB if o.type == "MESH" and "joint_kind" in o], key=lambda o: o.name):
    n = o.name; k = o["joint_kind"]
    rows.append({"part": n, "parent": o.parent.name if o.parent else None, "kind": k, "local_axis": o.get("joint_axis"),
                 "limits_deg": LIM.get(n) if k in ("hinge", "swivel") else None, "pivot_world_rest_m": [round(v, 4) for v in o["pivot_world"]],
                 "axis_error_deg": round(o.get("axis_err_deg", 0), 2), "tris": len([t for p in o.data.polygons for t in range(len(p.vertices) - 2)]), "note": note(n)})
tris = sum(r["tris"] for r in rows if r["part"] != "stick")
out = {"model": "ArtSource/Characters/Stoker/G/stoker_G_v09_rig.blend", "units": "metres, Z up, robot faces -Y, left = +X",
       "rotation_rule": "each part's origin is its pivot; rest rotation = custom prop rest_q; pose = rest_q @ rotation(local_axis, angle). Positive angle about +X moves a hanging limb's lower end backward (+Y).",
       "lengths": PS["lengths"], "tris_total_without_stick": tris, "joints": rows, "poses_deg": PS["poses_deg"], "pose_frames": PS["pose_frames"]}
json.dump(out, open(OUT + "/joints_v09.json", "w"), indent=1)
L = PS["lengths"]; md = ["# Stoker v09 rig: joint table (MOB-LOOK-6b)", "", "Units: metres and degrees. Z is up, the robot faces -Y, and left is +X. Each part's origin is on its pivot. Pose = rest_q @ rotation(local axis, angle).", "",
      "| Joint (part) | Parent | Kind | Local axis | Limits (deg) | Note |", "|---|---|---|---|---|---|"]
for r in rows:
    lim = f"{r['limits_deg'][0]} .. {r['limits_deg'][1]}" if r["limits_deg"] else "-"
    md.append(f"| {r['part']} | {r['parent']} | {r['kind']} | {r['local_axis']} | {lim} | {r['note']} |")
md += ["", "## Lengths", "", "| Measure | Value |", "|---|---|"] + [f"| {k} | {v} |" for k, v in L.items()]
open(OUT + "/joints_v09.md", "w", encoding="utf-8", newline="\n").write("\n".join(md) + "\n")
print("EXPORT", len(rows), "tris", tris)
