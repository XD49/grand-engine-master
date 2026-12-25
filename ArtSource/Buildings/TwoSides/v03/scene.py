# blender -b --factory-startup -P scene.py -- <out dir> <shots,comma or all> [export]
import os, sys, math, json; H_ = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H_); sys.dont_write_bytecode = True; OUT_, WANT = sys.argv[sys.argv.index("--")+1:][:2]; R_ = H_+"/../../../Materials/MaterialMakerTrial/v4_density_trim/rig.py"
s = open(R_, encoding="utf8").read(); exec(compile(s.replace("__file__", "R_"), "rig.py", "exec")); TEX = H_+"/tex"; import kit; from mathutils import Matrix as M
P = {p.name: p for p in kit.ALL}; WM, WF, WD, WP, BW, BF, BD, BP, WS, WO, WB, BS, WN, W1, WC, WR, FN, FT, FM, WA, WI, WH, WX, BN, BC, BR, BL, WK, FC, FS, WT, RE, RC, P3, FL = [p.name for p in kit.ALL]; bpy.data.objects.remove(bpy.data.objects['Plane'])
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
LAND = []                                                                # the hillside of the second daughter: on or off
HILL = [(-70, 13), (-14, 4.7), (-12, 4.05), (-7.4, 4.05), (15.5, -3), (19.5, -3), (32, -6), (90, -8)]   # y, height: it falls to +y
CUT = [(-4.7, 5.7, -6.7, 7.2, .04), (5.7, 15.3, -2.3, 7.2, -.1), (-4.3, 15.3, 7.2, 15.3, -1.96)]        # the terraces: x0, x1, y0, y1, level. Their edges lie inside walls and blocks
def gh(x, y):                                                            # height of the snow
    if LAND:
        for a, b, c, d, h in CUT:
            if a < x < b and c < y < d: return h
        z = next((z0+(z1-z0)*(y-y0)/(y1-y0) for (y0, z0), (y1, z1) in zip(HILL, HILL[1:]) if y0 <= y <= y1), -8 if y > 0 else 13); return z+.16*math.sin(x*.33+1)*math.cos(y*.27)*sm((max(abs(x-5.5)-10, abs(y-4)-13.5))/3)
    z = 0
    for I in PIT:                                                        # local: the room is 0..4 by 0..3, the way in is x 0..3, y -2..0
        q = I @ V((x, y, 0)); u, v = q.x, q.y; d = max(abs(u-2)-2, abs(v-1.5)-1.5); e = max(abs(u-1.7)-1.95, abs(v+.6)-.85); st = max(abs(u-4)-.5, abs(v+1)-.5)
        z = max(z, rise(u, v)); z += (-1.05-z)*(1-sm((d-.16)/.22)); z += (-1.03-z)*(1-sm((e-.0)/.45)) if v < .3 else 0; z = min(z, -.08-(4.5-u)*1.0) if st < 0 else z   # the room, the standing place, a cut for the steps
    return z
def stand(x, y, t): o = body(x, y, t); o.location.z = gh(x, y)
def ground():                                                            # one sheet of snow, fine near the middle, 600 m wide
    c = PIT and PIT[0].inverted() @ V((1.8, 0, 0)) or V((0, 0, 0)); n = 420 if LAND else 240; f = (lambda i: (lambda t: 24*t+280*t**9)(i/n*2-1)) if LAND else (lambda i: (lambda t: 9*t+290*t**9)(i/n*2-1)); c = V((5.5, 4, 0)) if LAND else c; vs = [(c.x+f(i), c.y+f(j)) for i in range(n+1) for j in range(n+1)]; F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]
    me = bpy.data.meshes.new("ground"); me.from_pydata([(x, y, gh(x, y)) for x, y in vs], [], F); me.materials.append(MATS["snow"]); me.shade_smooth(); o = bpy.data.objects.new("ground", me); sc.collection.objects.link(o); OBJ.append(o)
def slag(x, y, r, h, seed=1):                                            # the tip: broken lumps, some still hot
    import random; R = random.Random(seed)
    for k in range(34):
        t, d = R.random()*6.28, R.random()**.6; s = r*(.13+.16*R.random())*(1.15-.5*d); c = V((x+math.cos(t)*d*r*1.25, y+math.sin(t)*d*r*.8, h*(1-d)**.8*R.uniform(.55, 1))); hot = k % 9 == 4
        P8 = [V((a*R.uniform(.6, 1.1), b*R.uniform(.6, 1.1), e*R.uniform(.5, .9)))*s+c for e in (-1, 1) for a, b in ((-1, -1), (1, -1), (1, 1), (-1, 1))]; F = [(3, 2, 1, 0), (4, 5, 6, 7)]+[(i, (i+1) % 4, (i+1) % 4+4, i+4) for i in range(4)]
        mesh([tuple(q) for q in P8], F, [[((P8[i].x+P8[i].z)/2, (P8[i].y+P8[i].z)/2) for i in f] for f in F], [mt("CastSteel", .35), mt("Glow", 0)], [0, 1 if hot else 0]+[0]*4, name="slag")
