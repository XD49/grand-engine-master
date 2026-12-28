# blender -b --factory-startup -P mock16.py -- <report dir of ld-cliff-test-2> <out dir> <views.json> <0 none, 1 with the end drifts, 2 with them and the buried rim cut off, for the view from the crash>      the Level Designer's mock-up (test1_still.py) with the drifts laid over its four banks
import sys, os, math; HM = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HM); AR = sys.argv[sys.argv.index("--")+1:]
code = open(HM+"/../../../../tools/level/ld_gen8/test1_still.py", encoding="utf8").read().replace("os.path.dirname(__file__)", repr(HM+"/../../../../tools/level/ld_gen8")); a, b = code.split("w=bpy.data.worlds.new('w')"); sys.argv = sys.argv[:sys.argv.index("--")+1]+AR[:3]
ENDS = dict(East=("L", "S", "R", "W"), West=("L", "S", "R", "W"))
def ends(csvrows):
    for p in csvrows:
        if p["row"] == "1" and "Steep_End_" in p["file"]: s = p["file"][-1]; yield p, s, "S" if s == "L" else "W"
exec(a)
if AR[3] != "0":
    CUT = AR[3] == "2"; import drift16; S16, rm = drift16.load(bpy)
    for p, s, k in ends(csv.DictReader(open(R+"/pieces.csv"))):
        for o in drift16.objects(bpy, k, s, S16, lib["Cliff_Steep_Top_A"].materials[0], SN): o.matrix_world = Matrix.Translation((float(p["x"]), float(p["z"]), float(p["height"]))) @ Matrix.Rotation(-math.radians(float(p["turn"])-180), 4, "Z"); bpy.context.collection.objects.link(o)
        if not CUT: continue
        import bmesh; bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if (lambda q: q.z < h(q.x, q.y)-(0 if q.y < 135 else .5))(o.matrix_world @ f.calc_center_median())], context='FACES'); bm.to_mesh(o.data)      # picture only: the ground file starts at 110, so the buried rim would show from the crash
exec("w=bpy.data.worlds.new('w')"+b)
