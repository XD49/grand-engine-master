# ART-CLIFF-7: walls that turn 15 degrees, Out (away from him) and In (towards him), three rows each, a snow cap for each. blender -b --factory-startup -P turn14.py [-- <out blend>]
# No new picture: each piece is a finished, painted wall of the kit, bent by the kit's own corner rule along one line in its middle. The two far twins use the far kit's picture too.
import sys, os; H14 = os.path.dirname(os.path.abspath(__file__)); A = sys.argv[sys.argv.index("--")+1:] if "--" in sys.argv else []; sys.argv = sys.argv[:1]; K0 = H14+"/.."
os.environ["OUTF"] = os.environ.get("OUTF", H14+"/fbx"); src = open(K0+"/v08_game/game.py", encoding="utf8").read(); i, j = src.index("SRC = ["), src.index("COL = {}; SNOW = []"); k = src.index("def flat("); k2 = src.index("SNOW.append(cap(P+\"Cap_Plain\""); l, l2 = src.index("def solid(o):"), src.index("for o in ROCK: solid(o)")
G = {"__file__": os.path.abspath(K0+"/v08_game/game.py"), "__name__": "kit"}; exec(compile(src[:i]+"\n"+src[src.index("def noise"):j]+"COL = {}\n"+src[k:k2]+"\n"+src[l:l2], "game.py", "exec"), G)
import bpy, bmesh, math, numpy as np; C, LG, COL = G["C"], G["LG"], G["COL"]
ANGLE = float(os.environ.get("ANGLE", 15)); LOOKS = {"Out": (ANGLE, ("Steep_C", "Steep_A", "Steep_Top_D")), "In": (-ANGLE, ("Steep_B", "Steep_C", "Steep_Top_E"))}      # chosen so that no row carries the same wall as the row under it
if "LOOKS15" in os.environ: LOOKS = eval(os.environ["LOOKS15"])                       # ART-CLIFF-10: other walls bent by the same rule, see v15_turn15b/turn15.py
SRC = {"Steep_A": "v02/CliffSteep_v02", "Steep_B": "v02/CliffSteep_v02", "Steep_C": "v02/CliffSteep_v02", "Steep_Top_D": "v04_ledge/CliffLedge_v04", "Steep_Top_E": "v04_ledge/CliffLedge_v04", **{f"Steep_Top_{q}": "v06_top/CliffTop_v06" for q in "ABC"}}; SRC = {n: f for n, f in SRC.items() if any(n in L for _, L in LOOKS.values())}
def crease(me):
    b = bmesh.new(); b.from_mesh(me); bmesh.ops.bisect_plane(b, geom=b.verts[:]+b.edges[:]+b.faces[:], plane_co=(0, 0, 0), plane_no=(1, 0, 0), dist=1e-4); bmesh.ops.triangulate(b, faces=b.faces); b.to_mesh(me); b.free()
def bend(me, a, row):
    """the rule of cliff2.bent, on the mesh itself"""
    t = math.radians(a)
    for v in me.vertices:
        x, y, z = v.co; y += row*C.SET; c, s = (1, 0) if x <= 0 else (math.cos(t), math.sin(t)); q = x+(-1 if x <= 0 else 1)*y*math.tan(t/2)*(1-abs(x)/4); v.co = (c*q-s*y, s*q+c*y-row*C.SET, z)
    me.update()
if __name__ == "__main__":
    new = []
    for f in sorted(set(SRC.values())):
        with bpy.data.libraries.load(f"{K0}/{f}.blend") as (s, d): d.objects = ["Cliff_"+n for n in SRC if SRC[n] == f and "Cliff_"+n in s.objects]
    for tag, (a, L) in LOOKS.items():
        for r, n in enumerate(L):
            o = bpy.data.objects["Cliff_"+n].copy(); o.data = o.data.copy(); o.name = o.data.name = f"Cliff_Steep_Turn15_{tag}_Row{r+1}"; bpy.context.scene.collection.objects.link(o)
            G["solid"](o); c = COL[o.name]                                # the solid shape is thinned while flat, so its sides stay the shared sides; then both are bent
            for m in (o.data, c): crease(m); bend(m, a, r)
            new.append(o)
        top = L[2].split("_")[-1]; T = LG.TOPS[top]; LG.TOPS[top] = sorted(T+[(0., float(np.interp(0, *zip(*T))))]) if all(abs(p[0]) > 1e-6 for p in T) else T
        new.append(G["cap"](f"Cliff_Snow_Cap_Turn15_{tag}", G["flat"]("Top_"+top), 31+len(new), ("corner", a))); LG.TOPS[top] = T
    [bpy.data.objects.remove(bpy.data.objects["Cliff_"+n]) for n in SRC]
    for o in new:
        c = bpy.data.objects.new("COL_"+o.name, COL[o.name]); bpy.context.scene.collection.objects.link(c); bpy.ops.object.select_all(action="DESELECT"); o.select_set(True); c.select_set(True); bpy.context.view_layer.objects.active = o
        bpy.ops.export_scene.fbx(filepath=f"{G['FBX']}/{o.name}.fbx", use_selection=True, object_types={"MESH"}, axis_forward="-Z", axis_up="Y", bake_space_transform=True, apply_scale_options="FBX_SCALE_ALL", mesh_smooth_type="FACE", add_leaf_bones=False, bake_anim=False)
        o.data.calc_loop_triangles(); c.data.calc_loop_triangles(); e = max((o.data.vertices[q.vertices[0]].co-o.data.vertices[q.vertices[1]].co).length for q in o.data.edges); print("PIECE", o.name, "| drawn", len(o.data.loop_triangles), "| solid", len(c.data.loop_triangles), "| size", [round(v, 1) for v in o.dimensions], "| longest edge %.2f" % e, "|", *[q.name for q in o.data.materials])
    bpy.ops.wm.save_as_mainfile(filepath=A[0] if A else H14+"/CliffTurn15_v14.blend")