def blanks(x, y, nx=3, lv=3, snow=.5):                                    # cast blanks stacked crosswise
    for l in range(lv):
        for i in range(nx): a = (i-(nx-1)/2)*.44; put(WB, x+(0 if l % 2 else a), y+(a if l % 2 else 0), l*.28, yaw=0 if l % 2 else 90, snow=snow)
LT = []
def lamp(p, c, e, r=.2, kind="POINT", aim=None, size=1): l = bpy.data.lights.new("l", kind); l.color = c; l.energy = e; o = bpy.data.objects.new("l", l); o.location = p; sc.collection.objects.link(o); OBJ.append(o); (setattr(l, "shadow_soft_size", r) if kind != "AREA" else setattr(l, "size", size)); o.rotation_euler = (V(aim)-V(p)).to_track_quat("-Z", "Y").to_euler() if aim else (0, 0, 0)
EXP = 0
WARM, COLD = (1, .36, .09), (.72, .88, 1)
def works(ox, oy, k=1., lit=True):                                       # the corner of a machine works; the corner pier stands at (ox, oy), the front runs to -x, the side to +y
    put(WP, ox, oy); gx = ox-4.5
    put(WM, ox-1.5, oy, lit=lit); put(WD, gx, oy); put(WM, ox-7.5, oy, lit=lit); put(WP, ox-9, oy); [put(WM, ox-10.5-2*i, oy, lit=lit) for i in range(3)]
    for i in range(3): put(WM, ox, oy+1.5+2*i, yaw=90, lit=lit and i != 1)
    put(WP, ox, oy+7); [put(WM, ox, oy+8.5+2*i, yaw=90, lit=False) for i in range(2)]
    for j in range(-5, 5): put(FC if j == 0 else WF, gx, oy+2*j-.5, .07, lit=lit, snow=0.)
    for j in range(1, 5): [put(FN, gx+2*i, oy+2*j-.5, .07, snow=0.) for i in (-2, -1, 1, 2)]; [put(WR, gx+2*i, oy+2*j-1.5, 3, snow=0.) for i in (-2, -1, 0, 1, 2)]
    [put(WM, ox-1.5-2*i, oy+9, yaw=180, lit=lit) for i in range(4)]; [put(WM, ox-9, oy+1.5+2*i, yaw=-90, lit=False) for i in range(4)]; put(WP, ox-9, oy+9)
    for y in (2.5, 5.5): put(WO, gx-2, oy+y, .07); put(WO, gx+2, oy+y, .07, yaw=180)       # the casting bay: two pairs of pots tip into the one runner
    [put(WR, gx+2*i, oy+8.5, 3, snow=0.) for i in (-2, -1, 0, 1, 2)]; cap(ox-9.4, ox+.4, oy-.3, oy+9.4, 3.43); put(WS, gx+.5, oy+11)                                                 # the stack stands on the line of the runner
    blanks(ox-1.75, oy-1.35, 3, 4); blanks(ox-.2, oy-1.75, 3, 2); slag(ox-7.6, oy-1.9, 1.35, 1.0)
    if lit: [lamp((gx, oy+1.4+2.6*i, 1.0), WARM, k*(120 if i else 70), .4) for i in range(3)]; lamp((gx, oy-2.0, .35), WARM, k*20, .4); lamp((gx, oy-6.0, .35), WARM, k*14, .4)
    drift([(ox+.8, oy-.6, 1.8, .8, .35, 0), (ox-10.6, oy-.9, 3.0, 1.0, .5, 3), (ox+1.0, oy+4, .8, 4.5, .4, 0), (gx+1.5, oy-4.4, .8, 2.8, .28, 0), (gx-1.55, oy-5.2, .8, 2.6, .28, 0)])
