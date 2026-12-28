# The foundry on the massif, from the valley floor 2.6 km off. Three silhouettes: comb, hoop, root. By day in fog and by night.
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from kit import *
A = sys.argv[sys.argv.index("--")+1:]; O, kind = A[0], A[1]; q = random.Random(8); G = ground("ground", (.60, .80), (.036, .040, .046), 60.); CY = 3000.; S = 25.
def H(X, Y):                                                           # the mountain as the LD has it: wide foot, neighbour ridges, a steep dark crown only at the top
    x, y = X+60*fbm(X, Y, 700, 3, 11), Y+60*fbm(X, Y, 700, 3, 12); d = np.hypot(x/1.25, y-CY); a = np.arctan2(y-CY, x); base = np.clip(1-d/2300, 0, 1)**1.7*560; rid = fbm(x, y, 620, 6, 3, True, .52)
    crown = 330*np.exp(-(d/430)**2.6); sh = 300*np.exp(-(((x+1050)/470)**2+((y-CY-150)/420)**2))+260*np.exp(-(((x-1120)/420)**2+((y-CY-80)/430)**2))
    z = base+crown+sh+rid*np.clip((base+sh)/420, 0, 1)*105; z += 26*fbm(X, Y, 420, 4, 5)*np.clip((Y-300)/500, .12, 1)
    if kind == "hoop": k = np.exp(-(((X+600)/330)**4+((Y-2700)/260)**4)); z = z*(1-k)+330*k; k = np.exp(-(((X+620)/300)**2+((Y-3150)/330)**2)); z = z*(1-.55*k)+.55*k*330                                          # a high basin, cut flat for the hoop
    if kind == "root": k = np.exp(-((X/620)**6+((Y-2120)/170)**4)); z = z*(1-k)+120*k
    return z
h = lambda x, y: float(H(np.array([[x]], float), np.array([[y]], float))[0, 0]); land(H, -3600, 3600, -60, 4600, 1500, 1000, G)
def tower(s=1.):                                                       # the summit light, the same in all three
    b = B(); z = h(0, CY)-12
    for a, c, r0, r1 in ((0, 40, 34, 24), (40, 128, 20, 13), (128, 136, 21, 21), (136, 152, 12, 12), (152, 160, 19, 15), (160, 196, 3, 1)): b.rod((0, CY, z+a), (0, CY, z+c), r0, r1, 12, DARK)
    b.halo((0, CY-14, z+144), 30, None, 30, DARK, 2.); b.build("tower", S); m = bpy.data.materials.new("eye"); m.use_nodes = True; m.node_tree.nodes["Principled BSDF"].inputs["Emission Color"].default_value = (.93, .97, 1, 1); m.node_tree.nodes["Principled BSDF"].inputs["Emission Strength"].default_value = 1.5
    e = B(); e.rod((0, CY, z+137), (0, CY, z+151), 12.6, None, 12, 0); o = e.build("eye"); o.data.materials.clear(); o.data.materials.append(m); beam((0, CY-10, z+144), (1500, 500, 60), 5, 95, .16 if night else .10)
def block(b, x, y, w, d, z, n=0, m=DARK, glow_=0):                     # one mass of works with smaller masses on it, and lit slots
    z0 = h(x, y)-25; b.box((x, y, z0), (w, d, z+25), m, 0, (q.uniform(.72, .95), q.uniform(.6, .9)))
    for _ in range(n): u = q.uniform(.12, .4)*w; b.box((x+q.uniform(-.4, .4)*w, y-d*q.uniform(.2, .5), z0), (u, d*.4, 25+z*q.uniform(.4, 1.25)), q.choice((STEEL, DARK, RUST)), 0, (.8, .8))
    for _ in range(glow_): b.box((x+q.uniform(-.4, .4)*w, y-d*.5-2+z*0, z0+25+z*q.uniform(.12, .6)), (q.uniform(2.5, 5), 7, q.uniform(6, 15)), GLOW)
def chim(b, x, y, z, r0, m=DARK, hoop=True):
    z0 = h(x, y)-20; b.rod((x, y, z0), (x, y, z0+20+z*.18), r0*1.9, r0*1.15, 10, m); b.rod((x, y, z0+20+z*.18), (x, y, z0+20+z), r0*1.15, r0*.85, 10, m); [b.rod((x, y, z0+20+z*f), (x, y, z0+24+z*f), r0*1.35, None, 10, DARK) for f in (.4, .62, .84)]
    if hoop: b.halo((x, y, z0+20+z*.92), r0*2.1, M.Rotation(math.pi/2, 3, "X"), 16, DARK, r0*.16, .2, .6)
    b.box((x, y-r0*1.3, z0+20+z*.8), (3.4, 3.4, 3.4), LAMP); return (x, y, z0+20+z)
