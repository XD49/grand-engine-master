# Art's three swings -> the two tables the game reads. A new clip = run this again; no code line changes.
# blender -b <model.blend> --python swings_from_clip.py -- <Art's clip notes .json, key "combo"> <set number> <Tables folder>
# shepherd_swings.csv: the seconds (as the player sees them), one row a swing; shepherd_swing_path.csv: where the staff is in the clip.
# Rows of another set already in the files stay; numbers.csv swing.set says which set plays.
import bpy, sys, json, os
from mathutils import Vector
js, st, out = sys.argv[sys.argv.index("--") + 1:][:3]; st = int(st); C = json.load(open(js))["combo"]; fps = C["fps"]; sc = bpy.context.scene
staff, weight = bpy.data.objects["Staff"], bpy.data.objects["Weight"]; LONG = 6.0; AX = Vector((0, 5.2, -3)).normalized()  # the staff's own way from the hand to its far end
wc = [v.co for v in weight.data.vertices]; wc = sum(wc, Vector()) / len(wc); U = lambda p: Vector((-p.x, p.z, -p.y))  # Blender faces -Y -> x its right, y up, z ahead
def at(f):
    sc.frame_set(f); m = staff.matrix_world; return U(m.translation), U(m @ (AX * LONG)), U(weight.matrix_world @ wc)
held = {}; old = os.path.join(out, "shepherd_swings.csv")  # hold_s (when it stops turning) is a rule of the fight, not in the clip: a tuned one stays
if os.path.exists(old): held = {l.split(",")[0]: float(l.split(",")[5]) for l in open(old, encoding="utf-8").read().splitlines()[1:] if l}
P = {f: at(f) for f in range(C["swings"][0]["windup"][0] - 1, C["again"][1] + 2)}
path, rows = [], []; S = C["swings"]
def part(i, name, a, b, every):
    fs = list(range(a, b, every)) + [b]
    for f in fs: path.append([f"v{st:02d}_{i}_{name}_{f}", st, i, name, round((f - a) / (b - a), 4), f] + [round(c, 3) for v in P[f] for c in v])
end = S[0]["windup"][0]
for k, s in enumerate(S):
    i = k + 1; s0, s1 = s["strike"]; slam = s["arc_deg"][0] == s["arc_deg"][1]; f1 = s.get("follow_through_to") or s["settle_to"]
    part(i, "windup", end, s0, 4); part(i, "strike", s0, s1, 1); part(i, "follow", s1, f1, 2)
    if k == 0: part(i, "again", C["rest"][1], C["again"][1], 4)
    # it harms while it is fast: until staff and weight are both under a third of the fastest they were
    sp = {f: max((P[f][j] - P[f - 1][j]).length for j in (1, 2)) for f in range(s0 + 1, f1)}; top = max(sp.values()); last = max(f for f in sp if sp[f] > top / 3)
    rows.append([f"v{st:02d}_{i}", st, i, s["name"].replace(",", ";"), s["windup_s"], held.get(f"v{st:02d}_{i}", 0.4), s["strike_s"], round((last - s0) / fps, 3), round((f1 - s1) / fps, 3), round((C["rest"][1] - C["rest"][0] + 1) / fps, 3) if k == len(S) - 1 else 0,
                 round(P[s1][0].x, 2) if slam else 0, round((s["weight_hits"] - s0) / fps, 3) if slam else 0, f"Art's clip {os.path.basename(bpy.data.filepath)} frames {end} to {f1}; hold_s is a stand-in"])
    end = f1
def write(name, head, new):
    p = os.path.join(out, name); old = [l for l in open(p, encoding="utf-8").read().splitlines()[1:] if l and l.split(",")[1] != str(st)] if os.path.exists(p) else []
    open(p, "w", encoding="utf-8", newline="\n").write("\n".join([head] + old + [",".join(str(x) for x in r) for r in new]) + "\n"); print(name, len(old), "kept", len(new), "written")
write("shepherd_swings.csv", "id,set,order,name,windup_s,hold_s,strike_s,harm_s,follow_s,rest_s,aim_x_m,thud_s,source", rows)
write("shepherd_swing_path.csv", "id,set,order,part,at,frame,hand_x,hand_y,hand_z,end_x,end_y,end_z,weight_x,weight_y,weight_z", path)
