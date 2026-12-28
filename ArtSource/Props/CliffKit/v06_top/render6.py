# blender -b --factory-startup -P render6.py -- <out folder> [grey <blend>]      the 48 m line set into a snow hillside: ends run into the slope, snow ground on top hides the top edge
import sys, os, math, numpy as np; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
A = sys.argv[sys.argv.index("--")+1:]; OUT = A[0]; GREY = len(A) > 1; os.makedirs(OUT, exist_ok=True); D = {}
for f in ([A[2], A[3]] if GREY else [H+"/CliffTop_v06.blend", H+"/../v05_way/CliffWay_v05.blend"])+[H+"/../v04_ledge/CliffLedge_v04.blend", H+"/../v02/CliffSteep_v02.blend"]:
    with bpy.data.libraries.load(f) as (s, d): d.objects = [n for n in s.objects]
    D.update({o.name: o for o in d.objects if o})
seen = set()
for o in D.values():
    if GREY: o.data.materials.clear(); o.data.materials.append(flat("grey", (.12, .12, .125))); continue
    m = o.data.materials[0]
    if m.name not in seen: seen.add(m.name); fog(m, m.node_tree.nodes["Principled BSDF"])
def put(n, x=0, y=0, z=0): o = D[n if n.startswith("Cliff") else ("Cliff_" if n[:4] == "Hand" else "Cliff_Steep_")+n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, z)
G = [["End_L", "Hand_A1", "B", "Ledge_4b", "C", "End_R"], ["End_L", "Hand_A2", "C", "A", "Ledge_4", "End_R"], ["Top_End_L", "Hand_A3", "Top_C", "Ledge_2", "Top_B", "Top_End_R"]]
sm = lambda a, b, x: (lambda t: t*t*(3-2*t))(np.clip((x-a)/(b-a), 0, 1))
def noise(x, y): return .5*np.sin(.11*x+.07*y+1)+.35*np.sin(.23*x-.17*y+2)+.18*np.sin(.47*x+.39*y)+.08*np.sin(1.1*x-.8*y+3)
deep = lambda x: sm(-16.6, -15.4, x)*sm(-7.4, -8.6, x)+sm(-.6, .6, x)*sm(8.6, 7.4, x)            # the hand way and the ledge in the top row go further back
def height(x, y):
    """one snow surface: flat in front of the cliff, a slope on both sides that swallows its ends, a hilltop behind it that laps over the top edge and dips into the notch"""
    n = noise(x, y); a = np.abs(x+1.5*np.sin(.21*y)); side = sm(16.5, 22.5, a+.6*n); hill = 25.5*sm(-30, 12, y+3*n)+.05*np.maximum(y-12, 0)
    top = 24.05+.45*n+.10*np.maximum(y-6.5, 0)-2.1*np.exp(-((x+12.4)/1.75)**4)*(1-sm(9, 22, y)); foot = .25+.25*n+1.5*sm(3.5, 0, 2.2-y+0*x)*0+.5*np.exp(-((y+.6)/1.6)**2)
    low = foot*(1-side)+np.maximum(hill, foot)*side; hi = top*(1-side)+np.maximum(hill, top-1.2)*side; edge = sm(0, .4, y-7.0-1.7*deep(x)); return np.where(edge > 0, low+(hi-.25-low)*edge, low), hi
def hillside():
    xs = np.unique(np.concatenate([np.arange(-320, -44, 4.), np.arange(-44, 44, .5), np.arange(44, 321, 4.)])); ys = np.unique(np.concatenate([np.arange(-200, -70, 10.), np.arange(-70, -10, 2.), np.arange(-10, 4.5, .5), np.arange(4.5, 9.6, .1), np.arange(9.6, 20, .5), np.arange(20, 130, 5.)])); X, Y = np.meshgrid(xs, ys, indexing="ij"); Z = height(X, Y)[0]; n, m = X.shape
    me = bpy.data.meshes.new("hill"); me.from_pydata([tuple(p) for p in np.stack([X, Y, Z], 2).reshape(-1, 3).tolist()], [], [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("hill", me); sc.collection.objects.link(o); OBJ.append(o)
def cap():
    """the snow on top: comes forward over the rock's top edge, its front rolls down, thinner where the rock goes deep"""
    xs = np.arange(-21.7, 21.8, .35); ts = np.array([0, .12, .3, .6, 1, 1.6, 2.6, 4, 7, 12]); X = xs[:, None]*np.ones((1, len(ts))); f = 5.75+2.0*deep(xs)+1.2*sm(19.5, 21.7, np.abs(xs))+.30*np.sin(1.7*xs)+.18*np.sin(4.1*xs+1); Y = f[:, None]+ts[None, :]; Z = height(X, Y)[1]+.42+.18*np.sin(.9*X+2)-.5*sm(19.5, 21.7, np.abs(X))-np.interp(ts, [0, .12, .3, .6, 1], [1.0, .5, .2, .05, 0])[None, :]-.3*sm(6, 12, ts)[None, :]; n, m = X.shape
    me = bpy.data.meshes.new("cap"); me.from_pydata([tuple(p) for p in np.stack([X, Y, Z], 2).reshape(-1, 3).tolist()], [], [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("cap", me); sc.collection.objects.link(o); OBJ.append(o)
def scene():
    for r in range(3):
        for i, n in enumerate(G[r]): put(n, 8*i-20, 2*r, 8*r)
    put("Hand_Cone_A", -12); hillside(); cap()
R = lambda x, y: (setattr(sc.render, "resolution_x", x), setattr(sc.render, "resolution_y", y))
scene(); b = body(-5, -5, .3); b.location.z = float(height(np.array(-5.), np.array(-5.))[0]); R(1600, 900); light("day")
look((-10, -52, 4.5), (0, 3, 11), 60); shoot(OUT+"/hill_day.png")
if GREY: sys.exit()
look((-14, -150, 3), (0, 0, 12), 60); shoot(OUT+"/hill_far150_eye.png"); look((-14, -150, 3), (0, 0, 12), 24); shoot(OUT+"/hill_far150.png"); look((2, -13, 2.2), (-3.5, 2, 7), 60); shoot(OUT+"/ledge.png")
fire.location = (-6.5, -7, 1.1); light("night", 1500); look((-10, -36, 3.5), (-3, 3, 10), 60); shoot(OUT+"/hill_night.png"); clear()
R(900, 960)
for n in ("Top_A", "Top_B", "Top_C", "Top_End_L", "Top_End_R", "Ledge_4b"): put(n); body(-3.2, -3.4, .3); light("day"); look((-6, -19, 6), (0, 1, 4.0), 32); shoot(f"{OUT}/{n}.png"); clear()
