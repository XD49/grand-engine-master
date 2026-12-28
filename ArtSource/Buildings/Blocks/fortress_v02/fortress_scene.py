# The scene of ../compound_v02 for the fortress on posts. blender -b --factory-startup -P fortress_scene.py -- <out dir> <shots,comma> [save]. A shot: <seed>:<name>:<day or night>, name = air, or one of EYE
import os, sys; K_ = os.path.dirname(os.path.abspath(__file__)); sys.dont_write_bytecode = True; S2 = K_+"/../v02/scene.py"; src = open(S2, encoding="utf8").read(); cut = src.index("V_ = {")
exec(compile(src[:cut].replace("os.path.abspath(__file__)", "S2"), "scene.py", "exec")); sys.path.insert(0, K_); import fortress as ft; import compound as cp; add = bk.add; from collections import defaultdict
Dug = cp.Dug; bk.Mesh = Dug; 
def mesh(vs, F, uvs, ms, mi=None, smooth=False, name="o"):               # as rig.py, but filled in one go: a compound has 100,000 faces
    import numpy as np
    me = bpy.data.meshes.new(name); me.from_pydata(vs, [], F); a, b = me.uv_layers.new(name="tile"), me.uv_layers.new(name="macro"); n = len(me.loops); ix = np.empty(n, dtype=np.int32); me.loops.foreach_get("vertex_index", ix); co = np.array(vs, dtype=np.float32)[ix]
    a.uv.foreach_set("vector", np.array([q for us in uvs for q in us], dtype=np.float32).ravel()); b.uv.foreach_set("vector", np.stack([(co[:, 0]+co[:, 1]*.7+3.3)/7.3, co[:, 2]/7.3], 1).astype(np.float32).ravel()); [me.materials.append(m) for m in ms]
    me.polygons.foreach_set("material_index", np.array(mi if mi else [0]*len(F), dtype=np.int32)); me.polygons.foreach_set("use_smooth", np.full(len(F), smooth)); me.update(); o = bpy.data.objects.new(name, me); sc.collection.objects.link(o); OBJ.append(o); return o