def shelter(ox, oy, k=1., yaw=0):                                        # a rebel dugout, 5 x 4 cells, walls in the middle of their cells, front to -y, its floor one level under the snow, its roof at the top of the bank
    T = M.Translation((ox, oy, 0)) @ M.Rotation(math.radians(yaw), 4, "Z"); PIT.append(T.inverted()); q = lambda n, x, y, z=0, a=0, **kw: put(n, *(T @ V((x, y, z-1))), yaw=a+yaw, **kw); L = lambda x, y, z: tuple(T @ V((x, y, z-1)))
    q(BC, 0, 0, 0, 270); q(BD, 1, 0); q(BW, 2, 0); q(BN, 3, 0); q(BC, 4, 0); q(BC, 4, 3, 0, 90); q(BC, 0, 3, 0, 180); [(q(BW, 0, y, 0, -90), q(BW, 4, y, 0, 90)) for y in (1, 2)]; [q(BW, x, 3, 0, 180) for x in (1, 2, 3)]
    q(BP, 2, 1); q(BP, 0, -1); q(BP, 2, -1); [q(BR, x, y, 2.0) for x in range(5) for y in range(4)]; [q(BR, x, -1, 2.0) for x in range(3)]; q(BS, 4, -1, 0, 90, snow=.4)
    lamp(L(1.0, -.5, 1.75), COLD, k*16, .1); lamp(L(1.8, 1.4, 1.7), COLD, k*46, .15); lamp(L(3.2, 1.6, 1.6), COLD, k*22, .15)
    n = 26; vs = []                                                      # snow lying on the roof, off the front edge where the heat comes out
    for i in range(n+1):
        for j in range(n+1): u, v = -1+6*i/n, .35+3.75*j/n; ed = min(sm((u+1)/1.3), sm((5-u)/1.3), sm((4.1-v)/1.2)); h = .30*sm((v-.35-.35*(1+math.sin(u*2.3))*.5)/.9)*(1+.2*math.sin(u*1.7+v)); zz = -1+2.02+(.13+h)*ed; zz = min(zz, rise(u, v)+.015) if u < -.1 or u > 4.1 or v > 3.1 else zz; w = T @ V((u, v, zz)); vs.append(tuple(w))
    F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="roofsnow")
def far():                                                               # nothing but fog and the ground behind, a few low banks so that it does not lie flat
    drift([(-14, 16, 9, 4, 1.3, 10), (13, 18, 12, 5, 1.6, -8), (6, -4.5, 3, 1.2, .22, 14), (-3.5, -6, 3.5, 1.4, .2, -10), (1.5, 9, 4, 2.5, .8, 0)])
DC = {}
def cap(x0, x1, y0, y1, z, h=.26, seed=1):                               # snow lying on a flat roof, thin at the edges
    n = 30; vs = []
    for i in range(n+1):
        for j in range(n+1): x, y = x0+(x1-x0)*i/n, y0+(y1-y0)*j/n; e = min(x-x0, x1-x, y-y0, y1-y); w = .35+.3*math.sin(x*1.3+y*.7+seed); vs.append((x, y, z-.05+(h+.05)*sm((e-w*.5)/.8)*(1+.22*math.sin(x*.9+seed)*math.cos(y*.8))))
    F = [(i*(n+1)+j, (i+1)*(n+1)+j, (i+1)*(n+1)+j+1, i*(n+1)+j+1) for i in range(n) for j in range(n)]; mesh(vs, F, [[(0, 0)]*4]*len(F), [MATS["snow"]], smooth=True, name="cap")
