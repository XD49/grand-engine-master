# blender -b --factory-startup -P side.py -- [export] [test] [ground]     ART-HAULER-SIDE-2: Nose, Mid and Tail for lying on a side = today's piece without its loose crates and bent step plates. Same skin, same places in the picture
# export: one more FBX each, <name>_Side.fbx. test: the walking test over the allowed roll x sink x pitch. ground: where wings, fin and beams go into the ground -> side_ground.json
import sys, os, json; HV = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HV, HV+"/../v01"]; import importlib.util, bpy, skin, pieces; from pieces import *; from mathutils import Vector as V
_s = importlib.util.spec_from_file_location("lying", HV+"/../v01/side.py"); lying = importlib.util.module_from_spec(_s); _s.loader.exec_module(lying); HV = os.path.dirname(os.path.abspath(__file__))
# which way each side lies down: roll +90 = the -y side goes down. pitch = (least, most) in v01's own sign: + puts the +x end down
SIDES = {"Hauler_Nose": {"Torn": 1, "Closed": -1}, "Hauler_Mid": {"Hole": -1, "Closed": 1}, "Hauler_Tail": {"Doorway": 1, "Other": -1}}; OPEN = {"Hauler_Nose": 1, "Hauler_Mid": -1, "Hauler_Tail": -1}          # the end he walks in by: +x or -x
LIM = {("Hauler_Nose", 1): (-4, 4), ("Hauler_Nose", -1): (-2, 4), ("Hauler_Mid", 1): (-4, 0), ("Hauler_Mid", -1): (-2, 0), ("Hauler_Tail", 1): (-4, 2), ("Hauler_Tail", -1): (-4, 2)}
def bare(name):
    """-> Shape without the loose things, its skin uv, which faces stayed. It also takes the place of the whole piece in pieces.make, so that every test below sees it"""
    k, _ = skin.build(name); pieces._C.clear(); off, offc = set(), set(); old = pieces.crate, pieces.plate
    def noted(f):
        def g(s, *a, **q): n, m = len(s.F), len(s.col); r = f(s, *a, **q); off.update(range(n, len(s.F))); offc.update(range(m, len(s.col))); return r
        return g
    pieces.crate, pieces.plate = map(noted, old)
    try: s, info = pieces.make(name)
    finally: pieces.crate, pieces.plate = old
    assert s.F == k.F, name; keep = [i for i in range(len(s.F)) if i not in off]; whole = len(s.F), len(s.col), sum(len(f)-2 for f in s.F); v, F = [], []
    for i in keep: n = len(v); v += [s.v[j] for j in s.F[i]]; F.append(tuple(range(n, n+len(s.F[i]))))
    s.mi = [s.mi[i] for i in keep]; s.uv = [s.uv[i] for i in keep]; s.c = [s.c[i] for i in keep]; s.v, s.F = v, F; s.col = [c for i, c in enumerate(s.col) if i not in offc]; s.auv = [k.auv[i] for i in keep]; return s, info, whole
def drawn(name, s, mat, link):
    me = bpy.data.meshes.new(name); me.from_pydata([tuple(p) for p in s.v], [], s.F); me.materials.append(mat); u = me.uv_layers.new(name="skin"); u.data.foreach_set("uv", [c for f in s.auv for p in f for c in p]); o = bpy.data.objects.new(name, me); link(o); return o
def buried(name, roll, sink, pitch):
    """solids that are not the hull itself, cut at the snow -> the points under it, and where they pass through it"""
    s, info = pieces.make(name); M = lying.turn(name, roll, sink, pitch); h, cx = info["h"], info["cx"]; P = []
    out = lambda p: abs(p.y) > 3.0 or p.z > BOT+H+.15
    for c in s.col:
        if not any(out(p) for p in c): continue
        w = [M @ p for p in c]
        if min(p.z for p in w) > -1.5: continue          # small bent strips near the hull do not count
        o = [p for p, q in zip(w, c) if p.z <= 0 and out(q)]
        for i in range(len(c)):
            for j in range(i):
                a, b = w[i], w[j]
                if a.z*b.z < 0:
                    t = a.z/(a.z-b.z)
                    if out(c[i].lerp(c[j], t)): o.append(a.lerp(b, t))
        P += o
    piv = M @ V((0, 0, -lift(name))); return [p-piv for p in P], [p.z for p in P]
