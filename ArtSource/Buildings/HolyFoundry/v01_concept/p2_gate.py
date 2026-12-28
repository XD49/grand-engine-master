# The gate at the massif's foot, seen from the dead front: the line where the assault broke.
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from kit import *
O = sys.argv[sys.argv.index("--")+1]; q = random.Random(21); G = ground("ground", (.60, .84)); GY, S = 118., 1.75
def H(X, Y):
    z = .16*fbm(X, Y, 7, 5, 1)+.8*fbm(X, Y, 30, 4, 2)*np.clip(1-Y/105, .15, 1)
    for cx, cy, r0 in ((-13, 27, 5.5), (11, 47, 7), (-25, 62, 6), (21, 20, 4.2), (4, 74, 6), (30, 72, 7.5), (-6, 50, 4)): d = np.hypot(X-cx, Y-cy)/r0; z += np.where(d < 1, -1.5*(1-d*d)*r0/6, 0)+.55*np.exp(-((d-1.08)/.22)**2)*r0/6     # shell holes
    rock = np.clip((Y-126)/60, 0, 1)+np.clip((np.abs(X)-150)/70, 0, 1)*np.clip((Y-60)/60, 0, 1); return z+rock*(95+34*fbm(X, Y, 60, 6, 4, True))+np.clip((Y-186)/120, 0, 1)*150
h = lambda x, y: float(H(np.array([[x]], float), np.array([[y]], float))[0, 0])
def D(X, Y): return np.clip(.50*np.exp(-((Y-66)/16)**2)*(1+.6*fbm(X, Y, 9, 4, 6))+.7*np.exp(-((X/14)**2+((Y-108)/13)**2))+sum(.55*np.exp(-(((X-a)/r_)**2+((Y-b)/r_)**2)) for a, b, r_ in ((-13, 27, 4), (11, 47, 5), (-25, 62, 5), (21, 20, 3), (4, 74, 5), (30, 72, 6))), 0, 1)
land(H, -260, 260, -30, 330, 900, 700, G, D)
put(gate(26, .11).build("gate", link=False), (0, GY, -1.2), 0, S); W = wall().build("wall", link=False); SK = stack().build("stack", link=False); PI = pipe(16).build("pipe", link=False)
for s in (-1, 1):
    for k in range(5): put(W, (s*(41+k*22.5), GY+4+k*2.5, h(s*(41+k*22), GY)-1.2), s*.08*k, 1.95+.12*(k == 0))
    for k, (x, y, z) in enumerate(((52, 150, 2.5), (84, 158, 1.9), (112, 170, 2.2))): put(SK, (s*x, y, 0), k, z)
b = B()                                                                # mains of the root come down the rock behind the gate and go into it
for i, (x, r0) in enumerate(((-58, 4.2), (-30, 5.4), (-6, 6.4), (24, 5.6), (56, 4.0))):
    P = [(x, GY+34, h(x, GY+52)-20), (x, GY+52, h(x, GY+52)+6), (x*1.05, GY+90, h(x*1.05, GY+90)+7), (x*1.02, GY+150, h(x, GY+150)+8)]; b.line(P, r0, 14, (DARK, RUST)[i % 2])
    for p0, p1 in zip(P[1:], P[2:]):
        for f in (.1, .4, .7): c = V(p0).lerp(V(p1), f); d = (V(p1)-V(p0)).normalized(); b.rod(c, c+d*1.5, r0*1.22, None, 14, DARK)
for s in (-1, 1): [b.box((s*(30+17*k), GY+30, 20), (15, 22, 48+9*(k % 2)), (DARK, STEEL)[k % 2], 0, (.85, .8)) for k in range(4)]; [b.box((s*(24+17*k), GY+18.6, 44+6*(k % 3)), (1.0, .8, 3.2), GLOW) for k in range(4)]
for s in (-1, 1):                                                       # the flank blocks carry ducts, bands and louvres, so no face is blank
    for k in range(4):
        x0 = s*(30+17*k); top = 68+9*(k % 2); yf = lambda z: GY+18.8+1.1*(z-20)/48
        for dx in (-5.6, -3.4, 4.6): b.rod((x0+dx, GY+18.2, 18), (x0+dx*.93, yf(top)-.5, q.uniform(.55, 1.08)*top), q.uniform(.45, .95), None, 9, q.choice((DARK, RUST, STEEL)))
        for z in np.arange(26, top-3, 8.5): b.box((x0, yf(z)-.3, z), (15.4, 1.2, .8), DARK)
        for _ in range(11): z = q.uniform(22, top-7); b.box((x0+q.uniform(-5, 5), yf(z)-.5, z), (q.uniform(1, 3.6), 1.6, q.uniform(1, 4)), q.choice((STEEL, DARK, RUST)))
        for j in range(5): b.box((x0+1.0, yf(56)-.7, 56+j*.9), (4.2, .8, .3), DARK)
