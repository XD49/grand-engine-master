# blender -b --factory-startup -P scene.py -- <out dir> <shots,comma or all> [export]
import os, sys, math, json; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); sys.dont_write_bytecode = True; OUT_, WANT = sys.argv[sys.argv.index("--")+1:][:2]; R_ = H_+"/../../../Materials/MaterialMakerTrial/v4_density_trim/rig.py"
s = open(R_, encoding="utf8").read(); exec(compile(s.replace("__file__", "R_"), "rig.py", "exec")); TEX = H_+"/tex"; import kit; from mathutils import Matrix as M
P = {p.name: p for p in kit.ALL}; WM, WF, WD, WP, BW, BF, BD, BP, WS, WO, WB, BS, WN, W1, WC, WR, FN, FT, FM, WA, WI, WH, WX, BN, BC, BR, BL = [p.name for p in kit.ALL]; bpy.data.objects.remove(bpy.data.objects['Plane'])
def glow(n, c, s):
    if n in MATS: return MATS[n]
    m = bpy.data.materials.new(n); m.use_nodes = True; b = m.node_tree.nodes["Principled BSDF"]; b.inputs["Base Color"].default_value = (.02, .02, .02, 1); b.inputs["Emission Color"].default_value = (*c, 1); b.inputs["Emission Strength"].default_value = s; MATS[n] = fog(m, b); return m
def mt(n, snow): return {"Glow": lambda: glow("Glow", (1, .22, .03), 1.6), "GlowOff": lambda: flat("GlowOff", (.02, .02, .022)), "Lamp": lambda: glow("Lamp", (.80, .92, 1), 7)}.get(n, lambda: mat(n, snow=snow))()
KN = [0]
def put(n, x, y, z=0, yaw=0, lit=True, snow=1.):                         # every bolted piece in a scene slides its sheet and cloth pattern by half a metre steps, or they all look the same
    p = P[n]; T = M.Translation((x, y, z)) @ M.Rotation(math.radians(yaw), 4, "Z"); N = [("GlowOff" if q == "Glow" and not lit else q) for q in p.m]; U = sorted(set(N)); KN[0] += 1; k = (KN[0]*3) % 8 if n[0] == 'B' and EXP == 0 else 0; return mesh([tuple(T @ V(q)) for q in p.v], p.f, [[(u+k*.25, v+(k*3 % 4)*.25) if p.m[i] in ('SalvageSheet', 'Canvas') else (u, v) for u, v in kit.uvs(p, i)] for i in range(len(p.f))], [mt(u, snow) for u in U], [U.index(q) for q in N], name=n)
def drift(pts, seed=1, amp=.05):                                         # a snow bank: (x, y, half length, half width, height, turn)
    for k, (x, y, a, b, h, t) in enumerate(pts):
        n = 18; c, s_ = math.cos(math.radians(t)), math.sin(math.radians(t)); vs, F = [], []
        for i in range(n+1):
            for j in range(n+1): u, v = i/n*2-1, j/n*2-1; r = min(1, math.hypot(u, v)); q = (1-r*r)**2*(1+.25*math.sin(3*u+k+seed)*math.cos(2*v)); vs.append((x+u*a*c-v*b*s_, y+u*a*s_+v*b*c, h*q-.03))
        F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="snowbank")
sm = lambda t: (lambda q: q*q*(3-2*q))(max(0, min(1, t)))
rise = lambda u, v: 1.02*(1-sm((max(abs(u-2)-2, abs(v-1.5)-1.5)-.5)/3.4))*sm((v+.5)/1.1)
PIT = []                                                                 # dugouts sunk in the ground: (matrix world to local)
def gh(x, y):                                                            # height of the snow
    z = 0
    for I in PIT:                                                        # local: the room is 0..4 by 0..3, the way in is x 0..3, y -2..0
        q = I @ V((x, y, 0)); u, v = q.x, q.y; d = max(abs(u-2)-2, abs(v-1.5)-1.5); e = max(abs(u-1.5)-1.75, abs(v+.6)-.85); st = max(abs(u-3.5)-.5, abs(v+1)-.5)
        z = max(z, rise(u, v)); z += (-1.05-z)*(1-sm((d-.16)/.22)); z += (-1.03-z)*(1-sm((e-.0)/.45)) if v < .3 else 0; z = min(z, -.08-(4-u)*1.0) if st < 0 else z   # the room, the standing place, a cut for the steps
    return z
