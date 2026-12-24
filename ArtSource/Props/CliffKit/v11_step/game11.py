# ART-CLIFF-6: the step pieces ready for the game. blender -b --factory-startup -P game11.py [-- <step blend> <out blend>]
# One FBX for each rock piece with its solid shape, and a snow cap for each top piece, made by the same code as the rest of the game kit (v08_game/game.py), then pushed up along the same crack.
import sys, os; H11 = os.path.dirname(os.path.abspath(__file__)); A = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []; sys.argv = sys.argv[:1]
os.environ["OUTF"] = os.environ.get("OUTF", H11+"/fbx"); src = open(H11+"/../v08_game/game.py", encoding="utf8").read(); i, j = src.index("SRC = ["), src.index("COL = {}; SNOW = []"); k = src.index("def solid(o):"); l = src.index("for o in ROCK: solid(o)")
G = {"__file__": os.path.abspath(H11+"/../v08_game/game.py"), "__name__": "kit"}; exec(compile(src[:i]+"\n"+src[src.index("def noise"):j]+"COL = {}\n"+src[k:l], "game.py", "exec"), G)
import bpy, numpy as np; sys.path.insert(0, H11); import step as ST; LG, COL = G["LG"], G["COL"]
with bpy.data.libraries.load(A[0] if A else H11+"/CliffStep_v11.blend") as (s, d): d.objects = list(s.objects)
ROCK = sorted(d.objects, key=lambda o: o.name); [bpy.context.scene.collection.objects.link(o) for o in ROCK]
flat_finish = G["finish"]
def cap(look, d, k):
    q = ST.LOOKS[look]; T = LG.TOPS[q["top"]]; xs = [q["c"]+f*q["w"] for f in (-1, -.6, -.3, 0, .3, .6, 1)]; own = [p for p in T if min(abs(p[0]-x) for x in xs) > .12]
    fine = sorted(own+[(x, float(np.interp(x, *zip(*T)))) for x in xs]); s = dict(ST.KIT[f"Cliff_Steep_Step_{look}3"]); ex = ST.grid(s); fy = lambda x: np.interp(x, ex[0][:, -1], ex[1][:, -1])
    def finish(name, vs, FC, bd, bend=None, row=0, drop=.55):
        out = []
        for x, y, z in vs: t = y-float(fy(x)); z += float(ST.lift(x, look, d, ST.wide(look, t))); out.append((x, y+max(0., float(np.interp(x, (-4, 4), fy(np.array((-4., 4.)))))-float(fy(x)))*float(G["sm"](.6, 4.4, t)), z))      # the snow of a pillar runs back to the same line as beside it
        return flat_finish(name, out, FC, bd, bend, row, drop)
    LG.TOPS[q["top"]] = fine; G["finish"] = finish
    try: return G["cap"](f"Cliff_Snow_Cap_Step_{look}_{'Up' if d > 0 else 'Down'}", s, k)
    finally: LG.TOPS[q["top"]] = T; G["finish"] = flat_finish
SNOW = [cap(L, d, 21+i) for i, L in enumerate(ST.LOOKS) for d in (1, -1)]
for o in ROCK: G["solid"](o)
for o in ROCK+SNOW:
    c = bpy.data.objects.new("COL_"+o.name, COL[o.name]); bpy.context.scene.collection.objects.link(c); bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); c.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.export_scene.fbx(filepath=f"{G['FBX']}/{o.name}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
    o.data.calc_loop_triangles(); c.data.calc_loop_triangles(); e = max((o.data.vertices[q.vertices[0]].co-o.data.vertices[q.vertices[1]].co).length for q in o.data.edges); print("PIECE", o.name, "| drawn", len(o.data.loop_triangles), "| solid", len(c.data.loop_triangles), "| size", [round(v, 1) for v in o.dimensions], "| longest edge %.2f" % e, "|", *[q.name for q in o.data.materials])
bpy.ops.wm.save_as_mainfile(filepath=A[1] if len(A) > 1 else H11+"/CliffStepGame_v11.blend")