b.build("mains", 2.)
dd = dead(); mu = mule().build("mule", link=False); st = [strider(k).build("st", link=False) for k in (0, 1)]; ri = rifle().build("rifle", link=False); wi = [wire(9, k).build("wire", link=False) for k in range(3)]; rd = raider(); RU = [ruin(12, 9, 3, k+4).build("ru", link=False) for k in range(2)]
def body(x, y, a=None, up=0, k=None): put(dd[(0 if q.random() < .72 else 1) if k is None else k], (x, y, h(x, y)-q.uniform(.06, .24)+up), q.uniform(0, 6.3) if a is None else a, 1., (q.uniform(-.1, .1), q.uniform(-.1, .1)))
# 1. Wrecked walkers were the only cover. Each has its own dead in the lee (the near side), heads to the gate.
for x, y, k, a, t, dz, n in ((-13.5, 38, 1, 3.0, (.2, .12), -.45, 7), (15, 58, 1, 3.3, (.32, -.25), -.7, 9), (-22, 74, 0, 3.05, (-.05, .10), -.3, 6), (3.5, 88, 1, 3.14, (.1, 0), -.3, 10), (33, 40, 1, 2.8, (.9, .4), -.6, 4), (-41, 55, 1, 3.4, (.3, .6), -.7, 5)):
    put(st[k], (x, y, h(x, y)+dz), a, 1.25, t)
    for i in range(n): body(x+q.uniform(-2.2, 2.2), y-2.6-abs(q.gauss(0, 1.3)), q.uniform(1.2, 1.9) if q.random() < .7 else None)
# 2. The line at 66 to 72 m where the guns reached them: one belt, thick in the middle, all fallen the same way.
for i in range(120): x = q.gauss(0, 21); body(x, 67+q.gauss(0, 2.6)+.004*x*x, q.gauss(1.57, .35), .10*(abs(x) < 8), 0)
# 3. The few that got through lie before the slab; one carrier's cable still runs to it.
for x, y in ((-3, 103), (1.5, 106), (4, 101), (-1, 109), (6.5, 107)): body(x, y, 1.6, 0, 0)
put(st[1], (-6.2, 109, h(-6, 109)-.2), 3.0, 1.25, (-.12, .0)); put(mu, (3.2, 111, h(3, 111)-.1), 3.14, 1.3, (.1, .1))
for x, y, a, t in ((-9, 33, 3.3, (.1, .5)), (-10.6, 28.5, 3.2, (0, -.4)), (-9.8, 24, 3.0, (.1, .25)), (-11.2, 19.6, 3.15, (.05, -.6)), (12.8, 33, 2.8, (1.2, .3))): put(mu, (x, y, h(x, y)-.3), a, 1.2, t)   # the supply file, shot in its own track
for i, (x, y, a) in enumerate(((-20, 31, .1), (-10, 32.5, -.06), (9, 31.5, .08), (19, 33, -.12), (-31, 33, .2))): put(wi[i % 3], (x, y, h(x, y)-.05), a)
for x, y in ((1.7, 9.2), (-9.4, 30.6), (12.5, 52.6), (-3.2, 64), (5, 65.5), (24, 36)): put(ri, (x, y, h(x, y)-.22), q.uniform(0, 6), 1.1, (q.uniform(-.2, .2), q.uniform(-.2, .2)))
body(1.1, 9.9, 2.6, 0, 1); body(4.6, 12.6, 1.5, 0, 0); body(-3.6, 13.3, 1.8, 0, 0); body(3.3, 17.2, 1.3, 0, 0)
for x, y, a, t in ((9.5, 70, 0, (.2, 1.9)), (-8, 76, .4, (2.2, .2)), (-15.8, 41.5, 1, (.3, .9))): put(rd, (x, y, h(x, y)+.35), a, 1.15, t)
for i, (x, y) in enumerate(((-63, 52), (66, 60))): put(RU[i], (x, y, h(x, y)-.6), .2-.5*i, 1.35)
for x, y, w, d, z in ((-13, 35, 9, 5, .9), (15, 55, 10, 5, 1.0), (33, 38, 8, 5, .9), (-30, 112, 26, 9, 3.0), (31, 112, 28, 9, 2.6), (-41, 53, 8, 5, .9)): drift(x, y, w, d, z, h(x, y)-.25, 0, "ground", int(abs(x)))
look((3.0, -3., h(3., -3)+9.5), (0, 100, 21.5), 45); fire((0, 116, 3.0), 42000, 3); fire((0, 104, 2), 6000, 3)
for s in (-1, 1): fire((s*30, GY+12, 40), 30000, 5)
smoke((-52, 150, 74), 90, 6, 30, (.6, .1), (.30, .306, .315), .6, 8, 1); smoke((84, 158, 56), 90, 5, 26, (.6, .1), (.30, .306, .315), .6, 8, 2)
light("day", .0028, .0030, 22, 0, 1.25, 1.15); r.resolution_x, r.resolution_y = 1920, 1080; shoot(O+"/2.png")