def stand(x, y, t): o = body(x, y, t); o.location.z = gh(x, y)
def ground():                                                            # one sheet of snow, fine near the middle, 600 m wide
    c = PIT and PIT[0].inverted() @ V((1.8, 0, 0)) or V((0, 0, 0)); n = 240; f = lambda i: (lambda t: 9*t+290*t**9)(i/n*2-1); vs = [(c.x+f(i), c.y+f(j)) for i in range(n+1) for j in range(n+1)]; F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]
    me = bpy.data.meshes.new("ground"); me.from_pydata([(x, y, gh(x, y)) for x, y in vs], [], F); me.materials.append(MATS["snow"]); me.shade_smooth(); o = bpy.data.objects.new("ground", me); sc.collection.objects.link(o); OBJ.append(o)
def slag(x, y, r, h, seed=1):                                            # the tip: broken lumps, some still hot
    import random; R = random.Random(seed)
    for k in range(34):
        t, d = R.random()*6.28, R.random()**.6; s = r*(.13+.16*R.random())*(1.15-.5*d); c = V((x+math.cos(t)*d*r*1.25, y+math.sin(t)*d*r*.8, h*(1-d)**.8*R.uniform(.55, 1))); hot = k % 9 == 4
        P8 = [V((a*R.uniform(.6, 1.1), b*R.uniform(.6, 1.1), e*R.uniform(.5, .9)))*s+c for e in (-1, 1) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; F = [(3, 2, 1, 0), (4, 5, 6, 7)]+[(i, (i+1) % 4, (i+1) % 4+4, i+4) for i in range(4)]
        mesh([tuple(q) for q in P8], F, [[((P8[i].x+P8[i].z)/2, (P8[i].y+P8[i].z)/2) for i in f] for f in F], [mt("CastSteel", .35), mt("Glow", 0)], [0, 1 if hot else 0]+[0]*4, name="slag")
def blanks(x, y, nx=3, lv=3, hot=()):                                    # cast blanks stacked crosswise
    for l in range(lv):
        for i in range(nx): a = (i-(nx-1)/2)*.44; put(WB, x+(0 if l % 2 else a), y+(a if l % 2 else 0), l*.28, yaw=0 if l % 2 else 90, snow=.5)
LT = []
def lamp(p, c, e, r=.2, kind="POINT", aim=None, size=1): l = bpy.data.lights.new("l", kind); l.color = c; l.energy = e; o = bpy.data.objects.new("l", l); o.location = p; sc.collection.objects.link(o); OBJ.append(o); (setattr(l, "shadow_soft_size", r) if kind != "AREA" else setattr(l, "size", size)); o.rotation_euler = (V(aim)-V(p)).to_track_quat("-Z", "Y").to_euler() if aim else (0, 0, 0)
EXP = 0
WARM, COLD = (1, .36, .09), (.72, .88, 1)
def works(ox, oy, k=1., lit=True):                                       # the corner of a machine works; the corner pier stands at (ox, oy), the front runs to -x, the side to +y
    put(WP, ox, oy); gx = ox-4.5
    put(WM, ox-1.5, oy, lit=lit); put(WD, gx, oy); put(WM, ox-7.5, oy, lit=lit); put(WP, ox-9, oy); [put(WM, ox-10.5-2*i, oy, lit=lit) for i in range(3)]
    for i in range(3): put(WM, ox, oy+1.5+2*i, yaw=90, lit=lit and i != 1)
    put(WP, ox, oy+7); [put(WM, ox, oy+8.5+2*i, yaw=90, lit=False) for i in range(2)]
    for j in range(-5, 5): put(WF, gx, oy+2*j-1, .07, lit=lit, snow=0.)
    for j in range(1, 5): [put(WF, gx+2*i, oy+2*j-1, .07, lit=False, snow=0.) for i in (-2, -1, 1, 2)]; [put(WF, gx+2*i, oy+2*j-.5, 3.24, yaw=90, lit=False) for i in (-2, -1, 0, 1, 2)]
    [put(WM, ox-1.5-2*i, oy+8.5, yaw=180, lit=lit) for i in range(4)]; [put(WM, ox-9, oy+1.5+2*i, yaw=-90, lit=False) for i in range(4)]; put(WP, ox-9, oy+8.5)
    for y in (2.6, 5.6): put(WO, gx-1.45, oy+y, .07); put(WO, gx+1.45, oy+y, .07, yaw=180)       # the casting bay: two pairs of pots tip into the one runner
    put(WS, gx, oy+10.6)                                                 # the stack stands on the line of the runner
    blanks(ox-1.75, oy-1.35, 3, 4); blanks(ox-.2, oy-1.75, 3, 2); slag(ox-7.6, oy-1.9, 1.35, 1.0)
    if lit: [lamp((gx, oy+1.4+2.6*i, 1.0), WARM, k*(120 if i else 70), .4) for i in range(3)]; lamp((gx, oy-2.0, .35), WARM, k*20, .4); lamp((gx, oy-6.0, .35), WARM, k*14, .4)
    drift([(ox+.8, oy-.6, 1.8, .8, .35, 0), (ox-10.6, oy-.9, 3.0, 1.0, .5, 3), (ox+1.0, oy+4, .8, 4.5, .4, 0), (gx+1.5, oy-4.4, .8, 2.8, .28, 0), (gx-1.55, oy-5.2, .8, 2.6, .28, 0)])
def shelter(ox, oy, k=1., yaw=0):                                        # a rebel dugout, 4 x 3 cells, front to -y, its floor one level under the snow, its roof at the top of the bank
    T = M.Translation((ox, oy, 0)) @ M.Rotation(math.radians(yaw), 4, "Z"); PIT.append(T.inverted()); q = lambda n, x, y, z=0, a=0, **kw: put(n, *(T @ V((x, y, z-1))), yaw=a+yaw, **kw); L = lambda x, y, z: tuple(T @ V((x, y, z-1)))
    q(BW, .5, 0); q(BD, 1.5, 0); q(BW, 2.5, 0); q(BW, 3.5, 0); [q(BW, 0, y+.5, 0, -90) for y in range(3)]; [q(BW, 4, y+.5, 0, 90) for y in range(3)]; [q(BW, x+.5, 3, 0, 180) for x in range(4)]
    q(BP, 1.5, 1.5); q(BP, 3, 1.5); q(BP, .5, -1); q(BP, 2.5, -1); [q(BF, x+.5, y+.5, 2.08) for x in range(4) for y in range(3)]; [q(BF, x+.5, -.5, 2.0) for x in range(3)]; [q(BF, x+.5, y+.5, .03, snow=0.) for x in range(4) for y in range(3)]
    q(BF, 1.5, -.5, .03, snow=.4); q(BS, 3.5, -1, 0, 90, snow=.4); q(BF, 2.5, -1, .03, snow=.4)
    lamp(L(1.5, -.4, 1.75), COLD, k*16, .1); lamp(L(1.8, 1.4, 1.7), COLD, k*46, .15); lamp(L(3.2, 1.6, 1.6), COLD, k*22, .15)
    n = 26; vs = []                                                      # snow lying on the roof, off the front edge where the heat comes out
    for i in range(n+1):
        for j in range(n+1): u, v = -1+6*i/n, .35+3.75*j/n; ed = min(sm((u+1)/1.3), sm((5-u)/1.3), sm((4.1-v)/1.2)); h = .30*sm((v-.35-.35*(1+math.sin(u*2.3))*.5)/.9)*(1+.2*math.sin(u*1.7+v)); zz = -1+1.95+(.13+h)*ed; zz = min(zz, rise(u, v)+.015) if u < -.1 or u > 4.1 or v > 3.1 else zz; w = T @ V((u, v, zz)); vs.append(tuple(w))
    F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="roofsnow")
