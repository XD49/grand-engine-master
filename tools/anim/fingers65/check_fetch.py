# FINGERS65-1: is every fetched Mixamo clip the one the game uses? Plays each of today's clips against every fetched file of the same length and compares
# where hips, head, hands and feet are in every frame.   blender -b --factory-startup -P check_fetch.py -- <pairs.json> <mixamo65_full> <out.csv>
# pairs.json: [[our clip, the fetched file it should be (or a pack folder), today's fbx], ...]
import bpy, sys, json, glob, os, csv
import numpy as np
PAIRS, FULL, OUT = sys.argv[sys.argv.index("--") + 1:]; B = ("Hips", "Head", "LeftHand", "RightHand", "LeftFoot", "RightFoot", "LeftForeArm", "RightForeArm", "LeftLeg", "RightLeg")
def read(p):
    bpy.ops.wm.read_factory_settings(use_empty=True); bpy.ops.import_scene.fbx(filepath=os.path.abspath(p)); a = next(o for o in bpy.data.objects if o.type == "ARMATURE"); ac = a.animation_data and a.animation_data.action
    n = lambda b: b.name.split(":")[-1]; joints = len(a.data.bones); fing = sum(any(f in b.name for f in ("Middle", "Ring", "Pinky")) for b in a.data.bones)
    if not ac: return joints, fing, 0, None
    s, e = (int(round(x)) for x in ac.frame_range); pb = {n(b): b for b in a.pose.bones}; P = []
    for f in range(s, e + 1): bpy.context.scene.frame_set(f); P.append([(a.matrix_world @ pb[b].matrix).translation[:] for b in B])
    P = np.array(P); return joints, fing, len(P), P - [P[0, 0, 0], P[0, 0, 1], 0]
new = {os.path.relpath(p, FULL).replace("\\", "/"): read(p) for p in sorted(glob.glob(FULL + "/**/*.fbx", recursive=True))}
bad = [k for k, v in new.items() if v[0] != 65 or v[1] != 24]; print(f"FETCH {len(new)} files; not 65 joints with all fingers: {bad or 'none'}"); rows = []
for clip, want, today in json.load(open(PAIRS)):
    j, _, n, P = read(today); near = []
    for k, (_, _, m, Q) in new.items():
        if Q is None or abs(m - n) > 2: continue # a pack clip may come a frame or two longer
        c = min(m, n); d = np.linalg.norm(P[:c] - Q[:c], axis=2) * 1000; near.append((d.mean(), d.max(), m, k, Q[-1, 0] - Q[0, 0]))
    near.sort(); w = next((x for x in near if x[3] == want), None); b = near[0] if near else None; t = P[-1, 0] - P[0, 0]; same = b and (b[3].startswith(want) if want.endswith("/") else b[3] == want)
    print(f"FETCH {'ok ' if same and b[0] < 40 else 'LOOK'} {clip}: {n} frames, travel {t.round(2)}; wanted {want} {'%.0f mm' % w[0] if w else '-'}; nearest {b and '%s %.0f mm mean, %.0f most, %d frames, travel %s' % (b[3], b[0], b[1], b[2], b[4].round(2))}" + (f"; next {near[1][3]} {near[1][0]:.0f}" if len(near) > 1 else ""))
    rows.append([clip, n, want, b and b[3], b and round(b[0]), b and round(b[1]), "yes" if same and b[0] < 40 else "LOOK"])
with open(OUT, "w", newline="") as f: csv.writer(f, lineterminator="\n").writerows([["our_clip", "frames", "asked", "best_match", "mean_mm", "most_mm", "right"]] + rows)
