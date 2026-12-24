# blender -b --factory-startup -P render8.py -- <out folder> [kit blend]      the game kit in a rough snow hillside: caps on top, skirts at the ends, each higher row one piece longer
import sys, os, numpy as np; A8 = sys.argv[sys.argv.index("--")+1:]; H = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H+"/../../../Materials/MaterialMakerTrial/v4_density_trim"]; from rig import *
OUT = A8[0]; os.makedirs(OUT, exist_ok=True); D = {}
with bpy.data.libraries.load(A8[1] if len(A8) > 1 else H+"/CliffGame_v08.blend") as (s, d): names = [n for n in s.objects if not n.startswith("COL_")]; d.objects = names[:]
D = dict(zip(names, d.objects)); seen = set()
for o in D.values():
    if "Snow" in o.name: o.data.materials.clear(); o.data.materials.append(MATS["snow"]); continue
    m = o.data.materials[0] if len(o.data.materials) else None
    if m is None: o.data.materials.append(flat("grey", (.12, .12, .125)))
    elif m not in seen: seen.add(m); fog(m, m.node_tree.nodes["Principled BSDF"])
ss = lambda a, b, x: (lambda t: t*t*(3-2*t))(np.clip((np.asarray(x, float)-a)/(b-a), 0, 1))
def noise(x, y): return .5*np.sin(.11*x+.07*y+1)+.35*np.sin(.23*x-.17*y+2)+.18*np.sin(.47*x+.39*y)+.08*np.sin(1.1*x-.8*y+3)
HALF = 32.; DIP = (-8.5, 2.2, 5.0)
def ground(x, y):
    """level strip at the foot, a bank of about 40 degrees past each end, the hill behind at the height of the top, dipped behind the notch"""
    n = noise(x, y); bank = np.clip((np.abs(x)-HALF+5.+.7*n)*1., 0, 25); bank = np.where(bank < 2, bank**2/4, bank-1); bank = np.where(bank > 22, 22+2.3*(1-np.exp(-(bank-22)/2.3)), bank); foot = .12+.12*n
    w = DIP[1]/2+(DIP[2]-DIP[1])/2; dip = 2.05*ss(w+.4, DIP[1]/2, np.abs(x-DIP[0]))*ss(20, 12, y); top = 24+.25*n*ss(8, 14, y)+.07*np.maximum(y-10, 0)-dip
    front = np.maximum(foot, bank*ss(-34, -6, y)); return np.where(y > cut(x), top, front), top
def cut(x): return np.where(np.abs(x) > HALF+20, 99, 6.9+1.2*ss(2, 0, np.abs(x-DIP[0])-1.5))
def hill():
    xs = np.unique(np.round(np.concatenate([np.arange(-320, -64, 4.), np.arange(-64, 64.1, .5), np.arange(68, 321, 4.)]), 3)); ys = np.unique(np.round(np.concatenate([np.arange(-200, -40, 8.), np.arange(-40, 4, 1.), np.arange(4, 10, .2), np.arange(10, 24, 1.), np.arange(24, 130, 6.)]), 3)); X, Y = np.meshgrid(xs, ys, indexing="ij"); Z = ground(X, Y)[0]; n, m = X.shape
    me = bpy.data.meshes.new("hill"); me.from_pydata([tuple(p) for p in np.stack([X, Y, Z], 2).reshape(-1, 3).tolist()], [], [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("hill", me); sc.collection.objects.link(o); OBJ.append(o)
def put(n, x=0, y=0, z=0, lay=False):
    o = D["Cliff_"+n].copy(); sc.collection.objects.link(o); OBJ.append(o); o.location = (x, y, z)
    if lay:
        o.data = o.data.copy()
        for v in o.data.vertices: v.co.z += float(ground(np.array(v.co.x+x), np.array(min(v.co.y+y, 6.)))[0])-z
W3 = lambda t: ["Steep_"+q if q != "H" else "Hand_%s" for q in t.split()]
G = [W3("End_L C A H B C Ledge_4b A End_R"), W3("End_L B C B H A B C Ledge_4 B End_R"), W3("Top_End_L Top_E Top_B Top_C Top_A H Top_D Top_B Ledge_2 Top_A Top_C Top_E Top_End_R")]
CAP = dict(Steep_Ledge_2="Plain", Steep_Top_End_L="End_L", Steep_Top_End_R="End_R")
def scene(k, snow=True):
    for r, L in enumerate(G):
        for i, n in enumerate(L):
            n = n % k+str(r+1) if "%" in n else n; x = 8*i-8*(len(L)-1)/2; put(n, x, 2*r, 8*r)
            if snow and r == 2: put("Snow_Cap_"+CAP.get(n, "Hand_"+k if "Hand" in n else n[-1]), x, 4, 16)
            if snow and "End" in n: put("Snow_Skirt_"+n[-5:], x, 2*r, 0, True)
    put("Hand_Cone_"+k, -8); hill()
R = lambda x, y: (setattr(sc.render, "resolution_x", x), setattr(sc.render, "resolution_y", y))
if __name__ == "__main__":
    R(1600, 900)
    for k in "AB":
        DIP = (-8.5, 2.2, 5.0) if k == "A" else (-7.2, 2.5, 4.5); scene(k); b = body(-5, -5, .3); b.location.z = float(ground(np.array(-5.), np.array(-5.))[0]); light("day")
        look((-4, -52, 4.5), (3, 3, 12), 70); shoot(f"{OUT}/{k}_day.png")
        if k == "A":
            look((-14, -150, 3), (0, 0, 12), 70); shoot(OUT+"/far150.png"); look((20, -10, 5), (36, 3, 10), 70); shoot(OUT+"/end_R.png"); look((-20, -12, 5), (-36, 3, 10), 70); shoot(OUT+"/end_L.png"); look((8, -6, 29), (-6, 5, 23.5), 70); shoot(OUT+"/top.png")
            fire.location = (-3.5, -7, 1.1); light("night", 1500); look((-4, -36, 3.5), (0, 3, 10), 70); shoot(OUT+"/night.png"); light("day")
        look((-8.3, 11.5, 24.2), (-8, 0, 21.5), 70); shoot(f"{OUT}/{k}_notch.png"); look((-8.3, -14, 19), (-8, 6, 22), 60); shoot(f"{OUT}/{k}_lip.png"); clear()
