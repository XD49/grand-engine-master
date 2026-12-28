# One base, twice: ACTIVE at night, and the same pieces in the same places DORMANT on a white day.
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__))); from kit import *
A = sys.argv[sys.argv.index("--")+1:]; O, live = A[0], A[1] == "active"; day = len(A) > 2 or not live; q = random.Random(2); G = ground()
def H(X, Y):
    yard = np.clip((np.hypot(X*.8, Y-34)-30)/16, 0, 1); yard = yard*yard*(3-2*yard); front = np.clip((-Y-22)/22, 0, 1)
    z = .10*fbm(X, Y, 6, 4, 1)+yard*(1.5*fbm(X, Y, 34, 5, 2)+1.0)+6.5*front*front*(3-2*front)+np.clip((Y-90)/80, 0, 1)*9+np.clip((np.abs(X)-60)/50, 0, 1)*7*(1+.5*fbm(X, Y, 30, 3, 5))
    return z+(0 if live else .35*np.clip(fbm(X, Y, 11, 3, 7), 0, 2)*(1-yard*.5))
h = lambda x, y: float(H(np.array([[x]], float), np.array([[y]], float))[0, 0])
def D(X, Y):
    if not live: return .10+0*X
    road = np.exp(-(X/5.5)**2)*(Y < 44)*np.clip((Y+18)/10, 0, 1); return np.clip(.95*np.exp(-((X/13)**2+((Y-36)/13)**2))+.55*road+.35*np.exp(-((X-20)**2+(Y-28)**2)/90), 0, 1)
land(H, -160, 160, -75, 230, 640, 610, G, D)
K = {n: f().build(n, link=False) for n, f in dict(wall=wall, pylon=pylon, stack=stack, crane=crane, shrine=shrine, cables=cables, furnace=furnace, pipe=pipe, bridge=bridge, lamp=lamp).items()}
def P(n, x, y, turn=0., s=1., tilt=(0, 0), dz=-.15): return put(K[n], (x, y, h(x, y)+dz), turn, s, tilt)
P("furnace", 0, 46, 0, 1.25); P("stack", -15, 62, .4, 1.1); P("stack", 14.5, 66, 2.2, 1.3); P("stack", -22, 74, 1.1, .85)
for x, y, a, s in ((-13, 86, .1, 1.7), (9, 92, -.1, 2.1), (31, 84, -.3, 1.6), (-36, 80, .35, 1.5)): P("wall", x, y, a, s, dz=2 if s < 2 else 5)
P("furnace", 30, 66, -.45, 1.15); P("furnace", -33, 64, .5, 1.); P("stack", 38, 78, 1.9, 1.05); P("stack", 3, 100, .9, 1.7); P("stack", -44, 76, 2.6, .9); P("bridge", 14, 74, .1, 1.6); P("crane", -30, 88, .9, 1.3)
for x, y, a in ((-24, 46, .15), (-34.5, 40, .75), (-41, 30.5, 1.15), (25, 48, -.12), (36, 43.5, -.62), (43, 34, -1.1), (-44, 18, 1.45), (46, 22, -1.4)): P("wall", x, y, a)
P("crane", 25, 25, -1.05, .85); P("bridge", -13, 31, math.pi/2-.05, 1.); P("bridge", -13.8, 16.6, math.pi/2-.05, 1.); P("shrine", -27.5, 13, .75, 1.15); P("pipe", -23.5, 35, -.35, 1.1); P("pipe", 33, 33.5, .6, 1.)
py = [(38, 6), (52, 42), (47, 92), (66, 150)]; [P("pylon", x, y, .3*i, 1.05) for i, (x, y) in enumerate(py)]
b = B()
for (x0, y0), (x1, y1) in zip(py, py[1:]):
    for z, w in ((15.9, 3.5), (15.9, -3.5), (18.6, 2.4), (18.6, -2.4)): b.hang((x0+w, y0, h(x0, y0)+z), (x1+w, y1, h(x1, y1)+z), 3.5, .055, 12)
