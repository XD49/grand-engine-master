# blender -b --factory-startup -P scene.py -- <out dir> <shots,comma or all> [save] [export]
import os, sys, math, json, random; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); sys.dont_write_bytecode = True; OUT_, WANT = sys.argv[sys.argv.index("--")+1:][:2]; R_ = H_+"/../../../Materials/MaterialMakerTrial/v4_density_trim/rig.py"
s = open(R_, encoding="utf8").read(); exec(compile(s.replace("__file__", "R_"), "rig.py", "exec")); TEX = H_+"/tex"; from mathutils import Matrix as M; import blocks as bk, modules as md, oldkit; bpy.data.objects.remove(bpy.data.objects['Plane'])
TILE = dict(PourConcrete=(2, 4), CastSteel=(2, 2), SalvageSheet=(2, 2), FrameSteel=(1, 1), Canvas=(2, 2), Band=(1, 1), Tape=(1, 1), Rubble=(2, 2), Glow=(1, 1)); LIT = [True]
def glow(n, c, e):
    if n in MATS: return MATS[n]
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (.02, .02, .02, 1); b.inputs["Emission Color"].default_value = (*c, 1); b.inputs["Emission Strength"].default_value = e; MATS[n] = fog(m, b); return m
def mt(n, snow): return glow("Glow", (1, .22, .03), 1.6) if n == "Glow" else glow("Lamp", (.80, .92, 1), 7) if n == "Lamp" else mat(n, snow=snow)
def uv(p, m, n):                                                         # by the place in the world, so a pattern runs on from block to block
    a, b = TILE.get(m, (1, 1)); n = V(n)
    if abs(n.z) > .9: return [(q[0]/a, q[1]/b) for q in p]
    u = V((-n.y, n.x, 0)).normalized(); v = n.cross(u); return [(V(q).dot(u)/a, V(q).dot(v)/b) for q in p]
def nrm(p):
    r = V((0, 0, 0))
    for i in range(1, len(p)-1): r += (V(p[i])-V(p[0])).cross(V(p[i+1])-V(p[0]))
    return r.normalized()
def show(G, at=(0, 0, 0), snow=.45, name="blocks"):
    fs = bk.Mesh(G).run(); top = {}
    for x, y, z in G: top[(x, y)] = max(top.get((x, y), -99), z)
    N = []; hot = lambda k, t: t in ("Channel", "Basin", "Grate") or t == "CastSlope" and k[2] > 3
    for p, m, k, t in fs: N.append((m, (snow*.0 if "Slope" in t else snow) if snow and not hot(k, t) and top[k[:2]] <= k[2]+(1 if t in bk.THIN else 0) and m not in ("Glow", "Band", "Tape") else 0.))
    U = sorted(set(N)); vs, F, uvs = [], [], []
    for p, m, k, t in fs: i = len(vs); vs += [tuple(a+b for a, b in zip(q, at)) for q in p]; F.append(tuple(range(i, i+len(p)))); uvs.append(uv(p, m, nrm(p)))
    return mesh(vs, F, uvs, [mt(*u) for u in U], [U.index(q) for q in N], name=name)
def piece(p, x, y, z, yaw, snow=.0):                                     # a prop: the cast blank of the first set
    T = M.Translation((x, y, z)) @ M.Rotation(math.radians(yaw), 4, "Z"); U = sorted(set(p.m)); return mesh([tuple(T @ V(q)) for q in p.v], p.f, [oldkit.uvs(p, i) for i in range(len(p.f))], [mt(u, snow) for u in U], [U.index(q) for q in p.m], name="prop")
sm = lambda t: (lambda q: q*q*(3-2*q))(max(0, min(1, t)))
def drift(pts, seed=1):
    for k, (x, y, a, b, h, t) in enumerate(pts):
        n = 18; c, s_ = math.cos(math.radians(t)), math.sin(math.radians(t)); vs = []
        for i in range(n+1):
            for j in range(n+1): u, v = i/n*2-1, j/n*2-1; r = min(1, math.hypot(u, v)); q = (1-r*r)**2*(1+.25*math.sin(3*u+k+seed)*math.cos(2*v)); vs.append((x+u*a*c-v*b*s_, y+u*a*s_+v*b*c, h*q-.03))
        F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="snowbank")
def cap(x0, x1, y0, y1, z, h=.26, seed=1):
    n = 24; vs = []
    for i in range(n+1):
        for j in range(n+1): x, y = x0+(x1-x0)*i/n, y0+(y1-y0)*j/n; e = min(x-x0, x1-x, y-y0, y1-y); w_ = .35+.3*math.sin(x*1.3+y*.7+seed); vs.append((x, y, z-.05+(h+.05)*sm((e-w_*.5)/.8)*(1+.22*math.sin(x*.9+seed)*math.cos(y*.8))))
    F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="cap")