def daughter(roof=True, lit=True):                                       # one small daughter, from the poured set only. x and y are cells; pieces two cells long stand on the half
    q = lambda n, x, y, z=0, a=0, **k: (DC.__setitem__(n, DC.get(n, 0)+1), put(n, x, y, z, yaw=a, lit=lit, **{'snow': 0. if n in (WR, WH, WX, WO, WS, FL, P3) else .3, **k})); row = lambda n, xs, ys, a: [q(n, x, y, 0, a) for x in xs for y in ys]
    # IN: a causeway of ramps up through the yard gate, the trough, the heart
    q(WD, .5, -14); [q(WA, .5, -13.5+2*i, i) for i in range(4)]; [q(WK, .5, -13.5+2*i, z) for i in range(4) for z in range(i)]; q(WI, .5, -4.5)
    q(WH, .5, .5, 0, 90); q(WS, 0, 6); q(FL, .5, 4)                                    # MELT: the tap looks east
    # the yard wall
    q(WC, -5, -14, 0, 270); q(WN, -3.5, -14); q(W1, -2, -14); q(W1, 3, -14); q(WN, 4.5, -14); q(WC, 6, -14); row(WN, (6,), (-12.5, -10.5), 90); q(W1, 6, -9, 0, 90)
    row(WN, (-5,), [-12.5+2*i for i in range(8)], 270); q(W1, -5, 3, 0, 270); q(WC, -5, 4, 0, 180); row(WN, [-3.5+2*i for i in range(5)], (4,), 180); q(WC, 6, 4, 0, 90)
    # CAST and JOIN: the hall
    q(WT, 6, -8, 0, 270); q(WC, 17, -8); q(WC, 17, 3, 0, 90); q(WT, 6, 3, 0, 270); q(WD, 6, .5, 0, 270); row(WM, (6,), (-6.5, -4.5, -2.5), 270)
    row(WM, (7.5, 9.5, 11.5, 13.5, 15.5), (3,), 180); row(WM, (17,), (-6.5, -4.5, -2.5, -.5, 1.5), 90); row(WM, (7.5, 9.5), (-8,), 0); q(WD, 12.5, -8); q(WM, 15.5, -8)
    S = {(x, .5): (WF, 90) for x in (6.5, 8.5, 10.5)}; S.update({(12.5, y): (WF, 0) for y in (-1.5, -3.5, -5.5, -7.5)}); S[(12.5, .5)] = (FT, -90); S[(6.5, .5)] = (FC, 90); S[(12.5, -7.5)] = (FC, 0); S[(8.5, -3.5)] = (FM, 90); S[(10.5, -3.5)] = (FM, -90)
    for x in (6.5, 8.5, 10.5, 12.5, 14.5, 16.5):
        for y in (-7.5, -5.5, -3.5, -1.5, .5, 2.5): n, a = S.get((x, y), (FN, 0)); q(n, x, y, .07, a, snow=0.)
    q(FC, 4.5, .5, .07, 90, snow=0.); [q(n, 12.5, y, .07, 0, snow=0.) for n, y in ((FC, -9.5), (WF, -11.5), (WF, -13.5))]     # tap to hall; OUT through the gate
    [q(WO, x, -5.5, .07, 90) for x in (8.5, 10.5)]; q(WX, 15.5, -2.5, .07, 90); [q(P3, *a) for a in ((11, -1), (8, -1), (15, 0), (15, -6))]
    if roof:                                                             # closed, but for the four squares over the press, where its head stands up through the roof
        [q(WR, x, y, 3) for x in (6.5, 8.5, 10.5, 12.5, 14.5, 16.5) for y in (-7.5, -5.5, -3.5, -1.5, .5, 2.5) if not (x > 14 and y in (-3.5, -1.5))]; cap(6.0, 13.4, -7.95, 2.95, 3.43); cap(13.55, 17, -.4, 2.95, 3.43, seed=4); cap(13.55, 17, -7.95, -4.6, 3.43, seed=6)
        [q(RE, x, -8, 3) for x in (7.5, 9.5, 15.5)]; [q(RE, x, 3, 3, 180) for x in (7.5, 9.5, 11.5, 13.5, 15.5)]; [q(RE, 17, y, 3, 90) for y in (-6.5, -4.5, -2.5, -.5, 1.5)]; [q(RE, 6, y, 3, 270) for y in (-6.5, -4.5, -2.5)]; q(RC, 17, -8, 3); q(RC, 17, 3, 3, 90); q(RC, 6, 3, 3, 180); q(RC, 6, -8, 3, 270)
    blanks(15.7, .7, 3, 3, 0.); blanks(9.8, -10.6, 3, 4); blanks(15.4, -10.4, 3, 3); blanks(15.6, -12.0, 3, 1); slag(3.7, -7.6, 1.3, 1.0, 3); slag(-3.0, -7.8, 1.4, 1.2, 5)
    if lit: [lamp(p, WARM, e, .4) for p, e in (((4.6, .5, .9), 70), ((9, .5, 1.0), 110), ((12.5, -.6, 1.0), 110), ((12.5, -5, 1.0), 110), ((9.5, -3.6, 1.0), 160), ((14.0, -2.5, 1.5), 60), ((.5, -2.7, 3.7), 40), ((8.5, -6.6, 2.4), 25), ((12.5, -10.5, .4), 26), ((12.5, -13.5, .4), 14), ((-3.2, .5, 2.4), 30), ((.5, 3.4, 2.4), 26))]
    drift([(-5.9, -5, 1.0, 8, .8, 0), (0, 5, 5, 1.0, .5, 0), (17.9, -2, 1.0, 5.5, .7, 0), (8.2, -8.9, 2.4, .8, .4, 0), (-3, -14.9, 2.6, .9, .55, 0), (4.6, -14.9, 2.2, .8, .45, 0), (-3.9, -3, .9, 6, .5, 0), (1.95, -10, .8, 3.5, .35, 0), (10.9, -12.4, .7, 2.4, .2, 0), (14.1, -13, .7, 2.2, .22, 0), (26, 14, 12, 6, 1.6, 10), (-18, 16, 10, 6, 1.8, -10)])
