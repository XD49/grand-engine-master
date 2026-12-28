# blender -b --factory-startup -P tower_scene.py -- <out dir> <modules,states,climb> [save]
import os, sys; K1 = os.path.dirname(os.path.abspath(__file__)); C4 = K1+"/../compound_v04"; s1 = open(C4+"/compound_scene.py", encoding="utf8").read(); exec(compile(s1[:s1.index("STATE = dict")].replace("os.path.abspath(__file__)", "C4+'/x'"), "compound_scene.py", "exec")); sys.path.insert(0, K1); import tower as tw
def cyl(a, b, r, m, T, n=14, r2=None):                                   # a drum from a to b along the first axis
    r2 = r2 or r; P = [T @ V((x, math.cos(6.2832*i/n)*q, math.sin(6.2832*i/n)*q)) for x, q in ((a, r), (b, r2)) for i in range(n)]; F = [tuple(range(n))[::-1], tuple(range(n, 2*n))]+[(i, (i+1) % n, n+(i+1) % n, n+i) for i in range(n)]
    c = sum(P, V((0, 0, 0)))/len(P); F = [f if (sum((P[i] for i in f), V((0, 0, 0)))/len(f)-c).dot(V(nrm([P[i] for i in f]))) > 0 else f[::-1] for f in F]; mesh([tuple(p) for p in P], F, [uv([P[i] for i in f], m, nrm([P[i] for i in f])) for f in F], [mt(m, 0.)], name="drum")
ARM = 3.5                                                                # v02: the lamp stands on a steel arm past the front edge of the low slab (Systems, SYS-TOWER-1), the lookout stays and turns it with two long rods
def top(x, y, z, on=True, hang=False, man=True):                         # the lamp and the lookout: stand-ins, the design is the Codex picture. The lamp looks to -x, the tall slab is behind it
    T = M.Translation((x, y, z)); B = []; L = T @ M.Translation((0, 0, 1.35)) @ M.Rotation(math.radians(-8), 4, "Y")
    if hang: T = M.Translation((x, y, z)); L = T @ M.Translation((0, 0, -1.5)) @ M.Rotation(math.radians(38), 4, "Y"); B.append(((-.07, -.07, -1.1), (.07, .07, .1), "CastSteel", T))
    else: B += [((-.35, -.35, 0), (.35, .35, .15), "CastSteel", T), ((-.09, -.09, .15), (.09, .09, .85), "CastSteel", T)]+[((-.09, s_*.62-.05, .75), (.09, s_*.62+.05, 1.45), "CastSteel", T) for s_ in (-1, 1)]+[((-.09, -.62, .75), (.09, .62, .87), "CastSteel", T)]
    cyl(-.55, .5, .52, "CastSteel", L, r2=.40); cyl(-.60, -.55, .45, "Lamp" if on else "CastSteel", L)
    if not hang: B += [((-.40, -.28, -.02), (ARM+1.1, .28, .16), "CastSteel", T), ((.44, -.50, 1.02), (.54, .50, 1.12), "CastSteel", T), ((1.76, -.44, .84), (1.84, .44, .91), "CastSteel", T)]+[((1.76, s_*.40-.04, .1), (1.84, s_*.40+.04, .88), "CastSteel", T) for s_ in (-1, 1)]+[((1.76, -.44, .1), (1.84, .44, .2), "CastSteel", T)]+[((0, s_*.36-.03, -.03), (ARM, s_*.36+.03, .03), "CastSteel", T @ M.Translation((.48, 0, 1.07)) @ M.Rotation(.093, 4, "Y")) for s_ in (-1, 1)]
    if man:
        P = T @ M.Translation((1.35+ARM, 0, 0)); a = lambda p, q, R_=None: B.append((p, q, "CastSteel", P @ R_ if R_ else P)); a((-.05, -.3, 0), (.4, .3, .45)); [a((-.62, s_*.17-.09, .42), (.1, s_*.17+.09, .60)) for s_ in (-1, 1)]; [a((-.64, s_*.17-.08, 0), (-.46, s_*.17+.08, .5)) for s_ in (-1, 1)]; Q = M.Translation((0, 0, .5)) @ M.Rotation(math.radians(-22), 4, "Y"); a((-.14, -.27, 0), (.16, .27, .68), Q); a((.12, -.34, -.45), (.24, .34, .72), Q); a((-.18, -.11, .72), (.08, .11, 1.0), Q); [a((-.78, s_*.34-.06, .50), (-.0, s_*.34+.06, .62), Q) for s_ in (-1, 1)]
        for i in range(20): t = 6.2832*i/20; c = Q @ M.Translation((.20, .34*math.sin(t), .90+.34*math.cos(t))) @ M.Rotation(-t, 4, "X"); a((-.015, -.062, -.015), (.015, .062, .015), c); i % 2 or a((-.012, -.012, 0), (.012, .012, .07), c)
    bxs(B, "lookout")