def slag(x, y, z, r, h, seed=1):
    R = random.Random(seed)
    for k in range(34):
        t, d = R.random()*6.28, R.random()**.6; s = r*(.13+.16*R.random())*(1.15-.5*d); c = V((x+math.cos(t)*d*r, y+math.sin(t)*d*r*.8, z+h*(1-d)**.8*R.uniform(.55, 1))); P8 = [V((a*R.uniform(.6, 1.1), b*R.uniform(.6, 1.1), e*R.uniform(.5, .9)))*s+c for e in (-1, 1) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; F = [(3, 2, 1, 0), (4, 5, 6, 7)]+[(i, (i+1) % 4, (i+1) % 4+4, i+4) for i in range(4)]
        mesh([tuple(q) for q in P8], F, [[((P8[i].x+P8[i].z)/2, (P8[i].y+P8[i].z)/2) for i in f] for f in F], [mt("CastSteel", .3), mt("Glow", 0)], [0, 1 if k % 9 == 4 else 0]+[0]*4, name="slag")
def lamp(p, c, e, r=.4): l = bpy.data.lights.new("l", "POINT"); l.color = c; l.energy = e; l.shadow_soft_size = r; o = bpy.data.objects.new("l", l); o.location = p; sc.collection.objects.link(o); OBJ.append(o)
WARM, COLD = (1, .36, .09), (.72, .88, 1)
def bx(a, b, m, T, snow=0.):                                             # a loose box for the rails and the hook
    P = [T @ V(q) for q in [(x, y, z) for z in (a[2], b[2]) for x, y in ((a[0], a[1]), (b[0], a[1]), (b[0], b[1]), (a[0], b[1]))]]; F = [(4, 5, 6, 7), (3, 2, 1, 0)]+[(i, (i+1) % 4, (i+1) % 4+4, i+4) for i in range(4)]; mesh([tuple(q) for q in P], F, [uv([P[i] for i in f], m, nrm([P[i] for i in f])) for f in F], [mt(m, snow)], name="prop")
BL_ = oldkit.pour_blank()
def props(b, dx=0, dy=0):
    for n, x, y, z, a in b.props:
        x += dx; y += dy; T = M.Translation((x, y, z)) @ M.Rotation(math.radians(a), 4, "Z")
        if n == "blank": piece(BL_, x, y, z, a, .3)
        if n == "slag": slag(x, y, z, 2.0, 1.3, 3)
        if n == "hook": bx((-.05, -.05, -1.1), (.05, .05, .1), "CastSteel", T); bx((-.7, -.12, -1.35), (.7, .12, -1.1), "CastSteel", T); [bx((q-.05, -.05, -1.9), (q+.05, .05, -1.35), "CastSteel", T) for q in (-.6, .6)]; piece(BL_, x, y, z-2.15, a)
        if n == "rail": [bx((-22, q-.06, .16), (4.2, q+.06, .32), "CastSteel", T, .2) for q in (-.75, .75)]; [bx((q-.14, -1.25, -.05), (q+.14, 1.25, .16), "PourConcrete", T, .5) for q in range(-22, 5)]; bx((4.2, -1.1, 0), (4.8, 1.1, 1.0), "CastSteel", T, .3)
def lights(b, k=1., dx=0, dy=0): LIT[0] and [lamp((x+dx, y+dy, z), WARM, e*k) for x, y, z, e in b.lamps]
def ground(w=""):                                                        # one sheet of snow; for the rebel post with its pit and stair hole left open
    n = 60; f = lambda i: (lambda t: 60*t+280*t**7)(i/n*2-1); g = [f(i) for i in range(n+1)]; post = w in ("post", "pin")
    if post: g = sorted([v for v in g if v < -10.5 or v > 20.5]+list(range(-10, 21)))
    N = len(g); pit = lambda x, y: post and (0 <= x < 7 and 0 <= y < 5 or 1 <= x < 2 and -1 <= y < 0)
    vs = [(x, y, -.02 if abs(x-12) < 34 and abs(y-8) < 34 else .3*math.sin(x*.09)*math.cos(y*.07)-.02) for x in g for y in g]; F = [(i*N+j, (i+1)*N+j, (i+1)*N+j+1, i*N+j+1) for i in range(N-1) for j in range(N-1) if not pit(g[i], g[j])]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="ground")
    if post:                                                             # the frozen earth the pit is cut into: its bed and its sides, one face per cell
        Q = []
        for x in range(7):
            for y in range(-1, 5):
                if not pit(x, y): continue
                z = -1.09; Q.append([(x, y, z), (x+1, y, z), (x+1, y+1, z), (x, y+1, z)])
                for dx, dy, p, q in ((0, -1, (x+1, y), (x, y)), (1, 0, (x+1, y+1), (x+1, y)), (0, 1, (x, y+1), (x+1, y+1)), (-1, 0, (x, y), (x, y+1))):
                    if not pit(x+dx, y+dy): Q.append([(*p, z), (*q, z), (*q, 0), (*p, 0)])
        mesh([v for q in Q for v in q], [tuple(range(i*4, i*4+4)) for i in range(len(Q))], [uv(q, "Rubble", nrm(q)) for q in Q], [mt("Rubble", 0)], name="earth")