if __name__ == "__main__":
    A = sys.argv[sys.argv.index("--")+1:]; bpy.ops.wm.read_factory_settings(use_empty=True); L = bpy.context.scene.collection.objects.link; R4 = lambda q: [round(x, 2) for x in q]; G = {}
    for n in [k for k in SIDES if k in A or not set(A) & SIDES.keys()]:
        s, info, whole = bare(n); _, parts = solid(n, L); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]
        if "export" in A:
            f = f"{HV}/fbx/{n}_Side.fbx"; m = "Hull_Skin_"+n[7:]; o = drawn(n+"_Side", s, bpy.data.materials.get(m) or bpy.data.materials.new(m), L); c, _ = solid(n, L); c.name = f"COL_{n}_Side"; E = [o, c]; h = info["h"]
            for q in (o, c): q.data.transform(MV(0, 0, lift(n))); q.data.update()
            zc = BOT+H/2+lift(n); a, b = h.rows[h.in0]-info["cx"], h.rows[h.in1]-info["cx"]
            for k, p in {**{f"PLACE_Down{k}": V((0, -3*r, zc)) for k, r in SIDES[n].items()}, "PLACE_OpenEnd": V((b if OPEN[n] > 0 else a, 0, zc))}.items(): e = bpy.data.objects.new(k, None); e.empty_display_size = .3; e.location = p; L(e); E.append(e)
            bpy.ops.object.select_all(action="DESELECT"); [q.select_set(True) for q in E]; t, ct = tris(o.data), tris(c.data)
            bpy.ops.export_scene.fbx(filepath=f, use_selection=True, object_types={"MESH", "EMPTY"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False, colors_type="LINEAR")
            # read both back: every face of the new file must be a face of the upright one, at the same place and with the same uv
            def back(p):
                [bpy.data.objects.remove(q) for q in list(bpy.data.objects)]; bpy.ops.import_scene.fbx(filepath=p); bpy.context.view_layer.update(); r = {}
                for q in bpy.data.objects:
                    if q.type != "MESH": r[q.name] = R4(q.matrix_world.translation); continue
                    u = q.data.uv_layers.active; r[q.name] = {tuple(sorted((*[round(x, 2)+0. for x in q.matrix_world @ q.data.vertices[q.data.loops[l].vertex_index].co], *([round(x, 3) for x in u.data[l].uv] if u else ())) for l in p_.loop_indices)) for p_ in q.data.polygons}
                return r
            x, y = back(f"{HV}/fbx/{n}.fbx"), back(f); print("EXPORT", n, "tris", whole[2], "->", t, "solids", whole[1], "->", len(s.col), "solid tris", ct, "| all faces also in the upright file:", y[n+"_Side"] <= x[n], "solid:", y[f"COL_{n}_Side"] <= x["COL_"+n], "| faces gone", len(x[n])-len(y[n+"_Side"]), {k: q for k, q in y.items() if isinstance(q, list)}, flush=True)
            [bpy.data.objects.remove(q) for q in list(bpy.data.objects)]
        for k, r in SIDES[n].items():
            pp = LIM[n, r]; PP = sorted({pp[0], pp[0]/2, 0, pp[1]/2, pp[1]}); key = f"{n}_Side/{k}"
            if "ground" in A:
                B, D = [], []
                for a in range(80, 111, 5):
                    for sk in (.3, .6):
                        for p in PP: q, z = buried(n, r*a, sk, p); B += q; D += z
                # along = towards the open end, side = towards the side the room lies on (+) or the roof's side... both from the pivot
                if B:
                    al = [p.x*OPEN[n] for p in B]; Mx = lying.turn(n, r*90, .4); room = (Mx.to_3x3() @ V((0, 0, 1))).y; sd = [p.y*(1 if room > 0 else -1) for p in B]
                    G[key] = dict(along=[round(min(al), 1), round(max(al), 1)], side=[round(min(sd), 1), round(max(sd), 1)], deepest=round(min(D), 1))
                else: G[key] = None
                print("GROUND", key, G[key], "room side y", round((lying.turn(n, r*90, .4).to_3x3() @ V((0, 0, 1))).y, 1), flush=True)
            if "test" in A:
                C = {(a, sk, p): lying.test(n, r*a, sk, parts, p) for a in (80, 90, 100, 110) for sk in (.3, .45, .6) for p in PP}; w = min(C, key=lambda q: C[q]["inside"]); m = C[90, .45, 0]
                print("TEST", key, "cases", len(C), "least floor", C[w]["inside"], "at", w, "middle case", m, "least headroom", min(q["head"] for q in C.values()), flush=True)
    if "ground" in A: json.dump(G, open(HV+"/side_ground.json", "w"), indent=1)