def world(G, box): W = cp.World(); W.state = "RUNNING"; W.cold = set(); W.G = G; W.AIR = set(); W.inside = set(); W.E = set(); W.P = dict(S={}, box=box); return W
def lay(G, x0=0, y0=0): return {(k[0]+x0, k[1]+y0, k[2]): v for k, v in G.items()}
def done(name, t="day"):
    light(t, 0); [setattr(q.inputs[1], "default_value", -.00005 if name != "close" else -.002) for q, _ in FOG]; sl.energy = 1.9; MATS["snow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = .05; shoot(f"{OUT_}/{name}.png"); from bpy_extras.object_utils import world_to_camera_view as wv; bpy.context.view_layer.update(); json.dump([(k, *(lambda q: (q.x, 1-q.y))(wv(sc, cam, V(q)))) for k, q in LAB], open(f"{OUT_}/{name}.json", "w"))
    if "save" in sys.argv: bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=f"{K1}/ScoutTower_{name}_v02.blend", relative_remap=True, copy=True)
def ortho(c, size, w, h, az=-13, el=11): cam.data.type = "ORTHO"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.ortho_scale = size; cam.data.clip_end = 3000; a, e = math.radians(az), math.radians(el); look(tuple(V(c)+V((math.sin(a)*math.cos(e), -math.cos(a)*math.cos(e), math.sin(e)))*300), tuple(c), 30); sc.render.resolution_x, sc.render.resolution_y = w, h
for job in WANT.split(","):
    clear(); LAB.clear(); sc.render.resolution_percentage = 100
    if job == "modules":                                                 # the five pieces side by side, and the tower they make
        A = {}
        for f, x in ((tw.foot, 0), (tw.shaft, 15), (tw.turn, 25), (lambda g: tw.head(g, 0, 1), 35), (lambda g: tw.shaft(g, 0, 0, 5, False), 40)): g = {}; f(g); A.update(lay(g, x))
        A.update(lay(tw.tower(6)[0], 55))
        W = world(A, (-8, -10, 70, 12)); show(A, snow=.4, name="tower"); land(W); caps(W); top(34.2, 5.5, 1); top(54.2, 5.5, 24); body(53.5, -4, .6); [LAB.append((n, p)) for n, p in dict(FOOT=(4, 0, -2.6), SHAFT=(19, 0, -2.6), TURN=(29, 0, -2.6), HEAD=(38, 0, -2.6), CROWN=(47, 0, -2.6), TOWER=(59, 0, -2.6), h0=(67.5, 0, 0), h1=(67.5, 0, 24), h2=(67.5, 0, 29), MAN=(53.5, -4, 0)).items()]; ortho((32.5, 3, 13), 80, 2400, 1080); done(job)
    if job == "states":
        A = {}; [A.update(lay(tw.tower(6, s_)[0], x)) for s_, x in (("RUNNING", 0), ("CRIPPLED", 22), ("DEAD", 54))]; W = world(A, (-18, -10, 70, 12)); show(A, snow=.45, name="tower"); land(W); caps(W); top(-.8, 5.5, 24); top(21.2, 5.5, 24, False); top(57.15, 4.5, 23.2, False, True, False); [body(x, -4, .6) for x in (-3, 19, 50)]
        for s_, x in (("RUNNING", 0), ("DEAD", 54)): g = tw.tower(6, s_)[0]; [LAB.append((f"{s_}_{i}", (x+a+.5, b+.5, c+.1))) for i, (a, b, c) in enumerate(tw.climb(g, s_ == "DEAD", (4, 4, 24)))]
        [LAB.append((n, (x, 0, -3.0))) for n, x in (("run", 4), ("cri", 26), ("dead", 53))]; ortho((28.5, 3, 13), 84, 2400, 1080); done(job)
    if job == "head":                                                    # the lamp on its arm, close
        A = tw.tower(6)[0]; W = world(A, (-18, -10, 24, 12)); show(A, snow=.45, name="tower"); land(W); caps(W); top(-.8, 5.5, 24); cam.data.type = "PERSP"; cam.data.sensor_fit = "HORIZONTAL"; sc.render.resolution_x, sc.render.resolution_y = 1600, 1000; look((-7.5, -7.5, 27.6), (2.6, 4.6, 25.0), 40); done(job)
    if job == "close":                                                   # the running tower from a man's height in front of it, as he sees the stair
        A = tw.tower(6)[0]; W = world(A, (-18, -10, 24, 12)); show(A, snow=.45, name="tower"); land(W); caps(W); top(-.8, 5.5, 24); b = body(.5, -8, .6); cam.data.type = "PERSP"; cam.data.sensor_fit = "VERTICAL"; sc.render.resolution_x, sc.render.resolution_y = 1100, 1400; look((-6, -25, 1.7), (3, 3, 13.6), 66); done(job)