def far():                                                               # nothing but fog and the ground behind, a few low banks so that it does not lie flat
    drift([(-14, 16, 9, 4, 1.3, 10), (13, 18, 12, 5, 1.6, -8), (6, -4.5, 3, 1.2, .22, 14), (-3.5, -6, 3.5, 1.4, .2, -10), (1.5, 9, 4, 2.5, .8, 0)])
W = {}
def world(n): 
    ROW = dict(kitp=((WM, 1.4), (WN, 1.4), (W1, .9), (WC, .9), (WP, 1.1), (WD, 2.3), (WR, 1.4), (WA, 1.4)), kitf=((WF, 1.4), (FN, 1.4), (FT, 1.4), (FM, 1.4), (WO, 1.5), (WB, 1.0), (WX, 2.3)), kith=((WI, 2.4), (WH, 3.1), (WS, 2.0)), kitb=((BW, .75), (BN, .75), (BC, .75), (BD, .75), (BP, .75), (BL, .75), (BF, .75), (BR, .75), (BS, .75)))
    if n in ROW:                                                         # the set in rows, a man of 1.79 m at the end
        x = 0
        for a, w in ROW[n]: x += w; fl = a in (WF, FN, FT, FM, WR, BF, BR); put(a, x, 0, {BF: .5, BR: .5}.get(a, .32 if fl else 0), yaw=18 if fl or a in (WA, WI, WB, BS) else 0, snow=.3); x += w
        body(x+.4, 0); return
    if n == "hut":                                                       # 5 x 4 cells of the bolted set on the true grid: walls in the middle of their cells, corners between them
        q = lambda p, x, y, z=0, a=0, **k: put(p, x, y, z, yaw=a, **k); X, Y = 5, 4
        for x in range(1, X-1): q({1: BN, 2: BD, 3: BW}[x], x, 0); q(BW, x, Y-1, 0, 180)
        for y in range(1, Y-1): q(BN if y == 1 else BW, X-1, y, 0, 90); q(BW, 0, y, 0, -90)
        q(BC, X-1, 0); q(BC, X-1, Y-1, 0, 90); q(BC, 0, Y-1, 0, 180); q(BC, 0, 0, 0, 270); q(BP, 2, 2, 0)
        [q(BF, x, y, .05, snow=0.) for x in range(X) for y in range(Y)]; [q(BR, x, y, 2.0) for x in range(X) for y in range(Y)]; [q(BL, x, -2.5) for x in (3, 4)]; [q(BP, x, -1) for x in (1, 3)]; [q(BR, x, -1, 1.94) for x in (1, 2, 3)]
        lamp((2, -.5, 1.8), COLD, 16, .1); lamp((2, 1.5, 1.7), COLD, 60, .15); drift([(5.4, 1.5, .9, 2.6, .5, 0), (-1, 2, .9, 2.6, .55, 0), (3.6, -3.1, 1.6, .7, .35, 0)]); body(.3, -2.0, 2.6); far(); return
    if n == "works": works(4.5, 0); body(-.72, -3.3, 2.9).location.z = .07
    if n == "shelter": shelter(0, 0); stand(4.75, -1.0, 1.9)
    if n == "both": works(-.9, 1.5); shelter(1.7, .6, yaw=-10); stand(.42, -3.0, 3.0)
    far()
