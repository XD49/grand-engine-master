# The dead front: a trench, the dead in it and before it, and why each one lies where he lies. The foundry is to the north (+y).
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from kit import *
O = sys.argv[sys.argv.index("--")+1]; q = random.Random(31); G = ground("ground", (.58, .82), (.050, .046, .043)); WID, DEP = 1.15, 2.0
def mid(X): return 5.2*np.sin(X/11.5+.6)+1.6*np.sin(X/4.3)+6+.42*X      # the trench runs across the view and bends, so no shot can sweep it
def dist(X, Y): return np.abs(Y-mid(X))/np.sqrt(1+((mid(X+.05)-mid(X-.05))/.1)**2)
def H(X, Y):
    d = dist(X, Y); z = .10*fbm(X, Y, 4, 5, 1)+.55*fbm(X, Y, 24, 4, 2); t = 1/(1+np.exp((d-WID)/.09)); z += 1.0*np.exp(-((d-2.6)/.9)**2)*(1+.35*fbm(X, Y, 5, 3, 3))-t*(DEP+.2)
    for cx, cy, r0 in ((9, 26, 4), (-14, 33, 5), (21, 40, 6), (-2, 46, 5), (-24, 21, 3.4)): e = np.hypot(X-cx, Y-cy)/r0; z += np.where(e < 1, -1.5*(1-e*e)*r0/5, 0)+.6*np.exp(-((e-1.1)/.22)**2)*r0/5
    return z+np.clip((Y-70)/90, 0, 1)*6
h = lambda x, y: float(H(np.array([[x]], float), np.array([[y]], float))[0, 0])
def D(X, Y): d = dist(X, Y); return np.clip(.75*np.exp(-((d-WID)/.35)**2)+.42*np.exp(-((d-2.4)/1.1)**2)+.25*(d < 1), 0, 1)+sum(.6*np.exp(-(((X-a)/r_)**2+((Y-b)/r_)**2)) for a, b, r_ in ((9, 26, 3), (-14, 33, 3.6), (21, 40, 4), (-2, 46, 3.6)))
land(H, -70, 70, -12, 72, 1150, 700, G, D); land(H, -300, 300, 71.8, 420, 300, 200, G)
dd = dead(); mu = mule().build("mule", link=False); st = [strider(k).build("st", link=False) for k in (0, 1)]; ri = rifle().build("rifle", link=False); wi = [wire(9, k).build("wire", link=False) for k in range(3)]; rd = raider(); RU = [ruin(*a, k).build("ru", link=False) for k, a in enumerate(((12, 9, 3), (15, 9, 4), (9, 8, 2)))]
b = B(); m = lambda x: float(mid(np.array(x))); nor = lambda x: V((-(m(x+.1)-m(x-.1))/.2, 1, 0)).normalized()
for x in np.arange(-30, 32, 1.15):                                     # planks and posts hold the sides, broken in places; boards on the floor
    n = nor(x); t = V((n.y, -n.x, 0)); ang = math.atan2(t.y, t.x)
    for s in (-1, 1):
        if q.random() < .84: p = V((x, m(x), 0))+n*s*(WID-.30); z = h(p.x, p.y+0*s)-.0; f = h(x, m(x)); b.rod((p.x, p.y, f-.1), (p.x+n.x*s*.08, p.y+n.y*s*.08, f+q.uniform(1.6, 2.35)), .06, .05, 6, WOOD); [b.box((p.x+t.x*.55-n.x*s*.07, p.y+t.y*.55-n.y*s*.07, f+.12+k*.31), (1.2, .05, .26), WOOD, ang+q.uniform(-.03, .03)) for k in range(6) if q.random() < .8]
    if q.random() < .8: b.box((x, m(x), h(x, m(x))-.02+q.uniform(-.04, .03)), (.95, .75, .06), WOOD, ang+q.uniform(-.1, .1))
for x in (-9.5, 6.2, 16.5): n = nor(x); p0 = V((x, m(x), h(x, m(x)))); [b.rod(p0-n*.55+V((dx, 0, 0)), p0-n*1.5+V((dx, 0, 2.5)), .045, None, 5, WOOD) for dx in (-.25, .25)]; [b.rod(p0-n*(.55+.95*f)+V((-.25, 0, 2.5*f)), p0-n*(.55+.95*f)+V((.25, 0, 2.5*f)), .035, None, 5, WOOD) for f in np.arange(.12, 1, .15)]
for x, l in ((11.0, 3.4),): [b.box((x+.42*i, m(x)+.05*i, h(x, m(x))+DEP+.42), (.38, 3.6, .09), WOOD, q.uniform(-.06, .06)) for i in range(int(l/.42))]       # two roofed bays
def bag(c, a, w=1.):                                                    # a filled sack: a fat middle, pinched ends, sagging
    u = V((math.cos(a), math.sin(a), 0)); L = [(-.30, .05), (-.23, .115), (0, .135), (.23, .115), (.30, .05)]
    for (f, r0), (g, r1) in zip(L, L[1:]): b.rod(V(c)+u*f*w-V((0, 0, .02*(abs(f) > .1))), V(c)+u*g*w-V((0, 0, .02*(abs(g) > .1))), r0, r1, 8, CONC, False)
