# ART-KINDLING-2: one 256 x 128 picture and one glow picture for all burning stages. python make_tex.py
# Lower row: four 64 px tiles with four 16 px strips each, like Kindling_64.png: lit, half burnt, embers, cold. Upper row: the ash bed seen from above, 0.5 m = 64 px (128 px per metre): half burnt, embers, cold (the fourth is empty).
import random, os; from PIL import Image
R = random.Random(9); H = os.path.dirname(os.path.abspath(__file__)); C, G = Image.new("RGB", (256, 128)), Image.new("RGB", (256, 128)); c = lambda t: tuple(max(0, min(255, int(v))) for v in t); mix = lambda a, b, k: tuple(x+(y-x)*k for x, y in zip(a, b))
FRESH = Image.open(H+"/../v01/Kindling_64.png").convert("RGB"); CHAR, ASH, HOT, RED = (24, 22, 22), (150, 146, 141), (255, 118, 24), (150, 26, 5); sm = lambda a, b, x: max(0, min(1, (x-a)/(b-a)))
def grain(n): g = [[R.random() for _ in range(n)] for _ in range(n)]; return lambda x, y: g[int(y) % n][int(x) % n]
A, B, D = grain(16), grain(32), grain(64)
def put(tile, x, s, y, col, glow): X, Y = x+64*(tile % 4), 127-(s*16+y+64*(tile//4)); C.putpixel((X, Y), c(col)); G.putpixel((X, Y), c(glow))
for s in range(4):
    row = [R.uniform(-.09, .09) for _ in range(16)]
    for y in range(16):
        for x in range(64):
            u = x/64; n = D(x, y+s*16); b = B(x//2+s*7, y//3); f = FRESH.getpixel((x, 63-(s*16+y))); k = .8+.4*n
            # lit: the twigs burn in the middle of the heap, their ends are still wood; the thin curls are nearly gone black
            e = abs(u-.5)+row[y]+.10*(b-.5); burnt = 1-sm(.22, .30, e) if s == 0 else sm(.15, .5, b+.25); rim = max(0, 1-abs(e-.27)/.028) if s == 0 else (1 if .34 < b < .40 else 0); edge = sm(.42, .30, e) if s == 0 else 1
            col = mix(f, [v*k for v in CHAR], burnt); col = mix(col, [v*.45 for v in f], edge*.5*(1-burnt)); col = mix(col, ASH, burnt*(n > .86)*.5); g = mix((0, 0, 0), HOT if n > .5 else RED, rim) if rim else (tuple(v*.8 for v in RED) if burnt > .8 and n > .96 else (0, 0, 0)); put(0, x, s, y, col, g)
            # half burnt: strip 0 a stub (left end outside, right end burnt through), 1 black packed middle, 2 cracked coal, 3 grey flakes
            if s == 0: tip = sm(.62, .95, u+row[y]); col = mix([v*k for v in CHAR], ASH, sm(.3, .7, u)*(b > .55)*.55); col = mix(col, [v*.55 for v in f], sm(.16, .02, u+row[y]*.5)); g = mix((0, 0, 0), HOT if n > .6 else RED, tip*(.4+.6*(b > .4)))
            elif s == 1: col = mix([v*k for v in CHAR], ASH, .6*(b > .62)); g = HOT if n > .93 else (RED if b < .16 else (0, 0, 0))
            elif s == 2: cr = n > .80; col = [v*k for v in CHAR]; g = (HOT if n > .55 else RED) if cr else (0, 0, 0)
            else: col = [v*k for v in ASH]; g = (0, 0, 0)
            put(1, x, s, y, col, g)
            # embers: strip 0 black stub, 1 ash with coals showing, 2 coal, 3 pale ash.  cold: the same, no glow, greyer
            for t, live in ((2, 1), (3, 0)):
                if s == 0: col = mix([v*k for v in CHAR], ASH, .7*(b > .6)); g = tuple(v*sm(.7, .95, u) for v in RED)
                elif s == 1: hot = b < .16; col = mix([v*k for v in ASH], CHAR, .85 if hot else .35*(n < .25)); g = (HOT if n > .55 else RED) if hot else (0, 0, 0)
                elif s == 2: col = mix([v*k for v in CHAR], ASH, .5*(b > .5)); g = (HOT if n > .75 else RED) if b < .22 else (0, 0, 0)
                else: col = [v*(k*.5+.6) for v in ASH]; g = (0, 0, 0)
                put(t, x, s, y, col if live else mix(col, ASH, .25), g if live else (0, 0, 0))
# the ash bed: lumps of coal and ash (cells), glow only in the cracks and on a few lumps, hot in the middle, dead ash at the rim
P = [(R.uniform(0, 64), R.uniform(0, 64), R.random()) for _ in range(150)]; import math
for y in range(64):
    for x in range(64):
        near = sorted((math.hypot(x-a, y-b), k) for a, b, k in P)[:2]; gap = near[1][0]-near[0][0]; k = near[0][1]; n = D(x, y); m = 1-min(1, math.hypot(x-32, y-32)/30)
        for t, live, coal, heat in ((4, 1, .70, 1.0), (5, 1, .34, 1.25), (6, 0, .20, 0)):
            isc = k < coal*(.55+m); col = [v*(.75+.5*n) for v in (CHAR if isc else mix(ASH, (112, 108, 103), k))]; col = [v*(.62 if gap < 1.1 else 1) for v in col]
            if isc and n > .8: col = mix(col, ASH, .5)
            q = heat*m*1.5; crack = isc and gap < 1.0 and n < q*.50; lump = isc and k < .05*q; g = (0, 0, 0)
            if live and (crack or lump): g = HOT if n*.8 < q*.38 and crack or lump and n > .55 else RED
            C.putpixel((x+64*(t-4), 63-y), c(col)); G.putpixel((x+64*(t-4), 63-y), c(g))
C.save(H+"/KindlingBurn_256.png"); G.save(H+"/KindlingBurn_glow_256.png")