def daughter(b, roof=True):
    G = b.G if roof else {k: v for k, v in b.G.items() if k[2] < 4 and not (k[2] == 3 and v[0] == "Pipe")}; W_ = {k: v for k, v in G.items() if k[2] > 0 and (k[0] % 8 == 4 or k[1] % 8 == 4)}; show(G, name="daughter") if roof else (show({k: v for k, v in G.items() if k not in W_}, snow=0), show(W_, snow=1.6)); props(b); lights(b)   # on the plans the walls are white, so they part from the floor
    if not roof: return
    for (i, j), n in b.name.items():
        if n in ("POUR", "COOL"): cap(i*8-3, i*8+4, j*8-3, j*8+4, 4.5, seed=i+j) if n == "COOL" else (cap(i*8-3, i*8-.1, j*8-3, j*8+4, 4.5, seed=2), cap(i*8+1.1, i*8+4, j*8-3, j*8+4, 4.5, seed=5))
        if n == "PRESS": cap(i*8-3, i*8+4, j*8-3, j*8-1.05, 4.5, seed=3); cap(i*8-3, i*8+4, j*8+2.05, j*8+4, 4.5, seed=4)
        for dx, dy in ((0, -1), (1, 0), (0, 1), (-1, 0)):
            if (i+dx, j+dy) not in b.name and n not in ("GATE", "DOCK"): drift([(i*8+.5+dx*5.6, j*8+.5+dy*5.6, 6.4 if dy else 1.7, 6.4 if dx else 1.7, .62+.12*math.sin(i*3+j), 0)])
