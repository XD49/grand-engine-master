# blender -b --factory-startup -P render_looks.py -- <out folder> [A B C]     concept stills, Blender, not the game
import sys, os; HL = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [HL, HL+"/../../../Vehicles/Plane1/v01"]; KL = [a for a in sys.argv[sys.argv.index("--")+2:] if a in "ABC"] or list("ABC"); sys.argv = sys.argv[:sys.argv.index("--")+2]
import render_plane as RP; from render_plane import *; import looks
M.append(plain("core", (1, .27, .035), .4, 1.5)); I = plain("ice", (.38, .50, .58), .22); I.node_tree.nodes["Principled BSDF"].inputs["Alpha"].default_value = .72; I.surface_render_method = "DITHERED"; M.append(I); M.append(tint(ST[1], (.75, .24, .20)))
def frost(a):
    for m in (M[0], M[1], M[9]):
        for n in m.node_tree.nodes:
            if n.type == "MAP_RANGE" and .75 < n.inputs[1].default_value < 1 and .8 < n.inputs[2].default_value < 1.1: n.inputs[1].default_value, n.inputs[2].default_value = (.86, .94) if a else (.985, 1.06)
def ground(w, asleep):
    n = 90; H = lambda x, y: (.75*math.exp(-(x/(w+.6))**4)*math.exp(-((y-2.6)/1.5)**2)+.42*math.exp(-((x+w+.7)/.9)**2-(y/1.8)**2) if asleep else 0)+.10*math.sin(x*.33+1)*math.sin(y*.27)*min(1, max(0, (math.hypot(x, y)-4)/6))
    X = [(i-n/2)*(.35 if abs(i-n/2) < 20 else 1) for i in range(n+1)]; X = [x if abs(x) < 7 else math.copysign(7+(abs(i-n/2)-20)*4.5, x) for i, x in enumerate(X)]
    me = bpy.data.meshes.new("g"); me.from_pydata([(x, y, H(x, y)) for x in X for y in X], [], [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]); me.materials.append(MATS["snow"]); me.polygons.foreach_set("use_smooth", [True]*len(me.polygons)); o = bpy.data.objects.new("g", me); sc.collection.objects.link(o); OBJ.append(o)
def day(): air("clear"); fogsync(); sun.data.energy = 2.3; sc.view_settings.exposure = -.75; sun.rotation_euler = (math.radians(52), 0, math.radians(-48))
def lamp(p, e): fl.energy = e; fl.color = (1, .5, .2); fire.location = p
for k in KL:
    s, c, d = looks.ALL[k](); z = max(p[2] for p in s.v); u, cu, _ = looks.ALL[k](True); zu = max(p[2] for p in u.v); x = [p[0] for p in s.v]; print("SIZE", k, "asleep high %.1f wide %.1f core at %.2f | awake high %.1f core at %.1f" % (z, max(x)-min(x), c.z, zu, cu.z), "tris", sum(len(f)-2 for f in s.F))
    clear(); frost(1); ground(d[0], True); put(s); put(looks.ice(d)); b = body(-d[0]-1.5, -2.1, 2.0); b.location.z = 0; day(); lamp(c+V((0, -.25, -.1)), 25); R(1200, 1000); persp((-4.6, -8.6, 2.1), (-.35, 0, 1.45), 47); shoot(f"{OUT}/look_{k}_sleep.png")
    air("game"); fogsync(); lamp(c+V((0, -.25, -.1)), 25); R(1200, 600); persp((-9, -28.5, 1.75), (0, 0, 1.6), 26); shoot(f"{OUT}/look_{k}_30.png")
    clear(); frost(0); ground(d[0], False); put(u); b = body(-3.6, -2.6, 2.0); b.location.z = 0; day(); lamp(cu+V((0, -.25, 0)), 25); R(1200, 1000); persp((-6.4, -11.6, 2.0), (-.3, 0, 2.75), 47); shoot(f"{OUT}/look_{k}_up.png")
