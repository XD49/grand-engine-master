# blender -b --factory-startup -P render5.py -- <out>      ART-WRECK-FOOT-1 stills. Blender, not the game
import sys, os; HG = os.path.dirname(os.path.abspath(__file__)); O5 = sys.argv[sys.argv.index("--")+1]; sys.path[:0] = [HG, HG+"/../v04", HG+"/../v03", HG+"/../v02", HG+"/../v01"]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[O5, "none"]; import check5, tail5 as T5
p = HG+"/../v03/render3.py"; __file__ = p; exec(compile(open(p, encoding="utf8").read(), p, "exec"), globals()); from tail4 import GUN, RAG, rag, lay
def ground5(hi):
    n = 121; xs = np.linspace(-60, 60, n); xs = np.sign(xs)*(np.abs(xs)/60)**1.5*60; v = [(x, y+3.7, hi(x, y+3.7)) for x in xs for y in xs]; me = bpy.data.meshes.new("hill"); me.from_pydata(v, [], [(i*n+j, (i+1)*n+j, (i+1)*n+j+1, i*n+j+1) for i in range(n-1) for j in range(n-1)]); me.materials.append(MT[2]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("hill", me); sc.collection.objects.link(o); OBJ.append(o); return o
def put5(g, sl, new):
    """g = the ground over the plane's 0 at the middle; the wreck stays at 0 and the ground moves"""
    clear(); G = tail3.rise(sl); base = G(3.7); up = T5.seat(lambda x, y: g(x, y)+base, sl) if new else 0; hi = lambda x, y: g(x, y)+base-up; ground5(hi); T, li, f = (T5.make5 if new else tail3.make3)(MT, sc.collection.objects.link, sl); OBJ.extend(T)
    if new: o = tail3.obj(T5.LEAF, "leaf", MT, sc.collection.objects.link); x, y, _ = T5.LEAF_AT; e = .5; N = V((-(hi(x+e, y)-hi(x-e, y)), -(hi(x, y+e)-hi(x, y-e)), 2*e)).normalized(); o.matrix_world = Matrix.Translation((x, y, hi(x, y)+.03)) @ V((0, 0, 1)).rotation_difference(N).to_matrix().to_4x4(); OBJ.append(o)
    bpy.context.view_layer.update(); return hi
T5.LEAF = T5.tail5(3)[4]["leaf"]; R(1600, 900)
def flat60(kind, sl): return check5.made(kind, sl)
JOBS = [("hump", flat60("hump", 11), 11), ("hollow", flat60("hollow", 11), 11), ("lean", flat60("leans to the door", 11), 11), ("lean2", flat60("leans from the door", 11), 11)]+[(f"seed{k}", check5.real(k)[0], T5.FILE(check5.real(k)[1])) for k in "123"]
for n, g, sl in JOBS:
    for new in (0, 1):
        hi = put5(g, sl, new); man(-5.6, 2.4, 1.6, hi(-5.6, 2.4)); air2("clear")
        for c_, (x, y), t, l in (("door", (-12.5, 1.0), (0, 4.2, .6), 62), ("low", (8.5, 14.5), (0, 5, hi(0, 9)*.5+.6), 66)): aim((x, y, hi(x, y)+2.3), t, l); shoot(f"{OUT}/{n}_{c_}_{new}.png")