def daughter2(roof=True, lit=True):                                      # the second one, on a slope that falls to +y. The metal goes down the hill in an S: in at the top, melt, cast; down a ramp; join, out at the foot
    q = lambda n, x, y, z=0, a=0, **k: (DC.__setitem__(n, DC.get(n, 0)+1), put(n, x, y, z, yaw=a, lit=lit, **{'snow': 0. if n in (WR, WH, WX, WO, WS, FL, P3) else .3, **k})); X5 = (-3.5, -1.5, .5, 2.5, 4.5); XC = (6.5, 8.5, 10.5, 12.5, 14.5)
    # the solid mass that holds the hill: behind the melt, stepped down its west side, under the edge of each terrace
    [q(WK, x, -7.5, z) for x in X5 for z in range(4)]; [q(WK, -5.5, y, z) for y, h in ((-5.5, 4), (-3.5, 3), (-1.5, 3), (.5, 2), (2.5, 2), (4.5, 1)) for z in range(h)]; [q(WK, 6.5, y, z) for y, h in ((-5.5, 4), (-3.5, 4)) for z in range(h)]
    [q(WK, x, 6.5, z) for x in X5+XC for z in (-2, -1)]; [q(WK, x, 14.5, -3) for x in X5+XC]; q(WK, 14.5, 4.5, -1); [q(WK, x, 12.5, -3) for x in (-3.5, 14.5)]
    q(WI, .5, -4.5); q(WH, .5, .5, 0, 90); q(FL, .5, 4); q(WS, 0, 6); q(FC, 4.5, .5, .07, 90, snow=0.)    # IN from the hillside, level with the snow; MELT
    # CAST: a closed hall, its back in the hill
    q(WC, 6, -2, 0, 270); q(WC, 15, -2); q(WC, 15, 7, 0, 90); q(WC, 6, 7, 0, 180); [q(WN, x, -2) for x in (7.5, 9.5, 11.5, 13.5)]; [q(n, 15, y, 0, 90) for n, y in ((WN, -.5), (WN, 1.5), (WM, 3.5), (WM, 5.5))]
    q(WD, 6, .5, 0, 270); [q(WM, 6, y, 0, 270) for y in (3.5, 5.5)]; q(WD, 10.5, 7, 0, 180); [q(WM, x, 7, 0, 180) for x in (7.5, 13.5)]
    T = {(6.5, .5): (FC, 90), (8.5, .5): (WF, 90), (10.5, .5): (FT, 180), (10.5, 2.5): (WF, 0), (10.5, 4.5): (FS, 0), (8.5, 4.5): (FM, 90), (12.5, 4.5): (FM, -90)}
    for x in XC:
        for y in (-1.5, .5, 2.5, 4.5, 6.5): n, a = T.get((x, y), (FN, 0)); q(n, x, y, .07, a, snow=0.)
    [q(P3, x, 2) for x in (8, 13)]
    q(WA, 10.5, 8.5, -1, 180); q(WK, 10.5, 8.5, -2); q(WA, 10.5, 10.5, -2, 180)                 # down to the lower terrace
    # JOIN: the lower hall, and the open court beside it
    q(WC, -4, 8, -2, 270); q(WC, 5, 8, -2); q(WT, 5, 15, -2, 180); q(WC, -4, 15, -2, 180); [q(WN, x, 8, -2) for x in (-2.5, -.5, 1.5, 3.5)]; [q(WM, -4, y, -2, 270) for y in (9.5, 11.5, 13.5)]; q(WD, 5, 10.5, -2, 90); q(WM, 5, 13.5, -2, 90); q(WD, 2.5, 15, -2, 180); [q(WM, x, 15, -2, 180) for x in (-2.5, -.5)]
    [q(FN, x, y, -1.93, snow=0.) for x in X5 for y in (8.5, 10.5, 12.5, 14.5)]; q(WX, -.5, 12.5, -1.93); q(P3, 2, 11, -2)
    q(W1, 15, 8, -2, 90); [q(WN, 15, y, -2, 90) for y in (9.5, 11.5, 13.5)]; q(WC, 15, 15, -2, 90); q(WN, 13.5, 15, -2, 180); q(WD, 10.5, 15, -2, 180); q(WN, 7.5, 15, -2, 180); q(W1, 6, 15, -2, 180)
    [q(WA, x, 16.5, -3, 180) for x in (2.5, 10.5)]                                              # OUT
    if roof:
        [q(WR, x, y, 3) for x in XC for y in (-1.5, .5, 2.5, 4.5, 6.5)]; [q(WR, x, y, 1) for x in X5 for y in (8.5, 10.5, 12.5, 14.5) if (x, y) not in ((-1.5, 12.5), (.5, 12.5))]
        [q(RE, x, -2, 3) for x in (7.5, 9.5, 11.5, 13.5)]; [q(RE, 15, y, 3, 90) for y in (-.5, 1.5, 3.5, 5.5)]; [q(RE, x, 7, 3, 180) for x in (7.5, 13.5)]; [q(RE, 6, y, 3, 270) for y in (3.5, 5.5)]; q(RC, 15, -2, 3); q(RC, 15, 7, 3, 90); q(RC, 6, 7, 3, 180); q(RC, 6, -2, 3, 270)
        [q(RE, x, 8, 1) for x in (-2.5, -.5, 1.5, 3.5)]; [q(RE, x, 15, 1, 180) for x in (-2.5, -.5)]; [q(RE, -4, y, 1, 270) for y in (9.5, 11.5, 13.5)]; q(RE, 5, 13.5, 1, 90); q(RC, 5, 8, 1); q(RC, 5, 15, 1, 90); q(RC, -4, 15, 1, 180); q(RC, -4, 8, 1, 270)
        cap(6.05, 14.95, -1.95, 6.95, 3.43); cap(-3.95, 4.95, 8.05, 11.45, 1.43, seed=3); cap(1.55, 4.95, 11.5, 14.95, 1.43, seed=5); cap(-3.95, 1.5, 13.55, 14.95, 1.43, .18, seed=7)
    def at(z, f, *a, **k): i = len(OBJ); f(*a, **k); [setattr(o.location, "z", o.location.z+z) for o in OBJ[i:]]
    at(.07, blanks, 7.4, -1.0, 3, 2, 0.); at(.07, blanks, 13.6, .6, 3, 3, 0.); at(-1.93, blanks, -2.75, 14.0, 2, 3, 0.); at(-2, blanks, 13.4, 9.4, 3, 4); at(-2, blanks, 7.0, 13.4, 3, 3); at(-3, blanks, 5.4, 17.0, 3, 3); at(4, slag, -4.2, -10.5, 1.5, 1.1, 3); at(4, slag, 5.2, -10.2, 1.3, .9, 5); at(0, slag, 4.3, 5.4, .7, .8, 6)
    if lit: [lamp(p, WARM, e, .4) for p, e in (((4.6, .5, .9), 60), ((8.6, .5, 1.0), 110), ((10.5, 1.6, 1.0), 100), ((9.2, 4.6, 1.0), 130), ((11.8, 4.6, 1.0), 130), ((.5, -2.7, 3.7), 40), ((-3.2, .5, 2.4), 30), ((.5, 3.4, 2.4), 26), ((-.5, 10.9, -.5), 90), ((-.5, 14.0, -.5), 50), ((3.2, 11.6, -.4), 40))]