for row in range(3):
    s_ = 0
    for x in np.arange(-28, 30, .40):
        n = nor(x); s_ += 1
        if q.random() < (.06, .16, .5)[row] or (int(x/3.1)*7) % 5 == 0 and row: continue
        p = V((x+.2*(row % 2), m(x+.2*(row % 2)), 0))+n*(WID+.42); bag((p.x, p.y, h(p.x, p.y)+.07+.19*row), math.atan2(-n.x, n.y)+q.uniform(-.12, .12), q.uniform(.9, 1.1))
b.build("trench")
def body(x, y, a, k=0, dz=None, tilt=(0, 0)): put(dd[k], (x, y, h(x, y)-(q.uniform(.05, .2) if dz is None else dz)), a, 1., tilt)
# In the trench: men who sat down out of the wind with their backs to the north side and froze, close together round a dead fire.
for x, off in ((-1.6, .55), (-.75, .5), (.25, .55), (1.25, .5), (3.6, .55), (-6.3, .5), (8.4, .55)): n = nor(x); body(x+n.x*off, m(x)+n.y*off, math.atan2(n.y, n.x)-math.pi/2, 1, .02)
b = B(); x0 = -.2; [b.rod((x0+math.cos(a)*.3, m(x0)-.35+math.sin(a)*.3, h(x0, m(x0)-.35)+.03), (x0-math.cos(a)*.1, m(x0)-.35-math.sin(a)*.1, h(x0, m(x0)-.35)+.16), .035, None, 5, DARK) for a in np.arange(6)*1.05]; b.build("ash")
# Over the top: from the ladders, one row to each ladder, thinning toward the wire, all heads north. Caught at the wire they lie thick.
for lx in (-9.5, 6.2, 16.5):
    for i in range(9): f = i/8; body(lx+q.gauss(0, .5+1.3*f), m(lx)+3.2+15*f+q.uniform(-.6, .6), q.gauss(1.57, .3))
for i, (x, y, a) in enumerate(((-22, 30.4, .05), (-13, 30.9, -.04), (-4, 30.6, .05), (5, 30.2, -.05), (14, 30.9, .06), (23, 30.4, -.03), (32, 30.8, .05))):
    if i != 4: put(wi[i % 3], (x, y, h(x, y)-.05), a); put(wi[(i+1) % 3], (x+.8, y+1.5, h(x, y+1.5)-.05), a)
for i in range(26): x = q.gauss(q.choice((-9.5, 6.2, 14)), 2.6); body(x, 29.6+q.uniform(-.9, .3), q.gauss(1.57, .5))
for i in range(13): body(14+q.gauss(0, 1.1), 31+i*.75, q.gauss(1.57, .4))      # the one gap in the wire: everyone went for it
# Their walkers. One broke the wire and burned; its crew's friends used it as cover. One fell into the trench. The carriers stopped in file when the first was hit.
put(st[1], (14.6, 41.5, h(14.6, 41.5)-.3), 3.1, 1.2, (.18, .1)); [body(14.6+q.uniform(-1.8, 1.8), 38.4+q.uniform(-1., .4), q.gauss(1.57, .5)) for _ in range(6)]
put(st[1], (-13.2, m(-13.2)+.6, h(-13.2, m(-13.2))+.35), 2.7, 1.2, (.62, .25)); put(st[0], (-19.5, 38.5, h(-19.5, 38.5)-.4), 3.2, 1.2, (.05, .16)); put(st[1], (31, 52, h(31, 52)-.6), 3., 1.2, (.9, .3))
for i in range(5): put(mu, (24.5+.7*i, 27-3.7*i, h(24.5+.7*i, 27-3.7*i)-.25), 3.0+q.uniform(-.2, .2), 1.15, (q.uniform(-.1, .2), (.55, -.5, .1, .45, -.05)[i]))
for x, y in ((-2.4, 3.6), (1.9, 0)): pass
for x, y in ((3.1, m(3.1)+2.6), (-10.6, m(-10.6)+2.4), (7.2, 28.3), (13, 29), (-8, 28.6), (15.5, 37.5), (18, m(18)+3)): put(ri, (x, y, h(x, y)-.2), q.uniform(0, 6), 1.1, (q.uniform(-.2, .2), q.uniform(-.2, .2)))
for x, y, a, t in ((10.5, 36, .2, (.3, 2.2)), (17.8, 34, .9, (2.6, .2))): put(rd, (x, y, h(x, y)+.35), a, 1.15, t)
for i, (x, y, a, k) in enumerate(((-37, 56, .25, 1), (-20, 66, -.1, 0), (39, 63, -.3, 1), (56, 58, .2, 2), (-56, 48, .4, 2), (22, 78, .1, 2))): put(RU[k], (x, y, h(x, y)-.6), a, 1.25)
g = gate(26, .11).build("gate", link=False); put(g, (70, 212, h(70, 212)-2), 0, 1.75); W = wall().build("wall", link=False); [put(W, (70+s*(41+k*22.5), 216, h(70+s*(41+k*22.5), 216)-1), 0, 1.95) for s in (-1, 1) for k in range(5)]; SK = stack().build("s", link=False); [put(SK, (x, 245, 0), 0, z) for x, z in ((4, 2.6), (134, 2.9), (176, 2.2), (-45, 2.1))]
look((-6.6, m(-6.6)-1.7, 3.1), (1.3, m(1.3)+5.0, .15), 60); fire((70, 208, 6), 90000, 4)
light("day", .0044, .0050, 12, -2, 1.25, 1.2); r.resolution_x, r.resolution_y = 1920, 1080; shoot(O+"/3.png")