def climb(b, P, r0, m=DARK):                                           # a main laid on the mountain, given in plan only
    L = []
    for (x0, y0), (x1, y1) in zip(P, P[1:]): L += [(x0+(x1-x0)*i/14, y0+(y1-y0)*i/14) for i in range(14)]
    Z = np.array([h(*p) for p in L]); Z = np.convolve(np.pad(Z, 3, "edge"), np.ones(7)/7, "valid"); pts = [(x, y, z+r0*.8) for (x, y), z in zip(L, Z)]; b.line(pts, r0, 8, m); [b.rod((x, y, z), (x, y+3, z+4), r0*1.35, None, 8, DARK) for x, y, z in pts[::4]]
night = len(A) > 2; b = B(); tops = []; lamps = []
if kind == "comb":                                                     # chimneys climb the shoulders to the crown like the pipes of an organ; the works fill the ground between them
    for k, (y, n, W_, tall) in enumerate(((2170, 25, 1240, 120), (2360, 23, 1130, 165), (2560, 21, 980, 215), (2760, 17, 760, 262))):
        for i in range(n):                                             # pipes at an even step, longest in the middle and falling to both sides in one line: an instrument, not towers
            u = (i-(n-1)/2)/((n-1)/2); x = u*W_/2; z = tall*(1.12-.62*abs(u)**1.25)*(1.05 if i % 2 else .93)
            if i % 2 == 0: block(b, x, y+45, 2*W_/n, 90, 34+10*q.random(), 2, q.choice((DARK, STEEL)), 1 if q.random() < .5 else 0)
            if abs(x) < 95 and k == 3 or (k, i) in ((1, 5), (2, 15), (0, 19)): continue
            c = chim(b, x, y+15, z, 8.2 if i % 2 else 10.5, (DARK, STEEL, RUST)[(i*7+k) % 5 % 3], i % 2 == 0)
            if i % 3 == 0: tops.append(c)
        b.rod((-W_/2, y+3, h(-W_/2, y)+40), (W_/2, y+3, h(W_/2, y)+40), 5, None, 8, RUST)
    block(b, 0, 2060, 210, 90, 120, 5, DARK, 4); b.halo((0, 2000, h(0, 2000)+150), 56, None, 40, DARK, 5); [climb(b, [(s*(180+130*k), 2080), (s*(170+90*k), 2500), (s*30, 2930)], 8) for s in (-1, 1) for k in range(2)]; lamps = [(0, 1965, h(0, 1965)+16), (-260, 2290, h(-260, 2290)+40), (280, 2290, h(280, 2290)+40), (0, 2480, h(0, 2480)+60)]
if kind == "hoop":                                                     # one great hoop stands in the high basin and everything hangs from it
    X0, Y0 = -600, 2640; c = V((X0, Y0, h(X0, Y0)+225)); b.halo(c, 262, None, 64, DARK, 17, .13, .70, (5, 6, 7, 8, 21), .8); b.ring(c+V((0, 6, 0)), 222, 5, 9, None, 80, RUST); b.ring(c, 82, 26, 34, None, 40, STEEL); b.rod(c+V((0, 20, 0)), c+V((0, -20, 0)), 52, 34, 20, STEEL); b.box(c+V((0, -23, -26)), (8, 5, 52), GLOW)
    for i in range(6): a = math.radians(30+60*i); b.rod(c+V((math.cos(a)*92, 0, math.sin(a)*92)), c+V((math.cos(a)*255, 0, math.sin(a)*255)), 6, 8, 8, DARK)
    for s in (-1, 1):
        for x, w, z in ((290, 92, 210), (360, 80, 140), (440, 90, 90)): block(b, X0+s*x, Y0+20, w, 130, z*(1 if s > 0 else .86), 5, DARK, 2)
        for k in range(15): a = math.radians(12+k*5.2); b.hang(c+V((s*math.cos(a)*252, -8, math.sin(a)*252)), (X0+s*(300+k*17), Y0-70-6*k, h(X0+s*(300+k*17), Y0-70-6*k)+30-2*k), 55+5*(k % 4), 2.0+1.7*(k % 4 == 0), 12)
        tops += [chim(b, X0+s*x, Y0+90, z, 12) for x, z in ((390, 190), (470, 140))]
    for i in range(9): x = X0-250+i*62; block(b, x, Y0-90, 66, 90, 34+20*q.random(), 3, q.choice((DARK, STEEL)), 2)
    [climb(b, [(X0-150+70*i, Y0-110), (X0-200+130*i, Y0-420), (X0-170+165*i, Y0-800)], 9 if i % 2 else 6, (DARK, RUST)[i % 2]) for i in range(6)]; [climb(b, [(X0+320, 2700+60*s), (-190+20*s, 2850), (s*12, 2970)], 8) for s in (-1, 1)]; lamps = [(X0+dx, Y0-150, h(X0+dx, Y0-150)+55) for dx in (-180, 0, 170)]+[(X0, Y0+150, h(X0, Y0+150)+120)]