W = {}
def world(n): 
    ROW = dict(kitn=((WT, 2.9), (P3, 1.0), (RE, 1.6), (RC, 1.2), (FS, 1.6), (FL, 1.6)), kitp=((WM, 1.4), (WN, 1.4), (W1, .9), (WC, .9), (WP, 1.1), (WD, 2.3), (WR, 1.4), (WA, 1.4), (WK, 1.4)), kitf=((WF, 1.4), (FN, 1.4), (FT, 1.4), (FS, 1.4), (FM, 1.4), (FC, 1.4), (WO, 1.5), (WB, 1.0), (WX, 2.3)), kith=((WI, 2.4), (WH, 3.4), (FL, 1.5), (WS, 2.0)), kitb=((BW, .75), (BN, .75), (BC, .75), (BD, .75), (BP, .75), (BL, .75), (BF, .75), (BR, .75), (BS, .75)))
    if n in ROW:                                                         # the set in rows, a man of 1.79 m at the end
        x = 0
        for a, w in ROW[n]: x += w; fl = a in (WF, FN, FT, FM, FC, FS, RE, RC, WR, BF, BR); put(a, x, 0, {BF: .5, BR: .5}.get(a, .6 if a in (RE, RC) else .32 if fl else -4.2 if a == FL else 0), yaw=65 if a == FL else 180 if a == WT else 18 if fl or a in (WA, WI, WB, BS) else 0, snow=.3); x += w
        if n == 'kitn': put(W1, 1.9, 0, yaw=180, snow=.3); put(W1, 3.9, 0, yaw=180, snow=.3); put(W1, 2.9, -1, yaw=270, snow=.3); put(WP, 2.9, -2, snow=.3); put(WP, 4.9, 0, snow=.3)   # the join with its neighbours
        body(x+.4, 0); return
    if n == "hut":                                                       # 5 x 4 cells of the bolted set on the true grid: walls in the middle of their cells, corners between them
        q = lambda p, x, y, z=0, a=0, **k: put(p, x, y, z, yaw=a, **k); X, Y = 5, 4
        for x in range(1, X-1): q({1: BN, 2: BD, 3: BW}[x], x, 0); q(BW, x, Y-1, 0, 180)
        for y in range(1, Y-1): q(BN if y == 1 else BW, X-1, y, 0, 90); q(BW, 0, y, 0, -90)
        q(BC, X-1, 0); q(BC, X-1, Y-1, 0, 90); q(BC, 0, Y-1, 0, 180); q(BC, 0, 0, 0, 270); q(BP, 2, 2, 0)
        [q(BR, x, y, 2.0) for x in range(X) for y in range(Y)]; [q(BL, x, -2.5) for x in (3, 4)]; [q(BP, x, -1) for x in (1, 3)]; [q(BR, x, -1, 2.0) for x in (1, 2, 3)]
        lamp((2, -.5, 1.8), COLD, 16, .1); lamp((2, 1.5, 1.7), COLD, 60, .15); drift([(5.4, 1.5, .9, 2.6, .5, 0), (-1, 2, .9, 2.6, .55, 0), (3.6, -3.1, 1.6, .7, .35, 0)]); body(.3, -2.0, 2.6); far(); return
    if n[0] == "d" and n[1:] in ("air", "gate", "yard", "way", "hall", "plan", "pass", "feed", "rear"):
        sc.eevee.shadow_pool_size = '1024'; DC.clear(); daughter(roof=n != "dplan"); X = {"dair": (12.5, -17, 3), "dgate": (10.9, -13.4, 3.0), "dyard": (-1.9, -10.2, 2.7), "dway": (1.75, -17.4, 3.0), "dhall": (11.9, 1.8, 2.5), "dpass": (-1.5, -4.9, -1.4), "dfeed": (.5, -7.4, 0), "drear": (-3.3, 1.2, -1), "dplan": (12.5, -17, 3)}[n]; o = body(*X); n == 'dfeed' and setattr(o.location, 'z', 3.65); print("STAT", n, sum(len(f)-2 for k, c in DC.items() for f in P[k].f*c), sum(DC.values()), dict(DC)); return
    if n[0] == "e":                                                      # the second daughter
        sc.eevee.shadow_pool_size = '1024'; DC.clear(); LAND.append(1); daughter2(roof=n != "eplan"); x, y, z, t = {"eair": (7.6, 20.5, -3.1, 0), "egate": (7.8, 19.4, -3, 0), "ecourt": (12.6, 12.2, -2, 1.2), "eway": (2.6, -10.6, 4, 2.6), "efeed": (.5, -7.4, 4, 0), "epass": (-1.6, -5.6, 0, 1.6), "ehall": (13.4, 6.0, .07, 0), "ejoin": (3.3, 12.6, -1.93, -.8), "eside": (-8.5, 9.5, -1.3, 0), "eplan": (7.6, 20.5, -3, 0)}[n]; body(x, y, t).location.z = z; print("STAT", n, sum(len(f)-2 for k, c in DC.items() for f in P[k].f*c), sum(DC.values()), dict(DC)); return
    if n == "works": works(4.5, 0); body(-.72, -3.3, 2.9).location.z = .07
    if n == "shelter": shelter(0, 0); stand(4.75, -1.0, 1.9)
    if n == "both": works(-.9, 1.5); shelter(1.7, .6, yaw=-10); stand(.42, -3.0, 3.0)
    far()
