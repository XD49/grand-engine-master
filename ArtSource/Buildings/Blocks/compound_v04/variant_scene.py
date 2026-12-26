# blender -b --factory-startup -P variant_scene.py -- <out dir> <shots,comma>. A shot: <station><variant>:<out|in>:<day|night>, or <station>ALL:row:day = its three variants in a row from outside
import os, sys; K1 = os.path.dirname(os.path.abspath(__file__)); s1 = open(K1+"/compound_scene.py", encoding="utf8").read(); exec(compile(s1[:s1.index("STATE = dict")].replace("os.path.abspath(__file__)", "K1+'/x'"), "compound_scene.py", "exec")); import variants as vr
def world(L_):                                                           # stations on empty snow: (name, variant, x0, y0, turn)
    W = cp.World(); W.state = "RUNNING"; W.cold = set(); W.out = set(); W.coldst = set(); S = {}; W.name = {}; W.inside = set(); W.E = set(); W.sense = []; W.line = []; W.mast = []; W.breach = []; W.gate = {}
    for i, (n, v, x, y, t) in enumerate(L_): w, d = vr.size(n, v); p = W.at(x, y, w, d, t); p.name = n; vr.VAR[n][v](p); W.P = {}; S[n+str(i)] = ((x, y, x+(w if t % 2 == 0 else d)-1, y+(d if t % 2 == 0 else w)-1), t)
    F = cp.reach(W.G, W.AIR); [W.G.pop(k) for k in list(W.G) if F.get(k, 99) > 3]; W.name = {k: v[0] for k, v in S.items()}; r = list(W.name.values()); W.P = dict(S=S, L=[], box=(min(q[0] for q in r), min(q[1] for q in r), max(q[2] for q in r), max(q[3] for q in r)), rail=None); return W
OUT = dict(LOAD=((-7, -15, 1.7), (17, 8, 5.2), 66, (0, -6)), MELT=((-11, -20, 1.7), (17, 17, 15), 74, (-1, -8)), JOIN=((-9, -14, 1.7), (18, 7, 4.2), 66, (-1, -6)))
IN = dict(LOAD=((2.2, 14.6, 1.7), (20, 5.5, 3.4), 76, (11.5, 13.8)), MELT=((29.6, 3.6+5, 1.7), (15, 19, 6.5), 80, (25.5, 12.2)), JOIN=((2.0, 2.2, 1.7), (22, 7.6, 1.9), 74, (9, 2.4)))
for job in WANT.split(","):
    nv, n, t = job.split(":"); clear(); LAB.clear(); sc.render.resolution_x, sc.render.resolution_y = 1600, 900; st_, v = (nv[:-3], None) if nv.endswith("ALL") else (nv[:-1], "ABC".index(nv[-1]))
    if n == 'in' and nv[:-1] == 'JOIN': IN['JOIN'] = {0: ((3.0, 3.0, 1.7), (20, 8, 1.6), 74, (8.5, 3.2)), 1: ((4.0, 10.5, 1.7), (20, 10.4, 2.0), 80, (10, 11.2)), 2: ((6.6, 3.0, 1.7), (13, 7.6, 2.4), 82, (13.6, 6.9))}[v]
    if v is None: w, d = vr.SIZE[st_]; gap = 14; W = world([(st_, i, i*(w+gap), 0, 0) for i in range(3)]); T = 3*w+2*gap; cam_ = ((T/2, -T*.72, 34 if st_ != "MELT" else 46), (T/2, d/2, 5 if st_ != "MELT" else 13), 37 if st_ != "MELT" else 46, (w+gap/2, -5)); sc.render.resolution_y = 700
    else: W = world([(st_, v, 0, 0, 0)]); cam_ = dict(OUT if n == "out" else IN)[st_]
    Dug.AIR = W.AIR; Dug.COLD = set(); show(W.G, snow=.5, name="station"); land(W); caps(W); props(W); [lamp((x, y, z), WARM, e) for x, y, z, e in W.lamps]; tr = [i*(37+14) for i in range(3)] if v is None else [0]
    if st_ == "LOAD": track((-1, 2.5, 0), (38+(2*51 if v is None else 0), 2.5, 0), (60, 60)); W.props = []; keep_ = list(OBJ); works(W)
    if st_ == "LOAD" and v is None: [(lambda c: (sc.collection.objects.link(c), OBJ.append(c), setattr(c, "location", (dx, 0, 0))))(o.copy()) for o in [o for o in OBJ if o not in keep_] for dx in tr[1:]]
    cam.data.type = "PERSP"; look(*cam_[:3]); b = body(*cam_[3][:2], 1); light(t, 0); setattr(b, "location", (*cam_[3], 0)); 
    if t == "day": [setattr(o.data, "energy", o.data.energy*(1.5 if n == "in" and st_ == "JOIN" else .6 if n == "in" else .45)) for o in OBJ if o.type == "LIGHT"]
    if n == "row": [setattr(q.inputs[1], "default_value", -.0009) for q, _ in FOG]
    MATS.get("Glow") and setattr(MATS["Glow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"], "default_value", 1.15 if t == "day" else 1.7); shoot(f"{OUT_}/{nv}_{n}_{t}.png"); print("SEED", nv, n)