for w in (-1, 0, 1): b.hang((38+w, 6, h(38, 6)+16), (4+w*2, 47, 14.5), 4, .07, 12)
for k in range(8): b.hang((-24+.3*k, 58, 16-.4*k), (-10+.5*k, 50, 13.8), 1.6+.3*k, .08, 9)
b.build("lines")
for x, y, a in ((-11, 5, 0), (11, 5, 3.1), (-10.6, 21, 0), (11, 21, 3.1), (17, 38, 3.), (-19, -8, .2), (18.5, -9, 3.)): P("lamp", x, y, a+math.pi/2)
rd = raider(); n = 0
for i in range(6):                                                     # the ranks: finished bodies that wait on the road, all turned to the valley
    for j in range(8):
        x, y = -7.4+i*2.95, -3+j*3.5
        if (i, j) in ((0, 6), (0, 7), (1, 7), (5, 7)): continue
        o = put(rd, (x, y, h(x, y)-(.02 if live else q.choice((.15, .3, .3, .55, .9, 1.25)))), q.uniform(-.05, .05)+(0 if live else q.uniform(-.1, .1)), 1.15, (0, 0) if live or q.random() > .14 else (.35, .5))
        if not live and q.random() < .75: drift(x+q.uniform(-.4, .4), y+.4, 4.2, 3.4, q.uniform(.3, .6), h(x, y)-.1, 0, "ground", i*9+j)
for k, x in enumerate(np.linspace(-5.4, 5.4, 4)): put(rd, (-13.2-.05*x, 31+x, h(-13, 31)+3.55), .4*k, .8, (0, .2*(k % 2)))       # hung on the rail, still being made
hook = V((25, 25, h(25, 25)))+M.Rotation(-1.05, 3, "Z")@(V((0, -16.7, 14.6))*.85); put(rd, hook, .6, 1.4, (.15, .25))
dd = dead(); mu, st = mule().build("mule", link=False), strider(1).build("strider", link=False); ri = rifle().build("rifle", link=False)
for i, x, y, a in ((1, 6.0, -23.2, 2.75), (0, 3.6, -20.8, 1.75), (0, -4.2, -21.6, 1.4), (0, -5.6, -19.2, 1.7), (0, .6, -16.8, 1.5)): put(dd[i], (x, y, h(x, y)-.12), a, 1., (0, 0))
put(mu, (13.4, -15.5, h(13.4, -15.5)-.55), 2.3, 1.25, (.15, .6)); put(mu, (16.8, -12.5, h(16.8, -12.5)-.7), 2.6, 1.25, (-.2, -.3)); put(ri, (4.9, -23.3, h(4.9, -23.3)-.2), .4, 1.1, (.16, -.12)); put(st, (-13.8, -17, h(-13.8, -17)-1.5), 2.5, 1.1, (.3, -.35))
if not live:
    for i, (x, y, w, d, z) in enumerate(((-3, 38.5, 30, 9, 2.0), (-26, 39, 14, 7, 3), (-37, 31, 12, 8, 3.2), (28, 43, 30, 8, 2.6), (41, 34, 9, 24, 2.6), (-27, 10, 8, 5, 1.3), (26, 22, 15, 9, 1.2), (-13, 24, 8, 12, .8), (-24, 33, 14, 5, 1.6), (33, 31, 20, 7, 1.3), (11, 40, 9, 5, 2.))): drift(x, y, w, d, z, h(x, y)-.2, .1*i, "ground", i)
look((2.2, -30.5, h(2.2, -30.5)+1.5), (-.3, 20, 7.1), 50)
if live:
    fire((0, 41, 6), 6500 if not day else 4000, 2.5); fire((0, 34, 2.2), 2600, 2); fire((0, 58, 21), 3500, 3); fire((27, 60, 6), 5000, 2); fire((-30, 57, 5), 4000, 2); fire((3, 84, 24), 9000, 4)
    for x, y in ((-11, 5), (11, 5), (-10.6, 21), (11, 21), (-19, -8), (18.5, -9)): fire((x*.88, y, h(x, y)+4.4), 260, .3)
    fire((-26.6, 11.6, 2.4), 160, .3)
    for x, y, s, z in ((-15, 62, 1.1, 34), (14.5, 66, 1.3, 40), (-22, 74, .85, 27), (3, 100, 1.7, 55), (38, 78, 1, 35)): smoke((x, y, z), 60, 3, 15, (.55, .2), (.052, .058, .066) if not day else (.26, .265, .27), .75, 9, int(x))
    for s in (-1, 1): smoke((s*6.7, 53, 23), 24, 2, 7, (.5, .2), (.10, .062, .045) if not day else (.33, .33, .335), .5, 6, s)
light("day" if day else "night", .0062 if day else .0042, .007 if day else .005, 9, 0, 1. if live else 2.2, 1. if live else 0., 1. if day else 1.5); r.resolution_x, r.resolution_y = 1920, 1000; shoot(f"{O}/{'4' if live else '5'}{'d' if live and day else ''}.png")