NIGHT = dict(eair=((31, 33, 13), (5.0, 4.5, .2), 38), egate=((9.5, 26.5, -1.4), (5.2, 8, 1.6), 58), ecourt=((13.6, 14.0, -.25), (7.6, 6.6, .9), 74), eway=((-3.4, -16.0, 8.2), (1.4, -2, 3.2), 56), efeed=((4.9, -10.6, 7.4), (.4, -3.3, 3.2), 50), epass=((-4.1, -3.6, 1.75), (.0, -4.7, 1.55), 82), ehall=((12.1, -1.2, 1.95), (9.7, 4.6, .8), 78), ejoin=((-3.2, 8.9, -.1), (.9, 12.7, -.45), 76), eside=((-31, 10, 5.5), (0, 4.5, 1.0), 36), eplan=((5.5, 4.5, 54), (5.5, 5.5, 0), 34), dpass=((-4.0, -7.0, 1.75), (.2, -3.8, 1.75), 66), dfeed=((4.7, -9.6, 7.0), (.4, -3.3, 3.2), 50), dair=((29, -33, 15), (5.5, -4, 1.8), 40), dgate=((13.6, -19.5, 1.75), (10.2, -4, 3.4), 60), dyard=((-3.9, -12.9, 1.75), (.2, -2.0, 3.0), 66), dway=((-2.4, -21.5, 1.75), (.6, -4, 4.2), 56), dhall=((14.0, -7.2, 1.85), (9.0, -.9, 1.35), 74), dplan=((6, -6, 46), (6, -5.0, 0), 32), both=((.3, -8.6, 2.2), (-.5, 2, 2.75), 60), works=((5.4, -8.2, 1.75), (.6, .8, 3.3), 64), shelter=((.9, -5.3, 3.0), (2.15, .1, -.2), 52), kitp=((12.4, -22.5, 5.2), (12.4, 0, 1.7), 37), kitn=((9.6, -15.5, 11), (9.6, 0, .9), 40), drear=((-12.5, 3.2, 7.6), (.5, 3.6, 4.7), 50), kitf=((13.3, -24, 7.0), (13.3, 0, 1.9), 38), kith=((9.3, -23, 4.6), (9.3, 0, 5.4), 38), kitb=((7.2, -13.0, 3.4), (7.2, 0, .95), 36), hut=((6.6, -6.4, 2.6), (2.3, .3, 1.0), 44))
V_ = {f"{a}_{t}": (a, *NIGHT[a], t) for a in NIGHT for t in ("day", "night")}; last = None
for n, (w, a, b, fv, t) in V_.items():
    if WANT != "all" and n not in WANT.split(","): continue
    clear(); PIT.clear(); LAND.clear(); world(w); ground(); look(a, b, fv); light(t, 0)
    if t == "day": [setattr(o.data, "energy", o.data.energy*.45) for o in OBJ if o.type == "LIGHT"]
    MATS.get("Glow") and setattr(MATS["Glow"].node_tree.nodes["Principled BSDF"].inputs["Emission Strength"], "default_value", 1.15 if t == "day" else 1.7); shoot(f"{OUT_}/{n}.png"); n == "dair_day" and "save" in sys.argv and bpy.ops.wm.save_as_mainfile(filepath=H_+"/Daughter_Small_v01.blend", relative_remap=True, copy=True); n == "eair_day" and "save" in sys.argv and bpy.ops.wm.save_as_mainfile(filepath=H_+"/Daughter_Slope_v01.blend", relative_remap=True, copy=True)
