# blender -b --factory-startup -P render11.py -- <out folder> [game blend of the step pieces]      each step between two level stretches 2 m apart, with the ground ramps it asks for
import sys, os, numpy as np; H11 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H11+"/../v08_game", H11+"/../v10_far"]; A11 = [a for a in sys.argv[sys.argv.index("--")+1:]]; sys.argv = sys.argv[:sys.argv.index("--")+1]+[A11[0]]
import render8 as R8, bpy; load = bpy.data.libraries.load; PIECES = []
for p in [A11[1] if len(A11) > 1 and A11[1] != "far" else H11+"/CliffStepGame_v11.blend"]+([H11+"/CliffStepFar_v11.blend"] if os.path.exists(H11+"/CliffStepFar_v11.blend") else []):
    with load(p) as (s, d): names = [n for n in s.objects if not n.startswith("COL_")]; d.objects = names[:]
    PIECES += zip(names, d.objects)
for n, o in PIECES:                                        # before render10 is read, so its game fog reaches these materials too
    R8.D[n] = o; m = o.data.materials[0] if len(o.data.materials) else None
    if "Snow" in n: o.data.materials.clear(); o.data.materials.append(R8.MATS["snow"])
    elif m is None: o.data.materials.append(R8.flat("grey", (.12, .12, .125)))
    elif m not in R8.seen: R8.seen.add(m); R8.fog(m, m.node_tree.nodes["Principled BSDF"])
from render10 import *; aim = look
CR = dict(Gully=(.35, .75), Nose=(1.75, .55)); LIFT = 2.
def up(x, a, b): return LIFT*ss(a, b, x)
def ground(look, d):
    """foot: full height at the crack, down to the low stretch over 4 m. Top: the 2 m over 4.3 m, the crack in the middle"""
    c, w = CR[look]; f = lambda x: up(d*(x-c), -w-4, -w); t = lambda x: up(d*(x-c), -2.15, 2.15); return f, t
def hill(look, d):
    f, t = ground(look, d); xs = np.concatenate([np.arange(-200, -28, 6.), np.arange(-28, 28.1, .4), np.arange(30, 201, 6.)])
    for nm, ys, g, z in (("foot", np.concatenate([np.arange(-120, -12, 6.), np.arange(-12, 1.6, .5)]), f, .12), ("top", np.concatenate([np.arange(8.2, 14, .5), np.arange(14, 80, 4.)]), t, 24.02)):
        X, Y = np.meshgrid(xs, ys, indexing="ij"); fade = 1 if nm == "top" else ss(-60, -8, Y); Z = z+g(X)*fade+(.10*noise(X, Y) if nm == "foot" else .16*noise(X, Y)*ss(9, 13, Y)); n, m = X.shape
        me = bpy.data.meshes.new(nm); me.from_pydata([tuple(p) for p in np.stack([X, Y, Z], 2).reshape(-1, 3).tolist()], [], [(i*m+j, (i+1)*m+j, (i+1)*m+j+1, i*m+j+1) for i in range(n-1) for j in range(m-1)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new(nm, me); sc.collection.objects.link(o); OBJ.append(o)
ROWS = [("B", "A", "C", "B", "C", "A"), ("C", "B", "A", "A", "B", "C"), ("D", "B", "E", "A", "C", "D")]
def scene(look, d, far=False, step=True):
    clear(); near_put = far_put if far else R8.put; t = "Up" if d > 0 else "Down"
    for r, L in enumerate(ROWS):
        for i, n in enumerate(L):
            x = 8*(i-3) if i < 3 else 8*(i-2); h = LIFT if (x > 0) == (d > 0) else 0.; n = ("Steep_Top_" if r == 2 else "Steep_")+n; near_put(n, x, 2*r, 8*r+h)
            if r == 2: near_put("Snow_Cap_"+n[-1], x, 4, 16+h)
        if step: near_put(f"Step_{look}_{t}{r+1}", 0, 2*r, 8*r)
    if step: near_put(f"Snow_Cap_Step_{look}_{t}", 0, 4, 16)
    hill(look, d)
if __name__ == "__main__" and "far" in A11:                               # near against far at the swap
    R(1920, 1080)
    for look in CR:
        for d, t in ((1, "Up"), (-1, "Down")):
            for far in (0, 1):
                scene(look, d, far)
                for kind, m in (("game", 120), ("clear", 120), ("clear", 50)): air(kind); aim((-8, -m, 3), (0, 0, 12), 70); shoot(f"{OUT}/s_{look}_{t}_{kind}{m}_{far}.png")
            for kind, m in (("game", 120), ("clear", 120)): print("CHANGE", look, t, kind, m, "m: mean %.2f, worst 1 in 100 patches %.2f, worst patch %.2f grey steps" % change(*(f"{OUT}/s_{look}_{t}_{kind}{m}_{f}.png" for f in (0, 1))))
    sys.exit()
if __name__ == "__main__":
    ONLY = os.environ.get("ONLY", "").split(",") if "ONLY" in os.environ else None
    for look in CR:
        for d, t in ((1, "Up"), (-1, "Down")):
            scene(look, d); f = ground(look, d)[0]; b = body(-5*d, -4, 0); b.location.z = float(f(np.array(-5.*d)))+.12
            for n, a, e, v in (("front", (-6*d, -34, 5), (0, 3, 12.6), 62), ("walk", (-9*d, -9, 1.9), (3*d, 2, 7.5), 70), ("top", (-7*d, 15, 28.5), (2*d, 5, 24), 70), ("lip", (-3*d, -14, 24), (.8, 6, 24.2), 55), ("far", (-10, -110, 3), (0, 0, 12), 40)):
                if ONLY and n not in ONLY: continue
                R(1600, 900); air("game" if n == "far" else "clear"); aim(a, e, v); shoot(f"{OUT}/{look}_{t}_{n}.png")
