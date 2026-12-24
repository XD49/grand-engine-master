# blender -b --factory-startup -P check3.py      ART-WRECK-S3: room for the game's body (.39 m from his middle) with everything in it, wind stopped, where snow through the hole lands, the ramp, and the lift on each slope
import sys, os, math, bpy; H7 = os.path.dirname(os.path.abspath(__file__)); sys.path[:0] = [H7, H7+"/../v02", H7+"/../v01"]; import wreck, tail2, tail3; from wreck import V, Matrix; from mathutils.bvhtree import BVHTree
src = open(H7+"/../v01/check_wreck.py").read(); exec(src[src.index("def tree"):src.index("def clear_")]); src = open(H7+"/../v02/check2.py").read(); exec(src[src.index("def gap"):src.index("def best")])
import collections, heapq
def loadcf():
    with bpy.data.libraries.load(H7+"/../../CrashField/v02_stage1/CrashField_v02_stage1.blend") as (a, b): b.objects = [n for n, *_ in tail3.FINDS if n != "Pistol"]
    return {o.name: ([v.co.copy() for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons]) for o in b.objects}
CFM = loadcf()
def full(s, wood="in"):
    """steel, bed, things, wood; the fire as a post of .35"""
    v, F = [V(p) for p in s.v], [tuple(f) for f in s.F]
    def put(q, G, M): n = len(v); v.extend(M @ p for p in q); F.extend(tuple(i+n for i in g) for g in G)
    for n, p, t in tail3.FINDS:
        if n in CFM: put(*CFM[n], Matrix.Translation(p) @ Matrix.Rotation(t, 4, "Z"))
    return BVHTree.FromPolygons(v, F)
s, w, pl, li, f = tail3.tail3(3); T0 = tree(s); T1 = full(s); fx = f["fire"]
for nm, T in (("empty", T0), ("with the things", T1)):              # the widest way from the door to each place
    st = .05; P = {}; ok = {}
    for i in range(-55, 33):
        for j in range(4, 108): x, y = i*st, j*st; ok[i, j] = min(gap(T, (x, y, .05)), math.hypot(x-fx[0], y-fx[1])-.30)
    go = (-52, 48); best_ = {go: 9.}; H = [(-9., go)]
    while H:
        g, c = heapq.heappop(H); g = -g
        if g < best_[c]: continue
        for d in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            q = (c[0]+d[0], c[1]+d[1])
            if q in ok:
                m = min(g, ok[q])
                if m > best_.get(q, -1): best_[q] = m; heapq.heappush(H, (-m, q))
    near = lambda x, y, r=1.0: max([m for (i, j), m in best_.items() if math.hypot(i*st-x, j*st-y) < r] or [0])
    print("WAY", nm, {n: round(near(x, y, r), 2) for n, x, y, r in (("bed", .82, 1.45, .95), ("fire", *fx, .95), ("crewman", .6, 3.0, .9), ("pistol", .1, 2.78, .5), ("locker", .3, 4.6, 1.1), ("case", .98, 4.22, 1.1), ("wood inside", -1.1, 1.05, .9))}, "he needs .39")
for sl in (0,): 
    for what, at, lo, hi in (("fire", fx, .25, .65), ("beside the fire", f["man"], .5, 1.3), ("bed", f["bed"], .5, 1.3)): z = [rays(T0, (*at, .05), a, lo, hi) for a in range(0, 360, 15)]; print("SHELTER", what, "mean %.2f worst %.2f" % (sum(z)/24, min(z)))
# snow: lines that fall to the fire at an angle off the vertical, from every side: which get through?
for nm, mk in (("v02", tail2.tail2(3)[0]), ("v03", s)):
    T = tree(mk)
    for deg in (0, 15, 30, 45, 60, 70):
        n = k = 0
        for a in range(0, 360, 10):
            for ox in (-.4, 0, .4):
                for oy in (-.4, 0, .4):
                    d = V((math.sin(math.radians(deg))*math.cos(math.radians(a)), math.sin(math.radians(deg))*math.sin(math.radians(a)), math.cos(math.radians(deg)))); n += 1; k += T.ray_cast(V((fx[0]+ox, fx[1]+oy, .35)), d)[0] is None
        print("SNOW", nm, deg, "degrees off straight down:", f"{100*k/n:.0f}% of the lines reach the fire")
top = T0.ray_cast(V((fx[0], fx[1], .8)), V((0, 0, 1)))[0]; print("SMOKE ceiling over the fire", round(top.z, 2), "| hole from", [round(q, 2) for q in (min(f['G'][1][j][i].z for j in (3, 4) for i in (7, 8)), max(f['G'][1][j][i].z for j in (3, 4) for i in (7, 8)))], "x", [round(f['G'][1][3][i].x, 2) for i in (7, 8)], "| fire's edge to the hole across", round(f['G'][1][3][8].x-fx[0], 2))
for sl in tail3.SLOPES:
    s, w, pl, li, f = tail3.tail3(sl); g = tail3.rise(sl); W = tree(w); run, L = f["ramp"]; z = []
    for i in range(int((run+.6)/.1)):
        p = W.ray_cast(V((-1.75-i*.1, 2.4, 3)), V((0, 0, -1)))[0]; z.append(max(p.z if p else -9, g(2.4)))
    ang = max(math.degrees(math.atan(abs(a-b)/.1)) for a, b in zip(z, z[1:]))
    hung = []; low = []
    for y in [q*.25 for q in range(0, 30)]:                          # air under the hull: is there a place where the snow stays under the bottom of the skin?
        for sd in (-1, 1):
            h = W.ray_cast(V((sd*2.15, y, 3)), V((0, 0, -1)))[0]; zz = max(h.z if h else -9, g(y))
            if not (sd < 0 and 1.6 < y < 3.2): hung.append((round(zz+.35, 2), y, "door side" if sd < 0 else "far side"))
    print("LIFT", sl, "deg | floor over the hill at the door %.2f | ramp %.1f m long, steepest %.0f deg | hill under the tail's end %.1f m under the hull | snow under the hull's bottom at worst" % (.05-g(2.4), run, ang, -.35-g(7.3)), min(hung), "| highest snow bank under the tail %.1f m" % (max(W.ray_cast(V((0, q*.1, -.36+.0)), V((0, 0, -1)))[0].z-g(q*.1) if W.ray_cast(V((0, q*.1, -.36)), V((0, 0, -1)))[0] else 0 for q in range(60, 95))), "| foot of the snow, m from the hull's middle:", [round(max(abs(v[0]) for v in w.v), 1), round(max(v[1] for v in w.v), 1)], "lamp over the snow at the door %.1f" % (li[2]-g(2.4)))