NIGHT = dict(both=((.3, -8.6, 2.2), (-.5, 2, 2.75), 60), works=((5.4, -8.2, 1.75), (.6, .8, 3.3), 64), shelter=((.9, -5.3, 3.0), (2.15, .1, -.2), 52), kitp=((11, -21, 5.2), (11, 0, 1.7), 34), kitf=((10.4, -19.5, 6.2), (10.4, 0, 1.9), 37), kith=((8, -21, 4.6), (8, 0, 5.6), 38), kitb=((7.2, -13.0, 3.4), (7.2, 0, .95), 36), hut=((6.6, -6.4, 2.6), (2.3, .3, 1.0), 44))
V_ = {f"{a}_{t}": (a, *NIGHT[a], t) for a in NIGHT for t in ("day", "night")}; last = None
for n, (w, a, b, fv, t) in V_.items():
    if WANT != "all" and n not in WANT.split(","): continue
    clear(); PIT.clear(); world(w); ground(); look(a, b, fv); light(t, 0)
    if t == "day": [setattr(o.data, "energy", o.data.energy*.45) for o in OBJ if o.type == "LIGHT"]
    MATS.get("Glow") and setattr(MATS["Glow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"], "default_value", 1.15 if t == "day" else 1.7); shoot(f"{OUT_}/{n}.png")
if "export" in sys.argv:
    EXP = 1; J = {p.name: dict(triangles=p.tris(), materials=sorted(set(p.m))) for p in kit.ALL}; json.dump(J, open(H_+"/stats.json", "w"), indent=1); clear(); [put(p.name, i*5, 0, snow=0.) for i, p in enumerate(kit.ALL)]; X = list(OBJ); [setattr(o.data.materials[0], "name", o.data.materials[0].name) for o in X]
    for i, o in enumerate(X): o.data.transform(M.Translation((-i*5, 0, 0))); o.name = kit.ALL[i].name; o.location = (i*5, 0, 0); a = o.data.uv_layers.get("macro"); a and o.data.uv_layers.remove(a)
    bpy.ops.wm.save_as_mainfile(filepath=H_+"/TwoSides_Kit_v03.blend", relative_remap=True); [setattr(o, "location", (0, 0, 0)) for o in X]; bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in X]; bpy.ops.export_scene.fbx(filepath=H_+"/TwoSides_Kit_v03.fbx", use_selection=True, bake_space_transform=True, mesh_smooth_type="FACE", add_leaf_bones=False); print("EXPORT", {k: v["triangles"] for k, v in J.items()})