if kind == "root":                                                     # a wall closes the valley at the mountain's foot; five mains climb out of it to the light like roots
    for i in range(17):
        x = -760+95*i; w = 97; z = 195+45*q.random()-80*abs(i-8)/8+(85 if i in (7, 9) else 0); z0 = 95+max(0, (abs(x)-520)*.25)
        if i == 8: continue
        b.box((x, 2090, z0-60), (w, 120, z+60), DARK, 0, (.97, .55), 18); [b.box((x-w/2+w*k/3, 2032, z0-60), (9, 40, z+62), DARK, 0, (1, .5), 20) for k in (0, 1, 2)]
        for zz in (22, 60): b.rod((x-w/2, 2022+zz*.13, z0+zz), (x+w/2, 2022+zz*.13, z0+zz), 7 if zz < 30 else 4, None, 8, RUST)
        for _ in range(3): b.box((x+q.uniform(-.4, .4)*w, 2044, z0+z*q.uniform(.3, .8)), (q.uniform(14, 30), 24, q.uniform(10, 26)), q.choice((STEEL, RUST, DARK)))
        if q.random() < .7: b.box((x+q.uniform(-20, 20), 2030, z0+z*.52), (4, 22, 13), GLOW)
        if i % 2 == 0: tops.append(chim(b, x, 2150, 230+120*q.random(), 12))
    b.box((0, 2095, 95+110), (100, 110, 110), DARK, 0, (.9, .6), 14); b.box((0, 2060, 90), (62, 20, 96), GLOW); [b.box((x, 2046, 90), (5, 12, 96), DARK) for x in (-22, -11, 0, 11, 22)]; b.halo((0, 2020, 95+290), 118, None, 48, DARK, 7); b.ring((0, 2020, 95+290), 44, 15, 18, None, 30, STEEL)
    for i, (r0, P) in enumerate(((36, [(-20, 2180), (-60, 2450), (30, 2700), (0, 2960)]), (27, [(-280, 2180), (-230, 2480), (-190, 2740), (-14, 2970)]), (27, [(260, 2180), (330, 2470), (170, 2760), (16, 2970)]), (20, [(-560, 2190), (-640, 2520), (-420, 2850), (-40, 2990)]), (20, [(560, 2190), (600, 2560), (400, 2840), (40, 2990)]))): climb(b, P, r0, (DARK, RUST)[i % 2])
    lamps = [(0, 1990, 130), (0, 2010, 210)]
tower(); b.build("works", S)
nb = B(); K1, K2 = strider(0).build("st0", link=False), strider(1).build("st1", link=False); PY = pylon().build("py", link=False); RU = [ruin(11, 9, 3, k).build("ru", link=False) for k in range(3)]; T = lambda x, y: h(x, y)-.5   # the near ground, for scale: the front that never got there
for x, y, a, o, t in ((-19, 70, 3.0, K2, (.25, -.2)), (13, 96, 3.3, K1, (.0, .22)), (29, 170, 2.9, K2, (-.3, .3)), (-46, 150, 3.2, K1, (.5, .1))): put(o, (x, y, T(x, y)-.5), a, 1.15, t)
for i, (x, y) in enumerate(((-150, 420), (-188, 455), (-118, 470), (-205, 520), (-150, 560), (-95, 610), (190, 520), (232, 560), (175, 640))): put(RU[i % 3], (x, y, T(x, y)-1), .3*i, 1.25)
for i, (x, y) in enumerate(((52, 120), (74, 260), (100, 420), (128, 600), (160, 800))): put(PY, (x, y, T(x, y)), .2, 1.2, (.0, .12 if i == 1 else 0))
look((0, 0, h(0, 0)+9), (0, CY, 505), 27)
light("night" if night else "day", .00020 if night else .00029, .00030 if night else .00036, 330, 40, 1.15, 1.25 if night else 1., 1.7 if night else 1., None, -62)
for x, y, z in lamps: fire((x, y, z), 5e6 if night else 1.9e6, 20)
for i, p in enumerate(tops):
    if i % 2 == 0: smoke(p, 260, 13, 85, (.85, .1), (.055, .060, .068) if night else (.300, .306, .315), .55, 8, i)
r.resolution_x, r.resolution_y = 1920, 820; shoot(f"{O}/1_{kind}{'_n' if night else ''}.png")