if "export" in sys.argv:
    EXP = 1; J = {p.name: dict(triangles=p.tris(), materials=sorted(set(p.m))) for p in kit.ALL}; [J[p.name].update(size_m=[round(max(v[k] for v in p.v)-min(v[k] for v in p.v), 2) for k in (0, 1, 2)], z_m=[round(f(v[2] for v in p.v), 2) for f in (min, max)]) for p in kit.ALL]; json.dump(J, open(H_+"/stats.json", "w"), indent=1); clear(); [put(p.name, i*5, 0, snow=0.) for i, p in enumerate(kit.ALL)]; X = list(OBJ); [setattr(o.data.materials[0], "name", o.data.materials[0].name) for o in X]
    for i, o in enumerate(X): o.data.transform(M.Translation((-i*5, 0, 0))); o.name = kit.ALL[i].name; o.location = (i*5, 0, 0); a = o.data.uv_layers.get("macro"); a and o.data.uv_layers.remove(a)
    bpy.ops.wm.save_as_mainfile(filepath=H_+"/TwoSides_Kit_v03.blend", relative_remap=True); [setattr(o, "location", (0, 0, 0)) for o in X]; bpy.ops.object.select_all(action="DESELECT"); [o.select_set(True) for o in X]; bpy.ops.export_scene.fbx(filepath=H_+"/TwoSides_Kit_v03.fbx", use_selection=True, bake_space_transform=True, mesh_smooth_type="FACE", add_leaf_bones=False); print("EXPORT", {k: v["triangles"] for k, v in J.items()})
