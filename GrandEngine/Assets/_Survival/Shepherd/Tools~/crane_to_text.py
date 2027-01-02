# Art's play model of the Shepherd (ArtSource/Creatures/Shepherd/*.blend, on disk only) -> one text file the game reads: every part's mesh and its place in each frame.
# blender -b <file.blend> --python crane_to_text.py -- <out.json> <crane_rig12_combo.json> [v12.blend]     (never saves the .blend; a later model with the same part and clip names swaps in by running this again)
import bpy, sys, json
from mathutils import Matrix, Vector
args = sys.argv[sys.argv.index("--") + 1:]; out, rig = args[:2]; sc = bpy.context.scene; D = json.load(open(rig)); combo = D["combo"]; O = bpy.data.objects
C = Matrix(((-1,0,0,0),(0,0,1,0),(0,-1,0,0),(0,0,0,1))); Ci = C.inverted(); C3 = C.to_3x3()  # Blender faces -Y, Z up -> Unity faces +Z, Y up
root = O["Crane"]; order = []
def walk(o):
    order.append(o)
    for c in sorted(o.children, key=lambda x: x.name): walk(c)
walk(root); names = [o.name for o in order]
need = "Hips Body Cage Core Module_ArmDrive Module_WalkDrive Plate_1_Hood Plate_2_BodyFront Plate_3_BodyBack Plate_4_FlankRight Plate_5_FlankLeft Plate_6_ShoulderGuard Plate_7_HipGuardLeft Plate_8_HipGuardRight UpperArm Forearm Staff Weight FX_Staff_Ground Lamp_Head Lamp_Lens Thigh_L Shin_L Foot_L Thigh_R Shin_R Foot_R Emit_ArmDrive Emit_WalkDrive Emit_Core".split()
missing = set(need) - set(names); assert not missing, missing
for s in "LR": i = names.index("Thigh_" + s); assert names[i + 1:i + 3] == ["Shin_" + s, "Foot_" + s]
CAB = ["Cable_Hoist_Run", "Cable_Hoist_Drop_A", "Cable_Hoist_Drop_B"]; hascable = all(c in names for c in CAB)
clips = {c["name"]: c for c in D["clips"]}; use = "ArmDead Crippled WalkHeavy State1_PlantAttack State2_DropLoop State2_ChargeHaul State2_ChargeHold State2_ChargeDrop State2_ChargeToLoop PullOut".split()
F0 = min(clips[u]["first"] for u in use); F1 = max(clips[u]["last"] for u in use); sw = {s["name"].split(",")[0]: s for s in combo["swings"]}
hits = dict(plantStrike=sw["plant"]["strike"][0], plantHit=sw["plant"]["hit_frame"], haulFrom=sw["drop"]["haul"][0], haulTo=sw["drop"]["haul"][1], letGo=sw["drop"]["let_go"], dropHit=sw["drop"]["hit_frame"], chargeHit=sw["charged drop"]["hit_frame"], pullFree=combo["recover_free_at"])

# the bare head is part of the Cage's mesh: the loose pieces whose middle lies under the cowl become a part of their own, "Head"
sc.frame_set(0); cage = O["Cage"]; me = cage.data; M = C @ cage.matrix_world; hood = O["Plate_1_Hood"]; box = [C @ hood.matrix_world @ v.co for v in hood.data.vertices]
lo = [min(p[i] for p in box) for i in range(3)]; hi = [max(p[i] for p in box) for i in range(3)]; top = list(range(len(me.vertices)))
def find(a):
    while top[a] != a: top[a] = top[top[a]]; a = top[a]
    return a
for e in me.edges: top[find(e.vertices[0])] = find(e.vertices[1])
groups = {}
for v in me.vertices: groups.setdefault(find(v.index), []).append(v.index)
W = [M @ v.co for v in me.vertices]; inhead = set()
for g in groups.values():
    mid = [(min(W[v][i] for v in g) + max(W[v][i] for v in g)) / 2 for i in range(3)]
    if all(lo[i] <= mid[i] <= hi[i] for i in range(3)): inhead |= set(g)
assert len(inhead) > 20, "no head under the cowl"; hp = [W[v] for v in inhead]
hlo = [round(min(p[i] for p in hp), 3) for i in range(3)]; hhi = [round(max(p[i] for p in hp), 3) for i in range(3)]

# v13_play lost which face has which material (all faces sit in the first slot). Where a mesh is still v12's, face for face, they are taken from v12. A model with its faces right is left alone
lost = [o.name for o in order if o.type == "MESH" and len(o.data.materials) > 1 and not any(p.material_index for p in o.data.polygons)]
if lost and len(args) > 2:
    with bpy.data.libraries.load(args[2]) as (src, dst): dst.objects = [n for n in lost if n in src.objects]
    for n, old in zip([n for n in lost], dst.objects):
        new = O[n].data; slots = [m.name for m in new.materials]; was = [m.name.split(".")[0] for m in old.data.materials]
        if len(old.data.polygons) != len(new.polygons) or any((a.center - b.center).length > 1e-3 for a, b in zip(old.data.polygons, new.polygons)): print("LOST", n, "differs from v12: one colour"); continue
        for a, b in zip(old.data.polygons, new.polygons): w = was[a.material_index]; b.material_index = slots.index(w if w in slots else "M_Crane_Frame")
        print("LOST", n, "faces taken from v12")