wob = lambda x, y: .5+.25*math.sin(x*.31+1.3*math.sin(y*.17))+.25*math.cos(y*.27+1.1*math.sin(x*.13))
def land(W):                                                             # the snow: a sheet with a hole under every floor, banked up against the walls
    G = W.G; x0, y0, x1, y1 = W.P["box"]; x0, y0, x1, y1 = x0-60, y0-60, x1+60, y1+60; dug = {k[:2] for k in G if k[2] == -1}|{k[:2] for k in W.AIR}; wall = {k[:2] for k in G if k[2] == 0 and k[:2] not in dug and G[k][0] != "Rubble"}|{k[:2] for k in G if k[2] == 0 and k[:2] in dug and G[k][0] in ("Block", "Cast")}; near = {}
    for x, y in wall:
        for a in (0, 1):
            for b in (0, 1): near[(x+a, y+b)] = 0
    for n in (1, 2):
        for x, y in [k for k, v in near.items() if v == n-1]:
            for a, b in cp.D2: near.setdefault((x+a, y+b), n)
    zero = {(x+a, y+b) for x, y in dug for a in (0, 1) for b in (0, 1)}; own = {(x+a, y+b) for x, y in dug-wall for a in (0, 1) for b in (0, 1)}
    def h(x, y):
        if (x, y) in own: return 0.
        w = wob(x, y); return {0: .75, 1: .42, 2: .16}.get(near.get((x, y)), .10)*w*(1.0 if (x, y) not in zero else .8)
    idx = {}; vs = []; F = []
    def v(x, y):
        if (x, y) not in idx: idx[x, y] = len(vs); vs.append((x, y, h(x, y)))
        return idx[x, y]
    for x in range(x0, x1):
        for y in range(y0, y1):
            if (x, y) not in dug: F.append((v(x, y), v(x+1, y), v(x+1, y+1), v(x, y+1)))
    cen = [((vs[f[0]][0]+.5)//1, (vs[f[0]][1]+.5)//1) for f in F]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"], flat("packed", (.40, .41, .425))], [1 if c in W.inside and c not in W.E else 0 for c in cen], smooth=True, name="ground")      # inside the wall the snow is trodden and full of soot
    q = 900; mesh([(x0-q, y0-q, 0), (x1+q, y0-q, 0), (x1+q, y0+.2, 0), (x0-q, y0+.2, 0), (x0-q, y1-.2, 0), (x1+q, y1-.2, 0), (x1+q, y1+q, 0), (x0-q, y1+q, 0), (x0-q, y0, 0), (x0+.2, y0, 0), (x0+.2, y1, 0), (x0-q, y1, 0), (x1-.2, y0, 0), (x1+q, y0, 0), (x1+q, y1, 0), (x1-.2, y1, 0)], [(0, 1, 2, 3), (4, 5, 6, 7), (8, 9, 10, 11), (12, 13, 14, 15)], [[(0, 0)]*4]*4, [MATS["snow"]], name="far ground")
def hill(W):                                                             # the slope as it was found. Under any block the ground is bare earth: a roof keeps the snow off everything below it (world rule); the trodden snow of the yards lies on the floors
    idx = {}; vs = []; F = []; mi = []; NEAR = {(x+a, y+b) for x, y in W.E|W.piers for a in ran(-1, 2) for b in ran(-1, 2)}
    def v(x, y, z, k):
        if (x, y, k) not in idx: idx[x, y, k] = len(vs); vs.append((x, y, z))
        return idx[x, y, k]
    roof = {k[:2] for k in W.G}; under = lambda x, y: all((x+a, y+b) in roof for a in (-1, 0) for b in (-1, 0))            # a corner is bare if the four cells round it are covered
    g = lambda x, y: ft.out_(x, y)+(.05+.08*wob(x, y) if under(x, y) else (.40 if (x, y) in NEAR else .22)*wob(x, y)); C4 = ((0, 0), (1, 0), (1, 1), (0, 1))
    for x in range(-180, 250):
        for y in range(-150, 240): F.append(tuple(v(x+a, y+b, g(x+a, y+b), "o") for a, b in C4)); mi.append(2 if (x, y) in roof else 0)
    for x, y in W.yard:
        z = ft.lev(y)
        if (x, y, z) not in W.G and (x, y, z-1) in W.G: F.append(tuple(v(x+a, y+b, z+.03+.10*wob(x+a, y+b), z) for a, b in C4)); mi.append(1)
    mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"], flat("packed", (.40, .41, .425)), flat("bare earth", (.13, .12, .115))], mi, smooth=True, name="hill")
    q = 1500; mesh([(x, y, ft.out_(x, y)+.02) for x, y in ((-q, -q), (q, -q), (q, q), (-q, q))], [(0, 1, 2, 3)], [[(0, 0)]*4], [MATS["snow"]], name="far hill")
def caps(W):                                                             # snow lying on every level top that is open to the sky; none near open heat
    G = W.G; top = {}; hot = [k for k, (t, a) in G.items() if t == "Basin" and a == "hot" and k[2] > 0]
    for x, y, z in G: top[x, y] = max(top.get((x, y), -9), z)
    T = {c: z+(.5 if G[(*c, z)][0] == "Half" else 1.) for c, z in top.items() if z >= W.base(*c)+2 and c not in W.deck and G[(*c, z)][0] in ("Block", "Cast", "Half") and not any(abs(c[0]-k[0]) < 4 and abs(c[1]-k[1]) < 4 for k in hot)}; vs, F, idx = [], [], {}
    for (x, y), z in T.items():
        f = []
        for a, b in ((0, 0), (1, 0), (1, 1), (0, 1)):
            k = (x+a, y+b, z)
            if k not in idx:
                full = all(T.get((k[0]-i, k[1]-j)) == z for i in (0, 1) for j in (0, 1)); idx[k] = len(vs); vs.append((k[0], k[1], z+(.10+.24*wob(k[0]*1.7, k[1]*1.9) if full else -.03 if wob(k[0]*2.3, k[1]*2.9) < .42 else .05)))
            f.append(idx[k])
        F.append(tuple(f))
    mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="roof snow")
ran = cp.ran
def track(a, b, far=0):                                                  # the one rail system: two rails on sleepers
    d = V(b)-V(a); n = d.length; T = M.Translation(V(a)) @ M.Rotation(math.atan2(d.y, d.x), 4, "Z"); f0, f1 = far if far else (0, 0)
    for q in (-.75, .75): bx((-f0, q-.06, .16), (n+f1, q+.06, .32), "CastSteel", T, .2)
    for i in range(int(-f0), int(n+f1)): bx((i+.36, -1.25, -.05), (i+.64, 1.25, .16), "PourConcrete", T, .4)
def bxs(L_, name):                                                       # many loose boxes as one mesh: (low corner, high corner, material, place)
    vs, F, uvs, mi, U = [], [], [], [], sorted({b[2] for b in L_})
    for a, b, m, T in L_:
        P = [T @ V(q) for q in [(x, y, z) for z in (a[2], b[2]) for x, y in ((a[0], a[1]), (b[0], a[1]), (b[0], b[1]), (a[0], b[1]))]]; i = len(vs); vs += [tuple(q) for q in P]
        for f in [(4, 5, 6, 7), (3, 2, 1, 0)]+[(k, (k+1) % 4, (k+1) % 4+4, k+4) for k in range(4)]: q = [P[k] for k in f]; F.append(tuple(i+k for k in f)); uvs.append(uv(q, m, nrm(q))); mi.append(U.index(m))
    if vs: mesh(vs, F, uvs, [mt(m, .25 if m not in ("Glow", "Lamp") else 0.) for m in U], mi, name=name)
def senses(W, near=None):                                                # the wall's senses, stand-ins to give the shapes room: a drum lamp that turns, a slit eye on a short mast, a pair of square horns
    B = []; Rn = random.Random(4)
    for k, (n, x, y, z, h) in enumerate(W.sense):
        T = M.Translation((x+.5, y+.5, z)) @ M.Rotation(math.radians(90*h+(Rn.uniform(-50, 50) if n == "lamp" else 0)), 4, "Z"); add_ = lambda a, b, m="CastSteel": B.append((a, b, m, T))
        if n == "lamp": add_((-.18, -.18, 0), (.18, .18, .5)); add_((-.55, -.5, .5), (.45, .5, 1.5)); add_((.45, -.38, .62), (.50, .38, 1.38), "Glow"); add_((.45, -.62, 1.38), (.95, .62, 1.5)); add_((-.75, -.2, .7), (-.55, .2, 1.3))
        if n == "eye": add_((-.12, -.12, 0), (.12, .12, 1.3)); add_((-.45, -.9, 1.3), (.35, .9, 1.75)); [add_((.35, q-.22, 1.42), (.42, q+.22, 1.62), "Glow") for q in (-.5, .5)]
        if n == "ear":
            add_((-.14, -.14, 0), (.14, .14, 1.0))
            for s_ in (-1, 1):
                for a, r_ in ((-.5, .16), (-.2, .28), (.1, .42), (.4, .58)): add_((a, s_*.62-r_, 1.45-r_), (a+.3, s_*.62+r_, 1.45+r_))
        if n == "lamp" and (near is None or math.hypot(x-near[0], y-near[1]) < 75): q = T @ V((1.4, 0, 1.0)); lamp(tuple(q), WARM, 60)
    for run in W.line:                                                   # the cable from the power house, on the outside under the wall's top
        for a, b in zip(run, run[1:]):
            for h in range(4):
                d = cp.D2[h]
                if all((c[0]+d[0], c[1]+d[1]) not in W.inside for c in (a, b)) and all((*c, 5) in W.G for c in (a, b)): p, q = [(c[0]+.5+d[0]*.62, c[1]+.5+d[1]*.62) for c in (a, b)]; lo, hi = (min(p[0], q[0])-.08, min(p[1], q[1])-.08), (max(p[0], q[0])+.08, max(p[1], q[1])+.08); B.append(((*lo, 5.6), (*hi, 5.78), "CastSteel", M.Identity(4)))
    bxs(B, "senses")
def works(W, oy=0.):                                                            # wagons on the rail, frozen machines (a stand-in, not an enemy design), the leaves of the main gate
    B = []
    for i, x in enumerate((3, 14, 25)):
        T = M.Translation((x, 2.5+oy, 0)); add_ = lambda a, b, m="CastSteel": B.append((a, b, m, T)); add_((0, -1.45, .95), (9.4, 1.45, 1.2)); [add_((q, -1.0, .32), (q+.9, 1.0, .95)) for q in (1.0, 2.4, 6.1, 7.5)]; [add_((0, q-.08, 1.2), (9.4, q+.08, 2.5)) for q in (-1.37, 1.37)]; [add_((q, -1.29, 1.2), (q+.16, 1.29, 2.5)) for q in (0, 9.24)]; [add_((q, s_*1.45-.09, 1.0), (q+.24, s_*1.45+.09, 2.62)) for q in (0, 2.3, 4.6, 6.9, 9.16) for s_ in (-1, 1)]; add_((9.4, -.2, .9), (11, .2, 1.15))
        if i != 1: add_((.16, -1.29, 1.2), (9.24, 1.29, 2.0+.1*i), "Rubble")
    B.append(((45 if not oy else 38.4, 1.4+oy, 0), (46 if not oy else 39.4, 3.6+oy, 1.6), "PourConcrete", M.Identity(4)))
    for n, x, y, z, a in W.props:
        T = M.Translation((x, y, z)) @ M.Rotation(math.radians(a), 4, "Z"); add_ = lambda a, b, m="CastSteel": B.append((a, b, m, T))
        if n == "machine": [add_((-.2, s_*.32-.13, 0), (.15, s_*.32+.13, 1.0)) for s_ in (-1, 1)]; add_((-.34, -.55, 1.0), (.34, .55, 1.85)); add_((-.2, -.2, 1.85), (.3, .2, 2.15)); [add_((-.15, s_*.72-.13, .75), (.2, s_*.72+.13, 1.8)) for s_ in (-1, 1)]
        if n == "leaf": add_((-.3, -1.4, 0), (.3, 1.4, 8), "CastSteel"); [add_((-.42, -1.4, q), (.42, 1.4, q+.35), "CastSteel") for q in (.6, 3.8, 7.2)]
    bxs(B, "works")
def compound(W, lamps=1., near=None, R=70):
    F_ = W.P["seed"] == "F"; Dug.AIR = W.AIR; Dug.EARTH = W.earth if F_ else None; show(W.G, snow=.5, name="compound"); (hill if F_ else land)(W); caps(W); track((-1, 6.5 if F_ else 2.5, 0), (38, 6.5 if F_ else 2.5, 0), (75, 0)); props(W); senses(W, near); works(W, 4. if F_ else 0.)
    P = [(x+.5, y+.5, z) for x, y, z in W.mast]; K = []                  # the line to the mother: one thick cable from mast to mast
    for a, b in zip(P, P[1:]):
        Q = [V(a).lerp(V(b), i/8)-V((0, 0, 2.2*4*(i/8)*(1-i/8))) for i in range(9)]
        for p, q in zip(Q, Q[1:]): d = q-p; K.append(((0, -.09, -.09), (d.length, .09, .09), "CastSteel", M.Translation(p) @ d.to_track_quat("X", "Z").to_matrix().to_4x4()))
    bxs(K, "cable to the mother")
    for x, y, z, e in W.lamps:
        if near is None or math.hypot(x-near[0], y-near[1]) < R: lamp((x, y, z), WARM, e*lamps)
    for (x, y, z), (n, a) in W.G.items():                                # the light the hot runner throws up through its bars, one lamp every third metre
        if near is not None and n == "Grate" and a != "dark" and (x+y) % 3 == 0 and math.hypot(x-near[0], y-near[1]) < 40: lamp((x+.5, y+.5, z+1.18), WARM, 34*lamps)
def air_f(W):                                                            # the fortress from above, the same angle and scale as the compounds
    c = V((33, 46, 26)); e = math.radians(58); look(tuple(c+V((0, -math.cos(e), math.sin(e)))*400), tuple(c), 30); cam.data.type = "ORTHO"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.ortho_scale = 190; cam.data.clip_end = 2000
    sc.render.resolution_x = 2000; sc.render.resolution_y = 1900; setattr(body(-22, -9, .6), 'location', (-22, -9, ft.out_(-22, -9))); bpy.context.view_layer.update()
    LAB[:] = [(n, ((r[0]+r[2]+1)/2, (r[1]+r[3]+1)/2, W.lev[n]+4)) for n, r in W.name.items()]+[("MAN", (-22, -9, ft.out_(-22, -9)+.9)), ("BAR0", (-17, -15, -29)), ("BAR1", (83, -15, -29))]+[("GATE_"+n, (*g, 9 if n != "drain" else 17)) for n, (g, h) in W.gate.items()]+[(f"P{i}_{j}", (x+.5, y+.5, W.lev[a])) for i, ((a, b), r) in enumerate(W.route.items()) for j, (x, y) in enumerate(r)]
def side_f(W):                                                           # from the side, no perspective: every floor level, the posts under it, the steps between
    c = V((26, 41, 33)); d = V((-1, -.42, .10)).normalized(); look(tuple(c+d*400), tuple(c), 30); cam.data.type = "ORTHO"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.ortho_scale = 222; cam.data.clip_end = 2000
    sc.render.resolution_x = 2000; sc.render.resolution_y = 1500; setattr(body(-22, -9, .6), 'location', (-22, -9, ft.out_(-22, -9)))
def air(W, seed):                                                        # from above and a little from the south, no perspective, so one bar holds for the whole picture
    x0, y0, x1, y1 = W.P["box"]; c = V(((x0+x1)/2, (y0+y1)/2, 0)); e = math.radians(58); look(tuple(c+V((0, -math.cos(e), math.sin(e)))*400), tuple(c), 30); cam.data.type = "ORTHO"; cam.data.sensor_fit = "HORIZONTAL"; cam.data.ortho_scale = 320; cam.data.clip_end = 2000
    sc.render.resolution_x = 2000; sc.render.resolution_y = 1900; m = (x0-6, y0-9); body(*m, .6); bpy.context.view_layer.update()
    LAB[:] = [(n, ((r[0]+r[2]+1)/2, (r[1]+r[3]+1)/2, 0)) for n, r in W.name.items()]+[("MAN", (*m, .9)), ("BAR0", (c.x-50, y0-22, 0)), ("BAR1", (c.x+50, y0-22, 0))]+[(f"P{i}_{j}", (l.cell(a, b)[0]+.5, l.cell(a, b)[1]+.5, 0)) for i, l in enumerate(W.P["L"]) for j, (a, b) in enumerate(W.route[l.A, l.B])]+[("GATE_"+n, (*c, 7)) for n, (c, h) in W.gate.items()]
EYE = {}
if os.path.exists(K_+"/eyes.py"): exec(open(K_+"/eyes.py", encoding="utf8").read())
for job in WANT.split(","):
    seed, n, t = job.split(":"); clear(); LAB.clear(); sc.render.resolution_percentage = 100; sc.render.resolution_x, sc.render.resolution_y = 1920, 1080; sc.eevee.shadow_pool_size = '1024'; W = ft.fort() if seed == "F" else cp.make(int(seed))[0]; key = (seed if seed == "F" else int(seed), n); print("SEED", seed, len(W.G))
    if n == "side": compound(W, .5); side_f(W)
    elif n == "air": compound(W, .5); air_f(W) if seed == "F" else air(W, seed)
    else: cam.data.type = "PERSP"; v = EYE[key](W) if callable(EYE[key]) else EYE[key]; compound(W, 1, v[0], 60); look(*v[:3]); [setattr(body(*b[:3]), 'location', (b[0], b[1], b[3] if len(b) > 3 else ft.out_(b[0], b[1]) if seed == 'F' else 0)) for b in v[3:]]
    light(t, 0)
    if seed == 'F' and n != 'air' and t == 'day': [setattr(q.inputs[1], 'default_value', -.003) for q, _ in FOG]      # half the usual fog: a clear day, or the top does not show
    if n == "side": [setattr(q.inputs[1], "default_value", -.00012) for q, _ in FOG]
    if n == "air": [setattr(q.inputs[1], "default_value", -.00012) for q, _ in FOG]; sl.energy = 1.5; MATS["snow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = .06; MATS["packed"].node_tree.nodes["Principled BSDF"].inputs["Base Color"].default_value = (.30, .31, .325, 1)      # darker from above, so the yards read
    if t == "day": [setattr(o.data, "energy", o.data.energy*.45) for o in OBJ if o.type == "LIGHT"]
    MATS.get("Glow") and setattr(MATS["Glow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"], "default_value", 1.15 if t == "day" else 1.7); f = f"{OUT_}/{seed}_{n}_{t}.png"; shoot(f)
    if LAB: from bpy_extras.object_utils import world_to_camera_view as wv; bpy.context.view_layer.update(); json.dump([(k, *(lambda q: (q.x, 1-q.y))(wv(sc, cam, V(q)))) for k, q in LAB], open(f[:-4]+".json", "w"))
    if "save" in sys.argv: bpy.context.preferences.filepaths.save_version = 0; bpy.ops.wm.save_as_mainfile(filepath=f"{K_}/{"Fortress" if seed == "F" else "Compound_seed"+seed}_v03.blend", relative_remap=True, copy=True)
