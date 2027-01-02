# Art's v16 head on the model the game already reads: the canister with the brain, the short cowl and the arm without the old lamp's bracket come from Art's .blend; every other piece, every clip, the cut of the bare head and the lamp on its hinge stay as crane.json has them
# (v16's clips are v13c's to the digit, and the game moves the neck and its lamp itself: Art's Neck_* and Lamp_Yoke stay out).
# blender -b <v16.blend> --python head_to_text.py -- <crane.json, read and written> <folder of T_Crane_Brain*.png> <brain.txt, written>     (never saves the .blend)
import bpy, sys, json, base64, os
from mathutils import Matrix
js, tex, outtex = sys.argv[sys.argv.index("--") + 1:][:3]; D = json.load(open(js)); O = bpy.data.objects; bpy.context.scene.frame_set(790)
C = Matrix(((-1,0,0,0),(0,0,1,0),(0,-1,0,0),(0,0,0,1))); Ci = C.inverted(); C3 = C.to_3x3(); parts = {p["name"]: p for p in D["parts"]}; names = [p["name"] for p in D["parts"]]
h = parts["Head"]
def mesh(p, me, soft=False, brain=False):
    me.calc_loop_triangles(); mats = [m.name for m in me.materials]; tris = [t for t in me.loop_triangles]; used = sorted({t.material_index for t in tris})
    p["v"] = []; p["t"] = []; p.pop("mats", None); p.pop("m", None); p["mat"] = mats[used[0]]; new = {}
    if len(used) > 1: p["mats"] = [mats[u] for u in used]; p["m"] = [used.index(t.material_index) for t in tris]
    uv = me.uv_layers.active if me.uv_layers else None; col = me.color_attributes.get("Col")
    uv = uv if brain else None; col = col if brain else None
    if uv: p["uv"] = []
    if col: p["c"] = []
    if soft: p["n"] = []
    for t in tris:
        for k in (0, 2, 1):  # the corners in the game's order
            v, l = t.vertices[k], t.loops[k]
            if v not in new: new[v] = len(new); p["v"] += [round(x, 4) for x in C3 @ me.vertices[v].co]
            p["t"].append(new[v])
            if uv: p["uv"] += [round(x, 4) for x in uv.data[l].uv]
            if col: p["c"] += [round(x, 3) for x in col.data[l].color[:3]]  # linear
            if soft: p["n"] += [round(x, 3) for x in C3 @ me.corner_normals[l].vector]
for n in names:  # only what Art changed: the arm without the old lamp's bracket, and the cowl. The rest is checked to be the same piece for piece
    if n in ("Head", "Cage") or n not in O or O[n].type != "MESH" or not parts[n]["t"]: continue
    O[n].data.calc_loop_triangles()
    if n in ("UpperArm", "Plate_1_Hood"): mesh(parts[n], O[n].data)
    else: assert len(O[n].data.loop_triangles) * 3 == len(parts[n]["t"]), n
O["Cage"].data.calc_loop_triangles(); assert len(O["Cage"].data.loop_triangles) * 3 == len(parts["Cage"]["t"]) + len(h["t"])
head = names.index("Head"); D["parts"] = [p for p in D["parts"] if not p["name"].startswith("Brain")]; B = O["Body"]
for n in "Brain_Cradle Brain_Base Brain_Fluid Brain_WiresIn Brain Brain_Wires Brain_Glass".split():  # they hang on the bare head, which looks round; its own place in the body is nought
    o = O[n]; l, q, s = (C @ (B.matrix_world.inverted() @ o.matrix_world) @ Ci).decompose(); assert max(abs(x - 1) for x in s) < 2e-3 and parts["Head"]["p"] == [0, 0, 0]
    p = dict(name=n, parent=head, mat="", v=[], t=[]); mesh(p, o.data, soft=n in ("Brain", "Brain_Fluid", "Brain_Glass"), brain=True); p["p"] = [round(x, 4) + 0 for x in l]; p["r"] = [round(x, 5) + 0 for x in (q.x, q.y, q.z, q.w)]; D["parts"].append(p); print("HEAD16", n, len(p["t"]) // 3, p["mat"], p["p"], p["r"])
D["model"] = bpy.path.basename(bpy.data.filepath); json.dump(D, open(js, "w"), separators=(",", ":"))
open(outtex, "w", newline="\n").write("".join(f"{n} {base64.b64encode(open(os.path.join(tex, n + '.png'), 'rb').read()).decode()}\n" for n in ("T_Crane_Brain", "T_Crane_Brain_N", "T_Crane_BrainGlass")))
print("HEAD16 parts", len(D["parts"]), "tris", sum(len(p["t"]) // 3 for p in D["parts"]))