def mesh(p, me, keep=None):
    me.calc_loop_triangles(); mats = [m.name for m in me.materials]; tris = [t for t in me.loop_triangles if keep is None or keep(t)]
    used = sorted({t.material_index for t in tris}); p["mat"] = mats[used[0]] if mats and used else ""
    if len(used) > 1: p["mats"] = [mats[u] for u in used]; p["m"] = [used.index(t.material_index) for t in tris]  # each triangle's material
    new = {}
    for t in tris:
        a, b, c = t.vertices
        for v in (a, c, b):
            if v not in new: new[v] = len(new); p["v"] += [round(x, 4) for x in C3 @ me.vertices[v].co]
            p["t"].append(new[v])
parts = []; idx = {o.name: i for i, o in enumerate(order)}
for o in order:
    p = dict(name=o.name, parent=idx[o.parent.name] if o is not root else -1, mat="", v=[], t=[])
    if o.type == "MESH": mesh(p, o.data, (lambda t: t.vertices[0] not in inhead) if o is cage else None)
    parts.append(p)
pos = [[] for _ in order]; rot = [[] for _ in order]; scl = {}; slack = []; ends = None
loc = lambda n, w: C @ (O[n].matrix_world.inverted() @ w)
for f in range(F0, F1 + 1):
    sc.frame_set(f)
    for i, o in enumerate(order):
        m = o.matrix_world if o is root else o.parent.matrix_world.inverted() @ o.matrix_world
        l, q, s = (C @ m @ Ci).decompose(); scl[o.name] = max(scl.get(o.name, 0), max(abs(x - 1) for x in s))
        if rot[i] and q.dot(rot[i][-1]) < 0: q = -q
        pos[i].append(l); rot[i].append(q)
    if hascable:  # the game strings the cable itself between the winch, the staff's head and the weight (its staff follows the land); from the clip it takes how far the slack bows out
        a, h, w = (O[CAB[0]].matrix_world.translation, O[CAB[1]].matrix_world.translation, O[CAB[2]].matrix_world @ Vector((0, -1, 0))); k = O[CAB[2]].matrix_world.translation
        e = [loc("Body", a), loc("Staff", h), loc("Weight", w)]; ends = ends or e; assert max((x - y).length for x, y in zip(e, ends)) < 0.06, (f, e, ends); slack += [round(x, 3) for x in C3 @ (k - (h + w) / 2)]
assert all(v < 2e-3 for n, v in scl.items() if n not in CAB), scl
flat = lambda a, n: [(0 if round(x, n) == 0 else round(x, n)) for k in a for x in k]; still = lambda a: all(max(abs(x - y) for x, y in zip(k, a[0])) < 2e-4 for k in a)
for i, p in enumerate(parts):  # a part that never moves in its parent keeps one frame
    if p["name"] in CAB: pos[i] = pos[i][:1]; rot[i] = rot[i][:1]
    P = [tuple(x) for x in pos[i]]; R = [(q.x, q.y, q.z, q.w) for q in rot[i]]; p["p"] = flat(P[:1] if still(P) else P, 4); p["r"] = flat(R[:1] if still(R) else R, 4)
c = parts[idx["Cage"]]; h = dict(name="Head", parent=c["parent"], mat="", v=[], t=[]); mesh(h, me, lambda t: t.vertices[0] in inhead); h["p"] = c["p"]; h["r"] = c["r"]; parts.append(h)
sc.frame_set(0); home = [round((C @ O["Foot_" + s].matrix_world.translation).z, 3) for s in "LR"]
glow = []; cur = D["v12"]["charge_show"]["b_glow"]["curve"]
for f in range(F0, F1 + 1):
    v = 0.0
    for (a, x), (b, y) in zip(cur, cur[1:]):
        if a <= f <= b: v = x + (y - x) * (f - a) / max(1, b - a)
    glow.append(round(v, 3))
json.dump(dict(model=bpy.path.basename(bpy.data.filepath), fps=24, first=F0, frames=F1 - F0 + 1, clips=[dict(name=u, first=clips[u]["first"], last=clips[u]["last"]) for u in use], hits=hits, homeL=home[0], homeR=home[1], cable=[round(x, 4) for e in ends or [] for x in e], slack=slack, glow=glow, parts=parts), open(out, "w"), separators=(",", ":"))
print("CRANE parts", len(parts), "tris", sum(len(p["t"]) // 3 for p in parts), "frames", F0, F1, hits, "home", home, "cable", ends)
print("HEAD pieces' tris", len(h["t"]) // 3, "from", hlo, "to", hhi, "size", [round(b - a, 3) for a, b in zip(hlo, hhi)], "mats", h.get("mats", h["mat"]), "| cowl", [round(x, 2) for x in lo], [round(x, 2) for x in hi])
for p in parts: print("PART", p["name"], p.get("mats", p["mat"]), len(p["t"]) // 3, len(p["p"]) // 3, len(p["r"]) // 4)
s = [C3 @ v.co for v in O["Staff"].data.vertices]; print("STAFF end", [round(x, 3) for x in min(s, key=lambda v: v.y + v.z)], "ground mark", [round(x, 3) for x in C @ O["FX_Staff_Ground"].matrix_local.translation])