LAB = []                                                                 # names under the pieces, on the sheets only
def world(n):
    if n == "poured":                                                    # each type alone, then what its joining makes of it
        L = [("Block", 0), ("Cast", 0), ("Slope", (bk.z_, bk.X)), ("CastSlope", (bk.x_, bk.Y)), ("Half", 0), ("Slot", bk.y_), ("Channel", 0), ("Grate", 0), ("Basin", "hot"), ("Pipe", 0), ("Stair", bk.Y), ("Rubble", 0)]
        for i, t in enumerate(L): x, y = i % 6*2.1, -(i//6)*4.4; show({(0, 0, 0): t}, (x, y, 0), .25); LAB.append((dict(Slope="Slope", CastSlope="Cast slope (stood up)", Basin="Mould", Slot="Mouth", Channel="Runner", Block="Block, concrete", Cast="Block, cast steel", Half="Half", Stair="Stair (both sides)", Rubble="Rubble (both sides)").get(t[0], t[0]), (x+.5, y, 0)))
        body(-1.0, .5); return
    if n == "joins":
        B_ = lambda pts, t, a=0: {p: (t, a) for p in pts}; r = range
        g1 = B_([(x, y, z) for x in r(3) for y in r(2) for z in r(2)]+[(0, 0, 2), (0, 1, 2)], "Block"); g2 = B_([(x, 1, 0) for x in r(3)], "Block"); g2.update(B_([(x, 0, 0) for x in r(3)], "Slope", (bk.z_, bk.Y))); g2.update({(3, 1, 0): ("Slope", (bk.z_, bk.x_)), (3, 0, 0): ("Slope", (bk.x_, bk.Y, bk.z_))})
        g3 = B_([(x, 0, 0) for x in r(5)]+[(x, 0, 2) for x in r(5)], "Block"); g3.update({(0, 0, 1): ("Cast", 0), (4, 0, 1): ("Cast", 0), **B_([(x, 0, 1) for x in (1, 2, 3)], "Slot", bk.y_)})
        g4 = B_([(x, y, 0) for x in r(6) for y in r(5)], "Block"); g4.update(B_([(x, 2, 0) for x in r(1, 6)], "Channel")); g4[(0, 2, 0)] = ("Grate", 0); g4.update(B_([(2, 3, 0), (2, 4, 0), (4, 1, 0), (4, 0, 0)], "Basin", "hot")); g4.update(B_([(2, 0, 0), (1, 0, 0)], "Basin", "cold"))
        g5 = B_([(0, 0, 0), (0, 0, 1), (0, 0, 2), (1, 0, 2), (2, 0, 2), (2, 0, 1), (2, 0, 0)], "Pipe"); g5[(0, 0, 0)] = g5[(2, 0, 0)] = ("Pipe", (bk.z_,)); g6 = B_([(x, y, 0) for x in r(3) for y in (1, 2)], "Block"); g6.update(B_([(x, 0, 0) for x in r(3)], "Stair", bk.Y)); g6.update(B_([(x, 2, 1) for x in r(3)], "Block"))
        for g, x, y, l, h in ((g1, 0, 0, "Blocks in a mass", 1.5), (g2, 5, 0, "Slopes round a corner", 1.8), (g3, 10.5, 0, "Mouths run into one", 2.5), (g5, 0, -9.5, "Pipes", 1.5), (g4, 4.6, -9.5, "Runner, grate, moulds hot and cold", 3), (g6, 12.2, -9.5, "Stairs", 1.5)): show(g, (x, y, 0), .25); LAB.append((l, (x+h, y, 0)))
        body(-1.2, .5); return
    if n == "bolted":
        r = range; T = lambda t: {(x, 0, 0): (t, 0) for x in r(3)}; box5 = {(x, y, z): ("Sheet" if z == 0 else "Cloth", "band" if (x, y) == (0, 0) and z == 0 else 0) for x in r(4) for y in r(3) for z in r(2) if x in (0, 3) or y in (0, 2)}; [box5.pop((1, 0, z)) for z in r(2)]; box5.update({(x, y, 2): ("Panel", 0) for x in r(4) for y in r(3)})
        for g, x, y, l in (({(0, 0, 0): ("Sheet", "band")}, 0, 0, "One alone: a post"), (T("Sheet"), 2.2, 0, "Sheet wall"), (T("Cloth"), 6.4, 0, "Cloth wall"), (T("Slit"), 10.6, 0, "Firing slot"), (T("Bags"), 0, -9.6, "Sandbags"), ({(x, y, 0): ("Panel", 0) for x in r(3) for y in r(2)}, 4.4, -9.6, "Floor and roof panel"), (box5, 9.4, -9.6, "Joined: corners, a door left open")): show(g, (x, y, .5 if l[0] == "F" else 0), .15); LAB.append((l, (x+(.5 if l[0] == "O" else 1.5), y, 0)))
        body(-1.2, .5); return
    if n == "wall": b = md.machine_wall(); show(b.G); lights(b); cap(-4, 12.9, -3, 4.9, 4.5); drift([(4, -5.9, 7, 1.2, .5, 0), (14.6, 1, 1.4, 5, .8, 0)]); body(6.2, -7.2, 2.4); return
    if n in ("post", "pin"):
        b = md.rebel_post(); show(b.G, snow=.35); cap(-.1, 7.1, -.1, 5.1, 2.0, .24); drift([(-2.6, 3, 1.4, 4, .8, 0), (9.4, 3, 1.4, 4, .8, 0), (3, 7.6, 5, 1.3, 1.0, 0)])
        for x, y, e in ((1.8, 1.6, 60), (5, 2.0, 60)): lamp((x, y, 1.5), COLD, e, .15); bx((x-.1, y-.1, 1.72), (x+.1, y+.1, 1.9), "Lamp", M())
        body(3.6 if n == "post" else 4.5, -2.6 if n == "post" else 1.6, 2.7).location.z = 0 if n == "post" else -1; return
    if n == "mods":                                                      # the nine modules on their own floors, no walls, no roof
        for i, k in enumerate(("STACK", "MELT", "PRESS", "GATE", "DOCK", "STORE", "POUR", "COOL", "YARD")):
            b = md.Build(); p = b.at(0, 0); p.fill(range(-4, 5), range(-4, 5), (0,), "Block"); md.KIND[k](p, top=12); k in ("GATE", "DOCK") and md.wall(p, k.lower()); o = (i % 3*12, -(i//3)*13)
            b.props = [q for q in b.props if q[0] != "rail"]; show(b.G, (*o, 0), 0); props(b, *o); lights(b, .7, *o); LAB.append((dict(YARD="Slag court").get(k, k.capitalize()), (o[0]+.5, o[1]-(6.6 if k in ("GATE", "DOCK") else 4.2), 0)))
        body(6.4, -31.5, 2.6); return
    k, v = n[0], n[1:]; b = {"A": md.A, "B": md.B}[k](30 if v == "tall" else 12); sc.eevee.shadow_pool_size = '1024'; daughter(b, v != "plan")
    if v == "plan": rows = dict(A=((0, "Dock", "Slag court", "Gate"), (0, "Melt", "Pour", "Press"), (0, "Stack", "Cool", "Store")), B=((1, "Slag court", "Press", "Gate"), (0, "Dock", "Melt", "Pour", "Cool"), (1, "Stack", "Store")))[k]; LAB.extend((nm, ((r[0]+i)*8+.5, j*8-1.6, 1)) for j, r in enumerate(rows) for i, nm in enumerate(r[1:]))
    X_ = {"Aair": (10, -11, 0), "Agate": (17.6, -11.5, 0), "Apour": (8.5, 7.1, 1), "Apress": (14.5, 5.9, 1), "Adock": (3.2, -2.6, 1), "Amelt": (-1.3, 5.6, 1), "Bair": (14, -11, 0), "Bgate": (25.8, -11.5, 0), "Bdock": (-2.4, 5, 1), "Bcool": (27.3, 8.5, 1)}.get(n, (16.5, -11, 0)); body(X_[0], X_[1], 2.6 if v == "gate" else .6).location.z = X_[2]
def label(p):                                                            # writes where the names go; label.py draws them
    from bpy_extras.object_utils import world_to_camera_view as wv; bpy.context.view_layer.update(); json.dump([(t, *(lambda q: (q.x*1920, (1-q.y)*1080))(wv(sc, cam, V(q)))) for t, q in LAB], open(p[:-4]+".json", "w"))
SHOT = dict(poured=((5.6, -12.8, 6.6), (5.6, -2.1, 0), 36), joins=((7.6, -23.5, 13.5), (7.6, -3.9, .2), 38), bolted=((6.4, -20.5, 10.5), (6.4, -4.1, .3), 37), wall=((21, -17, 5.0), (5, 0, 5.2), 52), post=((-1.6, -8.6, 4.0), (3.0, .6, .3), 48), pin=((1.4, 2.9, .55), (4.8, 1.2, -.1), 84), mods=((12.5, -52, 31), (12.5, -14, .5), 43),
    Aair=((38, -36, 24), (8.8, 6, 1.5), 40), Bair=((46, -36, 25), (12.5, 5, 1.2), 42), Aplan=((8.5, 8, 62), (8.5, 8.6, 0), 32), Bplan=((12.5, 8, 72), (12.5, 8.6, 0), 32), Agate=((20.5, -17.5, 1.9), (14.0, -2, 4.2), 62), Apour=((12.9, 8.5, 3.0), (6.5, 8.45, 1.0), 82), Apress=((16.0, 3.6, 2.7), (16.7, 8.5, 2.8), 84), Adock=((-7.5, -13, 3.4), (1.5, 0, 3.4), 62), Amelt=((.9, 2.6, 2.9), (.4, 8.5, 3.3), 86), Atall=((62, -58, 12), (6, 8, 13), 40), Bdock=((-16, -1, 4), (0, 9, 4), 60), Bcool=((20.4, 8.6, 3.0), (25, 8.4, 1.3), 84))
V_ = {f"{a}_{t}": (a, *SHOT[a], t) for a in SHOT for t in ("day", "night")}
for n, (w_, a, b, fv, t) in V_.items():
    if WANT != "all" and n not in WANT.split(","): continue
    clear(); LAB.clear(); world(w_); ground(w_); look(a, b, fv); light(t, 0)
    if t == "day": [setattr(o.data, "energy", o.data.energy*.45) for o in OBJ if o.type == "LIGHT"]
    MATS.get("Glow") and setattr(MATS["Glow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"], "default_value", 1.15 if t == "day" else 1.7); shoot(f"{OUT_}/{n}.png"); label(f"{OUT_}/{n}.png") if LAB else None; "save" in sys.argv and n in ("Aair_day", "Bair_day", "mods_day", "post_day", "joins_day", "bolted_day") and bpy.ops.wm.save_as_mainfile(filepath=f"{H_}/{dict(Aair_day='Daughter_A', Bair_day='Daughter_B', mods_day='Modules', post_day='Rebel_Post', joins_day='Blocks_Poured', bolted_day='Blocks_Bolted')[n]}_v01.blend", relative_remap=True, copy=True)
